using Simulation.Engine;

namespace Ticker;

/// <summary>
/// 예제 2: 스스로는 아무 이벤트도 만들지 않고, 다른 노드가 보낸 메시지(External 이벤트)에만 반응하는 노드.
/// </summary>
public sealed class AlarmNode : SimNode
{
    public enum PortType
    {
        RING = 0,
    }

    public AlarmNode(uint id, string name) : base(id, name)
    {
    }

    public int RingCount { get; private set; }

    public override void InitializeNode(EventCalendar evtCal)
    {
        base.InitializeNode(evtCal);
        RingCount = 0;
        // 첫 이벤트를 예약하지 않습니다. 누군가 메시지를 보내야만 동작합니다.
    }

    public override void ExternalFunction(Time simTime, SimPort port)
    {
        switch ((PortType)port.PortType)
        {
            case PortType.RING:
                RingCount++;
                var tick = port.GetParam<int>("tick");
                Console.WriteLine($"[{simTime,8}] {Name}: 따르릉! ({port.FromNode}의 {tick}번째 똑딱)");
                break;
        }
    }
}
