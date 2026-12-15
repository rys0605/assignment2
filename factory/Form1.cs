using Queueing;
using Simulation.Engine;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace factory
{
    public partial class Form1 : Form
    {

        private int itemCount = 10;
        private SinkNode sink;
        private Conveyor eqpConveyor;
        private EquipmentNode eq;
        private Conveyor srcConveyor;
        private SourceNode src;
        private Drawing dr;
        private int _secondsElapsed = 0;

        private List<MovingBoxDto> srcConveyorPartList = new();
        public Form1()
        {
            InitializeComponent();
            SetUpListView();
        }

        private System.Windows.Forms.Timer _timer1;
        private void StartTimer()
        {
            //중복 재생 방지를 위한 작업
            startSim.Enabled = false;


            //Simulation 미리 돌려놓기

            var engine = new SimEngine();


            sink = new SinkNode(id: 5, interval: 1, name: "Sink", itemCount: itemCount);
            eqpConveyor = new Conveyor(id: 4, name: "eqpConveyor", length: 16, speed: 2);
            eq = new EquipmentNode(id: 3, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
            srcConveyor = new Conveyor(id: 2, name: "srcConveyor", length: 7, speed: 2);
            src = new SourceNode(id: 1, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");

            srcConveyor.Connect(start: src, end: eq);
            eqpConveyor.Connect(start: eq, end: sink);

            sink.InitializeDrawing += InitializeDrawing;

            engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor, sink }, Time.Infinity);
            engine.Run();

            //Event 구독
            dr.SendPart += SendPart;
            dr.PutConveyor += PutConveyer;

            _timer1 = new System.Windows.Forms.Timer();
            _timer1.Interval = 1000;
            _timer1.Tick += timer1_Tick;
            _timer1.Start();
        }

        private void PutConveyer(Part part)
        {
            Debug.WriteLine($"put Object to Line  : {part.GetId()}");
            Label box = new Label();
            box.AutoSize = false;
            box.Size = new Size(25, 25);
            box.Location = new Point(172, 112);
            box.BackColor = Color.FromArgb(255, 254, 176);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Text = part.GetId().ToString();
            box.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(box);
            box.BringToFront();
            box.Refresh();

            Debug.WriteLine($"Added part to ConveyorPartList : {part.GetId()}");
            MovingBoxDto dto = new MovingBoxDto(part, box, srcConveyor.GetStartNodeName(), srcConveyor.GetEndNodeName(), dr.CalcDistance(srcConveyor.GetLength(), srcConveyor.GetSpeed(), srcConveyorBelt.Width));
            srcConveyorPartList.Add(dto);

        }

        private void SetUpListView()
        {
            createdParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            createdParts.Rows.Clear();
            createdParts.Columns.Clear();
            createdParts.Columns.Add("ID", "ID");
            createdParts.Columns.Add("ProcessingTime", "ProcessingTime");
            createdParts.Columns.Add("CreateAt", "CreateAt");

            createdParts.Columns["ID"].FillWeight = 20;
            createdParts.Columns["ProcessingTime"].FillWeight = 40;
            createdParts.Columns["CreateAt"].FillWeight = 40;

        }

        private void startSim_Click(object sender, EventArgs e)
        {
            StartTimer();
        }

        private void InitializeDrawing(List<Part> list)
        {
            dr = new(list);
        }

        private void SendPart(Part part)
        {
            sourceCreatedTime.Text = part.GetCreatedTime().ToString();
            sourcePartId.Text = part.GetId().ToString();
            sourceProcessingTime.Text = part.GetProcessingTime().ToString();

            createdParts.Rows.Add(part.GetId(), part.GetProcessingTime(), part.GetCreatedTime());
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            _secondsElapsed++;
            currentTime.Text = _secondsElapsed.ToString() + " seconds";

            dr.DrawingCreatedList(_secondsElapsed);
            dr.PutPartToConveyorBelt(_secondsElapsed);
            MovingOnConveyor(srcConveyorPartList, _secondsElapsed);
        }

        private static void MovingOnConveyor(List<MovingBoxDto> ConveyorPartList, int seconds)
        {
            if (ConveyorPartList.Count == 0) return;
            foreach (var dto in ConveyorPartList)
            {
                var part = dto.part;
                Debug.WriteLine($"[Seconds : {seconds}]  Moving Part Information : PartId :{part.GetId()}  Eqp ArriveTime : {part.EquipmentArrviedTime}");

                if (part.GetCreatedTime() == seconds) continue;
                if (part.EquipmentArrviedTime < seconds) continue;
                var label = dto.label;
                label.Left += dto.distance;
            }
        }
    }
}
