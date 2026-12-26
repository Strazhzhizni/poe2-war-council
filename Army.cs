using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
class Army:Form{
[DllImport("user32.dll")] static extern bool SetProcessDPIAware();
[DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
[DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
WebView2 web=new WebView2();Button capture=new Button();bool qa,ready;
string url=new Uri(Path.GetFullPath(@"..\Army.html")).AbsoluteUri;
void BindKey(Button button,int id,int fallback,string label){
var group=new Panel{Dock=DockStyle.Top,Height=44};
Controls.Remove(button);button.Dock=DockStyle.Fill;
var list=new ComboBox{Dock=DockStyle.Right,Width=132,DropDownStyle=ComboBoxStyle.DropDownList,Font=button.Font,AccessibleName=label};
group.Controls.Add(button);group.Controls.Add(list);Controls.Add(group);
list.Items.Add("Off");for(int i=1;i<=11;i++)list.Items.Add("F"+i);
string file="key"+id+".txt";int value=fallback;
if(File.Exists(file)&&(!int.TryParse(File.ReadAllText(file),out value)||value<0||value>11))value=fallback;
list.SelectedIndexChanged+=delegate{
UnregisterHotKey(Handle,id);
int k=list.SelectedIndex;
if(k>0&&!RegisterHotKey(Handle,id,0x4000,(uint)((int)Keys.F1+k-1))){list.SelectedIndex=0;button.Text=label+" • F"+k+" in use, choose another";return;}
button.Text="Capture • "+label+(k==0?"":"   F"+k);
try{File.WriteAllText(file,k.ToString());}catch{button.Text+=" (session only)";}
};
list.SelectedIndex=value;
}
void Snap(bool enemy=false){
if(!ready||qa)return;
try{
var area=enemy?new Rectangle(710,380,480,375):new Rectangle(960,330,440,410);
if(Bounds.IntersectsWith(area)&&WindowState!=FormWindowState.Minimized){MessageBox.Show("Move this window outside the capture area or minimize it and use the hotkey.");return;}
using(var bmp=new Bitmap(area.Width,area.Height))
using(var g=Graphics.FromImage(bmp))
using(var bytes=new MemoryStream()){
g.CopyFromScreen(area.Location,Point.Empty,area.Size);
bmp.Save(bytes,System.Drawing.Imaging.ImageFormat.Png);
web.CoreWebView2.PostWebMessageAsString((enemy?"E:":"")+Convert.ToBase64String(bytes.ToArray()));}}
catch(Exception e){MessageBox.Show(e.Message);}}
protected override void WndProc(ref Message m){if(m.Msg==0x312&&m.WParam.ToInt32()==82){Snap(true);return;}if(m.Msg==0x312&&m.WParam.ToInt32()==81){Snap();return;}base.WndProc(ref m);}
Army(bool test){
qa=test;Text="War Council AI";StartPosition=FormStartPosition.Manual;
var screen=Screen.AllScreens.Length>1?Screen.FromPoint(new Point(-600,500)):Screen.PrimaryScreen;
Bounds=new Rectangle(screen.WorkingArea.X+15,screen.WorkingArea.Y+20,Math.Min(1250,screen.WorkingArea.Width-30),screen.WorkingArea.Height-40);
if(qa){Opacity=0;ShowInTaskbar=false;}
web.Dock=DockStyle.Fill;Controls.Add(web);capture.Dock=DockStyle.Top;capture.Height=46;capture.Enabled=false;capture.Font=new Font("Segoe UI",11);capture.Text="Loading…";Controls.Add(capture);capture.Click+=delegate{Snap();};
var enemy=new Button{Dock=DockStyle.Top,Height=42,Font=capture.Font,Text="Capture enemy"};Controls.Add(enemy);enemy.Click+=delegate{Snap(true);};
FormClosed+=delegate{UnregisterHotKey(Handle,82);UnregisterHotKey(Handle,81);};
Shown+=async delegate{
try{
var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WarCouncilPublic",qa?"Check":"Profile"));
await web.EnsureCoreWebView2Async(env);
var core=web.CoreWebView2;
core.NavigationStarting+=(s,e)=>{if(!e.Uri.Split('#')[0].Equals(url,StringComparison.OrdinalIgnoreCase)&&!e.Uri.Split('#')[0].Equals(url.Replace("Army.html","Army.ru.html"),StringComparison.OrdinalIgnoreCase))e.Cancel=true;};
core.NewWindowRequested+=(s,e)=>{e.Handled=true;if(e.Uri.StartsWith("https://poe2db.tw/")||e.Uri.StartsWith("https://poexile.com/"))System.Diagnostics.Process.Start(e.Uri);};
core.NavigationCompleted+=delegate{if(ready)return;ready=true;if(!qa){BindKey(capture,81,6,"Reserve / Резерв");BindKey(enemy,82,7,"Enemy / Противник");}if(qa){foreach(string file in new[]{"13_b.png","14_b.png"})core.PostWebMessageAsString(Convert.ToBase64String(File.ReadAllBytes(file)));core.PostWebMessageAsString("E:"+Convert.ToBase64String(File.ReadAllBytes("foe15.png")));}capture.Enabled=true;};
core.DocumentTitleChanged+=delegate{if(qa&&core.DocumentTitle.StartsWith("RESULT")){File.WriteAllText("result.txt",core.DocumentTitle);Close();}};
core.Navigate(url+(qa?"#nativeTest":""));
if(qa){var timer=new Timer();timer.Interval=18000;timer.Tick+=delegate{timer.Stop();Close();};timer.Start();}
}catch(Exception ex){if(qa)File.WriteAllText("result.txt",ex.Message);else MessageBox.Show(ex.Message);Close();}};
}
[STAThread]static void Main(string[] args){Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new Army(args.Length>0));}
}

