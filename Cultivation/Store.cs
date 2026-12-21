using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

public class Settings{
    public int AutosaveMinutes=1;
    public string WindowMode="Windowed";
    public int MusicVolume=100;
    public int EffectsVolume=100;
    public static Settings Load(string root){
        string path=Path.Combine(root,"settings.xml");
        if(!File.Exists(path))return new Settings();
        try{
            using(var f=File.OpenRead(path))return (Settings)new XmlSerializer(typeof(Settings)).Deserialize(f);
        }catch{return new Settings();}
    }
    public void Save(string root){
        Directory.CreateDirectory(root);
        string path=Path.Combine(root,"settings.xml");
        using(var f=File.Create(path+".tmp"))new XmlSerializer(typeof(Settings)).Serialize(f,this);
        if(File.Exists(path))File.Replace(path+".tmp",path,null);
        else File.Move(path+".tmp",path);
    }
}
public class SaveMeta{
    public int Playthrough,Slot,Day,Seed;
    public string File,Location;
    public double PlayMinutes;
    public DateTime Saved;
    public bool IsAutosave{get{return Slot==0;}}
    public string Label{get{return IsAutosave?"Autosave":"Save "+Slot;}}
}
public class PlaythroughMeta{
    public int Number,Seed;
    public string Name;
    public DateTime Started;
    public List<SaveMeta> Saves=new List<SaveMeta>();
}
public class Store{
    public readonly string Root;
    public Store(string root){Root=root;}

    string PlaythroughsDir(){return Path.Combine(Root,"playthroughs");}
    string PlaythroughDir(int n){return Path.Combine(PlaythroughsDir(),n.ToString());}

    public int NewPlaythrough(){
        string dir=PlaythroughsDir();
        Directory.CreateDirectory(dir);
        string countPath=Path.Combine(dir,"count.txt");
        int next=1;
        if(File.Exists(countPath)){
            int.TryParse(File.ReadAllText(countPath).Trim(),out next);
            if(next<1)next=1;
        }
        Directory.CreateDirectory(PlaythroughDir(next));
        File.WriteAllText(countPath,(next+1).ToString());
        return next;
    }

    // Imports a legacy root-level world.xml as playthrough 1 / save-01 and retires the
    // legacy path. Only runs when no playthrough folders exist yet. Returns the new
    // playthrough number, or 0 when there is nothing to migrate.
    public int MigrateLegacy(){
        string legacy=Path.Combine(Root,"world.xml");
        if(!File.Exists(legacy))return 0;
        string dir=PlaythroughsDir();
        if(Directory.Exists(dir) && Directory.GetDirectories(dir).Length>0)return 0;
        World w=World.Load(legacy);
        int n=NewPlaythrough();
        Save(w,n,1);
        string retired=legacy+".legacy";
        if(File.Exists(retired))File.Delete(retired);
        File.Move(legacy,retired);
        return n;
    }

    public string SavePath(int n,int slot){
        Directory.CreateDirectory(PlaythroughDir(n));
        return Path.Combine(PlaythroughDir(n),slot==0?"autosave.xml":"save-"+slot.ToString("D2")+".xml");
    }

    public int NextSlot(int n){
        string dir=PlaythroughDir(n);
        int max=0;
        if(Directory.Exists(dir))
            foreach(string f in Directory.GetFiles(dir,"save-*.xml")){
                int slot;
                string name=Path.GetFileNameWithoutExtension(f); // "save-01"
                if(int.TryParse(name.Substring(name.Length-2),out slot) && slot>max)max=slot;
            }
        return max+1;
    }

    public void Save(World w,int n,int slot){w.Save(SavePath(n,slot));}

    public World Load(string file){return World.Load(file);}

    public List<PlaythroughMeta> List(){
        var result=new List<PlaythroughMeta>();
        string dir=PlaythroughsDir();
        if(!Directory.Exists(dir))return result;
        foreach(string pd in Directory.GetDirectories(dir)){
            int n;
            if(!int.TryParse(Path.GetFileName(pd),out n))continue;
            var saves=new List<SaveMeta>();
            foreach(string f in Directory.GetFiles(pd,"*.xml")){
                World w=World.Load(f);
                saves.Add(new SaveMeta{
                    Playthrough=n,
                    File=f,
                    Slot=SlotOf(f),
                    Day=w.Day,
                    Seed=w.Seed,
                    Location=w.Sites[w.Here].Name,
                    PlayMinutes=w.PlayMinutes,
                    Saved=File.GetLastWriteTime(f)
                });
            }
            if(saves.Count==0)continue; // empty playthroughs are not shown
            saves.Sort((a,b)=>b.Saved.CompareTo(a.Saved));
            DateTime started=saves[0].Saved;
            foreach(var s in saves)if(s.Saved<started)started=s.Saved;
            result.Add(new PlaythroughMeta{
                Number=n,
                Name="Playthrough "+n,
                Seed=saves[0].Seed,
                Started=started,
                Saves=saves
            });
        }
        result.Sort((a,b)=>b.Number.CompareTo(a.Number));
        return result;
    }

    static int SlotOf(string file){
        string name=Path.GetFileNameWithoutExtension(file);
        if(name=="autosave")return 0;
        int slot;
        return int.TryParse(name.Substring(name.Length-2),out slot)?slot:0;
    }

    public void Delete(string file){
        if(File.Exists(file))File.Delete(file);
        string dir=Path.GetDirectoryName(file);
        if(Directory.Exists(dir) && Directory.GetFiles(dir).Length==0)Directory.Delete(dir);
    }
}
