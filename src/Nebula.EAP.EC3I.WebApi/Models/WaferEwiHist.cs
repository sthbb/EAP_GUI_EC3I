using Microsoft.AspNetCore.Http;
using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 表WAFER_EWI_HIST
    /// </summary>
    [DataBase("EAP")]
    [TableName("WAFER_EWI_HIST")]
    public class WaferEwiHist
    {
        /// <summary>
        /// 时间关键字
        /// </summary>
        [Key]
        public  string TIME_KEY { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        [Key]
        public  string EQP_TYPE { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        [Key]
        public  string FAC_ID { get; set; }
        /// <summary>
        /// 客户代码
        /// </summary>
        [Key]
        public  string VENDER_ID { get; set; }
        /// <summary>
        /// map类型
        /// </summary>
        [Key]
        public  string WAFER_TYPE { get; set; }
        /// <summary>
        /// 芯片型号
        /// </summary>
        [Key]
        public  string DIE_TYPE { get; set; }
        /// <summary>
        /// 行数
        /// </summary>
        [Key]
        public  int ROWCT { get; set; }
        /// <summary>
        /// 列数
        /// </summary>
        [Key]
        public  int COLCT { get; set; }
       /// <summary>
       /// 角度
       /// </summary>
        [Key]
        public  string FNLOC { get; set; }
        /// <summary>
        /// EWI状态
        /// </summary>
        [Key]
        public  string EWI_STATE { get; set; }
        /// <summary>
        /// EWI版本
        /// </summary>
        [Key]
        public  string EWI_VER { get; set; }
        /// <summary>
        /// 参考点位置说明
        /// </summary>
        public string REFP_INFO { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP1_X { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public  string REFP1_Y { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP2_X { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP2_Y { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP3_X { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP3_Y { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP4_X { get; set; }
        /// <summary>
        /// 参考点
        /// </summary>
        public string REFP4_Y { get; set; }
        /// <summary>
        /// 原始文档角度
        /// </summary>

        public string FILE_ROT { get; set; }
        /// <summary>
        /// 文件编号
        /// </summary>
        public  string FILE_NO { get; set; }
        /// <summary>
        /// 文件版本
        /// </summary>
        public  string FILE_VER { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public  string CREATE_USER { get; set; }
        /// <summary>
        /// 检查人
        /// </summary>
        public string CHECK_USER { get; set; }
        /// <summary>
        /// 确认人
        /// </summary>
        public  string CONFIRM_USER { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public  string EVENT_USER { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
   
        public  string REMARK { get; set; }
        /// <summary>
        /// 部门id
        /// </summary>

        public  string DEPT_ID { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public  DateTime? CREATE_TIME { get; set; }
        /// <summary>
        /// 检查时间
        /// </summary>
        public  DateTime? CHECK_TIME { get; set; }
        /// <summary>
        /// 确认时间
        /// </summary>
        public  DateTime? CONFIRM_TIME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public  DateTime? EVENT_TIME{ get; set; }

        /// <summary>
        /// 图
        /// </summary>
        [NoField]
        public IFormFile pbMapPic { get; set; }
        /// <summary>
        /// 图
        /// </summary>
        [NoField]
        public IFormFile pbMapRefpPic { get; set; }
        /// <summary>
        /// 图
        /// </summary>
        [NoField]
        public IFormFile pbRealMapPic { get; set; }
        /// <summary>
        /// 图
        /// </summary>
        [NoField]
        public IFormFile pbRealRefpPic { get; set; }
        /// <summary>
        /// 是否锁定（前端用）
        /// </summary>
        [NoField]
        public bool IsLock { get; set; }
    }
}
