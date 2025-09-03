using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 基板模块 相关接口
    /// </summary>
    //[Authorize]
    [ApiController]
    [Route("api/[controller]/[action]")]    
    [ApiExplorerSettings(GroupName = "STRIP")]
    public class StripMapController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly StripMapSrv _stripMapSrv;
        private readonly WebQueryCenter _dataCenter;
        /// <summary>
        /// stripMapController
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="stripMapSrv"></param>
        /// <param name="dataCenter"></param>
        public StripMapController(UserService userService, StripMapSrv stripMapSrv, WebQueryCenter dataCenter)
        {
            _userService = userService;
            _stripMapSrv = stripMapSrv;
            _dataCenter = dataCenter;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region StripMapSummary strip统计
        /// <summary>
        /// strip统计页面查询功能
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPSUMMARY|1")]
        [HttpGet]
        public IActionResult QueryStripMapSum(string lotId)
        {
            return Ok(_stripMapSrv.QueryStripMapSum(lotId));
        }
        /// <summary>
        /// 整批stripOut功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPSUMMARY|1")]
        [HttpPost]
        public IActionResult StripMapStripManualOut(StripPageV param)
        {
            return Ok(_stripMapSrv.StripMapStripManualOut(param));
        }
        /// <summary>
        /// 单条StripOut
        /// </summary>
        /// <param name="stripId"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPSUMMARY|1")]
        [HttpPost]
        public IActionResult SingleStripMapStripManualOut(string stripId)
        {
            return Ok(_stripMapSrv.SingleStripMapStripManualOut(stripId, _userService.GetUser()));
        }

        #endregion

        #region StripMapModifyRecords strip履历
        /// <summary>
        /// 查询设备工站
        /// </summary>
        /// <returns></returns>
        //[Authorize(Roles = "RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1,RECIPE_UPLOAD|1")]
        [HttpGet]
        public IActionResult GetEQPTypeList()
        {
            DataTable dt = _stripMapSrv.GetEQPTypeList();

            return Ok(dt);
        }
        /// <summary>
        /// 根据设备工站获取设备型号
        /// </summary>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        //[Authorize(Roles = "RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1,RECIPE_UPLOAD|1,RECIPE_APPROVE|1")]
        [HttpGet]
        public IActionResult GetEqpModelID(string eqpType)
        {
            DataTable dt = _stripMapSrv.GetEqpModelID(eqpType);

            return Ok(dt);
        }
        //[Authorize(Roles = "RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1,RECIPE_UPLOAD|1,RECIPE_APPROVE|1")]
        /// <summary>
        /// 根据设备型号和设备工站获取设备
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetEQPListByModel(string eqpType, string modelId)
        {
            DataTable dt = _stripMapSrv.GetEQPIDListByModel(eqpType, modelId);

            return Ok(dt);
        }
        /// <summary>
        /// 查询枚举表中对应的数据
        /// </summary>
        /// <param name="enumId"></param>
        /// <param name="defaultFlag"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPHIST|1")]
        [HttpGet]
        public IActionResult GetStripMapEnumDef(string enumId, string defaultFlag)
        {
            DataTable dt = _stripMapSrv.GetStripMapEnumDef(enumId, defaultFlag);

            return Ok(dt);
        }
        /// <summary>
        /// 获取自定义的代码的颜色
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetCustDefectCodeColors()
        {
            DataTable dt = _stripMapSrv.GetCustDefectCodeColors();

            return Ok(dt);
        }
        /// <summary>
        /// 根据查询条件查询基板的履历
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPHIST|1")]
        [HttpPost]
        public IActionResult QueryStripHistModifyRecords(StripPageV param)
        {
            return Ok(_stripMapSrv.QueryStripHistModifyRecords(param));
        }
        /// <summary>
        /// 根据批次号查询基板信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult QueryStripIDListByLot(StripPageV param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null},
                { "list", null }
            };
            try
            {
                DataTable dt = _stripMapSrv.GetWEBQueryData("GetStripList", "V200_0011", ("LOT_ID", param.LOT_ID));

                List<Strip> list = dt.AsEnumerable().Select(p => new Strip { STRIP_ID = p.Field<string>("STRIP_ID") }).ToList();
                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = list;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        /// <summary>
        /// 根据基板编号获取StripMap履历
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult QueryStripMapHistByStripID(StripV param)
        {
            return Ok(_stripMapSrv.QueryStripMapHistByStripID(param));
        }

        #endregion

        #region StripMapEditByLot
        /// <summary>
        /// strip批次修改页面 查询功能
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="iStart"></param>
        /// <param name="iLen"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPEDITBYLOT|1")]
        [HttpGet]
        public IActionResult QueryStripMapEditByLot(string lotId, int iStart, int iLen)
        {
            return Ok(_stripMapSrv.QueryStripMapEditByLot(lotId, iStart, iLen));
        }
        /// <summary>
        ///  strip批次修改页面 修改功能
        /// </summary>
        /// <param name="stripMap"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPEDITBYLOT|1")]
        [HttpPost]
        public IActionResult StripMapEditByLot(StripMapMdfV stripMap)
        {
            stripMap.MODEL_ID = tnt.Select<Eqp>(("EQP_ID", stripMap.EQP_ID))?.FirstOrDefault().MODEL_ID;
            return Ok(_stripMapSrv.StripMapEditByLot(stripMap, UserId));
        }



        #endregion

        #region StripMapLotMerget strip批次变更
        /// <summary>
        /// 批次变更页面 查询功能
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPLOTMERGE|1")]
        [HttpGet]
        public IActionResult QueryStripMapLotMerget(string lotId)
        {
            return Ok(_stripMapSrv.QueryStripMapLotMerget(lotId));
        }
        /// <summary>
        /// 单条变更
        /// </summary>
        /// <param name="fromLotId"></param>
        /// <param name="stripId"></param>
        /// <param name="toLotId"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPLOTMERGE|1")]
        [HttpGet]
        public IActionResult StripLotMerge(string fromLotId, string stripId, string toLotId)
        {
            Dictionary<string, object> dic;

            string time_key = TimeUtil.GetNowDateTime_20();
            string eventUser = UserId;
            string eventName = CommonConst.EVENT_NAME.StripLotMerge;
            DateTime eventTime = TimeUtil.GetNowDateTime_DateTime();

            int res = _stripMapSrv.StripLotMerge(time_key, fromLotId, stripId, toLotId, eventUser, eventName, eventTime);


            dic = new Dictionary<string, object>
                        {
                { CommonConst.ResultKey.IsOk, res > 0},
                { CommonConst.ResultKey.Msg, res > 0?"操作成功":"操作失败"}
                        };
            return Ok(dic);
        }
        /// <summary>
        ///  全部变更
        /// </summary>
        /// <param name="fromLotId"></param>
        /// <param name="toLotId"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPLOTMERGE|1")]
        [HttpGet]
        public IActionResult StripLotMergeAll(string fromLotId, string toLotId)
        {
            Dictionary<string, object> dic;

            string time_key = TimeUtil.GetNowDateTime_20();
            string eventUser = UserId;
            string eventName = CommonConst.EVENT_NAME.StripLotMerge;
            DateTime eventTime = TimeUtil.GetNowDateTime_DateTime();

            int res = _stripMapSrv.StripLotMergeAll(time_key, fromLotId, toLotId, eventUser, eventName, eventTime);


            dic = new Dictionary<string, object>
                        {
                { CommonConst.ResultKey.IsOk, res > 0},
                { CommonConst.ResultKey.Msg, res > 0?"操作成功":"操作失败"}

                        };
            return Ok(dic);
        }



        #endregion

        #region StripMapGenerate strip生成页面
        /// <summary>
        /// Strip生成页面 查询功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPGENERATE|1")]
        [HttpPost]
        public IActionResult QueryStripGenerate(StripPageV param)
        {
            return Ok(_stripMapSrv.QueryStripGenerate(param));
        }
        /// <summary>
        /// 根据基板编号获取stripmap信息
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="lotId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "EDITORIGINMAP|1,STRIPMAPGENERATE|1")]
        [HttpGet]
        public IActionResult GetStripMapByStripId(string stripId, string lotId, string eqpId)
        {
            return Ok(_stripMapSrv.GetStripMapByStripId(stripId, lotId, eqpId));
        }
        /// <summary>
        /// strip生成页面 根据基板编号获取StripMap信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPGENERATE|1")]
        [HttpPost]
        public IActionResult GetStripMapByStripIdGenerate(StripPageV param)
        {
            return Ok(_stripMapSrv.GetStripMapByStripIdGenerate(param));
        }
        /// <summary>
        /// 根据设备编号获取生成待料基板的编码
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="lotOrderLine"></param>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPGENERATE|1")]
        [HttpGet]
        public IActionResult GetGenerateCodeByEqpID(string eqpId, string lotOrderLine, string lotId)
        {
            return Ok(_stripMapSrv.GetGenerateCodeByEqpID(eqpId, lotOrderLine, lotId));
        }
        /// <summary>
        /// 生成待料的基板
        /// </summary>
        /// <param name="createStripModel"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPGENERATE|1")]
        [HttpPost]
        public IActionResult CreateStripGenerate(StripMapV createStripModel)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, ""}
            };

            Strip existItem = tnt.Select<Strip>(("STRIP_ID", createStripModel.STRIP_ID)).FirstOrDefault();
            if (null != existItem && !existItem.LOT_ID.Equals(createStripModel.LOT_ID)) {
                dic[CommonConst.ResultKey.Msg] = $"批次号{existItem.LOT_ID}中已存在编号为{createStripModel.STRIP_ID}的基板";
                dic[CommonConst.ResultKey.IsOk] = false;
                return Ok(dic);
            }
            StripMapBase.CreateStrip(new StripMap()
            {
                //TIME_KEY = TimeUtil.GetNowDateTime_20(),
                STRIP_ID = createStripModel.STRIP_ID.ToUpper().Trim(),
                EQP_ID = createStripModel.EQP_ID.ToUpper().Trim(),
                LOT_ID = createStripModel.LOT_ID.ToUpper().Trim(),
                CURR_PASS = createStripModel.CURR_PASS,
                TOTAL_PASS = createStripModel.TOTAL_PASS,
                CELL_GRADES = createStripModel.CELL_GRADES,//this.xStripDemo.SourceText,
                ROWS = createStripModel.ROWS,
                COLUMNS = createStripModel.COLUMNS,
                BLOCK = createStripModel.BLOCK,
                DUMMY_QTY = createStripModel.ROWS * createStripModel.COLUMNS * createStripModel.BLOCK,
                GOOD_QTY = 0,
                REJECT_QTY = 0,
                X_OUT_QTY = 0,
                EVENT_USER = UserId,
                EVENT_NAME = CommonConst.EVENT_NAME.StripCreate,
                EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
            }, TimeUtil.GetNowDateTime_20());

            var existStrip = _stripMapSrv.IsExistsWEBQueryData("IsExistsStrip", _dataCenter.GetDefaultVer(), ("STRIP_ID", createStripModel.STRIP_ID.ToUpper()));
            var existStripMap = _stripMapSrv.IsExistsWEBQueryData("IsExistsStripMap", _dataCenter.GetDefaultVer(), ("STRIP_ID", createStripModel.STRIP_ID.ToUpper()));
            if (existStrip && existStripMap)
            {
                dic[CommonConst.ResultKey.Msg] = "创建成功";
                dic[CommonConst.ResultKey.IsOk] = true;
            }
            else
            {
                dic[CommonConst.ResultKey.Msg] = "创建失败";
                dic[CommonConst.ResultKey.IsOk] = false;
            }

            return Ok(dic);
        }
        /// <summary>
        /// strip生成页面 批量生成功能
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPGENERATE|1")]
        [HttpPost]
        public IActionResult BatchGenerateStripMap(StripMapV createStripMapData)
        {
            try
            {
                var result = _stripMapSrv.BatchGenerateStripMap(createStripMapData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /*** 
        /// <summary>
        /// 完成MK文件生成并上传功能
        /// </summary>
        /// <param name="stripMapFileUpload"></param>
        /// <returns></returns>
       [Authorize(Roles = "STRIPMAPGENERATE|1")]
        [HttpPost]
        public IActionResult StripMapGenerateUpload(StripMapFileUpload stripMapFileUpload)
        {
            List<STRIP_MAP> listUploadStripMap = stripMapFileUpload.stripMap;
            var MKType = stripMapFileUpload.MKType;
            var res =_stripMapSrv.StripMapGenerateUpload(listUploadStripMap, MKType);
            return Ok(res);
        }***/
        /// <summary>
        /// 获取strip修改权限（目前在EC3I系统上没有使用）
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetEasStripModify()
        {
            #region 增加通过UserId获取GroupId  20201221
            // GetGroupIdByUserId
            string GroupId = _stripMapSrv.GetWEBQueryDataScalar("GetGroupIdByUserId", "0001X", ("USER_ID", UserId));
            #endregion

            return Ok(_stripMapSrv.Eas2DModifyToGood(GroupId, UserId));
        }


        #endregion

        #region smtDieTrace 元件追溯
        /// <summary>
        /// 查询追溯基板编号对应的smtDie元件信息
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="material"></param>
        /// <param name="materialInfo"></param>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        [Authorize(Roles = "SMTDIETRACE|1")]
        [HttpGet]
        public IActionResult GetSmtDieTraceList(string stripId, string row, string column, string material, string materialInfo, int page, int size)
        {
            try
            {
                var res = _stripMapSrv.GetSmtDieTraceList(stripId, row, column, material, materialInfo, page, size, true);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /***
        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult TEST123()
        {
            try
            {
                var res = _stripMapSrv.resolveXML();
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }***/
        /// <summary>
        /// 导出数据
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="material"></param>
        /// <param name="materialInfo"></param>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        [Authorize(Roles = "SMTDIETRACE|1")]
        [HttpGet]
        public IActionResult ExportSmtDieTraceList(string stripId, string row, string column, string material, string materialInfo, int page, int size)
        {
            try
            {
                //传入的最后一个变量是false时 导出所有符合条件的数据 不会进行分页操作
                var res = _stripMapSrv.GetSmtDieTraceList(stripId, row, column, material, materialInfo, page, size, false);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region StripMapEdit strip修改
        /// <summary>
        /// strip修改页面 查询成功（根据批次号或基板编号、来料编号查询）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPEDIT|1,MERGEORIGINFILE|1")]
        [HttpPost]
        public IActionResult QueryStripEdit(StripPageV param)
        {
            return Ok(_stripMapSrv.QueryStripEdit(param));
        }
        /// <summary>
        /// stripMap 修改页面 双击基板列表单元格触发事件
        /// 根据基板编号查询基板状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPEDIT|1,MERGEORIGINFILE|1,MERGESTRIPFILE|1,STRIPSUMMARY|1")]
        [HttpPost]
        public IActionResult QueryStripMapByStripId(StripPageV param)
        {
            return Ok(_stripMapSrv.QueryStripMapByStripId(param));
        }
        /// <summary>
        /// 更新拒料代码信息
        /// </summary>
        /// <param name="stripAlarmInfo"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPEDIT|1")]
        [HttpPost]
        [Obsolete("HandleManualAlarmList is deprecated, it is included in UpdateStripMapByStripId.")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Info Code Smell", "S1133:Deprecated code should be removed", Justification = "<挂起>")]
        public IActionResult HandleManualAlarmList(List<StripAlarmInfo> stripAlarmInfo)
        {
            return Ok(_stripMapSrv.HandleManualAlarmList(stripAlarmInfo));
        }

        /// <summary>
        /// strip修改页面  保存修改后的基板块状态
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPEDIT|1")]
        [HttpPost]
        public IActionResult UpdateStripMapByStripId([FromBody] JObject data)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg , null },
            };

            try
            {
                string msg = string.Empty;
                StripPageV stripPageV = data["stripPageV"].ToObject<StripPageV>();
                stripPageV.EVENT_USER = UserId;

                List<StripAlarmInfo> stripAlarmList = data["stripAlarmList"].ToObject<List<StripAlarmInfo>>();

                bool res = _stripMapSrv.UpdateStripMapByStripId(stripPageV, stripAlarmList, ref msg);
                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "修改成功" : "修改失败," + msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        #endregion

        #region strip追溯
        /// <summary>
        /// 根据基板编号获取基板块多Die信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetMultiDieInfo(StripPageV param)
        {
            return Ok(_stripMapSrv.GetMultiDieInfo(param));
        }
        /// <summary>
        /// strip追溯页面转移记录导出
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult ExportMultiDieTransferData(StripWaferMap param)
        {
            return Ok(_stripMapSrv.ExportMultiDieTransferData(param));
        }
        #endregion

        #region StripMapDelete strip删除
        /// <summary>
        /// 查询未删除的基板信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPDELETE|1")]
        [HttpPost]
        public IActionResult QueryStripMapDelete(StripPageV param)
        {
            return Ok(_stripMapSrv.QueryStripMapDelete(param));
        }
        /// <summary>
        /// 查询已删除的基板信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPDELETE|1")]
        [HttpPost]
        public IActionResult QueryStripMapDeleteY(StripPageV param)
        {
            return Ok(_stripMapSrv.QueryStripMapDeleteY(param));
        }
        /// <summary>
        /// 将基板从当前批次中删除（单条删除）
        /// </summary>
        /// <param name="stripMap"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPDELETE|1")]
        [HttpPost]
        public IActionResult DeleteStripMap(StripMap stripMap)
        {
            return Ok(_stripMapSrv.DeleteStripMap(stripMap));
        }
        /// <summary>
        /// 将被删除的基板还原到当前批次（单条还原）
        /// </summary>
        /// <param name="strip"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPDELETE|1")]
        [HttpPost]
        public IActionResult RestoreStripMap(Strip strip)
        {
            return Ok(_stripMapSrv.RestoreStripMap(strip, UserId));
        }
        /// <summary>
        /// 多选删除
        /// </summary>
        /// <param name="stripMapList"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPDELETE|1")]
        [HttpPost]
        public IActionResult MultipleDeleteStrip(List<StripMap> stripMapList)
        {
            return Ok(_stripMapSrv.MultipleDeleteStrip(stripMapList, UserId));
        }
        /// <summary>
        /// 多选还原
        /// </summary>
        /// <param name="stripMapList"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPMAPDELETE|1")]
        [HttpPost]
        public IActionResult MultipleRestoreStrip(List<Strip> stripMapList)
        {
            return Ok(_stripMapSrv.MultipleRestoreStrip(stripMapList, UserId));
        }
        #endregion

        #region StripMapTransferList strip转移记录
        /// <summary>
        /// strip追溯页面查询功能（根据批次编号、晶圆刻号、基板编号）查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "TRACELIST|1")]
        [HttpPost]
        public IActionResult QueryStripWaferListTrace(StripWaferMap param)
        {
            return Ok(_stripMapSrv.QueryStripWaferListTrace(param));
        }
        /// <summary>
        /// 查询wafer的详细信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "TRACELIST|1")]
        [HttpPost]
        public IActionResult GetWaferBinList(StripWaferMap param)
        {
            return Ok(_stripMapSrv.GetWaferBinList(param));
        }
        /// <summary>
        /// 根据基板编号追溯该基板的StripMap信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "TRACELIST|1")]
        [HttpPost]
        public IActionResult QueryStripMapByStripIdTrace(StripV param)
        {
            return Ok(_stripMapSrv.QueryStripMapByStripIdTrace(param));
        }
        /// <summary>
        /// 预览功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "TRACELIST|1")]
        [HttpPost]
        public IActionResult HandleStripWaferOffSet(StripWaferMapOffset param)
        {
            return Ok(_stripMapSrv.HandleStripWaferOffSet(param));
        }
        /// <summary>
        /// 转移记录导出功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "TRACELIST|1")]
        [HttpPost]
        public IActionResult ExportStripTranserData(ExpoerStripTraceData param)
        {
            try
            {
                return Ok(_stripMapSrv.ExportStripTranserData(param.StripDataList, param.WaferImgToPersonLocation, param.WaferImgToEqpLocation, param.WaferBinPointList));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        #endregion

        #region StripMapTraceList strip追溯

        #endregion



        #region StripMapOriginal
        /// <summary>
        /// strip来料查询页面 查询功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPORIGINAL|1")]
        [HttpPost]
        public IActionResult QueryStripHistListOriginal(StripPageV param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null }
            };
            /***
             *             GetStripMappingHistList
            List<STRIP_MAP> colConfig = new List<STRIP_MAP>();
            colConfig = _stripMapSrv.GetWEBQueryData("GetStripMappingHistList", "0003X",
                ("STRIP_ID", param.STRIP_ID),
                ("EVENT_TIME_START", param.EVENT_TIME_START),
                ("EVENT_TIME_END", param.EVENT_TIME_END),
                ("CURR_PAGE", param.CURR_PAGE),
                ("PAGE_SIZE", param.PAGE_SIZE)).ToList<STRIP_MAP>();
             * **/


            var colConfig = _stripMapSrv.GetWEBQueryData("GetStripMappingHistList", "V200_0001",
               ("STRIP_ID", param.STRIP_ID),
               ("EVENT_TIME_START", param.EVENT_TIME_START),
               ("EVENT_TIME_END", param.EVENT_TIME_END)).ToList<StripMap>();
            // 后台假分页
            List<StripMap> colConfigPage = colConfig.OrderByDescending(o => o.EVENT_TIME).Skip(param.START).Take(param.PAGE_SIZE).ToList();

            dic["recordsTotal"] = colConfig.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;

            return Ok(dic);
        }
        #endregion

        #region StripMapUploadFailHist strip上传失败履历
        /// <summary>
        ///根据查询条件查询strip上传失败记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPUPLOADFAIL|1")]
        [HttpPost]
        public IActionResult QueryStripMapUploadFailHist(StripPageV param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null }
            };

            // GetAbnormalRecordList
            var colConfig = _stripMapSrv.GetWEBQueryData("GetAbnormalRecordList", "V200_0005"
                , ("LOT_ID", param.LOT_ID)
                , ("EVENT_TIME_START", param.EVENT_TIME_START)
                , ("EVENT_TIME_END", param.EVENT_TIME_END)
                ).ToList<EqpAbnormalHistV>();

            // 后台假分页
            List<EqpAbnormalHistV> colConfigPage = colConfig.OrderByDescending(o => o.EVENT_TIME).Skip(param.START).Take(param.PAGE_SIZE).ToList();

            dic["recordsTotal"] = colConfig.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;

            return Ok(dic);
        }
        #endregion

        #region StripMapDieTrace Strip单颗追溯 
        /// <summary>
        /// 获取客户代码
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "STRIPDIETRACE|1")]
        [HttpGet]
        public IActionResult GetWaferMapCustID()
        {
            // GetWaferMapCustID
            DataTable dt = _stripMapSrv.GetWEBQueryData("GetWaferMapCustID", _dataCenter.GetDefaultVer());

            return Ok(dt);
        }
        /// <summary>
        /// strip单颗追溯页面 查询功能
        /// </summary>
        /// <param name="dieId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPDIETRACE|1")]
        [HttpGet]
        public IActionResult QueryStripMapDieTrace(string dieId, string custId, int start, int pageSize)
        {
            return Ok(_stripMapSrv.QueryStripMapDieTrace(dieId, custId, start, pageSize));
        }
        /// <summary>
        /// strip单颗追溯页面的导出功能
        /// </summary>
        /// <param name="dieId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPDIETRACE|1")]
        [HttpGet]
        public IActionResult ExportStripMapDieTrace(string dieId, string custId, int start, int pageSize)
        {
            return Ok(_stripMapSrv.ExportStripMapDieTrace(dieId, custId, start, pageSize));
        }

        #endregion

        #region StripMapDieIdSearch strip追溯码查询
        /// <summary>
        /// strip追溯码查询页面 查询功能
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "STRIPDIEID|1")]
        [HttpGet]
        public IActionResult QueryStripMapDieIdSearch(string stripId, string rows, string columns, int start, int pageSize)
        {
            return Ok(_stripMapSrv.QueryStripMapDieIdSearch(stripId, rows, columns, start, pageSize));
        }
        /// <summary>
        /// strip追溯码查询页面 数据导出功能(未使用)
        /// </summary>
        /// <param name="stripId"></param>
        /// <param name="rows"></param>
        /// <param name="columns"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult ExportStripMapDieIdSearch(string stripId, string rows, string columns, int start, int pageSize)
        {
            return Ok(_stripMapSrv.ExportStripMapDieIdSearch(stripId, rows, columns, start, pageSize));
        }

        #endregion

        #region Strip来料更新
        /// <summary>
        ///更新来料数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "MERGEORIGINFILE|1")]
        [HttpPost]
        public IActionResult UpdateStripByStripId(StripPageV param)
        {
            return Ok(_stripMapSrv.UpdateStripByStripId(param, UserId));
        }



        #endregion

        #region strip调机板修改
        /// <summary>
        /// 获取strip数据BystripId
        /// </summary>
        /// <param name="stripId"></param>
        /// <returns></returns>
        [Authorize(Roles = "MERGESTRIPFILE|1,GENERATESETUPMAP|1")]
        [HttpGet]
        public IActionResult GetStripMapByStripIdFormStripMap(string stripId)
        {
            return Ok(_stripMapSrv.GetStripMapByStripIdFormStripMap(stripId));
        }
        /// <summary>
        /// 更新或创建调机板数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "GENERATESETUPMAP|1")]
        [HttpPost]
        public IActionResult CreateStripForTest(StripMap param)
        {
            return Ok(_stripMapSrv.CreateStripForTest(param));
        }


        #endregion


        #region 来料修改
        /// <summary>
        /// StripMap来料修改页面保存功能
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "EDITORIGINMAP|1")]
        [HttpPost]
        public IActionResult UpdateStripMapByFileName(StripMap param)
        {
            return Ok(_stripMapSrv.UpdateStripMapByFileName(param));
        }
        #endregion
    }
}
