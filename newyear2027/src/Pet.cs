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
 static Bitmap Asset(string key,string ext=".png"){
  using(var s=art.GetEntry(key+ext).Open())using(var ms=new MemoryStream()){
   s.CopyTo(ms);ms.Position=0;using(var a=new Bitmap(ms))return new Bitmap(a);
  }
 }
 static Bitmap Surface(int w,int h){return new Bitmap(w,h,PixelFormat.Format32bppPArgb);}
 static float Clamp(double t){return (float)Math.Max(0,Math.Min(1,t));}
 static int Frame(double t){return isLulu?Math.Max(26,Math.Min(383,(int)(24*t))):Math.Max(26,Math.Min(373,(int)(24*t)));}
 static double Fire {get{return isLulu?16.0:15.58;}}
 static double End {get{return Fire+6.92;}}
 // Lift midtones while keeping the flame and eye highlights below clipping.
 static byte[] LuluLight(int frame){
  double back=Clamp((80-frame)/30.0);
  var levels=new byte[256];
  for(int i=0;i<256;i++){
   double v=i/255.0;
   levels[i]=(byte)Math.Round(255*(v+(.61+.25*back)*v*(1-v)));
  }
  return levels;
 }
 static unsafe Bitmap HD(int frame){
  string k=frame.ToString();
  Bitmap photo=Asset(k,".jpg");
  byte[] light=isLulu?LuluLight(frame):null;
  using(var matte=Asset(k)){
   var bounds=new Rectangle(0,0,photo.Width,photo.Height);
   var rgb=photo.LockBits(bounds,ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
   var mask=matte.LockBits(bounds,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
   for(int y=0;y<bounds.Height;y++){
    byte* row=(byte*)rgb.Scan0+y*rgb.Stride;
    byte* alpha=(byte*)mask.Scan0+y*mask.Stride;
    for(int x=0;x<bounds.Width*4;x+=4){
     row[x+3]=alpha[x];
     if(light==null||alpha[x]==0)continue;
     row[x]=light[row[x]];
     row[x+1]=light[row[x+1]];
     row[x+2]=light[row[x+2]];
    }
   }
   matte.UnlockBits(mask);photo.UnlockBits(rgb);
  }
  return photo;
 }
 static readonly System.Media.SoundPlayer[] songs={
  new System.Media.SoundPlayer(Assembly.GetExecutingAssembly().GetManifestResourceStream("Spring.wav")),
  new System.Media.SoundPlayer(Assembly.GetExecutingAssembly().GetManifestResourceStream("Ride.wav"))
 };
 static int track;
 static bool playing;
 static void SelectTrack(int next){
  if(track==next)return;
  if(playing)songs[track].Stop();
  track=next;
  if(playing)songs[track].PlayLooping();
 }
 static void ToggleMusic(){
  if(playing)songs[track].Stop();else songs[track].PlayLooping();
  playing=!playing;
 }
 static Bitmap lastImage;
 static int lastFrame=-1;
 static Bitmap Story(double t,float scale){
  if(isLulu)scale*=.84f;
  int frame=Frame(t);
  if(frame!=lastFrame){if(lastImage!=null)lastImage.Dispose();lastImage=HD(frame);lastFrame=frame;}
  var a=lastImage;
  {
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
    int lift=t>14.3&&!isLulu?(int)(scale*2*(1+Math.Sin(t*14))):0;g.DrawImage(a,0,-lift,b.Width,b.Height+lift);
   }
   return b;
  }
 }
 static int Blink(int j,double t){
  double p=(t+new double[]{0,4.56,3.19,2.78}[j])%5.07;
  if(p>.235)return 0;
  return p<.034?1:p<.067?2:p<.13?3:p<.182?2:1;
 }
 static Bitmap packet=Asset("gift");
 static string[] wishes={"羊年大吉","喜气洋洋","三阳开泰","羊年纳福"};
 static int wish=-1;
 static void Packet(Graphics g,float x,float y,float size,float angle,float turn=0){
  if(size<2)return;
  var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(angle);
  float w=size*(.18f+.82f*Math.Abs((float)Math.Cos(turn))),h=size*1.24f;
  g.InterpolationMode=InterpolationMode.HighQualityBicubic;
  g.DrawImage(packet,-w/2+size*.025f,-h/2+size*.045f,w,h);
  g.DrawImage(packet,-w/2,-h/2,w,h);
  g.Restore(state);
 }
 static void Greeting(Graphics g,int w,int h,double gift){
  if(gift<.62||gift>4.75)return;
  float v=Clamp((gift-.62)/.55),fade=Clamp((4.75-gift)/.52);
  float size=Math.Min(w*.083f,h*.137f),x=w*.5f,y=h*(.22f+.22f*(1-v)*(1-v)+.009f*(float)Math.Sin(gift*4));
  var state=g.Save();
  g.TranslateTransform(x,y);
  float pop=Math.Max(.001f,fade*(1-(float)Math.Pow(1-v,3)+.14f*(float)Math.Sin(v*Math.PI)));
  g.ScaleTransform(pop,pop);
  float lift=Clamp((gift-1.06)/.65);lift=lift*lift*(3-2*lift);
  using(var font=new Font("Microsoft YaHei",size*.42f,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
  using(var gold=new LinearGradientBrush(new PointF(0,-size*1.3f),new PointF(0,-size*.74f),Color.LemonChiffon,Color.Gold)){
   string text=wishes[Math.Max(0,wish)%wishes.Length];
   float yy=-size*lift;
   using(var outline=new GraphicsPath()){
    outline.AddString(text,font.FontFamily,(int)FontStyle.Bold,font.Size,new PointF(0,yy),fmt);
    using(var pen=new Pen(Color.Maroon,size*.046f)){pen.LineJoin=LineJoin.Round;g.DrawPath(pen,outline);}
    g.FillPath(gold,outline);
   }
  }
  Packet(g,0,0,size,4*(float)Math.Sin(gift*3));
  g.Restore(state);
 }
 static Bitmap Friend(int j,double t,double gift,int height){
  double phase=gift-.08*j;
  float bow=phase>=0&&phase<.82?(float)Math.Pow(Math.Sin(phase*Math.PI/.82),2):0;
  float hop=phase>.82&&phase<1.34?(float)Math.Sin((phase-.82)*Math.PI/.52):0;
  int lid=bow>.55?3:Blink(j,t);
  int depth=(int)Math.Round(8*bow);
  string key=isLulu&&depth>0?"b"+order[j]+depth:"p"+order[j]+lid;
  if(!peers.ContainsKey(key))peers[key]=Asset(key);
  var a=peers[key];int w=(int)(height*(double)a.Width/a.Height);
  var b=Surface(w,height*5/4);
  using(var g=Graphics.FromImage(b)){
   g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   int h=(int)(height*(.994+.006*Math.Sin(t*2.3+j)-(isLulu?.045:.16)*bow));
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
  if(gift>=0&&gift<5.35){
   for(int i=0;i<36;i++){
    int j=i%4;
    float u=(float)((gift-.91-.085*j-.19*(i/4))/(2.12+.12*(i%5)));
    if(u<=0||u>=1)continue;
    float start=origins[j].X,sy=origins[j].Y;
    float target=w*(.04f+.92f*((i*13)%36)/35);
    float sweep=1-(float)Math.Pow(1-u,3);
    float drift=(float)Math.Sin(u*7+i)*w*.029f*u;
    float px=start+(target-start)*sweep+drift;
    float apex=h*(.025f+.043f*(i%8));
    float py=u<.42f?apex+(sy-apex)*(float)Math.Pow(1-u/.42f,2):apex+(h+120-apex)*(float)Math.Pow((u-.42)/.58,1.6);
    float size=Math.Min(w/15f,h/8f)*(.37f+.135f*(i%5))*Clamp(u*10);
    float tilt=26*(float)Math.Sin(u*7+i)+11*(float)Math.Cos(u*4+i);
    for(int k=1;k<=4;k++){
     float dx=px+size*.46f*(float)Math.Sin(i+k+u*12),dy=py-size*.2f*k;
     g.FillEllipse(Brushes.Gold,dx,dy,k*.8f,k*.8f);
    }
    Packet(g,px,py,size,tilt,(float)(u*Math.PI*(2+i%3)));
   }
   Greeting(g,w,h,gift);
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
  wish=(wish+1)%wishes.Length;giftAt=clock.Elapsed.TotalSeconds;if(pauseAt<0&&giftAt-paused<End)pauseAt=giftAt;
 }
 static bool isLulu;
 static double changedAt=-1;
 static readonly bool hasLulu=Array.IndexOf(Assembly.GetExecutingAssembly().GetManifestResourceNames(),"Lulu.zip")>=0;
 static void SelectPet(bool lulu){
  if(lulu==isLulu||(lulu&&!hasLulu))return;
  var next=new ZipArchive(Assembly.GetExecutingAssembly().GetManifestResourceStream(lulu?"Lulu.zip":"Art.zip"));
  foreach(var bitmap in peers.Values)bitmap.Dispose();
  peers.Clear();
  if(lastImage!=null)lastImage.Dispose();
  lastImage=null;lastFrame=-1;
  double oldFire=Fire;
  art.Dispose();art=next;isLulu=lulu;
  if(stage!=null){
   changedAt=clock.Elapsed.TotalSeconds;
   if(changedAt-paused<oldFire)skyAt+=Fire-oldFire;
   if(!stage.Visible&&pauseAt<0&&changedAt-paused>=oldFire+6.92)paused=Math.Min(paused,changedAt-End);
   Tick();
  }
 }
 static void Wire(Layer a,int index){
  var menu=new ContextMenuStrip();
  menu.Items.Add("拜年红包",null,(s,e)=>Give());
  var bgm=new ToolStripMenuItem("关闭 BGM");
  bgm.Click+=(s,e)=>ToggleMusic();
  menu.Opening+=(s,e)=>bgm.Text=playing?"关闭 BGM":"开启 BGM";
  menu.Items.Add(bgm);
  var forms=new ToolStripMenuItem("切换形态");
  var frog=new ToolStripMenuItem("奶蛙");
  var lulu=new ToolStripMenuItem(hasLulu?"噜噜":"噜噜（待接入）"){Enabled=hasLulu};
  frog.Click+=(s,e)=>SelectPet(false);
  lulu.Click+=(s,e)=>SelectPet(true);
  forms.DropDownOpening+=(s,e)=>{frog.Checked=!isLulu;lulu.Checked=isLulu;};
  forms.DropDownItems.Add(frog);forms.DropDownItems.Add(lulu);menu.Items.Add(forms);
  var tracks=new ToolStripMenuItem("切换背景音乐");
  var spring=new ToolStripMenuItem("原版跨年配乐");
  var ride=new ToolStripMenuItem("吕布骑电瓶车（通透小曲） - DJ阿楠");
  spring.Click+=(s,e)=>SelectTrack(0);
  ride.Click+=(s,e)=>SelectTrack(1);
  tracks.DropDownItems.Add(spring);tracks.DropDownItems.Add(ride);
  tracks.DropDownOpening+=(s,e)=>{spring.Checked=track==0;ride.Checked=track==1;};
  menu.Items.Add(tracks);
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
  int opacity=isLulu?255:90+(int)(165*Clamp((t-changedAt)/.19));
  bool giving=gift>=0&&gift<5.35,story=t-paused<End&&!giving;if(pauseAt>=0&&!giving){paused+=t-pauseAt;skyAt+=t-pauseAt;pauseAt=-1;story=t-paused<End;}t-=paused;
  if(pauseAt>=0)fire=-1;bool effects=(fire>=0&&fire<6.95)||giving;
  timer.Interval=effects?32:story?33:40;
  if(story){
   foreach(var a in pets)a.Hide();
   using(var b=Story(t,scale))
    stage.PaintAt(b,new Point(desk.Left+(desk.Width-b.Width)/2,desk.Bottom-b.Height+(int)(30*scale)),opacity);
  }else{
   stage.Hide();
   for(int i=0;i<4;i++){
    using(var b=Friend(i,t,gift,height))pets[i].PaintAt(b,new Point(anchors[i].X-b.Width/2,anchors[i].Y-b.Height),opacity);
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
  for(int frame=0;frame<720;frame++){
   double t=frame/24.0,gift=t-23.4;
   using(var b=Surface(1280,720))using(var g=Graphics.FromImage(b)){
    using(var bg=new LinearGradientBrush(new Rectangle(0,0,1280,720),Color.FromArgb(12,22,53),Color.FromArgb(84,33,64),66))g.FillRectangle(bg,0,0,1280,720);
    var points=new Point[4];
    for(int j=0;j<4;j++)points[j]=new Point(640+(int)((j-1.5)*195),535);
    if(t<End){
     using(var a=Story(t,2f))g.DrawImageUnscaled(a,(1280-a.Width)/2,720-a.Height+60);
    }else for(int j=0;j<4;j++){
     using(var a=Friend(j,t,gift,300))g.DrawImageUnscaled(a,points[j].X-a.Width/2,685-a.Height);
    }
    Sky(g,1280,720,t-Fire,gift,points);
    b.Save(Path.Combine(folder,frame.ToString("000")+".png"),ImageFormat.Png);
   }
  }
 }
 [STAThread]static void Main(string[] args){
  SetProcessDPIAware();
  if(args.Length==2&&(args[0]=="--preview"||args[0]=="--lulu-preview")){
   if(args[0]=="--lulu-preview")SelectPet(true);
   Preview(args[1]);return;
  }
  Application.EnableVisualStyles();
  stage=new Layer();sky=new Layer(true);Wire(stage,-1);
  for(int j=0;j<4;j++){pets[j]=new Layer();Wire(pets[j],j);}
  bool testing=args.Length==1&&args[0]=="--check";
  foreach(var song in songs)song.Load();
  if(!testing)ToggleMusic();
  Application.ApplicationExit+=(s,e)=>{foreach(var song in songs)song.Dispose();};
  Play();int count=0;
  timer.Tick+=(s,e)=>{
   if(testing){
    if(count==1||count==3){stage.ContextMenuStrip.Items[1].PerformClick();if(playing!=(count==1))throw new Exception("BGM");}
    if(count==1||count==2||count==5||count==7){
     int next=count==1||count==5?1:0;
     var owner=count<5?stage:pets[count-5];
     var list=(ToolStripMenuItem)owner.ContextMenuStrip.Items[3];
     list.DropDownItems[next].PerformClick();
     if(track!=next||playing!=(count<5))throw new Exception("Track");
    }
    if(count==0){
     foreach(var layer in new Layer[]{stage,pets[0],pets[1],pets[2],pets[3]}){
      var forms=(ToolStripMenuItem)layer.ContextMenuStrip.Items[2];
      if(forms.Text!="切换形态"||forms.DropDownItems[1].Enabled!=hasLulu)throw new Exception("Selector");
      forms.DropDownItems[0].PerformClick();
     }
    }
    if(count==1||count==4||count==9||count==12){
     bool target=count==1||count==9;
     var switcher=(ToolStripMenuItem)stage.ContextMenuStrip.Items[2];
     switcher.DropDownItems[target?1:0].PerformClick();
     if(isLulu!=target)throw new Exception("Form");
    }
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
