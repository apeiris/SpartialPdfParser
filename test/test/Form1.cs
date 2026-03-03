using System.Data;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.CodeAnalysis;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using ScintillaNET;
using SpatialPdfParser;
namespace test {
	public partial class Form1 : Form {
		XmlMapProcessor _xm = null;
		bool _pdfShown = false;
		ToolTip toolTip1 = new ToolTip { AutoPopDelay = 300, InitialDelay = 300, ReshowDelay = 100, ShowAlways = true };
		string MapFullPath { get { return Path.Combine(Properties.Settings.Default.LastSelectedFolder, Properties.Settings.Default.LastSelectedFile); } set { } }
		string PdfFileName() { XDocument xd = XDocument.Load(MapFullPath); return xd.XPathSelectElement("//pdfMap")?.Attribute("pdfSource")?.Value; }
		private void ShowXml(string xmlPath) { ShowMapInput(File.ReadAllText(xmlPath)); }
		public Form1() {
			InitializeComponent();
			cmbStatus.TextChanged += (s, e) => toolTip1.SetToolTip(cmbStatus, cmbStatus.Text);
			cmbStatus.SelectedIndexChanged += (s, e) => toolTip1.SetToolTip(cmbStatus, cmbStatus.Text);
			cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
			lblXmlTemplateFolder.Text = Properties.Settings.Default.LastSelectedFolder ?? Directory.GetCurrentDirectory();
			lblXmlTemplate.Text = Properties.Settings.Default.LastSelectedFile ?? "No file ????";
			if (File.Exists(MapFullPath)) {
				ShowMapInput(File.ReadAllText(MapFullPath));
			} else {
				MessageBox.Show($"@Form1:*****Map file does not exist: {MapFullPath}");
				return;
			}
			var assembly = Assembly.GetAssembly(typeof(SpatialPdfParser.XmlMapProcessor));
			this.Text = $"Spatial PDF Parser Test App - v{assembly.FullName}";
			_xm = new XmlMapProcessor();
			this.Load += Form1_Load1;
			dataGridView1.AllowUserToAddRows = false;
			dataGridView1.AllowUserToDeleteRows = false;
			dataGridView1.ReadOnly = true;
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
		}
		private async void Form1_Load1(object? sender, EventArgs e) {
			var methods = await _xm.GetScriptHelpAsync(null);
			cmbScriptingMethods.Items.AddRange(methods);
			cmbScriptingMethods.SelectedIndex = 0;
			LoadXmlFileWithHighlighting(MapFullPath);
		}
		private void lblXmlTemplateFolder_Click(object sender, EventArgs e) {
			using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
				dialog.ShowDialog();
				var x = Properties.Settings.Default.LastSelectedFolder ?? Directory.GetCurrentDirectory();
				string selectedFolder = dialog.SelectedPath;
				Properties.Settings.Default.LastSelectedFolder = selectedFolder;
				Properties.Settings.Default.Save();
			}
		}
		private void lblXmlTemplate_Click(object sender, EventArgs e) {
			using (OpenFileDialog dialog = new OpenFileDialog()) {
				dialog.Title = "Select a file";
				dialog.InitialDirectory = Properties.Settings.Default.LastSelectedFolder ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
				dialog.Filter = "Xml files (*.xml)|*.xml"; // or limit to e.g. "Text files (*.txt)|*.txt"
				if (dialog.ShowDialog() == DialogResult.OK) {
					lblXmlTemplate.Text = Path.GetFileName(dialog.FileName);
					Properties.Settings.Default.LastSelectedFile = lblXmlTemplate.Text;
					Properties.Settings.Default.Save();
				}

				LoadXmlFileWithHighlighting(MapFullPath);
				string pdfFullfileName = Path.Combine(Path.GetDirectoryName(MapFullPath), PdfFileName());
				ShowPdf(pdfFullfileName, wvPdfIn);
			}
		}
		private string htmlContent(string title, string preText) {// preText = preformatted Text with <pre> tag
			return ($@"
            <html>
            <head>
                <style>
                    body {{ font-family: monospace; background-color: #f5f5f5; padding: 20px; }}
                    pre {{ padding: 10px; border: 1px solid #ccc; overflow: auto; }}
                </style>
            </head>
            <body>
                <h2>{title} </h2>
                <pre>{preText}</pre>
            </body>
            </html>");
		}
		private async void ShowMapInput(string content) {
			if (scMapXml.IsHandleCreated) {
				scMapXml.Text = content;
				scMapXml.Colorize(0, -1);          // re-apply syntax highlighting
				scMapXml.GotoPosition(0);          //  scroll to top
			}
		}
		private async void ShowMapOutput(string content) {
			await wvXmlOut.EnsureCoreWebView2Async(null);
			wvXmlOut.CoreWebView2.NavigateToString(htmlContent("Processed Spatial Map Xml", System.Web.HttpUtility.HtmlEncode(content)));
		}
		private async void ShowPdf(string pdfPath, WebView2 wv) {
			this.Cursor = Cursors.WaitCursor; // Simplified cursor setting
			try {
				if (wv.CoreWebView2 == null) {
					await wv.EnsureCoreWebView2Async(null);
				}
				if (!File.Exists(pdfPath)) {
					MessageBox.Show($"PDF file does not exist: {pdfPath}");
					return;
				}
				string d = Path.GetDirectoryName(pdfPath);
				wv.CoreWebView2.SetVirtualHostNameToFolderMapping("localContents", d, CoreWebView2HostResourceAccessKind.Allow);
				string f = pdfPath;
				var tcs = new TaskCompletionSource<bool>();         // Create a task that completes when the browser is done loading
				EventHandler<CoreWebView2NavigationCompletedEventArgs> handler = null;
				handler = (s, e) => {
					wv.NavigationCompleted -= handler;
					tcs.TrySetResult(e.IsSuccess);
				};
				wv.NavigationCompleted += handler;
				wv.CoreWebView2.Navigate($"https://localContents/{Path.GetFileName(pdfPath)}");
				await tcs.Task;
				_pdfShown = tcs.Task.Result;

			} catch (Exception ex) {
				MessageBox.Show($"Error displaying PDF: {ex.Message}");
			}
			finally {
				this.Cursor = Cursors.Default;
			}
		}
		private async void btnParseClick(object sender, EventArgs e) {
			Cursor.Current = Cursors.WaitCursor;
			btnParse.Enabled = false;
			try {
				cmbStatus.Items.Add("Starting parsing...");
				cmbStatus.SelectedIndex = cmbStatus.Items.Count - 1;
				if (!File.Exists(MapFullPath)) {
					MessageBox.Show($"Map file does not exist: {MapFullPath}\nFolder={Properties.Settings.Default.LastSelectedFolder}");
					return;
				}
				progressBar1.Minimum = 0;
				progressBar1.Maximum = 100;
				progressBar1.Value = 0;
				var progress = new Progress<(int percent, string message, XmlMapProcessor.enmLevelReturns)>(p => { progressBar1.Value = Math.Clamp(p.percent, 0, 100); cmbStatus.Items.Add(p.message); cmbStatus.SelectedIndex = cmbStatus.Items.Count - 1; });

				XElement xe = await _xm.ProcessPdfAndMapAsync(MapFullPath, Path.GetDirectoryName(MapFullPath)!, progress);

				XDocument xd = xe.Document;
				string oSting = chkConvertToJson.Checked ? XDocumentToJson(xd) : xe.ToString();

				ShowMapOutput(oSting);
			} catch (Exception ex) {
				MessageBox.Show($"Error during parsing: {ex.Message}");
			}
			finally {
				btnParse.Enabled = true;
				if (chkShowFencing.Checked) {
					ShowPdf(Path.Combine(Path.GetDirectoryName(MapFullPath)!, "pdfOut.pdf"), wvPdfIn);
				}
				Cursor.Current = Cursors.Default;
			}
		}
		private void Form1_Load(object sender, EventArgs e) {
			int savedDistance = Properties.Settings.Default.splitContainer1_Y;
			if (savedDistance > 0 &&
				savedDistance < splitContainer1.Width) {
				splitContainer1.SplitterDistance = savedDistance;
			}
			InitScyntilla(MapFullPath);
		}
		private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e) {
			int savedDistance = Properties.Settings.Default.splitContainer1_Y;
			if (savedDistance > 0 &&
				savedDistance < splitContainer1.SplitterDistance) {
				splitContainer1.SplitterDistance = savedDistance;
			}

		}
		private void statusComboBox_SelectedIndexChanged(object sender, EventArgs e) {
			toolTip1.SetToolTip(cmbStatus, cmbStatus.Text);
		}
		private void LoadXmlFileWithHighlighting(string xmlFilePath) {
			if (!File.Exists(xmlFilePath)) {
				MessageBox.Show("File not found: " + xmlFilePath);
				return;
			}

			ShowMapInput(File.ReadAllText(xmlFilePath));

		}
		private void InitScyntilla(string xmlFilePath) {
			try {
				MapFullPath = xmlFilePath;
				scMapXml.ClearAll();
				scMapXml.StyleClearAll();
				string content = File.ReadAllText(xmlFilePath);
				scMapXml.Text = content;
				scMapXml.LexerLanguage = "xml";  // or try "html" if "xml" fails – same lexer underneath
				scMapXml.SetProperty("lexer.xml.allow.asp", "0");     // Disable script mixing if not needed
				scMapXml.SetProperty("fold", "1");
				scMapXml.SetProperty("fold.html", "1");               // folding uses html prop even for XML
				scMapXml.SetProperty("fold.comment", "1");
				scMapXml.SetProperty("fold.preprocessor", "1");
				scMapXml.Styles[Style.Xml.Default].ForeColor = Color.Black;
				scMapXml.StyleResetDefault();
				scMapXml.Styles[Style.Default].ForeColor = Color.Black;
				scMapXml.Styles[Style.Default].BackColor = Color.White;  // or dark: Color.FromArgb(30,30,30)
				scMapXml.Styles[Style.Default].Font = "Consolas";       // nicer font, optional
				scMapXml.Styles[Style.Default].Size = 14;       // nicer font, optional
				scMapXml.Styles[1].ForeColor = Color.Blue;
				scMapXml.Styles[1].Bold = true;
				scMapXml.Styles[2].ForeColor = Color.DarkRed;
				scMapXml.Styles[3].ForeColor = Color.Red;
				scMapXml.Styles[3].Bold = true;
				scMapXml.Styles[4].ForeColor = Color.OrangeRed;
				scMapXml.Styles[5].ForeColor = Color.Blue;   // double-quoted
				scMapXml.Styles[6].ForeColor = Color.Brown;   // single-quoted
				scMapXml.Styles[6].Bold = true;
				scMapXml.Styles[7].ForeColor = Color.Green;
				scMapXml.Styles[8].ForeColor = Color.Purple;
				scMapXml.Styles[9].ForeColor = Color.Gray;
				scMapXml.Styles[10].ForeColor = Color.DarkMagenta;
				scMapXml.Styles[11].ForeColor = Color.Blue;
				scMapXml.CaretLineVisible = true;
				scMapXml.CaretLineBackColor = Color.LightYellow;
				scMapXml.Margins[0].Type = MarginType.Number;
				scMapXml.Margins[0].Width = 40;
				scMapXml.AutomaticFold = (AutomaticFold)(AutomaticFold.Show | AutomaticFold.Click | AutomaticFold.Change);
				scMapXml.Colorize(0, -1);
				string pdf = PdfFileName();
				string pdfFullFileName = Path.Combine(Path.GetDirectoryName(MapFullPath), pdf);
				ShowPdf(pdfFullFileName, wvPdfIn);
			} catch (Exception ex) {
				MessageBox.Show("Load failed: " + ex.Message + "\n" + ex.StackTrace);
			}
		}
		private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e) {
			var t = (TabControl)sender;
			switch (t.SelectedTab.Name.ToUpper()) {
				case "MAIN":
					LoadXmlFileWithHighlighting(MapFullPath);
					break;
				case "PDFFENCED":
					string pdfoutFullPath = Path.Combine(Path.GetDirectoryName(MapFullPath), "pdfOut.pdf");
					if (!_pdfShown) ShowPdf(pdfoutFullPath, wvPdfOut);
					break;
				case "TEXTBLOCKS":
					// For simplicity, just re-process the XML to get the latest output
					btnParseClick(btnParse, null);
					break;
			}
		}
		private void btnSaveXml_Click(object sender, EventArgs e) {
			System.IO.File.WriteAllText(MapFullPath, scMapXml.Text);
			ShowXml(MapFullPath);
			//MessageBox.Show("XML map saved successfully.");
			if (chkParseOnSave.Checked) { btnParseClick(btnParse, null); }
			;
		}

		private class LineItem {
			public object LineData { get; set; }   // holds the anonymous { ApproxY, BlockCount, Blocks }
			public string Display { get; set; }
		}
		private void LoadPageBlocksToGrid(XDocument xdoc, int pageNumber) {

			var lines = xdoc.Descendants("Line")
					.Select(line => new {
						ApproxY = (string)line.Attribute("ApproxY"),
						BlockCount = (int)line.Attribute("BlockCount"),
						Blocks = line.Elements("Block")
										.Select(b => new {
											Text = (string)b.Element("Text"),
											X = (string)b.Element("X"),
											Y = (string)b.Element("Y"),
											Width = (string)b.Element("Width"),
											Height = (string)b.Element("Height"),
											FontName = (string)b.Element("FontName"),
											FontSize = (string)b.Element("FontSize")
										})
										.ToList()
					})
					.ToList();

			comboBoxPages.Items.Clear();

			foreach (var line in lines) {
				string display = $"Y ≈ {line.ApproxY} ({line.BlockCount} blocks)";
				comboBoxPages.Items.Add(new LineItem {
					LineData = line,
					Display = display
				});
			}

			comboBoxPages.DisplayMember = "Display";
			comboBoxPages.ValueMember = "LineData";

			if (comboBoxPages.Items.Count > 0)
				comboBoxPages.SelectedIndex = 0;

		}
		private void comboBoxPages_SelectedIndexChanged(object sender, EventArgs e) {
			if (comboBoxPages.SelectedItem is LineItem selectedItem) {
				// Get the actual anonymous object
				var line = selectedItem.LineData;

				// Use reflection or dynamic safely — but since we know the structure:
				dynamic lineData = line;

				var blocks = lineData.Blocks; // now works because lineData is the anonymous type with Blocks

				// Create DataTable
				DataTable dt = new DataTable();
				dt.Columns.Add("Text", typeof(string));
				dt.Columns.Add("X", typeof(string));
				dt.Columns.Add("Y", typeof(string));
				dt.Columns.Add("Width", typeof(string));
				dt.Columns.Add("Height", typeof(string));
				dt.Columns.Add("FontName", typeof(string));
				dt.Columns.Add("FontSize", typeof(string));

				foreach (var block in blocks) {
					dt.Rows.Add(
						(string)block.Text,
						(string)block.X,
						(string)block.Y,
						(string)block.Width,
						(string)block.Height,
						(string)block.FontName,
						(string)block.FontSize
					);
				}

				dataGridView1.DataSource = dt;
				dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
				dataGridView1.Columns["Text"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
		}


		private void LoadXmlToDataGridView(XDocument xdoc) {
			if (xdoc == null || !xdoc.Root?.Elements().Any() == true) {
				MessageBox.Show("XML is empty or invalid.");
				return;
			}

			try {
				// Extract all <Line> elements with their blocks
				var lines = xdoc.Descendants("Line")
					.Select(line => new {
						ApproxY = (string)line.Attribute("ApproxY"),
						BlockCount = (int?)line.Attribute("BlockCount") ?? 0,
						Blocks = line.Elements("Block")
							.Select(b => new {
								Text = (string)b.Element("Text"),
								X = (string)b.Element("X"),
								Y = (string)b.Element("Y"),
								Width = (string)b.Element("Width"),
								Height = (string)b.Element("Height"),
								FontName = (string)b.Element("FontName"),
								FontSize = (string)b.Element("FontSize")
							})
							.ToList()
					})
					.Where(l => l.BlockCount > 0) // skip empty lines
					.ToList();

				// Clear previous data
				comboBoxPages.Items.Clear();
				dataGridView1.DataSource = null;

				// Populate ComboBox
				foreach (var line in lines) {
					string display = $"Y ≈ {line.ApproxY} ({line.BlockCount} blocks)";
					comboBoxPages.Items.Add(new LineItem {
						LineData = line,
						Display = display
					});
				}

				comboBoxPages.DisplayMember = nameof(LineItem.Display);

				if (comboBoxPages.Items.Count > 0) {
					comboBoxPages.SelectedIndex = 0; // auto-select first line
				} else {
					MessageBox.Show("No <Line> elements found in XML.");
				}
			} catch (Exception ex) {
				MessageBox.Show($"Error loading XML:\n{ex.Message}");
			}
		}

		private async void btnGetTextBlocks_Click(object sender, EventArgs e) {
			var textBlocks = new List<XmlMapProcessor.PdfTextBlock>();
			string pdfFullfileName = Path.Combine(Path.GetDirectoryName(MapFullPath)!, PdfFileName());
			using var reader = new iText.Kernel.Pdf.PdfReader(pdfFullfileName);
			using var pdfDoc = new iText.Kernel.Pdf.PdfDocument(reader);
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
			XDocument xDoc = XmlMapProcessor.ToXml(textBlocks, groupByLine: true, lineTolerance: 10);
			var lines = xDoc.Descendants("Line").Select(l => (double)l.Attribute("ApproxY")).Distinct().OrderBy(y => y).ToList();
			comboBoxPages.Items.Clear();
			comboBoxPages.Items.AddRange(lines.Select(y => (object)y).ToArray());
			if (lines.Any()) comboBoxPages.SelectedIndex = 0;

			LoadXmlToDataGridView(xDoc);
		}

		private static JsonNode? ConvertElementToJsonNode(XElement element) {
			var obj = new JsonObject();
			foreach (var attr in element.Attributes()) { obj["@" + attr.Name.LocalName] = attr.Value; }
			var groups = element.Elements().GroupBy(e => e.Name.LocalName).ToDictionary(g => g.Key, g => g.ToList());
			foreach (var group in groups) {
				if (group.Value.Count == 1) {
					var childNode = ConvertElementToJsonNode(group.Value[0]);
					obj[group.Key] = childNode;
				} else {
					var array = new JsonArray();
					foreach (var child in group.Value) array.Add(ConvertElementToJsonNode(child));
					obj[group.Key] = array;
				}
			}
			var textNodes = element.Nodes().OfType<XText>()
								  .Select(t => t.Value.Trim())
								  .Where(t => !string.IsNullOrWhiteSpace(t))
								  .ToList();
			if (textNodes.Any()) {
				obj["#text"] = textNodes.Count == 1 ? textNodes[0] : string.Join(" ", textNodes);
			}
			return obj.Count > 0 ? obj : null;
		}
		public static string XDocumentToJson(XDocument xdoc, bool indented = true) {
			if (xdoc?.Root == null) return "{}";
			var options = new JsonSerializerOptions {
				WriteIndented = indented,
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
			};
			JsonNode? jsonNode = ConvertElementToJsonNode(xdoc.Root);
			return jsonNode?.ToJsonString(options) ?? "{}";
		}
	}
}
