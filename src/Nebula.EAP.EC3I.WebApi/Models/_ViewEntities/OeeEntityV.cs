using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class OeeEntityV
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public string DATE_TIME { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumsumTotalTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumProdTotalTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumSetupTotalTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumIdleTotalTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDownAlarmTotalTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDownSetupTotalTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumProdTotalTimeMin { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumIdleTotalTimeMin { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumSetupTotalTimeMin { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDownAlarmTotalTimeMin { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDownSetupTotalTimeMin { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDayProdTotalCount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDayIdleTotalCount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDaySetupTotalCount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDayDownAlarmTotalCount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal sumDayDownSetupTotalCount { get; set; }
        /// <summary>
        /// 设备稼动率
        /// </summary>
        public decimal oee { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal MTBA { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string  KET_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TIME_INTERVAL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DATA_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BASE_DATA { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DATA_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal EQP_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal TOTAL_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal DOWNALARMCunt { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal PROD { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal PRODTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal IDLETime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal SETUPTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal DOWNALARMTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal DOWNSETUPTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<SumStateCount> State { get; set; }


    }
    /// <summary>
    /// 
    /// </summary>
    public class SumStateCount
    {
        /// <summary>
        /// 
        /// </summary>
        public string State { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal Cunt { get; set; }
    }

    
}
