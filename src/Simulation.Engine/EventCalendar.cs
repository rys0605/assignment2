namespace Simulation.Engine;

/// <summary>
/// 미래 이벤트 목록(Future Event List). 이벤트를 시각 순으로 꺼내 줍니다.
/// <list type="bullet">
/// <item>시각이 빠른 이벤트가 먼저 나옵니다.</item>
/// <item>시각이 같으면 먼저 예약된 이벤트가 먼저 나옵니다(FIFO).</item>
/// <item>현재 시각보다 과거에는 예약할 수 없습니다(예외 발생).</item>
/// <item>예약한 이벤트는 <see cref="Cancel"/>로 취소할 수 있습니다.</item>
/// </list>
/// </summary>
public sealed class EventCalendar
{
    private readonly PriorityQueue<Event, (double Time, long Seq)> _queue = new();
    private long _nextId;
    private int _activeCount;

    /// <summary>현재 시뮬레이션 시각(마지막으로 처리된 이벤트의 시각). 엔진이 갱신합니다.</summary>
    public Time Now { get; internal set; } = Time.Zero;

    /// <summary>취소되지 않고 남아 있는 이벤트 수</summary>
    public int Count => _activeCount;

    public bool IsEmpty => _activeCount == 0;

    public void Initialize()
    {
        _queue.Clear();
        _nextId = 0;
        _activeCount = 0;
        Now = Time.Zero;
    }

    /// <summary>
    /// <paramref name="node"/>의 <see cref="SimNode.InternalFunction"/>이 <paramref name="time"/>에 호출되도록 예약합니다.
    /// </summary>
    public Event AddEvent(Time time, SimNode node, SimPort? port = null)
        => Add(time, node, port, EventKind.Internal);

    /// <summary>
    /// <paramref name="node"/>의 <see cref="SimNode.ExternalFunction"/>이 <paramref name="time"/>에 호출되도록 예약합니다.
    /// 다른 노드에게 메시지를 보낼 때 씁니다. (보통은 <see cref="SimNode.SendTo"/>를 쓰는 편이 편합니다.)
    /// </summary>
    public Event AddExternalEvent(Time time, SimNode node, SimPort? port = null)
        => Add(time, node, port, EventKind.External);

    /// <summary>
    /// 아직 처리되지 않은 이벤트를 취소합니다. 이미 처리되었거나 취소된 이벤트면 false.
    /// </summary>
    public bool Cancel(Event? evt)
    {
        if (evt is null || evt.IsCanceled || evt.IsDispatched)
            return false;

        evt.IsCanceled = true;
        _activeCount--;
        return true;
    }

    /// <summary>다음 이벤트의 시각. 남은 이벤트가 없으면 null.</summary>
    public Time? PeekNextTime()
    {
        SkipCanceled();
        return _queue.TryPeek(out var evt, out _) ? evt.Time : null;
    }

    /// <summary>다음 이벤트를 꺼냅니다. 남은 이벤트가 없으면 null. (보통은 엔진만 호출합니다.)</summary>
    public Event? GetNextEvent()
    {
        SkipCanceled();
        if (!_queue.TryDequeue(out var evt, out _))
            return null;

        evt.IsDispatched = true;
        _activeCount--;
        return evt;
    }

    private Event Add(Time time, SimNode node, SimPort? port, EventKind kind)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (time < Now)
            throw new InvalidOperationException(
                $"과거 시각({time})에는 이벤트를 예약할 수 없습니다. 현재 시각: {Now}, 노드: {node}");
        if (time.IsInfinity)
            throw new InvalidOperationException($"무한대 시각에는 이벤트를 예약할 수 없습니다. 노드: {node}");

        var evt = new Event(_nextId++, time, node, port ?? new SimPort(0), kind);
        _queue.Enqueue(evt, (time.TotalSeconds, evt.ID));
        _activeCount++;
        return evt;
    }

    private void SkipCanceled()
    {
        while (_queue.TryPeek(out var evt, out _) && evt.IsCanceled)
            _queue.Dequeue();
    }
}
