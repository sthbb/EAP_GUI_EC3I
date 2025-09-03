using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_ABNORMAL_HIST")]
    public class EqpAbnormalHist
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 警报描述
        /// </summary>
        public string ABNORMAL_DESC { get; set; }
        /// <summary>
        /// 警报类型
        /// </summary>
        public string ABNORMAL_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ABNORMAL_MSG { get; set; }
        /// <summary>
        /// 警报编码
        /// </summary>
        public string ABNORMAL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WORK_FLOW { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string GUID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_REPEAT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }

    }

   
}