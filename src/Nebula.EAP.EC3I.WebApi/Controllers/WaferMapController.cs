using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
/// <summary>
/// wafer相关api
/// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class WaferMapController : ControllerBase
    {
   
      
        private readonly WaferMapSrv _waferMapSrv;

        /// <summary>
        /// wafer相关配置和引用
        /// </summary>
        /// <param name="waferMapSrv"></param>
        public WaferMapController(WaferMapSrv waferMapSrv)
        {
            _waferMapSrv = waferMapSrv;
        }

        #region 原wafer页面
        #region WMMLotLinkWithWafer

        /// <summary>
        /// wafer清单查询
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "WMMLOTLINKWITHWAFER|1")]
        [HttpGet]
        public IActionResult QueryWaferMapLotLinkWafer(string lotId, int start, int pageSize)
        {
            return Ok(_waferMapSrv.QueryWaferMapLotLinkWafer(lotId, start, pageSize));
        }


        #endregion

        #region WMMWaferMapView
        /// <summary>
        /// 查询wafer相关信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPVIEW|1,WMMLOTLINKWITHWAFER|1,RECIPE_DOWNLOAD|1")]
        [HttpGet]
        public IActionResult QueryWaferMapWaferMapView(string waferId, string custId, int start, int pageSize)
        {
            return Ok(_waferMapSrv.QueryWaferMapWaferMapView(waferId, custId, start,pageSize));
        }

        #endregion

        #region WMMWaferMapDownload
        /// <summary>
        /// wafer远程下载页面查询
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult QueryWaferMapDownload(string lotId, int start, int pageSize)
        {
            return Ok(_waferMapSrv.QueryWaferMapDownload(lotId, start, pageSize));
        }
       /// <summary>
       /// wafer远程下载
       /// </summary>
       /// <param name="waferId"></param>
       /// <param name="eqpId"></param>
       /// <returns></returns>
        [HttpGet]
        public IActionResult DownloadWaferMapDownload(string waferId, string eqpId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "IsOk",false},
                { "Msg", "NotImplementedException"}
                //{ CommonConst.ResultKey.IsOk, false },
                //{ CommonConst.ResultKey.Msg, "下载失败" },
            };
            //string result = string.Empty
            //string resultDetail = string.Empty
            //_waferMapSrv.SendNormalMessage(eqpId, "WaferDownload", "", waferId, ref result, ref resultDetail)
            //dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result)
            //dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail
            //dic[CommonConst.ResultKey.IsOk] = true
            //dic[CommonConst.ResultKey.Msg] = "WaferMap下载成功"

            return Ok(dic);

        }


        #endregion

        #region WMMWaferMapHistory
       /// <summary>
       /// wafer历史记录查询
       /// </summary>
       /// <param name="waferId"></param>
       /// <param name="custId"></param>
       /// <param name="start"></param>
       /// <param name="pageSize"></param>
       /// <returns></returns>
        [Authorize(Roles = "WMMWAFERMAPHISTORY|1")]
        [HttpGet]
        public IActionResult QueryWaferMapHistory(string waferId, string custId, int start, int pageSize)
        {
            return Ok(_waferMapSrv.QueryWaferMapHistory(waferId, custId, start, pageSize));
        }

        #endregion
        #endregion

        #region BINCOLOR

        #region 查询
        /// <summary>
        /// 获取颜色定义相关信息
        /// </summary>
        /// <param name="roule_id"></param>
        /// <param name="bin_key"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1,WAFERMAPEDIT|1,WAFERMAPROTATE|1")]
        [HttpGet]
        public IActionResult GetAllBinColorInfo(string roule_id, string bin_key)
        {
            return Ok(_waferMapSrv.GetAllBinColorInfo( roule_id, bin_key));
        }
        /// <summary>
        /// 通过roulrid获取颜色定义
        /// </summary>
        /// <param name="roule_id"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1,WAFERMAPEDIT|1,WAFERMAPROTATE|1")]
        [HttpGet]
        public IActionResult GetBinColorbyroule_id(string roule_id)
        {
            return Ok(_waferMapSrv.GetBinColorbyroule_id(roule_id));
        }
        #endregion

        #region 添加
        /// <summary>
        /// 添加单个
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpPost]
        public ActionResult Insertbincolor(BinColor Model)
        {
            if (Model == null || string.IsNullOrEmpty(Model.ROULE_ID) || string.IsNullOrEmpty(Model.BIN_KEY))
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Insertbincolor(Model);
            switch (Result)
            {
                case 0:
                    return Ok(new { status = 204, msg = "插入失败" });
                case -1:
                    return Ok(new { status = 204, msg = $"已存在该颜色设置:{Model.ROULE_ID},{Model.BIN_KEY}" });
                default:
                    return Ok(new { status = 200, msg= "插入成功" });
            }
        }

        /// <summary>
        /// 添加多个
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpPost]
        public ActionResult Insertsbincolor(JArray ja)
        {
            if (ja == null)
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            List<BinColor> Models = JsonConvert.DeserializeObject<List<BinColor>>(ja.ToString());
            if (Models.Count < 1)
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Inserstbincolor(Models);

            return Result > 0 ? Ok(new { status = 200, msg = "插入成功"}) : Ok(new { status = 204, msg = "更新失败" });
        }
        #endregion

        #region 删除


        /// <summary>
        /// 单个删除
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpPost]
        public ActionResult Deletebincolor(BinColor Model)
        {
            if (Model == null || string.IsNullOrEmpty(Model.ROULE_ID) || string.IsNullOrEmpty(Model.BIN_KEY))
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Deletebincolor(Model);
            return Result > 0 ? Ok(new { status = 200 }) : Ok(new { status = 204, msg = "删除失败" });
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpPost]
        public ActionResult Deletesbincolor(BinColor Model)
        {
            if (Model == null || string.IsNullOrEmpty(Model.ROULE_ID))
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Deletesbincolor(Model);
            return Result > 0 ? Ok(new { status = 200 }) : Ok(new { status = 204, msg = "删除失败" });
        }

        #endregion

        #region 修改

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpPost]
        public ActionResult Updatebincolor(BinColor Model)
        {
            if (Model == null || string.IsNullOrEmpty(Model.ROULE_ID) || string.IsNullOrEmpty(Model.BIN_KEY))
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Updatebincolor(Model);
            return Result > 0 ? Ok(new { status = 200, msg="修改成功" }) : Ok(new { status = 204, msg = "更新失败" });
        }

        /// <summary>
        /// 批量修改
        /// </summary>
        /// <param name="ja"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpPost]
        public ActionResult Updatesbincolor(JArray ja)
        {
            if (ja == null)
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            List<BinColor> Models = JsonConvert.DeserializeObject<List<BinColor>>(ja.ToString());
            if (Models.Count < 1)
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Updatesbincolor(Models);
            return Result > 0 ? Ok(new { status = 200, msg = "修改成功" }) : Ok(new { status = 204, msg = "更新失败" });
        }

        #endregion

        #endregion

        #region wafer查询2
        #region 模糊查询
        /// <summary>
        /// 模糊查询wafer信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="version"></param>
        /// <param name="custId"></param>
        /// <param name="lotId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPSEARCH|1")]
        [HttpGet]
        public IActionResult GetWaferinfo(string waferId, string version, string custId, string lotId, int start, int pageSize)
        {
            return Ok(_waferMapSrv.GetWaferinfo(waferId, version, custId, lotId,start,pageSize));
        }

        #endregion

        #region 精准查询
        /// <summary>
        /// 精准取wafer信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="version"></param>
        /// <param name="custId"></param>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPSEARCH|1")]
        [HttpGet]
        public IActionResult GetOneWaferinfo(string waferId, string version, string custId, string lotId)
        {
            return Ok(_waferMapSrv.GetOneWaferinfo(waferId, version, custId, lotId));
        }

        #endregion


        #region   导入
        /// <summary>
        /// 通过文件导入wafer
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPSEARCH|1")]
        [HttpPost]
        public ActionResult Insert(WaferMap Model)
        {
            if (Model == null || string.IsNullOrEmpty(Model.WAFER_ID) || Model.VERSION == 0 || string.IsNullOrEmpty(Model.CUST_ID))
            {
                return Ok(new { status = 204, msg = "没有传入必要参数" });
            }
            int Result = _waferMapSrv.Insert(Model);
            switch (Result)
            {
                case 0:
                    return Ok(new { status = 204, msg = "插入失败" });
                case -1:
                    return Ok(new { status = 204, msg = $"已存在该WaferMap" });
                default:
                    return Ok(new { status = 200, msg = "插入成功" });
            }
        }

        #endregion

        #endregion

        #region wafer编辑2
        /// <summary>
        /// 保存编辑后的wafer信息
        /// </summary>
        /// <param name="WAFERMAP"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPEDIT|1")]
        [HttpPost]
        public ActionResult WaferMapWaferMapViewEdit(WaferMap WAFERMAP)
        {
            try
            {
                var result = _waferMapSrv.UpdateWaferMap(WAFERMAP);
                return Ok(result);
            }
            catch 
            {
                return Ok("数据保存失败");
            }
        }
        #endregion

        #region wafer预览2
        /// <summary>
        /// 获取最新的wafer信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPEDIT|1,WAFERMAPROTATE|1")]
        [HttpGet]
        public IActionResult GetWaferMapTopnew(string waferId, string custId)
        {
            
            return Ok(_waferMapSrv.GetWaferMapTopnew(waferId, custId));
        }
        #endregion

        #region  wafer合并

        #region  查询最新两个版本的wafer图
        /// <summary>
        /// 查询最新两个版本的wafer图
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPMERGE|1")]
        [HttpGet]
        public IActionResult GetWaferMapTopTwo(string waferId, string custId)
        {

            return Ok(_waferMapSrv.GetWaferMapTopTwo(waferId, custId));
        }
        #endregion

        #region 获取WaferMap 每个点信息
        /// <summary>
        /// 获取WaferMap 每个点信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="CUST_ID"></param>
        /// <param name="VERSION"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPMERGE|1")]
        [HttpGet]
        public ActionResult GetWaferMapPointInfo(string waferId, string CUST_ID, string VERSION)
        {
            if (string.IsNullOrEmpty(waferId) || string.IsNullOrEmpty(CUST_ID))
            {
                return Ok(new { Code = 204, Msg = "没有传必要参数" });
            }
             var replay = _waferMapSrv.GetWaferMapPointInfo(waferId, CUST_ID, VERSION);

            return Ok(replay);
        }
        #endregion
        #region 保存合并的wafer信息
        /// <summary>
        /// 保存合并的wafer信息
        /// </summary>
        /// <param name="wafermp"></param>
        /// <returns></returns>
        [Authorize(Roles = "WAFERMAPMERGE|1")]
        [HttpPost]
        public ActionResult SaveWAFERMAP(WebWaferMap wafermp)
        {

            try
            {
                var result = _waferMapSrv.SaveWaferMap(wafermp);
                return Ok(result);
            }
            catch 
            {
                return Ok("数据保存失败");
            }
        }
        #endregion
        #endregion

        #region E-MAP WI
        /// <summary>
        /// 获取EWI数据（无图）
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="facId"></param>
        /// <param name="venderId"></param>
        /// <param name="waferType"></param>
        /// <param name="dieType"></param>
        /// <param name="ewiState"></param>
        /// <param name="rowct"></param>
        /// <param name="colct"></param>
        /// <param name="fnloc"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "WMMEWIVIEW|1")]
        [HttpGet]
        public IActionResult GetWaferEwi(string eqpType, string facId, string venderId, string waferType, string dieType, string ewiState, int? rowct, int? colct, string fnloc, int start, int pageSize)
        {
            return Ok(_waferMapSrv.GetWaferEwi(eqpType, facId, venderId, waferType, dieType, ewiState, rowct, colct, fnloc, start, pageSize));
        }
        /// <summary>
        /// 获取ftp上对应EWI图片
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "WMMEWIVIEW|1")]
        [HttpPost]
        public IActionResult GetWaferEwiPic(WaferEwi param)
        {
            return Ok(_waferMapSrv.GetWaferEwiPic(param));
        }
        /// <summary>
        /// 创建E-MAP WI
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [Authorize(Roles = "WMMEWIVIEW|1")]
        [HttpPost]
        public IActionResult createEwi([FromForm] IFormCollection formData)
        {
            var param = new WaferEwiHist();
            param.FAC_ID = formData["FAC_ID"];
            param.EQP_TYPE = formData["EQP_TYPE"];
            param.VENDER_ID = formData["VENDER_ID"];
            param.WAFER_TYPE = formData["WAFER_TYPE"];
            param.EWI_STATE = formData["EWI_STATE"];
            param.DIE_TYPE = formData["DIE_TYPE"];
            param.FILE_ROT = formData["FILE_ROT"];
            param.FNLOC = formData["FNLOC"];
            param.ROWCT = int.Parse(formData["ROWCT"]);
            param.COLCT = int.Parse(formData["COLCT"]);
            param.REFP1_X = formData["REFP1_X"];
            param.REFP1_Y = formData["REFP1_Y"];
            param.REFP2_X = formData["REFP2_X"];
            param.REFP2_Y = formData["REFP2_Y"];
            param.REFP3_X = formData["REFP3_X"];
            param.REFP3_Y = formData["REFP3_Y"];
            param.REFP4_X = formData["REFP4_X"];
            param.REFP4_Y = formData["REFP4_Y"];
            param.REFP_INFO = formData["REFP_INFO"];
            param.FILE_NO = formData["FILE_NO"];
            param.FILE_VER = formData["FILE_VER"];
            param.REMARK = formData["REMARK"];
            var pbRealMapPicFile = formData.Files["pbRealMapPic"];
            if (pbRealMapPicFile != null)
            {
                param.pbRealMapPic = pbRealMapPicFile;
            }
            var pbRealRefpPicFile = formData.Files["pbRealRefpPic"];
            if (pbRealRefpPicFile != null)
            {
                param.pbRealRefpPic = pbRealRefpPicFile;
            }
            var pbMapPicFile = formData.Files["pbMapPic"];
            if (pbMapPicFile != null)
            {
                param.pbMapPic = pbMapPicFile;
            }
            var pbMapRefpPicFile = formData.Files["pbMapRefpPic"];
            if (pbMapRefpPicFile != null)
            {
                param.pbMapRefpPic = pbMapRefpPicFile;
            }

            return Ok(_waferMapSrv.CreateEwi(param));
        }
        /// <summary>
        /// 审核E-MAP
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "WMMEWIVIEW|1")]
        [HttpPost]
        public IActionResult approveEwi(WaferEwiHist param)
        {
            return Ok(_waferMapSrv.approveEwi(param));

        }
        /// <summary>
        /// 删除E-MAP WI
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "WMMEWIVIEW|1")]
        [HttpPost]
        public IActionResult deleteEwi(WaferEwi param)
        {
            return Ok(_waferMapSrv.deleteEwi(param));

        }
        #endregion
    }
}
