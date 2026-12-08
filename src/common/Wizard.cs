using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YoumuSetup
{
    /// <summary>一套安装向导模板：配色 + 排版家族。</summary>
    public class Theme
    {
        public int Id;
        public string Name;
        public string Desc;
        public int Layout;      // 0 左侧品牌栏 / 1 顶部横幅 / 2 居中卡片 / 3 卡片+底栏 / 4 斜切分区
        public bool Dark;
        public Color Back1, Back2, Panel, Border, Text, Sub, Accent, Accent2, Field, FieldBorder;
        public Color BtnText = Color.White;

        public static Theme[] All()
        {
            return new Theme[]
            {
                new Theme { Id=0, Name="夜航蓝", Desc="深蓝左栏 · 沉稳专业", Layout=0, Dark=true,
                    Back1=C(10,15,26), Back2=C(20,32,56), Panel=C(16,26,44), Border=C(42,60,92),
                    Text=C(238,244,255), Sub=C(136,160,194), Accent=C(108,138,255), Accent2=C(154,212,255),
                    Field=C(22,34,54), FieldBorder=C(50,70,104) },
                new Theme { Id=1, Name="极简白", Desc="顶部横幅 · 清爽干净", Layout=1, Dark=false,
                    Back1=C(247,249,252), Back2=C(237,242,249), Panel=C(255,255,255), Border=C(224,231,240),
                    Text=C(15,23,42), Sub=C(100,116,139), Accent=C(37,99,235), Accent2=C(96,165,250),
                    Field=C(255,255,255), FieldBorder=C(203,213,225) },
                new Theme { Id=2, Name="翡翠绿", Desc="深绿左栏 · 低调高级", Layout=0, Dark=true,
                    Back1=C(6,21,19), Back2=C(12,38,34), Panel=C(10,32,28), Border=C(34,66,58),
                    Text=C(230,248,242), Sub=C(126,176,160), Accent=C(16,185,129), Accent2=C(110,231,183),
                    Field=C(13,40,35), FieldBorder=C(40,74,64) },
                new Theme { Id=3, Name="紫罗兰", Desc="居中卡片 · 优雅紫调", Layout=2, Dark=true,
                    Back1=C(23,15,42), Back2=C(43,28,72), Panel=C(33,24,58), Border=C(68,50,104),
                    Text=C(243,238,255), Sub=C(168,152,205), Accent=C(139,92,246), Accent2=C(196,181,253),
                    Field=C(40,29,68), FieldBorder=C(76,58,116) },
                new Theme { Id=4, Name="晨曦橙", Desc="卡片+底栏 · 温暖柔和", Layout=3, Dark=false,
                    Back1=C(255,248,241), Back2=C(254,238,224), Panel=C(255,255,255), Border=C(243,222,204),
                    Text=C(66,32,10), Sub=C(148,100,70), Accent=C(249,115,22), Accent2=C(253,186,116),
                    Field=C(255,252,248), FieldBorder=C(240,214,192) },
                new Theme { Id=5, Name="石墨黑", Desc="斜切分区 · 极客冷峻", Layout=4, Dark=true,
                    Back1=C(16,16,19), Back2=C(26,26,31), Panel=C(22,22,26), Border=C(50,50,58),
                    Text=C(240,240,244), Sub=C(150,150,162), Accent=C(244,63,94), Accent2=C(253,164,175),
                    Field=C(30,30,36), FieldBorder=C(60,60,70) },
                new Theme { Id=6, Name="青空蓝", Desc="顶部横幅 · 明亮通透", Layout=1, Dark=false,
                    Back1=C(240,249,255), Back2=C(222,241,254), Panel=C(255,255,255), Border=C(206,230,247),
                    Text=C(11,42,64), Sub=C(88,130,160), Accent=C(14,165,233), Accent2=C(125,211,252),
                    Field=C(255,255,255), FieldBorder=C(190,222,242) },
                new Theme { Id=7, Name="玫瑰金", Desc="居中卡片 · 柔光质感", Layout=2, Dark=false,
                    Back1=C(253,246,247), Back2=C(250,234,237), Panel=C(255,255,255), Border=C(240,214,220),
                    Text=C(48,20,26), Sub=C(150,100,110), Accent=C(225,29,72), Accent2=C(253,164,175),
                    Field=C(255,252,253), FieldBorder=C(238,206,213) },
                new Theme { Id=8, Name="森林绿", Desc="左侧品牌栏 · 自然清新", Layout=0, Dark=false,
                    Back1=C(246,251,245), Back2=C(233,245,231), Panel=C(255,255,255), Border=C(214,232,212),
                    Text=C(22,45,26), Sub=C(95,130,100), Accent=C(34,197,94), Accent2=C(134,239,172),
                    Field=C(255,255,255), FieldBorder=C(206,228,204) },
                new Theme { Id=9, Name="赛博霓虹", Desc="居中卡片 · 黑底霓虹", Layout=2, Dark=true,
                    Back1=C(6,8,14), Back2=C(13,16,26), Panel=C(12,14,22), Border=C(34,46,62),
                    Text=C(226,247,255), Sub=C(120,152,172), Accent=C(34,211,238), Accent2=C(232,121,249),
                    Field=C(17,21,31), FieldBorder=C(40,54,72) }
            };
        }

        private static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }

        public Color Mix(Color a, Color b, float k)
        {
            k = Math.Max(0f, Math.Min(1f, k));
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * k),
                (int)(a.G + (b.G - a.G) * k),
                (int)(a.B + (b.B - a.B) * k));
        }
    }

    /// <summary>安装向导运行状态（含可点击区域），供安装程序与制作器预览共用。</summary>
    public class WizardModel
    {
        public string AppName = "我的软件";
        public string Version = "1.0.0";
        public string Publisher = "";
        public string Dir = "";
        public string ExeName = "";

        // 安装目录输入框的编辑状态（自绘输入框，支持直接键入）
        public bool DirFocused = false;
        public int DirCaret = 0;
        public float DirScroll = 0f;
        public bool CaretOn = true;
        public bool DirInvalid = false;

        public int Step = 0;                 // 0 位置 / 1 安装中 / 2 完成
        public bool AllowChangeDir = true;
        public bool DesktopEnabled = true;
        public bool MenuEnabled = true;
        public bool DesktopChecked = true;
        public bool MenuChecked = true;
        public bool AutoLaunch = false;
        public bool AutoMode = false;        // 自动覆盖模式（已锁定目录）
        public bool UninstallMode = false;   // 卸载向导模式
        public bool Installing = false;

        public float Progress = 0f;
        public string StatusText = "";
        public string DetailText = "";

        public List<string> DetectedTitles = new List<string>();
        public List<string> DetectedSubs = new List<string>();
        public int SelectedDetected = -1;

        public string Hover = "";
        public Dictionary<string, Rectangle> Hits = new Dictionary<string, Rectangle>();

        public void Reset()
        {
            Hits.Clear();
        }
    }

    /// <summary>安装向导界面绘制（逻辑坐标 1020x660，由调用方负责 DPI 缩放）。</summary>
    public static class WizardPaint
    {
        public const int LogicalW = 1020;
        public const int LogicalH = 660;

        public static void Render(Graphics g, Size size, Theme t, WizardModel m)
        {
            m.Reset();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float W = size.Width, H = size.Height;
            RectangleF all = new RectangleF(0, 0, W, H);

            if (!t.Dark)
            {
                using (LinearGradientBrush b = new LinearGradientBrush(all, t.Back1, t.Back2, 90f))
                    g.FillRectangle(b, all);
            }
            else
            {
                using (LinearGradientBrush b = new LinearGradientBrush(all, t.Back1, t.Back2, 35f))
                    g.FillRectangle(b, all);
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(-160, -220, 620, 620);
                    using (PathGradientBrush pb = new PathGradientBrush(gp))
                    {
                        pb.CenterColor = Color.FromArgb(46, t.Accent);
                        pb.SurroundColors = new Color[] { Color.FromArgb(0, t.Accent) };
                        g.FillPath(pb, gp);
                    }
                }
            }

            RectangleF body;
            switch (t.Layout)
            {
                case 0:
                    DrawRail(g, W, H, t, m);
                    body = new RectangleF(346, 64, W - 346 - 42, H - 64 - 44);
                    break;
                case 1:
                    DrawTopHeader(g, W, t, m);
                    body = new RectangleF(52, 128, W - 104, H - 128 - 44);
                    break;
                case 2:
                {
                    RectangleF card = new RectangleF((W - 840) / 2, 24, 840, H - 48);
                    DrawCard(g, card, t);
                    DrawCardBrand(g, card, t, m);
                    body = new RectangleF(card.X + 44, card.Y + 152, card.Width - 88, card.Height - 196);
                    break;
                }
                case 3:
                {
                    RectangleF card = new RectangleF(52, 40, W - 104, H - 40 - 140);
                    DrawCard(g, card, t);
                    DrawCardBrand(g, card, t, m);
                    body = new RectangleF(card.X + 44, card.Y + 118, card.Width - 88, card.Height - 154);
                    DrawBannerBand(g, W, H, t, m);
                    break;
                }
                default:
                {
                    DrawSplit(g, W, H, t, m);
                    RectangleF card = new RectangleF(300, 40, W - 300 - 40, H - 80);
                    DrawCard(g, card, t);
                    body = new RectangleF(card.X + 44, card.Y + 44, card.Width - 88, card.Height - 88);
                    break;
                }
            }

            DrawBody(g, body, t, m);
            DrawTitleButtons(g, W, t, m);
        }

        // ---------------------------------------------------------------- chrome

        private static void DrawRail(Graphics g, float W, float H, Theme t, WizardModel m)
        {
            RectangleF rail = new RectangleF(0, 0, 300, H);
            using (LinearGradientBrush b = new LinearGradientBrush(rail,
                t.Mix(t.Panel, t.Accent, 0.10f), t.Back1, 90f))
                g.FillRectangle(b, rail);
            using (Pen p = new Pen(t.Border, 1f))
                g.DrawLine(p, 300, 0, 300, H);
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(-80, -160, 420, 420);
                using (PathGradientBrush pb = new PathGradientBrush(gp))
                {
                    pb.CenterColor = Color.FromArgb(60, t.Accent);
                    pb.SurroundColors = new Color[] { Color.FromArgb(0, t.Accent) };
                    g.FillPath(pb, gp);
                }
            }

            DrawLogo(g, new RectangleF(38, 46, 74, 74), t, 30f, Initial(m.AppName));
            Text(g, m.AppName, 30f, FontStyle.Bold, t.Text, new RectangleF(38, 138, 220, 44), StringAlignment.Near, StringAlignment.Near);

            string ver = "v" + m.Version + "  ·  Windows 64 位";
            RectangleF chip = new RectangleF(38, 190, Math.Min(224, Measure(g, ver, 12f) + 26), 28);
            FillRound(g, chip, 14, Color.FromArgb(t.Dark ? 36 : 20, t.Accent));
            StrokeRound(g, chip, 14, Color.FromArgb(t.Dark ? 70 : 40, t.Accent));
            Text(g, ver, 12f, FontStyle.Regular, t.Accent2, chip, StringAlignment.Center, StringAlignment.Center);

            using (Pen p = new Pen(Color.FromArgb(t.Dark ? 60 : 28, t.Border), 1f))
                g.DrawLine(p, 38, 252, 262, 252);

            string[] bullets = m.UninstallMode
                ? new string[] { "移除程序文件与快捷方式", "清理安装目录", "注销卸载注册信息" }
                : new string[] { "安装包内置全部程序文件", "自动识别本机已安装版本", "创建桌面与开始菜单快捷方式" };
            float y = 278;
            foreach (string s in bullets)
            {
                FillRound(g, new RectangleF(38, y + 4, 7, 7), 3.5f, t.Accent);
                Text(g, s, 13f, FontStyle.Regular, t.Sub, new RectangleF(56, y - 2, 208, 40), StringAlignment.Near, StringAlignment.Near);
                y += 46;
            }

            FillRound(g, new RectangleF(38, H - 62, 8, 8), 4f, t.Dark ? t.Accent2 : t.Accent);
            Text(g, m.UninstallMode ? "无需管理员权限 · 安全卸载" : "无需管理员权限 · 单文件安装", 12f, FontStyle.Regular, t.Sub,
                new RectangleF(54, H - 68, 220, 24), StringAlignment.Near, StringAlignment.Near);
        }

        private static void DrawTopHeader(Graphics g, float W, Theme t, WizardModel m)
        {
            RectangleF header = new RectangleF(0, 0, W, 100);
            using (LinearGradientBrush b = new LinearGradientBrush(header,
                t.Mix(t.Panel, t.Accent, t.Dark ? 0.14f : 0.05f), t.Back1, 90f))
                g.FillRectangle(b, header);
            using (Pen p = new Pen(t.Border, 1f))
                g.DrawLine(p, 0, 100, W, 100);

            DrawLogo(g, new RectangleF(44, 25, 50, 50), t, 21f, Initial(m.AppName));
            Text(g, m.AppName, 22f, FontStyle.Bold, t.Text, new RectangleF(108, 30, 360, 34), StringAlignment.Near, StringAlignment.Near);
            Text(g, ((m.UninstallMode ? "卸载向导" : "安装向导") + "  ·  v" + m.Version), 12f, FontStyle.Regular, t.Sub,
                new RectangleF(110, 62, 360, 22), StringAlignment.Near, StringAlignment.Near);

            Text(g, "单文件安装包 · 内置全部文件", 12f, FontStyle.Regular, t.Sub,
                new RectangleF(W - 330, 42, 280, 22), StringAlignment.Far, StringAlignment.Near);
        }

        private static void DrawCardBrand(Graphics g, RectangleF card, Theme t, WizardModel m)
        {
            DrawLogo(g, new RectangleF(card.X + 44, card.Y + 34, 40, 40), t, 17f, Initial(m.AppName));
            Text(g, m.AppName, 19f, FontStyle.Bold, t.Text,
                new RectangleF(card.X + 96, card.Y + 38, 380, 30), StringAlignment.Near, StringAlignment.Near);
            Text(g, ((m.UninstallMode ? "卸载向导" : "安装向导") + "  ·  v" + m.Version), 11.5f, FontStyle.Regular, t.Sub,
                new RectangleF(card.X + 98, card.Y + 62, 380, 20), StringAlignment.Near, StringAlignment.Near);
        }

        private static void DrawBannerBand(Graphics g, float W, float H, Theme t, WizardModel m)
        {
            RectangleF band = new RectangleF(0, H - 124, W, 124);
            using (LinearGradientBrush b = new LinearGradientBrush(band, t.Accent, t.Accent2, 15f))
                g.FillRectangle(b, band);

            RectangleF logo = new RectangleF(52, H - 96, 46, 46);
            FillRound(g, logo, 12, Color.FromArgb(64, Color.White));
            Text(g, Initial(m.AppName), 20f, FontStyle.Bold, Color.White, logo, StringAlignment.Center, StringAlignment.Center);

            Text(g, m.AppName, 21f, FontStyle.Bold, Color.White, new RectangleF(114, H - 92, 520, 32), StringAlignment.Near, StringAlignment.Near);
            Text(g, m.UninstallMode ? "安全移除程序文件、快捷方式与注册信息" : "单文件安装包 · 无需任何运行环境 · 离线可用", 12f, FontStyle.Regular, Color.FromArgb(235, 255, 255, 255),
                new RectangleF(116, H - 56, 620, 22), StringAlignment.Near, StringAlignment.Near);
            Text(g, "v" + m.Version, 13f, FontStyle.Bold, Color.FromArgb(240, 255, 255, 255),
                new RectangleF(W - 220, H - 82, 168, 24), StringAlignment.Far, StringAlignment.Near);
        }

        private static void DrawSplit(Graphics g, float W, float H, Theme t, WizardModel m)
        {
            RectangleF band = new RectangleF(0, 0, 320, H);
            using (LinearGradientBrush b = new LinearGradientBrush(band, t.Mix(t.Accent, Color.Black, 0.12f), t.Mix(t.Accent2, Color.Black, 0.32f), 100f))
                g.FillRectangle(b, band);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(38, Color.Black)))
                g.FillRectangle(b, new RectangleF(320, 0, 26, H));

            RectangleF logo = new RectangleF(44, 60, 62, 62);
            FillRound(g, logo, 18, Color.FromArgb(58, Color.White));
            Text(g, Initial(m.AppName), 26f, FontStyle.Bold, Color.White, logo, StringAlignment.Center, StringAlignment.Center);

            Text(g, m.AppName, 26f, FontStyle.Bold, Color.White, new RectangleF(44, 146, 236, 74), StringAlignment.Near, StringAlignment.Near);
            Text(g, ((m.UninstallMode ? "卸载向导" : "安装向导") + "  ·  v" + m.Version), 12.5f, FontStyle.Regular, Color.FromArgb(230, 255, 255, 255),
                new RectangleF(44, 196, 236, 24), StringAlignment.Near, StringAlignment.Near);

            Text(g, m.UninstallMode ? "移除程序文件、快捷方式与注册信息。" : "内置全部程序文件，离线即可完成安装。", 12f, FontStyle.Regular,
                Color.FromArgb(215, 255, 255, 255), new RectangleF(44, 250, 232, 76), StringAlignment.Near, StringAlignment.Near);

            Text(g, "无需管理员权限", 12f, FontStyle.Regular, Color.FromArgb(225, 255, 255, 255),
                new RectangleF(44, H - 62, 232, 22), StringAlignment.Near, StringAlignment.Near);
        }

        private static void DrawCard(Graphics g, RectangleF card, Theme t)
        {
            for (int i = 10; i >= 1; i--)
            {
                RectangleF sh = new RectangleF(card.X - i, card.Y + i * 2, card.Width + i * 2, card.Height);
                FillRound(g, sh, 22, Color.FromArgb(t.Dark ? 6 : 8, Color.Black));
            }
            FillRound(g, card, 20, t.Panel);
            StrokeRound(g, card, 20, t.Border);
        }

        private static void DrawBody(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            DrawSteps(g, b, t, m);
            RectangleF c = new RectangleF(b.X, b.Y + 46, b.Width, b.Height - 46);
            if (m.UninstallMode)
            {
                if (m.Step == 0) DrawUninstall0(g, c, t, m);
                else if (m.Step == 1) DrawStep1(g, c, t, m);
                else DrawUninstallDone(g, c, t, m);
                return;
            }
            if (m.Step == 0) DrawStep0(g, c, t, m);
            else if (m.Step == 1) DrawStep1(g, c, t, m);
            else DrawStep2(g, c, t, m);
        }

        private static void DrawSteps(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            string[] labels = m.UninstallMode
                ? new string[] { "确认卸载", "正在卸载", "卸载完成" }
                : new string[] { "安装位置", "正在安装", "安装完成" };
            float x = b.X;
            float cy = b.Y + 14;
            for (int i = 0; i < 3; i++)
            {
                RectangleF circle = new RectangleF(x, cy - 12, 24, 24);
                bool active = i <= m.Step;
                if (active)
                {
                    using (LinearGradientBrush b2 = new LinearGradientBrush(circle, t.Accent, t.Accent2, 45f))
                        g.FillPath(b2, Rounded(circle, 12));
                }
                else
                {
                    FillRound(g, circle, 12, Color.FromArgb(t.Dark ? 18 : 245, t.Text));
                    StrokeRound(g, circle, 12, t.Border);
                }
                Color numColor = active ? Color.White : t.Sub;
                Text(g, (i + 1).ToString(), 11f, FontStyle.Bold, numColor, circle, StringAlignment.Center, StringAlignment.Center);

                RectangleF lab = new RectangleF(x + 32, cy - 12, Measure(g, labels[i], 12.5f) + 6, 24);
                Text(g, labels[i], 12.5f, active ? FontStyle.Bold : FontStyle.Regular,
                    i == m.Step ? t.Text : t.Sub, lab, StringAlignment.Near, StringAlignment.Center);
                x = lab.Right + 14;
                if (i < 2)
                {
                    Text(g, "›", 13f, FontStyle.Regular, Color.FromArgb(120, t.Sub),
                        new RectangleF(x, cy - 14, 16, 28), StringAlignment.Center, StringAlignment.Center);
                    x += 18;
                }
            }
        }

        // ---------------------------------------------------------------- steps

        private static void DrawUninstall0(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            float y = b.Y + 6;
            Text(g, "卸载 " + m.AppName, 30f, FontStyle.Bold, t.Text, new RectangleF(b.X, y, b.Width, 40),
                StringAlignment.Near, StringAlignment.Near);
            Text(g, "将从以下位置移除程序文件、快捷方式和注册信息，此操作不可恢复。", 13f, FontStyle.Regular, t.Sub,
                new RectangleF(b.X, y + 44, b.Width, 24), StringAlignment.Near, StringAlignment.Near);

            RectangleF field = new RectangleF(b.X, y + 84, b.Width, 56);
            FillRound(g, field, 12, t.Field);
            StrokeRound(g, field, 12, Color.FromArgb(140, t.FieldBorder));
            DrawFolderIcon(g, new RectangleF(field.X + 18, field.Y + 17, 22, 20), t.Accent);
            Text(g, m.Dir ?? "", 14f, FontStyle.Regular, t.Text,
                new RectangleF(field.X + 52, field.Y, field.Width - 70, field.Height),
                StringAlignment.Near, StringAlignment.Center);

            RectangleF note = new RectangleF(b.X, field.Bottom + 16, b.Width, 52);
            FillRound(g, note, 12, Color.FromArgb(t.Dark ? 20 : 10, t.Accent));
            StrokeRound(g, note, 12, Color.FromArgb(70, t.Accent));
            Text(g, "卸载会删除该软件在安装目录中的全部文件，并移除桌面和开始菜单快捷方式。", 11.5f, FontStyle.Regular,
                Color.FromArgb(200, t.Sub), new RectangleF(note.X + 16, note.Y + 6, note.Width - 32, 40),
                StringAlignment.Near, StringAlignment.Center);

            float rowY = b.Bottom - 52;
            RectangleF uninstall = new RectangleF(b.Right - 190, rowY, 190, 48);
            DrawPrimary(g, uninstall, "开始卸载", t, m.Hover == "install");
            m.Hits["install"] = R(uninstall);

            RectangleF cancel = new RectangleF(uninstall.X - 108, rowY + 4, 96, 44);
            DrawGhost(g, cancel, "取消", t, m.Hover == "cancel");
            m.Hits["cancel"] = R(cancel);

            Text(g, "建议先关闭正在运行的 " + m.AppName + "。", 11.5f, FontStyle.Regular,
                Color.FromArgb(170, t.Sub), new RectangleF(b.X, rowY + 14, b.Width - 330, 24),
                StringAlignment.Near, StringAlignment.Center);
        }

        private static void DrawUninstallDone(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            float top = b.Y + Math.Max(4, (b.Height - 270) / 2);
            RectangleF circle = new RectangleF(b.X + b.Width / 2 - 33, top, 66, 66);
            using (LinearGradientBrush br = new LinearGradientBrush(circle, t.Accent, t.Accent2, 45f))
                g.FillPath(br, Rounded(circle, 33));
            using (Pen p = new Pen(Color.White, 4f))
            {
                PointF a = new PointF(circle.X + 18, circle.Y + 34);
                PointF c1 = new PointF(circle.X + 29, circle.Y + 45);
                PointF c2 = new PointF(circle.X + 49, circle.Y + 22);
                g.DrawLine(p, a, c1);
                g.DrawLine(p, c1, c2);
            }

            Text(g, "卸载完成", 27f, FontStyle.Bold, t.Text,
                new RectangleF(b.X, top + 84, b.Width, 38), StringAlignment.Center, StringAlignment.Near);
            Text(g, m.AppName + " 已从电脑中移除", 13f, FontStyle.Regular, t.Sub,
                new RectangleF(b.X, top + 128, b.Width, 24), StringAlignment.Center, StringAlignment.Near);
            Text(g, "程序目录将在向导关闭后自动清理", 11.5f, FontStyle.Regular, Color.FromArgb(175, t.Sub),
                new RectangleF(b.X, top + 154, b.Width, 22), StringAlignment.Center, StringAlignment.Near);

            RectangleF finish = new RectangleF(b.Right - 220, b.Bottom - 54, 220, 48);
            DrawPrimary(g, finish, "完成", t, m.Hover == "finish");
            m.Hits["finish"] = R(finish);
        }

        private static void DrawStep0(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            float y = b.Y + 6;
            bool stacked = b.Width < 700;
            bool shortLabels = b.Width < 820;
            float rowY0 = b.Bottom - 52;
            float checkY = stacked ? rowY0 - 52 : rowY0;
            Text(g, "选择安装位置", 30f, FontStyle.Bold, t.Text, new RectangleF(b.X, y, b.Width, 40),
                StringAlignment.Near, StringAlignment.Near);

            string sub = m.AutoMode
                ? "已检测到本机安装记录，将直接覆盖安装到下列目录。"
                : (m.DetectedTitles.Count > 0
                    ? "向导已扫描到本机的安装记录，可直接覆盖，也可以安装到新目录。"
                    : "确认安装目录后即可开始安装，整个过程不会修改系统文件。");
            Text(g, sub, 13f, FontStyle.Regular, t.Sub, new RectangleF(b.X, y + 44, b.Width, 24),
                StringAlignment.Near, StringAlignment.Near);

            // 安装目录（可直接键入的自绘输入框）
            RectangleF field = new RectangleF(b.X, y + 84, b.Width, 56);
            FillRound(g, field, 12, t.Field);
            Color border = !m.AllowChangeDir
                ? Color.FromArgb(140, t.FieldBorder)
                : (m.DirFocused ? t.Accent : (m.DirInvalid ? Color.FromArgb(232, 90, 90) : t.FieldBorder));
            StrokeRound(g, field, 12, border);
            if (m.DirFocused)
                StrokeRound(g, new RectangleF(field.X + 1, field.Y + 1, field.Width - 2, field.Height - 2), 11,
                    Color.FromArgb(70, t.Accent));

            DrawFolderIcon(g, new RectangleF(field.X + 18, field.Y + 17, 22, 20), t.Accent);
            float pathLeft = field.X + 52;
            float pathRight = m.AllowChangeDir ? field.Right - 108 : field.Right - 16;
            float avail = pathRight - pathLeft - 4;
            if (avail < 30) avail = 30;

            string shown = m.Dir ?? "";
            float caretPx = 0;
            if (m.DirFocused && m.CaretOn)
                caretPx = MeasureRange(g, shown, 0, Math.Min(m.DirCaret, shown.Length), 14f);
            else if (m.DirFocused)
                caretPx = MeasureRange(g, shown, 0, Math.Min(m.DirCaret, shown.Length), 14f);
            if (m.DirFocused)
            {
                if (caretPx - m.DirScroll > avail - 3) m.DirScroll = caretPx - avail + 3;
                if (caretPx - m.DirScroll < 0) m.DirScroll = caretPx;
                if (m.DirScroll < 0) m.DirScroll = 0;
            }
            else m.DirScroll = 0;

            GraphicsState state = g.Save();
            g.SetClip(new RectangleF(pathLeft, field.Y + 2, avail, field.Height - 4), CombineMode.Intersect);
            if (shown.Length == 0)
            {
                Text(g, "直接输入安装目录，或点右侧“更改…”选择", 13f, FontStyle.Regular,
                    Color.FromArgb(150, t.Sub), new RectangleF(pathLeft, field.Y, avail, field.Height),
                    StringAlignment.Near, StringAlignment.Center);
            }
            else
            {
                float w = Measure(g, shown, 14f) + 24;
                Text(g, shown, 14f, FontStyle.Regular, m.DirInvalid ? Color.FromArgb(226, 84, 84) : t.Text,
                    new RectangleF(pathLeft - m.DirScroll, field.Y, w, field.Height),
                    StringAlignment.Near, StringAlignment.Center);
            }
            if (m.DirFocused && m.CaretOn)
            {
                float cx = pathLeft + caretPx - m.DirScroll;
                if (cx >= pathLeft - 1 && cx <= pathRight + 1)
                {
                    using (Pen pen = new Pen(t.Accent, 1.8f))
                        g.DrawLine(pen, cx, field.Y + 14, cx, field.Bottom - 14);
                }
            }
            g.Restore(state);

            if (m.DirInvalid)
                Text(g, "路径格式不正确，请填写完整路径（例如 D:\\Apps\\软件名）", 11f, FontStyle.Regular,
                    Color.FromArgb(226, 84, 84), new RectangleF(field.X, field.Bottom + 4, field.Width, 18),
                    StringAlignment.Near, StringAlignment.Near);

            if (m.AllowChangeDir)
                m.Hits["dir"] = R(new RectangleF(pathLeft, field.Y, avail + 4, field.Height));

            if (m.AllowChangeDir)
            {
                RectangleF change = new RectangleF(field.Right - 96, field.Y + 10, 86, 36);
                FillRound(g, change, 9, m.Hover == "change" ? Color.FromArgb(22, t.Accent) : Color.FromArgb(t.Dark ? 10 : 16, t.Accent));
                StrokeRound(g, change, 9, Color.FromArgb(90, t.Accent));
                Text(g, "更改…", 12.5f, FontStyle.Regular, t.Dark ? t.Accent2 : t.Accent, change,
                    StringAlignment.Center, StringAlignment.Center);
                m.Hits["change"] = R(change);
            }


            // 已安装记录
            int maxRows = (int)((checkY - 12 - (y + 158) - 40) / 46);
            if (maxRows < 0) maxRows = 0;
            int n = Math.Min(Math.Min(3, m.DetectedTitles.Count), maxRows);
            if (n > 0)
            {
                RectangleF card = new RectangleF(b.X, y + 158, b.Width, 40 + n * 46);
                FillRound(g, card, 12, Color.FromArgb(t.Dark ? 26 : 12, t.Accent));
                StrokeRound(g, card, 12, Color.FromArgb(70, t.Accent));

                RectangleF chip = new RectangleF(card.X + 14, card.Y + 12, Math.Min(240, Measure(g, "已检测到 " + m.DetectedTitles.Count + " 个已安装版本", 11.5f) + 22), 22);
                FillRound(g, chip, 11, Color.FromArgb(46, t.Accent));
                Text(g, "已检测到 " + m.DetectedTitles.Count + " 个已安装版本", 11.5f, FontStyle.Bold,
                    t.Dark ? t.Accent2 : t.Accent, chip, StringAlignment.Center, StringAlignment.Center);

                string note = m.SelectedDetected >= 0 ? "默认覆盖写入该目录" : "请选择要覆盖的目录";
                Text(g, note, 11.5f, FontStyle.Regular, t.Sub,
                    new RectangleF(card.X + 260, card.Y + 10, card.Width - 274, 24), StringAlignment.Far, StringAlignment.Near);

                for (int i = 0; i < n; i++)
                {
                    RectangleF row = new RectangleF(card.X + 12, card.Y + 38 + i * 46, card.Width - 24, 42);
                    if (m.SelectedDetected == i)
                    {
                        FillRound(g, row, 9, Color.FromArgb(t.Dark ? 40 : 22, t.Accent));
                        StrokeRound(g, row, 9, Color.FromArgb(80, t.Accent));
                    }
                    RectangleF dot = new RectangleF(row.X + 12, row.Y + 13, 15, 15);
                    StrokeRound(g, dot, 7.5f, m.SelectedDetected == i ? t.Accent : Color.FromArgb(120, t.Sub));
                    if (m.SelectedDetected == i) FillRound(g, new RectangleF(dot.X + 4, dot.Y + 4, 7, 7), 3.5f, t.Accent);

                    Text(g, m.DetectedTitles[i], 12.5f, FontStyle.Bold, t.Text,
                        new RectangleF(row.X + 38, row.Y + 2, row.Width - 200, 20), StringAlignment.Near, StringAlignment.Near);
                    Text(g, m.DetectedSubs[i], 11f, FontStyle.Regular, t.Sub,
                        new RectangleF(row.X + 38, row.Y + 20, row.Width - 200, 18), StringAlignment.Near, StringAlignment.Near);

                    if (m.SelectedDetected == i)
                    {
                        RectangleF tag = new RectangleF(row.Right - 118, row.Y + 9, 106, 22);
                        FillRound(g, tag, 11, Color.FromArgb(52, t.Accent));
                        Text(g, "默认升级目标", 10.5f, FontStyle.Regular, t.Dark ? t.Accent2 : t.Accent, tag,
                            StringAlignment.Center, StringAlignment.Center);
                    }
                    else
                    {
                        Text(g, "点击选用", 10.5f, FontStyle.Regular, t.Sub,
                            new RectangleF(row.Right - 118, row.Y + 9, 106, 22), StringAlignment.Far, StringAlignment.Center);
                    }
                    m.Hits["row" + i] = R(row);
                }
            }

            else if (m.DetectedTitles.Count > 0)
            {
                RectangleF bar = new RectangleF(b.X, y + 150, b.Width, 36);
                bool sel = m.SelectedDetected == 0;
                FillRound(g, bar, 10, Color.FromArgb(t.Dark ? 26 : 12, t.Accent));
                StrokeRound(g, bar, 10, Color.FromArgb(sel ? 110 : 70, t.Accent));
                Text(g, "已检测到 " + m.DetectedTitles.Count + " 个已安装版本 · 点击切换：" + m.DetectedSubs[0],
                    11.5f, FontStyle.Regular, sel ? (t.Dark ? t.Accent2 : t.Accent) : t.Sub,
                    new RectangleF(bar.X + 14, bar.Y, bar.Width - 28, bar.Height), StringAlignment.Near, StringAlignment.Center);
                m.Hits["row0"] = R(bar);
            }

            // 底部：选项 + 按钮
            float rowY = rowY0;
            float bx = b.X;
            string desktopLabel = shortLabels ? "桌面快捷方式" : "创建桌面快捷方式";
            string menuLabel = shortLabels ? "开始菜单快捷方式" : "创建开始菜单快捷方式";
            if (m.DesktopEnabled)
            {
                DrawCheck(g, new RectangleF(bx, checkY + 13, 20, 20), m.DesktopChecked, t);
                Text(g, desktopLabel, 12.5f, FontStyle.Regular, t.Text,
                    new RectangleF(bx + 28, checkY, 170, 46), StringAlignment.Near, StringAlignment.Center);
                m.Hits["cbDesktop"] = R(new RectangleF(bx, checkY, 196, 46));
                bx += 200;
            }
            if (m.MenuEnabled)
            {
                DrawCheck(g, new RectangleF(bx, checkY + 13, 20, 20), m.MenuChecked, t);
                Text(g, menuLabel, 12.5f, FontStyle.Regular, t.Text,
                    new RectangleF(bx + 28, checkY, 186, 46), StringAlignment.Near, StringAlignment.Center);
                m.Hits["cbStart"] = R(new RectangleF(bx, checkY, 214, 46));
            }

            RectangleF install = new RectangleF(b.Right - 150, rowY + 2, 150, 48);
            DrawPrimary(g, install, "开始安装", t, m.Hover == "install");
            m.Hits["install"] = R(install);

            RectangleF cancel = new RectangleF(install.X - 108, rowY + 4, 96, 44);
            DrawGhost(g, cancel, "取消", t, m.Hover == "cancel");
            m.Hits["cancel"] = R(cancel);
        }

        private static void DrawStep1(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            float top = b.Y + Math.Max(10, (b.Height - 260) / 2);
            Text(g, (m.UninstallMode ? "正在卸载 " : "正在安装 ") + m.AppName, 27f, FontStyle.Bold, t.Text,
                new RectangleF(b.X, top, b.Width, 38), StringAlignment.Near, StringAlignment.Near);
            Text(g, m.StatusText, 13.5f, FontStyle.Regular, t.Sub,
                new RectangleF(b.X, top + 46, b.Width, 24), StringAlignment.Near, StringAlignment.Near);

            RectangleF bar = new RectangleF(b.X, top + 100, b.Width, 12);
            FillRound(g, bar, 6, t.Dark ? Color.FromArgb(30, t.Text) : Color.FromArgb(240, t.Back2));
            float w = Math.Max(0, Math.Min(1f, m.Progress)) * bar.Width;
            if (w > 4)
            {
                RectangleF fill = new RectangleF(bar.X, bar.Y, w, bar.Height);
                using (LinearGradientBrush br = new LinearGradientBrush(bar, t.Accent, t.Accent2, 0f))
                    g.FillPath(br, Rounded(fill, 6));
            }

            Text(g, ((int)(m.Progress * 100)) + "%", 12.5f, FontStyle.Bold, t.Text,
                new RectangleF(b.Right - 80, top + 120, 80, 22), StringAlignment.Far, StringAlignment.Near);
            Text(g, m.DetailText, 11.5f, FontStyle.Regular, t.Sub,
                new RectangleF(b.X, top + 122, b.Width - 90, 22), StringAlignment.Near, StringAlignment.Near);

            Text(g, m.UninstallMode ? "卸载过程中请勿关闭窗口" : "安装过程中请勿关闭窗口", 11f, FontStyle.Regular, Color.FromArgb(160, t.Sub),
                new RectangleF(b.X, top + 168, b.Width, 20), StringAlignment.Near, StringAlignment.Near);
        }

        private static void DrawStep2(Graphics g, RectangleF b, Theme t, WizardModel m)
        {
            float top = b.Y + Math.Max(4, (b.Height - 270) / 2);
            RectangleF circle = new RectangleF(b.X + b.Width / 2 - 33, top, 66, 66);
            using (LinearGradientBrush br = new LinearGradientBrush(circle, t.Accent, t.Accent2, 45f))
                g.FillPath(br, Rounded(circle, 33));
            using (Pen p = new Pen(Color.White, 4f))
            {
                PointF a = new PointF(circle.X + 18, circle.Y + 34);
                PointF c1 = new PointF(circle.X + 29, circle.Y + 45);
                PointF c2 = new PointF(circle.X + 49, circle.Y + 22);
                g.DrawLine(p, a, c1);
                g.DrawLine(p, c1, c2);
            }

            Text(g, "安装完成", 27f, FontStyle.Bold, t.Text,
                new RectangleF(b.X, top + 84, b.Width, 38), StringAlignment.Center, StringAlignment.Near);
            Text(g, m.AppName + " v" + m.Version + " 已成功安装", 13f, FontStyle.Regular, t.Sub,
                new RectangleF(b.X, top + 128, b.Width, 24), StringAlignment.Center, StringAlignment.Near);
            Text(g, m.Dir, 12f, FontStyle.Regular, Color.FromArgb(190, t.Sub),
                new RectangleF(b.X, top + 154, b.Width, 22), StringAlignment.Center, StringAlignment.Near);

            float rowY = b.Bottom - 56;
            RectangleF launch = new RectangleF(b.Right - 220, rowY + 2, 220, 48);

            if (m.AutoLaunch)
            {
                DrawPrimary(g, launch, "运行 " + m.AppName, t, m.Hover == "launch");
                m.Hits["launch"] = R(launch);

                RectangleF finishGhost = new RectangleF(launch.X - 108, rowY + 4, 96, 44);
                DrawGhost(g, finishGhost, "完成", t, m.Hover == "finish");
                m.Hits["finish"] = R(finishGhost);

                Text(g, "点击“运行”会先关闭安装向导，再启动程序", 11.5f, FontStyle.Regular,
                    Color.FromArgb(170, t.Sub), new RectangleF(b.X, rowY + 14, b.Width - 340, 24),
                    StringAlignment.Near, StringAlignment.Center);
            }
            else
            {
                DrawPrimary(g, launch, "完成", t, m.Hover == "finish");
                m.Hits["finish"] = R(launch);

                Text(g, "安装已完成，点击“完成”关闭安装向导", 11.5f, FontStyle.Regular,
                    Color.FromArgb(170, t.Sub), new RectangleF(b.X, rowY + 14, b.Width - 240, 24),
                    StringAlignment.Near, StringAlignment.Center);
            }
        }

        // ---------------------------------------------------------------- atoms

        private static void DrawTitleButtons(Graphics g, float W, Theme t, WizardModel m)
        {
            RectangleF min = new RectangleF(W - 92, 0, 46, 46);
            RectangleF close = new RectangleF(W - 46, 0, 46, 46);
            Color iconColor = t.Dark ? Color.FromArgb(220, t.Text) : Color.FromArgb(120, t.Sub);

            if (m.Hover == "close") FillRound(g, close, 0, Color.FromArgb(210, 232, 74, 74));
            if (m.Hover == "min") FillRound(g, min, 0, Color.FromArgb(t.Dark ? 30 : 18, t.Text));

            using (Pen p = new Pen(m.Hover == "close" ? Color.White : iconColor, 1.6f))
            {
                g.DrawLine(p, close.X + 18, close.Y + 18, close.Right - 18, close.Bottom - 18);
                g.DrawLine(p, close.Right - 18, close.Y + 18, close.X + 18, close.Bottom - 18);
                g.DrawLine(p, min.X + 17, min.Y + 24, min.Right - 17, min.Y + 24);
            }
            m.Hits["min"] = R(min);
            m.Hits["close"] = R(close);
            m.Hits["drag"] = new Rectangle(0, 0, (int)(W - 92), 46);
        }

        private static void DrawPrimary(Graphics g, RectangleF r, string label, Theme t, bool hover)
        {
            RectangleF rr = hover ? new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2) : r;
            using (LinearGradientBrush b = new LinearGradientBrush(rr, t.Accent, t.Accent2, 0f))
                g.FillPath(b, Rounded(rr, 12));
            using (SolidBrush sh = new SolidBrush(Color.FromArgb(30, t.Accent)))
                g.FillPath(sh, Rounded(new RectangleF(rr.X + 2, rr.Bottom - 4, rr.Width - 4, 10), 5));
            Text(g, label, 14f, FontStyle.Bold, Color.White, rr, StringAlignment.Center, StringAlignment.Center);
        }

        private static void DrawGhost(Graphics g, RectangleF r, string label, Theme t, bool hover)
        {
            FillRound(g, r, 12, hover ? Color.FromArgb(t.Dark ? 26 : 16, t.Text) : Color.FromArgb(t.Dark ? 12 : 8, t.Text));
            StrokeRound(g, r, 12, Color.FromArgb(90, t.Border));
            Text(g, label, 13f, FontStyle.Regular, t.Dark ? t.Sub : Color.FromArgb(120, t.Text), r,
                StringAlignment.Center, StringAlignment.Center);
        }

        private static void DrawCheck(Graphics g, RectangleF box, bool on, Theme t)
        {
            if (on)
            {
                FillRound(g, box, 6, t.Accent);
                using (Pen p = new Pen(Color.White, 2.2f))
                {
                    g.DrawLine(p, box.X + 5, box.Y + 10, box.X + 9, box.Y + 14);
                    g.DrawLine(p, box.X + 9, box.Y + 14, box.X + 16, box.Y + 6);
                }
            }
            else
            {
                FillRound(g, box, 6, t.Field);
                StrokeRound(g, box, 6, t.FieldBorder);
            }
        }

        private static void DrawFolderIcon(Graphics g, RectangleF r, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillRectangle(b, r.X + 2, r.Y + 5, r.Width - 4, r.Height - 7);
                g.FillRectangle(b, r.X, r.Y, r.Width * 0.45f, 7);
            }
        }

        private static void DrawLogo(Graphics g, RectangleF r, Theme t, float font, string initial)
        {
            using (LinearGradientBrush b = new LinearGradientBrush(r, t.Accent, t.Accent2, 45f))
                g.FillPath(b, Rounded(r, r.Width * 0.24f));
            Text(g, initial, font, FontStyle.Bold, Color.White, r, StringAlignment.Center, StringAlignment.Center);
        }

        private static string Initial(string s)
        {
            if (string.IsNullOrEmpty(s)) return "S";
            string t = s.Trim();
            if (t.Length == 0) return "S";
            return t.Substring(0, 1).ToUpperInvariant();
        }

        public static GraphicsPath Rounded(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d < 2f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static void FillRound(Graphics g, RectangleF r, float radius, Color c)
        {
            using (GraphicsPath p = Rounded(r, radius))
            using (SolidBrush b = new SolidBrush(c))
                g.FillPath(b, p);
        }

        private static void StrokeRound(Graphics g, RectangleF r, float radius, Color c)
        {
            using (GraphicsPath p = Rounded(r, radius))
            using (Pen pen = new Pen(c, 1f))
                g.DrawPath(pen, p);
        }

        private static Rectangle R(RectangleF r)
        {
            return new Rectangle((int)r.X, (int)r.Y, (int)r.Width, (int)r.Height);
        }

        public static float MeasureRange(Graphics g, string s, int start, int len, float size)
        {
            if (string.IsNullOrEmpty(s) || len <= 0) return 0f;
            if (start < 0) start = 0;
            if (start + len > s.Length) len = s.Length - start;
            if (len <= 0) return 0f;
            return Measure(g, s.Substring(start, len), size);
        }

        public static float Measure(Graphics g, string s, float size)
        {
            using (Font f = new Font("Microsoft YaHei UI", size, FontStyle.Regular, GraphicsUnit.Pixel))
                return g.MeasureString(s, f).Width;
        }

        public static void Text(Graphics g, string s, float size, FontStyle style, Color c,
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
    }
}
