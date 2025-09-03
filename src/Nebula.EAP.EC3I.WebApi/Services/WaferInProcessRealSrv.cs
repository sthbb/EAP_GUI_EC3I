using Microsoft.AspNetCore.SignalR;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System.Linq;
using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats;
using System.Threading;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 真实机台正在作业Wafer 服务类
    /// </summary>
    public class WaferInProcessRealSrv
    {
        private readonly Basic _basic; 

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="basic"></param>
        public WaferInProcessRealSrv(Basic basic)
        {
            _basic = basic;
        }

        /// <summary>
        /// 处理订阅到的点坐标
        /// </summary>
        /// <param name="dict">处理过的点坐标</param>
        /// <param name="msg">订阅到的点坐标</param>
        /// <returns></returns>
        public (bool, string, WaferInProcessDiePoints) GetAllDiePointsInProcess(
            Dictionary<string, List<List<DiePoint>>> dict, WaferInProcessDiePoints msg)
        {
            var eqpId = msg.EQP_ID;
            if (string.IsNullOrEmpty(eqpId)) return (false, "作业Wafer的机台不能为空!", null);

            //当前设备点坐标信息
            var changeWafer = false;
            WaferInProcessDiePoints res = new WaferInProcessDiePoints
            {
                EQP_ID = eqpId,
                moveToPoint = msg.moveToPoint,
                pickUpPoint = msg.pickUpPoint
            };

            // 保证可以有多个线程同时访问不同的 eqpId 对应的数据，但是在同一时间只有一个线程访问同一个 eqpId 对应的数据
            if (dict.ContainsKey(eqpId))
            {
                Monitor.Enter(dict[eqpId]);
            }
            else {
                dict.Add(eqpId, new List<List<DiePoint>>());
                Monitor.Enter(dict[eqpId]);
            }

            try {             
                //将订阅到的点坐标添加到历史点坐标中
                if (dict[eqpId].Any())
                {
                    int lastIndex = dict[eqpId].Count - 1;
                    bool isChange = dict[eqpId][lastIndex].Exists(v => v != null && (msg.pickUpPoint?.WAFER_ID == null || !v.WAFER_ID.Equals(msg.pickUpPoint.WAFER_ID)));
                    //机台切换wafer,清空历史点坐标
                    if (isChange)
                    {
                        changeWafer = true;
                        dict[eqpId].Clear();
                    }
                    //新增历史点坐标
                    if (dict[eqpId].Count > 0 && dict[eqpId][lastIndex].Count < 100)
                    {
                        dict[eqpId][lastIndex].Add(msg.pickUpPoint);
                    }
                    else
                    {
                        dict[eqpId].Add(new List<DiePoint> { msg.pickUpPoint });
                    }
                }
                else
                {
                    dict[eqpId].Add(new List<DiePoint> { msg.pickUpPoint });
                }
            
                // 机台作业下一张Wafer，向该设备组的所有客户端重新推送历史点
                if (changeWafer)
                {
                    _basic.AddClientIdSignalR($"{eqpId},");
                }

                // 移除列表中的 null 元素 
                if (dict[eqpId].Exists(list => list.Contains(null))) {
                    dict[eqpId].ForEach(list => {
                        list.RemoveAll(point => point == null);
                    });
                }
            
                res.diePointList = dict[eqpId];
            }
            finally
            {
                Monitor.Exit(dict[eqpId]);
            }

            return (true, "查询成功", res);
        }

    }
}
