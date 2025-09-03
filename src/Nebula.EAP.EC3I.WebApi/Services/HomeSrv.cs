using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System.Data;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services {

    /// <summary>
    /// 首页服务类
    /// </summary>
    public class HomeSrv {

        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="dataCenter"></param>
        public HomeSrv([FromServices] WebQueryCenter dataCenter) 
        {
            _dataCenter = dataCenter;
        }

        /// <summary>
        /// 获取设备数量
        /// </summary>
        /// <returns></returns>
        public DataTable GetEqpCount()
        {
            return _dataCenter.QueryDataTable("GetEqpCount", _dataCenter.GetDefaultVer());
        }
        /// <summary>
        /// 获取配方历史数量
        /// </summary>
        /// <returns></returns>
        public DataTable GetRcpHistCount() {

            return _dataCenter.QueryDataTable("GetRcpHistCount", _dataCenter.GetDefaultVer());
        }

        /// <summary>
        /// 获取配方参数规格数量
        /// </summary>
        /// <returns></returns>
        public DataTable GetRcpSpecCount() {

            return _dataCenter.QueryDataTable("GetRcpSpecCount", _dataCenter.GetDefaultVer());

        }

        /// <summary>
        /// 获取配方数量
        /// </summary>
        /// <returns></returns>
        public DataTable GetRcpCount() {

            return _dataCenter.QueryDataTable("GetRcpCount", _dataCenter.GetDefaultVer());

        }
    }
}
