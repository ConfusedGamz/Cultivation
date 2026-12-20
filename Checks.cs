using System;
using System.Drawing;
class Checks {
    static void Check(bool b){if(!b)throw new Exception("check failed");}
    public static void Main(){
        int encounters=0;
        for(int i=0;i<100;i++){
            World w=World.Generate(i);
            w.Start("Cultivate",0,7);
            Check(w.Day==7&&w.Qi==7*w.Gain()&&w.Food==38);
            int days=w.Days(6);
            w.Start("Travel",6,0);
            while(w.Encounter!=""){
                encounters++;
                w.Save("work/test.xml");
                var copy=World.Load("work/test.xml");
                Check(copy.Encounter==w.Encounter&&copy.Left==w.Left);
                w.Choose(false);copy.Choose(false);
                Check(copy.State==w.State&&copy.Day==w.Day&&copy.Here==w.Here&&copy.Encounter==w.Encounter);
                w=copy;
            }
            Check(w.Sites[6].Known&&w.Here==6&&w.Day==7+days);
            w.Start("Cultivate",6,30);
            while(w.Encounter!="")w.Choose(false);
            Check(w.Day==37+days&&w.Food==8);
        }
        Check(encounters>0);
        Console.WriteLine("100 seeds passed. Resumed road encounters: "+encounters);
        using(var b=new Bitmap(1200,760))
        using(var g=Graphics.FromImage(b)){
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var s=new Surface{g=g,w=World.Generate(32),path="work/slot.xml"};
            s.Render(); b.Save("work/view.png");
            s.Click(900,526);s.Render();Check(s.w.Day==7);
            s.Click(828,40);s.Render();s.Click(900,580);Check(s.w.Day==9);
            s.Click(950,40);Check(s.w.Day==7);
        }
    }
}
