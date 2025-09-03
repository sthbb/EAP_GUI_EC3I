using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// Wafer实时作业展示 页面使用
    /// </summary>
    public class WaferInProcessDiePoints
    {
        /// <summary>
        /// 作业机台编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 捡起位置 点坐标
        /// </summary>
        public DiePoint pickUpPoint { get; set; }

        /// <summary>
        /// 移动目标位置 点坐标
        /// </summary>
        public DiePoint moveToPoint { get; set; }

        /// <summary>
        /// 捡起过坐标位置 集合
        /// </summary>
        public List<List<DiePoint>> diePointList { get; set; }
    }

    /// <summary>
    /// Die 坐标
    /// </summary>
    public class DiePoint
    {
        /// <summary>
        /// 晶圆刻号
        /// </summary>
        public string WAFER_ID { get; set; }

        /// <summary>
        /// X坐标
        /// </summary>
        public string X { get; set; }

        /// <summary>
        /// Y坐标
        /// </summary>
        public string Y { get; set; }
    }
}
