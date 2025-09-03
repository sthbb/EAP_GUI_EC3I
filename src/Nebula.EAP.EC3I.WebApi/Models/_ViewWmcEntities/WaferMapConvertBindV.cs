using System;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewWmcEntities
{
    /// <summary>
    /// WaferMapConvert 转换规则与规则组的绑定
    /// </summary>
    public class WaferMapConvertBindV
    {
        /// <summary>
        /// 
        /// </summary>
        public string CUST_ID { get; set; }
                
        /// <summary>
        /// 
        /// </summary>
        public string ROOT_PATH { get; set; }
                
        /// <summary>
        /// 
        /// </summary>
        public string REG_GROUP { get; set; }
                
        /// <summary>
        /// 
        /// </summary>
        public string COMBINATION_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<WmcRule> REGULATION_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FAILED_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SUCCESS_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BAK_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int FAULT_TOLERANCE_LIMIT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string VERSION { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_ENABLE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IS_NEW_VERSION { get; set; } = false;

    }
}
