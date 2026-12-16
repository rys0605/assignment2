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

        internal void DrawingCreatePart(Part part, DataGridView createdParts, Label sourcepartId, Label sourceCreatedTime, Label sourceProcssingTime, Form1 form1)
        {
            sourcepartId.Invoke(() => { sourcepartId.Text = part.GetId().ToString(); });
            sourceCreatedTime.Invoke(() => { sourceCreatedTime.Text = part.GetCreatedTime().ToString(); });
            sourceProcssingTime.Invoke(() => { sourceProcssingTime.Text = part.GetProcessingTime().ToString(); });

            createdParts.Invoke(() =>
            {
                createdParts.Rows.Add(part.GetId(), part.GetProcessingTime(), part.GetCreatedTime());
            });

            form1.Invoke(() =>
            {
                Panel box = new Panel();
                box.Size = new Size(25, 25);
                var targetX = 172;
                var targetY = 122;
                box.Location = new Point(targetX - (box.Width / 2), targetY - (box.Height / 2));
                box.BackColor = Color.LightBlue;
                box.BorderStyle = BorderStyle.FixedSingle;

                Label lbl = new Label();
                lbl.Text = part.GetId().ToString();
                lbl.AutoSize = false;
                lbl.Dock = DockStyle.Fill;
                lbl.TextAlign = ContentAlignment.MiddleCenter;

                box.Controls.Add(lbl);
                form1.Controls.Add(box);
                box.BringToFront();
            });

        }
    }
}
