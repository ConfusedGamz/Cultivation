using System;
using System.IO;
using System.Collections.Generic;

public abstract class View {
    public abstract void Box(int x,int y,int w,int h,string color);
    public abstract void Text(int x,int y,int size,string s,string color);
    public abstract void Line(int x,int y,int u,int v,int width,string color);
    public abstract void Dot(int x,int y,int radius,string color);
    public abstract void Peak(int x,int y,int w,int h,string color);
    const string ink="142E2B",deep="0C221F",jade="206557",gold="E7C38B",paper="F6EED9",muted="ADC5B7",red="A3422D";

    public World w=World.Generate(new Random().Next(999999));
    public string Root;
    Store store;
    Settings settings;

    enum Screen { MainMenu, Load, Options, Game }
    Screen screen=Screen.MainMenu;
    bool saveMode,fromGame;
    int playthrough,slot;
    int target,duration=7,page,scroll,tab;
    string modal="",notice="";
    string confirmDelete;
    DateTime lastAutosave;
    public Action QuitRequested;
    public Action<string> ApplyWindowMode;

    List<Action<int,int>> hits=new List<Action<int,int>>();
    void Area(int x,int y,int a,int b,Action f){
        hits.Add((u,v)=>{if(u>=x && u<x+a && v>=y && v<y+b)f();});
    }
    void AreaXY(int x,int y,int a,int b,Action<int,int> f){
        hits.Add((u,v)=>{if(u>=x && u<x+a && v>=y && v<y+b)f(u,v);});
    }
    public void Click(int x,int y){
        notice="";
        foreach(var f in hits.ToArray())f(x,y);
    }
    void Button(int x,int y,int width,string label,Action f,bool active=false,bool enabled=true){
        Box(x,y,width,36,!enabled?"324640":active?gold:jade);
        Text(x+11,y+8,15,label,!enabled?muted:active?deep:paper);
        if(enabled)Area(x,y,width,36,f);
    }

    public void Boot(){
        store=new Store(Root);
        settings=Settings.Load(Root);
        store.MigrateLegacy();
        screen=Screen.MainMenu;
        if(ApplyWindowMode!=null)ApplyWindowMode(settings.WindowMode);
    }

    // Hosts call this on a short timer. Autosaves the current game when the configured
    // interval has elapsed; playtime is accrued by World.Save itself.
    public void Tick(){
        if(store==null || screen!=Screen.Game || playthrough<=0)return;
        if(settings.AutosaveMinutes<=0)return;
        if((DateTime.UtcNow-lastAutosave).TotalMinutes>=settings.AutosaveMinutes){
            try{store.Save(w,playthrough,0);lastAutosave=DateTime.UtcNow;notice="Autosaved";}
            catch{notice="Autosave failed";}
        }
    }

    string FmtTime(double m){
        m=Math.Max(0,m);int t=(int)m;int h=t/60,mn=t%60;
        return h>0?h+"h "+mn+"m":mn+"m";
    }
    string FmtDate(DateTime d){return d.ToString("d MMM yyyy");}
    string FmtClock(DateTime d){return d.ToString("HH:mm");}

    bool HasSaves(){
        foreach(var p in store.List())if(p.Saves.Count>0)return true;
        return false;
    }
    void NewGame(){
        try{
            playthrough=store.NewPlaythrough();
            w=World.Generate(new Random().Next(999999));
            target=0;slot=0;modal="";page=0;scroll=0;
            screen=Screen.Game;lastAutosave=DateTime.UtcNow;
            store.Save(w,playthrough,0);
            notice="New playthrough "+playthrough;
        }catch{notice="File error";}
    }
    void ContinueGame(){
        var list=store.List();
        if(list.Count==0||list[0].Saves.Count==0)return;
        LoadSave(list[0].Saves[0]);
    }
    void LoadSave(SaveMeta m){
        try{
            w=store.Load(m.File);
            playthrough=m.Playthrough;slot=m.Slot;
            target=w.Here;modal="";page=0;scroll=0;
            screen=Screen.Game;lastAutosave=DateTime.UtcNow;
            notice="Loaded "+m.Label;
        }catch{notice="File error";}
    }
    void WriteSave(int n,int sl){
        try{store.Save(w,n,sl);playthrough=n;slot=sl;notice="Saved";}
        catch{notice="File error";}
    }
    void BackFromBrowser(){
        screen=fromGame?Screen.Game:Screen.MainMenu;
        scroll=0;modal="";
    }

