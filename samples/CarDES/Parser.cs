using CarDES.Models;
using System.Diagnostics;
using System.Xml.Linq;

namespace CarDES
{
    internal static class Parser
    {
        private static readonly Dictionary<string, OhtRailPoint> _railPointList = new();
        private static readonly Dictionary<string, OhtRailLine> _railLineList = new();
        private static readonly Dictionary<string, OhtRailLineStation> _railLineStationList = new();
        private static readonly Dictionary<uint, Zcu> _zcuList = new();
        internal static void ParsingData()
        {
            Debug.WriteLine($"Parsing Starts");
            XDocument doc = XDocument.Load("../../../src/oneway-rail-v4.xml");


            var ohtRailPoints = doc.Element("Layout")?
                   .Element("Editor")?
                   .Elements("OhtRailPoint");

            foreach (var railPoint in ohtRailPoints!)
            {
                string s = railPoint.Attribute("Position")!.Value;

                if (!string.IsNullOrEmpty(s))
                {
                    var tempPositionArr = s.Split(',').Select(int.Parse).ToArray();

                    var tempid = uint.Parse(railPoint.Attribute("_id")!.Value.AsSpan(1));
                    OhtRailPoint point = new(tempid, railPoint.Attribute("_id")!.Value, tempPositionArr[0], tempPositionArr[1], railPoint.Attribute("_ZcuList_ID")!.Value);
                    _railPointList.Add(railPoint.Attribute("_id")!.Value, point);
                }
            }

            var OhtRailLines = doc.Element("Layout")?
                  .Element("Editor")?
                  .Elements("OhtRailLine");
            foreach (var railLine in OhtRailLines!)
            {
                var tempid = uint.Parse(railLine.Attribute("_id")!.Value.AsSpan(1));
                var fromPoint = railLine.Attribute("_fromPoint_ID")!.Value;
                var toPoint = railLine.Attribute("_toPoint_ID")!.Value;
                OhtRailLine tempLine = new(tempid, railLine.Attribute("_id")!.Value, _railPointList[fromPoint], _railPointList[toPoint], (int)railLine.Attribute("_speedLimit")!, (bool)railLine.Attribute("_isCurve")!);
                _railLineList.Add(railLine.Attribute("_id")!.Value, tempLine);
            }


            var ohtRailLineStations = doc.Element("Layout")?
                  .Element("Editor")?
                  .Elements("OhtRailLineStation");

            foreach (var railLinstStationPoint in ohtRailLineStations!)
            {
                string s = railLinstStationPoint.Attribute("Position")!.Value;

                if (!string.IsNullOrEmpty(s))
                {
                    var tempPositionArr = s.Split(',').Select(int.Parse).ToArray();

                    var tempid = uint.Parse(railLinstStationPoint.Attribute("_id")!.Value.AsSpan(1));
                    var lineId = railLinstStationPoint.Attribute("_lineID")!.Value;
                    OhtRailLineStation tempStation = new(tempid, railLinstStationPoint.Attribute("_id")!.Value, _railLineList[lineId], (int)railLinstStationPoint.Attribute("_distanceFromStart")!, tempPositionArr[0], tempPositionArr[1]);
                    _railLineStationList.Add(railLinstStationPoint.Attribute("_id")!.Value, tempStation);
                }
            }


            var Zcus = doc.Element("Layout")?
                                   .Element("Editor")?
                                   .Elements("ZCU");

            foreach (var zcu in Zcus!)
            {
                string stop = zcu.Attribute("_stopIDs")!.Value;
                string reset = zcu.Attribute("_resetIDs")!.Value;

                if (!string.IsNullOrEmpty(stop) && !string.IsNullOrEmpty(reset))
                {
                    var tempStopTarget = stop.Split(',').ToArray();
                    var tempResetTarget = stop.Split(',').ToArray();

                    Console.WriteLine($"{tempStopTarget[0]} ||| {tempResetTarget.ToString()}");

                    OhtRailPoint[] tempStopArr = tempStopTarget
                                                .Where(key => _railPointList.ContainsKey(key))
                                                .Select(key => _railPointList[key])
                                                .ToArray();

                    OhtRailPoint[] tempResetArr = tempResetTarget
                                            .Where(key => _railPointList.ContainsKey(key))
                                            .Select(key => _railPointList[key])
                                            .ToArray();
                    Zcu point = new((uint)int.Parse(zcu.Attribute("_id")!.Value), tempStopArr, tempResetArr,  zcu.Attribute("_name")!.Value);
                    _zcuList.Add(point.ID, point);
                }
            }
        }

        internal static Dictionary<string, OhtRailPoint> GetRailPointList()
        {
            return _railPointList;
        }
        internal static Dictionary<string, OhtRailLine> GetRailLineList()
        {
            return _railLineList;
        }
        internal static Dictionary<string, OhtRailLineStation> GetStationList()
        {
            return _railLineStationList;
        }
        internal static Dictionary<uint, Zcu> GetZcuList()
        {
            return _zcuList;
        }
    }
}