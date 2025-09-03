using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class ViewRecipeDraftV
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
        /// 配方数据
        /// </summary>
        public virtual byte[] RECIPE_DATA { get; set; }

        /// <summary>
        /// 配方状态
        /// </summary>
        public virtual string RECIPE_STATE { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public virtual string REMARK { get; set; }

        /// <summary>
        /// 更新人员
        /// </summary>
        public virtual string UPDATE_USER { get; set; }

        /// <summary>
        /// 一级审核描述
        /// </summary>
        public virtual string F_APPROVE_DESC { get; set; }

        /// <summary>
        /// 二级审核描述
        /// </summary>
        public virtual string S_APPROVE_DESC { get; set; }

        /// <summary>
        /// 三级审核描述
        /// </summary>
        public virtual string T_APPROVE_DESC { get; set; }

        /// <summary>
        /// byOff审核人员
        /// </summary>
        public virtual string BYOFF_APPROVE_USER { get; set; }

        /// <summary>
        /// 一级审核用户
        /// </summary>
        public virtual string F_APPROVE_USER { get; set; }

        /// <summary>
        /// 二级审核用户
        /// </summary>
        public virtual string S_APPROVE_USER { get; set; }

        /// <summary>
        /// 三级审核用户
        /// </summary>
        public virtual string T_APPROVE_USER { get; set; }

        /// <summary>
        /// byOff审核时间
        /// </summary>
        public virtual DateTime? BYOFF_APPROVE_TIME { get; set; }

        /// <summary>
        /// 一级审核时间
        /// </summary>
        public virtual DateTime? F_APPROVE_TIME { get; set; }

        /// <summary>
        /// 二级审核时间
        /// </summary>
        public virtual DateTime? S_APPROVE_TIME { get; set; }

        /// <summary>
        /// 三级审核时间
        /// </summary>
        public virtual DateTime? T_APPROVE_TIME { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public virtual DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string NEW_RECIPE_STATE { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int RNUM { get; set; }
    }
}
