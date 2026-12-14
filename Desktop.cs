using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Automation;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class ChordWeave{
 static IntPtr deskHandle;
 static int deskPid;
 static AutomationElement rootElement;
 static List<string> deskLabels=new List<string>();
 static List<AutomationElement> deskControls=new List<AutomationElement>();
 void ChooseDesktop(Map q){
  using(var win=new Form{Width=640,Height=410,Text=Lang("只允许操作所选窗口","Allow only the selected window"),StartPosition=FormStartPosition.CenterParent})
  using(var list=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true})
  using(var button=new Button{Dock=DockStyle.Bottom,Height=44,Text=Lang("连接此窗口","Connect window"),DialogResult=DialogResult.OK}){
   var items=new List<Map>();
   foreach(var process in Process.GetProcesses())using(process){
    try{
     var h=process.MainWindowHandle;
     if(h==IntPtr.Zero||process.Id==Process.GetCurrentProcess().Id||process.MainWindowTitle=="")continue;
     string label=process.ProcessName+" · "+process.MainWindowTitle;
     items.Add(new Map{{"handle",h.ToInt64()},{"pid",process.Id},{"target",label}});list.Items.Add(label);
    }catch{}
   }
   win.Controls.Add(list);win.Controls.Add(button);
   if(win.ShowDialog(this)!=DialogResult.OK||list.SelectedIndex<0)throw new IOException(Lang("未选择窗口","No window selected"));
   foreach(var pair in items[list.SelectedIndex])q[pair.Key]=pair.Value;
  }
 }
 static AutomationElement Target(){
  var selected=AutomationElement.FromHandle(deskHandle);
  if(selected==null||selected.Current.ProcessId!=deskPid||!selected.Current.IsEnabled||selected.Current.IsPassword)throw new IOException("Reconnect the chosen window");
  if(rootElement==null)rootElement=selected;
  if(!Automation.Compare(rootElement,selected))throw new IOException("Window changed");
  return selected;
 }
 static string DesktopAction(string name,Map a){
  var root=Target();
  if(name!="window_read"){
   var id=IndexOfControl(a);
   if(id>=deskControls.Count)throw new IOException("Read the window first");
   var e=deskControls[id];var parent=e;
   for(int i=0;i<48&&parent!=null&&!Automation.Compare(parent,root);i++)parent=TreeWalker.ControlViewWalker.GetParent(parent);
   if(deskLabels[id]!=(e.Current.Name??"")||parent==null||!Automation.Compare(parent,root)||e.Current.ProcessId!=deskPid||e.Current.IsPassword||e.Current.IsOffscreen||!e.Current.IsEnabled)throw new IOException("Control not available");
   object pattern;
   if(name=="window_press"&&e.Current.ControlType==ControlType.Button&&e.TryGetCurrentPattern(InvokePattern.Pattern,out pattern))((InvokePattern)pattern).Invoke();
   else if(name=="window_fill"&&e.Current.ControlType==ControlType.Edit&&e.TryGetCurrentPattern(ValuePattern.Pattern,out pattern)&&!((ValuePattern)pattern).Current.IsReadOnly)((ValuePattern)pattern).SetValue(Required(a,"text",2000));
   else throw new IOException("Control does not support this operation");
   deskControls.Clear();deskLabels.Clear();
   return "Action dispatched. Read window again to verify changes.";
  }
  deskControls.Clear();deskLabels.Clear();var rows=new List<object>();
  var queue=new Queue<AutomationElement>();queue.Enqueue(root);
  var tree=TreeWalker.ControlViewWalker;
  for(int k=0;k<300&&queue.Count>0&&rows.Count<90;k++){
   var el=queue.Dequeue();
   try{
    if(el.Current.IsPassword||el.Current.ProcessId!=deskPid)continue;
    if(k!=0&&!el.Current.IsOffscreen){
     var type=el.Current.ControlType;string text=el.Current.Name??"";
     if(type==ControlType.Button||type==ControlType.Edit||type==ControlType.Text||type==ControlType.Document){
      rows.Add(new{id=rows.Count,kind=type.ProgrammaticName.Substring(12),label=text.Substring(0,Math.Min(80,text.Length))});deskControls.Add(el);deskLabels.Add(text);
     }
    }
    for(var child=tree.GetFirstChild(el);child!=null&&queue.Count<300;child=tree.GetNextSibling(child))queue.Enqueue(child);
   }catch(ElementNotAvailableException){}
  }
  return Encode(new{window=root.Current.Name,controls=rows});
 }
}
