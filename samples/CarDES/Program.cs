
using CarDES;
using Simulation.Engine;

var engine = new SimEngine();

var lineInfo = Parser.ParsingData();

//var tempNode = new MapNode(id: 1, railPointList: lineInfo.RailPointList, railLineList: lineInfo.RailLineList, stationList: lineInfo.RailStationList, zcuList: lineInfo.ZcuList, name: "Map");
var MoveNode = new MoveNode(id: 2, "MoveNode");
var CreateCarNode = new CreateCarNode(id: 1, lineInfo.RailStationList, lineInfo.RailLineList, MoveNode, "CreateCarNode");

engine.ReadyEngine(new SimNode[] { CreateCarNode, MoveNode }, simEndTime: Time.Infinity);
engine.Run();
