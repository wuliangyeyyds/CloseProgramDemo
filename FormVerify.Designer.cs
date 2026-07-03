namespace CloseProgramDemo
{
    partial class FormVerify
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
            picBg = new PictureBox();
            hsbVerify = new HScrollBar();
            picBlock = new PictureBox();
            lblTip = new Label();
            ((System.ComponentModel.ISupportInitialize)picBg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBlock).BeginInit();
            SuspendLayout();
            // 
            // picBg
            // 
            picBg.Location = new Point(144, 46);
            picBg.Margin = new Padding(2);
            picBg.Name = "picBg";
            picBg.Size = new Size(1000, 562);
            picBg.SizeMode = PictureBoxSizeMode.StretchImage;
            picBg.TabIndex = 0;
            picBg.TabStop = false;
            // 
            // hsbVerify
            // 
            hsbVerify.Location = new Point(144, 636);
            hsbVerify.Name = "hsbVerify";
            hsbVerify.Size = new Size(1000, 30);
            hsbVerify.TabIndex = 1;
            hsbVerify.Scroll += hsbVerify_Scroll;
            // 
            // picBlock
            // 
            picBlock.Location = new Point(144, 46);
            picBlock.Margin = new Padding(4);
            picBlock.Name = "picBlock";
            picBlock.Size = new Size(150, 150);
            picBlock.TabIndex = 2;
            picBlock.TabStop = false;
            picBlock.Click += picBlock_Click;
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblTip.Location = new Point(548, 675);
            lblTip.Margin = new Padding(4, 0, 4, 0);
            lblTip.Name = "lblTip";
            lblTip.Size = new Size(82, 31);
            lblTip.TabIndex = 3;
            lblTip.Text = "label1";
            lblTip.Click += lblTip_Click;
            // 
            // FormVerify
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 741);
            Controls.Add(lblTip);
            Controls.Add(picBlock);
            Controls.Add(hsbVerify);
            Controls.Add(picBg);
            Margin = new Padding(2);
            Name = "FormVerify";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "验证";
            Load += FormVerify_Load;
            ((System.ComponentModel.ISupportInitialize)picBg).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBlock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBg;
        private HScrollBar hsbVerify;
        private PictureBox picBlock;
        private Label lblTip;
    }
}