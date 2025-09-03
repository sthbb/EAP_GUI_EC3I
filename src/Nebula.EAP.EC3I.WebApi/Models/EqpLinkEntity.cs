using System;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpLinkEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public string EQP_LINK_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_TYPE1 { get; set; }//EQP_TYPE1为主辅
        /// <summary>
        /// 
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DOWN_TIM { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PASS_QTY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UPH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CONTROL_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_TYPE { get; set; }// EQP_TYPE为站别
        /// <summary>
        /// 
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RECIPE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double RUN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal MTBA { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal MTBF { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal DT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double? OEE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? STATE_CODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String EVENT_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// /
        /// </summary>
        public DateTime MES_STATE_CHANGE_TIME { get; set; }
    }
}
