using CarDES.Models;
using System.Diagnostics;
using System.Xml.Linq;

namespace CarSimulation
{
    internal static class Parser
    {
        private static readonly Dictionary<string, OhtRailPoint> _railPointList = new();
        private static readonly Dictionary<string, OhtRailLine> _railLineList = new();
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
                OhtRailLine tempLine = new(tempid, railLine.Attribute("_id")!.Value, railLine.Attribute("_fromPoint_ID")!.Value, railLine.Attribute("_toPoint_ID")!.Value, (int)railLine.Attribute("_speedLimit")!, (bool)railLine.Attribute("_isCurve")!);
                _railLineList.Add(railLine.Attribute("_id")!.Value, tempLine);
            }

        }

        internal static Dictionary<string, OhtRailPoint> GetRailPointList() {
            return _railPointList;
        }

        internal static Dictionary<string, OhtRailLine> GetRailLineList()
        {
            return _railLineList;
        }
    }
}