using System;
using YoumuSetup.Builder;
class TA {
  static void Main(){
    AppSettings.SetAutoStart(true);
    Console.WriteLine("after true: " + AppSettings.IsAutoStart());
    AppSettings.SetAutoStart(false);
    Console.WriteLine("after false: " + AppSettings.IsAutoStart());
  }
}