using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using P=System.IntPtr;
[assembly:System.Reflection.AssemblyTitle("Pinleaf")]
[assembly:System.Reflection.AssemblyProduct("Pinleaf")]
[assembly:System.Reflection.AssemblyCopyright("制作者：Epiphany00100")]
[assembly:System.Reflection.AssemblyCompany("Epiphany00100")]
[assembly:System.Reflection.AssemblyVersion("1.2.0.0")]
partial class Note:Native {
 const string Name="Pinleaf",DataFolder="桌面随手记-DYJ",Cls="DYJ.QuickNotes.1";
 const int HotId=0x3140;
 static P inst,hand,arrow,cross,oldEdit;
 static Proc handle=Win, editproc=Edit;
 static readonly Dictionary<P,Note> windows=new Dictionary<P,Note>();
 static readonly Dictionary<P,Note> edits=new Dictionary<P,Note>();
 static readonly int[] colors={RGB(0xDEFAE8),RGB(0xFFF4C5),RGB(0xE1F0FF),RGB(0xFDE7EF),RGB(0xFFFFFF)};
 static readonly string[] names={"薄荷绿","淡黄","淡蓝","淡粉","白色"};
 static readonly int ink=RGB(0x183A32),teal=RGB(0x008775),gray=RGB(0x587069),pale=RGB(0xD8F1E7),red=RGB(0xBF4448);
 static string root,desk;
 static int mod=2,key=32;static bool bound;static int hotError;
 static Note panel,overlay;

