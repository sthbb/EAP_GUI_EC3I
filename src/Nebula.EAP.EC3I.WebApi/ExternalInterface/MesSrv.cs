using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.ExternalInterface.Client;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Threading.Tasks;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.ExternalInterface
{
    /// <summary>
    /// 
    /// </summary>
    public class MesSrv
    {
        private readonly Log _logger;
        private readonly MesClient _mesClient;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="mesClient"></param>
        public MesSrv( [FromServices] Log log,MesClient mesClient)
        {
            _logger = log;
            _mesClient = mesClient;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<string> Get()
        {
            string result = await _mesClient.Client.GetStringAsync("/");
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public async Task<string> GetTest(string modelId, string eqpId, string version)
        {
            string result = await _mesClient.Client.GetStringAsync("/api/Recipe/GetRecipeList?modelId=" + modelId + "&eqpId=" + eqpId + "&version=" + version);
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetOutPut()
        {
            var result = await _mesClient.Client.GetStringAsync("/api/dash-board/personal-output");
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetOutSummary()
        {
            var result = await _mesClient.Client.GetStringAsync("/api/dash-board/shipment-summary");
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="workStation">BackGrind,WaferSaw,DieBond,WireBond,Plating</param>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public async Task<string> EqpSetup(string eqpId, string workStation, string lotId)
        {
            string result = "";
            try
            {
                 result = await _mesClient.Client.GetStringAsync("/api/MesManager/GetRecipeList?eqpId=" + eqpId + "&workStation=" + workStation + "&lotId=" + lotId);
                _logger.AddInfo($"[HOST -> MES][{result}]", tag: eqpId, _logType: "MS", eventType: "SendToMES");
            }
            catch (Exception ex)
            {
                _logger.AddError($"[HOST -> MES][{ex}]", tag: eqpId, _logType: "MS", eventType: "SendToMES");
                return result;
            }
            return result;
        }


        #region 产量
        




        #endregion












    }
}
