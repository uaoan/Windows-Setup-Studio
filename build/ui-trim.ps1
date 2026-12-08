$ErrorActionPreference='Stop'
$f="D:\Code---Project\安装向导程序\src\builder\Builder.cs"
$c=Get-Content -LiteralPath $f -Raw -Encoding UTF8
$idx=$c.IndexOf('    public sealed class BuilderForm : Form')
if ($idx -lt 0) { throw "no builderform" }
$c=$c.Substring(0,$idx)
$c += @'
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
            e.Name = Json.Str(d, "name");
            e.Version = Json.Str(d, "version");
            e.Path = Json.Str(d, "path");
            e.SourceDir = Json.Str(d, "sourceDir");
            e.ExeRel = Json.Str(d, "exeRel");
            e.AppId = Json.Str(d, "appId");
            e.IconPath = Json.Str(d, "iconPath");
            e.Time = Json.Str(d, "time");
            e.Size = Json.Long(d, "size", 0);
            e.Template = (int)Json.Long(d, "template", 0);
            return e;
        }
    }

    public static class HistoryStore
    {
        public static string FilePath { get { return Path.Combine(ProjectStore.Dir, "history.json"); } }

        public static List<HistoryEntry> LoadAll()
        {
            List<HistoryEntry> list = new List<HistoryEntry>();
            try
            {
                if (!File.Exists(FilePath)) return list;
                string text = File.ReadAllText(FilePath, Encoding.UTF8);
                object root = Json.Parse(text);
                object[] arr = root as object[];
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

        private static string FilePath { get { return Path.Combine(ProjectStore.Dir, "settings.json"); } }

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

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { Application.Run(new BuilderForm()); }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "builder-error.txt"), ex.ToString()); } catch { }
                Msg.Info(null, ex.Message, "错误");
            }
        }
    }
}
'@
[IO.File]::WriteAllText($f,$c,(New-Object Text.UTF8Encoding($false)))
Write-Output "builder trimmed"
