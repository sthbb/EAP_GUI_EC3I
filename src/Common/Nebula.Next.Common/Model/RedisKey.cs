namespace Nebula.Next.Common.Model
{
    public enum RedisKey
    {
        /// <summary>
        /// 最新心跳包
        /// </summary>
        Basic_ServiceHeartBeat,
        /// <summary>
        /// 服务配置
        /// </summary>
        Basic_ServiceConfig,
        /// <summary>
        /// SECSFlow
        /// </summary>
        Basic_SfmList,
        /// <summary>
        /// EqpScnioMapping
        /// </summary>
        Basic_EqpScnioMapping,
        /// <summary>
        /// EqpHostMapping
        /// </summary>
        Basic_EqpHostMapping,
        /// <summary>
        ///  后台服务状态
        /// </summary>
        Basic_BgSvrStatus,
        /// <summary>
        /// EESMonitorEqpList
        /// </summary>
        Basic_EESMonitorEqpList,
        /// <summary>
        /// EqpStatusMapping
        /// </summary>
        Basic_EqpStatusMapping,
        /// <summary>
        /// 设备日志配置
        /// </summary>
        Basic_EAPLogConfig,
        /// <summary>
        /// Host消息路由
        /// </summary>
        Basic_HostRouter,
        /// <summary>
        /// EqpRMSMapping
        /// </summary>
        Basic_EqpRMSMapping,
        /// <summary>
        /// EqpFDCMapping
        /// </summary>
        Basic_EqpFDCMapping,
        /// <summary>
        /// 前道设备Wafer加工进程
        /// </summary>
        Basic_EqpWaferProcess,
        /// <summary>
        /// 设备当前作业Wafer实际捡起来的点
        /// </summary>
        Basic_WDIEPOS,
        /// <summary>
        /// 设备当前作业Wafer将移动到这个点
        /// </summary>
        Basic_WFRPOS,
        /// <summary>
        /// 需要SingalR推送历史点的客户端ID
        /// </summary>
        Basic_ClientIdPopSignalR,

        /// <summary>
        /// 报警缓存数据
        /// </summary>
        Cache_AlarmList,

        /// <summary>
        /// WEB_Query
        /// </summary>
        Cache_WEBQueryList,

        /// <summary>
        /// 设备缓存数据
        /// </summary>
        Cache_EqpList,

        Cache_EqpModelList,
        Cache_EqpConfigList,
        Cache_TabelNameList

    }
    public enum TopicKey
    {
        Cmd_DemoMsg,
        /// <summary>
        /// 配置信息更新
        /// </summary>
        Cmd_ConfigUpdate,
        /// <summary>
        /// 重新连接
        /// </summary>
        Cmd_EqpReConnect,
        /// <summary>
        /// 断开连接
        /// </summary>
        Cmd_EqpDisConnect,
        /// <summary>
        /// 配置SECS信息处理
        /// </summary>
        Cmd_SecsMsgWrapper,
        /// <summary>
        /// 定时信息处理
        /// </summary>
        Cmd_TimedExecut,
        /// <summary>
        /// 设备连接事件
        /// </summary>
        Event_EqpConnect,
        /// <summary>
        /// 设备断开连接事件
        /// </summary>
        Event_EqpDisConnect,
        /// <summary>
        /// 手动发送指令到EQP
        /// </summary>
        Cmd_ManualSendSecsMessage,
        /// <summary>
        /// Host路由信息更新
        /// </summary>
        Cmd_RouterUpdate,
        /// <summary>
        /// 热更新设备剧本或自动回复剧本
        /// </summary>
        Cmd_ScnioUpdate,
        /// <summary>
        /// 热更新 ValueConvertor
        /// </summary>
        Cmd_ValueConvertor,
        /// <summary>
        /// 设备信息更新
        /// </summary>
        Cmd_EqpUpdate,
        /// <summary>
        /// 设备连接状态
        /// </summary>
        Cmd_EqpConnectStatus,
        /// <summary>
        /// 机台作业Wafer捡起位置坐标
        /// </summary>
        Cmd_WaferInProcessDiePoints
    }

    public enum RedisColKey
    {
        Ifs_RabbitMQConfig,

        Ifs_WebServiceConfig
    }
}
