using Queueing;
using Simulation.Engine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing.Text;
using System.Security;
using System.Security.Policy;
using System.Text;

namespace factory
{
    public class Drawing
    {
        private readonly Form _mainForm;
        private Time currentTime;

        private readonly Dictionary<int, MovingBoxDto> _srcToEqpConveyor = new();
        private readonly Dictionary<int, MovingBoxDto> _eqpToSinkConveyor = new();
        private readonly Dictionary<long, Part> _createdPartList = new();
        private readonly Dictionary<long, (int, Part)> _workingList = new();
        private readonly Queue<Part> _waitingQueue = new();
        private readonly int _srcEqpConveyLength;
        private readonly int _srcEqpConveySpeed;
        private readonly int _eqpSinkConveyLength;
        private readonly int _eqpSinkConveySpeed;
        private readonly int _srcEqpWidth;
        private readonly int _eqpSinkWidth;
        private readonly int _srcEqpDistance;
        private readonly int _eqpSinkDistance;

        private SortedSet<int> _availableTickets = new SortedSet<int> { 1, 2, 3, 4, 5 };

        private readonly List<Dictionary<int, MovingBoxDto>> _allConveyor;


        public Drawing(Form1 form, int srcEqpConveyLength, int srcEqpConveySpeed, int eqpSinkConveyLength, int eqpSinkConveySpeed, int srcEqpWidth, int eqpSinkWidth)
        {
            _mainForm = form;
            _allConveyor = [_srcToEqpConveyor, _eqpToSinkConveyor];
            _srcEqpConveyLength = srcEqpConveyLength;
            _srcEqpConveySpeed = srcEqpConveySpeed;
            _eqpSinkConveyLength = eqpSinkConveyLength;
            _eqpSinkConveySpeed = eqpSinkConveySpeed;
            _srcEqpWidth = srcEqpWidth;
            _eqpSinkWidth = eqpSinkWidth;

            _srcEqpDistance = (srcEqpWidth * srcEqpConveySpeed) / srcEqpConveyLength;
            _eqpSinkDistance = (eqpSinkWidth * eqpSinkConveySpeed) / eqpSinkConveyLength;
        }

        internal void ConveyorMoving()
        {
            foreach (var list in _allConveyor)
            {
                if (list.Count == 0) return;
                foreach (var (_, movingBoxDto) in list)
                {
                    switch (movingBoxDto.startNode)
                    {
                        case (int)NodeId.SRC:
                            var box = movingBoxDto.label;
                            box.Invoke(() =>
                            {
                                if (movingBoxDto.part.GetCreatedTime() == currentTime) return;
                                box.Left += movingBoxDto.distance;
                            });
                            break;
                    }

                }
            }
        }

        internal void AddCreatedQueue(Part part)
        {
            _createdPartList.Add(part.GetId(), part);
        }

        internal void DrawingTime(Label sinkTime, Time time)
        {
            currentTime = time;
            sinkTime.Invoke(() =>
            {
                sinkTime.Text = time.ToString();
            });
        }

        internal void DrawingCreatedPart(DataGridView createdParts, Label sourcePartId, Label sourceCreatedTime, Label sourceProcessingTime)
        {

            foreach (var (id, part) in _createdPartList)
            {

                if (part.GetCreatedTime() != currentTime) return;

                sourcePartId.Invoke(() => { sourcePartId.Text = part.GetId().ToString(); });
                sourceCreatedTime.Invoke(() => { sourceCreatedTime.Text = part.GetCreatedTime().ToString(); });
                sourceProcessingTime.Invoke(() => { sourceProcessingTime.Text = part.GetProcessingTime().ToString(); });

                createdParts.Invoke(() =>
                {
                    createdParts.Rows.Add(part.GetId(), part.GetCreatedTime(), part.GetProcessingTime());
                });

                _mainForm.Invoke(() =>
                {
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
                    box.BringToFront();

                    var MovingDto = new MovingBoxDto(part, box, (int)NodeId.SRC, (int)NodeId.EQ, _srcEqpDistance);
                    _srcToEqpConveyor.Add((int)part.GetId(), MovingDto);
                });
                _createdPartList.Remove(id);
            }

        }
        private void DeleteSrcToEqpPart(Part part)
        {
            var box = _srcToEqpConveyor[(int)part.GetId()];
            box.label.Dispose();
            _srcToEqpConveyor.Remove((int)part.GetId());
        }
        internal void AddWorkginQueue(Part part)
        {
            DeleteSrcToEqpPart(part);
            var ticket = _availableTickets.Min;
            _workingList[part.GetId()] = (ticket, part);
            _availableTickets.Remove(ticket);
        }

        internal void AddWaitingQueue(Part part)
        {
            DeleteSrcToEqpPart(part);
            _waitingQueue.Enqueue(part);
        }

        internal void DrawingEquipemntWork(List<ProgressBar> progressBars, List<Label> labels, DataGridView waitingList)
        {

            while (_waitingQueue.TryPeek(out var part))
            {
                waitingList.Invoke(() =>
                {
                    waitingList.Rows.Add(part.GetId(), part.GetCreatedTime(), part.GetProcessingTime(), part.EquipmentArrviedTime);
                });
                _waitingQueue.Dequeue();
            }

            foreach (var (partId, (ticket, part)) in _workingList) {
                var bar = progressBars[ticket - 1];
                var label = labels[ticket - 1];
                bar.Invoke(() => {
                    bar.Maximum = (int)part.GetProcessingTime();
                    if (currentTime - part.EquipmentArrviedTime == (int)part.GetProcessingTime()) return;
                    bar.Value = (int)(currentTime - part.EquipmentArrviedTime);
                });

                label.Invoke(() => {
                    label.Text = $"part ID : {part.GetId()}  progress : {currentTime - part.EquipmentArrviedTime} / {part.GetProcessingTime()}";
                });
               
            }

        }
    }
}
