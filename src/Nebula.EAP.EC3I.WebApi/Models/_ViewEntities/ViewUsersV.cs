using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class ViewUsersV:Users
    {
        /// <summary>
        /// 总数
        /// </summary>
        public int TOTAL { set; get; }
    }
}