    void MainMenu(){
        Box(0,0,1200,760,deep);
        Peak(600,260,120,210,"183B34");Peak(600,260,150,150,"14302B");
        Text(452,150,64,"Cultivation",gold);
        Text(560,224,18,"a xianxia life-sim",muted);
        bool has=HasSaves();
        Button(420,320,360,"New Game",NewGame,true,true);
        Button(420,372,360,"Continue",ContinueGame,false,has);
        Button(420,424,360,"Load",()=>{fromGame=false;saveMode=false;scroll=0;screen=Screen.Load;},true,true);
        Button(420,476,360,"Options",()=>{fromGame=false;tab=0;screen=Screen.Options;},true,true);
        Button(420,528,360,"Quit",()=>{if(QuitRequested!=null)QuitRequested();},true,true);
    }

    class Row { public bool head; public int playthrough; public SaveMeta save; }

    void Browser(){
        Box(0,0,1200,760,deep);
        Text(80,42,26,saveMode?"SAVE GAME":"LOAD GAME",gold);
        Text(80,76,15,saveMode?"Choose a slot to overwrite, or start a new save.":"Choose a save to resume.",muted);
        Button(1052,40,100,"Back",BackFromBrowser,true);
        List<PlaythroughMeta> list=store.List();
        if(!saveMode && list.Count==0){
            Text(80,220,18,"No playthroughs yet. Start a new game from the main menu.",muted);
            return;
        }
        int top=130,bottom=750,headerH=40,rowH=56;
        var rows=new List<Row>();
        if(saveMode){
            PlaythroughMeta cur=null;
            foreach(var p in list)if(p.Number==playthrough)cur=p;
            rows.Add(new Row{head=true,playthrough=playthrough});
            if(cur!=null)foreach(var s in cur.Saves)rows.Add(new Row{save=s,playthrough=playthrough});
            rows.Add(new Row{playthrough=playthrough});
        }else{
            foreach(var p in list){
                rows.Add(new Row{head=true,playthrough=p.Number});
                foreach(var s in p.Saves)rows.Add(new Row{save=s,playthrough=p.Number});
            }
        }
        int content=0;
        foreach(var r in rows)content+=r.head?headerH:rowH;
        int maxScroll=Math.Max(0,content-(bottom-top));
        if(scroll>maxScroll)scroll=maxScroll;
        if(scroll<0)scroll=0;
        int y=top-scroll;
        foreach(var row in rows){
            if(row.head){
                if(y+headerH>=top && y<=bottom){
                    Text(96,y+26,16,"Playthrough "+row.playthrough,gold);
                    PlaythroughMeta pm=null;
                    foreach(var p in list)if(p.Number==row.playthrough)pm=p;
                    if(pm!=null)Text(360,y+27,15,"started "+FmtDate(pm.Started)+"   \u00B7   seed "+pm.Seed.ToString("D6"),muted);
                }
                y+=headerH;
            }else if(y+rowH>=top && y<=bottom){
                if(row.save==null){
                    Button(96,y+9,320,"+  New save",()=>{WriteSave(playthrough,store.NextSlot(playthrough));screen=Screen.Game;});
                }else{
                    SaveMeta s=row.save;
                    bool cur=(s.Playthrough==playthrough && s.Slot==slot);
                    Box(96,y+2,900,rowH-6,cur?jade:"1F4A42");
                    Text(112,y+20,16,s.Label,paper);
                    Text(236,y+21,15,"Day "+(s.Day+1),muted);
                    Text(340,y+21,15,s.Location,muted);
                    Text(520,y+21,15,FmtTime(s.PlayMinutes),muted);
                    Text(660,y+21,15,FmtDate(s.Saved)+"  "+FmtClock(s.Saved),muted);
                    Area(96,y+2,820,rowH-6,()=>{
                        if(saveMode)WriteSave(playthrough,s.Slot);
                        else LoadSave(s);
                    });
                    Button(958,y+9,44,"x",()=>{confirmDelete=s.File;modal="confirm-delete";});
                }
                y+=rowH;
            }else y+=rowH;
        }
        if(maxScroll>0){
            if(scroll>0)Button(1060,660,92,"Up",()=>scroll-=rowH);
            if(scroll<maxScroll)Button(1060,706,92,"Down",()=>scroll+=rowH);
        }
        if(modal=="confirm-delete"){
            hits.Clear();
            Box(360,260,480,220,gold);Box(362,262,476,216,deep);
            Text(394,300,22,"Delete this save?",gold);
            Text(394,352,16,"This cannot be undone.",paper);
            Button(394,412,220,"Cancel",()=>modal="");
            Button(630,412,180,"Delete",()=>{store.Delete(confirmDelete);confirmDelete=null;modal="";},true);
        }
    }

