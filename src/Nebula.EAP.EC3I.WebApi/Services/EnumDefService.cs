using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Collections.Generic;
using System.Data;
using TNT.Engine;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 枚举值Service
    /// </summary>
    public class EnumDefService
    {
        
        /// <summary>
        /// 获取枚举对象的数据
        /// </summary>
        /// <param name="enumId">枚举ID</param>
        /// <returns></returns>
        public List<EapEnumdef> GetEnumDef(string enumId)
        {
            return tnt.Select<EapEnumdef>(("ENUM_ID", enumId))?.OrderBy(e => e.SEQ).ToList();  
        }

        /// <summary>
        /// 获取枚举对象的全部列数据
        /// </summary>
        /// <param name="enumId">枚举ID</param>
        /// <returns></returns>
        public List<EapEnumdef> GetEnumDefFull(string enumId)
        {
            if(enumId == "ALL" || string.IsNullOrEmpty(enumId))// 前台传ALL -- 查询所有
            {
                return tnt.Select<EapEnumdef>()?.OrderBy(x=>x.ENUM_ID).ThenBy(x => x.SEQ).ToList();
            }
            return  tnt.Select<EapEnumdef>(("ENUM_ID", enumId))?.OrderBy(x => x.ENUM_ID).ThenBy(x => x.SEQ).ToList();
        }

        /// <summary>
        /// 根据枚举编号获取枚举定义
        /// </summary>
        /// <param name="enumId"></param>
        /// <returns></returns>
        public List<EapEnumdef> GetEesEnumdefs(string enumId)
        {
            List<EapEnumdef> eesEnumdefs = tnt.Select<EapEnumdef>(("ENUM_ID", enumId));

            return eesEnumdefs;
        }

        /// <summary>
        /// 获取枚举对象的enumIds
        /// </summary>
        /// <returns></returns>
        public List<EapEnum> GetEnumIds()
        {
            return tnt.Select<EapEnum>().OrderBy(x => x.ENUM_ID).ToList();
        }

        /// <summary>
        /// 保存枚举数据
        /// </summary>
        /// <param name="eapEnumDef"></param>
        public void SaveEnum(EapEnumdef eapEnumDef)
        {
            bool isExits = tnt.IsExits<EapEnumdef>(("ENUM_ID", eapEnumDef.ENUM_ID), ("ENUM_VAL", eapEnumDef.ENUM_VAL));
            if(!isExits) tnt.Insert<EapEnumdef>(eapEnumDef);
        }
        /// <summary>
        /// 修改枚举数据
        /// </summary>
        /// <param name="eapEnumDef"></param>
        public void EditEnum(EapEnumdef eapEnumDef)
        {
            bool isExits = tnt.IsExits<EapEnumdef>(("ENUM_ID", eapEnumDef.ENUM_ID), ("ENUM_VAL", eapEnumDef.ENUM_VAL));
            if (isExits) tnt.Update<EapEnumdef>(eapEnumDef);
        }
        /// <summary>
        /// 删除枚举数据
        /// </summary>
        /// <param name="eapEnumDef"></param>
        public void DelEnum(EapEnumdef eapEnumDef)
        {
            tnt.Del<EapEnumdef>(("ENUM_ID", eapEnumDef.ENUM_ID),("ENUM_VAL", eapEnumDef.ENUM_VAL));
        }


    }


}

