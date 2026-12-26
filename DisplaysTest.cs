using System;
using System.IO;
using System.Drawing;
using System.Reflection;
class DisplayTest {
 [STAThread] static void Main(){using(var form=new Lagoon())form.CheckDisplays();}
}
sealed partial class Lagoon {
 public void CheckDisplays(){
  choicesFile=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
  login=false;
  try{
   choices=new Choices();
   UseChoice(1);Pick(0,10);
   UseChoice(2);Pick(1,13);
   AddView(new Rectangle(0,0,960,540),1,1);
   AddView(new Rectangle(-960,0,960,540),2,1);
   var a=panels[0];var b=panels[1];
   if(b.Local(new Point(-800,100))!=new Point(160,100))throw new Exception("origin");
   foreach(var panel in panels){panel.view.Set(new System.Collections.Generic.List<Point>(),true);panel.view.Tick(Point.Empty,.04f);}
   Pick(0,20);
   var field=typeof(Scene).GetField("theme",BindingFlags.NonPublic|BindingFlags.Instance);
   foreach(var panel in panels){
    var theme=field.GetValue(panel.view);
    if((int)theme.GetType().GetField("Id").GetValue(theme)!=(panel.slot==1?10:20))throw new Exception("theme");
   }
   choices=new Choices();LoadChoices();
   if(target!=2||chosen!=20||choices.Themes[1]!=10||choices.Themes[0]!=13)throw new Exception("save");
   choices.Solo=true;
   if(Includes(1)||!Includes(2))throw new Exception("secondary");
   UseChoice(1);
   if(!Includes(1)||Includes(2))throw new Exception("primary");
   Pick(0,22);choices=new Choices();LoadChoices();
   if(!choices.Solo||chosen!=22)throw new Exception("solo persistence");
   var cat=a.view;
   cat.Tick(Point.Empty,.09f);
   var p=cat.Frame.GetPixel(336,260);
   for(int i=0;i<12;i++)cat.Tick(new Point(930,350),.06f);
   if(cat.Frame.GetPixel(336,260)==p)throw new Exception("motion");
   Pick(0,24);
   cat.Tick(new Point(120,270),.05f);
   for(int i=0;i<20;i++)cat.Tick(new Point(120,270),.05f);
   using(var left=cat.Frame.Clone(new Rectangle(Point.Empty,cat.Frame.Size),cat.Frame.PixelFormat)){
    for(int i=0;i<20;i++)cat.Tick(new Point(840,270),.05f);
    int diff=0;
    for(int i=300;i<660;i+=4)for(int j=60;j<360;j+=4)
     if(left.GetPixel(i,j)!=cat.Frame.GetPixel(i,j))diff++;
    if(diff<200)throw new Exception("Shahab tracking");
    Console.WriteLine("Shahab movement OK "+diff);
   }
   choices=new Choices();LoadChoices();
   if(chosen!=24||current!=0)throw new Exception("Shahab restore");
   Console.WriteLine("Solo targeting, cat motion and persistence OK");
   Console.WriteLine("Independent themes, negative origin, saved choices and span OK");
  }finally{End();File.Delete(choicesFile);}
 }
}


