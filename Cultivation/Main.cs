using Godot;
public partial class Main : Node2D {
    private Canvas screen;
    public override void _Ready(){
        screen=new Canvas(this);
        screen.QuitRequested=()=>GetTree().Quit();
        screen.ApplyWindowMode=mode=>DisplayServer.WindowSetMode(
            mode=="Fullscreen"?DisplayServer.WindowMode.Fullscreen:DisplayServer.WindowMode.Windowed);
        screen.Root=ProjectSettings.GlobalizePath("user://");
        screen.Boot();
        var t=new Timer{WaitTime=1.0,Autostart=true};
        t.Timeout+=()=>{screen.Tick();QueueRedraw();};
        AddChild(t);
    }
    public override void _Input(InputEvent input){
        if(input is InputEventMouseButton mouse && mouse.Pressed && mouse.ButtonIndex==MouseButton.Left){
            var p=GetLocalMousePosition();
            screen.Click((int)p.X,(int)p.Y);
            QueueRedraw();
        }
    }
    public override void _Draw(){screen?.Render();}
    private sealed class Canvas : View {
        private readonly Main node;
        public Canvas(Main main){node=main;}
        public override void Box(int x,int y,int w,int h,string c){
            if(w>0)node.DrawRect(new Rect2(x,y,w,h),new Color(c));
        }
        public override void Dot(int x,int y,int radius,string c){
            node.DrawCircle(new Vector2(x,y),radius,new Color(c));
        }
        public override void Line(int x,int y,int u,int v,int width,string c){
            node.DrawLine(new Vector2(x,y),new Vector2(u,v),new Color(c),width);
        }
        public override void Peak(int x,int y,int w,int h,string c){
            node.DrawColoredPolygon(new Vector2[]{new(x-w,y),new(x,y-h),new(x+w,y)},new Color(c));
        }
        public override void Text(int x,int y,int size,string s,string c){
            node.DrawString(ThemeDB.FallbackFont,new Vector2(x,y+size),s,HorizontalAlignment.Left,-1,size,new Color(c));
        }
    }
}
