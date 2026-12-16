using Queueing;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace factory
{
    public class Drawing
    {
        public Drawing() { }

        internal void DrawingCreatePart(Part part, DataGridView createdParts, Label sourcepartId, Label sourceCreatedTime, Label sourceProcssingTime)
        {
            sourcepartId.Invoke(() => { sourcepartId.Text = part.GetId().ToString(); });
            sourceCreatedTime.Invoke(() => { sourceCreatedTime.Text = part.GetCreatedTime().ToString(); });
            sourceProcssingTime.Invoke(() => { sourceProcssingTime.Text = part.GetProcessingTime().ToString(); });

            createdParts.Invoke(() =>
            {
                createdParts.Rows.Add(part.GetId(), part.GetProcessingTime(), part.GetCreatedTime());
            });
        }
    }
}
