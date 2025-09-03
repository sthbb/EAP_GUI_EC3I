using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpDataV
    {
        /// <summary>
        /// 周
        /// </summary>
        public List<OeeDataTypeV> WEEK { get;  set; }
        /// <summary>
        /// 日
        /// </summary>
        public List<OeeDataTypeV> DAY { get;  set; }
        /// <summary>
        /// 月
        /// </summary>
        public List<OeeDataTypeV> MONTH { get;  set; }
        /// <summary>
        /// 表格
        /// </summary>
        public JArray TABLE { get;  set; }
        /// <summary>
        /// 图表
        /// </summary>
        public List<OeeDataTypeV> CHART { get;  set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> HEADER { get;  set; }

    }
}
