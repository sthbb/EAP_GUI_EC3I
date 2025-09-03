using System;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// 看板数据
    /// </summary>
    public class BoardBaseData
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        public decimal TOTAL_COUNT { get; set; }
        /// <summary>
        /// 看板中用到了，可以直接使用KEY_TYPE代替
        /// </summary>
        public  string EQP_TYPE { get; set; }
        /// <summary>
        /// 识别key，可以是EQP_TYPE,MODLE_ID,EQP_ID的值
        /// </summary>
        public virtual string KEY_TYPE { get; set; }
        /// <summary>
        /// 数据的日期时间，自定义
        /// </summary>
        public virtual string DATA_TIME { get; set; }
        /// <summary>
        /// 数据类型，如PROD,DOWNALAR,MTBA
        /// </summary>
        public virtual string DATA_TYPE { get; set; }
        /// <summary>
        /// 数据值，及PORD的时间百分比，MTBA的值
        /// </summary>
        public virtual string BASE_DATA { get; set; }
        /// <summary>
        /// 累计的时间，以DATA_TIME为范围
        /// </summary>
        public virtual decimal TOTAL_TIME { get; set; }
        /// <summary>
        /// 机台数量，以DATA_TIME，KEY_TYPE为范围内的机台总数
        /// </summary>
        public virtual decimal EQP_COUNT { get; set; }
       /***
        ///// <summary>
        ///// 记录所有MES_STATE的时间
        ///// </summary>
        //public virtual decimal TOTAL_ALL_TIME { get; set; }
       */
    }
}
