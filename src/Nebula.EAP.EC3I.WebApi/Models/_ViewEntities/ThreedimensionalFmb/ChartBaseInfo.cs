using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class ChartBaseInfo
    {
        /// <summary>
        /// 警示
        /// </summary>
        public int? Limit { get; set; }

        /// <summary>
        /// 目标
        /// </summary>
        public int? Goal { get; set; }

        /// <summary>
        /// X轴数据
        /// </summary>
        public string[] XDatas { get; set; }

        /// <summary>
        /// 图表说明
        /// </summary>
        public List<string> LegendDatas { get; set; }
    }
}
