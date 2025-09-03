namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 开关
    /// </summary>
    public class SwitchConfigBaseDto
    {
        /// <summary>
        /// 开关编号
        /// </summary>
        public string SwitchId { get; set; }

        /// <summary>
        /// 开关名称
        /// </summary>
        public string SwitchName { get; set; }

        /// <summary>
        /// 开关描述
        /// </summary>
        public string SwitchDesc { get; set; }

        /// <summary>
        /// 将SwitchConfigBaseDto转换为SwitchConfig
        /// </summary>
        /// <param name="switchConfigBaseDto"></param>
        public static explicit operator SwitchConfig(SwitchConfigBaseDto switchConfigBaseDto)
        {
            return new SwitchConfig
            {
                SWITCH_ID = switchConfigBaseDto.SwitchId,
                SWITCH_NAME = switchConfigBaseDto.SwitchName,
                SWITCH_DESC = switchConfigBaseDto.SwitchDesc,
            };
        }
    }
}
