using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert规则组履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_BASE_GROUP_HIST")]
    public class WmcGroupHist : WmcGroup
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
