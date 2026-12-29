using CarDES;
using CarDES.Models;
using System.Drawing.Drawing2D;
namespace CarSimulation
{
    public partial class Form1 : Form
    {

        private readonly Dictionary<string, OhtRailPoint> _railPointList;
        private readonly Dictionary<string, OhtRailLine> _railLineList;
        private readonly Dictionary<string, OhtRailLineStation> _railLineStationList;
        private readonly Dictionary<uint, Zcu> _zcuList;


        private float WorkspaceSizeMm = 43000f;  // 100 meters
        public Form1()
        {
            InitializeComponent();

            DoubleBuffered = true;

            var lineInfo = Parser.ParsingData();

            _railPointList = lineInfo.RailPointList;
            _railLineList = lineInfo.RailLineList;
            _railLineStationList = lineInfo.RailStationList;
            _zcuList = lineInfo.ZcuList;
        }

        private void parsingXml_Click(object sender, EventArgs eea)
        {

        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            if (width <= 0 || height <= 0 || _railPointList == null || _railPointList.Count == 0) return;

            List<PointF> pointsMm = new List<PointF>();


            Graphics g = e.Graphics;
            g.Clear(Color.White);

            g.SmoothingMode = SmoothingMode.AntiAlias;


            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float padding = 80f;
            float scale = Math.Min((width - padding * 2) / WorkspaceSizeMm,
                   (height - padding * 2) / WorkspaceSizeMm);


            g.TranslateTransform(padding, padding);
            g.ScaleTransform(scale, scale);

            if (_railLineList != null)
            {
                float fontSize = 10f / scale;

                using (Pen linePen = new Pen(Color.Black, 3f / scale))
                using (Font textFont = new Font("맑은 고딕", fontSize, FontStyle.Regular))
                using (Brush textBrush = new SolidBrush(Color.Gray))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;

                    foreach (var line in _railLineList)
                    {
                        if (_railPointList.TryGetValue(line.Value.GetFromPoint().GetFullId(), out var fromPt) &&
                            _railPointList.TryGetValue(line.Value.GetToPoint().GetFullId(), out var toPt))
                        {
                            float x1 = fromPt.GetXPosition();
                            float y1 = fromPt.GetYPosition();
                            float x2 = toPt.GetXPosition();
                            float y2 = toPt.GetYPosition();


                            g.DrawLine(linePen, x1, y1, x2, y2);

         
                            float midX = (x1 + x2) / 2f;
                            float midY = (y1 + y2) / 2f;

                            string labelText = line.Key;
                            g.DrawString(labelText, textFont, textBrush, midX, midY, sf);
                        }
                    }
                }
            }


            foreach (var point in _railPointList)
            {
                pointsMm.Add(new PointF(point.Value.GetXPosition(), point.Value.GetYPosition()));
            }

            float dotDiameterMm = 5f / scale;
            float radiusMm = dotDiameterMm / 5f;

            foreach (var pt in pointsMm)
            {
                g.FillEllipse(Brushes.Pink,
                    pt.X - radiusMm,
                    pt.Y - radiusMm,
                    dotDiameterMm,
                    dotDiameterMm);
            }
            pointsMm.Clear();

            foreach (var station in _railLineStationList) {

                pointsMm.Add(new PointF(station.Value.GetXPosition(), station.Value.GetYPosition()));
            }

            dotDiameterMm = 5.5f / scale;
            radiusMm = dotDiameterMm / 5.5f;
            foreach (var pt in pointsMm)
            {
                g.FillEllipse(Brushes.Blue,
                    pt.X - radiusMm,
                    pt.Y - radiusMm,
                    dotDiameterMm,
                    dotDiameterMm);
            }

            List<PointF> resetMm = new List<PointF>();
            List<PointF> stopMm = new List<PointF>();

            foreach (var zcu in _zcuList)
            {
                foreach(var stopPoint in zcu.Value.GetStopIds()) {
                    stopMm.Add(new PointF(stopPoint.GetXPosition(), stopPoint.GetYPosition()));
                }
                foreach (var resetPoint in zcu.Value.GetResetIds()) {
                    resetMm.Add(new PointF(resetPoint.GetXPosition(), resetPoint.GetYPosition()));
                }
            }

            foreach (var pt in stopMm)
            {
                g.FillEllipse(Brushes.Red,
                    pt.X - radiusMm,
                    pt.Y - radiusMm,
                    dotDiameterMm,
                    dotDiameterMm);
            }

            foreach (var pt in resetMm)
            {
                g.FillEllipse(Brushes.Green,
                    pt.X - radiusMm,
                    pt.Y - radiusMm,
                    dotDiameterMm,
                    dotDiameterMm);
            }
        }
    }
}
