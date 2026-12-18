using System;
using System.IO;
using P=System.IntPtr;
partial class Note {
 int page;
 static readonly string[] sections={"外观","保存","截图","快捷键","关于"};
 static readonly int[] accents={RGB(0x12A583),RGB(0xEAB63F),RGB(0x378FF0),RGB(0xEA84A8),0xffffff};
 static int Accent(int i){return accents[i];}
 static readonly int edge=RGB(0xD7E5DF),muted=RGB(0xEEF3F2),bluegray=RGB(0x768995);
 void FitPreferences(){
  R r=Bounds(h);var work=Work(new Pt(r.x+10,r.y+10));
  scale=Math.Min(GetDpiForWindow(h)/96.0,Math.Min((work.H-8)/460.0,(work.W-8)/396.0));
  Fonts();wid=D(396);hei=D(460);Fit(r.x,r.y);
 }
 int PrefHit(int x,int y){
  if(Rect(350,5,391,46).Has(x,y))return 1;
  for(int i=0;i<5;i++)if(Rect(13+i*74,50,87+i*74,85).Has(x,y))return 100+i;
  if(page==0){
   for(int i=0;i<2;i++)if(Rect(18+i*185,127,193+i*185,232).Has(x,y))return 20+i;
   for(int i=0;i<5;i++)if(Rect(17+i*73,272,86+i*73,343).Has(x,y))return 30+i;
   if(Rect(18,392,169,435).Has(x,y))return 40;
   if(Rect(181,392,378,435).Has(x,y))return 41;
  }else if(page==1){
   for(int i=0;i<2;i++)for(int j=0;j<3;j++)
    if(Rect(28+115*j,184+i*141,138+115*j,221+i*141).Has(x,y))return 50+i*3+j;
   if(Rect(17,407,379,446).Has(x,y))return 56;
  }else if(page==2){
   if(Rect(19,149,377,205).Has(x,y))return 2;
   if(Rect(18,259,236,300).Has(x,y))return 3;
  }
  return -1;
 }
 void PrefClick(int i){
  if(i>=100&&i<105){page=i-100;listen=false;hover=-1;}
  else if(i==2)listen=!listen;
  else if(i==3)Bind(2,32);
  else if(i==20||i==21){owner.style=i-20;owner.ChangeColor(owner.col);}
  else if(i>=30&&i<35)owner.ChangeColor(i-30);
  else if(i==40){owner.style=defaultStyle;owner.ChangeColor(defaultColor);}
  else if(i==41){
   int prevStyle=defaultStyle,prevCol=defaultColor;defaultStyle=owner.style;defaultColor=owner.col;
   try{WriteSettings();}catch{defaultStyle=prevStyle;defaultColor=prevCol;throw;}
  }else if(i>=50&&i<=56){
   try{
    if(i==56)OpenDirectory(root);
    else{
     bool photo=i>=53;int action=(i-50)%3;
     if(action==0)OpenDirectory(Folder(photo));
     if(action==1)ChooseFolder(photo);
     if(action==2)SetFolder(photo,"");
    }
   }catch(Exception ex){
    modal=true;try{Error(h,"无法使用这个文件夹，请检查路径和写入权限。\n"+ex.Message);}finally{modal=false;}
   }
  }
  Redraw();
 }
 void Control(P d,int id,int x,int y,int w,string text,bool primary){
  Box(d,Rect(x,y,x+w,y+38),primary?(hover==id?RGB(0x00685B):teal):(hover==id?RGB(0xCBECE0):pale),D(8));
  L(d,x,y,x+w,y+38,text,body,primary?0xffffff:ink,1);
 }
 void DrawPrefs(P d){
  L(d,19,6,315,45,"设置",title,ink);L(d,350,5,391,46,glyph[6],icons,hover==1?red:gray,1);
  Box(d,Rect(13,49,383,86),RGB(0xE6EFEB),D(9));
  for(int i=0;i<5;i++){
   int x=13+i*74;
   if(i==page||hover==100+i)Box(d,Rect(x+2,51,x+72,84),i==page?0xffffff:pale,D(8));
   L(d,x,50,x+74,85,sections[i],body,i==page?teal:gray,1);
  }
  if(page==0)Appearance(d);
  else if(page==1)Locations(d);
  else if(page==2){
   L(d,19,103,378,139,"截图快捷键",title,ink);
   Box(d,Rect(19,149,377,205),listen?teal:pale,D(10));
   L(d,19,149,377,205,listen?"请按下新的组合键":Shortcut(mod,key),title,listen?0xffffff:ink,1);
   string tip=listen?"按 Esc 取消，组合键至少包含一个修饰键。":bound?"点击上方修改，退出程序后快捷键自动失效。":hotError==5?"系统限制全局快捷键，仅在前台可用。":hotError==1409?"快捷键已被占用，请点击上方更换。":"全局快捷键不可用，请尝试其他组合。";
   L(d,19,211,380,244,tip,small,bound||listen?gray:red);
   Control(d,3,19,259,217,"恢复 Ctrl + 空格",false);
   L(d,20,330,380,359,"可用 Ctrl、Alt、Shift 或 Win 搭配字母、数字、",small,gray);
   L(d,20,356,380,386,"空格或 F1–F12。点击便签上的相机也能截图。",small,gray);
  }else if(page==3)Shortcuts(d);
  else{
   Box(d,Rect(163,139,233,209),teal,D(19));Box(d,Rect(179,155,217,193),colors[0],D(6));
   for(int i=0;i<3;i++)Box(d,Rect(186,164+i*8,210-i*4,167+i*8),teal,D(1));
   L(d,0,220,396,256,Name,title,ink,1);
   L(d,0,258,396,290,"桌面随手记   ·   v1.2.0   ·   Windows x64",small,gray,1);
   L(d,0,314,396,355,"制作者：Epiphany00100",title,teal,1);
   L(d,0,396,396,428,"文本自动保存   /   截图按需保存",small,gray,1);
  }
 }
 void Appearance(P d){
  L(d,19,93,378,125,"当前便签",body,ink);
  for(int i=0;i<2;i++){
   int x=18+i*185;bool on=owner.style==i;
   Box(d,Rect(x,127,x+175,232),on?teal:hover==20+i?gray:edge,D(10));
   Box(d,Rect(x+2,129,x+173,230),0xffffff,D(9));
   Box(d,Rect(x+12,137,x+163,198),edge,D(6));
   Box(d,Rect(x+13,138,x+162,197),i==0?colors[owner.col]:0xffffff,D(5));
   if(i==1){
    Fill(d,Rect(x+14,139,x+161,155),RGB(0xF1F3F5));Fill(d,Rect(x+14,154,x+161,155),edge);
    Fill(d,Rect(x+13,139,x+18,196),Accent(owner.col));
   }
   for(int n=0;n<3;n++)Box(d,Rect(x+24+10*n,145,x+28+10*n,149),gray,D(2));
   Box(d,Rect(x+24,164,x+103,168),gray,D(2));Box(d,Rect(x+24,176,x+83,179),bluegray,D(2));
   L(d,x,198,x+175,229,i==0?"B  极简一体式":"C  现代办公式",body,on?teal:ink,1);
  }
  L(d,19,238,378,272,owner.style==0?"便签底色":"左侧色条",body,ink);
  for(int i=0;i<5;i++){
   int x=17+73*i;bool sel=owner.col==i;
   Box(d,Rect(x+8,273,x+60,310),sel?teal:hover==30+i?gray:edge,D(10));
   Box(d,Rect(x+10,275,x+58,308),0xffffff,D(8));
   Box(d,Rect(x+12,277,x+56,306),owner.style==0?colors[i]:Accent(i),D(7));
   if(sel)L(d,x+8,273,x+60,310,"\uE73E",icons,owner.style==1&&(i==0||i==2)?0xffffff:ink,1);
   L(d,x,310,x+68,339,names[i],small,sel?teal:gray,1);
  }
  Fill(d,Rect(18,346,378,347),edge);
  L(d,19,350,378,388, "新便签默认    "+(defaultStyle==0?"B 极简一体式":"C 现代办公式")+"  ·  "+names[defaultColor],body,gray);
  Control(d,40,18,393,151,"应用默认外观",false);
  Control(d,41,181,393,197,defaultStyle==owner.style&&defaultColor==owner.col?"已是默认外观":"设为默认外观",true);
 }
 void Locations(P d){
  string[] labels={"打开文件夹","更改位置","恢复默认"};
  for(int j=0;j<2;j++){
   int y=101+j*141;Box(d,Rect(17,y,379,y+132),0xffffff,D(10));
   L(d,31,y+7,372,y+41,j==0?"文字便签   ·   TXT":"截图   ·   PNG",title,ink);
   string pathLabel=string.IsNullOrEmpty(j==1?imageFolder:textFolder)?"桌面\\随手记\\"+(j==1?"截图":"文字便签"):Folder(j==1);
   L(d,31,y+41,363,y+73,pathLabel,small,gray,0x4000);
   for(int k=0;k<3;k++)Control(d,50+j*3+k,28+115*k,y+83,110,labels[k],k==1);
  }
  L(d,20,378,380,409,"改动仅影响新文件，原有文件仍从历史记录打开。",small,gray);
  L(d,19,409,377,444,"打开旧版便签与设置目录  ↗",body,teal);
 }
 void Shortcuts(P d){
  string[] keys={Shortcut(mod,key),"1.  加空格","Enter","Tab / Shift + Tab","空编号行 + Enter","Shift + Enter","Alt + ↑ / ↓","滚轮 / Shift + 滚轮","Ctrl + A / C / X / V / Z","Esc","右键顶部 / 右键贴图","Alt + F4"};
  string[] actions={"框选截图","输入内容后回车开始续号","换行或生成下一个编号","进入子编号 / 返回主编号","退回上一级或退出编号","普通换行","移动条目或整组","缩放窗口 / 滚动长文","全选 / 复制 / 剪切 / 粘贴 / 撤销","取消截图、收起面板或关贴图","切换颜色 / 打开贴图菜单","关闭当前窗口"};
  for(int i=0;i<keys.Length;i++){
   int y=96+i*29;if(i%2==0)Box(d,Rect(13,y,383,y+29),0xffffff,D(5));
   L(d,21,y,186,y+29,keys[i],small,teal,0x8000);L(d,188,y,381,y+29,actions[i],small,ink);
  }
 }
}

