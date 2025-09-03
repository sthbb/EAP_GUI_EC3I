namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class StripDieEntityV
    {
        /// <summary>
        /// Die编号
        /// </summary>
        public string DIE_ID { get; set; }
        /// <summary>
        /// 基板编号
        /// </summary>
        public  string STRIP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 基板X坐标
        /// </summary>
        public string STRIP_X { get; set; }
        /// <summary>
        /// 基板Y坐标
        /// </summary>
        public string STRIP_Y { get; set; }

    }
}