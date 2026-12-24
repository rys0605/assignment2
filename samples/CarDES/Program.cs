
using CarDES;
using Simulation.Engine;

var engine = new SimEngine();

var lineInfo = Parser.ParsingData();

var map = new MapNode(id: 1, railPointList: lineInfo.RailPointList, railLineList: lineInfo.RailLineList, stationList: lineInfo.RailStationList, zcuList: lineInfo.ZcuList, name: "Map");
var sourceNode = new SourceNode(id: 2, lineInfo.RailStationList);

engine.ReadyEngine(new SimNode[] { map, sourceNode }, simEndTime: 30.0);
engine.Run();
