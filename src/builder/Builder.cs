using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YoumuSetup.Builder
{
    public class Project
    {
        public string FilePath = "";
        public string Name = "新项目";
        public string Version = "1.0.0";
        public string Publisher = "";
        public string SourceDir = "";
        public string ExeRel = "";
        public string IconPath = "";
        public string OutDir = "";
        public int Template = 0;
        public bool AllowChangeDir = true;
        public bool DesktopShortcut = true;
        public bool MenuShortcut = true;
        public bool AutoLaunch = true;
        public bool AutoOverwrite = true;
        public string AppId = "{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
        public long Size = 0;

        public string ToJson()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append("  \"name\": \"").Append(Json.Escape(Name)).Append("\",\n");
            sb.Append("  \"version\": \"").Append(Json.Escape(Version)).Append("\",\n");
            sb.Append("  \"publisher\": \"").Append(Json.Escape(Publisher)).Append("\",\n");
            sb.Append("  \"sourceDir\": \"").Append(Json.Escape(SourceDir)).Append("\",\n");
            sb.Append("  \"exeRel\": \"").Append(Json.Escape(ExeRel)).Append("\",\n");
            sb.Append("  \"iconPath\": \"").Append(Json.Escape(IconPath)).Append("\",\n");
            sb.Append("  \"outDir\": \"").Append(Json.Escape(OutDir)).Append("\",\n");
            sb.Append("  \"template\": ").Append(Template).Append(",\n");
            sb.Append("  \"allowChangeDir\": ").Append(AllowChangeDir ? "true" : "false").Append(",\n");
            sb.Append("  \"desktopShortcut\": ").Append(DesktopShortcut ? "true" : "false").Append(",\n");
            sb.Append("  \"menuShortcut\": ").Append(MenuShortcut ? "true" : "false").Append(",\n");
            sb.Append("  \"autoLaunch\": ").Append(AutoLaunch ? "true" : "false").Append(",\n");
            sb.Append("  \"autoOverwrite\": ").Append(AutoOverwrite ? "true" : "false").Append(",\n");
            sb.Append("  \"appId\": \"").Append(Json.Escape(AppId)).Append("\",\n");
            sb.Append("  \"size\": ").Append(Size).Append("\n");
            sb.Append("}");
            return sb.ToString();
        }

        public static Project FromJson(string json, string path)
        {
            Dictionary<string, object> d = Json.ParseObject(json);
            Project p = new Project();
            p.FilePath = path;
            p.Name = Json.Str(d, "name", "新项目");
            p.Version = Json.Str(d, "version", "1.0.0");
            p.Publisher = Json.Str(d, "publisher", "");
            p.SourceDir = Json.Str(d, "sourceDir", "");
            p.ExeRel = Json.Str(d, "exeRel", "");
            p.IconPath = Json.Str(d, "iconPath", "");
            p.OutDir = Json.Str(d, "outDir", "");
            p.Template = (int)Json.Long(d, "template", 0);
            p.AllowChangeDir = Json.Bool(d, "allowChangeDir", true);
            p.DesktopShortcut = Json.Bool(d, "desktopShortcut", true);
            p.MenuShortcut = Json.Bool(d, "menuShortcut", true);
            p.AutoLaunch = Json.Bool(d, "autoLaunch", true);
            p.AutoOverwrite = Json.Bool(d, "autoOverwrite", true);
            p.AppId = Json.Str(d, "appId", "{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}");
            p.Size = Json.Long(d, "size", 0);
            return p;
        }
    }

    public static class ProjectStore
    {
        public static string Dir
        {
            get
            {
                string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YoumuSetupStudio", "projects");
                Directory.CreateDirectory(d);
                return d;
            }
        }

        public static string DefaultOutDir
        {
            get
            {
                string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "优幕安装包");
                Directory.CreateDirectory(d);
                return d;
            }
        }

        public static string SafeName(string name)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in name)
                sb.Append(Array.IndexOf(Path.GetInvalidFileNameChars(), c) >= 0 ? '_' : c);
            return sb.ToString().Trim();
        }

        public static List<Project> LoadAll()
        {
            List<Project> list = new List<Project>();
            foreach (string f in Directory.GetFiles(Dir, "*.json"))
            {
                string fn = Path.GetFileName(f);
                if (string.Equals(fn, "settings.json", StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(fn, "history.json", StringComparison.OrdinalIgnoreCase)) continue;
                try { list.Add(Project.FromJson(File.ReadAllText(f, Encoding.UTF8), f)); }
                catch { }
            }
            return list;
        }

        public static void Save(Project p)
        {
            // 项目文件名与软件名称解耦：名称随时可改，文件本身保持唯一，
            // 否则把“新项目”改名后，再新建“新项目”会写到同一个文件并覆盖旧项目。
            if (string.IsNullOrEmpty(p.FilePath))
                p.FilePath = Path.Combine(Dir, "project-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + "-" +
                    Guid.NewGuid().ToString("N").Substring(0, 8) + ".json");
            string text = p.ToJson();
            string tmp = p.FilePath + ".tmp";
            File.WriteAllText(tmp, text, new UTF8Encoding(false));
            try
            {
                if (File.Exists(p.FilePath)) File.Replace(tmp, p.FilePath, null);
                else File.Move(tmp, p.FilePath);
            }
            catch
            {
                // 某些文件系统不支持 File.Replace，退回到覆盖写入
                File.Copy(tmp, p.FilePath, true);
                try { File.Delete(tmp); } catch { }
            }
        }

        public static void Delete(Project p)
        {
            try { if (File.Exists(p.FilePath)) File.Delete(p.FilePath); } catch { }
        }
    }

    public static class IconTool
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern uint PrivateExtractIcons(string szFileName, int nIconIndex, int cxIcon, int cyIcon,
            out IntPtr phicon, out uint piconid, int nIcons, uint flags);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        /// <summary>从 exe 里取一张较大的图标并保存为 .ico，返回路径。</summary>
        public static string ExtractTo(string exePath, string destIco)
        {
            IntPtr[] handles = new IntPtr[1];
            uint[] ids = new uint[1];
            uint got = 0;
            foreach (int size in new int[] { 256, 128, 64, 48, 32 })
            {
                IntPtr h;
                uint id;
                got = PrivateExtractIcons(exePath, 0, size, size, out h, out id, 1, 0);
                if (got > 0 && h != IntPtr.Zero)
                {
                    try
                    {
                        using (Icon icon = Icon.FromHandle(h))
                        using (FileStream fs = new FileStream(destIco, FileMode.Create, FileAccess.Write))
                            icon.Save(fs);
                    }
                    finally { DestroyIcon(h); }
                    return destIco;
                }
            }
            try
            {
                using (Icon icon = Icon.ExtractAssociatedIcon(exePath))
                {
                    if (icon != null)
                    {
                        using (FileStream fs = new FileStream(destIco, FileMode.Create, FileAccess.Write))
                            icon.Save(fs);
                        return destIco;
                    }
                }
            }
            catch { }
            return "";
        }
    }

    /// <summary>用 Win32 资源 API 把 .ico 写进可执行文件，替换应用图标。</summary>
    public static class IconPatcher
    {
        private const int RT_ICON = 3;
        private const int RT_GROUP_ICON = 14;
        private const uint LOAD_LIBRARY_AS_DATAFILE = 0x00000002;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr BeginUpdateResource(string fileName, bool deleteExistingResources);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool UpdateResource(IntPtr hUpdate, IntPtr type, IntPtr name, short language, byte[] data, int dataSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool EndUpdateResource(IntPtr hUpdate, bool discard);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibraryEx(string file, IntPtr reserved, uint flags);

        [DllImport("kernel32.dll")]
        private static extern bool FreeLibrary(IntPtr module);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr FindResource(IntPtr module, IntPtr name, IntPtr type);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LoadResource(IntPtr module, IntPtr res);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LockResource(IntPtr res);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern int SizeofResource(IntPtr module, IntPtr res);

        private delegate bool EnumResNameProc(IntPtr module, IntPtr type, IntPtr name, IntPtr param);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool EnumResourceNames(IntPtr module, IntPtr type, EnumResNameProc proc, IntPtr param);

        private static byte[] ReadRes(IntPtr module, IntPtr name, int type)
        {
            IntPtr res = FindResource(module, name, new IntPtr(type));
            if (res == IntPtr.Zero) return null;
            IntPtr loaded = LoadResource(module, res);
            if (loaded == IntPtr.Zero) return null;
            IntPtr data = LockResource(loaded);
            int size = SizeofResource(module, res);
            if (data == IntPtr.Zero || size <= 0) return null;
            byte[] buf = new byte[size];
            Marshal.Copy(data, buf, 0, size);
            return buf;
        }

        /// <summary>把源 EXE 里的图标资源原样复制到目标 EXE（保留全部尺寸，避免缩放失真）。</summary>
        public static bool ApplyFromExe(string targetExe, string sourceExe)
        {
            if (!File.Exists(targetExe) || !File.Exists(sourceExe)) return false;
            IntPtr src = LoadLibraryEx(sourceExe, IntPtr.Zero, LOAD_LIBRARY_AS_DATAFILE);
            if (src == IntPtr.Zero) return false;

            IntPtr groupName = IntPtr.Zero;
            byte[] group = null;
            try
            {
                EnumResourceNames(src, new IntPtr(RT_GROUP_ICON), delegate(IntPtr m, IntPtr type, IntPtr name, IntPtr p)
                {
                    byte[] g = ReadRes(src, name, RT_GROUP_ICON);
                    if (g != null && (group == null || name == new IntPtr(1)))
                    {
                        group = g;
                        groupName = name;
                    }
                    return true;
                }, IntPtr.Zero);

                if (group == null || group.Length < 6) return false;
                int count = BitConverter.ToUInt16(group, 4);
                if (count <= 0) return false;

                List<int> ids = new List<int>();
                List<byte[]> images = new List<byte[]>();
                for (int i = 0; i < count; i++)
                {
                    int p = 6 + i * 14;
                    if (p + 14 > group.Length) return false;
                    int id = BitConverter.ToUInt16(group, p + 12);
                    byte[] img = ReadRes(src, new IntPtr(id), RT_ICON);
                    if (img == null || img.Length == 0) return false;
                    ids.Add(id);
                    images.Add(img);
                }

                // 枚举目标里已有的图标组，全部删掉，避免旧的默认图标抢占
                List<IntPtr> oldGroups = new List<IntPtr>();
                IntPtr t = LoadLibraryEx(targetExe, IntPtr.Zero, LOAD_LIBRARY_AS_DATAFILE);
                if (t != IntPtr.Zero)
                {
                    EnumResourceNames(t, new IntPtr(RT_GROUP_ICON), delegate(IntPtr m, IntPtr type, IntPtr name, IntPtr p)
                    {
                        oldGroups.Add(name);
                        return true;
                    }, IntPtr.Zero);
                    FreeLibrary(t);
                }

                IntPtr h = BeginUpdateResource(targetExe, false);
                if (h == IntPtr.Zero) return false;

                for (int i = 0; i < oldGroups.Count; i++)
                    UpdateResource(h, new IntPtr(RT_GROUP_ICON), oldGroups[i], 0, null, 0);

                bool ok = true;
                for (int i = 0; i < images.Count; i++)
                    ok &= UpdateResource(h, new IntPtr(RT_ICON), new IntPtr(ids[i]), 0, images[i], images[i].Length);

                // 组名统一写成 1；组内 ID 保持源文件原样
                ok &= UpdateResource(h, new IntPtr(RT_GROUP_ICON), new IntPtr(1), 0, group, group.Length);
                EndUpdateResource(h, !ok);
                return ok;
            }
            finally
            {
                FreeLibrary(src);
            }
        }

        public static bool Apply(string exePath, string icoPath)
        {
            if (!File.Exists(exePath) || !File.Exists(icoPath)) return false;
            byte[] ico = File.ReadAllBytes(icoPath);
            if (ico.Length < 6 || ico[2] != 1) return false;

            int count = BitConverter.ToUInt16(ico, 4);
            if (count <= 0 || 6 + count * 16 > ico.Length) return false;

            IntPtr h = BeginUpdateResource(exePath, false);
            if (h == IntPtr.Zero) return false;

            List<byte[]> images = new List<byte[]>();
            List<byte[]> entries = new List<byte[]>();

            for (int i = 0; i < count; i++)
            {
                int p = 6 + i * 16;
                int size = BitConverter.ToInt32(ico, p + 8);
                int offset = BitConverter.ToInt32(ico, p + 12);
                if (size <= 0 || offset < 0 || offset + size > ico.Length) continue;

                byte[] data = new byte[size];
                Buffer.BlockCopy(ico, offset, data, 0, size);
                images.Add(data);

                byte w = ico[p];
                byte hgt = ico[p + 1];
                byte colors = ico[p + 2];
                ushort planes = BitConverter.ToUInt16(ico, p + 4);
                ushort bpp = BitConverter.ToUInt16(ico, p + 6);

                byte[] e = new byte[14];
                e[0] = w; e[1] = hgt; e[2] = colors; e[3] = 0;
                BitConverter.GetBytes(planes).CopyTo(e, 4);
                BitConverter.GetBytes(bpp).CopyTo(e, 6);
                BitConverter.GetBytes(size).CopyTo(e, 8);
                BitConverter.GetBytes((ushort)(i + 1)).CopyTo(e, 12);
                entries.Add(e);
            }
            if (images.Count == 0) { EndUpdateResource(h, true); return false; }

            bool ok = true;
            for (int i = 0; i < images.Count; i++)
            {
                ok &= UpdateResource(h, new IntPtr(RT_ICON), new IntPtr(i + 1), 0, images[i], images[i].Length);
            }

            byte[] group = new byte[6 + entries.Count * 14];
            BitConverter.GetBytes((ushort)0).CopyTo(group, 0);
            BitConverter.GetBytes((ushort)1).CopyTo(group, 2);
            BitConverter.GetBytes((ushort)entries.Count).CopyTo(group, 4);
            for (int i = 0; i < entries.Count; i++) entries[i].CopyTo(group, 6 + i * 14);
            ok &= UpdateResource(h, new IntPtr(RT_GROUP_ICON), new IntPtr(1), 0, group, group.Length);

            EndUpdateResource(h, !ok);
            return ok;
        }
    }

    public sealed class TemplateTile : Control
    {
        public Theme Theme;
        public bool Selected;
        public event EventHandler Picked;

        public TemplateTile(Theme t)
        {
            Theme = t;
            Size = new Size(80, 64);
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);

            using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.Back1, Theme.Back2, 45f))
                g.FillRectangle(b, r);

            // 缩略版排版示意
            if (Theme.Layout == 0)
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(90, Theme.Accent)))
                    g.FillRectangle(sb, 0, 0, 26, Height);
            if (Theme.Layout == 1 || Theme.Layout == 3)
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(90, Theme.Accent)))
                    g.FillRectangle(sb, 0, 0, Width, 16);
            if (Theme.Layout == 4)
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(110, Theme.Accent)))
                    g.FillRectangle(sb, 0, 0, 30, Height);

            using (SolidBrush sb = new SolidBrush(Theme.Text))
                g.FillRectangle(sb, 34, 26, 34, 3);
            using (SolidBrush sb2 = new SolidBrush(Color.FromArgb(150, Theme.Accent)))
                g.FillRectangle(sb2, 34, 34, 22, 12);

            if (Selected)
            {
                using (Pen p = new Pen(Theme.Accent, 2f))
                    g.DrawRectangle(p, 1, 1, Width - 3, Height - 3);
            }
            else
            {
                using (Pen p = new Pen(Color.FromArgb(120, Color.Gray), 1f))
                    g.DrawRectangle(p, 0, 0, Width - 2, Height - 2);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Picked != null) Picked(this, EventArgs.Empty);
        }
    }

    public sealed class PromptDialog : Form
    {
        public string Value = "";
        private UiField box;

        public PromptDialog(string title, string label, string value)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 212);
            BackColor = Pal.Card;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            ShowInTaskbar = false;
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, Width, Height), 14)); } catch { }

            UiLabel t = new UiLabel();
            t.Text = title;
            t.FontSize = 16f;
            t.FontStyleValue = FontStyle.Bold;
            t.ForeColor = Pal.Text;
            t.SetBounds(24, 20, 392, 26);
            Controls.Add(t);

            UiLabel l = new UiLabel();
            l.Text = label;
            l.FontSize = 11f;
            l.ForeColor = Pal.Sub;
            l.SetBounds(24, 50, 392, 18);
            Controls.Add(l);

            box = new UiField();
            box.SetBounds(24, 74, 392, 40);
            box.Placeholder = "项目名称";
            box.Value = value;
            Controls.Add(box);

            UiButton cancel = new UiButton();
            cancel.Text = "取消";
            cancel.SetBounds(228, 148, 88, 38);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            UiButton ok = new UiButton();
            ok.Text = "创建项目";
            ok.Primary = true;
            ok.SetBounds(324, 148, 92, 38);
            ok.Click += delegate
            {
                string v = box.Value.Trim();
                if (v.Length == 0) { box.FocusBox(); return; }
                Value = v;
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(ok);

            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
                else if (e.KeyCode == Keys.Enter) { Value = box.Value.Trim(); if (Value.Length > 0) { DialogResult = DialogResult.OK; Close(); } }
            };
            box.FocusBox();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Dr.Stroke(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 14, Pal.Border, 1f);
        }
    }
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
            BackColor = Pal.Card;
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
                Dr.Txt(g, "!", 13f, FontStyle.Bold, Color.White, new RectangleF(token.X, token.Y, token.Width, token.Height), StringAlignment.Center, StringAlignment.Center);
            }
            else
            {
                Dr.Fill(g, new RectangleF(token.X, token.Y, 20, 20), 10, Pal.Accent);
                Dr.Txt(g, "i", 13f, FontStyle.Bold, Color.White, new RectangleF(token.X, token.Y, token.Width, token.Height), StringAlignment.Center, StringAlignment.Center);
            }

            Dr.Txt(g, title, 15f, FontStyle.Bold, Pal.Text, new RectangleF(56, 26, Width - 90, 26), StringAlignment.Near, StringAlignment.Near);
            Dr.TxtWrap(g, body, 10.5f, FontStyle.Regular, Pal.Sub, new RectangleF(28, 58, Width - 56, Height - 130));

            Color okBg = hover == 0 ? (danger ? Color.FromArgb(206, 62, 62) : Color.FromArgb(84, 60, 230)) : (danger ? Color.FromArgb(232, 90, 90) : Pal.Accent);
            Dr.Fill(g, okRect, 9, okBg);
            Dr.Txt(g, okTextValue, 11.5f, FontStyle.Bold, Color.White, okRect, StringAlignment.Center, StringAlignment.Center);

            if (confirmMode)
            {
                Color cc = hover == 1 ? Color.FromArgb(244, 246, 250) : Color.FromArgb(250, 251, 253);
                Dr.Fill(g, cancelRect, 9, cc);
                Dr.Stroke(g, cancelRect, 9, Pal.Border, 1f);
                Dr.Txt(g, "取消", 11.5f, FontStyle.Regular, Pal.Sub, cancelRect, StringAlignment.Center, StringAlignment.Center);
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
    // ---------------------------------------------------------------- 生成历史

    public sealed class HistoryEntry
    {
        public string Name = "";
        public string Version = "";
        public string Path = "";
        public string SourceDir = "";
        public string ExeRel = "";
        public string AppId = "";
        public string IconPath = "";
        public string Time = "";
        public long Size = 0;
        public int Template = 0;

        public string ToJson()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"name\":\"").Append(Json.Escape(Name)).Append("\",");
            sb.Append("\"version\":\"").Append(Json.Escape(Version)).Append("\",");
            sb.Append("\"path\":\"").Append(Json.Escape(Path)).Append("\",");
            sb.Append("\"sourceDir\":\"").Append(Json.Escape(SourceDir)).Append("\",");
            sb.Append("\"exeRel\":\"").Append(Json.Escape(ExeRel)).Append("\",");
            sb.Append("\"appId\":\"").Append(Json.Escape(AppId)).Append("\",");
            sb.Append("\"iconPath\":\"").Append(Json.Escape(IconPath)).Append("\",");
            sb.Append("\"time\":\"").Append(Json.Escape(Time)).Append("\",");
            sb.Append("\"size\":").Append(Size).Append(",");
            sb.Append("\"template\":").Append(Template);
            sb.Append("}");
            return sb.ToString();
        }

        public static HistoryEntry FromJson(Dictionary<string, object> d)
        {
            HistoryEntry e = new HistoryEntry();
            e.Name = Json.Str(d, "name", "");
            e.Version = Json.Str(d, "version", "");
            e.Path = Json.Str(d, "path", "");
            e.SourceDir = Json.Str(d, "sourceDir", "");
            e.ExeRel = Json.Str(d, "exeRel", "");
            e.AppId = Json.Str(d, "appId", "");
            e.IconPath = Json.Str(d, "iconPath", "");
            e.Time = Json.Str(d, "time", "");
            e.Size = Json.Long(d, "size", 0);
            e.Template = (int)Json.Long(d, "template", 0);
            return e;
        }
    }

    public static class HistoryStore
    {
        public static string FilePath { get { return Path.Combine(Path.GetDirectoryName(ProjectStore.Dir), "history.json"); } }

        public static List<HistoryEntry> LoadAll()
        {
            List<HistoryEntry> list = new List<HistoryEntry>();
            try
            {
                if (!File.Exists(FilePath)) return list;
                string text = File.ReadAllText(FilePath, Encoding.UTF8);
                object root = Json.Parse(text);
                System.Collections.IList arr = root as System.Collections.IList;
                if (arr == null) return list;
                foreach (object o in arr)
                {
                    Dictionary<string, object> d = o as Dictionary<string, object>;
                    if (d != null) list.Add(HistoryEntry.FromJson(d));
                }
            }
            catch { }
            return list;
        }

        public static void Save(List<HistoryEntry> list)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("[");
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append(list[i].ToJson());
                }
                sb.Append("]");
                File.WriteAllText(FilePath, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }

        public static void Add(HistoryEntry e)
        {
            List<HistoryEntry> list = LoadAll();
            list.Insert(0, e);
            while (list.Count > 200) list.RemoveAt(list.Count - 1);
            Save(list);
        }
    }

    // ---------------------------------------------------------------- 偏好设置

    public sealed class AppSettings
    {
        public bool HideToTray = true;
        public bool AutoStart = false;
        public bool DarkTheme = false;

        private static string FilePath { get { return Path.Combine(Path.GetDirectoryName(ProjectStore.Dir), "settings.json"); } }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            try
            {
                if (File.Exists(FilePath))
                {
                    Dictionary<string, object> d = Json.Parse(File.ReadAllText(FilePath, Encoding.UTF8)) as Dictionary<string, object>;
                    if (d != null)
                    {
                        s.HideToTray = Json.Bool(d, "hideToTray", true);
                        s.AutoStart = Json.Bool(d, "autoStart", false);
                        s.DarkTheme = Json.Bool(d, "darkTheme", false);
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("{\"hideToTray\":").Append(HideToTray ? "true" : "false");
                sb.Append(",\"autoStart\":").Append(AutoStart ? "true" : "false");
                sb.Append(",\"darkTheme\":").Append(DarkTheme ? "true" : "false").Append("}");
                File.WriteAllText(FilePath, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }

        public static bool IsAutoStart()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    "Software\\Microsoft\\Windows\\CurrentVersion\\Run", false))
                {
                    if (k == null) return false;
                    object v = k.GetValue("YoumuSetupStudio");
                    return v != null;
                }
            }
            catch { return false; }
        }

        public static void SetAutoStart(bool on)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    "Software\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (k == null) return;
                    if (on) k.SetValue("YoumuSetupStudio", "\"" + Application.ExecutablePath + "\"");
                    else k.DeleteValue("YoumuSetupStudio", false);
                }
            }
            catch { }
        }
    }

    // ---------------------------------------------------------------- 自绘文件 / 文件夹选择器

    public sealed class PickerDialog : Form
    {
        public enum Mode { Folder, OpenFile, SaveFile }

        private Mode mode;
        private string current;
        private UiFileList list;
        private UiField txtPath, txtName;
        private UiButton btnOk;
        private string filter;

        public string SelectedPath = "";

        public PickerDialog(Mode mode, string title, string start, string filter, string defaultName)
        {
            this.mode = mode;
            this.filter = string.IsNullOrEmpty(filter) ? "*" : filter;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(628, 486);
            BackColor = Pal.Card;
            DoubleBuffered = true;
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, Width, Height), 14)); } catch { }

            UiLabel t = new UiLabel();
            t.Text = title;
            t.FontSize = 14f;
            t.FontStyleValue = FontStyle.Bold;
            t.Role = 1;
            t.SetBounds(22, 16, 480, 24);
            Controls.Add(t);

            UiChrome close = new UiChrome(2);
            close.SetBounds(Width - 46, 12, 34, 30);
            close.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(close);

            txtPath = new UiField();
            txtPath.SetBounds(22, 48, 500, 36);
            txtPath.ReadOnlyField = true;
            Controls.Add(txtPath);

            UiButton up = new UiButton();
            up.Text = "上一级";
            up.SetBounds(530, 48, 76, 36);
            up.Click += delegate { GoUp(); };
            Controls.Add(up);

            list = new UiFileList();
            list.SetBounds(22, 94, 584, 300);
            list.FoldersOnly = mode == Mode.Folder;
            list.Filter = this.filter;
            list.ItemActivated += delegate { OnItem(); };
            Controls.Add(list);

            if (mode != Mode.Folder)
            {
                UiLabel ln = new UiLabel();
                ln.Text = "文件名";
                ln.FontSize = 10.5f;
                ln.Role = 2;
                ln.SetBounds(22, 406, 60, 22);
                Controls.Add(ln);

                txtName = new UiField();
                txtName.SetBounds(84, 402, 400, 36);
                txtName.Value = defaultName == null ? "" : defaultName;
                Controls.Add(txtName);
            }

            UiButton cancel = new UiButton();
            cancel.Text = "取消";
            cancel.SetBounds(414, 436, 90, 36);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            btnOk = new UiButton();
            btnOk.Text = "确定";
            btnOk.Primary = true;
            btnOk.SetBounds(516, 436, 90, 36);
            btnOk.Click += delegate { Confirm(); };
            Controls.Add(btnOk);

            string startDir = start;
            if (string.IsNullOrEmpty(startDir) || !Directory.Exists(startDir))
            {
                if (File.Exists(startDir)) startDir = Path.GetDirectoryName(startDir);
                if (string.IsNullOrEmpty(startDir) || !Directory.Exists(startDir))
                    startDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }
            Navigate(startDir);

            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
                else if (e.KeyCode == Keys.Enter) Confirm();
            };
        }

        private void Navigate(string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            current = dir;
            txtPath.Value = dir;
            list.Reload(dir);
        }

        private void GoUp()
        {
            if (string.IsNullOrEmpty(current)) return;
            string up = Directory.GetParent(current) == null ? current : Directory.GetParent(current).FullName;
            Navigate(up);
        }

        private void OnItem()
        {
            string sel = list.SelectedName;
            if (sel.Length == 0) return;
            string full = Path.Combine(current, sel);
            if (list.SelectedIsDir)
            {
                Navigate(full);
                return;
            }
            if (txtName != null) txtName.Value = sel;
            Confirm();
        }

        private void Confirm()
        {
            if (string.IsNullOrEmpty(current)) return;
            if (mode == Mode.Folder) SelectedPath = current;
            else
            {
                string name = txtName == null ? "" : txtName.Value.Trim();
                if (name.Length == 0) return;
                SelectedPath = Path.Combine(current, name);
                if (mode == Mode.OpenFile && !File.Exists(SelectedPath)) return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Dr.Stroke(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 14, Pal.Border, 1f);
            Dr.Fill(g, new RectangleF(22, 436 - 12, Width - 44, 1), 0, Pal.Border);
        }
    }

    // ---------------------------------------------------------------- 入口

    public static class AppMain
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if (args.Length > 0 && args[0].StartsWith("--build=", StringComparison.OrdinalIgnoreCase))
            {
                string path = args[0].Substring("--build=".Length).Trim('"');
                try
                {
                    Project p = Project.FromJson(File.ReadAllText(path, Encoding.UTF8), path);
                    string output = Orca.Build(p, delegate(int pct, string s) { Console.WriteLine(pct + "% " + s); });
                    Console.WriteLine("BUILD_OK " + output);
                    Environment.Exit(0);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("BUILD_FAIL " + ex.Message);
                    Environment.Exit(1);
                }
            }

            foreach (string a in args)
            {
                if (a.Equals("--dark", StringComparison.OrdinalIgnoreCase)) WebShell.StartDark = true;
                else if (a.StartsWith("--page=", StringComparison.OrdinalIgnoreCase)) WebShell.StartPage = a.Substring(7).Trim();
                else if (a.Equals("--max", StringComparison.OrdinalIgnoreCase)) WebShell.StartMax = true;
                else if (a.Equals("--testbuild", StringComparison.OrdinalIgnoreCase)) WebShell.StartTestBuild = true;
                else if (a.Equals("--testfolder", StringComparison.OrdinalIgnoreCase)) WebShell.StartTestFolder = true;
                else if (a.Equals("--probe", StringComparison.OrdinalIgnoreCase)) WebShell.StartProbe = true;
            }

            EnableBrowserEmulation();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { Application.Run(new WebShell()); }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "builder-error.txt"), ex.ToString()); } catch { }
            }
        }

        private static void EnableBrowserEmulation()
        {
            try
            {
                string name = Path.GetFileName(Application.ExecutablePath);
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(
                    "Software\\Microsoft\\Internet Explorer\\Main\\FeatureControl\\FEATURE_BROWSER_EMULATION"))
                {
                    if (k != null) k.SetValue(name, 11001, RegistryValueKind.DWord);
                }
            }
            catch { }
        }
    }
}