using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using NPOI.SS.Formula.Functions;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// Wb报警服务类
    /// </summary>
    public class WbAlarmSrv
    {
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="dataCenter"></param>
        public WbAlarmSrv([FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
        }

        /// <summary>
        /// 获取We查询数据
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
        /// 查询 WB报警列表
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWbAlarmList(string eqpType, string modelId, string eqpId, string facId,
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            //表格列
            DataTable dt = new();
            dt.Columns.Add(new DataColumn("TOTAL", typeof(int)));
            dt.Columns.Add(new DataColumn("EQP_TYPE", typeof(string)));
            dt.Columns.Add(new DataColumn("MODEL_ID", typeof(string)));
            dt.Columns.Add(new DataColumn("FAC_ID", typeof(string)));
            dt.Columns.Add(new DataColumn("EQP_ID", typeof(string)));
            dt.Columns.Add(new DataColumn("EVENT_TIME", typeof(DateTime)));
            List<EqpWbPara> wbParaList = tnt.Select<EqpWbPara>(("MODEL_ID", modelId)).Select(o => {
                dt.Columns.Add(new DataColumn(o.PARA_NAME, typeof(string)));
                return o;
            }).ToList();

            //表格数据
            var wbAlarmList = GetWEBQueryData("GetWbAlarmList", _dataCenter.GetDefaultVer(),
                                        ("EQP_TYPE", eqpType),
                                        ("MODEL_ID", modelId),
                                        ("EQP_ID", eqpId),
                                        ("FAC_ID", facId),
                                        ("EVENT_TIME_START", startTime),
                                        ("EVENT_TIME_END", endTime),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList();
            //数据整合
            foreach (var pm in wbAlarmList) { 
                //固定列赋值
                DataRow dr = dt.NewRow();
                dr["TOTAL"] = pm.TOTAL;
                dr["EQP_TYPE"] = pm.EQP_TYPE;
                dr["MODEL_ID"] = pm.MODEL_ID;
                dr["FAC_ID"] = pm.FAC_ID;
                dr["EQP_ID"] = pm.EQP_ID;
                dr["EVENT_TIME"] = pm.EVENT_TIME;
                //动态列赋值
                wbParaList.FindAll(p => p.PARA_ID.Equals(pm.PARA_ID) && p.PARA_TYPE.Equals(pm.PARA_TYPE))
                .ForEach(ppm => {
                    dr[ppm.PARA_NAME] = pm.PARA_VALUE;
                });
                dt.Rows.Add(dr);
            }                             
                                        
            int total = wbAlarmList.Any()? (int)dt.Rows[0]["TOTAL"] : 0; 

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, dt },
            };
        }

        /// <summary>
        /// 查询 WB报警动态显示列
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWbAlarmColumns(string eqpType, string modelId, string eqpId, string facId)
        {
            List<EqpWbPara> list = tnt.Select<EqpWbPara>();
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.RecordsTotal, list.Count},
                { CommonConst.ResultKey.List, list },
            };
        }

    }
}
