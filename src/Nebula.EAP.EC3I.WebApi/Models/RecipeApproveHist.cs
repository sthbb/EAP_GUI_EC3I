using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    [DataBase("EAP")]
    [TableName("RECIPE_APPROVE_HIST")]
    public class RecipeApproveHist
    {
        /// <summary>
        /// 时间关键字
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }

        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public string RECIPE_ID { get; set; }

        /// <summary>
        /// 设备编号-LINE_ID/EQP_ID/UNIT_ID
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }

        /// <summary>
        /// 设备型号-EQP MODEL ID
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 产品类型(P/E)
        /// </summary>
        [Key]
        public string PROD_TYPE { get; set; }

        /// <summary>
        /// 配方版本
        /// </summary>
        [Key]
        public string RECIPE_VER { get; set; }

        /// <summary>
        /// 审核级数
        /// </summary>
        public int APPROVE_STEP { get; set; }

        /// <summary>
        /// 配方状态
        /// </summary>
        public string RECIPE_STATE { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string REMARK { get; set; }

        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 时间名称
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }

        
    }
}
