using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_MODEL_APPROVER")]
    public class EqpModelApprover
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public virtual string FAC_ID { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        [Key]
        public virtual string MODEL_ID { get ; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        [Key]
        public virtual string MODEL_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER_ID_A { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER_NAME_A { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER_ID_B { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER_NAME_B { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER_ID_C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER_NAME_C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER_ID_A { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER_NAME_A { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER_ID_B { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER_NAME_B { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER_ID_C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER_NAME_C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER_ID_A { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER_NAME_A { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER_ID_B { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER_NAME_B { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER_ID_C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER_NAME_C { get; set; }
        /// <summary>
        /// 更新人员
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public virtual DateTime? UPDATE_TIME { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public virtual string REMARK { get; set; }


    }
}
