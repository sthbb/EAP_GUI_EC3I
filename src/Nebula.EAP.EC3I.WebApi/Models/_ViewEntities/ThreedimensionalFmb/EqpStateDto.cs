using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpStateDto
    {
        /// <summary>
        /// 饼图数据
        /// </summary>
        public List<StateData> PieData { get; set; }

        /// <summary>
        /// 在线数量
        /// </summary>
        public double OnLine { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double Oee { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class StateData {
        /// <summary>
        /// 值
        /// </summary>
        public string value { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public string label { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>
        public string color { get; set; }

    }
}
