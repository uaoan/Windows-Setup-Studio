$ErrorActionPreference = 'Stop'
$f = "D:\Code---Project\安装向导程序\src\builder\Builder.cs"
$c = Get-Content -LiteralPath $f -Raw -Encoding UTF8

$pairs = @()

# 1 LoadProjects
$pairs += @'
        private void LoadProjects()
        {
            projects = ProjectStore.LoadAll();
            list.Items.Clear();
            foreach (Project p in projects) list.Items.Add(p.Name);
            if (projects.Count > 0) list.SelectedIndex = 0;
            else
            {
                current = null;
                UpdateUiFromProject();
            }
        }
'@
$pairs += @'
        private void LoadProjects()
        {
            projects = ProjectStore.LoadAll();
            plist.SetItems(projects);
            if (projects.Count > 0) current = projects[0];
            else current = null;
            UpdateUiFromProject();
        }
'@

# 2 DrawProjectItem -> 删除
$pairs += @'
        private void DrawProjectItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= projects.Count) return;
            Project p = projects[e.Index];
            e.DrawBackground();
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush b = new SolidBrush(selected ? Color.FromArgb(37, 99, 235) : Color.White))
                e.Graphics.FillRectangle(b, e.Bounds);
            Color c1 = selected ? Color.White : Color.FromArgb(15, 23, 42);
            Color c2 = selected ? Color.FromArgb(200, 220, 255) : Color.FromArgb(120, 135, 155);
            using (Font f1 = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold))
            using (Font f2 = new Font("Microsoft YaHei UI", 8.5f))
            using (SolidBrush b1 = new SolidBrush(c1))
            using (SolidBrush b2 = new SolidBrush(c2))
            {
                e.Graphics.DrawString(p.Name, f1, b1, e.Bounds.X + 12, e.Bounds.Y + 8);
                e.Graphics.DrawString("v" + p.Version, f2, b2, e.Bounds.X + 12, e.Bounds.Y + 28);
            }
        }

'@
$pairs += ""

# 3 SelectProject
$pairs += @'
        private void SelectProject()
        {
            if (list.SelectedIndex < 0 || list.SelectedIndex >= projects.Count) return;
            SaveCurrent();
            current = projects[list.SelectedIndex];
            UpdateUiFromProject();
        }
'@
$pairs += @'
        private void SelectProject()
        {
            Project p = plist.SelectedProject;
            if (p == null) return;
            if (p == current) return;
            SaveCurrent();
            current = p;
            UpdateUiFromProject();
        }
'@

# 4 UpdateUiFromProject
$pairs += @'
        private void UpdateUiFromProject()
        {
            loading = true;
            if (current == null)
            {
                txtName.Text = ""; txtVersion.Text = ""; txtPublisher.Text = "";
                txtSource.Text = ""; cbExe.Items.Clear(); picIcon.Image = null;
                lblSize.Text = "未选择程序目录"; txtOut.Text = "";
                list.SelectedIndex = -1;
                RefreshPreview();
                loading = false;
                return;
            }
            txtName.Text = current.Name;
            txtVersion.Text = current.Version;
            txtPublisher.Text = current.Publisher;
            txtSource.Text = current.SourceDir;
            txtOut.Text = current.OutDir;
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
            lblTplName.Text = Theme.All()[current.Template].Name + " · " + Theme.All()[current.Template].Desc;
            loading = false;
        }
'@
$pairs += @'
        private void UpdateUiFromProject()
        {
            loading = true;
            if (current == null)
            {
                txtName.Value = ""; txtVersion.Value = ""; txtPublisher.Value = "";
                txtSource.Value = ""; cbExe.Clear(); picIcon.IconImage = null;
                lblSize.Text = "未选择程序目录"; txtOut.Value = "";
                lblProjTitle.Text = "还没有项目";
                lblProjSub.Text = "在左侧点击「＋ 新建项目」开始制作安装包";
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
            lblProjTitle.Text = string.IsNullOrEmpty(current.Name) ? "未命名项目" : current.Name;
            lblProjSub.Text = "v" + current.Version + "   ·   " + (current.Template + 1) + " 号模板「" + t.Name + "」   ·   " + (current.Size > 0 ? SizeText(current.Size) : "尚未选择程序目录");
            loading = false;
        }
'@

# 5 OnFieldChanged
$pairs += @'
        private void OnFieldChanged()
        {
            if (loading || current == null) return;
            current.Name = txtName.Text.Trim();
            current.Version = txtVersion.Text.Trim();
            current.Publisher = txtPublisher.Text.Trim();
            current.AllowChangeDir = chkAllowDir.Checked;
            current.DesktopShortcut = chkDesktop.Checked;
            current.MenuShortcut = chkMenu.Checked;
            current.AutoLaunch = chkAutoLaunch.Checked;
            current.AutoOverwrite = chkAutoOverwrite.Checked;
            RefreshPreview();
            int idx = projects.IndexOf(current);
            if (idx >= 0)
            {
                list.Items[idx] = current.Name;
                list.Invalidate();
            }
        }
'@
$pairs += @'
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
            lblProjTitle.Text = string.IsNullOrEmpty(current.Name) ? "未命名项目" : current.Name;
            lblProjSub.Text = "v" + current.Version + "   ·   " + (current.Template + 1) + " 号模板「" + Theme.All()[Math.Max(0, Math.Min(9, current.Template))].Name + "」   ·   " + (current.Size > 0 ? SizeText(current.Size) : "尚未选择程序目录");
            RefreshPreview();
            plist.Invalidate();
            MarkDirty();
        }
