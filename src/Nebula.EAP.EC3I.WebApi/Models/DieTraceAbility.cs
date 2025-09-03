namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class DieTraceAbility
    {

        /// <summary>
        /// 基板编号
        /// </summary>
        public string SN { get; set; }
        /// <summary>
        /// 每个die的编号
        /// </summary>
        public string DIEID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LINE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UNIT_LOCATION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string GANTRY_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FEEDER_SEAT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string REEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUPPLY_OP { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string COMPLETION_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DP_NUMBER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NOZLE_TYPE { get; set; }
        /// <summary>
        /// 当前die所在的行
        /// </summary>
        public string ROW { get; set; }
        /// <summary>
        /// 当前die所在的列
        /// </summary>
        public string COLUMN { get; set; }
        /// <summary>
        /// PackagingUnitId
        /// </summary>
        public string PackagingUnitId { get; set; }
        /// <summary>
        /// ComponentBarcode
        /// </summary>
        public string ComponentBarcode { get; set; }
        /// <summary>
        /// 物资数量
        /// </summary>
        public string MATER_QTY { get; set; }
        /// <summary>
        /// 物资编码
        /// </summary>
        public string MATER_CODE { get; set; }
        /// <summary>
        /// 物资批号
        /// </summary>
        public string MATER_LOT { get; set; }
        /// <summary>
        /// 物资规格
        /// </summary>
        public string MATER_SPEC { get; set; }
        /// <summary>
        /// 物资料号
        /// </summary>
        public string MATER_PN { get; set; }
        /// <summary>
        /// 物资有效期
        /// </summary>
        public string MATER_VALIDITY { get; set; }
        /// <summary>
        /// 供应商编码
        /// </summary>
        public string SUPPLIER_CODING { get; set; }

    }

}
