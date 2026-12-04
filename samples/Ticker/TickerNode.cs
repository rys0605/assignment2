using Simulation.Engine;

namespace Ticker;

/// <summary>
/// 예제 1: 일정 간격으로 "똑딱"을 반복하는 노드.
/// 자기 자신에게 다음 이벤트를 예약하는 것이 DES의 가장 기본 패턴입니다.
/// </summary>
public sealed class TickerNode : SimNode
{
    // 이 노드가 처리하는 이벤트 종류. 노드마다 enum을 만들어 두면 읽기 쉽습니다.
    public enum PortType
    {
        TICK = 0,
    }

    private readonly Time _interval;
    private readonly AlarmNode _alarm;
    private readonly int _alarmEvery;

    public TickerNode(uint id, string name, Time interval, AlarmNode alarm, int alarmEvery) : base(id, name)
    {
        _interval = interval;
        _alarm = alarm;
        _alarmEvery = alarmEvery;
    }

    public int TickCount { get; private set; }

    public override void InitializeNode(EventCalendar evtCal)
    {
        base.InitializeNode(evtCal);   // ← 반드시 먼저 호출

        TickCount = 0;                  // 재실행해도 같은 결과가 나오도록 상태 초기화
        ScheduleAfter(_interval, (int)PortType.TICK);   // 첫 이벤트 예약
    }

    public override void InternalFunction(Time simTime, SimPort port)
    {
        switch ((PortType)port.PortType)
        {
            case PortType.TICK:
                TickCount++;
                Console.WriteLine($"[{simTime,8}] {Name}: 똑딱 #{TickCount}");

                // 다른 노드에게 알릴 일이 있으면 직접 호출하지 말고 이벤트로 보냅니다.
                if (TickCount % _alarmEvery == 0)
                    SendTo(_alarm, new SimPort((int)AlarmNode.PortType.RING).With("tick", TickCount));

                // 다음 TICK 예약 → 이 줄이 없으면 시뮬레이션이 여기서 끝납니다.
                ScheduleAfter(_interval, (int)PortType.TICK);
                break;
        }
    }
}
