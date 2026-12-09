<div align="center">

# Setup Studio · 安装向导制作器

**Turn any Windows app folder into a polished, single-file installer — in one click.**

No scripts, no third-party packaging suite. Pick a folder, choose a template, hit Generate.

English ｜ [**简体中文**](README.md)

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.0%2B-512BD4?logo=dotnet&logoColor=white)
![Single EXE](https://img.shields.io/badge/Output-Single%20EXE-6f42c1)
![Templates](https://img.shields.io/badge/Templates-10-ff69b4)
![Version](https://img.shields.io/badge/Version-1.0.1-7c3aed)

[Releases](../../releases) · [Screenshots](#screenshots) · [Templates](#templates) · [Support](#support-the-project)

</div>

![Setup Studio home screen](image/ScreenShot_2026-12-08_160051_353.png)

<p align="center"><sub>Home · project settings and live build progress</sub></p>

## What is Setup Studio?

**Setup Studio** is a local installer builder for Windows software developers.

Point it at an already-packaged application folder. It detects every `.exe`, extracts the program icon, measures the folder size, then compresses and wraps the whole folder into a **single self-contained installer EXE**.

The generated installer ships with a real UI, progress animation, install-path selection, shortcuts, a post-install launch button and a template-styled uninstaller. Everything runs offline. No source files are uploaded, and the target PC needs no WebView2 or extra runtime.

> Built for indie developers, open-source projects, small utilities and internal enterprise tools — without paying for a commercial installer suite.

## Highlights

- **Single-file output** — all application files live inside one installer EXE.
- **No extra runtime** — uses the .NET Framework 4.x already present on Windows 10/11.
- **Fully offline** — building and installing never touch the network.
- **Automatic EXE detection** — scans the folder, reads icons, names and total size.
- **10 installer templates** — light, dark, sidebar, top banner and centered-card layouts, with matching uninstall screens.
- **Native icon extraction** — the installer takes the original multi-size icon straight from the selected launcher EXE.
- **Install location control** — allow users to choose a folder, or fully lock the path when the option is off.
- **Remembered directory** — with auto-overwrite enabled, the first run records the path and later runs install there automatically.
- **Desktop / Start Menu shortcuts** — optional, created on demand.
- **Template-styled uninstaller** — a GUI `卸载<AppName>.exe` is generated in the install folder; no black console window.
- **Projects and history** — manage multiple projects, import/export backups, and review every build with time, size, template and output path.
- **Local-first data** — project and history files stay in the current user profile.

## Screenshots

### Projects · switch between multiple apps

![Projects](image/ScreenShot_2026-12-08_160104_022.png)

### Build history · every installer on record

![History](image/ScreenShot_2026-12-08_160108_814.png)

### Template center · 10 complete installer themes

![Template center](image/ScreenShot_2026-12-08_160113_141.png)

### Settings · tray, startup and light/dark theme

![Settings](image/ScreenShot_2026-12-08_160117_798.png)

## Templates

All 10 themes are built in. Installer and uninstaller share the same visual language.

<table>
  <tr>
    <td align="center" width="20%">
      <img src="image/t0.png" width="230" alt="Night Flight Blue template"><br>
      <b>Night Flight Blue</b><br><sub>Deep-blue sidebar · professional</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t1.png" width="230" alt="Minimal White template"><br>
      <b>Minimal White</b><br><sub>Top banner · clean and airy</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t2.png" width="230" alt="Emerald Green template"><br>
      <b>Emerald Green</b><br><sub>Deep-green sidebar · understated</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t3.png" width="230" alt="Violet template"><br>
      <b>Violet</b><br><sub>Centered card · elegant purple</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t4.png" width="230" alt="Morning Orange template"><br>
      <b>Morning Orange</b><br><sub>Card + footer · warm and soft</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="20%">
      <img src="image/t5.png" width="230" alt="Graphite Black template"><br>
      <b>Graphite Black</b><br><sub>Diagonal split · geeky and sharp</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t6.png" width="230" alt="Sky Blue template"><br>
      <b>Sky Blue</b><br><sub>Top banner · bright and clear</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t7.png" width="230" alt="Rose Gold template"><br>
      <b>Rose Gold</b><br><sub>Centered card · soft metallic</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t8.png" width="230" alt="Forest Green template"><br>
      <b>Forest Green</b><br><sub>Brand sidebar · natural and fresh</sub>
    </td>
    <td align="center" width="20%">
      <img src="image/t9.png" width="230" alt="Cyber Neon template"><br>
      <b>Cyber Neon</b><br><sub>Centered card · neon on black</sub>
    </td>
  </tr>
</table>

## What the generated installer can do

| Capability | Details |
| --- | --- |
| Single-file distribution | The app folder is compressed and embedded into one installer EXE |
| Offline install | No network access, no runtime downloads |
| No admin prompt | Installs per-user by default, custom paths supported |
| Path selection | Users can browse or type a folder when "Allow changing install location" is on |
| Path locking | When the option is off, the browse button disappears and the path field is truly non-editable |
| Overwrite install | Detects an existing installation and upgrades it in place |
| Auto-overwrite mode | Records the first chosen folder, then later runs install there without extra clicks |
| Original icon | Extracts the multi-size icon from the selected launcher EXE and applies it to the installer |
| Shortcuts | Optional desktop and Start Menu shortcuts |
| Launch after install | A "Run" button appears on the finish page; the installer exits before launching the app |
| Template-styled uninstall | Generates `卸载<AppName>.exe` with confirm, progress and finish screens, then removes files, shortcuts and registry entries |
| Silent cleanup | File removal runs in the background with no console window |

## Quick start

1. Download and launch **Setup Studio** (portable build or installer build).
2. Click **Select folder** and choose your packaged Windows app directory.
3. Fill in app name, version and publisher, then choose the launcher EXE.
4. Pick an output folder and toggle the install options you need.
5. Open **Template Center** and choose a visual style.
6. Click **Generate installer** and wait for 100%.
7. Click **Open folder** to reveal the finished installer.

> The installer is fully self-contained and can be copied to another PC for offline installation.

## Project layout

```text
安装向导程序/
├─ src/
│  ├─ builder/        # builder logic, project storage, installer generation
│  ├─ shell/          # WinForms shell and WebBrowser bridge
│  ├─ stub/           # install / uninstall runtime
│  ├─ common/         # JSON, template painting, shared UI helpers
│  └─ webui/          # embedded single-file HTML UI
├─ assets/            # icons, manifest and UI assets
├─ image/             # README screenshots, template previews, donation QR codes
├─ dist/              # build output
├─ tools/             # icon and template-preview helper scripts
├─ README.md          # Chinese homepage (default)
└─ README_EN.md       # English homepage
```

## Technical notes

- Shell: C# WinForms with a borderless rounded window and custom title bar.
- UI: embedded HTML/CSS/JavaScript rendered by the legacy `WebBrowser` control (IE11); no WebView2 dependency.
- Installer engine: a C# `stub.exe` that extracts and unpacks an embedded ZIP payload.
- Packaging: installer engine, config JSON, compressed payload and a tail index form one EXE.
- Uninstaller: generated as a standalone template-styled EXE and registered in Windows "Apps & features".
- Data: projects and history live under `%APPDATA%\YoumuSetupStudio`; nothing is uploaded.

## Requirements

- **Builder:** Windows 10/11 x64 with the built-in .NET Framework 4.x.
- **Generated installer:** Windows 10/11; no WebView2, no extra runtime.
- **Privileges:** per-user install by default, no administrator rights required.

## FAQ

**Does building require internet access?**  
No. Compression, packaging, icon extraction and installation all happen locally.

**Does it upload my application?**  
No. There is no upload path; files are only written to the output folder you choose.

**Why is the installer about the same size as the source folder?**  
The payload is ZIP-compressed. Already-compressed assets such as images, videos and some binaries gain little.

**Why is there no console window during uninstall?**  
The new uninstaller is a dedicated GUI wizard; cleanup runs hidden in the background.

**How do I migrate an app installed by an older build?**  
Install once with a new-build installer. The new `卸载<AppName>.exe` replaces the old `.cmd` uninstall entry.

## Support the project

If Setup Studio saves you time, you are welcome to buy the author a coffee.  
Donations are completely voluntary and never affect features, updates or usage.

<table>
  <tr>
    <td align="center" width="50%">
      <img src="image/wechat-pay.png" width="300" alt="WeChat Pay QR code"><br>
      <b>WeChat Pay</b><br>
      <sub>Scan with WeChat</sub>
    </td>
    <td align="center" width="50%">
      <img src="image/alipay-pay.jpg" width="300" alt="Alipay QR code"><br>
      <b>Alipay</b><br>
      <sub>Scan with Alipay</sub>
    </td>
  </tr>
</table>

Every contribution goes toward new templates, installer-engine improvements and continued maintenance.

## Notes

- Setup Studio is a local, offline Windows installer builder. It does not collect or upload your application files.
- Make sure you have distribution rights for the software you package.
- Screenshots and template previews come from the actual running application.

<div align="center">

**Setup Studio · 安装向导制作器**  
Complex installs, one click.

Made with ❤️ by Youmu Studio

</div>
