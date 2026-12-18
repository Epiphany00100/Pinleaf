using System;
using System.Text;
using System.Collections.Generic;
using P=System.IntPtr;

partial class Note {
 // The text is the source of truth, including after a paste, undo or reopen.
 sealed class Entry {
  public bool child;
  public int major, minor, prefix;
  public string body;
 }
 static int ReadDigits(string line,ref int at){
  int n=0,from=at;
  while(at<line.Length){
   char c=line[at];int digit=c>='0'&&c<='9'?c-'0':c>='０'&&c<='９'?c-'０':-1;
   if(digit<0)break;
   if(at-from>=7||(at==from&&digit==0))return -1;
   n=n*10+digit;at++;
  }
  return n;
 }
 static bool Space(char c){return c==' '||c=='\u3000'||c=='\t';}
 static Entry ParseEntry(string s){
  int p=0;while(p<s.Length&&Space(s[p]))p++;
  int major=ReadDigits(s,ref p),minor=0;
  if(major<=0||p>=s.Length||".。．、".IndexOf(s[p])<0)return null;
  p++;if(p>=s.Length)return null;
  if(!Space(s[p])){
   minor=ReadDigits(s,ref p);
   if(minor<=0||p>=s.Length||!Space(s[p]))return null;
  }
  p++;
  return new Entry{major=major,minor=minor,child=minor>0,prefix=p,body=s.Substring(p)};
 }
 static int AfterChildren(List<Entry> block,int index){
  int end=index+1;
  if(!block[index].child)while(end<block.Count&&block[end].child)end++;
  return end;
 }
 static int Head(List<Entry> block,int index){
  while(index>0&&block[index].child)index--;
  return index;
 }
 void ReplaceRange(int start,int end,string s,int caret){
  S(e,0xb1,start,end);SText(e,0xc2,(P)1,s);
  S(e,0xb1,caret,caret);S(e,0xb7);Redraw();
 }
 bool MovePlain(string[] rows,int index,int start,int column,int dir){
  int to=index+dir;if(to<0||to>=rows.Length)return true;
  string here=rows[index],other=rows[to];
  int x=dir<0?start-other.Length-2:start;
  string s=dir<0?here+"\r\n"+other:other+"\r\n"+here;
  ReplaceRange(x,x+s.Length,s,x+column+(dir<0?0:other.Length+2));
  return true;
 }
 // dir = 0 Enter, +/-1 move, +2 indent, -2 outdent.
 bool Arrange(int dir){
  int a,b;Sel(e,0xb0,out a,out b);
  if(a!=b&&dir==0)return false;
  string text=Text(e);
  int start=a==0?0:text.LastIndexOf('\n',a-1)+1;
  int end=text.IndexOf("\r\n",a,StringComparison.Ordinal);if(end<0)end=text.Length;
  Entry current=ParseEntry(text.Substring(start,end-start));
  bool move=dir==1||dir==-1;
  if(current==null&&!move)return false;
  string[] rows=text.Split(new string[]{"\r\n"},StringSplitOptions.None);
  int row=0;for(int k=0;k<start;k++)if(text[k]=='\n')row++;
  if(current==null)return MovePlain(rows,row,start,a-start,dir);
  int offset=a-start-current.prefix;
  if(offset<0&&dir==0)return false;
  offset=Math.Max(0,offset);
  int lo=row,hi=row,left=start,right=end;
  // Never renumber an adjacent paragraph, date or second independent list.
  while(lo>0){
   Entry here=ParseEntry(rows[lo]);if(!here.child&&here.major==1)break;
   Entry prev=ParseEntry(rows[lo-1]);if(prev==null)break;
   if(here.child&&prev.major!=here.major||!here.child&&prev.major+1!=here.major)break;
   lo--;left-=rows[lo].Length+2;
  }
  Entry head=ParseEntry(rows[lo]);
  if(head.child||head.major!=1)return move?MovePlain(rows,row,start,a-start,dir):false;
  while(hi+1<rows.Length){
   Entry next=ParseEntry(rows[hi+1]);if(next==null||(!next.child&&next.major==1))break;
   Entry prev=ParseEntry(rows[hi]);
   if(next.child&&next.major!=prev.major||!next.child&&next.major!=prev.major+1)break;
   hi++;right+=rows[hi].Length+2;
  }
  List<Entry> block=new List<Entry>();
  for(int j=lo;j<=hi;j++)block.Add(j==row?current:ParseEntry(rows[j]));
  int index=row-lo;
  if(dir==0){
   if(string.IsNullOrWhiteSpace(current.body)){
    if(!current.child){ReplaceRange(start,end,"",start);return true;}
    current.child=false;current.body="";offset=0;
   }else{
    Entry add=new Entry{child=current.child,body=current.body.Substring(offset)};
    current.body=current.body.Substring(0,offset);
    block.Insert(AfterChildren(block,index),add);current=add;offset=0;
   }
  }else if(dir==2){
   if(current.child)return true;
   if(index==0){
    if(string.IsNullOrWhiteSpace(current.body))return true;
    Entry add=new Entry{child=true,body=""};block.Insert(1,add);current=add;offset=0;
   }else{
    if(AfterChildren(block,index)>index+1)return true;
    current.child=true;
   }
  }else if(dir==-2){
   if(!current.child)return true;
   current.child=false;
  }else if(current.child){
   int to=index+dir;
   if(to<0||to>=block.Count||!block[to].child)return true;
   block[index]=block[to];block[to]=current;
  }else{
   int endGroup=AfterChildren(block,index);
   if(dir<0&&index==0||dir>0&&endGroup==block.Count)return true;
   int dest=dir<0?Head(block,index-1):AfterChildren(block,endGroup)-(endGroup-index);
   List<Entry> group=block.GetRange(index,endGroup-index);
   block.RemoveRange(index,group.Count);block.InsertRange(dest,group);
  }
  StringBuilder result=new StringBuilder();
  int major=0,minor=0,caret=left;
  foreach(Entry item in block){
   if(result.Length>0)result.Append("\r\n");
   if(item.child)result.Append("    ").Append(major).Append('.').Append(++minor).Append(' ');
   else{result.Append(++major).Append(". ");minor=0;}
   if(item==current)caret=left+result.Length+Math.Min(item.body.Length,offset);
   result.Append(item.body);
  }
  ReplaceRange(left,right,result.ToString(),caret);return true;
 }
 static bool ListKey(Msg msg,bool shift,bool ctrl,bool alt){
  Note n;
  if(!edits.TryGetValue(msg.h,out n)||ctrl)return false;
  int k=(int)msg.w;
  if(msg.m==256&&!alt){
   if(k==13&&!shift&&!Composing(msg.h))return n.Arrange(0);
   if(k==9&&!Composing(msg.h))return n.Arrange(shift?-2:2);
  }
  if(msg.m==260&&alt&&(k==38||k==40)&&!Composing(msg.h))return n.Arrange(k==38?-1:1);
  return false;
 }
}
