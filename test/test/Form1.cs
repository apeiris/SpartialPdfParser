using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Linq;
using System.Xml.XPath;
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
		string mapFullPath { get { return Path.Combine(Properties.Settings.Default.LastSelectedFolder, Properties.Settings.Default.LastSelectedFile); } }
		string pdfFileName { get { XDocument xd = XDocument.Load(mapFullPath); return xd.XPathSelectElement("//pdfMap")?.Attribute("pdfSource")?.Value ?? throw new Exception($"Could not extract path to Map defintion :({mapFullPath})"); } }

		private void ShowXml(string xmlPath) {
			ShowMapInput(File.ReadAllText(xmlPath));
		}
		public Form1() {
			InitializeComponent();
			statusComboBox.TextChanged += (s, e) => toolTip1.SetToolTip(statusComboBox, statusComboBox.Text);
			statusComboBox.SelectedIndexChanged += (s, e) => toolTip1.SetToolTip(statusComboBox, statusComboBox.Text);
			statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			lblXmlTemplateFolder.Text = Properties.Settings.Default.LastSelectedFolder ?? Directory.GetCurrentDirectory();
			lblXmlTemplate.Text = Properties.Settings.Default.LastSelectedFile ?? "No file ????";
			if (File.Exists(mapFullPath)) {
				ShowMapInput(File.ReadAllText(mapFullPath));
			} else {
				MessageBox.Show($"@Form1:*****Map file does not exist: {mapFullPath}");
				return;
			}
			string pdfFullPath = Path.Combine(Path.GetDirectoryName(mapFullPath)!, pdfFileName);
			showPDF(pdfFullPath,wvPdfIn);
			var assembly = Assembly.GetAssembly(typeof(SpatialPdfParser.XmlMapProcessor));
			this.Text = $"Spatial PDF Parser Test App - v{assembly.FullName}";
			LoadXmlFileWithHighlighting(mapFullPath);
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
				LoadXmlFileWithHighlighting(mapFullPath);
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
		private async void showPDF(string pdfPath,WebView2 wv) {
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
				statusComboBox.Items.Add("Starting parsing...");
				statusComboBox.SelectedIndex = statusComboBox.Items.Count - 1;
				if (!File.Exists(mapFullPath)) {
					MessageBox.Show(
						$"Map file does not exist: {mapFullPath}\nFolder={Properties.Settings.Default.LastSelectedFolder}");
					return;
				}
				xm = new XmlMapProcessor();
				progressBar1.Minimum = 0;
				progressBar1.Maximum = 100;
				progressBar1.Value = 0;
				var progress = new Progress<(int percent, string message, XmlMapProcessor.enmLevelReturns)>(p => {
					progressBar1.Value = Math.Clamp(p.percent, 0, 100);
					statusComboBox.Items.Add(p.message);
					statusComboBox.SelectedIndex = statusComboBox.Items.Count - 1;
				});

				XElement xe = await xm.ProcessPdfAndMapAsync(
					mapFullPath,
					Path.GetDirectoryName(mapFullPath)!, progress);
				ShowMapOutput(xe.ToString());
			} catch (Exception ex) {
				MessageBox.Show($"Error during parsing: {ex.Message}");
			}
			finally {
				btnParse.Enabled = true;
				if(chkShowFencing.Checked) {
					showPDF(Path.Combine(Path.GetDirectoryName(mapFullPath), "pdfOut.pdf"), wvPdfIn);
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
		}
		private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e) {
			int savedDistance = Properties.Settings.Default.splitContainer1_Y;
			if (savedDistance > 0 &&
				savedDistance < splitContainer1.SplitterDistance) {
				splitContainer1.SplitterDistance = savedDistance;
			}

		}

		private void statusComboBox_SelectedIndexChanged(object sender, EventArgs e) {
			toolTip1.SetToolTip(statusComboBox, statusComboBox.Text);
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

			try {
				// 1. Clear everything first to avoid stale state
				scMapXml.ClearAll();
				scMapXml.StyleClearAll();

				// 2. Load text early
				string content = File.ReadAllText(xmlFilePath);
				scMapXml.Text = content;

				// 3. Set lexer by string (Lexilla style)
				scMapXml.LexerLanguage = "xml";  // or try "html" if "xml" fails – same lexer underneath

				// 4. XML-specific lexer properties (important for activation in some setups)
				scMapXml.SetProperty("lexer.xml.allow.asp", "0");     // Disable script mixing if not needed
				scMapXml.SetProperty("fold", "1");
				scMapXml.SetProperty("fold.html", "1");               // folding uses html prop even for XML
				scMapXml.SetProperty("fold.comment", "1");
				scMapXml.SetProperty("fold.preprocessor", "1");

				scMapXml.Styles[Style.Xml.Default].ForeColor = Color.Black;
				// 5. Reset and set base style
				scMapXml.StyleResetDefault();
				scMapXml.Styles[Style.Default].ForeColor = Color.Black;
				scMapXml.Styles[Style.Default].BackColor = Color.White;  // or dark: Color.FromArgb(30,30,30)
				scMapXml.Styles[Style.Default].Font = "Consolas";       // nicer font, optional
				scMapXml.Styles[Style.Default].Size = 14;       // nicer font, optional

				// 6. Apply colors using NUMERIC style IDs for XML/HTML lexer (standard in Scintilla 5+)
				// Tag / element names
				scMapXml.Styles[1].ForeColor = Color.Blue;
				scMapXml.Styles[1].Bold = true;

				// Unknown tag
				scMapXml.Styles[2].ForeColor = Color.DarkRed;

				// Attribute names
				scMapXml.Styles[3].ForeColor = Color.Red;
				scMapXml.Styles[3].Bold = true;

				// Unknown attribute
				scMapXml.Styles[4].ForeColor = Color.OrangeRed;

				// Strings (both " and ')
				scMapXml.Styles[5].ForeColor = Color.Blue;   // double-quoted
				scMapXml.Styles[6].ForeColor = Color.Brown;   // single-quoted
				scMapXml.Styles[6].Bold = true;


				// Comments
				scMapXml.Styles[7].ForeColor = Color.Green;

				// Entities &amp;
				scMapXml.Styles[8].ForeColor = Color.Purple;

				// CDATA
				scMapXml.Styles[9].ForeColor = Color.Gray;

				// Processing instructions <? ?>
				scMapXml.Styles[10].ForeColor = Color.DarkMagenta;

				// Punctuation / tag ends
				scMapXml.Styles[11].ForeColor = Color.Blue;

				// 7. UI extras
				scMapXml.CaretLineVisible = true;
				scMapXml.CaretLineBackColor = Color.LightYellow;
				scMapXml.Margins[0].Type = MarginType.Number;
				scMapXml.Margins[0].Width = 40;
				scMapXml.AutomaticFold = (AutomaticFold)(AutomaticFold.Show | AutomaticFold.Click | AutomaticFold.Change);

				// 8. Force full lex + style refresh (critical step!)
				scMapXml.Colorize(0, -1);

				// Optional: If still nothing, try re-setting lexer after colourise
				// scMapXml.LexerLanguage = "xml";
				// scMapXml.Colourise(0, -1);
			} catch (Exception ex) {
				MessageBox.Show("Load failed: " + ex.Message + "\n" + ex.StackTrace);
			}
		}
		private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e) {
			var t = (TabControl)sender;

			switch (t.SelectedTab.Name.ToUpper()) {
			
				case "MAIN":		
					LoadXmlFileWithHighlighting(mapFullPath);
					break;
				case "PDFFENCED":
					string pdfoutFullPath = Path.Combine(Path.GetDirectoryName(mapFullPath), "pdfOut.pdf");
					showPDF(pdfoutFullPath, wvPdfOut);
					break;

			}
		}

		private void btnSaveXml_Click(object sender, EventArgs e) {
			System.IO.File.WriteAllText(mapFullPath, scMapXml.Text);
		
			ShowXml(mapFullPath);
			//MessageBox.Show("XML map saved successfully.");
			if(chkParseOnSave.Checked ) { btnParseClick(btnParse,null); }; 
		}

	
	}
}