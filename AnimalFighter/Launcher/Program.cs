using System;
using System.Diagnostics;
using System.IO;
using System.Net.NetworkInformation;
using System.Threading;

namespace Launcher
{
    /// <summary>
    /// 같은 PC에서 서버 한 개와 클라이언트 두 개를 실행한다.
    /// </summary>
    internal static class Program
    {
        private const int TcpPort = 7777;
        private const int UdpPort = 7778;

        private static int Main(string[] args)
        {
            try
            {
                string server = FindProgram("BattleArenaServer", "BattleArenaServer.exe");
                string game = FindProgram("DesktopClient", "AnimalFighter.exe");
                string console = FindProgram("TestClient", "TestClient.exe");

                if (args.Length == 1 && args[0] == "--check")
                {
                    Console.WriteLine("서버, 그래픽 클라이언트, 콘솔 클라이언트 확인 완료");
                    return 0;
                }

                Console.WriteLine("Animal Fighter");
                Console.WriteLine("1. 일반 경기 (60초)");
                Console.WriteLine("2. 서든데스 확인 (5초 후 시작)");
                Console.WriteLine("3. 콘솔 클라이언트로 일반 경기");
                Console.Write("번호를 입력하고 Enter를 누르세요. 기본값은 1입니다. ");
                string? mode = Console.ReadLine();
                if (mode == null) return 0;
                if (mode != "" && mode != "1" && mode != "2" && mode != "3")
                    throw new ArgumentException("1, 2, 3 중 하나를 선택해 주세요.");

                // 이미 실행한 서버와 새 클라이언트가 섞이지 않도록 두 포트를 먼저 확인한다.
                if (IsListening(true) || IsListening(false))
                    throw new InvalidOperationException($"TCP {TcpPort} 또는 UDP {UdpPort}가 사용 중입니다. 기존 서버를 확인해 주세요.");

                using Process host = Start(server, mode == "2" ? "--round 5" : "");
                WaitForServer(host);

                string client = mode == "3" ? console : game;
                using Process first = Start(client, mode == "3" ? "" : "--seat 1");
                using Process second = Start(client, mode == "3" ? "" : "--seat 2");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                if (!Console.IsInputRedirected)
                {
                    Console.WriteLine("Enter를 누르면 실행 메뉴를 닫습니다.");
                    Console.ReadLine();
                }
                return 1;
            }
        }

        // 제출본에서는 Play 폴더를, 소스 빌드에서는 각 프로젝트의 bin 폴더를 사용한다.
        private static string FindProgram(string project, string file)
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            string path = Path.Combine(folder.FullName, file);

            if (folder.Name == "net8.0" && folder.Parent != null)
            {
                string config = folder.Parent.Name;
                string framework = project == "DesktopClient" ? "net8.0-windows" : "net8.0";
                string root = Path.GetFullPath(Path.Combine(folder.FullName, "../../../.."));
                path = Path.Combine(root, project, "bin", config, framework, file);
            }

            if (!File.Exists(path))
                throw new FileNotFoundException($"{file} 파일이 없습니다. ZIP 전체를 풀거나 솔루션을 먼저 빌드해 주세요.");
            return path;
        }

        private static Process Start(string path, string arguments)
        {
            var info = new ProcessStartInfo(path, arguments)
            {
                WorkingDirectory = Path.GetDirectoryName(path)!,
                UseShellExecute = true
            };
            return Process.Start(info) ?? throw new InvalidOperationException($"{Path.GetFileName(path)} 실행 실패");
        }

        private static bool IsListening(bool tcp)
        {
            var network = IPGlobalProperties.GetIPGlobalProperties();
            var ports = tcp ? network.GetActiveTcpListeners() : network.GetActiveUdpListeners();
            int target = tcp ? TcpPort : UdpPort;
            return Array.Exists(ports, endpoint => endpoint.Port == target);
        }

        private static void WaitForServer(Process server)
        {
            // DB 연결 시간은 PC마다 다르다. TCP와 UDP가 모두 준비된 뒤에 접속한다.
            var timer = Stopwatch.StartNew();
            while (timer.Elapsed < TimeSpan.FromSeconds(20))
            {
                if (server.HasExited)
                    throw new InvalidOperationException("서버가 시작 도중 종료됐습니다. 서버 창의 오류를 확인해 주세요.");
                if (IsListening(true) && IsListening(false)) return;
                Thread.Sleep(100);
            }
            throw new TimeoutException("서버 준비가 늦어지고 있습니다. 서버 창에서 대기 상태를 확인한 뒤 클라이언트를 직접 두 번 실행해 주세요.");
        }
    }
}
