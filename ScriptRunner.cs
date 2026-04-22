using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using iText.StyledXmlParser.Jsoup.Nodes;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using NLog;

public static class ScriptRunner
{
    private static readonly Logger Log = LogManager.GetCurrentClassLogger();

    private static readonly ScriptOptions Options =
        ScriptOptions.Default
            .AddReferences(
                typeof(object).Assembly,
                typeof(Enumerable).Assembly,
                typeof(iText.Kernel.Pdf.PdfDocument).Assembly,
                typeof(ExtractedArea).Assembly,
                typeof(StopOnLargeGapStrategy).Assembly,
                typeof(XElement).Assembly,
                typeof(System.Net.Http.HttpClient).Assembly
            )
            .AddImports(
                "System",
                "System.Linq",
                "System.Collections.Generic",
                "System.Xml.Linq",
                "iText.Kernel.Pdf",
                "iText.Kernel.Geom",
                "PDF"

            );

    /// <summary>
    /// Execute a Roslyn C# script with access to Globals and PDF document.
    /// </summary>
    /// <param name="code">C# script code</param>
    /// <param name="globalsDict">Dictionary of global variables</param>
    /// <param name="pdfDoc">PDF document context</param>
    /// <returns>Result of script execution (XElement, ExtractedArea, string, etc.)</returns>
    public static async Task<object?> RunAsync(
        string code,
        Dictionary<string, object> globalsDict,
        iText.Kernel.Pdf.PdfDocument pdfDoc)
    {
        Log.Debug("Running Roslyn Script:\n" + code);
        var globalsInstance = new Globals(globalsDict, pdfDoc);
        try
        {
            var result = await CSharpScript.EvaluateAsync<object>(code, Options, globalsInstance, typeof(Globals));

            // --- THE FIX: UNWRAP ASYNC RESULTS ---
            if (result is Task task)
            {
                await task; // Wait for completion

                // If it's a Task<T>, get the 'Result' property via reflection
                var property = task.GetType().GetProperty("Result");
                return property?.GetValue(task);
            }

            return result;
        }
        catch (CompilationErrorException ex)
        {
            var diagnostics = string.Join(Environment.NewLine, ex.Diagnostics);
            Log.Error($"Script compilation failed:\n{diagnostics}");
            throw;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Script execution failed");
            throw;
        }
    }
}
public sealed class Globals
{
    private static readonly Logger Log = LogManager.GetCurrentClassLogger();
    private readonly iText.Kernel.Pdf.PdfDocument _pdfDoc;
    private readonly Dictionary<string, object> _globals;
    public Globals(Dictionary<string, object> globals, iText.Kernel.Pdf.PdfDocument pdfDoc)
    {
        _globals = globals ?? new Dictionary<string, object>();
        _pdfDoc = pdfDoc;
        Log.Debug($"Roslyn Globals initialized with keys: {string.Join(", ", _globals.Keys)}");
    }
    // ---------- HELP / DISCOVERY ----------
    public string[] Help => GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(m => !m.IsSpecialName)
            .Select(m =>
            {
                var args = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                return $"{m.ReturnType.Name} {m.Name}({args})";
            }).ToArray();
    //----------If ommitFencing=true, the labeling of scraped area is ommited  
    public ExtractedArea ScrapePDF(float x, float scanBelowY, float width, float line2LineGap, bool ommitFencing = false, char[] trimChars = null)
    {
        var strategy = new StopOnLargeGapStrategy(
            x,
            scanBelowY,
            width,
            line2LineGap);



        var parser = new iText.Kernel.Pdf.Canvas.Parser.PdfCanvasProcessor(strategy);

        try
        {
            parser.ProcessPageContent(_pdfDoc.GetPage(1));

        }
        catch (Exception ex)
        {
            Log.Warn($"PDF extraction warning: {ex.Message}");
        }

        // 1. Get the raw text into a local variable
        string textValue = strategy.GetResultantText() ?? string.Empty;

        // 2. Perform the trim on the local variable
        if (trimChars != null && trimChars.Length > 0)
        {
            textValue = textValue.Trim(trimChars);
        }
        else
        {
            textValue = textValue.Trim(); // Standard whitespace trim
        }

        // 3. Create the area with the ALREADY TRIMMED text
        var area = new ExtractedArea("ScrapePDF", textValue, strategy.GetCollectedTextBounds());

        // 4. Register the area
        if (_globals.TryGetValue("__extractedAreas", out var listObj) && listObj is List<ExtractedArea> list)
        {
            if (!ommitFencing) list.Add(area);
        }

        return area;
    }
    //-----------------------------------------------
    public XElement Split(ExtractedArea area, IEnumerable<string> columns, char delimiter = ',')
    {
        if (area == null)
            throw new ArgumentNullException(nameof(area));

        if (!_globals.TryGetValue("__currentElement", out var elObj) ||
            elObj is not XElement element)
        {
            throw new InvalidOperationException(
                "Split requires __currentElement to be set.");
        }

        var parts = area.Value
            .Split(delimiter, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .ToList();

        // Remove any existing attributes that match target columns
        foreach (var col in columns)
            element.Attribute(col)?.Remove();

        // Apply attributes directly to the current element
        foreach (var (value, column) in parts.Zip(columns))
        {
            element.SetAttributeValue(column, value);
        }

        return element;
    }

    /// <summary>
    /// Splits multiline text from an <see cref="ExtractedArea"/> into a structured collection of XML elements based on defined columns.
    /// </summary>
    /// <remarks>
    /// This method relies on the <c>__currentElement</c> being present in the <c>_globals</c> dictionary. 
    /// It clears all existing children of that element and populates it with new <c>&lt;line&gt;</c> nodes.
    /// </remarks>
    /// <param name="area">The source area containing the raw string value to be parsed.</param>
    /// <param name="columns">An enumerable of column names to be applied as attributes to each generated line.</param>
    /// <param name="columnDelimiter">The character used to separate columns within a single line. Defaults to a tab (<c>\t</c>).</param>
    /// <returns>The updated <see cref="XElement"/> containing the newly created line nodes.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="area"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when <c>__currentElement</c> is missing from <c>_globals</c> or is not an <see cref="XElement"/>.</exception>
    public XElement SplitLinesToColumns(ExtractedArea area, IEnumerable<string> columns, char columnDelimiter = '\t')
    {
        if (area == null) throw new ArgumentNullException(nameof(area));
        if (!_globals.TryGetValue("__currentElement", out var elObj) || elObj is not XElement element) throw new InvalidOperationException("SplitLinesToColumns requires __currentElement to be set.");
        var lines = area.Value?.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length > 0).ToList() ?? new List<string>();
        element.RemoveNodes(); // clear existing children
        foreach (var line in lines)
        {
            var parts = line.Split(columnDelimiter, StringSplitOptions.None).Select(p => p.Trim()).ToList();
            var loop = new XElement("line");
            foreach (var (column, index) in columns.Select((c, i) => (c, i)))
            {
                string value = index < parts.Count ? parts[index] : string.Empty;
                loop.SetAttributeValue(column, value);
            }
            element.Add(loop);
        }
        return element;
    }
    public XElement SplitToElements(ExtractedArea area, IEnumerable<string> newSiblings, char valueDelimiter = '\t')
    {
        if (area == null)
            throw new ArgumentNullException(nameof(area));

        if (!_globals.TryGetValue("__currentElement", out var elObj) ||
            elObj is not XElement element)
            throw new InvalidOperationException("SplitToElements requires __currentElement to be set.");

        var values = area.Value?
            .Split(valueDelimiter, StringSplitOptions.RemoveEmptyEntries)
            .Select(v => v.Trim())
            .ToList()
            ?? new List<string>();

        // Build a NEW element to return
        var container = new XElement(element.Name);

        foreach (var (name, index) in newSiblings.Select((n, i) => (n, i)))
        {
            string value = index < values.Count ? values[index] : "";
            container.Add(new XElement(name, value));
        }

        return container;
    }
    public object? Get(string key) => _globals.TryGetValue(key, out var val) ? val : null;
    public void Set(string key, object value) => _globals[key] = value;

