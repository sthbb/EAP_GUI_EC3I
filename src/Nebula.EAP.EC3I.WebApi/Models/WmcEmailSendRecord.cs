using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_EMAIL_SMTP_SETTING")]
    public class WmcEmailSendRecord
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string ID { get; set; }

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
        public string EMAIL_SUBJECT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EMAIL_BODY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EMAIL_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SEND_STATUS { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? SEND_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_DELETE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CREATE_BY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? CREATE_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RETRY_COUNT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SEND_COUNT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RECEIVED_BY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string COPY_BY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PROCESS_STATUS { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REMARK { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }
    }
}
