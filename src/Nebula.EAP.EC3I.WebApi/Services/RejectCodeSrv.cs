using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Utilities;
using System.Collections.Generic;
using TNT.Engine.Utilities;
using TNT.Engine;
using WebApiExtends.Logging;
using Nebula.Next.Common.RedisCommon;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 拒料代码(悬浮显示原因) 服务类
    /// </summary>
    public class RejectCodeSrv
    {
        private readonly AppSettings _settings;
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        public RejectCodeSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter)
        {
            _settings = settings.Value; 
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
        /// 获取拒料代码信息列表
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eventName"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRejectCodeList(string modelId, string eventName, [FromQuery] Pager pager = default)
        {
            List<StripDefectCode> list = GetWEBQueryData("GetRejectCodeList", _dataCenter.GetDefaultVer(),
                                        ("MODEL_ID", modelId),
                                        ("EVENT_NAME", CommonConst.EVENT_NAME.StripModify),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<StripDefectCode>();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0);

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 保存/更新 拒料代码信息
        /// </summary>
        /// <param name="stripDefectCode"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateDefectCode(StripDefectCode stripDefectCode, string userId, ref string msg)
        {
            var _arrInfo = TntUtility.ModelToValueTuple(stripDefectCode, true);
            StripDefectCode entity = tnt.Select<StripDefectCode>(
                                        ("MODEL_ID", stripDefectCode.MODEL_ID),
                                        ("EVENT_NAME", stripDefectCode.EVENT_NAME),
                                        ("DEFECT_CODE", stripDefectCode.DEFECT_CODE))?.FirstOrDefault();

            int result;
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>
                {
                    { "MODEL_ID", entity.MODEL_ID },
                    { "EVENT_NAME", entity.EVENT_NAME },
                    { "DEFECT_CODE", entity.DEFECT_CODE }
                };
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                var _dicUpdateInfo = TntUtility.ValueTupleToDictionary(_arrInfo);
                _dicUpdateInfo.Remove("MODEL_ID");
                _dicUpdateInfo.Remove("EVENT_NAME");
                _dicUpdateInfo.Remove("DEFECT_CODE");
                _dicUpdateInfo.Remove("TOTAL");

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "STRIP_DEFECT_CODE", _dicUpdateInfo, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                stripDefectCode.GUID = Guid.NewGuid().ToString();
                stripDefectCode.TOTAL = null;
                _arrInfo = TntUtility.ModelToValueTuple(stripDefectCode, true); 
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "STRIP_DEFECT_CODE", _arrInfo);
                msg = result > 0 ? "Insert sucess" : "Insert fail";
            }
            return result > 0;
        }

        /// <summary>
        /// 删除 拒料代码信息
        /// </summary>
        /// <param name="stripDefectCode"></param> 
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool DelRejectCode(StripDefectCode stripDefectCode, ref string msg)
        {
            bool isDel = tnt.Del<StripDefectCode>(stripDefectCode);
            msg = isDel ? "Delete sucess" : "Delete fail";
            return isDel;
        }

    }
}
