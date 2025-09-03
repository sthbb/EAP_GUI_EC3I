namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class RecipeDraftV
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        public virtual string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 设备型号
        /// </summary>
        public virtual string MODEL_ID { get; set; }
        
        /// <summary>
        /// 产品类型
        /// </summary>
        public virtual string PROD_TYPE { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        public virtual string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 产品编号
        /// </summary>
        public virtual string PROD_ID { get; set; }
        
        /// <summary>
        /// 包装编号
        /// </summary>
        public virtual string PROC_PKG_ID { get; set; }
        
        /// <summary>
        /// 上传设备编号
        /// </summary>
        public virtual string UPLOAD_EQP_ID { get; set; }
        
        /// <summary>
        /// 配方状态
        /// </summary>
        public virtual string RECIPE_STATE { get; set; }
        
        /// <summary>
        /// 更新人员
        /// </summary>
        public virtual string UPDATE_USER { get; set; }

    }
}
