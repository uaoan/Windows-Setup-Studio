Add-Type -TypeDefinition @'
using System; using System.Runtime.InteropServices;
public class WinH {
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc p, IntPtr l);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr ctx);
  [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref POINT p);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, uint d, UIntPtr extra);
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X; public int Y; }
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L,T,R,B; }
  public static IntPtr Main(uint pid, int minW) {
    IntPtr found = IntPtr.Zero;
    EnumWindows(delegate(IntPtr h, IntPtr l) {
      uint p; GetWindowThreadProcessId(h, out p);
      if (p==pid) { RECT r; GetWindowRect(h,out r); if (r.R-r.L>minW) { found=h; return false; } }
      return true; }, IntPtr.Zero);
    return found;
  }
}
'@
[WinH]::SetThreadDpiAwarenessContext([IntPtr](-4)) | Out-Null
function RealClick($h, $x, $y) {
  $pt = New-Object WinH+POINT
  [WinH]::ClientToScreen($h, [ref]$pt) | Out-Null
  [WinH]::SetForegroundWindow($h) | Out-Null
  Start-Sleep -Milliseconds 120
  [WinH]::SetCursorPos(($pt.X + $x), ($pt.Y + $y)) | Out-Null
  Start-Sleep -Milliseconds 120
  [WinH]::mouse_event(0x02, 0, 0, 0, [UIntPtr]::Zero)
  Start-Sleep -Milliseconds 90
  [WinH]::mouse_event(0x04, 0, 0, 0, [UIntPtr]::Zero)
}
function MoveTo($h, $x, $y) {
  $pt = New-Object WinH+POINT
  [WinH]::ClientToScreen($h, [ref]$pt) | Out-Null
  [WinH]::SetCursorPos(($pt.X + $x), ($pt.Y + $y)) | Out-Null
}

function Get-Hwnd($procId, $minW) { return [WinH]::Main([uint32]$procId, $minW) }
function Click-At($h, $x, $y) {
  $lp = [IntPtr](($y -shl 16) -bor $x)
  [WinH]::PostMessage($h, 0x200, [IntPtr]0, $lp) | Out-Null
  [WinH]::PostMessage($h, 0x201, [IntPtr]1, $lp) | Out-Null
  [WinH]::PostMessage($h, 0x202, [IntPtr]0, $lp) | Out-Null
}
function Key-Down($h, $vkey) {
  [WinH]::PostMessage($h, 0x100, [IntPtr]$vkey, [IntPtr]0x1C0001) | Out-Null
  [WinH]::PostMessage($h, 0x101, [IntPtr]$vkey, [IntPtr]0xC0000001) | Out-Null
}
function Send-Text($h, $s) {
  foreach ($ch in $s.ToCharArray()) { [WinH]::PostMessage($h, 0x102, [IntPtr][int]$ch, [IntPtr]1) | Out-Null; Start-Sleep -Milliseconds 80 }
}
function Save-Shot($h, $path, $w, $hgt) {
  $bmp = New-Object Drawing.Bitmap $w, $hgt
  $g = [Drawing.Graphics]::FromImage($bmp)
  $dc = $g.GetHdc(); [WinH]::PrintWindow($h, $dc, 3) | Out-Null; $g.ReleaseHdc($dc); $g.Dispose()
  $bmp.Save($path, [Drawing.Imaging.ImageFormat]::Png)
  $bmp.Dispose()
}


