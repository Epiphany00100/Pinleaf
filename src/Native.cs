using System;
using System.Runtime.InteropServices;
using System.Text;
using P=System.IntPtr;
class Native {
 public delegate P Proc(P h,int m,P w,P l);
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] public struct WC {
  public uint style;public Proc proc;public int extra,cw;public P inst,icon,cursor,brush;public string menu,name;
 }
 public struct Pt { public int x,y; public Pt(int a,int b){x=a;y=b;} }
 public struct R { public int x,y,r,b;public R(int a,int t,int c,int d){x=a;y=t;r=c;b=d;} public int W{get{return r-x;}} public int H{get{return b-y;}} public bool Has(int a,int t){return a>=x&&a<r&&t>=y&&t<b;} }
 public struct MI {public int size;public R all,work;public int flag;}
 public struct Msg {public P h;public int m; public P w,l; public int time;public Pt pt;public int priv;}
 public struct Track {public int size,flags;public P h;public int ms;}
 public unsafe struct PS {public P dc;public int erase;public R rect;public int restore,update;public fixed byte buf[32];}
 public static readonly P Z=P.Zero, Top=(P)(-1),Normal=(P)(-2);
 const string U="user32",G="gdi32",K="kernel32";
 [DllImport(K,CharSet=CharSet.Unicode)]public static extern P GetModuleHandle(string s);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern ushort RegisterClass(ref WC c);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P CreateWindowEx(uint ex,string cls,string title,uint style,int x,int y,int w,int h,P parent,P menu,P inst,P param);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P DefWindowProc(P h,int m,P w,P l);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P CallWindowProc(P f,P h,int m,P w,P l);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P SetWindowLongPtr(P h,int i,P proc);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P FindWindow(string c,string title);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P LoadIcon(P inst,P id);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P LoadCursor(P inst,P id);
 [DllImport(U)]public static extern P SetCursor(P c);
 [DllImport(U)]public static extern bool SetWindowPos(P h,P a,int x,int y,int w,int height,int flags);
 [DllImport(U)]public static extern bool GetWindowRect(P h,out R r);
 [DllImport(U)]public static extern bool GetClientRect(P h,out R r);
 [DllImport(U)]public static extern bool ScreenToClient(P h,ref Pt pt);
 [DllImport(U)]public static extern bool GetCursorPos(out Pt pt);
 [DllImport(U)]public static extern P MonitorFromWindow(P h,int f);
 [DllImport(U)]public static extern P MonitorFromPoint(Pt p,int f);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern bool GetMonitorInfo(P mon,ref MI m);
 [DllImport(U)]public static extern int GetSystemMetrics(int i);
 [DllImport(U)]public static extern uint GetDpiForWindow(P h);
 [DllImport(U)]public static extern uint GetDpiForSystem();
 [DllImport(U)]public static extern bool ShowWindow(P h,int n);
 [DllImport(U)]public static extern bool IsIconic(P h);
 [DllImport(U)]public static extern bool IsWindow(P h);
 [DllImport(U)]public static extern P GetForegroundWindow();
 [DllImport(U)]public static extern bool SetForegroundWindow(P h);
 [DllImport(U)]public static extern P SetFocus(P h);
 [DllImport(U)]public static extern P GetFocus();
 [DllImport(U)]public static extern bool DestroyWindow(P h);
 [DllImport(U)]public static extern bool InvalidateRect(P h,P rect,bool erase);
 [DllImport(U)]public static extern bool UpdateWindow(P h);
 [DllImport(U)]public static extern bool TrackMouseEvent(ref Track ev);
 [DllImport(U)]public static extern P SetCapture(P h);
 [DllImport(U)]public static extern bool ReleaseCapture();
 [DllImport(U)]public static extern short GetKeyState(int v);
 [DllImport(U)]public static extern int GetDoubleClickTime();
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern int GetMessage(out Msg m,P h,uint a,uint b);
 [DllImport(U)]public static extern bool TranslateMessage(ref Msg m);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P DispatchMessage(ref Msg m);
 [DllImport(U)]public static extern void PostQuitMessage(int i);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern bool PostMessage(P h,int m,P w,P l);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern P SendMessage(P h,int m,P w,P l);
 [DllImport(U,CharSet=CharSet.Unicode,EntryPoint="SendMessageW")]public static extern P SText(P h,int m,P w,string s);
 [DllImport(U,EntryPoint="SendMessageW")]public static extern P Sel(P h,int m,out int a,out int b);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern int GetWindowTextLength(P h);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern int GetWindowText(P h,StringBuilder s,int n);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern bool SetWindowText(P h,string s);
 [DllImport(U)]public static extern P SetTimer(P h,P id,uint time,P fun);
 [DllImport(U)]public static extern bool KillTimer(P h,P id);
 [DllImport(U,SetLastError=true)]public static extern bool RegisterHotKey(P h,int id,int mod,int key);
 [DllImport(U)]public static extern bool UnregisterHotKey(P h,int id);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern int MessageBox(P h,string text,string title,uint flags);
 [DllImport(U)]public static extern P CreatePopupMenu();
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern bool AppendMenu(P menu,int flags,P id,string text);
 [DllImport(U)]public static extern int TrackPopupMenu(P menu,int flags,int x,int y,int res,P h,P r);
 [DllImport(U)]public static extern bool DestroyMenu(P menu);
 [DllImport(U)]public static extern P BeginPaint(P h,out PS ps);
 [DllImport(U)]public static extern bool EndPaint(P h,ref PS ps);
 [DllImport(U)]public static extern P GetDC(P h);
 [DllImport(U)]public static extern int ReleaseDC(P h,P dc);
 [DllImport(U)]public static extern int FillRect(P dc,ref R r,P brush);
 [DllImport(U,CharSet=CharSet.Unicode)]public static extern int DrawText(P dc,string s,int n,ref R r,int flags);
 [DllImport(U)]public static extern int SetWindowRgn(P h,P r,bool paint);
 [DllImport(G)]public static extern P CreateRoundRectRgn(int a,int b,int r,int bot,int w,int h);
 [DllImport(G)]public static extern P CreateSolidBrush(int rgb);
 [DllImport(G)]public static extern P CreatePen(int style,int w,int rgb);
 [DllImport(G)]public static extern int SetBkColor(P dc,int c);
 [DllImport(G)]public static extern int SetTextColor(P dc,int c);
 [DllImport(G)]public static extern int SetBkMode(P dc,int i);
 [DllImport(G)]public static extern bool RoundRect(P dc,int a,int b,int r,int bot,int w,int h);
 [DllImport(G)]public static extern P SelectObject(P dc,P ob);
 [DllImport(G)]public static extern bool DeleteObject(P ob);
 [DllImport(G)]public static extern P GetStockObject(int i);
 [DllImport(G,CharSet=CharSet.Unicode)]public static extern P CreateFont(int height,int width,int esc,int or,int wt,int ital,int underline,int strike,uint cs,uint prec,uint clip,uint quality,uint pitch,string name);
 [DllImport(G)]public static extern P CreateCompatibleDC(P dc);
 [DllImport(G)]public static extern P CreateCompatibleBitmap(P dc,int w,int h);
 [DllImport(G)]public static extern bool DeleteDC(P dc);
 [DllImport(G)]public static extern bool BitBlt(P dst,int x,int y,int w,int h,P src,int sx,int sy,uint op);
 [DllImport(G)]public static extern int SetStretchBltMode(P dc,int mode);
 [DllImport(G)]public static extern bool StretchBlt(P dst,int x,int y,int w,int h,P src,int sx,int sy,int sw,int sh,uint op);
 [DllImport(G)]public static extern bool SetBrushOrgEx(P dc,int x,int y,P pt);
 [DllImport(U)]public static extern bool ShowScrollBar(P h,int bar,bool show);
 [DllImport("imm32")]public static extern P ImmGetContext(P h);
 [DllImport("imm32")]public static extern bool ImmReleaseContext(P h,P c);
 [DllImport("imm32",EntryPoint="ImmGetCompositionStringW")]public static extern int ImmGetCompositionString(P c,int index,P buf,int len);
 [DllImport(K,CharSet=CharSet.Unicode,SetLastError=true)]public static extern bool MoveFileEx(string from,string to,int flags);
 public static int X(P l){return unchecked((short)(long)l);}
 public static int Y(P l){return unchecked((short)((long)l>>16));}
 public static P S(P h,int m,int a=0,int b=0){return SendMessage(h,m,(P)a,(P)b);}
 public static string Text(P h){int n=GetWindowTextLength(h)+1;var sb=new StringBuilder(n);GetWindowText(h,sb,n);return sb.ToString();}
 public static R Bounds(P h){R r;GetWindowRect(h,out r);return r;}
 public static R Work(Pt p){MI mi=new MI();mi.size=Marshal.SizeOf(mi);GetMonitorInfo(MonitorFromPoint(p,2),ref mi);return mi.work;}
 public static int Limit(int v,int a,int b){return Math.Max(a,Math.Min(v,b));}
 public static bool Held(int v){return GetKeyState(v)<0;}
 public static P Font(int px,bool icon=false,int weight=400){return CreateFont(-px,0,0,0,weight,0,0,0,1,0,0,5,0,icon?"Segoe MDL2 Assets":"Microsoft YaHei UI");}
 public static void Fill(P d,R r,int c){P b=CreateSolidBrush(c);FillRect(d,ref r,b);DeleteObject(b);}
 public static void Box(P d,R r,int c,int radius){P b=CreateSolidBrush(c),old=SelectObject(d,b),pn=SelectObject(d,GetStockObject(8));RoundRect(d,r.x,r.y,r.r,r.b,radius*2,radius*2);SelectObject(d,pn);SelectObject(d,old);DeleteObject(b);}
 public static void Label(P d,R r,string s,P font,int color,int flags=0){P old=SelectObject(d,font);SetBkMode(d,1);SetTextColor(d,color);DrawText(d,s,-1,ref r,0x800|0x20|4|flags);SelectObject(d,old);}
 public static int RGB(int v){return ((v&255)<<16)|(v&0xff00)|((v>>16)&255);}
}

