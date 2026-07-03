namespace CloseProgramDemo
{
    partial class Form4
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
            picP1_0 = new PictureBox();
            picP1_1 = new PictureBox();
            picP1_2 = new PictureBox();
            picP1_3 = new PictureBox();
            picP1_4 = new PictureBox();
            picP2_4 = new PictureBox();
            picP2_3 = new PictureBox();
            picP2_2 = new PictureBox();
            picP2_1 = new PictureBox();
            picP2_0 = new PictureBox();
            lblScore1 = new Label();
            lblScore2 = new Label();
            lblResult = new Label();
            btnTexas = new Button();
            ((System.ComponentModel.ISupportInitialize)picP1_0).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP1_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP1_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP1_3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP1_4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP2_4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP2_3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP2_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP2_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picP2_0).BeginInit();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.AutoSize = true;
            btnStart.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnStart.Location = new Point(12, 39);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 38);
            btnStart.TabIndex = 0;
            btnStart.Text = "重新发牌";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // picP1_0
            // 
            picP1_0.Location = new Point(130, 49);
            picP1_0.Name = "picP1_0";
            picP1_0.Size = new Size(100, 150);
            picP1_0.TabIndex = 1;
            picP1_0.TabStop = false;
            picP1_0.Click += picP1_0_Click;
            // 
            // picP1_1
            // 
            picP1_1.Location = new Point(260, 49);
            picP1_1.Name = "picP1_1";
            picP1_1.Size = new Size(100, 150);
            picP1_1.TabIndex = 2;
            picP1_1.TabStop = false;
            picP1_1.Click += picP1_1_Click;
            // 
            // picP1_2
            // 
            picP1_2.Location = new Point(390, 49);
            picP1_2.Name = "picP1_2";
            picP1_2.Size = new Size(100, 150);
            picP1_2.TabIndex = 3;
            picP1_2.TabStop = false;
            // 
            // picP1_3
            // 
            picP1_3.Location = new Point(520, 49);
            picP1_3.Name = "picP1_3";
            picP1_3.Size = new Size(100, 150);
            picP1_3.TabIndex = 4;
            picP1_3.TabStop = false;
            // 
            // picP1_4
            // 
            picP1_4.Location = new Point(650, 49);
            picP1_4.Name = "picP1_4";
            picP1_4.Size = new Size(100, 150);
            picP1_4.TabIndex = 5;
            picP1_4.TabStop = false;
            picP1_4.Click += picP1_4_Click;
            // 
            // picP2_4
            // 
            picP2_4.Location = new Point(650, 250);
            picP2_4.Name = "picP2_4";
            picP2_4.Size = new Size(100, 150);
            picP2_4.TabIndex = 10;
            picP2_4.TabStop = false;
            // 
            // picP2_3
            // 
            picP2_3.Location = new Point(520, 250);
            picP2_3.Name = "picP2_3";
            picP2_3.Size = new Size(100, 150);
            picP2_3.TabIndex = 9;
            picP2_3.TabStop = false;
            // 
            // picP2_2
            // 
            picP2_2.Location = new Point(390, 250);
            picP2_2.Name = "picP2_2";
            picP2_2.Size = new Size(100, 150);
            picP2_2.TabIndex = 8;
            picP2_2.TabStop = false;
            // 
            // picP2_1
            // 
            picP2_1.Location = new Point(260, 250);
            picP2_1.Name = "picP2_1";
            picP2_1.Size = new Size(100, 150);
            picP2_1.TabIndex = 7;
            picP2_1.TabStop = false;
            // 
            // picP2_0
            // 
            picP2_0.Location = new Point(130, 250);
            picP2_0.Name = "picP2_0";
            picP2_0.Size = new Size(100, 150);
            picP2_0.TabIndex = 6;
            picP2_0.TabStop = false;
            // 
            // lblScore1
            // 
            lblScore1.AutoSize = true;
            lblScore1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblScore1.Location = new Point(126, 9);
            lblScore1.Name = "lblScore1";
            lblScore1.Size = new Size(104, 31);
            lblScore1.TabIndex = 11;
            lblScore1.Text = "player1";
            lblScore1.Click += lblScore1_Click;
            // 
            // lblScore2
            // 
            lblScore2.AutoSize = true;
            lblScore2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblScore2.Location = new Point(126, 210);
            lblScore2.Name = "lblScore2";
            lblScore2.Size = new Size(104, 31);
            lblScore2.TabIndex = 12;
            lblScore2.Text = "player2";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblResult.Location = new Point(327, 408);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(69, 28);
            lblResult.TabIndex = 13;
            lblResult.Text = "result";
            lblResult.Click += lblResult_Click;
            // 
            // btnTexas
            // 
            btnTexas.AutoSize = true;
            btnTexas.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnTexas.Location = new Point(12, 96);
            btnTexas.Name = "btnTexas";
            btnTexas.Size = new Size(112, 38);
            btnTexas.TabIndex = 14;
            btnTexas.Text = "德州扑克";
            btnTexas.UseVisualStyleBackColor = true;
            btnTexas.Click += btnTexas_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTexas);
            Controls.Add(lblResult);
            Controls.Add(lblScore2);
            Controls.Add(lblScore1);
            Controls.Add(picP2_4);
            Controls.Add(picP2_3);
            Controls.Add(picP2_2);
            Controls.Add(picP2_1);
            Controls.Add(picP2_0);
            Controls.Add(picP1_4);
            Controls.Add(picP1_3);
            Controls.Add(picP1_2);
            Controls.Add(picP1_1);
            Controls.Add(picP1_0);
            Controls.Add(btnStart);
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "发牌系统";
            ((System.ComponentModel.ISupportInitialize)picP1_0).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP1_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP1_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP1_3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP1_4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP2_4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP2_3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP2_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP2_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picP2_0).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private PictureBox picP1_0;
        private PictureBox picP1_1;
        private PictureBox picP1_2;
        private PictureBox picP1_3;
        private PictureBox picP1_4;
        private PictureBox picP2_4;
        private PictureBox picP2_3;
        private PictureBox picP2_2;
        private PictureBox picP2_1;
        private PictureBox picP2_0;
        private Label lblScore1;
        private Label lblScore2;
        private Label lblResult;
        private Button btnTexas;
    }
}