using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using P=System.IntPtr;
partial class Note {
 class Row{public string path,name,time;public int color;}
 List<Row> list;
 int first;bool images;
 static void Dismiss(){if(panel!=null){Note n=panel;panel=null;n.Close();}}
 void Popup(int kind){
  Dismiss();if(kind==History&&!Save(true))return;Note n=new Note();n.type=kind;n.owner=this;n.pinned=pinned;
  R r=Bounds(h);R work=Work(new Pt(r.x+r.W/2,r.y+20));
  int hh=kind==Prefs?460:Math.Max(190,Math.Min(465,(int)(work.H*96/GetDpiForWindow(h))-8));
  int ww=kind==Prefs?396:302,gap=D(8),px=(int)(ww*GetDpiForWindow(h)/96);
  int x=r.r+gap+px<=work.r?r.r+gap:Math.Max(work.x,r.x-gap-px);
  n.Make(x,r.y,ww,hh);panel=n;
  if(kind==History)n.LoadList();else n.FitPreferences();n.Activate();
 }
 int Capacity(){return Math.Max(1,(hei-D(125))/D(62));}
 void LoadList(){
  list=new List<Row>();Collect(images,list);
  first=Limit(first,0,list.Count==0?0:(list.Count-1)/Capacity()*Capacity());
 }
 void L(P d,int x,int y,int r,int b,string s,P f,int c,int fmt=0){Label(d,Rect(x,y,r,b),s,f,c,fmt);}
 int PanelHit(int x,int y){
  if(type==Prefs)return PrefHit(x,y);
  if(Rect(259,5,299,46).Has(x,y))return 1;
  if(Rect(14,48,149,82).Has(x,y))return 2;
  if(Rect(152,48,288,82).Has(x,y))return 3;
  if(y>hei-D(40)){if(x<D(75))return 4;if(x>D(225))return 5;return -1;}
  if(y<D(87))return -1;
  int i=(y-D(87))/D(62);
  if(i>=Capacity()||first+i>=list.Count)return -1;
  return 10+2*i+(!images&&x>D(252)?1:0);
 }
 void DrawPanel(P d){
  Fill(d,Full(),RGB(0xF6FBF8));
  if(type==Prefs){DrawPrefs(d);return;}
  L(d,18,5,250,46,"历史记录",title,ink);
  L(d,259,5,299,46,glyph[6],icons,hover==1?red:gray,1);
  if(list==null)return;
  Box(d,images?Rect(152,48,288,82):Rect(14,48,149,82),pale,D(8));
  L(d,14,48,149,82,"便签",body,images?gray:teal,1);L(d,152,48,288,82,"已保存截图",body,images?teal:gray,1);
  int cap=Capacity();
  if(list.Count==0)L(d,0,93,302,171,images?"还没有保存的截图":"还没有保存的便签",body,gray,1);
  for(int i=0;i<cap&&i+first<list.Count;i++){
   Row row=list[i+first];int y=87+i*62;bool hit=hover>=10&&(hover-10)/2==i;
   Box(d,Rect(11,y+2,291,y+60),hit?RGB(0xE6F4ED):0xffffff,D(9));
   Box(d,Rect(20,y+13,30,y+48),row.color==4?RGB(0xC8D9D2):colors[row.color],D(4));
   L(d,40,y+5,images?285:250,y+34,row.name,body,ink,0x8000);
   L(d,41,y+32,260,y+54,row.time,small,gray);
   if(!images)L(d,252,y,290,y+60,glyph[5],icons,hover==11+i*2?red:gray,1);
  }
  R foot=new R(0,hei-D(40),wid,hei);Label(d,foot,(first/cap+1)+" / "+Math.Max(1,(list.Count+cap-1)/cap)+"    ·    "+list.Count+" 条",small,gray,1);
  if(first>0)Label(d,new R(0,foot.y,D(75),hei),"\uE76B",icons,teal,1);
  if(first+cap<list.Count)Label(d,new R(D(225),foot.y,wid,hei),"\uE76C",icons,teal,1);
 }
 void PanelWheel(int delta){if(type==History&&list!=null){int cap=Capacity();first=Limit(first+(delta<0?cap:-cap),0,Math.Max(0,(list.Count-1)/cap*cap));Redraw();}}
 void PanelClick(int i){
  if(i==1){Dismiss();return;}
  if(type==Prefs){PrefClick(i);return;}
  if(i==2||i==3){images=i==3;first=0;LoadList();Redraw();return;}
  if(i==4||i==5){PanelWheel(i==4?120:-120);return;}
  if(i<10||first+(i-10)/2>=list.Count)return;
  Row it=list[first+(i-10)/2];Note parent=owner;bool img=images;Dismiss();
  if(i%2==1){
   foreach(Note n in new List<Note>(windows.Values))if(n.type==Paper&&n.path==it.path){n.Activate();n.Close(true);return;}
   if(MessageBox(parent.h,"永久删除这张便签？\n\n"+it.name.Substring(0,Math.Min(it.name.Length,70)),Name,0x134)==6){
    Forget(it.path);
   }parent.Popup(History);
  }else if(img)RestorePhoto(it.path);else Open(it.path,parent);
 }
 static string Shortcut(int mod,int key){
  return ((mod&2)!=0?"Ctrl + ":"")+((mod&1)!=0?"Alt + ":"")+((mod&4)!=0?"Shift + ":"")+((mod&8)!=0?"Win + ":"")+(key==32?"空格":key>=112?"F"+(key-111):((char)key).ToString());
 }
 void Key(int k){
  if(k==27){if(listen){listen=false;Redraw();}else Dismiss();return;}
  if(!listen)return;int md=Modifiers();
  if(md!=0&&(k==32||k>=48&&k<=57||k>=65&&k<=90||k>=112&&k<=123))Bind(md,k);
 }
 static int Modifiers(){return (Held(17)?2:0)|(Held(18)?1:0)|(Held(16)?4:0)|((Held(91)||Held(92))?8:0);}
 static bool LocalKey(Msg msg,int md){return (msg.m==256||msg.m==260)&&msg.w==(P)key&&md==mod&&overlay==null&&(panel==null||!panel.listen)&&(windows.ContainsKey(msg.h)||edits.ContainsKey(msg.h));}
 static void TryHotkey(int md,int k){
  bound=RegisterHotKey(Z,HotId,md|0x4000,k);hotError=bound?0:Marshal.GetLastWin32Error();
 }
 void Bind(int md,int k){
  listen=false;if(bound&&md==mod&&k==key){Redraw();return;}
  if(bound)UnregisterHotKey(Z,HotId);
  TryHotkey(md,k);if(!bound&&hotError!=5){
   TryHotkey(mod,key);Error(owner.h,"这个组合键无法使用，请尝试其他快捷键。");return;
  }
  mod=md;key=k;foreach(Note n in windows.Values)if(n.type==Paper)n.Redraw();Redraw();
  WriteSettings();
 }
}





