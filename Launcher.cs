using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
public class VersionInfo{public string Name,Dir,Branch;}
public static class Versions{
    static string Git(string args,string dir,out bool ok){
        var p=new ProcessStartInfo{FileName="git",Arguments=args,WorkingDirectory=dir,UseShellExecute=false,
            CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
        using(var x=Process.Start(p)){
            string o=x.StandardOutput.ReadToEnd(),e=x.StandardError.ReadToEnd();
            x.WaitForExit();ok=x.ExitCode==0;return (o+e).Trim();
        }
    }
    static string Branch(string dir){bool ok;string b=Git("branch --show-current",dir,out ok);return ok&&b!=""?b:"(detached)";}
    public static string ExePath(string dir){return Path.Combine(dir,"CultivationPreview.exe");}
    public static string RepoRoot(){
        string dir=AppDomain.CurrentDomain.BaseDirectory;
        bool ok;string o=Git("rev-parse --show-toplevel",dir,out ok);
        return ok&&o!=""?o:dir;
    }
    public static List<string> BranchNames(string repo){
        var list=new List<string>();
        bool ok;string o=Git("for-each-ref --format=\"%(refname:short)\" refs/heads",repo,out ok);
        if(ok)foreach(string l in o.Split('\n'))if(l.Trim()!="")list.Add(l.Trim());
        return list;
    }
    public static List<VersionInfo> List(string repo){
        var list=new List<VersionInfo>();
        if(Directory.Exists(repo))list.Add(new VersionInfo{Name="main",Dir=repo,Branch=Branch(repo)});
        string wt=Path.Combine(repo,"worktrees");
        if(Directory.Exists(wt))foreach(string sub in Directory.GetDirectories(wt))
            if(File.Exists(Path.Combine(sub,".git")))
                list.Add(new VersionInfo{Name=Path.GetFileName(sub),Dir=sub,Branch=Branch(sub)});
        return list;
    }
    public static void Create(string repo,string name,string baseBranch){
        if(!Regex.IsMatch(name,@"^[A-Za-z0-9][A-Za-z0-9_-]*$"))
            throw new Exception("Version names may use letters, digits, - and _ only.");
        Directory.CreateDirectory(Path.Combine(repo,"worktrees"));
        bool ok;string outp=Git("worktree add \"worktrees/"+name+"\" -b \""+name+"\" \""+baseBranch+"\"",repo,out ok);
        if(!ok)throw new Exception(outp);
    }
    public static void Remove(string repo,string name){
        if(name=="main")throw new Exception("The main version cannot be removed.");
        bool ok;string outp=Git("worktree remove \"worktrees/"+name+"\"",repo,out ok);
        if(!ok)outp=Git("worktree remove --force \"worktrees/"+name+"\"",repo,out ok);
        if(!ok)throw new Exception(outp);
    }
    public static bool IsStale(string dir){
        string exe=ExePath(dir);
        if(!File.Exists(exe))return true;
        DateTime newest=DateTime.MinValue;
        foreach(string f in new[]{Path.Combine(dir,"Preview.cs"),
                                  Path.Combine(dir,"Cultivation","Store.cs"),
                                  Path.Combine(dir,"Cultivation","World.cs"),
                                  Path.Combine(dir,"Cultivation","View.cs")})
            if(File.Exists(f)){DateTime t=File.GetLastWriteTimeUtc(f);if(t>newest)newest=t;}
        return File.GetLastWriteTimeUtc(exe)<newest;
    }
    public static string Build(string dir){
        string csc=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            @"Microsoft.NET\Framework64\v4.0.30319\csc.exe");
        var p=new ProcessStartInfo{FileName=csc,WorkingDirectory=dir,UseShellExecute=false,
            CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,
            Arguments="/nologo /optimize+ /target:winexe /out:\"CultivationPreview.exe\" "+
                      "\"Preview.cs\" \"Cultivation\\Store.cs\" \"Cultivation\\World.cs\" \"Cultivation\\View.cs\""};
        using(var x=Process.Start(p)){
            string e=x.StandardError.ReadToEnd()+x.StandardOutput.ReadToEnd();
            x.WaitForExit();return x.ExitCode==0?null:e.Trim();
        }
    }
    public static bool BranchExists(string repo,string branch){
        bool ok;Git("rev-parse --verify \"refs/heads/"+branch+"\"",repo,out ok);return ok;
    }
}
public class LauncherForm:Form{
    static readonly Color Deep=Color.FromArgb(12,34,31),Jade=Color.FromArgb(32,101,87),
        Gold=Color.FromArgb(231,195,139),Paper=Color.FromArgb(246,238,217),Muted=Color.FromArgb(173,197,183);
    readonly string repo=Versions.RepoRoot();
    readonly Panel listPanel=new Panel();
    readonly Label status=new Label();
    readonly List<CheckBox> checks=new List<CheckBox>();
    public LauncherForm(){
        Text="Cultivation  \u2022  Version Launcher";
        BackColor=Deep;ForeColor=Paper;Font=new Font("Segoe UI",9F);
        ClientSize=new Size(540,470);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        var head=new Panel{Dock=DockStyle.Top,Height=64,BackColor=Deep};
        var title=new Label{Text="Cultivation",Font=new Font("Georgia",15F,FontStyle.Bold),
            ForeColor=Gold,Location=new Point(16,10),AutoSize=true};
        var sub=new Label{Text="version launcher",Font=new Font("Georgia",9F),
            ForeColor=Muted,Location=new Point(20,40),AutoSize=true};
        var add=Btn("+  New version…",Jade,Paper);add.SetBounds(400,18,124,32);add.Click+=(s,e)=>NewVersion();
        head.Controls.AddRange(new Control[]{title,sub,add});
        listPanel.Dock=DockStyle.Fill;listPanel.AutoScroll=true;listPanel.BackColor=Deep;
        var foot=new Panel{Dock=DockStyle.Bottom,Height=64,BackColor=Deep};
        var remove=Btn("Remove selected",Jade,Paper);remove.SetBounds(16,16,130,32);remove.Click+=(s,e)=>RemoveSelected();
        var exit=Btn("Exit",Jade,Paper);exit.SetBounds(392,16,132,32);exit.Click+=(s,e)=>Close();
        status.ForeColor=Muted;status.SetBounds(160,24,220,16);status.AutoEllipsis=true;
        foot.Controls.AddRange(new Control[]{remove,status,exit});
        Controls.Add(listPanel);Controls.Add(head);Controls.Add(foot);
        RefreshList();
        Activated+=(s,e)=>RefreshList();
    }
    static Button Btn(string label,Color back,Color fore){
        var b=new Button{Text=label,BackColor=back,ForeColor=fore,FlatStyle=FlatStyle.Flat,
            Font=new Font("Segoe UI",9F),Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;return b;
    }
    void NewVersion(){
        using(var d=new Form{Text="New version",BackColor=Deep,ForeColor=Paper,Font=Font,
              ClientSize=new Size(340,150),FormBorderStyle=FormBorderStyle.FixedDialog,
              StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,MaximizeBox=false}){
            var ln=new Label{Text="Name",Location=new Point(16,20),AutoSize=true,ForeColor=Muted};
            var name=new TextBox{Location=new Point(100,16),Width=220,ForeColor=Paper,
                BackColor=Color.FromArgb(20,54,48),BorderStyle=BorderStyle.FixedSingle};
            var lb=new Label{Text="From",Location=new Point(16,56),AutoSize=true,ForeColor=Muted};
            var bases=new ComboBox{Location=new Point(100,52),Width=220,DropDownStyle=ComboBoxStyle.DropDownList,
                ForeColor=Paper,BackColor=Color.FromArgb(20,54,48),FlatStyle=FlatStyle.Flat};
            foreach(string b in Versions.BranchNames(repo))bases.Items.Add(b);
            if(bases.Items.Count>0)bases.SelectedIndex=0;
            var ok=Btn("Create",Gold,Deep);ok.SetBounds(100,98,100,32);ok.DialogResult=DialogResult.OK;
            var cancel=Btn("Cancel",Jade,Paper);cancel.SetBounds(212,98,108,32);cancel.DialogResult=DialogResult.Cancel;
            d.AcceptButton=ok;d.CancelButton=cancel;
            d.Controls.AddRange(new Control[]{ln,name,lb,bases,ok,cancel});
            if(d.ShowDialog(this)!=DialogResult.OK)return;
            try{Versions.Create(repo,name.Text.Trim(),(string)bases.SelectedItem??"main");status.Text="Created "+name.Text.Trim()+".";}
            catch(Exception ex){MessageBox.Show(ex.Message,"New version failed",MessageBoxButtons.OK,MessageBoxIcon.Error);}
            RefreshList();
        }
    }
    void RemoveSelected(){
        bool any=false;
        foreach(var c in checks)if(c.Checked){
            try{Versions.Remove(repo,(string)c.Tag);any=true;}
            catch(Exception ex){MessageBox.Show(ex.Message,"Remove failed",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
        if(any)status.Text="Removed working copies. Branches are kept.";
        RefreshList();
    }
    void RefreshList(){
        checks.Clear();listPanel.Controls.Clear();
        int y=8;
        try{
            foreach(var v in Versions.List(repo)){
                var row=new Panel{Bounds=new Rectangle(16,y,Math.Max(200,listPanel.ClientSize.Width-32),48)};
                var c=new CheckBox{Location=new Point(4,16),Visible=v.Name!="main",Tag=v.Name,ForeColor=Muted};
                var name=new Label{Text=v.Name,Font=new Font("Segoe UI",10F,FontStyle.Bold),
                    Location=new Point(32,4),AutoSize=true,ForeColor=Paper};
                string state=Versions.IsStale(v.Dir)?"needs build"
                    :"built "+File.GetLastWriteTime(Versions.ExePath(v.Dir)).ToString("d MMM HH:mm");
                var info=new Label{Text=v.Branch+"   /   "+state,Location=new Point(32,26),AutoSize=true,ForeColor=Muted};
                var go=Btn("Launch",Gold,Deep);go.SetBounds(row.Width-100,8,84,32);
                go.Click+=(s,e)=>Launch(v);
                row.Controls.AddRange(new Control[]{c,name,info,go});
                listPanel.Controls.Add(row);checks.Add(c);y+=56;
            }
        }catch(Exception ex){status.Text=ex.Message;}
    }
    void Launch(VersionInfo v){
        try{
            Cursor=Cursors.WaitCursor;
            if(Versions.IsStale(v.Dir)){
                status.Text="Building "+v.Name+"…";Application.DoEvents();
                string err=Versions.Build(v.Dir);
                if(err!=null){MessageBox.Show(err,"Build failed",MessageBoxButtons.OK,MessageBoxIcon.Error);return;}
            }
            var psi=new ProcessStartInfo{FileName=Versions.ExePath(v.Dir),WorkingDirectory=v.Dir,UseShellExecute=false};
            if(v.Name!="main")psi.EnvironmentVariables["CULTIVATION_LABEL"]=v.Name;
            Process.Start(psi);
            status.Text="Launched "+v.Name+".";
        }catch(Exception ex){MessageBox.Show(ex.Message,"Launch failed",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        finally{Cursor=Cursors.Default;RefreshList();}
    }
}
static class Program{
    [STAThread] static void Main(string[] a){
        if(a.Length>0&&a[0]=="--list"){
            foreach(var v in Versions.List(Versions.RepoRoot()))
                Console.WriteLine(v.Name+"  branch="+v.Branch+"  "+
                    (Versions.IsStale(v.Dir)?"needs build":"up to date"));
            return;
        }
        Application.EnableVisualStyles();
        Application.Run(new LauncherForm());
    }
}
