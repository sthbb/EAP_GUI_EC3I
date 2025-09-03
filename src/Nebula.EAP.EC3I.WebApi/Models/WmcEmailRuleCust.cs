using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_EMAIL_RULE_CUST")]
    public class WmcEmailRuleCust
    {
        /// <summary>
        /// 
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string CUST_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string TEMPLATE_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string RECEIVER_LIST { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string IS_DEFAULT { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string IS_ENABLE { get; set; }
        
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

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string REG_GROUP { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_SEND_SUCCESS_EMAIL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_SEND_FAIL_EMAIL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CC_LIST { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SMTP_ID { get; set; }

    }
}
