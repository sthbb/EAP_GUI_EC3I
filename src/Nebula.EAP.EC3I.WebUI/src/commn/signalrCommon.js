/**
 * Created by DingLiangLiang on 2020/9/1.
 */
'use strict';
import Vue from 'vue'
import * as signalR from '@microsoft/signalr'


export default {
    bus: new Vue(),
    install: function (Vue) {
        Vue.prototype.$signalR = this;
        Vue.prototype.$bus = this.bus;
        this.start(Vue);
    },
    connection: new signalR.HubConnectionBuilder()
        .withUrl('signalr/hubs')
        .configureLogging(signalR.LogLevel.Information)
        .withAutomaticReconnect([0, 2000, 5 * 1000, 10 * 1000, 30 * 1000, 60 * 1000, 120 * 1000, 120 * 1000, 120 * 1000])

        .build(),
    start: function (Vue) {
        this.connection.start().then(o => {
            console.log('SignalR connection connected')
            console.log(this.connection.state)
            this.bus.$emit('signalR_Status', this.connection.state)
        }).catch(err => console.error(err));

        this.connection.onclose(async error => {
            console.error('signalR connection closed. error: ', error)
            this.bus.$emit('signalR_Status', "Disconnected")
        });

        this.connection.onreconnected(connectionId => {
            console.log('SignalR connection reconnected');
            console.assert(this.connection.state === signalR.HubConnectionState.Connected)
            this.bus.$emit('signalR_Status', this.connection.state)
        });


    },
    invokeMethod: function (methodName, args) {
        this.connection.invoke(methodName, args).catch(err => console.error(err));
    },
    //加入ServiceMonitor组并订阅PerformanceInfo消息
    startServiceMonitorListener: function (groupName,funcName) {
        if (this.connection.state !== signalR.HubConnectionState.Connected) return;
        this.invokeMethod("JoinGroup", groupName);
        this.connection.off(funcName);
        this.connection.on(funcName, res => {
            this.bus.$emit(funcName, res)
        });
        console.log('add   ServiceMonitorListener');
    },
    stopServiceMonitorListener: function (groupName,funcName) {
        if (this.connection.state !== signalR.HubConnectionState.Connected) return;
        this.invokeMethod("LeveGroup", groupName);
        this.connection.off(funcName);
        console.log('stop   ServiceMonitorListener');
    }
}