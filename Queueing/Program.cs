using Queueing;
using Simulation.Engine;

bool trace = args.Contains("--trace");

var engine = new SimEngine();

var sink = new SinkNode(id: 5, name: "Sink");
var eqpConveyor = new Conveyor(id: 4, name: "eqpConveyor", length: 10, speed: 2);
var eq = new EquipmentNode(id: 3, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
var srcConveyor = new Conveyor(id: 2, name: "srcConveyor", length: 10, speed: 1);
var src = new SourceNode(id: 1, interval: 2.0, itemCount: 30, srcConveyor: srcConveyor, name: "Source");

srcConveyor.Connect(start: src, end: eq);
eqpConveyor.Connect(start: eq, end: sink);

if (trace)
    engine.BeforeEventProcessed += evt => Console.WriteLine($"    (engine) {evt}");


engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor }, Time.Infinity);
engine.Run();

