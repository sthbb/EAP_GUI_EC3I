using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备型号定义
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_MODEL")]
    public class EqpModel
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// LINE/EQP/UNIT/SUBUNIT/PLC
        /// </summary>
        [Key]
        public string MODEL_TYPE { get; set; }
        /// <summary>
        /// 类型描述
        /// </summary>
        public string MODEL_DESC { get; set; }
        /// <summary>
        /// 厂商编号
        /// </summary>
        public string VENDOR_ID { get; set; }
        /// <summary>
        /// 厂商信息
        /// </summary>
        public string VENDOR_DESC { get; set; }
        /// <summary>
        /// 运营配方路径
        /// </summary>
        public string RECIPE_PROD_PATH { get; set; }
        /// <summary>
        /// 工程配方路径
        /// </summary>
        public string RECIPE_ENG_PATH { get; set; }
        /// <summary>
        /// 型号序号
        /// </summary>
        public string WORKFLOW_SEQ { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        //add 2022.9.26
        public int OEE_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int AM_OUTPUT_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int PM_OUTPUT_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int GLR_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int COEE_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int MTBA_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int MTBF_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_AM_OUTPUT_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_AM_OUTPUT_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_PM_OUTPUT_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_PM_OUTPUT_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_COEE_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_COEE_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_GLR_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_GLR_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_OEE_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_OEE_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_MTBA_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_MTBA_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A1_MTBF_TARGET { get; set; }
        /// <summary>
        /// 生产目标
        /// </summary>
        public int A2_MTBF_TARGET { get; set; }
        /// <summary>
        /// mes对应的型号
        /// </summary>
        public string MES_MODEL { get; set; }
        /// <summary>
        /// 型号分组
        /// </summary>
        public string DEPT_NAME { get; set; }
    }
}
