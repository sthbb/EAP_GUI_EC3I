using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models.FabLog;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Action;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class FabEqpSrv
    {
        private readonly AppSettings _settings;
        private readonly Basic _basic;
        private readonly Log _log;
        private readonly Msg _msg;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="basic"></param>
        /// <param name="log"></param>
        /// <param name="msg"></param>
        public FabEqpSrv(IOptions<AppSettings> settings,Basic basic,Log log,Msg msg)
        {
            _settings = settings.Value;
            _basic = basic;
            _log = log;
            _msg = msg;
        }

        /// <summary>
        /// 获取设备
        /// </summary>
        /// <returns></returns>
        public List<Eqp> GetModelAndEqpList()
        {
            DatabaseBean db = tnt.GetBean(_settings.ConnStr.DataBase.Key);
            string strCmd = db.GetSpliceSelectSql("EQP", "", "EQP_ID,MODEL_ID");
            return tnt.GetDataTable(_settings.ConnStr.DataBase.Key, strCmd).ToList<Eqp>();
        }

        /// <summary>
        /// 获取需显示或推送的EQP FabLog数据
        /// </summary>
        /// <returns></returns>
        public List<EqpWaferProcessVM> GetEqpWaferProcessList(int second = 5,string eqpId = default)
        {
            List<string> eqpList = new List<string>();
            if (!string.IsNullOrWhiteSpace(eqpId))//如果只查一个设备
            {
                FabLogEqpUtil.AddNewEqp(eqpId);
                eqpList.Add(eqpId);
            }
            else
            {
                eqpList = FabLogEqpUtil.GetEqpArray()?.ToList() ?? new();
            }

            List<EqpWaferProcessVM> vmList = eqpList?.Select(eqp => _msg.GetEqpWaferProcess<EqpWaferProcessVM>(eqp)).Where(eqp => eqp!=null).ToList()??new();
            if(vmList.Count == 0)
            {
                return vmList;
            }

            List<string> scnioList = _basic.GetAllServiceHeartBeat<ServiceInfo>()?.Where(x => x.ServiceType == "Scenario")?.Select(x => x.ServiceName).ToList() ?? new List<string>();
            scnioList?.ForEach(scenioAppName => {
                var logList = _log.ListPopAll<LogEntity>($"FabLog_{scenioAppName}");
                if(logList != null)
                {
                    for(int i = 0; i < vmList.Count; i++)
                    {
                        EqpWaferProcessVM vm = vmList[i];
                        vm.FAB_LOG_LIST = (vm.FAB_LOG_LIST ?? new()).Concat(logList.Where(log => vm.EQP_ID == log.Tag)?.OrderByDescending(x => x.OccurredTime).ToList() ?? new()).ToList();
                    }
                }
            });
            return vmList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="second"></param>
        /// <param name="eqpId"></param>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        //临时测试用例，正式用GetEqpWaferProcessList
        public List<EqpWaferProcessVM> GetEqpWaferProcessTest(int second = 2, string eqpId = default,int page=1,int size=5)
        {
            List<string> eqpList = new List<string>();
            if (!string.IsNullOrWhiteSpace(eqpId))//如果只查一个设备
            {
                FabLogEqpUtil.AddNewEqp(eqpId);
                eqpList.Add(eqpId);
            }
            else
            {
                FabLogEqpUtil.ClearOldEqp(second);
                eqpList = FabLogEqpUtil.GetEqpArray()?.ToList() ?? new();
            }

            List<EqpWaferProcessVM> vmList = new List<EqpWaferProcessVM>();
            eqpList?.ForEach(eqpid =>
            {
                Eqp eqp = tnt.GetDataTable(_settings.ConnStr.DataBase.Key, $"select * from EQP where EQP_ID='{eqpid}' ").ToList<Eqp>()?.FirstOrDefault();
                EqpWaferProcessVM vm = new EqpWaferProcessVM();
                vm.EQP_ID = eqp?.EQP_ID;
                vm.CONTROL_STATE = eqp?.CONTROL_STATE;
                vm.EQP_STATE = eqp?.EQP_STATE;
                if (!string.IsNullOrEmpty(eqp?.CONTROL_STATE))
                {
                    vm.CARRIER_LIST = GetCarrierInfoListTest();
                    vm.LOT_LIST = GetLotListTest();
                    vm.FAB_LOG_LIST = GetLotEntityTest(page, size);
                }
                vmList.Add(vm);
            });     
            return vmList;
        }

        private static List<CarrierInfo> GetCarrierInfoListTest()
        {
            List<CarrierInfo> list = new List<CarrierInfo>();
            list.Add(GetCarrierInfoTest(1));
            list.Add(GetCarrierInfoTest(2));
            list.Add(GetCarrierInfoTest(3));
            list.Add(GetCarrierInfoTest(4));
            return list;
        }

        private static CarrierInfo GetCarrierInfoTest(int i)
        {
            CarrierInfo info = new CarrierInfo()
            {
                PORT_NO = "LP_"+ i,
                FOUP_ID = "FOUP_ID_" + i,
                LOT_IDS = "LOT_IDS_" + i,
                COUNTS = "20",
                RECIPE_IDS = "RECIPE_IDS_" + i,
                STATUS = "STATUS_" + i,
            };
            return info;
        }

        private static List<LotInfo> GetLotListTest()
        {
            List<LotInfo> list = new List<LotInfo>
            {
                GetLotInfoTest(1),
                GetLotInfoTest(2),
                GetLotInfoTest(3),
                GetLotInfoTest(4)
            };
            return list;
        }

        private static LotInfo GetLotInfoTest(int i)
        {
            LotInfo info = new LotInfo()
            {
                PORT_NO = "LP_" + i,
                PRJOB_ID = "PRJOB_ID" + i,
                LOT_ID = "LOT_ID" + i,
                COUNT = 20,
                CARRIER_ID = "CARRIER_ID" + i,
                RECIPE_ID = "RECIPE_ID" + i,
                JOB_IN = System.DateTime.Now,
                STATUS = "STATUS" + i,
            };
            return info;
        }

        private List<LogEntity> GetLotEntityTest(int page,int size)
        {
            string sql = "select * from LOG order by OccurredTime";
            return tnt.SelectByPage(_settings.ConnStr.DataBase.Key, sql, page, size).ToList<LogEntity>();
        }

    }
}
