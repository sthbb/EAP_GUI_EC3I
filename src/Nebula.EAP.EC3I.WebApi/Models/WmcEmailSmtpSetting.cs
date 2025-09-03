using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_EMAIL_SMTP_SETTING")]
    public class WmcEmailSmtpSetting
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SENDER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SMTP_SERVER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SMTP_PORT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SMTP_EMAIL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SMTP_PROTOCOL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string AUTHENTICATION { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_ENABLE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string USER_NAME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PASSWORD { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REMARK { get; set; }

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
        public string MODIFY_BY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? MODIFY_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DELETE_BY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? DELETE_TIME { get; set; }

    }
}
