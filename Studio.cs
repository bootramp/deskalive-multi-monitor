using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

sealed class Studio {
 public static bool Faces(int id){return id==24||id==23||id==22||id==10||id==13||id==20;}
 static Color C(int rgb,int a=255){return Habitat.C(rgb,a);}
 public static GraphicsPath Round(RectangleF r,float k){
  float d=Math.Min(Math.Min(r.Width,r.Height),k*2);var path=new GraphicsPath();
  path.AddArc(r.X,r.Y,d,d,180,90);path.AddArc(r.Right-d,r.Top,d,d,270,90);
  path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);path.AddArc(r.Left,r.Bottom-d,d,d,90,90);path.CloseFigure();return path;
 }
 public static bool Free(int id){return Faces(id)||id==21;}
 public static void Background(Bitmap canvas,int id){
  if(id==24)Gaze.Night(canvas);else if(id==23)BatmanPoster.Paint(canvas);else if(id==22)Kitten.Sky(canvas);else if(Faces(id))Gaze.Draw(canvas,id);
  else if(id==21)Garden.Sky(canvas);
  else Glass.Surface(canvas);
 }
 readonly Kitten cat=new Kitten();
 readonly Gaze gaze=new Gaze();
 public readonly Garden garden=new Garden();
 public readonly Glass Lens=new Glass();
 public Rectangle Update(Bitmap frame,Bitmap land,int id,Point cursor,float dt,bool force,bool eco){
  if(id==23){if(!force)return Rectangle.Empty;using(var g=Graphics.FromImage(frame))g.DrawImageUnscaled(land,0,0);return new Rectangle(Point.Empty,frame.Size);} if(id==22)return cat.Draw(frame,land,cursor,dt,force);
  if(Faces(id))return gaze.Update(frame,land,id,cursor,dt,force);
  if(id==21)return garden.Render(frame,land,cursor,dt,force,eco);
  return Lens.Glint(frame,land,cursor,dt,force);
 }
}
sealed class Kitten {
 float x,y,time;
 int blink;
 static Color C(int rgb){return Color.FromArgb(255,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
 static void Oval(Graphics g,int c,float x,float y,float a,float b){
  using(var brush=new SolidBrush(C(c)))g.FillEllipse(brush,x-a,y-b,a*2,b*2);
 }
 static void Fur(Graphics g,int a,int b,float x,float y,float w,float h){
  var box=new RectangleF(x-w,y-h,2*w,2*h);
  using(var brush=new LinearGradientBrush(box,C(a),C(b),75))g.FillEllipse(brush,box);
 }
 public static void Sky(Bitmap b){
  using(var g=Graphics.FromImage(b)){
   using(var fill=new LinearGradientBrush(new Rectangle(Point.Empty,b.Size),C(0x293065),C(0xb390ce),70))g.FillRectangle(fill,0,0,b.Width,b.Height);
   var rng=new Random(31);
   g.SmoothingMode=SmoothingMode.AntiAlias;
   for(int i=0;i<110;i++){
    int u=rng.Next(b.Width),v=rng.Next(b.Height);
    float r=b.Height*(i%9==0?.003f:.0013f);
    Oval(g,0xffe6bc,u,v,r,r);
    if(i%9==0){Oval(g,0xffe6bc,u,v,r*.38f,r*3);Oval(g,0xffe6bc,u,v,r*2,r*.38f);}
   }
  }
 }
 static void Ear(Graphics g,int c,float k){
  var state=g.Save();g.TranslateTransform(102,-70);g.ScaleTransform(k,k);
  using(var p=new GraphicsPath())using(var brush=new SolidBrush(C(c))){
   p.AddBezier(-78,-10,5,-112,49,-127,42,38);
   p.AddBezier(42,38,10,86,-20,55,-78,-10);g.FillPath(brush,p);
  }
  g.Restore(state);
 }
 public Rectangle Draw(Bitmap f,Bitmap bg,Point pt,float dt,bool force){
  float w=f.Width,h=f.Height,s=Math.Min(w/540,h/540);
  float tx=Math.Max(-1,Math.Min(1,(pt.X-w/2)/(w*.4f))),ty=Math.Max(-1,Math.Min(1,(pt.Y-h/2)/(h*.42f)));
  float a=1-(float)Math.Exp(-10*dt);
  time+=dt;int close=time%4.6f<.14f&&time>4.6f?1:0;
  if(!force&&blink==close&&Math.Abs(tx-x)+Math.Abs(ty-y)<.002f)return Rectangle.Empty;
  x+=(tx-x)*a;y+=(ty-y)*a;blink=close;
  var box=force?new Rectangle(Point.Empty,f.Size):Rectangle.FromLTRB((int)(w/2-250*s),0,(int)Math.Ceiling(w/2+250*s),f.Height);
  using(var g=Graphics.FromImage(f)){
   g.SetClip(box);g.DrawImageUnscaled(bg,0,0);g.SmoothingMode=SmoothingMode.AntiAlias;
   g.TranslateTransform(w/2,h/2);g.ScaleTransform(s,s);
   Oval(g,0x514575,0,204,192,22);
   Fur(g,0xffbd66,0xe27546,0,110,113,106);
   Oval(g,0xffefd5,0,137,69,67);
   foreach(int d in new[]{-1,1})Fur(g,0xfff6df,0xffcf96,d*88,184,47,30);
   g.TranslateTransform(x*19,-24+y*19);g.RotateTransform(x*13);
   foreach(int d in new[]{-1,1}){
    var state=g.Save();g.ScaleTransform(d,1);Ear(g,0xffb25b,1);Ear(g,0xe87c78,.68f);g.Restore(state);
   }
   Fur(g,0xffcf77,0xf08846,0,0,163,137);
   g.TranslateTransform(x*28,y*19);
   for(int i=-1;i<=1;i++)Oval(g,0xd97540,i*31,-93,9,23-Math.Abs(i)*6);
   foreach(int d in new[]{-1,1}){
    int u=d*68;
    Oval(g,0xff9683,d*99,43,22,10);
    if(close==0){
     Oval(g,0xfff2d8,u,0,38,45);
     Fur(g,0x251d3c,0x80405a,u+x*7,y*8,30,36);
     Oval(g,0xffffff,u+x*7-9,y*8-14,9,10);
     Oval(g,0xffddaa,u+x*7+11,y*8+11,4,4);
    }else using(var p=new Pen(C(0x38213b),6))g.DrawArc(p,u-26,-8,52,19,0,180);
    Oval(g,0xffefd5,d*24,53,39,29);
    using(var pen=new Pen(C(0x543044),4))g.DrawArc(pen,d*15-15,37,30,23,0,180);
    using(var pen=new Pen(C(0xffefd5),2))for(int j=0;j<3;j++)g.DrawLine(pen,d*106,53+j*6,d*166,41+j*20);
   }
   Oval(g,0x633049,0,36,13,9);
  }
  return box;
 }
}

static class BatmanPoster {
 static Color Ink(int n){return Color.FromArgb(255,(n>>16)&255,(n>>8)&255,n&255);}
 static void Shape(Graphics g,int color,params int[] v){
  Point[] p=new Point[v.Length/2];
  for(int i=0;i<p.Length;i++)p[i]=new Point(v[i*2],v[i*2+1]);
  using(var b=new SolidBrush(Ink(color)))g.FillPolygon(b,p);
 }
 public static void Paint(Bitmap b){
  using(var g=Graphics.FromImage(b)){
   g.SmoothingMode=SmoothingMode.AntiAlias;
   float k=Math.Min(b.Width/650f,b.Height/600f),w=b.Width/k,h=b.Height/k;
   g.TranslateTransform(b.Width/2,b.Height/2);g.ScaleTransform(k,k);
   using(var sky=new LinearGradientBrush(new RectangleF(-w,-h/2-1,w*2,h+2),Ink(0x040a24),Ink(0x58bee1),90))g.FillRectangle(sky,-w,-h,w*2,h*2);
   for(int i=32;i>0;i--)using(var halo=new SolidBrush(Color.FromArgb(5,120,207,255)))g.FillEllipse(halo,-172-i*5,-259-i*5,344+i*10,344+i*10);
   g.FillEllipse(Brushes.LightCyan,-172,-259,344,344);
   Random rand=new Random(71);
   for(int j=0;j<3;j++){
    int c=new[]{0x467c9b,0x214465,0x0c1a34}[j];
    for(int u=-(int)w/2-80;u<w/2;){
     int z=rand.Next(30,84),top=rand.Next(-115,120)+j*90;
     using(var a=new SolidBrush(Ink(c))){
      g.FillRectangle(a,u,top,z,h);g.FillRectangle(a,u+z/4,top-16,z/2,18);
      g.FillRectangle(a,u+z/2,top-rand.Next(20,105),2,109);
     }
     for(int i=u+6;i<u+z-4;i+=9)for(int y=top+7;y<h/2;y+=13)
      if(rand.Next(7)==0)g.FillRectangle(rand.Next(6)==0?Brushes.Goldenrod:Brushes.LightSteelBlue,i,y,3,5);
     u+=z+rand.Next(2,9);
    }
   }
   const int night=0x060b19;
   Shape(g,night,-80,70,-212,12,-335,5,-490,76,-650,52,-478,160,-385,119,-368,187,-287,137,-250,216,-155,160,-89,309);
   Shape(g,0x192947,-98,58,-241,36,-353,40,-480,86,-330,55,-215,64,-127,103);
   Shape(g,night,-310,325,-210,255,0,222,193,248,303,325);
   for(int d=-1;d<=1;d+=2){
    var save=g.Save();g.ScaleTransform(d,1);
    Shape(g,night,-1,-150,32,-145,58,-213,61,-85,52,-45,72,-16,151,18,184,78,207,214,278,310,-1,310);
    Shape(g,0x263855,56,-186,54,-87,39,-61,47,-130);
    Shape(g,0x13203b,54,-40,137,19,166,60,78,31,20,7);
    Shape(g,0x324664,0,48,93,33,124,80,74,148,0,170);
    Shape(g,0x152641,0,174,70,153,49,221,0,240);
    Shape(g,0x243450,147,50,180,102,197,245,169,152);
    Shape(g,0xffdb74,0,61,83,56,50,85,33,82,0,121);
    Shape(g,night,-1,55,7,49,9,65,41,67,86,53,64,69,57,87,36,82,16,92,-1,119);
    Shape(g,0xe3fbff,8,-89,46,-101,32,-86,14,-83);
    Shape(g,0xa67d71,-1,-58,30,-66,39,-48,19,-18,-1,-16);
    Shape(g,night,-1,-42,25,-40,0,-38);
    Shape(g,0x142444,0,-127,8,-74,0,-59);
    g.Restore(save);
   }
  }
 }
}
