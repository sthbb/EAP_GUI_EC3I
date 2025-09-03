using System;
using System.Collections.Generic;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("WAFERMAP")]
    public class WebWaferMap
    {
        /// <summary>
        /// 晶圆ID
        /// </summary>
        [Key]
        public String WAFER_ID { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        [Key]
        public String CUST_ID { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        [Key]
        public String VERSION { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public String EQP_ID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public String IDTYP { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String MAPFT { get; set; }
        /// <summary>
        /// 原始角度
        /// </summary>
        public String FNLOC { get; set; }
       /// <summary>
       /// 文件原始角度
       /// </summary>
        public String FFROT { get; set; }
       /// <summary>
       /// 
       /// </summary>
        public String ORLOC { get; set; }
        /// <summary>
        /// Wafer上Pick Die的方向，一共有8种。 一般默认设置成, X-axis, top, increasing(Left->Right
        /// </summary>
        public String PRAXI { get; set; }
        /// <summary>
        /// 设备上设置的Bin Code种类
        /// </summary>
        public String BCEQU { get; set; }
        /// <summary>
        /// Wafer上无法用的边缘不完整Die 
        /// </summary>
        public String NULBC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String RPSEL { get; set; }
        /// <summary>
        /// 参考点1横坐标
        /// </summary>
        public String REFP1_X { get; set; }
        /// <summary>
        /// 参考点1纵坐标
        /// </summary>
        public String REFP1_Y { get; set; }
        /// <summary>
        /// 参考点2横坐标
        /// </summary>
        public String REFP2_X { get; set; }
        /// <summary>
        /// 参考点2纵坐标
        /// </summary>
        public String REFP2_Y { get; set; }
        /// <summary>
        /// 行数
        /// </summary>
        public String ROWCT { get; set; }
        /// <summary>
        /// 列数
        /// </summary>
        public String COLCT { get; set; }
        /// <summary>
        /// 良品颗数
        /// </summary>
        public String PRDCT { get; set; }
        /// <summary>
        /// Wafer上 Start Pick Position
        /// </summary>
        public String STRP_X { get; set; }
        /// <summary>
        /// Wafer上 Start Pick Position
        /// </summary>
        public String STRP_Y { get; set; }

        /// <summary>
        /// 点阵图
        /// 1:绿点 .:空白 其他(常用0):红点
        /// </summary>
        public String BIN_LIST { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public String LOT_ID { get; set; }
        /// <summary>
        /// 芯片型号
        /// </summary>
        public String DEVICE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String MAPFILE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String EVENT_KEY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String EVENT_USER { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public String EVENT_NAME { get; set; }

        /// <summary>
        /// 事件触发时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 设备用的好品编码
        /// </summary>
        public String EQ_BCEQU { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String EQ_NULBC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String ORIGIN_BINLIST { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<WaferDefect> PointInfo { get; set; } 

    }
}
