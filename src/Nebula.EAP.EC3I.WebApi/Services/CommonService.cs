using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.Next.Common.Model;
using System.Collections.Generic;
using System.Data;
using TNT.Engine;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 通用服务
    /// </summary>
    public class CommonService
    {
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="dataCenter"></param>
        public CommonService([FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
        }
        /// <summary>
        /// 无参构造
        /// </summary>
        public CommonService()
        {
        }

        /// <summary>
        /// 获取下拉框中选项 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public List<string> GetComboList(DataTable data,string column)
        {
            if (data == null || data.Rows.Count == 0)
            {
                return new List<string>();
            }
            List<string> list = new List<string>();
            for (int i = 0; i < data.Rows.Count; i++)
            {
                list.Add(data.Rows[i][column].ToString());
            }
            return list;
        }

        /// <summary>
        /// 获取厂别下的设备工站
        /// </summary>
        /// <param name="facId"></param>
        /// <returns></returns>
        public DataTable GetEqpType(string facId)
        {
            return  _dataCenter.QueryDataTable("GetEqpType","V200_0002",("FAC_ID", facId));
        }

        /// <summary>
        /// 获取工站、型号、设备、厂别获取设备型号
        /// </summary>
        /// <param name="eqp_type"></param>
        /// <param name="model_id"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public DataTable GetEqpModelByType(string eqp_type, string model_id, string eqpId, string facId)
        {
            return _dataCenter.QueryDataTable("GetEqpModelByType",_dataCenter.GetDefaultVer(),
                ("EQP_TYPE", eqp_type), 
                ("MODEL_ID", model_id), 
                ("EQP_ID", eqpId), 
                ("FAC_ID", facId));

        }

        /// <summary>
        /// 根据型号编号获取设备型号
        /// </summary>
        /// <param name="model_id"></param>
        /// <returns></returns>
        public DataTable GetEqpModelByModel(string model_id)
        {
            return _dataCenter.QueryDataTable("GetEqpModelByModel", _dataCenter.GetDefaultVer(), ("MODEL_ID", model_id));
        }

        /// <summary>
        /// 获取设备Id
        /// </summary>
        /// <param name="fac_id"></param>
        /// <param name="eqp_type"></param>
        /// <param name="model_id"></param>
        /// <returns></returns>
        public DataTable GetEqpId(string fac_id, string eqp_type, string model_id)
        {
            return _dataCenter.QueryDataTable("GetEqpId", "V200_0002",
                ("MODEL_ID", model_id), 
                ("FAC_ID", fac_id), 
                ("EQP_TYPE", eqp_type));
        }

        /// <summary>
        /// 获取厂别
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public DataTable GetEqpFactory(string eqpType, string modelId, string facId)
        {
            return _dataCenter.QueryDataTable("GetEqpFactory", "V200_0003",
                ("EQP_TYPE", eqpType), 
                ("MODEL_ID", modelId),
                ("FAC_ID", facId));
        }

        /// <summary>
        /// 获取厂别信息
        /// </summary>
        /// <param name="facID"></param>
        /// <returns></returns>
        public DataTable GetAllFacID(string facID)
        {
            return _dataCenter.QueryDataTable("GetAllFacIDList", "V200_0001", ("FAC_ID", facID));
        }

        /// <summary>
        /// 获取工站信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        public DataTable GetAllEqpTypeInfo(string eqpType)
        {
            return _dataCenter.QueryDataTable("GetEqpTypeList", "V200_0001", ("EQP_TYPE", eqpType));
        }

        /// <summary>
        /// 获取设备信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        public DataTable GetAllEqpIdInfo(String eqpType, String eqpModel)
        {
            return _dataCenter.QueryDataTable("GetEqpList", "V200_0002", ("MODEL_ID", eqpModel), ("EQP_ID", null));
        }

        /// <summary>
        /// 获取设备报警级别
        /// </summary>
        /// <returns></returns>
        public DataTable GetEqpAlarmLevel()
        {
            return _dataCenter.QueryDataTable("GetEqpAlarmLevel", _dataCenter.GetDefaultVer());
        }
        /// <summary>
        /// 获取设备开关信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public DataTable GetEqpLockInfo(string eqpType, string modelId,string eqpId, string facId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpLockInfo", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqpType), ("FAC_ID", facId),("MODEL_ID", modelId), ("EQP_ID", modelId));
            }
            catch 
            {
                return null;
            }
        }

        /// <summary>
        /// 获取设备集合
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelid"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public DataTable GetEqpListByType(string eqpType, string modelid, string facId)
        {
            return _dataCenter.QueryDataTable("GetEqpListByType", _dataCenter.GetDefaultVer(), 
                ("MODEL_ID", modelid),
                ("EQP_TYPE", eqpType), 
                ("FAC_ID", facId));
        }

        /// <summary>
        /// 获取设备历史
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelid"></param>
        /// <param name="facId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public DataTable GetEqpHist(string eqpType, string modelid, string facId, string startTime, string endTime)
        {
            return _dataCenter.QueryDataTable("GetEqpHist", "V200_0002",
                ("START_TIME", startTime), ("END_TIME", endTime),
                ("MODEL_ID", modelid),("EQP_TYPE", eqpType),("FAC_ID", facId));
        }

        /// <summary>
        /// 获取设备信息
        /// </summary>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public DataTable GetEqpInfo(string eqpId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpInfo", "V200_0002", ("EQP_ID", eqpId));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 获取设备对应的树节点
        /// </summary>
        /// <returns></returns>
        public List<TreeDto> GetEqpTree()
        {
            var res=new List<TreeDto>();
            //查询工站
            var eqpTypes = tnt.Select<EqpTypeInfo>();
            if (eqpTypes == null || eqpTypes.Count == 0)
            { 
                return res;
            }
            //循环工站
            eqpTypes.ForEach(et => {
                var eqpTypeTree = new TreeDto();
                eqpTypeTree.Id = et.EQP_TYPE;
                eqpTypeTree.Label = et.EQP_TYPE;
                eqpTypeTree.Level = 1;
                //查询所有设备
                var eqps = tnt.Select<Eqp>(("EQP_TYPE",et.EQP_TYPE));
                if (eqps != null && eqps.Count > 0)
                {
                    eqpTypeTree.Children = new List<TreeDto>();
                    //分组得出设备型号
                    var eqpModels = eqps.GroupBy(g => g.MODEL_ID).Select(s => s.Key).ToList();
                    eqpModels.ForEach(em =>
                    {
                        var eqpModelTree = new TreeDto()
                        {
                            Id = em,
                            Label = em,
                            Level = 2,
                        };
                        eqpModelTree.Children = new List<TreeDto>();
                        //查询该型号下的设备
                        var modelEqps = eqps.Where(w => w.MODEL_ID == em).ToList();
                        modelEqps.ForEach(me =>
                        {
                            eqpModelTree.Children.Add(
                                new TreeDto()
                                {
                                    Id = me.EQP_ID,
                                    Label = me.EQP_ID,
                                    Level=3,
                                    Remark =et.EQP_TYPE+","+em,
                                }
                            );

                        });
                        eqpTypeTree.Children.Add(eqpModelTree);
                    });
                    res.Add(eqpTypeTree);
                }
            });
            return res;

        }

        #region EAP_EnumDef

        /// <summary>
        /// 获取枚举对象的数据
        /// </summary>
        /// <param name="enumId">枚举ID</param>
        /// <returns></returns>
        public List<EapEnumdef> GetEnumDefListByEnumId(string enumId)
        {
            return _dataCenter.QueryDataTable("GetEnumDefListByEnumId", _dataCenter.GetDefaultVer(), ("ENUM_ID", enumId))?.ToList<EapEnumdef>();
        }
        #endregion

    }
}
