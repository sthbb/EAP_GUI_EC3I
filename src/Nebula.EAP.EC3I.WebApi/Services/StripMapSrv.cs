using MathNet.Numerics.LinearAlgebra.Solvers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Nancy.Json.Simple;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.Utilities;
using Nebula.Next.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.Util.ArrayExtensions;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Quartz.Util;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;
using static NPOI.POIFS.Crypt.CryptoFunctions;
using TimeUtil = Nebula.Next.Common.Utilities.TimeUtil;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// StripMap服务类
    /// </summary>
    public class StripMapSrv: StripMapBase
    {
        readonly UserService _userService;
       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="dataCenter"></param>
        public StripMapSrv(UserService userService,[FromServices] WebQueryCenter dataCenter) : base(dataCenter)
        {
            _userService = userService;
            _dataCenter = dataCenter;
        }

        #region strip统计
        /// <summary>
        /// strip统计页面查询功能
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapSum(string lotId)
        {
            Dictionary<string, object> dic = new() { { "recordsTotal", 0 }, { "recordsFiltered", 0 }, { "list", null }, { "statisData", null }, { CommonConst.ResultKey.IsOk, false }, { CommonConst.ResultKey.Msg, "" }, { "stripeqpinfo", null } };
            try
            {


                // 后台验证
                if (string.IsNullOrWhiteSpace(lotId.Trim()))
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "批次编号不能为空";
                    return dic;
                }

                if (!lotId.Trim().Contains('.') || lotId.Trim().Split('.')[0].Length != 11 || lotId.Trim().Split('.')[1].Length != 3)
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "输入的批次编号不正确";
                    return dic;
                }

                DataTable replay = GetStripMapByLot(lotId);

                if (replay == null || replay.Rows.Count == 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "查询数据不存在";
                    return dic;
                }

                var listStripMap = replay.AsEnumerable().Select(p => new StripMap
                {
                    STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                    LOT_ID = p.Field<string>("LOT_ID"),
                    EQP_ID = p.Field<string>("EQP_ID"),
                    GOOD_QTY = long.Parse(p["GOOD_QTY"].ToString()),
                    REJECT_QTY = long.Parse(p["REJECT_QTY"].ToString()),
                    DUMMY_QTY = long.Parse(p["DUMMY_QTY"].ToString()),
                    //X_OUT_QTY = p.Field<long>("X_OUT_QTY"),
                    CURR_PASS = p.Field<string>("CURR_PASS"),
                    TOTAL_PASS = p.Field<string>("TOTAL_PASS"),

                    ROWS = long.Parse(p["ROWS"].ToString()),
                    COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                    BLOCK = long.Parse(p["BLOCK"].ToString()),

                    CELL_GRADES = p.Field<string>("CELL_GRADES"),
                    FILE_NAME = p.Field<string>("FILE_NAME"),
                    EVENT_USER = p.Field<string>("EVENT_USER"),
                    EVENT_NAME = p.Field<string>("EVENT_NAME"),
                    //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                    EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                    MODEL_ID = p.Field<string>("MODEL_ID"),  // EQP[table]
                    EQP_TYPE = p.Field<string>("EQP_TYPE"),
                }).ToList();

                List<string> lstStripEqpIDs = listStripMap.Select(p => p.EQP_ID).Except(new List<string> { CommonConst.EQPName.FH_2D_001, CommonConst.EQPName.C1400_0001 }).Distinct().ToList();

                GetStripEqpInfoByLot(lotId, "", lstStripEqpIDs, out var mesState, out var currPass, out var totalPass, out var modelId, out var eqpType,
                    out var lotOrderLine, out var stripEqp, out var mixFlag, out var lstClotEqps, out var lstStripEqp);

                GetColorMapping(modelId, currPass, totalPass, eqpType, lotOrderLine, lstStripEqp, out var drawColorMap, out var goodCode, out var dummyCode, out var goodCodeLastStep, out var specialGoodLastStep);

                StripEqpParam lotStripEqpInfo = new ()
                {
                    lot_CurrEqpType = eqpType,
                    lot_CurrModelId = modelId,
                    lot_CurrPass = currPass,
                    lot_TotalPass = totalPass,
                    lot_LotOrderLine = lotOrderLine,
                    lot_StripEqpId = stripEqp,
                    lot_IsMultiMixFlag = mixFlag
                };

                int totalGoodQty = 0;
                int totalRejectQty = 0;
                int totalDummyQty = 0;
                int totalXOutQty = 0;
                int totalNoDieQty = 0;

                listStripMap.ForEach(map =>
                {
                    //若上一站的GoodDefectCode不为当前站的DummyDefectCode，则替换上一站的GoodDefectCode为当站的DummyDefectCode，主要针对MultiMix的情况
                    if (goodCodeLastStep != dummyCode && (eqpType == CommonConst.EQP_TYPE.DieBond || eqpType == CommonConst.EQP_TYPE.WireBond)
                            && (map.EQP_TYPE != eqpType || map.CURR_PASS != currPass))
                    {
                        var lstCodes = map.CELL_GRADES.Split(',').ToList();
                        lstCodes = lstCodes.ConvertAll(bin => (bin == goodCodeLastStep || bin == specialGoodLastStep) ? dummyCode : bin);
                        map.CELL_GRADES = string.Join(",", lstCodes);
                    }

                    var codes = map.CELL_GRADES.Split(',').Distinct().Except(new List<string> { dummyCode, goodCode, CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                    bool existNoDie_200 = false;
                    bool existNoDie_300 = false;
                    if (codes.Contains(CommonConst.DefectCode.CODE_200)) existNoDie_200 = true;
                    if (codes.Contains(CommonConst.DefectCode.CODE_300)) existNoDie_300 = true;

                    map.GOOD_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == goodCode || (p.StartsWith("8") && p.Length == 3 && !eqpType.Equals(CommonConst.EQP_TYPE.DieBond)));
                    map.X_OUT_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.X_OUT);
                    map.DUMMY_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == dummyCode);
                    if (existNoDie_200 && existNoDie_300)
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_200)
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_300)
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.NODIE);
                    map.REJECT_QTY = map.CELL_GRADES.Split(',').ToList().Count - map.GOOD_QTY - map.X_OUT_QTY - map.NODIE_QTY - map.DUMMY_QTY;

                    if (CommonConst.Models.LASER.Equals(map.MODEL_ID) && dummyCode == CommonConst.DefectCode.CODE_100)
                    {
                        totalGoodQty += (int)map.DUMMY_QTY;
                        totalRejectQty += (int)map.REJECT_QTY;
                        totalNoDieQty += (int)map.NODIE_QTY;
                        totalXOutQty += (int)map.X_OUT_QTY;
                        totalDummyQty = 0;
                    }
                    else
                    {
                        if (map.EVENT_NAME != CommonConst.EVENT_NAME.StripIn) totalGoodQty += (int)map.GOOD_QTY;
                        totalRejectQty += (int)map.REJECT_QTY;
                        totalNoDieQty += (int)map.NODIE_QTY;
                        totalXOutQty += (int)map.X_OUT_QTY;
                        totalDummyQty += (int)map.DUMMY_QTY;
                        //StripIn状态下，Good数量算为Dummy数量
                        if (map.EVENT_NAME == CommonConst.EVENT_NAME.StripIn) totalDummyQty += (int)map.GOOD_QTY;

                    }
                });

                var listStripMapFnl = (from obj in listStripMap
                                       orderby obj.STRIP_ID ascending
                                       select new
                                       {
                                           obj.STRIP_ID,
                                           obj.FILE_NAME,
                                           obj.LOT_ID,
                                           obj.EQP_ID,
                                           obj.GOOD_QTY,
                                           obj.DUMMY_QTY,
                                           obj.REJECT_QTY,
                                           obj.NODIE_QTY,
                                           obj.X_OUT_QTY,
                                           CURR_PASS = (CommonConst.EQP_TYPE.DieBond.Equals(eqpType) || CommonConst.EQP_TYPE.WireBond.Equals(eqpType)) ? obj.CURR_PASS : currPass,
                                           TOTAL_PASS = (CommonConst.EQP_TYPE.DieBond.Equals(eqpType) || CommonConst.EQP_TYPE.WireBond.Equals(eqpType)) ? obj.TOTAL_PASS : totalPass,
                                           obj.EQP_TYPE,
                                           CURR_SITE = string.IsNullOrEmpty(eqpType) ? obj.EQP_TYPE : eqpType,
                                           MES_STATE = mesState,
                                           obj.EVENT_USER,
                                           obj.EVENT_NAME,
                                           obj.EVENT_TIME
                                       }).ToList();

                var statisData = new StripQueryStatisData()
                {
                    totalGoodQty = totalGoodQty,
                    totalRejectQty = totalRejectQty,
                    totalNoDieQty = totalNoDieQty,
                    totalXOutQty = totalXOutQty,
                    totalDummyQty = totalDummyQty
                };

                dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",listStripMapFnl.Count},
                            { "recordsFiltered", listStripMapFnl.Count},
                            { "list", listStripMapFnl },
                            { "statisData", statisData},
                            { "stripeqpinfo", lotStripEqpInfo },
                            { CommonConst.ResultKey.IsOk, true}
                        };
                dic[CommonConst.ResultKey.IsOk] = true;
                return dic;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 整批stripout
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> StripMapStripManualOut(StripPageV param)
        {
            Dictionary<string, object> dic = new()
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, ""}
            };

            try
            {
                //避免缓存和实际状态不一致，手动StripOut时重新从数据库里拉取StripIn状态的StripId
                var lstStripId = GetWEBQueryData("GetStripList", "V200_0011", ("LOT_ID", param.LOT_ID)).ToList<Strip>();

                //Plasma不需要考虑StripIn,因为机台只有StripOut
                if (param.EQP_TYPE != CommonConst.EQP_TYPE.WB_Plasma && param.EQP_TYPE != CommonConst.EQP_TYPE.MD_Plasma && param.EQP_TYPE != CommonConst.EQP_TYPE.FC_Plasma
                    && param.EQP_TYPE != CommonConst.EQP_TYPE.Mold && param.EQP_TYPE != CommonConst.EQP_TYPE.BallMount)
                {
                    lstStripId = lstStripId.Where(p => p.EVENT_NAME == CommonConst.EVENT_NAME.StripIn).ToList();
                }
                //从STRIP_MAP表中拿到对应批次号下的所有STRIP_MAP信息
                List<StripMap> listStripMap = GetWEBQueryData("GetStripMapByLot", _dataCenter.GetDefaultVer(), ("LOT_ID", param.LOT_ID)).ToList<StripMap>();
                //用来暂存 需要更新的STRIP_MAP信息
                var stripMapList = new List<StripMap>();
                lstStripId.ForEach(strip =>
                {
                    StripMap stripMap = listStripMap.FirstOrDefault(p => p.STRIP_ID == strip.STRIP_ID);
                    //20220519
                    string stripOutEqpId = stripMap.EQP_TYPE == param.EQP_TYPE && stripMap.CURR_PASS == param.CURR_PASS ? stripMap.EQP_ID : param.EQP_ID;

                    if (!string.IsNullOrEmpty(stripOutEqpId))
                    {
                        stripMapList.Add(new StripMap
                        {
                            STRIP_ID = stripMap.STRIP_ID,
                            LOT_ID = param.LOT_ID,
                            //CURR_PASS = param.CURR_PASS,
                            CURR_PASS = stripMap.CURR_PASS,
                            //TOTAL_PASS = param.TOTAL_PASS,
                            TOTAL_PASS = stripMap.TOTAL_PASS,
                            EQP_ID = stripOutEqpId,
                            GOOD_QTY = stripMap.GOOD_QTY,
                            REJECT_QTY = stripMap.REJECT_QTY ?? 0 + stripMap.NODIE_QTY ?? 0,
                            DUMMY_QTY = stripMap.DUMMY_QTY,
                            X_OUT_QTY = stripMap.X_OUT_QTY,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripManualOut,
                            EVENT_USER = param.EVENT_USER,
                        });
                    }
                });
                var res = UpdateStripEventStripOut(stripMapList);
                if (res > 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic[CommonConst.ResultKey.Msg] = "操作成功";
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "没有基板需要手动StripOut";
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 单条StripOut
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> SingleStripMapStripManualOut(string stripId, string userId)
        {
            Dictionary<string, object> dic = new() { { CommonConst.ResultKey.IsOk, false }, { CommonConst.ResultKey.Msg, "" } };
            try
            {
                //避免缓存和实际状态不一致，手动StripOut时重新从数据库里拉取StripIn状态的StripId
                var strip = tnt.Select<Strip>(("STRIP_ID", stripId)).FirstOrDefault();
                if (strip.EVENT_NAME == CommonConst.EVENT_NAME.StripIn)
                {
                    var stripMap = new List<StripMap>
                    {
                        new StripMap
                        {
                            LOT_ID = strip.LOT_ID,
                            STRIP_ID = strip.STRIP_ID,
                            CURR_PASS = strip.CURR_PASS,
                            TOTAL_PASS = strip.TOTAL_PASS,
                            EQP_ID = strip.EQP_ID,
                            GOOD_QTY = strip.GOOD_QTY,
                            REJECT_QTY = strip.REJECT_QTY ?? 0 + strip.NODIE_QTY ?? 0,
                            DUMMY_QTY = strip.DUMMY_QTY,
                            X_OUT_QTY = strip.X_OUT_QTY,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripManualOut,
                            EVENT_USER = userId,
                            EVENT_TIME = TimeUtil.GetNowDateTime_DateTime()
                        }
                    };
                    var res = UpdateStripEventStripOut(stripMap);

                    if (res > 0)
                    {
                        dic[CommonConst.ResultKey.IsOk] = true;
                        dic[CommonConst.ResultKey.Msg] = "操作成功";
                    }
                    else
                    {
                        dic[CommonConst.ResultKey.IsOk] = false;
                        dic[CommonConst.ResultKey.Msg] = "没有基板需要手动StripOut";
                    }
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "该条Strip已经不是StripIn状态，无法手动StripOut！";
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        #endregion


        #region strip履历
        /// <summary>
        /// 根据查询条件查询基板的履历
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripHistModifyRecords(StripPageV param)
        {
            Dictionary<string, object> dictionary = new()
            {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null }
            };
            Dictionary<string, object> dic = dictionary;
            try
            {
                /***
                //DataTable dt = GetWEBQueryData("GetStripList", "0024", ("STRIP_ID", param.STRIP_ID), 
                //                                                                ("LOT_ID", param.LOT_ID), 
                //                                                                ("MODEL_ID", param.MODEL_ID), 
                //                                                                ("EQP_TYPE", param.EQP_TYPE), 
                //                                                                ("EQP_ID", param.EQP_ID), 
                //                                                                ("EVENT_NAME", param.EVENT_NAME), 
                //                                                                ("EVENT_TIME_START", param.EVENT_TIME_START), ("EVENT_TIME_END", param.EVENT_TIME_END),
                //                                                                ("CURR_PAGE", param.CURR_PAGE), ("PAGE_SIZE", param.PAGE_SIZE)
                //                                                                ); ***/
                var dt = GetWEBQueryData("GetStripList", "V200_0025", ("STRIP_ID", param.STRIP_ID),
                                                                               ("LOT_ID", param.LOT_ID),
                                                                               ("MODEL_ID", param.MODEL_ID),
                                                                               ("EQP_TYPE", param.EQP_TYPE),
                                                                               ("EQP_ID", param.EQP_ID),
                                                                               ("CURR_PASS", param.CURR_PASS),
                                                                               ("EVENT_NAME", param.EVENT_NAME),
                                                                               ("EVENT_TIME_START", param.EVENT_TIME_START), ("EVENT_TIME_END", param.EVENT_TIME_END)
                                                                               ).ToList<StripMap>();
                //查该批次的行列块数据 计算一个基板有多少基板块

                var data = dt.AsEnumerable().Select(p => new StripMap
                {
                    STRIP_ID = p.STRIP_ID,    // STRIP[table]
                    LOT_ID = p.LOT_ID,
                    EQP_ID = p.EQP_ID,
                    GOOD_QTY = p.GOOD_QTY,
                    REJECT_QTY =p.REJECT_QTY,
                    DUMMY_QTY = p.DUMMY_QTY,
                    X_OUT_QTY = p.X_OUT_QTY,
                    NODIE_QTY = p.ROWS*p.COLUMNS*p.BLOCK -p.GOOD_QTY-p.REJECT_QTY-p.DUMMY_QTY-p.X_OUT_QTY ,//数据库里没有NoDie字段，该数据只能通过计算得出
                    CURR_PASS = p.CURR_PASS,
                    TOTAL_PASS =p.TOTAL_PASS,
                    FILE_NAME = p.FILE_NAME,
                    EVENT_USER = p.EVENT_USER,
                    EVENT_NAME = p.EVENT_NAME,
                    EVENT_TIME = p.EVENT_TIME,
                }).ToList();
                var listStripMapHist = data.OrderBy(o => o.STRIP_ID).Skip(param.START).Take(param.PAGE_SIZE).ToList();
                object listStripId = new();

                if (listStripMapHist != null && listStripMapHist.Count > 0)
                {
                    listStripId = (from obj in listStripMapHist orderby obj.STRIP_ID descending select new { obj.STRIP_ID }).ToList();
                }

                dic = new Dictionary<string, object>
                {
                    { "recordsTotal",data.Count},
                    { "recordsFiltered", data.Count},
                    { "list", listStripMapHist },
                    { "listStripId", listStripId}
                };
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 根据基板编号获取StripMap履历
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapHistByStripID(StripV param)
        {
            Dictionary<string, object> dic = new()
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null},
                { "list", null}
            };
            try
            {
                DataTable dtMesLot = GetWEBQueryData("GetMesLotInfo", "V200_0002", ("LOT_ID", param.LOT_ID));
                var lstMesLot = dtMesLot.AsEnumerable().Select(p => p.Field<string>("LOT_ORDER_LINE")).ToList();
                string lotOrderLine = ConvertNullToEmpty(lstMesLot.FirstOrDefault());

                DataTable dt = GetWEBQueryData("GetStripMapHistList", "V200_0002", ("STRIP_ID", param.STRIP_ID));
                List<StripMap> lstMap = dt.AsEnumerable().Select(p => new StripMap
                {
                    STRIP_ID = p.Field<string>("STRIP_ID"),
                    EQP_ID = p.Field<string>("EQP_ID"),
                    MODEL_ID = p.Field<string>("MODEL_ID"),
                    EQP_TYPE = p.Field<string>("EQP_TYPE"),
                    ROWS = long.Parse(p["ROWS"].ToString()),
                    COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                    BLOCK = long.Parse(p["BLOCK"].ToString()),
                    CELL_GRADES = p.Field<string>("CELL_GRADES"),
                    EVENT_USER = p.Field<string>("EVENT_USER"),
                    EVENT_NAME = p.Field<string>("EVENT_NAME"),
                    EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                    CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                    TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS"))
                }).OrderBy(x => x.EVENT_TIME).ToList();

                List<ModifyRecordsStripMapHist> list = new ();
                lstMap.ForEach(p =>
                {
                    GetColorMapping(p.MODEL_ID, p.CURR_PASS, p.TOTAL_PASS, lotOrderLine, out var dummyCode, out var goodCode, out var colormapping);
                    if (CommonConst.DefectCode.VARIABLE_GOOD.Equals(goodCode))
                    {
                        var cellGradesCode = p.CELL_GRADES.Split(',').FirstOrDefault(x => x.Length == 3);
                        if (cellGradesCode != null)
                        {
                            colormapping.TryRemove(CommonConst.DefectCode.VARIABLE_GOOD, out var color);
                            colormapping.TryAdd(cellGradesCode, color);
                        }
                    }
                    var obj = new ModifyRecordsStripMapHist()
                    {
                        StripMap = p,
                        colormapping = colormapping
                    };
                    list.Add(obj);
                });
                dic[CommonConst.ResultKey.IsOk] = true;
                list = list.OrderByDescending(e => e.StripMap.EVENT_TIME).ToList();
                dic["list"] = list;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        #endregion

        #region strip批次修改
        /// <summary>
        /// strip批次修改页面 查询功能
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="iStart"></param>
        /// <param name="iLen"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapEditByLot(string lotId, int iStart, int iLen)
        {
            StripQueryStatisData statisData = new(){
                totalGoodQty = 0,
                totalRejectQty = 0,
                totalNoDieQty = 0,
                totalXOutQty = 0,
                totalDummyQty = 0
            };

            Dictionary<string, object> dic = new() { { "recordsTotal", 0 }, { "recordsFiltered", 0 }, { "list", null }, { "statisData", statisData } };
            
            DataTable replay = GetStripMapByLot(lotId);

            if (replay == null || replay.Rows.Count == 0)
            {
                /***
                 * ExceptionMsgBox.This.ShowMessageBox(MessageType.Warning, "查询数据不存在", this.Text);
                 * ***/
                return dic;   // Todo1
            }

            // 编辑窗口数据生成 Todo可放到双击打开编辑窗口时
            /***
             * GetStripEqpInfoByLot(txtLotID_Query.Text.Trim().ToUpper(), lstStrip_EQPIDs);
             * **/
            List<StripEqp> lstStripEqp = GetLstStripEqp(lotId);

            #region GetStripEqpInfoByLot
            string lot_MesLotState, lot_CurrPass, lot_TotalPass, lot_CurrEqpType, lot_CurrModelId, lot_LotOrderLine, lot_StripEqpId;
            bool lot_IsMultiMixFlag;
            GetStripEqpInfoByLot(lstStripEqp, lotId, out lot_MesLotState, out lot_CurrPass, out lot_TotalPass, out lot_CurrModelId, out lot_CurrEqpType, out lot_LotOrderLine, out lot_StripEqpId, out lot_IsMultiMixFlag);
            #endregion

            var listStripMap = replay.ToList<StripMap>();
            /***
             * List<string> lstStrip_EQPIDs = listStripMap.Select(p => p.EQP_ID).Except(new List<string> { CommonConst.EQPName.FH_2D_001, CommonConst.EQPName.C1400_0001 }).Distinct().ToList();
             * **/
            // 放前台去处理  
            int totalGoodQty = 0;/*** totalGoodQty + (int)map.DUMMY_QTY;**/
            int totalRejectQty = 0;/*** totalRejectQty + (int)map.REJECT_QTY;***/ 
            int totalNoDieQty = 0;/***totalNoDieQty + (int)map.NODIE_QTY;***/
            int totalXOutQty = 0;/*** totalXOutQty + (int)map.X_OUT_QTY;***/
            int totalDummyQty = 0;

            StatisQty(lot_CurrPass, lot_TotalPass, lot_CurrEqpType, lot_CurrModelId, listStripMap, ref totalGoodQty, ref totalRejectQty, ref totalNoDieQty, ref totalXOutQty, ref totalDummyQty);

            var listStripMapFnl = (from obj in listStripMap
                                   orderby obj.STRIP_ID ascending
                                   select new
                                   {
                                       obj.STRIP_ID,
                                       obj.FILE_NAME,
                                       obj.LOT_ID,
                                       obj.EQP_ID,
                                       obj.GOOD_QTY,
                                       obj.DUMMY_QTY,
                                       obj.REJECT_QTY,
                                       obj.NODIE_QTY,
                                       obj.X_OUT_QTY,
                                       CURR_PASS = (CommonConst.EQP_TYPE.DieBond.Equals(lot_CurrEqpType) || CommonConst.EQP_TYPE.WireBond.Equals(lot_CurrEqpType)) ? obj.CURR_PASS : lot_CurrPass,
                                       TOTAL_PASS = (CommonConst.EQP_TYPE.DieBond.Equals(lot_CurrEqpType) || CommonConst.EQP_TYPE.WireBond.Equals(lot_CurrEqpType)) ? obj.TOTAL_PASS : lot_TotalPass,
                                       obj.EQP_TYPE,
                                       obj.MODEL_ID,
                                       CURR_SITE = string.IsNullOrEmpty(lot_CurrEqpType) ? obj.EQP_TYPE : lot_CurrEqpType,
                                       MES_STATE = lot_MesLotState,
                                       obj.EVENT_USER,
                                       obj.EVENT_NAME,
                                       obj.EVENT_TIME
                                   }).ToList();

            statisData = new StripQueryStatisData()
            {
                totalGoodQty = totalGoodQty,
                totalRejectQty = totalRejectQty,
                totalNoDieQty = totalNoDieQty,
                totalXOutQty = totalXOutQty,
                totalDummyQty = totalDummyQty
            };

            var stripMapList = listStripMapFnl.Skip(iStart == 1 ? 0 : ((iStart - 1) * iLen)).Take(iLen).ToList();

            dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",listStripMapFnl.Count},
                            { "recordsFiltered", listStripMapFnl.Count},
                            { "list", stripMapList },
                            { "statisData", statisData}
                        };
            return dic;
        }

        /// <summary>
        /// strip批次修改页面 修改功能
        /// </summary>
        /// <param name="stripMap"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> StripMapEditByLot(StripMapMdfV stripMap,string UserId)
        {
            var dic = new Dictionary<string, object>
            {
                { "actionResult",false},
                { "resultMsg", ""}
            };
            var transactionHelper = new TransactionHelper();

            string GoodDefectCode = string.Empty;
            string DummyDefectCode = string.Empty;
            string goodDefectCode_LastStep_MultiMix = string.Empty;
            string specialGoodDefetCode_LastStep_MultiMix = string.Empty;

            GetColorMapping(stripMap.MODEL_ID, stripMap.CURR_PASS, stripMap.TOTAL_PASS, stripMap.EQP_TYPE, stripMap.LOT_ID, ref GoodDefectCode, ref DummyDefectCode, ref goodDefectCode_LastStep_MultiMix, ref specialGoodDefetCode_LastStep_MultiMix);

            if (string.IsNullOrEmpty(GoodDefectCode) || string.IsNullOrEmpty(DummyDefectCode))
            {
                dic = new Dictionary<string, object>
                {
                    { "actionResult", false },
                    { "resultMsg", "未查询到DummyCode或者GoodCode，请确认站别是否正确！"}
                };
                return dic;
            }


            List<StripEqp> lstStripEqp = GetLstStripEqp(stripMap.LOT_ID);

            #region GetStripEqpInfoByLot
            GetStripEqpInfoByLot(lstStripEqp, stripMap.LOT_ID, out var lot_MesLotState, out var lot_CurrPass, out var lot_TotalPass, out var lot_CurrModelId, out var lot_CurrEqpType, out var lot_LotOrderLine, out var lot_StripEqpId, out var lot_IsMultiMixFlag);
            #endregion


            string time_key = TimeUtil.GetNowDateTime_20();
            DateTime date_now = TimeUtil.GetNowDateTime_DateTime();
            string from_code = string.Empty;
            string to_code = string.Empty;
            switch (stripMap.FROM_DEFECT_CODE)
            {
                case CommonConst.DefectCodeDesc.GOOD:
                    from_code = GoodDefectCode;
                    break;
                case CommonConst.DefectCodeDesc.DUMMY:
                    from_code = DummyDefectCode;
                    break;
            }
            switch (stripMap.TO_DEFECT_CODE)
            {
                case CommonConst.DefectCodeDesc.GOOD:
                    to_code = GoodDefectCode;
                    break;
                case CommonConst.DefectCodeDesc.DUMMY:
                    to_code = DummyDefectCode;
                    break;
                case CommonConst.DefectCodeDesc.REJECT:
                    to_code = CommonConst.DefectCode.REJECT;
                    break;
            }

            DataTable replay = GetStripMapByLot(stripMap.LOT_ID);

            if (replay == null || replay.Rows.Count == 0 || replay is null)
            { 
                /*** ExceptionMsgBox.This.ShowMessageBox(MessageType.Warning, "查询数据不存在", this.Text); //查询的批次信息不存在***/
                return dic;
            }

            var listStripMap = replay.ToList<StripMap>()
                                    .Where(v=>v.STRIP_ID == stripMap.STRIP_ID)
                                    .Select(v=>v)
                                    .ToList();

            var isSuccess = false;
            int skipFromCode = 0;
            for (int i = 0; i < listStripMap.Count; i++)
            {
                var map = listStripMap[i];

                //基板块状态码空值处理,否则会导致参与计算后的值为空
                ConvertNullDefectCodeToZero(map);

                if (stripMap.FROM_DEFECT_CODE == "ALL")
                {
                    if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.GOOD)
                    {
                        map.GOOD_QTY = map.ROWS * map.COLUMNS * map.BLOCK - map.X_OUT_QTY - map.NODIE_QTY;
                        map.DUMMY_QTY = map.REJECT_QTY = 0;
                    }
                    else if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.DUMMY)
                    {
                        map.DUMMY_QTY = map.ROWS * map.COLUMNS * map.BLOCK - map.X_OUT_QTY - map.NODIE_QTY;
                        map.GOOD_QTY = map.REJECT_QTY = 0;
                    }
                    else if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.REJECT)
                    {
                        map.REJECT_QTY = map.ROWS * map.COLUMNS * map.BLOCK - map.X_OUT_QTY - map.NODIE_QTY;
                        map.GOOD_QTY = map.DUMMY_QTY = 0;
                    }

                    if (string.IsNullOrEmpty(DummyDefectCode) && CommonConst.Models.LASER.Equals(map.MODEL_ID))
                    {
                        var laserCodes = map.CELL_GRADES.Split(',').Distinct().Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                        if (laserCodes.Contains(CommonConst.DefectCode.CODE_100) && laserCodes.Contains(CommonConst.DefectCode.CODE_200))
                            DummyDefectCode = CommonConst.DefectCode.CODE_100;
                        else
                            DummyDefectCode = laserCodes.FirstOrDefault(p => p.Length == 3)?.ToString();
                    }

                    string tempBinCode = string.Empty;
                    var codes = map.CELL_GRADES.Split(',').Distinct().Except(new List<string> { DummyDefectCode, GoodDefectCode, CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                    bool existNoDie_200 = false;
                    bool existNoDie_300 = false;
                    if (codes.Contains(CommonConst.DefectCode.CODE_200)) existNoDie_200 = true;
                    if (codes.Contains(CommonConst.DefectCode.CODE_300)) existNoDie_300 = true;

                    map.CELL_GRADES.Split(',').ToList().ForEach(bin =>
                    {
                        if (bin == CommonConst.DefectCode.X_OUT || (existNoDie_200 && bin == CommonConst.DefectCode.CODE_200) || (existNoDie_300 && bin == CommonConst.DefectCode.CODE_300) || bin == CommonConst.DefectCode.REJECT || bin == CommonConst.DefectCode.NODIE)     //跳过X-OUT 、NODIE 、R
                            tempBinCode = tempBinCode + bin + ",";
                        else
                            tempBinCode = tempBinCode + to_code + ",";
                    });
                    map.CELL_GRADES = tempBinCode.Substring(0, tempBinCode.Length - 1);
                }
                else
                {
                    if (!map.CELL_GRADES.Split(',').Distinct().ToList().Contains(from_code)) {
                        skipFromCode++;
                        continue;
                    } 
                    string tempBinCode = string.Empty;
                    map.CELL_GRADES.Split(',').ToList().ForEach(bin =>
                    {
                        if (bin == from_code || (!stripMap.EQP_TYPE.Equals(CommonConst.EQP_TYPE.DieBond) && stripMap.FROM_DEFECT_CODE == CommonConst.DefectCodeDesc.GOOD && bin.Length == 3 && bin.StartsWith("8")))
                            tempBinCode = tempBinCode + to_code + ",";
                        else
                            tempBinCode = tempBinCode + bin + ",";
                    });
                    map.CELL_GRADES = tempBinCode.Substring(0, tempBinCode.Length - 1);

                    if (stripMap.FROM_DEFECT_CODE == CommonConst.DefectCodeDesc.GOOD)
                    {
                        if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.DUMMY)
                            map.DUMMY_QTY += map.GOOD_QTY;
                        else if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.REJECT)
                            map.REJECT_QTY += map.GOOD_QTY;

                        map.GOOD_QTY = 0;

                    }
                    else if (stripMap.FROM_DEFECT_CODE == CommonConst.DefectCodeDesc.DUMMY)
                    {
                        if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.GOOD)
                            map.GOOD_QTY +=  map.DUMMY_QTY;
                        else if (stripMap.TO_DEFECT_CODE == CommonConst.DefectCodeDesc.REJECT)
                            map.REJECT_QTY +=  map.DUMMY_QTY;

                        map.DUMMY_QTY = 0;
                    }
                }

                Strip strip = tnt.Select<Strip>(("STRIP_ID", map.STRIP_ID)).FirstOrDefault();
                var stripMap_1 = tnt.Select<StripMap>((("STRIP_ID", map.STRIP_ID))).FirstOrDefault();

                //不知道为什么要这样计算
                var eqpId = (map.EQP_TYPE == lot_CurrEqpType && map.CURR_PASS == lot_CurrPass) || string.IsNullOrWhiteSpace(lot_StripEqpId) ? map.EQP_ID : lot_StripEqpId;

                var stripHist = new StripHist();
                var stripForUpdata = new Strip();
                var stripMapForUpdata = new StripMap();
                var stripMapHist = new StripMapHist();

                #region 往STRIP_HIST表里插入数据
                stripHist.TIME_KEY = time_key;
                stripHist.STRIP_ID = strip.STRIP_ID;
                stripHist.LOT_ID = strip.LOT_ID;
                stripHist.EQP_ID = eqpId;
                stripHist.GOOD_QTY = map.GOOD_QTY;
                stripHist.REJECT_QTY = map.REJECT_QTY;
                stripHist.DUMMY_QTY = map.NODIE_QTY + map.DUMMY_QTY;
                stripHist.X_OUT_QTY = map.X_OUT_QTY;
                stripHist.CURR_PASS = lot_CurrPass;
                stripHist.TOTAL_PASS = lot_TotalPass;
                stripHist.EVENT_DESC = "";
                stripHist.EVENT_USER = UserId;
                stripHist.EVENT_NAME = CommonConst.EVENT_NAME.StripModify;
                stripHist.EVENT_TIME = date_now;
                stripHist.FILE_NAME = strip.FILE_NAME;
                transactionHelper.AddInsertTrans<StripHist>(stripHist);
                #endregion 

                #region 更新STRIP表的数据
                stripForUpdata.EQP_ID = eqpId;
                stripForUpdata.GOOD_QTY = map.GOOD_QTY;
                stripForUpdata.REJECT_QTY = map.REJECT_QTY;
                stripForUpdata.DUMMY_QTY = map.NODIE_QTY + map.DUMMY_QTY;
                stripForUpdata.X_OUT_QTY = map.X_OUT_QTY;
                stripForUpdata.CURR_PASS = lot_CurrPass;
                stripForUpdata.TOTAL_PASS = lot_TotalPass;
                stripForUpdata.EVENT_USER = UserId;
                stripForUpdata.EVENT_NAME = CommonConst.EVENT_NAME.StripModify;
                stripForUpdata.EVENT_TIME = date_now;
                //必传主键
                stripForUpdata.STRIP_ID = map.STRIP_ID;
                //不传以下参数会默认更新为空数据
                stripForUpdata.LOT_ID = map.LOT_ID;
                transactionHelper.AddUpdateTrans<Strip>(stripForUpdata);
                #endregion 

                #region  往STRIP_MAP_HIST表里插入数据
                stripMapHist.TIME_KEY = time_key;
                stripMapHist.STRIP_ID = map.STRIP_ID;
                stripMapHist.EQP_ID = eqpId;
                stripMapHist.ORIG_LOCATION = stripMap_1.ORIG_LOCATION;
                stripMapHist.ROWS = stripMap_1.ROWS;
                stripMapHist.COLUMNS = stripMap_1.COLUMNS;
                stripMapHist.BLOCK = stripMap_1.BLOCK;
                stripMapHist.CELL_STATES = stripMap_1.CELL_STATES;
                stripMapHist.CELL_GRADES = map.CELL_GRADES;
                stripMapHist.EVENT_USER = UserId;
                stripMapHist.EVENT_NAME = stripMap_1.EVENT_NAME;
                stripMapHist.EVENT_TIME = date_now;
                stripMapHist.FILE_NAME = stripMap_1.FILE_NAME;
                stripMapHist.CURR_PASS = lot_CurrPass;
                stripMapHist.TOTAL_PASS = lot_TotalPass;
                transactionHelper.AddInsertTrans<StripMapHist>(stripMapHist);
                #endregion 

                #region 更新STRIP_MAP表的数据
                stripMapForUpdata.EQP_ID = eqpId;
                stripMapForUpdata.CURR_PASS = lot_CurrPass;
                stripMapForUpdata.TOTAL_PASS = lot_TotalPass;
                stripMapForUpdata.CELL_GRADES = map.CELL_GRADES;
                stripMapForUpdata.EVENT_USER = UserId;
                stripMapForUpdata.EVENT_NAME = CommonConst.EVENT_NAME.StripModify;
                stripMapForUpdata.EVENT_TIME = date_now;
                //必传主键
                stripMapForUpdata.STRIP_ID = map.STRIP_ID;
                //不传以下参数会默认更新为空数据
                stripMapForUpdata.ROWS = map.ROWS;
                stripMapForUpdata.COLUMNS = map.COLUMNS;
                stripMapForUpdata.BLOCK = map.BLOCK;
                transactionHelper.AddUpdateTrans<StripMap>(stripMapForUpdata);
                #endregion

                #region 处理带标识的CELL_GRADES
                var originalStripMap = tnt.Select<StripMap>(("STRIP_ID", map.STRIP_ID)).FirstOrDefault();
                var stripDefectCodeMap = tnt.Select<StripDefectCodeMap>(
                        ("STRIP_ID", map.STRIP_ID),
                        ("LOT_ID", map.LOT_ID),
                        ("EQP_ID", eqpId)).FirstOrDefault();
                var allCellGrades = null == stripDefectCodeMap ? map.CELL_GRADES : stripDefectCodeMap.CELL_DEFECTCODE;
                var allCellGradeArr = allCellGrades.Split(",");

                //处理Bin状态
                var oldCellGrades = originalStripMap.CELL_GRADES.Split(",");
                var newCellGrades = map.CELL_GRADES.Split(",");
                var waitResList = newCellGrades.Where((v, i) => {
                    var temp = v;
                    if (v == GoodDefectCode
                        && (CommonConst.DefectCode.X_OUT.Equals(oldCellGrades[i])
                            || CommonConst.DefectCode.REJECT.Equals(oldCellGrades[i])
                            || CommonConst.DefectCode.NODIE.Equals(oldCellGrades[i])
                            )
                        )
                    {
                        //同一个点，坏改好，需要把不良记录标志为失效 
                        allCellGradeArr[i] = CommonConst.DefectCode.STRIP_DEFECTCODE_MAP_INVALID;
                    }
                    else if (CommonConst.DefectCode.REJECT.Equals(newCellGrades[i])
                        && !CommonConst.DefectCode.REJECT.Equals(oldCellGrades[i]))
                    {
                        //任何状态修改成坏品（NoDie,X-out,R）都需要记录每个点的不良原因
                        allCellGradeArr[i] = CommonConst.DefectCode.STRIP_DEFECTCODE_MAP_STRIP_LOT_MODIFIED;
                    }
                    else {
                        temp = string.Empty;
                    }
                    return v == temp;
                });
                //waitResList变量未使用，但不可以省略，必须等循环体中的代码执行完
                Console.WriteLine("stripGoodList::::" + waitResList?.ToList());
                //保存标识后的 CELL_GRADES
                CreateOrUpdateStripDefectCodeMap(stripDefectCodeMap, allCellGradeArr, map.STRIP_ID,
                    map.LOT_ID, eqpId, map.EQP_TYPE, lot_CurrPass, lot_TotalPass, transactionHelper);
                #endregion
            }

            if (skipFromCode == listStripMap.Count) {
                dic = new Dictionary<string, object>
                {
                    { "actionResult", false },
                    { "resultMsg", $"该基板上无DefectCode:{stripMap.FROM_DEFECT_CODE}"}
                };
                return dic;
            }

            int res = transactionHelper.RunTransaction();
            if (res > 0)
            {
                isSuccess = true;
            }
            else
            {
                isSuccess = false;
            }

            dic = new Dictionary<string, object>
                        {
                            { "actionResult",isSuccess},
                            { "resultMsg", isSuccess?"操作成功":"操作失败"}
                        };
            return dic;
        }
        /// <summary>
        /// 基板块状态码空值处理
        /// </summary>
        /// <param name="stripMap"></param>
        /// <returns></returns>
        private static void ConvertNullDefectCodeToZero(StripMap stripMap)
        {
            if (null == stripMap.GOOD_QTY)
            {
                stripMap.GOOD_QTY = 0;
            }
            if (null == stripMap.REJECT_QTY)
            {
                stripMap.REJECT_QTY = 0;
            }
            if (null == stripMap.DUMMY_QTY)
            {
                stripMap.DUMMY_QTY = 0;
            }
            if (null == stripMap.X_OUT_QTY)
            {
                stripMap.X_OUT_QTY = 0;
            }
            if (null == stripMap.NODIE_QTY)
            {
                stripMap.NODIE_QTY = 0;
            }
        }
        #endregion


        #region strip生成

        /// <summary>
        /// 获取strip生成页面  生成DUMMY状态的编码 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripGenerate(StripPageV param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { "stripMapList", null},
                            { "generateCode",null},
                            { "colorMapping", null },
                            { "lot_CurrPass", null},
                            { "lot_TotalPass", null},
                            { "lot_CurrModelId", null},
                            { "lot_CurrEqpType", null },
                            { "lot_LotOrderLine", null},
                            { "lot_StripEqpId", null}
                        };
            try
            {
                DataTable dt = GetWEBQueryData("GetStripList", "V200_0023", ("LOT_ID", param.LOT_ID));

                var listMapGenerate = dt.AsEnumerable().Select(p => new StripMap
                {
                    STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                    LOT_ID = p.Field<string>("LOT_ID"),
                    EQP_ID = p.Field<string>("EQP_ID"),
                    GOOD_QTY = long.Parse(p["GOOD_QTY"].ToString()),
                    REJECT_QTY = long.Parse(p["REJECT_QTY"].ToString()),
                    DUMMY_QTY = long.Parse(p["DUMMY_QTY"].ToString()),
                    X_OUT_QTY = long.Parse(p["X_OUT_QTY"].ToString()),
                    CURR_PASS = p.Field<string>("CURR_PASS"),
                    TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                    EVENT_USER = p.Field<string>("EVENT_USER"),
                    EVENT_NAME = p.Field<string>("EVENT_NAME"),
                    //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME"))
                    EVENT_TIME = p.Field<DateTime>("EVENT_TIME")

                }).ToList();

                // 后台假分页
                var colConfigPage = listMapGenerate.OrderBy(o => o.STRIP_ID).Skip(param.START == 1 ? 0:((param.START - 1)*param.PAGE_SIZE)).Take(param.PAGE_SIZE).ToList();

                var lstStrip_EQPIDs = listMapGenerate.Select(p => p.EQP_ID).Distinct().Except(new List<string> { CommonConst.EQPName.FH_2D_001, CommonConst.EQPName.C1400_0001 }).ToList();
                GetStripEqpInfoByLot(param.LOT_ID.ToUpper().Trim(), param.STRIP_ID, lstStrip_EQPIDs, out var lot_mesState, out var lotCurrPass, out var lotTotalPass, out var lotCurrModelId,
                    out var lotCurrEqpType, out var lotOrderLine, out var lotStripEqpid, out var lotIsMixFlag, out var lstCLotEqps, out var lstStripEqps);

                string dummyCode = string.Empty;
                var drawmapColor = new ConcurrentDictionary<string, string>();
                if (!string.IsNullOrEmpty(lotCurrModelId))
                    GetColorMapping(lotCurrModelId, lotCurrPass, lotTotalPass, lotOrderLine, out dummyCode, out var goodCode, out drawmapColor);

                var stripMapList = GetWEBQueryData("GetStripMapByLot", "V200_0002", ("STRIP_ID", param.STRIP_ID), ("LOT_ID", param.LOT_ID));

                dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",listMapGenerate.Count},
                            { "recordsFiltered", colConfigPage.Count},
                            { "list", colConfigPage },
                            { "stripMapList", stripMapList},
                            { "generateCode", dummyCode},
                            { "colorMapping", drawmapColor},
                            { "lot_CurrPass", lotCurrPass},
                            { "lot_TotalPass", lotTotalPass},
                            { "lot_CurrModelId", lotCurrModelId},
                            { "lot_CurrEqpType", lotCurrEqpType },
                            { "lot_LotOrderLine", lotOrderLine},
                            { "lot_StripEqpId", lotStripEqpid}
                        };

                return dic;
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }
        /// <summary>
        /// 根据基板编号获取STRIP_MAP信息
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="lotId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetStripMapByStripId(string stripId, string lotId, string eqpId)
        {
            var dic = new Dictionary<string, object>{{ "recordsTotal",0},{ "recordsFiltered", 0},{ "map", null },{ "gridList",null}};

            DataTable dt = GetWEBQueryData("GetStripMapByStripId", _dataCenter.GetDefaultVer(), ("STRIP_ID", stripId));

            var map = dt.AsEnumerable().Select(p => new StripMap
            {
                STRIP_ID = p.Field<string>("STRIP_ID"),
                EQP_ID = p.Field<string>("EQP_ID"),
                ORIG_LOCATION = p.Field<string>("ORIG_LOCATION"),
                ROWS = long.Parse(p["ROWS"].ToString()),
                COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                BLOCK = long.Parse(p["BLOCK"].ToString()),
                CELL_STATES = p.Field<string>("CELL_STATES"),
                CELL_GRADES = p.Field<string>("CELL_GRADES"),
                FILE_NAME = p.Field<string>("FILE_NAME"),
                CURR_PASS = p.Field<string>("CURR_PASS"),
                TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                EVENT_USER = p.Field<string>("EVENT_USER"),
                EVENT_NAME = p.Field<string>("EVENT_NAME"),
                //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME"))
                EVENT_TIME = p.Field<DateTime>("EVENT_TIME")
            }).ToList();

            DataTable dtGrid = GetWEBQueryData("GetStripListByLotAndEqp", _dataCenter.GetDefaultVer(), ("LOT_ID", lotId), ("EQP_ID", eqpId));

            var stripMapList = GetWEBQueryData("GetStripMapByLot", "V200_0002", ("STRIP_ID", null), ("LOT_ID", lotId)).ToList<StripMap>().Where(e => e.EQP_ID == eqpId);

            var gridList = dtGrid.ToList<StripMap>();


            var gridSource = (from obj in gridList orderby obj.STRIP_ID select new { obj.STRIP_ID }).ToList();

            dic = new Dictionary<string, object>
                        {
                            { "recordsTotal", map.Count},
                            { "recordsFiltered", map.Count},
                            { "map", map },
                            { "gridList",gridSource},
                            { "stripMapList", stripMapList}
                        };
            return dic;
        }
        /// <summary>
        ///  strip生成页面 根据基板编号获取StripMap信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetStripMapByStripIdGenerate(StripPageV param)
        {
           var dic = new Dictionary<string, object>
                        {
                            { CommonConst.ResultKey.IsOk,false },
                            { CommonConst.ResultKey.Msg, null },
                            { "stripMapInfo", null},
                            { "goodqty", 0},
                            { "dummyqty", 0},
                            { "xoutqty", 0},
                            { "rejectqty", 0},
                            { "nodieqty", 0},
                            { "gooddefectcode", null},
                            { "dummydefectcode", null},
                            { "colormapping", null}
                        };
            var obj = new StripMap();
            try
            {
                DataTable dt = GetWEBQueryData("GetStripMapByStripId", "V200_0002", ("STRIP_ID", param.STRIP_ID));

                var colStrip = dt.AsEnumerable().Select(p => new StripMap
                {
                    STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                    EQP_ID = p.Field<string>("EQP_ID"),
                    CURR_PASS = p.Field<string>("CURR_PASS"),
                    TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                    EVENT_USER = p.Field<string>("EVENT_USER"),
                    EVENT_NAME = p.Field<string>("EVENT_NAME"),
                    //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                    EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                    FILE_NAME = p.Field<string>("FILE_NAME"),
                    MODEL_ID = p.Field<string>("MODEL_ID"),  // EQP[table]
                    EQP_TYPE = p.Field<string>("EQP_TYPE"),
                    CELL_GRADES = p.Field<string>("CELL_GRADES"),
                    ORIG_LOCATION = p.Field<string>("ORIG_LOCATION"),
                    ROWS = long.Parse(p["ROWS"].ToString()),
                    COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                    BLOCK = long.Parse(p["BLOCK"].ToString()),
                }).ToList();
                obj = colStrip.FirstOrDefault();
                string sDefectCodeList = obj?.CELL_GRADES;

                if (obj != null)
                {
                    if (obj.BLOCK * obj.ROWS * obj.COLUMNS != sDefectCodeList.Split(',').Length)
                    {
                        dic[CommonConst.ResultKey.IsOk] = false;
                        dic[CommonConst.ResultKey.Msg] = "基板行列数和Code数量不匹配";
                        return dic;
                    }
                    string _modelId = string.IsNullOrEmpty(param.MODEL_ID) ? obj.MODEL_ID : param.MODEL_ID;
                    string _currPass = string.IsNullOrEmpty(param.CURR_PASS) ? obj.CURR_PASS : param.CURR_PASS;
                    string _totalPass = string.IsNullOrEmpty(param.TOTAL_PASS) ? obj.TOTAL_PASS : param.TOTAL_PASS;

                    List<StripEqp> lstStripEqp = GetLstStripEqp(param.STRIP_ID.Substring(0, 15));

                    GetColorMapping(_modelId, _currPass, _totalPass, param.EQP_TYPE, param.LOT_ORDERLINE, lstStripEqp, out var dicDrawMapColor,
                        out var goodDefectCode, out var dummyDefectCode, out var goodDefectCode_LastStep, out var specialGoodDefectcode_LastStep);

                    //对于没有入站信息的站别，配置了VARIABLE_GOOD，此时需要根据CELL_GRADES中的CODE来区分好品
                    if (goodDefectCode == CommonConst.DefectCode.VARIABLE_GOOD)
                    {
                        goodDefectCode = sDefectCodeList.Split(',').Distinct().
                            Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT, CommonConst.DefectCode.NODIE }).
                            AsEnumerable().OrderBy(p => int.Parse(p)).Reverse().FirstOrDefault();

                        if (goodDefectCode == null)
                        {
                            DataTable dtStripMaps = GetWEBQueryData("GetStripMapByLot", "V200_0004", ("STRIP_ID", param.STRIP_ID.Substring(0, 15)));
                            var listStripMap = dtStripMaps.AsEnumerable().Select(p => new StripMap
                            {
                                CELL_GRADES = p.Field<string>("CELL_GRADES")
                            }).ToList();
                            var lstCellGrades_Lot = listStripMap.Select(p => string.Join(",", p.CELL_GRADES.Split(',').Distinct().ToList())).ToList();
                            goodDefectCode = string.Join(",", lstCellGrades_Lot).Split(',').Distinct().Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT, CommonConst.DefectCode.NODIE }).AsEnumerable().OrderBy(p => int.Parse(p)).Reverse().FirstOrDefault();
                        }

                        if (goodDefectCode != null &&(dicDrawMapColor.TryRemove(CommonConst.DefectCode.VARIABLE_GOOD, out var _color)))
                        {
                            dicDrawMapColor.TryAdd(goodDefectCode, _color);
                        }
                    }
                    //CellGrades替换，主要针对MultiMix的产品，不同工站相同Code的区分
                    if ((obj.EQP_TYPE != param.EQP_TYPE || obj.CURR_PASS != param.CURR_PASS) && goodDefectCode_LastStep != dummyDefectCode
                        && (param.EQP_TYPE == CommonConst.EQP_TYPE.DieBond || param.EQP_TYPE == CommonConst.EQP_TYPE.WireBond))
                    {
                        var lstCodes = sDefectCodeList.Split(',').ToList();
                        lstCodes = lstCodes.ConvertAll(bin => (bin == goodDefectCode_LastStep || bin == specialGoodDefectcode_LastStep) ? dummyDefectCode : bin);
                        sDefectCodeList = string.Join(",", lstCodes);
                        obj.CELL_GRADES = sDefectCodeList;
                    }

                    #region ---数量统计
                    List<string> codes = sDefectCodeList.Split(',').Distinct().Except(new List<string> { dummyDefectCode, goodDefectCode, CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                    bool existNoDie_200 = false;
                    bool existNoDie_300 = false;
                    if (codes.Contains(CommonConst.DefectCode.CODE_200)) existNoDie_200 = true;
                    if (codes.Contains(CommonConst.DefectCode.CODE_300)) existNoDie_300 = true;

                    int goodQty, rejectQty, nodieQty, dummyQty, x_outQty = 0;
                    goodQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == goodDefectCode || (p.StartsWith("8") && p.Length == 3));
                    x_outQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.X_OUT);
                    dummyQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == dummyDefectCode);
                    if (existNoDie_200 && existNoDie_300)
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_200)
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_300)
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.NODIE);
                    rejectQty = sDefectCodeList.Split(',').ToList().Count - goodQty - dummyQty - x_outQty - nodieQty;

                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic["stripMapInfo"] = obj;
                    dic["goodqty"] = goodQty;
                    dic["dummyqty"] = dummyQty;
                    dic["xoutqty"] = x_outQty;
                    dic["rejectqty"] = rejectQty;
                    dic["nodieqty"] = nodieQty;
                    dic["gooddefectcode"] = goodDefectCode;
                    dic["dummydefectcode"] = dummyDefectCode;
                    dic["colormapping"] = dicDrawMapColor;

                    #endregion
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "未查询到Strip信息!"; 
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// 通过设备编号获取strip生成页面的生成Code
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="lotOrderLine"></param>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetGenerateCodeByEqpID(string eqpId, string lotOrderLine, string lotId)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null},
                { "generateCode", null},
                { "colorMapping", null}
            };
            try
            {
                var eqpInfo = GetWEBQueryData("GetEqpInfo", _dataCenter.GetDefaultVer(), ("EQP_ID", eqpId)).ToList<Eqp>()?.FirstOrDefault();
                if (eqpInfo == null)
                    return dic;

                GetColorMapping(eqpInfo.MODEL_ID, "ALL", "", lotOrderLine, out var dummyCode, out var goodCode, out var dicDrawMapColor);
                string generateCode = string.Empty;
                if (!string.IsNullOrEmpty(dummyCode))
                    generateCode = dummyCode;
                else if (!string.IsNullOrEmpty(goodCode) && !CommonConst.DefectCode.VARIABLE_GOOD.Equals(goodCode))
                    generateCode = goodCode;
                else if (CommonConst.DefectCode.VARIABLE_GOOD.Equals(goodCode))
                {
                    var lstCellGrades_Lot = GetWEBQueryData("GetStripMapByLot", "0004", ("STRIP_ID", lotId)).AsEnumerable().Select(p => string.Join(",", p.Field<string>("CELL_GRADES").Split(',').Distinct().ToList())).ToList();
                    generateCode = string.Join(",", lstCellGrades_Lot).Split(',').Distinct().Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT, CommonConst.DefectCode.NODIE }).AsEnumerable().FirstOrDefault(p => p.Length == 3);
                    dicDrawMapColor.TryRemove(CommonConst.DefectCode.VARIABLE_GOOD, out var goodColor);
                    dicDrawMapColor.TryAdd(generateCode, goodColor);
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "code不存在！";
                    return dic;
                }
                dic[CommonConst.ResultKey.IsOk] = true;
                dic["generateCode"] = generateCode;
                dic["colorMapping"] = dicDrawMapColor;
                return dic;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        #endregion

        #region strip批次变更
        /// <summary>
        /// strip批次变更页面的查询
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapLotMerget(string lotId)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null }
                        };
            // 后台验证
            if (string.IsNullOrWhiteSpace(lotId.Trim()))//批次编号不能为空
            {
                return dic;
            }

            if (!lotId.Trim().Contains('.') || lotId.Trim().Split('.')[0].Length != 11 || lotId.Trim().Split('.')[1].Length != 3)
            {
                dic["Msg"] = "输入的批次编号不正确";
                return dic;  // Todo输入的批次编号不正确
            }

            DataTable dt = GetStrip(lotId);

            if (dt == null || dt.Rows.Count == 0)
            {
                return dic;    // Todo查询数据不存在
            }

            List<StripEqp> lstStripEqp = GetLstStripEqp(lotId);

            #region GetStripEqpInfoByLot
         
            GetStripEqpInfoByLot(lstStripEqp, lotId, out var lot_MesLotState, out var lot_CurrPass, out var lot_TotalPass, out var lot_CurrModelId, out var lot_CurrEqpType, out var lot_LotOrderLine, out var lot_StripEqpId, out var lot_IsMultiMixFlag);
            #endregion

            var listStripMap = dt.AsEnumerable().Select(p => new StripMap
            {
                STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                LOT_ID = p.Field<string>("LOT_ID"),
                EQP_ID = p.Field<string>("EQP_ID"),
                GOOD_QTY = long.Parse(p["GOOD_QTY"].ToString()),
                REJECT_QTY = long.Parse(p["REJECT_QTY"].ToString()),
                DUMMY_QTY = long.Parse(p["DUMMY_QTY"].ToString()),
                X_OUT_QTY = long.Parse(p["X_OUT_QTY"].ToString()),
                CURR_PASS = p.Field<string>("CURR_PASS"),
                TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                EVENT_USER = p.Field<string>("EVENT_USER"),
                EVENT_NAME = p.Field<string>("EVENT_NAME"),
                EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                FILE_NAME = p.Field<string>("FILE_NAME"),

                //ROWS = p.Field<long>("ROWS"),
                //COLUMNS = p.Field<long>("COLUMNS"),
                //BLOCK = p.Field<long>("BLOCK"),
                //CELL_GRADES = p.Field<string>("CELL_GRADES"),

                MODEL_ID = p.Field<string>("MODEL_ID"),
                EQP_TYPE = p.Field<string>("EQP_TYPE"),
            }).ToList();

            var listStripMapFnl = (from obj in listStripMap
                                   orderby obj.STRIP_ID ascending
                                   select new
                                   {
                                       obj.STRIP_ID,
                                       obj.FILE_NAME,
                                       obj.LOT_ID,
                                       obj.EQP_ID,
                                       obj.GOOD_QTY,
                                       obj.DUMMY_QTY,
                                       obj.REJECT_QTY,
                                       obj.NODIE_QTY,
                                       obj.X_OUT_QTY,
                                       CURR_PASS = (CommonConst.EQP_TYPE.DieBond.Equals(lot_CurrEqpType) || CommonConst.EQP_TYPE.WireBond.Equals(lot_CurrEqpType)) ? obj.CURR_PASS : lot_CurrPass,
                                       TOTAL_PASS = (CommonConst.EQP_TYPE.DieBond.Equals(lot_CurrEqpType) || CommonConst.EQP_TYPE.WireBond.Equals(lot_CurrEqpType)) ? obj.TOTAL_PASS : lot_TotalPass,
                                       obj.EQP_TYPE,
                                       obj.MODEL_ID,
                                       CURR_SITE = string.IsNullOrEmpty(lot_CurrEqpType) ? obj.EQP_TYPE : lot_CurrEqpType,
                                       MES_STATE = lot_MesLotState,
                                       obj.EVENT_USER,
                                       obj.EVENT_NAME,
                                       obj.EVENT_TIME
                                   }).ToList();

            dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",listStripMapFnl.Count},
                            { "recordsFiltered", listStripMapFnl.Count},
                            { "list", listStripMapFnl }
                        };
            return dic;
        }
        #endregion



        #region  strip修改
        /// <summary>
        /// strip修改页面 查询成功（根据批次号或基板编号、来料编号查询）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripEdit(StripPageV param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "colStripIds", null},
                            { "isEqpsLSSelectShow", false },
                            { "listCLotEqpsLS", null},
                            { "lot_CurrPass", null},
                            { "lot_TotalPass", null},
                            { "lot_CurrModelId", null},
                            { "lot_CurrEqpType", null },
                            { "lot_LotOrderLine", null},
                            { "lot_StripEqpId", null},
                            { "lstMesRejectCode",null }  //获取批次号对应的拒料代码
                        };

            IEnumerable colStripIds;

            // 后台验证
            if (string.IsNullOrEmpty(param.STRIP_ID) && string.IsNullOrEmpty(param.LOT_ID))
            {
                /***ExceptionMsgBox.This.ShowMessageBox(MessageType.Error, "请输入基板编号或者批次编号!", this.Text);***/
                return dic;
            }
            else
            {
                if (!string.IsNullOrEmpty(param.LOT_ID) && (!param.LOT_ID.Trim().Contains('.') || param.LOT_ID.Trim().Split('.')[0].Length != 11 || param.LOT_ID.Trim().Split('.')[1].Length != 3))
                {
                    /***ExceptionMsgBox.This.ShowMessageBox(MessageType.Warning, "输入的批次编号不正确！", this.Text);***/
                    return dic;
                }
            }

            if (!string.IsNullOrWhiteSpace(param.STRIP_ID.Trim())  &&(!param.STRIP_ID.Contains('.') || param.STRIP_ID.Split('-')[0].Split('.')[0].Length != 11 || param.STRIP_ID.Split('-')[0].Split('.')[1].Length != 3))
            {
                 /*** ExceptionMsgBox.This.ShowMessageBox(MessageType.Warning, "请输入AOLot的基板编号！", this.Text);***/
                 return dic;
            }

            DataTable dt = GetWEBQueryData("GetStripList", "V200_0006", ("STRIP_ID", param.STRIP_ID), ("LOT_ID", param.LOT_ID), ("FILE_NAME", param.FILE_NAME));
            var colStrip = dt.ToList<Strip>();

            List<string> lstStrip_EQPIDs = colStrip?.Select(p => p.EQP_ID).Distinct().Except(new List<string> { CommonConst.EQPName.FH_2D_001, CommonConst.EQPName.C1400_0001 }).ToList();

            #region Strip_EQP查询，获取当前lot所在的站别
            GetStripEqpInfoByLot(param.LOT_ID.ToUpper().Trim(), param.STRIP_ID.ToUpper().Trim(), lstStrip_EQPIDs, out string lot_MesLotState, out string lot_CurrPass, out string lot_TotalPass,
            out string lot_CurrModelId, out string lot_CurrEqpType, out string lot_LotOrderLine, out string lot_StripEqpId, out bool lot_IsMultiMixFlag
            , out List<string> list_CLot_Eqps_LS, out var lstStripEqp);

            #endregion

            //根据设备型号 查找对应的拒料代码
            //var lstMesRejectCode = _dataCenter.QueryDataTable("GetMesRejectCode", _dataCenter.GetDefaultVer()).ToList<EapEnumdef>().Where(e => e.ENUM_ID == "MesRejectCode_" + lot_CurrModelId)
            var lstMesRejectCode = tnt.Select<StripDefectCode>(("MODEL_ID", lot_CurrModelId), ("EVENT_NAME", CommonConst.EVENT_NAME.StripModify));
            if (colStrip != null && colStrip.Count > 0)
                colStripIds = colStrip.OrderBy(e => e.STRIP_ID);
            else { colStripIds = null; }

            dic = new Dictionary<string, object>
            {
                { "colStripIds", colStripIds},
                { "isEqpsLSSelectShow", list_CLot_Eqps_LS.Count > 0 },
                { "listCLotEqpsLS", list_CLot_Eqps_LS},
                { "lot_CurrPass", lot_CurrPass},
                { "lot_TotalPass", lot_TotalPass},
                { "lot_CurrModelId", lot_CurrModelId},
                { "lot_CurrEqpType", lot_CurrEqpType },
                { "lot_LotOrderLine", lot_LotOrderLine},
                { "lot_StripEqpId", lot_StripEqpId},
                { "lstMesRejectCode",lstMesRejectCode }
            };

            return dic;
        }

        /// <summary>
        /// 根据基板编号查询基板状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapByStripId(StripPageV param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { CommonConst.ResultKey.IsOk,false },
                            { CommonConst.ResultKey.Msg, null },
                            { "stripMapInfo", null},
                            { "goodqty", 0},
                            { "dummyqty", 0},
                            { "xoutqty", 0},
                            { "rejectqty", 0},
                            { "nodieqty", 0},
                            { "gooddefectcode", null},
                            { "dummydefectcode", null},
                            { "modifycodelist",null},
                            { "colormapping", null},
                            { "stripmapInfohist", null},
                            { "colormappinghist", null },
                            { "stripmaplaser", null},
                            { "currStripAlarmHist", null},
                            { "lastStripAlarmHist", null}
                        };
            var obj = new StripMap();
            try
            {
                obj = GetStripMapByStripID(param.STRIP_ID);
                if (obj != null)
                {                    
                    string sDefectCodeList = obj.CELL_GRADES;
                    if (obj.BLOCK * obj.ROWS * obj.COLUMNS != sDefectCodeList.Split(',').Length)
                    {
                        dic[CommonConst.ResultKey.IsOk] = false;
                        dic[CommonConst.ResultKey.Msg] = "基板行列数和Code数量不匹配";
                        return dic;
                    }

                    List<StripEqp> lstStripEqp = GetLstStripEqp(param.STRIP_ID.Substring(0, 15));

                    var colorMapParam = new QueryColorMapParam
                    {
                        stripMap = obj,
                        stripPageV = param,
                        lstStripEqp = lstStripEqp,
                        sDefectCodeList = sDefectCodeList
                    };

                    var colorMapResult = GetColorMapByStripInfo(colorMapParam);
                    //修改Code查询
                    var modifyCodeList = new ConcurrentDictionary<string, string>();
                    modifyCodeList.TryAdd(CommonConst.DefectCodeDesc.REJECT, CommonConst.DefectCode.REJECT);
                    modifyCodeList.TryAdd(CommonConst.DefectCodeDesc.X_OUT, CommonConst.DefectCode.X_OUT);
                    modifyCodeList.TryAdd(CommonConst.DefectCodeDesc.NODIE, CommonConst.DefectCode.NODIE);
                    if (!string.IsNullOrWhiteSpace(colorMapResult.dummyDefectCode)) modifyCodeList.TryAdd(CommonConst.DefectCodeDesc.DUMMY, colorMapResult.dummyDefectCode);
                    if (!string.IsNullOrWhiteSpace(colorMapResult.goodDefectCode)) modifyCodeList.TryAdd(CommonConst.DefectCodeDesc.GOOD, colorMapResult.goodDefectCode);
                    dic["modifycodelist"] = modifyCodeList;

                    //CellGrades替换，主要针对MultiMix的产品，不同工站相同Code的区分
                    if ((obj.EQP_TYPE != param.EQP_TYPE || obj.CURR_PASS != param.CURR_PASS) && colorMapResult.goodDefectCode_LastStep != colorMapResult.dummyDefectCode
                        && (param.EQP_TYPE == CommonConst.EQP_TYPE.DieBond || param.EQP_TYPE == CommonConst.EQP_TYPE.WireBond))
                    {
                        var lstCodes = sDefectCodeList.Split(',').ToList();
                        lstCodes = lstCodes.ConvertAll(bin => (bin == colorMapResult.goodDefectCode_LastStep || bin == colorMapResult.specialGoodDefectcode_LastStep) ? colorMapResult.dummyDefectCode : bin);
                        sDefectCodeList = string.Join(",", lstCodes);
                        obj.CELL_GRADES = sDefectCodeList;
                    } 

                    #region ---数量统计
                    List<string> codes = sDefectCodeList.Split(',').Distinct().Except(new List<string> { colorMapResult.dummyDefectCode, colorMapResult.goodDefectCode, CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                    bool existNoDie_200 = false;
                    bool existNoDie_300 = false;
                    if (codes.Contains(CommonConst.DefectCode.CODE_200)) existNoDie_200 = true;
                    if (codes.Contains(CommonConst.DefectCode.CODE_300)) existNoDie_300 = true;

                    int goodQty, rejectQty, nodieQty, dummyQty, x_outQty = 0;
                    goodQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == colorMapResult.goodDefectCode || (p.StartsWith("8") && p.Length == 3));
                    x_outQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.X_OUT);
                    dummyQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == colorMapResult.dummyDefectCode);
                    if (existNoDie_200 && existNoDie_300)
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_200)
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_300)
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else
                        nodieQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.NODIE);
                    /***
                     **rejectQty = sDefectCodeList.Split(',').ToList().Count - goodQty - dummyQty - x_outQty - nodieQty;
                     */
                    rejectQty = sDefectCodeList.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.REJECT);

                    dic["stripMapInfo"] = obj;
                    dic["goodqty"] = goodQty;
                    dic["dummyqty"] = dummyQty;
                    dic["xoutqty"] = x_outQty;
                    dic["rejectqty"] = rejectQty;
                    dic["nodieqty"] = nodieQty;
                    dic["gooddefectcode"] = colorMapResult.goodDefectCode;
                    dic["dummydefectcode"] = colorMapResult.dummyDefectCode;
                    dic["colormapping"] = colorMapResult.dicDrawMapColor;

                    #endregion

                    //获取当前工站基板拒料原因
                    ArrayList currStripAlarmHist = getStripMapAlarmHistByStripMapInfo(param.STRIP_ID, param.LOT_ID, obj.EQP_ID, obj.CURR_PASS);
                    dic["currStripAlarmHist"] = currStripAlarmHist;

                    if (obj.MODEL_ID == CommonConst.Models.LASER)
                        return dic;

                    List<StripMap> lastStripOutMap;
                    StripEqp stripEqp_LastStep = lstStripEqp.Where(p => (p.EQP_TYPE != obj.EQP_TYPE && p.EQP_TYPE != param.EQP_TYPE) || (p.CURR_PASS != param.CURR_PASS && p.CURR_PASS != param.TOTAL_PASS))
                                                             .FirstOrDefault(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                  p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                  p.LOT_STATE == CommonConst.LotStatus.LotEnd);
                    if (stripEqp_LastStep != null)
                    {
                        //获得Strip上一工站行列信息和Laser站的Mapping
                        DataTable dtLastStripOutMap = GetWEBQueryData("GetStripMapByStripId", "V200_0008", ("STRIP_ID", param.STRIP_ID), ("EQP_TYPE", stripEqp_LastStep.EQP_TYPE), ("CURR_PASS", stripEqp_LastStep.CURR_PASS));
                        lastStripOutMap = dtLastStripOutMap.AsEnumerable().Select(p => new StripMap
                        {
                            STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                            EQP_ID = p.Field<string>("EQP_ID"),
                            CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                            TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                            EVENT_USER = p.Field<string>("EVENT_USER"),
                            EVENT_NAME = p.Field<string>("EVENT_NAME"),
                            //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                            EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                            FILE_NAME = p.Field<string>("FILE_NAME"),
                            MODEL_ID = p.Field<string>("MODEL_ID"),  // EQP[table]
                            EQP_TYPE = p.Field<string>("EQP_TYPE"),
                            CELL_GRADES = p.Field<string>("CELL_GRADES"),
                            ORIG_LOCATION = p.Field<string>("ORIG_LOCATION"),
                            ROWS = long.Parse(p["ROWS"].ToString()),
                            COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                            BLOCK = long.Parse(p["BLOCK"].ToString()),
                        }).ToList();
                    }
                    else
                    {
                        //获取该StripId的所有的历史信息
                        DataTable dtLastStripOutMap = GetWEBQueryData("GetStripMapByStripId", "V200_0007", ("STRIP_ID", param.STRIP_ID));
                        lastStripOutMap = dtLastStripOutMap.AsEnumerable().Select(p => new StripMap
                        {
                            STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                            EQP_ID = p.Field<string>("EQP_ID"),
                            CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                            TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                            EVENT_USER = p.Field<string>("EVENT_USER"),
                            EVENT_NAME = p.Field<string>("EVENT_NAME"),
                            //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                            EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                            FILE_NAME = p.Field<string>("FILE_NAME"),
                            MODEL_ID = p.Field<string>("MODEL_ID"),  // EQP[table]
                            EQP_TYPE = p.Field<string>("EQP_TYPE"),
                            CELL_GRADES = p.Field<string>("CELL_GRADES"),
                            ORIG_LOCATION = p.Field<string>("ORIG_LOCATION"),
                            ROWS = long.Parse(p["ROWS"].ToString()),
                            COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                            BLOCK = long.Parse(p["BLOCK"].ToString()),
                        }).ToList();
                    }
                    /***
                    * var lastStripData = lastStripOutMap.FirstOrDefault(p => p.MODEL_ID == CommonConst.Models.LASER && p.EVENT_NAME == CommonConst.EVENT_NAME.StripCreate);
                    ***/
                    var lastStripData = lastStripOutMap.OrderByDescending(e => e.EVENT_TIME).FirstOrDefault();
                    string laserCellGrades = lastStripData?.CELL_GRADES;

                    if (laserCellGrades != null)
                        dic["stripmaplaser"] = laserCellGrades;
                    //获取基板的上一个工站的状态
                    if (lastStripData != null && lastStripData.CELL_GRADES.Split(',').Length == obj.ROWS * obj.COLUMNS * obj.BLOCK)
                    {
                        GetColorMapping(lastStripData.MODEL_ID, lastStripData.CURR_PASS, lastStripData.TOTAL_PASS, lastStripData.EQP_TYPE, param.LOT_ORDERLINE, lstStripEqp, out var dicDrawMapColorHist,
                               out var goodDefectCodeHist, out var dummyDefectCodeHist, out var goodDefectCode_LastStepHist, out var specialGoodDefectcode_LastStepHist);

                        if (goodDefectCodeHist == CommonConst.DefectCode.VARIABLE_GOOD)
                        {
                            goodDefectCodeHist = lastStripData.CELL_GRADES.Split(',').Distinct().Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT, CommonConst.DefectCode.NODIE }).AsEnumerable().OrderBy(p => int.Parse(p)).Reverse().FirstOrDefault();
                            if (goodDefectCodeHist != null && dicDrawMapColorHist.TryRemove(CommonConst.DefectCode.VARIABLE_GOOD, out var _color))
                                dicDrawMapColorHist.TryAdd(goodDefectCodeHist, _color);
                        }
                        //获取上一工站基板拒料原因
                        ArrayList lastStripAlarmHist = getStripMapAlarmHistByStripMapInfo(param.STRIP_ID, param.LOT_ID, lastStripData.EQP_ID, lastStripData.CURR_PASS);
                        dic["lastStripAlarmHist"] = lastStripAlarmHist;

                        dic["stripmapInfohist"] = lastStripData;
                        dic["colormappinghist"] = dicDrawMapColorHist;
                    }
                    dic[CommonConst.ResultKey.IsOk] = true;
                    return dic;
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "未查询到Strip信息!";
                    return dic;
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// 获取拒料原因
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="lotId"></param>
        /// <param name="eqpId"></param>
        /// <param name="currPass"></param>
        /// <returns></returns>
        private ArrayList getStripMapAlarmHistByStripMapInfo(string stripId, string lotId, string eqpId, string currPass)
        {
            var stripAlarmList = new ArrayList();

            StripMap obj = GetStripMapByStripID(stripId);

            List<StripDefectCode> defectCodeList = tnt.Select<StripDefectCode>(
                ("MODEL_ID", obj.MODEL_ID),
                ("EVENT_NAME", CommonConst.EVENT_NAME.StripModify));

            StripDefectCodeMap defectItem = tnt.Select<StripDefectCodeMap>(
                ("STRIP_ID", stripId),
                ("LOT_ID", lotId),
                ("EQP_ID", eqpId),
                ("CURR_PASS_NAME", obj.EQP_TYPE + currPass))
                .OrderByDescending((v)=>v.EVENT_TIME)
                .FirstOrDefault();
             
            var cellGradesMarked = defectItem?.CELL_DEFECTCODE.Split(",");
            for (int i=0;i<=cellGradesMarked?.Length-1;i++) {
                var matchCode = defectCodeList.FirstOrDefault(v => cellGradesMarked[i] == v.DEFECT_CODE);
                if (null == matchCode) continue; 
                stripAlarmList.Add(new
                {
                    ITEM_TYPE = "DefectCode",
                    ITEM_ID = matchCode.DEFECT_CODE,
                    ITEM_INDEX = i,
                    ITEM_REMARK = matchCode.CODE_NAME + "---" + matchCode.REMARK
                }); 
            }
            return stripAlarmList;
        }

        /// <summary>
        /// 根据基板编号获取基板的StripMap信息
        /// </summary>
        /// <returns></returns>
        public StripMap GetStripMapByStripID( string stripId)
        {
            DataTable dt = GetWEBQueryData("GetStripMapByStripId", "V200_0002", ("STRIP_ID", stripId));

            var colStrip = dt.AsEnumerable().Select(p => new StripMap
            {
                STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                EQP_ID = p.Field<string>("EQP_ID"),
                CURR_PASS = p.Field<string>("CURR_PASS"),
                TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                EVENT_USER = p.Field<string>("EVENT_USER"),
                EVENT_NAME = p.Field<string>("EVENT_NAME"),
                //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                FILE_NAME = p.Field<string>("FILE_NAME"),
                MODEL_ID = p.Field<string>("MODEL_ID"),  // EQP[table]
                EQP_TYPE = p.Field<string>("EQP_TYPE"),
                CELL_GRADES = p.Field<string>("CELL_GRADES"),
                ORIG_LOCATION = p.Field<string>("ORIG_LOCATION"),
                ROWS = long.Parse(p["ROWS"].ToString()),
                COLUMNS = long.Parse(p["COLUMNS"].ToString()),
                BLOCK = long.Parse(p["BLOCK"].ToString()),
            }).ToList();
            return colStrip.FirstOrDefault();
        }
        /// <summary>
        /// 根据基板信息查询ColorMap的查询条件类
        /// </summary>
        public class QueryColorMapParam
        {
            /// <summary>
            /// 
            /// </summary>
            public StripPageV stripPageV { get; set; } 
            /// <summary>
            /// 
            /// </summary>
            public StripMap stripMap { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public List<StripEqp> lstStripEqp { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public string sDefectCodeList { get; set; }
        }
        /// <summary>
        /// 根据基板信息查询ColorMap的返回结果类
        /// </summary>
        public class ColorMapResult
        {
            /// <summary>
            /// 
            /// </summary>
            public string goodDefectCode { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public string dummyDefectCode { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public string goodDefectCode_LastStep { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public string specialGoodDefectcode_LastStep { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public ConcurrentDictionary<string, string> dicDrawMapColor { get; set; }
        }
        /// <summary>
        /// 根据基板信息查询ColorMap
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private ColorMapResult GetColorMapByStripInfo(QueryColorMapParam param)
        {
            StripPageV stripPageV = param.stripPageV;
            StripMap stripMap = param.stripMap;

            string _modelId = string.IsNullOrEmpty(stripPageV.MODEL_ID) ? stripMap.MODEL_ID :stripPageV.MODEL_ID;
            string _currPass = string.IsNullOrEmpty(stripPageV.CURR_PASS) ?stripMap.CURR_PASS : stripPageV.CURR_PASS;
            string _totalPass = string.IsNullOrEmpty(stripPageV.TOTAL_PASS) ? stripMap.TOTAL_PASS : stripPageV.TOTAL_PASS;

            GetColorMapping(_modelId,_currPass,_totalPass,stripPageV.EQP_TYPE,stripPageV.LOT_ORDERLINE,param.lstStripEqp, out var dicDrawMapColor,out var goodDefectCode, out var dummyDefectCode, out var goodDefectCode_LastStep, out var specialGoodDefectcode_LastStep);

            if (string.IsNullOrEmpty(dummyDefectCode) && string.IsNullOrEmpty(stripPageV.MODEL_ID) && CommonConst.Models.LASER.Equals(stripMap.MODEL_ID))
            {
                dummyDefectCode = param.sDefectCodeList.Split(',').AsEnumerable().FirstOrDefault(p => p.Length == 3);
                if (dummyDefectCode == null) dummyDefectCode = "";
            }

            //对于没有入站信息的站别，配置了VARIABLE_GOOD，此时需要根据CELL_GRADES中的CODE来区分好品
            if (goodDefectCode == CommonConst.DefectCode.VARIABLE_GOOD)
            {
                goodDefectCode = param.sDefectCodeList.Split(',').Distinct().
                    Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT, CommonConst.DefectCode.NODIE }).
                    AsEnumerable().OrderBy(p => int.Parse(p)).Reverse().FirstOrDefault();

                if (goodDefectCode == null)
                {
                    DataTable dtStripMaps = GetWEBQueryData("GetStripMapByLot", "V200_0004", ("STRIP_ID", stripPageV.STRIP_ID.Substring(0, 15)));
                    var listStripMap = dtStripMaps.AsEnumerable().Select(p => new StripMap
                    {
                        CELL_GRADES = p.Field<string>("CELL_GRADES")
                    }).ToList();
                    var lstCellGrades_Lot = listStripMap.Select(p => string.Join(",", p.CELL_GRADES.Split(',').Distinct().ToList())).ToList();
                    goodDefectCode = string.Join(",", lstCellGrades_Lot).Split(',').Distinct().Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT, CommonConst.DefectCode.NODIE }).AsEnumerable().FirstOrDefault(p => p.Length == 3);
                }

                if (goodDefectCode != null && dicDrawMapColor.TryRemove(CommonConst.DefectCode.VARIABLE_GOOD, out var _color))
                {
                    dicDrawMapColor.TryAdd(goodDefectCode, _color);
                }
            }

            var colorMapResult = new ColorMapResult
            {
                dummyDefectCode = dummyDefectCode,
                specialGoodDefectcode_LastStep = specialGoodDefectcode_LastStep,
                goodDefectCode = goodDefectCode,
                goodDefectCode_LastStep = goodDefectCode_LastStep,
                dicDrawMapColor = dicDrawMapColor
            };
            return colorMapResult;
        }

        /// <summary>
        /// 将拒料信息更新到STRIP_ALARM_LIST表中
        /// </summary>
        /// <returns></returns>
        //public Dictionary<string,object> HandleManualAlarmList(STRIP stripInfo,List<string> selectedGrades, string mesRejectCode)
        public Dictionary<string, object> HandleManualAlarmList(List<StripAlarmInfo> stripAlarmInfo)
        {
            var dic = new Dictionary<string, object> {
               {"IsOk",false },
               {"Msg","数据更新失败！" }
            };
            var transactionHelper = new TransactionHelper();
            var manualAlarmList = new StripAlarmHist();

            for (int i = 0; i < stripAlarmInfo.Count; i++)
            {
                manualAlarmList.LOT_ID = stripAlarmInfo[i].stripInfo.LOT_ID;
                manualAlarmList.STRIP_ID = stripAlarmInfo[i].stripInfo.STRIP_ID;
                manualAlarmList.CURR_PASS = stripAlarmInfo[i].stripInfo.CURR_PASS;
                manualAlarmList.TOTAL_PASS = stripAlarmInfo[i].stripInfo.TOTAL_PASS;
                manualAlarmList.EQP_ID = stripAlarmInfo[i].stripInfo.EQP_ID;
                manualAlarmList.EVENT_DESC = "";
                manualAlarmList.TIME_KEY = TimeUtil.GetNowDateTime_20();
                manualAlarmList.EVENT_TIME = DateTime.Now;
                var selectGrade = stripAlarmInfo[i].selectedGrades.Split(';');
                var rowAndCol = selectGrade[0].Split(',');
                manualAlarmList.ITEM_ROW = int.Parse(rowAndCol[0]);
                manualAlarmList.ITEM_COLUMN = int.Parse(rowAndCol[1]);
                manualAlarmList.ITEM_ID = selectGrade[1];
                manualAlarmList.ITEM_REMARK = selectGrade[2];
                manualAlarmList.ITEM_TYPE = "DEFECTCODE";                
                transactionHelper.AddInsertTrans<StripAlarmHist>(manualAlarmList);
            }
            if (transactionHelper.RunTransaction() > 0)
            {
                dic = new Dictionary<string, object>{
                    { "IsOk",true},
                    { "Msg","数据更新成功!"} };
            }

            return dic;
        }

        /// <summary>
        /// strip修改页面  保存修改后的基板块状态
        /// </summary>
        /// <param name="param"></param>
        /// <param name="stripAlarmList"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool UpdateStripMapByStripId(StripPageV param, List<StripAlarmInfo> stripAlarmList, ref string msg)
        {
            var strip = GetWEBQueryData("GetStripList", "V200_0021", ("STRIP_ID", param.STRIP_ID)).ToList<Strip>().FirstOrDefault();

            if (strip == null)
            {
                msg = "数据已过期，请重新查询";
                return false;
            }
            if (strip.EVENT_NAME == CommonConst.EVENT_NAME.StripIn)
            {
                msg = "基板入站作业中，不可以修改";
                return false;
            }
            var lstCodes = param.CELL_GRADES.Split(',').ToList();
            var goodQty = lstCodes.Count(p => p == param.GOODCODE);
            var dummyQty = lstCodes.Count(p => p == param.DUMMYCODE);
            var xoutQty = lstCodes.Count(p => p == CommonConst.DefectCode.X_OUT);
            //var rejectQty = lstCodes.Count - goodQty - dummyQty - xoutQty; //如果基板中有NoDie的数据 应该不能这样算Reject的值
            var rejectQty = lstCodes.Count(p => p == CommonConst.DefectCode.REJECT); //如果基板中有NoDie
            /*** string eqpId = string.Empty;
                
            var modifiedCellGrades = param.CELL_GRADES?.Split(',').ToList();
            var cellGrades_LastStep = param.CELL_GRADES_LAST?.Split(',').ToList();
            var cellGrades_Laser = param.CELL_GRADES_LASER?.Split(',').ToList();***/

            /*** string msg = string.Empty;
                bool bResult = true;
                
                * 
            Parallel.For(0, modifiedCellGrades.Count, x =>
            {
                if (cellGrades_LastStep != null && cellGrades_LastStep.Count == modifiedCellGrades.Count)
                {
                    if (modifiedCellGrades[x] != CommonConst.DefectCode.REJECT && cellGrades_LastStep[x] == CommonConst.DefectCode.REJECT)
                    {
                        msg = "不能修改上一站的Reject!";
                        bResult = false;
                    }
                    else if (modifiedCellGrades[x] != CommonConst.DefectCode.NODIE && cellGrades_LastStep[x] == CommonConst.DefectCode.NODIE)
                    {
                        msg = "不能修改上一站的Nodie!";
                        bResult = false;
                    }
                }
                if (cellGrades_Laser != null && cellGrades_LastStep.Count == modifiedCellGrades.Count)
                {
                    if (modifiedCellGrades[x] != CommonConst.DefectCode.X_OUT && cellGrades_Laser[x] == CommonConst.DefectCode.X_OUT)
                    {
                        msg = "不能修改来料XOUT!";
                        bResult = false;
                    }
                }
            });
                
            if (!bResult)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = msg;
                return dic;
            }***/
            /***
            if (string.IsNullOrEmpty(param.EQP_ID) || (strip.EQP_TYPE == param.EQP_TYPE && strip.CURR_PASS == param.CURR_PASS))
                eqpId = strip.EQP_ID;
            else
                eqpId = param.EQP_ID; ***/

            var helper = new TransactionHelper();
            #region 新增STRIP_HIST表的数据
            var stripTemp = tnt.Select<Strip>(("STRIP_ID", param.STRIP_ID)).FirstOrDefault();
            var stripHist = new StripHist
            {
                STRIP_ID = stripTemp.STRIP_ID,
                LOT_ID = stripTemp.LOT_ID,
                TIME_KEY = TimeUtil.GetNowDateTime_20(),
                EQP_ID = param.EQP_ID,
                GOOD_QTY = goodQty,
                REJECT_QTY = rejectQty,
                DUMMY_QTY = dummyQty,
                X_OUT_QTY = xoutQty,
                CURR_PASS = param.CURR_PASS,
                TOTAL_PASS = param.TOTAL_PASS,
                EVENT_DESC = "",
                EVENT_USER = param.EVENT_USER,
                EVENT_NAME = param.EVENT_NAME,
                EVENT_TIME = DateTime.Now,
                FILE_NAME = stripTemp.FILE_NAME
            };
            helper.AddInsertTrans(stripHist);
            #endregion

            #region 更新STRIP 表的数据
            var stripData = tnt.Select<Strip>(("STRIP_ID", param.STRIP_ID)).FirstOrDefault();
            stripData.EQP_ID = param?.EQP_ID;
            stripData.GOOD_QTY = goodQty;
            stripData.REJECT_QTY = rejectQty;
            stripData.DUMMY_QTY = dummyQty;
            stripData.X_OUT_QTY = xoutQty;
            stripData.CURR_PASS = param.CURR_PASS;
            stripData.TOTAL_PASS = param.TOTAL_PASS;
            stripData.EVENT_USER = param.EVENT_USER;
            stripData.EVENT_NAME = param.EVENT_NAME;
            stripData.EVENT_TIME = DateTime.Now;
            helper.AddUpdateTrans(stripData);
            #endregion

            #region 新增STRIP_MAP_HIST表的数据
            var stripMapHistData = tnt.Select<StripMap>(("STRIP_ID", param.STRIP_ID)).FirstOrDefault();
            var stripMapHist = new StripMapHist
            {
                STRIP_ID = stripMapHistData.STRIP_ID,
                ORIG_LOCATION = stripMapHistData.ORIG_LOCATION,
                ROWS = stripMapHistData.ROWS,
                COLUMNS = stripMapHistData.COLUMNS,
                BLOCK = stripMapHistData.BLOCK,
                CELL_STATES = stripMapHistData.CELL_STATES,
                FILE_NAME = stripMapHistData.FILE_NAME,
                TIME_KEY = TimeUtil.GetNowDateTime_20(),
                EQP_ID = param.EQP_ID,
                CURR_PASS = param.CURR_PASS,
                TOTAL_PASS = param.TOTAL_PASS,
                EVENT_USER = param.EVENT_USER,
                EVENT_NAME = param.EVENT_NAME,
                EVENT_TIME = DateTime.Now,
                CELL_GRADES = param.CELL_GRADES
            };
            helper.AddInsertTrans(stripMapHist);
            #endregion

            #region 更新STRIP_MAP 表的数据
            var stripMap = tnt.Select<StripMap>(("STRIP_ID", param.STRIP_ID)).FirstOrDefault();
            stripMap.EQP_ID = param.EQP_ID;
            stripMap.CURR_PASS = param.CURR_PASS;
            stripMap.TOTAL_PASS = param.TOTAL_PASS;
            stripMap.EVENT_USER = param.EVENT_USER;
            stripMap.EVENT_NAME = param.EVENT_NAME;
            stripMap.EVENT_TIME = DateTime.Now;
            stripMap.CELL_GRADES = param.CELL_GRADES;
            helper.AddUpdateTrans(stripMap);
            #endregion

            #region 处理带标识的CELL_GRADES
            var originalStripMap = tnt.Select<StripMap>(("STRIP_ID", param.STRIP_ID)).FirstOrDefault();
            var stripDefectCodeMap = tnt.Select<StripDefectCodeMap>(
                    ("STRIP_ID", param.STRIP_ID),
                    ("LOT_ID", param.LOT_ID),
                    ("EQP_ID", param.EQP_ID)).FirstOrDefault();
            var allCellGrades = null == stripDefectCodeMap ? param.CELL_GRADES : stripDefectCodeMap.CELL_DEFECTCODE;
            var allCellGradeArr = allCellGrades.Split(",");

            //任何状态修改成坏品（NoDie,X-out,R）都需要记录每个点的不良原因
            stripAlarmList.ForEach((item) =>
            {
                var selectGrade = item.selectedGrades.Split(';');
                var gradeIndex = int.Parse(selectGrade[0]);
                allCellGradeArr[gradeIndex] = selectGrade[1];
            });

            //同一个点，坏改好，需要把不良记录标志为失效
            var oldCellGrades = originalStripMap.CELL_GRADES.Split(",");
            var newCellGrades = param.CELL_GRADES.Split(",");
            var waitResList = newCellGrades.Where((v, i) => {
                var temp = v;
                if (v == param.GOODCODE
                    && (CommonConst.DefectCode.X_OUT.Equals(oldCellGrades[i])
                        || CommonConst.DefectCode.REJECT.Equals(oldCellGrades[i])
                        || CommonConst.DefectCode.NODIE.Equals(oldCellGrades[i])
                        )
                    )
                {
                    allCellGradeArr[i] = CommonConst.DefectCode.STRIP_DEFECTCODE_MAP_INVALID;
                }
                else {
                    temp = string.Empty;
                }
                return v == temp;
            });
            //waitResList变量未使用，但不可以省略，必须等循环体中的代码执行完
            Console.WriteLine("stripGoodList::::" + waitResList?.ToList());
            //保存标识后的 CELL_GRADES
            CreateOrUpdateStripDefectCodeMap(stripDefectCodeMap, allCellGradeArr, stripMap.STRIP_ID, 
                param.LOT_ID, param.EQP_ID, param.EQP_TYPE, param.CURR_PASS, param.EVENT_USER, helper);

            #endregion 

            return helper.RunTransaction() > 0;
        }

        /// <summary>
        /// 记录标识后的 CELL_GRADES
        /// </summary>
        /// <param name="stripDefectCodeMap"></param>
        /// <param name="allCellGradeArr"></param>
        /// <param name="stripId"></param>
        /// <param name="lotId"></param>
        /// <param name="eqpId"></param>
        /// <param name="eqpType"></param>
        /// <param name="currPass"></param>
        /// <param name="userId"></param>
        /// <param name="helper"></param>
        private static void CreateOrUpdateStripDefectCodeMap(StripDefectCodeMap stripDefectCodeMap, string[] allCellGradeArr, 
            string stripId, string lotId, string eqpId, string eqpType, string currPass, string userId, TransactionHelper helper)
        {
            if (null == stripDefectCodeMap)
            {
                //STRIP_DEFECTCODE_MAP新增记录
                StripDefectCodeMap addItem = new StripDefectCodeMap
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    STRIP_ID = stripId,
                    LOT_ID = lotId,
                    EQP_ID = eqpId,
                    CURR_PASS_NAME = eqpType + currPass,
                    CELL_DEFECTCODE = string.Join(",", allCellGradeArr),
                    EVENT_USER = userId,
                    EVENT_NAME = CommonConst.EVENT_NAME.StripModify,
                    EVENT_TIME = DateTime.Now
                };
                helper.AddInsertTrans<StripDefectCodeMap>(addItem);

                //STRIP_DEFECTCODE_MAP_HIS新增记录
                StripDefectCodeMapHis addHisItem = new StripDefectCodeMapHis
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    STRIP_ID = addItem.STRIP_ID,
                    LOT_ID = addItem.LOT_ID,
                    EQP_ID = addItem.EQP_ID,
                    CURR_PASS_NAME = addItem.CURR_PASS_NAME,
                    CELL_DEFECTCODE = addItem.CELL_DEFECTCODE,
                    EVENT_USER = addItem.EVENT_USER,
                    EVENT_NAME = addItem.EVENT_NAME,
                    EVENT_TIME = addItem.EVENT_TIME
                };
                helper.AddInsertTrans<StripDefectCodeMapHis>(addHisItem);
            }
            else
            {
                //STRIP_DEFECTCODE_MAP更新记录
                stripDefectCodeMap.CELL_DEFECTCODE = string.Join(",", allCellGradeArr);
                stripDefectCodeMap.CURR_PASS_NAME = eqpType + currPass;
                stripDefectCodeMap.EVENT_USER = userId;
                stripDefectCodeMap.EVENT_TIME = DateTime.Now;
                helper.AddUpdateTrans<StripDefectCodeMap>(stripDefectCodeMap);

                //STRIP_DEFECTCODE_MAP_HIS新增记录
                StripDefectCodeMapHis addHisItem = new StripDefectCodeMapHis
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    STRIP_ID = stripDefectCodeMap.STRIP_ID,
                    LOT_ID = stripDefectCodeMap.LOT_ID,
                    EQP_ID = stripDefectCodeMap.EQP_ID,
                    CURR_PASS_NAME = stripDefectCodeMap.CURR_PASS_NAME,
                    CELL_DEFECTCODE = stripDefectCodeMap.CELL_DEFECTCODE,
                    EVENT_USER = stripDefectCodeMap.EVENT_USER,
                    EVENT_NAME = stripDefectCodeMap.EVENT_NAME,
                    EVENT_TIME = stripDefectCodeMap.EVENT_TIME
                };
                helper.AddInsertTrans<StripDefectCodeMapHis>(addHisItem);
            }
        }
        #endregion


        #region strip追溯
        /// <summary>
        /// 根据基板编号获取基板块多Die信息
        /// </summary>            
        public Dictionary<string, object> GetMultiDieInfo(StripPageV param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { CommonConst.ResultKey.IsOk,false },
                            { CommonConst.ResultKey.Msg, null },
                            { "stripMapInfo", null},
                            { "colormapping", null},
                            {"stripTraceMap",null },//基板上基板块对应的wafer信息
                            {"stripImgLoacationToEqpLoacation",null }//Strip Img和设备对应关系
                        };
            StripMap obj;
            try
            {

                #region 查询基板信息
                obj = GetStripMapByStripID(param.STRIP_ID);
                if (obj != null)
                {
                    string sDefectCodeList = obj.CELL_GRADES;
                    if (obj.BLOCK * obj.ROWS * obj.COLUMNS != sDefectCodeList.Split(',').Length)
                    {
                        dic[CommonConst.ResultKey.IsOk] = false;
                        dic[CommonConst.ResultKey.Msg] = "基板行列数和Code数量不匹配";
                        return dic;
                    }

                    List<StripEqp> lstStripEqp = GetLstStripEqp(param.STRIP_ID.Substring(0, 15));

                    var colorMapParam = new QueryColorMapParam
                    {
                        stripMap = obj,
                        stripPageV = param,
                        lstStripEqp = lstStripEqp,
                        sDefectCodeList = sDefectCodeList
                    };

                    var colorMapResult = GetColorMapByStripInfo(colorMapParam);
                    dic["stripMapInfo"] = obj;
                    dic["colormapping"] = colorMapResult.dicDrawMapColor;
                #endregion
                #region 查询基板对应的wafer信息
                    string stripId = (!string.IsNullOrEmpty(param.LOT_ID)) ? param.LOT_ID.ToUpper() : param.STRIP_ID.ToUpper().Substring(0, 15);
                    var stripWafermap = GetWEBQueryData("GetStripWaferList", "V200_0006", ("STRIP_ID", stripId)).ToList<StripWaferMap>();

                    var dieTraceInfos = new List<DieTraceInfo>();

                    stripWafermap.AsParallel().ForAll(p =>
                    {
                        var dieTraceInfo = new DieTraceInfo
                        {
                            WaferId = p.WAFER_ID,
                            stripTraceMap = new ConcurrentDictionary<Point, string>()
                        };
                        p.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(x =>
                        {
                            if (!string.IsNullOrEmpty(x))
                            {
                                var stripX = int.Parse(x.Split(',')[0]);
                                var stripY = int.Parse(x.Split(',')[1]);
                                var waferX = x.Split(',')[2];
                                var waferY = x.Split(',')[3];
                                dieTraceInfo.stripTraceMap.TryAdd(new Point(stripX,stripY), $"{stripX},{stripY},{waferX},{waferY},{p.WAFER_ID},{p.EQP_ID},{p.MODEL_ID},{p.CURR_PASS},{p.TOTAL_PASS},{p.DEVICE_ID},{p.FNLOC},{p.FFROT},{p.LAYOUT},{p.CUST_ID}");
                            }
                        });
                        dieTraceInfos.Add(dieTraceInfo);
                    });
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic["stripTraceMap"] = dieTraceInfos;
                    #endregion
                    #region 获取人视角和设备视角下基板坐标的映射
                    //注意，此处的ModelId是参数传来的ModelId，不是当前StripMap中Eqp的ModelID
                    GetStripMapInfo(param.MODEL_ID, out var stripOrigin);
                    //Strip Img和设备对应关系
                    GenerateStripCoordinatesMapping((int)obj.ROWS, (int)obj.COLUMNS, (int)obj.BLOCK, stripOrigin, out var stripImgLoacationToEqpLoacation);
                    dic["stripImgLoacationToEqpLoacation"] = stripImgLoacationToEqpLoacation;
                    #endregion
                }
                return dic;
            }
            catch
            {
                return new Dictionary<string, object>();
                //8
            }
        }
        /// <summary>
        /// strip追溯页面转移记录导出
        /// </summary>
        /// <param name="param"></param>
        public Dictionary<string, object> ExportMultiDieTransferData(StripWaferMap param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { CommonConst.ResultKey.IsOk,false },
                            { CommonConst.ResultKey.Msg, null },
                            { "list", null},

                        };
            var list = new List<WaferTransfer>();
            #region 获取基础信息
            //根据查询条件获取STRIP_WAFERMAP表中对应的基板信息
            var StripDataList = _dataCenter.QueryDataTable("GetStripWaferMappingData","V200_0008",("LOT_ID",param.LOT_ID),("STRIP_ID",param.STRIP_ID)).ToList<StripWaferMap>();

            

            //从WAFERMAP表中查对应的wafer的信息
            var waferTransMaps = new List<WaferTransMap>();
            var waferList = StripDataList.GroupBy(e => e.WAFER_ID).Select(item=>item.Key).ToList();
            StripDataList.ForEach(item =>
            {
                
                var waferMap = tnt.Select<WaferMap>(("WAFER_ID", item.WAFER_ID)).FirstOrDefault();
                if (null == waferMap) return;
                var modelId = tnt.Select<Eqp>(("EQP_ID", waferMap.EQP_ID))?.FirstOrDefault().MODEL_ID;
                var waferBin = new WaferBinList
                {
                    FNLOC = waferMap.FNLOC,
                    FFROT = waferMap.FFROT,
                    EQ_BCEQU = waferMap.EQ_BCEQU,
                    ORIGIN_BINLIST = waferMap.ORIGIN_BINLIST,
                    MODEL_ID = modelId,
                    ROWCT = waferMap.ROWCT,
                    COLCT = waferMap.COLCT
                };

                var stripWaferMap = new StripWaferMap
                {
                    MODEL_ID = modelId
                };

                var waferInfo = GetWaferInfos(stripWaferMap, waferBin);
                var waferTransMap = new WaferTransMap();
                waferTransMap.waferId =item.WAFER_ID;
                waferTransMap.waferImgToEqpLocation = waferInfo.waferImgLocationToEqpLocation;
                waferTransMap.waferImgToPersonLocation = waferInfo.waferImgLocationToPerson;

                waferTransMaps.Add(waferTransMap);

                var stripWaferMaps = new List<StripWaferMap>
                {
                    item
                };
                var WaferBinPointList = GetWaferPointBinList(stripWaferMaps);
                var transferData = ExportStripTranserData(stripWaferMaps, waferTransMaps[0].waferImgToPersonLocation, waferTransMaps[0].waferImgToEqpLocation, WaferBinPointList);
                transferData.TryGetValue("list", out var data);
                var convertData  = (List<WaferTransfer>) Convert.ChangeType(data, typeof(List<WaferTransfer>));//将object对象转为WAFER_TRANSFER集合
                convertData = null == convertData ? new List<WaferTransfer>(): convertData;
                list = list?.Concat(convertData)?.ToList<WaferTransfer>();
            });
            #endregion
            dic[CommonConst.ResultKey.IsOk] = true; 
            dic["list"] = list;
            return dic;
        }
        #endregion

        #region strip 删除
        /// <summary>
        ///strip删除页面  查询未删除的数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapDelete(StripPageV param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null }
            };

            DataTable dt = GetWEBQueryData("GetStripList", "V200_0007", ("LOT_ID", param.LOT_ID));

            var listStripMapHist = dt.AsEnumerable().Select(p => new StripMap
            {
                STRIP_ID = p.Field<string>("STRIP_ID"),    // STRIP[table]
                LOT_ID = p.Field<string>("LOT_ID"),
                EQP_ID = p.Field<string>("EQP_ID"),
                GOOD_QTY = long.Parse(p["GOOD_QTY"].ToString()),
                REJECT_QTY = long.Parse(p["REJECT_QTY"].ToString()),
                DUMMY_QTY = long.Parse(p["DUMMY_QTY"].ToString()),
                X_OUT_QTY = long.Parse(p["X_OUT_QTY"].ToString()),
                CURR_PASS = p.Field<string>("CURR_PASS"),
                TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                FILE_NAME = p.Field<string>("FILE_NAME"),
                EVENT_USER = p.Field<string>("EVENT_USER"),
                EVENT_NAME = p.Field<string>("EVENT_NAME"),
                EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                EQP_TYPE = p.Field<string>("EQP_TYPE"),
            }).ToList();

            var listStripMapHistData = listStripMapHist.OrderByDescending(o => o.EVENT_TIME).Skip(param.START).Take(param.PAGE_SIZE).ToList();
            dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",listStripMapHist.Count},
                            { "recordsFiltered", listStripMapHist.Count},
                            { "list", listStripMapHistData },
                        };
            return dic;

        }
        /// <summary>
        ///strip删除页面  查询已删除的数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapDeleteY(StripPageV param)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null }
            };

            DataTable dt = GetWEBQueryData("GetStripList", "V200_0016", ("LOT_ID", param.LOT_ID), ("EVENT_TIME_START", param.EVENT_TIME_START), ("EVENT_TIME_END", param.EVENT_TIME_END));

            if (dt?.Rows.Count > 0)
            {
                var listStripMapHist = dt.AsEnumerable().Select(p => new StripMapHist
                {
                    STRIP_ID = p.Field<string>("STRIP_ID"),    // STRIP[table]
                    LOT_ID = p.Field<string>("LOT_ID"),
                    EQP_ID = p.Field<string>("EQP_ID"),
                    GOOD_QTY = long.Parse(p["GOOD_QTY"].ToString()),
                    REJECT_QTY = long.Parse(p["REJECT_QTY"].ToString()),
                    DUMMY_QTY = long.Parse(p["DUMMY_QTY"].ToString()),
                    X_OUT_QTY = long.Parse(p["X_OUT_QTY"].ToString()),
                    CURR_PASS = p.Field<string>("CURR_PASS"),
                    TOTAL_PASS = p.Field<string>("TOTAL_PASS"),
                    FILE_NAME = p.Field<string>("FILE_NAME"),
                    EVENT_USER = p.Field<string>("EVENT_USER"),
                    EVENT_NAME = p.Field<string>("EVENT_NAME"),
                    EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                    TIME_KEY = p.Field<string>("TIME_KEY"),
                }).OrderBy(e => e.STRIP_ID).ToList();

                var listStripMapData = listStripMapHist.Skip(param.START).Take(param.PAGE_SIZE).ToList();
                dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",listStripMapHist.Count},
                            { "recordsFiltered", listStripMapHist.Count},
                            { "list", listStripMapData },
                        };
            }
            return dic;

        }
        /// <summary>
        /// 删除（一条数据）
        /// </summary>
        /// <param name="stripMap"></param>
        /// <returns></returns>
        public Dictionary<string, object> DeleteStripMap(StripMap stripMap)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, ""}
            };

            //执行删除操作
            _dataCenter.QueryExecute("DeleteStripByStripId", _dataCenter.GetDefaultVer()
                , ("TIME_KEY", TimeUtil.GetNowDateTime_20())
                , ("EVENT_USER", _userService.GetUser())
                , ("EVENT_NAME", CommonConst.EVENT_NAME.StripDelete)
                , ("STRIP_ID", stripMap.STRIP_ID));

            var existStrip = IsExistsWEBQueryData("IsExistsStrip", _dataCenter.GetDefaultVer(), ("STRIP_ID", stripMap.STRIP_ID));
            var existStripMap = IsExistsWEBQueryData("IsExistsStripMap", _dataCenter.GetDefaultVer(), ("STRIP_ID", stripMap.STRIP_ID));

            if (!existStrip && !existStripMap)
            {

                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "删除成功";
            }
            else
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "删除失败";
            }

            return dic;
        }
        /// <summary>
        /// 还原（一条数据）
        /// </summary>
        /// <param name="strip"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> RestoreStripMap(Strip strip, string UserId)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, ""}
            };

            var existStrip = IsExistsWEBQueryData("IsExistsStrip", _dataCenter.GetDefaultVer(), ("STRIP_ID", strip.STRIP_ID));
            var existStripMap = IsExistsWEBQueryData("IsExistsStripMap", _dataCenter.GetDefaultVer(), ("STRIP_ID", strip.STRIP_ID));
            if (existStrip && existStripMap)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "系统中存在该Strip,无法还原!";
                return dic;
            }
            //执行还原操作
            _dataCenter.QueryExecute("RevertDeletedStripByStripId", _dataCenter.GetDefaultVer()
                , ("EVENT_USER", UserId)
                , ("REVERTSTRIP_TIME_KEY", strip.TIME_KEY)
                , ("STRIP_ID", strip.STRIP_ID)
                , ("TIME_KEY", TimeUtil.GetNowDateTime_20())
                );

            existStrip = IsExistsWEBQueryData("IsExistsStrip", _dataCenter.GetDefaultVer(), ("STRIP_ID", strip.STRIP_ID));
            existStripMap = IsExistsWEBQueryData("IsExistsStripMap", _dataCenter.GetDefaultVer(), ("STRIP_ID", strip.STRIP_ID));
            if (existStrip && existStripMap)
            {
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "还原成功!";
            }
            else
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "还原失败!";
            }

            return dic;
        }


        /// <summary>
        /// 多选删除
        /// </summary>
        /// <param name="stripMapList"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> MultipleDeleteStrip(List<StripMap> stripMapList, string userId)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, ""}
            };
            try
            {
                var helper = new TransactionHelper();
                stripMapList.ForEach(e =>
                {
                    var strip = tnt.Select<Strip>(("STRIP_ID", e.STRIP_ID)).FirstOrDefault();
                    var stripMap = tnt.Select<StripMap>(("STRIP_ID", e.STRIP_ID)).FirstOrDefault();
                    if (strip != null&&stripMap!=null)
                    {
                        var stripHist = new StripHist()
                        {
                            TIME_KEY = TimeUtil.GetNowDateTime_20(),
                            STRIP_ID = strip?.STRIP_ID,
                            LOT_ID = strip.LOT_ID,
                            EQP_ID = strip.EQP_ID,
                            GOOD_QTY = strip.GOOD_QTY,
                            REJECT_QTY = strip.REJECT_QTY,
                            DUMMY_QTY = strip.DUMMY_QTY,
                            X_OUT_QTY = strip.X_OUT_QTY,
                            CURR_PASS = strip.CURR_PASS,
                            TOTAL_PASS = strip.TOTAL_PASS,
                            EVENT_USER = userId,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripDelete,
                            EVENT_TIME = DateTime.Now,
                            FILE_NAME = strip.FILE_NAME
                        };
                        var stripMapHist = new StripMapHist()
                        {
                            TIME_KEY = stripHist.TIME_KEY,
                            STRIP_ID = stripMap.STRIP_ID,
                            EQP_ID = stripMap.EQP_ID,
                            ORIG_LOCATION = stripMap.ORIG_LOCATION,
                            ROWS = stripMap.ROWS,
                            COLUMNS = stripMap.COLUMNS,
                            BLOCK = stripMap.BLOCK,
                            CELL_STATES = stripMap.CELL_STATES,
                            CELL_GRADES = stripMap.CELL_GRADES,
                            EVENT_USER = userId,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripDelete,
                            EVENT_TIME = DateTime.Now,
                            FILE_NAME = stripMap.FILE_NAME,
                            CURR_PASS = stripMap.CURR_PASS,
                            TOTAL_PASS = stripMap.TOTAL_PASS
                        };
                        helper.AddInsertTrans<StripHist>(stripHist);
                        helper.AddDeleteTrans<Strip>(new Strip { STRIP_ID = stripHist.STRIP_ID });
                        helper.AddInsertTrans<StripMapHist>(stripMapHist);
                        helper.AddDeleteTrans<StripMap>(new StripMap { STRIP_ID = stripMapHist.STRIP_ID });
                    }
                });
                if (helper.RunTransaction() > 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic[CommonConst.ResultKey.Msg] = "执行成功";
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "执行失败";
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 多选还原
        /// </summary>
        /// <param name="stripMapList"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> MultipleRestoreStrip(List<Strip> stripMapList, string userId)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, ""}
            };
            try
            {
                var helper = new TransactionHelper();
                stripMapList.ForEach(e =>
                {
                    var stripHist = tnt.Select<StripHist>(("TIME_KEY", e.TIME_KEY), ("STRIP_ID", e.STRIP_ID)).FirstOrDefault();
                    var stripMapHist = tnt.Select<StripMapHist>(("TIME_KEY", e.TIME_KEY), ("STRIP_ID", e.STRIP_ID)).FirstOrDefault();
                    if (stripHist != null && stripMapHist != null)
                    {
                        var strip = new Strip()
                        {
                            STRIP_ID = stripHist.STRIP_ID,
                            LOT_ID = stripHist.LOT_ID,
                            EQP_ID = stripHist.EQP_ID,
                            GOOD_QTY = stripHist.GOOD_QTY,
                            REJECT_QTY = stripHist.REJECT_QTY,
                            DUMMY_QTY = stripHist.DUMMY_QTY,
                            X_OUT_QTY = stripHist.X_OUT_QTY,
                            CURR_PASS = stripHist.CURR_PASS,
                            TOTAL_PASS = stripHist.TOTAL_PASS,
                            EVENT_USER = userId,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripRevert,
                            EVENT_TIME = DateTime.Now,
                            PLASMA_COUNT = "",
                            FILE_NAME = stripHist.FILE_NAME
                        };

                        var stripHistForStripHist = new StripHist()
                        {
                            TIME_KEY = stripHist.TIME_KEY,
                            STRIP_ID = stripHist.STRIP_ID,
                            LOT_ID = stripHist.LOT_ID,
                            EQP_ID = stripHist.EQP_ID,
                            GOOD_QTY = stripHist.GOOD_QTY,
                            REJECT_QTY = stripHist.REJECT_QTY,
                            DUMMY_QTY = stripHist.DUMMY_QTY,
                            X_OUT_QTY = stripHist.X_OUT_QTY,
                            CURR_PASS = stripHist.CURR_PASS,
                            TOTAL_PASS = stripHist.TOTAL_PASS,
                            EVENT_DESC = stripHist.EVENT_DESC,
                            EVENT_USER = userId,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripRevert,
                            EVENT_TIME = DateTime.Now,
                            FILE_NAME = stripHist.FILE_NAME
                        };

                        var stripMap = new StripMap()
                        {
                            STRIP_ID = stripMapHist.STRIP_ID,
                            EQP_ID = stripMapHist.EQP_ID,
                            ORIG_LOCATION = stripMapHist.ORIG_LOCATION,
                            ROWS = stripMapHist.ROWS,
                            COLUMNS = stripMapHist.COLUMNS,
                            BLOCK = stripMapHist.BLOCK,
                            CELL_STATES = stripMapHist.CELL_STATES,
                            CELL_GRADES = stripMapHist.CELL_GRADES,
                            EVENT_USER = userId,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripRevert,
                            EVENT_TIME = DateTime.Now,
                            FILE_NAME = stripMapHist.FILE_NAME,
                            CURR_PASS = stripMapHist.CURR_PASS,
                            TOTAL_PASS = stripMapHist.TOTAL_PASS
                        };

                        var stripMapForHist = new StripMapHist()
                        {
                            TIME_KEY = stripMapHist.TIME_KEY,
                            STRIP_ID = stripMapHist.STRIP_ID,
                            EQP_ID = stripMapHist.EQP_ID,
                            ORIG_LOCATION = stripMapHist.ORIG_LOCATION,
                            ROWS = stripMapHist.ROWS,
                            COLUMNS = stripMapHist.COLUMNS,
                            BLOCK = stripMapHist.BLOCK,
                            CELL_STATES = stripMapHist.CELL_STATES,
                            CELL_GRADES = stripMapHist.CELL_GRADES,
                            EVENT_USER = userId,
                            EVENT_NAME = CommonConst.EVENT_NAME.StripRevert,
                            EVENT_TIME = DateTime.Now,
                            FILE_NAME = stripMapHist.FILE_NAME,
                            CURR_PASS = stripMapHist.CURR_PASS,
                            TOTAL_PASS = stripMapHist.TOTAL_PASS
                        };
                        helper.AddInsertTrans<Strip>(strip);
                        helper.AddInsertTrans<StripHist>(stripHistForStripHist);
                        helper.AddInsertTrans<StripMap>(stripMap);
                        helper.AddInsertTrans<StripMapHist>(stripMapForHist);
                    }
                    
                });
                if (helper.RunTransaction() > 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic[CommonConst.ResultKey.Msg] = "执行成功";
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "执行失败";
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        #endregion

        #region strip转移记录
        /// <summary>
        /// 查询wafer的详细信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object>  GetWaferBinList(StripWaferMap param)
        {
            var dic = new Dictionary<string, object>
            {
                { "recordsTotal",0},
                { "recordsFiltered", 0},
                { "list", null },
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, "" },
                { "stripTransferMap", null },
                { "WaferMapInfo", null},
                { "WaferImgLocationToEqpLocation", null},
                { "WaferImgLocationToPersonLocation", null},
                { "StripDataList", null},
                { "StripImgLocationToEqpLocation", null},
                { "WaferBinPointList", null},
                { "colormapping", null},
                {"waferAngle",null } //晶圆角度
            };

            try
            {
                List<WaferBinList> waferBinList;
                var WaferGoodStr = new List<string>();
                //从WAFERMAP表中查查询Wafer信息
                if (!string.IsNullOrEmpty(param.DEVICE_ID))
                    waferBinList = GetWEBQueryData("GetWaferBinList", "V200_0002", ("WAFER_ID", param.WAFER_ID), ("DEVICE_ID", param.DEVICE_ID)).ToList<WaferBinList>();
                else
                    waferBinList = GetWEBQueryData("GetWaferBinList", _dataCenter.GetDefaultVer(), ("WAFER_ID", param.WAFER_ID)).ToList<WaferBinList>();

                if (waferBinList != null && waferBinList.Count > 0)
                {
                    var waferMap = waferBinList[0];
                    if (waferMap.CUST_ID.ToUpper().Trim() == "DEFAULT")
                    {
                        dic[CommonConst.ResultKey.IsOk] = false;
                        dic[CommonConst.ResultKey.Msg] = "此Map是Blind Map，无法进行单颗追溯";
                        return dic;
                    }
                    else
                    {
                        #region 获取WaferGoods判断字符
                        if (!string.IsNullOrWhiteSpace(waferMap.EQ_BCEQU) && !string.IsNullOrWhiteSpace(waferMap.EQ_NULBC))
                        {
                            waferMap.EQ_BCEQU.Split(',')?.ToList().ForEach(bc =>
                            {
                                WaferGoodStr.Add(bc);
                            });
                        }
                        else if (!string.IsNullOrWhiteSpace(waferMap.BCEQU) && waferMap.BCEQU.Length > 5)
                        {
                            //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
                            waferMap.BCEQU.Split(',')?.AsEnumerable().Where(w => w.IndexOf(':') >=1)?.ToList().ForEach(bc =>
                            {
                                var cstr = bc.Trim().Split(' ');
                                if (cstr.Length > 1) WaferGoodStr.Add(cstr[1][0].ToString());
                            });
                        }
                        else
                        {
                            WaferGoodStr.Add("1");
                            WaferGoodStr.Add("A");
                        }
                        /*** dic["WaferGoodStr"] = WaferGoodStr;**/
                        #endregion

                        var waferInfos = GetWaferInfos(param, waferMap);
                        dic["waferAngle"] = waferInfos.theRotationCount * 90;
                        dic["WaferMapInfo"] = waferInfos.waferMapInfo;
                        dic["WaferImgLocationToEqpLocation"] = waferInfos.waferImgLocationToEqpLocation;
                        dic["WaferImgLocationToPersonLocation"] = waferInfos.waferImgLocationToPerson;
                    }
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "未查询到该Wafer信息";
                    return dic;
                }


                //StripDataList 当前Wafer所对应的所有Strip数据
                // 20201225 可在点击StripList行时再查询
                List<StripWaferMap> StripDataList = GetWEBQueryData("GetStripWaferMappingData", "V200_0006",("WAFER_ID", param.WAFER_ID),("CURR_PASS", param.CURR_PASS),("MODEL_ID", param.MODEL_ID)).ToList<StripWaferMap>();
                
                dic["recordsFiltered"] = waferBinList.Count;
                dic["recordsTotal"] = waferBinList.Count;
                dic["list"] = waferBinList;

                //TransferMap
               var stripTransferMap = new ConcurrentDictionary<string, string>(); 
                StripDataList.AsParallel().ForAll(p =>
                {
                    p.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(x =>
                    {
                        if (!string.IsNullOrEmpty(x))
                        {
                            var stripX = x.Split(',')[0];
                            var stripY = x.Split(',')[1];
                            var waferX = x.Split(',')[2];
                            var waferY = x.Split(',')[3];
                            stripTransferMap.TryAdd($"{p.STRIP_ID},{stripX},{stripY},{param.CURR_PASS}", $"{waferX},{ waferY}");
                        }                        
                    });
                });

                //TransferMap

               var WaferBinPointList = GetWaferPointBinList(StripDataList);

                dic["WaferBinPointList"] = WaferBinPointList;
                dic["stripTransferMap"] = stripTransferMap;
                dic["StripDataList"] = StripDataList;

                var stripMap = StripDataList.FirstOrDefault();
                DataTable dtLotOrderLine = GetMesLotInfo(stripMap.STRIP_ID.Substring(0, 15));
                var lot_orderline = ConvertNullToEmpty(dtLotOrderLine.AsEnumerable().Select(p => new { LOT_ORDER_LINE = p.Field<string>("LOT_ORDER_LINE") }).AsEnumerable().FirstOrDefault()?.LOT_ORDER_LINE);
                GetColorMapping(stripMap.MODEL_ID, ConvertNullToEmpty(stripMap.CURR_PASS), ConvertNullToEmpty(stripMap.TOTAL_PASS), lot_orderline, out var dummyCode, out var goodCode, out var colormapping);

                //注意，此处的ModelId是参数传来的ModelId，不是当前StripMap中Eqp的ModelID
                GetStripMapInfo(param.MODEL_ID, out var stripOrigin);
                //Strip Img和设备对应关系
                GenerateStripCoordinatesMapping(stripMap.ROWS.Value, stripMap.COLUMNS.Value,stripMap.BLOCK.Value, stripOrigin, out var stripImgLoacationToEqpLoacation);

                dic["colormapping"] = colormapping;
                dic["StripImgLocationToEqpLocation"] = stripImgLoacationToEqpLoacation;

                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = string.Empty;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 获取WaferPointBinList 的数据
        /// Strip 数据处理
        /// </summary>
        /// <param name="StripDataList"></param>
        public ConcurrentDictionary<Point, BinInfo> GetWaferPointBinList(List<StripWaferMap> StripDataList)
        {
            var WaferBinPointList = new ConcurrentDictionary<Point, BinInfo>();
            StripDataList?.ForEach(strip =>
            {
                //将Wafer和其对应的Strip取出 
                strip.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(data =>
                {//解析TransferList 注意Strip存在堆叠类型, 有一对多现象
                    var map = data.Split(',');
                    if (map.Length == 4
                    && int.TryParse(map[0], out int x)
                    && int.TryParse(map[1], out int y)
                    && int.TryParse(map[2], out int xw)
                    && int.TryParse(map[3], out int yw))
                    {
                        var stripPoint = new Point(x, y);
                        var waferPoint = new Point(xw, yw);
                        WaferBinPointList.TryAdd(waferPoint, new BinInfo()
                        {
                            WaferId= strip.WAFER_ID,//多die 转移记录导出功能中 记录strip对应多个wafer
                            StripId = strip.STRIP_ID,
                            EqpId = strip.EQP_ID,
                            Columns = (int)strip.COLUMNS,
                            Rows = (int)strip.ROWS,
                            WaferPoint = waferPoint,
                            MoveToPoint = waferPoint,
                            StripPoint = stripPoint,
                            EventTime = strip.EVENT_TIME
                        });
                    }
                });
            });
            return WaferBinPointList;
        }
        /// <summary>
        ///  strip追溯页面 获取wafer相关的信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="waferMap"></param>
        public WaferInfos GetWaferInfos(StripWaferMap param, WaferBinList waferMap)
        {
            GetWaferMapInfo(param.MODEL_ID, waferMap.FNLOC, waferMap.FFROT, out var waferOrigin, out var theRotationCount, out var isEven, out var isExchangeXY);

            string thebinList = !string.IsNullOrEmpty(waferMap.ORIGIN_BINLIST) ? waferMap.ORIGIN_BINLIST : waferMap.BIN_LIST;
            int theRow = isEven ? waferMap.ROWCT.Value : waferMap.COLCT.Value;
            int theCol = isEven ? waferMap.COLCT.Value : waferMap.ROWCT.Value;
            if (theRotationCount != 0)
            {
                var waferMapConvert = new WaferMapConvertor();
                waferMapConvert.SetSourceMap(thebinList, waferMap.ROWCT.Value, waferMap.COLCT.Value, "", "");
                thebinList = waferMapConvert.GetWaferMap(waferMap.ROWCT.Value, waferMap.COLCT.Value, theRotationCount, "0");
                waferMapConvert.ClearWaferMap();
            }

            //网页坐标和设备坐标的对应关系 
            GenerateWaferCoordinatesMapping(theRow, theCol, isExchangeXY, waferOrigin, out var waferImgLocationToEqpLocation, out var msg);
            //网页坐标和人视角坐标对应关系
            GenerateWaferCoordinatesMapping(theRow, theCol, isExchangeXY, waferOrigin, out var waferImgLocationToPerson, out var _msg);

            var waferMapInfo = new StripWaferMap()
            {
                WAFER_ID = param.WAFER_ID,
                MODEL_ID = param.MODEL_ID,
                CURR_PASS = param.CURR_PASS,
                TOTAL_PASS = param.TOTAL_PASS,
                FNLOC = waferMap.FNLOC,
                FFROT = waferMap.FFROT,
                ROWS = theRow,
                COLUMNS = theCol,
                BIN_LIST = thebinList,
                EQ_BCEQU = waferMap.EQ_BCEQU,
                EQ_NULBC = waferMap.EQ_NULBC
            };
            var waferInfos = new WaferInfos
            {
                theRotationCount = theRotationCount,
                waferImgLocationToEqpLocation = waferImgLocationToEqpLocation,
                waferMapInfo = waferMapInfo,
                waferImgLocationToPerson = waferImgLocationToPerson
            };

            return waferInfos;
        }


        /// <summary>
        /// 预览功能
        /// 通过前端输入的行和列的信息 查找对应在基板上的信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> HandleStripWaferOffSet(StripWaferMapOffset param)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null},
                { "StripDataList", null},
                { "stripTransferMap",null},
                {"LocationToImgMapping",null },//wafer图的坐标映射
                {"WaferBinPointList",null },
                {"binList",null }//如果进行角度预览 就将旋转过后的数据返给前端
            };
            try
            {
                var waferMapConvert = new WaferMapConvertor();

                var WaferBinPointList = new ConcurrentDictionary<Point, BinInfo>();  //用于存放Wafer坐标所对应的Bin信息

                var WaferBinPointListSelected = new ConcurrentBag<BinInfo>();



                //将前端传过来的行、列数转换为int
                _ = int.TryParse(param.X, out var offSetX);
                _ = int.TryParse(param.Y, out var offSetY);

                List<WaferBinList> waferBinList;
                //从WAFERMAP表中查Wafer信息
                if (!string.IsNullOrEmpty(param.DEVICE_ID))
                    waferBinList = GetWEBQueryData("GetWaferBinList", "V200_0002", ("WAFER_ID", param.WAFER_ID), ("DEVICE_ID", param.DEVICE_ID)).ToList<WaferBinList>();
                else
                    waferBinList = GetWEBQueryData("GetWaferBinList", _dataCenter.GetDefaultVer(), ("WAFER_ID", param.WAFER_ID)).ToList<WaferBinList>();

                var waferMap = waferBinList[0];
                if (waferMap == null)
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "没有Wafer信息!";
                    return dic;
                }
                GetWaferMapInfo(param.MODEL_ID, waferMap.FNLOC, waferMap.FFROT, out var waferOrigin, out var theRotationCount, out var isEven, out var isExchangeXY);

                string thebinList = !string.IsNullOrEmpty(waferMap.ORIGIN_BINLIST) ? waferMap.ORIGIN_BINLIST : waferMap.BIN_LIST;
                int theRow = isEven ? waferMap.ROWCT.Value : waferMap.COLCT.Value;
                int theCol = isEven ? waferMap.COLCT.Value : waferMap.ROWCT.Value;
                if (theRotationCount != 0) //旋转次数不等于0 即需要进行旋转
                {
                    waferMapConvert.SetSourceMap(thebinList, waferMap.ROWCT.Value, waferMap.COLCT.Value, "", "");
                    thebinList = waferMapConvert.GetWaferMap(waferMap.ROWCT.Value, waferMap.COLCT.Value, theRotationCount, "0");
                    waferMapConvert.ClearWaferMap();
                }
                //获取Wafer图的坐标映射
                GenerateWaferCoordinatesMapping(new Point(theCol, theRow), isExchangeXY, waferOrigin, out var LocationToImgMapping, out var msg, false);
                dic["LocationToImgMapping"] = LocationToImgMapping;

                //获取当前Wafer所对应的所有Strip数据
                List<StripWaferMap> StripDataList = GetWEBQueryData("GetStripWaferMappingData", "V200_0002",
                                                                    ("WAFER_ID", param.WAFER_ID),
                                                                    ("CURR_PASS", param.CURR_PASS),
                                                                    ("MODEL_ID", param.MODEL_ID)).ToList<StripWaferMap>();

                #region  计算WaferGoodStr
                var WaferGoodStr = new List<string>(); //WaferGood判断字符串
                if (!string.IsNullOrWhiteSpace(waferMap.EQ_BCEQU) && !string.IsNullOrWhiteSpace(waferMap.EQ_NULBC)) //BCEQU 设备当前设置的好品标识  NULBC 设备当前设置的空芯片标识
                {
                    waferMap.EQ_BCEQU.Split(',')?.ToList().ForEach(bc =>
                    {
                        WaferGoodStr.Add(bc);
                    });
                }
                else if (!string.IsNullOrWhiteSpace(waferMap.BCEQU) && waferMap.BCEQU.Length > 5)
                {
                    //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
                   /***  waferMap.BCEQU.Split(',')?.AsEnumerable().Where(w => w.IndexOf(':') >= 0)?.ToList().ForEach(bc => ***/
                    waferMap.BCEQU.Split(',')?.AsEnumerable().Where(w => w.Contains(':'))?.ToList().ForEach(bc =>
                    {
                        var cstr = bc.Trim().Split(' ');
                        if (cstr.Length > 1) WaferGoodStr.Add(cstr[1][0].ToString());
                    });
                }
                else
                {
                    WaferGoodStr.Add("1");
                    WaferGoodStr.Add("A");
                }
                #endregion

                #region wafer图中被选中的坐标集合
                var selectedWaferBins = ((JArray)param.BIN_SELECTED).Select(x => new WaferBinInfo()
                {
                    STRIP_ID = (string)x["STRIP_ID"],
                    X = (int)x["X"],
                    Y = (int)x["Y"]
                }).ToList();


                var waferPoints = selectedWaferBins.Select(x => new Point(x.X, x.Y)).ToList();
                #endregion

                #region 坐标偏移预览
                if (!string.IsNullOrWhiteSpace(param.X)&& param.X!="0" || !string.IsNullOrWhiteSpace(param.Y) && param.Y != "0")
                {
                   
                    StripDataList?.ForEach(strip =>
                    {
                        var stripDataArray = strip.CELL_GRADES.Split(',');
                        # region 将Wafer和其对应的Strip取出
                        strip.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(data =>
                        {//解析TransferList 注意Strip存在堆叠类型, 有一对多现象
                            var map = data.Split(',');
                            if (map.Length == 4
                            && int.TryParse(map[0], out int x)
                            && int.TryParse(map[1], out int y)
                            && int.TryParse(map[2], out int xw)
                            && int.TryParse(map[3], out int yw))
                            {
                                var stripPoint = new Point(x, y);
                                var waferPoint = new Point(xw, yw);
                                WaferBinPointList.TryAdd(waferPoint, new BinInfo()
                                {
                                    StripId = strip.STRIP_ID,
                                    WaferPoint = waferPoint,
                                    MoveToPoint = waferPoint,
                                    StripPoint = stripPoint,
                                    EventTime = strip.EVENT_TIME
                                });
                                if (waferPoints.Contains(waferPoint))
                                    WaferBinPointListSelected.Add(new BinInfo()
                                    {
                                        StripId = strip.STRIP_ID,
                                        WaferPoint = waferPoint,
                                        MoveToPoint = waferPoint,
                                        StripPoint = stripPoint,
                                        EventTime = strip.EVENT_TIME
                                    });
                            }
                        });
                        #endregion
                        var lotList = selectedWaferBins.Select(x => x.STRIP_ID.Substring(0, 15)).ToList();
                        var stripIdList = selectedWaferBins.GroupBy(x => new { x.STRIP_ID });//将wafer图上被选中的Die 按基板编号分组
                        lotList.ForEach(lot =>
                        {
                            DataTable dtLotOrderLine = GetMesLotInfo(lot);
                            var lot_orderline = ConvertNullToEmpty(dtLotOrderLine.AsEnumerable().Select(p => new { LOT_ORDER_LINE = p.Field<string>("LOT_ORDER_LINE") }).AsEnumerable().FirstOrDefault()?.LOT_ORDER_LINE);

                            foreach (var g in stripIdList)
                            {
                                var stripMap = StripDataList.FirstOrDefault(p => p.STRIP_ID == g.Key.STRIP_ID);
                                GetColorMapping(stripMap.MODEL_ID, ConvertNullToEmpty(stripMap.CURR_PASS), ConvertNullToEmpty(stripMap.TOTAL_PASS), lot_orderline, out var dummyCode, out var goodCode, out var colormapping);
                                GetStripMapInfo(param.MODEL_ID, out var stripOrigin);
                                var stripSize = new Point((int)stripMap.COLUMNS * stripMap.BLOCK.Value, stripMap.ROWS.Value);
                                GenerateStripCoordinatesMapping(stripSize, stripOrigin, out var o2iMapping, false);

                                var lstBinInfo = WaferBinPointListSelected.Where(p => p.StripId == stripMap.STRIP_ID);//是被选中的Die
                                Parallel.ForEach(lstBinInfo, map =>
                                {
                                    //计算Strip图像坐标
                                    var imgPointStrip = o2iMapping[map.StripPoint];
                                    //计算Strip数据序号
                                    var indexStrip = imgPointStrip.X + imgPointStrip.Y * stripSize.X;
                                    if (stripDataArray.Length > indexStrip)
                                    {
                                        //取得Strip数据
                                        var data = stripDataArray[indexStrip];
                                        //如果Strip上此块是Good 
                                        if (data == goodCode)
                                        {
                                            //计算位移
                                            #region 根据设备型号，确认wafermap位移
                                            switch (waferOrigin)
                                            {
                                                case OriginLocation.Center:
                                                    var mapCol = waferMap.COLCT;
                                                    var mapRow = waferMap.ROWCT;
                                                    int _x = offSetX;
                                                    int _y = offSetY;
                                                    if (mapCol % 2 == 0)//x轴没有0坐标点
                                                    {
                                                        if (map.MoveToPoint.X < 0 && map.MoveToPoint.X + offSetX >= 0)
                                                        {
                                                            _x = offSetX + 1;
                                                        }
                                                        if (map.MoveToPoint.X > 0 && map.MoveToPoint.X + offSetX <= 0)
                                                        {
                                                            _x = offSetX - 1;
                                                        }
                                                    }
                                                    if (mapRow % 2 == 0)//y轴没有0坐标点
                                                    {
                                                        if (map.MoveToPoint.Y > 0 && map.MoveToPoint.Y - offSetY <= 0)
                                                        {
                                                            _y = offSetY + 1;
                                                        }
                                                        if (map.MoveToPoint.Y < 0 && map.MoveToPoint.Y - offSetY >= 0)
                                                        {
                                                            _y = offSetY - 1;
                                                        }
                                                    }
                                                    map.MoveToPoint.Offset(_x, -_y);
                                                    break;
                                                case OriginLocation.DownLeft:
                                                    map.MoveToPoint.Offset(offSetX, -offSetY);
                                                    break;
                                                case OriginLocation.UpLeft:
                                                    if (stripMap.MODEL_ID == CommonConst.Models.ESEC2100)
                                                        map.MoveToPoint.Offset(offSetY, offSetX);
                                                    else
                                                        map.MoveToPoint.Offset(offSetX, offSetY);
                                                    break;
                                                case OriginLocation.UpRight:
                                                    map.MoveToPoint.Offset(-offSetX, offSetY);
                                                    break;
                                                case OriginLocation.DownRight:
                                                    if (stripMap.MODEL_ID == CommonConst.Models.ESEC2100)
                                                        map.MoveToPoint.Offset(-offSetY, -offSetX);
                                                    else
                                                        map.MoveToPoint.Offset(-offSetX, -offSetY);
                                                    break;
                                            }
                                            #endregion
                                            if (LocationToImgMapping.TryGetValue(map.MoveToPoint, out Point value))
                                            {
                                                //换算Wafer坐标系
                                                var imgPointWafer = value;
                                                //计算Wafer数据序号
                                                var indexWafer = imgPointWafer.X + imgPointWafer.Y * theCol;
                                                //取得平移之后的Wafer数据
                                                var txtWafer = thebinList[indexWafer];
                                                if (!WaferGoodStr.Contains(txtWafer.ToString()))
                                                {
                                                    stripDataArray[indexStrip] = CommonConst.DefectCode.TRACE_REJECTCODE;
                                                }
                                            }
                                            else
                                            {
                                                //如果移动坐标后超出界限,设置为REJECT并清除坐标
                                                /***stripDataArray[indexStrip] = strREJECT[0].Value.ENUM_VAL;***/
                                                stripDataArray[indexStrip] = CommonConst.DefectCode.TRACE_REJECTCODE;
                                                map.MoveToPoint = Point.Empty;
                                            }
                                        }
                                    }
                                });


                            }
                        });
                        #region 更新CELL_GRADES与TRANSFER_LIST 
                        WaferBinPointListSelected.Where(wb => wb.StripId == strip.STRIP_ID).ToList().ForEach(sl =>
                        {
                            if (sl.MoveToPoint != Point.Empty) WaferBinPointList[sl.WaferPoint].WaferPoint = sl.MoveToPoint;
                            else WaferBinPointList[sl.WaferPoint].WaferPoint = Point.Empty;
                        });

                        var transferList = new StringBuilder();
                        WaferBinPointList.Where(wb => wb.Value.StripId == strip.STRIP_ID && wb.Value.WaferPoint != Point.Empty).Select(a => a.Value).ToList().ForEach(b =>
                        {
                            transferList.Append($"{b.StripPoint.X},{b.StripPoint.Y},{b.WaferPoint.X},{b.WaferPoint.Y};");
                        });
                        StripDataList.FirstOrDefault(a => a.STRIP_ID == strip.STRIP_ID).TRANSFER_LIST = transferList.ToString().TrimEnd(';');
                        StripDataList.FirstOrDefault(a => a.STRIP_ID == strip.STRIP_ID).CELL_GRADES = string.Join(",", stripDataArray);
                        #endregion
                    });


                    dic["StripDataList"] = StripDataList;
                    dic["WaferBinPointList"] = WaferBinPointList;

                    //TransferMap
                    var stripTransferMap = new ConcurrentDictionary<string, string>();
                    StripDataList.AsParallel().ForAll(p =>
                    {
                        p.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(x =>
                        {
                            var stripX = x.Split(',')[0];
                            var stripY = x.Split(',')[1];
                            var waferX = x.Split(',')[2];
                            var waferY = x.Split(',')[3];
                            stripTransferMap.TryAdd($"{p.STRIP_ID},{stripX},{stripY},{param.CURR_PASS}", $"{waferX},{waferY}");
                        });
                    });
                    dic["stripTransferMap"] = stripTransferMap;
                    dic[CommonConst.ResultKey.IsOk] = true;
                }
                #endregion


                #region 角度偏移预览
                else if(!string.IsNullOrWhiteSpace(param.WAFER_ANGLE))
                {
                    _ = int.TryParse(param.WAFER_ANGLE, out var mapAngle);
                    int mapRotationCount = 0;
                    switch (mapAngle)
                    {
                        case 0:
                            /*** isEven = true;***/
                            mapRotationCount = 0;
                            break;
                        case 90:
                           /*** isEven = false;***/
                            mapRotationCount = 1;
                            break;
                        case 180:
                           /*** isEven = true; ***/
                            mapRotationCount = 2;
                            break;
                        case 270:
                           /*** isEven = false;**/
                            mapRotationCount = 3;
                            break;
                    }
                   _ = int.TryParse(waferMap.FNLOC, out var mapFnloc);
                    /***
                    //列
                    int mapCol = isEven ? waferMap.COLCT.Value : waferMap.ROWCT.Value;
                    //行
                    int mapRow = isEven ? waferMap.ROWCT.Value : waferMap.COLCT.Value;***/

                    //wafer图进行旋转预览
                    if (mapRotationCount != 0)
                    {
                        waferMapConvert.SetSourceMap(thebinList, waferMap.ROWCT.Value, waferMap.COLCT.Value, "", "");
                        thebinList = waferMapConvert.GetWaferMap(waferMap.ROWCT.Value, waferMap.COLCT.Value, mapRotationCount, "0");
                        waferMapConvert.ClearWaferMap();
                        dic["binList"] = thebinList;
                    }

                    var strip = StripDataList[0];
                    var stripSize = new Point(strip.COLUMNS.Value * strip.BLOCK.Value, strip.ROWS.Value);
                    //坐标映射
                    GenerateStripCoordinatesMapping(stripSize, waferOrigin, out var o2iMapping, false);

                    //将Wafer和其对应的Strip取出
                    StripDataList.ForEach(tmp =>
                    {

                        #region 将Wafer和其对应的Strip取出
                        tmp.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(data =>
                        {//解析TransferList 注意Strip存在堆叠类型, 有一对多现象
                            var map = data.Split(',');
                            if (map.Length == 4
                            && int.TryParse(map[0], out int x)
                            && int.TryParse(map[1], out int y)
                            && int.TryParse(map[2], out int xw)
                            && int.TryParse(map[3], out int yw))
                            {
                                var stripPoint = new Point(x, y);
                                var waferPoint = new Point(xw, yw);
                                WaferBinPointList.TryAdd(waferPoint, new BinInfo()
                                {
                                    StripId = tmp.STRIP_ID,
                                    WaferPoint = waferPoint,
                                    MoveToPoint = waferPoint,
                                    StripPoint = stripPoint,
                                    EventTime = tmp.EVENT_TIME
                                });
                                if (waferPoints.Contains(waferPoint))
                                    WaferBinPointListSelected.Add(new BinInfo()
                                    {
                                        StripId = tmp.STRIP_ID,
                                        WaferPoint = waferPoint,
                                        MoveToPoint = waferPoint,
                                        StripPoint = stripPoint,
                                        EventTime = tmp.EVENT_TIME
                                    });
                            }
                        });
                        #endregion
                    });
                   //基板和wafer数据对应
                    StripDataList.ForEach(tmp =>
                    {
                        var stripDataArray = tmp.CELL_GRADES.Split(',');
                        var lstBinInfo = param.WaferBinPointList.Where(p => p.Value.StripId == tmp.STRIP_ID);//是被选中的Die

                        Parallel.ForEach(lstBinInfo, para =>
                        {
                            DataTable dtLotOrderLine = GetMesLotInfo(para.Value.StripId.Substring(0, 15));
                            var lot_orderline = ConvertNullToEmpty(dtLotOrderLine.AsEnumerable().Select(p => new { LOT_ORDER_LINE = p.Field<string>("LOT_ORDER_LINE") }).AsEnumerable().FirstOrDefault()?.LOT_ORDER_LINE);
                            GetColorMapping(tmp.MODEL_ID, ConvertNullToEmpty(tmp.CURR_PASS), ConvertNullToEmpty(tmp.TOTAL_PASS), lot_orderline, out var dummyCode, out var goodCode, out var colormapping);

                            //计算Strip图像坐标
                            var imgPointStrip = o2iMapping[para.Value.StripPoint];
                            //计算Strip数据序号
                            var indexStrip = imgPointStrip.X + imgPointStrip.Y * stripSize.X;
                            if (stripDataArray.Length > indexStrip)
                            {
                                //取得Strip数据
                                var data = stripDataArray[indexStrip];

                                //如果Strip上此块是Good 
                                if (data==goodCode)
                                {
                                    if (LocationToImgMapping.TryGetValue(para.Value.MoveToPoint, out Point value))
                                    {
                                        //换算Wafer坐标系
                                        var imgPointWafer = value;
                                        //计算Wafer数据序号
                                        var indexWafer = imgPointWafer.X + imgPointWafer.Y * theCol;
                                        //取得平移之后的Wafer数据
                                        var txtWafer = thebinList[indexWafer];
                                        //当Strip上为Good,而Wafer上不是Good时 将Strip上的数据标记为REJECT
                                        if (!WaferGoodStr.Contains(txtWafer.ToString()))
                                        {
                                            stripDataArray[indexStrip] = CommonConst.DefectCode.TRACE_REJECTCODE;
                                        }

                                    }
                                    else
                                    {
                                        //如果移动坐标后超出界限,设置为REJECT并清除坐标
                                        stripDataArray[indexStrip] = CommonConst.DefectCode.TRACE_REJECTCODE;
                                        para.Value.MoveToPoint = Point.Empty;
                                    }
                                }
                            }
                        });
                        #region 更新CELL_GRADES与TRANSFER_LIST 
                        WaferBinPointListSelected.Where(wb => wb.StripId == tmp.STRIP_ID).ToList().ForEach(sl =>
                        {
                            if (sl.MoveToPoint != Point.Empty) WaferBinPointList[sl.WaferPoint].WaferPoint = sl.MoveToPoint;
                            else WaferBinPointList[sl.WaferPoint].WaferPoint = Point.Empty;
                        });

                        var transferList = new StringBuilder();
                        WaferBinPointList.Where(wb => wb.Value.StripId == tmp.STRIP_ID && wb.Value.WaferPoint != Point.Empty).Select(a => a.Value).ToList().ForEach(b =>
                        {
                            transferList.Append($"{b.StripPoint.X},{b.StripPoint.Y},{b.WaferPoint.X},{b.WaferPoint.Y};");
                        });
                        tmp.TRANSFER_LIST = transferList.ToString().TrimEnd(';');
                        tmp.CELL_GRADES = string.Join(",", stripDataArray);
                        /***StripDataList.FirstOrDefault(a => a.STRIP_ID == tmp.STRIP_ID).TRANSFER_LIST = transferList.ToString().TrimEnd(';');
                        //StripDataList.FirstOrDefault(a => a.STRIP_ID == tmp.STRIP_ID).CELL_GRADES = string.Join(",", stripDataArray); ***/

                        dic["StripDataList"] = StripDataList;
                        dic["WaferBinPointList"] = WaferBinPointList;

                        //TransferMap
                        var stripTransferMap = new ConcurrentDictionary<string, string>();
                        StripDataList.AsParallel().ForAll(p =>
                        {
                            p.TRANSFER_LIST.Split(';').AsEnumerable().AsParallel().ForAll(x =>
                            {
                                var stripX = x.Split(',')[0];
                                var stripY = x.Split(',')[1];
                                var waferX = x.Split(',')[2];
                                var waferY = x.Split(',')[3];
                                stripTransferMap.TryAdd($"{p.STRIP_ID},{stripX},{stripY},{param.CURR_PASS}", $"{waferX},{waferY}");
                            });
                        });
                        dic["stripTransferMap"] = stripTransferMap;
                        dic[CommonConst.ResultKey.IsOk] = true;

                        #endregion
                    });
                                           
                }
                #endregion

            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 转移记录导出
        /// 把那个基板的tracedata里的wafer坐标拿出来，根据key找到LocationToImagMapping里的value，在通过这个value去ImagToShowTipsMapping找value就得到Tips的坐标了
        /// </summary>
        /// <param name="StripDataList"></param>
        /// <param name="waferImgToPersonLocation"></param>
        /// <param name="waferImgToEqpLocation"></param>
        /// <param name="WaferBinPointList"></param>
        /// <returns></returns>
        public Dictionary<string, object> ExportStripTranserData(List<StripWaferMap> StripDataList, ConcurrentDictionary<Point, Point> waferImgToPersonLocation,ConcurrentDictionary<Point,Point> waferImgToEqpLocation,ConcurrentDictionary<Point, BinInfo> WaferBinPointList)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, "" },
                {"list",null }
            };
            var list = new List<WaferTransfer>();


            foreach(var item in WaferBinPointList)
            {
                var waferTransfer = new WaferTransfer();
                BinInfo binInfo = item.Value;
                waferTransfer.STRIP_ID = binInfo.StripId;
                waferTransfer.WAFER_ID = StripDataList[0].WAFER_ID;
                waferTransfer.CURR_PASS = StripDataList[0].CURR_PASS;
                waferTransfer.TOTAL_PASS = StripDataList[0].TOTAL_PASS;
                waferTransfer.EQP_ID = binInfo.EqpId;
                waferTransfer.MODEL_ID = StripDataList[0].MODEL_ID;

                Point tipsWaferPoint = waferImgToPersonLocation[waferImgToEqpLocation[item.Key]];

                waferTransfer.WAFER_X = tipsWaferPoint.X;
                waferTransfer.WAFER_Y = tipsWaferPoint.Y;

                int tipsStripPointX = binInfo.StripPoint.X;
                int tipsStripPointY = binInfo.StripPoint.Y;
                int columns = binInfo.Columns;
                int rows = binInfo.Rows;//行
                #region 各个型号Strip原点不同，做出对应转换到UI一致，UI原点固定在左上角

                if (waferTransfer.MODEL_ID == CommonConst.Models.ESEC2100)
                {
                    tipsStripPointX++;
                    tipsStripPointY = rows - tipsStripPointY;
                }
                else if (waferTransfer.MODEL_ID == CommonConst.Models.HITACHI830P
                    || waferTransfer.MODEL_ID == CommonConst.Models.AD8312PLUS)
                {
                    tipsStripPointX = columns - tipsStripPointX;
                    tipsStripPointY++;
                }
                else if (waferTransfer.MODEL_ID == CommonConst.Models.HANMI_A110)
                {
                    tipsStripPointX++;
                    tipsStripPointY++;
                }
                else if (waferTransfer.MODEL_ID == CommonConst.Models.KATALYST)
                {
                    tipsStripPointX = columns - tipsStripPointX;
                    tipsStripPointY = rows - tipsStripPointY;
                }
                else
                {
                    //暂时不支持导出
                    continue;
                }
                #endregion  各个型号Strip原点不同，做出对应转换到UI一致，UI原点固定在左上角
                waferTransfer.STRIP_X = tipsStripPointX;
                waferTransfer.STRIP_Y = tipsStripPointY;
                /***  waferTransfer.TRANSFER_POINT = waferTransfer.WAFER_X + "," + waferTransfer.WAFER_Y + ";" + waferTransfer.STRIP_X + "," + waferTransfer.STRIP_Y;***/
                waferTransfer.TRANSFER_POINT = tipsWaferPoint.X + "," + tipsWaferPoint.Y + ";" + waferTransfer.STRIP_X + "," + waferTransfer.STRIP_Y;
                waferTransfer.ORIGIN_POINT = binInfo.WaferPoint.X + "," + binInfo.WaferPoint.Y + ";" + binInfo.StripPoint.X + "," + binInfo.StripPoint.Y;
                waferTransfer.LAYOUT = StripDataList[0].LAYOUT;
                list.Add(waferTransfer);

                list = list.OrderBy(p => p.STRIP_X).ThenBy(p => p.STRIP_Y).ThenBy(p => p.CURR_PASS).ThenBy(p => p.STRIP_ID).ToList();
                dic["list"] = list;
            }
            return dic;
        }

        /// <summary>
        /// 根据基板编号追溯该基板的StripMap信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapByStripIdTrace(StripV param)
        {
            var dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null},
                { "stripmapinfo", null },
                { "colormapping", null },
                { "ImgLocationToEqpLocation", null}
            };
            try
            {
                DataTable dt = GetWEBQueryData("GetStripMapByStripId", "V200_0002", ("STRIP_ID", param.STRIP_ID));

                var colStrip = dt.AsEnumerable().Select(p => new StripMap
                {
                    STRIP_ID = p.Field<string>("STRIP_ID"),  // STRIP[table]
                    EQP_ID = p.Field<string>("EQP_ID"),
                    CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                    TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                    EVENT_USER = p.Field<string>("EVENT_USER"),
                    EVENT_NAME = p.Field<string>("EVENT_NAME"),
                    //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                    EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                    FILE_NAME = p.Field<string>("FILE_NAME"),
                    MODEL_ID = p.Field<string>("MODEL_ID"),  // EQP[table]
                    EQP_TYPE = p.Field<string>("EQP_TYPE"),
                    CELL_GRADES = p.Field<string>("CELL_GRADES"),
                    ORIG_LOCATION = p.Field<string>("ORIG_LOCATION"),
                    ROWS = p.Field<Int32>("ROWS"),
                    COLUMNS = p.Field<Int32>("COLUMNS"),
                    BLOCK = p.Field<Int32>("BLOCK"),
                }).ToList();

                var stripMap = colStrip.FirstOrDefault();
                if (stripMap == null)
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "未查询到Map信息！";
                    return dic;
                }
                DataTable dtLotOrderLine = GetMesLotInfo(param.STRIP_ID.Substring(0, 15));
                var lot_orderline = ConvertNullToEmpty(dtLotOrderLine.AsEnumerable().Select(p => new { LOT_ORDER_LINE = p.Field<string>("LOT_ORDER_LINE") }).AsEnumerable().FirstOrDefault()?.LOT_ORDER_LINE);
                GetColorMapping(stripMap.MODEL_ID, stripMap.CURR_PASS, stripMap.TOTAL_PASS, lot_orderline, out var dummyCode, out var goodCode, out var colormapping);

                //注意，此处的ModelId是参数传来的ModelId，不是当前StripMap中Eqp的ModelID
                GetStripMapInfo(param.MODEL_ID, out var stripOrigin);

                GenerateStripCoordinatesMapping((int)stripMap.ROWS, (int)stripMap.COLUMNS, (int)stripMap.BLOCK, stripOrigin, out var imgLoacationToEqpLoacation);
                dic[CommonConst.ResultKey.IsOk] = true;
                dic["stripmapinfo"] = stripMap;
                dic["colormapping"] = colormapping;

                //基板网页坐标与设备坐标的对应关系
                dic[CommonConst.ResultKey.IsOk] = true;
                dic["ImgLocationToEqpLocation"] = imgLoacationToEqpLoacation;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// strip追溯页面查询功能（根据批次编号、晶圆刻号、基板编号）查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripWaferListTrace(StripWaferMap param)
        {

            var dic = new Dictionary<string, object>
            {
                { "recordsTotal",0},
                { "recordsFiltered", 0},
                { "list", null }
            };


           /*** string waferId_query = param.WAFER_ID.Trim().ToUpper().EndsWith(".TXT") ? param.WAFER_ID.Trim().ToUpper().Substring(0, param.WAFER_ID.Trim().Length - 4) : param.WAFER_ID.Trim().ToUpper();**/
            var col = new List<StripWaferMap>();
            DataTable dt = null;
            if (!string.IsNullOrWhiteSpace(param.WAFER_ID))
            {
                if (string.IsNullOrWhiteSpace(param.LOT_ID) && string.IsNullOrWhiteSpace(param.STRIP_ID))
                {
                    dt = GetWEBQueryData("GetStripWaferList", "V200_0003", ("WAFER_ID", param.WAFER_ID));
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(param.LOT_ID) || !string.IsNullOrWhiteSpace(param.STRIP_ID))
                    {
                        string lotPara = (!string.IsNullOrEmpty(param.LOT_ID)) ? param.LOT_ID.ToUpper() : param.STRIP_ID.ToUpper().Substring(0, 15);
                        dt = GetWEBQueryData("GetStripWaferList", "V200_0004", ("WAFER_ID", param.WAFER_ID), ("STRIP_ID", lotPara));
                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(param.LOT_ID) || !string.IsNullOrWhiteSpace(param.STRIP_ID))
                {
                    string lotPara = (!string.IsNullOrEmpty(param.LOT_ID)) ? param.LOT_ID.ToUpper() : param.STRIP_ID.ToUpper().Substring(0, 15);

                    dt = GetWEBQueryData("GetStripWaferList", "V200_0005", ("STRIP_ID", lotPara));
                }
            }

            if (dt != null)
            {
                col = dt.ToList<StripWaferMap>();
            }

            if (col != null && col.Count > 0)
            {
                dic = new Dictionary<string, object>
                {
                    { "recordsTotal",col.Count},
                    { "recordsFiltered", col.Count},
                    { "list", col }
                };
            }
            return dic;
        }
        #endregion

        #region strip单颗追溯
        /// <summary>
        /// strip单颗追溯页面 查询功能
        /// </summary>
        /// <param name="dieId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapDieTrace(string dieId, string custId, int start, int pageSize)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { CommonConst.ResultKey.IsOk, false },
                            { CommonConst.ResultKey.Msg, "" }
            };

            if (string.IsNullOrWhiteSpace(dieId))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "请输入追溯编号";
                return dic;
            }



            #region EES FORM
            string search_strip_str = string.Empty;
            string row = string.Empty;
            string column = string.Empty;

            string result = "N";
            string resultDetail = string.Empty;
            string current_year = DateTime.Now.Year.ToString().Substring(2, 2);
            //查询反解析的DIE_ID，其中类型以‘%’替换用于查询STRIP_ID  
            string res = DieIDTransfer_Decode(dieId, custId, current_year, ref result, ref resultDetail);

            if (result.Equals("N"))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = resultDetail;
                return dic;
            }
            try
            {
                search_strip_str = res.Substring(0, 18);
                row = res.Substring(18, 2);
                column = res.Substring(20, 2);
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
                return dic;
            }

            List<Strip> strips = GetWEBQueryData("GetStripList", "V200_0020", ("STRIP_ID", search_strip_str)).ToList<Strip>();
            if (strips == null || strips.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "未查找到对应基板号，请确认ID是否存在!";
                return dic;
            }
            string strip_id = strips[0].STRIP_ID;

            List<DieTraceSearchEntityV> stripTraceList = GetWEBQueryData("GetStripTraceList", "V200_0001", ("STRIP_ID", strip_id)).ToList<DieTraceSearchEntityV>();

            foreach (DieTraceSearchEntityV entity in stripTraceList)
            {
                List<string> transfer_list = entity.TRANSFER_LIST.Split(';').ToList<string>();

                var stripMapping = new ConcurrentDictionary<Point, Point>();
                var waferMapping = new ConcurrentDictionary<Point, Point>();
                string errMsg = string.Empty;
                bool isExchangeXY_ESEC = false;

                bool convertResult = GenerateCoordinatesMapping(entity, ref stripMapping, ref waferMapping, ref isExchangeXY_ESEC, ref errMsg);

                if (convertResult)
                {
                    _ = int.TryParse(row, out var _row);
                    _ = int.TryParse(column, out var _column);

                    var dieIdXY = new Point(_column, _row);

                    if (stripMapping.TryGetValue(dieIdXY, out var stripDieXY_EQP))
                    {
                        string transfer_value = transfer_list.FirstOrDefault(t => t.StartsWith(stripDieXY_EQP.X + "," + stripDieXY_EQP.Y + ","));
                        if (transfer_value != null)
                        {
                            var WaferDieXY_EQP = new Point(int.Parse(transfer_value.Split(',')[2]), int.Parse(transfer_value.Split(',')[3]));
                            if (waferMapping.TryGetValue(WaferDieXY_EQP, out var WaferXY_Person))
                            {

                                if (!isExchangeXY_ESEC)
                                {
                                    entity.WAFER_X = WaferXY_Person.X.ToString();
                                    entity.WAFER_Y = WaferXY_Person.Y.ToString();
                                }
                                else
                                {
                                    entity.WAFER_X = WaferXY_Person.Y.ToString();
                                    entity.WAFER_Y = WaferXY_Person.X.ToString();
                                }

                                //注意：Strip实际行是Y,列是X; 追溯码上行为X,列为Y
                                //此处是实际的Strip的行列表示
                                entity.STRIP_X = column;
                                entity.STRIP_Y = row;
                            }
                        }
                    }
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = errMsg;
                    return dic;
                }
            }

            var colConfig = (from obj in stripTraceList
                             orderby obj.EVENT_TIME ascending
                             select new
                             {
                                 DIE_ID = dieId,
                                 obj.STRIP_ID,
                                 obj.SUBSTRATE_ID,
                                 obj.LOT_ID,
                                 obj.WAFER_TYPE,
                                 obj.WAFER_LOT,
                                 obj.WAFER_ID,
                                 obj.DB_EQP_ID,
                                 obj.DB_CURR_PASS,
                                 obj.DB_TOTAL_PASS,
                                 obj.WAFER_X,
                                 obj.WAFER_Y,
                                 STRIP_X = int.Parse(column).ToString(),
                                 STRIP_Y = int.Parse(row).ToString(),
                                 obj.STRIP_BLOCK,
                                 obj.EVENT_TIME
                             }).ToList();

            #endregion

            // 后台假分页
            var colConfigPage = colConfig.OrderByDescending(o => o.EVENT_TIME).Skip(start).Take(pageSize).ToList();

            dic["recordsTotal"] = colConfig.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;
            dic["IsOk"] = true;
            return dic;
        }

        /// <summary>
        /// strip单颗追溯页面的导出功能
        /// </summary>
        /// <param name="dieId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> ExportStripMapDieTrace(string dieId, string custId, int start, int pageSize)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { CommonConst.ResultKey.IsOk, false },
                            { CommonConst.ResultKey.Msg, "" }
            };

            if (string.IsNullOrWhiteSpace(dieId))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "请输入追溯编号";
                return dic;
            }

            #region EES FORM
            string search_strip_str = string.Empty;
            string row = string.Empty;
            string column = string.Empty;

            string result = "N";
            string resultDetail = string.Empty;
            string current_year = DateTime.Now.Year.ToString().Substring(2, 2);
            //查询反解析的DIE_ID，其中类型以‘%’替换用于查询STRIP_ID  
            /***  custId = "HCT";***/
            string res = DieIDTransfer_Decode(dieId, custId, current_year, ref result, ref resultDetail);

            if (result.Equals("N"))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = resultDetail;
                return dic;
            }

            search_strip_str = res.Substring(0, 18);
            row = res.Substring(18, 2);
            column = res.Substring(20, 2);

            List<Strip> strips = GetWEBQueryData("GetStripList", "0020", ("STRIP_ID", search_strip_str)).ToList<Strip>();
            if (strips == null || strips.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "未查找到对应基板号，清确认ID是否存在!";
                return dic;
            }
            string strip_id = strips[0].STRIP_ID;

            List<DieTraceSearchEntityV> stripTraceList = GetWEBQueryData("GetStripTraceList", "0002", ("STRIP_ID", strip_id)).ToList<DieTraceSearchEntityV>();

            foreach (DieTraceSearchEntityV entity in stripTraceList)
            {
                List<string> transfer_list = entity.TRANSFER_LIST.Split(';').ToList<string>();

                var stripMapping = new ConcurrentDictionary<Point, Point>();
                var waferMapping = new ConcurrentDictionary<Point, Point>();
                string errMsg = string.Empty;
                bool isExchangeXY_ESEC = false;

                bool convertResult = GenerateCoordinatesMapping(entity, ref stripMapping, ref waferMapping, ref isExchangeXY_ESEC, ref errMsg);

                if (convertResult)
                {
                    _ = int.TryParse(row, out var _row);
                    _ = int.TryParse(column, out var _column);

                    var dieIdXY = new Point(_column, _row);

                    if (stripMapping.TryGetValue(dieIdXY, out var stripDieXY_EQP))
                    {
                        string transfer_value = transfer_list.FirstOrDefault(t => t.StartsWith(stripDieXY_EQP.X + "," + stripDieXY_EQP.Y + ","));
                        if (transfer_value != null)
                        {
                            var WaferDieXY_EQP = new Point(int.Parse(transfer_value.Split(',')[2]), int.Parse(transfer_value.Split(',')[3]));
                            if (waferMapping.TryGetValue(WaferDieXY_EQP, out var WaferXY_Person))
                            {

                                if (!isExchangeXY_ESEC)
                                {
                                    entity.WAFER_X = WaferXY_Person.X.ToString();
                                    entity.WAFER_Y = WaferXY_Person.Y.ToString();
                                }
                                else
                                {
                                    entity.WAFER_X = WaferXY_Person.Y.ToString();
                                    entity.WAFER_Y = WaferXY_Person.X.ToString();
                                }

                                //注意：Strip实际行是Y,列是X; 追溯码上行为X,列为Y
                                //此处是实际的Strip的行列表示
                                entity.STRIP_X = column;
                                entity.STRIP_Y = row;
                            }
                        }
                    }
                }
                else
                {
                    /***ExceptionMsgBox.This.ShowMessageBox(MessageType.Error, errMsg, this.Text);
                    //return;***/
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = errMsg;
                    return dic;
                }
            }

            var colConfig = (from obj in stripTraceList
                             orderby obj.EVENT_TIME ascending
                             select new
                             {
                                 DIE_ID = dieId,
                                 obj.STRIP_ID,
                                 obj.SUBSTRATE_ID,
                                 obj.LOT_ID,
                                 obj.WAFER_TYPE,
                                 obj.WAFER_LOT,
                                 obj.WAFER_ID,
                                 obj.DB_EQP_ID,
                                 obj.DB_CURR_PASS,
                                 obj.DB_TOTAL_PASS,
                                 obj.WAFER_X,
                                 obj.WAFER_Y,
                                 STRIP_X = int.Parse(column).ToString(),
                                 STRIP_Y = int.Parse(row).ToString(),
                                 obj.STRIP_BLOCK,
                                 obj.EVENT_TIME
                             }).ToList();

            #endregion

            // 后台假分页
            /*** var colConfigPage = colConfig.OrderByDescending(o => o.EVENT_TIME).Skip(start).Take(pageSize).ToList();***/
            var colConfigPage = colConfig.OrderByDescending(o => o.EVENT_TIME).ToList();

            dic["recordsTotal"] = colConfig.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;

            return dic;
        }

        #endregion

        #region strip追溯码查询
        /// <summary>
        /// strip追溯码查询页面 查询功能
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryStripMapDieIdSearch(string stripId, string rows, string columns, int start, int pageSize)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { CommonConst.ResultKey.IsOk, false },
                            { CommonConst.ResultKey.Msg, "" },
                            { "lb_row", "" },
                            { "lb_column", "" },
                            { "lb_total", "" }
            };

            if (string.IsNullOrWhiteSpace(stripId))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "请输入基板编号";
                return dic;
            }

            #region EES FORM
            //GetStripMapByStripId  0004

            List<StripMap> strips = GetWEBQueryData("GetStripMapByStripId", "V200_0004", ("STRIP_ID", stripId)).ToList<StripMap>();
            if (strips == null || strips.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "未查找到对应基板号，请确认ID是否存在";
                return dic;
            }
            StripMap strip_map = strips[0];

            string lb_row, lb_column, lb_total;

            lb_row = strip_map.ROWS.ToString();
            lb_column = (strip_map.COLUMNS * strip_map.BLOCK).ToString();
            lb_total = (strip_map.ROWS * strip_map.COLUMNS * strip_map.BLOCK).ToString();
             
            string result = "N";
            string resultDetail = string.Empty;

            var res = new Collection<StripDieEntityV>();
            if (string.IsNullOrWhiteSpace(rows) && string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer(stripId, (int)strip_map.ROWS, (int)(strip_map.COLUMNS * strip_map.BLOCK), ref result, ref resultDetail);
            }
            else if (!string.IsNullOrWhiteSpace(rows) && string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer_column(stripId, (int)strip_map.ROWS, int.Parse(rows), ref result, ref resultDetail);
            }
            else if (string.IsNullOrWhiteSpace(rows) && !string.IsNullOrWhiteSpace(columns))
            {                
                res = DieIDTransfer_row(stripId, (int)(strip_map.COLUMNS * strip_map.BLOCK), int.Parse(columns), ref result, ref resultDetail);
            }
            else if (!string.IsNullOrWhiteSpace(rows) && !string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer_row_column(stripId, int.Parse(rows), int.Parse(columns), ref result, ref resultDetail);
            }


            if (result.Equals("N"))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = resultDetail;
                return dic;
            }

            #endregion
            // 后台假分页
            var colConfigPage = res.Where(item => FormatUtil.ConvertToInt(item.STRIP_X) <= FormatUtil.ConvertToInt(lb_column)
                                        && FormatUtil.ConvertToInt(item.STRIP_Y) <= FormatUtil.ConvertToInt(lb_row))
                                   .OrderByDescending(o => o.DIE_ID)
                                   .Skip(start)
                                   .Take(pageSize)
                                   .ToList();

            dic[CommonConst.ResultKey.IsOk] = true;
            dic["recordsTotal"] = res.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;
            dic["lb_row"] = lb_row;
            dic["lb_column"] = lb_column;
            dic["lb_total"] = lb_total; 
            return dic;
        }

        /// <summary>
        /// strip追溯码查询页面 数据导出功能
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> ExportStripMapDieIdSearch(string stripId, string rows, string columns, int start, int pageSize)
        {
            var dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { CommonConst.ResultKey.IsOk, false },
                            { CommonConst.ResultKey.Msg, "" },
                            { "lb_row", "" },
                            { "lb_column", "" },
                            { "lb_total", "" }
            };

            if (string.IsNullOrWhiteSpace(stripId))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "请输入基板编号";
                return dic;
            }

            #region EES FORM
            //GetStripMapByStripId  0004

            List<StripMap> strips = GetWEBQueryData("GetStripMapByStripId", "0004", ("STRIP_ID", stripId)).ToList<StripMap>();
            if (strips == null || strips.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "未查找到对应基板号，清确认ID是否存在";
                return dic;
            }
            StripMap strip_map = strips[0];

            string lb_row, lb_column, lb_total;

            lb_row = strip_map.ROWS.ToString();
            lb_column = (strip_map.COLUMNS * strip_map.BLOCK).ToString();
            lb_total = (strip_map.ROWS * strip_map.COLUMNS * strip_map.BLOCK).ToString();

            string result = "N";
            string resultDetail = string.Empty;

            var res = new Collection<StripDieEntityV>();
            if (string.IsNullOrWhiteSpace(rows) && string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer(stripId, (int)strip_map.ROWS, (int)(strip_map.COLUMNS * strip_map.BLOCK), ref result, ref resultDetail);
            }
            else if (!string.IsNullOrWhiteSpace(rows) && string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer_column(stripId, (int)strip_map.ROWS, int.Parse(rows), ref result, ref resultDetail);
            }
            else if (string.IsNullOrWhiteSpace(rows) && !string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer_row(stripId, (int)(strip_map.COLUMNS * strip_map.BLOCK), int.Parse(columns), ref result, ref resultDetail);                
            }
            else if (!string.IsNullOrWhiteSpace(rows) && !string.IsNullOrWhiteSpace(columns))
            {
                res = DieIDTransfer_row_column(stripId, int.Parse(rows), int.Parse(columns), ref result, ref resultDetail);
            }


            if (result.Equals("N"))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = resultDetail;
                return dic;
            }

            #endregion

            // 后台假分页
            var colConfigPage = res.OrderByDescending(o => o.DIE_ID).ToList();

            dic["recordsTotal"] = res.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;
            dic["lb_row"] = lb_row;
            dic["lb_column"] = lb_column;
            dic["lb_total"] = lb_total;


            return dic;
        }
        #endregion


        /***
        private STRIP_DEFECTCODE_COLOR GetDefectColor(string lotId, ref string lot_CurrPass, ref string lot_TotalPass)
        {
            try
            {
                STRIP_DEFECTCODE_COLOR defectCodeColor = new STRIP_DEFECTCODE_COLOR();
                string currPass = string.Empty;
                string totalPass = string.Empty;
                string modelId = string.Empty;
                string lotorderLine = string.Empty;
                lot_CurrPass = string.Empty;
                lot_TotalPass = string.Empty;
                List<STRIP_EQP> colStripEqp = new List<STRIP_EQP>();
                colStripEqp = GetWEBQueryData("GetStripEqpInfo", "0003", ("LOT_ID", lotId)).ToList<STRIP_EQP>();
                if (colStripEqp != null && colStripEqp.Count == 1)
                {
                    currPass = colStripEqp[0].CURR_PASS;
                    totalPass = colStripEqp[0].TOTAL_PASS;
                    modelId = colStripEqp[0].MODEL_ID;
                    lotorderLine = colStripEqp[0].LOT_ORDER_LINE;
                    lot_CurrPass = currPass;
                    lot_TotalPass = totalPass;
                }
                else
                {
                    colStripEqp = GetWEBQueryData("GetStripEqpInfo", "0003", ("LOT_ID", lotId.Split('.')[0])).ToList<STRIP_EQP>();
                    if (colStripEqp != null && colStripEqp.Count == 1)
                    {
                        currPass = colStripEqp[0].CURR_PASS;
                        totalPass = colStripEqp[0].TOTAL_PASS;
                        modelId = colStripEqp[0].MODEL_ID;
                        lotorderLine = colStripEqp[0].LOT_ORDER_LINE;
                        lot_CurrPass = currPass;
                        lot_TotalPass = totalPass;
                    }
                    else
                        return null;
                }

                if (lotorderLine == "Special_A")
                {
                    return new STRIP_DEFECTCODE_COLOR
                    {
                        DEFECTCODE = "100",
                        DISPLAY_COLOR = "FFFF00",
                        DEFECTCODE_DESC = "DUMMY"
                    };
                }

               
                STRIP_DEFECTCODE_COLOR obj = new STRIP_DEFECTCODE_COLOR();
                obj.MODEL_ID = modelId;
                obj.LOT_ORDER_LINE = lotorderLine;
                obj.CURR_PASS = currPass?.Length == 1 ? "0" + currPass : currPass;
                obj.TOTAL_PASS = totalPass?.Length == 1 ? "0" + totalPass : totalPass;
                List<STRIP_DEFECTCODE_COLOR> lstDefectCode;
                if (currPass == totalPass)
                {
                    if (string.IsNullOrWhiteSpace(lotorderLine))
                        lstDefectCode = GetWEBQueryData("GetCustDefectCodeColor", "0003",("MODEL_ID", obj.MODEL_ID),("CURR_PASS", obj.CURR_PASS)).ToList<STRIP_DEFECTCODE_COLOR>();
                    else
                        lstDefectCode = GetWEBQueryData("GetCustDefectCodeColor", "0004", ("MODEL_ID", obj.MODEL_ID), ("CURR_PASS", obj.CURR_PASS), ("LOT_ORDER_LINE", obj.LOT_ORDER_LINE)).ToList<STRIP_DEFECTCODE_COLOR>();
                }
                else
                    lstDefectCode = GetWEBQueryData("GetCustDefectCodeColor", "0002",("MODEL_ID", obj.MODEL_ID),("CURR_PASS", obj.CURR_PASS)).ToList<STRIP_DEFECTCODE_COLOR>();

                defectCodeColor = lstDefectCode.FirstOrDefault(p => p.DEFECTCODE_DESC == "DUMMY");
                return defectCodeColor;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }***/
        /// <summary>
        /// 获取strip修改权限（目前在EC3I系统上没有使用）
        /// </summary>
        /// <param name="GroupId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> Eas2DModifyToGood(string GroupId, string UserId)
        {
            var dic = new Dictionary<string, object>
            {
                { "btnSave_MK", false },
                { "groupBoxMKUpload", false },
                { "radioALL", false }
            };

            #region 是否可以手动手动上传MK StripMap  EAP_ENUMDEF DISPLAY_COLOR
            var ec3i2DModifyToGood = GetWEBQueryData("GetEasStripModify", "0002", ("EVENT_USER_GROUP", GroupId), ("EVENT_USER", UserId)).ToList<EapEnumdef>();


            if (!string.IsNullOrEmpty(ec3i2DModifyToGood.AsEnumerable()?.FirstOrDefault(p => p.ENUM_ID == "EAS_2DAUTHORITY_GROUP")?.DISPLAY_COLOR))
            {
                if (ec3i2DModifyToGood.AsEnumerable().FirstOrDefault(p => p.ENUM_ID == "EAS_2DAUTHORITY_GROUP").DISPLAY_COLOR.Equals("ON"))
                {
                    dic["btnSave_MK"] = true;
                    dic["groupBoxMKUpload"] = true;
                    dic["radioALL"] = true;
                }
                else if (!string.IsNullOrEmpty(ec3i2DModifyToGood.AsEnumerable().Where(p => p.ENUM_ID == "EAS_2DAUTHORITY_USER")?.FirstOrDefault()?.DISPLAY_COLOR)&& ec3i2DModifyToGood.AsEnumerable().FirstOrDefault(p => p.ENUM_ID == "EAS_2DAUTHORITY_USER").DISPLAY_COLOR.Equals("ON"))
                {
                    const string V = "btnSave_MK";
                    dic[V] = true;
                    dic["groupBoxMKUpload"] = true;
                    dic["radioALL"] = true;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(ec3i2DModifyToGood.AsEnumerable().Where(p => p.ENUM_ID == "EAS_2DAUTHORITY_USER")?.FirstOrDefault()?.DISPLAY_COLOR)&& ec3i2DModifyToGood.AsEnumerable().FirstOrDefault(p => p.ENUM_ID == "EAS_2DAUTHORITY_USER").DISPLAY_COLOR.Equals("ON"))
                {
                        dic["btnSave_MK"] = true;
                        dic["groupBoxMKUpload"] = true;
                        dic["radioALL"] = true;
                }
            }
            #endregion

            return dic;
        }


        #region StripMapCommon

        private List<StripDefectCodeColor> lstDefectCodeColor = new();
        private void GetColorMapping(string modelID, string CURR_PASS, string TOTAL_PASS, string EQP_TYPE, string LOT_ID,
            ref string GoodDefectCode, ref string DummyDefectCode, ref string goodDefectCode_LastStep, ref string specialGoodDefetCode_LastStep)
        {
            try
            {
                if (lstDefectCodeColor.Count == 0 || lstDefectCodeColor == null)
                    lstDefectCodeColor = GetCustDefectCodeColors().AsEnumerable().Select(p => new StripDefectCodeColor
                    {
                        MODEL_ID = p.Field<string>("MODEL_ID"),
                        DEFECTCODE = p.Field<string>("DEFECTCODE"),
                        DEFECTCODE_DESC = p.Field<string>("DEFECTCODE_DESC"),
                        CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                        TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                        DISPLAY_COLOR = p.Field<string>("DISPLAY_COLOR"),
                        LOT_ORDER_LINE = ConvertNullToEmpty(p.Field<string>("LOT_ORDER_LINE")),
                        MULTI_MIX_FLAG = p.Field<string>("MULTI_MIX_FLAG"),
                        MULTI_FLAG = p.Field<string>("MULTI_FLAG"),
                        IS_TOTAL_PASS = p.Field<string>("IS_TOTAL_PASS")
                    }).ToList();

                goodDefectCode_LastStep = string.Empty;
                specialGoodDefetCode_LastStep = string.Empty;
                List<StripDefectCodeColor> lstGoodCode;
                string currPass = CURR_PASS?.Length == 1 ? "0" + CURR_PASS : CURR_PASS;


                List<StripEqp> lstStripEqp = GetLstStripEqp(LOT_ID);

                #region GetStripEqpInfoByLot
                
                GetStripEqpInfoByLot(lstStripEqp, LOT_ID, out var lot_MesLotState, out var lot_CurrPass, out var lot_TotalPass, out var lot_CurrModelId, out var lot_CurrEqpType, out var lot_LotOrderLine, out var lot_StripEqpId, out var lot_IsMultiMixFlag);
                #endregion

              /*** bool isFinished_MultiMix_One = false;   //multimix 判断另一工步是否走完 
                if (lot_IsMultiMixFlag)
                {
                    lstStripEqp.Where(p => p.EQP_TYPE != EQP_TYPE).ToList().ForEach(p =>
                    {
                        if ((p.EQP_TYPE == CommonConst.EQP_TYPE.DieBond || p.EQP_TYPE == CommonConst.EQP_TYPE.WireBond) && p.CURR_PASS == p.TOTAL_PASS)
                            isFinished_MultiMix_One = true;
                    });
                }***/
                StripEqp stripEqp_LastStep = lstStripEqp.Where(p => p.EQP_TYPE != EQP_TYPE || p.CURR_PASS != CURR_PASS)
                                                         .FirstOrDefault(p => p.LOT_STATE == CommonConst.LotStatus.LotStart 
                                                                           || p.LOT_STATE == CommonConst.LotStatus.LotReserve 
                                                                           || p.LOT_STATE == CommonConst.LotStatus.LotEnd);
                if (stripEqp_LastStep != null)
                {
                    /*** string eqpType_LastStep = stripEqp_LastStep.EQP_TYPE;***/
                    string modelId_LastStep = stripEqp_LastStep.MODEL_ID;
                    string currPass_LastStep = stripEqp_LastStep.CURR_PASS;
                    string totalPass_LastStep = stripEqp_LastStep.TOTAL_PASS;

                    if (currPass_LastStep != totalPass_LastStep)
                        goodDefectCode_LastStep = lstDefectCodeColor.FirstOrDefault(p => p.MODEL_ID == modelId_LastStep && p.CURR_PASS == currPass_LastStep.PadLeft(2, '0') && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD)?.DEFECTCODE;
                    else
                        goodDefectCode_LastStep = lstDefectCodeColor.FirstOrDefault(p => p.MODEL_ID == modelId_LastStep && p.IS_TOTAL_PASS == "Y" && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD && p.LOT_ORDER_LINE == lot_LotOrderLine)?.DEFECTCODE;
                    specialGoodDefetCode_LastStep = lstDefectCodeColor.FirstOrDefault(p => p.MODEL_ID == modelId_LastStep && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.SPECIAL_GOOD)?.DEFECTCODE.Replace("XX", currPass_LastStep.PadLeft(2, '0'));

                    if (specialGoodDefetCode_LastStep == null) specialGoodDefetCode_LastStep = "";
                    if (goodDefectCode_LastStep == null) goodDefectCode_LastStep = "";
                }
                if (CURR_PASS != TOTAL_PASS)
                    lstGoodCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.CURR_PASS == currPass && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD)?.ToList();
                else
                    lstGoodCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.IS_TOTAL_PASS == "Y" && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD && p.LOT_ORDER_LINE == lot_LotOrderLine)?.ToList();

                var lstDummyCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.CURR_PASS == (string.IsNullOrEmpty(CURR_PASS) ? "01" : currPass) && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.DUMMY)?.ToList();
                /***  lstDummyCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.DUMMY)?.ToList();***/

                GoodDefectCode = lstGoodCode.FirstOrDefault()?.DEFECTCODE;
                DummyDefectCode = lstDummyCode.FirstOrDefault()?.DEFECTCODE;
            }
            catch
            {
                // 8
            }
        }
        /// <summary>
        /// 查询基板状态编码的定义 如Reject的编码是R
        /// </summary>
        /// <param name="modelID"></param>
        /// <param name="CURR_PASS"></param>
        /// <param name="TOTAL_PASS"></param>
        /// <param name="EQP_TYPE"></param>
        /// <param name="LOT_ORDER_LINE"></param>
        /// <param name="lstStripEqp"></param>
        /// <param name="dicDrawMapColor"></param>
        /// <param name="GoodDefectCode"></param>
        /// <param name="DummyDefectCode"></param>
        /// <param name="goodDefectCode_LastStep"></param>
        /// <param name="specialGoodDefetCode_LastStep"></param>
        private void GetColorMapping(string modelID, string CURR_PASS, string TOTAL_PASS, string EQP_TYPE, string LOT_ORDER_LINE, List<StripEqp> lstStripEqp,
            out ConcurrentDictionary<string, string> dicDrawMapColor, out string GoodDefectCode, out string DummyDefectCode, out string goodDefectCode_LastStep, out string specialGoodDefetCode_LastStep)
        {
            dicDrawMapColor = new ConcurrentDictionary<string, string>();
            GoodDefectCode = string.Empty;
            DummyDefectCode = string.Empty;
            goodDefectCode_LastStep = string.Empty;
            specialGoodDefetCode_LastStep = string.Empty;

            try
            { 
                //根据设备型号查STRIP_DEFECTCODE_COLOR表
                /*** if (lstDefectCodeColor.Count == 0 || lstDefectCodeColor == null) ***/
                    lstDefectCodeColor = GetCustDefectCodeColors(modelID).AsEnumerable().Select(p => new StripDefectCodeColor
                    {
                        MODEL_ID = p.Field<string>("MODEL_ID"),
                        DEFECTCODE = p.Field<string>("DEFECTCODE"),
                        DEFECTCODE_DESC = p.Field<string>("DEFECTCODE_DESC"),
                        CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                        TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                        DISPLAY_COLOR = p.Field<string>("DISPLAY_COLOR"),
                        LOT_ORDER_LINE = ConvertNullToEmpty(p.Field<string>("LOT_ORDER_LINE")),
                        MULTI_MIX_FLAG = ConvertNullToEmpty(p.Field<string>("MULTI_MIX_FLAG")),
                        MULTI_FLAG = p.Field<string>("MULTI_FLAG"),
                        IS_TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("IS_TOTAL_PASS")),
                    }).ToList();
                List<StripDefectCodeColor> lstAllCode;
                List<StripDefectCodeColor> lstGoodCode;
                List<StripDefectCodeColor> lstDummyCode;
                List<StripDefectCodeColor> lstNoDieCode ;
                string currPass = CURR_PASS?.Length == 1 ? "0" + CURR_PASS : CURR_PASS;

                lstAllCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.CURR_PASS == "ALL")?.ToList();    //REJECT X_OUT NODIE SPECIALGOOD & OTHERS
                lstDummyCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.CURR_PASS == (string.IsNullOrEmpty(CURR_PASS) ? "01" : currPass) && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.DUMMY && p.MULTI_MIX_FLAG != "Y")?.ToList();
                lstNoDieCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.NODIE && p.CURR_PASS != "ALL").ToList();

                StripEqp stripEqp_LastStep = lstStripEqp.Where(p => p.EQP_TYPE != EQP_TYPE || p.CURR_PASS != CURR_PASS).FirstOrDefault(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                                          p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                                          p.LOT_STATE == CommonConst.LotStatus.LotEnd);
                if (stripEqp_LastStep != null)
                {
                   /*** string eqpType_LastStep = stripEqp_LastStep.EQP_TYPE;***/
                    string modelId_LastStep = stripEqp_LastStep.MODEL_ID;
                    string currPass_LastStep = ConvertNullToEmpty(stripEqp_LastStep.CURR_PASS);
                    string totalPass_LastStep = ConvertNullToEmpty(stripEqp_LastStep.TOTAL_PASS);

                    //找GOOD状态的编码
                    if (currPass_LastStep != totalPass_LastStep)
                        goodDefectCode_LastStep = ConvertNullToEmpty(lstDefectCodeColor.FirstOrDefault(p => p.MODEL_ID == modelId_LastStep && p.CURR_PASS == currPass_LastStep.PadLeft(2, '0') && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD)?.DEFECTCODE);
                    else
                        goodDefectCode_LastStep = ConvertNullToEmpty(lstDefectCodeColor.FirstOrDefault(p => p.MODEL_ID == modelId_LastStep && p.IS_TOTAL_PASS == "Y" && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD && p.LOT_ORDER_LINE == LOT_ORDER_LINE)?.DEFECTCODE);

                    specialGoodDefetCode_LastStep = ConvertNullToEmpty(lstDefectCodeColor.FirstOrDefault(p => p.MODEL_ID == modelId_LastStep && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.SPECIAL_GOOD)?.DEFECTCODE.Replace("XX", currPass_LastStep.PadLeft(2, '0')));
                }

                LOT_ORDER_LINE = ConvertNullToEmpty(LOT_ORDER_LINE);

                if (CURR_PASS != TOTAL_PASS)
                    lstGoodCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.CURR_PASS == currPass && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD)?.ToList();
                else
                    lstGoodCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelID && p.IS_TOTAL_PASS == "Y" && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD && (p.LOT_ORDER_LINE == LOT_ORDER_LINE || p.LOT_ORDER_LINE == "ALL"))?.ToList();

                if (lstGoodCode!=null && lstGoodCode.Count > 1)
                    lstGoodCode.Remove(lstGoodCode.FirstOrDefault(p => p.LOT_ORDER_LINE == "ALL"));

                GoodDefectCode = lstGoodCode.FirstOrDefault()?.DEFECTCODE;
                DummyDefectCode = lstDummyCode.FirstOrDefault(p => p.MODEL_ID != CommonConst.Models.LASER && p.MULTI_MIX_FLAG != "Y")?.DEFECTCODE;

                var lstDefectCode = lstAllCode.Concat(lstDummyCode).Concat(lstGoodCode).Concat(lstNoDieCode).ToList();

                //装片1可修改Nodie，其余的不可以（STRIP_DEFECTCODE_COLOR中对CURR_PASS为01的DB设备配置了IS_MODIFY_FLAG = "Y"的配置）
                if (lstNoDieCode.Where(p => p.CURR_PASS == (string.IsNullOrEmpty(CURR_PASS) ? "01" : currPass) && p.DEFECTCODE == CommonConst.DefectCode.NODIE).ToList().Count > 0)
                    lstDefectCode.Remove(lstDefectCode.FirstOrDefault(p => p.DEFECTCODE == CommonConst.DefectCode.NODIE && p.CURR_PASS == "ALL"));

                for (int i = 0; i < lstDefectCode.Count; i++)
                {
                    if (lstDefectCode[i].DEFECTCODE_DESC != CommonConst.DefectCodeDesc.NODIE ||
                        lstDefectCode[i].DEFECTCODE_DESC == CommonConst.DefectCodeDesc.NODIE && lstDefectCode[i].DEFECTCODE != DummyDefectCode)
                    {
                        dicDrawMapColor.TryAdd(lstDefectCode[i].DEFECTCODE, lstDefectCode[i].DISPLAY_COLOR);
                    }
                }
            }
            catch
            {
               // 8
            }
        }

        private void GetColorMapping(string modelId, string CURR_PASS, string TOTAL_PASS, string LOT_ORDERLINE, out string dummyCode, out string goodCode, out ConcurrentDictionary<string, string> dicDrawMapColor)
        {
            dicDrawMapColor = new ConcurrentDictionary<string, string>();
            dummyCode = string.Empty;
            goodCode = string.Empty;
            /*** if (lstDefectCodeColor.Count == 0 || lstDefectCodeColor == null) //对于不同工站的基板 基板块状态定义的颜色可能不一样 暂时注释 ***/
                lstDefectCodeColor = GetCustDefectCodeColors(modelId).AsEnumerable().Select(p => new StripDefectCodeColor
                {
                    MODEL_ID = p.Field<string>("MODEL_ID"),
                    DEFECTCODE = p.Field<string>("DEFECTCODE"),
                    DEFECTCODE_DESC = p.Field<string>("DEFECTCODE_DESC"),
                    CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                    TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                    DISPLAY_COLOR = p.Field<string>("DISPLAY_COLOR"),
                    LOT_ORDER_LINE = ConvertNullToEmpty(p.Field<string>("LOT_ORDER_LINE")),
                    MULTI_MIX_FLAG = p.Field<string>("MULTI_MIX_FLAG"),
                    MULTI_FLAG = p.Field<string>("MULTI_FLAG"),
                    IS_TOTAL_PASS = p.Field<string>("IS_TOTAL_PASS")
                }).ToList();

              List<StripDefectCodeColor> lstGoodCode;

            string currPass = CURR_PASS?.Length == 1 ? "0" + CURR_PASS : CURR_PASS;

            var lstAllCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelId && p.CURR_PASS == "ALL")?.ToList();
            var lstDummyCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelId && p.CURR_PASS == (string.IsNullOrEmpty(CURR_PASS) ? "01" : currPass) && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.DUMMY && p.MULTI_MIX_FLAG != "Y")?.ToList();

            if (CURR_PASS != TOTAL_PASS)
                lstGoodCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelId && p.CURR_PASS == currPass && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD)?.ToList();
            else
                lstGoodCode = lstDefectCodeColor.Where(p => p.MODEL_ID == modelId && p.IS_TOTAL_PASS == "Y" && p.DEFECTCODE_DESC == CommonConst.DefectCodeDesc.GOOD && (p.LOT_ORDER_LINE == LOT_ORDERLINE || p.LOT_ORDER_LINE == "ALL"))?.ToList();


            List<StripDefectCodeColor> lst = lstAllCode.Concat(lstDummyCode).Concat(lstGoodCode).ToList();

            for (int i = 0; i < lst.Count; i++)
            {
                if ((CommonConst.Models.ESEC2100.Equals(modelId) || CommonConst.Models.AD8312PLUS.Equals(modelId) || CommonConst.Models.HITACHI830P.Equals(modelId))
                    && currPass == "01")
                {
                    if (lst[i].DEFECTCODE != "300" || lst[i].DEFECTCODE_DESC != CommonConst.DefectCodeDesc.NODIE)
                        dicDrawMapColor.TryAdd(lst[i].DEFECTCODE, lst[i].DISPLAY_COLOR);
                }
                else
                {
                    dicDrawMapColor.TryAdd(lst[i].DEFECTCODE, lst[i].DISPLAY_COLOR);
                }
            }
            dummyCode = ConvertNullToEmpty(lstDummyCode.FirstOrDefault()?.DEFECTCODE);
            goodCode = ConvertNullToEmpty(lstGoodCode.FirstOrDefault()?.DEFECTCODE);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="lotId_Query">批次编号</param>
        /// <param name="StripId_Query">基板编号</param>
        /// <param name="lstStrip_EQPIDs">设备编号</param>
        /// <param name="lot_MesLotState">批次的MESLOT状态</param>
        /// <param name="lot_CurrPass">批次的当前工步</param>
        /// <param name="lot_TotalPass">批次的总工步</param>
        /// <param name="lot_CurrModelId">批次的当前型号</param>
        /// <param name="lot_CurrEqpType">批次的当前设备类型</param>
        /// <param name="lot_LotOrderLine"></param>
        /// <param name="lot_StripEqpId"></param>
        /// <param name="lot_IsMultiMixFlag"></param>
        /// <param name="list_CLot_Eqps_LS"></param>
        /// <param name="lstStripEqp"></param>
        private void GetStripEqpInfoByLot(string lotId_Query, string StripId_Query, List<string> lstStrip_EQPIDs
            , out string lot_MesLotState, out string lot_CurrPass, out string lot_TotalPass,
            out string lot_CurrModelId, out string lot_CurrEqpType, out string lot_LotOrderLine, out string lot_StripEqpId, out bool lot_IsMultiMixFlag
            , out List<string> list_CLot_Eqps_LS, out List<StripEqp> lstStripEqp)
        {
            /***lstStripEqp.Clear(); ***/
            lot_CurrPass = string.Empty;
            lot_TotalPass = string.Empty;
            lot_CurrModelId = string.Empty;
            lot_CurrEqpType = string.Empty;
            lot_LotOrderLine = string.Empty;
            lot_StripEqpId = string.Empty;
            lot_MesLotState = string.Empty;
            lot_IsMultiMixFlag = false;
            lstStripEqp = new List<StripEqp>();
            /*** userManualSelectEqp_CLot = false;***/

            list_CLot_Eqps_LS = new List<string>();
            try
            {
                //判断是否有批次编号，如果没有批次编号则根据基板编号解析出批次编号
                string lotId = !string.IsNullOrWhiteSpace(lotId_Query) ? lotId_Query : StripId_Query.Split('-')[0];

                //根据批次编号 查基板作业记录信息
                lstStripEqp = GetLstStripEqp(lotId);
                //1.判断AOLot
                var lstStripEqp_AOLot = lstStripEqp.Where(p => p.LOT_ID == lotId).ToList();
                if (lstStripEqp_AOLot.Count > 0)
                {
                    StripEqp stripEqp_AOLot_CurrState = lstStripEqp_AOLot.OrderByDescending(p => p.EVENT_TIME).FirstOrDefault();
                    //2.判断AOLot当前MES状态
                    //2.1 如果AOLot最新状态为LS || LR || LE,则直接获取当前状态为MES状态
                    if (CommonConst.LotStatus.LotStart.Equals(stripEqp_AOLot_CurrState.LOT_STATE) || CommonConst.LotStatus.LotEnd.Equals(stripEqp_AOLot_CurrState.LOT_STATE) || CommonConst.LotStatus.LotReserve.Equals(stripEqp_AOLot_CurrState.LOT_STATE))
                        lot_MesLotState = stripEqp_AOLot_CurrState.EQP_TYPE + stripEqp_AOLot_CurrState.CURR_PASS + " " + stripEqp_AOLot_CurrState.EVENT_NAME;
                    else
                    {
                        //2.2 若当前状态为其他状态，则遍历当前AOLot所入栈的所有机台中的状态。
                        List<StripEqp> lstStripEqp_AOLot_CurrPass = lstStripEqp_AOLot.Where(m => m.CURR_PASS == stripEqp_AOLot_CurrState.CURR_PASS && m.EQP_TYPE == stripEqp_AOLot_CurrState.EQP_TYPE).ToList();
                        List<string> lstStripEqp_AOLot_CurrPass_CurrState = lstStripEqp_AOLot_CurrPass.Select(p => p.LOT_STATE).Distinct().ToList();
                        /*** 2.3 当前AOLot所在工步中存在LS || LR || LE，则认为当前lot状态为 LS || LR || LE ***/
                        if (lstStripEqp_AOLot_CurrPass_CurrState.Contains(CommonConst.LotStatus.LotStart) || lstStripEqp_AOLot_CurrPass_CurrState.Contains(CommonConst.LotStatus.LotEnd) || lstStripEqp_AOLot_CurrPass_CurrState.Contains(CommonConst.LotStatus.LotReserve))
                            lot_MesLotState = stripEqp_AOLot_CurrState.EQP_TYPE + stripEqp_AOLot_CurrState.CURR_PASS + " " + lstStripEqp_AOLot_CurrPass.Where(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                                                                                                p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                                                                                                p.LOT_STATE == CommonConst.LotStatus.LotEnd).OrderByDescending(p => p.EVENT_TIME).FirstOrDefault().EVENT_NAME;
                        //2.4 当前AOLot所在工步不存在LS LR LE,则当前lot的MES中状态为取消入栈状态
                        else
                            lot_MesLotState = stripEqp_AOLot_CurrState.EQP_TYPE + stripEqp_AOLot_CurrState.CURR_PASS + " " + stripEqp_AOLot_CurrState.EVENT_NAME;
                    }
                }

                //3. AOLot当前系统中最新的 LS LR LE所在工步，即认为当前Lot所在工步，用来作为修改Strip的基准
                var lstStripEqp_AOLot_LS = lstStripEqp_AOLot.Where(p => p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                            p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                            p.LOT_STATE == CommonConst.LotStatus.LotEnd).ToList();
                //3.1 如果AOLot中存在LS || LR || LE, 则认为该工步即为当前Lot所在工步
                if (lstStripEqp_AOLot_LS.Count > 0)
                {
                    StripEqp stripEqp_AOLot_LS = lstStripEqp_AOLot_LS.FirstOrDefault();
                    lot_CurrPass = stripEqp_AOLot_LS.CURR_PASS;
                    lot_TotalPass = stripEqp_AOLot_LS.TOTAL_PASS;
                    lot_CurrModelId = stripEqp_AOLot_LS.MODEL_ID;
                    lot_CurrEqpType = stripEqp_AOLot_LS.EQP_TYPE;
                    lot_LotOrderLine = stripEqp_AOLot_LS.LOT_ORDER_LINE;
                    lot_StripEqpId = stripEqp_AOLot_LS.EQP_ID;
                    lot_IsMultiMixFlag = stripEqp_AOLot_LS.MULTI_MIX_FLAG == "Y";
                }
                else
                {
                    //4. 筛选CLot所在的所有入栈机台
                    var lstStripEqp_CLot = lstStripEqp.Where(p => p.LOT_ID == lotId.Substring(0, 11)).ToList();

                    StripEqp stripEqp_CLot_Eqp = lstStripEqp_CLot.OrderByDescending(p => p.EVENT_TIME)
                                                                  .FirstOrDefault(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                       p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                       p.LOT_STATE == CommonConst.LotStatus.LotEnd);
                    if (stripEqp_CLot_Eqp != null)
                    {
                        lot_CurrPass = stripEqp_CLot_Eqp.CURR_PASS;
                        lot_TotalPass = stripEqp_CLot_Eqp.TOTAL_PASS;
                        lot_CurrModelId = stripEqp_CLot_Eqp.MODEL_ID;
                        lot_CurrEqpType = stripEqp_CLot_Eqp.EQP_TYPE;
                        lot_LotOrderLine = stripEqp_CLot_Eqp.LOT_ORDER_LINE;
                        lot_StripEqpId = stripEqp_CLot_Eqp.EQP_ID;
                        lot_MesLotState = stripEqp_CLot_Eqp.EQP_TYPE + stripEqp_CLot_Eqp.CURR_PASS + " " + stripEqp_CLot_Eqp.EVENT_NAME;
                        lot_IsMultiMixFlag = stripEqp_CLot_Eqp.MULTI_MIX_FLAG == "Y";

                        if (lstStrip_EQPIDs.Count == 0)
                        {
                            list_CLot_Eqps_LS = lstStripEqp_CLot.Where(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                         p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                         p.LOT_STATE == CommonConst.LotStatus.LotEnd)
                                                                             .Select(p => p.EQP_ID).ToList();
                            if (list_CLot_Eqps_LS.Count == 1)
                            {
                                lot_StripEqpId = list_CLot_Eqps_LS[0];
                                return;
                            }

                            lot_StripEqpId = string.Empty;
                        }
                    }
                    else
                    {
                        DataTable dtLotOrderLine = GetMesLotInfo(lotId);

                        if (dtLotOrderLine.Rows.Count <= 0)
                        {
                            dtLotOrderLine = GetMesLotInfo(lotId.Split('.')[0]);
                        }
                        var lstLotOrderLine = dtLotOrderLine.AsEnumerable().Select(p => new { LOT_ORDER_LINE = p.Field<string>("LOT_ORDER_LINE") }).AsEnumerable().FirstOrDefault();
                        lot_LotOrderLine = lstLotOrderLine?.LOT_ORDER_LINE;
                        if (lstStripEqp_CLot.Count > 0)
                        {
                            StripEqp stripEqp_CLot_Eqp_LC = lstStripEqp_CLot.FirstOrDefault();
                            lot_MesLotState = stripEqp_CLot_Eqp_LC.EQP_TYPE + stripEqp_CLot_Eqp_LC.CURR_PASS + " " + stripEqp_CLot_Eqp_LC.EVENT_NAME;
                        }
                    }
                }
            }
            catch
            {
                // 8
            }
        }

        private void GetStripEqpInfoByLot(List<StripEqp> lstStripEqp, string lotId, out string lot_MesLotState, out string lot_CurrPass, out string lot_TotalPass,
            out string lot_CurrModelId, out string lot_CurrEqpType, out string lot_LotOrderLine, out string lot_StripEqpId, out bool lot_IsMultiMixFlag)
        {
            //lstStripEqp = commonService.GetStripEqpInfo(new { LOT_ID = lotId_Query }, _dataCenter.GetDefaultVer()).ToList(); //AOLOT & CLOT  order by lot_id desc,event_time desc

            // MES_STATE
            lot_MesLotState = "";
            lot_CurrPass = "";
            lot_TotalPass = "";
            lot_CurrModelId = "";
            lot_CurrEqpType = "";
            lot_LotOrderLine = "";
            lot_StripEqpId = "";
            lot_IsMultiMixFlag = false;

            //1.判断AOLot
            var lstStripEqp_AOLot = lstStripEqp.Where(p => p.LOT_ID == lotId).ToList();
            if (lstStripEqp_AOLot.Count > 0)
            {
                StripEqp stripEqp_AOLot_CurrState = lstStripEqp_AOLot.OrderByDescending(p => p.EVENT_TIME).FirstOrDefault();
                //2.判断AOLot当前MES状态
                //2.1 如果AOLot最新状态为LS || LR || LE,则直接获取当前状态为MES状态
                if (CommonConst.LotStatus.LotStart.Equals(stripEqp_AOLot_CurrState.LOT_STATE) || CommonConst.LotStatus.LotEnd.Equals(stripEqp_AOLot_CurrState.LOT_STATE) || CommonConst.LotStatus.LotReserve.Equals(stripEqp_AOLot_CurrState.LOT_STATE))
                    lot_MesLotState = stripEqp_AOLot_CurrState.EQP_TYPE + stripEqp_AOLot_CurrState.CURR_PASS + " " + stripEqp_AOLot_CurrState.EVENT_NAME;
                else
                {
                    //2.2 若当前状态为其他状态，则遍历当前AOLot所入栈的所有机台中的状态。
                    List<StripEqp> lstStripEqp_AOLot_CurrPass = lstStripEqp_AOLot.Where(m => m.CURR_PASS == stripEqp_AOLot_CurrState.CURR_PASS && m.EQP_TYPE == stripEqp_AOLot_CurrState.EQP_TYPE).ToList();
                    List<string> lstStripEqp_AOLot_CurrPass_CurrState = lstStripEqp_AOLot_CurrPass.Select(p => p.LOT_STATE).Distinct().ToList();
                    /*** 2.3 当前AOLot所在工步中存在LS || LR || LE，则认为当前lot状态为 LS || LR || LE  ***/
                    if (lstStripEqp_AOLot_CurrPass_CurrState.Contains(CommonConst.LotStatus.LotStart) || lstStripEqp_AOLot_CurrPass_CurrState.Contains(CommonConst.LotStatus.LotEnd) || lstStripEqp_AOLot_CurrPass_CurrState.Contains(CommonConst.LotStatus.LotReserve))
                        lot_MesLotState = stripEqp_AOLot_CurrState.EQP_TYPE + stripEqp_AOLot_CurrState.CURR_PASS + " " + lstStripEqp_AOLot_CurrPass.Where(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                                                                                            p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                                                                                            p.LOT_STATE == CommonConst.LotStatus.LotEnd).OrderByDescending(p => p.EVENT_TIME).FirstOrDefault().EVENT_NAME;
                    //2.4 当前AOLot所在工步不存在LS LR LE,则当前lot的MES中状态为取消入栈状态
                    else
                        lot_MesLotState = stripEqp_AOLot_CurrState.EQP_TYPE + stripEqp_AOLot_CurrState.CURR_PASS + " " + stripEqp_AOLot_CurrState.EVENT_NAME;
                }
            }

            //3. AOLot当前系统中最新的 LS LR LE所在工步，即认为当前Lot所在工步，用来作为修改Strip的基准
            var lstStripEqp_AOLot_LS = lstStripEqp_AOLot.Where(p => p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                        p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                        p.LOT_STATE == CommonConst.LotStatus.LotEnd)
                                                        .OrderByDescending(p => p.EVENT_TIME)
                                                        .ToList();
            //3.1 如果AOLot中存在LS || LR || LE, 则认为该工步即为当前Lot所在工步
            if (lstStripEqp_AOLot_LS.Count > 0)
            {
                StripEqp stripEqp_AOLot_LS = lstStripEqp_AOLot_LS.FirstOrDefault();
                lot_CurrPass = stripEqp_AOLot_LS.CURR_PASS;
                lot_TotalPass = stripEqp_AOLot_LS.TOTAL_PASS;
                lot_CurrModelId = stripEqp_AOLot_LS.MODEL_ID;
                lot_CurrEqpType = stripEqp_AOLot_LS.EQP_TYPE;
                lot_LotOrderLine = stripEqp_AOLot_LS.LOT_ORDER_LINE;
                lot_StripEqpId = stripEqp_AOLot_LS.EQP_ID;
                lot_IsMultiMixFlag = stripEqp_AOLot_LS.MULTI_MIX_FLAG == "Y";
            }
            else
            {
                //4. 筛选CLot所在的所有入栈机台
                var lstStripEqp_CLot = lstStripEqp.Where(p => p.LOT_ID == lotId.Substring(0, 11)).ToList();

                StripEqp stripEqp_CLot_Eqp = lstStripEqp_CLot.OrderByDescending(p => p.EVENT_TIME)
                                                              .FirstOrDefault(p => p.LOT_STATE == CommonConst.LotStatus.LotStart ||
                                                                                   p.LOT_STATE == CommonConst.LotStatus.LotReserve ||
                                                                                   p.LOT_STATE == CommonConst.LotStatus.LotEnd);
                if (stripEqp_CLot_Eqp != null)
                {
                    lot_CurrPass = stripEqp_CLot_Eqp.CURR_PASS;
                    lot_TotalPass = stripEqp_CLot_Eqp.TOTAL_PASS;
                    lot_CurrModelId = stripEqp_CLot_Eqp.MODEL_ID;
                    lot_CurrEqpType = stripEqp_CLot_Eqp.EQP_TYPE;
                    lot_LotOrderLine = stripEqp_CLot_Eqp.LOT_ORDER_LINE;
                    lot_StripEqpId = stripEqp_CLot_Eqp.EQP_ID;
                    lot_MesLotState = stripEqp_CLot_Eqp.EQP_TYPE + stripEqp_CLot_Eqp.CURR_PASS + " " + stripEqp_CLot_Eqp.EVENT_NAME;
                    lot_IsMultiMixFlag = stripEqp_CLot_Eqp.MULTI_MIX_FLAG == "Y";
                }
                else
                {
                    DataTable dtLotOrderLine = GetMesLotInfo(lotId);

                    var lstLotOrderLine = dtLotOrderLine.AsEnumerable().Select(p => new { LOT_ORDER_LINE = p.Field<string>("LOT_ORDER_LINE") }).AsEnumerable().FirstOrDefault();

                    lot_LotOrderLine = lstLotOrderLine?.LOT_ORDER_LINE;

                    if (lstStripEqp_CLot.Count > 0)
                    {
                        StripEqp stripEqp_CLot_Eqp_LC = lstStripEqp_CLot.FirstOrDefault();
                        lot_MesLotState = stripEqp_CLot_Eqp_LC.EQP_TYPE + stripEqp_CLot_Eqp_LC.CURR_PASS + " " + stripEqp_CLot_Eqp_LC.EVENT_NAME;
                    }
                }
                if (lot_LotOrderLine == null) lot_LotOrderLine = "";
            }
        }
        /// <summary>
        /// 根据批次编号 查基板作业记录信息
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        private List<StripEqp> GetLstStripEqp(string lotId)
        {
            DataTable dtStripEqp = GetStripEqpInfo(lotId);
            var lstStripEqp = dtStripEqp.AsEnumerable().Select(p =>
            new StripEqp
            {
                EQP_ID = p.Field<string>("EQP_ID"),
                LOT_ID = p.Field<string>("LOT_ID"),
                LOT_STATE = p.Field<string>("LOT_STATE"),
                CURR_PASS = ConvertNullToEmpty(p.Field<string>("CURR_PASS")),
                TOTAL_PASS = ConvertNullToEmpty(p.Field<string>("TOTAL_PASS")),
                EQP_TYPE = ConvertNullToEmpty(p.Field<string>("EQP_TYPE")),
                MODEL_ID = ConvertNullToEmpty(p.Field<string>("MODEL_ID")),
                REWORK_FLAG = p.Field<string>("REWORK_FLAG"),
                MULTI_MIX_FLAG = p.Field<string>("MULTI_MIX_FLAG"),
                RECIPE_ID = "",//p.Field<string>("RECIPE_ID"),
                EVENT_USER = "",//p.Field<string>("EVENT_USER"),
                EVENT_NAME = p.Field<string>("EVENT_NAME"),
                //EVENT_TIME = Convert.ToDateTime(p.Field<string>("EVENT_TIME")),
                EVENT_TIME = p.Field<DateTime>("EVENT_TIME"),
                LOT_ORDER_LINE = ConvertNullToEmpty(p.Field<string>("LOT_ORDER_LINE"))
            }).ToList();
            return lstStripEqp;
        }

        private static string ConvertNullToEmpty(string obj) => obj == null ? string.Empty : obj;

        private void StatisQty(string lot_CurrPass, string lot_TotalPass, string lot_CurrEqpType, string lot_CurrModelId, List<StripMap> listStripMap, 
            ref int totalGoodQty, ref int totalRejectQty, ref int totalNoDieQty, ref int totalXOutQty, ref int totalDummyQty)
        {
            int totalGoodQtyLocal = 0;
            int totalRejectQtyLocal = 0;
            int totalNoDieQtyLocal = 0;
            int totalXOutQtyLocal = 0;
            int totalDummyQtyLocal = 0;

            listStripMap.ForEach(map =>
            {
                string GoodDefectCode = string.Empty;
                string DummyDefectCode = string.Empty;
                string goodDefectCode_LastStep = string.Empty;
                string specialGoodDefetCode_LastStep = string.Empty;

                //Todo20201210
                if (string.IsNullOrEmpty(lot_CurrModelId) && (CommonConst.Models.LASER.Equals(map.MODEL_ID) || CommonConst.Models.MVP_850G.Equals(map.MODEL_ID)))
                    GetColorMapping(map.MODEL_ID, "", "", map.EQP_TYPE, map.LOT_ID, ref GoodDefectCode, ref DummyDefectCode, ref goodDefectCode_LastStep, ref specialGoodDefetCode_LastStep);
                else
                    GetColorMapping(lot_CurrModelId, lot_CurrPass, lot_TotalPass, map.EQP_TYPE, map.LOT_ID, ref GoodDefectCode, ref DummyDefectCode, ref goodDefectCode_LastStep, ref specialGoodDefetCode_LastStep);

                /*** if (string.IsNullOrEmpty(DummyDefectCode) && Common.Common.Models.LASER.Equals(map.MODEL_ID))   //Laser站StripEqp中没有信息，DummyCode从CELL_GRADES中获取
                //    DummyDefectCode = map.CELL_GRADES.Split(',').Distinct().Except(new List<string> { "9", "R" }).ToList()?.FirstOrDefault(p => p.Length == 3)?.ToString(); ***/
                //Laser站StripEqp中没有信息，DummyCode从CELL_GRADES中获取
                if (string.IsNullOrEmpty(DummyDefectCode) && CommonConst.Models.LASER.Equals(map.MODEL_ID))
                {
                    var laserCodes = map.CELL_GRADES.Split(',').Distinct().Except(new List<string> { CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                    if (laserCodes.Contains(CommonConst.DefectCode.CODE_100) && laserCodes.Contains(CommonConst.DefectCode.CODE_200))
                        DummyDefectCode = CommonConst.DefectCode.CODE_100;
                    else
                        DummyDefectCode = laserCodes.FirstOrDefault(p => p.Length == 3)?.ToString();
                }

                //若上一站的GoodDefectCode不为当前站的DummyDefectCode，则替换上一站的GoodDefectCode为当站的DummyDefectCode，主要针对MultiMix的情况
                if (goodDefectCode_LastStep != DummyDefectCode && (lot_CurrEqpType == CommonConst.EQP_TYPE.DieBond || lot_CurrEqpType == CommonConst.EQP_TYPE.WireBond)
                    && (map.EQP_TYPE != lot_CurrEqpType || map.CURR_PASS != lot_CurrPass))
                {
                    var lstCodes = map.CELL_GRADES.Split(',').ToList();
                    lstCodes = lstCodes.ConvertAll(bin => (bin == goodDefectCode_LastStep || bin == specialGoodDefetCode_LastStep) ? DummyDefectCode : bin);
                    map.CELL_GRADES = string.Join(",", lstCodes);
                }

                if (map.CELL_GRADES != null)
                {
                    var codes = map.CELL_GRADES.Split(',').Distinct().Except(new List<string> { DummyDefectCode, GoodDefectCode, CommonConst.DefectCode.X_OUT, CommonConst.DefectCode.REJECT }).ToList();
                    bool existNoDie_200 = false;
                    bool existNoDie_300 = false;
                    if (codes.Contains(CommonConst.DefectCode.CODE_200)) existNoDie_200 = true;
                    if (codes.Contains(CommonConst.DefectCode.CODE_300)) existNoDie_300 = true;

                    map.GOOD_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == GoodDefectCode || (p.StartsWith("8") && p.Length == 3 && !lot_CurrEqpType.Equals(CommonConst.EQP_TYPE.DieBond)));
                    map.X_OUT_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.X_OUT);
                    map.DUMMY_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == DummyDefectCode);
                    if (existNoDie_200 && existNoDie_300)
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_200)
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_200 || p == CommonConst.DefectCode.NODIE);
                    else if (existNoDie_300)
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.CODE_300 || p == CommonConst.DefectCode.NODIE);
                    else
                        map.NODIE_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count(p => p == CommonConst.DefectCode.NODIE);
                    map.REJECT_QTY = map.CELL_GRADES.Split(',').AsEnumerable().Count() - map.GOOD_QTY - map.X_OUT_QTY - map.NODIE_QTY - map.DUMMY_QTY;
                }
                //StripIn状态下,Good算做为Dummy，需手动StripOut
                /***
                //if(map.EVENT_NAME == Common.Common.EVENT_NAME.StripIn)
                //{
                //    map.DUMMY_QTY = map.DUMMY_QTY + map.GOOD_QTY;
                //    map.GOOD_QTY = 0;
                //}
                ***/

                if (CommonConst.Models.LASER.Equals(map.MODEL_ID) && DummyDefectCode == CommonConst.DefectCode.CODE_100)
                {
                    totalGoodQtyLocal += (int)map.DUMMY_QTY;
                    totalRejectQtyLocal += (int)map.REJECT_QTY;
                    totalNoDieQtyLocal += (int)map.NODIE_QTY;
                    totalXOutQtyLocal += (int)map.X_OUT_QTY;
                    totalDummyQtyLocal = 0;
                }
                else
                {
                    if (map.EVENT_NAME != CommonConst.EVENT_NAME.StripIn) totalGoodQtyLocal = totalGoodQtyLocal + (int)map.GOOD_QTY;
                    totalRejectQtyLocal += (int)map.REJECT_QTY;
                    totalNoDieQtyLocal += (int)map.NODIE_QTY;
                    totalXOutQtyLocal += (int)map.X_OUT_QTY;
                    totalDummyQtyLocal += (int)map.DUMMY_QTY;
                    //StripIn状态下，Good数量算为Dummy数量
                    if (map.EVENT_NAME == CommonConst.EVENT_NAME.StripIn) totalDummyQtyLocal += (int)map.GOOD_QTY;

                }
            });

            totalGoodQty = totalGoodQtyLocal;
            totalRejectQty = totalRejectQtyLocal;
            totalNoDieQty = totalNoDieQtyLocal;
            totalXOutQty = totalXOutQtyLocal;
            totalDummyQty = totalDummyQtyLocal;
        }
        #endregion

        #region StripMapTraceList Strip转移记录页面
        /// <summary>
        /// 根据追溯编号 转换出基板编号
        /// </summary>
        /// <param name="die_id"></param>
        /// <param name="cust_id"></param>
        /// <param name="cur_year"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        /// <returns></returns>
        private static string DieIDTransfer_Decode(string die_id, string cust_id, string cur_year, ref string result, ref string resultDetail)
        {
            string strip_id = string.Empty;
            result = "N";
            try
            {
                int cur_year_code = int.Parse(cur_year);
                if (die_id.Length != 14)
                {
                    resultDetail = "追溯编号格式错误!";
                    return strip_id;
                }
                string year_week_code = Convert.ToInt32(die_id.Substring(0, 3), 16).ToString().PadLeft(4, '0');
                /***
                //string lot_type = die_id.Substring(3, 1);
                //string lot_code = die_id.Substring(4, 3);
                //string sub_lot_code = Convert.ToInt32(die_id.Substring(7, 2), 16).ToString().PadLeft(3, '0');
                //string strip_code = Convert.ToInt32(die_id.Substring(9, 2), 16).ToString().PadLeft(2, '0');
                //string row_code = Convert.ToInt32(die_id.Substring(11, 2), 16).ToString().PadLeft(2, '0');
                //string column_code = Convert.ToInt32(die_id.Substring(13, 2), 16).ToString().PadLeft(2, '0');
                ***/
                string lot_code = die_id.Substring(3, 3);
                string lot_type = "%";   // 使用LIKE 查找
                string sub_lot_code = Convert.ToInt32(die_id.Substring(6, 2), 16).ToString().PadLeft(3, '0');
                string strip_code = Convert.ToInt32(die_id.Substring(8, 2), 16).ToString().PadLeft(2, '0');
                string row_code = Convert.ToInt32(die_id.Substring(10, 2), 16).ToString().PadLeft(2, '0');
                string column_code = Convert.ToInt32(die_id.Substring(12, 2), 16).ToString().PadLeft(2, '0');

                int year_code = int.Parse(year_week_code.Substring(0, 2));

                int rale = cur_year_code / 20;
                if (year_code == 20)
                {

                    year_code = 20 * (rale - 1) + year_code;
                }
                else
                {
                    year_code = 20 * (rale) + year_code;
                }

                if (year_code > cur_year_code)
                {
                    year_code -= 20;
                }

                year_code = year_code > cur_year_code ? year_code - 20 : year_code;

                string real_year_week_code = string.Concat(year_code.ToString().PadLeft(2, '0'), year_week_code.AsSpan(2, 2));
                /*** Console.WriteLine(cust_id + real_year_week_code + lot_type + lot_code+ "." + sub_lot_code + "-" + strip_code + row_code + column_code); 

                //strip_id = cust_id + real_year_week_code + lot_type + lot_code + "." + sub_lot_code + "-" + strip_code + row_code + column_code;***/

                Console.WriteLine(cust_id + real_year_week_code + lot_type + lot_code + "." + sub_lot_code + "-" + strip_code + row_code + column_code);

                strip_id = cust_id + real_year_week_code + lot_type + lot_code + "." + sub_lot_code + "-" + strip_code + row_code + column_code;
                /***
                // HCT2024M001.006-17
                // HCT              2024      M     001      "."       006    "-"      17      ROW      COL
                // 前18位为 STRIP_ID
                // ==> DieID  = ? ? ? ? ? ? ? ? ? ? ? ? ? ? 
                //             |     |     |   |   |   |   |
                // ==> DieID  = ? ? ? 0 0 1 0 6 1 1 ? ? ? ? 
                ***/
                result = "Y";
                return strip_id;
            }
            catch (Exception e)
            {
                result = "N";
                resultDetail = e.Message;
                return strip_id;
            }

        }

        /// <summary>
        /// wafer坐标对应关系，网页坐标和实际机台坐标的对应关系
        /// </summary>
        /// <param name="waferRow"></param>
        /// <param name="waferColumn"></param>
        /// <param name="isExchangeXY"></param>
        /// <param name="waferOrigin"></param>
        /// <param name="imgLocationMapping"></param>
        /// <param name="msg"></param>
        /// <param name="isImgKey"></param>
        private static void GenerateWaferCoordinatesMapping(int waferRow, int waferColumn, bool isExchangeXY, OriginLocation waferOrigin,
            out ConcurrentDictionary<Point, Point> imgLocationMapping, out string msg, bool isImgKey = true)
        {
            msg = string.Empty;
            imgLocationMapping = new ConcurrentDictionary<Point, Point>();
            try
            {
                var yList = new List<int>();
                var xList = new List<int>();
                var _imgLocationMapping = new ConcurrentDictionary<Point, Point>();

                for (int y = 0; y < waferRow; y++)
                {
                    yList.Add(y);
                }
                for (int x = 0; x < waferColumn; x++)
                {
                    xList.Add(x);
                }

                switch (waferOrigin)
                {
                    case OriginLocation.Center:
                        yList.Reverse();
                        if (xList.Count % 2 == 0)
                            xList = xList.ConvertAll(x => (x + 1) > xList.Count / 2 ? (x + 1 - xList.Count / 2) : (x - xList.Count / 2));
                        else
                            xList = xList.ConvertAll(x => x - xList.Count / 2);

                        if (yList.Count % 2 == 0)
                            yList = yList.ConvertAll(y => (y + 1) > yList.Count / 2 ? (y + 1 - yList.Count / 2) : (y - yList.Count / 2));
                        else
                            yList = yList.ConvertAll(y => y - yList.Count / 2);
                        break;
                    case OriginLocation.UpRight:
                        xList.Reverse();
                        break;                    
                    case OriginLocation.UpLeft:
                        break;
                    case OriginLocation.DownLeft:
                        yList.Reverse();
                        break;
                    case OriginLocation.DownRight:
                        yList.Reverse();
                        xList.Reverse();
                        break;
                    default:break;
                }

                Parallel.For(0, waferRow, y =>
                {
                    Parallel.For(0, waferColumn, x =>
                    {
                        if (!isExchangeXY)  //坐标系是否跟随原点转换而转换
                        {
                            if (isImgKey)
                            {
                                /*** _imgLocationMapping.TryAdd($"{x},{y}", $"{xList[x]},{yList[y]}");**/
                                _imgLocationMapping.TryAdd(new Point(x, y), new Point(xList[x], yList[y]));
                            }
                            else
                                /*** _imgLocationMapping.TryAdd($"{xList[x]},{yList[y]}", $"{x},{y}");***/
                                _imgLocationMapping.TryAdd(new Point(x, y), new Point(xList[x], yList[y]));
                        }
                        else
                        {
                            if (isImgKey)
                            {
                                /*** _imgLocationMapping.TryAdd($"{x},{y}", $"{yList[y]},{xList[x]}");***/
                                _imgLocationMapping.TryAdd(new Point(x, y), new Point(yList[y], xList[x]));
                            }
                            else
                                /*** _imgLocationMapping.TryAdd($"{yList[y]},{xList[x]}", $"{x},{y}");**/
                                _imgLocationMapping.TryAdd(new Point(x, y), new Point(yList[y], xList[x]));
                        }

                    });
                });
                imgLocationMapping = _imgLocationMapping;
            }
            catch
            {
                // 8
            }
        }

        private static void GenerateWaferCoordinatesMapping(Point mapColRow, bool isExchangeXY, OriginLocation waferOrigin,
            out ConcurrentDictionary<Point, Point> imgLocationMapping, out string msg, bool isImgKey = true)
        {
            msg = string.Empty;
            imgLocationMapping = new ConcurrentDictionary<Point, Point>();
            try
            {
                var yList = new List<int>();
                var xList = new List<int>();
                var _imgLocationMapping = new ConcurrentDictionary<Point, Point>();

                for (int y = 0; y < mapColRow.Y; y++)
                {
                    yList.Add(y);
                }
                for (int x = 0; x < mapColRow.X; x++)
                {
                    xList.Add(x);
                }

                switch (waferOrigin)
                {
                    case OriginLocation.Center:
                        yList.Reverse();
                        if (xList.Count % 2 == 0)
                            xList = xList.ConvertAll(x => (x + 1) > xList.Count / 2 ? (x + 1 - xList.Count / 2) : (x - xList.Count / 2));
                        else
                            xList = xList.ConvertAll(x => x - xList.Count / 2);

                        if (yList.Count % 2 == 0)
                            yList = yList.ConvertAll(y => (y + 1) > yList.Count / 2 ? (y + 1 - yList.Count / 2) : (y - yList.Count / 2));
                        else
                            yList = yList.ConvertAll(y => y - yList.Count / 2);
                        break;
                    case OriginLocation.UpRight:
                        xList.Reverse();
                        break;                    
                    case OriginLocation.UpLeft:
                        break;
                    case OriginLocation.DownLeft:
                        yList.Reverse();
                        break;
                    case OriginLocation.DownRight:
                        yList.Reverse();
                        xList.Reverse();
                        break;
                    default:break;
                }

                Parallel.For(0, mapColRow.Y, y =>
                {
                    Parallel.For(0, mapColRow.X, x =>
                    {
                        if (!isExchangeXY)  //坐标系是否跟随原点转换而转换
                        {

                            if (isImgKey)
                                _imgLocationMapping.TryAdd(new Point(x, y), new Point(xList[x], yList[y]));
                            else
                                _imgLocationMapping.TryAdd(new Point(xList[x], yList[y]), new Point(x, y));
                        }
                        else
                        {
                            if (isImgKey)
                                _imgLocationMapping.TryAdd(new Point(x, y), new Point(yList[y], xList[x]));
                            else
                                _imgLocationMapping.TryAdd(new Point(yList[y], xList[x]), new Point(x, y));
                        }  

                    });
                });
                imgLocationMapping = _imgLocationMapping;
            }
            catch
            {
                //  防止代码检测警告
            }
        }

        /// <summary>
        /// 基板坐标对应关系，网页坐标和实际机台坐标的对应关系
        /// </summary>
        /// <param name="stripRow"></param>
        /// <param name="stripColumn"></param>
        /// <param name="block"></param>
        /// <param name="stripOrigin"></param>
        /// <param name="imgLocationToEQPLocation"></param>
        private static void GenerateStripCoordinatesMapping(int stripRow, int stripColumn, int block, OriginLocation stripOrigin, out ConcurrentDictionary<Point, Point> imgLocationToEQPLocation)
        {
            imgLocationToEQPLocation = new ConcurrentDictionary<Point, Point>();
            try
            {
                var yList = new List<int>();
                var xList = new List<int>();
                var _imgLocationToEQPLocation = new ConcurrentDictionary<Point, Point>();

                for (int y = 0; y < stripRow; y++)
                {
                    yList.Add(y);
                }
                for (int x = 0; x < stripColumn * block; x++)
                {
                    xList.Add(x);
                }

                switch (stripOrigin)
                {
                    case OriginLocation.Center:
                        yList.Reverse();
                        if (xList.Count % 2 == 0)
                            xList = xList.ConvertAll(x => (x + 1) > xList.Count / 2 ? (x + 1 - xList.Count / 2) : (x - xList.Count / 2));
                        else
                            xList = xList.ConvertAll(x => x - xList.Count / 2);

                        if (yList.Count % 2 == 0)
                            yList = yList.ConvertAll(y => (y + 1) > yList.Count / 2 ? (y + 1 - yList.Count / 2) : (y - yList.Count / 2));
                        else
                            yList = yList.ConvertAll(y => y - yList.Count / 2);
                        break;
                    case OriginLocation.UpRight:
                        xList.Reverse();
                        break;                    
                    case OriginLocation.UpLeft:
                        break;
                    case OriginLocation.DownLeft:
                        yList.Reverse();
                        break;
                    case OriginLocation.DownRight:
                        yList.Reverse();
                        xList.Reverse();
                        break;
                    default:break;
                }

                Parallel.For(0, stripRow, y =>
                {
                    Parallel.For(0, stripColumn * block, x =>
                    {
                        _imgLocationToEQPLocation.TryAdd(new Point(x, y), new Point(xList[x], yList[y]));
                        /***_imgLocationToEQPLocation.TryAdd($"{x},{y}", $"{xList[x]},{yList[y]}");***/
                    });
                });
                imgLocationToEQPLocation = _imgLocationToEQPLocation;
            }
            catch
            {
                //  防止代码检测警告
            }
        }
        /// <summary>
        /// 换算不同坐标系坐标
        /// </summary>
        /// <param name="MapColRow">行列</param>
        /// <param name="Origin">坐标原点位置</param>
        /// <param name="LocationMapping"></param>
        /// <param name="isImgKey">是否以图像坐标系为Key</param>
        private static void GenerateStripCoordinatesMapping(Point MapColRow, OriginLocation Origin, out ConcurrentDictionary<Point, Point> LocationMapping, bool isImgKey)
        {
            LocationMapping = new ConcurrentDictionary<Point, Point>();
            try
            {
                var yList = new List<int>();
                var xList = new List<int>();
                var _LocationMapping = new ConcurrentDictionary<Point, Point>();
                //准备初始数据
                for (int y = 0; y < MapColRow.Y; y++)
                {
                    yList.Add(y);
                }
                for (int x = 0; x < MapColRow.X; x++)
                {
                    xList.Add(x);
                }
                //根据不同的坐标原点计算相对图形体系坐标点(UpLeft)
                switch (Origin)
                {
                    case OriginLocation.Center:
                        yList.Reverse();
                        if (xList.Count % 2 == 0)
                            xList = xList.ConvertAll(x => (x + 1) > xList.Count / 2 ? (x + 1 - xList.Count / 2) : (x - xList.Count / 2));
                        else
                            xList = xList.ConvertAll(x => x - xList.Count / 2);

                        if (yList.Count % 2 == 0)
                            yList = yList.ConvertAll(y => (y + 1) > yList.Count / 2 ? (y + 1 - yList.Count / 2) : (y - yList.Count / 2));
                        else
                            yList = yList.ConvertAll(y => y - yList.Count / 2);
                        break;
                    case OriginLocation.UpRight:
                        xList.Reverse();
                        break;
                    case OriginLocation.UpLeft:
                        break;
                    case OriginLocation.DownLeft:
                        yList.Reverse();
                        break;
                    case OriginLocation.DownRight:
                        yList.Reverse();
                        xList.Reverse();
                        break;
                    default: break;
                }
                //添加到映射表
                Parallel.For(0, MapColRow.Y, y =>
                {
                    Parallel.For(0, MapColRow.X, x =>
                    {
                        if (isImgKey)
                            _LocationMapping.TryAdd(new Point(x, y), new Point(xList[x], yList[y]));
                        else
                            _LocationMapping.TryAdd(new Point(xList[x], yList[y]), new Point(x, y));

                    });
                });
                LocationMapping = _LocationMapping;
            }
            catch
            {
                LocationMapping.Clear();
            }
        }


        private enum OriginLocation
        {
            //0:Center
            //1.UpRight
            //2.UpLeft
            //3.DownLeft
            //4.DownRight
            /// <summary>
            /// 中间
            /// </summary>
            Center,
            /// <summary>
            /// 右上
            /// </summary>
            UpRight,
            /// <summary>
            /// 左上
            /// </summary>
            UpLeft,
            /// <summary>
            /// 左下
            /// </summary>
            DownLeft,
            /// <summary>
            /// 右下
            /// </summary>
            DownRight
        }

        private struct Type
        {
            public const string Strip = "Strip";
            public const string Wafer = "Wafer";
        }
        /// <summary>
        /// 换算不同坐标系坐标
        /// </summary>
        /// <param name="orientation_Eqp"></param>
        /// <param name="orientation_Person"></param>
        /// <param name="isExchangeXY_ESEC"></param>
        /// <param name="yList_Person"></param>
        /// <param name="xList_Person"></param>
        /// <param name="yList_Eqp"></param>
        /// <param name="xList_Eqp"></param>
        /// <param name="OffSetOne"></param>
        /// <param name="mapType"></param>
        /// <returns></returns>
        private static ConcurrentDictionary<Point, Point> GenerateCoordinatesMapping(OriginLocation orientation_Eqp, OriginLocation orientation_Person,
            bool isExchangeXY_ESEC, List<int> yList_Person, List<int> xList_Person, List<int> yList_Eqp, List<int> xList_Eqp, bool OffSetOne, string mapType)
        {
            try
            {
                //人视角的map坐标
                switch (orientation_Person)
                {
                    case OriginLocation.Center:
                        yList_Person.Reverse();
                        if (xList_Person.Count % 2 == 0)
                            xList_Person = xList_Person.ConvertAll(x => (x + 1) > xList_Person.Count / 2 ? (x + 1 - xList_Person.Count / 2) : (x - xList_Person.Count / 2));
                        else
                            xList_Person = xList_Person.ConvertAll(x => x - xList_Person.Count / 2);

                        if (yList_Person.Count % 2 == 0)
                            yList_Person = yList_Person.ConvertAll(y => (y + 1) > yList_Person.Count / 2 ? (y + 1 - yList_Person.Count / 2) : (y - yList_Person.Count / 2));
                        else
                            yList_Person = yList_Person.ConvertAll(y => y - yList_Person.Count / 2);
                        break;
                    case OriginLocation.UpRight:
                        xList_Person.Reverse();
                        break;
                    case OriginLocation.UpLeft:
                        break;
                    case OriginLocation.DownLeft:
                        yList_Person.Reverse();
                        break;
                    case OriginLocation.DownRight:
                        yList_Person.Reverse();
                        xList_Person.Reverse();
                        break;
                    default: break;
                }

                //设备Transfer map坐标
                switch (orientation_Eqp)
                {
                    case OriginLocation.Center:
                        yList_Eqp.Reverse();
                        if (xList_Eqp.Count % 2 == 0)
                            xList_Eqp = xList_Eqp.ConvertAll(x => (x + 1) > xList_Eqp.Count / 2 ? (x + 1 - xList_Eqp.Count / 2) : (x - xList_Eqp.Count / 2));
                        else
                            xList_Eqp = xList_Eqp.ConvertAll(x => x - xList_Eqp.Count / 2);

                        if (yList_Eqp.Count % 2 == 0)
                            yList_Eqp = yList_Eqp.ConvertAll(y => (y + 1) > yList_Eqp.Count / 2 ? (y + 1 - yList_Eqp.Count / 2) : (y - yList_Eqp.Count / 2));
                        else
                            yList_Eqp = yList_Eqp.ConvertAll(y => y - yList_Eqp.Count / 2);
                        break;
                    case OriginLocation.UpRight:
                        xList_Eqp.Reverse();
                        break;
                    case OriginLocation.UpLeft:
                        break;
                    case OriginLocation.DownLeft:
                        yList_Eqp.Reverse();
                        break;
                    case OriginLocation.DownRight:
                        yList_Eqp.Reverse();
                        xList_Eqp.Reverse();
                        break;
                    default: break;
                }

                //Map Merge
                var mapConvertMapping = new ConcurrentDictionary<Point, Point>();
                Parallel.For(0, yList_Person.Count, y =>
                {
                    Parallel.For(0, xList_Person.Count, x =>
                    {
                        if (mapType == Type.Strip)  //Strip  Key:Person Value:Eqp
                        {
                            if (OffSetOne)
                                mapConvertMapping.TryAdd(new Point(xList_Person[x] + 1, yList_Person[y] + 1), new Point(xList_Eqp[x], yList_Eqp[y]));
                            else
                                mapConvertMapping.TryAdd(new Point(xList_Person[x], yList_Person[y]), new Point(xList_Eqp[x], yList_Eqp[y]));
                        }
                        else if (mapType == Type.Wafer) // Wafer Key:Eqp value:Person
                        {
                            if (!isExchangeXY_ESEC)
                                mapConvertMapping.TryAdd(new Point(xList_Eqp[x], yList_Eqp[y]), new Point(xList_Person[x], yList_Person[y]));
                            else
                                mapConvertMapping.TryAdd(new Point(yList_Eqp[y], xList_Eqp[x]), new Point(yList_Person[y], xList_Person[x]));
                        }
                    });
                });

                return mapConvertMapping;
            }
            catch
            {
                return new ConcurrentDictionary<Point, Point>();
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="stripMapping"></param>
        /// <param name="waferMapping"></param>
        /// <param name="isExchangeXY_ESEC"></param>
        /// <param name="Msg"></param>
        /// <returns></returns>
        private static bool GenerateCoordinatesMapping(DieTraceSearchEntityV entity,
            ref ConcurrentDictionary<Point, Point> stripMapping, ref ConcurrentDictionary<Point, Point> waferMapping, ref bool isExchangeXY_ESEC, ref string Msg)
        {
            bool convertResult = false;
            try
            {
                var yList_Strip_Person = new List<int>();
                var xList_Strip_Person = new List<int>();
                var yList_Strip_Eqp = new List<int>();
                var xList_Strip_Eqp = new List<int>();
                var yList_Wafer_Person = new List<int>();
                var xList_Wafer_Person = new List<int>();
                var yList_Wafer_Eqp = new List<int>();
                var xList_Wafer_Eqp = new List<int>();

                for (int y = 0; y < entity.ROWS; y++)
                {
                    yList_Strip_Person.Add(y);
                    yList_Strip_Eqp.Add(y);
                }
                for (int x = 0; x < entity.COLUMNS; x++)
                {
                    xList_Strip_Person.Add(x);
                    xList_Strip_Eqp.Add(x);
                }

                int fnloc = 0;
                bool isEven = false;    //WaferMap是否行列数转换
                int _Row_Wafer_FNLOC, _Column_Wafer_FNLOC;
                if (int.TryParse(entity.FNLOC, out fnloc))
                {
                    switch (fnloc)
                    {
                        case 0:
                        case 180:
                            isEven = true;
                            break;
                        case 90:
                        case 270:
                            isEven = false;
                            break;
                    }
                }
                else
                {
                    Msg = "没有该Wafer作业的角度，无法进行单颗追溯！";
                    return false;
                }

                _Row_Wafer_FNLOC = isEven ? entity.ROWS_WAFER.Value : entity.COLUMNS_WAFER.Value;
                _Column_Wafer_FNLOC = isEven ? entity.COLUMNS_WAFER.Value : entity.ROWS_WAFER.Value;

                for (int y = 0; y < _Row_Wafer_FNLOC; y++)
                {
                    yList_Wafer_Person.Add(y);
                    yList_Wafer_Eqp.Add(y);
                }
                for (int x = 0; x < _Column_Wafer_FNLOC; x++)
                {
                    xList_Wafer_Person.Add(x);
                    xList_Wafer_Eqp.Add(x);
                }

                OriginLocation Origin_Strip_Eqp = OriginLocation.Center;
                OriginLocation Origin_Wafer_Eqp = OriginLocation.Center;
                OriginLocation Origin_Strip_Person = OriginLocation.UpLeft;
                OriginLocation Origin_Wafer_Person = OriginLocation.Center;

                isExchangeXY_ESEC = false;   //X,Y互换
                switch (entity.MODEL_ID)
                {
                    case CommonConst.Models.ESEC2100:
                        Origin_Strip_Eqp = OriginLocation.DownLeft;
                        switch (fnloc)
                        {
                            case 0:
                                isExchangeXY_ESEC = false;
                                Origin_Wafer_Eqp = OriginLocation.DownLeft;
                                break;
                            case 180:
                                isExchangeXY_ESEC = false;
                                Origin_Wafer_Eqp = OriginLocation.UpRight;
                                break;
                            case 90:
                                isExchangeXY_ESEC = true;
                                Origin_Wafer_Eqp = OriginLocation.UpLeft;
                                break;
                            case 270:
                                isExchangeXY_ESEC = true;
                                Origin_Wafer_Eqp = OriginLocation.DownRight;
                                break;
                        }
                        break;
                    case CommonConst.Models.AD8312PLUS:
                        Origin_Strip_Eqp = OriginLocation.UpRight;
                        Origin_Wafer_Eqp = OriginLocation.UpLeft;
                        break;
                    case CommonConst.Models.HITACHI830P:
                        Origin_Strip_Eqp = OriginLocation.UpRight;
                        Origin_Wafer_Eqp = OriginLocation.Center;
                        break;
                }

                waferMapping = GenerateCoordinatesMapping(Origin_Wafer_Eqp, Origin_Wafer_Person, isExchangeXY_ESEC, yList_Wafer_Person, xList_Wafer_Person, yList_Wafer_Eqp, xList_Wafer_Eqp, false, Type.Wafer);
                stripMapping = GenerateCoordinatesMapping(Origin_Strip_Eqp, Origin_Strip_Person, false, yList_Strip_Person, xList_Strip_Person, yList_Strip_Eqp, xList_Strip_Eqp, true, Type.Strip);

                convertResult = true;
            }
            catch (Exception ex)
            {
                Msg = ex.Message;
                return false;
            }
            return convertResult;
        }

        #endregion

        #region smtDie元件追溯
        /***
        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        public int resolveXML()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(@"D:\\DB1.xml");
            #region 获取根节点
            //得到根节点node
            XmlElement root = doc.DocumentElement;
            XmlNode xn = root.SelectSingleNode("/MapData/SubstrateMaps");
            //得到根节点的所有子节点
            XmlNodeList xnl = xn.ChildNodes;

            //得到根节点的所有子节点
            foreach (XmlNode xNode in xnl)
            {

                string cellGrades = ""; //接收基板块状态集合
                string TransferList = ""; // 接收转移记录数据
                string waferId = ""; //晶圆编号
                int row = 0;//行
                int col = 0;//列

                //将节点转换为元素，便于得到节点的属性值
                XmlElement xe = (XmlElement)xNode;
                //得到SubstrateMap 节点的属性值

                //得到基板编号
                string stripId = xe.GetAttribute("SubstrateId").ToString();
                //得到芯片层级（LayOut）的值
                string layOut = xe.GetAttribute("LayoutSpecifier").ToString();

                //得到得到SubstrateMap节点的所有子节点（Overlay）
                XmlNodeList xnlOverLay = xe.ChildNodes;

                #region 解析CELL_GREADS数据
                //获取BinCodeMap节点
                XmlNode binCodeMap = xnlOverLay[0].ChildNodes[0];  //第一个Overlay节点
                //获取获取BinCodeMap节点的所有BinCode字节的
                XmlNodeList binCodeList = binCodeMap.ChildNodes;

                //计算基板行数
                row = binCodeList.Count;
     

                foreach (XmlNode xmlNode in binCodeList)
                {
                    //计算基板列数
                    col = xmlNode.InnerText.Length / 2;

                    cellGrades += string.Join(",", Enumerable.Range(0, xmlNode.InnerText.Length).Where(p => p % 2 == 0).Select(p => xmlNode.InnerText.Substring(p, 2))) + ',';
                }
                cellGrades = cellGrades.Substring(0, cellGrades.Length - 1);

                #endregion

                #region 解析TRANS_LIST字段
                //获取TransferMap节点
                XmlNode TransferMap = xnlOverLay[1].ChildNodes[0];  //第二个Overlay节点

                //将节点转换为元素，便于得到节点的属性:晶圆编号
                XmlElement xElment = (XmlElement)TransferMap;
                var a = TransferMap.Attributes("FromSubstrateId");
                waferId = xElment.GetAttribute("FromSubstrateId").ToString();
                //获取TransferMap节点的所有子节点
                XmlNodeList transferMapList = TransferMap.ChildNodes;

                foreach(XmlNode transfer in transferMapList)
                {
                    XmlElement ts = (XmlElement)transfer;
                    var TX = ts.GetAttribute("TX").ToString();
                    var TY = ts.GetAttribute("TY").ToString();
                    var FX = ts.GetAttribute("FX").ToString();
                    var FY = ts.GetAttribute("FY").ToString();
                    TransferList += TX + "," + TY + "," + FX + "," + FY + ";";
                }
                TransferList = TransferList.Substring(0, TransferList.Length - 1);
                #endregion

                #region 将解析好的数据保存到数据库中
                var stripWaferMap = new StripWaferMap();
                stripWaferMap.STRIP_ID = stripId;
                stripWaferMap.WAFER_ID= waferId;
                stripWaferMap.CELL_GRADES = cellGrades;
                stripWaferMap.LAYOUT = layOut;
                stripWaferMap.ROWS = row;
                stripWaferMap.COLUMNS = col;
                stripWaferMap.TRANSFER_LIST = TransferList;
                stripWaferMap.CURR_PASS = "1";
                stripWaferMap.TOTAL_PASS = "1";


                tnt.Insert<StripWaferMap>(stripWaferMap);
                #endregion

            }

            #endregion

            return 1;

        }
        ***/

        /// <summary>
        /// smtDie元件追溯页面的查询方法
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="material">物料</param>
        /// <param name="materialInfo">物料信息</param>
        /// <param name="page">当前页数</param>
        /// <param name="size"></param>
        /// <param name="isPage">是否分页 主要用于判断是查询操作还是导出操作，如果为true是查询事件，为false是导出事件</param>
        /// <returns></returns>
        public Dictionary<string, object> GetSmtDieTraceList(string stripId,string row,string column,string material, string materialInfo, int page, int size,bool isPage)
        {
            var dic = new Dictionary<string, object>
            {
                { "IsOk", false },
                { "list", null },
                { "total", 0 },
                { "Msg","" }
            };
            try
            {
                var traceabilityList = new List<DieTraceAbility>();

                //客户已配置好FTP服务器
                //获取FTP配置，PATH相关配置最后都要以/结尾    
                //数据库还未添加TX2I_SFTP  先写好
                Nebula.EAP.EC3I.WebApi.Models.FtpConfig sConfigList = tnt.Select<Models.FtpConfig>(("FTP_ID", "DIETRACE_SOURCE")).FirstOrDefault();
                if (sConfigList == null)
                {
                    return dic;
                }
                string IP = sConfigList.IP;
                string PORT = sConfigList.PORT;
                string PATH = sConfigList.PATH;
                string USER = sConfigList.USER_NAME;
                string PASSWORD = sConfigList.PASSWORD;

                var sftpHelper = new FluentFtpHelper(IP, int.Parse(PORT), USER, PASSWORD);
                sftpHelper.Connect();
                /*** string IocalPath = "D:\\EASTEMPFile";**/
                string IocalPath = "EASTEMPFile";

                if (sftpHelper.isConnected())
                {
                    //根据stripId获取FTP服务器上的文件路径
                    string directory = PATH + stripId.Substring(0, 3) + "/" + stripId.Substring(3, 4) + "/" + stripId.Split('-')[0];
                    List<string> fileList = sftpHelper.ListDirectory(directory).Where(a => a.Contains(stripId)).ToList();
                    if (fileList.Count > 0)
                    {
                        bool isExist = sftpHelper.DownloadFile(IocalPath, fileList[0]);//将文件下载到本地
                        if (isExist)
                        {
                            /*** string fullPath = IocalPath + "\\" + fileList[0].Split('/')[fileList[0].Split('/').Length - 1];**/
                            string fullPath = $"{IocalPath}/{fileList[0].Split('/')[^1]}"; //修复发布在207上的smtDie原件追溯页面查询报”Could not find file“的bug

                            var xml = new XmlDocument();
                            xml.Load(fullPath);
                            XmlElement root = xml.DocumentElement;
                            XmlNode StripInfo = root.SelectSingleNode("/root/StripInfo");
                            string stripID = ((XmlElement)StripInfo).GetAttribute("StripID");
                            XmlNode Tracelocations = root.SelectSingleNode("/root/DieList");
                            foreach (XmlNode node in Tracelocations.ChildNodes)
                            {
                                XmlElement DieId = (XmlElement)node;
                                string DieInfo = DieId.GetAttribute("DieID");
                                string RowIndex = DieId.GetAttribute("RowIndex");
                                string ColumnIndex = DieId.GetAttribute("ColumnIndex");
                                foreach (XmlNode child in node.ChildNodes)
                                {
                                    var UnitTra = new DieTraceAbility();
                                    var SubElement = (XmlElement)child;
                                    UnitTra.SN = stripID;
                                    UnitTra.LINE_NAME = SubElement.GetAttribute("Line_Name");
                                    UnitTra.UNIT_LOCATION = SubElement.GetAttribute("Unit_location");
                                    UnitTra.NODE = SubElement.GetAttribute("Node");
                                    UnitTra.COMPLETION_TIME = SubElement.GetAttribute("Completion_Time");
                                    UnitTra.ROW = RowIndex;
                                    UnitTra.COLUMN = ColumnIndex;
                                    UnitTra.GANTRY_ID = SubElement.GetAttribute("Gantry_ID");
                                    UnitTra.FEEDER_SEAT = SubElement.GetAttribute("Feeder_Seat");
                                    UnitTra.SUPPLY_OP = SubElement.GetAttribute("SUPPLY_OP");
                                    UnitTra.DP_NUMBER = SubElement.GetAttribute("DP_Number");
                                    UnitTra.NOZLE_TYPE = SubElement.GetAttribute("Nozzle_type");
                                    UnitTra.DIEID = DieInfo;
                                    //得到的顺序为物资编码-物资批号-物资规格-料号-有效期-供应商编码-数量
                                    string[] REEL_ID = SubElement.GetAttribute("Reel_ID").Split(';');
                                    if (REEL_ID.Length == 7)
                                    {
                                        UnitTra.MATER_CODE = REEL_ID[0];
                                        UnitTra.MATER_LOT = REEL_ID[1];
                                        UnitTra.MATER_SPEC = REEL_ID[2].Replace("@@", "±");
                                        UnitTra.MATER_PN = REEL_ID[3];
                                        UnitTra.MATER_VALIDITY = REEL_ID[4];
                                        UnitTra.SUPPLIER_CODING = REEL_ID[5];
                                        UnitTra.MATER_QTY = REEL_ID[6];
                                    }
                                    else
                                    {
                                        UnitTra.MATER_LOT = REEL_ID[0];
                                    }
                                    traceabilityList.Add(UnitTra);
                                }
                            }
                            if (!string.IsNullOrEmpty(column))
                            {
                                traceabilityList = traceabilityList.Where(a => a.COLUMN == column).ToList();
                            }
                            if (!string.IsNullOrEmpty(row))
                            {
                                traceabilityList = traceabilityList.Where(a => a.ROW == row).ToList();
                            }
                            if (!string.IsNullOrEmpty(material))
                            {
                                switch (material)
                                {
                                    case "批号":
                                        traceabilityList = traceabilityList.Where(a => a.MATER_LOT != null && a.MATER_LOT.Contains(materialInfo)).ToList();
                                        break;
                                    case "编码":
                                        traceabilityList = traceabilityList.Where(c => c.MATER_CODE != null && c.MATER_CODE.Contains(materialInfo)).ToList();
                                        break;
                                    case "料号":
                                        traceabilityList = traceabilityList.Where(a => a.MATER_PN != null && a.MATER_PN.Contains(materialInfo)).ToList();
                                        break;
                                    case "供应商编码":
                                        traceabilityList = traceabilityList.Where(a => a.SUPPLIER_CODING != null && a.SUPPLIER_CODING.Contains(materialInfo)).ToList();
                                        break;
                                }
                            }
                            if (traceabilityList.Count > 0)
                            {
                                dic["total"] = traceabilityList.Count;
                                if (isPage) 
                                {//进行分页
                                    traceabilityList = (traceabilityList.Skip((page - 1) * size)).Take(size).ToList();
                                }
                                dic["IsOk"] = true;
                                dic["list"] = traceabilityList;
                                dic["Msg"] = "查找成功";
                                File.Delete(fullPath);
                            }
                            else
                            {
                                dic["IsOk"] = false;
                                dic["Msg"] = "未查找到对应行列信息，请确认是否存在！";
                            }
                        }
                    }
                    else
                    {
                        dic["IsOk"] = false;
                        dic["Msg"] = "此追溯编号不存在，请重新输入！";
                    }
                }
                return dic;
            }
            catch(Exception ex)
            {
                dic["Msg"] = ex.Message;
                return dic;
            }
        }

        #endregion

        /// <summary>
        /// 设备wafer坐标原点位置
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="fnloc"></param>
        /// <param name="ffrot"></param>
        /// <param name="waferOrigin"></param>
        /// <param name="theRotationCount"></param>
        /// <param name="isEven"></param>
        /// <param name="isExchangeXY"></param>
        /// <returns></returns>
        private static void GetWaferMapInfo(string modelId, string fnloc, string ffrot, out OriginLocation waferOrigin, out int theRotationCount, out bool isEven, out bool isExchangeXY)
        {
            waferOrigin = OriginLocation.UpLeft;
            theRotationCount = 0;
            isEven = true;
            isExchangeXY = false;
            try
            {
                _ = int.TryParse(fnloc, out var _fnloc);
                _ = int.TryParse(ffrot, out var _ffrot);
                _fnloc = _fnloc + _ffrot >= 360 ? _fnloc + _ffrot - 360 : _fnloc + _ffrot;

                isEven = _fnloc % 180 == 0;
                theRotationCount = _fnloc / 90;

                switch (modelId)
                {
                    case CommonConst.Models.AD8312PLUS:
                    case CommonConst.Models.HANMI_A110:
                        waferOrigin = OriginLocation.UpLeft;
                        break;
                    case CommonConst.Models.HITACHI830P:
                        waferOrigin = OriginLocation.Center;
                        break;
                    case CommonConst.Models.ESEC2100:
                        switch (theRotationCount)
                        {
                            case 0:
                                isExchangeXY = false;
                                waferOrigin = OriginLocation.DownLeft;
                                break;
                            case 1:
                                isExchangeXY = true;
                                waferOrigin = OriginLocation.UpLeft;
                                break;
                            case 2:
                                waferOrigin = OriginLocation.UpRight;
                                isExchangeXY = false;
                                break;
                            case 3:
                                waferOrigin = OriginLocation.DownRight;
                                isExchangeXY = true;
                                break;
                        }
                        break;
                }
            }
            catch
            {
                // 8
            }
        }

        /// <summary>
        /// 设备strip坐标原点位置
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="stripOrigin"></param>
        private static void GetStripMapInfo(string modelId, out OriginLocation stripOrigin)
        {
            stripOrigin = OriginLocation.DownLeft;

            switch (modelId)
            {
                case CommonConst.Models.ESEC2100:
                    stripOrigin = OriginLocation.DownLeft;
                    break;
                case CommonConst.Models.AD8312PLUS:
                case CommonConst.Models.HITACHI830P:
                    stripOrigin = OriginLocation.UpRight;
                    break;
                case CommonConst.Models.HANMI_A110:
                    stripOrigin = OriginLocation.UpLeft;
                    break;
            }

        }

        #region StripMapDieIdSearch
        /// <summary>
        /// 根据StripID与Die所在基板上的位置，按照规则生成唯一Die编码
        /// DieNamingRule：（年码20年循环 + 周码）转16代码 + 批次代码 + 子批16进制代码 + 条号16进制代码 + 行号16进制代码 + 列号16进制代码；
        /// </summary>
        /// <param name="strip_id"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        /// <returns></returns>
        private static Collection<StripDieEntityV> DieIDTransfer(string strip_id, int rows, int columns, ref string result, ref string resultDetail)
        {
            string die_ID = string.Empty;
            var strip_die_list = new Collection<StripDieEntityV>();

            result = "N";
            try
            {
                if (strip_id.Length != 18 || (!strip_id[11].Equals('.')) || (!strip_id[15].Equals('-')))
                {
                    resultDetail = "Strip_ID formmat is error!";
                    return strip_die_list;
                }
                string lot_id = strip_id.Substring(0, 15);

                for (int i = 1; i <= rows; i++)
                {
                    for (int j = 1; j <= columns; j++)
                    {

                        int year_code = int.Parse(strip_id.Substring(3, 2));
                        string week_code = strip_id.Substring(5, 2);
                        /*** string lot_type = strip_id.Substring(7, 1);***/
                        string lot_code = strip_id.Substring(8, 3);
                        int sub_lot_code = int.Parse(strip_id.Substring(12, 3));
                        int strip_code = int.Parse(strip_id.Substring(16, 2));

                        //计算年码循环码
                        int Y = year_code % 20;
                        year_code = Y == 0 ? 20 : Y;

                        /*** Console.WriteLine("year_code = " + year_code + ":week_code = " + week_code + ":lot_code = " + lot_code + ":sub_lot_code = " + sub_lot_code + ":strip_code = " + strip_code + ":row = " + i + ":column = " + j);***/
                        die_ID = (Convert.ToString(int.Parse((year_code.ToString().PadLeft(2, '0') + week_code.ToString())), 16).PadLeft(3, '0') //（年码 + 周码）转16代码
                                                                                                                                                 //+ lot_type                                                                                           //类型码
                            + lot_code                                                                                           //批次码
                            + Convert.ToString(sub_lot_code, 16).PadLeft(2, '0')                                                 //子批16进制码
                            + Convert.ToString(strip_code, 16).PadLeft(2, '0')                                                   //条号16进制码
                            + Convert.ToString(i, 16).PadLeft(2, '0')                                                    //行数16进制码
                            + Convert.ToString(j, 16).PadLeft(2, '0')).ToUpper();                                     //列数16进制码
                        var entity = new StripDieEntityV
                        {
                            DIE_ID = die_ID,
                            LOT_ID = lot_id,
                            STRIP_ID = strip_id,
                            STRIP_X = i.ToString(),
                            STRIP_Y = j.ToString()
                        };
                        strip_die_list.Add(entity);

                    }
                }
                result = "Y";
                return strip_die_list;
            }
            catch (Exception e)
            {
                result = "N";
                resultDetail = e.Message;
                return strip_die_list;
            }
        }

        /// <summary>
        /// 根据StripID与Die所在基板上的位置，按照规则生成唯一Die编码
        /// DieNamingRule：（年码20年循环 + 周码）转16代码 + 批次代码 + 子批16进制代码 + 条号16进制代码 + 行号16进制代码 + 列号16进制代码；
        /// </summary>
        /// <param name="strip_id"></param>
        /// <param name="columns"></param>
        /// <param name="row_index"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        /// <returns></returns>
        private static Collection<StripDieEntityV> DieIDTransfer_row(string strip_id, int columns, int row_index, ref string result, ref string resultDetail)
        {
            string die_ID = string.Empty;
            var strip_die_list = new Collection<StripDieEntityV>();

            result = "N";
            try
            {
                if (strip_id.Length != 18 || (!strip_id[11].Equals('.')) || (!strip_id[15].Equals('-')))
                {
                    resultDetail = "Strip_ID formmat is error!";
                    return strip_die_list;
                }
                string lot_id = strip_id.Substring(0, 15);

                for (int j = 1; j <= columns; j++)
                {

                    int year_code = int.Parse(strip_id.Substring(3, 2));
                    string week_code = strip_id.Substring(5, 2);
                    /*** string lot_type = strip_id.Substring(7, 1);***/
                    string lot_code = strip_id.Substring(8, 3);
                    int sub_lot_code = int.Parse(strip_id.Substring(12, 3));
                    int strip_code = int.Parse(strip_id.Substring(16, 2));

                    //计算年码循环码
                    int Y = year_code % 20;
                    year_code = Y == 0 ? 20 : Y;

                    /*** Console.WriteLine("year_code = " + year_code + ":week_code = " + week_code + ":lot_code = " + lot_code + ":sub_lot_code = " + sub_lot_code + ":strip_code = " + strip_code + ":row = " + i + ":column = " + j);***/
                    die_ID = (Convert.ToString(int.Parse((year_code.ToString().PadLeft(2, '0') + week_code.ToString())), 16).PadLeft(3, '0') //（年码 + 周码）转16代码
                                                                                                                                             //+ lot_type                                                                                           //类型码
                        + lot_code                                                                                           //批次码
                        + Convert.ToString(sub_lot_code, 16).PadLeft(2, '0')                                                 //子批16进制码
                        + Convert.ToString(strip_code, 16).PadLeft(2, '0')                                                   //条号16进制码
                        + Convert.ToString(row_index, 16).PadLeft(2, '0')                                                    //行数16进制码
                        + Convert.ToString(j, 16).PadLeft(2, '0')).ToUpper();                                     //列数16进制码
                    var entity = new StripDieEntityV
                    {
                        DIE_ID = die_ID,
                        LOT_ID = lot_id,
                        STRIP_ID = strip_id,
                        STRIP_X = row_index.ToString(),
                        STRIP_Y = j.ToString()
                    };
                    strip_die_list.Add(entity);

                }
                result = "Y";
                return strip_die_list;
            }
            catch (Exception e)
            {
                result = "N";
                resultDetail = e.Message;
                return strip_die_list;
            }
        }

        /// <summary>
        /// 根据StripID与Die所在基板上的位置，按照规则生成唯一Die编码
        /// DieNamingRule：（年码20年循环 + 周码）转16代码 + 批次代码 + 子批16进制代码 + 条号16进制代码 + 行号16进制代码 + 列号16进制代码；
        /// </summary>
        /// <param name="strip_id"></param>
        /// <param name="rows"></param>
        /// <param name="column_index"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        /// <returns></returns>
        private static Collection<StripDieEntityV> DieIDTransfer_column(string strip_id, int rows, int column_index, ref string result, ref string resultDetail)
        {
            string die_ID = string.Empty;
            var strip_die_list = new Collection<StripDieEntityV>();

            result = "N";
            try
            {
                if (strip_id.Length != 18 || (!strip_id[11].Equals('.')) || (!strip_id[15].Equals('-')))
                {
                    resultDetail = "Strip_ID formmat is error!";
                    return strip_die_list;
                }
                string lot_id = strip_id.Substring(0, 15);

                for (int i = 1; i <= rows; i++)
                {

                    int year_code = int.Parse(strip_id.Substring(3, 2));
                    string week_code = strip_id.Substring(5, 2);
                    /*** string lot_type = strip_id.Substring(7, 1);***/
                    string lot_code = strip_id.Substring(8, 3);
                    int sub_lot_code = int.Parse(strip_id.Substring(12, 3));
                    int strip_code = int.Parse(strip_id.Substring(16, 2));

                    //计算年码循环码
                    int Y = year_code % 20;
                    year_code = Y == 0 ? 20 : Y;

                    /*** Console.WriteLine("year_code = " + year_code + ":week_code = " + week_code + ":lot_code = " + lot_code + ":sub_lot_code = " + sub_lot_code + ":strip_code = " + strip_code + ":row = " + i + ":column = " + j);***/
                    die_ID = (Convert.ToString(int.Parse((year_code.ToString().PadLeft(2, '0') + week_code.ToString())), 16).PadLeft(3, '0') //（年码 + 周码）转16代码
                                                                                                                                             //+ lot_type                                                                                           //类型码
                        + lot_code                                                                                           //批次码
                        + Convert.ToString(sub_lot_code, 16).PadLeft(2, '0')                                                 //子批16进制码
                        + Convert.ToString(strip_code, 16).PadLeft(2, '0')                                                   //条号16进制码
                        + Convert.ToString(i, 16).PadLeft(2, '0')                                                    //行数16进制码
                        + Convert.ToString(column_index, 16).PadLeft(2, '0')).ToUpper();                                     //列数16进制码
                    StripDieEntityV entity = new()
                    {
                        DIE_ID = die_ID,
                        LOT_ID = lot_id,
                        STRIP_ID = strip_id,
                        STRIP_X = i.ToString(),
                        STRIP_Y = column_index.ToString()
                    };
                    strip_die_list.Add(entity);

                }
                result = "Y";
                return strip_die_list;
            }
            catch (Exception e)
            {
                result = "N";
                resultDetail = e.Message;
                return strip_die_list;
            }
        }

        /// <summary>
        /// 根据StripID与Die所在基板上的位置，按照规则生成唯一Die编码
        /// DieNamingRule：（年码20年循环 + 周码）转16代码 + 批次代码 + 子批16进制代码 + 条号16进制代码 + 行号16进制代码 + 列号16进制代码；
        /// </summary>
        /// <param name="strip_id"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        /// <returns></returns>
        private static Collection<StripDieEntityV> DieIDTransfer_row_column(string strip_id, int rows, int columns, ref string result, ref string resultDetail)
        {
            var die_ID = string.Empty;
            var strip_die_list = new Collection<StripDieEntityV>();

            result = "N";
            try
            {
                if (strip_id.Length != 18 || (!strip_id[11].Equals('.')) || (!strip_id[15].Equals('-')))
                {
                    resultDetail = "Strip_ID formmat is error!";
                    return strip_die_list;
                }
                string lot_id = strip_id.Substring(0, 15);


                int year_code = int.Parse(strip_id.Substring(3, 2));
                string week_code = strip_id.Substring(5, 2);
                /*** string lot_type = strip_id.Substring(7, 1);***/
                string lot_code = strip_id.Substring(8, 3);
                int sub_lot_code = int.Parse(strip_id.Substring(12, 3));
                int strip_code = int.Parse(strip_id.Substring(16, 2));

                //计算年码循环码
                int Y = year_code % 20;
                year_code = Y == 0 ? 20 : Y;

                die_ID = (Convert.ToString(int.Parse((year_code.ToString().PadLeft(2, '0') + week_code.ToString())), 16).PadLeft(3, '0') //（年码 + 周码）转16代码
                                                                                                                                         //+ lot_type                                                                                           //类型码
                    + lot_code                                                                                           //批次码
                    + Convert.ToString(sub_lot_code, 16).PadLeft(2, '0')                                                 //子批16进制码
                    + Convert.ToString(strip_code, 16).PadLeft(2, '0')                                                   //条号16进制码
                    + Convert.ToString(rows, 16).PadLeft(2, '0')                                                    //行数16进制码
                    + Convert.ToString(columns, 16).PadLeft(2, '0')).ToUpper();                                     //列数16进制码
                var entity = new StripDieEntityV
                {
                    DIE_ID = die_ID,
                    LOT_ID = lot_id,
                    STRIP_ID = strip_id,
                    STRIP_X = rows.ToString(),
                    STRIP_Y = columns.ToString()
                };
                strip_die_list.Add(entity);

                result = "Y";
                return strip_die_list;
            }
            catch (Exception e)
            {
                result = "N";
                resultDetail = e.Message;
                return strip_die_list;
            }
        }
        #endregion

        #region Strip来料更新
        /// <summary>
        /// 更新strip数据
        /// </summary>
        /// <param name="param"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> UpdateStripByStripId(StripPageV param, string userId)
        {
            var dic = new Dictionary<string, object>
            {
               { "IsOk", false },
               { "Msg","" }
            };
            long dummyQty = param.CELL_GRADES.Split(',').Count(x => x == param.DUMMYCODE);
            long goodQty = param.CELL_GRADES.Split(',').Count(x => x == param.GOODCODE);
            long xOutQty = param.CELL_GRADES.Split(',').Count(x => x == CommonConst.DefectCode.X_OUT);
            long rejectQty= param.CELL_GRADES.Split(',').Length - dummyQty - goodQty - xOutQty;

            var th = new TransactionHelper();

            var stripMap = new StripHist
            {
                TIME_KEY = TimeUtil.GetNowDateTime_20(),
                STRIP_ID = param.STRIP_ID,
                DUMMY_QTY = dummyQty,
                GOOD_QTY = goodQty,
                X_OUT_QTY = xOutQty,
                REJECT_QTY = rejectQty,
                FILE_NAME = param.FILE_NAME.ToUpper(),
                EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
                EVENT_USER = userId,
                EVENT_NAME = CommonConst.EVENT_NAME.StripMerge
            };
            th.AddInsertTrans(stripMap);

            Strip strip = tnt.Select<Strip>(("STRIP_ID", param.STRIP_ID)).First();
            strip.TIME_KEY = TimeUtil.GetNowDateTime_20();
            strip.STRIP_ID = param.STRIP_ID;
            strip.DUMMY_QTY = dummyQty;
            strip.GOOD_QTY = goodQty;
            strip.X_OUT_QTY = xOutQty;
            strip.REJECT_QTY = rejectQty;
            strip.FILE_NAME = param.FILE_NAME.ToUpper();
            strip.EVENT_TIME = TimeUtil.GetNowDateTime_DateTime();
            strip.EVENT_USER = userId;
            strip.EVENT_NAME = CommonConst.EVENT_NAME.StripMerge;
            th.AddUpdateTrans(strip);

            var obj = new StripMapHist
            {
                TIME_KEY = TimeUtil.GetNowDateTime_20(),
                STRIP_ID = param.STRIP_ID,
                CELL_GRADES = param.CELL_GRADES,
                DUMMY_QTY = dummyQty,
                GOOD_QTY = goodQty,
                X_OUT_QTY = xOutQty,
                REJECT_QTY = rejectQty,
                FILE_NAME = param.FILE_NAME.ToUpper(),
                EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
                EVENT_USER = userId,
                EVENT_NAME = CommonConst.EVENT_NAME.StripMerge
            };

            th.AddInsertTrans(obj);

            StripMap data = tnt.Select<StripMap>(("STRIP_ID", param.STRIP_ID)).First();
            data.STRIP_ID = param.STRIP_ID;
            data.CELL_GRADES = param.CELL_GRADES;
            data.DUMMY_QTY = dummyQty;
            data.GOOD_QTY = goodQty;
            data.X_OUT_QTY = xOutQty;
            data.REJECT_QTY = rejectQty;    
            data.FILE_NAME = obj.FILE_NAME.ToUpper();
            data.EVENT_TIME = TimeUtil.GetNowDateTime_DateTime();
            data.EVENT_USER = userId;
            data.EVENT_NAME = CommonConst.EVENT_NAME.StripMerge;
            th.AddUpdateTrans(data);

           int result = th.RunTransaction();

            if (result != 0)
            {
                dic["IsOk"] = true;
            }
            return dic;
        }
        /// <summary>
        /// 根据基板编号获取基板图
        /// </summary>
        /// <param name="stripId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetStripMapByStripIdFormStripMap(string stripId)
        {
            var dic = new Dictionary<string, object>
            {
               { "IsOk", false },
               { "list","" },
               { "Msg","" }
            };
            List<StripMap> stripMap = GetWEBQueryData("GetStripMapByStripId", "V200_0001", ("STRIP_ID", stripId)).ToList<StripMap>();
            if (stripMap.Count > 0)
            {
                dic["list"] = stripMap;
                dic["IsOk"] = true;
            }
            
            return dic;
        }
        /// <summary>
        /// strip调机板数据更新或生成
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> CreateStripForTest(StripMap param)
        {
            var dic = new Dictionary<string, object>
            {
               { "IsOk", false },
               { "Msg","" }
            };
            param.EVENT_TIME= DateTime.Now;
            var entity = tnt.Select<StripMap>(("STRIP_ID", param.STRIP_ID));
            var th = new TransactionHelper();
            if(entity.Count == 0)
            {
                th.AddInsertTrans(param);
            }
            else
            {
                StripMap data = entity.First();
                data.STRIP_ID = param.STRIP_ID;
                data.STRIP_ID = param.STRIP_ID;
                data.CELL_GRADES=param.CELL_GRADES;
                data.CELL_STATES = param.CELL_STATES;
                data.EVENT_USER = param.EVENT_USER;
                data.EQP_ID = param.EQP_ID;
                data.ROWS = param.ROWS;
                data.COLUMNS = param.COLUMNS;
                data.BLOCK = param.BLOCK;
                data.EVENT_NAME= CommonConst.EVENT_NAME.StripCreate;
                data.EVENT_TIME = param.EVENT_TIME;
                th.AddUpdateTrans(data);
            }
           int result= th.RunTransaction();
            if (result > 0)
            {
                dic["IsOk"]=true;
            }
            return dic;
        }

        #endregion

        #region 来料修改
        /// <summary>
        /// StripMap来料修改页面保存功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string,object> UpdateStripMapByFileName(StripMap param)
        {
            Dictionary<string, object> dic = new()
            {
               { "IsOk", false },
               { "Msg","" }
            };
            try
            {
                var strip = _dataCenter.QueryDataTable("GetStripList","V200_0022",("FILE_NAME",param.STRIP_ID));
                if(strip.Rows.Count != 0)
                {
                    dic["Msg"] = "该来料已经生成基板，无法修改";
                }
                var helper = new TransactionHelper();
                var stripMap = tnt.Select<StripMap>(("STRIP_ID", param.STRIP_ID))?.FirstOrDefault();
                stripMap.STRIP_ID = param.STRIP_ID;
                stripMap.EQP_ID = param.EQP_ID;
                stripMap.CURR_PASS = param.CURR_PASS;
                stripMap.TOTAL_PASS = param.TOTAL_PASS;
                stripMap.CELL_GRADES = param.CELL_GRADES;
                stripMap.EVENT_USER = param.EVENT_USER;
                stripMap.EVENT_NAME = CommonConst.EVENT_NAME.StripModify;
                stripMap.EVENT_TIME = DateTime.Now;

                helper.AddUpdateTrans(stripMap);


                var stripMapHist = new StripMapHist
                {
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    STRIP_ID = param.STRIP_ID,
                    EQP_ID = param.EQP_ID,
                    ORIG_LOCATION = param.ORIG_LOCATION,
                    ROWS = param.ROWS,
                    COLUMNS = param.COLUMNS,
                    BLOCK = param.BLOCK,
                    CELL_STATES = param.CELL_GRADES,
                    CELL_GRADES = param.CELL_GRADES,
                    FILE_NAME = param.FILE_NAME,
                    EVENT_USER = param.EVENT_USER,
                    EVENT_NAME = param.EVENT_NAME,
                    EVENT_TIME = DateTime.Now,
                    CURR_PASS = param.CURR_PASS,
                    TOTAL_PASS = param.TOTAL_PASS
                };
                helper.AddInsertTrans(stripMapHist);

                
                if (helper.RunTransaction() > 0)
                {
                    dic["IsOk"] = true;
                    dic["Msg"] = "数据更新成功！";
                }
                return dic;
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        public class ModifyRecordsStripMapHist
        {
            /// <summary>
            /// StripMap信息
            /// </summary>
            public StripMap StripMap { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public ConcurrentDictionary<string, string> colormapping { get; set; }
        }
        /// <summary>
        /// 基板好品、坏品、来料等数据
        /// </summary>
        public class StripQueryStatisData
        {
            /// <summary>
            /// 坏好品总数
            /// </summary>
            public int totalGoodQty { get; set; }
            /// <summary>
            /// 坏品总数
            /// </summary>
            public int totalRejectQty { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public int totalNoDieQty { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public int totalXOutQty { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public int totalDummyQty { get; set; }
        }
    }

}
