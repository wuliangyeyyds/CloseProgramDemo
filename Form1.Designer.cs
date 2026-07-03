namespace CloseProgramDemo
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
            components = new System.ComponentModel.Container();
            buttonRefresh = new Button();
            listBoxProcesses = new ListBox();
            bindingSource1 = new BindingSource(components);
            buttonCloseSelected = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textBoxKeyword = new TextBox();
            buttonSearch = new Button();
            labelSearch = new Label();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // buttonRefresh
            // 
            buttonRefresh.AutoSize = true;
            buttonRefresh.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            buttonRefresh.Location = new Point(288, 288);
            buttonRefresh.Margin = new Padding(2);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(115, 35);
            buttonRefresh.TabIndex = 0;
            buttonRefresh.Text = "刷新列表";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // listBoxProcesses
            // 
            listBoxProcesses.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            listBoxProcesses.FormattingEnabled = true;
            listBoxProcesses.HorizontalScrollbar = true;
            listBoxProcesses.Location = new Point(177, 79);
            listBoxProcesses.Margin = new Padding(2);
            listBoxProcesses.Name = "listBoxProcesses";
            listBoxProcesses.Size = new Size(349, 196);
            listBoxProcesses.TabIndex = 1;
            listBoxProcesses.SelectedIndexChanged += listBoxProcesses_SelectedIndexChanged;
            // 
            // buttonCloseSelected
            // 
            buttonCloseSelected.AutoSize = true;
            buttonCloseSelected.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            buttonCloseSelected.Location = new Point(280, 331);
            buttonCloseSelected.Margin = new Padding(2);
            buttonCloseSelected.Name = "buttonCloseSelected";
            buttonCloseSelected.Size = new Size(130, 35);
            buttonCloseSelected.TabIndex = 2;
            buttonCloseSelected.Text = "关闭选中进程";
            buttonCloseSelected.UseVisualStyleBackColor = true;
            buttonCloseSelected.Click += buttonCloseSelected_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textBoxKeyword
            // 
            textBoxKeyword.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textBoxKeyword.Location = new Point(280, 34);
            textBoxKeyword.Margin = new Padding(2);
            textBoxKeyword.Name = "textBoxKeyword";
            textBoxKeyword.Size = new Size(123, 33);
            textBoxKeyword.TabIndex = 4;
            textBoxKeyword.TextChanged += textBoxKeyword_TextChanged;
            // 
            // buttonSearch
            // 
            buttonSearch.AutoSize = true;
            buttonSearch.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            buttonSearch.Location = new Point(419, 34);
            buttonSearch.Margin = new Padding(2);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 35);
            buttonSearch.TabIndex = 5;
            buttonSearch.Text = "搜索进程";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            labelSearch.Location = new Point(183, 37);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(92, 27);
            labelSearch.TabIndex = 6;
            labelSearch.Text = "请输入：";
            labelSearch.Click += labelSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(655, 375);
            Controls.Add(labelSearch);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxKeyword);
            Controls.Add(buttonCloseSelected);
            Controls.Add(listBoxProcesses);
            Controls.Add(buttonRefresh);
            Margin = new Padding(2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "关闭程序系统";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonRefresh;
        private ListBox listBoxProcesses;
        private BindingSource bindingSource1;
        private Button buttonCloseSelected;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBoxKeyword;
        private Button buttonSearch;
        private Label labelSearch;
    }
}
