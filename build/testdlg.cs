using System;
using System.Windows.Forms;
using YoumuSetup.Builder;
class TCli {
  [STAThread] static void Main(){
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    using (PickerDialog d = new PickerDialog(PickerDialog.Mode.Folder, "选择要打包的软件目录", @"D:\Code---Project\安装向导程序", null, null)) {
      d.ShowDialog();
    }
  }
}