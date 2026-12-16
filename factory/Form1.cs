using Queueing;
using Simulation.Engine;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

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

        private async void startSim_Click(object sender, EventArgs e)
        {
            startSim.Enabled = false;
            dr = new(this);

            var engine = new SimEngine();

            var itemCount = 30;
            sink = new SinkNode(id: 5, interval: 1, name: "Sink", itemCount: itemCount);
            eqpConveyor = new Conveyor(id: 4, name: "eqpConveyor", length: 10, speed: 2);
            eq = new EquipmentNode(id: 3, name: "Equipment", eqpConveyor: eqpConveyor, workingSize: 5);
            srcConveyor = new Conveyor(id: 2, name: "srcConveyor", length: 10, speed: 1);
            src = new SourceNode(id: 1, interval: 2.0, itemCount: itemCount, srcConveyor: srcConveyor, name: "Source");

            srcConveyor.Connect(start: src, end: eq);
            eqpConveyor.Connect(start: eq, end: sink);


            src.partCreated += (part) => dr.DrawingCreatePart(part, createdParts, sourcePartId, sourceCreatedTime, sourceProcessingTime, this);

            await Task.Run(() =>
            {
                engine.ReadyEngine(new SimNode[] { src, srcConveyor, eq, eqpConveyor, sink }, Time.Infinity);
                engine.Run();
            });
            
           
        }
    }
}
