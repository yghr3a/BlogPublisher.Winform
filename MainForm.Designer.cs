namespace BlogPublisher.Winform
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            设置ToolStripMenuItem = new ToolStripMenuItem();
            帮助ToolStripMenuItem = new ToolStripMenuItem();
            查看编辑ToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox4 = new GroupBox();
            tableLayoutPanel6 = new TableLayoutPanel();
            tableLayoutPanel7 = new TableLayoutPanel();
            ClearButton = new Button();
            ConfirmPublishButton = new Button();
            HelpLinkLabel = new LinkLabel();
            groupBox1 = new GroupBox();
            PublishConfigCheckedListBox = new CheckedListBox();
            BlogInfoGroupBox = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            FilePathTextBox = new TextBox();
            BlogTitleTextBox = new TextBox();
            label3 = new Label();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBox4.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            groupBox1.SuspendLayout();
            BlogInfoGroupBox.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 设置ToolStripMenuItem, 帮助ToolStripMenuItem, 查看编辑ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(674, 30);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // 设置ToolStripMenuItem
            // 
            设置ToolStripMenuItem.Name = "设置ToolStripMenuItem";
            设置ToolStripMenuItem.Size = new Size(53, 24);
            设置ToolStripMenuItem.Text = "设置";
            // 
            // 帮助ToolStripMenuItem
            // 
            帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            帮助ToolStripMenuItem.Size = new Size(83, 24);
            帮助ToolStripMenuItem.Text = "添加配置";
            帮助ToolStripMenuItem.Click += AddPublishConfig;
            // 
            // 查看编辑ToolStripMenuItem
            // 
            查看编辑ToolStripMenuItem.Name = "查看编辑ToolStripMenuItem";
            查看编辑ToolStripMenuItem.Size = new Size(83, 24);
            查看编辑ToolStripMenuItem.Text = "删除配置";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(groupBox4, 0, 2);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 1);
            tableLayoutPanel1.Controls.Add(BlogInfoGroupBox, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 30);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 133F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 133F));
            tableLayoutPanel1.Size = new Size(674, 715);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(tableLayoutPanel6);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(3, 586);
            groupBox4.Margin = new Padding(3, 4, 3, 4);
            groupBox4.MaximumSize = new Size(1125, 1333);
            groupBox4.MinimumSize = new Size(0, 92);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 4, 3, 4);
            groupBox4.Size = new Size(668, 125);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "操作";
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
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 91F));
            tableLayoutPanel6.Size = new Size(662, 97);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Controls.Add(ClearButton, 1, 0);
            tableLayoutPanel7.Controls.Add(ConfirmPublishButton, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 4);
            tableLayoutPanel7.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 83F));
            tableLayoutPanel7.Size = new Size(325, 89);
            tableLayoutPanel7.TabIndex = 0;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.None;
            ClearButton.Location = new Point(179, 22);
            ClearButton.Margin = new Padding(3, 4, 3, 4);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(129, 44);
            ClearButton.TabIndex = 1;
            ClearButton.Text = "清空";
            ClearButton.UseVisualStyleBackColor = true;
            // 
            // ConfirmPublishButton
            // 
            ConfirmPublishButton.Anchor = AnchorStyles.None;
            ConfirmPublishButton.Location = new Point(17, 22);
            ConfirmPublishButton.Margin = new Padding(3, 4, 3, 4);
            ConfirmPublishButton.Name = "ConfirmPublishButton";
            ConfirmPublishButton.Size = new Size(128, 44);
            ConfirmPublishButton.TabIndex = 0;
            ConfirmPublishButton.Text = "确认发布";
            ConfirmPublishButton.UseVisualStyleBackColor = true;
            ConfirmPublishButton.Click += ConfirmPublishButton_Click;
            // 
            // HelpLinkLabel
            // 
            HelpLinkLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            HelpLinkLabel.AutoSize = true;
            HelpLinkLabel.Location = new Point(530, 77);
            HelpLinkLabel.Name = "HelpLinkLabel";
            HelpLinkLabel.Size = new Size(129, 20);
            HelpLinkLabel.TabIndex = 1;
            HelpLinkLabel.TabStop = true;
            HelpLinkLabel.Text = "遇到困难？点这里";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(PublishConfigCheckedListBox);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.ForeColor = SystemColors.ControlText;
            groupBox1.Location = new Point(3, 137);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.MaximumSize = new Size(1125, 1333);
            groupBox1.MinimumSize = new Size(0, 112);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(668, 441);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "选择发布配置";
            // 
            // PublishConfigCheckedListBox
            // 
            PublishConfigCheckedListBox.Dock = DockStyle.Fill;
            PublishConfigCheckedListBox.FormattingEnabled = true;
            PublishConfigCheckedListBox.Location = new Point(3, 24);
            PublishConfigCheckedListBox.Margin = new Padding(3, 4, 3, 4);
            PublishConfigCheckedListBox.Name = "PublishConfigCheckedListBox";
            PublishConfigCheckedListBox.Size = new Size(662, 413);
            PublishConfigCheckedListBox.TabIndex = 0;
            // 
            // BlogInfoGroupBox
            // 
            BlogInfoGroupBox.Controls.Add(tableLayoutPanel2);
            BlogInfoGroupBox.Dock = DockStyle.Fill;
            BlogInfoGroupBox.ForeColor = SystemColors.ControlText;
            BlogInfoGroupBox.Location = new Point(3, 4);
            BlogInfoGroupBox.Margin = new Padding(3, 4, 3, 4);
            BlogInfoGroupBox.MaximumSize = new Size(1125, 1333);
            BlogInfoGroupBox.MinimumSize = new Size(0, 112);
            BlogInfoGroupBox.Name = "BlogInfoGroupBox";
            BlogInfoGroupBox.Padding = new Padding(3, 4, 3, 4);
            BlogInfoGroupBox.Size = new Size(668, 125);
            BlogInfoGroupBox.TabIndex = 1;
            BlogInfoGroupBox.TabStop = false;
            BlogInfoGroupBox.Text = "文章信息设置";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(FilePathTextBox, 1, 0);
            tableLayoutPanel2.Controls.Add(BlogTitleTextBox, 1, 1);
            tableLayoutPanel2.Controls.Add(label3, 0, 1);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 24);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(662, 97);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // FilePathTextBox
            // 
            FilePathTextBox.Dock = DockStyle.Fill;
            FilePathTextBox.Location = new Point(93, 4);
            FilePathTextBox.Margin = new Padding(3, 4, 3, 4);
            FilePathTextBox.Name = "FilePathTextBox";
            FilePathTextBox.Size = new Size(566, 27);
            FilePathTextBox.TabIndex = 5;
            // 
            // BlogTitleTextBox
            // 
            BlogTitleTextBox.Dock = DockStyle.Fill;
            BlogTitleTextBox.Location = new Point(93, 52);
            BlogTitleTextBox.Margin = new Padding(3, 4, 3, 4);
            BlogTitleTextBox.Name = "BlogTitleTextBox";
            BlogTitleTextBox.Size = new Size(566, 27);
            BlogTitleTextBox.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 48);
            label3.Name = "label3";
            label3.Size = new Size(84, 49);
            label3.TabIndex = 2;
            label3.Text = "文章标题";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(84, 48);
            label1.TabIndex = 0;
            label1.Text = "文件路径";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 745);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(menuStrip1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "博客发布助手";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tableLayoutPanel7.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            BlogInfoGroupBox.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 帮助ToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox BlogInfoGroupBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TextBox FilePathTextBox;
        private System.Windows.Forms.TextBox BlogTitleTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckedListBox PublishConfigCheckedListBox;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button ConfirmPublishButton;
        private System.Windows.Forms.LinkLabel HelpLinkLabel;
        private System.Windows.Forms.ToolStripMenuItem 查看编辑ToolStripMenuItem;
    }
}

