using System;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class StripTraceAbility
    {
            /// <summary>
            /// DIE_ID
            /// </summary>
            public virtual string DIE_ID { get; set; }
            /// <summary>
            /// STRIP_ID
            /// </summary>
            public virtual string STRIP_ID { get; set; }
            /// <summary>
            /// ROW_INDEX
            /// </summary>
            public virtual string ROW_INDEX { get; set; }
            /// <summary>
            /// COLUMN_INDEX
            /// </summary>
            public virtual string COLUMN_INDEX { get; set; }
            /// <summary>
            /// BIN_CODE
            /// </summary>
            public virtual string BIN_CODE { get; set; }
            /// <summary>
            /// EVENT_DESC
            /// </summary>
            public virtual string EVENT_DESC { get; set; }
            /// <summary>
            /// EVENT_USER
            /// </summary>
            public virtual string EVENT_USER { get; set; }
            /// <summary>
            /// EVENT_NAME
            /// </summary>
            public virtual string EVENT_NAME { get; set; }
            /// <summary>
            /// EVENT_TIME
            /// </summary>
            public virtual DateTime EVENT_TIME { get; set; }
    }
}
