namespace Simulation.Engine;

/// <summary>
/// 이벤트를 처리하는 시뮬레이션 객체(램프, 서버, 차량, 제어기 …)의 부모 클래스.
/// <para>
/// 상속해서 다음 세 함수를 오버라이드하는 것이 기본 패턴입니다.
/// </para>
/// <list type="number">
/// <item><see cref="InitializeNode"/>: 시뮬레이션 시작 시 한 번. 상태를 초기화하고 첫 이벤트를 예약합니다.
/// 반드시 <c>base.InitializeNode(evtCal)</c>를 먼저 호출하세요.</item>
/// <item><see cref="InternalFunction"/>: 내가 나에게 예약한 이벤트가 도착했을 때.</item>
/// <item><see cref="ExternalFunction"/>: 다른 노드가 나에게 보낸 이벤트가 도착했을 때.</item>
/// </list>
/// </summary>
public class SimNode : SimObj
{
    private EventCalendar? _evtCalendar;

    public SimNode(uint id, string name = "") : base(id, name)
    {
    }

    /// <summary>이 노드가 이벤트를 예약할 캘린더. <see cref="InitializeNode"/> 이후에만 쓸 수 있습니다.</summary>
    public EventCalendar EvtCalendar => _evtCalendar
        ?? throw new InvalidOperationException(
            $"{this}: InitializeNode 전에는 EvtCalendar를 쓸 수 없습니다. " +
            "오버라이드한 InitializeNode에서 base.InitializeNode(evtCal)를 호출했는지 확인하세요.");

    /// <summary>현재 시뮬레이션 시각</summary>
    public Time Now => EvtCalendar.Now;

    public virtual void InitializeNode(EventCalendar evtCal)
    {
        _evtCalendar = evtCal ?? throw new ArgumentNullException(nameof(evtCal));
    }

    /// <summary>내가 예약한 이벤트(<see cref="EventKind.Internal"/>)를 처리합니다.</summary>
    public virtual void InternalFunction(Time simTime, SimPort port)
    {
    }

    /// <summary>다른 노드가 보낸 이벤트(<see cref="EventKind.External"/>)를 처리합니다.</summary>
    public virtual void ExternalFunction(Time simTime, SimPort port)
    {
    }

    /// <summary>지금으로부터 <paramref name="delay"/> 뒤에 나 자신에게 이벤트를 예약합니다.</summary>
    protected Event ScheduleAfter(Time delay, SimPort port)
    {
        if (delay < Time.Zero)
            throw new ArgumentOutOfRangeException(nameof(delay), $"{this}: delay는 0 이상이어야 합니다. ({delay})");
        port.FromNode ??= this;
        port.ToNode ??= this;
        return EvtCalendar.AddEvent(Now + delay, this, port);
    }

    /// <summary>지금으로부터 <paramref name="delay"/> 뒤에 나 자신에게 <paramref name="portType"/> 이벤트를 예약합니다.</summary>
    protected Event ScheduleAfter(Time delay, int portType) => ScheduleAfter(delay, new SimPort(portType, this));

    /// <summary>
    /// <paramref name="target"/> 노드에게 메시지를 보냅니다. <paramref name="delay"/>(기본 0) 뒤에
    /// target의 <see cref="ExternalFunction"/>이 호출됩니다.
    /// <para>
    /// 다른 노드의 함수를 직접 호출하지 말고 이 함수를 쓰세요.
    /// 이벤트로 보내야 처리 순서와 시각이 로그에 남고, 재현할 수 있습니다.
    /// </para>
    /// </summary>
    protected Event SendTo(SimNode target, SimPort port, Time? delay = null)
    {
        ArgumentNullException.ThrowIfNull(target);
        var d = delay ?? Time.Zero;
        if (d < Time.Zero)
            throw new ArgumentOutOfRangeException(nameof(delay), $"{this}: delay는 0 이상이어야 합니다. ({d})");
        port.FromNode ??= this;
        port.ToNode = target;
        return EvtCalendar.AddExternalEvent(Now + d, target, port);
    }
}
