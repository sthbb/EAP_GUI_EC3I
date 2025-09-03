using System;
using System.Collections.Generic;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 坏品原因记录
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_ALARM_HIST")]
    public class StripAlarmHist
    {
        /// <summary>
        /// 基板编号
        /// </summary>
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string REWORK_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MULTI_MIX_FLAG { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ITEM_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ITEM_ROW { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ITEM_COLUMN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ITEM_REMARK { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_DESC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ITEM_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class StripAlarmInfo
    {
        /// <summary>
        /// 基板信息
        /// </summary>
       public  Strip stripInfo { get; set; }
        /// <summary>
        /// 基板块状态集合
        /// </summary>
       public string selectedGrades { get; set; }
        
    }
}

