using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_WAFERMAP")]
    public class StripWaferMap
    {
        /// <summary>
        /// 基板编号
        /// </summary>
        [Key]
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 晶圆编号
        /// </summary>
        [Key]
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        [Key]
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        [Key]
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// Strip行
        /// </summary>
        public int? ROWS { get; set; }
        /// <summary>
        /// Strip列
        /// </summary>
        public int? COLUMNS { get; set; }
        /// <summary>
        /// Strip块
        /// </summary>
        public int? BLOCK { get; set; }
        /// <summary>
        /// Strip和Wafer的坐标对应关系
        /// </summary>
        public string TRANSFER_LIST { get; set; }
        /// <summary>
        /// 记录触发事件的用户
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
        /// 设备
        /// </summary>
        public string DEVICE_ID { get; set; }
        /// <summary>
        /// FN Location
        /// </summary>
        public string FNLOC { get; set; }
        /// <summary>
        /// FF Rotation
        /// </summary>
        public string FFROT { get; set; }
        /// <summary>
        /// 芯片层级
        /// </summary>
        public string LAYOUT { get; set; }

        /// <summary>
        /// Strip点位数据
        /// </summary>
        [NoField]
        public string CELL_GRADES { get; set; }
        /// <summary>
        /// 是否修改
        /// </summary>
        [NoField]
        public bool IS_MODIFY { get; set; }
        /// <summary>
        /// 修改后好品数量
        /// </summary>
        [NoField]
        public int? GOOD_QTY { get; set; }
        /// <summary>
        /// 修改后坏品数量
        /// </summary>
        [NoField]
        public int? REJECT_QTY { get; set; }
        /// <summary>
        /// 修改后Dummy数量
        /// </summary>
        [NoField]
        public int? DUMMY_QTY { get; set; }
        /// <summary>
        /// 修改后X_OUT数量
        /// </summary>
        [NoField]
        public int? X_OUT_QTY { get; set; }
        /// <summary>
        /// 工单line类型
        /// </summary>
        [NoField]
        public string LOT_ORDER_LINE { get; set; }
        /// <summary>
        /// 好品标识
        /// </summary>
        [NoField]
        public string EQ_BCEQU { get; set; }
        /// <summary>
        /// 空芯片
        /// </summary>
        [NoField]
        public string EQ_NULBC { get; set; }
        /// <summary>
        /// die集合
        /// </summary>
        [NoField]
        public string BIN_LIST { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        [NoField]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// strip追溯页面的作业方向
        /// </summary>
        [NoField]
        public string PRAXI { get; set; }
        /// <summary>
        /// strip追溯页面的Wafer角度
        /// </summary>
        [NoField]
        public string WAFER_ANGLE { get; set; }
        /// <summary>
        /// 客户编码
        /// </summary>
        public string CUST_ID { get; set; }
    }

    /// <summary>
    /// WAFER_BIN类
    /// </summary>
    public class WaferBinList
    {
        /// <summary>
        /// 原点位置
        /// </summary>
        public string ORLOC { get; set; }
        /// <summary>
        /// Wafer空字符
        /// </summary>
        public string NULBC { get; set; }
        /// <summary>
        /// WaferGood字符串
        /// </summary>
        public string BCEQU { get; set; }
        /// <summary>
        /// Wafer行
        /// </summary>
        public int? ROWCT { get; set; }
        /// <summary>
        /// Wafer列
        /// </summary>
        public int? COLCT { get; set; }
        /// <summary>
        /// Wafer点位数据
        /// </summary>
        public string BIN_LIST { get; set; }
        /// <summary>
        /// 好品标识
        /// </summary>
        public string EQ_BCEQU { get; set; }
        /// <summary>
        /// 空芯片
        /// </summary>
        public string EQ_NULBC { get; set; }
        /// <summary>
        /// FN Location
        /// </summary>
        public string FNLOC { get; set; }
        /// <summary>
        /// FF Rotation
        /// </summary>
        public string FFROT { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUST_ID { get; set; }
        /// <summary>
        /// 原始的BinList
        /// </summary>
        public string ORIGIN_BINLIST { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
    }
    /// <summary>
    /// strip追溯页面 接收前端预览功能传过来的数据
    /// </summary>
    public class StripWaferMapOffset
    {
        /// <summary>
        /// X坐标
        /// </summary>
        public string X { get; set; }
        /// <summary>
        /// Y坐标
        /// </summary>
        public string Y { get; set; }
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 接收前端传过来的Wafer角度
        /// </summary>
        public string WAFER_ANGLE { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        public string DEVICE_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 被选中的Bin信息
        /// </summary>
        public object BIN_SELECTED { get; set; }
        /// <summary>
        /// Wafer坐标所对应的Bin信息
        /// </summary>
        public ConcurrentDictionary<Point, BinInfo> WaferBinPointList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ConcurrentDictionary<Point, Point> LocationToImagMapping { get; set; }
        /// <summary>
        /// WaferGood判断字符串
        /// </summary>
        public List<string> WaferGoodStr { get; set; }
        /// <summary>
        /// 所有被选中的点
        /// </summary>
        public List<BinInfo> SelectedList { get; set; }
    }
    /// <summary>
    /// WaferBin 信息
    /// </summary>
    public class WaferBinInfo
    {
        /// <summary>
        /// 基板编号
        /// </summary>
        public string STRIP_ID { get; set; }
        /// <summary>
        /// X坐标
        /// </summary>
        public int X { get; set; }
        /// <summary>
        /// Y坐标
        /// </summary>
        public int Y { get; set; }
    }
    /// <summary>
    /// strip追溯页面 基板块对应到wafer上的信息
    /// </summary>
    public class DieTraceInfo
    {
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public string WaferId { get; set; }
        /// <summary>
        /// 基板块对应到wafer上的信息
        /// </summary>
        public  ConcurrentDictionary<Point, string> stripTraceMap { get; set; }
    }
    /// <summary>
    /// strip追溯页面 wafer的相关数据
    /// </summary>
    public class WaferInfos
    {
        /// <summary>
        /// 旋转次数
        /// </summary>
        public int theRotationCount { get; set; }
        /// <summary>
        /// waferMap信息
        /// </summary>
        public StripWaferMap waferMapInfo { get; set; }
        /// <summary>
        /// 网页坐标和设备坐标的对应关系
        /// </summary>
        public ConcurrentDictionary<Point, Point> waferImgLocationToEqpLocation { get; set; }
        /// <summary>
        /// 网页坐标和人视角坐标对应关系
        /// </summary>
        public ConcurrentDictionary<Point, Point> waferImgLocationToPerson { get; set; }
    }
    /// <summary>
    /// wafer上的坐标映射
    /// </summary>
    public class WaferTransMap
    {
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public string waferId { get; set; }
        /// <summary>
        /// wafer坐标 图片坐标 =》人视角坐标
        /// </summary>
        public ConcurrentDictionary<Point, Point> waferImgToPersonLocation { get; set; }
        /// <summary>
        /// wafer坐标 图片坐标 =》设备上坐标
        /// </summary>
        public ConcurrentDictionary<Point,Point> waferImgToEqpLocation { get; set; }
    }
}