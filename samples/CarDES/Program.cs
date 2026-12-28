
using CarDES;
using Simulation.Engine;

var engine = new SimEngine();

var lineInfo = Parser.ParsingData();

var map = new MapNode(id: 1, railPointList: lineInfo.RailPointList, railLineList: lineInfo.RailLineList, stationList: lineInfo.RailStationList, zcuList: lineInfo.ZcuList, name: "Map");
var CreateCarNode = new CreateCarNode(id: 2, lineInfo.RailStationList, lineInfo.RailLineList);

engine.ReadyEngine(new SimNode[] { map, CreateCarNode }, simEndTime: 30.0);
engine.Run();
