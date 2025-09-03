using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb;
using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("RPT")]
    [TableName("RPT_BASEINFO")]
    public class RptBaseInfo
    {
        /// <summary>
        /// 公司编码
        /// </summary>
        [Key]
        public string COMPANY_CODE { get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        public string COMPANY_NAME { get; set; }

        /// <summary>
        /// 公司简介
        /// </summary>
        public string COMPANY_PROFILE { get; set; }

        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string UPDATE_USER { get; set; }


        /// <summary>
        /// 显示将FtpConfig转换为FtpDto
        /// </summary>
        /// <param name="baseInfo"></param>
        public static explicit operator FacEqpTypeInfoDto(RptBaseInfo baseInfo)
        {
            return new FacEqpTypeInfoDto
            {
                CompanyName = baseInfo.COMPANY_NAME,
                CompanyCode= baseInfo.COMPANY_CODE,
                CompanyProfile = baseInfo.COMPANY_PROFILE,
                FacId = baseInfo.FAC_ID,
            };
        }
    }

}
