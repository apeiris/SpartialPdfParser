#define DEBUG_BREAK
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.XPath;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Signatures;
using Microsoft.CodeAnalysis;
using fPath = System.IO.Path;
namespace SpatialPdfParser;
public class XmlMapProcessor {
	public enum enmLevelReturns {
		Info,
		Warning,
		Error,
		Critical
	}
	public string AssemblyName => this.GetType().Assembly.GetName().Name!;
	public string Namespace => this.GetType().Namespace!;
	class Parameter {
		public string Name { get; set; }
		public string Value { get; set; }
	}
	private static readonly NLog.Logger Log = NLog.LogManager.GetCurrentClassLogger();
	private static bool IsScriptExpression(string value) => value.Contains("<%");
	private static string ExtractScript(string value) => value.Replace("<%", "").Replace("%>", "").Trim();
	public async Task<XElement> ProcessPdfAndMapAsync(string xmlMapFilename, string vaultPath, IProgress<(int percent, string message, enmLevelReturns lr)>? progress = null) {
		void Report(int p, string m, enmLevelReturns lr) => progress?.Report((p, m, lr));
		Report(0, $"Loading mapping XML from {xmlMapFilename}", enmLevelReturns.Info);
		string xmlPath = fPath.Combine(vaultPath, xmlMapFilename);
		XDocument sourceDoc = XDocument.Load(xmlPath, LoadOptions.SetLineInfo);
		string? pdfSource = sourceDoc.Root?
			.Attribute("pdfSource")?
			.Value?
			.Trim();
		if (string.IsNullOrEmpty(pdfSource)) {
			Report(3, "Missing dfSource attribute in <pdfMap>", enmLevelReturns.Error);
			return null!;
		}
		string pdfPath = fPath.Combine(vaultPath, fPath.GetFileName(pdfSource));
		Report(5, $"Opening PDF: {pdfPath}", enmLevelReturns.Info);
		var scriptGlobals = new Dictionary<string, object>();
		var extractedAreas = new List<ExtractedArea>();
		scriptGlobals["__extractedAreas"] = extractedAreas;
		using var reader = new PdfReader(pdfPath);
		using var writer = new PdfWriter(fPath.Combine(vaultPath, "pdfOut.pdf"));
		using var pdfDoc = new PdfDocument(reader, writer);
		// Work on a replica so original stays untouched
		XDocument working = new XDocument(sourceDoc);
		Report(10, "Processing XML tree", enmLevelReturns.Info);
		await ProcessElementAsync(working.Root!,scriptGlobals,pdfDoc,progress);
		
		Report(85, "Rendering extracted areas", enmLevelReturns.Info);
		foreach (var area in extractedAreas) {
			Render.DrawBorder(pdfDoc, area.Bounds);
			Render.DrawCornerLabel(
				pdfDoc,
				area.Bounds,
				LabelLocation.BOTTOM_LEFT_and_TOP_RIGHT_NODECIMAL);
		}
		Report(95, "Normalizing XML", enmLevelReturns.Info);
		XmlNormalization.Normalize(working);
		Report(100, "Processing complete", enmLevelReturns.Info);
		return working.Root!;
	}
    /*
	public static List<XmlMapProcessor.PdfTextBlock> ExtractTextBlocksFromPdf(string absolutePdfPath) {
		var textBlocks = new List<XmlMapProcessor.PdfTextBlock>();
		//string pdfFullFileName = Path.Combine(Path.GetDirectoryName(mapPath)!, XDocument.Load(mapPath).XPathSelectElement("//pdfMap")?.Attribute("pdfSource")?.Value!);
		using var pdfDoc = new iText.Kernel.Pdf.PdfDocument(new iText.Kernel.Pdf.PdfReader(absolutePdfPath));
		int totalPages = pdfDoc.GetNumberOfPages();
		for (int pageNum = 1; pageNum <= totalPages; pageNum++) {
			var page = pdfDoc.GetPage(pageNum);
			var listener = new XmlMapProcessor.CustomTextListener();
			iText.Kernel.Pdf.Canvas.Parser.PdfTextExtractor.GetTextFromPage(page, listener);
			foreach (var chunk in listener.Chunks) {
				textBlocks.Add(new XmlMapProcessor.PdfTextBlock {
					Text = chunk.Text,
					X = chunk.X,
					Y = chunk.Y,
					Width = chunk.Width,
					Height = chunk.Height,
					PageNumber = pageNum,
					FontName = chunk.FontName ?? "unknown",
					FontSize = chunk.FontSize
				});
			}
		}
		return textBlocks;
	}
	*/
    public static List<XmlMapProcessor.PdfTextBlock> ExtractTextBlocksFromPdf(string absolutePdfPath)
    {
        var textBlocks = new List<XmlMapProcessor.PdfTextBlock>();

        using var pdfReader = new iText.Kernel.Pdf.PdfReader(absolutePdfPath);
        using var pdfDoc = new iText.Kernel.Pdf.PdfDocument(pdfReader);

        int totalPages = pdfDoc.GetNumberOfPages();
        for (int pageNum = 1; pageNum <= totalPages; pageNum++)
        {
            var page = pdfDoc.GetPage(pageNum);
            var listener = new XmlMapProcessor.CustomTextListener();

            // 1. Initialize the Processor with your listener
            iText.Kernel.Pdf.Canvas.Parser.PdfCanvasProcessor processor =
                new iText.Kernel.Pdf.Canvas.Parser.PdfCanvasProcessor(listener);

            // 2. Process the page content manually
            processor.ProcessPageContent(page);

            foreach (var chunk in listener.Chunks)
            {
                textBlocks.Add(new XmlMapProcessor.PdfTextBlock
                {
                    Text = chunk.Text,
                    X = chunk.X,
                    Y = chunk.Y,
                    Width = chunk.Width,
                    // Fix: If Height is 0, use FontSize as a fallback for your "Draw Borders" logic
                    Height = chunk.Height > 0 ? chunk.Height : chunk.FontSize,
                    PageNumber = pageNum,
                    FontName = chunk.FontName ?? "unknown",
                    FontSize = chunk.FontSize
                });
            }
        }
        return textBlocks;
    }

