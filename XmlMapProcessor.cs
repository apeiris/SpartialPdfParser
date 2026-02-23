#define DEBUG_BREAK
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.XPath;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Signatures;
using Microsoft.CodeAnalysis;
using static SpatialPdfParser.XmlMapProcessor;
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


	/*
	
	public async Task<XElement> ProcessPdfAndMapAsync(string xmlMapFilename,string vaultPath,IProgress<(int percent, string message, enmLevelReturns lr)>? progress = null) {
		void Report(int percent, string message, enmLevelReturns lr) =>progress?.Report((percent, message, lr));
		Report(0, $"Loading mapping XML from {xmlMapFilename}", enmLevelReturns.Info);
		Report(3, $"Loading repos is {vaultPath}", enmLevelReturns.Info);
		XDocument xd = XDocument.Load(fPath.Combine(vaultPath, xmlMapFilename));
		string? pdfAttr = xd.XPathSelectElement("//pdfMap")?.Attribute("pdfSource")?.Value?.Trim();
		if (string.IsNullOrEmpty(pdfAttr)) {
			Report(3, $"Could not extract PDF source from XML map, (missing or envalid pdfSource in //pdfMap element", enmLevelReturns.Error);
			return null!;
		}
		string inputPdfName = fPath.Combine(vaultPath, fPath.GetFileName(pdfAttr));
		if (inputPdfName == null) {
			Report(3, $"Could not extract PDF source from XML map, (missing or envalid pdfSource in //pdfMap element", enmLevelReturns.Error);
			return null!;
		}
		Report(4, $"PDF source is {inputPdfName}", enmLevelReturns.Info);
		var scriptGlobals = new Dictionary<string, object>();
		var extractedAreas = new List<ExtractedArea>();
		scriptGlobals["__extractedAreas"] = extractedAreas;
		Report(5, "Opening PDF", enmLevelReturns.Info);
		using var reader = new PdfReader(inputPdfName);
		using var writer = new PdfWriter(fPath.Combine(vaultPath, "pdfOut.pdf"));
		using var pdfDoc = new PdfDocument(reader, writer);
		Report(10, "Loading source XML", enmLevelReturns.Info);
		var originalDoc = XDocument.Load(fPath.Combine(vaultPath, fPath.GetFileName(xmlMapFilename)), LoadOptions.SetLineInfo);
		XDocument replicaDoc = new XDocument(originalDoc);
		var allElements = replicaDoc.Descendants().ToList();
		int totalElements = allElements.Count;
		int processedElements = 0;
		Report(15, $"Processing {totalElements} XML elements", enmLevelReturns.Info);
		foreach (var element in allElements) {

			


			foreach (var attr in element.Attributes().ToList()) {
				if (!IsScriptExpression(attr.Value))
					continue;
				scriptGlobals["__currentElement"] = element;
				string script = ExtractScript(attr.Value);
				Log.Debug($"Executing script at {attr.GetXPath()} => {script}");
				object? result = await ScriptRunner.RunAsync(
					script,
					scriptGlobals,
					pdfDoc
				);
				switch (result) {
			

					case XElement xe:
						attr.Remove();
						if (!ReferenceEquals(xe, element))
							element.ReplaceWith(xe);
						break;
					case ExtractedArea area:
						attr.Value = area.Value ?? string.Empty;
						break;
					case string s:
						attr.Value = s;
						break;
					case null:
						Log.Warn($"Script returned null: {script}");
						attr.Value = string.Empty;
						break;
					default:
						attr.Value = result.ToString() ?? string.Empty;
						break;
				}
			}
			processedElements++;
			int percent = 15 + (int)(65.0 * processedElements / totalElements);
			Report(percent, $"Processed {processedElements}/{totalElements} elements", enmLevelReturns.Info);
		}
		Report(85, "Rendering extracted areas", enmLevelReturns.Info);
		foreach (ExtractedArea a in extractedAreas) {
			Render.DrawBorder(pdfDoc, a.Bounds);
			Render.DrawCornerLabel(
				pdfDoc,
				a.Bounds,
				LabelLocation.BOTTOM_LEFT_and_TOP_RIGHT_NODECIMAL);
		}
		Report(95, "Normalizing XML", enmLevelReturns.Info);
		XmlNormalization.Normalize(replicaDoc);
		Report(100, "Processing complete", enmLevelReturns.Info);
		return replicaDoc.Root!;
	}
	*/
	//==================================================
	public async Task<XElement> ProcessPdfAndMapAsync(
	string xmlMapFilename,
	string vaultPath,
	IProgress<(int percent, string message, enmLevelReturns lr)>? progress = null) {
		void Report(int percent, string message, enmLevelReturns lr) => progress?.Report((percent, message, lr));
		Report(0, $"Loading mapping XML from {xmlMapFilename}", enmLevelReturns.Info);
		Report(3, $"Loading repos is {vaultPath}", enmLevelReturns.Info);
		XDocument xd = XDocument.Load(fPath.Combine(vaultPath, xmlMapFilename));
		string? pdfAttr = xd.XPathSelectElement("//pdfMap")?
			.Attribute("pdfSource")?.Value?.Trim();
		if (string.IsNullOrEmpty(pdfAttr)) {
			Report(3, $"Could not extract PDF source from XML map, (missing or invalid pdfSource in //pdfMap element)", enmLevelReturns.Error);
			return null!;
		}
		string inputPdfName = fPath.Combine(vaultPath, fPath.GetFileName(pdfAttr));
		if (inputPdfName == null) {
			Report(3, $"Could not extract PDF source from XML map, (missing or invalid pdfSource in //pdfMap element)", enmLevelReturns.Error);
			return null!;
		}
		Report(4, $"PDF source is {inputPdfName}", enmLevelReturns.Info);
		var scriptGlobals = new Dictionary<string, object>();
		var extractedAreas = new List<ExtractedArea>();
		scriptGlobals["__extractedAreas"] = extractedAreas;
		Report(5, "Opening PDF", enmLevelReturns.Info);
		using var reader = new PdfReader(inputPdfName);
		using var writer = new PdfWriter(fPath.Combine(vaultPath, "pdfOut.pdf"));
		using var pdfDoc = new PdfDocument(reader, writer);
		Report(10, "Loading source XML", enmLevelReturns.Info);
		var originalDoc = XDocument.Load(
			fPath.Combine(vaultPath, fPath.GetFileName(xmlMapFilename)),
			LoadOptions.SetLineInfo);
		XDocument replicaDoc = new XDocument(originalDoc);
		var allElements = replicaDoc.Descendants().ToList();
		int totalElements = allElements.Count;
		int processedElements = 0;
		Report(15, $"Processing {totalElements} XML elements", enmLevelReturns.Info);
		foreach (var element in allElements) {
			// ---------------------------------------------------------
			// 1. PROCESS ATTRIBUTES
			// ---------------------------------------------------------
			foreach (var attr in element.Attributes().ToList()) {
				if (!IsScriptExpression(attr.Value))
					continue;
				scriptGlobals["__currentElement"] = element;
				string script = ExtractScript(attr.Value);
				Log.Debug($"Executing script at {attr.GetXPath()} => {script}");
				object? result = await ScriptRunner.RunAsync(script, scriptGlobals, pdfDoc);
				switch (result) {
					case XElement xe:
						attr.Remove();
						if (!ReferenceEquals(xe, element))
							element.ReplaceWith(xe);
						break;
					case ExtractedArea area:
						attr.Value = area.Value ?? string.Empty;
						break;
					case string s:
						attr.Value = s;
						break;
					case null:
						Log.Warn($"Script returned null: {script}");
						attr.Value = string.Empty;
						break;
					default:
						attr.Value = result.ToString() ?? string.Empty;
						break;
				}
			}
			// ---------------------------------------------------------
			// 2. PROCESS TEXT + CDATA NODES
			// ---------------------------------------------------------


			foreach (var node in element.Nodes().ToList()) {
				switch (node) {
					case XCData cdata: {
							var result = await ProcessMixedContentAsyncReturnObject(
								cdata.Value,
								scriptGlobals,
								pdfDoc);

							if (result is XElement xe) {
								cdata.ReplaceWith(xe);      // structural replace
							} else {
								cdata.ReplaceWith(new XCData(result?.ToString() ?? string.Empty));
							}
							break;
						}
					case XText text: {
							var result = await ProcessMixedContentAsyncReturnObject(
								text.Value,
								scriptGlobals,
								pdfDoc);

							if (result is XElement xe) {
								text.ReplaceWith(xe);       // structural replace
							} else {
								text.ReplaceWith(new XText(result?.ToString() ?? string.Empty));
							}
							break;
						}
				}
			}





			// ---------------------------------------------------------
			// 3. PROGRESS REPORTING
			// ---------------------------------------------------------
			processedElements++;
			int percent = 15 + (int)(65.0 * processedElements / totalElements);
			Report(percent, $"Processed {processedElements}/{totalElements} elements", enmLevelReturns.Info);
		}
		// ---------------------------------------------------------
		// 4. RENDER EXTRACTED AREAS
		// ---------------------------------------------------------
		Report(85, "Rendering extracted areas", enmLevelReturns.Info);
		foreach (ExtractedArea a in extractedAreas) {
			Render.DrawBorder(pdfDoc, a.Bounds);
			Render.DrawCornerLabel(
				pdfDoc,
				a.Bounds,
				LabelLocation.BOTTOM_LEFT_and_TOP_RIGHT_NODECIMAL);
		}
		// ---------------------------------------------------------
		// 5. NORMALIZE OUTPUT XML
		// ---------------------------------------------------------
		Report(95, "Normalizing XML", enmLevelReturns.Info);
		XmlNormalization.Normalize(replicaDoc);
		Report(100, "Processing complete", enmLevelReturns.Info);
		return replicaDoc.Root!;
	}

	private async Task<object?> ProcessMixedContentAsyncReturnObject(
	string input,
	Dictionary<string, object> globals,
	PdfDocument pdfDoc) {
		if (string.IsNullOrEmpty(input))
			return input;

		// normalize escaped markers
		input = input.Replace("&lt;%", "<%").Replace("%&gt;", "%>");

		var parts = Regex.Split(
			input,
			@"(<%[\s\S]*?%>)",
			RegexOptions.Singleline);

		var sb = new StringBuilder();

		foreach (var part in parts) {
			if (string.IsNullOrEmpty(part))
				continue;

			bool isScript = part.StartsWith("<%") && part.EndsWith("%>");

			if (!isScript) {
				sb.Append(part);
				continue;
			}

			var script = part.Substring(2, part.Length - 4).Trim();

			var result = await ScriptRunner.RunAsync(script, globals, pdfDoc);

			switch (result) {
				case XElement xe:
					// IMPORTANT: return the element itself so caller can replace the node
					return xe;

				case ExtractedArea area:
					sb.Append(area.Value ?? string.Empty);
					break;

				default:
					sb.Append(result?.ToString() ?? string.Empty);
					break;
			}
		}

		return sb.ToString();
	}


	private async Task<string> ProcessMixedContentAsync(
	string input,
	Dictionary<string, object> globals,
	PdfDocument pdfDoc) {
		if (string.IsNullOrEmpty(input))
			return input;
		string[] parts = Regex.Split(	// Split into literal + <% code %> blocks
			input,
			@"((?:<%|&lt;%).*?(?:%>|%&gt;))",
			RegexOptions.Singleline);
		var results = new List<string>();
		foreach (var part in parts) {
			bool isScript =
				(part.StartsWith("<%") || part.StartsWith("&lt;%")) &&
				(part.EndsWith("%>") || part.EndsWith("%&gt;"));
			if (isScript) {
				// Extract inner script
				string script = part
					.Replace("<%", "")
					.Replace("%>", "")
					.Replace("&lt;%", "")
					.Replace("%&gt;", "")
					.Trim();
				try {
					object? result = await ScriptRunner.RunAsync(script, globals, pdfDoc);
					results.Add(result switch {
						ExtractedArea area => area.Value ?? "",
						null => "",
						_ => result.ToString() ?? ""
					});
				} catch (Exception ex) {
					results.Add($"[Error: {ex.Message}]");
				}
			} else {
				results.Add(part);	// Literal text (no script)
			}
		}
		return string.Join("", results);
	}
	//==================================================
	static XElement ReplicateXElementWithPdf(XElement src, PdfDocument pdfDoc) {
		var newElement = new XElement(src.Name);
		string value = "";
		List<ExtractedArea> collectedAreas = new(); // Store results before drawing
		foreach (var attr in src.Attributes()) {
			Dictionary<string, string> prms = attr.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select(pair => pair.Split('=', 2)) // Split into exactly 2 parts
			.Where(parts => parts.Length == 2)          // Ensure we have a key and a value
			.ToDictionary(
				parts => parts[0].Trim(),
				parts => parts[1].Trim()
			);
			string valueFrom = prms["src"] ?? throw new Exception($"Missing mandatory parameter 'src' in attribute={attr.Name} ");
			switch (valueFrom.ToLower()) {
				case "pdf":
					var strategy = new StopOnLargeGapStrategy(float.Parse(prms["x"]), float.Parse(prms["scanBelowY"]), float.Parse(prms["width"]), float.Parse(prms["line2LineGap"]));
					var parser = new PdfCanvasProcessor(strategy);
					parser.ProcessPageContent(pdfDoc.GetPage(1)); // Safe because no drawing yet
					value = strategy.GetResultantText();
					iText.Kernel.Geom.Rectangle bounds = strategy.GetCollectedTextBounds();
					collectedAreas.Add(new ExtractedArea(attr.Name.ToString(), value, bounds));
					Log.Debug($"{attr.Name}={value}");
					break;
				case "constant":
					value = attr.Value.Split(',', 2)[0];
					attr.SetValue(value);
					Log.Debug($"{attr.Name}={value}");
					break;
			}
			newElement.SetAttributeValue(attr.Name, value);
		}
		foreach (var node in src.Nodes()) {
			switch (node) {
				case XElement childElement:
					newElement.Add(ReplicateXElementWithPdf(childElement, pdfDoc));
					break;
				case XText text:
					newElement.Add(new XText(text.Value));
					break;
				case XComment comment:
					newElement.Add(new XComment(comment.Value));
					break;
				case XProcessingInstruction pi:
					newElement.Add(new XProcessingInstruction(pi.Target, pi.Data));
					break;
				default:// Ignore others if needed
					break;
			}
		}
		return newElement;
	}
}


