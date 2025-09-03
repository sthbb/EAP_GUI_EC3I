using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_HIST")]
    public class EqpHist
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_OBJ_ID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UPPER_EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UPPER_EQP_OBJ_ID { get; set; }
        /// <summary>
        /// 工厂编号
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 区域
        /// </summary>
        public string AREA_ID { get; set; }
        /// <summary>
        /// 设备描述
        /// </summary>
        public string EQP_DESC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_PREV_STATE { get; set; }
        /// <summary>
        /// 设备状态
        /// </summary>
        public string EQP_STATE { get; set; }
        /// <summary>
        /// 控制状态
        /// </summary>
        public string CONTROL_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int STATE_CODE { get; set; }
        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAT_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAINT_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string REPAIR_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BUFFER_OUT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BUFFER_OUT_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double? OEE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CUSTCODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PROD_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MES_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MES_STATE_CHANGE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MES_STATE_CHANGE_RULE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SETUP_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SOFT_VERSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? ROWS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? COLUMNS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? BLOCK { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DIEPART { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string EVENT_TIME_START { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string EVENT_TIME_END { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int RN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int CURR_PAGE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int PAGE_SIZE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int TOTAL { get; set; }
    }
}
