using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CloseProgramDemo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private bool IsChineseChar(char c)
        {
            return c >= '\u4E00' && c <= '\u9FFF';
        }

        private bool IsAllChinese(string text)
        {
            foreach (char c in text)
            {
                if (!IsChineseChar(c))
                    return false;
            }
            return true;
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            string input = textBoxInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("请输入内容。");
                return;
            }

            if (input.Length == 1)
            {
                if (IsChineseChar(input[0]))
                    textBoxResult.Text = "输入的是汉字";
                else
                    textBoxResult.Text = "输入的不是汉字";
            }
            else
            {
                if (IsAllChinese(input))
                    textBoxResult.Text = "输入的全是汉字";
                else
                    textBoxResult.Text = "输入的包含其他字符";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private bool IsPhoneNumber(string text)
        {
            return Regex.IsMatch(text, @"^1[3-9]\d{9}$");
        }

        private void buttonCheck2_Click(object sender, EventArgs e)
        {
            string input = textBoxInput2.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("请输入内容。");
                return;
            }

            if (IsPhoneNumber(input))
                textBoxResult2.Text = "输入的是号码";
            else
                textBoxResult2.Text = "输入的不是号码";
            
        }

        private void textBoxInput2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxResult2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
