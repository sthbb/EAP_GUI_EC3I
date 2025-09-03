namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
   public class StripV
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
        /// 设备编号
        /// </summary>
        public  string EQP_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class StripEqpParam
    {
        /// <summary>
        /// 整个批次的当前工步
        /// </summary>
        public  string lot_CurrPass { get; set; }
        /// <summary>
        /// 当前批次的总工步
        /// </summary>
        public string lot_TotalPass { get; set; }
        /// <summary>
        /// 整个批次的设备型号
        /// </summary>
        public string lot_CurrModelId { get; set; }
        /// <summary>
        /// 整个批次的当前设备工站
        /// </summary>
        public string lot_CurrEqpType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string lot_LotOrderLine { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string lot_StripEqpId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool lot_IsMultiMixFlag { get; set; }
    }
}