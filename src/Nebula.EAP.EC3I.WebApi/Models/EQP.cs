using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP")]
    public class Eqp
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        [Key]
        [DefaultValue(DefaultValue.Autoincrement)]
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
        public int? STATE_CODE { get; set; }
        /// <summary>
        /// 配方编码
        /// </summary>
        public String RECIPE_ID { get; set; }
        /// <summary>
        /// 材料编码
        /// </summary>
        public String MAT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LOT_ID { get; set; }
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
        public String REPAIR_FLAG { get; set; }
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
        public DateTime? EVENT_TIME { get; set; }   
        /// <summary>
        /// 
        /// </summary>
        public double? OEE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CUSTCODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PROD_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MES_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime MES_STATE_CHANGE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MES_STATE_CHANGE_RULE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SETUP_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SOFT_VERSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? ROWS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? COLUMNS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? BLOCK { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DIEPART { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CONTROL_LOT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WORK_STATION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NOTIFY_EMAIL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PROCESSJOB_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CONTROLJOB_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_INLINE { get; set; }/// <summary>
        /// /
        /// </summary>
        //add 20220926
        public int MODULE_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DEVICE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MDC_SHIFT_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TRACKIN_DIE_PART { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_USABLE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RECIPE_VERSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQP_NOTCH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PKG_GROUP { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PRE_RECIPE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_VID_CHECK { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_ENG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_RECIPE_CHECK { get; set; }
        /// <summary>
        /// /
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MDLN { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class EqpView : Eqp
    {
        //add at 2018.09.13 for EPT OEE
        /// <summary>
        /// 
        /// </summary>
        public int? DUR_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SHIFT_ITEM { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUM_DATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUM_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUM_START_DATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUM_END_DATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CURVE_NUMBER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ALARM_LEVEL { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class EqpVM : EqpView
    {
        /// <summary>
        /// 
        /// </summary>
        public double RUN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal MTBA { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal MTBF { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal DT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MEMBRANCE_TYPE { get; set; }//膜型号
        /// <summary>
        /// 
        /// </summary>
        public string MEMBRANCE_VALIDITY { get; set; }//膜有效期
        /// <summary>
        /// 
        /// </summary>
        public string MILL_WHEEL1 { get; set; }//磨轮 1
        /// <summary>
        /// 
        /// </summary>
        public string MILL_WHEEL2 { get; set; }//磨轮 2
        /// <summary>
        /// 
        /// </summary>
        public string BLADE1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BLADE2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EPOXY_PN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUCTION_NOZZLE { get; set; }//吸嘴
        /// <summary>
        /// 
        /// </summary>
        public string THIMBLE { get; set; }//顶针
        /// <summary>
        /// 
        /// </summary>
        public string DISPENDSING_HEAD { get; set; }//点胶头
        /// <summary>
        /// 
        /// </summary>
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WIRE_PN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CLEAVER { get; set; }//劈刀
        /// <summary>
        /// 
        /// </summary>
        public string MOULD { get; set; }//模具
        /// <summary>
        /// 
        /// </summary>
        public string SUBSTRATE_THICKNESS { get; set; }//基板厚度
        /// <summary>
        /// 
        /// </summary>
        public string MCP { get; set; }//MCP

    }
}