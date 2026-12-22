using Queueing;
using Simulation.Engine;
using System.Diagnostics;
using static factory2.Dto;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using ProgressBar = System.Windows.Forms.ProgressBar;



namespace factory2
{
    public partial class FactoryForm : Form
    {
        public enum NodeId
        {
            DRAWINGNODE = 6,
            SYNCNODE = 5,
            EQPCONVEYOR = 4,
            EQ = 3,
            SRCCONVEYOR = 2,
            SRC = 1

        }

        private readonly SyncNode sync;
        private readonly Conveyor eqpConveyor;
        private readonly EquipmentNode eq;
        private readonly Conveyor srcConveyor;
        private readonly SourceNode src;
        private readonly DrawingNode dr;
        private readonly System.Windows.Forms.Timer _timer = new();
        private double _doubleSpeed = 1;
        private int totalSec;
        private int tickSec = 1000;
        private List<ProgressBar> _progressBars;
        private List<Label> _eqpLabels;
        private CreatedPartUi _createdParts;
        public FactoryForm()
        {
            InitializeComponent();
            InitializeView();

            _progressBars = new() { progressBar1, progressBar2, progressBar3, progressBar4, progressBar5 };
            _eqpLabels = new() { eqpLabel1, eqpLabel2, eqpLabel3, eqpLabel4, eqpLabel5 };
            _createdParts = new CreatedPartUi(sourcePartId, sourceCreatedTime, sourceProcessingTime, createdParts, srcConveyorBelt);

            var itemCount = 30;
            sync = new SyncNode(id: (int)NodeId.SYNCNODE, DoubleSpeed: _doubleSpeed, interval: 1, name: "Sink", itemCount: itemCount);
            eqpConveyor = new Conveyor(id: (int)NodeId.EQPCONVEYOR, name: "eqpConveyor", length: 20, speed: 1);
            eq = new EquipmentNode(id: (int)NodeId.EQ, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
            srcConveyor = new Conveyor(id: (int)NodeId.SRCCONVEYOR, name: "srcConveyor", length: 10, speed: 1);
            src = new SourceNode(id: (int)NodeId.SRC, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");
            dr = new DrawingNode(id: (int)NodeId.DRAWINGNODE, this, name: "Drawing");

            srcConveyor.Connect(start: src, end: eq);
            eqpConveyor.Connect(start: eq, end: sync);

            _timer.Interval = tickSec;
            _timer.Tick += Timer_Tick;
        }

        private void InitializeView()
        {
            createdParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            createdParts.Rows.Clear();
            createdParts.Columns.Clear();
            createdParts.Columns.Add("ID", "ID");
            createdParts.Columns.Add("CreateAt", "CreateAt");
            createdParts.Columns.Add("ProcessingTime", "ProcessingTime");


            createdParts.Columns["ID"].FillWeight = 20;
            createdParts.Columns["CreateAt"].FillWeight = 40;
            createdParts.Columns["ProcessingTime"].FillWeight = 40;


            trackBar.Maximum = 8;
            trackBar.Minimum = 1;
            trackBar.Value = 4;

            speedlbl.Text = "Speed : 1";

            waitingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            waitingList.Rows.Clear();
            waitingList.Columns.Clear();
            waitingList.Columns.Add("ID", "ID");
            waitingList.Columns.Add("CreateAt", "CreateAt");
            waitingList.Columns.Add("ProcessingTime", "ProcessingTime");
            waitingList.Columns.Add("EqpArrivedTime", "EqpArrivedTime");

            waitingList.Columns["ID"].FillWeight = 10;
            waitingList.Columns["CreateAt"].FillWeight = 30;
            waitingList.Columns["ProcessingTime"].FillWeight = 30;
            waitingList.Columns["EqpArrivedTime"].FillWeight = 30;




            syncList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            syncList.Rows.Clear();
            syncList.Columns.Clear();
            syncList.Columns.Add("ID", "ID");
            syncList.Columns.Add("CreateAt", "CreateAt");
            syncList.Columns.Add("ProcessingTime", "ProcessingTime");
            syncList.Columns.Add("EqpArrivedTime", "EqpArrivedTime");
            syncList.Columns.Add("syncArrivedTime", "syncArrivedTime");

            syncList.Columns["ID"].FillWeight = 10;
            syncList.Columns["CreateAt"].FillWeight = 23;
            syncList.Columns["ProcessingTime"].FillWeight = 23;
            syncList.Columns["EqpArrivedTime"].FillWeight = 23;
            syncList.Columns["syncArrivedTime"].FillWeight = 23;

        }

        private async void startSim_Click(object sender, EventArgs e)
        {
            _timer.Start();
            startSim.Enabled = false;

            var engine = new SimEngine();

            src.PartCreated += (part) => dr.AddCreatedPartList(part);
            eq.GoToWorkingQueue += (part) => dr.AddWorkingList(part);
            eq.GoToWaitingQueue += (part) => dr.AddWaitingList(part);
            eq.WorkingDone += (donePart) => dr.AddDoneList(donePart);
            eq.PopWaitedList += (waitedPart) => dr.AddPopWaitedList(waitedPart);
            sync.PartArrived += (part) => dr.AddSyncArrivedList(part);

            await Task.Run(() =>
            {
                engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor, sync, dr }, Simulation.Engine.Time.Infinity);
                engine.Run();
            });
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {
            _doubleSpeed = 1 + (trackBar.Value - 4) * 0.25;
            speedlbl.Text = $"Speed : {_doubleSpeed.ToString()} X";
            sync.DoubleSpeed = _doubleSpeed;
            sync.TickIntervalSec = (double)sync.GetInterval() / _doubleSpeed;

            tickSec = (int)(((double)sync.GetInterval() / _doubleSpeed) * 1000);
            Debug.WriteLine($"the vlaue of ticksec  {tickSec}");
            _timer.Interval = tickSec;

        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            totalSec += tickSec;
            timelbl.Text = $"{(double)(totalSec / 1000)}ms";

            simTimelbl.Text = $"{sync.GetCurrentTime()}";

            Simulation.Engine.Time currentSimTime = sync.GetCurrentTime();
            dr.PutPartOnConveyor(_createdParts, srcConveyor.GetLength() / srcConveyor.GetSpeed(), sync.GetInterval(), srcConveyorBelt);
            dr.MovingConveyor(currentSimTime);
            dr.DrawingWaitingList(waitingList);
            dr.DrawingWorkingList(_progressBars, _eqpLabels, currentSimTime);
            dr.DrawingPopWaitingList(waitingList);
            dr.DrawingWorkingDone(_progressBars, _eqpLabels, currentSimTime, eqpConveyor.GetLength() / eqpConveyor.GetSpeed(), sync.GetInterval(), eqpConveyorBelt);
            dr.DrawingSyncList(syncList);
        }
    }
}
