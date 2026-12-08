$ErrorActionPreference = 'Stop'
$f = "D:\Code---Project\安装向导程序\src\builder\Builder.cs"
$c = Get-Content -LiteralPath $f -Raw -Encoding UTF8

$cls = @'
    public sealed class MsgDialog : Form
    {
        private string title;
        private string body;
        private bool danger;
        private bool confirmMode;
        private int hover = -1;
        private Rectangle okRect, cancelRect;

        public MsgDialog(string title, string body, bool danger, bool confirmMode, string okText)
        {
            this.title = title;
            this.body = body;
            this.danger = danger;
            this.confirmMode = confirmMode;
            string ok = okText == null ? (confirmMode ? "确定" : "知道了") : okText;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = Color.White;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;

            Font fnt = new Font("Microsoft YaHei UI", 10.5f);
            int textH = TextRenderer.MeasureText(body, fnt, new Size(432, 2000),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            fnt.Dispose();
            int h = 64 + textH + 84;
            if (h < 208) h = 208;
            ClientSize = new Size(488, h);
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, Width, Height), 14)); } catch { }

            int btnRight = Width - 28;
            okRect = new Rectangle(btnRight - 96, Height - 62, 96, 38);
            if (confirmMode) cancelRect = new Rectangle(btnRight - 200, Height - 62, 96, 38);
            okTextValue = ok;

            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
                else if (e.KeyCode == Keys.Enter)
                {
                    DialogResult = confirmMode ? DialogResult.OK : DialogResult.OK;
                    Close();
                }
            };
        }

        private string okTextValue;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hv = -1;
            if (okRect.Contains(e.Location)) hv = 0;
            else if (confirmMode && cancelRect.Contains(e.Location)) hv = 1;
            if (hv != hover) { hover = hv; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (okRect.Contains(e.Location)) { DialogResult = DialogResult.OK; Close(); return; }
            if (confirmMode && cancelRect.Contains(e.Location)) { DialogResult = DialogResult.Cancel; Close(); return; }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Dr.Stroke(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 14, Pal.Border, 1f);

            Rectangle token = new Rectangle(28, 26, 20, 20);
            if (danger)
            {
                Dr.Fill(g, new RectangleF(token.X, token.Y, 20, 20), 10, Color.FromArgb(232, 90, 90));
                Dr.TextCentered(g, "!", 13f, FontStyle.Bold, Color.White, token);
            }
            else
            {
                Dr.Fill(g, new RectangleF(token.X, token.Y, 20, 20), 10, Pal.Accent);
                Dr.TextCentered(g, "i", 13f, FontStyle.Bold, Color.White, token);
            }

            Dr.Text(g, title, 15f, FontStyle.Bold, Pal.Text, new RectangleF(56, 24, Width - 90, 26));
            Dr.TxtWrap(g, body, 10.5f, FontStyle.Regular, Pal.Sub, new RectangleF(28, 58, Width - 56, Height - 130));

            Color okBg = hover == 0 ? (danger ? Color.FromArgb(206, 62, 62) : Color.FromArgb(84, 60, 230)) : (danger ? Color.FromArgb(232, 90, 90) : Pal.Accent);
            Dr.Fill(g, okRect, 9, okBg);
            Dr.TextCentered(g, okTextValue, 11.5f, FontStyle.Bold, Color.White, okRect);

            if (confirmMode)
            {
                Color cc = hover == 1 ? Color.FromArgb(244, 246, 250) : Color.FromArgb(250, 251, 253);
                Dr.Fill(g, cancelRect, 9, cc);
                Dr.Stroke(g, cancelRect, 9, Pal.Border, 1f);
                Dr.TextCentered(g, "取消", 11.5f, FontStyle.Regular, Pal.Sub, cancelRect);
            }
        }
    }

    public static class Msg
    {
        public static void Info(IWin32Window owner, string text, string title)
        {
            using (MsgDialog d = new MsgDialog(title, text, false, false, null)) d.ShowDialog(owner);
        }

        public static void Warn(IWin32Window owner, string text, string title)
        {
            using (MsgDialog d = new MsgDialog(title, text, true, false, null)) d.ShowDialog(owner);
        }

        public static bool Confirm(IWin32Window owner, string text, string title, string okText)
        {
            using (MsgDialog d = new MsgDialog(title, text, true, true, okText))
                return d.ShowDialog(owner) == DialogResult.OK;
        }
    }

'@

$s = $c.IndexOf('    public sealed class BuilderForm : Form')
if ($s -lt 0) { throw "no builderform" }
$c = $c.Substring(0, $s) + $cls + $c.Substring($s)

# 五参数 MessageBox -> Msg
$c = [regex]::Replace($c, 'MessageBox\.Show\(this, (.+?), ("(?:[^"\\]|\\.)*"), MessageBoxButtons\.OK, MessageBoxIcon\.\w+\);', 'Msg.Info(this, $1, $2);')
# 两参数
$c = [regex]::Replace($c, 'MessageBox\.Show\(this, (.+?), ("(?:[^"\\]|\\.)*")\);', 'Msg.Info(this, $1, $2);')
# 单参数
$c = [regex]::Replace($c, 'MessageBox\.Show\(this, (.+?)\);', 'Msg.Info(this, $1, "提示");')
$c = $c.Replace('MessageBox.Show(ex.Message);', 'Msg.Info(this, ex.Message, "错误");')

[IO.File]::WriteAllText($f, $c, (New-Object System.Text.UTF8Encoding($false)))
Write-Output "dialog+msg added"
