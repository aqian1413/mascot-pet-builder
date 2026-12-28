using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

class Setup {
 [STAThread] static int Main(string[] args){
  bool test=args.Length==1&&args[0]=="--check";
  string folder=test?Path.GetFullPath("install-test"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MascotPet2027");
  string app=Path.Combine(folder,"MascotPet.exe");
  string link=Path.Combine(test?folder:Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"奶蛙跨年 2027.lnk");
  Application.EnableVisualStyles();
  if(!test&&MessageBox.Show("安装到 "+folder+"，创建桌面快捷方式并启动？\n已有同版本文件将更新。请先退出运行中的新版桌宠。","奶蛙跨年 2027",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 0;
  try{
   Directory.CreateDirectory(folder);
   using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("MascotPet.exe"))
   using(var f=File.Create(app))s.CopyTo(f);
   dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
   dynamic lnk=shell.CreateShortcut(link);
   lnk.TargetPath=app;lnk.WorkingDirectory=folder;lnk.Save();
   if(!test)Process.Start(app);
   return File.Exists(link)?0:2;
  }catch(Exception e){
   if(!test)MessageBox.Show(e.Message,"安装未完成");
   return 1;
  }
 }
}
