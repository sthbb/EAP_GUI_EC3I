using System;
using System.Collections.Generic;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class CustFdcRuleConfig
    {
      /// <summary>
      /// 
      /// </summary>
        public String TRACE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String TRACE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String START_CEID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String START_ALIAS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String START_DESC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String END_CEID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String END_ALIAS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String END_DESC { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public String EQP_TYPE { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public String EQP_MODEL { get; set; }
       /// <summary>
       /// 设备编号
       /// </summary>
        public String EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String FREQUENCY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Decimal? TIMEOUT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String CONFIG_DESC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String REPORT_ID { get; set; } 
    }
    /// <summary>
    /// 
    /// </summary>
    public class CustFdcRuleConfigView : CustFdcRuleConfig
    {
        /// <summary>
        /// 
        /// </summary>
        public List<CustFdcRuleSvid> SVID_LIST { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IS_NEW { get; set; }
    }

}
