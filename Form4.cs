using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace CloseProgramDemo
{
    public partial class Form4 : Form
    {
        public class Card
        {
            public string Suit { get; set; }   // S H C D
            public string Rank { get; set; }   // A K Q J 10 ... 2
            public int Value { get; set; }     // 比较大小用

            public override string ToString()
            {
                return $"{Suit}_{Rank}";
            }
        }

        private List<Card> deck = new List<Card>();
        private List<Card> player1 = new List<Card>();
        private List<Card> player2 = new List<Card>();

        private bool[] openedP1 = new bool[5];
        private bool[] openedP2 = new bool[5];

        private int score1 = 0;
        private int score2 = 0;
        private int comparedCount = 0;

        // true 表示现在轮到玩家1
        private bool isPlayer1Turn = true;

        // 记录本轮玩家刚刚翻开的那张牌的下标
        private int selectedP1Index = -1;

        private Random rand = new Random();

        private PictureBox[] p1Pics;
        private PictureBox[] p2Pics;

        private string imageFolder;
        private string backImagePath;

        public Form4()
        {
            InitializeComponent();

            p1Pics = new PictureBox[] { picP1_0, picP1_1, picP1_2, picP1_3, picP1_4 };
            p2Pics = new PictureBox[] { picP2_0, picP2_1, picP2_2, picP2_3, picP2_4 };

            imageFolder = Path.GetFullPath(
                Path.Combine(Application.StartupPath, @"..\..\..\images")
            );
            backImagePath = Path.Combine(imageFolder, "back.png");

            InitPictureBoxSize();
            BindPictureBoxEvents();
            InitPictureBoxTags();

            if (File.Exists(backImagePath))
            {
                ShowBackImages();
            }

            lblResult.Text = "请点击开始游戏。";
        }

        private void InitPictureBoxTags()
        {
            for (int i = 0; i < 5; i++)
            {
                p1Pics[i].Tag = "P1_" + i;
                p2Pics[i].Tag = "P2_" + i;
            }
        }

        private void BindPictureBoxEvents()
        {
            for (int i = 0; i < 5; i++)
            {
                p1Pics[i].Click += CardPicture_Click;
                p2Pics[i].Click += CardPicture_Click;
            }
        }

        private void CardPicture_Click(object sender, EventArgs e)
        {
            if (player1.Count < 5 || player2.Count < 5)
            {
                MessageBox.Show("请先点击“开始游戏”发牌！");
                return;
            }

            PictureBox pic = sender as PictureBox;
            if (pic == null || pic.Tag == null) return;

            string tag = pic.Tag.ToString();   // 例如 P1_0 或 P2_3
            string[] parts = tag.Split('_');

            if (parts.Length != 2) return;

            string row = parts[0];
            int index = int.Parse(parts[1]);

            if (isPlayer1Turn)
            {
                // 当前轮到玩家1，只允许点第一行
                if (row != "P1")
                {
                    MessageBox.Show("现在请玩家1点击第一行的一张未翻开的牌！");
                    return;
                }

                if (openedP1[index])
                {
                    MessageBox.Show("这张牌已经翻开，不能重复翻开！");
                    return;
                }

                HandlePlayer1Click(index);
            }
            else
            {
                // 当前轮到玩家2，只允许点第二行
                if (row != "P2")
                {
                    MessageBox.Show("现在请玩家2点击第二行的一张未翻开的牌！");
                    return;
                }

                if (openedP2[index])
                {
                    MessageBox.Show("这张牌已经翻开，不能重复翻开！");
                    return;
                }

                HandlePlayer2Click(index);
            }
        }

        private void HandlePlayer1Click(int index)
        {
            try
            {
                string p1Path = GetCardImagePath(player1[index]);
                SetPictureImage(p1Pics[index], p1Path);

                openedP1[index] = true;
                selectedP1Index = index;

                // 防止重复点
                p1Pics[index].Enabled = false;

                isPlayer1Turn = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("翻开玩家1的牌失败：" + ex.Message);
            }
        }

        private void HandlePlayer2Click(int index)
        {
            try
            {
                if (selectedP1Index == -1)
                {
                    MessageBox.Show("请先让玩家1翻牌！");
                    return;
                }

                string p2Path = GetCardImagePath(player2[index]);
                SetPictureImage(p2Pics[index], p2Path);

                openedP2[index] = true;
                p2Pics[index].Enabled = false;

                // 开始比较
                Card card1 = player1[selectedP1Index];
                Card card2 = player2[index];

                string roundMessage = "";

                if (card1.Value > card2.Value)
                {
                    score1++;
                    roundMessage = $"第{comparedCount + 1}轮：玩家1获胜";
                }
                else if (card1.Value < card2.Value)
                {
                    score2++;
                    roundMessage = $"第{comparedCount + 1}轮：玩家2获胜";
                }
                else
                {
                    roundMessage = $"第{comparedCount + 1}轮：平局";
                }

                lblScore1.Text = $"玩家1得分：{score1}";
                lblScore2.Text = $"玩家2得分：{score2}";

                comparedCount++;
                selectedP1Index = -1;

                if (comparedCount == 5)
                {
                    lblResult.Text = roundMessage + "。";
                    if (score1 > score2)
                        MessageBox.Show("游戏结束：玩家1最终获胜！");
                    else if (score1 < score2)
                        MessageBox.Show("游戏结束：玩家2最终获胜！");
                    else
                        MessageBox.Show("游戏结束：双方平局！");
                }
                else
                {
                    isPlayer1Turn = true;
                    lblResult.Text = roundMessage + "。";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("翻开玩家2的牌失败：" + ex.Message);
            }
        }

        private void CreateDeck()
        {
            deck.Clear();

            string[] suits = { "spades", "hearts", "clubs", "diamonds" };
            string[] ranks = { "ace", "king", "queen", "jack", "10", "9", "8", "7", "6", "5", "4", "3", "2" };
            int[] values = { 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            for (int i = 0; i < suits.Length; i++)
            {
                for (int j = 0; j < ranks.Length; j++)
                {
                    deck.Add(new Card
                    {
                        Suit = suits[i],
                        Rank = ranks[j],
                        Value = values[j]
                    });
                }
            }
        }

        private void ShuffleDeck()
        {
            for (int i = 0; i < deck.Count; i++)
            {
                int j = rand.Next(i, deck.Count);
                Card temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }
        }

        private void DealCards()
        {
            player1.Clear();
            player2.Clear();

            for (int i = 0; i < 5; i++)
            {
                player1.Add(deck[i]);
            }

            for (int i = 5; i < 10; i++)
            {
                player2.Add(deck[i]);
            }
        }

        private string GetCardImagePath(Card card)
        {
            return Path.Combine(imageFolder, $"{card.Suit}_{card.Rank}.png");
        }

        private void InitPictureBoxSize()
        {
            for (int i = 0; i < 5; i++)
            {
                p1Pics[i].Width = 100;
                p1Pics[i].Height = 150;
                p1Pics[i].SizeMode = PictureBoxSizeMode.Normal;

                p2Pics[i].Width = 100;
                p2Pics[i].Height = 150;
                p2Pics[i].SizeMode = PictureBoxSizeMode.Normal;
            }
        }

        private Image LoadImageNoLock(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("找不到图片文件：" + path);
            }

            using (Image img = Image.FromFile(path))
            {
                int targetWidth = 100;
                int targetHeight = 150;

                Bitmap bmp = new Bitmap(targetWidth, targetHeight);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);

                    // 等比例缩放，避免图片被硬拉变形
                    double scaleX = (double)targetWidth / img.Width;
                    double scaleY = (double)targetHeight / img.Height;
                    double scale = Math.Min(scaleX, scaleY);

                    int newWidth = (int)(img.Width * scale);
                    int newHeight = (int)(img.Height * scale);

                    int x = (targetWidth - newWidth) / 2;
                    int y = (targetHeight - newHeight) / 2;

                    g.DrawImage(img, x, y, newWidth, newHeight);
                }

                return bmp;
            }
        }

        private void ShowBackImages()
        {
            for (int i = 0; i < 5; i++)
            {
                SetPictureImage(p1Pics[i], backImagePath);
                SetPictureImage(p2Pics[i], backImagePath);
            }
        }

        private void SetPictureImage(PictureBox pic, string path)
        {
            if (pic.Image != null)
            {
                pic.Image.Dispose();
                pic.Image = null;
            }

            pic.Image = LoadImageNoLock(path);
        }

        private void ResetGameState()
        {
            score1 = 0;
            score2 = 0;
            comparedCount = 0;

            openedP1 = new bool[5];
            openedP2 = new bool[5];

            isPlayer1Turn = true;
            selectedP1Index = -1;

            lblScore1.Text = "玩家1得分：0";
            lblScore2.Text = "玩家2得分：0";

            for (int i = 0; i < 5; i++)
            {
                p1Pics[i].Enabled = true;
                p2Pics[i].Enabled = true;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                CreateDeck();
                ShuffleDeck();
                DealCards();
                ResetGameState();
                ShowBackImages();

                lblResult.Text = "已发牌，游戏开始。";
            }
            catch (Exception ex)
            {
                MessageBox.Show("初始化游戏失败：" + ex.Message);
            }
        }

        private void picP1_0_Click(object sender, EventArgs e)
        {

        }

        private void picP1_1_Click(object sender, EventArgs e)
        {

        }

        private void lblScore1_Click(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void picP1_4_Click(object sender, EventArgs e)
        {

        }

        private void btnTexas_Click(object sender, EventArgs e)
        {
            FormTexasHoldem frm = new FormTexasHoldem();
            frm.ShowDialog();
        }
    }
}
