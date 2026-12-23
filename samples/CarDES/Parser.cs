using System.Data.SqlTypes;
using System.Diagnostics;
using System.Xml.Linq;

namespace CarSimulation
{
    internal static class Parser
    {
        internal static void ParsingData() {
            Debug.WriteLine($"Parsing Starts");
            XDocument doc = XDocument.Load("../../../src/oneway-rail-v4.xml");


            var ohtRailPoints = doc.Element("Layout")?
                   .Element("Editor")?
                   .Elements("OhtRailPoint");

            foreach (var railPoint in ohtRailPoints!) {
                Console.WriteLine($"ID : {railPoint.Attribute("_id")}");
            }
        }
    }
}
