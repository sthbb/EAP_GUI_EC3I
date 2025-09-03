using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Utilities; 
using TNT.Engine.Utilities;
using TNT.Engine;
using WebApiExtends.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 拒料代码(不同工步BIN颜色) 服务类
    /// </summary>
    public class RejectCodeColorSrv
    {
        private readonly AppSettings _settings;
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        public RejectCodeColorSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter)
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
        /// 获取拒料代码信息列表(不同工步BIN颜色)
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRejectCodeColorList(string modelId, [FromQuery] Pager pager = default)
        {
            var list = GetWEBQueryData("GetRejectCodeColorList", _dataCenter.GetDefaultVer(),
                                        ("MODEL_ID", modelId),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList();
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
        /// 保存/更新 拒料代码信息(不同工步BIN颜色)
        /// </summary>
        /// <param name="stripDefectCodeColor"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateDefectCodeColor(StripDefectCodeColor stripDefectCodeColor, string userId, ref string msg)
        {
            var _arrInfo = TntUtility.ModelToValueTuple(stripDefectCodeColor, true);
            StripDefectCodeColor entity = tnt.Select<StripDefectCodeColor>(
                                        ("GUID", stripDefectCodeColor.GUID),
                                        ("MODEL_ID", stripDefectCodeColor.MODEL_ID),
                                        ("DEFECTCODE", stripDefectCodeColor.DEFECTCODE),
                                        ("DEFECTCODE_DESC", stripDefectCodeColor.DEFECTCODE_DESC))?.FirstOrDefault();

            int result;
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>
                {                    
                    { "GUID", entity.GUID },
                    { "MODEL_ID", entity.MODEL_ID },
                    { "DEFECTCODE", entity.DEFECTCODE },
                    { "DEFECTCODE_DESC", entity.DEFECTCODE_DESC }
                };
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                var _dicUpdateInfo = TntUtility.ValueTupleToDictionary(_arrInfo);                
                _dicUpdateInfo.Remove("GUID");
                _dicUpdateInfo.Remove("MODEL_ID");
                _dicUpdateInfo.Remove("DEFECTCODE");
                _dicUpdateInfo.Remove("DEFECTCODE_DESC");

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "STRIP_DEFECTCODE_COLOR", _dicUpdateInfo, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                stripDefectCodeColor.GUID = Guid.NewGuid().ToString(); 
                _arrInfo = TntUtility.ModelToValueTuple(stripDefectCodeColor, true);
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "STRIP_DEFECTCODE_COLOR", _arrInfo);
                msg = result > 0 ? "Insert sucess" : "Insert fail";
            }
            return result > 0;
        }

        /// <summary>
        /// 删除 拒料代码信息(不同工步BIN颜色)
        /// </summary>
        /// <param name="stripDefectCodeColor"></param> 
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool DelRejectCodeColor(StripDefectCodeColor stripDefectCodeColor, ref string msg)
        {
            bool isDel = tnt.Del<StripDefectCodeColor>(stripDefectCodeColor);
            msg = isDel ? "Delete sucess" : "Delete fail";
            return isDel;
        }
    }
}
