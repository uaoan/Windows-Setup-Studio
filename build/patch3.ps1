$ErrorActionPreference = 'Stop'
$f = "D:\Code---Project\安装向导程序\src\builder\Builder.cs"
$c = Get-Content -LiteralPath $f -Raw -Encoding UTF8

$dlg = @'
    public sealed class PromptDialog : Form
    {
        public string Value = "";
        private UiField box;

        public PromptDialog(string title, string label, string value)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 212);
            BackColor = Color.White;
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
                else if (e.KeyCode == Keys.Enter) { ok.PerformClick(); }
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

'@

$s = $c.IndexOf('    public sealed class PromptDialog : Form')
$e = $c.IndexOf('    public sealed class BuilderForm : Form')
if ($s -lt 0 -or $e -lt 0) { throw "prompt markers $s $e" }
$c = $c.Substring(0, $s) + $dlg + $c.Substring($e)

[IO.File]::WriteAllText($f, $c, (New-Object System.Text.UTF8Encoding($false)))
Write-Output "dialog replaced"
