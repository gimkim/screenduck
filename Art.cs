using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Duck {
    static readonly string[] Looks={"Classic","8-bit","Mochi","Sakura","Origami","Realistic","Jardin"};
    static void Puff(Graphics g,int color,float x,float y,float w,float h,int edge,int width){
        Oval(g,color,x,y,w,h);
        if(width>0)using(var p=new Pen(C(edge),width))g.DrawEllipse(p,x,y,w,h);
    }
    static void Glow(Graphics g,int light,int dark,float x,float y,float w,float h){
        using(var path=new GraphicsPath()){
            path.AddEllipse(x,y,w,h);
            using(var b=new PathGradientBrush(path)){
                b.CenterPoint=new PointF(x+w*.38f,y+h*.25f);
                b.CenterColor=C(light);b.SurroundColors=new[]{C(dark)};
                g.FillPath(b,path);
            }
        }
    }
    static readonly Lazy<Bitmap> photos=new Lazy<Bitmap>(delegate{
        using(var stream=typeof(Duck).Assembly.GetManifestResourceStream("real.png"))
        using(var raw=new Bitmap(stream))return new Bitmap(raw);
    });
    static readonly Lazy<Bitmap> jardin=new Lazy<Bitmap>(delegate{
        using(var stream=typeof(Duck).Assembly.GetManifestResourceStream("jardin.png"))
        using(var raw=new Bitmap(stream))
        using(var attr=new System.Drawing.Imaging.ImageAttributes()){
            var cutout=new Bitmap(raw.Width,raw.Height);
            var alpha=new System.Drawing.Imaging.ColorMatrix();
            alpha.Matrix33=3.5f;alpha.Matrix43=-2.4f;
            attr.SetColorMatrix(alpha);
            using(var g=Graphics.FromImage(cutout))
                g.DrawImage(raw,new Rectangle(0,0,raw.Width,raw.Height),0,0,raw.Width,raw.Height,GraphicsUnit.Pixel,attr);
            return cutout;
        }
    });
    static readonly int[] steps={1,5,4,2,0,3};
    static void Real(Graphics g,int style,double phase,bool run,bool rest,float love,bool held){
        int frame=rest?0:steps[(int)(phase*3/Math.PI)%6];
        float hop=(float)Math.Abs(Math.Sin(phase))*(rest?1:run?6:2);
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.TranslateTransform(5,-hop-love*13-(held?10:0));
        g.DrawImage(style==6?jardin.Value:photos.Value,new Rectangle(style==6?-3:0,style==6?6:-5,162,162),512*(frame%3),512*(frame/3),512,512,GraphicsUnit.Pixel);
    }
    static void Facet(Graphics g,int color,params int[] xy){
        Point[] p=new Point[xy.Length/2];
        for(int i=0;i<p.Length;i++)p[i]=new Point(xy[2*i],xy[2*i+1]);
        using(var b=new SolidBrush(C(color)))g.FillPolygon(b,p);
    }
    static void Paper(Graphics g,bool blink,float wave,bool run,bool held){
        Facet(g,0xb64120,14,53,56,83,38,106);
        Facet(g,0xffb82b,14,53,36,101,53,99);
        Facet(g,0xd78011,27,86,127,66,117,112,92,134,56,130);
        Facet(g,0xffc52b,27,86,108,91,92,134,56,130);
        Facet(g,0xffeb88,56,130,108,91,92,134);
        Facet(g,0xffde45,77,85,91,35,120,22,127,70,117,112);
        Facet(g,0xfff2a2,77,85,91,35,101,66);
        Facet(g,0xffc431,91,35,120,22,136,52,101,66);
        Facet(g,0xffe664,91,35,120,22,101,66);
        Facet(g,0xf57525,125,51,155,64,126,70);
        Facet(g,0xbd4826,125,61,155,64,126,70);
        Facet(g,0xeaa025,101,66,126,60,127,70,117,112);
        Facet(g,0xffe787,77,85,101,66,117,112);
        Oval(g,0x412b28,111,42,7,blink?2:7);
        var save=g.Save();g.TranslateTransform(87,91);
        g.RotateTransform(held?36:run?15+wave*14:wave*3);
        Facet(g,0xd0831a,-61,-24,3,-2,-26,24);
        Facet(g,0xffdf56,-63,-29,0,0,-27,18);
        Facet(g,0xfff6bf,-63,-29,-14,-20,0,0);
        Facet(g,0xffbf23,-63,-29,-11,7,-27,18);
        g.Restore(save);
    }
    static void Block(Graphics g,int c,int x,int y,int w,int h){
        using(var b=new SolidBrush(C(c)))g.FillRectangle(b,x,y,w,h);
    }
    static void Pixel(Graphics g,bool blink,float wave){
        g.SmoothingMode=SmoothingMode.None;
        g.TranslateTransform(7,5);g.ScaleTransform(4,4);
        const int edge=0x262343,mid=0xa7b2d5,light=0xe0e7fa,snow=0xfffdf1;
        // Integer runs define the contour and stepped feather shadows.
        int[] left={21,19,17,16,15,15,14,14,14,14,14,14,15,15,1,1,1,2,2,2,3,3,4,5,6,8,10,13};
        int[] right={28,30,31,32,33,33,34,34,34,34,34,34,33,32,31,31,32,32,32,32,32,31,31,30,29,28,26,23};
        for(int row=0;row<left.Length;row++){
            int l=left[row],r=right[row],y=row+3;
            Block(g,edge,l,y,r-l+1,1);
            if(row==0||row==27)continue;
            int a=Math.Max(l+1,left[row-1]),b=Math.Min(r-1,right[row-1]);
            if(row==14)a=16;
            Block(g,mid,a,y,b-a+1,1);
            if(row<26)Block(g,light,a+1,y,b-a,1);
            if(row<24)Block(g,snow,a+Math.Min(3,b-a),y,Math.Max(1,b-a-2),1);
        }
        Block(g,edge,1,15,2,2);Block(g,edge,2,16,3,1);
        Block(g,snow,2,17,3,1);Block(g,edge,5,17,5,1);
        Block(g,light,3,18,7,1);Block(g,snow,4,19,8,1);
        Block(g,mid,3,20,3,1);Block(g,snow,5,20,6,1);
        Block(g,snow,7,20,10,2);
        Block(g,light,18,7,3,1);Block(g,light,20,6,3,1);
        Block(g,0xff9a95,21,14,5,2);Block(g,0xffd9be,22,14,2,1);
        Block(g,edge,26,12,4,1);
        if(!blink){
            Block(g,edge,26,9,4,4);Block(g,edge,27,8,2,6);
            Block(g,0xffffff,26,9,2,2);Block(g,0x7172ab,28,12,1,1);
        }
        Block(g,edge,32,12,4,5);Block(g,edge,31,13,7,3);
        Block(g,0xe56521,32,14,5,1);Block(g,0xffbb3c,32,13,4,1);
        Block(g,0xffb02e,33,15,3,1);
        for(int x=14;x<32;x++){
            int y=15+Math.Min(3,(x-14)/3);
            Block(g,edge,x,y,1,4);Block(g,0x3562b9,x,y+1,1,2);
            Block(g,x%5==0?0xffffff:0x66dffa,x,y+1,1,1);
        }
        Block(g,edge,10,15,5,5);Block(g,0x427be2,11,16,3,3);
        Block(g,0x7cffff,11,16,2,1);
        int dy=(int)Math.Round(wave);
        for(int i=0;i<7;i++){
            int a=new[]{12,9,6,7,8,10,13}[i],b=new[]{17,19,20,21,21,20,18}[i];
            Block(g,edge,a,20+i+dy,b-a+1,1);
            if(i>0&&i<6)Block(g,i>=4?mid:light,a+1,20+i+dy,b-a-1,1);
        }
        Block(g,snow,12,21+dy,6,2);Block(g,snow,10,22+dy,5,2);
        Block(g,mid,11,24+dy,2,1);Block(g,mid,15,24+dy,2,1);
    }
    static void Alternate(Graphics g,int style,double phase,bool run,bool rest,bool blink,float love,bool held){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        float wave=rest?0:(float)Math.Sin(phase),hop=Math.Abs(wave)*(run?7:3);
        using(var b=new SolidBrush(Color.FromArgb(45,55,34,65)))g.FillEllipse(b,35,138,94,11);
        if(style>=5){Real(g,style,phase,run,rest,love,held);return;}
        g.TranslateTransform(0,-love*13-(held?10:0));
        for(int i=-1;i<=1;i+=2){
            var st=g.Save();
            g.TranslateTransform(80+i*(10+wave*(run?20:11)),135-(rest?0:Math.Max(0,i*(float)Math.Cos(phase))*7));
            g.RotateTransform(-wave*i*25);
            if(style==4){
                Facet(g,0xea6824,-7,-13,4,-14,6,2,18,8,-6,8);
                Facet(g,0xb94420,-7,-13,0,2,-6,8);
            }else if(style==1){
                Block(g,0x262343,-8,-13,16,22);
                Block(g,0x262343,8,-3,11,12);
                Block(g,0xe56820,-4,-9,8,14);
                Block(g,orange,0,1,15,4);
            }else Puff(g,i==1?0xffa435:0xef802d,-9,-11,24,19,style==3?0xa75c69:0x392d29,style==4?0:3);
            g.Restore(st);
        }
        g.TranslateTransform(run?3:0,-hop+(float)Math.Sin(phase*2)*1.3f);
        blink=blink||love>0;
        if(style==1){Pixel(g,blink,wave);return;}
        if(style==2){
            Shape(g,0xffffff,4, 21,98, 13,74,15,72,32,82, 41,26,126,16,137,77, 151,131,112,135,75,135, 45,135,26,125,21,98);
            Shape(g,-1,3, 82,40,82,31,80,28,78,23);
            Shape(g,0x99db84,3, 80,30,65,32,60,26,58,17,71,15,80,19,80,30);
            Shape(g,0xbfe589,3, 80,30,80,19,89,14,101,16,99,25,91,31,80,30);
            Oval(g,0xffc5b3,72,87,14,8);Oval(g,0xffc5b3,123,87,12,8);
            foreach(int k in new[]{84,121})Oval(g,ink,k,76,6,blink?2:8);
            Puff(g,orange,95,83,21,11,ink,3);
            Shape(g,-1,3, 44,96,38,115,60,119,65,102);
            return;
        }
        if(style==4){Paper(g,blink,wave,run,held);return;}

        {
            Puff(g,0xffc4dc,23,69,103,64,0x944d71,3);
            Puff(g,0xffedf4,57,91,61,39,0,0);
            Puff(g,0xffe1f0,46,26,90,78,0x944d71,3);
        }
        var wing=g.Save();g.TranslateTransform(54,104);g.RotateTransform(held?65:run?30+wave*18:wave*6);
        Puff(g,0xffd6e7,-24,-11,44,27,0x944d71,3);

        g.Restore(wing);
        {
            for(int i=0;i<5;i++){
                double a=i*1.2566;
                Puff(g,0xff809e,59+11*(float)Math.Cos(a),28+11*(float)Math.Sin(a),17,17,0x994760,2);
            }
            Puff(g,0xffdf70,60,29,15,15,0x994760,2);
        }
        Oval(g,0xff94b4,76,76,19,10);
        if(blink)Shape(g,-1,3,94,70,96,64,104,64,108,70);
        else{
            Glow(g,0x805068,0x251933,93,55,16,20);
            Oval(g,0xffffff,95,57,7,7);Oval(g,0xffffff,103,67,3,3);
        }
        Puff(g,0xffb657,121,70,30,14,0x944d71,3);

    }
    static void Gallery(){
        using(var b=new Bitmap(1470,232))
        using(var g=Graphics.FromImage(b))
        using(var f=new Font("Segoe UI",13,FontStyle.Bold))
        using(var brush=new SolidBrush(C(0x41334c))){
            g.Clear(C(0xfff7ea));
            for(int i=0;i<Looks.Length;i++){
                using(var d=Frame(194,1,.2,false,true,false,0,false,i))g.DrawImageUnscaled(d,i*210+8,0);
                string name=(i+1)+"   "+Looks[i];
                g.DrawString(name,f,brush,i*210+105-g.MeasureString(name,f).Width/2,188);
            }
            b.Save("styles.png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}





