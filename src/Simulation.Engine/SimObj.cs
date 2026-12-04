namespace Simulation.Engine;

/// <summary>
/// 시뮬레이션에 등장하는 모든 객체의 최상위 클래스.
/// 이벤트를 스스로 처리하지 않는 "엔티티"(예: 고객, 부품, 작업 지시)는 이 클래스를 상속하면 됩니다.
/// 이벤트를 처리하는 객체는 <see cref="SimNode"/>를 상속하세요.
/// </summary>
public class SimObj
{
    public SimObj(uint id, string name = "")
    {
        ID = id;
        Name = name;
    }

    public uint ID { get; set; }
    public string Name { get; set; }

    public override string ToString() => string.IsNullOrEmpty(Name) ? $"{GetType().Name}#{ID}" : Name;
}
