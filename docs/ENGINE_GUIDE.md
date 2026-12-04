# 엔진 가이드

## 1. 이산사건 시뮬레이션이란

시뮬레이션에서 시간을 진행하는 방법은 크게 두 가지입니다.

| 방식 | 진행 방법 | 예 |
|---|---|---|
| 시간 스텝(time-stepped) | 시계를 Δt씩 올리면서 매번 모든 객체를 검사 | `for (t = 0; t < end; t += 0.1) { 모두 검사 }` |
| 이산사건(event-driven) | **상태가 바뀌는 순간(이벤트)에만** 시계를 그 시각으로 점프 | "10초에 램프가 꺼진다"를 예약 → 10초로 점프 |

이산사건 방식에서는 "아무 일도 일어나지 않는 시간"을 계산하지 않습니다.
그래서 빠르고, 시각이 Δt 단위로 반올림되지 않아 정확합니다.
이 교육에서는 **시간 스텝 방식을 쓰지 않는 것**이 가장 중요한 규칙입니다.

## 2. 엔진이 하는 일

```
ReadyEngine(nodes, endTime)
  └─ 각 노드의 InitializeNode() 호출 → 노드들이 첫 이벤트를 예약

Run()
  반복:
    1. 캘린더에서 가장 빠른 이벤트를 꺼낸다      (시각이 같으면 먼저 예약된 것)
    2. 그 이벤트 시각이 endTime보다 늦으면 → END
    3. 시계(TimeNow)를 그 시각으로 옮긴다
    4. 이벤트의 노드에게 처리를 맡긴다
         Internal 이벤트 → node.InternalFunction(time, port)
         External 이벤트 → node.ExternalFunction(time, port)
    5. 노드는 처리하면서 새 이벤트를 예약한다    ← 시뮬레이션이 계속 굴러가는 이유
```

엔진은 이것만 합니다. 모델의 의미(램프, 고객, 차량)는 전부 노드에 들어 있습니다.

## 3. 구성 요소

| 클래스 | 역할 |
|---|---|
| `SimEngine` | 이벤트를 꺼내고 시계를 옮기는 루프. `ReadyEngine`, `Run`, `RunEvent`(한 개만), `Pause`, `Stop` |
| `EventCalendar` | 미래 이벤트 목록. `AddEvent`, `AddExternalEvent`, `Cancel`, `PeekNextTime` |
| `Event` | (시각, 노드, 포트, 종류). `Cancel`할 때 쓰도록 `AddEvent`가 돌려줍니다 |
| `SimNode` | 이벤트를 처리하는 객체의 부모 클래스 |
| `SimPort` | 이벤트에 실리는 메시지. `PortType`(이벤트 종류), `FromNode`, `ToNode`, `Object`(엔티티), `Params` |
| `SimObj` | 이벤트를 처리하지 않는 엔티티(고객, 부품 등)의 부모 클래스 |
| `Time` | 초 단위 시간. `double`처럼 계산됩니다 (`Time t = 10; t + 5`) |

## 4. 노드 만드는 패턴

```csharp
public sealed class MyNode : SimNode
{
    public enum PortType { WORK_DONE = 0 }          // 1) 이벤트 종류를 enum으로

    public MyNode(uint id, string name) : base(id, name) { }

    public override void InitializeNode(EventCalendar evtCal)
    {
        base.InitializeNode(evtCal);                 // 2) 반드시 먼저 호출
        /* 상태 초기화 */                             // 3) 재실행해도 결과가 같도록
        ScheduleAfter(5.0, (int)PortType.WORK_DONE); // 4) 첫 이벤트 예약
    }

    public override void InternalFunction(Time simTime, SimPort port)
    {
        switch ((PortType)port.PortType)             // 5) 종류별로 처리
        {
            case PortType.WORK_DONE:
                /* 상태 변경 */
                ScheduleAfter(5.0, (int)PortType.WORK_DONE);   // 6) 다음 이벤트 예약
                break;
            default:
                throw new ArgumentException($"{this}: 모르는 PortType {port.PortType}");
        }
    }
}
```

### 이벤트 예약 방법

| 상황 | 쓰는 함수 |
|---|---|
| 나에게, 지금부터 d초 뒤 | `ScheduleAfter(d, portType)` |
| 나에게, 절대 시각 t | `EvtCalendar.AddEvent(t, this, port)` |
| 다른 노드에게 메시지 | `SendTo(target, port, delay)` → target의 `ExternalFunction` |
| 예약 취소 | `var e = ScheduleAfter(...);` 보관해 두었다가 `EvtCalendar.Cancel(e)` |

## 5. 자주 하는 실수

1. **`base.InitializeNode(evtCal)` 빼먹기** → `EvtCalendar` 접근 시 예외가 납니다.
2. **다음 이벤트 예약을 잊기** → 시뮬레이션이 조용히 일찍 끝납니다. 아래 '디버깅' 절처럼 trace를 켜서 확인하세요.
3. **다른 노드의 메서드를 직접 호출하기** → 이벤트 순서가 꼬이고 로그에 남지 않습니다. `SendTo`를 쓰세요.
4. **과거 시각에 예약하기** → 예외가 납니다. 음수 지연이 생기는 계산을 의심하세요.
5. **`InitializeNode`에서 상태를 초기화하지 않기** → 두 번째 실행부터 결과가 달라집니다.
6. **`Random`을 시드 없이 쓰기** → 버그를 재현할 수 없습니다. 노드마다 시드를 받으세요.
7. **실수(double) 시각을 `==`로 비교하기** → 0.1 + 0.2 ≠ 0.3. 필요하면 허용 오차를 두세요.

## 6. 디버깅

```csharp
engine.BeforeEventProcessed += evt => Console.WriteLine(evt);   // 모든 이벤트 출력
var e = engine.RunEvent();                                       // 한 개씩 스텝 실행
```

Visual Studio에서는 `InternalFunction` 첫 줄에 중단점(F9)을 걸고 F5로 실행하면,
이벤트가 처리될 때마다 멈춥니다. **조사식** 창에 `simTime`, `port.PortType`, `EvtCalendar.Count`를 넣어 두고 F5로 다음 이벤트까지 넘기세요.
`Ticker` 예제는 시작 버튼 옆 드롭다운에서 **Ticker (trace)** 를 고르면 모든 이벤트가 출력됩니다.

## 7. 회사 Pinokio 엔진과의 관계

이름과 구조(`SimEngine`, `EventCalendar`, `SimNode.InternalFunction/ExternalFunction`, `SimPort.PortType`)는
회사 엔진과 같게 맞췄습니다. 여기서 익힌 패턴은 실무 코드에도 그대로 통합니다. 다만 이 교육용 엔진은 다음이 다릅니다.

| 항목 | 교육용 엔진 | 회사 엔진 |
|---|---|---|
| 라이선스 체크 | 없음 | `ReadyEngine`에서 USB 락/만료일 검사 |
| 이벤트 취소 | `EventCalendar.Cancel(evt)` | 사실상 없음 (토큰으로 옛 이벤트를 무시하는 방식으로 우회) |
| 종료 시각 이후 이벤트 | 처리하지 않고 캘린더에 남김 | 캘린더 버킷 범위 밖이면 조회되지 않음 |
| External 이벤트 | 캘린더를 거쳐 `ExternalFunction`으로 전달 | 보통 다른 노드가 `ExternalFunction`을 직접 호출 |
| 과거 시각 예약 | 예외 | 검사하지 않음 |
