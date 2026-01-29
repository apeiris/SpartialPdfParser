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
			webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
			tableLayoutPanel1 = new TableLayoutPanel();
			splitContainer1 = new SplitContainer();
			webView22 = new Microsoft.Web.WebView2.WinForms.WebView2();
			tableLayoutPanel2 = new TableLayoutPanel();
			label1 = new Label();
			lblXmlTemplateFolder = new Label();
			lblXmlTemplate = new Label();
			button1 = new Button();
			((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
			tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
			splitContainer1.Panel1.SuspendLayout();
			splitContainer1.Panel2.SuspendLayout();
			splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)webView22).BeginInit();
			tableLayoutPanel2.SuspendLayout();
			SuspendLayout();
			// 
			// webView21
			// 
			webView21.AllowExternalDrop = true;
			webView21.CreationProperties = null;
			webView21.DefaultBackgroundColor = Color.White;
			webView21.Dock = DockStyle.Fill;
			webView21.Location = new Point(0, 0);
			webView21.Name = "webView21";
			webView21.Size = new Size(643, 419);
			webView21.TabIndex = 0;
			webView21.ZoomFactor = 1D;
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 1;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.3211021F));
			tableLayoutPanel1.Controls.Add(splitContainer1, 0, 0);
			tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Location = new Point(0, 0);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 2;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 81.10687F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 18.89313F));
			tableLayoutPanel1.Size = new Size(1308, 524);
			tableLayoutPanel1.TabIndex = 1;
			// 
			// splitContainer1
			// 
			splitContainer1.Dock = DockStyle.Fill;
			splitContainer1.Location = new Point(3, 3);
			splitContainer1.Name = "splitContainer1";
			// 
			// splitContainer1.Panel1
			// 
			splitContainer1.Panel1.Controls.Add(webView21);
			// 
			// splitContainer1.Panel2
			// 
			splitContainer1.Panel2.Controls.Add(webView22);
			splitContainer1.Size = new Size(1302, 419);
			splitContainer1.SplitterDistance = 643;
			splitContainer1.TabIndex = 1;
			// 
			// webView22
			// 
			webView22.AllowExternalDrop = true;
			webView22.CreationProperties = null;
			webView22.DefaultBackgroundColor = Color.White;
			webView22.Dock = DockStyle.Fill;
			webView22.Location = new Point(0, 0);
			webView22.Name = "webView22";
			webView22.Size = new Size(655, 419);
			webView22.TabIndex = 1;
			webView22.ZoomFactor = 1D;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.ColumnCount = 3;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 81.11354F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.8864632F));
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 119F));
			tableLayoutPanel2.Controls.Add(label1, 0, 1);
			tableLayoutPanel2.Controls.Add(lblXmlTemplateFolder, 0, 0);
			tableLayoutPanel2.Controls.Add(lblXmlTemplate, 1, 0);
			tableLayoutPanel2.Controls.Add(button1, 2, 0);
			tableLayoutPanel2.Location = new Point(3, 428);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 2;
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
			tableLayoutPanel2.Size = new Size(1252, 84);
			tableLayoutPanel2.TabIndex = 2;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			label1.AutoSize = true;
			tableLayoutPanel2.SetColumnSpan(label1, 2);
			label1.Location = new Point(3, 45);
			label1.Name = "label1";
			label1.Size = new Size(1126, 39);
			label1.TabIndex = 4;
			label1.Text = "Click on the folder or file lable to change";
			label1.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// lblXmlTemplateFolder
			// 
			lblXmlTemplateFolder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			lblXmlTemplateFolder.AutoSize = true;
			lblXmlTemplateFolder.Location = new Point(3, 0);
			lblXmlTemplateFolder.Name = "lblXmlTemplateFolder";
			lblXmlTemplateFolder.Size = new Size(913, 45);
			lblXmlTemplateFolder.TabIndex = 3;
			lblXmlTemplateFolder.Text = "Xml Template folder";
			lblXmlTemplateFolder.TextAlign = ContentAlignment.MiddleLeft;
			lblXmlTemplateFolder.Click += lblXmlTemplateFolder_Click;
			// 
			// lblXmlTemplate
			// 
			lblXmlTemplate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			lblXmlTemplate.AutoSize = true;
			lblXmlTemplate.Location = new Point(922, 0);
			lblXmlTemplate.Name = "lblXmlTemplate";
			lblXmlTemplate.Size = new Size(38, 45);
			lblXmlTemplate.TabIndex = 2;
			lblXmlTemplate.Text = "label1";
			lblXmlTemplate.TextAlign = ContentAlignment.MiddleLeft;
			lblXmlTemplate.Click += lblXmlTemplate_Click;
			// 
			// button1
			// 
			button1.Location = new Point(1135, 3);
			button1.Name = "button1";
			button1.Size = new Size(75, 23);
			button1.TabIndex = 5;
			button1.Text = "button1";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1308, 524);
			Controls.Add(tableLayoutPanel1);
			Name = "Form1";
			Text = "Form1";
			((System.ComponentModel.ISupportInitialize)webView21).EndInit();
			tableLayoutPanel1.ResumeLayout(false);
			splitContainer1.Panel1.ResumeLayout(false);
			splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
			splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)webView22).EndInit();
			tableLayoutPanel2.ResumeLayout(false);
			tableLayoutPanel2.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
		private TableLayoutPanel tableLayoutPanel1;
		private SplitContainer splitContainer1;
		private Microsoft.Web.WebView2.WinForms.WebView2 webView22;
		private TableLayoutPanel tableLayoutPanel2;
		private Label lblXmlTemplate;
		private Label lblXmlTemplateFolder;
		private Label label1;
		private Button button1;
	}
}
