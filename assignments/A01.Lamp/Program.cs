using A01.Lamp;
using Simulation.Engine;

// ─────────────────────────────────────────────────────────────
// 과제 A01 실행기
//   dotnet run --project assignments/A01.Lamp
//   dotnet run --project assignments/A01.Lamp -- --trace
// 채점 테스트
//   dotnet test tests/A01.Lamp.Tests
// ─────────────────────────────────────────────────────────────

bool trace = args.Contains("--trace");
Time endTime = 100.0;

var engine = new SimEngine();
var lamp = new Lamp(id: 1, name: "Lamp#1", onDuration: 10.0, offDuration: 5.0);

if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");

try
{
    engine.ReadyEngine(new SimNode[] { lamp }, endTime);
    engine.Run();
}
catch (NotImplementedException ex)
{
    Console.WriteLine($"아직 구현되지 않았습니다 → {ex.Message}");
    Console.WriteLine("assignments/A01.Lamp/Lamp.cs 의 TODO를 채워 주세요.");
    return 1;
}

Console.WriteLine("시각        상태");
foreach (var change in lamp.History)
    Console.WriteLine($"{change.Time,-10}  {(change.IsOn ? "ON" : "OFF")}");

var onTime = lamp.GetTotalOnTime(endTime);
Console.WriteLine();
Console.WriteLine($"처리 이벤트 : {engine.ProcessedEventCount}개");
Console.WriteLine($"켜진 시간   : {onTime} / {endTime} ({onTime / endTime:P1})");
return 0;