 const int Paper=0,Photo=1,History=2,Prefs=3,Crop=4;
 int type,col,zoom=100,hover=-1,pressed=-1,wid,hei,scrollDelta;
 double scale;
 P h,e,brush,body,icons,small,title;
 R area;
 Note owner;
 bool pinned,dirty,layout,closing,showtools,listen;
 string path;
 int D(double v){return (int)Math.Round(v*scale);}
 R Rect(double x,double y,double r,double b){return new R(D(x),D(y),D(r),D(b));}
 R Full(){return new R(0,0,wid,hei);}
 int Color{get{return type==Paper&&style==0?colors[col]:0xffffff;}}
 static void Error(P h,string msg){MessageBox(h,msg,Name,0x30);}
 static void Atomic(string path,string text){
  Directory.CreateDirectory(Path.GetDirectoryName(path));string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{File.WriteAllText(tmp,text,new UTF8Encoding(true));if(!MoveFileEx(tmp,path,9))throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());}
  finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 static int Num(string s,string key,int fallback){
  int i=s.IndexOf("\""+key+"\":",StringComparison.Ordinal);if(i<0)return fallback;
  i+=key.Length+3;int j=i;while(j<s.Length&&(s[j]=='-'||char.IsDigit(s[j])))j++;
  int v;return int.TryParse(s.Substring(i,j-i),out v)?v:fallback;
 }
 static string Read(string f){try{return File.ReadAllText(f);}catch{return "";}}
 static int Count(){int n=0;foreach(Note a in windows.Values)if(a.type<=Photo)n++;return n;}
 static void Init(){
  inst=GetModuleHandle(null);arrow=LoadCursor(Z,(P)32512);hand=LoadCursor(Z,(P)32649);cross=LoadCursor(Z,(P)32515);
  WC wc=new WC();wc.proc=handle;wc.inst=inst;wc.icon=LoadIcon(inst,(P)32512);wc.cursor=arrow;wc.name=Cls;
  if(RegisterClass(ref wc)==0)throw new Exception("窗口初始化失败。");
  root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),DataFolder);
  desk=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
  #if TEST
  root=Path.GetFullPath("testdata");desk=Path.Combine(root,"desktop");Directory.CreateDirectory(desk);
  #endif
  ReadSettings();
 }
 [STAThread]static void Main(){
  bool first;using(Mutex mux=new Mutex(true,@"Local\DYJ.notes.1",out first)){
   if(!first){for(int i=0;i<35;i++){P other=FindWindow(Cls,null);if(other!=Z){PostMessage(other,0x8001,Z,Z);return;}Thread.Sleep(15);}return;}
   try{
    Init();Note firstNote=Open(null,null);PostMessage(firstNote.h,0x8005,Z,Z);
    TryHotkey(mod,key);if(!bound)firstNote.Redraw();
    Msg m;while(GetMessage(out m,Z,0,0)>0){
     if(m.m==0x312&&m.w==(P)HotId){if(panel==null||!panel.listen)CaptureScreen();continue;}
     if(!bound&&LocalKey(m,Modifiers())){if(((long)m.l&0x40000000)==0)CaptureScreen();continue;}
     if(panel!=null&&panel.type==Prefs&&m.h==panel.h&&(m.m==256||m.m==260)&&!(m.m==260&&(int)m.w==115&&Held(18))){panel.Key((int)m.w);continue;}
     if(m.m==256&&(int)m.w==27&&panel!=null){Dismiss();continue;}
     if((m.m==256||m.m==260)&&ListKey(m,Held(16),Held(17),Held(18)))continue;
     TranslateMessage(ref m);DispatchMessage(ref m);
    }
   }catch(Exception ex){Error(Z,ex.Message);}finally{if(bound)UnregisterHotKey(Z,HotId);}
  }
 }
 static Note Open(string f,Note from){
  if(f!=null)foreach(Note found in windows.Values)if(found.path==f&&found.type==Paper){found.Activate();return found;}
  Note n=new Note();n.type=Paper;n.path=f;n.style=defaultStyle;n.col=defaultColor;string text="",meta="";
  if(f!=null){text=File.ReadAllText(f);meta=Read(Meta(f));n.style=Limit(Num(meta,"style",0),0,1);n.col=Limit(Num(meta,"color",0),0,4);n.zoom=Limit(Num(meta,"zoom",100),65,240);n.pinned=Num(meta,"pin",0)==1;}
  Pt pt;GetCursorPos(out pt);R a=Work(pt);int x,y;
  n.scale=GetDpiForSystem()/96.0*n.zoom/100;
  x=a.x+(a.W-n.D(340))/2;y=a.y+(a.H-n.D(228))/2;
  if(from!=null){R r=Bounds(from.h);x=r.x+n.D(32);y=r.y+n.D(36);}
  x=Num(meta,"x",x);y=Num(meta,"y",y);
  n.Make(x,y,340,228);n.e=CreateWindowEx(0,"EDIT","",0x50001044,0,0,1,1,n.h,(P)1,inst,Z);
  if(n.e==Z)throw new Exception("无法创建输入框。");
  edits.Add(n.e,n);P prev=SetWindowLongPtr(n.e,-4,Marshal.GetFunctionPointerForDelegate(editproc));if(oldEdit==Z)oldEdit=prev;
  n.layout=true;S(n.e,0xc5,1048576);n.Fonts();if(text.Length>0)SetWindowText(n.e,text);n.layout=false;
  n.SizePaper();n.Activate();n.dirty=false;return n;
 }
 void Make(int x,int y,int w,int height){
  bool popup=type>=History;
  if(type!=Crop){
   area=Work(new Pt(x+10,y+10));scale=GetDpiForSystem()/96.0*zoom/100;
   wid=type==Photo?w:D(w);hei=type==Photo?height:D(height);
   x=Limit(x,area.x,area.r-wid);y=Limit(y,area.y,area.b-hei);
  }else{wid=w;hei=height;scale=GetDpiForSystem()/96.0;}
  
  h=CreateWindowEx((uint)((popup?0x80:0x40000)|(pinned?8:0)),Cls,Name,0x82000000,x,y,wid,hei,owner==null?Z:owner.h,Z,inst,Z);
  if(h==Z)throw new Exception("创建窗口失败。");
  windows[h]=this;scale=GetDpiForWindow(h)/96.0*zoom/100;
  if(type!=Paper){Fonts();if(type!=Crop&&type!=Photo){wid=D(w);hei=D(height);Fit(x,y);}}
 }
 void Fonts(){
  P prev=body;
  body=Font(D(type==Paper?18:15));if(e!=Z){SFont();}if(prev!=Z)DeleteObject(prev);
  if(icons!=Z){DeleteObject(icons);DeleteObject(small);DeleteObject(title);}
  icons=Font(D(17),true);small=Font(D(12));title=Font(D(17),false,600);
  if(brush!=Z)DeleteObject(brush);brush=CreateSolidBrush(Color);
 }
 void SFont(){SendMessage(e,0x30,body,Z);S(e,0xd3,3,0);}
 void Activate(){
  ShowWindow(h,IsIconic(h)?9:5);SetForegroundWindow(h);SetFocus(e!=Z?e:h);UpdateWindow(h);
 }
 void Redraw(){if(h!=Z)InvalidateRect(h,Z,false);}
 void Fit(int x,int y){
  area=Work(new Pt(x+wid/2,y+Math.Min(hei/2,50)));
  x=Limit(x,area.x,area.r-wid);y=Limit(y,area.y,area.b-hei);
  SetWindowPos(h,Z,x,y,wid,hei,0x14);
  if(type!=Photo&&type!=Crop){int d=D(24);SetWindowRgn(h,CreateRoundRectRgn(0,0,wid+1,hei+1,d,d),true);}
  Redraw();
 }
 int lines,visible;
 void SizePaper(){
  if(layout||e==Z||closing)return;layout=true;
  R r=Bounds(h);area=Work(new Pt(r.x+r.W/2,r.y+20));int width=Math.Min(D(340),area.W);
  int tw=width-D(40);R cur;GetClientRect(e,out cur);
  if(cur.W!=tw)SetWindowPos(e,Z,D(19),D(61),tw,Math.Max(cur.H,D(140)),0x14);
  lines=(int)S(e,0xba);int lh=Y(S(e,0xd6,0));int lineHeight=0;
  if(lines>1){int second=(int)S(e,0xbb,1);lineHeight=Y(S(e,0xd6,second))-lh;}
  if(lineHeight<=0||lineHeight>D(50))lineHeight=D(26);
  int max=(int)(area.H*.70);int desired=Math.Max(D(228),D(87)+lineHeight*Math.Min(lines,5000));
  int nh=Math.Min(max,desired);int th=nh-D(79);visible=Math.Max(1,th/lineHeight);
  if(width!=wid||hei!=nh||cur.W!=tw||cur.H!=th){
   wid=width;hei=nh;Fit(r.x,r.y);SetWindowPos(e,Z,D(19),D(61),tw,th,0x14);S(e,0xb7);
  }
  layout=false;Redraw();
 }
 void Later(bool textChanged=false){dirty|=textChanged;SetTimer(h,(P)1,450,Z);}
 bool Save(bool notify){
  if(type!=Paper||e==Z||closing)return true;
  bool newNote=path==null;
  try{
   string txt=Text(e);
   if(path==null&&string.IsNullOrWhiteSpace(txt)){dirty=false;return true;}
   if(path==null)path=Path.Combine(Folder(false),"便签_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,8)+".txt");
   R r=Bounds(h);if(!IsIconic(h)){
   Atomic(Meta(path),"{\"style\":"+style+",\"x\":"+r.x+",\"y\":"+r.y+",\"zoom\":"+zoom+",\"color\":"+col+",\"pin\":"+(pinned?1:0)+"}");}
   if(dirty||!File.Exists(path))Atomic(path,txt);
   if(!Legacy(path)&&!File.Exists(RefFile(path)))Atomic(RefFile(path),path);
   dirty=false;return true;
  }catch(Exception ex){if(newNote&&!File.Exists(path))path=null;if(notify)Error(h,"便签保存失败，窗口已保留。请在设置中检查文字便签保存位置。\n"+ex.Message);return false;}
 }
 void Close(bool remove=false){
  if(closing)return;
  if(type==Paper){
   if(remove){if((path!=null||GetWindowTextLength(e)>0)&&MessageBox(h,"确定永久删除这张便签吗？\n删除后无法恢复。",Name,0x134)!=6)return;
    try{if(path!=null){Forget(path);}}catch(Exception ex){Error(h,ex.Message);return;}
   }else if(!Save(true))return;
  }
  closing=true;if(panel!=null&&panel.owner==this)Dismiss();DestroyWindow(h);
 }
 void Cleanup(){
  closing=true;windows.Remove(h);if(e!=Z)edits.Remove(e);
  if(brush!=Z){DeleteObject(brush);DeleteObject(body);DeleteObject(title);DeleteObject(icons);DeleteObject(small);}
  if(pic!=Z)DeleteObject(pic);if(shade!=Z)DeleteObject(shade);
  if(panel==this)panel=null;if(overlay==this)overlay=null;
  if(windows.Count==0)PostQuitMessage(0);
 }
 void ChangeColor(int i){
  col=i;DeleteObject(brush);brush=CreateSolidBrush(Color);InvalidateRect(e,Z,true);Redraw();Later();
 }
 void Menu(){
  Pt p;GetCursorPos(out p);P menu=CreatePopupMenu();
  if(type==Paper){for(int i=0;i<5;i++)AppendMenu(menu,col==i?8:0,(P)(10+i),names[i]);}
  else{AppendMenu(menu,0,(P)20,"保存截图");AppendMenu(menu,0,(P)21,"原始大小");}
  AppendMenu(menu,0x800,Z,null);AppendMenu(menu,0,(P)22,pinned?"取消置顶":"置顶");AppendMenu(menu,0,(P)23,"关闭");
  int v=TrackPopupMenu(menu,0x102,p.x,p.y,0,h,Z);DestroyMenu(menu);
  if(v>=10&&v<15)ChangeColor(v-10);if(v==20)SavePhoto();if(v==21)ScalePhoto(1);if(v==22)Pin();if(v==23)Close();
 }
 void Pin(){pinned=!pinned;SetWindowPos(h,pinned?Top:Normal,0,0,0,0,0x13);Redraw();if(type==Paper)Later();}
 void Wheel(int delta,bool shift){
  if(type>=History){PanelWheel(delta);return;}
  scrollDelta+=delta;int steps=scrollDelta/120;scrollDelta%=120;if(steps==0)return;
  if(type==Photo){ScalePhoto(ratio*Math.Pow(1.12,steps));return;}
  if(shift){S(e,0xb6,0,-steps*3);Redraw();return;}
  R r=Bounds(h);area=Work(new Pt(r.x+r.W/2,r.y+10));
  double dpi=GetDpiForWindow(h)/96.0;
  int q=Limit(zoom+steps*10,65,Math.Min(240,(int)Math.Min(area.W/(3.4*dpi),area.H*.7/(2.28*dpi))));
  if(q==zoom)return;zoom=q;scale=dpi*zoom/100;layout=true;Fonts();layout=false;SizePaper();Later();
 }
}







