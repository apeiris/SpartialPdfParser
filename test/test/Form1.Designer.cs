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
			btnParse = new Button();
			lblXmlTemplateFolder = new Label();
			lblXmlTemplate = new Label();
			label1 = new Label();
			statusComboBox = new ComboBox();
			progressBar1 = new ProgressBar();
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
			wvXmlMapIn.Size = new Size(1577, 441);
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
			tableLayoutPanel1.Location = new Point(0, 0);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 4;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 60.114502F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 39.885498F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			tableLayoutPanel1.Size = new Size(2344, 958);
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
			splitContainer2.Size = new Size(2338, 853);
			splitContainer2.SplitterDistance = 757;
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
			wvPdfIn.Size = new Size(757, 853);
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
			splitContainer1.Size = new Size(1577, 853);
			splitContainer1.SplitterDistance = 441;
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
			wvXmlOut.Size = new Size(1577, 408);
			wvXmlOut.TabIndex = 2;
			wvXmlOut.ZoomFactor = 1D;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.ColumnCount = 5;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.23034F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.7696571F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 304F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 71F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 881F));
			tableLayoutPanel2.Controls.Add(btnParse, 3, 0);
			tableLayoutPanel2.Controls.Add(lblXmlTemplateFolder, 0, 0);
			tableLayoutPanel2.Controls.Add(lblXmlTemplate, 1, 0);
			tableLayoutPanel2.Controls.Add(label1, 2, 0);
			tableLayoutPanel2.Controls.Add(statusComboBox, 4, 0);
			tableLayoutPanel2.Dock = DockStyle.Fill;
			tableLayoutPanel2.Location = new Point(3, 907);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 1;
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			tableLayoutPanel2.Size = new Size(2338, 48);
			tableLayoutPanel2.TabIndex = 2;
			// 
			// btnParse
			// 
			btnParse.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnParse.Location = new Point(1388, 3);
			btnParse.Name = "btnParse";
			btnParse.Size = new Size(64, 35);
			btnParse.TabIndex = 5;
			btnParse.Text = "Parse";
			btnParse.UseVisualStyleBackColor = true;
			btnParse.Click += btnParseClick;
			// 
			// lblXmlTemplateFolder
			// 
			lblXmlTemplateFolder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			lblXmlTemplateFolder.AutoSize = true;
			lblXmlTemplateFolder.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
			lblXmlTemplateFolder.ForeColor = Color.FromArgb(192, 64, 0);
			lblXmlTemplateFolder.Location = new Point(3, 0);
			lblXmlTemplateFolder.Name = "lblXmlTemplateFolder";
			lblXmlTemplateFolder.Size = new Size(764, 48);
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
			lblXmlTemplate.Location = new Point(773, 0);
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
			label1.Location = new Point(1084, 13);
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
			statusComboBox.Location = new Point(1459, 3);
			statusComboBox.Name = "statusComboBox";
			statusComboBox.Size = new Size(876, 23);
			statusComboBox.TabIndex = 6;
			statusComboBox.SelectedIndexChanged += statusComboBox_SelectedIndexChanged;
			// 
			// progressBar1
			// 
			progressBar1.Dock = DockStyle.Fill;
			progressBar1.Location = new Point(3, 862);
			progressBar1.Name = "progressBar1";
			progressBar1.Size = new Size(2338, 39);
			progressBar1.TabIndex = 4;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(2344, 958);
			Controls.Add(tableLayoutPanel1);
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

	}
}