    private async Task ProcessElementAsync(XElement element, Dictionary<string, object> scriptGlobals, PdfDocument pdfDoc, IProgress<(int, string, enmLevelReturns)>? progress) {
		scriptGlobals["__currentElement"] = element;
		



		foreach (var attr in element.Attributes().ToList()) {
			string raw = attr.Value;

			raw = raw.Replace("&lt;%", "<%").Replace("%&gt;", "%>");

			if (!raw.Contains("<%") || !raw.Contains("%>"))
				continue;

			string script = raw.Replace("<%", "").Replace("%>", "").Trim();

			object? result = await ScriptRunner.RunAsync(script, scriptGlobals, pdfDoc);

			switch (result) {
				case XElement xe:
					attr.Remove();
					element.ReplaceWith(xe);
					return;

				case ExtractedArea area:
					attr.Value = area.Value ?? "";
					break;

				default:
					attr.Value = result?.ToString() ?? "";
					break;
			}
		}
		//
		// ---------------------------------------------------------
		// 2. PROCESS TEXT + CDATA
		// ---------------------------------------------------------
		//
		foreach (var node in element.Nodes().ToList()) {
            switch (node)
            {
                case XText textNode:
                    var result = await ProcessMixedContentAsyncReturnObject(textNode.Value, scriptGlobals, pdfDoc);

                    switch (result)
                    {
                        case XElement xe:
                            textNode.ReplaceWith(xe);
                            break;

                        case ExtractedArea area:
                            var content = area.Value ?? "";
                            textNode.ReplaceWith(node is XCData ? new XCData(content) : new XText(content));
                            break;

                        default:
                            var stringContent = result?.ToString() ?? "";
                            textNode.ReplaceWith(node is XCData ? new XCData(stringContent) : new XText(stringContent));
                            break;
                    }
                    break;
            }
        }

		//
		// ---------------------------------------------------------
		// 3. RECURSE INTO CHILDREN
		// ---------------------------------------------------------
		//
		foreach (var child in element.Elements().ToList())
			await ProcessElementAsync(child, scriptGlobals, pdfDoc, progress);
	}
	private async Task<object?> ProcessMixedContentAsyncReturnObject(string input, Dictionary<string, object> globals, PdfDocument pdfDoc) {

        if (string.IsNullOrEmpty(input)) return input;

        // This regex identifies a pair that DOES NOT contain another starting tag inside it.
        // This is the "Innermost" tag pattern.
        var innermostRegex = new Regex(@"<%(?<content>(?:(?!<%).)*?)%>", RegexOptions.Compiled | RegexOptions.Singleline);

        string result = input;

        // Continue as long as there is at least one opening tag
        while (result.Contains("<%"))
        {
            var matches = innermostRegex.Matches(result);

            // If we have tags but no "innermost" (unlikely with valid syntax), break to avoid infinite loop
            if (matches.Count == 0) break;

            // Process matches from right to left to maintain string indices during replacement
            foreach (Match match in matches.Cast<Match>().OrderByDescending(m => m.Index))
            {
                string codeSnippet = match.Groups["content"].Value;

                try
                {
                    // Run the Roslyn script
                    var evaluated = await ScriptRunner.RunAsync(codeSnippet, globals, pdfDoc);
                    string replacement = evaluated?.ToString() ?? string.Empty;

                    // Replace the specific match coordinates
                    result = result.Remove(match.Index, match.Length).Insert(match.Index, replacement);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Error evaluating script snippet: {codeSnippet}");
                    // Optionally replace with error text or leave the tag to indicate failure
                    result = result.Remove(match.Index, match.Length).Insert(match.Index, "[Error]");
                }
            }
        }

        return result;
    }
	
