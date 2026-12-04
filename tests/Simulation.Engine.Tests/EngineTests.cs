using Simulation.Engine;

// SimEngine.Instance 가 싱글톤이므로 테스트를 병렬로 돌리지 않습니다.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Simulation.Engine.Tests;

/// <summary>테스트용 노드: 생성자에서 받은 시각들에 이벤트를 예약하고, 처리된 순서를 기록합니다.</summary>
internal sealed class RecorderNode : SimNode
{
    private readonly (double Time, int Port)[] _initial;

    public RecorderNode(uint id, string name, params (double Time, int Port)[] initial) : base(id, name)
    {
        _initial = initial;
    }

    public List<(Time Time, int Port, EventKind Kind)> Log { get; } = new();
    public Action<RecorderNode, Time, SimPort>? OnInternal { get; set; }
    public Action<RecorderNode, Time, SimPort>? OnExternal { get; set; }

    public override void InitializeNode(EventCalendar evtCal)
    {
        base.InitializeNode(evtCal);
        Log.Clear();
        foreach (var (time, port) in _initial)
            evtCal.AddEvent(time, this, new SimPort(port));
    }

    public override void InternalFunction(Time simTime, SimPort port)
    {
        Log.Add((simTime, port.PortType, EventKind.Internal));
        OnInternal?.Invoke(this, simTime, port);
    }

    public override void ExternalFunction(Time simTime, SimPort port)
    {
        Log.Add((simTime, port.PortType, EventKind.External));
        OnExternal?.Invoke(this, simTime, port);
    }

    // 테스트에서 protected 헬퍼를 쓰기 위한 통로
    public Event Send(SimNode target, SimPort port, Time? delay = null) => SendTo(target, port, delay);
    public Event After(Time delay, int portType) => ScheduleAfter(delay, portType);
}

