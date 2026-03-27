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
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            splitContainer2 = new SplitContainer();
            wvPdfIn = new Microsoft.Web.WebView2.WinForms.WebView2();
            splitContainer1 = new SplitContainer();
            scMapXml = new ScintillaNET.Scintilla();
            tableLayoutPanel5 = new TableLayoutPanel();
            wvXmlOut = new Microsoft.Web.WebView2.WinForms.WebView2();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel9 = new TableLayoutPanel();
            lblXmlTemplate = new Label();
            lblXmlTemplateFolder = new Label();
            cmbStatus = new ComboBox();
            label1 = new Label();
            tableLayoutPanel6 = new TableLayoutPanel();
            chkConvertToJson = new CheckBox();
            chkShowFencing = new CheckBox();
            button1 = new Button();
            progressBar1 = new ProgressBar();
            btnParse = new Button();
            chkParseOnSave = new CheckBox();
            tabControl1 = new TabControl();
            Main = new TabPage();
            PdfFenced = new TabPage();
            tableLayoutPanel3 = new TableLayoutPanel();
            wvPdfOut = new Microsoft.Web.WebView2.WinForms.WebView2();
            tableLayoutPanel4 = new TableLayoutPanel();
            btnSaveXml = new Button();
            wvXmlMapIn = new Microsoft.Web.WebView2.WinForms.WebView2();
            TextBlocks = new TabPage();
            tableLayoutPanel7 = new TableLayoutPanel();
            tableLayoutPanel8 = new TableLayoutPanel();
            dataGridView1 = new DataGridView();
            tableLayoutPanel10 = new TableLayoutPanel();
            btnDrawBorders = new Button();
            btnGetTextBlocks = new Button();
            chkShowLables = new CheckBox();
            comboBoxPages = new ComboBox();
            panel1 = new Panel();
            cmbScriptingMethods = new ComboBox();
            label2 = new Label();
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
            tableLayoutPanel9.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tabControl1.SuspendLayout();
            Main.SuspendLayout();
            PdfFenced.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)wvPdfOut).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)wvXmlMapIn).BeginInit();
            TextBlocks.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tableLayoutPanel10.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.3211021F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
            tableLayoutPanel1.Controls.Add(splitContainer2, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 3);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel6, 0, 2);
            tableLayoutPanel1.Location = new Point(3, 86);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 60.114502F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 39.885498F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 79F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(2330, 841);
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
            splitContainer2.Size = new Size(2308, 693);
            splitContainer2.SplitterDistance = 746;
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
            wvPdfIn.Size = new Size(746, 693);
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
            splitContainer1.Panel1.Controls.Add(scMapXml);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel5);
            splitContainer1.Panel2.Controls.Add(wvXmlOut);
            splitContainer1.Size = new Size(1558, 693);
            splitContainer1.SplitterDistance = 356;
            splitContainer1.TabIndex = 1;
            splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
            // 
            // scMapXml
            // 
            scMapXml.AutocompleteListSelectedBackColor = Color.FromArgb(0, 120, 215);
            scMapXml.CaretPeriod = 300;
            scMapXml.Dock = DockStyle.Fill;
            scMapXml.Font = new Font("Consolas", 14.25F);
            scMapXml.LexerName = "xml";
            scMapXml.Location = new Point(0, 0);
            scMapXml.Name = "scMapXml";
            scMapXml.ScrollWidth = 100;
            scMapXml.Size = new Size(1558, 356);
            scMapXml.TabIndex = 1;
            scMapXml.Text = "scintilla1";
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Location = new Point(37, 349);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(8, 8);
            tableLayoutPanel5.TabIndex = 3;
            // 
            // wvXmlOut
            // 
            wvXmlOut.AllowExternalDrop = true;
            wvXmlOut.CreationProperties = null;
            wvXmlOut.DefaultBackgroundColor = Color.White;
            wvXmlOut.Dock = DockStyle.Fill;
            wvXmlOut.Location = new Point(0, 0);
            wvXmlOut.Name = "wvXmlOut";
            wvXmlOut.Size = new Size(1558, 333);
            wvXmlOut.TabIndex = 2;
            wvXmlOut.ZoomFactor = 1D;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 5;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1.17647064F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 98.82353F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 950F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel9, 1, 0);
            tableLayoutPanel2.Controls.Add(cmbStatus, 4, 0);
            tableLayoutPanel2.Controls.Add(label1, 2, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 764);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(2308, 74);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 2;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67.01571F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.9842949F));
            tableLayoutPanel9.Controls.Add(lblXmlTemplate, 1, 0);
            tableLayoutPanel9.Controls.Add(lblXmlTemplateFolder, 0, 0);
            tableLayoutPanel9.Location = new Point(14, 3);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.Size = new Size(764, 45);
            tableLayoutPanel9.TabIndex = 7;
            // 
            // lblXmlTemplate
            // 
            lblXmlTemplate.Anchor = AnchorStyles.Left;
            lblXmlTemplate.AutoSize = true;
            lblXmlTemplate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblXmlTemplate.ForeColor = Color.FromArgb(192, 64, 0);
            lblXmlTemplate.Location = new Point(515, 12);
            lblXmlTemplate.Name = "lblXmlTemplate";
            lblXmlTemplate.Size = new Size(51, 21);
            lblXmlTemplate.TabIndex = 2;
            lblXmlTemplate.Text = "label1";
            lblXmlTemplate.TextAlign = ContentAlignment.MiddleLeft;
            lblXmlTemplate.Click += lblXmlTemplate_Click;
            // 
            // lblXmlTemplateFolder
            // 
            lblXmlTemplateFolder.Anchor = AnchorStyles.Left;
            lblXmlTemplateFolder.AutoSize = true;
            lblXmlTemplateFolder.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblXmlTemplateFolder.ForeColor = Color.FromArgb(192, 64, 0);
            lblXmlTemplateFolder.ImageAlign = ContentAlignment.TopLeft;
            lblXmlTemplateFolder.Location = new Point(3, 12);
            lblXmlTemplateFolder.Name = "lblXmlTemplateFolder";
            lblXmlTemplateFolder.Size = new Size(158, 21);
            lblXmlTemplateFolder.TabIndex = 3;
            lblXmlTemplateFolder.Text = "Xml Template folder";
            lblXmlTemplateFolder.TextAlign = ContentAlignment.TopCenter;
            lblXmlTemplateFolder.Click += lblXmlTemplateFolder_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(1360, 3);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(945, 23);
            cmbStatus.TabIndex = 6;
            cmbStatus.SelectedIndexChanged += statusComboBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(991, 0);
            label1.Name = "label1";
            label1.Size = new Size(353, 44);
            label1.TabIndex = 4;
            label1.Text = "<- Click on the folder or file lable to change";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 5;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 83.05085F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.949152F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 119F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 167F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 692F));
            tableLayoutPanel6.Controls.Add(chkConvertToJson, 4, 0);
            tableLayoutPanel6.Controls.Add(chkShowFencing, 3, 1);
            tableLayoutPanel6.Controls.Add(button1, 2, 0);
            tableLayoutPanel6.Controls.Add(progressBar1, 0, 0);
            tableLayoutPanel6.Controls.Add(btnParse, 1, 0);
            tableLayoutPanel6.Controls.Add(chkParseOnSave, 3, 0);
            tableLayoutPanel6.Location = new Point(3, 702);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 2;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel6.Size = new Size(1883, 53);
            tableLayoutPanel6.TabIndex = 5;
            // 
            // chkConvertToJson
            // 
            chkConvertToJson.AutoSize = true;
            chkConvertToJson.Location = new Point(1193, 3);
            chkConvertToJson.Name = "chkConvertToJson";
            chkConvertToJson.Size = new Size(107, 19);
            chkConvertToJson.TabIndex = 9;
            chkConvertToJson.Text = "Convert to json";
            chkConvertToJson.UseVisualStyleBackColor = true;
            // 
            // chkShowFencing
            // 
            chkShowFencing.AutoSize = true;
            chkShowFencing.Location = new Point(1026, 30);
            chkShowFencing.Name = "chkShowFencing";
            chkShowFencing.Size = new Size(158, 19);
            chkShowFencing.TabIndex = 8;
            chkShowFencing.Text = "Show Fencing after Parse";
            chkShowFencing.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(907, 3);
            button1.Name = "button1";
            tableLayoutPanel6.SetRowSpan(button1, 2);
            button1.Size = new Size(110, 35);
            button1.TabIndex = 6;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnSaveXml_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(3, 3);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(745, 19);
            progressBar1.TabIndex = 4;
            // 
            // btnParse
            // 
            btnParse.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnParse.Location = new Point(754, 3);
            btnParse.Name = "btnParse";
            tableLayoutPanel6.SetRowSpan(btnParse, 2);
            btnParse.Size = new Size(110, 35);
            btnParse.TabIndex = 5;
            btnParse.Text = "Parse";
            btnParse.UseVisualStyleBackColor = true;
            btnParse.Click += btnParseClick;
            // 
            // chkParseOnSave
            // 
            chkParseOnSave.AutoSize = true;
            chkParseOnSave.Location = new Point(1026, 3);
            chkParseOnSave.Name = "chkParseOnSave";
            chkParseOnSave.Size = new Size(98, 19);
            chkParseOnSave.TabIndex = 7;
            chkParseOnSave.Text = "Parse on Save";
            chkParseOnSave.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Main);
            tabControl1.Controls.Add(PdfFenced);
            tabControl1.Controls.Add(TextBlocks);
            tabControl1.Location = new Point(0, 36);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(2344, 922);
            tabControl1.TabIndex = 2;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // Main
            // 
            Main.Controls.Add(tableLayoutPanel1);
            Main.Location = new Point(4, 24);
            Main.Name = "Main";
            Main.Padding = new Padding(3);
            Main.Size = new Size(2336, 894);
            Main.TabIndex = 0;
            Main.Text = "Main";
            Main.UseVisualStyleBackColor = true;
            // 
            // PdfFenced
            // 
            PdfFenced.Controls.Add(tableLayoutPanel3);
            PdfFenced.Location = new Point(4, 24);
            PdfFenced.Name = "PdfFenced";
            PdfFenced.Padding = new Padding(3);
            PdfFenced.Size = new Size(2336, 894);
            PdfFenced.TabIndex = 1;
            PdfFenced.Text = "PDF Fenced";
            PdfFenced.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53.6480675F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46.3519325F));
            tableLayoutPanel3.Controls.Add(wvPdfOut, 0, 0);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel3.Controls.Add(wvXmlMapIn, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 66.99134F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 33.00866F));
            tableLayoutPanel3.Size = new Size(2330, 888);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // wvPdfOut
            // 
            wvPdfOut.AllowExternalDrop = true;
            wvPdfOut.CreationProperties = null;
            wvPdfOut.DefaultBackgroundColor = Color.White;
            wvPdfOut.Dock = DockStyle.Fill;
            wvPdfOut.Location = new Point(3, 3);
            wvPdfOut.Name = "wvPdfOut";
            wvPdfOut.Size = new Size(1244, 588);
            wvPdfOut.TabIndex = 3;
            wvPdfOut.ZoomFactor = 1D;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78.3434F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.6566F));
            tableLayoutPanel4.Controls.Add(btnSaveXml, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 597);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(1244, 288);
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
            // wvXmlMapIn
            // 
            wvXmlMapIn.AllowExternalDrop = true;
            wvXmlMapIn.CreationProperties = null;
            wvXmlMapIn.DefaultBackgroundColor = Color.White;
            wvXmlMapIn.Location = new Point(1253, 3);
            wvXmlMapIn.Name = "wvXmlMapIn";
            wvXmlMapIn.Size = new Size(996, 588);
            wvXmlMapIn.TabIndex = 2;
            wvXmlMapIn.ZoomFactor = 1D;
            // 
            // TextBlocks
            // 
            TextBlocks.Controls.Add(tableLayoutPanel7);
            TextBlocks.Location = new Point(4, 24);
            TextBlocks.Name = "TextBlocks";
            TextBlocks.Padding = new Padding(3);
            TextBlocks.Size = new Size(2336, 894);
            TextBlocks.TabIndex = 2;
            TextBlocks.Text = "Text Blocks";
            TextBlocks.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 77.16738F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.8326187F));
            tableLayoutPanel7.Controls.Add(tableLayoutPanel8, 0, 1);
            tableLayoutPanel7.Controls.Add(comboBoxPages, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 3);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 2;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 4.72972965F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 95.27027F));
            tableLayoutPanel7.Size = new Size(2330, 888);
            tableLayoutPanel7.TabIndex = 0;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 3;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.198661F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 92.80134F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1105F));
            tableLayoutPanel8.Controls.Add(dataGridView1, 0, 0);
            tableLayoutPanel8.Controls.Add(tableLayoutPanel10, 2, 0);
            tableLayoutPanel8.Location = new Point(3, 45);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 2;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 94.33962F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 5.6603775F));
            tableLayoutPanel8.Size = new Size(1792, 840);
            tableLayoutPanel8.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            tableLayoutPanel8.SetColumnSpan(dataGridView1, 2);
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(680, 786);
            dataGridView1.TabIndex = 1;
            // 
            // tableLayoutPanel10
            // 
            tableLayoutPanel10.ColumnCount = 2;
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tableLayoutPanel10.Controls.Add(btnDrawBorders, 0, 2);
            tableLayoutPanel10.Controls.Add(btnGetTextBlocks, 0, 0);
            tableLayoutPanel10.Controls.Add(chkShowLables, 0, 1);
            tableLayoutPanel10.Location = new Point(689, 3);
            tableLayoutPanel10.Name = "tableLayoutPanel10";
            tableLayoutPanel10.RowCount = 3;
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel10.Size = new Size(200, 126);
            tableLayoutPanel10.TabIndex = 3;
            // 
            // btnDrawBorders
            // 
            btnDrawBorders.Location = new Point(3, 85);
            btnDrawBorders.Name = "btnDrawBorders";
            btnDrawBorders.Size = new Size(94, 38);
            btnDrawBorders.TabIndex = 2;
            btnDrawBorders.Text = "Draw Borders";
            btnDrawBorders.UseVisualStyleBackColor = true;
            btnDrawBorders.Click += btnDrawBorders_Click;
            // 
            // btnGetTextBlocks
            // 
            btnGetTextBlocks.Location = new Point(3, 3);
            btnGetTextBlocks.Name = "btnGetTextBlocks";
            btnGetTextBlocks.Size = new Size(94, 38);
            btnGetTextBlocks.TabIndex = 0;
            btnGetTextBlocks.Text = "Extract TextBlocks";
            btnGetTextBlocks.UseVisualStyleBackColor = true;
            btnGetTextBlocks.Click += btnGetTextBlocks_Click;
            // 
            // chkShowLables
            // 
            chkShowLables.AutoSize = true;
            chkShowLables.Location = new Point(3, 47);
            chkShowLables.Name = "chkShowLables";
            chkShowLables.Size = new Size(91, 19);
            chkShowLables.TabIndex = 3;
            chkShowLables.Text = "Show Labels";
            chkShowLables.UseVisualStyleBackColor = true;
            // 
            // comboBoxPages
            // 
            comboBoxPages.FormattingEnabled = true;
            comboBoxPages.Location = new Point(3, 3);
            comboBoxPages.Name = "comboBoxPages";
            comboBoxPages.Size = new Size(664, 23);
            comboBoxPages.TabIndex = 1;
            comboBoxPages.SelectedIndexChanged += comboBoxPages_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(cmbScriptingMethods);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(2344, 30);
            panel1.TabIndex = 3;
            // 
            // cmbScriptingMethods
            // 
            cmbScriptingMethods.FormattingEnabled = true;
            cmbScriptingMethods.Location = new Point(191, 4);
            cmbScriptingMethods.Name = "cmbScriptingMethods";
            cmbScriptingMethods.Size = new Size(2127, 23);
            cmbScriptingMethods.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.IndianRed;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(201, 25);
            label2.TabIndex = 0;
            label2.Text = "Scripting methods->:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2344, 958);
            Controls.Add(panel1);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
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
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel9.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tabControl1.ResumeLayout(false);
            Main.ResumeLayout(false);
            PdfFenced.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)wvPdfOut).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)wvXmlMapIn).EndInit();
            TextBlocks.ResumeLayout(false);
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tableLayoutPanel10.ResumeLayout(false);
            tableLayoutPanel10.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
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
		private ComboBox cmbStatus;
		private TabControl tabControl1;
		private TabPage Main;
		private TabPage PdfFenced;
		private TableLayoutPanel tableLayoutPanel3;
		private TableLayoutPanel tableLayoutPanel4;
		private Button btnSaveXml;
		private ScintillaNET.Scintilla scMapXml;
		private TableLayoutPanel tableLayoutPanel5;
		private TableLayoutPanel tableLayoutPanel6;
		private ProgressBar progressBar1;
		private Button button1;
		private CheckBox chkParseOnSave;
		private Microsoft.Web.WebView2.WinForms.WebView2 wvPdfOut;
		private Microsoft.Web.WebView2.WinForms.WebView2 wvXmlMapIn;
		private CheckBox chkShowFencing;
		private Panel panel1;
		private Label label2;
		private ComboBox cmbScriptingMethods;
		private TabPage TextBlocks;
		private TableLayoutPanel tableLayoutPanel7;
		private TableLayoutPanel tableLayoutPanel8;
		private Button btnGetTextBlocks;
		private DataGridView dataGridView1;
		private ComboBox comboBoxPages;
		private CheckBox chkConvertToJson;
		private TableLayoutPanel tableLayoutPanel9;
        private Button btnDrawBorders;
        private TableLayoutPanel tableLayoutPanel10;
        private CheckBox chkShowLables;
    }
}