	public async Task<string[]> GetScriptHelpAsync(iText.Kernel.Pdf.PdfDocument pdfDoc) {
		// Run a tiny script that just returns the Help property
		var result = await ScriptRunner.RunAsync("Help", new Dictionary<string, object>(), pdfDoc);
		return (string[])result!;
	}
	public static XDocument TextBlocksToXml(List<XmlMapProcessor.PdfTextBlock> blocks,string? documentTitle = null,	bool groupByLine = true,	double lineTolerance = 10.0) {
		if (blocks == null || !blocks.Any()) {
			return new XDocument(new XElement("PdfTextBlocks",
				new XAttribute("TotalBlocks", 0),
				new XAttribute("Generated", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")),
				new XComment("No text blocks found")));
		}
		var sorted = blocks	.OrderBy(b => b.PageNumber).ThenByDescending(b => b.Y).ThenBy(b => b.X).ToList();
		return new XDocument(
			new XElement("PdfTextBlocks",
				new XAttribute("TotalBlocks", sorted.Count),
				new XAttribute("Generated", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")),
				documentTitle != null ? new XAttribute("Document", documentTitle) : null,
				from block in sorted
				group block by block.PageNumber into pageGroup
				select new XElement("Page",
					new XAttribute("Number", pageGroup.Key),
					new XAttribute("BlockCount", pageGroup.Count()),
					groupByLine
						? GroupIntoLines(pageGroup, lineTolerance)
						: pageGroup.Select(CreateBlockElement)
				)
			)
		);
	}
	private static IEnumerable<XElement> GroupIntoLines(
	IEnumerable<XmlMapProcessor.PdfTextBlock> pageBlocks,
	double tolerance = 10.0) // increased tolerance to 10 units
{
		var sorted = pageBlocks
			.OrderByDescending(b => b.Y)
			.ThenBy(b => b.X)
			.ToList();
		var currentLine = new List<XmlMapProcessor.PdfTextBlock>();
		double? lineAvgY = null;
		foreach (var block in sorted) {
			if (!currentLine.Any()) {
				currentLine.Add(block);
				lineAvgY = block.Y;
				continue;
			}
			if (Math.Abs(block.Y - lineAvgY.Value) <= tolerance) {
				currentLine.Add(block);
				lineAvgY = currentLine.Average(b => b.Y);
			} else {
				yield return CreateLineElement(currentLine);
				currentLine.Clear();
				currentLine.Add(block);
				lineAvgY = block.Y;
			}
		}
		if (currentLine.Any()) {
			yield return CreateLineElement(currentLine);
		}
	}
	private static XElement CreateLineElement(List<XmlMapProcessor.PdfTextBlock> lineBlocks) {
		var sortedInLine = lineBlocks.OrderBy(b => b.X).ToList();
		double approxY = sortedInLine.Average(b => b.Y);
		var fullLineText = string.Join(" ", sortedInLine.Select(b => b.Text.Trim()));
		return new XElement("Line",
			new XAttribute("ApproxY", approxY.ToString("F1")),
			new XAttribute("BlockCount", sortedInLine.Count),
			new XElement("FullText", fullLineText),
			sortedInLine.Select(b => CreateBlockElement(b))
		);
	}
	private static XElement CreateBlockElement(XmlMapProcessor.PdfTextBlock b) {
		return new XElement("Block",
			new XElement("Text", b.Text),
			new XElement("X", b.X.ToString("F3")),
			new XElement("Y", b.Y.ToString("F3")),
			new XElement("Width", b.Width.ToString("F3")),
			new XElement("Height", b.Height.ToString("F3")),
			new XElement("FontName", b.FontName),
			new XElement("FontSize", b.FontSize.ToString("F2"))
		);
	}
	public class CustomTextListener : ITextExtractionStrategy {
		public List<PdfTextBlock> Chunks { get; } = new();
		public ICollection<EventType> GetSupportedEvents() {
			// We only care about text rendering events for extraction
			return new List<EventType>() { EventType.RENDER_TEXT };
		}
		public void EventOccurred(IEventData data, EventType type) {
			if (type != EventType.RENDER_TEXT) return;
			if (data is not TextRenderInfo renderInfo) return;
			var text = renderInfo.GetText();
			if (string.IsNullOrWhiteSpace(text)) return;
			var rect = renderInfo.GetDescentLine().GetBoundingRectangle();

			Chunks.Add(new PdfTextBlock {
				Text = text,
				X = rect.GetX(),
				Y = rect.GetY(),
				Width = rect.GetWidth(),
				Height = rect.GetHeight(),
				FontName = renderInfo.GetFont()?.GetFontProgram()?.GetFontNames()?.GetFontName() ?? "unknown",
				FontSize = renderInfo.GetFontSize()
			});
		}
		public string GetResultantText() => string.Join("", Chunks.Select(c => c.Text));
		public List<PdfTextBlock> TextBlocks { get; } = new List<PdfTextBlock>();
	}
	internal static class XmlNormalization {
		public static void Normalize(XDocument doc) {
			foreach (var attr in doc.Descendants().Attributes())
				attr.Value = NormalizeValue(attr.Value);

			foreach (var text in doc.DescendantNodes().OfType<XText>())
				text.Value = NormalizeValue(text.Value);
		}

		private static string NormalizeValue(string? value) {
			if (string.IsNullOrWhiteSpace(value))
				return value ?? string.Empty;

			return new string(
				value.Where(c => !char.IsControl(c) || c == '\n' || c == '\r')
					 .ToArray()
			).Trim();
		}
	}

	public class PdfTextBlock {
		public string Text { get; set; } = string.Empty;
		public double X { get; set; }       // left
		public double Y { get; set; }       // bottom (PDF coord system: 0,0 bottom-left)
		public double Width { get; set; }
		public double Height { get; set; }
		public int PageNumber { get; set; }
		public string FontName { get; set; } = "unknown";
		public double FontSize { get; set; }
	}


}
