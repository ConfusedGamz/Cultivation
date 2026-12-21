using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;

public class Place {
    public string Name;
    public int X,Y,Rate,Risk;
    public bool Known;
}
public class World {
    public int Seed,Day,Here,Goal,Left,Qi,Food=45,Speed=32,Affinity,Trust,Members=12;
    public double PlayMinutes;
    [XmlIgnore] public DateTime SessionStart;
    public int[] Progress=new int[3];
    public string[] People=new string[3];
    public Place[] Sites=new Place[7];
    public List<string> History=new List<string>();
    public string Task="",Encounter="";
    public uint State;

    public static World Generate(int seed) {
        World w=new World{Seed=seed,State=(uint)seed+1};
        w.SessionStart=DateTime.UtcNow;
        Random r=new Random(seed);
        w.Affinity=r.Next(45,91);
        string[] names={"Reed Ferry","Iron Peak","Tea Pass","Old Shrine","Cloud Gate","Pine Lake","Jade Ford"};
        int[] xs={432,215,440,660,205,410,652},ys={320,208,162,212,413,461,412};
        for(int i=6;i>1;i--){
            int j=r.Next(1,i+1);
            string t=names[i]; names[i]=names[j]; names[j]=t;
        }
        for(int i=0;i<7;i++)
            w.Sites[i]=new Place{Name=names[i],X=xs[i]+r.Next(-20,21),Y=ys[i]+r.Next(-15,16),
                Rate=i==0?2:r.Next(3,9),Risk=i==0?0:r.Next(3,13),Known=i<3};
        for(int i=0;i<3;i++) {
            w.People[i]=new[]{"Lin ","Shen ","Yan "}[i]+new[]{"Yue","Hua","Jin","Wei","Bo","Mei"}[r.Next(6)];
            w.Progress[i]=r.Next(10,80);
        }
        w.Record("Began at Reed Ferry. Select a marker to plan a journey.");
        return w;
    }
    int Roll(int n){
        State=unchecked(State*1664525u+1013904223u);
        return (int)((State>>8)%(uint)n);
    }
    public void Record(string line){ History.Add("Day "+(Day+1)+"    "+line); }
    public int Distance(int to){
        Place a=Sites[Here],b=Sites[to];
        return (int)Math.Ceiling(Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a.Y-b.Y,2))/2);
    }
    public int Days(int to){return (Distance(to)+Speed-1)/Speed;}
    public int Gain(){return (Sites[Here].Rate*Affinity+49)/50;}
    public void Start(string task,int target,int duration){
        if(Task!="" || target<0 || target>=7)return;
        if(task=="Travel")duration=Days(target);
        else if(task=="Gather")duration=2;
        else if(task!="Cultivate" || Food<duration)return;
        if(duration<1)return;
        Task=task; Goal=target; Left=duration;
        Advance();
    }
    void TickWorld(){
        if(Day%7!=0)return;
        for(int i=0;i<3;i++){
            int before=Progress[i]/100;
            Progress[i]+=6+Roll(16);
            if(Progress[i]/100>before)Record(People[i]+" advanced to stage "+(before+2)+".");
        }
        int change=Roll(5)-1;
        Members=Math.Max(1,Members+change);
        if(change!=0)Record("Pine Sect now has "+Members+" members.");
    }
    public void Advance(){
        if(Encounter!="" || Task=="")return;
        int prior=Qi;
        while(Left>0){
            Day++; Left--; TickWorld();
            if(Task=="Cultivate"){Food--; Qi+=Gain();}
            if(Left==0)break;
            if(Task=="Travel" && Members>0 && Roll(100)<14){Encounter="Road";break;}
            if(Task=="Cultivate" && Roll(100)<Sites[Here].Risk){Encounter="Retreat";break;}
        }
        if(Qi>prior)Record("Cultivated at "+Sites[Here].Name+" for +"+(Qi-prior)+" Qi.");
        if(Left>0)return;
        if(Task=="Travel"){
            Here=Goal; Sites[Here].Known=true;
            Record("Reached "+Sites[Here].Name+".");
        }
        if(Task=="Gather"){Food+=15;Record("Gathered 15 provisions.");}
        Task="";
    }
    public void Choose(bool help){
        if(Encounter=="")return;
        if(help){
            if(Encounter=="Road"){
                if(Food<3)return;
                Food-=3;Trust++;Record("Shared supplies with Pine Sect. Favor +1.");
            }else{
                Food+=6;Record("Ended the retreat and gathered 6 provisions.");
                Task=""; Left=0;
            }
        }else Record("Continued "+Task.ToLowerInvariant()+" undisturbed.");
        Encounter="";
        Advance();
    }
    public void Save(string path){
        PlayMinutes+=(DateTime.UtcNow-SessionStart).TotalMinutes;
        SessionStart=DateTime.UtcNow;
        using(var f=File.Create(path+".tmp"))new XmlSerializer(typeof(World)).Serialize(f,this);
        if(File.Exists(path))File.Replace(path+".tmp",path,null);
        else File.Move(path+".tmp",path);
    }
    public static World Load(string path){
        World w;
        using(var f=File.OpenRead(path))w=(World)new XmlSerializer(typeof(World)).Deserialize(f);
        w.SessionStart=DateTime.UtcNow;
        return w;
    }
}
