using Microsoft.AspNetCore.SignalR;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class ChatHub : Hub
    {
        /// <summary>
        /// 无参构造
        /// </summary>
        public ChatHub() : base()
        {
        }
        /// <summary>
        /// 用来接收客户端发送到服务器的数据
        /// </summary>
        /// <param name="message"></param>
        /// <returns>
        ///  public async Task ReceiveMessage(string message)
        /// </returns>
        public void ReceiveMessage(string message)
        {
            var id = Context.ConnectionId;
            Trace.WriteLine($"Get Msg From {id}, msg:{message}");
            //  await Clients.All.SendAsync("ReceiveMessage", user, message)
        }

        /// <summary>
        /// 加入组
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            Trace.WriteLine($"Client{Context.ConnectionId} Join Group:{groupName}");
            //  await Clients.All.SendAsync("ReceiveMessage", user, message)
        }


        /// <summary>
        /// 离开组
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public async Task LeveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            Trace.WriteLine($"Client{Context.ConnectionId} Leave Group:{groupName}");
            //  await Clients.All.SendAsync("ReceiveMessage", user, message)
        }

         
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Task OnConnectedAsync()
        {

            // 在这添加你的代码.   
            // 例如:在一个聊天程序中,记录当前连接的用户ID和名称,并标记用户在线.
            // 在该方法中的代码完成后,通知客户端建立连接,客户端代码
            // start().done(function(){//你的代码})
            return base.OnConnectedAsync();
        }
        /// <summary>
        /// 客户端断开连接后调用
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        public override Task OnDisconnectedAsync(Exception exception)
        {

            // 在这添加你的代码.
            // 例如: 标记用户离线 
            // 删除连接ID与用户的关联.
            return base.OnDisconnectedAsync(exception);
        }
    }
    /// <summary>
    /// Signalr扩展方法
    /// </summary>
    public static class ExtendSignalR
    {
        /// <summary>
        /// 向特定组发送消息
        /// </summary>
        /// <typeparam name="THub"></typeparam>
        /// <typeparam name="M"></typeparam>
        /// <param name="hub"></param>
        /// <param name="groupName"></param>
        /// <param name="method"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static async Task SendToGroupAsync<THub, M>(this IHubContext<THub> hub, 
            GroupName groupName, MethodName method, M msg) where THub : Hub
        {
            var entity = new GroupMsgEntity<M>() { GroupName = groupName.ToString(), MethodName = method.ToString(), Message = msg };

            await hub.Clients.Groups(entity.GroupName).SendAsync(entity.MethodName, JsonConvert.SerializeObject(entity));
        }

        /// <summary>
        /// 向特定组发送消息（自定义组名）
        /// </summary>
        /// <typeparam name="THub"></typeparam>
        /// <typeparam name="M"></typeparam>
        /// <param name="hub"></param>
        /// <param name="groupName"></param>
        /// <param name="method"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static async Task SendToGroupAsync<THub, M>(this IHubContext<THub> hub, 
            string groupName, MethodName method, M msg) where THub : Hub
        {
            if (string.IsNullOrEmpty(groupName)) throw new ArgumentNullException(nameof(groupName), "组名不能为空!");
            var entity = new GroupMsgEntity<M>() { GroupName = groupName.ToString(), MethodName = method.ToString(), Message = msg };

            await hub.Clients.Groups(entity.GroupName).SendAsync(entity.MethodName, JsonConvert.SerializeObject(entity));
        }

        /// <summary>
        /// 向特定客户端发送消息
        /// </summary>
        /// <typeparam name="THub"></typeparam>
        /// <typeparam name="M"></typeparam>
        /// <param name="hub"></param>
        /// <param name="clientId"></param>
        /// <param name="method"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static async Task SendToClientAsync<THub, M>(this IHubContext<THub> hub, 
            string clientId, MethodName method, M msg) where THub : Hub
        {
            var entity = new GroupMsgEntity<M>() { GroupName = "", MethodName = method.ToString(), Message = msg };

            await hub.Clients.Client(clientId).SendAsync(entity.MethodName, JsonConvert.SerializeObject(entity));
        }

        /// <summary>
        /// 向特定组中的除了某个客户端之外的其他客户端发送消息
        /// </summary>
        /// <typeparam name="THub"></typeparam>
        /// <typeparam name="M"></typeparam>
        /// <param name="hub"></param>
        /// <param name="groupName"></param>
        /// <param name="exceptClientId"></param>
        /// <param name="method"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static async Task SendToGroupExceptClientAsync<THub, M>(this IHubContext<THub> hub, 
            string groupName, string exceptClientId, MethodName method, M msg) where THub : Hub
        {
            if (string.IsNullOrEmpty(groupName)) throw new ArgumentNullException(nameof(groupName), "组名不能为空!");
            var entity = new GroupMsgEntity<M>() { GroupName = groupName.ToString(), MethodName = method.ToString(), Message = msg };
             
            await hub.Clients.GroupExcept(entity.GroupName, exceptClientId).SendAsync(entity.MethodName, JsonConvert.SerializeObject(entity));
        }

    }
    /// <summary>
    /// 主名称
    /// </summary>
    public enum GroupName
    {
        /// <summary>
        /// 
        /// </summary>
        ServiceMonitor,

        /// <summary>
        /// 
        /// </summary>
        LogRealTimeMonitor,

        /// <summary>
        /// 
        /// </summary>
        CommandCenterMonitor,

        /// <summary>
        /// 
        /// </summary>
        FabEqpMonitor
    }
    /// <summary>
    /// 方法名称
    /// </summary>
    public enum MethodName
    {
        /// <summary>
        /// 
        /// </summary>
        PerformanceInfo,

        /// <summary>
        /// 
        /// </summary>
        RealTimeLogData,

        /// <summary>
        /// 
        /// </summary>
        CommandCenterData,

        /// <summary>
        /// 
        /// </summary>
        GreenRateData,

        /// <summary>
        /// 
        /// </summary>
        GreenRateDataDay,

        /// <summary>
        /// 
        /// </summary>
        AlarmCountData,

        /// <summary>
        /// 
        /// </summary>
        CheckFailData,

        /// <summary>
        /// 
        /// </summary>
        EffData,

        /// <summary>
        /// 
        /// </summary>
        MtbaData,

        /// <summary>
        /// 
        /// </summary>
        AllOeeData,

        /// <summary>
        /// 
        /// </summary>
        OutPut,

        /// <summary>
        /// 
        /// </summary>
        FabEqp,

        /// <summary>
        /// 指定机台正在作业的Wafer 点的位置（移、捡）
        /// </summary>
        WaferInProcessWithDiePoints
    }
    class GroupMsgEntity<M>
    {
        public string GroupName { get; set; }
        public string MethodName { get; set; }
        public M Message { get; set; }
        public DateTime SendTime { get; set; } = DateTime.Now;
    }
}
