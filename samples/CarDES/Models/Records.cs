using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    public enum CarEventType
    {
        CREATE,
        HEAD_ENTER,
        TAIL_LEAVE,
        ARRIVED
    }

    public enum LineEventType
    {
        ENTER,
        EXIT
    }


    /// <summary>
    /// Line history 저장 용도
    /// </summary>
    public record LineHistory(Time CurrentSimTime, uint CarId, LineEventType Type);

    /// <summary>
    /// 차량 History 저장 용도
    /// </summary>
    public record CarHistory(Time CurrentSimTime, string CarHeadLineId, double HeadPos, string CarTailLineId, double TailPos, CarEventType Type);

    /// <summary>
    /// 경로탐색시 저장되는 노드 값 
    /// </summary>
    public record PathNode(double Cost, OhtRailLine? PrevLine);

}
