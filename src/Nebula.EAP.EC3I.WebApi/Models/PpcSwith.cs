using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WB建模PPC配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("PPC_SWITCH")]
    public class PpcSwith
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        
        /// <summary>
        /// 工厂编号
        /// </summary>
        public string FAC_ID { get; set; }
        
        /// <summary>
        /// 设备类型
        /// </summary>
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 定时执行时间(例：15:56)
        /// </summary>
        public string EXEC_TIME { get; set; }

        /// <summary>
        /// 定时开关(On/Off)
        /// </summary>
        public string EXEC_SWITCH { get; set; }

        /// <summary>
        /// 打线颗数
        /// </summary>
        public string DIE_COUNT { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 延缓(秒)
        /// </summary>
        public string SUSPEND { get; set; }
    }
}
