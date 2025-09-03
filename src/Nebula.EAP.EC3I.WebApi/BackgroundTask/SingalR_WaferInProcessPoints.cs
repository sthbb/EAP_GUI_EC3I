using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Base;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Quartz.Util;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 实时获取机台作业Wafer点坐标信息
    /// </summary>
    public class SingalR_WaferInProcessPoints : BackgroundService
    {
        private readonly Signal _signal;
        private readonly Basic _basic;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly WaferInProcessRealSrv _waferInProcessRealSrv;

        // 订阅到的所有Die坐标
        private readonly Dictionary<string, List<List<DiePoint>>> jsonObject = new Dictionary<string, List<List<DiePoint>>>();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="signal"></param>
        /// <param name="basic"></param>
        /// <param name="hubContext"></param>
        /// <param name="waferInProcessRealSrv"></param>
        public SingalR_WaferInProcessPoints(Signal signal, 
            Basic basic, 
            IHubContext<ChatHub> hubContext,
            [FromServices] WaferInProcessRealSrv waferInProcessRealSrv)
        {
            _signal = signal;
            _basic = basic;
            _hubContext = hubContext;
            _waferInProcessRealSrv = waferInProcessRealSrv;
        }

        /// <summary>
        /// 订阅Die坐标点数据变化
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Factory.StartNew(() =>
            {
                //订阅坐标信息
                _signal.SubEventTopic<WaferInProcessDiePoints>(TopicKey.Cmd_WaferInProcessDiePoints, async msg =>
                {
                    var res = _waferInProcessRealSrv.GetAllDiePointsInProcess(jsonObject, msg);
                    if (res.Item1)
                    {
                        var groupName = msg.EQP_ID;
                        List<string> sendList = _basic.GetClientIdSignalR<string>();
                        //需推送该组所有客户端
                        var groupToAllClient = sendList
                                            .Where(item => string.IsNullOrEmpty(item.Split(",")[1]))
                                            .Select(item => item.Split(",")[0])
                                            .ToHashSet();
                        //只推送该组指定客户端
                        var groupToTargetClient = sendList
                                            .Where(item => !string.IsNullOrEmpty(item.Split(",")[1]))
                                            .Select(item => item.Split(",")[0])
                                            .ToHashSet();
                        if (groupToAllClient.Contains(groupName))
                        {
                            if (_basic.RemoveClientIdSignalR($"{groupName},"))
                            {
                                await _hubContext.SendToGroupAsync(groupName, MethodName.WaferInProcessWithDiePoints, res.Item3);
                            }
                            else
                            {
                                await _hubContext.SendToGroupAsync(groupName, MethodName.WaferInProcessWithDiePoints, msg);
                            }
                        }
                        else if (groupToTargetClient.Contains(groupName))
                        {
                            //该组需推送历史点坐标的客户端集合
                            var clientList = sendList
                                                .Where(item => groupName.Equals(item.Split(",")[0]))
                                                .Select(item => item.Split(",")[1])
                                                .Where(item => !string.IsNullOrWhiteSpace(item))
                                                .ToHashSet();
                            for (int i = 0; i < clientList.Count; i++)
                            {
                                var clientId = clientList.ElementAt(i);
                                if (_basic.RemoveClientIdSignalR($"{groupName},{clientId}"))
                                {
                                    await _hubContext.SendToClientAsync(clientId, MethodName.WaferInProcessWithDiePoints, res.Item3);
                                    await _hubContext.SendToGroupExceptClientAsync(groupName, clientId, MethodName.WaferInProcessWithDiePoints, msg);
                                }
                                else
                                {
                                    await _hubContext.SendToGroupAsync(groupName, MethodName.WaferInProcessWithDiePoints, msg);
                                }
                            }
                        }
                        else
                        {
                            await _hubContext.SendToGroupAsync(groupName, MethodName.WaferInProcessWithDiePoints, msg);
                        }
                    }
                });
            });
        }
    }
}
