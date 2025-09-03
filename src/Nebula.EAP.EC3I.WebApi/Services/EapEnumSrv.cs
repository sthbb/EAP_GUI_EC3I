using Microsoft.AspNetCore.Mvc;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Model;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Microsoft.Extensions.Options;
using TNT.Engine;
using System.Data;
using System.Collections.Generic;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// eap枚举服务类
    /// </summary>
    public class EapEnumSrv
    {

        /// <summary>
        /// 带
        ///无参构造
        /// </summary>
        public EapEnumSrv()
        {

        }

        #region 查询

        /// <summary>  
        /// 获取枚举对象的数据
        /// </summary>
        /// <param name="ENUM_ID">枚举ID</param>
        /// <returns></returns>
        public List<EapEnumdef> GetEnumforbincolor(string ENUM_ID)
        {
            return tnt.Select<EapEnumdef>(("ENUM_ID", ENUM_ID))?.ToList();
        }
        #endregion

    }
}
