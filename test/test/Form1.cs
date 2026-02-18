using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Linq;
using System.Xml.XPath;
using iText.Kernel.XMP.Impl.XPath;
using Microsoft.Web.WebView2.Core;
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


		public Form1() {
			InitializeComponent();


			statusComboBox.TextChanged += (s, e) =>
		toolTip1.SetToolTip(statusComboBox, statusComboBox.Text);

			statusComboBox.SelectedIndexChanged += (s, e) =>
				toolTip1.SetToolTip(statusComboBox, statusComboBox.Text);

			statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;



			lblXmlTemplateFolder.Text = Properties.Settings.Default.LastSelectedFolder ?? "No folder selected";
			lblXmlTemplate.Text = Properties.Settings.Default.LastSelectedFile ?? "No file ????";

			if (File.Exists(mapPath)) {
				ShowMapInput(File.ReadAllText(mapPath));
			} else {
				MessageBox.Show($"@Form1:*****Map file does not exist: {mapPath}");
				return;
			}


			string x = pdfPath;
			showPdfIn(pdfPath);
			var assembly = Assembly.GetAssembly(typeof(SpatialPdfParser.XmlMapProcessor));
			this.Text = $"Spatial PDF Parser Test App - v{assembly.FullName}";
		}
		private void btnXmlTemplateClick(object sender, EventArgs e) {



		}
		private void lblXmlTemplateFolder_Click(object sender, EventArgs e) {
			using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
				// Start from the last saved folder, or fall back to MyDocuments
				dialog.SelectedPath = "D:\\REPOS\\apeiris\\BLAZOR\\PdfToXml\\PdfToXml.Api\\Uploads\\1ff7f31b61de45658b0eca05b87cefa5" ??
									  Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

				if (dialog.ShowDialog() == DialogResult.OK) {
					string selectedFolder = dialog.SelectedPath;
					// Save the new folder into settings
					Properties.Settings.Default.LastSelectedFolder = selectedFolder;
					Properties.Settings.Default.Save();
				}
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
			await wvXmlMapIn.EnsureCoreWebView2Async(null);
			wvXmlMapIn.CoreWebView2.NavigateToString(htmlContent("Spatial Map Xml", System.Web.HttpUtility.HtmlEncode(content)));
		}
		private async void ShowMapOutput(string content) {
			await wvXmlOut.EnsureCoreWebView2Async(null);
			wvXmlOut.CoreWebView2.NavigateToString(htmlContent("Processed Spatial Map Xml", System.Web.HttpUtility.HtmlEncode(content)));
		}
		private async void showPdfIn(string pdfPath) {
			this.Cursor = Cursors.WaitCursor; // Simplified cursor setting
			try {
				if (wvPdfIn.CoreWebView2 == null) {
					await wvPdfIn.EnsureCoreWebView2Async(null);
				}
				if (!File.Exists(pdfPath)) {
					MessageBox.Show($"PDF file does not exist: {pdfPath}");
					return;
				}
				string d = Path.GetDirectoryName(pdfPath);
				wvPdfIn.CoreWebView2.SetVirtualHostNameToFolderMapping("localContents", d, CoreWebView2HostResourceAccessKind.Allow);
				string f = pdfPath;
				var tcs = new TaskCompletionSource<bool>();         // Create a task that completes when the browser is done loading
				EventHandler<CoreWebView2NavigationCompletedEventArgs> handler = null;
				handler = (s, e) => {
					wvPdfIn.NavigationCompleted -= handler;
					tcs.TrySetResult(e.IsSuccess);
				};
				wvPdfIn.NavigationCompleted += handler;
				wvPdfIn.CoreWebView2.Navigate($"https://localContents/{Path.GetFileName(pdfPath)}");
				await tcs.Task;
			} catch (Exception ex) {
				MessageBox.Show($"Error displaying PDF: {ex.Message}");
			}
			finally {
				this.Cursor = Cursors.Default;
			}
		}
		string mapPath { get { return Path.Combine(Properties.Settings.Default.LastSelectedFolder, Properties.Settings.Default.LastSelectedFile); } }
		string pdfPath { get { XDocument xd = XDocument.Load(mapPath); return xd.XPathSelectElement("//pdfMap")?.Attribute("pdfSource")?.Value ?? throw new Exception($"Could not extract path to Map defintion :({mapPath})"); } }
		private async void btnParseClick(object sender, EventArgs e) {
			Cursor.Current = Cursors.WaitCursor;
			btnParse.Enabled = false;

			try {
				statusComboBox.Items.Add("Starting parsing...");
				statusComboBox.SelectedIndex = statusComboBox.Items.Count - 1;

				if (!File.Exists(mapPath)) {
					MessageBox.Show(
						$"Map file does not exist: {mapPath}\nFolder={Properties.Settings.Default.LastSelectedFolder}");
					return;
				}

				xm = new XmlMapProcessor();

				progressBar1.Minimum = 0;
				progressBar1.Maximum = 100;
				progressBar1.Value = 0;

				var progress = new Progress<(int percent, string message,XmlMapProcessor.enmLevelReturns)>(p => {
					progressBar1.Value = Math.Clamp(p.percent, 0, 100);

					statusComboBox.Items.Add(p.message);
					statusComboBox.SelectedIndex = statusComboBox.Items.Count - 1;
				});

				XElement xe = await xm.ProcessPdfAndMapAsync(
					mapPath,
					Path.GetDirectoryName(mapPath)!,	progress);

				ShowMapOutput(xe.ToString());
			} catch (Exception ex) {
				MessageBox.Show($"Error during parsing: {ex.Message}");
			}
			finally {
				btnParse.Enabled = true;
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

	
	}
}