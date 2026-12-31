using System;
using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;
partial class Duck {
    [STAThread] public static void Demo(){
        var encoder=new GifBitmapEncoder();
        for(int i=0;i<150;i++){
            using(var panel=new Bitmap(664,166))
            using(var g=Graphics.FromImage(panel)){
                g.Clear(Color.FromArgb(45,63,74));
                for(int j=0;j<4;j++){
                    double t=i*.04;
                    if(j==1)t=t%3;
                    if(j==3&&t>=3)t+=4;
                    using(var b=Frame(166,1,0,false,true,false,0,false,6,j,Math.Min(t,lengths[j])))g.DrawImageUnscaled(b,166*j,0);
                }
                var r=panel.LockBits(new Rectangle(0,0,664,166),System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                var source=BitmapSource.Create(664,166,96,96,System.Windows.Media.PixelFormats.Bgra32,null,r.Scan0,r.Stride*166,r.Stride);
                panel.UnlockBits(r);
                var meta=new BitmapMetadata("gif");
                meta.SetQuery("/grctlext/Delay",(ushort)4);
                encoder.Frames.Add(BitmapFrame.Create(source,null,meta,null));
            }
        }
        using(var m=new MemoryStream()){
            encoder.Save(m);
            byte[] data=m.ToArray();
            int p=13+((data[10]&128)==0?0:6<<(data[10]&7));
            using(var file=File.Create("Jardin.gif")){
                file.Write(data,0,p);
                byte[] loop={33,255,11,78,69,84,83,67,65,80,69,50,46,48,3,1,0,0,0};
                file.Write(loop,0,loop.Length);file.Write(data,p,data.Length-p);
            }
        }
    }
}
class DemoProgram{[STAThread]static void Main(){Duck.Demo();}}
