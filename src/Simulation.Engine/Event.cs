namespace Simulation.Engine;

/// <summary>이벤트가 노드의 어느 함수로 전달되는지.</summary>
public enum EventKind
{
    /// <summary>노드가 자기 자신에게 예약한 이벤트 → <see cref="SimNode.InternalFunction"/></summary>
    Internal,

    /// <summary>다른 노드가 보낸 이벤트 → <see cref="SimNode.ExternalFunction"/></summary>
    External,
}

/// <summary>
/// 이벤트 캘린더에 들어가는 이벤트 하나. "언제(Time), 누가(NodeCore), 무엇을(Port)" 처리할지 담고 있습니다.
/// 직접 만들지 말고 <see cref="EventCalendar.AddEvent"/>로 만드세요.
/// </summary>
public sealed class Event
{
    internal Event(long id, Time time, SimNode node, SimPort port, EventKind kind)
    {
        ID = id;
        Time = time;
        NodeCore = node;
        Port = port;
        Kind = kind;
    }

    /// <summary>예약된 순서대로 증가하는 번호. 같은 시각 이벤트의 처리 순서(FIFO)를 정합니다.</summary>
    public long ID { get; }
    public Time Time { get; }
    public SimNode NodeCore { get; }
    public SimPort Port { get; }
    public EventKind Kind { get; }

    /// <summary><see cref="EventCalendar.Cancel"/>로 취소되었는지</summary>
    public bool IsCanceled { get; internal set; }

    /// <summary>캘린더에서 꺼내져 처리되었는지</summary>
    public bool IsDispatched { get; internal set; }

    internal void Process()
    {
        if (Kind == EventKind.Internal)
            NodeCore.InternalFunction(Time, Port);
        else
            NodeCore.ExternalFunction(Time, Port);
    }

    public override string ToString() => $"Event#{ID} @{Time} {NodeCore} {Kind} {Port}";
}
