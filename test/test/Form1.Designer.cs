namespace test
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			wvXmlMapIn = new Microsoft.Web.WebView2.WinForms.WebView2();
			tableLayoutPanel1 = new TableLayoutPanel();
			splitContainer2 = new SplitContainer();
			wvPdfIn = new Microsoft.Web.WebView2.WinForms.WebView2();
			splitContainer1 = new SplitContainer();
			wvXmlOut = new Microsoft.Web.WebView2.WinForms.WebView2();
			tableLayoutPanel2 = new TableLayoutPanel();
			lblXmlTemplateFolder = new Label();
			lblXmlTemplate = new Label();
			label1 = new Label();
			statusComboBox = new ComboBox();
			btnParse = new Button();
			progressBar1 = new ProgressBar();
			tabControl1 = new TabControl();
			tabPage1 = new TabPage();
			EditMap = new TabPage();
			tableLayoutPanel3 = new TableLayoutPanel();
			scMapXml = new ScintillaNET.Scintilla();
			tableLayoutPanel4 = new TableLayoutPanel();
			btnSaveXml = new Button();
			((System.ComponentModel.ISupportInitialize)wvXmlMapIn).BeginInit();
			tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
			splitContainer2.Panel1.SuspendLayout();
			splitContainer2.Panel2.SuspendLayout();
			splitContainer2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)wvPdfIn).BeginInit();
			((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
			splitContainer1.Panel1.SuspendLayout();
			splitContainer1.Panel2.SuspendLayout();
			splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)wvXmlOut).BeginInit();
			tableLayoutPanel2.SuspendLayout();
			tabControl1.SuspendLayout();
			tabPage1.SuspendLayout();
			EditMap.SuspendLayout();
			tableLayoutPanel3.SuspendLayout();
			tableLayoutPanel4.SuspendLayout();
			SuspendLayout();
			// 
			// wvXmlMapIn
			// 
			wvXmlMapIn.AllowExternalDrop = true;
			wvXmlMapIn.CreationProperties = null;
			wvXmlMapIn.DefaultBackgroundColor = Color.White;
			wvXmlMapIn.Dock = DockStyle.Fill;
			wvXmlMapIn.Location = new Point(0, 0);
			wvXmlMapIn.Name = "wvXmlMapIn";
			wvXmlMapIn.Size = new Size(1568, 423);
			wvXmlMapIn.TabIndex = 0;
			wvXmlMapIn.ZoomFactor = 1D;
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 1;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.3211021F));
			tableLayoutPanel1.Controls.Add(splitContainer2, 0, 0);
			tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 3);
			tableLayoutPanel1.Controls.Add(progressBar1, 0, 2);
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Location = new Point(3, 3);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 4;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 60.114502F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 39.885498F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			tableLayoutPanel1.Size = new Size(2330, 924);
			tableLayoutPanel1.TabIndex = 1;
			// 
			// splitContainer2
			// 
			splitContainer2.Dock = DockStyle.Fill;
			splitContainer2.Location = new Point(3, 3);
			splitContainer2.Name = "splitContainer2";
			// 
			// splitContainer2.Panel1
			// 
			splitContainer2.Panel1.Controls.Add(wvPdfIn);
			// 
			// splitContainer2.Panel2
			// 
			splitContainer2.Panel2.Controls.Add(splitContainer1);
			tableLayoutPanel1.SetRowSpan(splitContainer2, 2);
			splitContainer2.Size = new Size(2324, 819);
			splitContainer2.SplitterDistance = 752;
			splitContainer2.TabIndex = 3;
			// 
			// wvPdfIn
			// 
			wvPdfIn.AllowExternalDrop = true;
			wvPdfIn.CreationProperties = null;
			wvPdfIn.DefaultBackgroundColor = Color.White;
			wvPdfIn.Dock = DockStyle.Fill;
			wvPdfIn.Location = new Point(0, 0);
			wvPdfIn.Name = "wvPdfIn";
			wvPdfIn.Size = new Size(752, 819);
			wvPdfIn.TabIndex = 1;
			wvPdfIn.ZoomFactor = 1D;
			// 
			// splitContainer1
			// 
			splitContainer1.Dock = DockStyle.Fill;
			splitContainer1.Location = new Point(0, 0);
			splitContainer1.Name = "splitContainer1";
			splitContainer1.Orientation = Orientation.Horizontal;
			// 
			// splitContainer1.Panel1
			// 
			splitContainer1.Panel1.Controls.Add(wvXmlMapIn);
			// 
			// splitContainer1.Panel2
			// 
			splitContainer1.Panel2.Controls.Add(wvXmlOut);
			splitContainer1.Size = new Size(1568, 819);
			splitContainer1.SplitterDistance = 423;
			splitContainer1.TabIndex = 1;
			splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
			// 
			// wvXmlOut
			// 
			wvXmlOut.AllowExternalDrop = true;
			wvXmlOut.CreationProperties = null;
			wvXmlOut.DefaultBackgroundColor = Color.White;
			wvXmlOut.Dock = DockStyle.Fill;
			wvXmlOut.Location = new Point(0, 0);
			wvXmlOut.Name = "wvXmlOut";
			wvXmlOut.Size = new Size(1568, 392);
			wvXmlOut.TabIndex = 2;
			wvXmlOut.ZoomFactor = 1D;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.ColumnCount = 5;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56.79475F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43.20525F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 322F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1033F));
			tableLayoutPanel2.Controls.Add(lblXmlTemplateFolder, 0, 0);
			tableLayoutPanel2.Controls.Add(lblXmlTemplate, 1, 0);
			tableLayoutPanel2.Controls.Add(label1, 2, 0);
			tableLayoutPanel2.Controls.Add(statusComboBox, 4, 0);
			tableLayoutPanel2.Controls.Add(btnParse, 3, 0);
			tableLayoutPanel2.Dock = DockStyle.Fill;
			tableLayoutPanel2.Location = new Point(3, 873);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 1;
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			tableLayoutPanel2.Size = new Size(2324, 48);
			tableLayoutPanel2.TabIndex = 2;
			// 
			// lblXmlTemplateFolder
			// 
			lblXmlTemplateFolder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			lblXmlTemplateFolder.AutoSize = true;
			lblXmlTemplateFolder.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
			lblXmlTemplateFolder.ForeColor = Color.FromArgb(192, 64, 0);
			lblXmlTemplateFolder.Location = new Point(3, 0);
			lblXmlTemplateFolder.Name = "lblXmlTemplateFolder";
			lblXmlTemplateFolder.Size = new Size(486, 48);
			lblXmlTemplateFolder.TabIndex = 3;
			lblXmlTemplateFolder.Text = "Xml Template folder";
			lblXmlTemplateFolder.TextAlign = ContentAlignment.MiddleLeft;
			lblXmlTemplateFolder.Click += lblXmlTemplateFolder_Click;
			// 
			// lblXmlTemplate
			// 
			lblXmlTemplate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			lblXmlTemplate.AutoSize = true;
			lblXmlTemplate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
			lblXmlTemplate.ForeColor = Color.FromArgb(192, 64, 0);
			lblXmlTemplate.Location = new Point(495, 0);
			lblXmlTemplate.Name = "lblXmlTemplate";
			lblXmlTemplate.Size = new Size(51, 48);
			lblXmlTemplate.TabIndex = 2;
			lblXmlTemplate.Text = "label1";
			lblXmlTemplate.TextAlign = ContentAlignment.MiddleLeft;
			lblXmlTemplate.Click += lblXmlTemplate_Click;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Left;
			label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(869, 13);
			label1.Name = "label1";
			label1.Size = new Size(298, 22);
			label1.TabIndex = 4;
			label1.Text = "<- Click on the folder or file lable to change";
			label1.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// statusComboBox
			// 
			statusComboBox.Dock = DockStyle.Fill;
			statusComboBox.FormattingEnabled = true;
			statusComboBox.Location = new Point(1293, 3);
			statusComboBox.Name = "statusComboBox";
			statusComboBox.Size = new Size(1028, 23);
			statusComboBox.TabIndex = 6;
			statusComboBox.SelectedIndexChanged += statusComboBox_SelectedIndexChanged;
			// 
			// btnParse
			// 
			btnParse.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnParse.Location = new Point(1191, 3);
			btnParse.Name = "btnParse";
			btnParse.Size = new Size(64, 35);
			btnParse.TabIndex = 5;
			btnParse.Text = "Parse";
			btnParse.UseVisualStyleBackColor = true;
			btnParse.Click += btnParseClick;
			// 
			// progressBar1
			// 
			progressBar1.Dock = DockStyle.Fill;
			progressBar1.Location = new Point(3, 828);
			progressBar1.Name = "progressBar1";
			progressBar1.Size = new Size(2324, 39);
			progressBar1.TabIndex = 4;
			// 
			// tabControl1
			// 
			tabControl1.Controls.Add(tabPage1);
			tabControl1.Controls.Add(EditMap);
			tabControl1.Dock = DockStyle.Fill;
			tabControl1.Location = new Point(0, 0);
			tabControl1.Name = "tabControl1";
			tabControl1.SelectedIndex = 0;
			tabControl1.Size = new Size(2344, 958);
			tabControl1.TabIndex = 2;
			tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
			// 
			// tabPage1
			// 
			tabPage1.Controls.Add(tableLayoutPanel1);
			tabPage1.Location = new Point(4, 24);
			tabPage1.Name = "tabPage1";
			tabPage1.Padding = new Padding(3);
			tabPage1.Size = new Size(2336, 930);
			tabPage1.TabIndex = 0;
			tabPage1.Text = "tabPage1";
			tabPage1.UseVisualStyleBackColor = true;
			// 
			// EditMap
			// 
			EditMap.Controls.Add(tableLayoutPanel3);
			EditMap.Location = new Point(4, 24);
			EditMap.Name = "EditMap";
			EditMap.Padding = new Padding(3);
			EditMap.Size = new Size(2336, 930);
			EditMap.TabIndex = 1;
			EditMap.Text = "Edit Map";
			EditMap.UseVisualStyleBackColor = true;
			// 
			// tableLayoutPanel3
			// 
			tableLayoutPanel3.ColumnCount = 2;
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.74249F));
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.2575111F));
			tableLayoutPanel3.Controls.Add(scMapXml, 0, 0);
			tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 1);
			tableLayoutPanel3.Dock = DockStyle.Fill;
			tableLayoutPanel3.Location = new Point(3, 3);
			tableLayoutPanel3.Name = "tableLayoutPanel3";
			tableLayoutPanel3.RowCount = 2;
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 66.99134F));
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 33.00866F));
			tableLayoutPanel3.Size = new Size(2330, 924);
			tableLayoutPanel3.TabIndex = 1;
			// 
			// scMapXml
			// 
			scMapXml.AutocompleteListSelectedBackColor = Color.FromArgb(0, 120, 215);
			scMapXml.CaretPeriod = 300;
			scMapXml.Dock = DockStyle.Fill;
			scMapXml.Font = new Font("Consolas", 14.25F);
			scMapXml.LexerName = "xml";
			scMapXml.Location = new Point(3, 3);
			scMapXml.Name = "scMapXml";
			scMapXml.ScrollWidth = 100;
			scMapXml.Size = new Size(1852, 613);
			scMapXml.TabIndex = 0;
			scMapXml.Text = "scintilla1";
			scMapXml.Click += scMapXml_Click;
			// 
			// tableLayoutPanel4
			// 
			tableLayoutPanel4.ColumnCount = 2;
			tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78.3434F));
			tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.6566F));
			tableLayoutPanel4.Controls.Add(btnSaveXml, 0, 0);
			tableLayoutPanel4.Dock = DockStyle.Fill;
			tableLayoutPanel4.Location = new Point(3, 622);
			tableLayoutPanel4.Name = "tableLayoutPanel4";
			tableLayoutPanel4.RowCount = 2;
			tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel4.Size = new Size(1852, 299);
			tableLayoutPanel4.TabIndex = 1;
			// 
			// btnSaveXml
			// 
			btnSaveXml.Location = new Point(3, 3);
			btnSaveXml.Name = "btnSaveXml";
			btnSaveXml.Size = new Size(109, 49);
			btnSaveXml.TabIndex = 0;
			btnSaveXml.Text = "Save";
			btnSaveXml.UseVisualStyleBackColor = true;
			btnSaveXml.Click += btnSaveXml_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2344, 958);
			Controls.Add(tabControl1);
			Name = "Form1";
			Text = "Form1";
			Load += Form1_Load;
			((System.ComponentModel.ISupportInitialize)wvXmlMapIn).EndInit();
			tableLayoutPanel1.ResumeLayout(false);
			splitContainer2.Panel1.ResumeLayout(false);
			splitContainer2.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
			splitContainer2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)wvPdfIn).EndInit();
			splitContainer1.Panel1.ResumeLayout(false);
			splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
			splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)wvXmlOut).EndInit();
			tableLayoutPanel2.ResumeLayout(false);
			tableLayoutPanel2.PerformLayout();
			tabControl1.ResumeLayout(false);
			tabPage1.ResumeLayout(false);
			EditMap.ResumeLayout(false);
			tableLayoutPanel3.ResumeLayout(false);
			tableLayoutPanel4.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private Microsoft.Web.WebView2.WinForms.WebView2 wvXmlMapIn;
		private TableLayoutPanel tableLayoutPanel1;
		private SplitContainer splitContainer1;
		private Microsoft.Web.WebView2.WinForms.WebView2 wvPdfIn;
		private TableLayoutPanel tableLayoutPanel2;
		private Label lblXmlTemplate;
		private Label lblXmlTemplateFolder;
		private Label label1;
		private Button btnParse;
		private SplitContainer splitContainer2;
		private Microsoft.Web.WebView2.WinForms.WebView2 wvXmlOut;
		private ProgressBar progressBar1;
		private ComboBox statusComboBox;
		private TabControl tabControl1;
		private TabPage tabPage1;
		private TabPage EditMap;
		private TableLayoutPanel tableLayoutPanel3;
		private ScintillaNET.Scintilla scMapXml;
		private TableLayoutPanel tableLayoutPanel4;
		private Button btnSaveXml;
	}
}
