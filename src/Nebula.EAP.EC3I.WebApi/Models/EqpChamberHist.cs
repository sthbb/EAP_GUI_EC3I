using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 腔体管理履历
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("EQP_CHAMBER_HIST")]
    public class EqpChamberHist : EqpChamber
    {
        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public virtual string TIME_KEY { get; set; }

        /// <summary>
        /// 测试Oracle数据库时该字段是必填项 在代码中并没有
        /// 所以临时增加 后续可以继续优化
        /// </summary>
        //public virtual int ID { get; set; }
    }
}
