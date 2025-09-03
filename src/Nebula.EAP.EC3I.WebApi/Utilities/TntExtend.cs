using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Utilities;

namespace Nebula.EAP.EC3I.WebApi.Utilities
{
    /// <summary>
    /// tnt扩展类
    /// </summary>
    public class TntExtend
    {

        /// <summary>
        /// 保护的构造方法
        /// </summary>
        protected TntExtend() { }

        /// <summary>
        /// 插入(指定部分栏位)
        /// </summary>
        /// <param name="dbKey"></param>
        /// <param name="tableName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public static int ExecuteInsert(string dbKey, string tableName, params ValueTuple<string, object>[] vtPar)
        {
            var bean = tnt.GetBean(dbKey);
            var sql = bean.GetSpliceInsertSql(tableName, vtPar);
            return tnt.Execute(dbKey, sql, vtPar);
        }
       

        /// <summary>
        /// 只更新指定的部分栏位
        /// </summary>
        /// <param name="dbKey">数据库key</param>
        /// <param name="tableName">表名</param>
        /// <param name="vtParContent">更新栏位</param>
        /// <param name="vtParWhere">条件</param>
        /// <returns></returns>
        public static int ExecuteUpdate(string dbKey ,string tableName, Dictionary<string, object> vtParContent, params ValueTuple<string, object>[] vtParWhere)
        {
            var bean = tnt.GetBean(dbKey);
            var sql = bean.GetSpliceUpdateSql(tableName, vtParContent, TntUtility.getEqualPar(vtParWhere));
            //拼接参数合并(按顺序拼接)
            var parms = vtParContent.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(
                vtParWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            return tnt.Execute(dbKey, sql, parms);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="dbKey">数据库key</param>
        /// <param name="tableName">表名</param>
        /// <param name="vtPar">删除条件</param>
        /// <returns></returns>
        public static int ExecuteDelete(string dbKey, string tableName, params ValueTuple<string, object>[] vtPar)
        {
            var bean = tnt.GetBean(dbKey);
            var sql = bean.GetSpliceDeleteSql(tableName, TntUtility.getEqualPar(vtPar));
            return tnt.Execute(dbKey, sql, vtPar);
        }

    }
}
