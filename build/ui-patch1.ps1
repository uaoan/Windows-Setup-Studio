$ErrorActionPreference='Stop'
$f="D:\Code---Project\安装向导程序\src\common\UiKit.cs"
$c=Get-Content -LiteralPath $f -Raw -Encoding UTF8

$old = @'
    /// <summary>制作器统一配色。</summary>
    public static class Pal
    {
        public static readonly Color Bg = Color.FromArgb(237, 241, 247);
        public static readonly Color Card = Color.White;
        public static readonly Color Text = Color.FromArgb(16, 24, 40);
        public static readonly Color Sub = Color.FromArgb(100, 116, 139);
        public static readonly Color Faint = Color.FromArgb(148, 163, 184);
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color Accent2 = Color.FromArgb(124, 58, 237);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color FieldBg = Color.FromArgb(247, 249, 252);
        public static readonly Color FieldBorder = Color.FromArgb(226, 232, 240);
        public static readonly Color Ok = Color.FromArgb(16, 185, 129);
        public static readonly Color Danger = Color.FromArgb(225, 72, 77);
        public static readonly Color SideTop = Color.FromArgb(15, 23, 42);
        public static readonly Color SideBottom = Color.FromArgb(28, 39, 61);
    }
'@

$new = @'
    /// <summary>制作器统一配色（支持浅色 / 深色两套）。</summary>
    public static class Pal
    {
        public static Color Bg = Color.FromArgb(243, 246, 251);
        public static Color Card = Color.White;
        public static Color CardSoft = Color.FromArgb(248, 250, 253);
        public static Color Text = Color.FromArgb(15, 23, 42);
        public static Color Sub = Color.FromArgb(100, 116, 139);
        public static Color Faint = Color.FromArgb(148, 163, 184);
        public static Color Accent = Color.FromArgb(37, 99, 235);
        public static Color Accent2 = Color.FromArgb(124, 58, 237);
        public static Color Border = Color.FromArgb(229, 234, 242);
        public static Color FieldBg = Color.FromArgb(248, 250, 253);
        public static Color FieldBorder = Color.FromArgb(226, 232, 240);
        public static Color Ok = Color.FromArgb(16, 185, 129);
        public static Color Danger = Color.FromArgb(225, 72, 77);
        public static Color SideTop = Color.FromArgb(246, 249, 255);
        public static Color SideBottom = Color.FromArgb(233, 240, 252);
        public static Color SideText = Color.FromArgb(51, 65, 85);
        public static Color Chrome = Color.FromArgb(250, 252, 255);
        public static Color HeroTint = Color.FromArgb(240, 246, 255);
        public static bool IsDark = false;

        public static void Apply(bool dark)
        {
            IsDark = dark;
            if (dark)
            {
                Bg = Color.FromArgb(11, 17, 29);
                Card = Color.FromArgb(19, 27, 43);
                CardSoft = Color.FromArgb(15, 22, 36);
                Text = Color.FromArgb(232, 239, 249);
                Sub = Color.FromArgb(150, 165, 189);
                Faint = Color.FromArgb(110, 126, 150);
                Accent = Color.FromArgb(96, 141, 255);
                Accent2 = Color.FromArgb(140, 108, 255);
                Border = Color.FromArgb(36, 48, 70);
                FieldBg = Color.FromArgb(14, 22, 37);
                FieldBorder = Color.FromArgb(38, 51, 74);
                SideTop = Color.FromArgb(17, 24, 39);
                SideBottom = Color.FromArgb(12, 18, 30);
                SideText = Color.FromArgb(203, 215, 233);
                Chrome = Color.FromArgb(13, 20, 33);
                HeroTint = Color.FromArgb(16, 25, 43);
            }
            else
            {
                Bg = Color.FromArgb(243, 246, 251);
                Card = Color.White;
                CardSoft = Color.FromArgb(248, 250, 253);
                Text = Color.FromArgb(15, 23, 42);
                Sub = Color.FromArgb(100, 116, 139);
                Faint = Color.FromArgb(148, 163, 184);
                Accent = Color.FromArgb(37, 99, 235);
                Accent2 = Color.FromArgb(124, 58, 237);
                Border = Color.FromArgb(229, 234, 242);
                FieldBg = Color.FromArgb(248, 250, 253);
                FieldBorder = Color.FromArgb(226, 232, 240);
                SideTop = Color.FromArgb(246, 249, 255);
                SideBottom = Color.FromArgb(233, 240, 252);
                SideText = Color.FromArgb(51, 65, 85);
                Chrome = Color.FromArgb(250, 252, 255);
                HeroTint = Color.FromArgb(240, 246, 255);
            }
        }
    }
'@
$c=$c.Replace($old,$new)

# UiLabel 角色
$c=$c.Replace(@'
        private StringAlignment align = StringAlignment.Near;
'@, @'
        private StringAlignment align = StringAlignment.Near;
        private int role = 0;
'@)
$c=$c.Replace(@'
        public StringAlignment Align { get { return align; } set { align = value; Invalidate(); } }
'@, @'
        public StringAlignment Align { get { return align; } set { align = value; Invalidate(); } }
        /// <summary>0 自定义 ForeColor / 1 主文字 / 2 次级 / 3 弱 / 4 强调 / 5 白</summary>
        public int Role { get { return role; } set { role = value; Invalidate(); } }
'@)
$c=$c.Replace(@'
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Dr.Txt(e.Graphics, text, size, style, ForeColor,
'@, @'
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Color col = ForeColor;
            if (role == 1) col = Pal.Text;
            else if (role == 2) col = Pal.Sub;
            else if (role == 3) col = Pal.Faint;
            else if (role == 4) col = Pal.Accent;
            else if (role == 5) col = Color.White;
            Dr.Txt(e.Graphics, text, size, style, col,
'@)

# UiTiles 列数与高度可配置
$c=$c.Replace(@'
        private int selected;
        private int hover = -1;
        public event EventHandler Picked;
'@, @'
        private int selected;
        private int hover = -1;
        private int colsValue = 5;
        private float tileH = 51f;
        public event EventHandler Picked;
        public int Columns { get { return colsValue; } set { colsValue = value; Invalidate(); } }
        public float TileHeight { get { return tileH; } set { tileH = value; Invalidate(); } }
'@)
$c=$c.Replace(@'
            int cols = 5;
            float gap = 7, w = (Width - gap * (cols - 1)) / cols, h = 51;
            int col = i % cols, row = i / cols;
            return new RectangleF(col * (w + gap), row * (h + gap), w, h);
'@, @'
            int cols = colsValue;
            float gap = 7, w = (Width - gap * (cols - 1)) / cols, h = tileH;
            int col = i % cols, row = i / cols;
            return new RectangleF(col * (w + gap), row * (h + gap), w, h);
'@)

[IO.File]::WriteAllText($f,$c,(New-Object Text.UTF8Encoding($false)))
Write-Output "uikit patched"
