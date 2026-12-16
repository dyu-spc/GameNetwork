using static AnimalFighter.Art;

namespace AnimalFighter;

sealed class Painter : IDisposable
{
    readonly Bitmap forest=Forest(), field=Meadow();
    public void Dispose(){ forest.Dispose(); field.Dispose(); }
    public static readonly Rectangle Button = new(285,549,390,66);
    public static readonly Rectangle Input = new(288,466,384,58);
    static int X(int cell)=>62+44*cell;
    static int Y(int cell)=>622-44*cell;

    public void Draw(Graphics g, MatchView m, bool hover)
    {
        long now=Environment.TickCount64;
        var a=new Art(g);
        if (m.Scene==Scene.Match) { Game(a,m,now); return; }
        g.DrawImageUnscaled(forest,0,0);
        for(int i=0;i<16;i++){
            int x=40+i*57;
            int y=49+(i*337%352)+(int)(4*Math.Sin(now/350d+i));
            a.Star(x,y,3+i%5,i%2==0?Mint:Gold);
        }
        if (m.Scene==Scene.Result) { Result(a,m); return; }
        a.Plate(345,29,270,38,0x13283c,8);
        a.Text("달빛 숲 경기장",362,29,236,38,19,Mint);
        a.Star(378,48,5,Mint);
        a.Star(582,48,5,Mint);
        for(int i=0;i<2;i++)
        {
            string word=i==0?"ANIMAL":"FIGHTER";
            int top=59+i*88;
            for(int offset=12;offset>=0;offset-=3)
                a.Text(word,0,top+offset,W,118,99,offset==0?(i==0?Paper:Gold):0x0c1b34,true,true,"Arial Black");
        }
        for (int i=0;i<4;i++)
        {
            int cx=240+160*i,dy=(int)(4*Math.Sin(now/280d+i));
            a.Oval(cx-54,367,108,19,Ink,170);
            a.Animal(i,cx,318+dy,7);
            a.Text(Names[i],cx-80,388,160,36,20,Paper);
        }
        if (m.Scene==Scene.Login)
        {
            a.Plate(259,442,442,200,0x091c30,16);
            a.Plate(259,436,442,200,0x224760,16);
            a.Plate(264,441,432,190,0x10283f,12);
            a.Plate(Input.X,Input.Y,Input.Width,Input.Height,0xfaf5db);
            a.Plate(Button.X,Button.Y+5,Button.Width,Button.Height,0x146965);
            a.Plate(Button.X,Button.Y,Button.Width,Button.Height,hover?0x9affde:Mint);
            a.Text("경기장 입장    ›",Button.X,Button.Y-1,Button.Width,Button.Height,27,Ink);
            string status=m.Hint.Length==0?"닉네임 입력 후 Enter로 입장   •   2~4인":m.Hint;
            a.Text(status,0,655,W,38,19,m.Hint.Length==0?Pale:Gold);
        }
        else
        {
            a.Plate(164,459,632,183,0x0f2439,14);
            a.Text(m.Name,165,469,630,58,31,Gold);
            a.Text(m.Scene==Scene.Joining?"서버에 접속 중":"다음 경기 대기 중",165,530,630,48,27,Paper);
            a.Text("2명 이상 모이면 자동으로 시작합니다.",165,583,630,34,18,Pale);
            a.Text("ESC   나가기",0,661,W,32,18,Pale);
        }
    }

    void Result(Art a,MatchView m)
    {
        a.Text($"ROUND   {m.Round:00}    /    경기 결과",0,30,W,48,24,Mint);
        var top=m.Results.FirstOrDefault();
        var winner=m.Players.Values.FirstOrDefault(p=>p.Name==top?.Name);
        a.Animal(Index(winner?.Animal),480,141,7);
        a.Text($"{top?.Name} 승리!",0,198,W,68,43,Gold);
        a.Plate(126,282,708,350,0x0d2438,18);
        a.Text("순위",155,298,90,42,17,Pale);
        a.Text("플레이어",260,298,300,42,17,Pale,false);
        a.Text("남은 HP",537,298,132,42,17,Pale);
        a.Text("최종 점수",684,298,124,42,17,Pale);
        int y=349;
        foreach (var place in m.Results)
        {
            var player=m.Players.Values.FirstOrDefault(p=>p.Name==place.Name);
            bool me=m.Name==place.Name;
            a.Plate(144,y,672,58,me?0x255455:0x193550);
            a.Text(place.Rank+"위",155,y,90,58,22,place.Rank=="1"?Gold:Paper);
            a.Animal(Index(player?.Animal),273,y+29,3);
            a.Text((me?"나 · ":"")+place.Name,314,y,214,58,21,me?Mint:Paper,false);
            a.Text(player?.Hp.ToString()??"-",541,y,124,58,22,Paper);
            a.Text(place.Points+"점",682,y,124,58,22,Gold);
            y+=66;
        }
        a.Text(m.Left>0?$"{m.Left}초 뒤 재경기 대기   ·   ESC 나가기":"두 명 이상 모이면 새 경기가 시작됩니다.   ·   ESC 나가기",0,650,W,52,20,Paper);
    }

