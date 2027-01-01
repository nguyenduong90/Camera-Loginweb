using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
partial class CameraLoginWeb {
 static readonly string root=Path.Combine(Application.StartupPath,"Plugins");
 static readonly string[] defaults={"Dahua","KBVISION","Hikvision"};
 static bool Plain(string path){return (File.GetAttributes(path)&FileAttributes.ReparsePoint)==0;}
 static string FindSetup(string name){
 if(name!=Path.GetFileName(name)||name=="."||name=="..")return null;
 var dir=Path.Combine(root,name);
 if(!Directory.Exists(dir)||!Plain(root)||!Plain(dir))return null;
 var files=Directory.GetFiles(dir).Where(f=>Path.GetExtension(f).Equals(".exe",StringComparison.OrdinalIgnoreCase)&&Plain(f)).ToArray();
 return files.Length==1?files[0]:null;
 }
 void Scan(){
 brand.Items.AddRange(defaults);
 try{
 if(Directory.Exists(root)&&Plain(root))
 foreach(string path in Directory.GetDirectories(root).OrderBy(p=>p)){
 string name=Path.GetFileName(path);
 if(defaults.Contains(name,StringComparer.OrdinalIgnoreCase))continue;
 try{if(FindSetup(name)!=null)brand.Items.Add(name);}
 catch(IOException){}catch(UnauthorizedAccessException){}
 }
 }catch(IOException){}catch(UnauthorizedAccessException){}
 brand.SelectedIndex=0;
 }
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
 struct FileInfoNative {public uint size;public string path;public IntPtr handle,subject;}
 [StructLayout(LayoutKind.Sequential)]
 struct TrustData {
 public uint size;
 public IntPtr policy,sip;
 public uint ui,revocation,choice;
 public IntPtr file;
 public uint state;
 public IntPtr stateData,url;
 public uint flags,context;
 public IntPtr signature;
 }
 [DllImport("wintrust.dll",ExactSpelling=true)]
 static extern int WinVerifyTrust(IntPtr hwnd,ref Guid action,ref TrustData data);
 static bool Trusted(string path){
 Guid action=new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
 var f=new FileInfoNative{size=(uint)Marshal.SizeOf(typeof(FileInfoNative)),path=path};
 var t=new TrustData{size=(uint)Marshal.SizeOf(typeof(TrustData)),ui=2,choice=1,file=Marshal.AllocHGlobal((int)f.size)};
 try{
 Marshal.StructureToPtr(f,t.file,false);
 return WinVerifyTrust(new IntPtr(-1),ref action,ref t)==0;
 }finally{Marshal.DestroyStructure(t.file,typeof(FileInfoNative));Marshal.FreeHGlobal(t.file);}
 }
 static string Publisher(string path,Stream file,string expected){
 if(expected!=null)using(var sha=SHA256.Create()){
 if(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","")!=expected)return null;}
 if(!Trusted(path))return null;
 using(var cert=new X509Certificate2(X509Certificate.CreateFromSignedFile(path))){
 var value=cert.GetNameInfo(X509NameType.SimpleName,false);
 return string.IsNullOrWhiteSpace(value)?null:value;}
 }
 static void Install(string path){
 using(var proc=Process.Start(new ProcessStartInfo(path){UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(path)})){
 if(proc==null)throw new Exception("Không mở được bộ cài.");
 proc.WaitForExit();
 if(proc.ExitCode!=0)throw new Exception("Cài đặt chưa hoàn tất. Mã "+proc.ExitCode);}
 }
 static bool CheckPlugins(){
 foreach(string name in defaults){
 var path=FindSetup(name);
 if(path==null)continue;
 using(var f=File.OpenRead(path))if(Publisher(path,f,name=="Hikvision"?hik:dahua)==null)return false;
 }
 using(var form=new CameraLoginWeb()){
 if(form.Text!=Caption)return false;
 foreach(string name in form.brand.Items)if(!defaults.Contains(name)&&FindSetup(name)==null)return false;
 }
 return true;
 }
}

