using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using P=System.IntPtr;
partial class Note{
 static string textFolder="",imageFolder="";
 static int defaultStyle,defaultColor;
 int style;
 bool modal;
 static string Folder(bool photo,bool reset=false){
  string custom=photo?imageFolder:textFolder;
  if(!reset&&!string.IsNullOrEmpty(custom))return custom;
  if(string.IsNullOrEmpty(desk))throw new IOException("找不到系统桌面，请指定保存位置。");
  return Path.Combine(desk,"随手记",photo?"截图":"文字便签");
 }
 static string DecodePath(string cfg,string name){
  string token="\""+name+"\":\"";
  int i=cfg.IndexOf(token,StringComparison.Ordinal);if(i<0)return "";
  i+=token.Length;int j=cfg.IndexOf('"',i);if(j<=i)return "";
  try{
   string f=Encoding.UTF8.GetString(Convert.FromBase64String(cfg.Substring(i,j-i)));
   return Path.IsPathRooted(f)?f:"";
  }catch{return "";}
 }
 static string Code(string f){return Convert.ToBase64String(Encoding.UTF8.GetBytes(f));}
 static void PrepareFolders(){
  foreach(bool photo in new bool[]{false,true}){
   try{if(string.IsNullOrEmpty(photo?imageFolder:textFolder))Directory.CreateDirectory(Folder(photo));}
   catch(IOException){}catch(UnauthorizedAccessException){}
  }
 }
 static void ReadSettings(){
  string s=Read(Path.Combine(root,"settings.json"));
  mod=Num(s,"mod",2);key=Num(s,"key",32);
  if(mod<1||mod>15||key<1||key>254){mod=2;key=32;}
  defaultStyle=Limit(Num(s,"style",0),0,1);defaultColor=Limit(Num(s,"color",0),0,4);
  textFolder=DecodePath(s,"notes");imageFolder=DecodePath(s,"photos");
 }
 static void WriteSettings(){
  Atomic(Path.Combine(root,"settings.json"),"{\"mod\":"+mod+",\"key\":"+key+",\"style\":"+defaultStyle+",\"color\":"+defaultColor+",\"notes\":\""+Code(textFolder)+"\",\"photos\":\""+Code(imageFolder)+"\"}");
 }
 static string Meta(string f){return Path.Combine(root,Path.GetFileNameWithoutExtension(f)+".json");}
 static string RefFile(string f){return Path.Combine(root,Path.GetFileNameWithoutExtension(f)+".noteref");}
 static bool Legacy(string f){return string.Equals(Path.GetDirectoryName(f),root,StringComparison.OrdinalIgnoreCase);}
 static void Forget(string f){
  File.Delete(f);
  try{File.Delete(Meta(f));File.Delete(RefFile(f));}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static void Collect(bool images,List<Row> items){
  if(!Directory.Exists(root))return;
  List<FileInfo> files=new List<FileInfo>();
  HashSet<string> seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  DirectoryInfo di=new DirectoryInfo(root);
  if(!images)foreach(FileInfo f in di.GetFiles("*.txt"))if(f.Extension.Equals(".txt",StringComparison.OrdinalIgnoreCase)&&seen.Add(f.FullName))files.Add(f);
  foreach(FileInfo link in di.GetFiles(images?"*.pngref":"*.noteref")){
   string f=Read(link.FullName);
   if(!File.Exists(f)||!seen.Add(f))continue;
   if(!images&&(!f.EndsWith(".txt",StringComparison.OrdinalIgnoreCase)||!string.Equals(Path.GetFileNameWithoutExtension(f),Path.GetFileNameWithoutExtension(link.Name),StringComparison.OrdinalIgnoreCase)))continue;
   files.Add(new FileInfo(f));
  }
  files.Sort((a,b)=>b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
  foreach(FileInfo f in files)try{
   Row row=new Row();row.path=f.FullName;row.time=f.LastWriteTime.ToString("yyyy-MM-dd  HH:mm");
   if(images){row.name=f.Name;row.color=2;}
   else{
    using(StreamReader sr=f.OpenText()){
     string s;while((s=sr.ReadLine())!=null)if(!string.IsNullOrWhiteSpace(s)){row.name=s.Trim();break;}
    }
    if(row.name==null)row.name="空白便签";
    row.color=Limit(Num(Read(Meta(f.FullName)),"color",0),0,4);
   }
   items.Add(row);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static void SetFolder(bool photo,string selected){
  string folder=string.IsNullOrEmpty(selected)?Folder(photo,true):Path.GetFullPath(selected);
  Directory.CreateDirectory(folder);
  using(FileStream probe=new FileStream(Path.Combine(folder,".dyj-"+Guid.NewGuid().ToString("N")+".tmp"),FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose)){}
  string oldText=textFolder,oldPhoto=imageFolder;
  if(photo)imageFolder=selected;else textFolder=selected;
  try{WriteSettings();}catch{textFolder=oldText;imageFolder=oldPhoto;throw;}
 }
 sealed class ParentWindow:System.Windows.Forms.IWin32Window{
  public P Handle{get;set;}
 }
 void ChooseFolder(bool photo){
  modal=true;
  try{
   using(var dlg=new System.Windows.Forms.FolderBrowserDialog()){
    dlg.Description=photo?"选择截图保存位置":"选择文字便签保存位置";
    dlg.ShowNewFolderButton=true;
    if(Directory.Exists(Folder(photo)))dlg.SelectedPath=Folder(photo);
    if(dlg.ShowDialog(new ParentWindow{Handle=h})==System.Windows.Forms.DialogResult.OK)SetFolder(photo,dlg.SelectedPath);
   }
  }finally{modal=false;Redraw();}
 }
 static void OpenDirectory(string folder){
  Directory.CreateDirectory(folder);
  System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo{FileName=folder,UseShellExecute=true,Verb="open"});
 }
}


