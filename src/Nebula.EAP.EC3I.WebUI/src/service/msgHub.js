/**
 *
 *   消息中心.帮助转发订阅消息
 *
 */

import PubSub from 'pubsub-js'


export default {
    topic: {
        apiError: "apiError",
        waferFabrication: "waferFabrication"
    },
    sendApiError(e) {
        PubSub.publish(this.topic.apiError, e);
        //console.log('send:', this.topic.apiError, e);
    },
    listenApiError(cb) {
        PubSub.subscribe(this.topic.apiError, cb);
        //console.log('listen:', this.topic.apiError, cb);
    },
    sendWaferFabricationInfo(e) {
        PubSub.publish(this.topic.waferFabrication, e);
        //console.log('send:', this.topic.waferFabrication, e);
    },
    listenWaferFabricationInfo(cb) {
        PubSub.subscribe(this.topic.waferFabrication, cb);
        //console.log('listen:', this.topic.waferFabrication, cb);
    }
}