using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.Next.Common.RedisCommon
{
    public class Basic : BaseCommon
    {
        ILogger _logger;
        public Basic(IOptions<AppSettings> options, ILoggerFactory logger) : base(options)
        {
            _logger = logger.CreateLogger(options.Value.AppName);
        }

        #region Service Config
        /// <summary>
        /// 添加配置
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dKey"></param>
        /// <param name="dValue"></param>
        /// <returns></returns>
        public bool AddConfig<T>(string dKey, T dValue)
        {
            return DictAdd(RedisKey.Basic_ServiceConfig, dKey, dValue);
        }

        /// <summary>
        /// 获得配置信息
        /// </summary>
        /// <param name="dKey"></param>
        /// <returns></returns>
        public T GetConfig<T>(string dKey)
        {
            return DictGet<string, T>(RedisKey.Basic_ServiceConfig, dKey);
        }

        public List<string> GetServiceConfigAllKey()
        {
            return HKeys(RedisKey.Basic_ServiceConfig).ToList();
        }
        #endregion


        #region Log
        /// <summary>
        /// 添加日志配置
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dKey"></param>
        /// <param name="dValue"></param>
        /// <returns></returns>
        public bool AddLogConfig<T>(string dKey, T dValue)
        {
            return DictAdd(RedisKey.Basic_EAPLogConfig, dKey, dValue);
        }

        /// <summary>
        /// 获取日志配置
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dKey"></param>
        /// <returns></returns>
        public T GetLogConfig<T>(string dKey)
        {
            return DictGet<string, T>(RedisKey.Basic_EAPLogConfig, dKey);
        }
        #endregion


        #region HeartBeat
        public void AddHeartBeat(ServiceInfo hb)
        {
            DictAdd(RedisKey.Basic_ServiceHeartBeat, hb.ServiceName, hb.GetCurrentDes());
        }

        public List<string> GetAllServiceNameFromHeartBeat()
        {
            return HKeys(RedisKey.Basic_ServiceHeartBeat).ToList();
        }

        public List<V> GetAllServiceHeartBeat<V>() where V : class, new()
        {
            return DicGetAll<RedisKey, V>(RedisKey.Basic_ServiceHeartBeat)?.Values.ToList();
        }

        public V GetServiceHeartBeat<V>(string dKey)
        {
            return DictGet<string, V>(RedisKey.Basic_ServiceHeartBeat, dKey);
        }
        #endregion


        #region Smf
        public string GetSmfStr(string dkey)
        {
            if (DictExists(RedisKey.Basic_SfmList, dkey)) return DictGet<string, string>(RedisKey.Basic_SfmList, dkey);
            else return "";
        }
        public bool SetSmfStr(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Basic_SfmList, dkey, dvalue);
        }
        public Dictionary<string, string> GetAllSfmList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Basic_SfmList);
        }
        public void DelSfmList(string dkey)
        {
            if (DictExists(RedisKey.Basic_SfmList, dkey))
            {
                HDel(RedisKey.Basic_SfmList, dkey);
            }
        }
        #endregion


        #region CacheAlarmList
        public string GetCacheAlarmStr(string dkey)
        {
            if (DictExists(RedisKey.Cache_AlarmList, dkey)) return DictGet<string, string>(RedisKey.Cache_AlarmList, dkey);
            else return "";
        }
        

        public bool SetCacheAlarmStr(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Cache_AlarmList, dkey, dvalue);
        }

        public Dictionary<string, string> GetAllAlarmList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Cache_AlarmList);
        }

        public void DelAlarmList(string dkey)
        {
            if (DictExists(RedisKey.Cache_AlarmList, dkey))
            {
                HDel(RedisKey.Cache_AlarmList, dkey);
            }
        }
        #endregion


        #region CacheWEBQueryList
        public string GetCacheWEBQueryStr(string dkey)
        {
            if (DictExists(RedisKey.Cache_WEBQueryList, dkey)) return DictGet<string, string>(RedisKey.Cache_WEBQueryList, dkey);
            else return "";
        }

        public bool SetCacheWEBQueryStr(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Cache_WEBQueryList, dkey, dvalue);
        }

        public Dictionary<string, string> GetAllWEBQueryList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Cache_WEBQueryList);
        }

        public void DelWEBQueryList(string dkey)
        {
            if (DictExists(RedisKey.Cache_WEBQueryList, dkey))
            {
                HDel(RedisKey.Cache_WEBQueryList, dkey);
            }
        }
        #endregion


        #region CacheEqpList
        public string GetCacheEqpStr(string dkey)
        {
            if (DictExists(RedisKey.Cache_EqpList, dkey)) return DictGet<string, string>(RedisKey.Cache_EqpList, dkey);
            else return "";
        }

        public bool SetCacheEqpStr(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Cache_EqpList, dkey, dvalue);
        }

        public Dictionary<string, string> GetAllEqpList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Cache_EqpList);
        }

        public void DelEqpList(string dkey)
        {
            if (DictExists(RedisKey.Cache_EqpList, dkey))
            {
                HDel(RedisKey.Cache_EqpList, dkey);
            }
        }
        #endregion


        #region CacheEqpModelList
        public string GetCacheEqpModel(string dkey)
        {
            if (DictExists(RedisKey.Cache_EqpModelList, dkey)) return DictGet<string, string>(RedisKey.Cache_EqpModelList, dkey);
            else return "";
        }

        public bool SetCacheEqpModel(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Cache_EqpModelList, dkey, dvalue);
        }

        public Dictionary<string, string> GetAllEqpModelList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Cache_EqpModelList);
        }

        public void DelEqpModelList(string dkey)
        {
            if (DictExists(RedisKey.Cache_EqpModelList, dkey))
            {
                HDel(RedisKey.Cache_EqpModelList, dkey);
            }
        }
        #endregion


        #region CacheEqpConfigList

        public string GetCacheEqpConfig(string dkey)
        {
            if (DictExists(RedisKey.Cache_EqpConfigList, dkey)) return DictGet<string, string>(RedisKey.Cache_EqpConfigList, dkey);
            else return "";
        }

        public bool SetCacheEqpConfig(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Cache_EqpConfigList, dkey, dvalue);
        }

        public Dictionary<string, string> GetAllEqpConfigList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Cache_EqpConfigList);
        }

        public void DelEqpConfigList(string dkey)
        {
            if (DictExists(RedisKey.Cache_EqpConfigList, dkey))
            {
                HDel(RedisKey.Cache_EqpConfigList, dkey);
            }
        }

        #endregion


        #region CacheTableNameList
        public string GetCacheTableNameList(string dkey)
        {
            if (DictExists(RedisKey.Cache_TabelNameList, dkey)) return DictGet<string, string>(RedisKey.Cache_TabelNameList, dkey);
            else return "";
        }
        public bool SetCacheTableName(string dkey, string dvalue)
        {
            return DictAdd(RedisKey.Cache_TabelNameList, dkey, dvalue);
        }

        public Dictionary<string, string> GetAllTableNameList()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Cache_TabelNameList);
        }

        public void DelCacheTabelNameList(string dkey)
        {
            if (DictExists(RedisKey.Cache_TabelNameList, dkey))
            {
                HDel(RedisKey.Cache_TabelNameList, dkey);
            }
        }
        #endregion


        #region bg service
        /// <summary>
        /// 获得后台服务状态
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetAllBgSvrCfg()
        {
            return DicGetAll<RedisKey, string>(RedisKey.Basic_BgSvrStatus);
        }
        public bool SetBgSvrCfg(string dkey, bool dvalue)
        {
            return DictAdd(RedisKey.Basic_BgSvrStatus, dkey, dvalue);
        }
        public bool GetBgServiceStatus(string dKey)
        {
            return DictGet<string, bool>(RedisKey.Basic_BgSvrStatus, dKey);
        }
        public bool ExistsBgService(string dkey)
        {
            return DictExists(RedisKey.Basic_BgSvrStatus, dkey);
        }
        #endregion


        #region eqp status
        /// <summary>
        /// 更新设备状态
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dKey"></param>
        /// <param name="dValue"></param>
        /// <returns></returns>
        public bool AddEqpStatusMapping<T>(string dKey, T dValue)
        {
            if (string.IsNullOrEmpty(dKey))
            {
                return false;
            }
            return DictAdd(RedisKey.Basic_EqpStatusMapping, dKey, dValue);
        }

        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dKey"></param>
        /// <returns></returns>
        public T GetEqpStatusMapping<T>(string dKey)
        {
            return DictGet<string, T>(RedisKey.Basic_EqpStatusMapping, dKey);
        }
        #endregion


        #region Host router
        /// <summary>
        /// 获得Host Router
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dKey"></param>
        /// <returns></returns>
        public T GetHostRouter<T>(string dKey)
        {
            return DictGet<string, T>(RedisKey.Basic_HostRouter, dKey);
        }
        public bool AddHostRouter<T>(string dKey, T dValue)
        {
            if (string.IsNullOrEmpty(dKey)) return false;
            return DictAdd(RedisKey.Basic_HostRouter, dKey, dValue);
        }
        #endregion


        #region 通用redis method
        /// <summary>
        /// 获取redisKey的所有内容
        /// </summary>
        /// <param name="redisKey"></param>
        /// <returns></returns>
        public Dictionary<string, string> GetAllRedis(RedisKey redisKey)
        {
            return DicGetAll<RedisKey, string>(redisKey);
        }

        /// <summary>
        /// 获取RedisKey 中某一个key的对应value
        /// </summary>
        /// <param name="redisKey"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public T GetRedis<T>(RedisKey redisKey,string key)
        {
            return DictGet<string, T>(redisKey, key);
        }
        /// <summary>
        /// 设置RedisKey 中某一个键值对
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="redisKey"></param>
        /// <param name="dkey"></param>
        /// <param name="dvalue"></param>
        /// <returns></returns>
        public bool SetRedis<T>(RedisKey redisKey, string dkey, T dvalue)
        {
            return DictAdd(redisKey, dkey, dvalue);
        }

        /// <summary>
        /// 判断RedisKey 中是否存在dkey
        /// </summary>
        /// <param name="redisKey"></param>
        /// <param name="dkey"></param>
        /// <returns></returns>
        public bool RedisExists(RedisKey redisKey,string dkey)
        {
            return DictExists(redisKey, dkey);
        }
        #endregion

        #region Wafer实时作业点处理
        /// <summary>
        /// 获取需要SingalR推送历史点的客户端ID
        /// </summary>
        /// <returns></returns>
        public List<T> GetClientIdSignalR<T>()
        {
            return ListPopAllCache<T>(RedisKey.Basic_ClientIdPopSignalR.ToString())??new List<T>();
        }

        /// <summary>
        /// 删除已推送历史点的客户端ID
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public bool RemoveClientIdSignalR(string clientId)
        {            
            return RemoveValue(RedisKey.Basic_ClientIdPopSignalR, clientId) > 0;
        }

        /// <summary>
        /// 增加需要SingalR推送历史点的客户端ID
        /// </summary>
        /// <param name="clientId"></param>
        public void AddClientIdSignalR(string clientId)
        {
            var cSRedisKey = $"{RedisKey.Basic_ClientIdPopSignalR}";
            if (KeyExists(cSRedisKey))
            {
                ListAdd(RedisKey.Basic_ClientIdPopSignalR, clientId);
            }
            else
            {
                ListAdd(RedisKey.Basic_ClientIdPopSignalR, clientId);
                // 设置 key 的过期时间为 5分钟
                SetKeyTimeout(RedisKey.Basic_ClientIdPopSignalR, 5 * 60);
            }
        }
        #endregion
    }
}
