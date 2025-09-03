using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models.EESEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Base;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.WebQuery.Model;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    ///  本服务如用于EES前端，且EES未使用新版本EAP,则需启动此定时任务，将EES_QUERY 内容加载至redis
    /// 【新版的EAP会将所关联系统的所有WEB_QUERY集中起来(EES_QUERY内容也放入至WEB_QUERY中），redis初始化时一次性加载，以后在redis中直接编辑SQL，不再存入WEB_QUERY】
    /// </summary>
    public class EESQueryToRedis : BaseServiceConfig
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        public EESQueryToRedis([FromServices] IServiceProvider service) : base(service)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _log.AddDebug("Load Redis EesQuery Starting");
                //延迟启动,减少服务器压力 
                await Task.Delay(2 * 1000, stoppingToken);
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        /***
                         sysName 要与启动类Program 中的配置名称一致：
                         WebQueryCenter center = host.Services.GetService<WebQueryCenter>();
                        center.SetWebQuerySysName("EES");*/
                        var sysName = "EC3I";
                        InitWebQuery(sysName);
                        await Task.Delay(60 * 1000, stoppingToken);
                    }
                    catch(Exception ex)
                    {
                        _log.AddError($"Load Redis EesQuery Error:{ex}");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.AddError($"Load Redis EesQuery Error:{ex}");
            }
        }

        /// <summary>
        ///  初始化 EesQuery 至 Redis
        /// </summary>
        public void InitWebQuery(string sysName)
        {
            var webQueryList = tnt.Select<WEB_QUERY>();
            webQueryList?.Where(item => !string.IsNullOrEmpty(item.SQL_TYPE.ToString()))?.ToList().ForEach(query =>
            {
                WEB_QUERY wb = new WEB_QUERY();
                wb.QUERY_ID = query.QUERY_ID;
                wb.VERSION = query.VERSION;
                wb.QUERY_STR = query.QUERY_STR;
                wb.QUERY_DESC = query.QUERY_DESC;
                wb.SQL_TYPE = query.SQL_TYPE;
                /***wb.REMARK = query.CONN_STR;*/
                wb.SYS_NAME = sysName;
                _basic.SetCacheWEBQueryStr($"{wb.QUERY_ID}_{wb.VERSION}_{wb.SQL_TYPE}_{wb.SYS_NAME}", JsonConvert.SerializeObject(wb));
            });
        }

    }
}
