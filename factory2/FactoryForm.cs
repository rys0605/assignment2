using Queueing;
using Simulation.Engine;
using static factory2.Dto;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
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
        private double _doubleSpeed = 1;
        public FactoryForm()
        {
            InitializeComponent();
            InitializeView();
           

            var itemCount = 30;
            sync = new SyncNode(id: (int)NodeId.SYNCNODE, DoubleSpeed: _doubleSpeed, interval: 1, name: "Sink", itemCount: itemCount);
            eqpConveyor = new Conveyor(id: (int)NodeId.EQPCONVEYOR, name: "eqpConveyor", length: 20, speed: 1);
            eq = new EquipmentNode(id: (int)NodeId.EQ, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
            srcConveyor = new Conveyor(id: (int)NodeId.SRCCONVEYOR, name: "srcConveyor", length: 10, speed: 1);
            src = new SourceNode(id: (int)NodeId.SRC, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");
            dr = new DrawingNode(id: (int)NodeId.DRAWINGNODE, this, name: "Drawing");

            srcConveyor.Connect(start: src, end: eq);
            eqpConveyor.Connect(start: eq, end: sync);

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
            startSim.Enabled = false;

            List<ProgressBar> progressBars = new() { progressBar1, progressBar2, progressBar3, progressBar4, progressBar5 };
            List<Label> eqpLabels = new() { eqpLabel1, eqpLabel2, eqpLabel3, eqpLabel4, eqpLabel5 };

            var engine = new SimEngine();

            var createdPart = new CreatedPartUi(sourcePartId, sourceCreatedTime, sourceProcessingTime, createdParts, srcConveyorBelt);
            src.PartCreated += (part) => dr.AddCreatedPartList(part);
            eq.GoToWorkingQueue += (part) => dr.AddWorkingList(part);
            eq.GoToWaitingQueue += (part) => dr.AddWaitingList(part);
            eq.WorkingDone += (donePart) => dr.AddDoneList(donePart);
            eq.PopWaitedList += (waitedPart) => dr.AddPopWaitedList(waitedPart);
            sync.PartArrived += (part) => dr.AddSyncArrivedList(part);

            sync.Tick += (time) =>
            {
                timelbl.Invoke(() => { timelbl.Text = time.ToString(); });
                dr.PutPartOnConveyor(createdPart, srcConveyor.GetLength() / srcConveyor.GetSpeed(), sync.GetInterval(), srcConveyorBelt);
                dr.MovingConveyor(time);
                dr.DrawingWaitingList(waitingList);
                dr.DrawingWorkingList(progressBars, eqpLabels, time);
                dr.DrawingPopWaitingList(waitingList);
                dr.DrawingWorkingDone(progressBars, eqpLabels, time, eqpConveyor.GetLength()/ eqpConveyor.GetSpeed(), sync.GetInterval(), eqpConveyorBelt);
                dr.DrawingSyncList(syncList);
                
            };

            await Task.Run(() =>
            {
                engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor, sync, dr }, Time.Infinity);
                engine.Run();
            });
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {
            _doubleSpeed = 1 + (trackBar.Value - 4) * 0.25;
            speedlbl.Text = $"Speed : {_doubleSpeed.ToString()} X";
            sync.DoubleSpeed = _doubleSpeed;
            sync.TickIntervalSec = (double)sync.GetInterval() / _doubleSpeed;
        }

    }
}
