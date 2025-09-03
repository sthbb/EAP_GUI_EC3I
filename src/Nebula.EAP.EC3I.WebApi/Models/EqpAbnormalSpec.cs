using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 异常信息规格
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_ABNORMAL_SPEC")]
    public class EqpAbnormalSpec
    {
        /// <summary>
        /// 异常编号
        /// </summary>
        [Key]
        public string ABNORMAL_ID { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string ABNORMAL_TYPE { get; set; }

        /// <summary>
        /// 异常名称
        /// </summary>
        public string ABNORMAL_NAME { get; set; }

        /// <summary>
        /// 系统类型
        /// </summary>
        public string ABNORMAL_MODE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int ERROR_COUNT { get; set; }

    }
}