internal static class XmlNormalization {
	public static void Normalize(XDocument doc) {
		foreach (var attr in doc.Descendants().Attributes())
			attr.Value = NormalizeValue(attr.Value);
		foreach (var el in doc.Descendants())
			if (!el.HasElements)
				el.Value = NormalizeValue(el.Value);
	}
	private static string NormalizeValue(string? value) {
		if (string.IsNullOrWhiteSpace(value))
			return value ?? string.Empty;
		return new string(
			value
				.Where(c => !char.IsControl(c) || c == '\n' || c == '\r')
				.ToArray()
		).Trim();
	}
}
public static class XElementExtensions {
	public static string GetXPath(this XNode node) {
		if (node == null) return string.Empty;
		if (node is XElement element) {
			string path = element.AncestorsAndSelf().Reverse().Select(e => {
				var siblings = e.ElementsBeforeSelf(e.Name).Count() + 1;
				return $"{e.Name.LocalName}[{siblings}]";
			}).Aggregate((current, next) => $"{current}/{next}");
			return $"/{path}";
		}
		return node.Parent != null ? $"{node.Parent.GetXPath()}/{node.NodeType.ToString().ToLower()}()" : "/";
	}
	public static string GetXPath(this XAttribute attribute) {
		if (attribute == null) return string.Empty;
		return $"{attribute.Parent.GetXPath()}/@{attribute.Name.LocalName}";
	}
}