
using CarDES;
using CarDES.Models;
using CarSimulation;
using Simulation.Engine;

var engine = new SimEngine();

Parser.ParsingData();
var map = new MapNode(id: 1, railPointList: Parser.GetRailPointList(), railLineList: Parser.GetRailLineList(), stationList: Parser.GetStationList(), zcuList: Parser.GetZcuList(), name: "Map");

engine.ReadyEngine(new SimNode[] { map }, simEndTime: 30.0);
engine.Run();
