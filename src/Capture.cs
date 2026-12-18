using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using P=System.IntPtr;
partial class Note {
 P pic,shade;
 int pw,ph;
 double ratio=1;
 bool saved,drag;
 Pt begin,end;
 const uint Copy=0xcc0020;
 [DllImport("msimg32")]static extern bool AlphaBlend(P dst,int x,int y,int w,int h,P src,int a,int b,int sw,int sh,uint fn);
 static void CaptureScreen(){
  if(overlay!=null)return;Dismiss();
  int x=GetSystemMetrics(76),y=GetSystemMetrics(77),w=GetSystemMetrics(78),hh=GetSystemMetrics(79);
  P deskdc=GetDC(Z),mem=CreateCompatibleDC(deskdc),bmp=CreateCompatibleBitmap(deskdc,w,hh),old=SelectObject(mem,bmp);
  bool ok=bmp!=Z&&BitBlt(mem,0,0,w,hh,deskdc,x,y,Copy|0x40000000);
  SelectObject(mem,old);DeleteDC(mem);ReleaseDC(Z,deskdc);
  if(!ok){if(bmp!=Z)DeleteObject(bmp);Error(Z,"无法读取屏幕，请重试。");return;}
  Note n=new Note();n.type=Crop;n.pic=bmp;n.pw=w;n.ph=hh;n.pinned=true;
  n.Make(x,y,w,hh);overlay=n;n.Activate();SetCursor(cross);
 }
 R Choice(){return new R(Math.Min(begin.x,end.x),Math.Min(begin.y,end.y),Math.Max(begin.x,end.x),Math.Max(begin.y,end.y));}
 void DrawCrop(P dc){
  P mem=CreateCompatibleDC(dc),old=SelectObject(mem,pic);
  if(shade==Z){
   shade=CreateCompatibleBitmap(dc,wid,hei);P d=CreateCompatibleDC(dc),o=SelectObject(d,shade);
   Fill(d,Full(),RGB(0x102422));AlphaBlend(d,0,0,wid,hei,mem,0,0,wid,hei,0xAC0000);
   SelectObject(d,o);DeleteDC(d);
  }
  SelectObject(mem,shade);BitBlt(dc,0,0,wid,hei,mem,0,0,Copy);SelectObject(mem,pic);
  if(drag){
   R r=Choice();int b=Math.Max(1,D(2));
   Fill(dc,new R(r.x-b,r.y-b,r.r+b,r.b+b),RGB(0x38E6BD));BitBlt(dc,r.x,r.y,r.W,r.H,mem,r.x,r.y,Copy);
   int x=Limit(r.x,0,wid-D(144)),y=r.y>D(40)?r.y-D(38):r.b+D(6);
   R info=new R(x,y,x+D(144),y+D(30));Box(dc,info,ink,D(5));Label(dc,info,r.W+" × "+r.H,body,0xffffff,1);
  }else{
   Pt pt;GetCursorPos(out pt);R a=Work(pt),b=Bounds(h);int x=(a.x+a.r)/2-b.x,y=a.y-b.y+D(30);
   R r=new R(x-D(160),y,x+D(160),y+D(42));Box(dc,r,ink,D(10));Label(dc,r,"拖动框选截图    ·    Esc 或右键取消",body,0xffffff,1);
  }
  SelectObject(mem,old);DeleteDC(mem);
 }
 bool CropInput(int m,P w,int x,int y){
  if(m==0x20){SetCursor(cross);return true;}
  if(m==0x204||m==256&&(int)w==27||m==0x215&&drag){drag=false;Close();return true;}
  if(m==6&&X(w)==0&&!closing){PostMessage(h,16,Z,Z);return true;}
  if(m==0x201){drag=true;begin=end=new Pt(x,y);SetCapture(h);Redraw();return true;}
  if(m==0x200||m==0x202){
   if(!drag)return true;end=new Pt(Limit(x,0,wid),Limit(y,0,hei));Redraw();
   if(m==0x202){
    drag=false;ReleaseCapture();R r=Choice(),a=Bounds(h);P selected=Z;
    if(r.W>=3&&r.H>=3){
     P dc=GetDC(Z),mem=CreateCompatibleDC(dc),src=CreateCompatibleDC(dc);
     selected=CreateCompatibleBitmap(dc,r.W,r.H);P o=SelectObject(mem,selected),s=SelectObject(src,pic);
     bool ok=selected!=Z&&BitBlt(mem,0,0,r.W,r.H,src,r.x,r.y,Copy);
     SelectObject(mem,o);SelectObject(src,s);DeleteDC(src);DeleteDC(mem);ReleaseDC(Z,dc);
     if(!ok){DeleteObject(selected);selected=Z;}
    }
    Close();if(selected!=Z)PhotoWindow(selected,r.W,r.H,a.x+r.x,a.y+r.y,null);
   }return true;
  }
  return m==0x20a;
 }
 static void PhotoWindow(P bitmap,int w,int h,int x,int y,string file){
  Note n=new Note();n.type=Photo;n.pic=bitmap;n.pw=w;n.ph=h;n.pinned=true;n.path=file;
  R work=Work(new Pt(x,y));n.ratio=n.ClampRatio(1,work);
  n.Make(x,y,(int)Math.Round(w*n.ratio),(int)Math.Round(h*n.ratio));n.Activate();
 }
 double ClampRatio(double v,R a){
  double max=Math.Min(40,Math.Min(a.W/(double)pw,a.H/(double)ph)),min=Math.Min(max,Math.Max(110.0/pw,39.0/ph));
  return Math.Max(min,Math.Min(max,v));
 }
 void ScalePhoto(double v){
  R b=Bounds(h);Pt c=new Pt(b.x+b.W/2,b.y+b.H/2);ratio=ClampRatio(v,Work(c));
  wid=Math.Max(1,(int)Math.Round(pw*ratio));hei=Math.Max(1,(int)Math.Round(ph*ratio));Fit(c.x-wid/2,c.y-hei/2);
 }
 void DrawPic(P d){
  P src=CreateCompatibleDC(d),old=SelectObject(src,pic);SetStretchBltMode(d,4);SetBrushOrgEx(d,0,0,Z);
  StretchBlt(d,0,0,wid,hei,src,0,0,pw,ph,Copy);SelectObject(src,old);DeleteDC(src);
  if(saved){R r=new R(0,Math.Max(0,hei-D(34)),wid,hei);Fill(d,r,ink);Label(d,r,"截图已保存",small,0xffffff,1);}
 }
 void SavePhoto(){
  if(path==null||!File.Exists(path)){
   string dest=Folder(true);Directory.CreateDirectory(dest);
   string name="截图_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");string f=Path.Combine(dest,name+".png");
   for(int i=1;File.Exists(f);i++)f=Path.Combine(dest,name+"_"+i+".png");
   using(Bitmap bitmap=Bitmap.FromHbitmap(pic))using(FileStream fs=new FileStream(f,FileMode.CreateNew,FileAccess.Write)){bitmap.Save(fs,ImageFormat.Png);}
   path=f;Atomic(Path.Combine(root,Path.GetFileNameWithoutExtension(f)+".pngref"),path);
  }
  saved=true;SetTimer(h,(P)2,1350,Z);Redraw();
 }
 static void RestorePhoto(string file){
  foreach(Note n in windows.Values)if(n.type==Photo&&n.path==file){n.Activate();return;}
  Pt pt;GetCursorPos(out pt);R a=Work(pt);
  using(Bitmap image=new Bitmap(file)){PhotoWindow(image.GetHbitmap(),image.Width,image.Height,a.x+40,a.y+40,file);}
 }
}

