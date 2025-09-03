using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Utilities
{
    /// <summary>
    /// 通用工具类
    /// </summary>
    public class CommonUtil
    {
        /// <summary>
        /// 报警级别
        /// </summary>
        public struct ALARM_LEVEL
        {
            /// <summary>
            /// 
            /// </summary>
            public const string A = "A";

            /// <summary>
            /// 
            /// </summary>
            public const string B = "B";

            /// <summary>
            /// 
            /// </summary>
            public const string C = "C";

            /// <summary>
            /// 
            /// </summary>
            public const string D = "D";

            /// <summary>
            /// 
            /// </summary>
            public const string E = "E";

            /// <summary>
            /// 
            /// </summary>
            public const string F = "F";
        }

        /// <summary>
        /// MES状态
        /// </summary>
        public struct MesState
        {
            /// <summary>
            /// 
            /// </summary>
            public const string ENG = "ENG";//EB

            /// <summary>
            /// 
            /// </summary>
            public const string PM = "PM";

            /// <summary>
            /// 
            /// </summary>
            public const string DOWNSETUP = "DOWNSETUP";//DT

            /// <summary>
            /// 
            /// </summary>
            public const string SETUP = "SETUP";//ST

            /// <summary>
            /// 
            /// </summary>
            public const string DOWN = "DOWN";//WP

            /// <summary>
            /// 
            /// </summary>
            public const string IDLE = "IDLE";

            /// <summary>
            /// 
            /// </summary>
            public const string PROD = "PROD";

            /// <summary>
            /// 
            /// </summary>
            public const string DOWNALARM = "DOWNALARM";

            /// <summary>
            /// 
            /// </summary>
            public const string ENG_PROD = "ENG_PROD";
        }

        /// <summary>
        /// 
        /// </summary>
        public struct TimeStandard
        {
            /// <summary>
            /// 小时
            /// </summary>
            public const string HOUR = "HOUR";

            /// <summary>
            /// 
            /// </summary>
            public const string SHIFT = "SHIFT";

            /// <summary>
            /// 天
            /// </summary>
            public const string DAY = "DAY";

            /// <summary>
            /// 周
            /// </summary>
            public const string WEEK = "WEEK";

            /// <summary>
            /// 月
            /// </summary>
            public const string MONTH = "MONTH";

        }

        /// <summary>
        /// 
        /// </summary>
        public struct DataTypeStandard
        {
            /// <summary>
            /// 设备编号
            /// </summary>
            public const string EQP_ID = "EQP_ID";

            /// <summary>
            /// 设备型号
            /// </summary>
            public const string MODEL_ID = "MODEL_ID";

            /// <summary>
            /// 设备工站
            /// </summary>
            public const string EQP_TYPE = "EQP_TYPE";

            /// <summary>
            /// 厂别
            /// </summary>
            public const string FAC_ID = "FAC_ID";

        }

        /// <summary>
        /// 报警状态
        /// </summary>
        public struct AlarmState
        {
            /// <summary>
            /// 
            /// </summary>
            public const string A = "A";

            /// <summary>
            /// 
            /// </summary>
            public const string O1 = "O1";

            /// <summary>
            /// 
            /// </summary>
            public const string O2 = "O2";

            /// <summary>
            /// 
            /// </summary>
            public const string Y = "Y";

            /// <summary>
            /// 
            /// </summary>
            public const string N = "N";
        }

        /// <summary>
        /// 保存报警动作
        /// </summary>
        public struct SaveAlarmAction
        {
            /// <summary>
            /// 是
            /// </summary>
            public const string YES = "YES";

            /// <summary>
            /// 否
            /// </summary>
            public const string NO = "NO";
        }

        /// <summary>
        /// 重复单位
        /// </summary>
        public struct RepeatUnit
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Class = "Class";

            /// <summary>
            /// 
            /// </summary>
            public const string Min = "Min";

            /// <summary>
            /// 
            /// </summary>
            public const string Hour = "Hour";
        }
    }
}
