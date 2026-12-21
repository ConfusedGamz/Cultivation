using System;
using System.Drawing;
using System.IO;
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
        Nuke("work/slot-ui");
        using(var b=new Bitmap(1200,760))
        using(var g=Graphics.FromImage(b)){
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var s=new Surface{g=g,w=World.Generate(32),Root="work/slot-ui"};
            s.Boot();
            s.Render(); b.Save("work/view.png");
            s.Click(600,338);s.Render();Check(s.w.Day==0); // New Game
            Check(File.Exists("work/slot-ui/playthroughs/1/autosave.xml"));
            s.Click(1000,528);s.Render();Check(s.w.Day==7); // Cultivate 7 days
            s.Click(840,40);s.Render(); // Menu
            s.Click(600,276);s.Render(); // Save
            s.Click(200,253);s.Render(); // "+ New save"
            Check(File.Exists("work/slot-ui/playthroughs/1/save-01.xml"));
            s.Click(840,40);s.Render(); // Menu
            s.Click(600,324);s.Render(); // Load
            s.Click(200,196);s.Render(); // load save-01 row
            Check(s.w.Day==7);
            Nuke("work/slot-ui");
        }
        StoreChecks();
        Console.WriteLine("Store checks passed.");
    }
    static void Nuke(string path){
        if(!Directory.Exists(path))return;
        foreach(string f in Directory.GetFiles(path,"*",SearchOption.AllDirectories))
            File.SetAttributes(f,FileAttributes.Normal);
        Directory.Delete(path,true);
    }
    static void StoreChecks(){
        string root="work/store-test";
        Nuke(root);

        // Settings: defaults when missing, then round-trip.
        var s0=Settings.Load(root);
        Check(s0.AutosaveMinutes==1 && s0.WindowMode=="Windowed" && s0.MusicVolume==100 && s0.EffectsVolume==100);
        s0.AutosaveMinutes=5; s0.WindowMode="Fullscreen"; s0.MusicVolume=42; s0.EffectsVolume=7;
        s0.Save(root);
        var s1=Settings.Load(root);
        Check(s1.AutosaveMinutes==5 && s1.WindowMode=="Fullscreen" && s1.MusicVolume==42 && s1.EffectsVolume==7);

        // Playtime: fresh world starts at zero with a session anchor; Save accrues and
        // hides the anchor from XML; Load resets the anchor.
        var wf=World.Generate(3);
        Check(wf.PlayMinutes==0 && wf.SessionStart!=default(DateTime));
        string pt=Path.Combine(root,"playtime.xml");
        var w2=World.Generate(11);
        w2.PlayMinutes=7;
        w2.SessionStart=DateTime.UtcNow.AddMinutes(-1.5);
        w2.Save(pt);
        Check(!File.ReadAllText(pt).Contains("SessionStart"));
        var w3=World.Load(pt);
        Check(w3.PlayMinutes>=8.4 && w3.PlayMinutes<=8.6);
        Check(Math.Abs((w3.SessionStart-DateTime.UtcNow).TotalMinutes)<1.0);

        // Playthrough numbering: 1,2,3 then a fresh Store continues without reuse.
        var store=new Store(root);
        Check(store.NewPlaythrough()==1);
        Check(store.NewPlaythrough()==2);
        Check(store.NewPlaythrough()==3);
        var store2=new Store(root);
        Check(store2.NewPlaythrough()==4);

        // Save/load round trip + slot numbering + overwrite + autosave.
        var w=World.Generate(7);
        w.Start("Cultivate",0,3);
        store.Save(w,1,1);
        var loaded=store.Load(store.SavePath(1,1));
        Check(loaded.Seed==7 && loaded.Day==3 && loaded.Qi==w.Qi && loaded.Food==w.Food);
        Check(store.NextSlot(1)==2);
        w.Start("Cultivate",0,4);
        store.Save(w,1,1);
        Check(store.Load(store.SavePath(1,1)).Day==7);
        Check(store.NextSlot(1)==2);
        store.Save(w,1,0);
        Check(File.Exists(store.SavePath(1,0)));
        Check(store.NextSlot(1)==2);

        // List: only playthroughs with saves appear; metadata truthful.
        var list=store.List();
        Check(list.Count==1);
        Check(list[0].Number==1 && list[0].Name=="Playthrough 1" && list[0].Seed==7);
        Check(list[0].Saves.Count==2);
        Check(list[0].Saves[0].IsAutosave);
        Check(list[0].Saves[1].Slot==1 && list[0].Saves[1].Day==7);
        Check(list[0].Saves[1].Location==w.Sites[0].Name && list[0].Saves[1].Seed==7);

        // Delete rows; empty playthrough folder disappears from the list.
        store.Delete(store.SavePath(1,1));
        Check(!File.Exists(store.SavePath(1,1)));
        var list2=store.List();
        Check(list2.Count==1 && list2[0].Saves.Count==1 && list2[0].Saves[0].IsAutosave);
        store.Delete(store.SavePath(1,0));
        Check(store.List().Count==0);

        // Legacy migration: world.xml becomes playthrough 1 / save-01, counter continues.
        Nuke(root);
        Directory.CreateDirectory(root);
        var lw=World.Generate(99);
        lw.Start("Cultivate",0,5);
        lw.Save(Path.Combine(root,"world.xml"));
        var store3=new Store(root);
        Check(store3.MigrateLegacy()==1);
        Check(File.Exists(store3.SavePath(1,1)));
        Check(!File.Exists(Path.Combine(root,"world.xml")));
        Check(File.Exists(Path.Combine(root,"world.xml.legacy")));
        var lm=store3.Load(store3.SavePath(1,1));
        Check(lm.Seed==99 && lm.Day==5);
        Check(store3.NewPlaythrough()==2);

        Nuke(root);
    }
}