    string AutosaveLabel(){return settings.AutosaveMinutes<=0?"Off":settings.AutosaveMinutes+" min";}
    void CycleAutosave(){
        int[] opts={0,1,5,10};
        int idx=0;for(int k=0;k<opts.Length;k++)if(opts[k]==settings.AutosaveMinutes)idx=k;
        settings.AutosaveMinutes=opts[(idx+1)%opts.Length];
        settings.Save(Root);
    }
    void CycleWindowMode(){
        settings.WindowMode=settings.WindowMode=="Fullscreen"?"Windowed":"Fullscreen";
        settings.Save(Root);
        if(ApplyWindowMode!=null)ApplyWindowMode(settings.WindowMode);
    }
    void Slider(int x,int y,int w,int value,Action<int> set){
        Box(x,y,w,10,"324640");
        Box(x,y,Math.Max(4,w*value/100),10,gold);
        AreaXY(x,y-8,w,26,(u,v)=>{
            int nv=(u-x)*100/w;
            if(nv<0)nv=0;if(nv>100)nv=100;
            set(nv);
        });
    }
    void Options(){
        Box(0,0,1200,760,deep);
        Text(80,42,26,"Options",gold);
        Button(1052,40,100,"Back",()=>{screen=fromGame?Screen.Game:Screen.MainMenu;},true);
        string[] tabs={"Gameplay","Display","Audio","Controls"};
        for(int i=0;i<4;i++){
            int t=i;
            Button(80+i*132,110,128,tabs[i],()=>tab=t,tab==i);
        }
        Box(80,160,1040,560,"0F2A25");
        if(tab==0){
            Text(120,205,18,"Autosave interval",paper);
            Button(420,195,300,AutosaveLabel(),CycleAutosave,true);
            Text(120,265,15,"Autosave writes to the playthrough's Autosave slot while in game.",muted);
        }else if(tab==1){
            Text(120,205,18,"Window mode",paper);
            Button(420,195,300,settings.WindowMode,CycleWindowMode,true);
        }else if(tab==2){
            Text(120,205,18,"Music volume",paper);
            Slider(120,250,600,settings.MusicVolume,v=>{settings.MusicVolume=v;settings.Save(Root);});
            Text(120,300,18,"Effects volume",paper);
            Slider(120,345,600,settings.EffectsVolume,v=>{settings.EffectsVolume=v;settings.Save(Root);});
            Text(120,420,15,"Volume takes effect when audio is added.",muted);
        }else{
            Text(120,205,18,"Controls",paper);
            Text(120,250,15,"The game is mouse-driven. Keybindings are planned for a later build.",muted);
        }
    }

