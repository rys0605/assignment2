using Queueing;
using Simulation.Engine;
using static factory2.Dto;
using static factory2.FactoryForm;
using ProgressBar = System.Windows.Forms.ProgressBar;

namespace factory2
{
    internal class DrawingNode : SimNode
    {
        private readonly Dictionary<long, Part> _createdPartList = new();
        private readonly Dictionary<long, MovingBoxDto> _srcEqpConveyor = new();
        private readonly Queue<Part> _waitingList = new();
        private SortedSet<int> _availableTickets = new SortedSet<int> { 1, 2, 3, 4, 5 };
        private readonly Dictionary<long, (int, Part)> _workingList = new();
        private readonly Dictionary<long, Part> _workingDoneList = new();
        private readonly Queue<Part> _popWaitedList = new();
        private readonly Form _mainForm;

        public DrawingNode(uint id, Form form, string name = "") : base(id, name)
        {
            _mainForm = form;

        }

        internal void AddCreatedPartList(Part part)
        {
            _createdPartList.Add(part.GetId(), part);
        }

        internal void AddWorkingList(Part part)
        {
            var ticket = _availableTickets.Min;
            _workingList.Add(part.GetId(), (ticket, part));
            _availableTickets.Remove(ticket);
        }

        internal void AddWaitingList(Part part)
        {
            _waitingList.Enqueue(part);
        }

        internal void AddDoneList(Part donePart)
        {
            _workingDoneList.Add(donePart.GetId(), donePart);
        }

        internal void AddPopWaitedList(Part waitedPart)
        {
            _popWaitedList.Enqueue(waitedPart);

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

        internal void DrawingWorkingList(List<ProgressBar> progressBars, List<Label> eqpLabels, Time currentTime)
        {
            foreach (var (partId, (ticket, part)) in _workingList)
            {
                int current = (int)(currentTime - (int)part.EquipmentWorkStartTime);
                int total = (int)part.GetProcessingTime();
                int percent = (total > 0) ? (int)((double)current / total * 100) : 0;

                _mainForm.Invoke(() =>
                {
                    var bar = progressBars[ticket - 1];
                    var label = eqpLabels[ticket - 1];
                    label.Text = $"{part.GetId()}  | {current} / {total}";
                    bar.Value = Math.Clamp(percent, 0, 100);
                });
            }
        }

        internal void DrawingWorkingDone(List<ProgressBar> progressBars, List<Label> eqpLabels, Time currentTime)
        {
            foreach (var (id, part) in _workingDoneList)
            {
                var (ticket, dontPart) = _workingList[id];
                _workingList.Remove(id);
                _availableTickets.Add(ticket);

                if (_popWaitedList.Count > 0) {
                    var waitedPart = _popWaitedList.Dequeue();
                    AddWorkingList(waitedPart);
                }

                _mainForm.Invoke(() =>
                {
                    var bar = progressBars[ticket - 1];
                    var label = eqpLabels[ticket - 1];
                    label.Text = "";
                    bar.Value = 0;

                });

                _workingDoneList.Remove(id);
            }

        }

        internal void DrawingPopWaitingList(DataGridView waitingList)
        {
            foreach (var popWaitedPart in _popWaitedList) {
                _mainForm.Invoke(() =>
                {
                    var target = waitingList.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(r => !r.IsNewRow && (long)r.Cells["Id"].Value == popWaitedPart.GetId());

                    if (target != null) {
                        waitingList.Rows.Remove(target);
                    }
                });
            }

        }
    }
}
