Add-Type -TypeDefinition @'
using System; using System.Text; using System.Runtime.InteropServices;
public class CU {
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr parent, EnumProc p, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc p, IntPtr l);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref POINT p);
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L,T,R,B; }
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X; public int Y; }

  public static IntPtr ChildAt(IntPtr parent, int lx, int ly) {
    POINT o = new POINT(); ClientToScreen(parent, ref o);
    int sx = o.X + lx, sy = o.Y + ly;
    IntPtr hit = IntPtr.Zero;
    EnumChildWindows(parent, delegate(IntPtr h, IntPtr l) {
      RECT r; GetWindowRect(h, out r);
      if (sx >= r.L && sx <= r.R && sy >= r.T && sy <= r.B && (r.R-r.L)>0) { hit = h; }
      return true; }, IntPtr.Zero);
    return hit;
  }
  public static void Click(IntPtr c, int x, int y) {
    IntPtr lp = (IntPtr)((y << 16) | x);
    PostMessage(c, 0x200, IntPtr.Zero, lp);
    PostMessage(c, 0x201, (IntPtr)1, lp);
    PostMessage(c, 0x202, IntPtr.Zero, lp);
  }
  public static string Tops(uint pid) {
    StringBuilder sb = new StringBuilder();
    EnumWindows(delegate(IntPtr h, IntPtr l) {
      uint p; GetWindowThreadProcessId(h, out p);
      if (p == pid && IsWindowVisible(h)) {
        RECT r; GetWindowRect(h, out r);
        StringBuilder t = new StringBuilder(200); GetWindowText(h, t, 200);
        if (r.R - r.L > 60) sb.AppendLine(h + " " + (r.L) + "," + (r.T) + " " + (r.R-r.L) + "x" + (r.B-r.T) + " [" + t + "]");
      }
      return true; }, IntPtr.Zero);
    return sb.ToString();
  }
}
'@
