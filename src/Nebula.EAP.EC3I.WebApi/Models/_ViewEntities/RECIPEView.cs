using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class RecipeView : Recipe
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual string EQP_TYPE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_DESC { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_DESC { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_DESC { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string F_APPROVE_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string S_APPROVE_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string T_APPROVE_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string BYOFF_APPROVE_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? F_APPROVE_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? S_APPROVE_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? T_APPROVE_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? BYOFF_APPROVE_TIME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual int TOTAL { get; set; } 
        
        /// <summary>
        /// 
        /// </summary>
        public virtual int RN { get; set; }
    }
}
