using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YoumuSetup.Builder
{
    // =========================================================== 无边框可拖拽/缩放窗口 + 内嵌 HTML UI

    public sealed class WebShell : Form
    {
        private WebBrowser web;
        private Bridge bridge;
        private NotifyIcon tray;
        private bool maxed;
        private bool exiting;
        private bool trayTipShown;
        private Rectangle restoreBounds;
        private const int GRIP = 6;

        public static bool StartDark = false;
        public static string StartPage = "";
        public static bool StartMax = false;
        public static bool StartTestBuild = false;
        public static bool StartTestFolder = false;
        public static bool StartProbe = false;

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] private static extern IntPtr LoadImage(IntPtr inst, string name, uint type, int cx, int cy, uint load);
        [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr h);

        private const int WM_NCHITTEST = 0x0084;
        private const int HTLEFT = 10, HTRIGHT = 11, HTTOP = 12, HTTOPLEFT = 13, HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17, HTCAPTION = 2;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const uint IMAGE_ICON = 1, LR_LOADFROMFILE = 0x10;

        public WebShell()
        {
            AppSettings settings = AppSettings.Load();
            Pal.Apply(StartDark || settings.DarkTheme);

            Text = "安装向导制作器";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1400, 900);
            MinimumSize = new Size(1120, 760);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Pal.Bg;
            DoubleBuffered = true;
            KeyPreview = true;

            bridge = new Bridge(this);
            web = new WebBrowser();
            web.Dock = DockStyle.Fill;
            web.ScriptErrorsSuppressed = true;
            web.IsWebBrowserContextMenuEnabled = false;
            web.AllowWebBrowserDrop = false;
            web.WebBrowserShortcutsEnabled = false;
            web.ObjectForScripting = bridge;
            web.DocumentText = "<html><body style='background:#f3f6fb;font-family:Microsoft YaHei UI;padding:40px;color:#64748b'>正在加载界面…</body></html>";
            Controls.Add(web);

            ApplyFrame();
            Load += delegate
            {
                string file = UiPackage.Prepare();
                if (file != null)
                {
                    string url = "file:///" + file.Replace('\\', '/');
                    if (StartPage.Length > 0) url += "?page=" + StartPage;
                    web.Navigate(url);
                }
                else web.DocumentText = "<html><body style='padding:40px;font-family:Microsoft YaHei UI'>界面资源缺失，无法启动。</body></html>";
                if (StartMax) BeginInvoke(new Action(delegate { ToggleMax(); }));
                if (StartTestFolder)
                {
                    System.Windows.Forms.Timer tf = new System.Windows.Forms.Timer();
                    tf.Interval = 2000;
                    tf.Tick += delegate { tf.Stop(); try { ShellPicker.PickFolder("选择程序目录", @"D:\Code---Project\安装向导程序", Handle); } catch { } };
                    tf.Start();
                }
                if (StartTestBuild)
                {
                    System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                    t.Interval = 2500;
                    t.Tick += delegate { t.Stop(); try { web.Document.InvokeScript("App_onTestBuild"); } catch { } };
                    t.Start();
                }
                if (StartProbe)
                {
                    System.Windows.Forms.Timer tp = new System.Windows.Forms.Timer();
                    tp.Interval = 3000;
                    tp.Tick += delegate
                    {
                        tp.Stop();
                        try
                        {
                            object o = web.Document.InvokeScript("App_probe");
                            System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "probe.txt"), Convert.ToString(o));
                        }
                        catch (Exception ex)
                        {
                            System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "probe.txt"), "ERR " + ex.Message);
                        }
                    };
                    tp.Start();
                }

                if (settings.AutoStart && !AppSettings.IsAutoStart()) AppSettings.SetAutoStart(true);
            };
            SetupTray();
            ApplyWindowIcon();
            FormClosing += OnClosing;
        }

        // ---------------------------------------------------------------- 对外状态

        public Project Current;
        public bool Building;
        public bool IsMaxed { get { return maxed; } }
        public Bridge Bridge() { return bridge; }

        public void SetCurrent(Project p) { Current = p; }

        public Project EnsureProject()
        {
            if (Current != null) return Current;
            Project p = new Project();
            p.Name = "新项目";
            p.OutDir = ProjectStore.DefaultOutDir;
            ProjectStore.Save(p);
            Current = p;
            return p;
        }

        public void PostProgress(int pct, string msg)
        {
            if (IsDisposed) return;
            try
            {
                BeginInvoke(new Action(delegate
                {
                    try { if (web.Document != null) web.Document.InvokeScript("App_onProgress", new object[] { pct.ToString(), msg }); }
                    catch { }
                }));
            }
            catch { }
        }

        public void OnBuildDone(bool ok, string path, string msg)
        {
            if (IsDisposed) return;
            try
            {
                BeginInvoke(new Action(delegate
                {
                    try { if (web.Document != null) web.Document.InvokeScript("App_onDone", new object[] { ok ? "1" : "0", path, msg }); }
                    catch { }
                }));
            }
            catch { }
        }

        public void PushWindowState(bool isMax)
        {
            try { if (web.Document != null) web.Document.InvokeScript("App_onWindowState", new object[] { isMax ? "1" : "0" }); }
            catch { }
        }

        public static List<string> EnumerateExes(string dir)
        {
            List<string> list = new List<string>();
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*.exe", SearchOption.AllDirectories))
                {
                    string rel = f.Substring(dir.Length).TrimStart('\\', '/');
                    list.Add(rel.Replace('\\', '/'));
                }
            }
            catch { }
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        // ---------------------------------------------------------------- 边框 / 圆角

        private void ApplyFrame()
        {
            if (maxed)
            {
                Region = null;
                Padding = new Padding(0);
                return;
            }
            Padding = new Padding(GRIP);
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, Width, Height), 16)); } catch { }
        }

        public void ToggleMax()
        {
            if (maxed)
            {
                maxed = false;
                Bounds = restoreBounds;
                ApplyFrame();
            }
            else
            {
                restoreBounds = Bounds;
                maxed = true;
                Rectangle wa = Screen.FromControl(this).WorkingArea;
                Bounds = wa;
                ApplyFrame();
            }
            Invalidate(true);
            PushWindowState(maxed);
        }

        public void StartDrag()
        {
            if (maxed) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }

        public void SetChrome(bool dark)
        {
            BackColor = dark ? Color.FromArgb(10, 15, 28) : Color.FromArgb(243, 246, 251);
            Invalidate(true);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x00A3 && !maxed) { ToggleMax(); return; }
            if (m.Msg == 0x00A3 && maxed) { ToggleMax(); return; }
            if (m.Msg == WM_NCHITTEST && !maxed)
            {
                Point p = PointToClient(new Point(m.LParam.ToInt32()));
                bool left = p.X <= GRIP, right = p.X >= ClientSize.Width - GRIP;
                bool top = p.Y <= GRIP, bottom = p.Y >= ClientSize.Height - GRIP;
                if (left && top) { m.Result = (IntPtr)HTTOPLEFT; return; }
                if (right && top) { m.Result = (IntPtr)HTTOPRIGHT; return; }
                if (left && bottom) { m.Result = (IntPtr)HTBOTTOMLEFT; return; }
                if (right && bottom) { m.Result = (IntPtr)HTBOTTOMRIGHT; return; }
                if (left) { m.Result = (IntPtr)HTLEFT; return; }
                if (right) { m.Result = (IntPtr)HTRIGHT; return; }
                if (top) { m.Result = (IntPtr)HTTOP; return; }
                if (bottom) { m.Result = (IntPtr)HTBOTTOM; return; }
            }
            base.WndProc(ref m);
        }

        // ---------------------------------------------------------------- 托盘

        private void SetupTray()
        {
            tray = new NotifyIcon();
            tray.Text = "安装向导制作器";
            tray.Icon = AppIcon();
            tray.Visible = true;
            tray.DoubleClick += delegate { ShowMain(); };
            tray.MouseUp += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right) TrayPopup.ShowAt(this, tray);
            };
        }

        public void ShowMain()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
            BringToFront();
        }

        public void HideToTray()
        {
            Hide();
            WindowState = FormWindowState.Minimized;
            if (!trayTipShown && tray != null)
            {
                trayTipShown = true;
                tray.ShowBalloonTip(2500, "安装向导制作器", "程序已隐藏到托盘，双击图标可重新打开。", ToolTipIcon.Info);
            }
        }

        public void QuitApp()
        {
            exiting = true;
            if (tray != null) tray.Visible = false;
            Close();
        }

        private void OnClosing(object s, FormClosingEventArgs e)
        {
            if (exiting) return;
            AppSettings st = AppSettings.Load();
            if (st.HideToTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (maxed) return;
            ApplyFrame();
        }

        private static Icon appIconCache;

        public static Icon AppIcon()
        {
            if (appIconCache != null) return appIconCache;
            try
            {
                string ico = Path.Combine(UiPackage.Dir, "app.ico");
                if (!File.Exists(ico)) UiPackage.Prepare();
                if (File.Exists(ico))
                {
                    IntPtr h = LoadImage(IntPtr.Zero, ico, IMAGE_ICON, 32, 32, LR_LOADFROMFILE);
                    if (h != IntPtr.Zero) appIconCache = Icon.FromHandle(h);
                }
            }
            catch { }
            if (appIconCache == null) appIconCache = SystemIcons.Application;
            return appIconCache;
        }

        private void ApplyWindowIcon()
        {
            try { Icon = AppIcon(); } catch { }
        }
    }

    // =========================================================== HTML 资源落地

    public static class UiPackage
    {
        public static string Dir
        {
            get
            {
                string d = Path.Combine(Path.GetTempPath(), "YoumuSetupStudio", "ui");
                Directory.CreateDirectory(d);
                return d;
            }
        }

        private static string Extract(string res, string file)
        {
            string path = Path.Combine(Dir, file);
            using (Stream s = typeof(UiPackage).Assembly.GetManifestResourceStream(res))
            {
                if (s == null) return null;
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    byte[] buf = new byte[8192];
                    int n;
                    while ((n = s.Read(buf, 0, buf.Length)) > 0) fs.Write(buf, 0, n);
                }
            }
            return path;
        }

        public static string Prepare()
        {
            try
            {
                Extract("app.html", "app.html");
                Extract("app.ico", "app.ico");
                return Path.Combine(Dir, "app.html");
            }
            catch { return null; }
        }
    }

    // =========================================================== 托盘弹出菜单（自绘）

    public sealed class TrayPopup : Form
    {
        private string[] items = new string[] { "打开主界面", "新建项目", "退出程序" };
        private int hover = -1;
        public WebShell Shell;

        public TrayPopup()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(176, 128);
            BackColor = Pal.Card;
            DoubleBuffered = true;
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, Width, Height), 12)); } catch { }
            Deactivate += delegate { Close(); };
        }

        private Rectangle ItemRect(int i) { return new Rectangle(8, 8 + i * 40, Width - 16, 34); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Dr.Stroke(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 12, Pal.Border, 1f);
            for (int i = 0; i < items.Length; i++)
            {
                Rectangle r = ItemRect(i);
                if (i == hover) Dr.Fill(g, r, 8, Pal.CardSoft);
                Dr.Txt(g, items[i], 10.5f, FontStyle.Regular, i == 2 ? Color.FromArgb(224, 82, 82) : Pal.Text,
                    new RectangleF(r.X + 12, r.Y, r.Width - 12, r.Height), StringAlignment.Near, StringAlignment.Center);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hv = -1;
            for (int i = 0; i < items.Length; i++) if (ItemRect(i).Contains(e.Location)) hv = i;
            if (hv != hover) { hover = hv; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (!ItemRect(i).Contains(e.Location)) continue;
                Close();
                if (i == 0) Shell.ShowMain();
                else if (i == 1) { Shell.ShowMain(); Shell.Bridge().NewProject(); }
                else Shell.QuitApp();
                return;
            }
            base.OnMouseUp(e);
        }

        public static void ShowAt(WebShell shell, NotifyIcon icon)
        {
            TrayPopup p = new TrayPopup();
            p.Shell = shell;
            Point pos = Cursor.Position;
            p.StartPosition = FormStartPosition.Manual;
            p.Location = new Point(pos.X - p.Width + 8, pos.Y - p.Height - 8);
            p.Show();
            p.Activate();
        }
    }

    // =========================================================== JS 桥

    [ComVisible(true)]
    public class Bridge
    {
        private readonly WebShell shell;

        public Bridge(WebShell s) { shell = s; }

        private Project Cur { get { return shell.Current; } }

        private static bool NameTaken(string name)
        {
            foreach (Project p in ProjectStore.LoadAll())
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        // ---- 状态

        public string GetState()
        {
            Project p = Cur;
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"version\":\"1.0.1\",\"dark\":").Append(Pal.IsDark ? "true" : "false");
            sb.Append(",\"settings\":{\"hideToTray\":").Append(AppSettings.Load().HideToTray ? "true" : "false");
            sb.Append(",\"autoStart\":").Append(AppSettings.IsAutoStart() ? "true" : "false").Append("}");
            sb.Append(",\"projects\":[");
            List<Project> pl = ProjectStore.LoadAll();
            for (int i = 0; i < pl.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(ProjJson(pl[i], false));
            }
            sb.Append("],\"current\":").Append(p == null ? "null" : ProjJson(p, true));
            sb.Append(",\"history\":[").Append(HistoryJson()).Append("]}");
            return sb.ToString();
        }

        public string GetCurrent()
        {
            return Cur == null ? "null" : ProjJson(Cur, true);
        }

        public string ListExes()
        {
            if (Cur == null) return "[]";
            List<string> exes = new List<string>();
            if (Directory.Exists(Cur.SourceDir))
                foreach (string rel in WebShell.EnumerateExes(Cur.SourceDir)) exes.Add(rel);
            StringBuilder sb = new StringBuilder("[");
            for (int i = 0; i < exes.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(Json.Escape(exes[i])).Append('"');
            }
            return sb.Append(']').ToString();
        }

        // ---- 项目

        public string NewProject()
        {
            Project p = new Project();
            p.Name = "新项目";
            p.Version = "1.0.0";
            p.OutDir = ProjectStore.DefaultOutDir;
            p.Template = 0;
            int n = 1;
            while (NameTaken(p.Name))
            {
                n++;
                p.Name = "新项目 " + n;
            }
            ProjectStore.Save(p);
            shell.SetCurrent(p);
            return GetState();
        }

        public string SelectProject(string id)
        {
            foreach (Project p in ProjectStore.LoadAll())
            {
                if (p.FilePath == id) { shell.SetCurrent(p); break; }
            }
            return GetState();
        }

        public string SaveProject(string json)
        {
            if (Cur == null) return GetState();
            try
            {
                Dictionary<string, object> d = Json.Parse(json) as Dictionary<string, object>;
                if (d != null)
                {
                    Cur.Name = Json.Str(d, "name", Cur.Name);
                    Cur.Version = Json.Str(d, "version", Cur.Version);
                    Cur.Publisher = Json.Str(d, "publisher", Cur.Publisher);
                    Cur.OutDir = Json.Str(d, "outDir", Cur.OutDir);
                    Cur.Template = (int)Json.Long(d, "template", Cur.Template);
                    Cur.AllowChangeDir = Json.Bool(d, "allowChangeDir", Cur.AllowChangeDir);
                    Cur.DesktopShortcut = Json.Bool(d, "desktopShortcut", Cur.DesktopShortcut);
                    Cur.MenuShortcut = Json.Bool(d, "menuShortcut", Cur.MenuShortcut);
                    Cur.AutoLaunch = Json.Bool(d, "autoLaunch", Cur.AutoLaunch);
                    Cur.AutoOverwrite = Json.Bool(d, "autoOverwrite", Cur.AutoOverwrite);
                    Cur.ExeRel = Json.Str(d, "exeRel", Cur.ExeRel);
                    ProjectStore.Save(Cur);
                }
            }
            catch { }
            return ProjJson(Cur, true);
        }

        public string DeleteProject(string id)
        {
            foreach (Project p in ProjectStore.LoadAll())
            {
                if (p.FilePath != id) continue;
                ProjectStore.Delete(p);
                break;
            }
            List<Project> left = ProjectStore.LoadAll();
            shell.SetCurrent(left.Count > 0 ? left[0] : null);
            return GetState();
        }

        // ---- 目录 / EXE

        public string SelectSource()
        {
            if (Cur == null) shell.EnsureProject();
            string start = Directory.Exists(Cur.SourceDir) ? Cur.SourceDir : null;
            string dir = ShellPicker.PickFolder("选择要打包的软件目录", start, shell.Handle);
            if (dir == null) return "{\"ok\":false}";
            Cur.SourceDir = dir;
            Cur.ExeRel = "";
            ProjectStore.Save(Cur);
            shell.SetCurrent(Cur);
            return "{\"ok\":true,\"project\":" + ProjJson(Cur, true) + ",\"exes\":" + ListExes() + "}";
        }

        public string PickOutDir()
        {
            if (Cur == null) return "{\"ok\":false}";
            string start = Directory.Exists(Cur.OutDir) ? Cur.OutDir : ProjectStore.DefaultOutDir;
            string dir = ShellPicker.PickFolder("选择安装包输出目录", start, shell.Handle);
            if (dir == null) return "{\"ok\":false}";
            Cur.OutDir = dir;
            ProjectStore.Save(Cur);
            return "{\"ok\":true,\"outDir\":\"" + Json.Escape(dir) + "\"}";
        }

        public string RefreshSize()
        {
            if (Cur == null || !Directory.Exists(Cur.SourceDir)) return "{\"ok\":false}";
            long total = 0;
            try
            {
                foreach (string f in Directory.GetFiles(Cur.SourceDir, "*", SearchOption.AllDirectories))
                    total += new FileInfo(f).Length;
            }
            catch { }
            Cur.Size = total;
            ProjectStore.Save(Cur);
            return "{\"ok\":true,\"size\":" + total + ",\"sizeText\":\"" + Json.Escape(Orca.SizeText(total)) + "\"}";
        }

        // ---- 备份

        public string ExportBackup()
        {
            if (Cur == null) return "{\"ok\":false}";
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Title = "导出项目备份";
                d.Filter = "安装向导项目 (*.ywproj.json)|*.ywproj.json|JSON 文件 (*.json)|*.json";
                d.FileName = Cur.Name + "-项目备份.json";
                if (d.ShowDialog(shell) != DialogResult.OK) return "{\"ok\":false}";
                try
                {
                    ProjectStore.Save(Cur);
                    string json = Cur.ToJson();
                    File.WriteAllText(d.FileName, json, new UTF8Encoding(false));
                    return "{\"ok\":true,\"path\":\"" + Json.Escape(d.FileName) + "\"}";
                }
                catch (Exception ex) { return "{\"ok\":false,\"error\":\"" + Json.Escape(ex.Message) + "\"}"; }
            }
        }

        public string ImportBackup()
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "导入项目备份";
                d.Filter = "安装向导项目 (*.json)|*.json|所有文件 (*.*)|*.*";
                if (d.ShowDialog(shell) != DialogResult.OK) return "{\"ok\":false}";
                try
                {
                    Project p = Project.FromJson(File.ReadAllText(d.FileName, Encoding.UTF8), null);
                    p.FilePath = "";
                    ProjectStore.Save(p);
                    shell.SetCurrent(p);
                    return "{\"ok\":true,\"state\":" + GetState() + "}";
                }
                catch (Exception ex) { return "{\"ok\":false,\"error\":\"" + Json.Escape(ex.Message) + "\"}"; }
            }
        }

        // ---- 设置

        public string SetBool(string key, bool value)
        {
            AppSettings st = AppSettings.Load();
            if (key == "hideToTray") st.HideToTray = value;
            st.Save();
            return "{\"ok\":true}";
        }

        public string SetAutoStart(bool value)
        {
            AppSettings.SetAutoStart(value);
            AppSettings st = AppSettings.Load();
            st.AutoStart = value;
            st.Save();
            return "{\"ok\":true,\"autoStart\":" + (AppSettings.IsAutoStart() ? "true" : "false") + "}";
        }

        public string SetDark(bool value)
        {
            AppSettings st = AppSettings.Load();
            st.DarkTheme = value;
            st.Save();
            Pal.Apply(value);
            shell.SetChrome(value);
            return "{\"ok\":true}";
        }

        // ---- 窗口

        public void Minimize() { shell.WindowState = FormWindowState.Minimized; }
        public void ToggleMax() { shell.ToggleMax(); }
        public void CloseApp() { shell.QuitApp(); }
        public void StartDrag() { shell.StartDrag(); }
        public string IsMax() { return shell.IsMaxed ? "true" : "false"; }

        // ---- 打开

        public void OpenFile(string path)
        {
            try { if (File.Exists(path)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); } catch { }
        }

        public void OpenFolder(string path)
        {
            try
            {
                if (File.Exists(path)) Process.Start("explorer.exe", "/select,\"" + path + "\"");
                else if (Directory.Exists(path)) Process.Start("explorer.exe", "\"" + path + "\"");
            }
            catch { }
        }

        // ---- 历史

        public string DeleteHistory(string path)
        {
            List<HistoryEntry> hs = HistoryStore.LoadAll();
            for (int i = 0; i < hs.Count; i++)
            {
                if (hs[i].Path == path) { hs.RemoveAt(i); break; }
            }
            HistoryStore.Save(hs);
            return "[" + HistoryJson() + "]";
        }

        // ---- 生成

        public string BuildStart()
        {
            if (Cur == null) return "{\"ok\":false,\"error\":\"请先新建项目\"}";
            if (!Directory.Exists(Cur.SourceDir)) return "{\"ok\":false,\"error\":\"请先选择程序目录\"}";
            if (Cur.ExeRel.Length == 0) return "{\"ok\":false,\"error\":\"请先选择启动程序\"}";
            if (shell.Building) return "{\"ok\":false,\"error\":\"正在生成中\"}";
            shell.Building = true;
            Project p = Cur;
            ProjectStore.Save(p);
            Thread t = new Thread(delegate()
            {
                try
                {
                    string output = Orca.Build(p, delegate(int pct, string msg)
                    {
                        shell.PostProgress(pct, msg);
                    });
                    HistoryEntry e = new HistoryEntry();
                    e.Name = p.Name; e.Version = p.Version; e.Path = output;
                    e.SourceDir = p.SourceDir; e.ExeRel = p.ExeRel; e.AppId = p.AppId;
                    e.IconPath = p.IconPath; e.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                    try { e.Size = new FileInfo(output).Length; } catch { }
                    e.Template = p.Template;
                    HistoryStore.Add(e);
                    shell.Building = false;
                    shell.OnBuildDone(true, output, "生成完成");
                }
                catch (Exception ex)
                {
                    shell.Building = false;
                    shell.OnBuildDone(false, "", ex.Message);
                }
            });
            t.IsBackground = true;
            t.Start();
            return "{\"ok\":true}";
        }

        public string GetHistory()
        {
            return "[" + HistoryJson() + "]";
        }

        // ---- 序列化

        private string HistoryJson()
        {
            List<HistoryEntry> hs = HistoryStore.LoadAll();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hs.Count; i++)
            {
                if (i > 0) sb.Append(',');
                HistoryEntry e = hs[i];
                sb.Append("{\"name\":\"").Append(Json.Escape(e.Name)).Append("\",\"version\":\"").Append(Json.Escape(e.Version))
                  .Append("\",\"path\":\"").Append(Json.Escape(e.Path)).Append("\",\"time\":\"").Append(Json.Escape(e.Time))
                  .Append("\",\"size\":").Append(e.Size).Append(",\"sizeText\":\"").Append(Json.Escape(Orca.SizeText(e.Size)))
                  .Append("\",\"template\":").Append(e.Template).Append(",\"exe\":\"").Append(Json.Escape(e.ExeRel))
                  .Append("\",\"source\":\"").Append(Json.Escape(e.SourceDir)).Append("\",\"appId\":\"").Append(Json.Escape(e.AppId)).Append("\"}");
            }
            return sb.ToString();
        }

        private static string ProjJson(Project p, bool full)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"id\":\"").Append(Json.Escape(p.FilePath)).Append("\"");
            sb.Append(",\"name\":\"").Append(Json.Escape(p.Name)).Append("\"");
            sb.Append(",\"version\":\"").Append(Json.Escape(p.Version)).Append("\"");
            sb.Append(",\"publisher\":\"").Append(Json.Escape(p.Publisher)).Append("\"");
            sb.Append(",\"size\":").Append(p.Size).Append(",\"sizeText\":\"").Append(Json.Escape(p.Size > 0 ? Orca.SizeText(p.Size) : "—")).Append("\"");
            sb.Append(",\"template\":").Append(p.Template);
            sb.Append(",\"allowChangeDir\":").Append(p.AllowChangeDir ? "true" : "false");
            sb.Append(",\"desktopShortcut\":").Append(p.DesktopShortcut ? "true" : "false");
            sb.Append(",\"menuShortcut\":").Append(p.MenuShortcut ? "true" : "false");
            sb.Append(",\"autoLaunch\":").Append(p.AutoLaunch ? "true" : "false");
            sb.Append(",\"autoOverwrite\":").Append(p.AutoOverwrite ? "true" : "false");
            if (full)
            {
                sb.Append(",\"source\":\"").Append(Json.Escape(p.SourceDir)).Append("\"");
                sb.Append(",\"exe\":\"").Append(Json.Escape(p.ExeRel)).Append("\"");
                sb.Append(",\"outDir\":\"").Append(Json.Escape(p.OutDir)).Append("\"");
                sb.Append(",\"icon\":\"").Append(Json.Escape(p.IconPath)).Append("\"");
            }
            return sb.Append('}').ToString();
        }
    }

    // =========================================================== 现代资源管理器选择框（IFileOpenDialog）

    public static class ShellPicker
    {
        public static string PickFolder(string title, string startDir)
        {
            return PickFolder(title, startDir, IntPtr.Zero);
        }

        public static string PickFolder(string title, string startDir, IntPtr owner)
        {
            IFileOpenDialog dlg = null;
            try
            {
                dlg = (IFileOpenDialog)new FileOpenDialog();
                dlg.SetOptions(0x20 | 0x40 | 0x8); // PICKFOLDERS | FORCEFILESYSTEM | NOCHANGEDIR
                dlg.SetTitle(title);
                if (!string.IsNullOrEmpty(startDir))
                {
                    try
                    {
                        IShellItem item;
                        Guid iid = typeof(IShellItem).GUID;
                        SHCreateItemFromParsingName(startDir, IntPtr.Zero, ref iid, out item);
                        if (item != null) dlg.SetFolder(item);
                    }
                    catch { }
                }
                if (dlg.Show(owner) != 0) return null;
                IShellItem result;
                dlg.GetResult(out result);
                if (result == null) return null;
                IntPtr psz;
                result.GetDisplayName(0x80058000, out psz); // FILESYSPATH
                string path = Marshal.PtrToStringUni(psz);
                Marshal.FreeCoTaskMem(psz);
                return path;
            }
            catch
            {
                using (FolderBrowserDialog fb = new FolderBrowserDialog())
                {
                    fb.Description = title;
                    fb.SelectedPath = startDir;
                    return fb.ShowDialog() == DialogResult.OK ? fb.SelectedPath : null;
                }
            }
            finally { if (dlg != null) Marshal.ReleaseComObject(dlg); }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHCreateItemFromParsingName(string path, IntPtr pbc, ref Guid riid, out IShellItem item);

        [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")]
        private class FileOpenDialog { }

        [ComImport, Guid("d57c7288-d4ad-4768-be02-9d969532d960"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IFileOpenDialog
        {
            [PreserveSig] int Show(IntPtr parent);
            void SetFileTypes(uint c, IntPtr rg);
            void SetFileTypeIndex(uint i);
            void GetFileTypeIndex(out uint i);
            void Advise(IntPtr e, out uint cookie);
            void Unadvise(uint cookie);
            void SetOptions(uint fos);
            void GetOptions(out uint fos);
            void SetDefaultFolder(IShellItem item);
            void SetFolder(IShellItem item);
            void GetFolder(out IShellItem item);
            void GetCurrentSelection(out IShellItem item);
            void SetFileName(string name);
            void GetFileName(out IntPtr name);
            void SetTitle(string title);
            void SetOkButtonLabel(string text);
            void SetFileNameLabel(string text);
            void GetResult(out IShellItem item);
            void AddPlace(IShellItem item, int fd);
            void SetDefaultExtension(string ext);
            void Close(int hr);
            void SetClientGuid(ref Guid g);
            void ClearClientData();
            void SetFilter(IntPtr f);
            void GetResults(out IntPtr items);
            void GetSelectedItems(out IntPtr items);
        }

        [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItem
        {
            void BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppv);
            void GetParent(out IShellItem parent);
            void GetDisplayName(uint sigdn, out IntPtr name);
            void GetAttributes(uint mask, out uint attrs);
            void Compare(IShellItem other, uint hint, out int order);
        }
    }
}
