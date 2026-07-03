namespace CloseProgramDemo
{
    partial class Form2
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
            textBoxInput = new TextBox();
            textBoxResult = new TextBox();
            buttonCheck = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBoxInput2 = new TextBox();
            buttonCheck2 = new Button();
            textBoxResult2 = new TextBox();
            SuspendLayout();
            // 
            // textBoxInput
            // 
            textBoxInput.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textBoxInput.Location = new Point(215, 203);
            textBoxInput.Margin = new Padding(4, 4, 4, 4);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(152, 38);
            textBoxInput.TabIndex = 0;
            textBoxInput.TextChanged += textBoxInput_TextChanged;
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textBoxResult.Location = new Point(215, 291);
            textBoxResult.Margin = new Padding(4, 4, 4, 4);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(229, 38);
            textBoxResult.TabIndex = 1;
            textBoxResult.TextChanged += textBoxResult_TextChanged;
            // 
            // buttonCheck
            // 
            buttonCheck.AutoSize = true;
            buttonCheck.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            buttonCheck.Location = new Point(170, 381);
            buttonCheck.Margin = new Padding(4, 4, 4, 4);
            buttonCheck.Name = "buttonCheck";
            buttonCheck.Size = new Size(87, 42);
            buttonCheck.TabIndex = 2;
            buttonCheck.Text = "检测";
            buttonCheck.UseVisualStyleBackColor = true;
            buttonCheck.Click += buttonCheck_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.Location = new Point(125, 206);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(86, 31);
            label1.TabIndex = 3;
            label1.Text = "输入：";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label2.Location = new Point(82, 295);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(134, 31);
            label2.TabIndex = 4;
            label2.Text = "判断结果：";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label3.Location = new Point(515, 298);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(134, 31);
            label3.TabIndex = 5;
            label3.Text = "判断结果：";
            label3.Click += label3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label5.Location = new Point(148, 112);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(151, 44);
            label5.TabIndex = 7;
            label5.Text = "判断汉字";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label6.Location = new Point(563, 210);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(86, 31);
            label6.TabIndex = 8;
            label6.Text = "输入：";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label7.Location = new Point(540, 112);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(283, 44);
            label7.TabIndex = 9;
            label7.Text = "判断号码（正则）";
            // 
            // textBoxInput2
            // 
            textBoxInput2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textBoxInput2.Location = new Point(643, 206);
            textBoxInput2.Margin = new Padding(4, 4, 4, 4);
            textBoxInput2.Name = "textBoxInput2";
            textBoxInput2.Size = new Size(170, 38);
            textBoxInput2.TabIndex = 10;
            textBoxInput2.TextChanged += textBoxInput2_TextChanged;
            // 
            // buttonCheck2
            // 
            buttonCheck2.AutoSize = true;
            buttonCheck2.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            buttonCheck2.Location = new Point(611, 381);
            buttonCheck2.Margin = new Padding(4, 4, 4, 4);
            buttonCheck2.Name = "buttonCheck2";
            buttonCheck2.Size = new Size(87, 42);
            buttonCheck2.TabIndex = 11;
            buttonCheck2.Text = "检测";
            buttonCheck2.UseVisualStyleBackColor = true;
            buttonCheck2.Click += buttonCheck2_Click;
            // 
            // textBoxResult2
            // 
            textBoxResult2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textBoxResult2.Location = new Point(643, 295);
            textBoxResult2.Margin = new Padding(4, 4, 4, 4);
            textBoxResult2.Name = "textBoxResult2";
            textBoxResult2.ReadOnly = true;
            textBoxResult2.Size = new Size(207, 38);
            textBoxResult2.TabIndex = 12;
            textBoxResult2.TextChanged += textBoxResult2_TextChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 540);
            Controls.Add(textBoxResult2);
            Controls.Add(buttonCheck2);
            Controls.Add(textBoxInput2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonCheck);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxInput);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "判断汉字/号码系统";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxInput;
        private TextBox textBoxResult;
        private Button buttonCheck;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBoxInput2;
        private Button buttonCheck2;
        private TextBox textBoxResult2;
    }
}