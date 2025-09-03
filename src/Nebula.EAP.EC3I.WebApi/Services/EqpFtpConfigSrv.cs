using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 设备Ftp配置服务类
    /// </summary>
    public class EqpFtpConfigSrv
    {
        private readonly UserService _userService;
        private readonly AppSettings _settings;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="settings"></param>
        public EqpFtpConfigSrv(UserService userService, IOptions<AppSettings> settings)
        {
            _userService = userService;
            _settings = settings.Value;
        }

        /// <summary>
        /// 保存设备和FTP关系
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        public int SaveEqpFtpConfig(SaveEqpConfigDto saveData)
        {
            //当前时间
            var currentTime = DateTime.Now;
            var currentUser = _userService.GetUser();
            var tbName = "EQP_FTP_CONFIG";
            List<string> updSetEqpIds = null;
            List<string> delSetEqpIds = null;
            List<string> addSetEqpIds = null;
            //查询设备FTP历史记录
            var historySetEqpIds = tnt.SelectByOperator<EqpFtpConfig>(("EQP_ID", OperatorType.In, saveData.EqpIds)).Select(s => s.EQP_ID).ToList();
            if (!historySetEqpIds.Any())
            {
                addSetEqpIds = saveData.EqpIds;
            }
            else
            {
                //需要更新的设备
                updSetEqpIds = saveData.EqpIds.Where(w => historySetEqpIds.Any(a => a == w)).ToList();
                //需要新增的设备
                addSetEqpIds = saveData.EqpIds.Where(w => !historySetEqpIds.Any(a => a == w)).ToList();
                //需要删除的设备,删除只会删除同样FTP编号的但是没有设置的设备
                var historySetFtpEqps= tnt.SelectByOperator<EqpFtpConfig>(("FTP_ID",OperatorType.Equal,saveData.FtpId)).Select(s => new { 
                    s.FTP_ID,
                    s.EQP_ID
                }).ToList();
                delSetEqpIds = historySetFtpEqps.Where(w => !saveData.EqpIds.Any(a => a == w.EQP_ID)&&w.FTP_ID==saveData.FtpId).Select(s=>s.EQP_ID).ToList();
            }

            TransactionHelper transactionHelper = new TransactionHelper();
            if (updSetEqpIds != null && updSetEqpIds.Count > 0)
            {
                //更新设备FTP设置
                updSetEqpIds.ForEach(u =>
                {
                    //修改条件
                    var vWhere = new List<(string, object)>();
                    vWhere.Add(("EQP_ID", u));
                    //修改
                    var updParam = new Dictionary<string, object>();
                    updParam.Add("FTP_ID", saveData.FtpId);
                    updParam.Add("UPDATE_TIME", currentTime);
                    updParam.Add("UPDATE_USER", currentUser);
                    updParam.Add("EVENT_KEY", CommonConst.OperateAction.Update);
                    updParam.Add("EVENT_USER", currentUser);
                    updParam.Add("EVENT_TIME", currentTime);
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql(tbName, updParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());
                });
            }

            if (delSetEqpIds != null && delSetEqpIds.Count > 0)
            {
                //删除设备FTP设置
                delSetEqpIds.ForEach(d =>
                {
                    //修改条件
                    var vWhere = new ValueTuple<string, object>[] { ("EQP_ID", d), ("FTP_ID", saveData.FtpId) };
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql(tbName, TntUtility.getEqualPar(vWhere));
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, vWhere);
                });
            }

            if (addSetEqpIds != null && addSetEqpIds.Count > 0)
            {

                //新增设备FTP设置
                addSetEqpIds.ForEach(a =>
                {
                    //新增设备设置
                    var insertParam = new List<(string, object)>();
                    insertParam.Add(("FTP_ID", saveData.FtpId));
                    insertParam.Add(("EQP_ID", a));
                    insertParam.Add(("CREATE_TIME", currentTime));
                    insertParam.Add(("CREATE_USER", currentUser));
                    insertParam.Add(("EVENT_KEY", CommonConst.OperateAction.Insert));
                    insertParam.Add(("EVENT_USER", currentUser));
                    insertParam.Add(("EVENT_TIME", currentTime));
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql(tbName, insertParam.ToArray());
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, insertParam.ToArray());
                });
            }


            return transactionHelper.RunTransaction();
        }

        /// <summary>
        /// 通过ftp编号获取设置的设备
        /// </summary>
        /// <param name="ftpId"></param>
        /// <returns></returns>
        public List<string> GetEqpIds(string ftpId)
        {
            return tnt.Select<EqpFtpConfig>(("FTP_ID",ftpId)).Select(s=>s.EQP_ID).ToList();
        }
    }
}
