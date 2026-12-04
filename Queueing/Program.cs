using Queueing;
using Simulation.Engine;
using System.Timers;
using System.Xml.Linq;

bool trace = args.Contains("--trace");

var engine = new SimEngine();

//뽑은거 저장?하는거는 id3
var eq = new EquipmentNode(id: 2, name: "Equipment");
var src = new SourceNode(id: 1, equipmentNode: eq, name: "Source", interval: 2.0);


if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");

//simEndTime 조절해서 보내고 싶은 갯수 정하기
engine.ReadyEngine(new SimNode[] { src, eq}, simEndTime: 30.0);
engine.Run();


//engine.ReadyEngine(new SimNode[] { ticker, alarm }, simEndTime: 30.0);
//engine.Run();
