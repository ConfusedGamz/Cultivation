using System;
using System.Collections.Generic;
using System.IO;
class LauncherChecks {
    static void Check(bool b){if(!b)throw new Exception("check failed");}
    static void Run(string args,string dir){
        var p=new System.Diagnostics.ProcessStartInfo{FileName="git",Arguments=args,WorkingDirectory=dir,
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
        using(var x=System.Diagnostics.Process.Start(p))x.WaitForExit();
    }
    static void Nuke(string path){
        if(!Directory.Exists(path))return;
        foreach(string f in Directory.GetFiles(path,"*",SearchOption.AllDirectories))
            File.SetAttributes(f,FileAttributes.Normal);
        Directory.Delete(path,true);
    }
    static string Setup(){
        string repo=Path.Combine(Directory.GetCurrentDirectory(),"work","launcher-test");
        Nuke(repo);
        Directory.CreateDirectory(repo);
        Run("init -b main",repo);Run("config user.name test",repo);Run("config user.email t@t",repo);
        Directory.CreateDirectory(Path.Combine(repo,"Cultivation"));
        File.WriteAllText(Path.Combine(repo,"Preview.cs"),"// scratch");
        File.WriteAllText(Path.Combine(repo,"Cultivation","World.cs"),"// scratch");
        File.WriteAllText(Path.Combine(repo,"Cultivation","View.cs"),"// scratch");
        Run("add -A",repo);Run("commit -m init",repo);
        return repo;
    }
    public static void Main(){
        string repo=Setup();
        // fresh repo lists exactly main
        List<VersionInfo> v=Versions.List(repo);
        Check(v.Count==1);Check(v[0].Name=="main");Check(v[0].Branch=="main");
        // creating a version adds it with its own branch
        Versions.Create(repo,"alpha","main");
        v=Versions.List(repo);Check(v.Count==2);
        VersionInfo alpha=v.Find(x=>x.Name=="alpha");
        Check(alpha!=null);Check(alpha.Dir==Path.Combine(repo,"worktrees","alpha"));
        Check(alpha.Branch=="alpha");Check(Directory.Exists(alpha.Dir));
        Check(Versions.BranchExists(repo,"alpha"));
        // invalid names are rejected
        bool rejected=false;
        try{Versions.Create(repo,"../evil","main");}
        catch(NotImplementedException){throw new Exception("Create not implemented");}
        catch{rejected=true;}
        Check(rejected);
        // staleness: missing exe, fresh exe, newer source
        Check(Versions.IsStale(alpha.Dir));
        string exe=Versions.ExePath(alpha.Dir);
        File.WriteAllText(exe,"x");File.SetLastWriteTimeUtc(exe,DateTime.UtcNow.AddMinutes(5));
        Check(!Versions.IsStale(alpha.Dir));
        File.SetLastWriteTimeUtc(Path.Combine(alpha.Dir,"Cultivation","World.cs"),DateTime.UtcNow.AddMinutes(10));
        Check(Versions.IsStale(alpha.Dir));
        // removal drops the worktree but keeps the branch
        Versions.Remove(repo,"alpha");
        v=Versions.List(repo);Check(v.Count==1);
        Check(!Directory.Exists(Path.Combine(repo,"worktrees","alpha")));
        Check(Versions.BranchExists(repo,"alpha"));
        // preview save slot honours CULTIVATION_LABEL
        string appdata=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        Environment.SetEnvironmentVariable("CULTIVATION_LABEL",null);
        Check(PreviewPaths.SlotFolder()==Path.Combine(appdata,"CultivationPreview"));
        Environment.SetEnvironmentVariable("CULTIVATION_LABEL","beta");
        Check(PreviewPaths.SlotFolder()==Path.Combine(appdata,"CultivationPreview","beta"));
        Environment.SetEnvironmentVariable("CULTIVATION_LABEL",null);
        Console.WriteLine("Launcher checks passed.");
    }
}