    public async Task<string> GetNextSequence(string sequenceName = "EDI",int padLength= 30,char padChar='0')
    {
        // Using a timeout is critical for EDI workflows to prevent hanging
        using (var client = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(15) })
        {
            string baseUrl = Environment.GetEnvironmentVariable("PDFX_API_URL")?.TrimEnd('/');

            if (string.IsNullOrEmpty(baseUrl))
                throw new Exception("Environment variable 'PDFX_API_URL' is not set.");

            var url = $"{baseUrl}/api/Documents/next-sequence/{sequenceName}";

            // The 'await' here ensures we get the actual response, not a Task object
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                if (long.TryParse(content, out long sequenceValue))
                {
                    // Pad to 30 characters with leading zeros
                    return sequenceValue.ToString().PadLeft(padLength, padChar);
                }

                throw new Exception($"API returned invalid sequence format: {content}");
            }

            throw new Exception($"Failed to fetch sequence. Status: {response.StatusCode}");
        }
    }

    public string XPath(string expression)
    {
        // 1. Retrieve the current XML context from your globals dictionary
        if (!_globals.TryGetValue("__currentElement", out var elObj) || elObj is not XElement element)
        {
            Log.Warn("XPath helper called but '__currentElement' is not found in Globals.");
            return string.Empty;
        }

        try
        {
            // 2. Evaluate the expression against the element
            // We use XPathEvaluate because it handles both specific nodes and primitive values (strings/counts)
            var result = element.XPathEvaluate(expression);

            if (result is IEnumerable<object> list)
            {
                var first = list.FirstOrDefault();

                return first switch
                {
                    XAttribute attr => attr.Value,
                    XElement node => node.Value,
                    XText text => text.Value,
                    _ => first?.ToString() ?? string.Empty
                };
            }

            return result?.ToString() ?? string.Empty;
        }
        catch (Exception ex)
        {
            Log.Error($"XPath evaluation failed for expression: {expression}. Error: {ex.Message}");
            return string.Empty;
        }
    }


    public string GetDateTime(string format = "yyyy-MM-dd HH:mm:ss")
    {
        try
        {
            return DateTime.Now.ToString(format);
        }
        catch (FormatException ex)
        {
            Log.Error($"Invalid date format specifier: {format}. Error: {ex.Message}");
            return DateTime.Now.ToString(); // Fallback to default system format
        }
    }

    // ---------- TEST ----------
    public int Test() => 1;
}