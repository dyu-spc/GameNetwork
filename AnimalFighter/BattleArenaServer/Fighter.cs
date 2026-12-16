using System;

namespace BattleArenaServer
{
    // 한 판이 시작할 때 새로 만드는 캐릭터의 상태
    public class Fighter
    {
        private static readonly string[] Animals = { "늑대", "판다", "고슴도치", "다람쥐" };
        public string Animal { get; }
        public int Hp { get; private set; } = 100;
        public int Dx { get; private set; }
        public int Dy { get; private set; }
        public long OutTick { get; private set; }
        private long _lastShot = -100;
        private bool _recovered;

        public Fighter(int seat)
        {
            Animal = Animals[seat];
            Dx = seat % 2 == 0 ? 1 : -1;
        }

        public void Face(int dx, int dy)
        {
            Dx = dx;
            Dy = dy;
        }

        public bool CanShoot(long tick, bool suddenDeath)
        {
            if (Hp == 0 || tick - _lastShot < (suddenDeath ? 6 : 12)) return false;
            _lastShot = tick;
            return true;
        }

        public void Hit(long tick)
        {
            Hp = Math.Max(0, Hp - 20);
            if (Hp == 0) OutTick = tick;
        }

        public bool RecoverOnPickup()
        {
            if (_recovered || Hp == 0 || Hp > 40) return false;
            Hp += 10;
            _recovered = true;
            return true;
        }
    }
}
