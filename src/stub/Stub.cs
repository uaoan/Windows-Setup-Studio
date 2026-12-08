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

namespace YoumuSetup
{
    public class Config
    {
        public string Name = "我的软件";
        public string Version = "1.0.0";
        public string Publisher = "";
        public string Exe = "";
        public string DirName = "";
        public string AppId = "";
        public int Template = 0;
        public bool AllowChangeDir = true;
        public bool DesktopShortcut = true;
        public bool MenuShortcut = true;
        public bool AutoLaunch = false;
        public bool AutoOverwrite = false;
        public long Size = 0;
        public long PayloadOffset = 0;
        public long PayloadLength = 0;
        public long StubLength = 0;
        public string RawJson = "";

        public static Config Parse(string json)
        {
            Dictionary<string, object> d = Json.ParseObject(json);
            Config c = new Config();
            c.Name = Json.Str(d, "name", "我的软件");
            c.Version = Json.Str(d, "version", "1.0.0");
            c.Publisher = Json.Str(d, "publisher", "");
            c.Exe = Json.Str(d, "exe", "");
            c.DirName = Json.Str(d, "dirName", c.Name);
            c.AppId = Json.Str(d, "appId", "{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}");
            c.Template = (int)Json.Long(d, "template", 0);
            c.AllowChangeDir = Json.Bool(d, "allowChangeDir", true);
            c.DesktopShortcut = Json.Bool(d, "desktopShortcut", true);
            c.MenuShortcut = Json.Bool(d, "menuShortcut", true);
            c.AutoLaunch = Json.Bool(d, "autoLaunch", false);
            c.AutoOverwrite = Json.Bool(d, "autoOverwrite", false);
            c.Size = Json.Long(d, "size", 0);
            return c;
        }
    }

    public class Rec
    {
        public string Title;
        public string Version;
        public string Path;
    }

    public static class Store
    {
        public const string ROOT = @"Software\YoumuSetupStudio";

        public static string LastDir(Config c)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(ROOT + @"\Apps\" + c.AppId))
                    if (k != null) return (string)k.GetValue("LastDir", "");
            }
            catch { }
            return "";
        }

