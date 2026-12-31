using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

partial class Duck {
    static readonly Lazy<Bitmap> poses=new Lazy<Bitmap>(delegate{
        using(var stream=typeof(Duck).Assembly.GetManifestResourceStream("behaviors.png"))
        using(var raw=new Bitmap(stream))
        using(var attr=new ImageAttributes()){
            var b=new Bitmap(raw.Width,raw.Height,PixelFormat.Format32bppPArgb);
            var m=new ColorMatrix();
            m.Matrix33=1.45f;m.Matrix43=-.35f;attr.SetColorMatrix(m);
            using(var g=Graphics.FromImage(b))
                g.DrawImage(raw,new Rectangle(0,0,b.Width,b.Height),0,0,b.Width,b.Height,GraphicsUnit.Pixel,attr);
            return b;
        }
    });
    static readonly string[] gestures={"ไซ้ขน","กระพือปีก","ยืนขาเดียว","นอนหลับ"};
    static readonly double[] lengths={4.5,2.35,5.5,10};
    int gesture=-1,previous=-1;
    double elapsed,nextAction=5,cycle,strideLength=32,walking;
    int queued=-1;
    bool closing;
    double exitTime;
    readonly int[] bag={0,1,2,3};
    int left;
    bool requested;
    ToolStripMenuItem gestureMenu;
    void GestureMenu(){
        gestureMenu=new ToolStripMenuItem("ท่าทาง Jardin");
        menu.Items.Add(gestureMenu);
        for(int i=0;i<4;i++){
            int index=i;
            gestureMenu.DropDownItems.Add(gestures[i],null,delegate{BeginAction(index,true);});
        }
        menu.Opening+=delegate{gestureMenu.Visible=style==6;};
    }
    void BeginAction(int index,bool manual){
        if(gesture>=0){queued=index;closing=true;requested=true;return;}
        requested=manual;previous=gesture=index;elapsed=0;closing=false;exitTime=0;
    }
    void EndAction(){
        gesture=queued=-1;requested=closing=false;elapsed=exitTime=0;nextAction=6+8*rng.NextDouble();
    }
    int NextGesture(){
        if(left==0){
            for(int i=3;i>0;i--){
                int j=rng.Next(i+1),temp=bag[i];bag[i]=bag[j];bag[j]=temp;
            }
            left=4;
        }
        if(left>1&&bag[left-1]==previous){
            int temp=bag[0];bag[0]=previous;bag[left-1]=temp;
        }
        return bag[--left];
    }
    void UpdateBird(double dt,Point mouse){
        if(style!=6){Advance(dt,mouse);return;}
        if(gesture>=0){
            double dx=mouse.X-(x+side*.5),dy=range==1?mouse.Y-(y+side*.5):0;
            if(!requested&&follow==1&&area.Contains(mouse)&&dx*dx+dy*dy>side*side*.52)closing=true;
            if(closing)exitTime+=dt;
            elapsed+=dt;
            if(elapsed<lengths[gesture]&&exitTime<.38)return;
            int pending=queued;
            EndAction();
            if(pending>=0)BeginAction(pending,true);
            return;
        }
        if(paused)return;
        double beforeX=x,beforeY=y;
        Advance(dt,mouse);
        double distance=Math.Sqrt((x-beforeX)*(x-beforeX)+(y-beforeY)*(y-beforeY))*166/side;
        if(distance>0){
            double goal=mode==2?(distance/dt>330?60:49):31;
            strideLength+=(goal-strideLength)*(1-Math.Exp(-dt*10));
            cycle=(cycle+distance/(2*strideLength))%1;
        }
        nextAction-=dt;
        if(nextAction<=0&&(follow!=2||chase<=0)&&loveTime<=0){
            if(mode==0&&walking<.01)BeginAction(NextGesture(),false);
            else if(nextAction< -1.5&&follow!=1&&mode!=0){mode=0;remaining=.65;}
        }
    }
    // A planted ankle moves backwards exactly as fast as the body travels.
    // The returning foot starts and ends with the same velocity as the planted foot.
    static void Leg(Graphics g,double t,float step,float lift,float hipY,bool far,float tuck,float sink){
        double u=Math.Max(0,2*t-1);
        double swing=u*u*(3-2*u);
        float offset=(float)(step*(.5-2*t+2*swing));
        float rise=(float)(lift*Math.Pow(Math.Sin(Math.PI*u),2));
        float hx=far?88:79,ax=hx+offset,ay=(far?138:141)-rise;
        float angle=(float)(Math.Sin(2*Math.PI*u)*14*Math.Min(1,step/24)+rise*.5);
        ax-=tuck*3;ay-=tuck*33;angle-=tuck*19;
        if(sink>0)ax+=sink*3;
        // Lift the hock towards the tail as the folded foot passes underneath.
        hx+=offset*.24f-rise*.48f;
        float dx=ax-hx,dy=ay-hipY;
        var shin=g.Save();
        g.TranslateTransform(hx,hipY);
        g.RotateTransform((float)(-Math.Atan2(dx,dy)*180/Math.PI));
        int reach=(int)Math.Round(Math.Sqrt(dx*dx+dy*dy));
        g.DrawImage(jardin.Value,new Rectangle(-3,0,7,reach+2),237,374,21,43,GraphicsUnit.Pixel);
        g.Restore(shin);
        var save=g.Save();g.TranslateTransform(ax,ay);g.RotateTransform(angle);
        if(far)g.ScaleTransform(.92f,.9f);
        using(var foot=new GraphicsPath()){
            foot.AddPolygon(new[]{new PointF(-7,-3),new PointF(3,-3),new PointF(5,-1),
                new PointF(16,0),new PointF(27,1.1f),new PointF(28,2.5f),
                new PointF(19,5),new PointF(-7,5)});
            g.SetClip(foot,CombineMode.Intersect);
            g.DrawImage(jardin.Value,new Rectangle(-7,-4,36,10),226,407,114,32,GraphicsUnit.Pixel);
        }
        g.Restore(save);
    }

