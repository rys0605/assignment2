using Simulation.Engine;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace A01.Lamp.Tests;

/// <summary>
/// 과제 A01 채점 테스트. 이 파일은 수정하지 마세요.
/// 모든 테스트가 통과하면 A01 기본 과제 완료입니다.
/// </summary>
public class LampTests
{
    private static (SimEngine Engine, Lamp Lamp) RunLamp(Time on, Time off, Time end)
    {
        var engine = new SimEngine();
        var lamp = new Lamp(1, "Lamp", on, off);
        engine.ReadyEngine(new SimNode[] { lamp }, end);
        engine.Run();
        return (engine, lamp);
    }

    [Fact]
    public void A01_1_시작_전에는_꺼져_있고_첫_이벤트로_t0에_켜진다()
    {
        var engine = new SimEngine();
        var lamp = new Lamp(1, "Lamp", 10, 5);

        engine.ReadyEngine(new SimNode[] { lamp }, 100);
        Assert.False(lamp.IsOn);
        Assert.Empty(lamp.History);

        var first = engine.RunEvent();

        Assert.NotNull(first);
        Assert.Equal(Time.Zero, first!.Time);
        Assert.True(lamp.IsOn);
        Assert.Equal(new LampStateChange(0, true), Assert.Single(lamp.History));
    }

    [Fact]
    public void A01_2_켜짐_꺼짐_시각이_정확하다()
    {
        var (_, lamp) = RunLamp(on: 10, off: 5, end: 100);

        var expected = new List<LampStateChange>();
        for (double t = 0; t <= 100; t += 15)
        {
            expected.Add(new LampStateChange(t, true));
            if (t + 10 <= 100)
                expected.Add(new LampStateChange(t + 10, false));
        }

        Assert.Equal(expected, lamp.History);
    }

    [Fact]
    public void A01_2_종료_시각에_정확히_걸친_이벤트도_처리된다()
    {
        var (engine, lamp) = RunLamp(on: 10, off: 5, end: 100);

        Assert.Equal(new LampStateChange(100, false), lamp.History[^1]);
        Assert.False(lamp.IsOn);
        Assert.Equal(ENGINE_STATE.END, engine.EngineState);
    }

    [Fact]
    public void A01_2_상태가_바뀔_때만_이벤트를_만든다()
    {
        // 상태 변화 14번 → 이벤트 14개. 시간 스텝 방식(매초 검사)이면 훨씬 많아집니다.
        var (engine, lamp) = RunLamp(on: 10, off: 5, end: 100);

        Assert.Equal(14, lamp.History.Count);
        Assert.Equal(14, engine.ProcessedEventCount);
    }

    [Theory]
    [InlineData(100, 70)]   // 0~10, 15~25, …, 90~100
    [InlineData(12, 10)]    // 0~10
    [InlineData(20, 15)]    // 0~10, 15~20 (켜져 있는 도중)
    [InlineData(0, 0)]
    public void A01_3_켜져_있던_총_시간(double until, double expectedOn)
    {
        var (_, lamp) = RunLamp(on: 10, off: 5, end: 100);

        Assert.Equal(expectedOn, lamp.GetTotalOnTime(until).TotalSeconds, precision: 9);
    }

    [Fact]
    public void A01_3_다른_주기에서도_맞는다()
    {
        // 3초 켜짐 / 7초 꺼짐, 50초: 0~3, 10~13, 20~23, 30~33, 40~43 = 15초 (50초에 켜지지만 0초 동안)
        var (_, lamp) = RunLamp(on: 3, off: 7, end: 50);

        Assert.Equal(15.0, lamp.GetTotalOnTime(50).TotalSeconds, precision: 9);
        Assert.True(lamp.IsOn);
    }

    [Fact]
    public void A01_4_같은_램프로_다시_실행해도_결과가_같다()
    {
        var engine = new SimEngine();
        var lamp = new Lamp(1, "Lamp", 10, 5);

        engine.ReadyEngine(new SimNode[] { lamp }, 100);
        engine.Run();
        var first = lamp.History.ToList();

        engine.ReadyEngine(new SimNode[] { lamp }, 100);
        engine.Run();

        Assert.Equal(first, lamp.History);
    }

    [Fact]
    public void A01_4_램프_여러_개가_서로_간섭하지_않는다()
    {
        var engine = new SimEngine();
        var fast = new Lamp(1, "Fast", 1, 1);
        var slow = new Lamp(2, "Slow", 10, 10);

        engine.ReadyEngine(new SimNode[] { fast, slow }, 20);
        engine.Run();

        Assert.Equal(21, fast.History.Count);   // 0,1,2,…,20
        Assert.Equal(3, slow.History.Count);    // 0 ON, 10 OFF, 20 ON
        Assert.Equal(10.0, fast.GetTotalOnTime(20).TotalSeconds, precision: 9);
        Assert.Equal(10.0, slow.GetTotalOnTime(20).TotalSeconds, precision: 9);
    }

    [Fact]
    public void A01_4_실수_단위_시간도_처리한다()
    {
        var (_, lamp) = RunLamp(on: 0.3, off: 0.2, end: 1.0);

        // 0 ON, 0.3 OFF, 0.5 ON, 0.8 OFF, 1.0 ON
        Assert.Equal(5, lamp.History.Count);
        Assert.Equal(0.6, lamp.GetTotalOnTime(1.0).TotalSeconds, precision: 9);
    }
}