        public static void SaveLastDir(Config c, string dir)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(ROOT + @"\Apps\" + c.AppId))
                    k.SetValue("LastDir", dir);
            }
            catch { }
        }

        public static List<Rec> Find(Config c)
        {
            List<Rec> list = new List<Rec>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Action<RegistryKey> scan = delegate(RegistryKey root)
            {
                try
                {
                    if (root == null) return;
                    foreach (string name in root.GetSubKeyNames())
                    {
                        try
                        {
                            using (RegistryKey k = root.OpenSubKey(name))
                            {
                                if (k == null) continue;
                                string display = (string)k.GetValue("DisplayName", "");
                                if (string.IsNullOrEmpty(display)) continue;
                                string baseName = display.Trim();
                                string ver = (string)k.GetValue("DisplayVersion", "");
                                if (!string.IsNullOrEmpty(ver)) baseName = baseName.Replace(" " + ver, "").Trim();
                                if (!baseName.Equals(c.Name, StringComparison.OrdinalIgnoreCase) &&
                                    !baseName.StartsWith(c.Name, StringComparison.OrdinalIgnoreCase)) continue;

                                string loc = (string)k.GetValue("InstallLocation", "");
                                if (string.IsNullOrEmpty(loc)) continue;
                                loc = loc.Trim().TrimEnd('\\');
                                if (loc.Length == 0 || !Directory.Exists(loc)) continue;
                                if (!seen.Add(loc)) continue;

                                List<string> sub = new List<string>();
                                if (!string.IsNullOrEmpty(ver)) sub.Add("v" + ver.TrimStart('v', 'V'));
                                sub.Add(loc);
                                Rec r = new Rec();
                                r.Title = display;
                                r.Version = ver;
                                r.Path = loc;
                                list.Add(r);
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            };

            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                    scan(k);
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"))
                    scan(k);
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                    scan(k);
            }
            catch { }

            // 自己写入的安装记录（即使注册表卸载项被手动清掉也能识别）
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(ROOT + @"\Apps\" + c.AppId))
                {
                    if (k != null)
                    {
                        string loc = ((string)k.GetValue("InstallLocation", "") ?? "").Trim();
                        if (loc.Length > 0 && Directory.Exists(loc) && seen.Add(loc))
                        {
                            Rec r = new Rec();
                            r.Title = c.Name;
                            r.Version = (string)k.GetValue("Version", "") ?? "";
                            r.Path = loc;
                            list.Add(r);
                        }
                    }
                }
            }
            catch { }

            return list;
        }
    }

    public static class Installer
    {
        public static void Run(Config c, string target, bool desktop, bool menu, Action<int, string, string> report)
        {
            if (string.IsNullOrEmpty(target)) throw new Exception("安装目录不能为空");
            DirectoryInfo di = new DirectoryInfo(target);
            if (!di.Exists)
            {
                Directory.CreateDirectory(target);
                di.Refresh();
            }
            if (!di.Exists) throw new Exception("无法创建安装目录：" + target);
            if (di.Parent == null) throw new Exception("安装目录无效");

            report(2, "准备安装", "关闭正在运行的程序");
            Kill(c.Exe);
            Thread.Sleep(1000);

            report(4, "准备安装", "解压安装组件");
            string temp = Path.Combine(Path.GetTempPath(), "ymwiz-" + DateTime.Now.Ticks);
            Directory.CreateDirectory(temp);
            try
            {
                string arc = Path.Combine(temp, "payload.zip");
                CopyRegion(c.PayloadOffset, c.PayloadLength, arc);

                string unpack = Path.Combine(temp, "files");
                Directory.CreateDirectory(unpack);
                try { ZipFile.ExtractToDirectory(arc, unpack); }
                catch (Exception ex) { throw new Exception("解压安装组件失败：" + ex.Message); }
                try { File.Delete(arc); } catch { }

                report(10, "正在复制文件", "正在写入程序文件");
                CopyTree(unpack, target, c.Size, report);
            }
            finally
            {
                try { Directory.Delete(temp, true); } catch { }
            }

            string exePath = string.IsNullOrEmpty(c.Exe) ? "" : Path.Combine(target, c.Exe);
            if (exePath.Length > 0 && !File.Exists(exePath))
                throw new Exception("安装不完整：未找到 " + c.Exe);

            report(92, "正在配置", "写入卸载信息");
            WriteUninstall(target, c);

            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + c.AppId))
                {
                    k.SetValue("DisplayName", c.Name);
                    k.SetValue("DisplayVersion", c.Version);
                    k.SetValue("Publisher", c.Publisher);
                    k.SetValue("InstallLocation", target);
                    k.SetValue("DisplayIcon", exePath);
                    k.SetValue("UninstallString", "\"" + Path.Combine(target, "卸载" + SafeFile(c.Name) + ".exe") + "\" --uninstall");
                    k.SetValue("QuietUninstallString", "\"" + Path.Combine(target, "卸载" + SafeFile(c.Name) + ".exe") + "\" --uninstall");
                    k.SetValue("EstimatedSize", (int)(c.Size / 1024L), RegistryValueKind.DWord);
                    k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                    k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                }
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Store.ROOT + @"\Apps\" + c.AppId))
                {
                    k.SetValue("Name", c.Name);
                    k.SetValue("Version", c.Version);
                    k.SetValue("InstallLocation", target);
                    k.SetValue("LastDir", target);
                }
            }
            catch { }

            report(97, "正在配置", "创建快捷方式");
            if (desktop) Shortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), c.Name + ".lnk"), exePath, target, c);
            if (menu)
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), c.Name);
                try { Directory.CreateDirectory(dir); Directory.Delete(dir, true); } catch { }
                Directory.CreateDirectory(dir);
                Shortcut(Path.Combine(dir, c.Name + ".lnk"), exePath, target, c);
            }

            report(100, "安装完成", "");
        }

        private static void CopyRegion(long offset, long length, string dest)
        {
            using (FileStream input = new FileStream(Application.ExecutablePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                input.Seek(offset, SeekOrigin.Begin);
                using (FileStream output = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] buffer = new byte[1024 * 1024];
                    long left = length;
                    while (left > 0)
                    {
                        int want = (int)Math.Min(buffer.Length, left);
                        int read = input.Read(buffer, 0, want);
                        if (read <= 0) throw new Exception("安装包数据不完整");
                        output.Write(buffer, 0, read);
                        left -= read;
                    }
                }
            }
        }

        public static int Tar(string args)
        {
            string tar = Path.Combine(Environment.SystemDirectory, "tar.exe");
            if (!File.Exists(tar)) tar = "tar.exe";
            ProcessStartInfo psi = new ProcessStartInfo(tar, args);
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardError = true;
            using (Process p = Process.Start(psi))
            {
                string err = p.StandardError.ReadToEnd();
                if (!p.WaitForExit(180000))
                {
                    try { p.Kill(); } catch { }
                    throw new Exception("解压超时");
                }
                if (p.ExitCode != 0 && err.Length > 0)
                    throw new Exception("解压失败：" + err.Trim());
                return p.ExitCode;
            }
        }

        private static void CopyTree(string source, string target, long expectedSize, Action<int, string, string> report)
        {
            string[] files = Directory.GetFiles(source, "*", SearchOption.AllDirectories);
            if (files.Length == 0) throw new Exception("安装包内容为空");

            long total = 0;
            foreach (string f in files) total += new FileInfo(f).Length;
            if (total < 1) total = 1;

            string root = source;
            long written = 0;
            foreach (string f in files)
            {
                string rel = f.Substring(root.Length).TrimStart('\\');
                string outPath = Path.Combine(target, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                using (FileStream input = new FileStream(f, FileMode.Open, FileAccess.Read))
                using (FileStream output = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[256 * 1024];
                    while (true)
                    {
                        int read = input.Read(buffer, 0, buffer.Length);
                        if (read <= 0) break;
                        output.Write(buffer, 0, read);
                        written += read;
                        int percent = 10 + (int)(written * 78L / total);
                        if (percent > 88) percent = 88;
                        report(percent, "正在复制文件", rel);
                    }
                }
                if (expectedSize > 0) File.SetLastWriteTime(outPath, DateTime.Now);
            }
            report(89, "正在配置", "写入系统信息");
        }

        private static void Kill(string exe)
        {
            if (string.IsNullOrEmpty(exe)) return;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("taskkill.exe", "/F /IM \"" + exe + "\" /T");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                using (Process p = Process.Start(psi)) p.WaitForExit(10000);
            }
            catch { }
        }

        private static void WriteUninstall(string target, Config c)
        {
            string unName = "卸载" + SafeFile(c.Name) + ".exe";
            string unPath = Path.Combine(target, unName);
            try { File.Delete(Path.Combine(target, "卸载" + c.Name + ".cmd")); } catch { }
            try
            {
                if (c.StubLength <= 0 || string.IsNullOrEmpty(c.RawJson)) return;
                byte[] cfgBytes = Encoding.UTF8.GetBytes(c.RawJson);
                byte[] stub = new byte[c.StubLength];
                using (FileStream input = new FileStream(Application.ExecutablePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    int done = 0;
                    while (done < stub.Length)
                    {
                        int read = input.Read(stub, done, stub.Length - done);
                        if (read <= 0) break;
                        done += read;
                    }
                    if (done != stub.Length) return;
                }
                using (FileStream fs = new FileStream(unPath, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(stub, 0, stub.Length);
                    long cfgOff = fs.Length;
                    fs.Write(cfgBytes, 0, cfgBytes.Length);
                    long payOff = fs.Length;
                    byte[] tail = new byte[40];
                    Encoding.ASCII.GetBytes("YMWIZ001").CopyTo(tail, 0);
                    BitConverter.GetBytes(cfgOff).CopyTo(tail, 8);
                    BitConverter.GetBytes((long)cfgBytes.Length).CopyTo(tail, 16);
                    BitConverter.GetBytes(payOff).CopyTo(tail, 24);
                    BitConverter.GetBytes(0L).CopyTo(tail, 32);
                    fs.Write(tail, 0, 40);
                }
            }
            catch { }
        }

        private static string SafeFile(string name)
        {
            string s = name ?? "";
            foreach (char ch in Path.GetInvalidFileNameChars())
                s = s.Replace(ch, '_');
            return s.Length == 0 ? "软件" : s;
        }

        public static void Uninstall(Config c, string target, Action<int, string, string> report)
        {
            report(5, "准备卸载", "关闭正在运行的程序");
            Kill(c.Exe);
            Thread.Sleep(800);

            report(25, "清理快捷方式", "移除桌面与开始菜单快捷方式");
            try { File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), c.Name + ".lnk")); } catch { }
            try { Directory.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), c.Name), true); } catch { }

            report(55, "清理注册信息", "移除卸载记录");
            try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + c.AppId, false); } catch { }
            try { Registry.CurrentUser.DeleteSubKeyTree(Store.ROOT + @"\Apps\" + c.AppId, false); } catch { }

            report(80, "删除程序文件", "安装向导关闭后自动清理目录");
            ScheduleDelete(target);
            report(100, "卸载完成", "");
        }

        private static void ScheduleDelete(string target)
        {
            try
            {
                int pid = Process.GetCurrentProcess().Id;
                string script = Path.Combine(Path.GetTempPath(), "ymunins-" + DateTime.Now.Ticks + ".cmd");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("@echo off");
                sb.AppendLine(":wait");
                sb.AppendLine("tasklist /FI \"PID eq " + pid + "\" 2>nul | find \"" + pid + "\" >nul");
                sb.AppendLine("if not errorlevel 1 (");
                sb.AppendLine("  ping -n 2 127.0.0.1 >nul");
                sb.AppendLine("  goto wait");
                sb.AppendLine(")");
                sb.AppendLine("rd /s /q \"" + target + "\"");
                sb.AppendLine("del /f /q \"%~f0\" >nul 2>&1");
                File.WriteAllText(script, sb.ToString(), Encoding.Default);
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c \"\"" + script + "\"\"");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(psi);
            }
            catch { }
        }

        private static void Shortcut(string lnk, string exePath, string workDir, Config c)
        {
            try
            {
                if (exePath.Length == 0) return;
                object shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                object link = shell.GetType().InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type lt = link.GetType();
                lt.InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, link, new object[] { exePath });
                lt.InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, link, new object[] { workDir });
                lt.InvokeMember("IconLocation", System.Reflection.BindingFlags.SetProperty, null, link, new object[] { exePath + ",0" });
                lt.InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, link, new object[] { c.Name + " v" + c.Version });
                lt.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, link, null);
            }
            catch { }
        }

        public static void Launch(Config c, string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(c.Exe)) return;
                string exe = Path.Combine(dir, c.Exe);
                if (!File.Exists(exe)) return;
                ProcessStartInfo psi = new ProcessStartInfo(exe);
                psi.WorkingDirectory = dir;
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }
    }

    public static class Program
    {
        public const string MAGIC = "YMWIZ001";

        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string self = Application.ExecutablePath;
            Config cfg;
            try
            {
                cfg = LoadConfig(self);
            }
            catch (Exception ex)
            {
                MessageBox.Show("安装包已损坏：无法读取内置配置。\n" + ex.Message, "安装向导",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string installTo = Arg(args, "--install-to=");
            if (installTo != null) { Headless(cfg, installTo); return; }

            bool uninstall = Arg(args, "--uninstall") != null ||
                Path.GetFileNameWithoutExtension(self).StartsWith("卸载");

            string render = Arg(args, "--render=");
            if (render != null)
            {
                int step = 0;
                try { step = int.Parse(Arg(args, "--render-step=") ?? "0"); } catch { }
                RenderToPng(cfg, render, step, uninstall);
                return;
            }

            Application.Run(new WizardForm(cfg, uninstall));
        }


        private static string Arg(string[] args, string prefix)
        {
            foreach (string a in args)
                if (a.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return a.Substring(prefix.Length).Trim().Trim('"');
            return null;
        }

        public static Config LoadConfig(string self)
        {
            using (FileStream fs = new FileStream(self, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (fs.Length < 40) throw new Exception("安装包过短");
                fs.Seek(-40, SeekOrigin.End);
                byte[] tail = new byte[40];
                int total = 0;
                while (total < 40)
                {
                    int read = fs.Read(tail, total, 40 - total);
                    if (read <= 0) throw new Exception("尾部损坏");
                    total += read;
                }
                string magic = Encoding.ASCII.GetString(tail, 0, 8);
                if (magic != MAGIC) throw new Exception("缺少安装数据标记");
                long cfgOff = BitConverter.ToInt64(tail, 8);
                long cfgLen = BitConverter.ToInt64(tail, 16);
                long payOff = BitConverter.ToInt64(tail, 24);
                long payLen = BitConverter.ToInt64(tail, 32);
                if (cfgLen <= 0 || cfgLen > 1024 * 1024) throw new Exception("配置长度异常");

                byte[] buf = new byte[cfgLen];
                fs.Seek(cfgOff, SeekOrigin.Begin);
                int done = 0;
                while (done < cfgLen)
                {
                    int read = fs.Read(buf, done, (int)cfgLen - done);
                    if (read <= 0) throw new Exception("配置读取失败");
                    done += read;
                }
                Config c = Config.Parse(Encoding.UTF8.GetString(buf));
                c.PayloadOffset = payOff;
                c.PayloadLength = payLen;
                c.StubLength = cfgOff;
                c.RawJson = Encoding.UTF8.GetString(buf);
                return c;
            }
        }

        private static void Headless(Config cfg, string dir)
        {
            try
            {
                Installer.Run(cfg, dir, cfg.DesktopShortcut, cfg.MenuShortcut, delegate(int p, string s, string d) { });
                Console.WriteLine("INSTALL_OK " + dir);
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("INSTALL_FAIL " + ex.Message);
                Environment.Exit(1);
            }
        }

        private static void RenderToPng(Config cfg, string path, int step, bool uninstall)
        {
            Theme t = Theme.All()[Math.Max(0, Math.Min(Theme.All().Length - 1, cfg.Template))];
            WizardModel m = BuildModel(cfg);
            m.UninstallMode = uninstall;
            m.Step = step;
            if (step == 1)
            {
                m.Progress = 0.62f;
                m.StatusText = "正在复制文件";
                m.DetailText = "data\\resources\\assets.bin";
            }
            using (Bitmap bmp = new Bitmap(WizardPaint.LogicalW, WizardPaint.LogicalH))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Black);
                    WizardPaint.Render(g, new Size(WizardPaint.LogicalW, WizardPaint.LogicalH), t, m);
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
            Console.WriteLine("RENDER_OK " + path);
            Environment.Exit(0);
        }

        public static WizardModel BuildModel(Config c)
        {
            WizardModel m = new WizardModel();
            m.AppName = c.Name;
            m.Version = c.Version;
            m.ExeName = c.Exe;
            m.AllowChangeDir = c.AllowChangeDir;
            m.DesktopEnabled = c.DesktopShortcut;
            m.MenuEnabled = c.MenuShortcut;
            m.AutoLaunch = c.AutoLaunch;
            List<Rec> recs = Store.Find(c);
            foreach (Rec r in recs)
            {
                m.DetectedTitles.Add(string.IsNullOrEmpty(r.Version) ? r.Title : r.Title + "  v" + r.Version);
                m.DetectedSubs.Add(r.Path);
            }
            string def = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), c.DirName);
            if (recs.Count > 0) { m.Dir = recs[0].Path; m.SelectedDetected = 0; }
            else m.Dir = def;
            return m;
        }
    }

    internal sealed class WizardForm : Form
    {
        private readonly Config cfg;
        private readonly Theme theme;
        private readonly WizardModel model;
        private readonly float scale;
        private readonly bool uninstall;

        private bool installing;
        private bool launchOnClose;
        private string dragKey = "";
        private string dirBackup = "";
        private System.Windows.Forms.Timer caretTimer;

        public WizardForm(Config c)
            : this(c, false)
        {
        }

        public WizardForm(Config c, bool uninstallMode)
        {
            cfg = c;
            uninstall = uninstallMode;
            theme = Theme.All()[Math.Max(0, Math.Min(Theme.All().Length - 1, c.Template))];
            model = Program.BuildModel(c);
            model.UninstallMode = uninstall;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(12, 12, 16);
            Text = c.Name + (uninstallMode ? " 卸载向导" : " 安装向导");
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                scale = g.DpiX / 96f;

            ClientSize = new Size((int)(WizardPaint.LogicalW * scale), (int)(WizardPaint.LogicalH * scale));
            try
            {
                Region = new Region(WizardPaint.Rounded(new RectangleF(0, 0, ClientSize.Width, ClientSize.Height), 20f * scale));
            }
            catch { }

            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            if (c.AutoOverwrite)
            {
                List<Rec> recs = Store.Find(c);
                if (recs.Count == 1)
                {
                    model.Dir = recs[0].Path;
                    model.SelectedDetected = 0;
                    model.AutoMode = true;
                }
                else if (recs.Count > 1)
                {
                    string last = Store.LastDir(c);
                    for (int i = 0; i < recs.Count; i++)
                    {
                        if (last.Length > 0 && string.Equals(recs[i].Path, last, StringComparison.OrdinalIgnoreCase))
                        {
                            model.Dir = last;
                            model.SelectedDetected = i;
                            model.AutoMode = true;
                            break;
                        }
                    }
                    if (!model.AutoMode) model.SelectedDetected = -1;
                }
            }
            else
            {
                model.SelectedDetected = -1;
                model.Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), c.DirName);
            }

            model.DesktopChecked = c.DesktopShortcut;
            model.MenuChecked = c.MenuShortcut;

            KeyPreview = true;
            caretTimer = new System.Windows.Forms.Timer();
            caretTimer.Interval = 520;
            caretTimer.Tick += delegate
            {
                if (!model.DirFocused) return;
                model.CaretOn = !model.CaretOn;
                Invalidate();
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ScaleTransform(scale, scale);
            WizardPaint.Render(g, new Size(WizardPaint.LogicalW, WizardPaint.LogicalH), theme, model);
        }

        private Point Logical(Point p)
        {
            return new Point((int)(p.X / scale), (int)(p.Y / scale));
        }

        private string HitAt(Point pt)
        {
            foreach (KeyValuePair<string, Rectangle> kv in model.Hits)
                if (kv.Value.Contains(pt)) return kv.Key;
            return "";
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Point pt = Logical(e.Location);
            string hit = HitAt(pt);
            if (hit == "drag")
            {
                dragKey = "drag";
                ReleaseCapture();
                SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
                return;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            string hit = HitAt(Logical(e.Location));
            if (hit != model.Hover)
            {
                model.Hover = hit;
                Cursor = (hit == "drag") ? Cursors.SizeAll : Cursors.Default;
                if (hit == "" || hit.StartsWith("row") || hit.StartsWith("cb")) Cursor = Cursors.Hand;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (model.Hover != "")
            {
                model.Hover = "";
                Invalidate();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (dragKey == "drag") { dragKey = ""; return; }
            if (installing) return;

            Point pt = Logical(e.Location);
            string hit = HitAt(pt);
            if (hit.Length == 0) return;

            if (hit == "close" || hit == "cancel") { Close(); return; }
            if (hit == "min") { WindowState = FormWindowState.Minimized; return; }
            if (hit == "change") { model.DirFocused = false; model.DirInvalid = false; PickFolder(); return; }
            if (hit == "dir")
            {
                if (!model.AllowChangeDir) return;
                if (!model.DirFocused) { dirBackup = model.Dir; model.DirFocused = true; model.CaretOn = true; caretTimer.Start(); }
                model.DirInvalid = false;
                model.DirCaret = CaretFromX(pt.X);
                Invalidate();
                return;
            }
            if (model.DirFocused) CommitDir();
            if (hit.StartsWith("row"))
            {
                if (!model.AllowChangeDir) return;
                int index = int.Parse(hit.Substring(3));
                if (index >= 0 && index < model.DetectedTitles.Count)
                {
                    model.Dir = model.DetectedSubs[index];
                    model.SelectedDetected = index;
                    model.AutoMode = false;
                    Invalidate();
                }
                return;
            }
            if (hit == "cbDesktop") { model.DesktopChecked = !model.DesktopChecked; Invalidate(); return; }
            if (hit == "cbStart") { model.MenuChecked = !model.MenuChecked; Invalidate(); return; }
            if (hit == "install") { if (uninstall) BeginUninstall(); else BeginInstall(); return; }
            if (hit == "launch")
            {
                launchOnClose = true;
                Close();
                return;
            }
            if (hit == "finish") { Close(); return; }
        }

        private void PickFolder()
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择安装位置：选中父目录即可，向导会自动创建“" + cfg.DirName + "”文件夹。";
                dlg.ShowNewFolderButton = true;
                string current = model.Dir;
                try
                {
                    if (current.Length > 0) dlg.SelectedPath = Path.GetDirectoryName(current);
                }
                catch { }
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string picked = dlg.SelectedPath.TrimEnd('\\');
                string leaf = Path.GetFileName(picked);
                if (!string.Equals(leaf, cfg.DirName, StringComparison.OrdinalIgnoreCase))
                    picked = Path.Combine(picked, cfg.DirName);

                model.Dir = picked;
                model.SelectedDetected = -1;
                model.AutoMode = false;
                Invalidate();
            }
        }

        // ------------------------------------------------ 自绘输入框的编辑逻辑

        private int CaretFromX(int x)
        {
            Rectangle r;
            string s = model.Dir ?? "";
            if (!model.Hits.TryGetValue("dir", out r)) return s.Length;
            int best = s.Length;
            float bestDelta = float.MaxValue;
            float local = x - r.X + model.DirScroll;
            using (Graphics g = CreateGraphics())
            {
                for (int i = 0; i <= s.Length; i++)
                {
                    float w = WizardPaint.MeasureRange(g, s, 0, i, 14f);
                    float delta = Math.Abs(w - local);
                    if (delta < bestDelta) { bestDelta = delta; best = i; }
                }
            }
            return best;
        }

        private void InsertAtCaret(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            StringBuilder sb = new StringBuilder();
            foreach (char ch in text)
                if (!char.IsControl(ch)) sb.Append(ch);
            text = sb.ToString();
            if (text.Length == 0) return;
            if (model.Dir == null) model.Dir = "";
            int caret = Math.Max(0, Math.Min(model.DirCaret, model.Dir.Length));
            model.Dir = model.Dir.Insert(caret, text);
            model.DirCaret = caret + text.Length;
            model.DirInvalid = false;
            model.CaretOn = true;
            Invalidate();
        }

        private void CommitDir()
        {
            string d = (model.Dir ?? "").Trim().Trim('"');
            while (d.Length > 3 && (d.EndsWith("\\") || d.EndsWith("/"))) d = d.Substring(0, d.Length - 1);
            model.Dir = d;
            model.DirInvalid = d.Length == 0 || !Path.IsPathRooted(d);
            model.DirFocused = false;
            model.CaretOn = false;
            if (caretTimer != null) caretTimer.Stop();
            Invalidate();
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (model.Step == 0 && model.DirFocused && !char.IsControl(e.KeyChar))
            {
                InsertAtCaret(e.KeyChar.ToString());
                e.Handled = true;
            }
            base.OnKeyPress(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (model.Step == 0 && model.DirFocused)
            {
                string s = model.Dir ?? "";
                int caret = Math.Max(0, Math.Min(model.DirCaret, s.Length));
                if (e.Control && e.KeyCode == Keys.V)
                {
                    try { InsertAtCaret(Clipboard.GetText()); } catch { }
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
                if (e.KeyCode == Keys.Back)
                {
                    if (caret > 0) { model.Dir = s.Remove(caret - 1, 1); model.DirCaret = caret - 1; }
                }
                else if (e.KeyCode == Keys.Delete)
                {
                    if (caret < s.Length) { model.Dir = s.Remove(caret, 1); model.DirCaret = caret; }
                }
                else if (e.KeyCode == Keys.Left) { model.DirCaret = Math.Max(0, caret - 1); }
                else if (e.KeyCode == Keys.Right) { model.DirCaret = Math.Min(s.Length, caret + 1); }
                else if (e.KeyCode == Keys.Home) { model.DirCaret = 0; }
                else if (e.KeyCode == Keys.End) { model.DirCaret = s.Length; }
                else if (e.KeyCode == Keys.Enter) { CommitDir(); e.SuppressKeyPress = true; return; }
                else if (e.KeyCode == Keys.Escape)
                {
                    model.Dir = dirBackup;
                    model.DirCaret = model.Dir == null ? 0 : model.Dir.Length;
                    model.DirFocused = false;
                    model.CaretOn = false;
                    model.DirInvalid = false;
                    if (caretTimer != null) caretTimer.Stop();
                    Invalidate();
                    e.SuppressKeyPress = true;
                    return;
                }
                else return;

                model.DirInvalid = false;
                model.CaretOn = true;
                Invalidate();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!uninstall && cfg.AutoOverwrite && model.AutoMode && cfg.PayloadLength > 0)
                BeginInstall();
        }

        private void BeginUninstall()
        {
            if (installing) return;
            installing = true;
            model.Installing = true;
            model.Step = 1;
            model.Progress = 0f;
            model.StatusText = "准备卸载";
            model.DetailText = "";
            Invalidate();

            Thread worker = new Thread(delegate()
            {
                try
                {
                    Installer.Uninstall(cfg, model.Dir,
                        delegate(int percent, string status, string detail)
                        {
                            if (IsDisposed) return;
                            try
                            {
                                BeginInvoke(new Action(delegate()
                                {
                                    model.Progress = percent / 100f;
                                    model.StatusText = status;
                                    model.DetailText = detail;
                                    Invalidate();
                                }));
                            }
                            catch { }
                        });

                    try
                    {
                        BeginInvoke(new Action(delegate()
                        {
                            model.Step = 2;
                            model.Progress = 1f;
                            model.StatusText = "卸载完成";
                            model.DetailText = "";
                            model.Installing = false;
                            installing = false;
                            Invalidate();
                        }));
                    }
                    catch { }
                }
                catch (Exception ex)
                {
                    try
                    {
                        BeginInvoke(new Action(delegate()
                        {
                            installing = false;
                            model.Installing = false;
                            model.Step = 0;
                            model.Progress = 0f;
                            Invalidate();
                            MessageBox.Show(this, "卸载失败：" + ex.Message, "卸载向导",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                    catch { }
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private void BeginInstall()
        {
            if (installing) return;
            if (model.DirFocused) CommitDir();
            if (model.DirInvalid || string.IsNullOrEmpty(model.Dir))
            {
                MessageBox.Show(this, "安装路径无效，请填写完整路径，例如 D:\\Apps\\软件名", "安装向导",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                model.DirFocused = true;
                model.CaretOn = true;
                if (caretTimer != null) caretTimer.Start();
                Invalidate();
                return;
            }
            string dir = model.Dir;
            if (string.IsNullOrEmpty(dir))
            {
                MessageBox.Show(this, "请先选择安装位置", "安装向导", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            installing = true;
            model.Installing = true;
            model.Step = 1;
            model.Progress = 0f;
            model.StatusText = "准备安装";
            model.DetailText = "";
            Invalidate();

            Thread worker = new Thread(delegate()
            {
                try
                {
                    Installer.Run(cfg, dir, model.DesktopChecked, model.MenuChecked,
                        delegate(int percent, string status, string detail)
                        {
                            if (IsDisposed) return;
                            try
                            {
                                BeginInvoke(new Action(delegate()
                                {
                                    model.Progress = percent / 100f;
                                    model.StatusText = status;
                                    model.DetailText = detail;
                                    Invalidate();
                                }));
                            }
                            catch { }
                        });

                    if (model.SelectedDetected >= 0 || model.AutoMode) Store.SaveLastDir(cfg, dir);
                    else Store.SaveLastDir(cfg, dir);

                    try
                    {
                        BeginInvoke(new Action(delegate()
                        {
                            model.Step = 2;
                            model.Progress = 1f;
                            model.StatusText = "安装完成";
                            model.DetailText = "";
                            model.Installing = false;
                            installing = false;
                            Invalidate();
                        }));
                    }
                    catch { }
                }
                catch (Exception ex)
                {
                    try
                    {
                        BeginInvoke(new Action(delegate()
                        {
                            installing = false;
                            model.Installing = false;
                            model.Step = 0;
                            model.Progress = 0f;
                            Invalidate();
                            MessageBox.Show(this, "安装失败：" + ex.Message, "安装向导",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                    catch { }
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }



        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (installing && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!launchOnClose) return;
            launchOnClose = false;
            Installer.Launch(cfg, model.Dir);
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}
