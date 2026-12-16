# Animal Fighter

4조 공통 기획을 바탕으로 만든 서필창의 게임서버프로그래밍 기말 프로젝트. [저장소](https://github.com/dyu-spc/GameNetwork)에서 이 폴더를 열면 된다.

## 실행 방법

1. Windows에서 .NET 8 런타임과 호환되는 SDK를 준비한다. Visual Studio로 열 때는 [AnimalFighter.sln](AnimalFighter.sln)을 선택한다.
2. 이 폴더에서 [run-local.cmd](run-local.cmd)를 실행한다. 서버 창과 TestClient 두 창이 열린다. 수동으로 실행하려면 아래 명령을 사용한다.
3. TCP 7777과 UDP 7778의 대기 메시지가 보이면 두 창에 서로 다른 닉네임을 입력한다. 방향키 또는 WASD로 이동한다. 각 클라이언트에서 Q로 종료한 다음 서버 창에서 Ctrl+C를 누른다.

```powershell
dotnet build AnimalFighter.sln
.\BattleArenaServer\bin\Debug\net8.0\BattleArenaServer.exe
# 새 PowerShell 창 두 개에서 아래 명령을 각각 실행
.\TestClient\bin\Debug\net8.0\TestClient.exe
```

## 배포본과 구현 범위

- W10_Student의 서버와 콘솔 클라이언트를 솔루션에 포함했다. [Unity 프로젝트](BattleArenaClient_v5)는 별도로 연다. 에디터 버전은 6000.0.23f1이며 시작 씬은 Assets/Scenes/Main.unity다.
- 초기 버전은 수업용 배틀아레나의 이동과 아이템 점수 경쟁을 재현한다. 두 사람이 한 번 이상 이동하면 서로 보이고 같은 순위표를 받는다.
- 수업용 DB 실습과 초기화 SQL은 공개 솔루션에서 제외했다. 현재 DB 없이 손님으로 플레이할 수 있다. 이때 전적은 저장되지 않는다. [접속 설정 예시](BattleArenaServer/dbsettings.sample.json)의 비밀번호는 비어 있다. 실제 설정 파일은 Git에서 제외한다.
- AI로 작업 환경과 실행 도구를 준비했다. 프롬프트 원문은 제출용 ZIP에 별도로 포함할 예정이다.
