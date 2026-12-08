using System;
using System.Windows.Forms;
using YoumuSetup.Builder;
class TCli {
  [STAThread] static void Main(){
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    using (MsgDialog d = new MsgDialog("删除项目", "确定要删除项目「演示软件」吗？\r\n删除后项目配置将从本机移除，已生成的安装包不会被删除。", true, true, "删除")) {
      d.ShowDialog();
    }
  }
}