    static float Ease(double x){
        x=Math.Max(0,Math.Min(1,x));return (float)(x*x*(3-2*x));
    }
    static float Pulse(double t){return (float)(.5-.5*Math.Cos(t));}
    // The profile, including the eye and bill, comes from the same exposure as the body.
    // Feather only the lower neck where it overlaps the breast.
    static readonly Lazy<Bitmap> profile=new Lazy<Bitmap>(delegate{
        var head=jardin.Value.Clone(new Rectangle(321,101,164,122),PixelFormat.Format32bppArgb);
        for(int y=0;y<head.Height;y++)for(int x=0;x<head.Width;x++){
            int edge=x<87?112:84;
            if(x>=87&&y<104)continue;
            Color c=head.GetPixel(x,y);
            float opacity=Ease((edge-y)/20.0)*Ease(x/9.0);
            head.SetPixel(x,y,Color.FromArgb((int)(opacity*c.A),c));
        }
        return head;
    });
    static readonly Lazy<Bitmap> eyelid=new Lazy<Bitmap>(delegate{
        var lid=poses.Value.Clone(new Rectangle(1188,697,22,16),PixelFormat.Format32bppArgb);
        for(int y=0;y<16;y++)for(int x=0;x<22;x++){
            var c=lid.GetPixel(x,y);
            double d=Math.Sqrt(Math.Pow((x-10.5)/11,2)+Math.Pow((y-7.5)/8,2));
            lid.SetPixel(x,y,Color.FromArgb((int)(c.A*Ease((1-d)*3.5)),c));
        }
        return lid;
    });
    static readonly Lazy<Bitmap> forward=new Lazy<Bitmap>(delegate{
        var front=poses.Value.Clone(new Rectangle(124,369,65,76),PixelFormat.Format32bppArgb);
        for(int y=0;y<front.Height;y++)for(int x=0;x<front.Width;x++){
            Color c=front.GetPixel(x,y);
            float mask=Ease((72-y)/18.0);
            front.SetPixel(x,y,Color.FromArgb((int)(c.A*mask),c));
        }
        return front;
    });
    static readonly Lazy<Bitmap> feathers=new Lazy<Bitmap>(delegate{
        var neck=jardin.Value.Clone(new Rectangle(147,227,222,89),PixelFormat.Format32bppArgb);
        for(int y=0;y<neck.Height;y++)for(int x=0;x<neck.Width;x++){
            var c=neck.GetPixel(x,y);
            neck.SetPixel(x,y,Color.FromArgb((int)(c.A*Ease((60-y)/23.0)),c));
        }
        return neck;
    });
    // Register the two views by the positions of the eye and bill during the turn.
    // Cache each angle so repeated preening strokes need only a sprite lookup.
    static readonly Bitmap[] angles=new Bitmap[33];
    static Bitmap View(int index){
        if(angles[index]!=null)return angles[index];


        var photo=new Bitmap(164,122,PixelFormat.Format32bppArgb);
        double mix=Ease(index/32.0);
        double colorMix=Ease((mix-.36)/.27);
        for(int y=0;y<122;y++){
            double v=y/3.16-19.1;
            double eyeY=-6*mix+.3*(1-mix);
            double py0=v<eyeY?-6+(v-eyeY)*10/(16+eyeY):-6+(v-eyeY)*21/(15-eyeY);
            double fy0=v<eyeY?.3+(v-eyeY)*16.3/(16+eyeY):.3+(v-eyeY)*14.7/(15-eyeY);
            double bill=Ease((py0+6)/8);
            double pX=5+13*bill,fX=-6+6*bill;
            double baseX=pX*mix+fX*(1-mix);
            double outer=18+13*bill*mix;
            double crown=Ease((py0+16)/8);
            for(int x=0;x<164;x++){
                double u=x/3.16-19.4;
                if(u>outer+1||u< -18.5)continue;
                double f=(u-baseX)/((u<baseX?-18:outer)-baseX);
                double pu=pX+f*((u<baseX?-18:18+13*bill)-pX);
                double fu=fX+f*((u<baseX?-18:18)-fX);
                int px=(int)Math.Round((u+(pu-u)*crown+19.4)*3.16);
                int fx=(int)Math.Round((u+(fu-u)*crown+18)*65/36);
                int py=(int)Math.Round((py0+19.1)*3.16);
                int fy=(int)Math.Round((fy0+18)*76/37);
                Color p=px>=0&&px<164&&py>=0&&py<122?profile.Value.GetPixel(px,py):Color.Transparent;
                Color q=fx>=0&&fx<65&&fy>=0&&fy<76?forward.Value.GetPixel(fx,fy):Color.Transparent;
                double ap=colorMix*p.A,aq=(1-colorMix)*q.A,alpha=ap+aq;
                if(alpha<1)continue;
                photo.SetPixel(x,y,Color.FromArgb((int)(255*Ease((alpha-52)/138)),(int)((ap*p.R+aq*q.R)/alpha),
                    (int)((ap*p.G+aq*q.G)/alpha),(int)((ap*p.B+aq*q.B)/alpha)));
            }
        }
        angles[index]=photo;return photo;
    }
    static void Head(Graphics g,float x,float y,float turn,float pitch,float shut){
        var save=g.Save();
        g.TranslateTransform(x,y);
        if(turn>.5f)g.ScaleTransform(-1,1);
        float side=(float)Math.Abs(Math.Cos(turn*Math.PI));
        g.RotateTransform(pitch*side);
        int index=(int)Math.Round(64*Math.Abs(turn-.5f));
        g.DrawImage(index==32?profile.Value:View(index),new RectangleF(-19.4f,-19.1f,51.89f,38.6f));
        if(shut>0&&index>28)DrawLid(g,-1,-10,shut);
        g.Restore(save);
    }
    static void DrawLid(Graphics g,int x,int y,float shut){
        using(var attr=new ImageAttributes()){
            var m=new ColorMatrix();m.Matrix33=shut;attr.SetColorMatrix(m);
            g.DrawImage(eyelid.Value,new Rectangle(x,y,12,8),0,0,22,16,GraphicsUnit.Pixel,attr);
        }
}
    static void Wing(Graphics g,float spread,float beat,bool far){
        if(spread<=.001f)return;
        var save=g.Save();
        g.TranslateTransform(far?103:96,far?78:84);
        g.RotateTransform(-56+spread*(40+beat*34)+(far?11:0));
        float size=spread;
        g.ScaleTransform(.49f*size,.46f*size);
        using(var path=new GraphicsPath()){
            path.AddPolygon(new[]{new PointF(-121,-123),new PointF(-2,-123),new PointF(7,-21),new PointF(-7,15),new PointF(-26,39),new PointF(-121,8)});
            g.SetClip(path,CombineMode.Intersect);
            g.DrawImage(poses.Value,new Rectangle(-121,-123,130,167),950,321,130,167,GraphicsUnit.Pixel);
        }
        g.Restore(save);
    }
    static void JardinFrame(Graphics g,int action,double time,double gait,float step,float motion,float exit,float love,bool held,bool blink){
        double edge=action<0?0:Math.Min(time,lengths[action]-time);
        float strength=1-Ease(exit/.38);
        float groom=action==0?Ease(edge/.86)*strength:0;
        float flap=action==1?Ease(edge/.52)*strength:0;
        float tuck=action==2?Ease(edge/.85)*strength:0;
        float sleep=action==3?Ease(edge/.9)*strength:0;
        float turn=action==3?Ease((edge-.46)/.95)*strength:groom;
        float dip=action==0?Ease((edge-.76)/.42)*(.23f+.77f*Pulse((time-1.12)*7.9))*strength:0;
        float beat=Pulse((time-.36)*Math.PI*4.6);
        float speed=Math.Max(0,Math.Min(1,(step-31)/20));
        float bob=(float)(.5-.5*Math.Cos(4*Math.PI*gait))*(2.2f+speed*1.5f)*motion;
        float tilt=((float)Math.Sin(2*Math.PI*gait)*1.7f+speed*2)*motion;
        float breath=(float)Math.Sin(time*2.5)*Ease(edge/.5)*strength;
        float sink=22*sleep+2*tuck-bob-flap*(1+2*beat);
        float lift=(7+speed*4)*motion;
        float shut=blink?1:Math.Max(action==3?Ease((edge-1.22)/.34)*strength:0,action==2?Ease((edge-1)/.4)*strength:0);
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.TranslateTransform(0,-love*13-(held?10:0));
        var ground=g.Save();
        g.SetClip(new RectangleF(0,0,166,147-13*sleep),CombineMode.Intersect);
        Leg(g,(gait+.5)%1,step*motion,lift,119+sink,true,0,sleep);
        Leg(g,gait,step*motion,lift,119+sink,false,tuck,sleep);
        g.Restore(ground);
        g.TranslateTransform(82,119+sink);g.RotateTransform(tilt-4*flap+tuck*breath*.9f);
        g.TranslateTransform(-82,-119);
        Wing(g,flap,beat,true);
        if(action<0||action==1||action==2||edge<=0){
            g.DrawImage(jardin.Value,new Rectangle(2,6,162,117),0,0,512,370,GraphicsUnit.Pixel);
            if(shut>0)DrawLid(g,122,47,shut);
            Wing(g,flap,beat,false);
            return;
        }
        // Keep a single body and a fixed ground plane through every pose.
        var torso=g.Save();
        using(var contour=new GraphicsPath()){
            contour.AddBezier(4,68,93,65,114,64,135,72);
            contour.AddLine(135,72,153,88);
            contour.AddLine(153,88,151,125);
            contour.AddLine(151,125,4,125);
            contour.CloseFigure();
            g.SetClip(contour,CombineMode.Intersect);
            g.DrawImage(jardin.Value,new Rectangle(2,68,162,55),0,195,512,175,GraphicsUnit.Pixel);
        }
        g.Restore(torso);
        float hx=123-31*turn-8*dip-3*sleep+flap*2,hy=57+10*turn+9*dip+sleep*3+3*tuck-4*flap+breath*.8f;
        using(var neck=new GraphicsPath()){
            neck.AddBezier(hx-8,hy+4,hx-11,hy+11,hx-12,74,hx-20,80);
            neck.AddBezier(hx-20,80,hx-7,83,125,83,136,77);
            neck.AddBezier(136,77,129,67,121,hy+1,hx+8,hy-2);
            neck.CloseFigure();
            var ns=g.Save();
            g.SetClip(neck,CombineMode.Intersect);
            g.DrawImage(feathers.Value,new Rectangle(48,46,92,50));
            g.Restore(ns);
        }
        Head(g,hx,hy,turn,4*tuck+26*dip-8*flap,shut);
        Wing(g,flap,beat,false);
    }
}
