using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class BaseDateDataDto
    {
        /// <summary>
        /// 
        /// </summary>
        public int Limit { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public string[] DateStr { get; set; }

        /// <summary>
        /// 日期数据
        /// </summary>
        public List<string> DateDatas { get; set; }
    }
}
