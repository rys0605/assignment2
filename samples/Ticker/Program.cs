using Simulation.Engine;
using Ticker;

// ─────────────────────────────────────────────────────────────
// 예제: Ticker(2초마다 똑딱) + Alarm(똑딱 5번마다 울림)
//   Visual Studio: 시작 버튼 옆 드롭다운에서 "Ticker" 또는 "Ticker (trace)" 선택 후 F5
//   (trace: 엔진이 처리하는 이벤트를 모두 출력)
// ─────────────────────────────────────────────────────────────

bool trace = args.Contains("--trace");

var engine = new SimEngine();

var alarm = new AlarmNode(id: 2, name: "Alarm");
var ticker = new TickerNode(id: 1, name: "Ticker", interval: 2.0, alarm: alarm, alarmEvery: 5);

if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");

engine.ReadyEngine(new SimNode[] { ticker, alarm }, simEndTime: 30.0);
engine.Run();

Console.WriteLine();
Console.WriteLine($"종료 상태   : {engine.EngineState}");
Console.WriteLine($"종료 시각   : {engine.TimeNow}");
Console.WriteLine($"처리 이벤트 : {engine.ProcessedEventCount}개");
Console.WriteLine($"똑딱 / 알람 : {ticker.TickCount} / {alarm.RingCount}");
Console.WriteLine($"남은 이벤트 : {engine.EventCalendar.Count}개 (종료 시각 이후로 예약된 것)");
