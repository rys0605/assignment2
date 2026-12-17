using Queueing;
using Simulation.Engine;

bool trace = args.Contains("--trace");

var engine = new SimEngine();

var itemCount = 30;
var sink = new SyncNode(id: 5, interval : 1 , doubleSpeed : 2 ,name : "Sink", itemCount : itemCount);
var eqpConveyor = new Conveyor(id: 4, name: "eqpConveyor", length: 10, speed: 2);
var eq = new EquipmentNode(id: 3, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
var srcConveyor = new Conveyor(id: 2, name: "srcConveyor", length: 10, speed: 1);
var src = new SourceNode(id: 1, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");

srcConveyor.Connect(start: src, end: eq);
eqpConveyor.Connect(start: eq, end: sink);

if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");

engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq , eqpConveyor, sink}, Time.Infinity);
engine.Run();
