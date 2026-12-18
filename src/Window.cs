using System;
using System.IO;
using System.Runtime.InteropServices;
using P=System.IntPtr;
partial class Note{
 static bool Composing(P e){P c=ImmGetContext(e);if(c==Z)return false;int n=ImmGetCompositionString(c,8,Z,0);ImmReleaseContext(e,c);return n>0;}
 static P Edit(P h,int m,P w,P l){
  Note n;
  if(edits.TryGetValue(h,out n))try{
   if(m==0x20a){n.Wheel(Y(w),((long)w&4)!=0);return Z;}
   if(m==0x100&&(int)w==65&&Held(17)){S(h,0xb1,0,-1);return Z;}
   if(m==0x102&&(int)w==1)return Z;
   if(m==0x102&&(int)w==9&&!Held(17)&&!Composing(h)&&n.Arrange(Held(16)?-2:2))return Z;
   if(m==0x102&&(int)w==13&&!Held(16)&&!Composing(h)&&n.Arrange(0))return Z;
   if(m==0x104&&((int)w==38||(int)w==40)&&Held(18)&&!Composing(h)){n.Arrange((int)w==38?-1:1);return Z;}
   if(m==0x201&&panel!=null)Dismiss();
   if(m==0x100||m==0x201||m==0x202||m==0x115)n.Redraw();
  }catch(Exception ex){Error(h,ex.Message);return Z;}
  return CallWindowProc(oldEdit,h,m,w,l);
 }
 static P Win(P h,int m,P w,P l){
  Note n;
  if(!windows.TryGetValue(h,out n))return DefWindowProc(h,m,w,l);
  try{return n.Handle(m,w,l);}catch(Exception ex){if(m!=15)Error(h,ex.Message);return Z;}
 }
 R Button(int i){
  if(type==Photo){int size=Math.Min(D(34),Math.Min(wid/3,hei));int pad=Math.Min(D(6),Math.Max(0,(wid-3*size)/2));int t=Math.Min(pad,hei-size);return new R(wid-pad-(3-i)*size,t,wid-pad-(2-i)*size,t+size);}
  int x=i<5?D(8+i*39):wid-D(i==5?83:43);return new R(x,D(7),x+D(35),D(42));
 }
 int Hit(int x,int y){
  if(type==History||type==Prefs)return PanelHit(x,y);
  if(type==Crop)return -1;
  for(int i=0;i<(type==Photo?3:7);i++)if(Button(i).Has(x,y))return i;
  if(type==Paper&&visible<lines&&x>=wid-D(17)&&y>D(58))return 8;
  return -1;
 }
 static readonly string[] glyph={"\uE710","\uE722","\uE81C","\uE718","\uE713","\uE74D","\uE711"};
 void DrawBar(P d){
  if(type==Photo){
   if(!showtools)return;
   R a=Button(0),b=Button(2);Box(d,new R(a.x-1,a.y-1,b.r+1,b.b+1),0xffffff,D(7));
  }
  for(int i=0;i<(type==Photo?3:7);i++){
   R r=Button(i);bool over=hover==i;
   bool pin=type==Paper?i==3:i==0;
   bool trash=type==Paper&&i==5;
   if(pin&&pinned)Box(d,r,teal,D(8));
   else if(over)Box(d,r,trash?RGB(0xFFE1E2):RGB(0xC8EBDE),D(7));
   string g=type==Paper?glyph[i]:i==0?glyph[3]:i==1?"\uE74E":glyph[6];
   Label(d,r,g,icons,pin&&pinned?0xffffff:trash&&over?red:ink,1);
   if(!bound&&type==Paper&&i==4)Box(d,new R(r.r-D(7),r.y+D(2),r.r-D(1),r.y+D(8)),red,D(3));
  }
  if(type==Paper&&lines>visible){
   int start=D(62),hh=hei-D(82),top=(int)S(e,0xce);
   int t=start+(int)(hh*(double)top/lines),bot=Math.Min(hei-D(20),t+Math.Max(D(15),hh*visible/lines));
   Box(d,new R(wid-D(10),t,wid-D(6),bot),RGB(0x8CABA2),D(2));
  }
 }
 void Paint(P dc){
  if(type==Crop){DrawCrop(dc);return;}
  P d=CreateCompatibleDC(dc),buf=CreateCompatibleBitmap(dc,wid,hei),old=SelectObject(d,buf);
  if(type==Photo)DrawPic(d);
  else if(type==Paper){
   Fill(d,Full(),RGB(0xC4D7D0));Box(d,new R(1,1,wid-1,hei-1),Color,D(11));
   if(style==1){
    Fill(d,new R(1,1,wid-1,D(48)),RGB(0xF4F6F8));
    Fill(d,new R(1,D(48),wid-1,D(48)+1),RGB(0xDCE2E7));
    Fill(d,new R(1,1,D(6),hei-1),Accent(col));
    if(col==4)Fill(d,new R(D(6),1,D(6)+1,hei-1),RGB(0xDFE4E8));
   }
  }else Fill(d,Full(),Color);
  if(type<=Photo)DrawBar(d);else DrawPanel(d);
  BitBlt(dc,0,0,wid,hei,d,0,0,0xcc0020);SelectObject(d,old);DeleteObject(buf);DeleteDC(d);
 }
 void Click(int i){
  if(type>=History){PanelClick(i);return;}
  if(type==Photo){if(i==0)Pin();if(i==1)SavePhoto();if(i==2)Close();return;}
  switch(i){
   case 0:Open(null,this);return;
   case 1:CaptureScreen();return;
   case 2:Popup(History);return;
   case 3:Pin();break;
   case 4:Popup(Prefs);return;
   case 5:Close(true);return;
   case 6:Close();return;
  }
  SetFocus(e);
 }
 void TrackLeave(){Track ev=new Track();ev.size=Marshal.SizeOf(ev);ev.h=h;ev.flags=2;TrackMouseEvent(ref ev);}
 void DragScroll(int y){int to=Limit((int)((y-D(62))*(double)lines/(hei-D(82)))-visible/2,0,Math.Max(0,lines-visible));S(e,0xb6,0,to-(int)S(e,0xce));Redraw();}
 P Handle(int m,P w,P l){
  int x=X(l),y=Y(l);
  if(m==0x8001){if(overlay==null){Dismiss();Open(null,null);}return Z;}
  if(type==Crop&&CropInput(m,w,x,y))return Z;
  switch(m){
   case 0x8005:PrepareFolders();return Z;
   case 0x10:Close();return Z;
   case 0x11:return (P)((type!=Paper||Save(true))?1:0);
   case 2:Cleanup();return Z;
   case 0x14:return (P)1;
   case 15:PS ps;P dc=BeginPaint(h,out ps);try{Paint(dc);}finally{EndPaint(h,ref ps);}return Z;
   case 0x318:Paint(w);return Z;
   case 0x133:case 0x138:SetBkColor(w,Color);SetTextColor(w,RGB(0x172922));return brush;
   case 7:if(e!=Z)SetFocus(e);return Z;
   case 6:if(X(w)==0&&this==panel&&!modal)PostMessage(h,0x8003,Z,Z);break;
   case 0x8003:if(this==panel&&!modal&&GetForegroundWindow()!=h)Dismiss();return Z;
   case 0x111:
    if(l==e&&e!=Z&&!layout){
     if(Y(w)==0x300){Later(true);SizePaper();}
     if(Y(w)==0x602)Redraw();
    }return Z;
   case 0x113:
    KillTimer(h,w);if((int)w==1)Save(false);else if((int)w==2){saved=false;Redraw();}return Z;
   case 0x20a:Wheel(Y(w),((long)w&4)!=0);return Z;
   case 0x231:if(panel!=null&&owner==null)Dismiss();break;
   case 0x232:if(type==Paper){SizePaper();Later();}return Z;
   case 0x2e0:
    if(type==Paper||type==Prefs||type==History){
     R r=(R)Marshal.PtrToStructure(l,typeof(R));scale=X(w)/96.0*zoom/100;
     layout=true;Fonts();layout=false;wid=r.W;hei=r.H;Fit(r.x,r.y);if(type==Prefs)FitPreferences();if(type==Paper){SizePaper();Later();}
    }return Z;
   case 0x200:
    if(pressed==8&&type==Paper){DragScroll(y);return Z;}
    int hit=Hit(x,y);if(!showtools)TrackLeave();if(hit!=hover||!showtools){hover=hit;showtools=true;Redraw();}
    if(hit>=0)SetCursor(hand);return Z;
   case 0x2a3:showtools=false;hover=-1;Redraw();return Z;
   case 0x201:
    if(type<=Photo&&panel!=null)Dismiss();pressed=Hit(x,y);
    if(pressed>=0){SetCapture(h);if(type==Paper&&pressed==8)DragScroll(y);}
    else if(type==Photo||type==Paper&&y<D(56)){ReleaseCapture();SendMessage(h,0xa1,(P)2,Z);}
    else if(type==Paper)SetFocus(e);
    return Z;
   case 0x202:
    int down=pressed;pressed=-1;ReleaseCapture();if(down>=0&&Hit(x,y)==down)Click(down);return Z;
   case 0x215:pressed=-1;return Z;
   case 0x205:if(type<=Photo)Menu();return Z;
   case 0x100:if(type==Photo&&(int)w==27)Close();return Z;
  }
  return DefWindowProc(h,m,w,l);
 }
}




