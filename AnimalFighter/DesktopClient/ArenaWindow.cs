using System.Drawing.Drawing2D;

namespace AnimalFighter;

sealed class ArenaWindow : Form
{
    readonly MatchView view = new();
    readonly Painter painter = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval=25 };
    readonly HashSet<Keys> held = new();
    readonly TextBox nickname = new()
    {
        BorderStyle=BorderStyle.None, BackColor=Art.C(0xfaf5db), ForeColor=Art.C(Art.Ink),
        PlaceholderText="닉네임  (1~10자)", TextAlign=HorizontalAlignment.Center,
        MaxLength=10, AccessibleName="플레이어 닉네임"
    };
    bool hover;
    float scale=1f;
    int ox,oy;
    long nextMove, nextFire;

    public ArenaWindow(int seat)
    {
        Text="Animal Fighter  ·  달빛 숲";
        AutoScaleMode=AutoScaleMode.None;
        KeyPreview=DoubleBuffered=true;
        BackColor=Art.C(0x091623);
        MinimumSize=new Size(466,405);
        StartPosition=FormStartPosition.Manual;
        Rectangle area=Screen.PrimaryScreen.WorkingArea;
        bool pair=seat==1 || seat==2;
        if (pair) nickname.Text = seat==1 ? "달빛" : "별빛";
        int pane=pair?area.Width/2:area.Width;
        int w=Math.Min(960,Math.Min(pane-22,(area.Height-70)*Art.W/Art.H));
        ClientSize=new Size(w,w*Art.H/Art.W);
        Location=new Point(area.Left+(seat==2?pane:0)+(pane-Width)/2,area.Top+(area.Height-Height)/2);
        Controls.Add(nickname);
        Resize += (_,_)=>LayoutScene();
        LayoutScene();
        Shown += (_,_)=>{ nickname.Focus(); nickname.SelectAll(); };
        MouseMove += (_,e)=>{
            hover=OverButton(e.Location);
            Cursor=hover?Cursors.Hand:Cursors.Default;
        };
        MouseClick += (_,e)=>{ if(OverButton(e.Location)) EnterGame(); };
        KeyDown += (_,e)=>{
            if(e.KeyCode==Keys.Escape)
            {
                if (view.Scene==Scene.Login) Close();
                else ResetLogin();
                e.SuppressKeyPress=true;
                return;
            }
            if (view.Scene==Scene.Login)
            {
                if (e.KeyCode==Keys.Enter) { e.SuppressKeyPress=true; EnterGame(); }
                return;
            }
            if (held.Add(e.KeyCode) && view.CanPlay) HandlePlay();
        };
        KeyUp += (_,e)=>held.Remove(e.KeyCode);
        Deactivate += (_,_)=>held.Clear();
        timer.Tick += (_,_)=>{
            view.Refresh();
            if(view.Scene==Scene.Login && !nickname.Visible)
            {
                nickname.Visible=true;
                nickname.Focus();
            }
            if (view.CanPlay) HandlePlay();
            Invalidate();
        };
        timer.Start();
    }

    bool OverButton(Point p) => view.Scene==Scene.Login &&
        Painter.Button.Contains((int)((p.X-ox)/scale),(int)((p.Y-oy)/scale));

    async void EnterGame()
    {
        if (view.Scene!=Scene.Login) return;
        string name=nickname.Text.Trim();
        if (name.Length==0 || name.Any(c=>!char.IsLetterOrDigit(c) && c!='_' && c!='-'))
        {
            view.Leave("닉네임은 한글, 영문, 숫자, - 또는 _ 로 입력해 주세요.");
            nickname.Focus();
            return;
        }
        nickname.Visible=false;
        hover=false;
        Cursor=Cursors.Default;
        Text="Animal Fighter  ·  "+name;
        held.Clear();
        Focus();
        await view.Join(name);
    }

    void ResetLogin()
    {
        held.Clear();
        view.Leave();
        Text="Animal Fighter  ·  달빛 숲";
        nickname.Visible=true;
        nickname.Focus();
    }

    void HandlePlay()
    {
        bool Key(Keys a,Keys b)=>held.Contains(a)||held.Contains(b);
        long now=Environment.TickCount64;
        int x=(Key(Keys.Right,Keys.D)?1:0)-(Key(Keys.Left,Keys.A)?1:0);
        int y=(Key(Keys.Up,Keys.W)?1:0)-(Key(Keys.Down,Keys.S)?1:0);
        if ((x!=0 || y!=0) && now>=nextMove)
        {
            view.Move(x,y);
            nextMove=now+150;
        }
        if (held.Contains(Keys.Space) && now>=nextFire)
        {
            view.Fire();
            nextFire=now+(view.Extra?235:480);
        }
    }

    void LayoutScene()
    {
        scale=Math.Max(.1f,Math.Min(ClientSize.Width/(float)Art.W,ClientSize.Height/(float)Art.H));
        ox=(int)((ClientSize.Width-scale*Art.W)/2);
        oy=(int)((ClientSize.Height-scale*Art.H)/2);
        var r=Painter.Input;
        var old=nickname.Font;
        nickname.Font=new Font("Malgun Gothic",Math.Max(12,scale*23),FontStyle.Bold,GraphicsUnit.Pixel);
        if (old!=Font && old!=Control.DefaultFont) old.Dispose();
        nickname.SetBounds(ox+(int)((r.X+12)*scale),oy+(int)((r.Y+r.Height/2)*scale)-nickname.Height/2,
            (int)((r.Width-24)*scale),nickname.Height);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.TranslateTransform(ox,oy);
        e.Graphics.ScaleTransform(scale,scale);
        e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode=PixelOffsetMode.Half;
        painter.Draw(e.Graphics,view,hover);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        timer.Dispose();
        view.Leave();
        painter.Dispose();
        base.OnFormClosed(e);
    }
}
