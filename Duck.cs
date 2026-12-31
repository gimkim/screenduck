using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;

[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyProduct("ScreenDuck")]
partial class Duck : Form {
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr w,IntPtr screen,ref Point pos,ref Size size,IntPtr dc,ref Point src,int key,ref Blend blend,int flags);
    [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend { public byte op,flags,alpha,format; }
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    protected override CreateParams CreateParams { get { var p=base.CreateParams; p.ExStyle|=0x80000|0x80|0x8000000; return p; } }
    protected override bool ShowWithoutActivation { get {return true;} }

    const int ink=0x563936, white=0xfffdf3, orange=0xffae3e;
    static Color C(int n){return Color.FromArgb(n>>16,(n>>8)&255,n&255);}
    static void Oval(Graphics g,int c,float x,float y,float w,float h){
        using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x,y,w,h);
    }
    // Each sequence after the starting point describes cubic Bezier curves.
    static void Shape(Graphics g,int c,float stroke,params float[] a){
        using(var path=new GraphicsPath()){
            for(int i=2;i<a.Length;i+=6)path.AddBezier(a[i-2],a[i-1],a[i],a[i+1],a[i+2],a[i+3],a[i+4],a[i+5]);
            if(c>=0){path.CloseFigure();using(var b=new SolidBrush(C(c)))g.FillPath(b,path);}
            if(stroke>0)using(var p=new Pen(C(ink),stroke)){
                p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;g.DrawPath(p,path);
            }
        }
    }
    static void PaintDuck(Graphics g,double phase,bool running,bool rest,bool blink,float love,bool held){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        float swing=rest?0:(float)Math.Sin(phase), bounce=rest?0:Math.Abs(swing);
        float lift=bounce*(running?7:3)+(held?9:love*14);
        using(var shade=new SolidBrush(Color.FromArgb(51,61,39,49)))g.FillEllipse(shade,35+lift,139,88-lift*2,10);
        for(int i=-1;i<=1;i+=2){
            var leg=g.Save();
            float step=swing*i;
            g.TranslateTransform(80+i*7+step*(running?21:11),132-(rest?0:Math.Max(0,i*(float)Math.Cos(phase))*8)-love*14-(held?10:0));
            g.RotateTransform(held?30:-step*(running?32:15));
            Shape(g,i<0?0xe78232:orange,3, -6,-9, -5,-14,4,-13,5,-7, 4,0,6,0,12,1, 22,4,17,11,9,11, -6,12,-11,11,-6,-9);
            g.Restore(leg);
        }
        g.TranslateTransform(0,-lift);
        if(running)g.TranslateTransform(4,1);
        // Rounded rump and upturned tail
        Shape(g,white,3.5f, 38,89, 26,89,17,74,15,83, 13,90,19,99,26,104, 31,124,53,134,82,133, 119,133,132,111,118,88, 107,69,65,72,38,89);
        Shape(g,0xe6e4ee,0, 28,102, 49,128,100,132,122,104, 120,138,41,144,28,102);
        var wing=g.Save();
        g.TranslateTransform(69,98);g.RotateTransform(held?-65:running?20+15*swing:5*swing);
        Shape(g,0xfff6df,2.7f, 10,-6, -4,-14,-18,-3,-30,-4, -30,2,-25,6,-20,7, -24,14,-14,14,-10,13, 8,23,24,2,10,-6);
        g.Restore(wing);
        // Coral kerchief
        Shape(g,0xf46056,2.7f, 70,76, 53,67,49,76,36,72, 41,80,44,82,49,82, 46,86,46,87,46,90, 59,90,67,83,70,76);
        Shape(g,0xff7061,3, 64,76, 67,92,94,91,103,104, 108,107,116,93,117,81, 117,70,79,65,64,76);
        Oval(g,0xffdc89,103,93,5,5);
        g.TranslateTransform(running?6:0,(float)Math.Sin(phase*2)*1.3f);
        Shape(g,white,3.5f, 76,32, 66,23,81,22,87,28, 86,18,99,23,100,29, 122,29,133,45,132,61, 140,82,119,92,96,92, 69,92,52,80,56,61, 57,47,64,37,76,32);
        Shape(g,0xf3ebde,0, 58,62, 62,86,104,94,131,75, 120,97,52,96,58,62);
        Oval(g,0xffb4a6,79,68,19,10);
        if(blink||love>0)Shape(g,-1,3.6f,95,62,97,57,103,57,105,62);
        else {
            Oval(g,0x392829,94,52,13,16);Oval(g,0x875443,97,62,7,4);
            Oval(g,0xffffff,96,54,5,5);Oval(g,0xffffff,102,60,2,2);
        }
        Shape(g,orange,3, 120,67, 123,63,128,60,133,62, 138,64,147,62,147,68, 147,75,129,80,120,70, 119,69,119,68,120,67);
        Shape(g,-1,1.7f,122,69,127,71,138,71,145,68);
        Oval(g,ink,130,64,3,2);
    }
    static Bitmap Frame(int side,int dir,double phase,bool run,bool rest,bool blink,float love,bool held,int style=0,int action=-1,double time=0,double gait=0,float step=31,float movement=-1,float exit=0){
        var bmp=new Bitmap(side,side,PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(bmp)){
            if(dir<0)g.TranslateTransform(side,0);
            g.ScaleTransform(dir*side/166f,side/166f);
            g.SmoothingMode=SmoothingMode.AntiAlias;var s=g.Save();if(style==6){
                using(var shade=new SolidBrush(Color.FromArgb(43,55,34,65)))g.FillEllipse(shade,32,138,102,11);
                JardinFrame(g,action,time,gait,step,movement<0?(rest?0:1):movement,exit,love,held,blink);
            }else if(style!=0)Alternate(g,style,phase,run,rest,blink,love,held);else PaintDuck(g,phase,run,rest,blink,love,held);g.Restore(s);
            if(love>0){
                g.TranslateTransform(48,27-14*love);g.ScaleTransform(love,love);
                Shape(g,0xff5870,2,0,10,-25,-5,-8,-17,0,-8,8,-17,25,-5,0,10);
            }
        }
        return bmp;
    }
    readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=16};
    readonly Random rng=new Random();
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    NotifyIcon tray;
    Rectangle area;
    double x,y,phase,remaining=3,last,loveTime;
    int dir=1,mode=1,side,normal;
    bool paused,held,moved;
    Point anchor,start;
    Duck(){
        FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; TopMost=true; StartPosition=FormStartPosition.Manual;
        AutoScaleMode=AutoScaleMode.None;
        area=Screen.PrimaryScreen.WorkingArea;
        using(var g=Graphics.FromHwnd(IntPtr.Zero))normal=(int)(166*g.DpiX/96);
        side=normal;Size=new Size(side,side);
        x=area.Left+area.Width*.3;y=area.Bottom-side*.91;
        Location=new Point((int)x,(int)y);
        Options();GestureMenu();
        var pause=menu.Items.Add("พักเดิน");
        pause.Click+=delegate{paused=!paused;pause.Text=paused?"เดินต่อ":"พักเดิน";};
        menu.Items.Add("วิ่งเล่น",null,delegate{EndAction();paused=false;pause.Text="พักเดิน";mode=2;remaining=3;});
        var sizes=new ToolStripMenuItem("ขนาด");
        menu.Items.Add(sizes);
        foreach(int scale in new[]{70,100,140}){
            int value=scale;
            sizes.DropDownItems.Add(value+"%",null,delegate{
                int next=normal*value/100;x+=(side-next)*.5;y+=(side-next)*.91;side=next;PickTarget();Clamp();Draw();
            });
        }
        menu.Items.Add("ปิดโปรแกรม",null,delegate{Close();});
        tray=new NotifyIcon{Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath),Visible=true,Text="Call Duck",ContextMenuStrip=menu};
        tray.DoubleClick+=delegate{area=Screen.PrimaryScreen.WorkingArea;x=area.Left+area.Width*.45;y=area.Bottom-side*.91;PickTarget();loveTime=.6;};
        Shown+=delegate{Draw();last=clock.Elapsed.TotalSeconds;timer.Start();};
        timer.Tick+=Tick;
        FormClosed+=delegate{timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();};
    }
    void Clamp(){
        x=Math.Max(area.Left,Math.Min(area.Right-side,x));
        y=Math.Max(area.Top,Math.Min(area.Bottom-side*.91,y));
    }
    protected override void OnMouseDown(MouseEventArgs e){
        if(e.Button==MouseButtons.Right){menu.Show(Cursor.Position);return;}
        if(e.Button!=MouseButtons.Left)return;
        EndAction();held=true;Capture=true;moved=false;anchor=e.Location;start=Cursor.Position;
    }
    protected override void OnMouseMove(MouseEventArgs e){
        if(!held)return;
        Point p=Cursor.Position;
        if(Math.Abs(p.X-start.X)+Math.Abs(p.Y-start.Y)>4)moved=true;
        if(moved){area=Screen.FromPoint(p).WorkingArea;x=p.X-anchor.X;y=p.Y-anchor.Y;Clamp();Draw();}
    }
    protected override void OnMouseUp(MouseEventArgs e){
        if(!held)return;
        held=false;Capture=false;if(!moved)loveTime=.7;else PickTarget();
    }
    protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)held=false;}
    bool Rest {get{return paused||held||menu.Visible||mode==0;}}
    void Tick(object sender,EventArgs e){
        double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.08,now-last);last=now;
        loveTime=Math.Max(0,loveTime-dt);
        if(!held&&!menu.Visible&&(!paused||requested)){
            UpdateBird(dt,Cursor.Position);
        }
        bool active=style==6&&gesture<0&&!Rest;
        walking=Math.Max(0,Math.Min(1,walking+(active?1:-1)*dt*5));
        int interval=style==6&&(active||gesture>=0||walking>0)?16:30;
        if(timer.Interval!=interval)timer.Interval=interval;
        phase+=dt*(Rest?2:mode==2?21:10);
        Draw();
    }
    void Draw(){
        float love=(float)Math.Sin(loveTime*Math.PI/.7);
        using(var b=Frame(side,dir,phase,mode==2&&!Rest,Rest,clock.Elapsed.TotalSeconds%3.9<.14,love,held,style,gesture,elapsed,cycle,(float)strideLength,Ease(walking),(float)exitTime)){
            IntPtr dc=CreateCompatibleDC(IntPtr.Zero),h=b.GetHbitmap(Color.FromArgb(0)),old=SelectObject(dc,h);
            var pos=new Point((int)x,(int)y);var src=Point.Empty;var size=b.Size;
            var blend=new Blend{alpha=255,format=1};
            bool ok=UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref size,dc,ref src,0,ref blend,2);
            int error=Marshal.GetLastWin32Error();
            SelectObject(dc,old);DeleteObject(h);DeleteDC(dc);
            if(!ok)throw new System.ComponentModel.Win32Exception(error);
        }
    }
    [STAThread] static void Main(string[] args){
        SetProcessDPIAware();
        if(args.Length>0&&args[0]=="gallery"){Gallery();return;}
        if(args.Length>0&&args[0]=="preview"){
            using(var b=Frame(256,1,0,false,true,false,0,false)){
                b.Save("preview.png",ImageFormat.Png);
                using(var file=System.IO.File.Create("duck.ico"))Icon.FromHandle(b.GetHicon()).Save(file);
            }
            return;
        }
        bool first;
        using(var guard=new Mutex(true,"ScreenCallDuckLocal",out first)){
            if(!first)return;
            Application.EnableVisualStyles();Application.Run(new Duck());
        }
    }
}







