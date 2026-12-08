using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace YoumuSetup.Builder
{
    /// <summary>安装包生成引擎（制作器与命令行共用）。</summary>
    public static class Orca
    {
        public static string SizeText(long bytes)
        {
            if (bytes >= 10L * 1024L * 1024L) return (bytes / 1024.0 / 1024.0).ToString("0.0") + " MB";
            if (bytes >= 1024L * 1024L) return (bytes / 1024.0 / 1024.0).ToString("0.00") + " MB";
            return (bytes / 1024.0).ToString("0.0") + " KB";
        }

        public static string Build(Project p, Action<int, string> report)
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
            WriteStub(outPath);

            string iconSource = p.IconPath;
            if (string.IsNullOrEmpty(iconSource) || !File.Exists(iconSource))
                iconSource = Path.Combine(p.SourceDir, p.ExeRel ?? "");

            if (!string.IsNullOrEmpty(iconSource) && File.Exists(iconSource))
            {
                bool ok = iconSource.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                    ? IconPatcher.ApplyFromExe(outPath, iconSource)
                    : IconPatcher.Apply(outPath, iconSource);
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

        private static void WriteStub(string path)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream("stub.exe"))
            {
                if (s == null) throw new Exception("内置的安装向导引导程序缺失（编译时未嵌入 stub.exe）");
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                    s.CopyTo(fs);
            }
        }

        public static string BuildConfig(Project p)
        {
            string dirName = ProjectStore.SafeName(string.IsNullOrEmpty(p.Name) ? "我的软件" : p.Name);
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"name\":\"").Append(Json.Escape(p.Name)).Append("\",");
            sb.Append("\"version\":\"").Append(Json.Escape(p.Version)).Append("\",");
            sb.Append("\"publisher\":\"").Append(Json.Escape(p.Publisher)).Append("\",");
            sb.Append("\"exe\":\"").Append(Json.Escape(p.ExeRel)).Append("\",");
            sb.Append("\"dirName\":\"").Append(Json.Escape(dirName)).Append("\",");
            sb.Append("\"appId\":\"").Append(Json.Escape(p.AppId)).Append("\",");
            sb.Append("\"template\":").Append(p.Template).Append(",");
            sb.Append("\"allowChangeDir\":").Append(p.AllowChangeDir ? "true" : "false").Append(",");
            sb.Append("\"desktopShortcut\":").Append(p.DesktopShortcut ? "true" : "false").Append(",");
            sb.Append("\"menuShortcut\":").Append(p.MenuShortcut ? "true" : "false").Append(",");
            sb.Append("\"autoLaunch\":").Append(p.AutoLaunch ? "true" : "false").Append(",");
            sb.Append("\"autoOverwrite\":").Append(p.AutoOverwrite ? "true" : "false").Append(",");
            sb.Append("\"size\":").Append(p.Size);
            sb.Append("}");
            return sb.ToString();
        }
    }
}
