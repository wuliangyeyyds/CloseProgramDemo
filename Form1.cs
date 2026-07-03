using System.Diagnostics;

namespace CloseProgramDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadProcesses();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LoadProcesses(string keyword = "")
        {
            listBoxProcesses.Items.Clear();

            Process[] allProcesses = Process.GetProcesses();
            keyword = keyword.Trim();

            foreach (Process p in allProcesses)
            {
                if (string.IsNullOrWhiteSpace(keyword) ||
                    p.ProcessName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    listBoxProcesses.Items.Add(p.ProcessName + " | PID=" + p.Id);
                }
            }

            if (listBoxProcesses.Items.Count == 0)
            {
                MessageBox.Show("没有找到匹配的进程。");
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void buttonCloseSelected_Click(object sender, EventArgs e)
        {
            if (listBoxProcesses.SelectedItem == null)
            {
                MessageBox.Show("请先选择一个进程。");
                return;
            }

            string selectedText = listBoxProcesses.SelectedItem.ToString();

            // 提取 PID
            int index = selectedText.LastIndexOf("PID=");
            if (index == -1)
            {
                MessageBox.Show("无法识别进程信息。");
                return;
            }

            string pidText = selectedText.Substring(index + 4);

            if (int.TryParse(pidText, out int pid))
            {
                try
                {
                    Process p = Process.GetProcessById(pid);

                    if (!p.HasExited)
                    {
                        bool result = p.CloseMainWindow();

                        if (!result)
                        {
                            DialogResult dr = MessageBox.Show(
                                "该进程无法正常关闭，是否强制结束？",
                                "提示",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (dr == DialogResult.Yes)
                            {
                                p.Kill();
                            }
                        }
                    }

                    MessageBox.Show("操作完成。");
                    LoadProcesses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("关闭失败：" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("PID 解析失败。");
            }
        }

        private void listBoxProcesses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKeyword_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string keyword = textBoxKeyword.Text;
            LoadProcesses(keyword);
        }

        private void labelSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
