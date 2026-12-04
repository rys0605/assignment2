namespace Simulation.Engine;

/// <summary>
/// 이벤트에 실려 가는 "메시지 봉투".
/// <list type="bullet">
/// <item><see cref="PortType"/>: 이벤트 종류. 보통 노드마다 enum을 만들어 int로 캐스팅해서 씁니다.</item>
/// <item><see cref="FromNode"/>/<see cref="ToNode"/>: 보낸 노드 / 받는 노드</item>
/// <item><see cref="Object"/>: 함께 전달되는 엔티티(예: 고객, 차량)</item>
/// <item><see cref="Params"/>: 그 밖의 부가 정보</item>
/// </list>
/// </summary>
public class SimPort
{
    public SimPort(int portType)
    {
        PortType = portType;
    }

    public SimPort(int portType, SimNode fromNode) : this(portType)
    {
        FromNode = fromNode;
    }

    public SimPort(int portType, SimObj entity) : this(portType)
    {
        Object = entity;
    }

    public SimPort(int portType, SimObj entity, SimNode fromNode) : this(portType)
    {
        Object = entity;
        FromNode = fromNode;
    }

    public SimPort(int portType, IDictionary<string, object> parameters) : this(portType)
    {
        foreach (var kv in parameters)
            Params[kv.Key] = kv.Value;
    }

    public int PortType { get; set; }
    public SimNode? FromNode { get; set; }
    public SimNode? ToNode { get; set; }
    public SimObj? Object { get; set; }
    public Dictionary<string, object> Params { get; } = new();

    /// <summary>파라미터를 추가하고 자기 자신을 돌려줍니다. <c>new SimPort(1).With("x", 3)</c></summary>
    public SimPort With(string key, object value)
    {
        Params[key] = value;
        return this;
    }

    /// <summary>파라미터를 꺼냅니다. 없거나 타입이 다르면 예외를 던집니다.</summary>
    public T GetParam<T>(string key)
    {
        if (!Params.TryGetValue(key, out var value))
            throw new KeyNotFoundException($"SimPort(PortType={PortType})에 '{key}' 파라미터가 없습니다.");
        if (value is not T typed)
            throw new InvalidCastException($"'{key}' 파라미터는 {value.GetType().Name} 타입입니다. ({typeof(T).Name} 아님)");
        return typed;
    }

    public override string ToString() => $"Port({PortType})";
}
