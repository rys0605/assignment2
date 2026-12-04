using Simulation.Engine;

namespace A01.Lamp;

/// <summary>램프가 처리하는 이벤트 종류</summary>
public enum LampPortType
{
    TURN_ON = 0,
    TURN_OFF = 1,
}

/// <summary>램프 상태가 바뀐 기록 한 줄</summary>
public readonly record struct LampStateChange(Time Time, bool IsOn);

/// <summary>
/// 과제 A01 — 램프
/// <para>
/// t = 0 에 켜지고, <see cref="OnDuration"/> 동안 켜져 있다가 꺼지고,
/// <see cref="OffDuration"/> 동안 꺼져 있다가 다시 켜지는 것을 반복하는 램프.
/// </para>
/// 자세한 요구사항: docs/assignments/A01-lamp.md
/// <para>
/// 규칙: 상태가 바뀌는 시각에만 이벤트를 만드세요. 1초마다 "지금 꺼야 하나?"를 검사하는
/// 시간 스텝 방식은 이 과제에서 금지입니다.
/// </para>
/// </summary>
public class Lamp : SimNode
{
    private readonly List<LampStateChange> _history = new();

    public Lamp(uint id, string name, Time onDuration, Time offDuration) : base(id, name)
    {
        if (onDuration <= Time.Zero) throw new ArgumentOutOfRangeException(nameof(onDuration), "0보다 커야 합니다.");
        if (offDuration <= Time.Zero) throw new ArgumentOutOfRangeException(nameof(offDuration), "0보다 커야 합니다.");

        OnDuration = onDuration;
        OffDuration = offDuration;
    }

    public Time OnDuration { get; }
    public Time OffDuration { get; }

    /// <summary>현재 켜져 있는지</summary>
    public bool IsOn { get; private set; }

    /// <summary>상태가 바뀔 때마다 (시각, 켜짐 여부)를 시간 순으로 기록합니다.</summary>
    public IReadOnlyList<LampStateChange> History => _history;

    public override void InitializeNode(EventCalendar evtCal)
    {
        base.InitializeNode(evtCal);

        // TODO(A01-1)
        //  1) 램프 상태를 초기화하세요. (같은 램프로 시뮬레이션을 여러 번 돌려도 결과가 같아야 합니다.)
        //  2) t = 0 에 램프가 켜지도록 첫 이벤트를 예약하세요.
        //     힌트: ScheduleAfter(...) 또는 EvtCalendar.AddEvent(...)
        throw new NotImplementedException("A01-1: Lamp.InitializeNode를 구현하세요.");
    }

    public override void InternalFunction(Time simTime, SimPort port)
    {
        // TODO(A01-2)
        //  port.PortType 이 TURN_ON / TURN_OFF 인 경우를 나눠서
        //   - 상태(IsOn)를 바꾸고
        //   - History 에 기록하고
        //   - 다음 이벤트를 예약하세요.
        //  알 수 없는 PortType 이 들어오면 어떻게 할지도 정하세요.
        throw new NotImplementedException("A01-2: Lamp.InternalFunction을 구현하세요.");
    }

    /// <summary>
    /// 시각 0부터 <paramref name="until"/>까지 램프가 켜져 있던 총 시간.
    /// </summary>
    public Time GetTotalOnTime(Time until)
    {
        // TODO(A01-3)
        //  History 만으로 계산하세요. (InternalFunction 안에서 매번 누적하는 방식도 가능하지만,
        //  until 이 마지막 상태 변경 시각과 다를 때도 맞아야 합니다.)
        throw new NotImplementedException("A01-3: Lamp.GetTotalOnTime을 구현하세요.");
    }
}
