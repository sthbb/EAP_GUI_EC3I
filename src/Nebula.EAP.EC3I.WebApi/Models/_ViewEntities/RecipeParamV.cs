namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class RecipeParamV : RecipePv
    {
        /// <summary>
        /// 参数比较方式（Exact/Range/None)
        /// </summary>
        public virtual string PARA_MODE { get; set; }
        
        /// <summary>
        /// 参数组
        /// </summary>
        public virtual string PARA_GROUP { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string NOWRECIPE_STATE { get; set; }

        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        public virtual string TIME_KEY { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public virtual string REMARK { get; set; }

        /// <summary>
        /// SYS_GUID()
        /// </summary>
        public virtual string GUID { get; set; }
    }
}
