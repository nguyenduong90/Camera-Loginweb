using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Reflection;
using System.Security.Cryptography;
[assembly:AssemblyCompany("Dương Nguyễn")]
[assembly:AssemblyProduct("Camera LoginWeb")]
[assembly:AssemblyFileVersion("0.14.0.0")]
partial class CameraLoginWeb:Form {
 const string Caption="Camera LoginWeb 0.14 – Tác giả: Dương Nguyễn";
 const string cls="C5950D30-EEB1-4C54-9D06-B1CDEC73164D";
 const string dahua="55BA21FAE47B2DD2EF36AFA891E2D9BFD646B343A0A5AD86D541B896D6D26485",hik="A4D95B58720CE5BA666BC3AA04A8B9EBB478A6A7B9787CB78BF9B3F1218A211C";
 readonly ComboBox brand=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=166};
 readonly TextBox address=new TextBox{Text="",Width=176,AccessibleName="IP"};
 readonly TextBox port=new TextBox{Width=75,AccessibleName="Port HTTP"};
 readonly Button open=new Button{Text="Kết nối",BackColor=Color.Teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=105,Height=34};
 CameraLoginWeb(){
 Text=Caption;Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Font=new Font("Segoe UI",11);StartPosition=FormStartPosition.CenterScreen;
 AutoSize=true;AutoSizeMode=AutoSizeMode.GrowAndShrink;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
 var row=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,WrapContents=false,Padding=new Padding(16),BackColor=Color.White};
 Scan();brand.DropDownWidth=270;
 var panel=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,FlowDirection=FlowDirection.TopDown,WrapContents=false,BackColor=Color.White,Padding=new Padding(14)};
 row.Padding=Padding.Empty;
 row.Controls.AddRange(new Control[]{new Label{AutoSize=true,Text="Hãng",Margin=new Padding(4,6,2,0)},brand,new Label{AutoSize=true,Text="IP",Margin=new Padding(10,6,2,0)},address,new Label{AutoSize=true,Text="Port",Margin=new Padding(10,6,2,0)},port,open});
 panel.Controls.Add(row);
 panel.Controls.Add(new Label{Text="Để trống Port nếu dùng HTTP 80. Nếu đã đổi, nhập cổng web, ví dụ 8080.",AutoSize=true,Font=new Font("Segoe UI",10),ForeColor=Color.FromArgb(45,80,95),Margin=new Padding(6,6,4,4)});
 panel.Controls.Add(new Label{Text=@"Thêm hãng mới: tạo thư mục Plugins\Tên hãng, chép vào đó đúng 1 bộ cài ActiveX
(.exe) chính hãng rồi mở lại ứng dụng. Ví dụ: Plugins\Xiongmai\Active.exe",AutoSize=true,Font=new Font("Segoe UI",10),ForeColor=Color.Teal,Margin=new Padding(6,4,4,4)});
 Controls.Add(panel);
 AcceptButton=open;Shown+=delegate{address.Focus();address.SelectAll();};
 open.Click+=async delegate{
 row.Enabled=false;Text=Caption+" • Đang kết nối…";
 try{await Connect();}catch(Exception e){MessageBox.Show(this,e.Message,Text);}
 finally{row.Enabled=true;Text=Caption;address.Focus();address.SelectAll();}
 };
 }
 static Uri Target(string input,string portText=""){
 string p=portText.Trim();
 if(p.Length>0){
 int number;
 if(!Regex.IsMatch(p,@"^[0-9]{1,5}$")||!int.TryParse(p,out number)||number<1||number>65535)throw new Exception("Port phải là số từ 1 đến 65535 hoặc để trống cho HTTP 80.");
 var ipOnly=Regex.Replace(input.Trim(),@"^http://","",RegexOptions.IgnoreCase).TrimEnd('/');
 if(ipOnly.Contains(":")){
 var inline=Target(ipOnly);
 if(inline.Port!=number)throw new Exception("Hai cổng khác nhau. Chỉ nhập cổng ở ô Port hoặc sau IP.");
 return inline;
 }
 input=ipOnly+":"+number;
 }
 var s=Regex.Replace(input.Trim(),@"^http://","",RegexOptions.IgnoreCase).TrimEnd('/');
 var parts=s.Split(':');IPAddress ip;Uri uri;
 if(parts.Length<=2&&IPAddress.TryParse(parts[0],out ip)&&ip.ToString()==parts[0]&&ip.GetAddressBytes().Length==4&&
 Regex.IsMatch(s,@"^[0-9.]+(:[0-9]{1,5})?$")&&Uri.TryCreate("http://"+s+"/",UriKind.Absolute,out uri)&&uri.Port>0){
 byte[] a=ip.GetAddressBytes();
 if(a[0]==10||a[0]==192&&a[1]==168||a[0]==172&&a[1]>=16&&a[1]<=31)return uri;}
 throw new Exception("Nhập IPv4 nội bộ, ví dụ 192.168.1.108 hoặc 192.168.1.108:8080.");
 }
 static bool Installed(bool h){
 if(!h){
 using(var key=Registry.ClassesRoot.OpenSubKey(@"CLSID\{"+cls+@"}\LocalServer32"))
 return key!=null&&File.Exists(Convert.ToString(key.GetValue("")).Trim('"'));}
 foreach(string prog in new[]{"WebVideoKitActiveX.WebVideoKitActiveXCtrl.1","WebVideoKitActiveX.WebVideoKitActiveXCtrl","WebVideoKit.WebVideoKitCtrl.1"})
 if(Type.GetTypeFromProgID(prog)!=null)return true;
 string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Web Components");
 return File.Exists(Path.Combine(dir,"WebVideoKitActiveX.ocx"))||File.Exists(Path.Combine(dir,"WebVideoActiveX.ocx"));
 }
 static bool Match(string js){
 var id=Regex.Match(js,@"(?i)\bPLUGINS_CLASSID\s*=\s*['""]\{?([a-f0-9-]+)");
 return id.Success&&id.Groups[1].Value.Equals(cls,StringComparison.OrdinalIgnoreCase);
 }
 static string Manifest(Uri target){
 try{
 var r=(HttpWebRequest)WebRequest.Create(new Uri(target,"pluginVersion.js"));r.Proxy=null;r.AllowAutoRedirect=false;r.Timeout=3500;r.ReadWriteTimeout=3500;
 using(var response=r.GetResponse())using(var stream=new StreamReader(response.GetResponseStream())){
 char[] buf=new char[8192];return new string(buf,0,stream.ReadBlock(buf,0,buf.Length));}
 }catch(WebException){return "";}
 }
 async Task Connect(){
 Uri target=Target(address.Text,port.Text);
 string name=brand.Text;
 bool h=name=="Hikvision",standard=h||name=="Dahua"||name=="KBVISION";
 if(!standard||!Installed(h)){
 string path=FindSetup(name);
 if(path==null){
 MessageBox.Show(this,"Thư mục Plugins của hãng cần đúng một bộ cài EXE. Chỉ mở web.",Text);
 }else if(standard&&!h&&!Match(await Task.Run(()=>Manifest(target)))){
 if(IsDisposed)return;
 MessageBox.Show(this,"Chưa xác nhận được plugin Dahua tương thích. Chỉ mở web.",Text);
 }else{
 using(var locked=File.OpenRead(path)){
 string publisher=await Task.Run(()=>Publisher(path,locked,standard?(h?hik:dahua):null));
 if(IsDisposed)return;
 if(publisher==null)MessageBox.Show(this,"Không xác minh được bộ cài hoặc chữ ký số. Chỉ mở web.",Text);
 else if(MessageBox.Show(this,"Cài plugin cho "+name+"?\r\n"+path+"\r\nNhà phát hành: "+publisher+"\r\nNếu máy đã cài, chọn No để mở web.",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
 Text=Caption+" • Đang chờ cài đặt…";
 await Task.Run(()=>Install(path));
 }
 }
 }
 }
 if(IsDisposed)return;
 using(var window=new Form{Text=Caption+" • "+brand.Text+" • "+target.Authority,WindowState=FormWindowState.Maximized,Icon=Icon}){
 var view=new WebBrowser{Dock=DockStyle.Fill,AllowWebBrowserDrop=false};
 view.Navigating+=delegate(object o,WebBrowserNavigatingEventArgs e){var u=e.Url;e.Cancel=u==null||!(u.AbsoluteUri=="about:blank"||target.IsBaseOf(u)||u.Scheme=="javascript");};
 view.NewWindow+=delegate(object o,System.ComponentModel.CancelEventArgs e){e.Cancel=true;};
 window.Controls.Add(view);window.Shown+=delegate{view.Navigate(target);};
 Hide();try{window.ShowDialog();}finally{Show();Activate();}
 }
 }
 [STAThread]static int Main(string[] args){
 Application.EnableVisualStyles();
 if(args.Length==2&&args[0]=="--check-brand"){using(var f=new CameraLoginWeb())return f.brand.Items.Contains(args[1])?0:5;}
 if(args.Length==1&&args[0]=="--test"){
  if(Target("192.168.1.108","").Port!=80||Target("192.168.1.108","81").Port!=81||Target("192.168.1.108:8080","8080").Port!=8080||Target("10.0.0.1","65535").Port!=65535)return 6;
 foreach(string badPort in new[]{"0","-1","65536","abc","123456"}){try{Target("192.168.1.108",badPort);return 7;}catch{}}
 try{Target("192.168.1.108:81","82");return 8;}catch{}
 if(!CheckPlugins())return 4;
 if(Target("192.168.1.108:8080").Port!=8080||Match("PLUGINS_CLASSID='111'")||!Match("var PLUGINS_CLASSID = '"+cls+"';"))return 1;
 foreach(string bad in new[]{"1.1.1.1","192.168.1.108@bad","192.168.1.108:0"}){try{Target(bad);return 2;}catch{}}
 using(var form=new CameraLoginWeb()){form.Show();Application.DoEvents();if(form.brand.Items.Count<3||form.Width<440)return 3;}
 return 0;}
 Application.Run(new CameraLoginWeb());return 0;
 }
}








