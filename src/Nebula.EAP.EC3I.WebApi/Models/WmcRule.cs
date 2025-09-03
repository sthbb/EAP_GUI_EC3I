using System;
using TNT.Engine.Entity;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert规则
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_BASE_RULE")]
    public class WmcRule
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string REGULATION_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string REG_NAME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string REG_DETAIL { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string REG_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string REG_DESC { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string ACTION_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_ENABLE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string IS_DELETE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? CREATE_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string CREATE_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }
                
        /// <summary>
        /// 
        /// </summary>
        public string UPDATE_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 规则匹配行
        /// 预留字段，暂时未使用
        /// </summary>
        public string OFFSET_OF_ROW { get; set; }





        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }

    }
}
