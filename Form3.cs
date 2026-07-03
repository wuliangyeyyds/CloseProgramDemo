using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CloseProgramDemo
{
    public partial class Form3 : Form
    {
        // 账号密码
        private const string CorrectUser = "Test";
        private const string CorrectPassword = "123456";
        private const int MaxFailCount = 3;

        private int failCount = 0;

        private void Form3_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;

            MessageBox.Show(
                "提示：\n账号：Test\n密码：123456\n\n请输入正确的用户名和密码登录。",
                "登录说明",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            lblStatus.Text = "请输入用户名和密码。";
        }

        public Form3()
        {
            InitializeComponent();
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUser.Text.Trim();
            string password = txtPassword.Text;

            // 如果已经输错 3 次，直接禁止继续
            if (failCount >= MaxFailCount)
            {
                MessageBox.Show("输入次数已超过 3 次，账号已锁定。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 判空
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "用户名和密码不能为空。";
                MessageBox.Show("用户名和密码不能为空。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 先弹出滑块验证窗体
            using (FormVerify verifyForm = new FormVerify())
            {
                DialogResult result = verifyForm.ShowDialog();

                if (result != DialogResult.OK)
                {
                    lblStatus.Text = "滑块验证未通过。";
                    return;
                }
            }

            // 滑块已经通过，再比对账号密码
            if (userName == CorrectUser && password == CorrectPassword)
            {
                lblStatus.Text = "验证信息通过！";
                MessageBox.Show("登录成功！", "结果",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                failCount = 0;

                // 登录成功后锁定
                btnLogin.Enabled = false;
                txtUser.Enabled = false;
                txtPassword.Enabled = false;
            }
            else
            {
                failCount++;
                int remainCount = MaxFailCount - failCount;

                if (remainCount > 0)
                {
                    lblStatus.Text = $"用户名或密码错误。";
                    MessageBox.Show($"用户名或密码错误，还剩 {remainCount} 次机会。", "登录失败",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // 清空密码框
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
                else
                {
                    lblStatus.Text = "已锁定输入。";
                    MessageBox.Show("输入错误次数超过 3 次，已锁定输入。", "锁定",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);

                    // 锁定输入
                    txtUser.Enabled = false;
                    txtPassword.Enabled = false;
                    btnLogin.Enabled = false;
                }
            }
        }

        private void picVerify_Click(object sender, EventArgs e)
        {

        }

        private void hsbVerify_Scroll(object sender, ScrollEventArgs e)
        {

        }
    }
}
