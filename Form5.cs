using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CloseProgramDemo
{
    public partial class Form5 : Form
    {
        private int[] queens = new int[8];
        private int currentRow = 0;
        private int currentCol = 0;
        private bool solved = false;

        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        // 搜索状态
        private enum SearchState
        {
            Ready,      // 初始状态
            Running,    // 自动搜索中
            Paused,     // 已暂停
            Finished    // 已完成
        }

        private SearchState currentState = SearchState.Ready;

        private bool IsSafe(int row, int col)
        {
            for (int i = 0; i < row; i++)
            {
                int qCol = queens[i];

                // 同列冲突
                if (qCol == col)
                    return false;

                // 对角线冲突
                if (Math.Abs(i - row) == Math.Abs(qCol - col))
                    return false;
            }
            return true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (currentState == SearchState.Running)
            {
                StepDFS();
            }
        }

        public Form5()
        {
            InitializeComponent();

            timer.Interval = 500;   // 500毫秒走一步
            timer.Tick += Timer_Tick;

            InitGame();
            this.DoubleBuffered = true;
        }

        private void InitGame()
        {
            timer.Stop();

            for (int i = 0; i < 8; i++)
            {
                queens[i] = -1;
            }

            currentRow = 0;
            currentCol = 0;
            solved = false;
            currentState = SearchState.Ready;

            listBoxLog.Items.Clear();
            AddLog("系统已重置，准备开始搜索。");

            panel.Invalidate();
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            switch (currentState)
            {
                case SearchState.Ready:
                    btnStart.Enabled = true;
                    btnPauseContinue.Enabled = false;
                    btnNext.Enabled = true;
                    btnReset.Enabled = true;
                    break;

                case SearchState.Running:
                    btnStart.Enabled = false;
                    btnPauseContinue.Enabled = true;
                    btnNext.Enabled = false;
                    btnReset.Enabled = true;
                    break;

                case SearchState.Paused:
                    btnStart.Enabled = true;
                    btnPauseContinue.Enabled = false;
                    btnNext.Enabled = true;
                    btnReset.Enabled = true;
                    break;

                case SearchState.Finished:
                    btnStart.Enabled = false;
                    btnPauseContinue.Enabled = false;
                    btnNext.Enabled = false;
                    btnReset.Enabled = true;
                    break;
            }
        }

        private void AddLog(string msg)
        {
            listBoxLog.Items.Add(msg);

            if (listBoxLog.Items.Count > 0)
            {
                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            }
        }

        private void DrawBoard(Graphics g)
        {
            int cellSize = 50;

            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                for (int row = 0; row < 8; row++)
                {
                    for (int col = 0; col < 8; col++)
                    {
                        Rectangle rect = new Rectangle(col * cellSize, row * cellSize, cellSize, cellSize);

                        Brush brush = ((row + col) % 2 == 0) ? Brushes.Beige : Brushes.SaddleBrown;
                        g.FillRectangle(brush, rect);
                        g.DrawRectangle(Pens.Black, rect);

                        if (queens[row] == col)
                        {
                            using (Font font = new Font("Arial", 22, FontStyle.Bold))
                            {
                                g.DrawString("Q", font, Brushes.Red, rect, sf);
                            }
                        }
                    }
                }
            }
        }

        private void FinishSearch(bool success)
        {
            timer.Stop();
            currentState = SearchState.Finished;
            UpdateButtons();
            panel.Invalidate();

            if (success)
            {
                solved = true;
                AddLog("搜索完成：成功找到一个解。");
                MessageBox.Show("找到一个解！", "提示");
            }
            else
            {
                solved = false;
                AddLog("搜索结束：无解。");
                MessageBox.Show("无解！", "提示");
            }
        }

        private void panel_Paint(object sender, PaintEventArgs e)
        {
            DrawBoard(e.Graphics);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (currentState == SearchState.Ready || currentState == SearchState.Paused)
            {
                currentState = SearchState.Running;
                UpdateButtons();
                AddLog("开始/继续自动搜索。");
                timer.Start();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            InitGame();
        }

        private void listBoxLog_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void StepDFS()
        {
            if (currentState == SearchState.Finished)
            {
                return;
            }

            while (currentRow >= 0 && currentRow < 8)
            {
                // 从当前列开始尝试
                for (int col = currentCol; col < 8; col++)
                {
                    if (IsSafe(currentRow, col))
                    {
                        queens[currentRow] = col;
                        AddLog($"放置：第 {currentRow + 1} 行，第 {col + 1} 列");

                        currentRow++;
                        currentCol = 0;

                        panel.Invalidate();

                        // 找到一个完整解
                        if (currentRow == 8)
                        {
                            solved = true;
                            FinishSearch(true);
                        }

                        return; // 每次只执行一步
                    }
                }

                // 当前行没有合法位置，开始回溯
                queens[currentRow] = -1;
                currentRow--;

                if (currentRow < 0)
                {
                    solved = false;
                    FinishSearch(false);
                    return;
                }

                int prevCol = queens[currentRow];
                AddLog($"回溯：撤销第 {currentRow + 1} 行，第 {prevCol + 1} 列");

                queens[currentRow] = -1;
                currentCol = prevCol + 1;

                panel.Invalidate();
                return; // 回溯也作为一步展示
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentState == SearchState.Ready || currentState == SearchState.Paused)
            {
                StepDFS();
            }
        }

        private void btnPauseContinue_Click(object sender, EventArgs e)
        {
            if (currentState == SearchState.Running)
            {
                timer.Stop();
                currentState = SearchState.Paused;
                UpdateButtons();
                AddLog("已暂停自动搜索，可单步执行或点击“开始搜索”继续。");
            }
        }
    }
}
