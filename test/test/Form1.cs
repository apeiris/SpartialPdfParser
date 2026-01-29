using SpatialPdfParser;
namespace test {
	public partial class Form1 : Form {
		public Form1() {
			InitializeComponent();
			lblXmlTemplateFolder.Text = Properties.Settings.Default.LastSelectedFolder ?? "No folder selected";
			lblXmlTemplate.Text = Properties.Settings.Default.LastSelectedFile ?? "No file ????";
		}

		private void btnXmlTemplateClick(object sender, EventArgs e) {



		}

		private void lblXmlTemplateFolder_Click(object sender, EventArgs e) {
			using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
				// Start from the last saved folder, or fall back to MyDocuments
				dialog.SelectedPath = Properties.Settings.Default.LastSelectedFolder ??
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

		private void button1_Click(object sender, EventArgs e) {
			XmlMapProcessor xm=new XmlMapProcessor();
			xm.p
			SpatialPdfParser.XmlMapProcessor.ProcessXmlTemplate(
				Properties.Settings.Default.LastSelectedFolder,
				Properties.Settings.Default.LastSelectedFile
			);
		}
	}
}