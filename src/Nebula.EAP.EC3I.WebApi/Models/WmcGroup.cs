using System;
using TNT.Engine.Entity;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert规则组
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_BASE_GROUP")]
    public class WmcGroup
    {
        /// <summary>
        /// 
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string VERSION { get; set; } 

        /// <summary>
        /// 
        /// </summary>
        public string COMBINATION_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ROOT_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key] 
        public string CUST_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key] 
        public string REG_GROUP { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FAILED_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SUCCESS_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BAK_PATH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int FAULT_TOLERANCE_LIMIT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_ENABLE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? CREATE_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string UPDATE_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_CODE_TRANSFER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_CODE_LENGTH { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FILE_EXTENSION { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SKIP_COLUMN { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SKIP_ROW { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_CODE_SPLIT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SUBSTRATE_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_CODE_TRANSFER_CUR { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GOOD_BC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string NULL_BC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string WAFER_ID_GEN_STRATEGY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }
    }
}
