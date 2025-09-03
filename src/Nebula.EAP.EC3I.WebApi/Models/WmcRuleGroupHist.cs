using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert规则与规则组关联履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_BASE_GROUP_RULE_HIST")]
    public class WmcRuleGroupHist : WmcRuleGroup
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
