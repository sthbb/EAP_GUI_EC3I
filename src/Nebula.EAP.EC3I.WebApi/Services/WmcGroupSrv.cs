using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Utilities.PPCHelper;
using System.Data;
using System;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// WaferMap转换规则组 服务类
    /// </summary>
    public class WmcGroupSrv
    {  
        private readonly WebQueryCenter _dataCenter; 

        /// <summary>
        /// 构造函数
        /// </summary> 
        /// <param name="dataCenter"></param>  
        public WmcGroupSrv([FromServices] WebQueryCenter dataCenter)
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
    }
}