    void Map(){
        Box(24,88,790,450,"E6DCBD");
        Random r=new Random(w.Seed);
        for(int i=0;i<140;i++){
            int x=r.Next(65,770),y=r.Next(175,525);
            Peak(x,y,r.Next(16,40),r.Next(16,68),i%2==0?"D6CFAD":"DBD3B3");
        }
        for(int i=0;i<4;i++){
            int cx=new[]{128,540,307,720}[i],cy=new[]{266,250,392,495}[i];
            for(int j=0;j<10;j++){
                int x=cx+r.Next(-48,49),y=cy+j*3,h=r.Next(27,81);
                Peak(x,y,30,h,j<5?"A1AC91":"718E7A");
                Peak(x,y-h*2/3,10,h/3,"EFE8D1");
            }
        }
        for(int y=89;y<538;y++){
            int x=(int)(350+58*Math.Sin(y*.017)+21*Math.Cos(y*.039));
            Line(x-8,y,x+8,y,2,"80ACA1");
            Line(x-5,y,x-2,y,1,"B9D1BD");
        }
        Text(44,103,14,"REGIONAL MAP     /     "+w.Seed.ToString("D6"),ink);
        Place a=w.Sites[w.Here],b=w.Sites[target];
        if(target!=w.Here)for(int k=1;k<30;k++)Dot(a.X+(b.X-a.X)*k/30,a.Y+(b.Y-a.Y)*k/30,3,red);
        for(int i=0;i<7;i++){
            int id=i;
            Place p=w.Sites[i];
            int x=p.X,y=p.Y;
            if(i==target)Dot(x,y,20,paper);
            Dot(x,y,15,i==w.Here?red:ink);
            if(p.Known)Dot(x,y,6,i==w.Here?paper:gold);
            else Text(x-5,y-11,18,"?",paper);
            Box(x-56,y+19,112,26,i==target?red:ink);
            Text(x-46,y+22,14,p.Known?p.Name:"Unknown",paper);
            Area(x-56,y-17,112,62,()=>target=id);
        }
        Box(24,538,790,84,ink);
        Text(44,553,20,target==w.Here?"Here  /  "+a.Name:b.Known?b.Name:"Unexplored route",paper);
        Text(44,584,15,target==w.Here?"Select a destination on the map.   ?   marks undiscovered sites.":w.Distance(target)+" li     /     "+w.Speed+" li per day     /     "+w.Days(target)+" days",muted);
        if(target!=w.Here)Button(632,562,160,b.Known?"Travel":"Explore",()=>w.Start("Travel",target,0),true);
    }
    void Character(){
        Box(832,88,344,534,ink);
        Text(854,109,14,"CHARACTER    /    "+w.Sites[w.Here].Name.ToUpperInvariant(),gold);
        Text(854,139,23,"Qi Condensation",paper);
        Text(854,177,16,"Stage "+(1+w.Qi/100)+"      "+w.Qi+" total Qi",muted);
        Box(854,209,300,5,"39544C");Box(854,209,w.Qi%100*3,5,gold);
        Text(854,234,17,"Metal potential    "+w.Affinity+" / 100",paper);
        Text(854,264,16,"Provisions    "+w.Food+"      \u2022      Favor    "+w.Trust,muted);
        Line(854,302,1154,302,1,"446158");
        Text(854,323,14,"CULTIVATION METHOD",gold);
        Text(854,350,21,"Iron Thread   /   Metal",paper);
        Text(854,386,15,"+"+w.Gain()+" Qi per day    \u2022    "+(w.Sites[w.Here].Risk==0?"Safe retreat":"Interruption risk"),muted);
        int j=0;
        foreach(int value in new[]{1,7,30,90}){
            int d=value;
            Button(854+76*j++,424,70,d+" d",()=>duration=d,duration==d);
        }
        Text(854,473,15,w.Food<duration?"Gather more provisions first.":duration+" provisions    /    up to +"+duration*w.Gain()+" Qi",paper);
        Button(854,510,300,"Cultivate for "+duration+" days",()=>w.Start("Cultivate",w.Here,duration),true,w.Food>=duration);
        Button(854,558,300,"Gather   +15 provisions   /   2 days",()=>w.Start("Gather",w.Here,2));
    }

