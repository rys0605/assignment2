using Queueing;
using Simulation.Engine;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace factory
{
    public enum NodeId
    {
        SINKNODE = 5,
        EQPCONVEYOR = 4,
        EQ = 3,
        SRCCONVEYOR = 2,
        SRC = 1

    }
    public partial class Form1 : Form
    {

        private SyncNode sink;
        private Conveyor eqpConveyor;
        private EquipmentNode eq;
        private Conveyor srcConveyor;
        private SourceNode src;
        private Drawing dr;
        
        public Form1()
        {
            InitializeComponent();
            SetUpListView();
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

            waitingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            waitingList.Rows.Clear();
            waitingList.Columns.Clear();
            waitingList.Columns.Add("ID", "ID");
            waitingList.Columns.Add("ProcessingTime", "ProcessingTime");
            waitingList.Columns.Add("CreateAt", "CreateAt");
            waitingList.Columns.Add("EqpArriveTime", "EqpArriveTime");

        }

        private async void startSim_Click(object sender, EventArgs e)
        {
            startSim.Enabled = false;

            var engine = new SimEngine();

            var itemCount = 30;
            sink = new SyncNode(id: (int)NodeId.SINKNODE, interval: 1,DoubleSpeed : 2 , name: "Sink", itemCount: itemCount);
            eqpConveyor = new Conveyor(id: (int)NodeId.EQPCONVEYOR, name: "eqpConveyor", length: 10, speed: 2);
            eq = new EquipmentNode(id: (int)NodeId.EQ, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
            srcConveyor = new Conveyor(id: (int)NodeId.SRCCONVEYOR, name: "srcConveyor", length: 10, speed: 1);
            src = new SourceNode(id: (int)NodeId.SRC, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");

            srcConveyor.Connect(start: src, end: eq);
            eqpConveyor.Connect(start: eq, end: sink);

            dr = new(form: this,
                        srcEqpConveyLength: srcConveyor.GetLength(),
                        srcEqpConveySpeed: srcConveyor.GetSpeed(),
                        eqpSinkConveyLength: eqpConveyor.GetLength(),
                        eqpSinkConveySpeed: eqpConveyor.GetSpeed(),
                        srcEqpWidth: srcConveyorBelt.Width,
                        eqpSinkWidth: 100);

            src.PartCreated += (part) => dr.AddCreatedQueue(part);
            eq.GoToWorkingQueue += (part) => dr.AddWorkginQueue(part);
            eq.GoToWaitingQueue += (part) => dr.AddWaitingQueue(part);

            sink.Tick += (time) => dr.DrawingTime(SinkTime, time);
            sink.Tick += (time) => dr.DrawingCreatedPart(createdParts, sourcePartId, sourceCreatedTime, sourceProcessingTime);

            //100채우면 뻗음 
            List<ProgressBar> progressBars = new() { progressBar1, progressBar2, progressBar3, progressBar4, progressBar5 };
            List<Label> eqpLabels = new() { eqpLabel1, eqpLabel2, eqpLabel3, eqpLabel4, eqpLabel5 };

            sink.Tick += (time) => dr.DrawingEquipemntWork(progressBars, eqpLabels, waitingList);
            sink.Tick += (_) => dr.ConveyorMoving();

            await Task.Run(() =>
            {
                engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor, sink }, Time.Infinity);
                engine.Run();
            });


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
