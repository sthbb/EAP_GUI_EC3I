using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class WebEqpInfoV
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        public String EQP_ID { get; set; }
        /// <summary>
        /// 设备对象编号
        /// </summary>
        public String EQP_OBJ_ID { get; set; }
        /// <summary>
        /// 设备类型种类
        /// </summary>
        public String MODEL_ID { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public String EQP_TYPE { get; set; }
        /// <summary>
        /// 设备描述
        /// </summary>
        public String EQP_DESC { get; set; }
        /// <summary>
        /// 上游设备编号
        /// </summary>
        public String UPPER_EQP_ID { get; set; }
        /// <summary>
        /// 上游设备对象编号
        /// </summary>
        public String UPPER_EQP_OBJ_ID { get; set; }
        /// <summary>
        /// 工厂编号
        /// </summary>
        public String FAC_ID { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public String AREA_ID { get; set; }
        /// <summary>
        /// 设备状态
        /// </summary>
        public String EQP_STATE { get; set; }
        /// <summary>
        /// 控制状态
        /// </summary>
        public String CONTROL_STATE { get; set; }
        /// <summary>
        /// 状态编码
        /// </summary>
        public String STATE_CODE { get; set; }
        /// <summary>
        /// 配方编码
        /// </summary>
        public String RECIPE_ID { get; set; }
        /// <summary>
        /// 材料编码
        /// </summary>
        public String MAT_ID { get; set; }
        /// <summary>
        /// 材料类型
        /// </summary>
        public String MAT_TYPE { get; set; }
        /// <summary>
        /// 维护标记
        /// </summary>
        public String MAINT_FLAG { get; set; }
        /// <summary>
        /// 维修标记
        /// </summary>
        public String REPAIRE_FLAG { get; set; }
        /// <summary>
        /// 缓存输出
        /// </summary>
        public String BUFFER_OUT { get; set; }
        /// <summary>
        /// 缓存输出类型
        /// </summary>
        public String BUFFER_OUT_TYPE { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public String EVENT_NAME { get; set; }
        /// <summary>
        /// 触发时间 
        /// </summary>
        public String EVENT_TIME { get; set; }
    }
}
