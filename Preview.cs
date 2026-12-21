using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
static class PreviewPaths{
    static string Label(){
        string l=Environment.GetEnvironmentVariable("CULTIVATION_LABEL");
        return string.IsNullOrWhiteSpace(l)?null:l;
    }
    public static string SlotFolder(){
        string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CultivationPreview");
        string l=Label();return l==null?folder:Path.Combine(folder,l);
    }
    public static string Title(){return "Cultivation  \u2022  "+(Label()??"Playtest");}
}
class Surface:View{
    public Graphics g;
    Color C(string c){return ColorTranslator.FromHtml("#"+c);}
    public override void Box(int x,int y,int w,int h,string c){
        using(var b=new SolidBrush(C(c)))g.FillRectangle(b,x,y,w,h);
    }
    public override void Dot(int x,int y,int radius,string c){
        using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x-radius,y-radius,2*radius,2*radius);
    }
    public override void Line(int x,int y,int u,int v,int width,string c){
        using(var p=new Pen(C(c),width))g.DrawLine(p,x,y,u,v);
    }
    public override void Peak(int x,int y,int w,int h,string c){
        using(var b=new SolidBrush(C(c)))g.FillPolygon(b,new[]{new Point(x-w,y),new Point(x,y-h),new Point(x+w,y)});
    }
    public override void Text(int x,int y,int size,string s,string c){
        using(var b=new SolidBrush(C(c)))
        using(var f=new Font(size>20?"Georgia":"Segoe UI",size,GraphicsUnit.Pixel))g.DrawString(s,f,b,x,y);
    }
}
class Preview:Form {
    Surface screen=new Surface();
    float scale=1,dx,dy;
    Preview(){
        Text=PreviewPaths.Title();
        BackColor=Color.FromArgb(12,34,31);
        ClientSize=new Size(1200,760);
        MinimumSize=new Size(840,570);
        DoubleBuffered=true;
        ResizeRedraw=true;
        StartPosition=FormStartPosition.CenterScreen;
        string folder=PreviewPaths.SlotFolder();
        Directory.CreateDirectory(folder);
        screen.QuitRequested=()=>Close();
        screen.ApplyWindowMode=mode=>ApplyMode(mode);
        screen.Root=folder;
        screen.Boot();
        var timer=new System.Windows.Forms.Timer{Interval=1000};
        timer.Tick+=(s,e)=>{screen.Tick();Invalidate();};
        timer.Start();
    }
    void ApplyMode(string mode){
        if(mode=="Fullscreen"){
            FormBorderStyle=FormBorderStyle.None;
            WindowState=FormWindowState.Maximized;
        }else{
            FormBorderStyle=FormBorderStyle.Sizable;
            WindowState=FormWindowState.Normal;
            ClientSize=new Size(1200,760);
        }
    }
    protected override void OnPaint(PaintEventArgs e){
        scale=Math.Min(ClientSize.Width/1200f,ClientSize.Height/760f);
        if(scale<=0)return;
        dx=(ClientSize.Width-scale*1200)/2; dy=(ClientSize.Height-scale*760)/2;
        screen.g=e.Graphics;screen.g.TranslateTransform(dx,dy);screen.g.ScaleTransform(scale,scale);
        screen.g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        screen.Render();
    }
    protected override void OnMouseDown(MouseEventArgs e){
        if(e.Button==MouseButtons.Left && scale>0){
            screen.Click((int)((e.X-dx)/scale),(int)((e.Y-dy)/scale));Invalidate();
        }
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        Application.Run(new Preview());
    }
}
