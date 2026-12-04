namespace Simulation.Engine;

public enum ENGINE_STATE
{
    /// <summary>ReadyEngine 완료. 실행 대기</summary>
    READY,

    /// <summary>일시 정지. RunEngine/Run으로 재개</summary>
    PAUSE,

    RUNNING,

    /// <summary>초기 상태 또는 사용자가 중지</summary>
    STOP,

    /// <summary>종료 시각 도달 또는 더 이상 이벤트 없음</summary>
    END,
}

/// <summary>
/// 이산사건 시뮬레이션 엔진.
/// <code>
/// var engine = new SimEngine();
/// engine.ReadyEngine(nodes, simEndTime: 3600);   // 노드 초기화(첫 이벤트 예약)
/// engine.Run();                                  // 이벤트를 시각 순으로 하나씩 처리
/// </code>
/// 엔진이 하는 일은 단순합니다: "가장 빠른 이벤트를 꺼낸다 → 시계를 그 시각으로 옮긴다 → 노드에게 처리시킨다"의 반복.
/// </summary>
public sealed class SimEngine
{
    private static SimEngine? _instance;
    private readonly List<SimNode> _nodes = new();

    public SimEngine()
    {
        _instance = this;
    }

    /// <summary>
    /// 가장 최근에 생성된 엔진. 회사 Pinokio 엔진과의 호환을 위해 남겨 둔 싱글톤입니다.
    /// 노드 안에서는 가능하면 <see cref="SimNode.Now"/>와 <see cref="SimNode.EvtCalendar"/>를 쓰세요.
    /// </summary>
    public static SimEngine Instance => _instance
        ?? throw new InvalidOperationException("SimEngine이 아직 생성되지 않았습니다. new SimEngine()을 먼저 호출하세요.");

    public EventCalendar EventCalendar { get; } = new();
    public Time TimeNow { get; private set; } = Time.Zero;
    public Time SimEndTime { get; private set; } = Time.Infinity;
    public ENGINE_STATE EngineState { get; private set; } = ENGINE_STATE.STOP;
    public IReadOnlyList<SimNode> Nodes => _nodes;

    /// <summary>처리한 이벤트 수</summary>
    public long ProcessedEventCount { get; private set; }

    /// <summary>시뮬레이션 시각 0에 해당하는 달력 시각 (로그 표시용)</summary>
    public DateTime StartDateTime { get; set; } = new(2026, 1, 1, 0, 0, 0);

    public DateTime SimDateTime => StartDateTime.AddSeconds(TimeNow.TotalSeconds);

    /// <summary>이벤트 처리 직전에 호출됩니다. 로그·디버깅용.</summary>
    public event Action<Event>? BeforeEventProcessed;

    /// <summary>이벤트 처리 직후에 호출됩니다. 통계 수집·화면 갱신용.</summary>
    public event Action<Event>? AfterEventProcessed;

    /// <summary>엔진을 처음 상태(STOP)로 되돌립니다.</summary>
    public void InitializeEngine()
    {
        _nodes.Clear();
        EventCalendar.Initialize();
        TimeNow = Time.Zero;
        SimEndTime = Time.Infinity;
        ProcessedEventCount = 0;
        EngineState = ENGINE_STATE.STOP;
    }

    /// <summary>
    /// 노드를 등록하고 각 노드의 <see cref="SimNode.InitializeNode"/>를 호출합니다.
    /// <paramref name="simEndTime"/>보다 늦은 이벤트는 처리하지 않습니다(그 시각과 같은 이벤트는 처리합니다).
    /// </summary>
    public void ReadyEngine(IEnumerable<SimNode> nodes, Time simEndTime)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        if (EngineState == ENGINE_STATE.RUNNING)
            throw new InvalidOperationException("실행 중에는 ReadyEngine을 호출할 수 없습니다.");
        if (simEndTime < Time.Zero)
            throw new ArgumentOutOfRangeException(nameof(simEndTime), "종료 시각은 0 이상이어야 합니다.");

        InitializeEngine();
        SimEndTime = simEndTime;

        var ids = new HashSet<uint>();
        foreach (var node in nodes)
        {
            ArgumentNullException.ThrowIfNull(node);
            if (!ids.Add(node.ID))
                throw new ArgumentException($"노드 ID가 중복됩니다: {node.ID} ({node})", nameof(nodes));
            _nodes.Add(node);
        }

        foreach (var node in _nodes)
            node.InitializeNode(EventCalendar);

        EngineState = ENGINE_STATE.READY;
    }

    /// <summary>READY 또는 PAUSE 상태를 RUNNING으로 바꿉니다. (이벤트를 처리하지는 않습니다.)</summary>
    public void RunEngine()
    {
        if (EngineState is not (ENGINE_STATE.READY or ENGINE_STATE.PAUSE or ENGINE_STATE.RUNNING))
            throw new InvalidOperationException($"{EngineState} 상태에서는 실행할 수 없습니다. ReadyEngine을 먼저 호출하세요.");
        EngineState = ENGINE_STATE.RUNNING;
    }

    /// <summary>
    /// 이벤트를 하나만 처리합니다(스텝 실행). 처리한 이벤트를 돌려주고,
    /// 종료 시각에 도달했거나 남은 이벤트가 없으면 상태를 END로 바꾸고 null을 돌려줍니다.
    /// </summary>
    public Event? RunEvent()
    {
        if (EngineState is not (ENGINE_STATE.READY or ENGINE_STATE.PAUSE or ENGINE_STATE.RUNNING))
            return null;

        var nextTime = EventCalendar.PeekNextTime();
        if (nextTime is null || nextTime.Value > SimEndTime)
        {
            Finish();
            return null;
        }

        var evt = EventCalendar.GetNextEvent()!;
        TimeNow = evt.Time;
        EventCalendar.Now = evt.Time;

        BeforeEventProcessed?.Invoke(evt);
        evt.Process();
        ProcessedEventCount++;
        AfterEventProcessed?.Invoke(evt);

        return evt;
    }

    /// <summary>END 또는 Pause/Stop 될 때까지 이벤트를 처리합니다.</summary>
    public void Run()
    {
        RunEngine();
        while (EngineState == ENGINE_STATE.RUNNING)
            RunEvent();
    }

    public void Pause()
    {
        if (EngineState == ENGINE_STATE.RUNNING)
            EngineState = ENGINE_STATE.PAUSE;
    }

    public void Stop()
    {
        EngineState = ENGINE_STATE.STOP;
    }

    private void Finish()
    {
        // 종료 시각이 정해져 있으면 시계를 종료 시각까지 옮깁니다.
        // (마지막 이벤트 이후 구간도 통계에 포함시키기 위해)
        if (!SimEndTime.IsInfinity && SimEndTime > TimeNow)
        {
            TimeNow = SimEndTime;
            EventCalendar.Now = SimEndTime;
        }
        EngineState = ENGINE_STATE.END;
    }
}
