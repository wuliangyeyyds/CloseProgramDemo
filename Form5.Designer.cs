namespace CloseProgramDemo
{
    partial class Form5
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
            btnStart = new Button();
            btnNext = new Button();
            btnReset = new Button();
            listBoxLog = new ListBox();
            btnPauseContinue = new Button();
            panel = new DoubleBufferedPanel();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.AutoSize = true;
            btnStart.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnStart.Location = new Point(74, 90);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 38);
            btnStart.TabIndex = 1;
            btnStart.Text = "开始搜索";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnNext
            // 
            btnNext.AutoSize = true;
            btnNext.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnNext.Location = new Point(74, 350);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(112, 38);
            btnNext.TabIndex = 2;
            btnNext.Text = "单步执行";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnReset.Location = new Point(74, 480);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 3;
            btnReset.Text = "重置";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // listBoxLog
            // 
            listBoxLog.FormattingEnabled = true;
            listBoxLog.Location = new Point(289, 475);
            listBoxLog.Name = "listBoxLog";
            listBoxLog.Size = new Size(420, 124);
            listBoxLog.TabIndex = 6;
            listBoxLog.SelectedIndexChanged += listBoxLog_SelectedIndexChanged;
            // 
            // btnPauseContinue
            // 
            btnPauseContinue.AutoSize = true;
            btnPauseContinue.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnPauseContinue.Location = new Point(74, 220);
            btnPauseContinue.Name = "btnPauseContinue";
            btnPauseContinue.Size = new Size(116, 38);
            btnPauseContinue.TabIndex = 7;
            btnPauseContinue.Text = "暂停/继续";
            btnPauseContinue.UseVisualStyleBackColor = true;
            btnPauseContinue.Click += btnPauseContinue_Click;
            // 
            // panel
            // 
            panel.Location = new Point(289, 30);
            panel.Name = "panel";
            panel.Size = new Size(420, 420);
            panel.TabIndex = 8;
            panel.Paint += panel_Paint;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 644);
            Controls.Add(btnPauseContinue);
            Controls.Add(listBoxLog);
            Controls.Add(btnReset);
            Controls.Add(btnNext);
            Controls.Add(btnStart);
            Controls.Add(panel);
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "八皇后模拟系统";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnStart;
        private Button btnNext;
        private Button btnReset;
        private ListBox listBoxLog;
        private Button btnPauseContinue;
        private DoubleBufferedPanel panel;
    }
}