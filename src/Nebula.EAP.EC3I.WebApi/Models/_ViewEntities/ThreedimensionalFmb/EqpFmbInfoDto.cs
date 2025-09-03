namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpFmbInfoDto
    {

        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 设备位置
        /// </summary>
        public int LOC_INDEX { get; set; }

        /// <summary>
        /// 设备状态
        /// </summary>
        public string EQP_STATE { get; set; }

        /// <summary>
        /// 控制状态
        /// </summary>
        public string CONTROL_STATE { get; set; }

        /// <summary>
        /// 配方
        /// </summary>
        public string RECIPE_ID { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string LOT_ID { get; set; }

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
        public string OEE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DT { get; set; }

    }
}
