using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备稼动率基础记录表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_UTILIZATION_BASDATA")]
    public class EqpUtilizationBaseData
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 时间关键字
        /// </summary>
        public string TIME_KEY { set; get; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { set; get; }
        /// <summary>
        /// mes状态
        /// </summary>
        public string MES_STATE { set; get; }
        /// <summary>
        /// 百分率
        /// </summary>
        public string BASE_DATA { set; get; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime START_TIME { set; get; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime END_TIME { set; get; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { set; get; }
        /// <summary>
        /// 持续时长
        /// </summary>
        public decimal TOTAL_TIME { set; get; }
        /// <summary>
        /// 总数
        /// </summary>
        public decimal TOTAL_COUNT { set; get; }

        /// <summary>
        /// override object.Equals
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {


            var entity = obj as EqpUtilizationBaseData;
            if (entity == null)
            {
                return false;
            }

            return entity.EQP_ID == this.EQP_ID
                && entity.MES_STATE == this.MES_STATE
                && entity.START_TIME == this.START_TIME
                && entity.END_TIME == this.END_TIME;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }
    }
}
