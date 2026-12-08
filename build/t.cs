using System;
using System.IO;
using System.Text;
using YoumuSetup;
class T {
  static void Main(string[] a){
    string f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YoumuSetupStudio", "history.json");
    Console.WriteLine("exists=" + File.Exists(f));
    string t = File.ReadAllText(f, Encoding.UTF8);
    object o = Json.Parse(t);
    Console.WriteLine("type=" + (o == null ? "null" : o.GetType().Name));
    object[] arr = o as object[];
    Console.WriteLine("count=" + (arr == null ? -1 : arr.Length));
  }
}