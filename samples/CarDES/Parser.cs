using CarDES.Models;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace CarDES
{
    public record OhtLineInfo(Dictionary<string, OhtRailPoint> RailPointList, Dictionary<string, OhtRailLine> RailLineList, Dictionary<string, OhtRailLineStation> RailStationList, Dictionary<uint, Zcu> ZcuList);

    public static class Parser
    {
        private static XDocument? doc;

        public static OhtLineInfo ParsingData()
        {
            Dictionary<string, OhtRailPoint> RailPointList = new();
            Dictionary<string, OhtRailLine> RailLineList = new();
            Dictionary<string, OhtRailLineStation> RailLineStationList = new();
            Dictionary<uint, Zcu> ZcuList = new();

            Debug.WriteLine($"Parsing Starts");

            doc = XDocument.Load("C:/projects/assignment2/samples/xmlSource/oneway-rail-v4.xml");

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
                    RailPointList.Add(railPoint.Attribute("_id")!.Value, point);
                }
            }

            var OhtRailLines = doc.Element("Layout")?
                  .Element("Editor")?
                  .Elements("OhtRailLine");
            foreach (var railLine in OhtRailLines!)
            {
                var tempid = uint.Parse(railLine.Attribute("_id")!.Value.AsSpan(1));
                var fromPoint = RailPointList[railLine.Attribute("_fromPoint_ID")!.Value];
                var toPoint = RailPointList[railLine.Attribute("_toPoint_ID")!.Value];

                double dx = toPoint.GetXPosition() - fromPoint.GetXPosition();
                double dy = toPoint.GetYPosition() - fromPoint.GetYPosition();
                int length = (int)Math.Sqrt(dx * dx + dy * dy);

                OhtRailLine tempLine = new(tempid, railLine.Attribute("_id")!.Value, fromPoint, toPoint, length, (int)railLine.Attribute("_speedLimit")!, (bool)railLine.Attribute("_isCurve")!);
                RailLineList.Add(railLine.Attribute("_id")!.Value, tempLine);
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
                    OhtRailLineStation tempStation = new(tempid, railLinstStationPoint.Attribute("_id")!.Value, RailLineList[lineId], (int)railLinstStationPoint.Attribute("_distanceFromStart")!, tempPositionArr[0], tempPositionArr[1]);
                    RailLineStationList.Add(railLinstStationPoint.Attribute("_id")!.Value, tempStation);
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

                    OhtRailPoint[] tempStopArr = tempStopTarget
                                                .Where(key => RailPointList.ContainsKey(key))
                                                .Select(key => RailPointList[key])
                                                .ToArray();

                    OhtRailPoint[] tempResetArr = tempResetTarget
                                            .Where(key => RailPointList.ContainsKey(key))
                                            .Select(key => RailPointList[key])
                                            .ToArray();
                    Zcu point = new((uint)int.Parse(zcu.Attribute("_id")!.Value), tempStopArr, tempResetArr, zcu.Attribute("_name")!.Value);
                    ZcuList.Add(point.ID, point);
                }
            }

            ConnectLineNode(RailLineList);

            OhtLineInfo lineInfo = new(RailPointList, RailLineList, RailLineStationList, ZcuList);
            return lineInfo;
        }

        private static void ConnectLineNode(Dictionary<string, OhtRailLine> railLineList)
        {
            foreach (var (fullId, currentLine) in railLineList)
            {
                List<OhtRailLine> previousLines = railLineList.Values
                                                            .Where(line => line.GetToPoint().GetFullId() == currentLine.GetFromPoint().GetFullId())
                                                            .ToList();



                List<OhtRailLine> nextLines = railLineList.Values
                                                .Where(line => line.GetFromPoint() == currentLine.GetToPoint())
                                                .ToList();

                currentLine.SetPreviousLines(previousLines);
                currentLine.SetNextLines(nextLines);
            }
        }
    }
}