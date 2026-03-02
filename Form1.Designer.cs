namespace LabelPrinterApp
{
    partial class Form1
    {
        /// <summary>
        /// ?        
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// ?        
        /// </summary>
        /// <param name="disposing">?true false?/param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 

        /// <summary>
        ///        
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.editLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printPreviewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pageSetupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.printToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.readmeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.parametersDataGridView = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.propertiesGroupBox = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.heightNumeric = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.widthNumeric = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.layoutFileComboBox = new System.Windows.Forms.ComboBox();
            this.previewSplitContainer = new System.Windows.Forms.SplitContainer();
            this.labelLayoutControl = new LabelPrinterApp.Models.LabelLayoutControl();
            this.propertiesDataGridView = new System.Windows.Forms.DataGridView();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.addTextButton = new System.Windows.Forms.ToolStripButton();
            this.addMutilineButton = new System.Windows.Forms.ToolStripButton();
            this.addImageButton = new System.Windows.Forms.ToolStripButton();
            this.addBarcodeButton = new System.Windows.Forms.ToolStripButton();
            this.addQrCodeButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.addRectangleButton = new System.Windows.Forms.ToolStripButton();
            this.addLineButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.deleteElementButton = new System.Windows.Forms.ToolStripButton();
            this.elementSelectorComboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.parametersDataGridView)).BeginInit();
            this.propertiesGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.previewSplitContainer)).BeginInit();
            this.previewSplitContainer.Panel1.SuspendLayout();
            this.previewSplitContainer.Panel2.SuspendLayout();
            this.previewSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.propertiesDataGridView)).BeginInit();
            this.panel1.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.printToolStripMenuItem,
            this.readmeToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(10, 4, 0, 4);
            this.menuStrip.Size = new System.Drawing.Size(860, 29);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newLayoutToolStripMenuItem,
            this.openLayoutToolStripMenuItem,
            this.saveLayoutToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.toolStripSeparator1,
            this.editLayoutToolStripMenuItem,
            this.toolStripSeparator2,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.fileToolStripMenuItem.Text = "文件";
            // 
            // newLayoutToolStripMenuItem
            // 
            this.newLayoutToolStripMenuItem.Name = "newLayoutToolStripMenuItem";
            this.newLayoutToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.newLayoutToolStripMenuItem.Text = "新建布局";
            // 
            // openLayoutToolStripMenuItem
            // 
            this.openLayoutToolStripMenuItem.Name = "openLayoutToolStripMenuItem";
            this.openLayoutToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.openLayoutToolStripMenuItem.Text = "打开布局";
            // 
            // saveLayoutToolStripMenuItem
            // 
            this.saveLayoutToolStripMenuItem.Name = "saveLayoutToolStripMenuItem";
            this.saveLayoutToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.saveLayoutToolStripMenuItem.Text = "保存布局";
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.saveAsToolStripMenuItem.Text = "另存布局";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(121, 6);
            // 
            // editLayoutToolStripMenuItem
            // 
            this.editLayoutToolStripMenuItem.Name = "editLayoutToolStripMenuItem";
            this.editLayoutToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.editLayoutToolStripMenuItem.Text = "编辑布局";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(121, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.exitToolStripMenuItem.Text = "退出";
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.printPreviewToolStripMenuItem,
            this.printSettingsToolStripMenuItem,
            this.pageSetupToolStripMenuItem,
            this.saveImageToolStripMenuItem,
            this.toolStripSeparator4,
            this.printToolStripMenuItem1});
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.printToolStripMenuItem.Text = "打印";
            // 
            // printPreviewToolStripMenuItem
            // 
            this.printPreviewToolStripMenuItem.Name = "printPreviewToolStripMenuItem";
            this.printPreviewToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.printPreviewToolStripMenuItem.Text = "打印预览";
            // 
            // printSettingsToolStripMenuItem
            // 
            this.printSettingsToolStripMenuItem.Name = "printSettingsToolStripMenuItem";
            this.printSettingsToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.printSettingsToolStripMenuItem.Text = "打印设置";
            // 
            // pageSetupToolStripMenuItem
            // 
            this.pageSetupToolStripMenuItem.Name = "pageSetupToolStripMenuItem";
            this.pageSetupToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.pageSetupToolStripMenuItem.Text = "页面设置";
            // 
            // saveImageToolStripMenuItem
            // 
            this.saveImageToolStripMenuItem.Name = "saveImageToolStripMenuItem";
            this.saveImageToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.saveImageToolStripMenuItem.Text = "保存图片";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(121, 6);
            // 
            // printToolStripMenuItem1
            // 
            this.printToolStripMenuItem1.Name = "printToolStripMenuItem1";
            this.printToolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
            this.printToolStripMenuItem1.Text = "打印";
            // 
            // readmeToolStripMenuItem
            // 
            this.readmeToolStripMenuItem.Name = "readmeToolStripMenuItem";
            this.readmeToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.readmeToolStripMenuItem.Text = "说明";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.aboutToolStripMenuItem.Text = "关于";
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 503);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(2, 0, 24, 0);
            this.statusStrip.Size = new System.Drawing.Size(860, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(68, 17);
            this.statusLabel.Text = "静态栏文本";
            // 
            // splitContainer
            // 
            this.splitContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 29);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.leftPanel);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.previewSplitContainer);
            this.splitContainer.Size = new System.Drawing.Size(860, 474);
            this.splitContainer.SplitterDistance = 175;
            this.splitContainer.SplitterWidth = 6;
            this.splitContainer.TabIndex = 3;
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.parametersDataGridView);
            this.leftPanel.Controls.Add(this.propertiesGroupBox);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Margin = new System.Windows.Forms.Padding(4);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new System.Drawing.Size(858, 173);
            this.leftPanel.TabIndex = 0;
            // 
            // parametersDataGridView
            // 
            this.parametersDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.parametersDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.parametersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.parametersDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.parametersDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parametersDataGridView.Location = new System.Drawing.Point(351, 0);
            this.parametersDataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.parametersDataGridView.Name = "parametersDataGridView";
            this.parametersDataGridView.ReadOnly = true;
            this.parametersDataGridView.RowHeadersVisible = false;
            this.parametersDataGridView.RowHeadersWidth = 82;
            this.parametersDataGridView.Size = new System.Drawing.Size(507, 173);
            this.parametersDataGridView.TabIndex = 10;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "变量名";
            this.Column1.MinimumWidth = 100;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "变量赋值";
            this.Column2.MinimumWidth = 10;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // propertiesGroupBox
            // 
            this.propertiesGroupBox.BackColor = System.Drawing.SystemColors.Control;
            this.propertiesGroupBox.Controls.Add(this.button2);
            this.propertiesGroupBox.Controls.Add(this.button1);
            this.propertiesGroupBox.Controls.Add(this.heightNumeric);
            this.propertiesGroupBox.Controls.Add(this.label1);
            this.propertiesGroupBox.Controls.Add(this.label2);
            this.propertiesGroupBox.Controls.Add(this.widthNumeric);
            this.propertiesGroupBox.Controls.Add(this.label3);
            this.propertiesGroupBox.Controls.Add(this.layoutFileComboBox);
            this.propertiesGroupBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.propertiesGroupBox.Location = new System.Drawing.Point(0, 0);
            this.propertiesGroupBox.Margin = new System.Windows.Forms.Padding(4);
            this.propertiesGroupBox.Name = "propertiesGroupBox";
            this.propertiesGroupBox.Padding = new System.Windows.Forms.Padding(4);
            this.propertiesGroupBox.Size = new System.Drawing.Size(351, 173);
            this.propertiesGroupBox.TabIndex = 2;
            this.propertiesGroupBox.TabStop = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(188, 50);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(101, 31);
            this.button2.TabIndex = 7;
            this.button2.Text = "删除选中布局";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(188, 85);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(101, 36);
            this.button1.TabIndex = 6;
            this.button1.Text = "等比例调整";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // heightNumeric
            // 
            this.heightNumeric.DecimalPlaces = 1;
            this.heightNumeric.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.heightNumeric.Location = new System.Drawing.Point(86, 100);
            this.heightNumeric.Margin = new System.Windows.Forms.Padding(4);
            this.heightNumeric.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.heightNumeric.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.heightNumeric.Name = "heightNumeric";
            this.heightNumeric.Size = new System.Drawing.Size(81, 21);
            this.heightNumeric.TabIndex = 5;
            this.heightNumeric.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "选择布局";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 66);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "标签总宽度";
            // 
            // widthNumeric
            // 
            this.widthNumeric.DecimalPlaces = 1;
            this.widthNumeric.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.widthNumeric.Location = new System.Drawing.Point(86, 64);
            this.widthNumeric.Margin = new System.Windows.Forms.Padding(4);
            this.widthNumeric.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.widthNumeric.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.widthNumeric.Name = "widthNumeric";
            this.widthNumeric.Size = new System.Drawing.Size(81, 21);
            this.widthNumeric.TabIndex = 4;
            this.widthNumeric.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 102);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 3;
            this.label3.Text = "标签总高度";
            // 
            // layoutFileComboBox
            // 
            this.layoutFileComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.layoutFileComboBox.FormattingEnabled = true;
            this.layoutFileComboBox.Location = new System.Drawing.Point(86, 22);
            this.layoutFileComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.layoutFileComboBox.Name = "layoutFileComboBox";
            this.layoutFileComboBox.Size = new System.Drawing.Size(256, 20);
            this.layoutFileComboBox.TabIndex = 1;
            // 
            // previewSplitContainer
            // 
            this.previewSplitContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.previewSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.previewSplitContainer.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.previewSplitContainer.Name = "previewSplitContainer";
            // 
            // previewSplitContainer.Panel1
            // 
            this.previewSplitContainer.Panel1.Controls.Add(this.labelLayoutControl);
            // 
            // previewSplitContainer.Panel2
            // 
            this.previewSplitContainer.Panel2.Controls.Add(this.propertiesDataGridView);
            this.previewSplitContainer.Panel2.Controls.Add(this.panel1);
            this.previewSplitContainer.Size = new System.Drawing.Size(860, 293);
            this.previewSplitContainer.SplitterDistance = 417;
            this.previewSplitContainer.SplitterWidth = 8;
            this.previewSplitContainer.TabIndex = 0;
            // 
            // labelLayoutControl
            // 
            this.labelLayoutControl.AllowSelection = false;
            this.labelLayoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLayoutControl.Location = new System.Drawing.Point(0, 0);
            this.labelLayoutControl.Name = "labelLayoutControl";
            this.labelLayoutControl.Size = new System.Drawing.Size(415, 291);
            this.labelLayoutControl.TabIndex = 0;
            this.labelLayoutControl.Text = "labelLayoutControl1";
            // 
            // propertiesDataGridView
            // 
            this.propertiesDataGridView.AllowUserToAddRows = false;
            this.propertiesDataGridView.AllowUserToDeleteRows = false;
            this.propertiesDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.propertiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.propertiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.Column5,
            this.Column6});
            this.propertiesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertiesDataGridView.Location = new System.Drawing.Point(0, 66);
            this.propertiesDataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.propertiesDataGridView.Name = "propertiesDataGridView";
            this.propertiesDataGridView.RowHeadersVisible = false;
            this.propertiesDataGridView.RowHeadersWidth = 82;
            this.propertiesDataGridView.Size = new System.Drawing.Size(433, 225);
            this.propertiesDataGridView.TabIndex = 0;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "元素属性名";
            this.Column4.MinimumWidth = 100;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "元素值";
            this.Column5.MinimumWidth = 150;
            this.Column5.Name = "Column5";
            this.Column5.Width = 150;
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column6.HeaderText = "元素文本结果";
            this.Column6.MinimumWidth = 100;
            this.Column6.Name = "Column6";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.toolStrip);
            this.panel1.Controls.Add(this.elementSelectorComboBox);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(433, 66);
            this.panel1.TabIndex = 2;
            // 
            // toolStrip
            // 
            this.toolStrip.Enabled = false;
            this.toolStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addTextButton,
            this.addMutilineButton,
            this.addImageButton,
            this.addBarcodeButton,
            this.addQrCodeButton,
            this.toolStripSeparator6,
            this.addRectangleButton,
            this.addLineButton,
            this.toolStripSeparator7,
            this.deleteElementButton});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.toolStrip.Size = new System.Drawing.Size(433, 25);
            this.toolStrip.TabIndex = 1;
            this.toolStrip.Text = "toolStrip";
            // 
            // addTextButton
            // 
            this.addTextButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addTextButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.addTextButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addTextButton.Name = "addTextButton";
            this.addTextButton.Size = new System.Drawing.Size(60, 22);
            this.addTextButton.Text = "单行文本";
            // 
            // addMutilineButton
            // 
            this.addMutilineButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addMutilineButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addMutilineButton.Name = "addMutilineButton";
            this.addMutilineButton.Size = new System.Drawing.Size(60, 22);
            this.addMutilineButton.Text = "多行文本";
            // 
            // addImageButton
            // 
            this.addImageButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addImageButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addImageButton.Name = "addImageButton";
            this.addImageButton.Size = new System.Drawing.Size(36, 22);
            this.addImageButton.Text = "图片";
            // 
            // addBarcodeButton
            // 
            this.addBarcodeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addBarcodeButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.addBarcodeButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addBarcodeButton.Name = "addBarcodeButton";
            this.addBarcodeButton.Size = new System.Drawing.Size(48, 22);
            this.addBarcodeButton.Text = "条形码";
            // 
            // addQrCodeButton
            // 
            this.addQrCodeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addQrCodeButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.addQrCodeButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addQrCodeButton.Name = "addQrCodeButton";
            this.addQrCodeButton.Size = new System.Drawing.Size(48, 22);
            this.addQrCodeButton.Text = "二维码";
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // addRectangleButton
            // 
            this.addRectangleButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addRectangleButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.addRectangleButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addRectangleButton.Name = "addRectangleButton";
            this.addRectangleButton.Size = new System.Drawing.Size(36, 22);
            this.addRectangleButton.Text = "矩形";
            // 
            // addLineButton
            // 
            this.addLineButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addLineButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.addLineButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addLineButton.Name = "addLineButton";
            this.addLineButton.Size = new System.Drawing.Size(36, 22);
            this.addLineButton.Text = "线条";
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // deleteElementButton
            // 
            this.deleteElementButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.deleteElementButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.deleteElementButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.deleteElementButton.Name = "deleteElementButton";
            this.deleteElementButton.Size = new System.Drawing.Size(60, 22);
            this.deleteElementButton.Text = "删除元素";
            // 
            // elementSelectorComboBox
            // 
            this.elementSelectorComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.elementSelectorComboBox.FormattingEnabled = true;
            this.elementSelectorComboBox.Location = new System.Drawing.Point(86, 34);
            this.elementSelectorComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.elementSelectorComboBox.Name = "elementSelectorComboBox";
            this.elementSelectorComboBox.Size = new System.Drawing.Size(270, 20);
            this.elementSelectorComboBox.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 37);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "选择元素";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(860, 525);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "标签打印";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.parametersDataGridView)).EndInit();
            this.propertiesGroupBox.ResumeLayout(false);
            this.propertiesGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.widthNumeric)).EndInit();
            this.previewSplitContainer.Panel1.ResumeLayout(false);
            this.previewSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewSplitContainer)).EndInit();
            this.previewSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.propertiesDataGridView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem editLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printPreviewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pageSetupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem readmeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton addTextButton;
        private System.Windows.Forms.ToolStripButton addMutilineButton;
        private System.Windows.Forms.ToolStripButton addImageButton;
        private System.Windows.Forms.ToolStripButton addBarcodeButton;
        private System.Windows.Forms.ToolStripButton addQrCodeButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton addRectangleButton;
        private System.Windows.Forms.ToolStripButton addLineButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton deleteElementButton;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox layoutFileComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown widthNumeric;
        private System.Windows.Forms.NumericUpDown heightNumeric;
        private System.Windows.Forms.DataGridView parametersDataGridView;
        private SplitContainer previewSplitContainer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox elementSelectorComboBox;
        private System.Windows.Forms.GroupBox propertiesGroupBox;
        private System.Windows.Forms.DataGridView propertiesDataGridView;
        private Panel panel1;
        private Button button1;
        private Models.LabelLayoutControl labelLayoutControl;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private Button button2;
    }
}