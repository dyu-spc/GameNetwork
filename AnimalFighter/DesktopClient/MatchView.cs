using BattleArena;
using static BattleArena.JsonUtilityWrapper;

namespace AnimalFighter;

enum Scene { Login, Joining, Waiting, Match, Result }
record Player(int Id, string Name, int Score, int Hp, string Animal);
record Place(string Rank, string Name, string Points);

// W10이 전달한 상태를 표시한다. 위치, 피해와 최종 순위는 서버에서 정한다.
sealed class MatchView
{
    NetworkClient connection;
    UdpNetworkClient controls;
    public Scene Scene { get; private set; }
    public string Name { get; private set; }
    public int Id { get; private set; }
    public int Round { get; private set; }
    public bool Extra { get; private set; }
    public long Ends { get; private set; }
    public string Hint { get; private set; } = "";
    public long NoticeUntil { get; private set; }
    long warningUntil;
    public Dictionary<int, Player> Players { get; } = new();
    public Dictionary<int, long> Hits { get; } = new();
    public List<RemotePlayer> Positions { get; private set; } = new();
    public List<RemoteItem> Items { get; private set; } = new();
    public List<Place> Results { get; } = new();
    public Player Me => Players.GetValueOrDefault(Id);
    public int Left => Math.Max(0, (int)Math.Ceiling((Ends - Environment.TickCount64) / 1000d));
    public bool CanPlay => Scene == Scene.Match && Me?.Hp > 0;
    public int FaceX { get; private set; }
    public int FaceY { get; private set; }
    public long FlashUntil { get; private set; }

    public int DropSeconds(long now) => (int)Math.Max(0, (warningUntil - now + 999) / 1000);

    // 대각선 이동도 한 칸이다. 예고 칸과 바로 이웃한 칸까지 획득 범위에 들어간다.
    public string DropHint(RemoteItem preview, long now)
    {
        int seconds = DropSeconds(now);
        string text = seconds > 0 ? $"{seconds}초 뒤 아이템 등장" : "곧 아이템 등장";
        var pos = Positions.Find(p => p.PlayerId == Id);
        if (!CanPlay || pos == null) return text;
        int dx = Math.Abs(preview.X - pos.X), dy = Math.Abs(preview.Y - pos.Y);
        int steps = Math.Max(dx, dy) - 1;
        return text + (steps <= 0 ? "   ·   획득 범위 안에 있습니다" : $"   ·   노란 영역까지 {steps}칸");
    }

    public async Task Join(string name)
    {
        if (Scene != Scene.Login) return;
        Name = name;
        Hint = "";
        Scene = Scene.Joining;
        connection = new NetworkClient();
        var session = connection;
        bool ok = await session.ConnectAsync(name);
        if (session != connection) { session.Disconnect(); return; }
        if (!ok) Leave("서버를 켠 뒤 다시 입장해 주세요.");
    }

    public void Leave(string reason = "")
    {
        controls?.Stop();
        controls = null;
        connection?.Disconnect();
        connection = null;
        Players.Clear();
        Positions.Clear();
        Items.Clear();
        Hits.Clear();
        Id = Round = 0;
        Scene = Scene.Login;
        Hint = reason;
    }

    public void Move(int x, int y)
    {
        if (!CanPlay || (x == 0 && y == 0)) return;
        FaceX = x;
        FaceY = y;
        controls?.SendDirection(x, y);
    }

    public void Fire()
    {
        if (!CanPlay) return;
        FlashUntil = Environment.TickCount64 + 110;
        controls?.SendDirection(0, 0);
    }

    public void Refresh()
    {
        if (connection == null) return;
        while (connection.TryGetMessage(out string message)) Apply(message);
        if (Scene != Scene.Joining && !connection.IsConnected)
        {
            Leave("서버 연결이 종료됐습니다. 다시 입장해 주세요.");
            return;
        }
        if (controls == null) return;
        if (controls.TryGetLatestState(out var players, out _)) Positions = players;
        if (controls.TryGetLatestItems(out var items)) Items = items;
    }

    void Apply(string message)
    {
        long now = Environment.TickCount64;
        string Field(string key) => GetString(message, key);
        int Number(string key) => GetInt(message, key);
        switch (Number("Type"))
        {
            case 11:
                Name = Field("Nickname");
                Id = Number("PlayerId");
                controls = new UdpNetworkClient();
                controls.Start(Id);
                controls.SendDirection(0, 0);
                Scene = Scene.Waiting;
                break;
            case 12:
                if (Field("Message").StartsWith("3초 뒤 ("))
                {
                    warningUntil = now + 3000;
                    break;
                }
                Hint = Field("Message");
                NoticeUntil = now + 3000;
                break;
            case 30:
                if (now < NoticeUntil && Hint.Contains("역전 기회")) break;
                Hint = $"{Field("Nickname")}   {(Number("ItemType") == 1 ? "보석" : "코인")} +{Number("Points")}점";
                NoticeUntil = now + 1600;
                break;
            case 31:
                var previous = Players.Values.ToArray();
                Players.Clear();
                foreach (var line in Field("Board").Split('|'))
                {
                    var p = line.Split(',');
                    if (p.Length < 5 || !int.TryParse(p[0],out int id) || !int.TryParse(p[2],out int points)
                        || !int.TryParse(p[3],out int hp)) continue;
                    var before = previous.FirstOrDefault(v => v.Id == id);
                    if (before != null && hp < before.Hp) Hits[id] = now;
                    if (id == Id && before == null)
                    {
                        FaceX = Players.Count % 2 == 0 ? 1 : -1;
                        FaceY = 0;
                    }
                    Players[id] = new Player(id,p[1],points,hp,p[4]);
                }
                break;
            case 40:
                Extra = Scene == Scene.Match && Number("RoundNo") == Round;
                Round = Number("RoundNo");
                Ends = now + Number("Seconds") * 1000L;
                NoticeUntil = warningUntil = 0;
                if (!Extra)
                {
                    Players.Clear();
                    Hits.Clear();
                    Positions.Clear();
                    Results.Clear();
                }
                Items.Clear();
                Scene = Scene.Match;
                break;
            case 41:
                Ends = now + Number("NextInSec") * 1000L;
                Results.Clear();
                foreach (var line in Field("Board").Split('|'))
                {
                    var row = line.Split(',');
                    if (row.Length == 3) Results.Add(new Place(row[0],row[1],row[2]));
                }
                Scene = Scene.Result;
                break;
        }
    }
}
