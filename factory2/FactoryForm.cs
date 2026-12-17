using Queueing;
using Simulation.Engine;
using static System.Windows.Forms.LinkLabel;

namespace factory2
{
    public partial class FactoryForm : Form
    {
        public enum NodeId
        {
            DRAWINGNODE = 6,
            SINKNODE = 5,
            EQPCONVEYOR = 4,
            EQ = 3,
            SRCCONVEYOR = 2,
            SRC = 1

        }

        private SyncNode sink;
        private Conveyor eqpConveyor;
        private EquipmentNode eq;
        private Conveyor srcConveyor;
        private SourceNode src;
        private DrawingNode dr;
        public FactoryForm()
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

            //waitingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //waitingList.Rows.Clear();
            //waitingList.Columns.Clear();
            //waitingList.Columns.Add("ID", "ID");
            //waitingList.Columns.Add("ProcessingTime", "ProcessingTime");
            //waitingList.Columns.Add("CreateAt", "CreateAt");
            //waitingList.Columns.Add("EqpArriveTime", "EqpArriveTime");

        }

        private async void startSim_Click(object sender, EventArgs e)
        {
            startSim.Enabled = false;

            var engine = new SimEngine();

            var itemCount = 30;
            sink = new SyncNode(id: (int)NodeId.SINKNODE, doubleSpeed: 2, interval: 1, name: "Sink", itemCount: itemCount);
            eqpConveyor = new Conveyor(id: (int)NodeId.EQPCONVEYOR, name: "eqpConveyor", length: 10, speed: 2);
            eq = new EquipmentNode(id: (int)NodeId.EQ, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
            srcConveyor = new Conveyor(id: (int)NodeId.SRCCONVEYOR, name: "srcConveyor", length: 10, speed: 1);
            src = new SourceNode(id: (int)NodeId.SRC, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");
            dr = new DrawingNode(id: (int)NodeId.DRAWINGNODE, name: "Drawing");

            srcConveyor.Connect(start: src, end: eq);
            eqpConveyor.Connect(start: eq, end: sink);

            await Task.Run(() =>
            {
                engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor, sink }, Time.Infinity);
                engine.Run();
            });

        }
    }
}
