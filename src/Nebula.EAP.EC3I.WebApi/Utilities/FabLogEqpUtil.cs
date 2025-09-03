using System;
using System.Collections.Concurrent;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi
{
    /// <summary>
    /// Fab设备工具类
    /// </summary>
    public class FabLogEqpUtil
    {

        /// <summary>
        /// 保护构造
        /// </summary>
        protected FabLogEqpUtil() { }

        /// <summary>
        /// 放置最新可向前台推送FabLog的设备
        /// </summary>
        private static ConcurrentDictionary<string, DateTime> SignalREqp = new ConcurrentDictionary<string, DateTime>();

        /// <summary>
        /// 清除不需向前端推送FabLog的设备,减少推送数据
        /// </summary>
        /// <param name="seconds">清除seconds 秒之前的设备</param>
        /// <returns></returns>
        public static void ClearOldEqp(double seconds)
        {
            string[] dtKeys = GetEqpArray();
            for (int i = 0; i < dtKeys.Length; i++)
            {
                if (DateTime.Now.Subtract(SignalREqp[dtKeys[i]]).TotalSeconds > seconds)
                {
                    SignalREqp.TryRemove(dtKeys[i], out var dt);
                }
            }
        }
        /// <summary>
        /// 添加新设备
        /// </summary>
        /// <param name="eqp"></param>
        public static void AddNewEqp(string eqp)
        {
            DateTime now = DateTime.Now;
            SignalREqp.AddOrUpdate(eqp, now, (k, v) => now);
        }

        /// <summary>
        /// 获取设备数组
        /// </summary>
        /// <returns></returns>
        public static string [] GetEqpArray()
        {
            return SignalREqp.Keys?.ToArray<string>() ?? Array.Empty<string>();
        }

        /// <summary>
        /// Signalr更新设备
        /// </summary>
        public static void UpdateSignalREqp()
        {
            DateTime now = DateTime.Now;
            foreach (var item in SignalREqp)
            {
                SignalREqp.AddOrUpdate(item.Key, now, (k, v) => now);
            }
        }

    }
}
