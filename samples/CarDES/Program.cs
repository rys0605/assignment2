
using CarDES;
using CarSimulation;
using Simulation.Engine;

Parser.ParsingData();


var engine = new SimEngine();


var map = new MapNode(id: 1, railPointList : Parser.GetRailPointList(), railLineList : Parser.GetRailLineList(),name: "Map");

engine.ReadyEngine(new SimNode[] { map }, simEndTime: 30.0);
engine.Run();
