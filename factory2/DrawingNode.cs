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
        private readonly Dictionary<long, MovingBoxDto> _eqpSyncConveyor = new();
        private readonly Queue<Part> _syncArrivedparts = new();
        private readonly List<Dictionary<long, MovingBoxDto>> _beltSet;
        private readonly Queue<Part> _waitingList = new();
        private SortedSet<int> _availableTickets = new SortedSet<int> { 1, 2, 3, 4, 5 };
        private readonly Dictionary<long, (int, Part)> _workingList = new();
        private readonly Dictionary<long, Part> _workingDoneList = new();
        private readonly Queue<Part> _popWaitedList = new();
        private readonly Form _mainForm;

        public DrawingNode(uint id, Form form, string name = "") : base(id, name)
        {
            _mainForm = form;
            _beltSet = new() { _srcEqpConveyor, _eqpSyncConveyor };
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
        internal void AddSyncArrivedList(Part part)
        {
            _syncArrivedparts.Enqueue(part);
        }
        internal void MovingConveyor(Time time)
        {
            foreach (var belt in _beltSet)
            {

                foreach (var (id, dto) in belt)
                {
                    if (dto.Part.GetCreatedTime() == time) continue;
                    _mainForm.Invoke(() =>
                    {

                        dto.Box.Left += dto.Distance;
                        if (dto.Box.Left >= dto.BeltXPosition)
                        {
                            _mainForm.Controls.Remove(dto.Box);
                            dto.Box.Dispose();
                            belt.Remove(dto.Part.GetId());
                        }

                    });
                }

            }

        }
        internal void PutPartOnConveyor(CreatedPartUi uiSet, int srcEqpDuration, double syncInterval, Label belt)
        {
            _mainForm.Invoke(() =>
            {
                foreach (var (partId, part) in _createdPartList)
                {


                    uiSet.PartId.Text = part.GetId().ToString();
                    uiSet.CreatedTime.Text = part.GetCreatedTime().ToString();
                    uiSet.ProcessingTime.Text = part.GetProcessingTime().ToString();

                    uiSet.CreatedPartsView.Rows.Add(part.GetId(), part.GetCreatedTime(), part.GetProcessingTime());


                    var targetX = belt.Left;
                    var targetY = belt.Top;

                    var box = MakingBox(targetX, targetY, part.GetId());

                    _mainForm.Controls.Add(box);
                    box.Refresh();
                    box.BringToFront();

                    var MovingDto = new MovingBoxDto(part, box, (int)NodeId.SRC, (int)NodeId.EQ, belt.Left + belt.Width, (int)((belt.Width / srcEqpDuration) * syncInterval));
                    _srcEqpConveyor.Add((int)partId, MovingDto);

                    _createdPartList.Remove(partId);
                }
            });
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

        internal void DrawingWorkingDone(List<ProgressBar> progressBars, List<Label> eqpLabels, Time currentTime, int eqpSyncDuration, double syncInterval, Label belt)
        {
            int index = 1;
            foreach (var (id, part) in _workingDoneList)
            {
                var (ticket, donePart) = _workingList[id];
                _workingList.Remove(id);
                _availableTickets.Add(ticket);

                if (_popWaitedList.Count > 0)
                {
                    var waitedPart = _popWaitedList.Dequeue();
                    AddWorkingList(waitedPart);
                }

                _mainForm.Invoke(() =>
                {

                    var bar = progressBars[ticket - 1];
                    var label = eqpLabels[ticket - 1];
                    label.Text = "";
                    bar.Value = 0;

                    var targetX = belt.Left;
                    var targetY = belt.Top;

                    var box = MakingBox(targetX, targetY, donePart.GetId());

                    Rectangle targetBounds = new Rectangle(box.Location, box.Size);

                    bool isAlreadyExists = _mainForm.Controls.OfType<Label>()
                    .Where(lbl => lbl.Tag?.ToString() == "CheckTarget")
                             .Any(lbl => lbl.Bounds == targetBounds);


                    if (isAlreadyExists)
                    {
                        box.Location = new Point(targetX - (box.Width / 2), targetY - (box.Height / 2) + 25 * index++);
                    }

                    _mainForm.Controls.Add(box);
                    box.Refresh();
                    box.BringToFront();


                    var MovingDto = new MovingBoxDto(part, box, (int)NodeId.SRC, (int)NodeId.EQ, belt.Left + belt.Width, (int)((belt.Width / eqpSyncDuration) * syncInterval));
                    _eqpSyncConveyor.Add((int)donePart.GetId(), MovingDto);

                });

                _workingDoneList.Remove(id);


            }

        }

        internal void DrawingPopWaitingList(DataGridView waitingList)
        {
            foreach (var popWaitedPart in _popWaitedList)
            {
                _mainForm.Invoke(() =>
                {
                    var target = waitingList.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(r => !r.IsNewRow && (long)r.Cells["Id"].Value == popWaitedPart.GetId());

                    if (target != null)
                    {
                        waitingList.Rows.Remove(target);
                    }
                });
            }

        }

        private Label MakingBox(int targetX, int targetY, long partId)
        {

            Label box = new Label();
            box.Size = new Size(25, 25);

            box.Location = new Point(targetX - (box.Width / 2), targetY - (box.Height / 2));
            box.BackColor = Color.Honeydew;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Text = partId.ToString();
            box.TextAlign = ContentAlignment.MiddleCenter;
            box.Tag = "CheckTarget";
            box.AutoSize = false;

            return box;
        }

        internal void DrawingSyncList(DataGridView syncList)
        {
            while (_syncArrivedparts.TryDequeue(out var part))
            {
                _mainForm.Invoke(() =>
                {
                    syncList.Rows.Add(part.GetId(), part.GetCreatedTime(), part.GetProcessingTime(), part.EquipmentArrviedTime, part.EquipmentWorkEndTime);
                });
            }
        }
    }

}
