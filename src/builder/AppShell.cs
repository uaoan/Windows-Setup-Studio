using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace YoumuSetup.Builder
{
    public sealed class BuilderForm : Form
    {
        private const int W = 1280, H = 840;
        private const int ContentX = 244, ContentW = 1020;

        private List<Project> projects = new List<Project>();
        private Project current;
        private bool loading;
        private AppSettings settings;
        private List<HistoryEntry> history = new List<HistoryEntry>();

        private UiPage homePage, managePage, templatePage, settingsPage, aboutPage;
        private UiPage projectPane, historyPane;
        private UiNavItem navHome, navProjects, navTemplates, navSettings, navAbout;
        private UiButton btnSideNew, btnSideImport, btnSideExport;

        // 首页
        private UiHero hero;
        private UiCard cardOverview, cardQuick, cardOptions, cardGenerate, cardTpl, cardPreview, cardLog;
        private UiStat statProjects, statBuilds, statSize, statTemplates;
        private UiField txtName, txtVersion, txtPublisher, txtSource, txtOut;
        private UiSelect cbExe;
        private UiIconBox picIcon;
        private UiLabel lblSize, lblStatus, lblProjTitle, lblProjSub, lblTplName;
        private UiToggle chkAllowDir, chkDesktop, chkMenu, chkAutoLaunch, chkAutoOverwrite;
        private UiTiles tiles;
        private UiCanvas preview;
        private UiConsole log;
        private UiProgress progress;
        private UiButton btnBuild, btnBrowse, btnRescan, btnOut;
        private UiButton btnHeroStart, btnTopSettings, btnTopHelp;

        // 项目管理
        private UiProjectList plist;
        private UiSegmented segManage;
        private UiHistoryList histList;
        private UiButton btnSave, btnDelete, btnNew, btnImport, btnExport;
        private UiButton btnHistOpen, btnHistFolder, btnHistDelete;
        private UiLabel lblHistName, lblHistMeta, lblHistPath, lblHistSource, lblHistExe, lblHistTime, lblHistId;
        private UiLabel lblManageTitle, lblManageSub;

        // 模板中心
        private UiTiles tilesBig;
        private UiCanvas previewBig;
        private UiLabel lblBigName;

        // 设置
        private UiToggle chkTrayClose, chkAutoStart;
        private UiSegmented segTheme;
        private UiLabel lblVersionSetting;

        // 关于
        private UiCanvas aboutArt;

        private NotifyIcon tray;
        public static int StartPage = 0;
        public static bool StartDark = false;
        public static bool StartPicker = false;
        public static bool StartBuildNow = false;
        private bool exiting;
        private bool trayTipShown;

        private Image heroImage;
        private Image logoImage;
        private Bitmap heroCache;
        private Size heroCacheSize;

        public BuilderForm()
        {
            settings = AppSettings.Load();
            Pal.Apply(settings.DarkTheme);

            Text = "安装向导制作器";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(W, H);
            MinimumSize = new Size(W, H);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Pal.Bg;
            Font = new Font("Microsoft YaHei UI", 9f);
            DoubleBuffered = true;
            KeyPreview = true;
            AllowDrop = false;
            try { Region = new Region(Dr.Round(new RectangleF(0, 0, W, H), 16)); } catch { }

            heroImage = LoadRes("hero.png");
            logoImage = LoadRes("logo.png");

            BuildChrome();
            BuildSidebar();
            BuildPages();

            LoadProjects();
            LoadHistory();
            RecolorTree(this);
            ShowPage(StartPage);
            UpdateStats();

            SetupTray();
            ApplyWindowIcon();
            if (StartBuildNow) { System.Windows.Forms.Timer tb = new System.Windows.Forms.Timer(); tb.Interval = 1500; tb.Tick += delegate { tb.Stop(); StartBuild(); }; tb.Start(); }
            if (StartPicker) { System.Windows.Forms.Timer tk = new System.Windows.Forms.Timer(); tk.Interval = 900; tk.Tick += delegate { tk.Stop(); BrowseSource(); }; tk.Start(); }

            Load += delegate { if (settings.AutoStart && !AppSettings.IsAutoStart()) AppSettings.SetAutoStart(true); };
        }

        // ---------------------------------------------------------------- 资源

        private static Image LoadRes(string name)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(name))
                {
                    if (s == null) return null;
                    return Image.FromStream(s);
                }
            }
            catch { return null; }
        }

        private void ApplyWindowIcon()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream("app.ico"))
                {
                    if (s != null) Icon = new Icon(s, new Size(32, 32));
                }
            }
            catch { }
        }

        // ---------------------------------------------------------------- 外框

        private void BuildChrome()
        {
            
            UiChrome chromeMin = new UiChrome(0);
            chromeMin.SetBounds(1148, 10, 36, 32);
            chromeMin.Click += delegate { WindowState = FormWindowState.Minimized; };
            Controls.Add(chromeMin);
            

            UiChrome chromeMax = new UiChrome(1);
            chromeMax.SetBounds(1188, 10, 36, 32);
            chromeMax.Click += delegate
            {
                WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
            };
            Controls.Add(chromeMax);

            UiChrome chromeClose = new UiChrome(2);
            chromeClose.SetBounds(1228, 10, 40, 32);
            chromeClose.Click += delegate { Close(); };
            Controls.Add(chromeClose);
        }

        private void BuildSidebar()
        {
            string[] labels = new string[] { "首页", "项目管理", "模板中心", "设置中心", "关于软件" };
            string[] glyphs = new string[] { "home", "folder", "grid", "gear", "info" };
            UiNavItem[] items = new UiNavItem[5];
            for (int i = 0; i < 5; i++)
            {
                UiNavItem it = new UiNavItem();
                it.Text = labels[i];
                it.GlyphName = glyphs[i];
                it.SetBounds(28, 208 + i * 46, 188, 42);
                int idx = i;
                it.Click += delegate { ShowPage(idx); };
                Controls.Add(it);
                items[i] = it;
            }
            navHome = items[0]; navProjects = items[1]; navTemplates = items[2];
            navSettings = items[3]; navAbout = items[4];

            btnSideNew = Btn("＋  新建项目", 28, 636, 188, 42, true, false, this);
            btnSideNew.Click += delegate { NewProject(); };
            btnSideImport = Btn("导入备份", 28, 686, 90, 34, false, false, this);
            btnSideImport.Click += delegate { ImportBackup(); };
            btnSideExport = Btn("导出备份", 126, 686, 90, 34, false, false, this);
            btnSideExport.Click += delegate { ExportBackup(); };
        }

        private void BuildPages()
        {
            homePage = new UiPage();
            homePage.SetBounds(0, 0, W, H);
            Controls.Add(homePage);

            managePage = new UiPage();
            managePage.SetBounds(0, 0, W, H);
            managePage.Visible = false;
            Controls.Add(managePage);

            templatePage = new UiPage();
            templatePage.SetBounds(0, 0, W, H);
            templatePage.Visible = false;
            Controls.Add(templatePage);

            settingsPage = new UiPage();
            settingsPage.SetBounds(0, 0, W, H);
            settingsPage.Visible = false;
            Controls.Add(settingsPage);

            aboutPage = new UiPage();
            aboutPage.SetBounds(0, 0, W, H);
            aboutPage.Visible = false;
            Controls.Add(aboutPage);

            BuildHome();
            BuildManage();
            BuildTemplates();
            BuildSettings();
            BuildAbout();
        }

        // ---------------------------------------------------------------- 首页

        private void BuildHome()
        {
            hero = new UiHero();
            hero.SetBounds(ContentX, 56, ContentW, 138);
            hero.Title = "安装向导制作器";
            hero.Sub = "一站式制作专业的安装向导程序，\r\n让软件安装更简单，更美观！";
            hero.Image = heroImage;
            homePage.Controls.Add(hero);

            btnTopSettings = Btn("设置", 1076, 68, 80, 32, false, false, homePage);
            btnTopSettings.Glyph = "gear";
            btnTopSettings.Click += delegate { ShowPage(3); };
            btnTopHelp = Btn("帮助", 1164, 68, 80, 32, false, false, homePage);
            btnTopHelp.Glyph = "help";
            btnTopHelp.Click += delegate
            {
                Msg.Info(this, "① 新建项目并填写软件名称、版本号；\r\n② 选择软件目录，会自动识别全部 exe；\r\n③ 选择安装后要启动的 exe，图标会自动取自该程序；\r\n④ 选择模板与安装选项，点击生成即可。", "使用帮助");
            };

            btnHeroStart = Btn("开始制作  →", 278, 104, 150, 36, true, false, homePage);
            btnHeroStart.Click += delegate { if (current == null) NewProject(); };

            // 概览
            cardOverview = Card("项目概览", "", ContentX, 206, 660, 142, homePage);
            statProjects = Stat("项目数量", "0 个", "folder", Color.FromArgb(234, 242, 255), Color.FromArgb(59, 130, 246));
            statProjects.SetBounds(16, 42, 150, 92);
            cardOverview.Controls.Add(statProjects);
            statBuilds = Stat("生成次数", "0 次", "download", Color.FromArgb(228, 248, 240), Color.FromArgb(16, 185, 129));
            statBuilds.SetBounds(174, 42, 150, 92);
            cardOverview.Controls.Add(statBuilds);
            statSize = Stat("安装包总大小", "0 KB", "db", Color.FromArgb(241, 236, 254), Color.FromArgb(139, 92, 246));
            statSize.SetBounds(332, 42, 150, 92);
            cardOverview.Controls.Add(statSize);
            statTemplates = Stat("模板数量", "10 套", "star", Color.FromArgb(255, 246, 231), Color.FromArgb(245, 158, 11));
            statTemplates.SetBounds(490, 42, 150, 92);
            cardOverview.Controls.Add(statTemplates);

            // 快速设置
            cardQuick = Card("快速设置", "填写基本信息，右侧一键生成", ContentX, 360, 660, 212, homePage);
            cardQuick.Controls.Add(Lbl("软件名称", 18, 56, 70, 22, 10.5f, 1));
            txtName = Field(92, 50, 280, 34, "例如：优幕");
            txtName.ValueChanged += delegate { OnFieldChanged(); };
            cardQuick.Controls.Add(txtName);

            cardQuick.Controls.Add(Lbl("版本号", 18, 96, 60, 22, 10.5f, 1));
            txtVersion = Field(92, 90, 100, 34, "1.0.0");
            txtVersion.ValueChanged += delegate { OnFieldChanged(); };
            cardQuick.Controls.Add(txtVersion);

            cardQuick.Controls.Add(Lbl("发布者", 206, 96, 60, 22, 10.5f, 1));
            txtPublisher = Field(262, 90, 110, 34, "可留空");
            txtPublisher.ValueChanged += delegate { OnFieldChanged(); };
            cardQuick.Controls.Add(txtPublisher);

            cardQuick.Controls.Add(Lbl("程序目录", 18, 136, 70, 22, 10.5f, 1));
            txtSource = Field(92, 130, 226, 34, "选择要打包的文件夹");
            txtSource.ReadOnlyField = true;
            cardQuick.Controls.Add(txtSource);
            btnBrowse = Btn("选择", 322, 130, 72, 34, false, false, cardQuick);
            btnBrowse.Glyph = "folder";
            btnBrowse.Click += delegate { BrowseSource(); };
            cardQuick.Controls.Add(btnBrowse);

            cardQuick.Controls.Add(Lbl("启动程序", 18, 176, 70, 22, 10.5f, 1));
            cbExe = new UiSelect();
            cbExe.SetBounds(92, 170, 200, 34);
            cbExe.SelectedIndexChanged += delegate { OnExeChanged(); };
            cardQuick.Controls.Add(cbExe);
            btnRescan = Btn("刷新", 300, 170, 72, 34, false, false, cardQuick);
            btnRescan.Glyph = "refresh";
            btnRescan.Click += delegate { ScanExes(); };
            cardQuick.Controls.Add(btnRescan);

            UiButton heroBuild = Btn("开始制作", 400, 50, 232, 154, true, false, cardQuick);
            heroBuild.IsHero = true;
            heroBuild.SubText = "一键生成安装程序";
            heroBuild.Glyph = "rocket";
            heroBuild.Click += delegate { StartBuild(); };

            // 安装选项
            cardOptions = Card("安装选项", "自动覆盖：多安装路径时交给用户选择并记住", ContentX, 584, 660, 144, homePage);
            chkAllowDir = Toggle("允许修改安装位置", 18, 42);
            chkAllowDir.CheckedChanged += delegate { OnFieldChanged(); };
            cardOptions.Controls.Add(chkAllowDir);
            chkAutoOverwrite = Toggle("自动覆盖安装", 334, 42);
            chkAutoOverwrite.CheckedChanged += delegate { OnFieldChanged(); };
            cardOptions.Controls.Add(chkAutoOverwrite);
            chkDesktop = Toggle("创建桌面快捷方式", 18, 76);
            chkDesktop.CheckedChanged += delegate { OnFieldChanged(); };
            cardOptions.Controls.Add(chkDesktop);
            chkMenu = Toggle("创建开始菜单快捷方式", 334, 76);
            chkMenu.CheckedChanged += delegate { OnFieldChanged(); };
            cardOptions.Controls.Add(chkMenu);
            chkAutoLaunch = Toggle("安装完成后自动启动", 18, 110);
            chkAutoLaunch.CheckedChanged += delegate { OnFieldChanged(); };
            cardOptions.Controls.Add(chkAutoLaunch);

            // 生成
            cardGenerate = Card("", "", ContentX, 740, 660, 88, homePage);
            cardGenerate.Controls.Add(Lbl("输出目录", 18, 8, 60, 32, 10.5f, 1));
            txtOut = Field(84, 8, 300, 32, "选择输出目录");
            txtOut.ReadOnlyField = true;
            cardGenerate.Controls.Add(txtOut);
            btnOut = Btn("选择", 388, 8, 72, 32, false, false, cardGenerate);
            btnOut.Glyph = "folder";
            btnOut.Click += delegate { PickOutDir(); };
            cardGenerate.Controls.Add(btnOut);

            btnBuild = Btn("生成安装向导", 18, 48, 180, 34, true, false, cardGenerate);
            btnBuild.Glyph = "download";
            btnBuild.Click += delegate { StartBuild(); };

            progress = new UiProgress();
            progress.SetBounds(210, 52, 200, 26);
            progress.ShowPercent = true;
            cardGenerate.Controls.Add(progress);

            lblStatus = Lbl("就绪", 424, 50, 218, 28, 10.5f, 2);
            cardGenerate.Controls.Add(lblStatus);

            // 模板
            cardTpl = Card("模板选择", "", 920, 206, 344, 142, homePage);
            tiles = new UiTiles();
            tiles.Columns = 4;
            tiles.TileHeight = 38;
            tiles.SetBounds(16, 40, 312, 84);
            tiles.Picked += delegate
            {
                if (current == null) return;
                current.Template = tiles.Selected;
                tilesBig.Selected = tiles.Selected;
                RefreshPreview();
                RefreshTiles();
                MarkDirty();
            };
            cardTpl.Controls.Add(tiles);

            UiButton moreTpl = Btn("查看更多模板 ›", 236, 12, 96, 22, false, false, cardTpl);
            moreTpl.Flat = true;
            moreTpl.Click += delegate { ShowPage(2); };
            cardTpl.Controls.Add(moreTpl);

            // 预览
            cardPreview = Card("预览效果", "", 920, 360, 344, 260, homePage);
            preview = new UiCanvas();
            preview.SetBounds(16, 38, 312, 206);
            preview.Paint += delegate(object s, PaintEventArgs e) { DrawPreview(e.Graphics, ((Control)s).ClientRectangle); };
            cardPreview.Controls.Add(preview);

            // 日志
            cardLog = Card("运行日志", "", 920, 632, 344, 196, homePage);
            log = new UiConsole();
            log.SetBounds(16, 38, 312, 142);
            cardLog.Controls.Add(log);

            UiButton clearLog = Btn("清空日志", 246, 12, 88, 22, false, false, cardLog);
            clearLog.Flat = true;
            clearLog.Glyph = "trash";
            clearLog.Click += delegate { log.Clear(); };
            cardLog.Controls.Add(clearLog);

            // 逻辑用的隐藏控件
            lblSize = Lbl("", 0, 0, 0, 0, 10f, 2);
            lblSize.Visible = false;
            homePage.Controls.Add(lblSize);
            lblProjTitle = Lbl("", 0, 0, 1, 1, 10f, 1);
            lblProjTitle.Visible = false;
            homePage.Controls.Add(lblProjTitle);
            lblProjSub = Lbl("", 0, 0, 1, 1, 10f, 2);
            lblProjSub.Visible = false;
            homePage.Controls.Add(lblProjSub);
            lblTplName = Lbl("", 0, 0, 1, 1, 10f, 2);
            lblTplName.Visible = false;
            homePage.Controls.Add(lblTplName);
            picIcon = new UiIconBox();
            picIcon.SetBounds(0, 0, 1, 1);
            picIcon.Visible = false;
            homePage.Controls.Add(picIcon);
        }
        // ---------------------------------------------------------------- 项目管理

        private void BuildManage()
        {
            segManage = new UiSegmented();
            segManage.Items = new string[] { "项目", "历史记录" };
            segManage.SetBounds(ContentX, 56, 220, 38);
            segManage.SelectedChanged += delegate { ShowManagePane(segManage.Selected); };
            managePage.Controls.Add(segManage);

            projectPane = new UiPage();
            projectPane.SetBounds(0, 0, W, H);
            managePage.Controls.Add(projectPane);

            historyPane = new UiPage();
            historyPane.SetBounds(0, 0, W, H);
            historyPane.Visible = false;
            managePage.Controls.Add(historyPane);

            // 项目面板
            UiCard listCard = Card("项目列表", "双击或单击选中，右侧可保存 / 删除", ContentX, 110, 660, 718, projectPane);
            plist = new UiProjectList();
            plist.SetBounds(16, 44, 628, 654);
            plist.SelectionChanged += delegate { SelectProject(); };
            plist.DeleteRequested += delegate { DeleteCurrentProject(); };
            listCard.Controls.Add(plist);

            UiCard opsCard = Card("项目操作", "项目配置自动保存，可单独导出备份", 920, 110, 344, 718, projectPane);
            btnNew = Btn("＋ 新建项目", 18, 52, 308, 40, true, false, opsCard);
            btnNew.Click += delegate { NewProject(); };
            btnImport = Btn("导入备份", 18, 100, 150, 36, false, false, opsCard);
            btnImport.Click += delegate { ImportBackup(); };
            btnExport = Btn("导出备份", 176, 100, 150, 36, false, false, opsCard);
            btnExport.Click += delegate { ExportBackup(); };
            btnSave = Btn("保存项目", 18, 144, 150, 36, false, false, opsCard);
            btnSave.Click += delegate { SaveCurrent(); Log("已保存项目 " + (current == null ? "" : current.Name)); };
            btnDelete = Btn("删除项目", 176, 144, 150, 36, false, true, opsCard);
            btnDelete.Glyph = "trash";
            btnDelete.Click += delegate { DeleteCurrentProject(); };

            lblManageTitle = Lbl("还没有项目", 18, 204, 308, 30, 15f, 1);
            opsCard.Controls.Add(lblManageTitle);
            lblManageSub = Lbl("点击上方「新建项目」开始", 18, 236, 308, 116, 10.5f, 2);
            lblManageSub.Multiline = true;
            opsCard.Controls.Add(lblManageSub);

            // 历史面板
            UiCard histCard = Card("历史记录", "每次成功生成都会记录在这里", ContentX, 110, 1020, 452, historyPane);
            histList = new UiHistoryList();
            histList.SetBounds(16, 44, 988, 392);
            histList.SelectionChanged += delegate { ShowHistoryDetail(); };
            histList.OpenFileRequested += delegate { OpenHistoryFile(); };
            histList.OpenFolderRequested += delegate { OpenHistoryFolder(); };
            histList.DeleteRequested += delegate { DeleteHistory(); };
            histCard.Controls.Add(histList);

            UiCard detailCard = Card("记录详情", "生成的安装包与本机文件位置", ContentX, 576, 1020, 252, historyPane);
            lblHistName = Lbl("未选择记录", 18, 46, 600, 28, 14f, 1);
            detailCard.Controls.Add(lblHistName);
            lblHistTime = Lbl("", 18, 78, 620, 18, 10f, 2);
            detailCard.Controls.Add(lblHistTime);
            lblHistPath = Lbl("", 18, 104, 960, 18, 10f, 2);
            detailCard.Controls.Add(lblHistPath);
            lblHistSource = Lbl("", 18, 126, 960, 18, 10f, 2);
            detailCard.Controls.Add(lblHistSource);
            lblHistExe = Lbl("", 18, 148, 620, 18, 10f, 2);
            detailCard.Controls.Add(lblHistExe);
            lblHistId = Lbl("", 18, 170, 620, 18, 10f, 2);
            detailCard.Controls.Add(lblHistId);
            lblHistMeta = Lbl("", 660, 46, 340, 22, 10.5f, 2);
            lblHistMeta.Align = StringAlignment.Far;
            detailCard.Controls.Add(lblHistMeta);

            btnHistOpen = Btn("打开安装包", 660, 196, 110, 36, false, false, detailCard);
            btnHistOpen.Glyph = "file";
            btnHistOpen.Click += delegate { OpenHistoryFile(); };
            btnHistFolder = Btn("打开目录", 780, 196, 100, 36, false, false, detailCard);
            btnHistFolder.Glyph = "folderopen";
            btnHistFolder.Click += delegate { OpenHistoryFolder(); };
            btnHistDelete = Btn("删除记录", 890, 196, 100, 36, false, true, detailCard);
            btnHistDelete.Glyph = "trash";
            btnHistDelete.Click += delegate { DeleteHistory(); };

            ShowManagePane(0);
        }

        private void ShowManagePane(int index)
        {
            projectPane.Visible = index == 0;
            historyPane.Visible = index == 1;
            if (index == 1) RefreshHistoryUi();
        }

        // ---------------------------------------------------------------- 模板中心

        private void BuildTemplates()
        {
            UiCard gridCard = Card("全部模板", "10 套排版与配色，点一下即时切换", ContentX, 56, 660, 772, templatePage);
            tilesBig = new UiTiles();
            tilesBig.Columns = 4;
            tilesBig.Rows = 3;
            tilesBig.TileHeight = 148;
            tilesBig.SetBounds(16, 56, 628, 468);
            tilesBig.Picked += delegate
            {
                if (current == null) return;
                current.Template = tilesBig.Selected;
                tiles.Selected = tilesBig.Selected;
                RefreshPreview();
                RefreshTiles();
                MarkDirty();
            };
            gridCard.Controls.Add(tilesBig);

            lblBigName = Lbl("选择任意模板即可套用到当前项目", 16, 536, 628, 24, 11f, 2);
            gridCard.Controls.Add(lblBigName);

            UiCard pv = Card("模板预览", "首屏效果与安装包内完全一致", 920, 56, 344, 464, templatePage);
            previewBig = new UiCanvas();
            previewBig.SetBounds(16, 52, 312, 392);
            previewBig.Paint += delegate(object s, PaintEventArgs e) { DrawPreviewBig(e.Graphics, ((Control)s).ClientRectangle); };
            pv.Controls.Add(previewBig);

            UiCard tip = Card("使用建议", "", 920, 536, 344, 292, templatePage);
            UiLabel t = Lbl("浅色模板适合办公类软件，深色模板更适合影音与工具类软件。\r\n\r\n模板会决定安装向导的配色、排版和按钮形态，选定后可在首页与生成结果中保持一致。", 18, 48, 308, 150, 10.5f, 2);
            t.Multiline = true;
            tip.Controls.Add(t);
            UiButton go = Btn("回到首页制作", 18, 196, 150, 36, true, false, tip);
            go.Click += delegate { ShowPage(0); };
            tip.Controls.Add(go);
        }

        // ---------------------------------------------------------------- 设置中心

        private void BuildSettings()
        {
            UiCard general = Card("常规设置", "随软件启动行为", ContentX, 56, 660, 236, settingsPage);
            chkTrayClose = new UiToggle();
            chkTrayClose.Text = "关闭窗口后隐藏到托盘";
            chkTrayClose.SetBounds(18, 46, 620, 34);
            chkTrayClose.CheckedChanged += delegate
            {
                settings.HideToTray = chkTrayClose.Checked;
                settings.Save();
            };
            general.Controls.Add(chkTrayClose);

            chkAutoStart = new UiToggle();
            chkAutoStart.Text = "开机自动启动";
            chkAutoStart.SetBounds(18, 88, 620, 34);
            chkAutoStart.CheckedChanged += delegate
            {
                settings.AutoStart = chkAutoStart.Checked;
                settings.Save();
                AppSettings.SetAutoStart(chkAutoStart.Checked);
            };
            general.Controls.Add(chkAutoStart);

            general.Controls.Add(Lbl("关闭窗口时若开启隐藏到托盘，程序会留在右下角托盘继续可用；右键托盘图标可退出。", 18, 136, 620, 40, 10f, 2));

            UiCard theme = Card("外观主题", "默认浅色，可切换为深色", ContentX, 306, 660, 150, settingsPage);
            segTheme = new UiSegmented();
            segTheme.Items = new string[] { "浅色", "深色" };
            segTheme.SetBounds(18, 52, 240, 40);
            segTheme.SelectedChanged += delegate { ApplyTheme(segTheme.Selected == 1); };
            theme.Controls.Add(segTheme);
            theme.Controls.Add(Lbl("主题会立即生效，并记住你的选择。", 18, 104, 500, 24, 10f, 2));

            UiCard dataCard = Card("数据与缓存", "项目、历史记录与设置都保存在用户目录", 920, 56, 344, 400, settingsPage);
            dataCard.Controls.Add(Lbl(ProjectStore.Dir, 18, 50, 308, 60, 9.5f, 2));
            UiButton openDir = Btn("打开数据目录", 18, 120, 140, 36, false, false, dataCard);
            openDir.Click += delegate
            {
                try { Process.Start("explorer.exe", "\"" + ProjectStore.Dir + "\""); } catch { }
            };
            dataCard.Controls.Add(openDir);

            UiButton clearHist = Btn("清空历史记录", 18, 166, 140, 36, false, true, dataCard);
            clearHist.Glyph = "trash";
            clearHist.Click += delegate
            {
                if (!Msg.Confirm(this, "确定清空全部历史记录吗？\r\n仅删除记录，不会删除已生成的安装包。", "清空历史", "清空")) return;
                history.Clear();
                HistoryStore.Save(history);
                RefreshHistoryUi();
                UpdateStats();
            };
            dataCard.Controls.Add(clearHist);

            lblVersionSetting = Lbl("安装向导制作器 v1.0.1", 920, 480, 344, 24, 10.5f, 2);
            settingsPage.Controls.Add(lblVersionSetting);
        }

        private void BuildAbout()
        {
            UiCard card = Card("", "", ContentX, 56, ContentW, 772, aboutPage);
            aboutArt = new UiCanvas();
            aboutArt.SetBounds(0, 0, ContentW, 772);
            aboutArt.Paint += delegate(object s, PaintEventArgs e) { DrawAbout(e.Graphics, ((Control)s).ClientRectangle); };
            card.Controls.Add(aboutArt);
            aboutArt.SendToBack();

            UiButton close = Btn("返回首页", 18, 700, 140, 38, true, false, card);
            close.BringToFront();
            close.Click += delegate { ShowPage(0); };
        }

        // ---------------------------------------------------------------- 绘制

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, W, H), Pal.Bg, Pal.IsDark ? Color.FromArgb(9, 14, 24) : Color.FromArgb(235, 241, 251), 60f))
                g.FillRectangle(b, 0, 0, W, H);

            // 顶部栏
            Dr.Fill(g, new RectangleF(0, 0, W, 52), 0, Pal.Chrome);
            Dr.Fill(g, new RectangleF(0, 51, W, 1), 0, Pal.IsDark ? Color.FromArgb(30, 41, 60) : Color.FromArgb(226, 234, 245));
            if (logoImage != null)
                g.DrawImage(logoImage, new RectangleF(20, 12, 28, 28));
            Dr.Txt(g, "安装向导制作器", 13f, FontStyle.Bold, Pal.Text, new RectangleF(54, 0, 400, 52), StringAlignment.Near, StringAlignment.Center);

            // 侧栏卡片
            RectangleF side = new RectangleF(16, 56, 212, 768);
            using (LinearGradientBrush b = new LinearGradientBrush(side, Pal.SideTop, Pal.SideBottom, 90f))
                g.FillPath(b, Dr.Round(side, 18));
            Dr.Stroke(g, side, 18, Pal.IsDark ? Color.FromArgb(34, 46, 68) : Color.FromArgb(228, 236, 248), 1f);

            if (logoImage != null)
                g.DrawImage(logoImage, new RectangleF(86, 86, 72, 72));
            Dr.Txt(g, "安装向导制作器", 14f, FontStyle.Bold, Pal.SideText, new RectangleF(16, 152, 212, 26), StringAlignment.Center, StringAlignment.Near);
            Dr.Txt(g, "轻松制作专业的安装向导", 9.5f, FontStyle.Regular, Pal.Sub, new RectangleF(16, 178, 212, 20), StringAlignment.Center, StringAlignment.Near);

            Dr.Txt(g, "v1.0.1  ·  UYOU", 9f, FontStyle.Regular, Pal.Faint, new RectangleF(16, 792, 212, 20), StringAlignment.Center, StringAlignment.Near);
        }

        private void DrawAbout(Graphics g, Rectangle area)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (logoImage != null) g.DrawImage(logoImage, new RectangleF(56, 74, 110, 110));
            Dr.Txt(g, "安装向导制作器", 26f, FontStyle.Bold, Pal.Text, new RectangleF(190, 92, 560, 40), StringAlignment.Near, StringAlignment.Near);
            Dr.Txt(g, "v1.0.1  ·  SETUP STUDIO", 11f, FontStyle.Regular, Pal.Sub, new RectangleF(190, 134, 500, 22), StringAlignment.Near, StringAlignment.Near);

            string intro = "一个面向 Windows 软件的安装包制作工具：选择软件目录即可自动识别全部 exe，生成单文件、免运行环境的安装向导程序。";
            Dr.TxtWrap(g, intro, 11.5f, FontStyle.Regular, Pal.Sub, new RectangleF(190, 166, 700, 56));

            string[] feats = new string[]
            {
                "单文件安装包：内置安装引擎，目标电脑无需 .NET 或任何运行环境",
                "自动取图标：使用所选启动程序的 exe 图标作为安装向导图标",
                "10 套模板：浅色 / 深色 / 卡片 / 侧栏等多种排版任意切换",
                "覆盖安装：自动识别本机已安装版本，多路径时交给用户选择并记住",
                "安装选项：桌面与开始菜单快捷方式、完成后启动、可修改安装位置",
                "项目与历史：项目可备份导出，每次生成都会留下记录与文件位置"
            };
            float y = 250;
            for (int i = 0; i < feats.Length; i++)
            {
                Dr.Fill(g, new RectangleF(56, y + 7, 7, 7), 3.5f, Pal.Accent);
                Dr.Txt(g, feats[i], 10.5f, FontStyle.Regular, Pal.Text, new RectangleF(74, y, 820, 24), StringAlignment.Near, StringAlignment.Near);
                y += 34;
            }

            Dr.Fill(g, new RectangleF(56, 470, 944, 1), 0, Pal.Border);
            Dr.Txt(g, "技术说明", 12f, FontStyle.Bold, Pal.Text, new RectangleF(56, 486, 300, 22), StringAlignment.Near, StringAlignment.Near);
            Dr.TxtWrap(g, "制作器与安装引擎均使用系统自带组件构建，输出为单文件 EXE：安装引擎、配置与压缩数据（zip 载荷）拼接在同一个文件中，运行时解压到临时目录再写入目标位置，卸载通过注册表登记的标准卸载项完成。",
                10.5f, FontStyle.Regular, Pal.Sub, new RectangleF(56, 512, 900, 60));

            Dr.Txt(g, "© 2026 优幕 · 本工具为本地离线软件，不上传任何项目数据", 9.5f, FontStyle.Regular, Pal.Faint,
                new RectangleF(56, 640, 900, 22), StringAlignment.Near, StringAlignment.Near);
        }

        // ---------------------------------------------------------------- 页面切换

        private void ShowPage(int index)
        {
            if (index == 5) { index = 1; segManage.Selected = 1; }
            homePage.Visible = index == 0;
            managePage.Visible = index == 1;
            templatePage.Visible = index == 2;
            settingsPage.Visible = index == 3;
            aboutPage.Visible = index == 4;

            navHome.Selected = index == 0;
            navProjects.Selected = index == 1;
            navTemplates.Selected = index == 2;
            navSettings.Selected = index == 3;
            navAbout.Selected = index == 4;

            if (index == 2) RefreshTiles();
            if (index == 1) { plist.Invalidate(); }
            if (index == 3) SyncSettingsUi();
            Invalidate();
        }

        private void SyncSettingsUi()
        {
            loading = true;
            chkTrayClose.Checked = settings.HideToTray;
            chkAutoStart.Checked = AppSettings.IsAutoStart();
            segTheme.Selected = settings.DarkTheme ? 1 : 0;
            loading = false;
        }

        private void ApplyTheme(bool dark)
        {
            if (loading) return;
            settings.DarkTheme = dark;
            settings.Save();
            Pal.Apply(dark);
            BackColor = Pal.Bg;
            RecolorTree(this);
            Invalidate(true);
            foreach (Control c in Controls) c.Invalidate(true);
            RefreshPreview();
        }

        private void RecolorTree(Control root)
        {
            foreach (Control c in root.Controls)
            {
                UiField f = c as UiField;
                if (f != null) f.RefreshTheme();
                if (c.HasChildren) RecolorTree(c);
            }
        }

        // ---------------------------------------------------------------- 控件工厂

        private UiCard Card(string title, string sub, int x, int y, int w, int h, Control parent)
        {
            UiCard c = new UiCard();
            c.Title = title;
            c.Sub = sub;
            c.SetBounds(x, y, w, h);
            parent.Controls.Add(c);
            return c;
        }

        private UiLabel Lbl(string text, int x, int y, int w, int h, float size, int role)
        {
            UiLabel l = new UiLabel();
            l.Text = text;
            l.FontSize = size;
            l.FontStyleValue = role == 1 ? FontStyle.Bold : FontStyle.Regular;
            l.Role = role;
            l.SetBounds(x, y, w, h);
            return l;
        }

        private UiField Field(int x, int y, int w, int h, string placeholder)
        {
            UiField f = new UiField();
            f.Placeholder = placeholder;
            f.SetBounds(x, y, w, h);
            return f;
        }

        private UiButton Btn(string text, int x, int y, int w, int h, bool primary, bool danger, Control parent)
        {
            UiButton b = new UiButton();
            b.Text = text;
            b.Primary = primary;
            b.Danger = danger;
            b.SetBounds(x, y, w, h);
            parent.Controls.Add(b);
            return b;
        }

        private UiToggle Toggle(string text, int x, int y)
        {
            UiToggle t = new UiToggle();
            t.Text = text;
            t.SetBounds(x, y, 280, 32);
            return t;
        }

        private UiStat Stat(string caption, string value, string glyph, Color tint, Color icon)
        {
            UiStat s = new UiStat();
            s.Caption = caption;
            s.Value = value;
            s.GlyphName = glyph;
            s.Tint = tint;
            s.IconColor = icon;
            return s;
        }

        // ---------------------------------------------------------------- 项目

        private void LoadProjects()
        {
            projects = ProjectStore.LoadAll();
            plist.SetItems(projects);
            current = projects.Count > 0 ? projects[0] : null;
            UpdateUiFromProject();
            UpdateStats();
        }

        private void SelectProject()
        {
            Project p = plist.SelectedProject;
            if (p == null || p == current) return;
            SaveCurrent();
            current = p;
            UpdateUiFromProject();
        }

        private void UpdateUiFromProject()
        {
            loading = true;
            if (current == null)
            {
                txtName.Value = ""; txtVersion.Value = ""; txtPublisher.Value = "";
                txtSource.Value = ""; txtOut.Value = ""; cbExe.Clear(); picIcon.IconImage = null;
                lblSize.Text = "未选择程序目录";
                lblProjTitle.Text = "还没有项目";
                lblProjSub.Text = "";
                lblManageTitle.Text = "还没有项目";
                lblManageSub.Text = "点击上方「新建项目」开始";
                progress.Percent = 0;
                RefreshPreview();
                loading = false;
                return;
            }
            txtName.Value = current.Name;
            txtVersion.Value = current.Version;
            txtPublisher.Value = current.Publisher;
            txtSource.Value = current.SourceDir;
            txtOut.Value = current.OutDir;
            chkAllowDir.Checked = current.AllowChangeDir;
            chkDesktop.Checked = current.DesktopShortcut;
            chkMenu.Checked = current.MenuShortcut;
            chkAutoLaunch.Checked = current.AutoLaunch;
            chkAutoOverwrite.Checked = current.AutoOverwrite;

            cbExe.Items.Clear();
            if (Directory.Exists(current.SourceDir))
            {
                foreach (string rel in EnumerateExes(current.SourceDir)) cbExe.Items.Add(rel);
                if (current.ExeRel.Length > 0 && cbExe.Items.Contains(current.ExeRel)) cbExe.SelectedItem = current.ExeRel;
                else if (cbExe.Items.Count > 0) cbExe.SelectedIndex = 0;
            }
            UpdateIcon();
            UpdateSize();
            RefreshTiles();
            RefreshPreview();

            Theme t = Theme.All()[Math.Max(0, Math.Min(9, current.Template))];
            lblTplName.Text = t.Name + " · " + t.Desc;
            lblBigName.Text = (current.Template + 1) + " 号模板  ·  " + t.Name + "  ·  " + t.Desc;
            lblProjTitle.Text = string.IsNullOrEmpty(current.Name) ? "未命名项目" : current.Name;
            lblProjSub.Text = "v" + current.Version + " · " + (current.Template + 1) + " 号模板「" + t.Name + "」 · "
                + (current.Size > 0 ? Orca.SizeText(current.Size) : "尚未选择程序目录");

            lblManageTitle.Text = string.IsNullOrEmpty(current.Name) ? "未命名项目" : current.Name;
            lblManageSub.Text = "版本号：" + current.Version + "\r\n模板：" + (current.Template + 1) + " 号 · " + t.Name
                + "\r\n程序目录：" + (current.SourceDir.Length == 0 ? "未选择" : current.SourceDir)
                + "\r\n启动程序：" + (current.ExeRel.Length == 0 ? "未选择" : current.ExeRel)
                + "\r\n体积：" + (current.Size > 0 ? Orca.SizeText(current.Size) : "未知");
            loading = false;
        }

        private void OnFieldChanged()
        {
            if (loading || current == null) return;
            current.Name = txtName.Value.Trim();
            current.Version = txtVersion.Value.Trim();
            current.Publisher = txtPublisher.Value.Trim();
            current.AllowChangeDir = chkAllowDir.Checked;
            current.DesktopShortcut = chkDesktop.Checked;
            current.MenuShortcut = chkMenu.Checked;
            current.AutoLaunch = chkAutoLaunch.Checked;
            current.AutoOverwrite = chkAutoOverwrite.Checked;

            Theme t = Theme.All()[Math.Max(0, Math.Min(9, current.Template))];
            lblProjTitle.Text = string.IsNullOrEmpty(current.Name) ? "未命名项目" : current.Name;
            lblProjSub.Text = "v" + current.Version + " · " + (current.Template + 1) + " 号模板「" + t.Name + "」 · "
                + (current.Size > 0 ? Orca.SizeText(current.Size) : "尚未选择程序目录");
            lblManageTitle.Text = lblProjTitle.Text;
            lblManageSub.Text = "版本号：" + current.Version + "\r\n模板：" + (current.Template + 1) + " 号 · " + t.Name
                + "\r\n程序目录：" + (current.SourceDir.Length == 0 ? "未选择" : current.SourceDir)
                + "\r\n启动程序：" + (current.ExeRel.Length == 0 ? "未选择" : current.ExeRel)
                + "\r\n体积：" + (current.Size > 0 ? Orca.SizeText(current.Size) : "未知");
            RefreshPreview();
            plist.Invalidate();
            MarkDirty();
        }

        private void MarkDirty()
        {
            if (current == null) return;
            try { ProjectStore.Save(current); } catch { }
        }

        private void SaveCurrent()
        {
            if (current == null) return;
            try { ProjectStore.Save(current); } catch { }
        }

        private void NewProject()
        {
            using (PromptDialog dlg = new PromptDialog("新建项目", "软件名称（同时作为安装目录名）", "我的软件"))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string name = dlg.Value;
                if (name.Length == 0) return;
                if (projects.Exists(delegate(Project x) { return string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase); }))
                {
                    Msg.Info(this, "已存在同名项目", "提示");
                    return;
                }
                Project p = new Project();
                p.Name = name;
                p.FilePath = Path.Combine(ProjectStore.Dir, ProjectStore.SafeName(name) + ".json");
                p.OutDir = ProjectStore.DefaultOutDir;
                projects.Add(p);
                ProjectStore.Save(p);
                plist.SetItems(projects);
                plist.SelectedIndex = projects.Count - 1;
                current = p;
                UpdateUiFromProject();
                UpdateStats();
                Log("已创建项目：" + name);
                ShowPage(1);
                BrowseSource();
            }
        }

        private void BrowseSource()
        {
            if (current == null) { Msg.Info(this, "请先新建或选择项目", "提示"); return; }
            using (PickerDialog dlg = new PickerDialog(PickerDialog.Mode.Folder, "选择要打包的软件目录",
                Directory.Exists(current.SourceDir) ? current.SourceDir : ProjectStore.DefaultOutDir, null, null))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                current.SourceDir = dlg.SelectedPath;
                txtSource.Value = dlg.SelectedPath;
                if (current.OutDir.Length == 0) { current.OutDir = ProjectStore.DefaultOutDir; txtOut.Value = current.OutDir; }
                ScanExes();
                UpdateSize();
                MarkDirty();
                Log("程序目录：" + dlg.SelectedPath);
            }
        }

        private void ScanExes()
        {
            if (current == null || !Directory.Exists(current.SourceDir)) return;
            cbExe.Items.Clear();
            foreach (string rel in EnumerateExes(current.SourceDir)) cbExe.Items.Add(rel);
            if (cbExe.Items.Count > 0) cbExe.SelectedIndex = 0;
            else
            {
                Msg.Info(this, "该目录下没有找到 exe 文件", "提示");
                return;
            }
            UpdateSize();
            UpdateUiFromProject();
        }

        private void OnExeChanged()
        {
            if (loading || current == null) return;
            if (cbExe.SelectedItem == null) return;
            current.ExeRel = cbExe.SelectedItem.ToString();
            UpdateIcon();
            MarkDirty();
            RefreshPreview();
        }

        private void UpdateIcon()
        {
            picIcon.IconImage = null;
            if (current == null || current.SourceDir.Length == 0 || current.ExeRel.Length == 0) return;
            string exe = Path.Combine(current.SourceDir, current.ExeRel);
            if (!File.Exists(exe)) return;
            string ico = Path.Combine(ProjectStore.Dir, ProjectStore.SafeName(current.Name) + ".ico");
            string saved = IconTool.ExtractTo(exe, ico);
            if (saved.Length > 0)
            {
                current.IconPath = saved;
                try
                {
                    using (FileStream fs = new FileStream(saved, FileMode.Open, FileAccess.Read))
                    {
                        Icon ic = new Icon(fs, new Size(32, 32));
                        picIcon.IconImage = ic.ToBitmap();
                    }
                }
                catch { }
            }
        }

        private void UpdateSize()
        {
            if (current == null || !Directory.Exists(current.SourceDir)) { lblSize.Text = "未选择程序目录"; return; }
            long total = 0;
            int files = 0;
            try
            {
                foreach (string f in Directory.GetFiles(current.SourceDir, "*", SearchOption.AllDirectories))
                {
                    total += new FileInfo(f).Length;
                    files++;
                }
            }
            catch { }
            current.Size = total;
            lblSize.Text = files + " 个文件 · " + Orca.SizeText(total);
            lblManageSub.Text = "版本号：" + current.Version + "\r\n程序目录：" + current.SourceDir
                + "\r\n启动程序：" + current.ExeRel + "\r\n体积：" + Orca.SizeText(total);
            UpdateStats();
        }

        private static List<string> EnumerateExes(string dir)
        {
            List<string> list = new List<string>();
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*.exe", SearchOption.AllDirectories))
                    list.Add(f.Substring(dir.Length).TrimStart('\\'));
            }
            catch { }
            list.Sort(delegate(string a, string b)
            {
                int da = a.Split('\\').Length, db = b.Split('\\').Length;
                if (da != db) return da.CompareTo(db);
                long la = 0, lb = 0;
                try { la = new FileInfo(Path.Combine(dir, a)).Length; } catch { }
                try { lb = new FileInfo(Path.Combine(dir, b)).Length; } catch { }
                return lb.CompareTo(la);
            });
            return list;
        }

        private void PickOutDir()
        {
            if (current == null) return;
            using (PickerDialog dlg = new PickerDialog(PickerDialog.Mode.Folder, "选择安装包输出目录",
                Directory.Exists(current.OutDir) ? current.OutDir : ProjectStore.DefaultOutDir, null, null))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                current.OutDir = dlg.SelectedPath;
                txtOut.Value = dlg.SelectedPath;
                OnFieldChanged();
                MarkDirty();
            }
        }

        private void RefreshTiles()
        {
            if (current == null) return;
            tiles.Selected = current.Template;
            tilesBig.Selected = current.Template;
            Theme t = Theme.All()[Math.Max(0, Math.Min(9, current.Template))];
            lblTplName.Text = t.Name + " · " + t.Desc;
            lblBigName.Text = (current.Template + 1) + " 号模板  ·  " + t.Name + "  ·  " + t.Desc;
        }

        // ---------------------------------------------------------------- 预览

        private void RefreshPreview()
        {
            if (preview != null) preview.Invalidate();
            if (previewBig != null) previewBig.Invalidate();
        }

        private void DrawPreview(Graphics g, Rectangle area)
        {
            DrawWizard(g, area);
        }

        private void DrawPreviewBig(Graphics g, Rectangle area)
        {
            DrawWizard(g, area);
        }

        private void DrawWizard(Graphics g, Rectangle area)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Pal.IsDark ? Color.FromArgb(13, 20, 33) : Color.FromArgb(232, 237, 244));

            Project p = current;
            WizardModel m = new WizardModel();
            if (p != null)
            {
                m.AppName = string.IsNullOrEmpty(p.Name) ? "我的软件" : p.Name;
                m.Version = string.IsNullOrEmpty(p.Version) ? "1.0.0" : p.Version;
                m.AllowChangeDir = p.AllowChangeDir;
                m.DesktopEnabled = p.DesktopShortcut;
                m.MenuEnabled = p.MenuShortcut;
                m.AutoLaunch = p.AutoLaunch;
                string dirName = string.IsNullOrEmpty(p.Name) ? "我的软件" : p.Name;
                m.Dir = @"D:\APP\" + dirName;
                m.DesktopChecked = true;
                m.MenuChecked = true;
                if (p.AutoOverwrite)
                {
                    m.DetectedTitles.Add(m.AppName + "  v" + m.Version);
                    m.DetectedSubs.Add(m.Dir);
                    m.SelectedDetected = 0;
                }
            }

            Theme t = Theme.All()[p == null ? 0 : Math.Max(0, Math.Min(9, p.Template))];
            float scale = Math.Min((float)area.Width / WizardPaint.LogicalW, (float)area.Height / WizardPaint.LogicalH);
            float ox = (area.Width - WizardPaint.LogicalW * scale) / 2f;
            float oy = (area.Height - WizardPaint.LogicalH * scale) / 2f;

            g.TranslateTransform(ox, oy);
            g.ScaleTransform(scale, scale);
            using (GraphicsPath path = WizardPaint.Rounded(new RectangleF(-6, -6, WizardPaint.LogicalW + 12, WizardPaint.LogicalH + 12), 22))
            using (SolidBrush sh = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                g.FillPath(sh, path);
            WizardPaint.Render(g, new Size(WizardPaint.LogicalW, WizardPaint.LogicalH), t, m);
            g.ResetTransform();
        }

        // ---------------------------------------------------------------- 生成

        private void StartBuild()
        {
            if (current == null) { Msg.Info(this, "请先新建项目", "提示"); return; }
            if (!Directory.Exists(current.SourceDir)) { Msg.Info(this, "请选择软件目录", "提示"); return; }
            if (string.IsNullOrEmpty(current.ExeRel) || cbExe.SelectedItem == null)
            {
                Msg.Info(this, "请选择安装后启动的 exe", "提示");
                return;
            }
            if (string.IsNullOrEmpty(current.Name) || string.IsNullOrEmpty(current.Version))
            {
                Msg.Info(this, "软件名称与版本号不能为空", "提示");
                return;
            }

            Project p = current;
            p.ExeRel = cbExe.SelectedItem.ToString();
            p.Size = 0;
            try
            {
                foreach (string f in Directory.GetFiles(p.SourceDir, "*", SearchOption.AllDirectories))
                    p.Size += new FileInfo(f).Length;
            }
            catch { }
            SaveCurrent();

            btnBuild.Enabled = false;
            progress.Percent = 0;
            SetStatus("准备中…");
            log.Clear();
            Log("开始生成：" + p.Name + " v" + p.Version);

            Thread worker = new Thread(delegate()
            {
                try
                {
                    string output = Orca.Build(p, delegate(int pct, string msg) { SetProgress(pct, msg); });
                    BeginInvoke(new Action(delegate()
                    {
                        progress.Percent = 100;
                        btnBuild.Enabled = true;
                        SetStatus("生成完成");
                        Log("✔ 安装包：" + output + "  (" + Orca.SizeText(new FileInfo(output).Length) + ")");

                        HistoryEntry he = new HistoryEntry();
                        he.Name = p.Name;
                        he.Version = p.Version;
                        he.Path = output;
                        he.SourceDir = p.SourceDir;
                        he.ExeRel = p.ExeRel;
                        he.AppId = p.AppId;
                        he.IconPath = p.IconPath;
                        he.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                        he.Template = p.Template;
                        he.Size = new FileInfo(output).Length;
                        HistoryStore.Add(he);
                        history.Insert(0, he);
                        RefreshHistoryUi();
                        UpdateStats();

                        if (Msg.Confirm(this, "安装包已生成：\r\n" + output + "\r\n\r\n是否打开所在目录？", "完成", "打开目录"))
                            Process.Start("explorer.exe", "/select,\"" + output + "\"");
                    }));
                }
                catch (Exception ex)
                {
                    BeginInvoke(new Action(delegate()
                    {
                        progress.Percent = 0;
                        btnBuild.Enabled = true;
                        SetStatus("生成失败");
                        Log("✘ " + ex.Message);
                        Msg.Info(this, "生成失败：" + ex.Message, "错误");
                    }));
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private void SetProgress(int percent, string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action<int, string>(SetProgress), percent, text); return; }
            progress.Percent = percent;
            if (!string.IsNullOrEmpty(text))
            {
                SetStatus(text);
                Log(text);
            }
        }

        // ---------------------------------------------------------------- 历史

        private void LoadHistory()
        {
            history = HistoryStore.LoadAll();
            RefreshHistoryUi();
        }

        private void RefreshHistoryUi()
        {
            List<string> t = new List<string>();
            List<string> s = new List<string>();
            List<string> f = new List<string>();
            foreach (HistoryEntry e in history)
            {
                t.Add(e.Name + "  v" + e.Version);
                s.Add(e.Time + "  ·  " + (e.Size > 0 ? Orca.SizeText(e.Size) : "未知体积") + "  ·  " + (e.Template + 1) + " 号模板");
                f.Add(e.Path);
            }
            histList.SetItems(t, s, f);
            ShowHistoryDetail();
            UpdateStats();
        }

        private HistoryEntry CurrentHistory()
        {
            if (history.Count == 0) return null;
            int i = histList.SelectedIndex;
            if (i < 0 || i >= history.Count) i = 0;
            return history[i];
        }

        private void ShowHistoryDetail()
        {
            HistoryEntry e = CurrentHistory();
            if (e == null)
            {
                lblHistName.Text = "还没有生成记录";
                lblHistMeta.Text = "";
                lblHistTime.Text = "";
                lblHistPath.Text = "";
                lblHistSource.Text = "";
                lblHistExe.Text = "";
                lblHistId.Text = "";
                return;
            }
            lblHistName.Text = e.Name + "  v" + e.Version;
            lblHistMeta.Text = e.Time + "   ·   " + (e.Size > 0 ? Orca.SizeText(e.Size) : "");
            lblHistPath.Text = "安装包：" + e.Path + (File.Exists(e.Path) ? "" : "（文件已被移动或删除）");
            lblHistSource.Text = "程序目录：" + e.SourceDir;
            lblHistExe.Text = "启动程序：" + e.ExeRel + "   ·   模板：" + (e.Template + 1) + " 号";
            lblHistId.Text = "应用 ID：" + e.AppId;
        }

        private void OpenHistoryFile()
        {
            HistoryEntry e = CurrentHistory();
            if (e == null) return;
            if (!File.Exists(e.Path)) { Msg.Info(this, "安装包文件已不存在：\r\n" + e.Path, "提示"); return; }
            try { Process.Start(e.Path); } catch { }
        }

        private void OpenHistoryFolder()
        {
            HistoryEntry e = CurrentHistory();
            if (e == null) return;
            string dir = Path.GetDirectoryName(e.Path);
            if (dir == null || !Directory.Exists(dir)) { Msg.Info(this, "目录不存在：\r\n" + dir, "提示"); return; }
            try { Process.Start("explorer.exe", "/select,\"" + e.Path + "\""); } catch { }
        }

        private void DeleteHistory()
        {
            HistoryEntry e = CurrentHistory();
            if (e == null) { Msg.Info(this, "没有可删除的记录", "提示"); return; }
            if (!Msg.Confirm(this, "删除这条生成记录吗？\r\n（只删除记录，不删除安装包文件）", "删除记录", "删除")) return;
            history.Remove(e);
            HistoryStore.Save(history);
            RefreshHistoryUi();
        }

        private void UpdateStats()
        {
            statProjects.Value = projects.Count + " 个";
            long totalSize = 0;
            foreach (HistoryEntry e in history) totalSize += e.Size;
            statBuilds.Value = history.Count + " 次";
            statSize.Value = totalSize > 0 ? Orca.SizeText(totalSize) : "0 KB";
            statTemplates.Value = "10 套";
        }

        // ---------------------------------------------------------------- 备份

        private void ExportBackup()
        {
            if (current == null) { Msg.Info(this, "请先选择项目", "提示"); return; }
            SaveCurrent();
            using (PickerDialog dlg = new PickerDialog(PickerDialog.Mode.SaveFile, "导出项目备份",
                Directory.Exists(current.OutDir) ? current.OutDir : ProjectStore.DefaultOutDir,
                "*.ymproj", ProjectStore.SafeName(current.Name + "-" + current.Version) + ".ymproj"))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string file = dlg.SelectedPath;
                    if (!file.EndsWith(".ymproj", StringComparison.OrdinalIgnoreCase)) file += ".ymproj";
                    if (File.Exists(file)) File.Delete(file);
                    using (FileStream fs = new FileStream(file, FileMode.Create))
                    using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
                    {
                        ZipArchiveEntry e = zip.CreateEntry("project.json");
                        using (StreamWriter w = new StreamWriter(e.Open(), new UTF8Encoding(false)))
                            w.Write(current.ToJson());
                        if (File.Exists(current.IconPath))
                            zip.CreateEntryFromFile(current.IconPath, "icon.ico");
                        ZipArchiveEntry readme = zip.CreateEntry("说明.txt");
                        using (StreamWriter w = new StreamWriter(readme.Open(), Encoding.UTF8))
                        {
                            w.WriteLine("安装向导制作器 — 项目备份");
                            w.WriteLine("软件：" + current.Name + " v" + current.Version);
                            w.WriteLine("程序目录：" + current.SourceDir);
                            w.WriteLine("启动程序：" + current.ExeRel);
                            w.WriteLine("生成时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            w.WriteLine();
                            w.WriteLine("在制作器中点击「导入备份」即可还原此项目（需重新指定程序目录）。");
                        }
                    }
                    Log("已导出备份：" + file);
                    Msg.Info(this, "备份已导出：\r\n" + file, "完成");
                }
                catch (Exception ex)
                {
                    Msg.Info(this, "导出失败：" + ex.Message, "错误");
                }
            }
        }

        private void ImportBackup()
        {
            using (PickerDialog dlg = new PickerDialog(PickerDialog.Mode.OpenFile, "导入项目备份",
                ProjectStore.DefaultOutDir, "*.ymproj", null))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string cfg = "";
                    string iconTmp = "";
                    using (ZipArchive zip = ZipFile.OpenRead(dlg.SelectedPath))
                    {
                        foreach (ZipArchiveEntry e in zip.Entries)
                        {
                            if (e.FullName.Equals("project.json", StringComparison.OrdinalIgnoreCase))
                                using (StreamReader r = new StreamReader(e.Open(), Encoding.UTF8))
                                    cfg = r.ReadToEnd();
                            else if (e.FullName.Equals("icon.ico", StringComparison.OrdinalIgnoreCase))
                            {
                                iconTmp = Path.Combine(ProjectStore.Dir, "import-" + DateTime.Now.Ticks + ".ico");
                                e.ExtractToFile(iconTmp, true);
                            }
                        }
                    }
                    if (cfg.Length == 0) throw new Exception("备份中缺少 project.json");

                    Project p = Project.FromJson(cfg, "");
                    string safe = ProjectStore.SafeName(p.Name);
                    int index = 1;
                    while (File.Exists(Path.Combine(ProjectStore.Dir, safe + ".json")))
                        safe = ProjectStore.SafeName(p.Name) + "-" + (index++);

                    p.FilePath = Path.Combine(ProjectStore.Dir, safe + ".json");
                    if (iconTmp.Length > 0)
                    {
                        string finalIcon = Path.Combine(ProjectStore.Dir, safe + ".ico");
                        try { File.Copy(iconTmp, finalIcon, true); File.Delete(iconTmp); p.IconPath = finalIcon; } catch { }
                    }
                    if (string.IsNullOrEmpty(p.OutDir)) p.OutDir = ProjectStore.DefaultOutDir;
                    ProjectStore.Save(p);

                    projects.Add(p);
                    plist.SetItems(projects);
                    plist.SelectedIndex = projects.Count - 1;
                    current = p;
                    UpdateUiFromProject();
                    UpdateStats();
                    Log("已导入项目：" + p.Name);
                    Msg.Info(this, "导入成功。请重新选择程序目录后再生成安装包。", "完成");
                }
                catch (Exception ex)
                {
                    Msg.Info(this, "导入失败：" + ex.Message, "错误");
                }
            }
        }

        private void DeleteCurrentProject()
        {
            Project target = current;
            if (target == null) { Msg.Info(this, "当前没有可删除的项目", "提示"); return; }
            if (!Msg.Confirm(this, "确定删除项目「" + target.Name + "」吗？\r\n\r\n只删除项目配置与缓存图标，不会动你的软件文件。", "删除项目", "删除"))
                return;
            try { if (File.Exists(target.FilePath)) File.Delete(target.FilePath); } catch { }
            try
            {
                string ico = Path.Combine(ProjectStore.Dir, ProjectStore.SafeName(target.Name) + ".ico");
                if (File.Exists(ico)) File.Delete(ico);
            }
            catch { }
            projects.Remove(target);
            current = null;
            plist.SetItems(projects);
            if (projects.Count > 0)
            {
                plist.SelectedIndex = 0;
                current = projects[0];
            }
            UpdateUiFromProject();
            UpdateStats();
            Log("已删除项目：" + target.Name);
        }

        // ---------------------------------------------------------------- 托盘

        private void SetupTray()
        {
            tray = new NotifyIcon();
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream("app.ico"))
                    if (s != null) tray.Icon = new Icon(s, new Size(32, 32));
            }
            catch { }
            if (tray.Icon == null) tray.Icon = SystemIcons.Application;
            tray.Text = "安装向导制作器";
            tray.Visible = true;
            tray.DoubleClick += delegate { RestoreFromTray(); };
            tray.MouseUp += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right) ShowTrayMenu();
            };
        }

        private void ShowTrayMenu()
        {
            UiMenu menu = new UiMenu(new string[] { "打开主界面", "新建项目", "退出" },
                new string[] { "home", "plus", "power" });
            Point p = Cursor.Position;
            menu.Location = new Point(p.X - 95, p.Y - menu.Height);
            menu.Show();
            menu.FormClosed += delegate
            {
                int r = menu.Result;
                menu.Dispose();
                if (r == 0) RestoreFromTray();
                else if (r == 1) { RestoreFromTray(); NewProject(); }
                else if (r == 2) { exiting = true; Close(); }
            };
        }

        private void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveCurrent();
            if (!exiting && settings != null && settings.HideToTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                if (tray != null && !trayTipShown)
                {
                    trayTipShown = true;
                    tray.BalloonTipTitle = "安装向导制作器";
                    tray.BalloonTipText = "程序已最小化到托盘，右键图标可以退出。";
                    tray.ShowBalloonTip(2000);
                }
                return;
            }
            if (tray != null) { tray.Visible = false; tray.Dispose(); tray = null; }
            base.OnFormClosing(e);
        }

        // ---------------------------------------------------------------- 杂项

        private void SetStatus(string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action<string>(SetStatus), text); return; }
            lblStatus.Text = text;
        }

        private void Log(string text)
        {
            if (InvokeRequired) { BeginInvoke(new Action<string>(Log), text); return; }
            log.Add(text);
        }
    }

    // ---------------------------------------------------------------- 首页插画卡

    public sealed class UiHero : Control
    {
        public string Title = "";
        public string Sub = "";
        public Image Image;

        public UiHero()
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
            using (GraphicsPath path = Dr.Round(r, 18))
            {
                g.SetClip(path);
                if (Image != null)
                    g.DrawImage(Image, new RectangleF(0, 0, Width, Height));
                else
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(226, 238, 255), Color.FromArgb(238, 233, 255), 0f))
                        g.FillRectangle(b, r);
                }
                using (LinearGradientBrush ov = new LinearGradientBrush(new RectangleF(0, 0, Width * 0.72f, Height),
                    Color.FromArgb(248, 251, 255), Color.FromArgb(0, 248, 251, 255), 0f))
                    g.FillRectangle(ov, new RectangleF(0, 0, Width * 0.72f, Height));
                if (Pal.IsDark)
                {
                    using (LinearGradientBrush ov = new LinearGradientBrush(r, Color.FromArgb(215, 9, 15, 28), Color.FromArgb(120, 9, 15, 28), 0f))
                        g.FillRectangle(ov, r);
                }
                g.ResetClip();
            }
            Dr.Stroke(g, r, 18, Pal.IsDark ? Color.FromArgb(38, 52, 76) : Color.FromArgb(219, 231, 250), 1f);
            Dr.Txt(g, Title, 26f, FontStyle.Bold, Pal.Text, new RectangleF(32, 22, 520, 40), StringAlignment.Near, StringAlignment.Near);
            Dr.TxtWrap(g, Sub, 11.5f, FontStyle.Regular, Pal.Sub, new RectangleF(34, 66, 460, 46));
        }
    }
}
