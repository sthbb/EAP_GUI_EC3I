/**
 *
 *   路由及拦截器, 拦截器主要用于身份验证
 *
 */

import masterPage from './views/masterPage'
import Router from "vue-router";
import Axios from "axios";
import local from './service/localData';
import api from './service/api';
import ept from './service/ept';
import devRouter from './devRouter'

//创建路由
const createRouter = () => new Router({
    // mode: 'history', // require service support
    scrollBehavior: () => ({y: 0}),
    routes: [
        {
            path: '/ssologin',
            name: 'ssologin',
            component: () => import('@/views/ssologin')
        },
        {
            path: '/404',
            name: 'e_404',
            component: () => import('@/views/404')
        },
        // {
        //     path: '/waferMapView',
        //     name: 'waferMapView',            
        //     component: masterPage,
        //     meta: {
        //         title: 'Wafer Map View'
        //     },
        //     children: [{
        //         path: '',
        //         component: () => import('@/views/waferMapManagement/WMMWaferMapView'),
        //         meta: {
        //             title: 'Wafer Map View'
        //         },
        //     }]
        // },
        {path: '*', redirect: '/ssologin'}
    ]
})
const router = createRouter()
//认证拦截器
router.beforeEach((to, from, next) => {
    //console.log("router to:", to.path, "router from", from.path)
    //认证拦截器, 如果在会话存储中没有找到Token,则认为没有登陆, 自动跳转登录页, 登陆后自动跳转回当前页.
    const noTokenRouters = ['/ssologin','/404','/waferMapView']
    // !noTokenRouters.includes(to.path)
    if (to.path !== '/ssologin') {
        let token = local.token.get();
        // console.log("get token..................", token)
        if (!token || token === '') {
            next({
                path: '/ssologin',
                query: {redirect: to.fullPath}  // 将跳转的路由path作为参数，登录成功后跳转到该路由
            })
        } else {
            Axios.defaults.headers.common['Authorization'] = token;
            next();
        }
    } else {
        //当访问ssologin页面时清空会话存储中的数据
        local.clearSession();
        api.delToken();
        router.matcher = createRouter().matcher;
        next();
    }
})
//Json转路由
let getMainRouter = function (data) {
    if(process.env.NODE_ENV === 'development'){
        data = data && data.concat(devRouter)
    }
    let childrenPath = [];
    for (let i in data) {
        //必须带有路径(views)及文件名(.vue)，只有这样，webpack打包时才会将vue文件一起打包。
        let component = () => import('@/views/' + data[i].view + '.vue')
        const item = {
            path: data[i].path,
            name: data[i].id,
            component: component,
            meta: {title: data[i].i18n}
        }
        childrenPath.push(item)
    }
    // 登陆后默认跳转首页eqpListenView
    let indexRouter = 'eqpListenView'
    // 若无首页权限，设置403提示页
    // if(!data.some((item)=>item.path === indexRouter)){ 
    //     childrenPath.push({
    //         path: `${'/'+indexRouter}`,
    //         name: '403',
    //         component: () => import('@/views/403.vue'),
    //         meta: {title: '403'}
    //     })        
    // } 
    return [{
        path: '/',
        redirect: `${'/'+indexRouter}`,
        component: masterPage,
        children: childrenPath
    }]
}
//登陆后按照当前用户的权限刷新路由
router.refreshRouter = function (data) {
    //清理当前路由
    router.matcher = createRouter().matcher;
    let mainRouter = getMainRouter(data);
    //console.log("refreshRouter", mainRouter)
    //router.options.routes = mainRouter;
    //添加路由
    router.addRoutes(mainRouter);
}
export default router
