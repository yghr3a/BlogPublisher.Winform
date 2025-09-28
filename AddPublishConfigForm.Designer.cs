namespace BlogPublisher.Winform
{
    partial class AddPublishConfigForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            OperateGroupBox = new GroupBox();
            tableLayoutPanel6 = new TableLayoutPanel();
            tableLayoutPanel7 = new TableLayoutPanel();
            ClearButton = new Button();
            ConfirmAddConfigButton = new Button();
            HelpLinkLabel = new LinkLabel();
            ConfigInfoGroupBox = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            PublishConfigNameTextBox = new TextBox();
            ConfigNameLabel = new Label();
            ConfigTypeLabel = new Label();
            PublishConfigTypeComboBox = new ComboBox();
            AccessConfigPanel = new Panel();
            InitGroupBox = new GroupBox();
            panel2 = new Panel();
            HowToTipsLabel = new Label();
            BlogCNGroupBox = new GroupBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            BKPasswordTextBox = new TextBox();
            BKPasswordLabel = new Label();
            BKUserNameTextBox = new TextBox();
            BKUrlTextBox = new TextBox();
            label7 = new Label();
            label8 = new Label();
            WordPressGroupBox = new GroupBox();
            tableLayoutPanel4 = new TableLayoutPanel();
            WPPasswordTextBox = new TextBox();
            WPPasswordLabel = new Label();
            WPUserNameTextBox = new TextBox();
            WPUrlTextBox = new TextBox();
            label2 = new Label();
            label4 = new Label();
            tableLayoutPanel1.SuspendLayout();
            OperateGroupBox.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            ConfigInfoGroupBox.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            AccessConfigPanel.SuspendLayout();
            InitGroupBox.SuspendLayout();
            panel2.SuspendLayout();
            BlogCNGroupBox.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            WordPressGroupBox.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(OperateGroupBox, 0, 2);
            tableLayoutPanel1.Controls.Add(ConfigInfoGroupBox, 0, 0);
            tableLayoutPanel1.Controls.Add(AccessConfigPanel, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 303F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanel1.Size = new Size(573, 528);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // OperateGroupBox
            // 
            OperateGroupBox.Controls.Add(tableLayoutPanel6);
            OperateGroupBox.Dock = DockStyle.Fill;
            OperateGroupBox.Location = new Point(3, 427);
            OperateGroupBox.Margin = new Padding(3, 4, 3, 4);
            OperateGroupBox.MaximumSize = new Size(1125, 1333);
            OperateGroupBox.MinimumSize = new Size(0, 92);
            OperateGroupBox.Name = "OperateGroupBox";
            OperateGroupBox.Padding = new Padding(3, 4, 3, 4);
            OperateGroupBox.Size = new Size(567, 97);
            OperateGroupBox.TabIndex = 5;
            OperateGroupBox.TabStop = false;
            OperateGroupBox.Text = "操作";
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22F));
            tableLayoutPanel6.Controls.Add(tableLayoutPanel7, 0, 0);
            tableLayoutPanel6.Controls.Add(HelpLinkLabel, 1, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 24);
            tableLayoutPanel6.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tableLayoutPanel6.Size = new Size(561, 69);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Controls.Add(ClearButton, 1, 0);
            tableLayoutPanel7.Controls.Add(ConfirmAddConfigButton, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 4);
            tableLayoutPanel7.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel7.Size = new Size(274, 61);
            tableLayoutPanel7.TabIndex = 0;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.None;
            ClearButton.Location = new Point(141, 8);
            ClearButton.Margin = new Padding(3, 4, 3, 4);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(129, 44);
            ClearButton.TabIndex = 1;
            ClearButton.Text = "清空";
            ClearButton.UseVisualStyleBackColor = true;
            // 
            // ConfirmAddConfigButton
            // 
            ConfirmAddConfigButton.Anchor = AnchorStyles.None;
            ConfirmAddConfigButton.Location = new Point(4, 8);
            ConfirmAddConfigButton.Margin = new Padding(3, 4, 3, 4);
            ConfirmAddConfigButton.Name = "ConfirmAddConfigButton";
            ConfirmAddConfigButton.Size = new Size(128, 44);
            ConfirmAddConfigButton.TabIndex = 0;
            ConfirmAddConfigButton.Text = "确认添加配置";
            ConfirmAddConfigButton.UseVisualStyleBackColor = true;
            ConfirmAddConfigButton.Click += ConfirmAddConfigButton_Click;
            // 
            // HelpLinkLabel
            // 
            HelpLinkLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            HelpLinkLabel.AutoSize = true;
            HelpLinkLabel.Location = new Point(429, 49);
            HelpLinkLabel.Name = "HelpLinkLabel";
            HelpLinkLabel.Size = new Size(129, 20);
            HelpLinkLabel.TabIndex = 1;
            HelpLinkLabel.TabStop = true;
            HelpLinkLabel.Text = "遇到困难？点这里";
            // 
            // ConfigInfoGroupBox
            // 
            ConfigInfoGroupBox.Controls.Add(tableLayoutPanel2);
            ConfigInfoGroupBox.Dock = DockStyle.Fill;
            ConfigInfoGroupBox.ForeColor = SystemColors.ControlText;
            ConfigInfoGroupBox.Location = new Point(3, 4);
            ConfigInfoGroupBox.Margin = new Padding(3, 4, 3, 4);
            ConfigInfoGroupBox.MaximumSize = new Size(1125, 1333);
            ConfigInfoGroupBox.MinimumSize = new Size(0, 112);
            ConfigInfoGroupBox.Name = "ConfigInfoGroupBox";
            ConfigInfoGroupBox.Padding = new Padding(3, 4, 3, 4);
            ConfigInfoGroupBox.Size = new Size(567, 112);
            ConfigInfoGroupBox.TabIndex = 0;
            ConfigInfoGroupBox.TabStop = false;
            ConfigInfoGroupBox.Text = "基本配置信息";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(PublishConfigNameTextBox, 1, 1);
            tableLayoutPanel2.Controls.Add(ConfigNameLabel, 0, 1);
            tableLayoutPanel2.Controls.Add(ConfigTypeLabel, 0, 0);
            tableLayoutPanel2.Controls.Add(PublishConfigTypeComboBox, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 24);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(561, 84);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // PublishConfigNameTextBox
            // 
            PublishConfigNameTextBox.Dock = DockStyle.Fill;
            PublishConfigNameTextBox.Location = new Point(93, 46);
            PublishConfigNameTextBox.Margin = new Padding(3, 4, 3, 4);
            PublishConfigNameTextBox.Name = "PublishConfigNameTextBox";
            PublishConfigNameTextBox.Size = new Size(465, 27);
            PublishConfigNameTextBox.TabIndex = 4;
            // 
            // ConfigNameLabel
            // 
            ConfigNameLabel.AutoSize = true;
            ConfigNameLabel.Dock = DockStyle.Fill;
            ConfigNameLabel.Location = new Point(3, 42);
            ConfigNameLabel.Name = "ConfigNameLabel";
            ConfigNameLabel.Size = new Size(84, 42);
            ConfigNameLabel.TabIndex = 2;
            ConfigNameLabel.Text = "配置名";
            ConfigNameLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConfigTypeLabel
            // 
            ConfigTypeLabel.AutoSize = true;
            ConfigTypeLabel.Dock = DockStyle.Fill;
            ConfigTypeLabel.Location = new Point(3, 0);
            ConfigTypeLabel.Name = "ConfigTypeLabel";
            ConfigTypeLabel.Size = new Size(84, 42);
            ConfigTypeLabel.TabIndex = 0;
            ConfigTypeLabel.Text = "配置类型";
            ConfigTypeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PublishConfigTypeComboBox
            // 
            PublishConfigTypeComboBox.AutoCompleteCustomSource.AddRange(new string[] { "WordPress发布配置", "博客园发布配置" });
            PublishConfigTypeComboBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            PublishConfigTypeComboBox.Dock = DockStyle.Fill;
            PublishConfigTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            PublishConfigTypeComboBox.FormattingEnabled = true;
            PublishConfigTypeComboBox.Items.AddRange(new object[] { "博客园发布配置", "WordPress发布配置" });
            PublishConfigTypeComboBox.Location = new Point(93, 4);
            PublishConfigTypeComboBox.Margin = new Padding(3, 4, 3, 4);
            PublishConfigTypeComboBox.Name = "PublishConfigTypeComboBox";
            PublishConfigTypeComboBox.Size = new Size(465, 28);
            PublishConfigTypeComboBox.TabIndex = 5;
            PublishConfigTypeComboBox.SelectedIndexChanged += PublishConfigTypeComboBox_SelectedIndexChanged;
            // 
            // AccessConfigPanel
            // 
            AccessConfigPanel.Controls.Add(InitGroupBox);
            AccessConfigPanel.Controls.Add(BlogCNGroupBox);
            AccessConfigPanel.Controls.Add(WordPressGroupBox);
            AccessConfigPanel.Dock = DockStyle.Fill;
            AccessConfigPanel.Location = new Point(3, 124);
            AccessConfigPanel.Margin = new Padding(3, 4, 3, 4);
            AccessConfigPanel.Name = "AccessConfigPanel";
            AccessConfigPanel.Size = new Size(567, 295);
            AccessConfigPanel.TabIndex = 6;
            // 
            // InitGroupBox
            // 
            InitGroupBox.Controls.Add(panel2);
            InitGroupBox.Dock = DockStyle.Fill;
            InitGroupBox.ForeColor = SystemColors.ControlText;
            InitGroupBox.Location = new Point(0, 0);
            InitGroupBox.Margin = new Padding(3, 4, 3, 4);
            InitGroupBox.Name = "InitGroupBox";
            InitGroupBox.Padding = new Padding(3, 4, 3, 4);
            InitGroupBox.Size = new Size(567, 295);
            InitGroupBox.TabIndex = 14;
            InitGroupBox.TabStop = false;
            InitGroupBox.Text = "许可相关配置";
            // 
            // panel2
            // 
            panel2.Controls.Add(HowToTipsLabel);
            panel2.Dock = DockStyle.Fill;
            panel2.Font = new Font("宋体", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            panel2.Location = new Point(3, 24);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(561, 267);
            panel2.TabIndex = 1;
            // 
            // HowToTipsLabel
            // 
            HowToTipsLabel.Anchor = AnchorStyles.Top;
            HowToTipsLabel.AutoSize = true;
            HowToTipsLabel.Location = new Point(90, 104);
            HowToTipsLabel.Name = "HowToTipsLabel";
            HowToTipsLabel.Size = new Size(329, 15);
            HowToTipsLabel.TabIndex = 0;
            HowToTipsLabel.Text = "(需要现在“配置类型“一框选择具体的值！)";
            // 
            // BlogCNGroupBox
            // 
            BlogCNGroupBox.Controls.Add(tableLayoutPanel3);
            BlogCNGroupBox.Dock = DockStyle.Fill;
            BlogCNGroupBox.ForeColor = SystemColors.ControlText;
            BlogCNGroupBox.Location = new Point(0, 0);
            BlogCNGroupBox.Margin = new Padding(3, 4, 3, 4);
            BlogCNGroupBox.Name = "BlogCNGroupBox";
            BlogCNGroupBox.Padding = new Padding(3, 4, 3, 4);
            BlogCNGroupBox.Size = new Size(567, 295);
            BlogCNGroupBox.TabIndex = 13;
            BlogCNGroupBox.TabStop = false;
            BlogCNGroupBox.Text = "博客园站点发布许可相关配置";
            BlogCNGroupBox.Visible = false;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22F));
            tableLayoutPanel3.Controls.Add(BKPasswordTextBox, 1, 2);
            tableLayoutPanel3.Controls.Add(BKPasswordLabel, 0, 2);
            tableLayoutPanel3.Controls.Add(BKUserNameTextBox, 1, 1);
            tableLayoutPanel3.Controls.Add(BKUrlTextBox, 1, 0);
            tableLayoutPanel3.Controls.Add(label7, 0, 1);
            tableLayoutPanel3.Controls.Add(label8, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 24);
            tableLayoutPanel3.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle());
            tableLayoutPanel3.Size = new Size(561, 267);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // BKPasswordTextBox
            // 
            BKPasswordTextBox.Dock = DockStyle.Fill;
            BKPasswordTextBox.Location = new Point(93, 86);
            BKPasswordTextBox.Margin = new Padding(3, 4, 3, 4);
            BKPasswordTextBox.Name = "BKPasswordTextBox";
            BKPasswordTextBox.Size = new Size(465, 27);
            BKPasswordTextBox.TabIndex = 7;
            // 
            // BKPasswordLabel
            // 
            BKPasswordLabel.AutoSize = true;
            BKPasswordLabel.Dock = DockStyle.Fill;
            BKPasswordLabel.Location = new Point(3, 82);
            BKPasswordLabel.Name = "BKPasswordLabel";
            BKPasswordLabel.Size = new Size(84, 41);
            BKPasswordLabel.TabIndex = 6;
            BKPasswordLabel.Text = "密令";
            BKPasswordLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BKUserNameTextBox
            // 
            BKUserNameTextBox.Dock = DockStyle.Fill;
            BKUserNameTextBox.Location = new Point(93, 45);
            BKUserNameTextBox.Margin = new Padding(3, 4, 3, 4);
            BKUserNameTextBox.Name = "BKUserNameTextBox";
            BKUserNameTextBox.Size = new Size(465, 27);
            BKUserNameTextBox.TabIndex = 5;
            // 
            // BKUrlTextBox
            // 
            BKUrlTextBox.Dock = DockStyle.Fill;
            BKUrlTextBox.Location = new Point(93, 4);
            BKUrlTextBox.Margin = new Padding(3, 4, 3, 4);
            BKUrlTextBox.Name = "BKUrlTextBox";
            BKUrlTextBox.Size = new Size(465, 27);
            BKUrlTextBox.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(3, 41);
            label7.Name = "label7";
            label7.Size = new Size(84, 41);
            label7.TabIndex = 2;
            label7.Text = "用户名";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(3, 0);
            label8.Name = "label8";
            label8.Size = new Size(84, 41);
            label8.TabIndex = 0;
            label8.Text = "URL地址";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WordPressGroupBox
            // 
            WordPressGroupBox.Controls.Add(tableLayoutPanel4);
            WordPressGroupBox.Dock = DockStyle.Fill;
            WordPressGroupBox.ForeColor = SystemColors.ControlText;
            WordPressGroupBox.Location = new Point(0, 0);
            WordPressGroupBox.Margin = new Padding(3, 4, 3, 4);
            WordPressGroupBox.Name = "WordPressGroupBox";
            WordPressGroupBox.Padding = new Padding(3, 4, 3, 4);
            WordPressGroupBox.Size = new Size(567, 295);
            WordPressGroupBox.TabIndex = 8;
            WordPressGroupBox.TabStop = false;
            WordPressGroupBox.Text = "WordPress站点发布许可相关配置";
            WordPressGroupBox.Visible = false;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22F));
            tableLayoutPanel4.Controls.Add(WPPasswordTextBox, 1, 2);
            tableLayoutPanel4.Controls.Add(WPPasswordLabel, 0, 2);
            tableLayoutPanel4.Controls.Add(WPUserNameTextBox, 1, 1);
            tableLayoutPanel4.Controls.Add(WPUrlTextBox, 1, 0);
            tableLayoutPanel4.Controls.Add(label2, 0, 1);
            tableLayoutPanel4.Controls.Add(label4, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 24);
            tableLayoutPanel4.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 4;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle());
            tableLayoutPanel4.Size = new Size(561, 267);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // WPPasswordTextBox
            // 
            WPPasswordTextBox.Dock = DockStyle.Fill;
            WPPasswordTextBox.Location = new Point(93, 86);
            WPPasswordTextBox.Margin = new Padding(3, 4, 3, 4);
            WPPasswordTextBox.Name = "WPPasswordTextBox";
            WPPasswordTextBox.Size = new Size(465, 27);
            WPPasswordTextBox.TabIndex = 7;
            // 
            // WPPasswordLabel
            // 
            WPPasswordLabel.AutoSize = true;
            WPPasswordLabel.Dock = DockStyle.Fill;
            WPPasswordLabel.Location = new Point(3, 82);
            WPPasswordLabel.Name = "WPPasswordLabel";
            WPPasswordLabel.Size = new Size(84, 41);
            WPPasswordLabel.TabIndex = 6;
            WPPasswordLabel.Text = "密码";
            WPPasswordLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WPUserNameTextBox
            // 
            WPUserNameTextBox.Dock = DockStyle.Fill;
            WPUserNameTextBox.Location = new Point(93, 45);
            WPUserNameTextBox.Margin = new Padding(3, 4, 3, 4);
            WPUserNameTextBox.Name = "WPUserNameTextBox";
            WPUserNameTextBox.Size = new Size(465, 27);
            WPUserNameTextBox.TabIndex = 5;
            // 
            // WPUrlTextBox
            // 
            WPUrlTextBox.Dock = DockStyle.Fill;
            WPUrlTextBox.Location = new Point(93, 4);
            WPUrlTextBox.Margin = new Padding(3, 4, 3, 4);
            WPUrlTextBox.Name = "WPUrlTextBox";
            WPUrlTextBox.Size = new Size(465, 27);
            WPUrlTextBox.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 41);
            label2.Name = "label2";
            label2.Size = new Size(84, 41);
            label2.TabIndex = 2;
            label2.Text = "用户名";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 0);
            label4.Name = "label4";
            label4.Size = new Size(84, 41);
            label4.TabIndex = 0;
            label4.Text = "URL地址";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AddPublishConfigForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 528);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(673, 651);
            MinimumSize = new Size(591, 575);
            Name = "AddPublishConfigForm";
            Text = "添加发布配置";
            tableLayoutPanel1.ResumeLayout(false);
            OperateGroupBox.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tableLayoutPanel7.ResumeLayout(false);
            ConfigInfoGroupBox.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            AccessConfigPanel.ResumeLayout(false);
            InitGroupBox.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            BlogCNGroupBox.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            WordPressGroupBox.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox ConfigInfoGroupBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label ConfigNameLabel;
        private System.Windows.Forms.Label ConfigTypeLabel;
        private System.Windows.Forms.TextBox PublishConfigNameTextBox;
        private System.Windows.Forms.GroupBox OperateGroupBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button ConfirmAddConfigButton;
        private System.Windows.Forms.LinkLabel HelpLinkLabel;
        private System.Windows.Forms.Panel AccessConfigPanel;
        private System.Windows.Forms.GroupBox WordPressGroupBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TextBox WPPasswordTextBox;
        private System.Windows.Forms.Label WPPasswordLabel;
        private System.Windows.Forms.TextBox WPUserNameTextBox;
        private System.Windows.Forms.TextBox WPUrlTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox PublishConfigTypeComboBox;
        private System.Windows.Forms.GroupBox InitGroupBox;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label HowToTipsLabel;
        private System.Windows.Forms.GroupBox BlogCNGroupBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TextBox BKPasswordTextBox;
        private System.Windows.Forms.Label BKPasswordLabel;
        private System.Windows.Forms.TextBox BKUserNameTextBox;
        private System.Windows.Forms.TextBox BKUrlTextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}