'@

# 6 NewProject 尾部
$pairs += @'
                ProjectStore.Save(p);
                list.Items.Add(p.Name);
                list.SelectedIndex = list.Items.Count - 1;
                Log("已创建项目：" + name);
'@
$pairs += @'
                ProjectStore.Save(p);
                plist.SetItems(projects);
                plist.SelectedIndex = projects.Count - 1;
                current = p;
                UpdateUiFromProject();
                Log("已创建项目：" + name);
'@

# 7 BrowseSource
$pairs += @'
                current.SourceDir = dlg.SelectedPath;
                txtSource.Text = dlg.SelectedPath;
'@
$pairs += @'
                current.SourceDir = dlg.SelectedPath;
                txtSource.Value = dlg.SelectedPath;
                if (current.OutDir.Length == 0) { current.OutDir = ProjectStore.DefaultOutDir; txtOut.Value = current.OutDir; }
'@

# 8 UpdateIcon
$pairs += @'
            picIcon.Image = null;
'@
$pairs += @'
            picIcon.IconImage = null;
'@
$pairs += @'
                        picIcon.Image = ic.ToBitmap();
'@
$pairs += @'
                        picIcon.IconImage = ic.ToBitmap();
'@

# 9 PickOutDir
$pairs += @'
                current.OutDir = dlg.SelectedPath;
                txtOut.Text = dlg.SelectedPath;
'@
$pairs += @'
                current.OutDir = dlg.SelectedPath;
                txtOut.Value = dlg.SelectedPath;
                OnFieldChanged();
'@

# 10 RefreshTiles
$pairs += @'
        private void RefreshTiles()
        {
            foreach (Control c in tiles.Controls)
            {
                TemplateTile t = c as TemplateTile;
                if (t == null) continue;
                t.Selected = current != null && t.Theme.Id == current.Template;
                t.Invalidate();
            }
            if (current != null)
                lblTplName.Text = Theme.All()[current.Template].Name + " · " + Theme.All()[current.Template].Desc;
        }
'@
$pairs += @'
        private void RefreshTiles()
        {
            if (current == null) return;
            tiles.Selected = current.Template;
            Theme t = Theme.All()[Math.Max(0, Math.Min(9, current.Template))];
            lblTplName.Text = t.Name + " · " + t.Desc;
        }
'@

# 11 Log
$pairs += @'
            log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text + "\r\n");
'@
$pairs += @'
            log.Add(text);
'@

# 12 ImportBackup 尾部
$pairs += @'
                    projects.Add(p);
                    list.Items.Add(p.Name);
                    list.SelectedIndex = list.Items.Count - 1;
'@
$pairs += @'
                    projects.Add(p);
                    plist.SetItems(projects);
                    plist.SelectedIndex = projects.Count - 1;
                    current = p;
                    UpdateUiFromProject();
'@

for ($i = 0; $i -lt $pairs.Count; $i += 2) {
    $old = $pairs[$i]
    $new = $pairs[$i + 1]
    if ($old -eq "") { continue }
    if ($c.IndexOf($old) -lt 0) {
        Write-Output ("MISS: " + ($old.Substring(0, [Math]::Min(48, $old.Length)) -replace "`r`n", " / "))
    }
    $c = $c.Replace($old, $new)
}

[IO.File]::WriteAllText($f, $c, (New-Object System.Text.UTF8Encoding($false)))
Write-Output "patched"

