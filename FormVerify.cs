using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CloseProgramDemo
{
    public partial class FormVerify : Form
    {
        private bool isResetting = false;

        // 方案B：合成绘制，减少闪烁
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;   // WS_EX_COMPOSITED
                return cp;
            }
        }

        private Bitmap fullBmp;        // 缩放后的完整背景图（与 picBg 同尺寸）
        private Bitmap bgBmp;          // 带缺口的背景图
        private Bitmap blockBmp;       // 滑块图（带 padding）
        private Region pieceRegion;    // 不规则拼图块区域（在 pieceW×pieceH 坐标系内）

        private readonly Random rand = new Random();

        // 缺口主体大小（会根据 picBg 尺寸自动配置）
        private int blockW = 70;
        private int blockH = 70;

        // 为了显示“凸出去”的部分，给滑块留边距（会自动配置）
        private int piecePadding = 18;
        private int pieceW;
        private int pieceH;

        // 目标位置（主体矩形左上角，位于 fullBmp 坐标系）
        private int targetX;
        private int targetY;

        // 允许误差（会自动配置）
        private int tolerance = 8;

        public FormVerify()
        {
            InitializeComponent();

            EnableDoubleBuffer(picBg);
            EnableDoubleBuffer(picBlock);

            // 窗体双缓冲
            this.DoubleBuffered = true;
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            this.UpdateStyles();
        }

        private static void EnableDoubleBuffer(Control c)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(c, true, null);
        }

        private void FormVerify_Load(object sender, EventArgs e)
        {
            // 你说“拉伸就可以”，背景用 StretchImage
            picBg.SizeMode = PictureBoxSizeMode.StretchImage;

            // 滑块是裁剪出来的透明图，保持 Normal
            picBlock.SizeMode = PictureBoxSizeMode.Normal;

            picBlock.Parent = picBg;
            picBlock.BackColor = Color.Transparent;

            // 根据 picBg 尺寸自动配置滑块大小（适配 1000×562）
            ConfigurePuzzleSize();

            InitCaptcha();
        }

        // 根据 picBg 的尺寸自动配置滑块参数
        private void ConfigurePuzzleSize()
        {
            // 缺口主体大小：按背景高度比例
            int baseSize = (int)(picBg.Height * 0.18f);   // 562 -> 101
            baseSize = Math.Max(80, Math.Min(baseSize, 140));

            blockW = baseSize;
            blockH = baseSize;

            // padding：保持和原来差不多比例（18/70≈0.25）
            piecePadding = Math.Max(16, blockW / 4);      // 100 -> 25

            // 容错：随块大小变化
            tolerance = Math.Max(8, blockW / 10);         // 100 -> 10

            pieceW = blockW + piecePadding * 2;
            pieceH = blockH + piecePadding * 2;
        }

        // 初始化验证码
        private void InitCaptcha()
        {
            DisposeImages();

            // 找项目根目录下的 slider（且必须包含图片，避免被 bin 下空 slider 截胡）
            string sliderFolder = FindFolderUpwardsWithImages(Application.StartupPath, "slider");
            if (sliderFolder == null)
            {
                MessageBox.Show(
                    "未找到包含图片的 slider 文件夹。\n起点：\n" + Application.StartupPath +
                    "\n\n请确认项目根目录存在 slider 文件夹，且里面有 png/jpg/jpeg/bmp 图片。",
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            // 获取 slider 文件夹中的图片
            string[] imageFiles = Directory.GetFiles(sliderFolder, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (imageFiles.Length == 0)
            {
                MessageBox.Show("slider 文件夹中没有可用图片：\n" + sliderFolder,
                    "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            // 随机选一张图片，并拉伸缩放到 picBg 的尺寸（保证坐标一致）
            string imgPath = imageFiles[rand.Next(imageFiles.Length)];
            using (Bitmap raw = new Bitmap(imgPath))
            {
                fullBmp = ResizeTo(raw, picBg.Width, picBg.Height);
            }

            // 随机生成缺口位置（避免太靠边）
            int minX = piecePadding + 20;
            int maxX = fullBmp.Width - blockW - piecePadding - 20;

            int minY = piecePadding + 10;
            int maxY = fullBmp.Height - blockH - piecePadding - 10;

            if (maxX <= minX) maxX = minX + 1;
            if (maxY <= minY) maxY = minY + 1;

            targetX = rand.Next(minX, maxX + 1);
            targetY = rand.Next(minY, maxY + 1);

            // 原图中要裁剪的区域要变大（包含 padding）
            Rectangle srcRect = new Rectangle(
                targetX - piecePadding,
                targetY - piecePadding,
                pieceW,
                pieceH
            );

            // 生成不规则拼图块（在 pieceW×pieceH 坐标系中）
            pieceRegion = BuildPieceRegion();

            // 裁剪滑块图（透明背景）
            blockBmp = new Bitmap(pieceW, pieceH, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(blockBmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.Clear(Color.Transparent);

                g.SetClip(pieceRegion, CombineMode.Replace);
                g.DrawImage(fullBmp,
                    new Rectangle(0, 0, pieceW, pieceH),
                    srcRect,
                    GraphicsUnit.Pixel);
                g.ResetClip();
            }

            // 生成带缺口背景图
            bgBmp = new Bitmap(fullBmp);
            using (Graphics g = Graphics.FromImage(bgBmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Region hole = pieceRegion.Clone())
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(230, Color.Gray)))
                {
                    // pieceRegion 是在带 padding 的坐标系里生成的
                    // 平移到背景图上时要减去 padding
                    hole.Translate(targetX - piecePadding, targetY - piecePadding);
                    g.FillRegion(brush, hole);
                }
            }

            // 显示背景
            picBg.Image = bgBmp;

            // 显示滑块
            picBlock.Image = blockBmp;
            picBlock.Width = pieceW;
            picBlock.Height = pieceH;

            picBlock.Left = 0;
            picBlock.Top = targetY - piecePadding;
            picBlock.BringToFront();

            // 初始化滚动条
            hsbVerify.Minimum = 0;
            hsbVerify.SmallChange = 1;
            hsbVerify.LargeChange = 10;
            hsbVerify.Maximum = fullBmp.Width - pieceW + hsbVerify.LargeChange - 1;
            hsbVerify.Value = 0;

            lblTip.Text = "拖动滑块完成验证";
        }

        // 从 startPath 往上找 folderName，并且要求该文件夹里至少有一张图片
        private static string FindFolderUpwardsWithImages(string startPath, string folderName)
        {
            DirectoryInfo dir = new DirectoryInfo(startPath);

            for (int i = 0; i < 10 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, folderName);
                if (Directory.Exists(candidate))
                {
                    bool hasImage = Directory.EnumerateFiles(candidate, "*.*", SearchOption.TopDirectoryOnly)
                        .Any(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                               || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                               || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                               || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase));

                    if (hasImage) return candidate;
                }

                dir = dir.Parent;
            }

            return null;
        }

        // 拉伸缩放到指定尺寸（与你的“拉伸就可以”一致）
        private static Bitmap ResizeTo(Image src, int width, int height)
        {
            Bitmap dst = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(src, 0, 0, width, height);
            }
            return dst;
        }

        // 构造不规则拼图块区域（主体矩形在 padding 内）
        private Region BuildPieceRegion()
        {
            Region region = new Region(new Rectangle(piecePadding, piecePadding, blockW, blockH));

            // 凸起/凹陷半径随 blockW 缩放
            int rMin = Math.Max(10, blockW / 7);         // 100 -> 14
            int rMax = Math.Max(rMin + 1, blockW / 5);   // 100 -> 20
            int r = rand.Next(rMin, rMax + 1);

            // 上
            ApplyKnob(region,
                new Rectangle(piecePadding + blockW / 2 - r, piecePadding - r, 2 * r, 2 * r),
                rand.Next(2) == 0);

            // 右
            ApplyKnob(region,
                new Rectangle(piecePadding + blockW - r, piecePadding + blockH / 2 - r, 2 * r, 2 * r),
                rand.Next(2) == 0);

            // 下
            ApplyKnob(region,
                new Rectangle(piecePadding + blockW / 2 - r, piecePadding + blockH - r, 2 * r, 2 * r),
                rand.Next(2) == 0);

            // 左
            ApplyKnob(region,
                new Rectangle(piecePadding - r, piecePadding + blockH / 2 - r, 2 * r, 2 * r),
                rand.Next(2) == 0);

            return region;
        }

        // outward=true 凸起；false 凹陷
        private void ApplyKnob(Region baseRegion, Rectangle knobRect, bool outward)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(knobRect);
                if (outward) baseRegion.Union(path);
                else baseRegion.Exclude(path);
            }
        }

        // 拖动过程中移动滑块
        private void hsbVerify_Scroll(object sender, ScrollEventArgs e)
        {
            if (isResetting) return;

            picBlock.Left = hsbVerify.Value;

            if (e.Type == ScrollEventType.EndScroll)
            {
                int correctLeft = targetX - piecePadding;
                int diff = Math.Abs(picBlock.Left - correctLeft);

                if (diff <= tolerance)
                {
                    lblTip.Text = "移动滑块验证通过";
                    MessageBox.Show("验证通过！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblTip.Text = "位置不正确请重试";
                    MessageBox.Show("位置不正确，请重试。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    BeginInvoke(new Action(() =>
                    {
                        isResetting = true;
                        hsbVerify.Enabled = false;

                        InitCaptcha();

                        hsbVerify.Enabled = true;
                        isResetting = false;
                    }));
                }
            }
        }

        // 释放图片资源
        private void DisposeImages()
        {
            picBg.Image = null;
            picBlock.Image = null;

            if (pieceRegion != null)
            {
                pieceRegion.Dispose();
                pieceRegion = null;
            }

            if (fullBmp != null)
            {
                fullBmp.Dispose();
                fullBmp = null;
            }

            if (bgBmp != null)
            {
                bgBmp.Dispose();
                bgBmp = null;
            }

            if (blockBmp != null)
            {
                blockBmp.Dispose();
                blockBmp = null;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposeImages();
            base.OnFormClosed(e);
        }

        private void lblTip_Click(object sender, EventArgs e) { }
        private void picBlock_Click(object sender, EventArgs e) { }
    }
}