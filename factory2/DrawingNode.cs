using Queueing;
using Simulation.Engine;
using static factory2.Dto;
using static factory2.FactoryForm;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ProgressBar = System.Windows.Forms.ProgressBar;

namespace factory2
{
    internal class DrawingNode : SimNode
    {
        private readonly Dictionary<long, Part> _createdPartList = new();
        private readonly Dictionary<long, MovingBoxDto> _srcEqpConveyor = new();
        private readonly Queue<Part> _waitingList = new();

        private SortedSet<int> _availableTickets = new SortedSet<int> { 1, 2, 3, 4, 5 };
        private readonly Dictionary<int, Part> _workingList = new();
        private readonly Form _mainForm;
        private readonly int _srcEqpMoveDistance;

        public DrawingNode(uint id, Form form, string name = "") : base(id, name)
        {
            _mainForm = form;

        }

        internal void AddCreatedPartList(Part part)
        {
            _createdPartList.Add(part.GetId(), part);
        }

        internal void MovingConveyor(Time time)
        {
            foreach (var (id, dto) in _srcEqpConveyor)
            {
                if (dto.Part.GetCreatedTime() == time) continue;
                _mainForm.Invoke(() =>
                {

                    dto.Box.Left += dto.Distance;
                    if (dto.Box.Left >= dto.BeltXPosition)
                    {
                        _mainForm.Controls.Remove(dto.Box);
                        dto.Box.Dispose();
                        _srcEqpConveyor.Remove(dto.Part.GetId());
                    }

                });
            }
        }

        internal void AddWorkingList(Part part)
        {
            var ticket = _availableTickets.Min;
            _workingList.Add(ticket, part);
            _availableTickets.Remove(ticket);
        }

        internal void AddWaitingList(Part part)
        {
            _waitingList.Enqueue(part);
        }

        internal void WorkingDone(Part part)
        {

        }

        internal void PutPartOnConveyor(CreatedPartUi uiSet, int srcEqpDuration, double syncInterval, Label belt)
        {
            foreach (var (partId, part) in _createdPartList)
            {

                _mainForm.Invoke(() =>
                {
                    uiSet.PartId.Text = part.GetId().ToString();
                    uiSet.CreatedTime.Text = part.GetCreatedTime().ToString();
                    uiSet.ProcessingTime.Text = part.GetProcessingTime().ToString();

                    uiSet.CreatedPartsView.Rows.Add(part.GetId(), part.GetCreatedTime(), part.GetProcessingTime());

                    Label box = new Label();
                    box.Size = new Size(25, 25);
                    var targetX = 172;
                    var targetY = 122;
                    box.Location = new Point(targetX - (box.Width / 2), targetY - (box.Height / 2));
                    box.BackColor = Color.Honeydew;
                    box.BorderStyle = BorderStyle.FixedSingle;
                    box.Text = part.GetId().ToString();
                    box.TextAlign = ContentAlignment.MiddleCenter;

                    box.AutoSize = false;

                    _mainForm.Controls.Add(box);
                    box.Refresh();
                    box.BringToFront();

                    var MovingDto = new MovingBoxDto(part, box, (int)NodeId.SRC, (int)NodeId.EQ, belt.Left + belt.Width, (int)((belt.Width / srcEqpDuration) * syncInterval));
                    _srcEqpConveyor.Add((int)partId, MovingDto);
                });
                _createdPartList.Remove(partId);
            }
        }

        internal void DrawingWaitingList(DataGridView waitingList)
        {
            while (_waitingList.Count > 0)
            {
                var part = _waitingList.Dequeue();
                _mainForm.Invoke(() =>
                {
                    waitingList.Rows.Add(part.GetId(), part.GetCreatedTime(), part.GetProcessingTime(), part.EquipmentArrviedTime);
                });
            }

        }

        internal void DrawingWorkingList(List<ProgressBar> progressBars, List<Label> eqpLabels, Time currentTIme)
        {
            foreach (var (ticket, part) in _workingList)
            {

                _mainForm.Invoke(() => {
                    var bar = progressBars[ticket - 1];
                    var label = eqpLabels[ticket - 1];

                    int current = (int)(currentTIme - part.EquipmentArrviedTime);
                    int total = (int)part.GetProcessingTime();
                    int percent = (total > 0) ? (int)((double)current / total * 100) : 0;

                    label.Text = $"{part.GetId()}  | {current} / {total}";
                    bar.Value = Math.Clamp(percent, 0, 100);

                });
            }
        }
    }
}
