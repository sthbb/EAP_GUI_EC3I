using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 表WAFERMAP
    /// </summary>
    [DataBase("EAP")]
    [TableName("WAFERMAP")]
    public class WaferMap
    {
        /// <summary>
        /// wafer编号
        /// </summary>
        [Key]
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        [Key]
        public string CUST_ID { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        [Key]
        public int VERSION { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string IDTYP { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAPFT { get; set; }
        /// <summary>
        /// 原始角度
        /// </summary>
        public string FNLOC { get; set; }
        /// <summary>
        /// 文件原始角度
        /// </summary>
        public string FFROT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ORLOC { get; set; }
        /// <summary>
        /// Wafer上Pick Die的方向，一共有8种。 一般默认设置成, X-axis, top, increasing(Left->Right
        /// </summary>
        public string PRAXI { get; set; }
        /// <summary>
        /// 设备上设置的Bin Code种类
        /// </summary>
        public string BCEQU { get; set; }
        /// <summary>
        /// Wafer上无法用的边缘不完整Die
        /// </summary>
        public string NULBC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RPSEL { get; set; }
        /// <summary>
        /// 参考点1横坐标
        /// </summary>
        public string REFP1_X { get; set; }
        /// <summary>
        /// 参考点1纵坐标
        /// </summary>
        public string REFP1_Y { get; set; }
        /// <summary>
        /// 参考点2横坐标
        /// </summary>
        public string REFP2_X { get; set; }
        /// <summary>
        /// 参考点2纵坐标
        /// </summary>
        public string REFP2_Y { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        public int ROWCT { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        public int COLCT { get; set; }
        /// <summary>
        /// 良品颗数
        /// </summary>
        public int PRDCT { get; set; }
        /// <summary>
        /// Wafer上 Start Pick Position
        /// </summary>
        public string STRP_X { get; set; }
        /// <summary>
        /// Wafer上 Start Pick Position
        /// </summary>
        public string STRP_Y { get; set; }
        /// <summary>
        /// 点阵图
        /// 1:绿点 .:空白 其他(常用0):红点
        /// </summary>
        public string BIN_LIST { get; set; }
       /// <summary>
       /// 批次号
       /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 芯片型号
        /// </summary>
        public string DEVICE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAPFILE_ID { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 设备用的好品编码
        /// </summary>
        public string EQ_BCEQU { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EQ_NULBC { get; set; }
        /// <summary>
        /// 原始wafer图
        /// </summary>
        public string ORIGIN_BINLIST { get; set; }
        /// <summary>
        /// 是否对称
        /// </summary>
        public string IS_SYM { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TYPE_ID { get; set; }
        /// <summary>
        /// Y-通过 N1-好品数不一致 N2-BINList不一致 N3-Check中没有信息
        /// </summary>
        public string IS_CHECKED { get; set; }

        /// <summary>
        /// INK 空编码
        /// </summary>
        public string INK_NULBC { get; set; }

        /// <summary>
        /// INK GOOD编码
        /// </summary>
        public string INK_GOODBC { get; set; }

        /// <summary>
        /// INK MARK编码
        /// </summary>
        public string INK_MARKBC { get; set; }

        /// <summary>
        /// INK FAIL编码
        /// </summary>
        public string INK_FAILBC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public string DIE_PART { get; set; }
        /// <summary>
        /// EES页码
        /// </summary>
        [NoField]
        public string RoNo { get; set; }


    }
}
