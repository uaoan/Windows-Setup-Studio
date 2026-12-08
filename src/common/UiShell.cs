using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace YoumuSetup.Builder
{
    /// <summary>自绘矢量图标集。</summary>
    public static class Glyph
    {
        public static void Draw(Graphics g, string name, RectangleF box, Color c, float weight)
        {
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = Math.Min(box.Width, box.Height);
            RectangleF r = new RectangleF(box.X + (box.Width - s) / 2f, box.Y + (box.Height - s) / 2f, s, s);
            float u = s / 20f;
            using (Pen p = new Pen(c, weight))
            using (SolidBrush b = new SolidBrush(c))
            {
                if (name == "home")
                {
                    PointF[] roof = new PointF[] { new PointF(r.X + 2 * u, r.Y + 9 * u), new PointF(r.X + 10 * u, r.Y + 2.5f * u), new PointF(r.X + 18 * u, r.Y + 9 * u) };
                    g.DrawLines(p, roof);
                    g.DrawLine(p, r.X + 4.5f * u, r.Y + 8.4f * u, r.X + 4.5f * u, r.Y + 17 * u);
                    g.DrawLine(p, r.X + 15.5f * u, r.Y + 8.4f * u, r.X + 15.5f * u, r.Y + 17 * u);
                    g.DrawLine(p, r.X + 4.5f * u, r.Y + 17 * u, r.X + 15.5f * u, r.Y + 17 * u);
                }
                else if (name == "folder")
                {
                    g.DrawLine(p, r.X + 2 * u, r.Y + 5 * u, r.X + 8 * u, r.Y + 5 * u);
                    g.DrawLine(p, r.X + 8 * u, r.Y + 5 * u, r.X + 9.5f * u, r.Y + 7 * u);
                    g.DrawRectangle(p, r.X + 2 * u, r.Y + 7 * u, 16 * u, 10 * u);
                }
                else if (name == "grid")
                {
                    g.DrawRectangle(p, r.X + 2.5f * u, r.Y + 2.5f * u, 6.5f * u, 6.5f * u);
                    g.DrawRectangle(p, r.X + 11 * u, r.Y + 2.5f * u, 6.5f * u, 6.5f * u);
                    g.DrawRectangle(p, r.X + 2.5f * u, r.Y + 11 * u, 6.5f * u, 6.5f * u);
                    g.DrawRectangle(p, r.X + 11 * u, r.Y + 11 * u, 6.5f * u, 6.5f * u);
                }
                else if (name == "gear")
                {
                    g.DrawEllipse(p, r.X + 6.5f * u, r.Y + 6.5f * u, 7 * u, 7 * u);
                    for (int i = 0; i < 8; i++)
                    {
                        float ang = (float)(i * Math.PI / 4);
                        float cx = r.X + 10 * u, cy = r.Y + 10 * u;
                        g.DrawLine(p, cx + (float)Math.Cos(ang) * 4.4f * u, cy + (float)Math.Sin(ang) * 4.4f * u,
                            cx + (float)Math.Cos(ang) * 7 * u, cy + (float)Math.Sin(ang) * 7 * u);
                    }
                }
                else if (name == "info")
                {
                    g.DrawEllipse(p, r.X + 2.5f * u, r.Y + 2.5f * u, 15 * u, 15 * u);
                    g.FillEllipse(b, r.X + 9.2f * u, r.Y + 6 * u, 1.8f * u, 1.8f * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 9.5f * u, r.X + 10 * u, r.Y + 14.5f * u);
                }
                else if (name == "download")
                {
                    g.DrawLine(p, r.X + 10 * u, r.Y + 3 * u, r.X + 10 * u, r.Y + 12 * u);
                    g.DrawLine(p, r.X + 6 * u, r.Y + 8.5f * u, r.X + 10 * u, r.Y + 12.5f * u);
                    g.DrawLine(p, r.X + 14 * u, r.Y + 8.5f * u, r.X + 10 * u, r.Y + 12.5f * u);
                    g.DrawLine(p, r.X + 3.5f * u, r.Y + 15.5f * u, r.X + 16.5f * u, r.Y + 15.5f * u);
                }
                else if (name == "db")
                {
                    g.DrawEllipse(p, r.X + 3 * u, r.Y + 2.5f * u, 14 * u, 5 * u);
                    g.DrawLine(p, r.X + 3 * u, r.Y + 5 * u, r.X + 3 * u, r.Y + 15 * u);
                    g.DrawLine(p, r.X + 17 * u, r.Y + 5 * u, r.X + 17 * u, r.Y + 15 * u);
                    g.DrawArc(p, r.X + 3 * u, r.Y + 11.5f * u, 14 * u, 5 * u, 0, 180);
                }
                else if (name == "star")
                {
                    PointF[] pts = new PointF[10];
                    for (int i = 0; i < 10; i++)
                    {
                        float ang = (float)(-Math.PI / 2 + i * Math.PI / 5);
                        float rad = (i % 2 == 0) ? 7.6f * u : 3.4f * u;
                        pts[i] = new PointF(r.X + 10 * u + (float)Math.Cos(ang) * rad, r.Y + 10 * u + (float)Math.Sin(ang) * rad);
                    }
                    g.FillPolygon(b, pts);
                }
                else if (name == "rocket")
                {
                    g.DrawLine(p, r.X + 10 * u, r.Y + 3 * u, r.X + 14 * u, r.Y + 11 * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 3 * u, r.X + 6 * u, r.Y + 11 * u);
                    g.DrawLine(p, r.X + 6 * u, r.Y + 11 * u, r.X + 14 * u, r.Y + 11 * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 11 * u, r.X + 10 * u, r.Y + 16.5f * u);
                }
                else if (name == "file")
                {
                    g.DrawRectangle(p, r.X + 4 * u, r.Y + 2.5f * u, 11 * u, 15 * u);
                    g.DrawLine(p, r.X + 7.5f * u, r.Y + 7.5f * u, r.X + 12 * u, r.Y + 7.5f * u);
                    g.DrawLine(p, r.X + 7.5f * u, r.Y + 11 * u, r.X + 12 * u, r.Y + 11 * u);
                    g.DrawLine(p, r.X + 7.5f * u, r.Y + 14.5f * u, r.X + 10.5f * u, r.Y + 14.5f * u);
                }
                else if (name == "trash")
                {
                    g.DrawLine(p, r.X + 3.5f * u, r.Y + 6 * u, r.X + 16.5f * u, r.Y + 6 * u);
                    g.DrawLine(p, r.X + 7.5f * u, r.Y + 6 * u, r.X + 7.5f * u, r.Y + 3.5f * u);
                    g.DrawLine(p, r.X + 12.5f * u, r.Y + 6 * u, r.X + 12.5f * u, r.Y + 3.5f * u);
                    g.DrawLine(p, r.X + 5.5f * u, r.Y + 6 * u, r.X + 6.5f * u, r.Y + 17 * u);
                    g.DrawLine(p, r.X + 14.5f * u, r.Y + 6 * u, r.X + 13.5f * u, r.Y + 17 * u);
                    g.DrawLine(p, r.X + 6.5f * u, r.Y + 17 * u, r.X + 13.5f * u, r.Y + 17 * u);
                }
                else if (name == "refresh")
                {
                    g.DrawArc(p, r.X + 3 * u, r.Y + 3 * u, 14 * u, 14 * u, 200, 250);
                    g.DrawLine(p, r.X + 15.5f * u, r.Y + 2.5f * u, r.X + 16.5f * u, r.Y + 7 * u);
                    g.DrawLine(p, r.X + 16.5f * u, r.Y + 7 * u, r.X + 12 * u, r.Y + 6.5f * u);
                }
                else if (name == "clock")
                {
                    g.DrawEllipse(p, r.X + 2.5f * u, r.Y + 2.5f * u, 15 * u, 15 * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 6 * u, r.X + 10 * u, r.Y + 10.5f * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 10.5f * u, r.X + 13 * u, r.Y + 12.5f * u);
                }
                else if (name == "plus")
                {
                    g.DrawLine(p, r.X + 10 * u, r.Y + 3.5f * u, r.X + 10 * u, r.Y + 16.5f * u);
                    g.DrawLine(p, r.X + 3.5f * u, r.Y + 10 * u, r.X + 16.5f * u, r.Y + 10 * u);
                }
                else if (name == "import")
                {
                    g.DrawRectangle(p, r.X + 3 * u, r.Y + 9 * u, 14 * u, 8 * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 2.5f * u, r.X + 10 * u, r.Y + 10 * u);
                    g.DrawLine(p, r.X + 6 * u, r.Y + 6 * u, r.X + 10 * u, r.Y + 10 * u);
                    g.DrawLine(p, r.X + 14 * u, r.Y + 6 * u, r.X + 10 * u, r.Y + 10 * u);
                }
                else if (name == "export")
                {
                    g.DrawRectangle(p, r.X + 3 * u, r.Y + 9 * u, 14 * u, 8 * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 13 * u, r.X + 10 * u, r.Y + 3 * u);
                    g.DrawLine(p, r.X + 6 * u, r.Y + 7 * u, r.X + 10 * u, r.Y + 3 * u);
                    g.DrawLine(p, r.X + 14 * u, r.Y + 7 * u, r.X + 10 * u, r.Y + 3 * u);
                }
                else if (name == "check")
                {
                    g.DrawLine(p, r.X + 3.5f * u, r.Y + 10.5f * u, r.X + 8 * u, r.Y + 15 * u);
                    g.DrawLine(p, r.X + 8 * u, r.Y + 15 * u, r.X + 17 * u, r.Y + 5.5f * u);
                }
                else if (name == "warn")
                {
                    PointF[] tri = new PointF[] { new PointF(r.X + 10 * u, r.Y + 2.5f * u), new PointF(r.X + 18 * u, r.Y + 17 * u), new PointF(r.X + 2 * u, r.Y + 17 * u) };
                    g.DrawPolygon(p, tri);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 7 * u, r.X + 10 * u, r.Y + 12 * u);
                    g.FillEllipse(b, r.X + 9.2f * u, r.Y + 14 * u, 1.7f * u, 1.7f * u);
                }
                else if (name == "min")
                {
                    g.DrawLine(p, r.X + 6 * u, r.Y + 10 * u, r.X + 14 * u, r.Y + 10 * u);
                }
                else if (name == "max")
                {
                    g.DrawRectangle(p, r.X + 6 * u, r.Y + 6 * u, 8 * u, 8 * u);
                }
                else if (name == "close")
                {
                    g.DrawLine(p, r.X + 6 * u, r.Y + 6 * u, r.X + 14 * u, r.Y + 14 * u);
                    g.DrawLine(p, r.X + 14 * u, r.Y + 6 * u, r.X + 6 * u, r.Y + 14 * u);
                }
                else if (name == "chev")
                {
                    g.DrawLine(p, r.X + 7 * u, r.Y + 6 * u, r.X + 11 * u, r.Y + 10 * u);
                    g.DrawLine(p, r.X + 11 * u, r.Y + 10 * u, r.X + 7 * u, r.Y + 14 * u);
                }
                else if (name == "help")
                {
                    g.DrawEllipse(p, r.X + 2.5f * u, r.Y + 2.5f * u, 15 * u, 15 * u);
                    g.DrawString("?", new Font("Microsoft YaHei UI", 7.5f * u * 1.15f, FontStyle.Bold, GraphicsUnit.Pixel), b,
                        new PointF(r.X + 7.6f * u, r.Y + 5.6f * u));
                }
                else if (name == "power")
                {
                    g.DrawArc(p, r.X + 3 * u, r.Y + 4 * u, 14 * u, 14 * u, 120, 300);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 2.5f * u, r.X + 10 * u, r.Y + 9 * u);
                }
                else if (name == "tray")
                {
                    g.DrawLine(p, r.X + 3 * u, r.Y + 12 * u, r.X + 3 * u, r.Y + 16 * u);
                    g.DrawLine(p, r.X + 17 * u, r.Y + 12 * u, r.X + 17 * u, r.Y + 16 * u);
                    g.DrawLine(p, r.X + 3 * u, r.Y + 16 * u, r.X + 17 * u, r.Y + 16 * u);
                    g.DrawLine(p, r.X + 10 * u, r.Y + 3.5f * u, r.X + 10 * u, r.Y + 11 * u);
                    g.DrawLine(p, r.X + 6.5f * u, r.Y + 7.5f * u, r.X + 10 * u, r.Y + 11 * u);
                    g.DrawLine(p, r.X + 13.5f * u, r.Y + 7.5f * u, r.X + 10 * u, r.Y + 11 * u);
                }
                else if (name == "spark")
                {
                    g.DrawLine(p, r.X + 10 * u, r.Y + 2 * u, r.X + 10 * u, r.Y + 18 * u);
                    g.DrawLine(p, r.X + 2 * u, r.Y + 10 * u, r.X + 18 * u, r.Y + 10 * u);
                }
                else if (name == "folderopen")
                {
                    g.DrawLine(p, r.X + 2 * u, r.Y + 6 * u, r.X + 8 * u, r.Y + 6 * u);
                    g.DrawLine(p, r.X + 8 * u, r.Y + 6 * u, r.X + 9.5f * u, r.Y + 8 * u);
                    g.DrawRectangle(p, r.X + 2 * u, r.Y + 8 * u, 16 * u, 9 * u);
                }
            }
            g.SmoothingMode = old;
        }
    }

    // ---------------------------------------------------------------- 窗口按钮

    public class UiChrome : Control
    {
        private int kind; // 0 min 1 max 2 close
        private bool hover;

        public UiChrome(int kind)
        {
            this.kind = kind;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (hover)
            {
                Color bg = kind == 2 ? Color.FromArgb(232, 74, 82) : (Pal.IsDark ? Color.FromArgb(40, 52, 74) : Color.FromArgb(235, 241, 250));
                Dr.Fill(g, new RectangleF(0, 0, Width, Height), 8, bg);
            }
            Color c = hover && kind == 2 ? Color.White : Pal.Sub;
            string gl = kind == 0 ? "min" : (kind == 1 ? "max" : "close");
            Glyph.Draw(g, gl, new RectangleF((Width - 18) / 2f, (Height - 18) / 2f, 18, 18), c, 1.5f);
        }
    }

    // ---------------------------------------------------------------- 导航项

    public class UiNavItem : Control
    {
        private bool selected;
        private bool hover;
        private string glyph = "home";

        public UiNavItem()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Height = 42;
        }

        public string GlyphName { get { return glyph; } set { glyph = value; Invalidate(); } }
        public bool Selected { get { return selected; } set { selected = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0, 0, Width, Height);
            if (selected)
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Pal.Accent, Pal.Accent2, 0f))
                    g.FillPath(b, Dr.Round(r, 11));
                Dr.Shadow(g, new RectangleF(4, Height - 6, Width - 8, 8), 3);
            }
            else if (hover)
            {
                Dr.Fill(g, r, 11, Pal.IsDark ? Color.FromArgb(34, 46, 68) : Color.FromArgb(232, 239, 252));
            }
            Color fc = selected ? Color.White : (hover ? Pal.Text : Pal.SideText);
            Glyph.Draw(g, glyph, new RectangleF(14, (Height - 19) / 2f, 19, 19), selected ? Color.White : Pal.Sub, 1.5f);
            Dr.Txt(g, Text, 11.5f, FontStyle.Regular, fc, new RectangleF(44, 0, Width - 52, Height), StringAlignment.Near, StringAlignment.Center);
        }
    }

    // ---------------------------------------------------------------- 概览数字卡

    public class UiStat : Control
    {
        public string Caption = "";
        public string Value = "";
        public string GlyphName = "folder";
        public Color Tint = Color.FromArgb(235, 243, 255);
        public Color IconColor = Color.FromArgb(59, 130, 246);

        public UiStat()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0, 0, Width, Height);
            Color tint = Pal.IsDark ? Color.FromArgb(26, 36, 56) : Tint;
            Dr.Fill(g, r, 14, tint);
            RectangleF ic = new RectangleF(16, 14, 32, 32);
            Dr.Fill(g, ic, 10, IconColor);
            Glyph.Draw(g, GlyphName, new RectangleF(ic.X + 8, ic.Y + 8, 16, 16), Color.White, 1.5f);
            Dr.Txt(g, Caption, 10f, FontStyle.Regular, Pal.Sub, new RectangleF(16, 54, Width - 24, 16), StringAlignment.Near, StringAlignment.Near);
            Dr.Txt(g, Value, 17f, FontStyle.Bold, Pal.Text, new RectangleF(16, 70, Width - 24, 24), StringAlignment.Near, StringAlignment.Near);
        }
    }

    // ---------------------------------------------------------------- 分段选择

    public class UiSegmented : Control
    {
        private string[] items = new string[] { "", "" };
        private int selected;
        private int hover = -1;
        public event EventHandler SelectedChanged;

        public UiSegmented()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public string[] Items { get { return items; } set { items = value ?? new string[] { "", "" }; Invalidate(); } }
        public int Selected
        {
            get { return selected; }
            set { if (selected != value) { selected = value; Invalidate(); if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty); } }
        }

        private RectangleF SegRect(int i)
        {
            float w = (Width - 8f) / items.Length;
            return new RectangleF(4 + i * w, 4, w - 2, Height - 8);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hv = -1;
            for (int i = 0; i < items.Length; i++) if (SegRect(i).Contains(e.Location)) hv = i;
            if (hv != hover) { hover = hv; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            for (int i = 0; i < items.Length; i++)
                if (SegRect(i).Contains(e.Location)) { Selected = i; break; }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Dr.Fill(g, new RectangleF(0, 0, Width, Height), 10, Pal.FieldBg);
            Dr.Stroke(g, new RectangleF(0, 0, Width, Height), 10, Pal.FieldBorder, 1f);
            for (int i = 0; i < items.Length; i++)
            {
                RectangleF r = SegRect(i);
                if (i == selected)
                {
                    Dr.Fill(g, r, 8, Pal.Accent);
                    Dr.Txt(g, items[i], 11f, FontStyle.Bold, Color.White, r, StringAlignment.Center, StringAlignment.Center);
                }
                else
                {
                    Dr.Txt(g, items[i], 11f, FontStyle.Regular, i == hover ? Pal.Accent : Pal.Sub, r, StringAlignment.Center, StringAlignment.Center);
                }
            }
        }
    }

    // ---------------------------------------------------------------- 页面容器

    public class UiPage : Control
    {
        public UiPage()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
        protected override void OnPaint(PaintEventArgs e) { }
    }

    // ---------------------------------------------------------------- 历史记录列表

    public class UiHistoryList : Control
    {
        private List<string> titles = new List<string>();
        private List<string> subs = new List<string>();
        private List<string> files = new List<string>();
        private int hover = -1;
        private int press = -1;
        private int scroll;

        public event EventHandler SelectionChanged;
        public event EventHandler OpenFileRequested;
        public event EventHandler OpenFolderRequested;
        public event EventHandler DeleteRequested;

        public UiHistoryList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public int Count { get { return titles.Count; } }
        public int SelectedIndex { get; set; }

        public void SetItems(List<string> t, List<string> s, List<string> f)
        {
            titles = t; subs = s; files = f;
            if (SelectedIndex >= titles.Count) SelectedIndex = 0;
            scroll = 0;
            Invalidate();
        }

        private const int RowH = 62;

        private RectangleF RowRect(int i)
        {
            return new RectangleF(0, 4 + i * RowH - scroll, Width, RowH - 8);
        }

        private RectangleF BtnRect(int i, int which)
        {
            RectangleF row = RowRect(i);
            float w = 60, h = 26;
            float right = row.Right - 12;
            return new RectangleF(right - w - (3 - which) * (w + 6), row.Y + (row.Height - h) / 2f, w, h);
        }

        private int HitBtn(Point pt, out int which)
        {
            which = -1;
            for (int i = 0; i < titles.Count; i++)
            {
                if (!RowRect(i).Contains(pt)) continue;
                for (int k = 1; k <= 3; k++)
                    if (BtnRect(i, k).Contains(pt)) { which = k; return i; }
                return i;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int w;
            int idx = HitBtn(e.Location, out w);
            if (idx != hover) { hover = idx; Invalidate(); }
            Cursor = idx >= 0 && w > 0 ? Cursors.Hand : Cursors.Default;
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            int w;
            int idx = HitBtn(e.Location, out w);
            if (idx >= 0)
            {
                if (w == 0)
                {
                    SelectedIndex = idx;
                    Invalidate();
                    if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
                }
                else if (w == 1 && OpenFileRequested != null) { SelectedIndex = idx; OpenFileRequested(this, EventArgs.Empty); }
                else if (w == 2 && OpenFolderRequested != null) { SelectedIndex = idx; OpenFolderRequested(this, EventArgs.Empty); }
                else if (w == 3 && DeleteRequested != null) { SelectedIndex = idx; DeleteRequested(this, EventArgs.Empty); }
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int max = Math.Max(0, titles.Count * RowH - Height);
            scroll -= e.Delta / 4;
            if (scroll < 0) scroll = 0;
            if (scroll > max) scroll = max;
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (titles.Count == 0)
            {
                Glyph.Draw(g, "clock", new RectangleF(Width / 2f - 16, Height / 2f - 34, 32, 32), Pal.Faint, 1.6f);
                Dr.Txt(g, "还没有生成记录", 11.5f, FontStyle.Regular, Pal.Faint, new RectangleF(0, Height / 2f, Width, 24), StringAlignment.Center, StringAlignment.Near);
                return;
            }
            for (int i = 0; i < titles.Count; i++)
            {
                RectangleF row = RowRect(i);
                if (row.Bottom < 0 || row.Y > Height) continue;
                bool sel = i == SelectedIndex;
                bool hv = i == hover;
                if (sel) Dr.Fill(g, row, 12, Pal.IsDark ? Color.FromArgb(30, 43, 66) : Color.FromArgb(238, 244, 255));
                else if (hv) Dr.Fill(g, row, 12, Pal.IsDark ? Color.FromArgb(24, 34, 52) : Color.FromArgb(248, 250, 254));

                RectangleF ic = new RectangleF(row.X + 12, row.Y + 12, 36, 36);
                Dr.Fill(g, ic, 10, PaletteFor(i));
                Glyph.Draw(g, "file", new RectangleF(ic.X + 9, ic.Y + 9, 18, 18), Color.White, 1.5f);

                Dr.Txt(g, titles[i], 12f, FontStyle.Bold, Pal.Text, new RectangleF(ic.Right + 12, row.Y + 10, row.Width - 260, 18), StringAlignment.Near, StringAlignment.Near);
                Dr.Txt(g, subs[i], 10f, FontStyle.Regular, Pal.Sub, new RectangleF(ic.Right + 12, row.Y + 30, row.Width - 260, 16), StringAlignment.Near, StringAlignment.Near);

                for (int k = 1; k <= 3; k++)
                {
                    RectangleF br = BtnRect(i, k);
                    bool dis = (k == 1 || k == 2) && (files.Count <= i || !File.Exists(files[i]) && !Directory.Exists(files[i]));
                    if (sel || hv)
                    {
                        Color bg = k == 3 ? (Pal.IsDark ? Color.FromArgb(72, 32, 38) : Color.FromArgb(253, 236, 237)) : (Pal.IsDark ? Color.FromArgb(42, 56, 82) : Color.White);
                        Dr.Fill(g, br, 8, bg);
                        Dr.Stroke(g, br, 8, k == 3 ? Color.FromArgb(240, 160, 165) : Pal.Border, 1f);
                        string label = k == 1 ? "打开" : (k == 2 ? "目录" : "删除");
                        Color fc = k == 3 ? Color.FromArgb(220, 76, 82) : Pal.Text;
                        if (dis) fc = Pal.Faint;
                        Dr.Txt(g, label, 10f, FontStyle.Regular, fc, br, StringAlignment.Center, StringAlignment.Center);
                    }
                }
                Dr.Fill(g, new RectangleF(row.X + 8, row.Bottom - 1, row.Width - 16, 1), 0, Pal.Border);
            }
        }

        private static Color[] palette = new Color[]
        {
            Color.FromArgb(59, 130, 246), Color.FromArgb(16, 185, 129), Color.FromArgb(139, 92, 246),
            Color.FromArgb(245, 158, 11), Color.FromArgb(236, 72, 153)
        };
        private static Color PaletteFor(int i) { return palette[i % palette.Length]; }
    }

    // ---------------------------------------------------------------- 文件选择列表

    public class UiFileList : Control
    {
        private List<string> names = new List<string>();
        private List<bool> dirs = new List<bool>();
        private int hover = -1;
        private int scroll;

        public event EventHandler ItemActivated;

        public UiFileList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public string Folder = "";
        public string Filter = "*";
        public bool FoldersOnly = false;

        public int SelectedIndex { get; set; }
        public string SelectedName
        {
            get
            {
                if (SelectedIndex < 0 || SelectedIndex >= names.Count) return "";
                return names[SelectedIndex];
            }
        }
        public bool SelectedIsDir
        {
            get
            {
                if (SelectedIndex < 0 || SelectedIndex >= dirs.Count) return false;
                return dirs[SelectedIndex];
            }
        }

        public void Reload(string folder)
        {
            Folder = folder;
            names.Clear();
            dirs.Clear();
            SelectedIndex = 0;
            scroll = 0;
            try
            {
                foreach (string d in Directory.GetDirectories(folder))
                    if (Path.GetFileName(d) != "." && Path.GetFileName(d) != "..")
                    {
                        names.Add(Path.GetFileName(d));
                        dirs.Add(true);
                    }
                if (!FoldersOnly)
                {
                    string[] patterns = Filter.Split('|');
                    foreach (string pat in patterns)
                        foreach (string f in Directory.GetFiles(folder, pat))
                        {
                            names.Add(Path.GetFileName(f));
                            dirs.Add(false);
                        }
                }
            }
            catch { }
            names.Sort(delegate(string a, string b)
            {
                bool da = Directory.Exists(Path.Combine(folder, a));
                bool db = Directory.Exists(Path.Combine(folder, b));
                if (da != db) return da ? -1 : 1;
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            });
            Invalidate();
        }

        private const int RowH = 30;
        private RectangleF RowRect(int i) { return new RectangleF(0, 4 + i * RowH - scroll, Width, RowH - 2); }

        private int HitRow(Point p)
        {
            for (int i = 0; i < names.Count; i++) if (RowRect(i).Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int idx = HitRow(e.Location);
            if (idx != hover) { hover = idx; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            int idx = HitRow(e.Location);
            if (idx >= 0)
            {
                SelectedIndex = idx;
                Invalidate();
                if (ItemActivated != null) ItemActivated(this, EventArgs.Empty);
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int max = Math.Max(0, names.Count * RowH - Height);
            scroll -= e.Delta / 3;
            if (scroll < 0) scroll = 0;
            if (scroll > max) scroll = max;
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < names.Count; i++)
            {
                RectangleF row = RowRect(i);
                if (row.Bottom < 0 || row.Y > Height) continue;
                if (i == SelectedIndex) Dr.Fill(g, row, 7, Pal.IsDark ? Color.FromArgb(31, 44, 68) : Color.FromArgb(235, 242, 255));
                else if (i == hover) Dr.Fill(g, row, 7, Pal.IsDark ? Color.FromArgb(24, 34, 52) : Color.FromArgb(246, 249, 254));
                Glyph.Draw(g, dirs[i] ? "folder" : "file", new RectangleF(10, row.Y + (row.Height - 17) / 2f, 17, 17), dirs[i] ? Pal.Accent : Pal.Sub, 1.4f);
                Dr.Txt(g, names[i], 10.5f, FontStyle.Regular, Pal.Text, new RectangleF(34, row.Y, Width - 44, row.Height), StringAlignment.Near, StringAlignment.Center);
            }
        }
    }

    // ---------------------------------------------------------------- 托盘 / 右键菜单

    public sealed class UiMenu : Form
    {
        private string[] items;
        private string[] glyphs;
        private int hover = -1;
        public int Result = -1;

        public UiMenu(string[] items, string[] glyphs)
        {
            this.items = items;
            this.glyphs = glyphs;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(190, items.Length * 40 + 16);
            BackColor = Pal.IsDark ? Color.FromArgb(17, 24, 39) : Color.White;
            DoubleBuffered = true;
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, Width, Height), 10)); } catch { }
        }

        protected override void OnDeactivate(EventArgs e) { Close(); base.OnDeactivate(e); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hv = -1;
            int idx = (e.Y - 8) / 40;
            if (e.Y >= 8 && idx < items.Length) hv = idx;
            if (hv != hover) { hover = hv; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            int idx = (e.Y - 8) / 40;
            if (e.Y >= 8 && idx < items.Length) { Result = idx; Close(); }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Dr.Stroke(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 10, Pal.Border, 1f);
            for (int i = 0; i < items.Length; i++)
            {
                RectangleF r = new RectangleF(6, 8 + i * 40, Width - 12, 36);
                if (i == hover) Dr.Fill(g, r, 7, Pal.IsDark ? Color.FromArgb(32, 44, 66) : Color.FromArgb(238, 244, 255));
                if (glyphs != null && i < glyphs.Length && glyphs[i] != null)
                    Glyph.Draw(g, glyphs[i], new RectangleF(14, r.Y + 10, 16, 16), Pal.Sub, 1.4f);
                Dr.Txt(g, items[i], 10.5f, FontStyle.Regular, Pal.Text, new RectangleF(40, r.Y, Width - 50, r.Height), StringAlignment.Near, StringAlignment.Center);
            }
        }
    }
}
