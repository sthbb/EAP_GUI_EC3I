using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP")]
    public class StripEqp
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        [Key]
        public string LOT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LOT_STATE { get; set; }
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
        public string REWORK_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MULTI_MIX_FLAG { get; set; }
        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        [NoField]
        public virtual string MODEL_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        [NoField]
        public virtual string EQP_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string LOT_ORDER_LINE { get; set; }
        /// <summary>
        /// 基板编号
        /// </summary>
        //为strip统计页面的stripout功能新加的字段
        [NoField]
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public string FILE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public string WORK_STATION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int PLASMA_COUNT_FC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int PLASMA_COUNT_WB { get; set; }
    }
}
