import Vue from 'vue'
import Router from 'vue-router'
import 'normalize.css/normalize.css' // A modern alternative to CSS resets
import '@/styles/index.scss' // global css
import i18n from './commn/i18n'
import ElementUI from './commn/element'
import VXETable from './commn/vxe-table'
import VEcharts from './commn/echarts'
import signal from './commn/signalrCommon'
import CommonUtils  from './commn/CommonUtils'

import dateUtils from './service/DateUtils'
import StringIsNull from './service/stringNullOrWhiteSpace'
// import jsftp from 'jsftp'

import iconPicker from './component/iconPicker';//图标选择器
import extensionService from './service/extensionService'
import App from './App'
import router from './ssorouter'
import local from './service/localData'
import { keyword } from 'chalk'
import VueDraggableResizable from "vue-draggable-resizable";
import global_ from './component/Global'

import VueKonva from 'vue-konva';
import Editor from 'vue2-ace-editor';
import CKEditor from '@ckeditor/ckeditor5-vue2';
 
Vue.use(VueKonva);



//刷新时读取会话存储中的路由表
let user = local.user.get();
//console.log(user)
if (user && user.router) {
    router.refreshRouter(user.router)
}


Vue.use(Router);
Vue.use(ElementUI);
Vue.use(VXETable);
Vue.use(VEcharts);
Vue.prototype.$ELEMENT ={
    size: 'small'
}

Vue.use(iconPicker);
Vue.use(extensionService);
Vue.use(signal);
Vue.use(CommonUtils);
Vue.use(StringIsNull);
Vue.use(VueDraggableResizable);
Vue.config.productionTip = false;
Vue.prototype.GLOBAL = global_;
Vue.use(Editor)
Vue.use(CKEditor)

new Vue({
    i18n,
    el: '#app',
    router,
    render: h => h(App),
    mounted: function () {
        let lang = this.$storage.lang.get();
        if (!lang) {
            lang = this.$api.lang.zh_CN;
            this.$storage.lang.set(lang);
        }
        this.$api.lang.setLanguage(lang, i18n);
    }
})