    public void Render(){
        hits.Clear();
        if(screen==Screen.MainMenu){MainMenu();return;}
        if(screen==Screen.Load){Browser();return;}
        if(screen==Screen.Options){Options();return;}
        Box(0,0,1200,760,deep);
        Box(24,22,40,40,red);Peak(44,53,14,23,paper);Peak(46,53,8,14,red);
        Text(80,24,25,"Cultivation",paper);
        Text(283,30,17,"Year "+(w.Day/365+1)+"    /    Day "+(w.Day%365+1),gold);
        Text(525,31,15,notice,muted);
        Button(660,24,132,"Chronicle",()=>{modal="log";page=0;});
        Button(806,24,98,"Menu",()=>modal="menu");
        Map();Character();
        Text(26,646,14,"RECENT HISTORY",gold);
        for(int i=0;i<Math.Min(3,w.History.Count);i++)Text(26,674+25*i,15,w.History[w.History.Count-1-i],paper);
        Text(835,646,14,"PINE SECT    /    "+w.Members+" MEMBERS",gold);
        for(int i=0;i<3;i++)Text(835,674+25*i,15,w.People[i]+"     \u2022     Stage "+(1+w.Progress[i]/100)+"     /     "+w.Progress[i]+" Qi",muted);
        if(modal=="" && w.Encounter=="")return;
        hits.Clear();
        if(modal=="log"){
            Box(222,98,756,556,gold);Box(224,100,752,552,deep);
            Text(254,122,24,"Chronicle    /    Day "+(w.Day+1),gold);
            for(int i=0;i<14;i++){
                int n=w.History.Count-1-page*14-i;
                if(n>=0)Text(254,171+28*i,16,w.History[n],paper);
            }
            Button(254,590,126,"Older",()=>page++,false,(page+1)*14<w.History.Count);
            Button(392,590,126,"Newer",()=>page--,false,page>0);
            Button(812,590,126,"Close",()=>modal="",true);
            return;
        }
        if(modal=="menu"){
            Box(400,180,400,400,gold);Box(402,182,396,396,deep);
            Text(432,212,26,"Menu",gold);
            Button(432,258,336,"Save",()=>{saveMode=true;fromGame=true;scroll=0;screen=Screen.Load;});
            Button(432,306,336,"Load",()=>{saveMode=false;fromGame=true;scroll=0;screen=Screen.Load;});
            Button(432,354,336,"Options",()=>{fromGame=true;tab=0;screen=Screen.Options;});
            Button(432,402,336,"Return to main menu",()=>modal="confirm-menu");
            Button(432,450,336,"Resume",()=>modal="",true);
            return;
        }
        if(modal=="confirm-menu"){
            Box(360,260,480,220,gold);Box(362,262,476,216,deep);
            Text(394,300,22,"Return to main menu?",gold);
            Text(394,352,16,"Unsaved progress will be lost.",paper);
            Button(394,412,220,"Cancel",()=>modal="");
            Button(630,412,180,"Return",()=>{screen=Screen.MainMenu;modal="";},true);
            return;
        }
        Box(260,232,680,282,gold);Box(262,234,676,278,deep);
        bool road=w.Encounter=="Road";
        Text(294,256,14,w.Task.ToUpperInvariant()+"    /    "+w.Left+" DAYS LEFT",gold);
        Text(294,294,26,road?"A traveler on the road":"A break in the silence",paper);
        Text(294,341,17,road?"A Pine Sect courier has lost her pack in the river.":"A herd passes near your shelter. You spot wild pears by the trail.",paper);
        Text(294,370,16,road?"She asks for food to see her through the pass.":"You could leave your practice early to gather them.",muted);
        Button(294,432,278,road?"Share 3 provisions  /  +1 favor":"End retreat  /  +6 provisions",()=>w.Choose(true),true,!road||w.Food>=3);
        Button(588,432,207,"Continue",()=>w.Choose(false));
    }
}
