using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class ChartSeriesListInfo:ChartBaseInfo
    {
        /// <summary>
        /// 
        /// </summary>
        public List<SeriesDataInfo> SeriesDatas { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class SeriesDataInfo { 
        /// <summary>
        /// 
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>

        public string Type { get; set; } = "line";
        /// <summary>
        /// 
        /// </summary>

        public List<string> SeriesData { get; set; }
    }
}
