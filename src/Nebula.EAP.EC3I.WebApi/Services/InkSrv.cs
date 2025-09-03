using Microsoft.AspNetCore.Mvc;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;
using TNT.Engine.Utilities;
using System.Linq;
using Ink.Option.Round;
using Ink;
using Ink.Option.Line;
using Nebula.EAP.EC3I.WebApi.Models._ViewInkEntities;
using Ink.Option.ContinuousLine;
using Ink.Option.Continuous;
using Ink.Option.RemoveEdge;
using Ink.Option.Grid;
using Ink.Option.Target;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TNT.Engine;
using Nebula.Next.Common.RedisCommon;
using static NPOI.HSSF.Util.HSSFColor;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using Nebula.EAP.Core.Common.Utilities;
using Microsoft.AspNetCore.Rewrite;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class InkSrv
    {
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCenter"></param>
        public InkSrv([FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
        }

        /// <summary>
        /// 封装函数 使用dataCenter查询SQL语句
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable GetWEBQueryData(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTable(queryId, ver, vtPar);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="waferId"></param>
        /// <param name="scanSearch"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferInfo(string lotId, string waferId)
        {
            var waferInfo = tnt.Select<WaferMap>(("LOT_ID", lotId), ("WAFER_ID", waferId)).FirstOrDefault();

            waferInfo.BIN_LIST = WaferMapUtil.FormatStrBinList(waferInfo.BIN_LIST);
            //获取INK数据的好品编码
            waferInfo.INK_GOODBC = WaferMapUtil.GetWaferInkGoodStr(waferInfo);
            //获取INK数据的空编码
            waferInfo.INK_NULBC = WaferMapUtil.GetWaferInkEmptyStr(waferInfo);

            waferInfo.INK_MARKBC = "M";
            //获取被ink后的Die的行列集合
            List<int[]> inkCodeArr = WaferMapUtil.GetInkCodeArr(waferInfo.COLCT, waferInfo.BIN_LIST?.ToString(), waferInfo.ORIGIN_BINLIST?.ToString());
            return new Dictionary<string, object>
 {
     { CommonConst.ResultKey.IsOk, true },
     { CommonConst.ResultKey.Msg, "查询成功" },
     { CommonConst.ResultKey.Dict, waferInfo },
     { "inkCodeArr", inkCodeArr }
 };

            /* Dictionary<string, object> dict = new Dictionary<string, object>
             {
                 { CommonConst.ResultKey.IsOk, true },
                 { CommonConst.ResultKey.Msg, "查询成功" },
                 { CommonConst.ResultKey.Dict, null },
                 { "inkCodeArr", null }
             };
             *//*      WaferMap waferInfo = GetWEBQueryData("GetWaferInfo", _dataCenter.GetDefaultVer(),
                                               ("LOT_ID", lotId),
                                               ("WAFER_ID", waferId),
                                               ("SCAN_SEARCH", scanSearch))?.ToList<WaferMap>()?.FirstOrDefault();*//*
             WaferMap waferInfo=
             if (null == waferInfo) {
                 dict[CommonConst.ResultKey.IsOk] = false;
                 dict[CommonConst.ResultKey.Msg] = "未查询到该Wafer信息！";
                 return dict;
             }
             //format bin code list
             waferInfo.BIN_LIST = WaferMapUtil.FormatStrBinList(waferInfo.BIN_LIST?.ToString());
             //获取INK数据的好品编码
             waferInfo.INK_GOODBC = WaferMapUtil.GetWaferInkGoodStr(waferInfo);
             //获取INK数据的空编码
             waferInfo.INK_NULBC = WaferMapUtil.GetWaferInkEmptyStr(waferInfo);
             //获取被ink后的Die的行列集合
             List<int[]> inkCodeArr = WaferMapUtil.GetInkCodeArr(waferInfo.COLCT, waferInfo.BIN_LIST?.ToString(), waferInfo.ORIGIN_BINLIST?.ToString());

             dict[CommonConst.ResultKey.Dict] = waferInfo;
             dict["inkCodeArr"] = inkCodeArr;
             return dict;*/
        }

        /// <summary>
        /// Ink 预览
        /// </summary>
        /// <param name="inkV"></param>
        /// <returns></returns>
        public Dictionary<string, object> InkPreview(InkV inkV)
        {
            var blankDieSetG = new HashSet<string>();
            var goodDieSetG = new HashSet<string>();
            var failDieSetG = new HashSet<string>();
            var markDieSetG = new HashSet<string>();

            WaferMap waferInfo = inkV.waferMap;
            foreach (InkRule inkRule in inkV.inkRuleList)
            {
                string[] binList = WaferMapUtil.FormatBinListToArray(waferInfo.BIN_LIST.ToString());
                var blankDieSet = inkRule.BLANK_DIE_SET.ToString().Split(",");
                blankDieSetG = blankDieSet.Concat(blankDieSetG).ToHashSet();
                var goodDieSet = inkRule.GOOD_DIE_SET.ToString().Split(",");
                goodDieSetG = goodDieSet.Concat(goodDieSetG).ToHashSet();
                var failDieSet = inkRule.FAIL_DIE_SET.ToString().Split(",");
                failDieSetG = failDieSet.Concat(failDieSetG).ToHashSet();
                var markDieSet = inkRule.MARK_DIE_SET.ToString().Split(",");
                markDieSetG = markDieSet.Concat(markDieSetG).ToHashSet();

                var inkCode = inkRule.INK_CODE.ToString();
                var inkBinList = inkRule.INK_BIN_LIST.ToString();
                List<JObject> inkBinPairArr = JsonConvert.DeserializeObject<List<JObject>>(inkBinList);
                var inkCodeList = inkBinPairArr.Select(v => v["Item2"].ToString()).Distinct().ToList();
                inkCodeList.Add(inkCode);

                foreach (var inkCodeStr in inkCodeList.Distinct())
                {
                    var targetDieSet = inkBinPairArr.Where(v => inkCodeStr.Equals(v["Item2"].ToString())).Select(v => v["Item1"].ToString()).ToArray();
                    var newBinList = inkWithTargetBin(waferInfo, inkRule, inkCode, binList, blankDieSet, goodDieSet, failDieSet, markDieSet, targetDieSet);
                    waferInfo.BIN_LIST = WaferMapUtil.FormatBinListToStr(newBinList);
                }
            }
            waferInfo.INK_NULBC = string.Join(",", blankDieSetG);
            waferInfo.INK_GOODBC = string.Join(",", goodDieSetG);
            waferInfo.INK_MARKBC = string.Join(",", markDieSetG);
            waferInfo.INK_FAILBC = string.Join(",", failDieSetG);
            List<int[]> inkCodeArr = WaferMapUtil.GetInkCodeArr(waferInfo.COLCT, waferInfo.BIN_LIST?.ToString(), waferInfo.ORIGIN_BINLIST?.ToString());
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "操作成功" },
                { CommonConst.ResultKey.Dict, waferInfo },
                { "inkCodeArr", inkCodeArr }
            };
        }

        /// <summary>
        /// 调用DLL处理wafer数据
        /// </summary>
        /// <param name="waferInfo"></param>
        /// <param name="inkRule"></param>
        /// <param name="binList"></param>
        /// <param name="inkCode"></param>
        /// <param name="blankDieSet"></param>
        /// <param name="goodDieSet"></param>
        /// <param name="failDieSet"></param>
        /// <param name="markDieSet"></param>
        /// <param name="targetDieSet"></param>
        /// <returns></returns>
        private static string[] inkWithTargetBin(WaferMap waferInfo, InkRule inkRule, string inkCode,
            string[] binList, string[] blankDieSet, string[] goodDieSet, string[] failDieSet, string[] markDieSet, string[] targetDieSet)
        {
            InkDie ink = new InkDie(binList,
                new HashSet<string>(blankDieSet),
                new HashSet<string>(goodDieSet),
                new HashSet<string>(markDieSet),
                new HashSet<string>(failDieSet), inkCode);

            switch (inkRule.INK_WAY)
            {
                case CommonConst.InkWay.AROUND:
                    RoundOption roundOption = new RoundOption(waferInfo.ROWCT, waferInfo.COLCT, RoundRule.Cross);
                    ink.RoundInk(roundOption);//围点式INK DIE（十字围点）
                    string[] binList2 = WaferMapUtil.FormatArrBinList(ink.InkData);
                    InkDie ink2 = new InkDie(binList2,
                        new HashSet<string>(blankDieSet),
                        new HashSet<string>(goodDieSet),
                        new HashSet<string>(markDieSet),
                        new HashSet<string>(failDieSet), inkCode);
                    RoundOption roundOption2 = new RoundOption(waferInfo.ROWCT, waferInfo.COLCT, RoundRule.Round);
                    ink2.RoundInk(roundOption2);//围点式INK DIE（全包围式围点）
                    ink.InkData = WaferMapUtil.FormatArrBinList(ink2.InkData);
                    break;
                case CommonConst.InkWay.LINE:
                    foreach (var targetDie in targetDieSet)
                    {
                        ink = referInkWayOfCustomBin(ink, waferInfo.ROWCT, waferInfo.COLCT, inkRule.INK_DIES, targetDie, 0, CommonConst.InkWay.LINE);
                    }
                    break;
                case CommonConst.InkWay.GRID:
                    GridOption gridOption = new GridOption(waferInfo.ROWCT, waferInfo.COLCT, CommUtilities.ToInt(inkRule.INK_TURNS));//10行10列3圈
                    ink.GridInk(gridOption);//九宫格式INK DIE
                    break;
                case CommonConst.InkWay.CUSTOM_BIN_ZERO:
                    foreach (var targetDie in targetDieSet)
                    {
                        ink = referInkWayOfCustomBin(ink, waferInfo.ROWCT, waferInfo.COLCT, 0, targetDie, CommUtilities.ToInt(inkRule.INK_TURNS), CommonConst.InkWay.CUSTOM_BIN_ZERO);
                    }
                    break;
                case CommonConst.InkWay.CUSTOM_BIN_TEN:
                    foreach (var targetDie in targetDieSet)
                    {
                        ink = referInkWayOfCustomBin(ink, waferInfo.ROWCT, waferInfo.COLCT, inkRule.INK_DIES, targetDie, CommUtilities.ToInt(inkRule.INK_TURNS), CommonConst.InkWay.CUSTOM_BIN_TEN);
                    }
                    break;
                case CommonConst.InkWay.CUSTOM_BIN_SUM:
                    ContinuousOption continuousOption = new ContinuousOption(waferInfo.ROWCT, waferInfo.COLCT, inkRule.INK_DIES, CommUtilities.ToInt(inkRule.INK_TURNS), new HashSet<string>(targetDieSet));//10行10列连续7颗3圈，target bin为5,6,7
                    ink.ContinuousInk(continuousOption);//连续式INK DIE 连续失效BIN/指定失效BIN3
                    break;
                case CommonConst.InkWay.CUSTOM_SUM:
                    ContinuousOption continuousOption2 = new ContinuousOption(waferInfo.ROWCT, waferInfo.COLCT, inkRule.INK_DIES, CommUtilities.ToInt(inkRule.INK_TURNS), new HashSet<string>(targetDieSet));//10行10列连续7颗3圈，target bin为5,6,7
                    ink.ContinuousInk(continuousOption2);//连续式INK DIE 连续失效BIN/指定失效BIN3
                    break;
                case CommonConst.InkWay.MARGIN:
                    RemoveEdgeOption removeEdgeOption = new RemoveEdgeOption(waferInfo.ROWCT, waferInfo.COLCT, CommUtilities.ToInt(inkRule.INK_TURNS));//10行10列1圈
                    ink.RemoveEdgeInk(removeEdgeOption);//去边INK DIE
                    break;
            }
            return ink.InkData;
        }

        /// <summary>
        /// 多次调用DLL方法，返回结果后再调用
        /// </summary>
        /// <param name="ink"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="lineCounts"></param>
        /// <param name="targetDie"></param>
        /// <param name="inkTurns"></param>
        /// <param name="inkWay"></param>
        /// <returns></returns>
        private static InkDie referInkWayOfCustomBin(InkDie ink, int rows, int columns, int lineCounts, string targetDie, int inkTurns, string inkWay)
        {
            switch (inkWay)
            {
                case CommonConst.InkWay.LINE:
                    LineOption lineOption = new LineOption(rows, columns, targetDie, lineCounts);//10行10列10颗
                    ink.LineInk(lineOption);//直线式INK DIE
                    break;
                case CommonConst.InkWay.CUSTOM_BIN_ZERO:
                    TargetOption targetOption = new TargetOption(rows, columns, targetDie, inkTurns);//10行10列1圈，target bin为5
                    ink.TargetInk(targetOption);//目标BIN INK DIE  指定失效BIN1                    
                    break;
                case CommonConst.InkWay.CUSTOM_BIN_TEN:
                    ContinuousLineOption continuousLineOption = new ContinuousLineOption(rows, columns, lineCounts, targetDie, inkTurns);//10行10列连续10个DIE2圈，target bin为5
                    ink.ContinuousLineInk(continuousLineOption);//连续直线式INK DIE   指定失效BIN2
                    break;
            }
            ink.InkData = WaferMapUtil.FormatArrBinList(ink.InkData);
            return ink;
        }

        /// <summary>
        /// Ink 保存
        /// </summary>
        /// <param name="waferMap"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool InkSave(WaferMap waferMap, string userId, ref string msg)
        {
            if (!tnt.IsExits(waferMap))
            {
                msg = "Information does not exist.";
                return false;
            }
            waferMap.EVENT_USER = userId;
            waferMap.EVENT_NAME = CommonConst.EVENT_NAME.Update;
            waferMap.EVENT_TIME = DateTime.Now;
            bool result = tnt.Update(waferMap);
            msg = result ? "Update sucess" : "Update fail";
            return result;
        }
        #region WaferMap查看
        public JsonMessage GetWaferMapData(string lotId, string waferId)
        {
            Dictionary<string, object> dicWhere = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(lotId)) dicWhere.Add("LOT_ID", lotId);
            if (!string.IsNullOrEmpty(waferId)) dicWhere.Add("WAFER_ID", waferId);
            dicWhere.Add("EVENT_NAME", "INKMAP");
            var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);
            List<WaferMap> list = tnt.Select<WaferMap>(_arrWhere).ToList<WaferMap>()?.OrderByDescending(o => o.EVENT_TIME).ToList();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！",
                total = list.Count,
                data = list
            };
        }
        #endregion
    }
}
