using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CarSimulation
{
    internal class Parser
    {
        internal void ParsingData() {
            XDocument doc = XDocument.Load("../../../src/oneway-rail-v4.xml");

            var ohtRailPoints = doc.Descendants("ohtRailPoint").Select(b => new
            {
                Id = (string)b.Attribute("_id"),
                Position = (string)b.Element("_Position"),
                ZcuListID = (string)b.Element("_ZcuList_ID")
            });

            foreach (var railPoint in ohtRailPoints) {
                Debug.WriteLine($"ID : {railPoint.Id}  : Position {railPoint.Position}  zcuListId : {railPoint.ZcuListID}");
            }
        }
       

    }
}
