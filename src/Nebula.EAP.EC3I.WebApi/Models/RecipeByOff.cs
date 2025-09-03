using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// By Off 审核数据维护
    /// </summary>
    [DataBase("EAP")]
    [TableName("RECIPE_BY_OFF")]
    public class RecipeByOff
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }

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
        /// 
        /// </summary>
        [Key]
        public string CHECK_TYPE { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE1 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE2 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE3 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE4 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE5 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE6 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE7 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE8 { get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE9{ get; set; }

        /// <summary>
        /// 上传文件的名称
        /// </summary>
        public string SAMPLE10 { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string FIRST_LEVEL_APPROVE { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string FIRST_LEVEL_APPROVE_DETAIL { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string SECOND_LEVEL_APPROVE { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string SECOND_LEVEL_APPROVE_DETAIL { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string THREE_LEVEL_APPROVE { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string THREE_LEVEL_APPROVE_DETAIL { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string BYOFF_APPROVE { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string BYOFF_APPROVE_DETAIL { get; set; }

    }
}
