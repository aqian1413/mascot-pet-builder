using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;

class Layer:Form {
 [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dst,ref Point pt,ref Size size,IntPtr src,ref Point zero,int key,ref int blend,int flags);
 [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr h);
 [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);
 [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr h);
 public void CheckDoubleClick(){OnMouseDoubleClick(new MouseEventArgs(MouseButtons.Left,2,5,5,0));}
 bool pass;
 public Layer(bool transparent=false){
  pass=transparent;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;TopMost=true;
  SetStyle(ControlStyles.StandardClick|ControlStyles.StandardDoubleClick,true);
 }
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var v=base.CreateParams;v.ExStyle|=0x8080080|(pass?32:0);return v;}}
 public void PaintAt(Bitmap b,Point pos,int alpha=255){
  var z=new Point();var size=b.Size;int blend=(1<<24)|(alpha<<16);
  var dc=CreateCompatibleDC(IntPtr.Zero);var bm=b.GetHbitmap(Color.FromArgb(0));var old=SelectObject(dc,bm);
  bool ok=UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref size,dc,ref z,0,ref blend,2);
  SelectObject(dc,old);DeleteObject(bm);DeleteDC(dc);
  if(!ok)throw new Exception("Layer failed");
  if(!Visible)Show();
 }
}

class Pet {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 static ZipArchive art=new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream("Art.zip"));
 static Dictionary<string,Bitmap> peers=new Dictionary<string,Bitmap>();
 static int[] order={1,2,4,3};
 static Bitmap Asset(string key){
  using(var s=art.GetEntry(key+".png").Open())using(var ms=new MemoryStream()){
   s.CopyTo(ms);ms.Position=0;using(var a=new Bitmap(ms))return new Bitmap(a);
  }
 }
 static Bitmap Surface(int w,int h){return new Bitmap(w,h,PixelFormat.Format32bppPArgb);}
 static float Clamp(double t){return (float)Math.Max(0,Math.Min(1,t));}
 static int Frame(double t){
  int f=(int)(24*t);
  if(f<320)return Math.Max(26,f);
  if(f<360)return 280-(f-320)*54/40;
  if(f<414)return 227+f-360;
  return Math.Min(373,319+f-414);
 }
 const double Fire=19.5, End=26.4;
 static Bitmap Story(double t,float scale){
  using(var a=Asset(Frame(t).ToString())){
   var b=Surface((int)(480*scale),(int)(360*scale));
   using(var g=Graphics.FromImage(b)){
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
    float reveal=Clamp(t/.83);
    g.SetClip(new RectangleF(0,0,b.Width,b.Height));
    if(reveal<1){
     float y=(1-reveal)*(b.Height+b.Width*.36f);
     using(var path=new GraphicsPath()){
      path.AddPolygon(new PointF[]{new PointF(0,y),new PointF(b.Width,y-b.Width*.36f),new PointF(b.Width,b.Height+1),new PointF(0,b.Height+1)});
      g.SetClip(path);
     }
    }
    int lift=t>18.3?(int)(scale*2*(1+Math.Sin(t*14))):0;g.DrawImage(a,0,-lift,b.Width,b.Height+lift);
   }
   return b;
  }
 }
 static int Blink(int j,double t){
  double p=(t+new double[]{0,4.56,3.19,2.78}[j])%5.07;
  if(p>.235)return 0;
  return p<.034?1:p<.067?2:p<.13?3:p<.182?2:1;
 }
 static void Packet(Graphics g,float x,float y,float size,float angle){
  if(size<1)return;var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(angle);g.ScaleTransform(size/48,size/48);
  using(var fill=new LinearGradientBrush(new Point(-25,-34),new Point(25,34),Color.FromArgb(255,65,40),Color.FromArgb(174,4,26))){
   g.FillRectangle(fill,-24,-33,48,66);g.DrawRectangle(Pens.Gold,-22,-31,44,62);
  }
  g.FillPie(Brushes.Firebrick,-24,-51,48,38,0,180);g.DrawArc(Pens.Gold,-24,-51,48,38,0,180);
  g.FillEllipse(Brushes.Gold,-13,-12,26,26);
  using(var font=new Font("Microsoft YaHei",16,FontStyle.Bold,GraphicsUnit.Pixel))g.DrawString("福",font,Brushes.DarkRed,-11,-10);
  g.Restore(state);
 }
 static Bitmap Friend(int j,double t,double gift,int height){
  double phase=gift-.08*j;
  float bow=phase>=0&&phase<.82?(float)Math.Pow(Math.Sin(phase*Math.PI/.82),2):0;
  float hop=phase>.82&&phase<1.34?(float)Math.Sin((phase-.82)*Math.PI/.52):0;
  int lid=bow>.55?3:Blink(j,t);
  string key="p"+order[j]+lid;
  if(!peers.ContainsKey(key))peers[key]=Asset(key);
  var a=peers[key];int w=(int)(height*a.Width/360.0);
  var b=Surface(w,height*5/4);
  using(var g=Graphics.FromImage(b)){
   g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   int h=(int)(height*(.994+.006*Math.Sin(t*2.3+j)-.16*bow));
   int top=b.Height-h-(int)(hop*height*.11);
   g.DrawImage(a,0,top,w,h);
   if(phase>0&&phase<1.24){
    float k=Clamp(phase*5)*Clamp((1.24-phase)*6);
    Packet(g,w*.5f,top+h*(.56f-.23f*hop),w*.48f*k,0);
   }
  }
  return b;
 }
 static Color[] hues={Color.Gold,Color.Salmon,Color.Aqua,Color.HotPink,Color.Orange,Color.LightSkyBlue,Color.Khaki};
 static void Sky(Graphics g,int w,int h,double t,double gift,Point[] origins){
  g.SmoothingMode=SmoothingMode.AntiAlias;
  var rng=new Random(2027);
  if(t>=0&&t<7){
   using(var pen=new Pen(Color.White,2)){
    pen.StartCap=pen.EndCap=LineCap.Round;
    for(int j=0;j<17;j++){
     double dt=t-j*.201;
     float x=w*(.06f+.88f*((j*7+3)%17)/16),y=h*(.08f+.066f*(j%5));
     if(dt<0)continue;
     if(dt<.68){
      float a=(float)(1-dt/.68),py=y+(h-y)*a*a;
      for(int k=0;k<17;k++){
       pen.Color=Color.FromArgb(255-14*k,Color.Gold);
       pen.Width=4-k*.18f;g.DrawLine(pen,x,py+k*4,x,py+k*4+4);
      }
      continue;
     }
     rng=new Random(2027+j);float age=(float)dt-.68f;
     if(age>3.2)continue;
     for(int i=0;i<104;i++){
      double angle=i*2.39996;float radius=(float)(.08+.21*rng.NextDouble())*h;
      float vx=(float)Math.Cos(angle)*radius,vy=(float)Math.Sin(angle)*radius;
      float gravity=h*(float)(.093+.055*rng.NextDouble());
      float r=(float)(1-Math.Exp(-age*2.75)),pre=Math.Max(0,age-.047f),r0=(float)(1-Math.Exp(-pre*2.75));
      float px=x+vx*r,py=y+vy*r+age*age*gravity;
      float qx=x+vx*r0,qy=y+vy*r0+pre*pre*gravity;
      if(py>h+60)continue;
      Color c=i%4==0?Color.LemonChiffon:hues[j%7];
      int opacity=(int)(Clamp((3.2-age)*1.4)*(190+64*Math.Sin(i+age*13)));
      pen.Color=Color.FromArgb(opacity/5,c);pen.Width=5;g.DrawLine(pen,qx,qy,px,py);
      pen.Color=Color.FromArgb(opacity,c);pen.Width=i%3==0?2.4f:1.4f;g.DrawLine(pen,qx,qy,px,py);
      if(i%5==0)g.FillEllipse(Brushes.Cornsilk,px-1,py-1,3,3);
     }
    }
   }
  }
  if(gift>=0&&gift<4.3){
   for(int i=0;i<28;i++){
    int j=i%4;float u=(float)(gift-1.01-.08*j-.17*(i/4));
    if(u<0||u>2)continue;
    float x=origins[j].X+(w*(.04f+.92f*((i*11)%28)/27)-origins[j].X)*Clamp(u*.92);
    float y=origins[j].Y-(float)(Math.Min(origins[j].Y*.91,h*(.42+.08*(i%5)))*u*(2-u))+(h-origins[j].Y+70)*u*u*.25f;
    Packet(g,x,y,Math.Min(55,w/30f)*Clamp(u*7),25*(float)Math.Sin(4*u+i));
   }
   if(gift>.4&&gift<3.35){
    var state=g.Save();g.TranslateTransform(w/2,h*.18f);
    float s=Clamp((gift-.4)*4)*Clamp((3.35-gift)*4)*Math.Min(1,w/900f);s=Math.Max(.01f,s);g.ScaleTransform(s,s);
    g.FillRectangle(Brushes.DarkRed,-156,-36,312,72);g.DrawRectangle(Pens.Gold,-152,-32,304,64);
    using(var font=new Font("Microsoft YaHei",30,FontStyle.Bold,GraphicsUnit.Pixel))
    using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
     g.DrawString("新春大吉   福气满满",font,Brushes.Gold,new RectangleF(-155,-36,310,72),format);
    g.Restore(state);
   }
  }
 }

 static Layer stage,sky;
 static Layer[] pets=new Layer[4];
 static Point[] anchors=new Point[4];
 static Rectangle screen,desk;
 static Stopwatch clock=new Stopwatch();
 static double paused, pauseAt;static double giftAt=-100,skyAt=Fire;
 static Timer timer=new Timer();
 static float scale;
 static int height;
 static void ResetPositions(){
  screen=Screen.PrimaryScreen.Bounds;desk=Screen.PrimaryScreen.WorkingArea;
  scale=Math.Min(2f,Math.Min(desk.Width/640f,desk.Height/480f));
  height=(int)(158*scale);
  for(int i=0;i<4;i++)anchors[i]=new Point(desk.Left+desk.Width/2+(int)((i-1.5)*height*.65),desk.Bottom-12);
 }
 static void Play(){
  ResetPositions();paused=0;pauseAt=-1;clock.Restart();giftAt=-100;skyAt=Fire;
 }
 static void Give(){
  giftAt=clock.Elapsed.TotalSeconds;if(pauseAt<0&&giftAt-paused<End)pauseAt=giftAt;
 }
 static void Wire(Layer a,int index){
  var menu=new ContextMenuStrip();
  menu.Items.Add("拜年红包",null,(s,e)=>Give());
  menu.Items.Add("再放一次烟花",null,(s,e)=>skyAt=clock.Elapsed.TotalSeconds);
  menu.Items.Add("重看换位摔跤",null,(s,e)=>{Play();paused=-227.0/24;skyAt=Fire+paused;});
  menu.Items.Add("重播跨年动画",null,(s,e)=>Play());
  menu.Items.Add("回到桌面底部",null,(s,e)=>ResetPositions());
  var pin=new ToolStripMenuItem("置顶"){Checked=true,CheckOnClick=true};
  pin.CheckedChanged+=(s,e)=>{stage.TopMost=pin.Checked;foreach(var p in pets)p.TopMost=pin.Checked;};
  menu.Opening+=(s,e)=>pin.Checked=stage.TopMost;
  menu.Items.Add(pin);menu.Items.Add("退出全部",null,(s,e)=>Application.Exit());
  a.ContextMenuStrip=menu;
  a.MouseDoubleClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Give();};
  if(index<0)return;
  Point start=new Point(),home=new Point();bool dragging=false;
  a.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){start=Cursor.Position;home=anchors[index];dragging=true;}};
  a.MouseMove+=(s,e)=>{
   if(!dragging)return;
   Point pt=Cursor.Position;
   anchors[index]=new Point(Math.Max(desk.Left+height/3,Math.Min(desk.Right-height/3,home.X+pt.X-start.X)),Math.Max(desk.Top+height,Math.Min(desk.Bottom,home.Y+pt.Y-start.Y)));
  };
  a.MouseUp+=(s,e)=>dragging=false;
 }
 static void Tick(){
  double t=clock.Elapsed.TotalSeconds,gift=t-giftAt,fire=t-skyAt;
  bool giving=gift>=0&&gift<4.3,story=t-paused<End&&!giving;if(pauseAt>=0&&!giving){paused+=t-pauseAt;skyAt+=t-pauseAt;pauseAt=-1;story=t-paused<End;}t-=paused;
  if(pauseAt>=0)fire=-1;bool effects=(fire>=0&&fire<6.95)||giving;
  timer.Interval=effects?32:story?33:40;
  if(story){
   foreach(var a in pets)a.Hide();
   using(var b=Story(t,scale))
    stage.PaintAt(b,new Point(desk.Left+(desk.Width-b.Width)/2,desk.Bottom-b.Height+(int)(30*scale)));
  }else{
   stage.Hide();
   for(int i=0;i<4;i++){
    using(var b=Friend(i,t,gift,height))pets[i].PaintAt(b,new Point(anchors[i].X-b.Width/2,anchors[i].Y-b.Height));
   }
  }
  if(effects){
   var points=new Point[4];for(int i=0;i<4;i++)points[i]=new Point(anchors[i].X-screen.Left,anchors[i].Y-screen.Top-height/2);
   using(var b=Surface(screen.Width,screen.Height)){
    using(var g=Graphics.FromImage(b))Sky(g,b.Width,b.Height,fire,gift,points);
    sky.PaintAt(b,screen.Location);
   }
  }else sky.Hide();
 }
 static void Preview(string folder){
  Directory.CreateDirectory(folder);
  for(int frame=0;frame<396;frame++){
   double t=frame/12.0,gift=t-27.5;
   using(var b=Surface(960,540))using(var g=Graphics.FromImage(b)){
    using(var bg=new LinearGradientBrush(new Rectangle(0,0,960,540),Color.FromArgb(12,22,53),Color.FromArgb(84,33,64),66))g.FillRectangle(bg,0,0,960,540);
    var points=new Point[4];
    for(int j=0;j<4;j++)points[j]=new Point(480+(int)((j-1.5)*137),408);
    if(t<End){
     using(var a=Story(t,1.4f))g.DrawImageUnscaled(a,(960-a.Width)/2,540-a.Height+42);
    }else for(int j=0;j<4;j++){
     using(var a=Friend(j,t,gift,210))g.DrawImageUnscaled(a,points[j].X-a.Width/2,515-a.Height);
    }
    Sky(g,960,540,t-Fire,gift,points);
    b.Save(Path.Combine(folder,frame.ToString("000")+".png"),ImageFormat.Png);
   }
  }
 }
 [STAThread]static void Main(string[] args){
  SetProcessDPIAware();
  if(args.Length==2&&args[0]=="--preview"){Preview(args[1]);return;}
  Application.EnableVisualStyles();
  stage=new Layer();sky=new Layer(true);Wire(stage,-1);
  for(int j=0;j<4;j++){pets[j]=new Layer();Wire(pets[j],j);}
  bool testing=args.Length==1&&args[0]=="--check";
  Play();int count=0;
  timer.Tick+=(s,e)=>{
   if(testing){
    if(count==2)skyAt=clock.Elapsed.TotalSeconds-1;
    if(count==5){stage.ContextMenuStrip.Items[0].PerformClick();if(giftAt<0)throw new Exception("Menu");giftAt-=1.25;}
    if(count==8){paused=-28;pauseAt=-1;giftAt=-100;}if(count==10){pets[2].CheckDoubleClick();if(giftAt<0)throw new Exception("Click");giftAt-=2.1;}if(count==13){Application.Exit();return;}
    count++;
   }
   Tick();
  };
  timer.Start();Application.Run();
 }
}
