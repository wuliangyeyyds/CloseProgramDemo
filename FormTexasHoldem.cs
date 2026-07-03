using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace CloseProgramDemo
{
    public partial class FormTexasHoldem : Form
    {
        public class Card
        {
            public string Suit { get; set; }
            public string Rank { get; set; }
            public int Value { get; set; }

            public override string ToString()
            {
                return $"{Suit}_{Rank}";
            }
        }

        public class HandResult
        {
            public int HandRank { get; set; }              // 牌型等级，越大越强
            public string HandName { get; set; }           // 牌型名称
            public List<int> CompareValues { get; set; }   // 同牌型时逐项比较
        }

        private enum GameStage
        {
            NotStarted,
            PreFlop,
            Flop,
            Turn,
            River,
            Showdown
        }

        private List<Card> deck = new List<Card>();
        private List<Card> player1 = new List<Card>();
        private List<Card> player2 = new List<Card>();
        private List<Card> community = new List<Card>();

        private PictureBox[] p1Pics;
        private PictureBox[] p2Pics;
        private PictureBox[] communityPics;

        private Random rand = new Random();
        private GameStage currentStage = GameStage.NotStarted;

        private string imageFolder;
        private string backImagePath;

        public FormTexasHoldem()
        {
            InitializeComponent();

            p1Pics = new PictureBox[] { picP1_0, picP1_1 };
            p2Pics = new PictureBox[] { picP2_0, picP2_1 };
            communityPics = new PictureBox[] { picC_0, picC_1, picC_2, picC_3, picC_4 };

            imageFolder = Path.GetFullPath(
                Path.Combine(Application.StartupPath, @"..\..\..\images")
            );
            backImagePath = Path.Combine(imageFolder, "back.png");

            InitPictureBoxStyle();
            InitLabels();

            ShowAllBackImages();

            btnNextStage.Enabled = false;
        }

        private void ShowAllBackImages()
        {
            for (int i = 0; i < 2; i++)
            {
                SetPictureImage(p1Pics[i], backImagePath);
                SetPictureImage(p2Pics[i], backImagePath);
            }

            for (int i = 0; i < 5; i++)
            {
                SetPictureImage(communityPics[i], backImagePath);
            }
        }

        private void InitPictureBoxStyle()
        {
            foreach (PictureBox pic in p1Pics)
            {
                pic.Width = 100;
                pic.Height = 150;
                pic.SizeMode = PictureBoxSizeMode.Normal;
                pic.BorderStyle = BorderStyle.FixedSingle;
            }

            foreach (PictureBox pic in p2Pics)
            {
                pic.Width = 100;
                pic.Height = 150;
                pic.SizeMode = PictureBoxSizeMode.Normal;
                pic.BorderStyle = BorderStyle.FixedSingle;
            }

            foreach (PictureBox pic in communityPics)
            {
                pic.Width = 100;
                pic.Height = 150;
                pic.SizeMode = PictureBoxSizeMode.Normal;
                pic.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void InitLabels()
        {
            lblStage.Text = "当前阶段：未开始";
            lblInfo.Text = "请点击“开始发牌”。";
            lblP1Hand.Text = "牌型：未揭晓";
            lblP2Hand.Text = "牌型：未揭晓";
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

        private void DealTexasCards()
        {
            player1.Clear();
            player2.Clear();
            community.Clear();

            // 两名玩家各两张底牌
            player1.Add(deck[0]);
            player2.Add(deck[1]);
            player1.Add(deck[2]);
            player2.Add(deck[3]);

            // 模拟德州扑克烧牌流程
            // deck[4] 视为烧牌
            community.Add(deck[5]);
            community.Add(deck[6]);
            community.Add(deck[7]);

            // deck[8] 视为烧牌
            community.Add(deck[9]);

            // deck[10] 视为烧牌
            community.Add(deck[11]);
        }

        private string GetCardImagePath(Card card)
        {
            return Path.Combine(imageFolder, $"{card.Suit}_{card.Rank}.png");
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

                    // 直接拉伸到 100×150，不保留原比例
                    g.DrawImage(img, 0, 0, targetWidth, targetHeight);
                }

                return bmp;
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

        private void ShowPlayerHoleCards()
        {
            for (int i = 0; i < 2; i++)
            {
                SetPictureImage(p1Pics[i], GetCardImagePath(player1[i]));
                SetPictureImage(p2Pics[i], GetCardImagePath(player2[i]));
            }
        }

        private void ShowCommunityBacks()
        {
            for (int i = 0; i < 5; i++)
            {
                SetPictureImage(communityPics[i], backImagePath);
            }
        }

        private void RevealFlop()
        {
            for (int i = 0; i < 3; i++)
            {
                SetPictureImage(communityPics[i], GetCardImagePath(community[i]));
            }
        }

        private void RevealTurn()
        {
            SetPictureImage(communityPics[3], GetCardImagePath(community[3]));
        }

        private void RevealRiver()
        {
            SetPictureImage(communityPics[4], GetCardImagePath(community[4]));
        }

        private void ResetDisplay()
        {
            lblP1Hand.Text = "牌型：未揭晓";
            lblP2Hand.Text = "牌型：未揭晓";
            lblStage.Text = "当前阶段：未开始";
            lblInfo.Text = "请点击“开始发牌”。";

            foreach (PictureBox pic in p1Pics)
            {
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                    pic.Image = null;
                }
            }

            foreach (PictureBox pic in p2Pics)
            {
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                    pic.Image = null;
                }
            }

            foreach (PictureBox pic in communityPics)
            {
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                    pic.Image = null;
                }
            }

            currentStage = GameStage.NotStarted;
            btnNextStage.Enabled = false;
        }

        private HandResult GetBestHand(List<Card> sevenCards)
        {
            HandResult best = null;

            for (int a = 0; a < sevenCards.Count - 4; a++)
            {
                for (int b = a + 1; b < sevenCards.Count - 3; b++)
                {
                    for (int c = b + 1; c < sevenCards.Count - 2; c++)
                    {
                        for (int d = c + 1; d < sevenCards.Count - 1; d++)
                        {
                            for (int e = d + 1; e < sevenCards.Count; e++)
                            {
                                List<Card> combo = new List<Card>
                        {
                            sevenCards[a],
                            sevenCards[b],
                            sevenCards[c],
                            sevenCards[d],
                            sevenCards[e]
                        };

                                HandResult result = EvaluateFiveCards(combo);

                                if (best == null || CompareHandResult(result, best) > 0)
                                {
                                    best = result;
                                }
                            }
                        }
                    }
                }
            }

            return best;
        }

        private HandResult EvaluateFiveCards(List<Card> cards)
        {
            List<int> valuesDesc = cards.Select(c => c.Value)
                                        .OrderByDescending(v => v)
                                        .ToList();

            bool isFlush = cards.All(c => c.Suit == cards[0].Suit);
            int straightHigh = GetStraightHighCard(cards);
            bool isStraight = straightHigh > 0;

            var groups = cards.GroupBy(c => c.Value)
                              .Select(g => new { Value = g.Key, Count = g.Count() })
                              .OrderByDescending(g => g.Count)
                              .ThenByDescending(g => g.Value)
                              .ToList();

            // 皇家同花顺 / 同花顺
            if (isFlush && isStraight)
            {
                if (straightHigh == 14)
                {
                    return new HandResult
                    {
                        HandRank = 10,
                        HandName = "皇家同花顺",
                        CompareValues = new List<int> { 14 }
                    };
                }
                else
                {
                    return new HandResult
                    {
                        HandRank = 9,
                        HandName = "同花顺",
                        CompareValues = new List<int> { straightHigh }
                    };
                }
            }

            // 四条
            if (groups[0].Count == 4)
            {
                return new HandResult
                {
                    HandRank = 8,
                    HandName = "四条",
                    CompareValues = new List<int> { groups[0].Value, groups[1].Value }
                };
            }

            // 葫芦
            if (groups[0].Count == 3 && groups[1].Count == 2)
            {
                return new HandResult
                {
                    HandRank = 7,
                    HandName = "葫芦",
                    CompareValues = new List<int> { groups[0].Value, groups[1].Value }
                };
            }

            // 同花
            if (isFlush)
            {
                return new HandResult
                {
                    HandRank = 6,
                    HandName = "同花",
                    CompareValues = valuesDesc
                };
            }

            // 顺子
            if (isStraight)
            {
                return new HandResult
                {
                    HandRank = 5,
                    HandName = "顺子",
                    CompareValues = new List<int> { straightHigh }
                };
            }

            // 三条
            if (groups[0].Count == 3)
            {
                List<int> kickers = groups.Where(g => g.Count == 1)
                                          .Select(g => g.Value)
                                          .OrderByDescending(v => v)
                                          .ToList();

                List<int> compare = new List<int> { groups[0].Value };
                compare.AddRange(kickers);

                return new HandResult
                {
                    HandRank = 4,
                    HandName = "三条",
                    CompareValues = compare
                };
            }

            // 两对
            if (groups[0].Count == 2 && groups[1].Count == 2)
            {
                int highPair = Math.Max(groups[0].Value, groups[1].Value);
                int lowPair = Math.Min(groups[0].Value, groups[1].Value);
                int kicker = groups[2].Value;

                return new HandResult
                {
                    HandRank = 3,
                    HandName = "两对",
                    CompareValues = new List<int> { highPair, lowPair, kicker }
                };
            }

            // 一对
            if (groups[0].Count == 2)
            {
                int pairValue = groups[0].Value;
                List<int> kickers = groups.Where(g => g.Count == 1)
                                          .Select(g => g.Value)
                                          .OrderByDescending(v => v)
                                          .ToList();

                List<int> compare = new List<int> { pairValue };
                compare.AddRange(kickers);

                return new HandResult
                {
                    HandRank = 2,
                    HandName = "一对",
                    CompareValues = compare
                };
            }

            // 高牌
            return new HandResult
            {
                HandRank = 1,
                HandName = "高牌",
                CompareValues = valuesDesc
            };
        }

        private int GetStraightHighCard(List<Card> cards)
        {
            List<int> values = cards.Select(c => c.Value)
                                    .Distinct()
                                    .OrderBy(v => v)
                                    .ToList();

            if (values.Count != 5)
                return 0;

            bool normalStraight = true;
            for (int i = 0; i < 4; i++)
            {
                if (values[i + 1] - values[i] != 1)
                {
                    normalStraight = false;
                    break;
                }
            }

            if (normalStraight)
                return values[4];

            // A 2 3 4 5
            if (values.SequenceEqual(new List<int> { 2, 3, 4, 5, 14 }))
                return 5;

            return 0;
        }

        private int CompareHandResult(HandResult a, HandResult b)
        {
            if (a.HandRank != b.HandRank)
                return a.HandRank.CompareTo(b.HandRank);

            int len = Math.Min(a.CompareValues.Count, b.CompareValues.Count);

            for (int i = 0; i < len; i++)
            {
                if (a.CompareValues[i] != b.CompareValues[i])
                    return a.CompareValues[i].CompareTo(b.CompareValues[i]);
            }

            return 0;
        }

        private void DoShowdown()
        {
            List<Card> all1 = new List<Card>();
            all1.AddRange(player1);
            all1.AddRange(community);

            List<Card> all2 = new List<Card>();
            all2.AddRange(player2);
            all2.AddRange(community);

            HandResult best1 = GetBestHand(all1);
            HandResult best2 = GetBestHand(all2);

            lblP1Hand.Text = "牌型：" + best1.HandName;
            lblP2Hand.Text = "牌型：" + best2.HandName;

            int cmp = CompareHandResult(best1, best2);

            if (cmp > 0)
            {
                lblInfo.Text = "摊牌结束：玩家1获胜！";
                MessageBox.Show("摊牌结束：玩家1获胜！");
            }
            else if (cmp < 0)
            {
                lblInfo.Text = "摊牌结束：玩家2获胜！";
                MessageBox.Show("摊牌结束：玩家2获胜！");
            }
            else
            {
                lblInfo.Text = "摊牌结束：平局！";
                MessageBox.Show("摊牌结束：平局！");
            }
        }

        private void pnlControl_Paint(object sender, PaintEventArgs e)
        {

        }

        private void grpPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void btnNextStage_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentStage == GameStage.NotStarted)
                {
                    MessageBox.Show("请先点击“开始发牌”！");
                    return;
                }

                if (currentStage == GameStage.PreFlop)
                {
                    RevealFlop();
                    currentStage = GameStage.Flop;
                    lblStage.Text = "当前阶段：翻牌";
                    lblInfo.Text = "前3张公共牌已翻开。";
                }
                else if (currentStage == GameStage.Flop)
                {
                    RevealTurn();
                    currentStage = GameStage.Turn;
                    lblStage.Text = "当前阶段：转牌";
                    lblInfo.Text = "第4张公共牌已翻开。";
                }
                else if (currentStage == GameStage.Turn)
                {
                    RevealRiver();
                    currentStage = GameStage.River;
                    lblStage.Text = "当前阶段：河牌";
                    lblInfo.Text = "第5张公共牌已翻开。";
                }
                else if (currentStage == GameStage.River)
                {
                    currentStage = GameStage.Showdown;
                    lblStage.Text = "当前阶段：摊牌";
                    DoShowdown();
                    btnNextStage.Enabled = false;
                }
                else
                {
                    MessageBox.Show("本局已经结束，请重新开始。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("进入下一阶段失败：" + ex.Message);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                ResetDisplay();

                CreateDeck();
                ShuffleDeck();
                DealTexasCards();

                ShowPlayerHoleCards();
                ShowCommunityBacks();

                currentStage = GameStage.PreFlop;

                lblP1Hand.Text = "牌型：未揭晓";
                lblP2Hand.Text = "牌型：未揭晓";
                lblStage.Text = "当前阶段：翻牌前";
                lblInfo.Text = "已发底牌，请点击“下一阶段”。";

                btnNextStage.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("开始发牌失败：" + ex.Message);
            }
        }

        private void lblStage_Click(object sender, EventArgs e)
        {

        }

        private void lblInfo_Click(object sender, EventArgs e)
        {

        }

        private void picP1_0_Click(object sender, EventArgs e)
        {

        }

        private void picP1_1_Click(object sender, EventArgs e)
        {

        }

        private void lblP1Title_Click(object sender, EventArgs e)
        {

        }

        private void lblP1Hand_Click(object sender, EventArgs e)
        {

        }

        private void grpCommunity_Enter(object sender, EventArgs e)
        {

        }

        private void lblP2Title_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void lblP2Hand_Click(object sender, EventArgs e)
        {

        }

        private void picC_0_Click(object sender, EventArgs e)
        {

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            ResetDisplay();

            deck.Clear();
            player1.Clear();
            player2.Clear();
            community.Clear();
        }
    }
}