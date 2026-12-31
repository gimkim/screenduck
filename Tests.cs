using System;
using System.Drawing;
using System.Windows.Forms;
partial class Duck {
  static void Assert(bool ok){if(!ok)throw new Exception("failure");}
  [STAThread] static void Test(){
    Application.EnableVisualStyles();
    using(var d=new Duck()){
      try{
        Assert(((ToolStripMenuItem)d.menu.Items[0]).DropDownItems.Count==Looks.Length);
        d.area=new Rectangle(0,0,1500,900);d.side=166;
        for(int r=0;r<2;r++)for(int f=0;f<3;f++){
          d.range=r;d.follow=f;d.x=200;d.y=600;d.PickTarget();d.ResetChase();
          bool chasing=false,finished=false,vertical=false;
          for(int i=0;i<3600;i++){
            d.Advance(.03,new Point(1300,180));
            Assert(d.x>=0&&d.x<=1334&&d.y>=0&&d.y<750);
            if(Math.Abs(d.y-600)>10)vertical=true;
            if(d.chase>0)chasing=true;else if(chasing)finished=true;
          }
          Assert(vertical==(r==1));
          Assert(f!=1||(d.x>1100&&d.arrived&&(r==0||d.y<200)));
          Assert(f!=2||finished);
          Console.WriteLine("OK "+r+" "+f);
        }
        for(int s=0;s<Looks.Length;s++)for(int i=0;i<30;i++)using(var b=Frame(166,i%2==0?1:-1,i*.4,true,false,false,0,false,s))Assert(b.GetPixel(83,83).A>0);
        using(var sheet=new Bitmap(996,249))
        using(var g=Graphics.FromImage(sheet)){
          g.Clear(Color.FromArgb(49,66,77));
          for(int j=0;j<4;j++){
            d.EndAction();d.BeginAction(j,true);
            using(var b=Frame(249,1,0,false,true,false,0,false,6,j,j==1?1.01:2.3))
              g.DrawImageUnscaled(b,j*249,0);

          }
          sheet.Save("Jardin-poses.png",System.Drawing.Imaging.ImageFormat.Png);
        }
        // In the neutral pose every pixel of the face must match the source photograph.
        using(var reference=new Bitmap(166,166,System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(reference))
        using(var idle=Frame(166,1,0,false,true,false,0,false,6)){
            g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(jardin.Value,new Rectangle(2,6,162,117),0,0,512,370,GraphicsUnit.Pixel);
            for(int y=40;y<67;y++)for(int x=104;x<155;x++)
                Assert(idle.GetPixel(x,y)==reference.GetPixel(x,y));
        }
        Console.WriteLine("Jardin profile matches the source");
        for(int i=0;i<96;i++){
          using(var b=Frame(166,1,0,i>=48,false,false,0,false,6,-1,0,i%48/48.0,i<48?31:55)){
            Assert(b.GetPixel(83,83).A>200);
            Assert(b.GetPixel(0,0).A==0);
          }
        }
        for(int j=0;j<4;j++){
          using(var neutral=Frame(166,1,0,false,true,false,0,false,6))
          using(var start=Frame(166,1,0,false,true,false,0,false,6,j,0))
          using(var end=Frame(166,1,0,false,true,false,0,false,6,j,lengths[j])){
            for(int y=0;y<166;y++)for(int x=0;x<166;x++){
              Assert(start.GetPixel(x,y)==neutral.GetPixel(x,y));
              Assert(end.GetPixel(x,y)==neutral.GetPixel(x,y));
            }
          }
        }
        Console.WriteLine("All gesture boundaries match");
        d.style=6;d.follow=0;d.range=0;d.ResetChase();d.EndAction();
        int seen=0,count=0,lastSeen=-1;
        for(int tick=0;tick<30000;tick++){
          d.UpdateBird(.016,Point.Empty);
          if(d.gesture>=0&&d.elapsed==0){
            Assert(lastSeen!=d.gesture);lastSeen=d.gesture;
            seen|=1<<d.gesture;count++;
            if(count%4==0){Assert(seen==15);seen=0;}
          }
        }
        Assert(count>=16);
        d.EndAction();d.follow=1;d.x=0;d.BeginAction(3,false);for(int k=0;k<22;k++)d.UpdateBird(.02,new Point(1200,100));Assert(d.gesture==-1);
        d.BeginAction(3,true);d.UpdateBird(.02,new Point(1200,100));Assert(d.gesture==3);
        d.BeginAction(1,true);Assert(d.closing&&d.gesture==3);
        for(int k=0;k<21;k++)d.UpdateBird(.02,Point.Empty);
        Assert(d.gesture==1);
        Console.WriteLine("All behaviors OK");
      }finally{d.tray.Dispose();d.menu.Dispose();}
    }
  }
}
class Tests { [STAThread] static void Main(){typeof(Duck).GetMethod("Test",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null);} }
