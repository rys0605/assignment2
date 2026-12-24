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


        private float WorkspaceSizeMm = 40000f;  // 100 meters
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
                using (Pen linePen = new Pen(Color.DimGray, 2.5f / scale))
                {
                    foreach (var line in _railLineList)
                    {
            
                        if (_railPointList.TryGetValue(line.Value.GetFromPoint().GetFullId(), out var fromPt) &&
                            _railPointList.TryGetValue(line.Value.GetToPoint().GetFullId(), out var toPt))
                        {

                            g.DrawLine(linePen, fromPt.XPosition, fromPt.YPosition, toPt.XPosition, toPt.YPosition);
                        }
                    }
                }
            }

            foreach (var point in _railPointList)
            {
                pointsMm.Add(new PointF(point.Value.XPosition, point.Value.YPosition));
            }

            float dotDiameterMm = 2f / scale;
            float radiusMm = dotDiameterMm / 2f;

            foreach (var pt in pointsMm)
            {
                g.FillEllipse(Brushes.Pink,
                    pt.X - radiusMm,
                    pt.Y - radiusMm,
                    dotDiameterMm,
                    dotDiameterMm);
            }

        }
    }
}
