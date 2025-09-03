using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WB设备定时收集参数配置表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_WBPARA")]
    public class EqpWbPara
    {
        /// <summary>
        /// 机型
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 参数
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }

        /// <summary>
        /// 参数类型
        /// </summary>
        [Key]
        public string PARA_TYPE { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary> 
        public string PARA_NAME { get; set; }

        /// <summary>
        /// 参数描述
        /// </summary> 
        public string PARA_UNIT { get; set; }

    }
}
