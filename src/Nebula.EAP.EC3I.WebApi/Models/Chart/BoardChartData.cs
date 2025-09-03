using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// 这里面封装发送给看板的数据
    /// </summary>
    public class BoardChartData
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 设备状态
        /// </summary>
        public string EQP_STATE { get; set; }
    }
}
