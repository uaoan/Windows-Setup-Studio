$ErrorActionPreference='Stop'
$f="D:\Code---Project\安装向导程序\src\builder\AppShell.cs"
$c=Get-Content -LiteralPath $f -Raw -Encoding UTF8
$s=$c.IndexOf('        private void BuildHome()')
$e=$c.IndexOf('        // ---------------------------------------------------------------- 项目管理')
if($s -lt 0 -or $e -lt 0){throw "markers"}

$new=@'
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
            txtSource = Field(92, 130, 200, 34, "选择要打包的文件夹");
            txtSource.ReadOnlyField = true;
            cardQuick.Controls.Add(txtSource);
            btnBrowse = Btn("选择", 300, 130, 72, 34, false, false, cardQuick);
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

            btnBuild = Btn("开始制作", 400, 50, 232, 154, true, false, cardQuick);
            btnBuild.IsHero = true;
            btnBuild.SubText = "一键生成安装程序";
            btnBuild.Glyph = "rocket";
            btnBuild.Click += delegate { StartBuild(); };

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
            txtOut = Field(84, 8, 318, 32, "选择输出目录");
            txtOut.ReadOnlyField = true;
            cardGenerate.Controls.Add(txtOut);
            btnOut = Btn("选择", 412, 8, 84, 32, false, false, cardGenerate);
            btnOut.Glyph = "folder";
            btnOut.Click += delegate { PickOutDir(); };
            cardGenerate.Controls.Add(btnOut);

            UiButton gen = Btn("生成安装向导", 18, 48, 180, 34, true, false, cardGenerate);
            gen.Glyph = "spark";
            gen.Click += delegate { StartBuild(); };
            btnBuild.Click -= delegate { };
            btnBuild = gen;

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

'@
$c=$c.Substring(0,$s)+$new+$c.Substring($e)
[IO.File]::WriteAllText($f,$c,(New-Object Text.UTF8Encoding($false)))
"home rebuilt"