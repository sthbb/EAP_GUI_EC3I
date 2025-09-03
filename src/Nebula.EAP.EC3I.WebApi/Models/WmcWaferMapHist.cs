using NPOI.SS.Formula.Functions;
using System;
using TNT.Engine.Entity;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_WAFERMAP_HIST")]
    public class WmcWaferMapHist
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
        /// 
        /// </summary>
        [Key] 
        public string WAFER_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CUST_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IDTYP { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string MAPFT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FNLOC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FFROT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ORLOC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PRAXI { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BCEQU { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public byte[] NULBC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RPSEL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REFP1_X { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REFP1_Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REFP2_X { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REFP2_Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int ROWCT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int COLCT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int PRDCT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string STRP_X { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string STRP_Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_LIST { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string LOT_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DEVICE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string MAPFILE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }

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
        public string EQ_BCEQU { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EQ_NULBC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ORIGIN_BINLIST { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string TYPE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_CHECKED { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_SYM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key] 
        public int VERSION { get; set; }




        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }
    }
}
