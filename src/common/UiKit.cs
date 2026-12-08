using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YoumuSetup.Builder
{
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

    internal static class Dr
    {
        public static GraphicsPath Round(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d < 2f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Fill(Graphics g, RectangleF r, float radius, Color c)
        {
            using (GraphicsPath p = Round(r, radius))
            using (SolidBrush b = new SolidBrush(c))
                g.FillPath(b, p);
        }

        public static void Stroke(Graphics g, RectangleF r, float radius, Color c, float w)
        {
            using (GraphicsPath p = Round(r, radius))
            using (Pen pen = new Pen(c, w))
                g.DrawPath(pen, p);
        }

        public static void Shadow(Graphics g, RectangleF r, int depth)
        {
            for (int i = depth; i >= 1; i--)
            {
                RectangleF rr = new RectangleF(r.X - i, r.Y + i * 0.5f, r.Width + i * 2, r.Height + i * 2);
                using (GraphicsPath p = Round(rr, 16 + i))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(4 + i, 15, 23, 42)))
                    g.FillPath(b, p);
            }
        }

        public static float Width(Graphics g, string s, float size, FontStyle style)
        {
            if (string.IsNullOrEmpty(s)) return 0f;
            using (Font f = new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Pixel))
                return g.MeasureString(s, f).Width;
        }

        public static void Txt(Graphics g, string s, float size, FontStyle style, Color c,
            RectangleF r, StringAlignment h, StringAlignment v)
        {
            if (string.IsNullOrEmpty(s)) return;
            using (Font f = new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Pixel))
            using (SolidBrush b = new SolidBrush(c))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = h;
                sf.LineAlignment = v;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(s, f, b, r, sf);
            }
        }

        public static void TxtWrap(Graphics g, string s, float size, FontStyle style, Color c, RectangleF r)
        {
            using (Font f = new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Pixel))
            using (SolidBrush b = new SolidBrush(c))
            using (StringFormat sf = new StringFormat())
            {
                sf.Trimming = StringTrimming.EllipsisWord;
                sf.FormatFlags = StringFormatFlags.LineLimit;
                g.DrawString(s, f, b, r, sf);
            }
        }
    }

    // ---------------------------------------------------------------- 卡片

    public class UiCard : Control
    {
        public string Title = "";
        public string Sub = "";
        public Color AccentBar = Color.Empty;

        public UiCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2, Height - 2);
            Dr.Shadow(g, r, 4);
            Dr.Fill(g, r, 14, Pal.Card);
            Dr.Stroke(g, r, 14, Pal.Border, 1f);
            if (!AccentBar.IsEmpty)
                Dr.Fill(g, new RectangleF(0, 0, 4, Height), 4, AccentBar);

            if (Title.Length > 0)
                Dr.Txt(g, Title, 13.5f, FontStyle.Bold, Pal.Text, new RectangleF(18, 12, Width - 36, 22),
                    StringAlignment.Near, StringAlignment.Near);
            if (Sub.Length > 0)
                Dr.Txt(g, Sub, 10f, FontStyle.Regular, Pal.Faint, new RectangleF(18, 34, Width - 36, 14),
                    StringAlignment.Near, StringAlignment.Near);
        }
    }

    // ---------------------------------------------------------------- 按钮

    public class UiButton : Control
    {
        public bool Primary;
        public bool Danger;
        public bool Subtle;
        public bool Flat;
        public bool IsHero;
        public string Glyph = "";
        public string SubText = "";
        public int Radius = 10;
        private bool hover, down;

        public UiButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft YaHei UI", 9f);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            if (down) r = new RectangleF(0.5f, 1.5f, Width - 1, Height - 1);

            float size = Height >= 40 ? 13f : 12f;
            if (Flat)
            {
                Color fc = Danger ? Pal.Danger : (hover ? Pal.Accent : Pal.Sub);
                if (Glyph.Length > 0)
                {

                    YoumuSetup.Builder.Glyph.Draw(g, Glyph, new RectangleF(2, (Height - 15) / 2f, 15, 15), fc, 1.4f);
                    Dr.Txt(g, Text, 9.5f, FontStyle.Regular, fc, new RectangleF(21, 0, Width - 23, Height), StringAlignment.Near, StringAlignment.Center);
                }
                else Dr.Txt(g, Text, 9.5f, FontStyle.Regular, fc, r, StringAlignment.Center, StringAlignment.Center);
                return;
            }
            if (Primary)
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Pal.Accent, Pal.Accent2, 0f))
                    g.FillPath(b, Dr.Round(r, Radius));
                if (hover)
                    Dr.Fill(g, r, Radius, Color.FromArgb(20, Color.White));
                if (IsHero)
                {
                    RectangleF circle = new RectangleF(18, (Height - 46) / 2f, 46, 46);
                    Dr.Fill(g, circle, 23, Color.FromArgb(46, 255, 255, 255));
                    YoumuSetup.Builder.Glyph.Draw(g, Glyph.Length > 0 ? Glyph : "rocket",
                        new RectangleF(circle.X + 13, circle.Y + 13, 20, 20), Color.White, 1.6f);
                    Dr.Txt(g, Text, 13.5f, FontStyle.Bold, Color.White, new RectangleF(78, Height / 2f - 26, Width - 92, 26),
                        StringAlignment.Near, StringAlignment.Center);
                    Dr.Txt(g, SubText, 10f, FontStyle.Regular, Color.FromArgb(228, 236, 255),
                        new RectangleF(78, Height / 2f + 2, Width - 92, 22), StringAlignment.Near, StringAlignment.Center);
                    return;
                }
                if (Glyph.Length > 0)
                {
                    YoumuSetup.Builder.Glyph.Draw(g, Glyph, new RectangleF(14, (Height - 17) / 2f, 17, 17), Color.White, 1.5f);
                    Dr.Txt(g, Text, size, FontStyle.Bold, Color.White, new RectangleF(26, 0, Width - 38, Height), StringAlignment.Center, StringAlignment.Center);
                }
                else Dr.Txt(g, Text, size, FontStyle.Bold, Color.White, r, StringAlignment.Center, StringAlignment.Center);
            }
            else
            {
                Color bg = Danger
                    ? (hover ? Color.FromArgb(254, 242, 242) : (Pal.IsDark ? Color.FromArgb(40, 24, 30) : Color.White))
                    : (hover ? (Pal.IsDark ? Color.FromArgb(34, 46, 68) : Color.FromArgb(246, 249, 255)) : Pal.Card);
                Dr.Fill(g, r, Radius, bg);
                Dr.Stroke(g, r, Radius, Danger ? Color.FromArgb(252, 165, 165) : Pal.Border, 1f);
                Color fg = Danger ? Pal.Danger : (Subtle ? Pal.Sub : Pal.Text);
                if (Glyph.Length > 0)
                {
                    YoumuSetup.Builder.Glyph.Draw(g, Glyph, new RectangleF(12, (Height - 16) / 2f, 16, 16), fg, 1.4f);
                    Dr.Txt(g, Text, size, FontStyle.Regular, fg, new RectangleF(24, 0, Width - 34, Height), StringAlignment.Center, StringAlignment.Center);
                }
                else Dr.Txt(g, Text, size, FontStyle.Regular, fg, r, StringAlignment.Center, StringAlignment.Center);
            }
        }
    }

    // ---------------------------------------------------------------- 开关

    public class UiToggle : Control
    {
        public bool Checked = true;
        public string Hint = "";
        private bool hover;
        public event EventHandler CheckedChanged;

        public UiToggle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        public void SetChecked(bool v)
        {
            if (Checked == v) return;
            Checked = v;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location))
            {
                Checked = !Checked;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            RectangleF track = new RectangleF(0, (Height - 22) / 2f, 40, 22);
            if (Checked)
            {
                using (LinearGradientBrush b = new LinearGradientBrush(track, Pal.Accent, Pal.Accent2, 0f))
                    g.FillPath(b, Dr.Round(track, 11));
            }
            else
            {
                Dr.Fill(g, track, 11, hover ? Color.FromArgb(226, 232, 240) : Color.FromArgb(233, 238, 245));
                Dr.Stroke(g, track, 11, Pal.Border, 1f);
            }
            float kx = Checked ? track.Right - 19 : track.X + 3;
            RectangleF knob = new RectangleF(kx, track.Y + 3, 16, 16);
            Dr.Fill(g, knob, 8, Color.White);

            Dr.Txt(g, Text, 12.5f, FontStyle.Regular, Checked ? Pal.Text : Pal.Sub,
                new RectangleF(52, 0, Width - 52, Height), StringAlignment.Near, StringAlignment.Center);
            if (Hint.Length > 0 && Width > 300)
                Dr.Txt(g, Hint, 10.5f, FontStyle.Regular, Pal.Faint,
                    new RectangleF(Width - 150, 0, 146, Height), StringAlignment.Far, StringAlignment.Center);
        }
    }

    // ---------------------------------------------------------------- 输入框（圆角自绘外壳 + 原生输入承载）

    public class UiField : Control
    {
        private TextBox box;
        private string placeholder = "";
        private bool hover, focused;
        private bool readOnly;

        public event EventHandler ValueChanged;

        public UiField()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;

            box = new TextBox();
            box.BorderStyle = BorderStyle.None;
            box.Font = new Font("Microsoft YaHei UI", 10.5f);
            box.BackColor = Pal.FieldBg;
            box.ForeColor = Pal.Text;
            box.TextChanged += delegate { if (ValueChanged != null) ValueChanged(this, EventArgs.Empty); };
            box.GotFocus += delegate { focused = true; SyncBox(); Invalidate(); };
            box.LostFocus += delegate { focused = false; SyncBox(); Invalidate(); };
            Controls.Add(box);
            Height = 38;
        }

        public bool ReadOnlyField
        {
            get { return readOnly; }
            set { readOnly = value; box.ReadOnly = value; box.TabStop = !value; Invalidate(); }
        }

        public string Placeholder
        {
            get { return placeholder; }
            set { placeholder = value; Invalidate(); }
        }

        public string Value
        {
            get { return box.Text; }
            set { box.Text = value ?? ""; SyncBox(); Invalidate(); }
        }

        public void RefreshTheme()
        {
            if (box == null) return;
            box.BackColor = Pal.FieldBg;
            box.ForeColor = Pal.Text;
        }

        public TextBox Inner { get { return box; } }

        public void FocusBox() { SyncBox(); box.Focus(); box.SelectAll(); }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (box == null) return;
            box.SetBounds(14, (Height - box.PreferredHeight) / 2, Math.Max(20, Width - 30), box.PreferredHeight);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        private void SyncBox()
        {
            if (box == null) return;
            box.Visible = !readOnly && (focused || box.Text.Length > 0);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!readOnly)
            {
                SyncBox();
                box.Visible = true;
                box.Focus();
            }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            Dr.Fill(g, r, 10, readOnly ? Pal.CardSoft : Pal.FieldBg);
            Dr.Stroke(g, r, 10, focused ? Pal.Accent : (hover ? Color.FromArgb(203, 213, 225) : Pal.FieldBorder), 1f);
            if (focused)
                Dr.Stroke(g, new RectangleF(1.5f, 1.5f, Width - 3, Height - 3), 9, Color.FromArgb(60, Pal.Accent), 2f);

            if (readOnly)
                TextRenderer.DrawText(g, Value, box.Font, new Rectangle(14, 0, Width - 28, Height), Pal.Text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            else if (Value.Length == 0 && placeholder.Length > 0 && !focused)
                Dr.Txt(g, placeholder, 11f, FontStyle.Regular, Color.FromArgb(160, Pal.Sub),
                    new RectangleF(14, 0, Width - 28, Height), StringAlignment.Near, StringAlignment.Center);
        }
    }

    // ---------------------------------------------------------------- 右侧图标块

    public class UiIconBox : Control
    {
        private Image img;

        public UiIconBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public Image IconImage
        {
            get { return img; }
            set { img = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            Dr.Fill(g, r, 10, Pal.FieldBg);
            Dr.Stroke(g, r, 10, Pal.FieldBorder, 1f);
            if (img != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, new RectangleF(8, 8, Width - 16, Height - 16));
            }
            else
            {
                Dr.Txt(g, "EXE", 9.5f, FontStyle.Bold, Color.FromArgb(170, Pal.Sub),
                    r, StringAlignment.Center, StringAlignment.Center);
            }
        }
    }

    // ---------------------------------------------------------------- 下拉选择（自绘弹层）

    public class UiSelect : Control
    {
        private List<string> items = new List<string>();
        private int index = -1;
        private bool hover, open;
        private SelectPopup popup;
        public event EventHandler SelectedIndexChanged;

        public UiSelect()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Height = 38;
        }

        public List<string> Items { get { return items; } }

        public int SelectedIndex
        {
            get { return index; }
            set
            {
                index = (value >= items.Count || value < 0) ? -1 : value;
                Invalidate();
            }
        }

        public string SelectedItem
        {
            get { return index >= 0 && index < items.Count ? items[index] : null; }
            set
            {
                int i = items.IndexOf(value);
                if (i >= 0) SelectedIndex = i;
            }
        }

        public void Clear() { items.Clear(); index = -1; Invalidate(); }

        public void AddItem(string s) { items.Add(s); if (index < 0) index = 0; Invalidate(); }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location)) OpenPopup();
            base.OnMouseUp(e);
        }

        private void OpenPopup()
        {
            if (items.Count == 0) return;
            if (popup != null) { popup.Close(); popup = null; }
            popup = new SelectPopup(this, items, index);
            Point p = PointToScreen(new Point(0, Height + 6));
            popup.Location = p;
            popup.Width = Width;
            popup.Show();
            popup.Deactivate += delegate { if (popup != null && popup.Visible) popup.Close(); };
            open = true;
        }

        internal void Pick(int i)
        {
            if (i >= 0 && i < items.Count)
            {
                index = i;
                Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        internal void PopupClosed() { open = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            Dr.Fill(g, r, 10, Pal.FieldBg);
            Dr.Stroke(g, r, 10, open ? Pal.Accent : (hover ? Color.FromArgb(203, 213, 225) : Pal.FieldBorder), 1f);

            string text = SelectedItem;
            if (text == null) text = items.Count == 0 ? "未选择程序目录" : items[0];
            Dr.Txt(g, text, 11.5f, FontStyle.Regular, SelectedItem == null ? Color.FromArgb(160, Pal.Sub) : Pal.Text,
                new RectangleF(14, 0, Width - 44, Height), StringAlignment.Near, StringAlignment.Center);

            float cx = Width - 20, cy = Height / 2f;
            using (Pen pen = new Pen(Color.FromArgb(130, Pal.Sub), 2f))
            {
                g.DrawLine(pen, cx - 5, cy - 2, cx, cy + 3);
                g.DrawLine(pen, cx, cy + 3, cx + 5, cy - 2);
            }
        }
    }

    internal sealed class SelectPopup : Form
    {
        private readonly UiSelect owner;
        private readonly List<string> items;
        private int hover = -1;
        private int top = 0;

        public SelectPopup(UiSelect o, List<string> list, int selected)
        {
            owner = o;
            items = list;
            hover = selected;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            BackColor = Pal.Card;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            int rowH = 34;
            int visible = Math.Min(items.Count, 9);
            ClientSize = new Size(owner.Width, visible * rowH + 12);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            Dr.Fill(g, r, 10, Pal.Card);
            Dr.Stroke(g, r, 10, Color.FromArgb(210, 218, 230), 1f);
            for (int i = 0; i < items.Count; i++)
            {
                int y = 6 + i * 34;
                if (y + 34 > Height) break;
                RectangleF row = new RectangleF(6, y, Width - 12, 32);
                if (i == hover) Dr.Fill(g, row, 8, Color.FromArgb(20, Pal.Accent));
                Dr.Txt(g, items[i], 11.5f, FontStyle.Regular, Pal.Text,
                    new RectangleF(row.X + 10, row.Y, row.Width - 20, row.Height), StringAlignment.Near, StringAlignment.Center);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int i = (e.Y - 6) / 34;
            if (i >= 0 && i < items.Count && e.Y >= 6) { if (hover != i) { hover = i; Invalidate(); } }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            int i = (e.Y - 6) / 34;
            if (i >= 0 && i < items.Count && e.Y >= 6)
            {
                owner.Pick(i);
                Close();
            }
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            base.OnKeyDown(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            owner.PopupClosed();
            base.OnFormClosed(e);
        }
    }

    // ---------------------------------------------------------------- 进度条

    public class UiProgress : Control
    {
        private int percent;
        private string caption = "";
        public bool ShowPercent = true;

        public UiProgress()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 26;
        }

        public int Percent
        {
            get { return percent; }
            set { percent = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        public string Caption
        {
            get { return caption; }
            set { caption = value ?? ""; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float barH = 8;
            float barW = ShowPercent ? Width - 56 : Width;
            RectangleF track = new RectangleF(0, (Height - barH) / 2f, barW, barH);
            Dr.Fill(g, track, barH / 2, Color.FromArgb(231, 236, 243));
            if (percent > 0)
            {
                RectangleF fill = new RectangleF(track.X, track.Y, Math.Max(barH, barW * percent / 100f), barH);
                using (LinearGradientBrush b = new LinearGradientBrush(fill, Pal.Accent, Pal.Accent2, 0f))
                    g.FillPath(b, Dr.Round(fill, barH / 2));
            }
            if (ShowPercent)
                Dr.Txt(g, percent + "%", 11.5f, FontStyle.Bold, Pal.Text,
                    new RectangleF(Width - 50, 0, 50, Height), StringAlignment.Far, StringAlignment.Center);
        }
    }

    // ---------------------------------------------------------------- 日志

    public class UiConsole : Control
    {
        private List<string> lines = new List<string>();
        private int scroll;

        public UiConsole()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public void Clear() { lines.Clear(); scroll = 0; Invalidate(); }

        public void Add(string s)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            lines.Add(time + "  " + s);
            if (lines.Count > 400) lines.RemoveRange(0, 100);
            scroll = 0;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            scroll = Math.Max(0, Math.Max(0, scroll - e.Delta / 120));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
            Dr.Fill(g, r, 10, Pal.IsDark ? Color.FromArgb(13, 21, 35) : Color.FromArgb(249, 250, 252));
            Dr.Stroke(g, r, 10, Pal.FieldBorder, 1f);
            if (lines.Count == 0)
            {
                Glyph.Draw(g, "clock", new RectangleF(14, (Height - 15) / 2f, 15, 15), Pal.Faint, 1.4f);
                Dr.Txt(g, "等待开始制作…", 10f, FontStyle.Regular, Pal.Faint,
                    new RectangleF(36, 0, Width - 46, Height), StringAlignment.Near, StringAlignment.Center);
                return;
            }

            int rowH = 20;
            int rows = Math.Max(1, (int)((Height - 16) / rowH));
            int start = Math.Max(0, lines.Count - rows - scroll);
            int y = 8;
            using (Font f = new Font("Consolas", 9.5f, FontStyle.Regular, GraphicsUnit.Pixel))
            for (int i = start; i < lines.Count && y < Height - 8; i++)
            {
                string s = lines[i];
                Color c = Pal.Sub;
                if (s.IndexOf("✔", StringComparison.Ordinal) >= 0) c = Pal.Ok;
                else if (s.IndexOf("BUILD_FAIL", StringComparison.Ordinal) >= 0 || s.IndexOf("失败", StringComparison.Ordinal) >= 0) c = Pal.Danger;
                else if (s.IndexOf("BUILD_OK", StringComparison.Ordinal) >= 0) c = Pal.Accent;
                using (SolidBrush b = new SolidBrush(c))
                    g.DrawString(s, f, b, new PointF(12, y));
                y += rowH;
            }
        }
    }

    // ---------------------------------------------------------------- 项目列表

    public class UiProjectList : Control
    {
        private const int RowH = 62;
        private List<Project> items = new List<Project>();
        private int selected = -1;
        private int hover = -1;
        private int hoverDel = -1;

        public event EventHandler SelectionChanged;
        public event EventHandler DeleteRequested;

        public UiProjectList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public int SelectedIndex
        {
            get { return selected; }
            set
            {
                if (value < 0 || value >= items.Count) value = items.Count == 0 ? -1 : 0;
                if (selected != value)
                {
                    selected = value;
                    Invalidate();
                    if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
                }
            }
        }

        public int Count { get { return items.Count; } }

        public void SetItems(List<Project> list) { items = list; selected = list.Count > 0 ? 0 : -1; Invalidate(); }

        public Project SelectedProject
        {
            get { return selected >= 0 && selected < items.Count ? items[selected] : null; }
        }

        public void InvalidateItem(int i) { Invalidate(); }

        private int HitRow(Point p)
        {
            int i = (p.Y - 4) / RowH;
            return (i >= 0 && i < items.Count) ? i : -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int row = HitRow(e.Location);
            int del = -1;
            if (row >= 0 && e.X >= Width - 40) del = row;
            if (row != hover || del != hoverDel) { hover = row; hoverDel = del; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { hover = -1; hoverDel = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            int row = HitRow(e.Location);
            if (row >= 0)
            {
                if (e.X >= Width - 40)
                {
                    SelectedIndex = row;
                    if (DeleteRequested != null) DeleteRequested(this, EventArgs.Empty);
                    return;
                }
                SelectedIndex = row;
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            for (int i = 0; i < items.Count; i++)
            {
                int y = 4 + i * RowH;
                if (y > Height) break;
                RectangleF row = new RectangleF(4, y, Width - 8, RowH - 8);
                bool sel = i == selected;
                if (sel)
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(row, Color.FromArgb(37, 99, 235), Color.FromArgb(79, 70, 229), 0f))
                        g.FillPath(b, Dr.Round(row, 10));
                }
                else if (i == hover)
                {
                    Dr.Fill(g, row, 10, Color.FromArgb(255, 255, 255));
                }

                Color c1 = sel ? Color.White : Color.FromArgb(226, 232, 240);
                Color c2 = sel ? Color.FromArgb(205, 219, 250) : Color.FromArgb(148, 163, 184);
                Dr.Txt(g, items[i].Name, 11.5f, FontStyle.Bold, c1,
                    new RectangleF(row.X + 14, row.Y + 8, row.Width - 52, 22), StringAlignment.Near, StringAlignment.Near);
                Dr.Txt(g, "v" + items[i].Version + "   ·   " + (items[i].Template + 1) + " 号模板", 9.5f, FontStyle.Regular, c2,
                    new RectangleF(row.X + 14, row.Y + 28, row.Width - 52, 18), StringAlignment.Near, StringAlignment.Near);

                if (i == hoverDel)
                {
                    RectangleF del = new RectangleF(row.Right - 34, row.Y + 14, 24, 24);
                    Dr.Fill(g, del, 7, sel ? Color.FromArgb(70, 255, 255, 255) : Color.FromArgb(16, Pal.Danger));
                    using (Pen p = new Pen(sel ? Color.White : Pal.Danger, 1.8f))
                    {
                        g.DrawLine(p, del.X + 8, del.Y + 8, del.Right - 8, del.Bottom - 8);
                        g.DrawLine(p, del.Right - 8, del.Y + 8, del.X + 8, del.Bottom - 8);
                    }
                }
            }
            if (items.Count == 0)
                Dr.Txt(g, "还没有项目\n点下方「新建项目」开始", 11f, FontStyle.Regular, Color.FromArgb(150, 163, 184),
                    new RectangleF(8, 20, Width - 16, 60), StringAlignment.Center, StringAlignment.Near);
        }
    }

    // ---------------------------------------------------------------- 模板选择格

    public class UiTiles : Control
    {
        private int selected;
        private int hover = -1;
        private int colsValue = 5;
        private float tileH = 51f;
        private int rowsValue = 2;
        public event EventHandler Picked;
        public int Columns { get { return colsValue; } set { colsValue = value; Invalidate(); } }
        public float TileHeight { get { return tileH; } set { tileH = value; Invalidate(); } }
        public int Rows { get { return rowsValue; } set { rowsValue = value; Invalidate(); } }

        public UiTiles()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public int Selected
        {
            get { return selected; }
            set { selected = value; Invalidate(); }
        }

        private RectangleF TileRect(int i)
        {
            int cols = colsValue;
            float gap = 7, w = (Width - gap * (cols - 1)) / cols, h = tileH;
            int col = i % cols, row = i / cols;
            return new RectangleF(col * (w + gap), row * (h + gap), w, h);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hit = -1;
            Theme[] all = Theme.All();
            for (int i = 0; i < Math.Min(all.Length, colsValue * rowsValue); i++)
                if (TileRect(i).Contains(e.Location)) { hit = i; break; }
            if (hit != hover) { hover = hit; Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            Theme[] all = Theme.All();
            for (int i = 0; i < Math.Min(all.Length, colsValue * rowsValue); i++)
            {
                if (TileRect(i).Contains(e.Location))
                {
                    selected = i;
                    Invalidate();
                    if (Picked != null) Picked(this, EventArgs.Empty);
                    break;
                }
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Theme[] all = Theme.All();
            for (int i = 0; i < Math.Min(all.Length, colsValue * rowsValue); i++)
            {
                Theme t = all[i];
                RectangleF r = TileRect(i);
                bool sel = i == selected;
                RectangleF rr = r;
                Dr.Fill(g, rr, 10, Color.White);
                if (sel) Dr.Stroke(g, rr, 10, t.Accent, 2f);
                else if (i == hover) Dr.Stroke(g, rr, 10, Color.FromArgb(170, 180, 195), 1.4f);
                else Dr.Stroke(g, rr, 10, Pal.Border, 1f);

                RectangleF inner = new RectangleF(r.X + 6, r.Y + 6, r.Width - 12, r.Height - 12);
                Dr.Fill(g, inner, 6, t.Dark ? Color.FromArgb(18, 20, 30) : Color.FromArgb(248, 250, 253));
                if (t.Layout == 0 || t.Layout == 4)
                    Dr.Fill(g, new RectangleF(inner.X, inner.Y, inner.Width * 0.3f, inner.Height), 6, Color.FromArgb(200, t.Accent));
                if (t.Layout == 1 || t.Layout == 3)
                    Dr.Fill(g, new RectangleF(inner.X, inner.Y, inner.Width, 9), 4, Color.FromArgb(200, t.Accent));
                Dr.Fill(g, new RectangleF(inner.X + 8, inner.Y + inner.Height - 20, inner.Width * 0.42f, 5), 2,
                    t.Dark ? Color.FromArgb(220, 226, 236) : Color.FromArgb(60, t.Text));
                Dr.Fill(g, new RectangleF(inner.X + 8, inner.Y + inner.Height - 11, inner.Width * 0.26f, 4), 2,
                    Color.FromArgb(150, t.Accent));
            }
        }
    }

    // ---------------------------------------------------------------- 预览画布

    public class UiCanvas : Control
    {
        public UiCanvas()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
    }

    // ---------------------------------------------------------------- 文本标签

    public class UiLabel : Control
    {
        private string text = "";
        private FontStyle style = FontStyle.Regular;
        private float size = 11f;
        private StringAlignment align = StringAlignment.Near;
        private int role = 0;
        private bool multi = false;

        public UiLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public override string Text
        {
            get { return text; }
            set { text = value ?? ""; Invalidate(); }
        }

        public float FontSize { get { return size; } set { size = value; Invalidate(); } }
        public FontStyle FontStyleValue { get { return style; } set { style = value; Invalidate(); } }
        public StringAlignment Align { get { return align; } set { align = value; Invalidate(); } }
        /// <summary>0 自定义 ForeColor / 1 主文字 / 2 次级 / 3 弱 / 4 强调 / 5 白</summary>
        public int Role { get { return role; } set { role = value; Invalidate(); } }
        public bool Multiline { get { return multi; } set { multi = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Color col = ForeColor;
            if (role == 1) col = Pal.Text;
            else if (role == 2) col = Pal.Sub;
            else if (role == 3) col = Pal.Faint;
            else if (role == 4) col = Pal.Accent;
            else if (role == 5) col = Color.White;
            if (multi)
                Dr.TxtWrap(e.Graphics, text, size, style, col, new RectangleF(0, 0, Width, Height));
            else
                Dr.Txt(e.Graphics, text, size, style, col,
                    new RectangleF(0, 0, Width, Height), align, StringAlignment.Center);
        }
    }
}
