using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

partial class Duck {
    int style,range,follow;
    double wait,chase,targetX,targetY;
    bool arrived;
    readonly string settings=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ScreenCallDuck","preferences.txt");
    void Options(){
        try{
            var p=File.ReadAllLines(settings);
            int n;
            if(p.Length>=3){
                if(int.TryParse(p[0],out n)&&n>=0&&n<Looks.Length)style=n;
                if(int.TryParse(p[1],out n)&&n>=0&&n<2)range=n;
                if(int.TryParse(p[2],out n)&&n>=0&&n<3)follow=n;
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--jardin")>=0)style=6;
        Choice("สไตล์เป็ด",Looks,style,delegate(int n){style=n;},true);
        Choice("พื้นที่เดิน",new[]{"ซ้าย–ขวา","ทั่วหน้าจอ"},range,delegate(int n){range=n;PickTarget();},false);
        Choice("วิ่งตามเมาส์",new[]{"ปิด","ตามตลอด","สุ่มเป็นบางครั้ง"},follow,delegate(int n){follow=n;ResetChase();},false);
        menu.Items.Add(new ToolStripSeparator());
        ResetChase();PickTarget();
    }
    void Choice(string title,string[] labels,int current,Action<int> choose,bool art){
        var group=new ToolStripMenuItem(title);
        menu.Items.Add(group);
        if(art){
            group.DropDown.ImageScalingSize=new Size(48,48);
            ((ToolStripDropDownMenu)group.DropDown).ShowCheckMargin=true;
        }
        for(int i=0;i<labels.Length;i++){
            int index=i;
            var item=new ToolStripMenuItem(labels[i]){Checked=i==current};
            if(art)item.Image=Frame(48,1,0,false,true,false,0,false,i);
            group.DropDownItems.Add(item);
            item.Click+=delegate{
                foreach(ToolStripMenuItem other in group.DropDownItems)other.Checked=other==item;
                EndAction();choose(index);
                try{
                    Directory.CreateDirectory(Path.GetDirectoryName(settings));
                    File.WriteAllLines(settings,new[]{style.ToString(),range.ToString(),follow.ToString()});
                }catch(IOException){}catch(UnauthorizedAccessException){}
            };
        }
    }
    void ResetChase(){wait=30+45*rng.NextDouble();chase=0;arrived=false;}
    void PickTarget(){
        targetX=area.Left+rng.NextDouble()*Math.Max(0,area.Width-side);
        targetY=area.Top+rng.NextDouble()*Math.Max(0,area.Height-side*.91);
    }
    double Approach(double tx,double ty,double speed,double stop){
        double dx=tx-x,dy=ty-y,d=Math.Sqrt(dx*dx+dy*dy);
        if(Math.Abs(dx)>3)dir=dx>0?1:-1;
        if(d>stop){
            double ratio=Math.Min(speed,d-stop)/d;
            x+=dx*ratio;y+=dy*ratio;
        }
        return d;
    }
    void Advance(double dt,Point mouse){
        if(follow==2){
            if(chase>0){
                chase-=dt;
                if(chase<=0){ResetChase();PickTarget();}
            }else if((wait-=dt)<=0)chase=5+rng.NextDouble()*4;
        }
        if((follow==1||chase>0)&&area.Contains(mouse)){
            double tx=Math.Max(area.Left,Math.Min(area.Right-side,mouse.X-side*.5));
            double ty=range==0?y:Math.Max(area.Top,Math.Min(area.Bottom-side*.91,mouse.Y-side*.5));
            double stop=side*.57;
            double d=Approach(tx,ty,arrived?0:side*2.55*dt,stop);
            arrived=d<=stop+(arrived?side*.12:1);
            mode=arrived?0:2;remaining=.35;
            Clamp();return;
        }
        arrived=false;
        remaining-=dt;
        if(remaining<=0){
            mode=mode==1?2:mode==2?0:1;
            remaining=mode==1?3+rng.NextDouble()*4:mode==2?1.3+rng.NextDouble()*1.6:1+rng.NextDouble()*2;
            if(mode==1&&rng.Next(2)==0)dir=-dir;
        }
        double stride=side*(mode==1?.53:mode==2?1.65:0)*dt;
        if(range==1){
            if(Approach(targetX,targetY,stride,0)<2)PickTarget();
        }else{
            x+=dir*stride;
            if(x<=area.Left)dir=1;
            if(x>=area.Right-side)dir=-1;
        }
        Clamp();
    }
}



