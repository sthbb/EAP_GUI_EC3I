namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class RecipePv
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
        /// 批次编号
        /// </summary>
        public virtual string LOT_ID { get; set; }
        
        /// <summary>
        /// 下载设备编号
        /// </summary>
        public virtual string DOWN_EQP_ID { get; set; }
        
        /// <summary>
        /// 设备型号
        /// </summary>
        public virtual string MODEL_ID { get; set; }
        
        /// <summary>
        /// 产品类型
        /// </summary>
        public virtual string PROD_TYPE { get; set; }
        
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
        /// 配方数据
        /// </summary>
        public virtual string RECIPE_DATA { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        public virtual string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 配方状态
        /// </summary>
        public virtual string RECIPE_STATE { get; set; }
        
        /// <summary>
        /// 更新人员
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        
        /// <summary>
        /// 设备工站
        /// </summary>
        public virtual string EQP_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_TIME_START { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_TIME_END { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }
        
        /// <summary>
        /// 参数编号
        /// </summary>
        public virtual string PARA_ID { get; set; }
        
        /// <summary>
        /// 参数类型
        /// </summary>
        public virtual string PARA_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string EAP_ID { get; set; }
        
        /// <summary>
        /// 工厂编号
        /// </summary>
        public virtual string FAC_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string RECIPE_ID_MES { get; set; }
        
        /// <summary>
        /// 比对结果
        /// </summary>
        public virtual string IS_RESULT { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string RECIPE_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string UNIT_RECIPE_STATE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string UPLOAD_MOTHER_RECIPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string WORK_FLOW { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string ABNORMAL_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string UPDATE_SPEC { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string DIE_STYLE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string HOLD_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string ABNORMAL_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string ITEM_TYPE { get; set; }
               
        /// <summary>
        /// 
        /// </summary>
        public virtual string START_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string END_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_REPEAT { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string IP { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string MES_STATE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string SEARCH_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string HOLD_CODE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string ROOT_CAUSE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string PRESENT_HOUR { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string PRESENT_TIME2 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string PRESENT_DATE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int? RN { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int? PAGE_COUNT { get; set; }

        /// <summary>
        /// 每页显示条数
        /// </summary>
        public virtual int PAGE_SIZE { get; set; }
                
        /// <summary>
        /// 当前页
        /// </summary>
        public virtual int CURR_PAGE { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class MainRecipeParam : RecipeParamV
    {
        /// <summary>
        /// 主程序编号
        /// </summary>
        public virtual string MAIN_RECIPE_ID { get; set; }
    }
}
