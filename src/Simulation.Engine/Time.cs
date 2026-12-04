namespace Simulation.Engine;

/// <summary>
/// 시뮬레이션 시간. 내부적으로 "초" 단위 double 값을 감싼 값 타입입니다.
/// <para>
/// double에서 암시적으로 변환되므로 <c>Time t = 10.5;</c> 처럼 쓸 수 있고,
/// <c>t + 5</c>, <c>t &lt; 100</c> 같은 연산도 그대로 됩니다.
/// </para>
/// <para>
/// 주의: 시뮬레이션 시간은 벽시계(실제) 시간과 아무 관계가 없습니다.
/// 엔진은 다음 이벤트 시각으로 "점프"합니다.
/// </para>
/// </summary>
public readonly struct Time : IComparable<Time>, IEquatable<Time>
{
    public static readonly Time Zero = new(0.0);
    public static readonly Time Infinity = new(double.PositiveInfinity);

    public Time(double seconds)
    {
        if (double.IsNaN(seconds))
            throw new ArgumentException("Time 값으로 NaN을 쓸 수 없습니다.", nameof(seconds));
        TotalSeconds = seconds;
    }

    public double TotalSeconds { get; }
    public double TotalMinutes => TotalSeconds / 60.0;
    public double TotalHours => TotalSeconds / 3600.0;
    public bool IsInfinity => double.IsPositiveInfinity(TotalSeconds);

    public static Time FromSeconds(double seconds) => new(seconds);
    public static Time FromMinutes(double minutes) => new(minutes * 60.0);
    public static Time FromHours(double hours) => new(hours * 3600.0);

    public static implicit operator Time(double seconds) => new(seconds);
    public static explicit operator double(Time time) => time.TotalSeconds;

    public static Time operator +(Time left, Time right) => new(left.TotalSeconds + right.TotalSeconds);
    public static Time operator -(Time left, Time right) => new(left.TotalSeconds - right.TotalSeconds);
    public static Time operator -(Time time) => new(-time.TotalSeconds);
    public static Time operator *(Time left, double right) => new(left.TotalSeconds * right);
    public static Time operator *(double left, Time right) => new(left * right.TotalSeconds);
    public static Time operator /(Time left, double right) => new(left.TotalSeconds / right);
    public static double operator /(Time left, Time right) => left.TotalSeconds / right.TotalSeconds;

    public static bool operator ==(Time left, Time right) => left.TotalSeconds == right.TotalSeconds;
    public static bool operator !=(Time left, Time right) => left.TotalSeconds != right.TotalSeconds;
    public static bool operator <(Time left, Time right) => left.TotalSeconds < right.TotalSeconds;
    public static bool operator >(Time left, Time right) => left.TotalSeconds > right.TotalSeconds;
    public static bool operator <=(Time left, Time right) => left.TotalSeconds <= right.TotalSeconds;
    public static bool operator >=(Time left, Time right) => left.TotalSeconds >= right.TotalSeconds;

    public static Time Max(Time a, Time b) => a >= b ? a : b;
    public static Time Min(Time a, Time b) => a <= b ? a : b;

    public int CompareTo(Time other) => TotalSeconds.CompareTo(other.TotalSeconds);
    public bool Equals(Time other) => TotalSeconds.Equals(other.TotalSeconds);
    public override bool Equals(object? obj) => obj is Time other && Equals(other);
    public override int GetHashCode() => TotalSeconds.GetHashCode();
    public override string ToString() => IsInfinity ? "∞" : $"{TotalSeconds:0.###}s";
}
