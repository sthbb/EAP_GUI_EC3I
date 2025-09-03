using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert规则更新履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_BASE_RULE_HIST")]
    public class WmcRuleHist : WmcRule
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
    }
}
