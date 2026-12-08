using Queueing;
using Simulation.Engine;
using System.Timers;
using System.Xml.Linq;

bool trace = args.Contains("--trace");

var engine = new SimEngine();



var eq = new EquipmentNode(id: 3, name: "Equipment", workingSize: 5);
var srcConveyor = new Conveyor(id: 2, name: "srcConveyor", length: 10, speed: 1);
var src = new SourceNode(id: 1, interval: 2.0, itemCount: 5, srcConveyor: srcConveyor, name: "Source");


srcConveyor.Connect(start: src, end: eq);

if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");

engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq }, Time.Infinity);
engine.Run();

