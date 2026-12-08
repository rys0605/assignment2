using Queueing;
using Simulation.Engine;
using System.Timers;
using System.Xml.Linq;

bool trace = args.Contains("--trace");

var engine = new SimEngine();



var eq = new EquipmentNode(id: 3, name: "Equipment", workingSize: 5);
var srcConveyor = new Conveyor(id: 2, name: "srcConveyor", length: 10, speed: 5);
var src = new SourceNode(id: 1, interval: 2.0, itemCount: 20, srcConveyor: srcConveyor, name: "Source");


srcConveyor.Connect(producer: src, destination: eq);


if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");

//simEndTime 조절해서 보내고 싶은 갯수 정하기
engine.ReadyEngine(new SimNode[] { src, srcConveyor }, Time.Infinity);
engine.Run();


//engine.ReadyEngine(new SimNode[] { ticker, alarm }, simEndTime: 30.0);
//engine.Run();
