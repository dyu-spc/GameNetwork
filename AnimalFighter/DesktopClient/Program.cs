using System.Diagnostics;

namespace UnityEngine
{
    // 원래 클라이언트가 사용하는 로그 두 함수만 Windows 디버그 출력에 연결한다.
    internal static class Debug
    {
        public static void Log(string message) => Trace.WriteLine(message);
        public static void LogWarning(string message) => Trace.TraceWarning(message);
    }
}

namespace AnimalFighter
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            int seat = 0;
            if (args.Length == 2 && args[0] == "--seat") int.TryParse(args[1], out seat);
            Application.Run(new ArenaWindow(seat));
        }
    }
}