    void Game(Art a, MatchView m, long now)
    {
        a.G.DrawImageUnscaled(field,0,0);
        var me=m.Me;
        int hp=me?.Hp??0;
        int tone=m.Extra?0xff8271:Mint;
        a.Animal(Index(me?.Animal),53,44,4);
        a.Text($"{me?.Animal}  ·  {m.Name}",100,8,305,37,22,Paper,false);
        a.Plate(100,51,185,18,0x243e53,3);
        a.Box(103,54,179*hp/100,12,hp>40?Mint:0xff7b70);
        a.Text($"{hp} HP",297,43,90,33,19,Paper,false);
        a.Text(m.Extra?"서든데스":$"ROUND   {m.Round:00}",382,6,196,27,16,tone);
        a.Text($"{m.Left/60:00}:{m.Left%60:00}",367,26,226,59,42,m.Left<=10?0xff8564:Paper,true,true,"Arial Black");
        a.Text("생존",635,8,124,32,16,Pale);
        a.Text($"{m.Players.Values.Count(p=>p.Hp>0)} / {m.Players.Count}",635,32,124,44,28,Paper);
        a.Text("내 점수",782,8,138,32,16,Pale);
        a.Text($"{me?.Score??0}",782,32,138,44,28,Gold);
        if (m.Extra || (m.Hits.TryGetValue(m.Id,out long stamp) && now-stamp<260))
        {
            a.Box(28,102,904,6,0xff684a); a.Box(28,652,904,6,0xff684a);
            a.Box(26,105,6,550,0xff684a); a.Box(928,105,6,550,0xff684a);
        }
        var preview = !m.Extra ? m.Items.Find(it => it.Type == 3) : null;
        if (preview != null)
        {
            int x=X(preview.X), y=Y(preview.Y);
            int seconds=m.DropSeconds(now);
            a.Box(x-66,y-66,132,132,Gold,42);
            foreach(int sx in new[]{-1,1})
            foreach(int sy in new[]{-1,1})
            {
                a.Box(x+(sx<0?-66:48),y+(sy<0?-66:62),18,4,Gold);
                a.Box(x+(sx<0?-66:62),y+(sy<0?-66:48),4,18,Gold);
            }
            int r=17+(int)(2*Math.Sin(now/100d));
            a.Plate(x-r,y-r,2*r,2*r,Gold,4);
            a.Text(seconds>0?seconds.ToString():"!",x-20,y-22,40,42,25,Ink);
        }
        foreach(var it in m.Items)
        {
            int x=X(it.X), y=Y(it.Y);
            if (it.Type==3) continue;
            if (it.Type==2)
            {
                a.Oval(x-14,y-14,28,28,0xff7d42,85);
                a.Plate(x-8,y-8,16,16,0xfc622e,4);
                a.Plate(x-5,y-5,10,10,0xfff5b8,2);
            }
            else
            {
                a.Oval(x-15,y+9,30,8,Ink,90);
                y+=(int)(Math.Sin(now/185d)*3);
                if (it.Type==0)
                {
                    a.Plate(x-12,y-13,24,27,0x975330,5);
                    a.Plate(x-10,y-12,20,22,Gold,4);
                    a.Box(x-2,y-7,5,13,0xea9339);
                }
                else
                {
                    for(int j=-4;j<=4;j++)
                    {
                        int w=18-3*Math.Abs(j);
                        a.Box(x-w,y+4*j,2*w,4,j<0?0x7bfffe:0x4699e9);
                    }
                    a.Star(x-4,y-4,6,Paper);
                }
            }
        }
        foreach (var p in m.Positions)
        {
            if (!m.Players.TryGetValue(p.PlayerId,out var entry) || entry.Hp==0) continue;
            int x=X(p.X), y=Y(p.Y);
            bool self=p.PlayerId==m.Id;
            long elapsed=m.Hits.TryGetValue(p.PlayerId,out long when)? now-when:9999;
            int color=self?Mint:0xffad89;
            a.Oval(x-22,y+14,44,11,Ink,122);
            a.Animal(Index(entry.Animal),x,y,3,elapsed<190);
            int left=Math.Clamp(x-61,21,W-143);
            int line=y<187?y+29:y-58;
            a.Plate(left,line,122,30,Ink,4);
            a.Text(self?"나  ·  "+entry.Animal:p.Nickname,left,line,122,24,14,self?Mint:Paper);
            a.Box(left+5,line+23,112*entry.Hp/100,4,color);
            if (self)
            {
                int fx=x+30*m.FaceX, fy=y-27*m.FaceY;
                a.Oval(fx-5,fy-5,10,10,Ink);
                a.Oval(fx-3,fy-3,6,6,Gold);
                if(now<m.FlashUntil) a.Star(fx,fy,11,Paper);
            }
            if(elapsed<490)
                a.Text("−20",x+8,y-40-(int)elapsed/22,60,35,20,0xffded3);
        }
        string footer=m.Extra?"서든데스   •   연사 간격 절반, 탄속 1.5배":"이동  WASD / 방향키        발사  SPACE        나가기  ESC";
        if (!m.CanPlay) footer="탈락했습니다. 남은 경기를 관전 중입니다.";
        bool notice=now<m.NoticeUntil;
        if (preview!=null) footer=m.DropHint(preview,now);
        if (notice) footer=m.Hint;
        a.Text(footer,12,676,936,50,21,notice||preview!=null?Gold:tone);
    }
}
