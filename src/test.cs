using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using P=System.IntPtr;
class Verify{[STAThread]public static void Main(){Note.VerifyAll();}}
partial class Note{
 static void Check(bool good,string label){Console.WriteLine((good?"PASS ":"FAIL ")+label);if(!good)throw new Exception(label);}
 [DllImport("user32")]static extern bool PrintWindow(P h,P dc,int flags);
 [DllImport("user32")]static extern int GetGuiResources(P h,int mode);
 [DllImport("kernel32")]static extern P GetCurrentProcess();
 void Snapshot(string f){
  using(Bitmap pic=new Bitmap(wid,hei)){
   using(Graphics d=Graphics.FromImage(pic)){P p=d.GetHdc();if(type==Paper)PrintWindow(h,p,2);else Paint(p);d.ReleaseHdc(p);}pic.Save(f+".png");
  }
 }
 static void TypeLine(P e,string s){foreach(char c in s)S(e,0x102,c);}
 static bool KeyTest(P e,int k,bool shift=false,bool alt=false){
  Msg msg=new Msg();msg.h=e;msg.m=alt?260:256;msg.w=(P)k;
  return ListKey(msg,shift,false,alt);
 }
 void VerifyLists(){
  SetWindowText(e,"");TypeLine(e,"1. 阅读论文");
  Check(KeyTest(e,13)&&Text(e)=="1. 阅读论文\r\n2. ","Enter creates 2");
  Check(KeyTest(e,9)&&Text(e).EndsWith("    1.1 "),"Tab creates 1.1");
  TypeLine(e,"研究背景");Check(KeyTest(e,13)&&Text(e).EndsWith("1.2 "),"Enter creates 1.2");
  TypeLine(e,"实验方法");KeyTest(e,13);
  Check(KeyTest(e,9,true)&&Text(e).EndsWith("\r\n2. "),"Shift Tab returns 2");
  TypeLine(e,"联系教授");KeyTest(e,13);KeyTest(e,9);TypeLine(e,"查找邮箱");
  string two=Text(e);Check(two=="1. 阅读论文\r\n    1.1 研究背景\r\n    1.2 实验方法\r\n2. 联系教授\r\n    2.1 查找邮箱","two complete groups");
  Snapshot("numbering");
  int pos=two.IndexOf("联系教授");S(e,0xb1,pos,pos);KeyTest(e,38,false,true);
  Check(Text(e)=="1. 联系教授\r\n    1.1 查找邮箱\r\n2. 阅读论文\r\n    2.1 研究背景\r\n    2.2 实验方法","move parent and children");
  KeyTest(e,40,false,true);Check(Text(e)==two,"reverse group move");
  pos=two.IndexOf("研究背景");S(e,0xb1,pos,pos);KeyTest(e,40,false,true);
  Check(Text(e).Contains("1.1 实验方法\r\n    1.2 研究背景"),"move sibling");
  S(e,0x304);Check(Text(e)==two,"native undo group edit");
  pos=two.IndexOf("研究背景")+4;S(e,0xb1,pos,pos);KeyTest(e,13);
  Check(Text(e).Contains("1.2 \r\n    1.3 实验方法"),"insert in middle");
  S(e,0x304);Check(Text(e)==two,"undo insertion");
  pos=two.Length;S(e,0xb1,pos,pos);KeyTest(e,13);KeyTest(e,13);Check(Text(e).EndsWith("\r\n3. "),"empty sub exits to next parent");
  KeyTest(e,13);Check(Text(e)==two+"\r\n","empty main exits");
  SetWindowText(e,"");TypeLine(e,"１。　中文");KeyTest(e,13);Check(Text(e)=="1. 中文\r\n2. ","fullwidth prefix");
  SetWindowText(e,"");TypeLine(e,"1. first");KeyTest(e,9);Check(Text(e)=="1. first\r\n    1.1 ","direct child on first line");
  KeyTest(e,9);Check(Text(e)=="1. first\r\n    1.1 ","no third level");
  SetWindowText(e,"");TypeLine(e,"1. abc");for(int j=2;j<=12;j++){KeyTest(e,13);TypeLine(e,"abc");}
  Check(Text(e).EndsWith("12. abc"),"two digit list");
  foreach(string s in new[]{"普通内容","1.00 元","2026. 备注","1.无空格","1.2.3 版本","3.14"}){
   SetWindowText(e,"");TypeLine(e,s);Check(!KeyTest(e,13),"ordinary text unaffected "+s.Length);
  }
  SetWindowText(e,"");TypeLine(e,"1. abc");Check(!KeyTest(e,13,true),"Shift Enter");
  SetWindowText(e,"");dirty=false;
 }
 public static void VerifyAll(){
  Init();root=Path.Combine(root,Guid.NewGuid().ToString("N"));desk=Path.Combine(root,"desktop");Directory.CreateDirectory(desk);
  bound=RegisterHotKey(Z,HotId,0x4002,32);Console.WriteLine("Ctrl+Space available "+bound+" error "+Marshal.GetLastWin32Error());
  if(bound){UnregisterHotKey(Z,HotId);Check(RegisterHotKey(Z,HotId,0x4002,32),"hotkey release");UnregisterHotKey(Z,HotId);}
  bound=true;Note a=Open(null,null);Check(a.h!=Z&&a.e!=Z&&GetFocus()==a.e,"native edit focus");a.Pin();
  Check(Text(a.h)=="Pinleaf"&&DataFolder=="桌面随手记-DYJ","Pinleaf title and compatible profile directory");
  Console.WriteLine(a.wid+"x"+a.hei+" scale "+a.scale+" visible "+a.visible+" height "+Bounds(a.e).H);
  a.VerifyLists();
  SetWindowText(a.e,"1. 整理论文插图");S(a.e,0xb1,-1,-1);int k=GetWindowTextLength(a.e);S(a.e,0xb1,k,k);S(a.e,0x102,13);
  Check(Text(a.e).EndsWith("2. "),"auto number");
  SText(a.e,0xc2,(P)1,"对比两组数据");a.Arrange(0);SText(a.e,0xc2,(P)1,"记录实验想法");a.Snapshot("paper");
  string src=Text(a.e);a.Arrange(-1);Check(Text(a.e)=="1. 整理论文插图\r\n2. 记录实验想法\r\n3. 对比两组数据","move up");a.Arrange(1);Check(Text(a.e)==src,"move down");
  a.Arrange(0);a.Arrange(0);Check(Text(a.e)==src+"\r\n","exit numbering");
  SetWindowText(a.e,src);a.SizePaper();a.ChangeColor(2);int w=a.wid;a.Wheel(120,false);Check(a.wid>w,"zoom");a.Wheel(-120,false);Check(a.wid==w,"zoom back");
  Note b=Open(null,a);b.Pin();Check(Count()==2&&b.pinned&&a.pinned,"multiple pins");
  string longNote=new string('a',10000);SText(b.e,0xc2,(P)1,longNote);Console.WriteLine("long "+b.lines+" "+b.hei+" of "+b.area.H);Check(b.lines>10&&b.hei<=b.area.H*0.7,"70% limit");b.Wheel(-120,true);Check((int)S(b.e,0xce)>0,"scroll");S(b.e,0xb1,0,-1);SText(b.e,0xc2,(P)1,"");Check(b.hei==b.D(228),"shrink");b.Close();
  Check(Directory.GetFiles(root,"*.txt").Length==0,"no blank files");
  Check(a.Save(false),"save");
  S(a.e,0xb1,0,-1);SText(a.e,0xc2,(P)1,"中文 test");a.Handle(0x113,(P)1,Z);Check(File.ReadAllText(a.path)=="中文 test","timer autosave modified text");S(a.e,0xb1,0,-1);SText(a.e,0xc2,(P)1,src);a.Save(true);string file=a.path;Check(File.ReadAllText(file)==src,"utf8 roundtrip");b=Open(null,a);a.Close();b.Popup(History);panel.Snapshot("history");Check(panel.list.Count==1,"history");panel.PanelClick(10);
  a=Open(file,b);Check(a.col==2&&a.pinned&&Text(a.e)==src&&Count()==2,"reopen without duplicate");b.Popup(Prefs);panel.Snapshot("settings");Check(panel!=null,"settings");
  Check(Path.GetDirectoryName(a.path)==Path.Combine(desk,"随手记","文字便签")&&File.Exists(Meta(a.path))&&!File.Exists(Path.ChangeExtension(a.path,"json")),"desktop text private metadata");
  panel.PanelClick(21);panel.PanelClick(32);Check(b.style==1&&b.col==2&&a.style==0,"independent appearance");panel.Snapshot("officePrefs");
  panel.PanelClick(41);Check(defaultStyle==1&&defaultColor==2,"global default");
  for(int pg=1;pg<=4;pg++){panel.PanelClick(pg+100);panel.Snapshot("pref"+pg);}
  panel.PanelClick(102);
  bound=false;foreach(int vk in new int[]{119,113,76,81,88,53,80}){bool result=RegisterHotKey(Z,HotId,0x4006,vk);int error=Marshal.GetLastWin32Error();Console.WriteLine("ctrl shift "+vk+" "+result+" "+error);if(result){UnregisterHotKey(Z,HotId);panel.Bind(6,vk);Check(bound&&Read(Path.Combine(root,"settings.json")).Contains(vk.ToString()),"settings persist");UnregisterHotKey(Z,HotId);break;}}
  if(!bound){panel.Bind(6,119);Check(hotError==5&&Read(Path.Combine(root,"settings.json")).Contains("119"),"settings under restricted session");Msg msg=new Msg();msg.m=256;msg.h=a.e;msg.w=(P)119;Check(LocalKey(msg,6)&&!LocalKey(msg,1),"foreground shortcut matching");panel.Snapshot("settingsRestricted");}
  Dismiss();Note fresh=Open(null,a);Check(fresh.style==1&&fresh.col==2,"fresh note follows defaults");SText(fresh.e,0xc2,(P)1,"1. 阅读论文\r\n    1.1 研究背景\r\n    1.2 实验方法\r\n2. 联系教授");fresh.Snapshot("office");fresh.Save(true);string stored=fresh.path;fresh.Close();fresh=Open(stored,a);Check(fresh.style==1&&fresh.col==2,"restore C from metadata");fresh.Close();
  int before=GetGuiResources(GetCurrentProcess(),0);
  for(int j=0;j<20;j++){Note n=Open(null,a);n.ChangeColor(j%5);n.Wheel(120,false);n.Close();}
  Console.WriteLine("GDI "+before+" -> "+GetGuiResources(GetCurrentProcess(),0));
  Check(GetGuiResources(GetCurrentProcess(),0)<before+6,"GDI cleanup");
  using(Bitmap bm=new Bitmap(500,300)){
   using(Graphics g=Graphics.FromImage(bm)){g.Clear(ColorForTest());g.FillRectangle(Brushes.Coral,100,50,100,100);}
   Note c=new Note();c.type=Crop;c.pinned=true;c.pic=bm.GetHbitmap();c.pw=500;c.ph=300;c.Make(100,100,500,300);overlay=c;c.Activate();
   c.CropInput(0x201,Z,280,200);c.CropInput(0x200,Z,40,20);c.Snapshot("selection");c.CropInput(0x202,Z,40,20);
   Note p=null;foreach(Note n in windows.Values)if(n.type==Photo)p=n;
   Check(p!=null&&p.pw==240&&p.ph==180&&p.pinned,"reverse rectangle crop and pin");p.Wheel(120,false);p.showtools=true;p.Snapshot("photo");
   Check(Directory.GetFiles(desk).Length==0,"temporary screenshot RAM");p.SavePhoto();string png=p.path;Check(Path.GetDirectoryName(png)==Path.Combine(desk,"随手记","截图"),"desktop image folder");p.Close();
   using(Bitmap outp=new Bitmap(png)){Check(outp.Width==240&&outp.Height==180&&outp.GetPixel(80,50).R==255&&outp.GetPixel(80,50).G==127,"original PNG pixels");}
   RestorePhoto(png);RestorePhoto(png);Check(Count()==3,"reopen PNG once");
   PhotoWindow(bm.GetHbitmap(),500,300,130,110,null);Check(Count()==4,"multiple pinned images");
  }
  b.Popup(History);panel.PanelClick(3);Check(panel.list.Count==1,"PNG history");Dismiss();
  string legacyFile=Path.Combine(root,"20261201_102111_203_e333bd03.txt");
  File.WriteAllText(legacyFile,"旧版测试，保留原位置");
  File.WriteAllText(Path.ChangeExtension(legacyFile,"json"),"{\"color\":3,\"pin\":1}");
  Note legacy=Open(legacyFile,b);Check(legacy.style==0&&legacy.col==3&&legacy.pinned&&Text(legacy.e)=="旧版测试，保留原位置","legacy text, theme and pin");legacy.Close();
  string otherText=Path.Combine(root,"自选 A 文字收纳"),otherImages=Path.Combine(root,"自选 B 图片收纳");
  SetFolder(false,otherText);SetFolder(true,otherImages);
  string temp=Path.Combine(root,"file.tmp");File.WriteAllText(temp,"test");try{SetFolder(false,temp);throw new Exception("accepted invalid path");}catch(IOException){}
  Check(Folder(false)==otherText,"invalid folder preserves settings");
  int savedKey=key;mod=0;key=0;defaultColor=defaultStyle=0;textFolder=imageFolder="";ReadSettings();
  Check(Folder(false)==otherText&&Folder(true)==otherImages&&key==savedKey&&defaultColor==2&&defaultStyle==1,"restart preserves paths, style and hotkey");
  Note custom=Open(null,b);SText(custom.e,0xc2,(P)1,"新建内容");custom.Close();
  Check(File.ReadAllText(custom.path)=="新建内容"&&Path.GetDirectoryName(custom.path)==otherText,"new note switched");
  File.WriteAllText(Path.Combine(otherText,"unrelated.txt"),"不属于随手记");
  using(Bitmap bm=new Bitmap(201,100)){PhotoWindow(bm.GetHbitmap(),201,100,180,190,null);}
  foreach(Note pn in new List<Note>(windows.Values))if(pn.type==Photo&&pn.path==null){pn.SavePhoto();Check(Path.GetDirectoryName(pn.path)==otherImages,"new PNG switched");pn.Close();break;}
  b.Popup(History);Check(panel.list.Count==4&&panel.list.Exists(item=>item.path==legacyFile)&&panel.list.Exists(item=>item.path==custom.path)&&panel.list.Exists(item=>item.path==file),"legacy + previous + new history excludes unrelated");
  panel.PanelClick(3);Check(panel.list.Count==2,"old and new PNG history");Dismiss();
  b.Popup(Prefs);panel.PanelClick(101);panel.PanelClick(52);panel.PanelClick(55);Dismiss();ReadSettings();
  Check(Folder(false)==Path.Combine(desk,"随手记","文字便签")&&Folder(true)==Path.Combine(desk,"随手记","截图")&&File.Exists(custom.path)&&File.Exists(legacyFile),"restore defaults without moving files");
  Check(Directory.GetFiles(Folder(false),"*.json").Length==0&&Directory.GetFiles(Folder(false),"*.txt").Length==2,"clean desktop hierarchy");
  foreach(Note n in new List<Note>(windows.Values))n.Close();Check(windows.Count==0&&edits.Count==0,"clean exit");
 }
 static System.Drawing.Color ColorForTest(){return System.Drawing.Color.LightSeaGreen;}
}








