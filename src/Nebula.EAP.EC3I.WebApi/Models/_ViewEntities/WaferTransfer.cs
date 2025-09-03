using Nebula.EAP.EC3I.WebApi.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 用于strip追溯页面的转移记录的数据导出
    /// </summary>
    public class WaferTransfer
    {
        /// <summary>
        /// 基板编号
        /// </summary>
        public  string STRIP_ID { get; set; }
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public  string WAFER_ID { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 转移点位
        /// </summary>
        public string TRANSFER_POINT { get; set; }
        /// <summary>
        /// 原始点位
        /// </summary>
        public string ORIGIN_POINT { get; set; }
        /// <summary>
        /// 晶圆横坐标
        /// </summary>
        public int WAFER_X { get; set; }
        /// <summary>
        /// 晶圆纵坐标
        /// </summary>
        public int WAFER_Y { get; set; }
        /// <summary>
        /// 基板横坐标
        /// </summary>
        public int STRIP_X { get; set; }
        /// <summary>
        /// 基板纵坐标
        /// </summary>
        public int STRIP_Y { get; set; }
        /// <summary>
        /// 叠芯片层级
        /// </summary>
        public string LAYOUT { get; set; }
    


    }

    /// <summary>
    /// 
    /// </summary>
    public class ExpoerStripTraceData
    {
        /// <summary>
        /// 
        /// </summary>
        public List<StripWaferMap> StripDataList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ConcurrentDictionary<Point, Point> WaferImgToPersonLocation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ConcurrentDictionary<Point, Point> WaferImgToEqpLocation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ConcurrentDictionary<Point, Point> ImagToShowTipsMapping { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ConcurrentDictionary<Point, BinInfo> WaferBinPointList { get; set; }
    }
    /// <summary>
    /// Bin信息类
    /// </summary>
    public class BinInfo
    {
        /// <summary>
        /// 
        /// </summary>
#pragma warning disable S1104 // Fields should not have public accessibility
        public Point MoveToPoint;

        /// <summary>
        /// WaferPoint
        /// </summary>
        public Point WaferPoint;
        /// <summary>
        /// StripPoint
        /// </summary>
        public Point StripPoint;
        /// <summary>
        /// 
        /// </summary>
        public Color FoucColor;
        /// <summary>
        /// 基板编号
        /// </summary>
        public string StripId;
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public string WaferId;
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EventTime;
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EqpId;
        /// <summary>
        /// 列
        /// </summary>
        public int Columns;
        /// <summary>
        /// 行
        /// </summary>
        public int Rows;
#pragma warning restore S1104 // Fields should not have public accessibility
    }
}


