using System.Data;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.XMP.Impl.XPath;
using Microsoft.CodeAnalysis;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using ScintillaNET;
using SpatialPdfParser;
namespace test {
	public partial class Form1 : Form {
		XmlMapProcessor xm = null;


		ToolTip toolTip1 = new ToolTip {
			AutoPopDelay = 10000,
			InitialDelay = 300,
			ReshowDelay = 100,
			ShowAlways = true
		};
		string MapFullPath { get { return Path.Combine(Properties.Settings.Default.LastSelectedFolder, Properties.Settings.Default.LastSelectedFile); } set { } }
		string PdfFileName() {

			XDocument xd = XDocument.Load(MapFullPath); return xd.XPathSelectElement("//pdfMap")?.Attribute("pdfSource")?.Value;
		}


		private void ShowXml(string xmlPath) {
			ShowMapInput(File.ReadAllText(xmlPath));
		}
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

			xm = new XmlMapProcessor();



			this.Load += Form1_Load1;
		}

		private async void Form1_Load1(object? sender, EventArgs e) {
			var methods = await xm.GetScriptHelpAsync(null);
			cmbScriptingMethods.Items.AddRange(methods);
			cmbScriptingMethods.SelectedIndex = 0;

			LoadXmlFileWithHighlighting(MapFullPath);
		}

		private void lblXmlTemplateFolder_Click(object sender, EventArgs e) {
			using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
				dialog.ShowDialog();
				var x = Properties.Settings.Default.LastSelectedFolder ?? Directory.GetCurrentDirectory();

				string selectedFolder = dialog.SelectedPath;
				// Save the new folder into settings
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

			if (wvXmlMapIn.IsHandleCreated) _ = wvXmlMapIn.Handle;

			await wvXmlMapIn.EnsureCoreWebView2Async(null);
			wvXmlMapIn.CoreWebView2.NavigateToString(htmlContent("Spatial Map Xml", System.Web.HttpUtility.HtmlEncode(content)));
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

				XElement xe = await xm.ProcessPdfAndMapAsync(MapFullPath, Path.GetDirectoryName(MapFullPath)!, progress);
				ShowMapOutput(xe.ToString());
			} catch (Exception ex) {
				MessageBox.Show($"Error during parsing: {ex.Message}");
			}
			finally {
				btnParse.Enabled = true;
				if (chkShowFencing.Checked) {
					ShowPdf(Path.Combine(Path.GetDirectoryName(MapFullPath), "pdfOut.pdf"), wvPdfIn);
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

		private async Task<Document> LoadFileAsync(ILoader loader, string path, CancellationToken cancellationToken) {
			try {
				using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true))
				using (var reader = new StreamReader(file)) {
					var count = 0;
					var buffer = new char[4096];
					while ((count = await reader.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0) {
						// Check for cancellation
						cancellationToken.ThrowIfCancellationRequested();

						// Add the data to the document
						if (!loader.AddData(buffer, count))
							throw new IOException("The data could not be added to the loader.");
					}

					return loader.ConvertToDocument();
				}
			} catch {
				loader.Release();
				throw;
			}
		}
		private void LoadXmlFileWithHighlighting(string xmlFilePath) {
			if (!File.Exists(xmlFilePath)) {
				MessageBox.Show("File not found: " + xmlFilePath);
				return;
			}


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
					ShowPdf(pdfoutFullPath, wvPdfOut);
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

		private void LoadPageBlocksToGrid(XDocument xdoc, int pageNumber) {
			var page = xdoc.Descendants("Page")
						   .FirstOrDefault(p => (int?)p.Attribute("Number") == pageNumber);

			if (page == null) {
				MessageBox.Show($"Page {pageNumber} not found.");
				return;
			}

			var blocks = page.Descendants("Block")
							 .Select(b => new {
								 Text = b.Element("Text")?.Value,
								 X = b.Element("X")?.Value,
								 Y = b.Element("Y")?.Value,
								 Width = b.Element("Width")?.Value,
								 Height = b.Element("Height")?.Value,
								 FontName = b.Element("FontName")?.Value,
								 FontSize = b.Element("FontSize")?.Value
							 })
							 .ToList();

			dataGridView1.DataSource = blocks;
		}

		private void comboBoxPages_SelectedIndexChanged(object sender, EventArgs e) {
			if (comboBoxPages.SelectedItem is int pageNum) {
				LoadPageBlocksToGrid(XDocument.Load("extracted-blocks-grouped.xml"), pageNum);
			}
		}

		private void LoadXmlToDataGridView(XDocument xdoc) {
			if (xdoc == null || !xdoc.Root.Elements().Any()) {
				MessageBox.Show("XML is empty or invalid.");
				return;
			}

			DataTable dt = new DataTable();

			// Option A: Flatten all <Block> elements (most common for your case)
			var allBlocks = xdoc.Descendants("Block")
							   .Select(b => new {
								   Text = b.Element("Text")?.Value,
								   X = b.Element("X")?.Value,
								   Y = b.Element("Y")?.Value,
								   Width = b.Element("Width")?.Value,
								   Height = b.Element("Height")?.Value,
								   Page = b.Parent?.Parent?.Attribute("Number")?.Value,
								   FontName = b.Element("FontName")?.Value,
								   FontSize = b.Element("FontSize")?.Value
							   })
							   .ToList();

			if (!allBlocks.Any()) {
				MessageBox.Show("No <Block> elements found.");
				return;
			}

			// Create columns from first item (or hard-code them)
			var first = allBlocks.First();
			foreach (var prop in first.GetType().GetProperties()) {
				dt.Columns.Add(prop.Name, typeof(string));
			}

			// Add rows

			
			foreach (var item in allBlocks) {
				dt.Rows.Add(
					item.Text,
					item.X,
					item.Y,
					item.Width,
					item.Height,
					item.Page,
					item.FontName,
					item.FontSize
				);
			}

			// Bind to DataGridView
			dataGridView1.DataSource = dt;

			// Optional: auto-size columns
			dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
		}

		private async void btnGetTextBlocks_Click(object sender, EventArgs e) {

			var blocks = new List<XmlMapProcessor.PdfTextBlock>();

			string pdfFullfileName = Path.Combine(Path.GetDirectoryName(MapFullPath)!, PdfFileName());

			using var reader = new iText.Kernel.Pdf.PdfReader(pdfFullfileName);
			using var pdfDoc = new iText.Kernel.Pdf.PdfDocument(reader);

			// Get number of pages once — from the existing document
			int totalPages = pdfDoc.GetNumberOfPages();

			for (int pageNum = 1; pageNum <= totalPages; pageNum++) {
				var page = pdfDoc.GetPage(pageNum);
				var listener = new XmlMapProcessor.CustomTextListener();

				iText.Kernel.Pdf.Canvas.Parser.PdfTextExtractor.GetTextFromPage(page, listener);

				foreach (var chunk in listener.Chunks) {

					blocks.Add(new XmlMapProcessor.PdfTextBlock {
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
			XDocument x = XmlMapProcessor.ToXml(blocks, groupByLine: true, lineTolerance: 10);

		
			LoadXmlToDataGridView(x);
		
		


		}




	
	}
}