public class EngineTests
{
    [Fact]
    public void 이벤트는_예약한_순서가_아니라_시각_순으로_처리된다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (30, 3), (10, 1), (20, 2));

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();

        Assert.Equal(new[] { 1, 2, 3 }, node.Log.Select(l => l.Port));
        Assert.Equal(new Time[] { 10, 20, 30 }, node.Log.Select(l => l.Time));
    }

    [Fact]
    public void 같은_시각의_이벤트는_먼저_예약한_것이_먼저_처리된다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (5, 1), (5, 2), (5, 3), (5, 4));

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();

        Assert.Equal(new[] { 1, 2, 3, 4 }, node.Log.Select(l => l.Port));
    }

    [Fact]
    public void 이벤트를_처리할_때_엔진_시계가_그_시각으로_이동한다()
    {
        var engine = new SimEngine();
        var seen = new List<Time>();
        var node = new RecorderNode(1, "n", (3.5, 0), (7.25, 0))
        {
            OnInternal = (n, t, _) => seen.Add(n.Now),
        };

        engine.ReadyEngine(new[] { node }, 100);
        engine.RunEvent();
        Assert.Equal((Time)3.5, engine.TimeNow);
        engine.RunEvent();
        Assert.Equal((Time)7.25, engine.TimeNow);
        Assert.Equal(new Time[] { 3.5, 7.25 }, seen);
    }

    [Fact]
    public void 종료_시각과_같은_이벤트는_처리하고_그_이후는_처리하지_않는다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (10, 1), (50, 2), (50.0001, 3));

        engine.ReadyEngine(new[] { node }, 50);
        engine.Run();

        Assert.Equal(new[] { 1, 2 }, node.Log.Select(l => l.Port));
        Assert.Equal(ENGINE_STATE.END, engine.EngineState);
        Assert.Equal((Time)50, engine.TimeNow);
        Assert.Equal(1, engine.EventCalendar.Count);
    }

    [Fact]
    public void 이벤트가_없으면_종료_시각으로_시계를_옮기고_END가_된다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (10, 1));

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();

        Assert.Equal(ENGINE_STATE.END, engine.EngineState);
        Assert.Equal((Time)100, engine.TimeNow);
        Assert.Equal(1, engine.ProcessedEventCount);
    }

    [Fact]
    public void 과거_시각에_이벤트를_예약하면_예외가_난다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (10, 1))
        {
            OnInternal = (n, t, _) => n.EvtCalendar.AddEvent(t - 1, n, new SimPort(9)),
        };

        engine.ReadyEngine(new[] { node }, 100);

        Assert.Throws<InvalidOperationException>(() => engine.Run());
    }

    [Fact]
    public void 현재_시각과_같은_시각에는_예약할_수_있다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (10, 1));
        node.OnInternal = (n, t, p) =>
        {
            if (p.PortType == 1)
                n.EvtCalendar.AddEvent(t, n, new SimPort(2));
        };

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();

        Assert.Equal(new[] { (10.0, 1), (10.0, 2) }, node.Log.Select(l => (l.Time.TotalSeconds, l.Port)));
    }

    [Fact]
    public void 취소한_이벤트는_처리되지_않는다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n");
        engine.ReadyEngine(new[] { node }, 100);

        var keep = engine.EventCalendar.AddEvent(10, node, new SimPort(1));
        var drop = engine.EventCalendar.AddEvent(20, node, new SimPort(2));

        Assert.True(engine.EventCalendar.Cancel(drop));
        Assert.False(engine.EventCalendar.Cancel(drop));   // 두 번 취소는 false
        Assert.Equal(1, engine.EventCalendar.Count);

        engine.Run();

        Assert.Equal(new[] { 1 }, node.Log.Select(l => l.Port));
        Assert.True(keep.IsDispatched);
        Assert.False(engine.EventCalendar.Cancel(keep));   // 이미 처리된 이벤트는 취소 불가
    }

    [Fact]
    public void SendTo는_대상_노드의_ExternalFunction으로_전달된다()
    {
        var engine = new SimEngine();
        var receiver = new RecorderNode(2, "receiver");
        var sender = new RecorderNode(1, "sender", (5, 1));
        sender.OnInternal = (n, t, _) => n.Send(receiver, new SimPort(7).With("value", 42), delay: 2);

        SimPort? received = null;
        receiver.OnExternal = (n, t, p) => received = p;

        engine.ReadyEngine(new SimNode[] { sender, receiver }, 100);
        engine.Run();

        var entry = Assert.Single(receiver.Log);
        Assert.Equal(((Time)7, 7, EventKind.External), entry);
        Assert.NotNull(received);
        Assert.Same(sender, received!.FromNode);
        Assert.Same(receiver, received.ToNode);
        Assert.Equal(42, received.GetParam<int>("value"));
    }

    [Fact]
    public void ScheduleAfter는_현재_시각_기준으로_예약한다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (4, 1));
        node.OnInternal = (n, t, p) =>
        {
            if (p.PortType == 1)
                n.After(6, 2);
        };

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();

        Assert.Equal(new Time[] { 4, 10 }, node.Log.Select(l => l.Time));
    }

    [Fact]
    public void Pause하면_멈추고_다시_Run하면_이어서_진행한다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (1, 1), (2, 2), (3, 3));
        node.OnInternal = (n, t, p) =>
        {
            if (p.PortType == 1)
                SimEngine.Instance.Pause();
        };

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();
        Assert.Equal(ENGINE_STATE.PAUSE, engine.EngineState);
        Assert.Single(node.Log);

        engine.Run();
        Assert.Equal(ENGINE_STATE.END, engine.EngineState);
        Assert.Equal(3, node.Log.Count);
    }

    [Fact]
    public void ReadyEngine을_다시_호출하면_처음부터_다시_실행된다()
    {
        var engine = new SimEngine();
        var node = new RecorderNode(1, "n", (10, 1), (20, 2));

        engine.ReadyEngine(new[] { node }, 100);
        engine.Run();
        engine.ReadyEngine(new[] { node }, 100);

        Assert.Equal(ENGINE_STATE.READY, engine.EngineState);
        Assert.Equal(Time.Zero, engine.TimeNow);
        Assert.Equal(0, engine.ProcessedEventCount);

        engine.Run();
        Assert.Equal(2, node.Log.Count);
    }

    [Fact]
    public void 노드_ID가_중복되면_예외가_난다()
    {
        var engine = new SimEngine();
        Assert.Throws<ArgumentException>(() =>
            engine.ReadyEngine(new[] { new RecorderNode(1, "a"), new RecorderNode(1, "b") }, 10));
    }

    [Fact]
    public void base_InitializeNode를_빼먹으면_알기_쉬운_예외가_난다()
    {
        var node = new SimNode(1, "forgot");
        var ex = Assert.Throws<InvalidOperationException>(() => node.EvtCalendar);
        Assert.Contains("base.InitializeNode", ex.Message);
    }

    [Fact]
    public void Time은_double처럼_계산된다()
    {
        Time t = 10;
        Assert.Equal((Time)15, t + 5);
        Assert.True(t < 11);
        Assert.Equal((Time)2, Time.FromMinutes(1) / 30.0);
        Assert.Equal(60.0, Time.FromMinutes(1).TotalSeconds);
        Assert.Equal("10s", t.ToString());
    }
}
