$ErrorActionPreference = 'Stop'
$f = "D:\Code---Project\安装向导程序\src\builder\Builder.cs"
$c = Get-Content -LiteralPath $f -Raw -Encoding UTF8

$startBuild = @'
        private void StartBuild()
        {
            if (current == null) { MessageBox.Show(this, "请先新建项目", "提示"); return; }
            if (!Directory.Exists(current.SourceDir))
            {
                MessageBox.Show(this, "请选择软件目录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(current.ExeRel) || cbExe.SelectedItem == null)
            {
                MessageBox.Show(this, "请选择安装后启动的 exe", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(current.Name) || string.IsNullOrEmpty(current.Version))
            {
                MessageBox.Show(this, "软件名称与版本号不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    string output = BuildProject(p, delegate(int pct, string msg) { SetProgress(pct, msg); });
                    BeginInvoke(new Action(delegate()
                    {
                        progress.Percent = 100;
                        btnBuild.Enabled = true;
                        SetStatus("生成完成");
                        Log("✔ 安装包：" + output + "  (" + SizeText(new FileInfo(output).Length) + ")");
                        if (MessageBox.Show(this, "安装包已生成：\n" + output + "\n\n是否打开所在目录？", "完成",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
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
                        MessageBox.Show(this, "生成失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

'@

$buildProject = @'
        public static string BuildProject(Project p, Action<int, string> report)
        {
            string work = Path.Combine(ProjectStore.Dir, ".build-" + ProjectStore.SafeName(p.Name));
            if (Directory.Exists(work)) Directory.Delete(work, true);
            Directory.CreateDirectory(work);
            string payload = Path.Combine(work, "payload.zip");
            if (!Directory.Exists(p.SourceDir)) throw new Exception("程序目录不存在：" + p.SourceDir);

            report(1, "扫描程序文件…");
            List<string> files = new List<string>();
            long total = 0;
            foreach (string f in Directory.GetFiles(p.SourceDir, "*", SearchOption.AllDirectories))
            {
                files.Add(f);
                try { total += new FileInfo(f).Length; } catch { }
            }
            if (files.Count == 0) throw new Exception("程序目录里没有文件");
            report(2, "开始压缩 " + files.Count + " 个文件（" + SizeText(total) + "）");

            using (FileStream fs = new FileStream(payload, FileMode.Create, FileAccess.Write, FileShare.None))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                byte[] buf = new byte[65536];
                long done = 0;
                int lastPct = -1;
                foreach (string file in files)
                {
                    string rel = file.Substring(p.SourceDir.Length).TrimStart('\\').Replace('\\', '/');
                    ZipArchiveEntry entry = zip.CreateEntry(rel, CompressionLevel.Optimal);
                    using (Stream outStream = entry.Open())
                    using (FileStream inStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        int read;
                        while ((read = inStream.Read(buf, 0, buf.Length)) > 0)
                        {
                            outStream.Write(buf, 0, read);
                            done += read;
                        }
                    }
                    if (total > 0)
                    {
                        int pct = 2 + (int)(54.0 * done / total);
                        if (pct > 56) pct = 56;
                        if (pct != lastPct)
                        {
                            lastPct = pct;
                            report(pct, "压缩中 " + rel);
                        }
                    }
                }
            }
            long payloadLen = new FileInfo(payload).Length;
            report(57, "压缩完成：" + SizeText(payloadLen));

            string outDir = string.IsNullOrEmpty(p.OutDir) ? ProjectStore.DefaultOutDir : p.OutDir;
            Directory.CreateDirectory(outDir);
            string outName = ProjectStore.SafeName(p.Name + "-" + p.Version) + "-安装向导.exe";
            string outPath = Path.Combine(outDir, outName);
            if (File.Exists(outPath)) File.Delete(outPath);

            report(58, "写入安装引擎…");
            Assembly_WriteStub(outPath);

            if (!string.IsNullOrEmpty(p.IconPath) && File.Exists(p.IconPath))
            {
                bool ok = IconPatcher.Apply(outPath, p.IconPath);
                report(61, ok ? "已写入程序图标" : "图标写入失败，使用默认图标");
            }

            string cfg = BuildConfig(p);
            byte[] cfgBytes = Encoding.UTF8.GetBytes(cfg);
            long cfgOff = new FileInfo(outPath).Length;

            report(63, "写入配置与安装数据…");
            using (FileStream fs = new FileStream(outPath, FileMode.Append, FileAccess.Write))
            {
                fs.Write(cfgBytes, 0, cfgBytes.Length);
                long payOff = fs.Length;
                byte[] buf = new byte[1024 * 1024];
                long copied = 0;
                int lastPct = 63;
                using (FileStream src = new FileStream(payload, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    int read;
                    while ((read = src.Read(buf, 0, buf.Length)) > 0)
                    {
                        fs.Write(buf, 0, read);
                        copied += read;
                        if (payloadLen > 0)
                        {
                            int pct = 63 + (int)(36.0 * copied / payloadLen);
                            if (pct > 99) pct = 99;
                            if (pct >= lastPct + 2)
                            {
                                lastPct = pct;
                                report(pct, "写入安装数据 " + SizeText(copied) + " / " + SizeText(payloadLen));
                            }
                        }
                    }
                }
                long payLen = fs.Length - payOff;
                byte[] tail = new byte[40];
                Encoding.ASCII.GetBytes("YMWIZ001").CopyTo(tail, 0);
                BitConverter.GetBytes(cfgOff).CopyTo(tail, 8);
                BitConverter.GetBytes((long)cfgBytes.Length).CopyTo(tail, 16);
                BitConverter.GetBytes(payOff).CopyTo(tail, 24);
                BitConverter.GetBytes(payLen).CopyTo(tail, 32);
                fs.Write(tail, 0, 40);
            }

            report(100, "生成完成");
            try { Directory.Delete(work, true); } catch { }
            return outPath;
        }

'@

$s = $c.IndexOf('        private void StartBuild()')
$e = $c.IndexOf('        public static string BuildProject(')
if ($s -lt 0 -or $e -lt 0) { throw "start markers $s $e" }
$c = $c.Substring(0, $s) + $startBuild + $c.Substring($e)

$s = $c.IndexOf('        public static string BuildProject(')
$e = $c.IndexOf('        private static void Assembly_WriteStub(')
if ($s -lt 0 -or $e -lt 0) { throw "build markers $s $e" }
$c = $c.Substring(0, $s) + $buildProject + $c.Substring($e)

$deleteMethod = @'
        private void DeleteCurrentProject()
        {
            Project target = current;
            if (target == null) { MessageBox.Show(this, "当前没有可删除的项目", "提示"); return; }
            if (MessageBox.Show(this, "确定删除项目「" + target.Name + "」吗？\n\n只删除项目配置与缓存图标，不会动你的软件文件。", "删除项目",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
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
            Log("已删除项目：" + target.Name);
        }

'@
$anchor = '        // ---------------------------------------------------------------- misc'
if ($c.IndexOf($anchor) -lt 0) { throw "misc anchor missing" }
$c = $c.Replace($anchor, $deleteMethod + $anchor)

[IO.File]::WriteAllText($f, $c, (New-Object System.Text.UTF8Encoding($false)))
Write-Output "patched2"
