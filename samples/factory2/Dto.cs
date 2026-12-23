using Queueing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace factory2
{
    internal class Dto
    {
        internal record CreatedPartUi(Label PartId, Label CreatedTime, Label ProcessingTime, DataGridView CreatedPartsView, Label SrcEqpConveyor);

        internal record MovingBoxDto(Part Part, Label Box, int StartNode, int EndNode, int BeltXPosition, int Distance);

        
    }
}
