/**
 *
 *   API中心, 所有API都应该在这里定义.
 *
 */

import Axios from "axios";
import router from "../router"
import i18n from '../commn/i18n'
import el from 'element-ui'
import qs from 'qs'

import enEl from 'element-ui/lib/locale/lang/en'
import cnEl from 'element-ui/lib/locale/lang/zh-CN'
import koEl from 'element-ui/lib/locale/lang/ko'
import cnVX from 'vxe-table/lib/locale/lang/zh-CN'
import enVX from 'vxe-table/lib/locale/lang/en-US'

import storage from './localData'
import id from "element-ui/src/locale/lang/id";

Axios.defaults.baseURL = "api/"
// Axios.defaults.baseURL = "http://192.168.1.12:55001/api/"
Axios.defaults.headers.post['Content-Type'] = 'application/json';

let loadinginstace
Axios.interceptors.request.use(
    config => {
        // element ui Loading方法
        let requestUrl = config.url
        let queryParams = queryParse(requestUrl.slice(requestUrl.indexOf('?')))
        if (!!!queryParams.unLoad) {
            loadinginstace = el.Loading.service({
                lock: true,
                text: 'Loading',
                spinner: 'el-icon-loading',
                background: 'rgba(0, 0, 0, 0.3)',
                customClass: "osloading",
                fullscreen: true
            });
        }
        return config
    },
    error => {
        loadinginstace.close()
        el.Notification.error({
            title: i18n.t('a_error'),
            message: i18n.t('a_error_checknetwork ')
        });
        return Promise.reject(error)
    }
);

Axios.interceptors.response.use(
    response => {
        loadinginstace.close()
            // 如果返回的状态码为200，说明接口请求成功，可以正常拿到数据
            // 否则的话抛出错误
        if (response.status === 200) {
            return Promise.resolve(response);
        } else {
            return Promise.reject(response);
        }
    },
    // 服务器状态码不是2开头的的情况
    // 这里可以跟你们的后台开发人员协商好统一的错误状态码
    // 然后根据返回的状态码进行一些操作，例如登录过期提示，错误提示等等
    // 下面列举几个常见的操作，其他需求可自行扩展
    error => {
        loadinginstace.close();

        if (error.response.status) {
            switch (error.response.status) {
                //400 密码错误
                case 400:
                    el.Notification.error({
                        title: i18n.t('a_error'),
                        message: error.response.data ? error.response.data : i18n.t('a_error_400')
                    });
                    break;
                    // 401: 需要身份验证或凭证(未认证或认证已过期)
                case 401:
                    el.Notification.error({
                        title: i18n.t('a_error'),
                        message: i18n.t('a_error_401')
                    });
                    // 只有在当前路由不是登录页面才跳转
                    window.location.href=storage.platformHomeUrl;
                    // router.currentRoute.name !== "/ssologin" &&
                    // router.replace({
                    //     path: "ssologin",
                    //     query: { redirect: router.currentRoute.path },
                    // });
                    break;
                    // 403 用户已经认证，但是没有足够的权限来访问资源
                case 403:
                    el.Notification.error({
                        title: i18n.t('a_error'),
                        message: i18n.t('a_error_403')
                    });
                    break;
                    // 404请求不存在
                case 404:
                    el.Notification.error({
                        title: i18n.t('a_error'),
                        message: i18n.t('a_error_404')
                    });
                    break;
                case 500:
                    el.Notification.error({
                        title: i18n.t('a_error'),
                        message: i18n.t('a_error_500')
                    });
                    break;
                    // 其他错误，直接抛出错误提示
                default:
                    console.log(error.response.data);
            }
            return Promise.reject(error.response);
        }
    }
);
let createURL = function(param) {
    let urlTmp = '';
    for (let key in param) {
        urlTmp += ('&' + key + "=" + param[key]);
    }
    return urlTmp.substr(1).replace(' ', '');
}
//转换请求参数方法
let queryParse = function (queryStr) {
    var res = {}
    new URLSearchParams(queryStr).forEach((v, k) => (res[k] = v))
    return res
  }
  //获取get请求参数url
let getParamUrl=function (url,paraName,paraValue){
    if(!paraValue)
    {
        return url;
    }
    if(url.indexOf('?')>0)
    {
        url+='&'+paraName+'='+paraValue;
    }
    else
    {
        url+='?'+paraName+'='+paraValue
    }
    return url;
}
export default {

    setToken(token) {
        //console.log('set token api', token);
        Axios.defaults.headers.common['Authorization'] = token;
    },
    delToken() {
        Axios.defaults.headers.common['Authorization'] = "";
    },
    lang: {
        en_US: "en_US",
        ko: "ko",
        zh_CN: "zh_CN",
        setEn() {
            this.setLanguage(this.en_US);
        },
        setCn() {
            this.setLanguage(this.zh_CN);
        },
        setKo() {
            this.setLanguage(this.ko);
        },
        setLanguage(lang) {
            let other = {};
            switch (lang) {
                case this.en_US:
                    other = Object.assign(enVX, enEl)
                    break;
                case this.ko:
                    other = Object.assign(enVX, koEl) //xeTable暂时没有韩语语言包，用英语代替
                    break;
                case this.zh_CN:
                default:
                    other = Object.assign(cnVX, cnEl)
                    break;
            }
            Axios.get('/Auth/GetI18n?lang=' + lang)
                .then(response => {
                    i18n.setLocaleMessage(lang, Object.assign(response.data, other));
                    i18n.locale = lang;
                    storage.lang.set(lang);
                });
        },
    },
    EAP_ENUM: { //获取枚举
        Query(ENUM_ID) {
            return Axios.get('/EapEnum/Query?ENUM_ID=' + ENUM_ID)
        }
    },
    //wafer
    BIN_COLOR: {
        Query(roule_id, bin_key) {
            return Axios.get('/WaferMap/GetAllBinColorInfo?roule_id=' + roule_id + '&bin_key=' + bin_key)
        },
        QueryDet(data) {
            return Axios.get('/WaferMap/GetBinColorbyroule_id?roule_id=' + data)
        },
        Insert(data) {
            return Axios.post('/WaferMap/Insertbincolor', data);
        },
        Inserts(data) {
            return Axios.post('/WaferMap/Insertsbincolor', data);
        },
        Delete(data) {
            return Axios.post('/WaferMap/Deletebincolor', data);
        },
        Deletes(data) {
            return Axios.post('/WaferMap/Deletesbincolor', data);
        },
        Update(data) {
            return Axios.post('/WaferMap/Updatebincolor', data);
        },
        Updates(data) {
            return Axios.post('/WaferMap/Updatesbincolor', data);
        },
        
    },
    comm: { //获得菜单
        getMenuList() {
            return Axios.get('/Auth/GetMenuList');
        }, //登录
        login(uid, pwd) {
            return Axios({
                method: 'post',
                url: '/Auth/Login',
                data: {
                    uid: uid,
                    pwd: pwd
                }
            })
        },

        //从配置文件读取OAuth登录的Url
        getOpenAuthLoginUrl(){
            return Axios.get(`/Auth/GetOpenAuthLoginUrl`);
        },
        //获取token和信息
        getTokenAndInfo(code){
            return Axios.get(`/Auth/OpenAuthenticate?code=${code}`);
        },


        //获得路由
        getRouter() {
            return Axios.get('/Auth/GetRouter');
        },
        // 获取当前时间，day为number，getDay(-1):昨天的日期;getDay(0):今天的日期;getDay(1):明天的日期;【以此类推】
        getDay(day) {
            let today = new Date();
            let targetday_milliseconds = today.getTime() + 1000 * 60 * 60 * 24 * day;
            today.setTime(targetday_milliseconds); //注意，这行是关键代码

            let tYear = today.getFullYear();
            let tMonth = today.getMonth();
            let tDate = today.getDate();
            tMonth = this.doHandleMonth(tMonth + 1);
            tDate = this.doHandleMonth(tDate);
            return tYear + "-" + tMonth + "-" + tDate;
        },
        doHandleMonth(month) {
            let m = month;
            if (month.toString().length == 1) {
                m = "0" + month;
            }
            return m;
        },
        getDateDiff(startDate, endDate) {
            let startTime = new Date(Date.parse(startDate.replace(/-/g, "/"))).getTime();
            let endTime = new Date(Date.parse(endDate.replace(/-/g, "/"))).getTime();
            let dates = Math.abs((startTime - endTime)) / (1000 * 60 * 60 * 24);
            return dates;
        },
        getCompareDate(startDate, endDate) {
            let startTime = new Date(Date.parse(startDate.replace(/-/g, "/"))).getTime();
            let endTime = new Date(Date.parse(endDate.replace(/-/g, "/"))).getTime();
            return (startTime > endTime);
        },
        GetAllEapFacIdFromEnumDef() {
            return Axios.get('/Common/GetAllEapFacIdFromEnumDef');
        },
        GetEqpFacId(eqpType,modelId,facId) {
            return Axios.get('/Common/GetEqpFacId', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    facId: facId
                }
            })
        }
    },
    Common: {

        getdata(eqpType, modelId, facId) {
            return Axios.get('EqpListen/GetTMSQueryData?unLoad=true&eqpType=' + eqpType + '&modelId=' + modelId + '&facId=' + facId);
        },
        SearchOEE_TMS(eqpType,modelId,facId){
            return Axios.get('EqpListen/SearchOEE_TMS?unLoad=true&eqpType='+eqpType+'&modelId='+modelId+'&facId='+facId);
        },
        getEqpType() {
            return Axios.get('Common/GetEqpType');
        },
        getEqpTypeByFacId(facId) {
            return Axios.get('Common/GetEqpTypeByFacId?facId=' + facId);
        },
        getEqpFactory() {
            return Axios.get('Common/GetEqpFactory');
        },
        getAllEqpTypeInfo() {
            return Axios.get('Common/GetAllEqpTypeInfo');
        },
        getAllEqpIdInfo(eqpType,modelId) {
            return Axios.get('Common/GetAllEqpIdInfo?eqpType=' + eqpType + '&modelId=' + modelId)
        },
        getFactory() {
            return Axios.get('Common/GetFactory');
        },
        getEqpAlarmLevel() {
            return Axios.get('Common/GetEqpAlarmLevel');
        },
        getEqpModelByType(eqpType) {
            return Axios.get('Common/GetEqpModelByType?eqpType=' + eqpType)
        },
        getEqpModelByTypeByFacId(facId, eqpType) {
            return Axios.get('Common/GetEqpModelByTypeByFacId?facId=' + facId + '&eqpType=' + eqpType)
        },
        getEqpId(facId, eqpType, modelId) {
            return Axios.get('Common/GetEqpId?facId=' + facId + '&eqpType=' + eqpType + '&modelId=' + modelId)
        },
        getEqpTree() {
            return Axios.get('Common/GetEqpTree')
        },
        getComboRuleId(){
            return Axios.get('Common/GetComboRuleId')
        },
        getComboCustId(){
            return Axios.get('Common/GetComboCustId')
        }
    },
    systemManagement: {
        downLoad() {
            return Axios.get('/SystemManagement/downLoadManual', { responseType: 'blob' });
        },
        changepwd(data) {
            return Axios.post('/SystemManagement/ChangePwd', data);
        },
        getMenuType() {
            return Axios.get('/SystemManagement/GetMenuType');
        },
        //菜单管理页面
        getAllMenu() {
            return Axios.get('/SystemManagement/GetAllMenue');
        },
        saveMenu(data) {
            return Axios.post('/SystemManagement/SaveMenue', data);
        },
        DelMenu(data) {
            return Axios.post('/SystemManagement/DelMenue', data);
        },
        getUserByUserId(userId) {
            return Axios.get('/SystemManagement/GetUserByUserId?userId=' + userId);
        },
        //权限管理页面
        getAllUser() {
            return Axios.get('/SystemManagement/GetAllUser');
        },
        getAllUserPage(paramData) {
            let url='/SystemManagement/GetAllUserPage?currentPage=' + paramData.currentPage + '&pageSize=' + paramData.pageSize;
            if(paramData.userId)
            {
                url+='&userId=' + paramData.userId;
            }
            if(paramData.facId)
            {
                url+='&facId=' + paramData.facId;
            }
            if(paramData.deptId)
            {
                url+='&deptId=' + paramData.deptId;
            }
            if(paramData.userGroupId)
            {
                url+='&userGroupId=' + paramData.userGroupId;
            }
            return Axios.get(url);
        },
        getAllUserGroup() {
            return Axios.get('/SystemManagement/GetAllUserGroup');
        },
        getGroupList() {
            return Axios.get('/SystemManagement/GetAllGroupId');
        },
        getUserPermission(data) {
            return Axios.get('/SystemManagement/GetPermissionTree?user_id=' + data);
        },
        getUserGroupPermission(data) {
            return Axios.get('/SystemManagement/getUserGroupPermission?group_id=' + data);
        },
        saveUserPermission(data, userId) {
            return Axios.post('/SystemManagement/SavePermissionTree', { PermissionList: data, UserId: userId });
        },
        saveUserGroupPermission(data, groupId) {
            return Axios.post('/SystemManagement/SaveGroupPermissionTree', { PermissionList: data, GroupId: groupId });
        },
        saveUserGroup(data) {
            return Axios.post('/SystemManagement/SaveUserGroup', data);
        },
        saveNewUser(data) {
            return Axios.post('/SystemManagement/SaveNewUser', data);
        },
        delUser(data) {
            return Axios.post('/SystemManagement/DelUser', data);
        },
        delGroup(data) {
            return Axios.post('/SystemManagement/DelGroup', data);
        },
        //多语言管理
        getAllI18n() {
            return Axios.get('/SystemManagement/GetAllI18n');
        },
        getI18nByPage(codeOrName, Page, Size) {
            return Axios.get('/SystemManagement/GetI18nByPage?codeOrName=' + codeOrName + "&Page=" + Page + "&Size=" + Size);
        },
        saveI18n(data) {
            return Axios.post('/SystemManagement/SaveI18n', data);
        },
        delI18n(data) {
            return Axios.post('/SystemManagement/DelI18n', data);
        },
        //日志
        getFileList() {
            return Axios.get('/LogFile/GetFileList');
        },
        getLogData(data) {
            return Axios.get('/LogFile/GetLogData?logFileName=' + data);
        },
        delLogFile(data) {
            return Axios.get('/LogFile/DelLogFile?logFileName=' + data);
        },
        getCurrentProcessID() {
            return Axios.get('/SystemManagement/GetCurrentProcessID');
        },
        getAllEqpModelApproverLinkEapModel(modelType, modelId) {
            return Axios.get('/SystemManagement/getAllEqpModelApproverLinkEapModel?modelType=' + modelType + '&modelId=' + modelId);
        },
        saveEqpModelApprover(eapModelApprover) {
            return Axios.post('/SystemManagement/SaveEqpModelApprover', eapModelApprover);
        },
        GetEnumDefValFull(enumId, start, slen) {
            return Axios.get('/SystemManagement/GetEnumDefValFull?enumId=' + enumId + '&start=' + start + '&slen=' + slen)
        },
        GetEnumIds() {
            return Axios.get('/SystemManagement/GetEnumIds')
        },
        SaveEnumDefVal(data) {
            return Axios.post('/SystemManagement/SaveEnumDefVal', data);
        },
        EditEnumDefVal(data) {
            return Axios.post('/SystemManagement/EditEnumDefVal', data);
        },
        delEnumDefVal(data) {
            return Axios.post('/SystemManagement/DelEnumDefVal', data);
        },
        //查询开关配置数据
        getSwitchConfigs(switchId,switchName) {
            let url='/SystemManagement/GetSwitchConfigs';
            if(switchId)
            {
                url+='?switchId='+switchId;
            }
            if(url.indexOf('?')>0)
            {
                if(switchName)
                {
                    url+='&switchName='+switchName;
                }
            }
            else
            {
                if(switchName)
                {
                    url+='?switchName='+switchName;
                }
            }
            return Axios.get(url);
        },
        //保存开关配置
        saveSwitchConfig(data) {
            return Axios.post('/SystemManagement/SaveSwitchConfig', data);
        },
        //删除开关配置
        delSwitchConfig(switchId) {
            return Axios.get('/SystemManagement/DelSwitchConfig?switchId='+switchId);
        },
        //获取开关配置选项
        getSwitchConfigOptions(){
            return Axios.get('/SystemManagement/GetSwitchConfigOptions');
        },

        //获取用户组选项数据
        getUserGroupOptions(){
            return Axios.get('/SystemManagement/GetUserGroupOptions');
        },
        //获取已选择的人员分配
        getCheckedEqp(userId,configType)
        {
            return Axios.get('/SystemManagement/GetCheckedEqp?userid='+userId+'&configType='+configType);
        },
        //保存人员分配
        saveUserEqpConfig(data)
        {
            return Axios.post('/SystemManagement/SaveUserEqpConfig', data);
        },
        //查询FTP配置数据
        getFtpConfigs(queryData) {
            let url='/SystemManagement/GetFtpConfigs';
            url=getParamUrl(url,'ftpId',queryData.ftpId);
            url=getParamUrl(url,'ftpName',queryData.ftpName);
            url=getParamUrl(url,'ip',queryData.ip);
            url=getParamUrl(url,'userName',queryData.userName);
            url=getParamUrl(url,'path',queryData.path);
            return Axios.get(url);
        },
        //保存FTP配置
        saveFtpConfig(data) {
            return Axios.post('/SystemManagement/SaveFtpConfig', data);
        },
        //删除FTP配置
        delFtpConfig(ftpId) {
            return Axios.get('/SystemManagement/DelFtpConfig?ftpId='+ftpId);
        },
        //获取Ftp配置选项
        getFtpConfigOptions(){
            return Axios.get('/SystemManagement/GetFtpConfigOptions');
        },
        //保存设备FTP配置
        saveEqpFtpConfig(data) {
            return Axios.post('/SystemManagement/SaveEqpFtpConfig', data);
        },
        //获取已绑定指定FTP的设备
        getFtpEqps(ftpId)
        {
            return Axios.get('/SystemManagement/GetEqpIds?ftpId='+ftpId);
        },
    },
    eqpManagement: {
        //设备管理页面
        getAllEqpType() {
            return Axios.get('/EqpManagement/GetAllEqpStation');
        },
        GetPartEqpStation() {
            return Axios.get('/EqpManagement/GetPartEqpStation');
        },
        getAllEqpTypeInFact() {
            return Axios.get('/EqpManagement/GetAllEqpTypeInFact');
        },
        getAllEqpIdInFact(eqpType, modelId) {
            return Axios.get('/EqpManagement/GetAllEqpIdInFact?eqpType=' + eqpType + '&modelId=' + modelId);
        },
        getAllEqpModelInFact(eqpType) {
            return Axios.get('/EqpManagement/GetAllEqpModelInFact?eqpType=' + eqpType);
        },
        getAllEqpModel(eqpType) {
            return Axios.get('/EqpManagement/GetAllEqpModel?eqpType=' + eqpType);
        },
        getAllFacID(facID) {
            return Axios.get('/EqpManagement/GetAllFacID?facID=' + facID);
        },
        getAllEqpTypeInfo(eqpType) {
            
            return Axios.get('/EqpManagement/GetAllEqpTypeInfo?eqpType=' + eqpType);
        },
        getAllEqpStationInfo(eqpType) {

            return Axios.get('/EqpManagement/GetAllEqpStationInfo?eqpType=' + eqpType);
        },
        getOvenModeId() {
            return Axios.get('/EqpManagement/GetOvenModeId');
        },
        getAllEqpParamId(modelId) {
            return Axios.get('/EqpManagement/GetAllEqpParamId?modelId=' + modelId);
        },
        getAllEqpParamType(queryVersion) {
            return Axios.get('/EqpManagement/GetAllEqpParamType?queryVersion=' + queryVersion);
        },
        //参数类型随设备类型改变
        GetParamTypeByModelId(modelId,paraId) {
            return Axios.get('/EqpManagement/GetParamTypeByModelId?modelId=' + modelId + '&paraId=' +paraId );
        },
         //参数类型随设备类型改变
         GetParamGroupTypeByModelId(modelId) {
            return Axios.get('/EqpManagement/GetParamGroupTypeByModelId?modelId=' + modelId);
        },
        getProdTypeList() {
            return Axios.get('/EqpManagement/GetProdTypeList');
        },
        getParamGroupList(modelId) {
            return Axios.get('/EqpManagement/GetParamGroupList?modelId=' + modelId);
        },
        getRecipeIDList(modelId) {
            return Axios.get('/EqpManagement/GetRecipeIDList?modelId=' + modelId);
        },
        getRecipeStateList() {
            return Axios.get('/EqpManagement/GetRecipeStateList');
        },
        getOvenRecipeID(modelId) {
            return Axios.get('/EqpManagement/GetOvenRecipeID?modelId=' + modelId);
        },
        getAbnormalSpec() {
            return Axios.get('/EqpManagement/GetAbnormalSpec');
        },
        getAllEqpInfo(eqpType, eqpModel) {
            return Axios.get('/EqpManagement/GetAllEqpInfo?eqpType=' + eqpType + '&eqpModel=' + eqpModel);
        },
        getAllEqpConfig(eqpId) {
            return Axios.get('/EqpManagement/GetAllEqpConfig?eqpId=' + eqpId);
        },
        getAllEqpControlAddress(eqpId, modelId) {
            return Axios.get('/EqpManagement/GetAllEqpControlAddress?eqpId=' + eqpId + '&modelId=' + modelId);
        },
        getEqpParamGroup(eqpType, modelId, eqpParamType) {
            let reqUrl='/EqpManagement/GetEqpParamGroup?eqpType=' + eqpType + '&modelId=' + modelId;
            if(eqpParamType)
            {
                reqUrl+='&paramType=' + eqpParamType;
            }
            return Axios.get(reqUrl);
        },
        GetEQPHistList(data) {
            return Axios.post('/EqpManagement/GetEQPHistList', data);
        },
        GetAlarmHistList(data) {
            return Axios.post('/EqpManagement/GetAlarmHistList', data);
        },
        getAllEqpParamInfo(eqpType, modelId, paramId, paramType, paramMode) {
            let dataPost = {
                'EQP_TYPE': eqpType,
                'MODEL_ID': modelId,
                'PARA_ID': paramId,
                'PARA_TYPE': paramType,
                'PARA_MODE': paramMode,
            };
            return Axios.post('/EqpManagement/GetAllEqpParamInfo', dataPost);
        }, 
        updateEqpUpgradeHist(data){
            return Axios.post('/EqpManagement/updateEqpUpgradeHist', data);
        },
        GetPartSoftVersion(modelId,eqpId){
            return Axios.get('/EqpManagement/GetPartSoftVersion?modelId=' + modelId + '&eqpId=' + eqpId);
        },
        //导入参数
        ImportEqpParamInfo(file)
        {
            const formData=new FormData();
            formData.append("upFile",file);
            return Axios.post('/EqpManagement/ImportEqpParamInfo', formData,{
                'Content-Type': 'multipart/form-data',
            });
        },
        getAllEqpParamScaleInfo(eqpType, modelId, eqpId, prodType, recipeId, paramType, paramGroup, paramId) {
            let dataPost = {
                'EQP_TYPE': eqpType,
                'MODEL_ID': modelId,
                'EQP_ID': eqpId,
                'PROD_TYPE': prodType,
                'RECIPE_ID': recipeId,
                'PARA_TYPE': paramType,
                'PARA_GROUP': paramGroup,
                'PARA_ID': paramId
            };
            return Axios.post('/EqpManagement/GetAllEqpParamScale', dataPost);
        },
        getRecipeParamData(modelId,currPage,pagesize) {
            return Axios.get('/EqpManagement/GetRecipeParamData?modelId=' + modelId+'&currPage='+currPage+'&pagesize='+pagesize);
        },
        getRecipeIDData(modelId) {
            return Axios.get('/EqpManagement/GetRecipeIDData?modelId=' + modelId);
        },
        getAutoRecipeParamList(eqpType, modelId) {
            return Axios.get('/EqpManagement/GetAutoRecipeParamList?eqpType=' + eqpType + '&modelId=' + modelId);
        },
        getRecipeParamGroupList(modelId, paramType) {
            return Axios.get('/EqpManagement/GetRecipeParamGroupList?modelId=' + modelId + '&paramType=' + paramType);
        },
        getAlarmAttrList(modelId) {
            return Axios.get('/EqpManagement/GetAlarmAttrList?modelId=' + modelId);
        },
        getAlarmSpec(eqpType, modelId, eqpId) {
            return Axios.get('/EqpManagement/GetAlarmSpec?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId);
        },
        getAlarmSpecDefine(dataPost) {
            return Axios.post('/EqpManagement/GetAlarmSpecDefine', dataPost);
        },
        getOvenData(modelId, recipeId) {
            return Axios.get('/EqpManagement/GetOVENData?modelId=' + modelId + '&recipeId=' + recipeId);
        },
        getAbnormalRecordList(facId, eqpId, modelId, abnormalType, workFlow, eventTimeStart, eventTimeEnd, RN, pageCount) {
            let dataPost = {
                'FAC_ID': facId,
                'EQP_ID': eqpId,
                'MODEL_ID': modelId,
                'ABNORMAL_TYPE': abnormalType,
                'WORK_FLOW': workFlow,
                'EVENT_TIME_START': eventTimeStart,
                'EVENT_TIME_END': eventTimeEnd,
                'CURR_PAGE': RN,
                'PAGE_SIZE': pageCount
            };
            return Axios.post('/EqpManagement/GetAbnormalRecordList', dataPost);
        },
        getAbnormalRecordListExportData(facId, eqpId, modelId, abnormalType, workFlow, eventTimeStart, eventTimeEnd) {
            let dataPost = {
                'FAC_ID': facId,
                'EQP_ID': eqpId,
                'MODEL_ID': modelId,
                'ABNORMAL_TYPE': abnormalType,
                'WORK_FLOW': workFlow,
                'EVENT_TIME_START': eventTimeStart,
                'EVENT_TIME_END': eventTimeEnd
            };
            return Axios.post('/EqpManagement/GetAbnormalRecordListExportData', dataPost);
        },
        getRecipeParaCheckHistList(modelId, isResult, eqpId, recipeId, recipeVer, paramId, paramType, eventTimeStart, eventTimeEnd, RN, pageCount) {
            let dataPost = {
                'MODEL_ID': modelId,
                'IS_RESULT': isResult,
                'EQP_ID': eqpId,
                'RECIPE_ID': recipeId,
                'RECIPE_VER': recipeVer,
                'PARA_ID': paramId,
                'PARA_TYPE': paramType,
                'EVENT_TIME_START': eventTimeStart,
                'EVENT_TIME_END': eventTimeEnd,
                'RN': RN,
                'PAGE_COUNT': pageCount
            };
            return Axios.post('/EqpManagement/GetRecipeParaCheckHistList', dataPost);
        },
        getRecipeParaCheckHistListExportData(modelId, isResult, eqpId, recipeId, recipeVer, paramId, paramType, eventTimeStart, eventTimeEnd) {
            let dataPost = {
                'MODEL_ID': modelId,
                'IS_RESULT': isResult,
                'EQP_ID': eqpId,
                'RECIPE_ID': recipeId,
                'RECIPE_VER': recipeVer,
                'PARA_ID': paramId,
                'PARA_TYPE': paramType,
                'EVENT_TIME_START': eventTimeStart,
                'EVENT_TIME_END': eventTimeEnd
            };
            return Axios.post('/EqpManagement/GetRecipeParaCheckHistListExportData', dataPost);
        },
        getRecipeHistList(modelId, eqpId, recipeId, recipeVer, recipeState, eventName, eventTimeStart, eventTimeEnd, currPage, pageSize) {
            let dataPost = {
                'MODEL_ID': modelId,
                'EQP_ID': eqpId,
                'RECIPE_ID': recipeId,
                'RECIPE_VER': recipeVer,
                'RECIPE_STATE': recipeState,
                'EVENT_NAME': eventName,
                'EVENT_TIME_START': eventTimeStart,
                'EVENT_TIME_END': eventTimeEnd,
                'CURR_PAGE': currPage,
                'PAGE_SIZE': pageSize
            };
            return Axios.post('/EqpManagement/GetRecipeHistList', dataPost);
        },
        getRecipeHistListExportData(modelId, eqpId, recipeId, recipeVer, recipeState, eventName, eventTimeStart, eventTimeEnd) {
            let dataPost = {
                'MODEL_ID': modelId,
                'EQP_ID': eqpId,
                'RECIPE_ID': recipeId,
                'RECIPE_VER': recipeVer,
                'RECIPE_STATE': recipeState,
                'EVENT_NAME': eventName,
                'EVENT_TIME_START': eventTimeStart,
                'EVENT_TIME_END': eventTimeEnd
            };
            return Axios.post('/EqpManagement/GetRecipeHistListExportData', dataPost);
        },
      
        saveOrUpdateEqpModel(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpModel', row);
        },
        saveOrUpdateFACTORY(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateFACTORY', row);
        },
        saveOrUpdateEqpType(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpType', row);
        },
        saveOrUpdateEqpStationInfo(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpStationInfo', row);
        },
        saveOrUpdateEqpInfo(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpInfo', row);
        },
        saveOrUpdateEqpConfig(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpConfig', row);
        },
        saveOrUpdateEqpControlAddress(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpControlAddress', row);
        },
        saveOrUpdateEqpParamGroup(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpParamGroup', row);
        },
        saveOrUpdateEqpParamInfo(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpParamInfo', row);
        },
        saveOrUpdateEqpParamScale(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateEqpParamScale', row);
        },
        saveOrUpdateAutoParam(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateAutoParam', row);
        },
        saveOrUpdateAlarmAttr(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateAlarmAttr', row);
        },
        saveOrUpdateAlarmSpec(row) {
            return Axios.post('/EqpManagement/SaveOrUpdateAlarmSpec', row);
        },
        InsertOrUpdateAlarmSpec(row) {
            return Axios.post('/EqpManagement/InsertOrUpdateAlarmSpec', row);
        },
        saveOrUpdateOvenData(row, rowLink) {
            let dataPost = {
                'recipeParamSpec': row,
                'recipeDraftParams': rowLink
            };
            return Axios.post('/EqpManagement/SaveOrUpdateOvenData', dataPost);
        },
        batchInsertRecipeParamSpec(IsSupplement, importData) {
            let dataPost = {
                'IsSupplement': IsSupplement,
                'importData': importData
            };
            return Axios.post('/EqpManagement/BatchInsertRecipeParamSpec', dataPost);
        },
        batchUpdateEqpUpgradeHist(importData){
            return Axios.post('/EqpManagement/batchUpdateEqpUpgradeHist', importData);
        },
        deleteEqpModel(modelId) {
            let dataPost = {
                'MODEL_ID': modelId
            };
            return Axios.post('/EqpManagement/DeleteEqpModel', dataPost);
        },
        deleteFACTORY(facID) {
            let dataPost = {
                'FAC_ID': facID
            };
            return Axios.post('/EqpManagement/DeleteFACTORY', dataPost);
        },
        deleteEqpTypeInfo(EqpType) {
            let dataPost = {
                'EQP_TYPE': EqpType
            };
            return Axios.post('/EqpManagement/DeleteEqpTypeInfo', dataPost);
        },
        deleteEqpStationInfo(row) {
            return Axios.post('/EqpManagement/DeleteEqpStationInfo', row);
        },
        deleteEqpInfo(eqpId) {
            let dataPost = {
                'EQP_ID': eqpId
            };
            return Axios.post('/EqpManagement/DeleteEqpInfo', dataPost);
        },
        deleteEqpConfig(eqpId, configItem, configType) {
            let dataPost = {
                'EQP_ID': eqpId,
                'CONFIG_ITEM': configItem,
                'CONFIG_TYPE': configType
            };
            return Axios.post('/EqpManagement/DeleteEqpConfig', dataPost);
        },
        deleteEqpControlAddress(eqpId, modelId, itemId) {
            let dataPost = {
                'EQP_ID': eqpId,
                'MODEL_ID': modelId,
                'ITEM_ID': itemId
            };
            return Axios.post('/EqpManagement/DeleteEqpControlAddress', dataPost);
        },
        deleteParamGroupInfo(modelId, paramType, paramGroup) {
            let dataPost = {
                'MODEL_ID': modelId,
                'PARA_TYPE': paramType,
                'PARA_GROUP': paramGroup
            };
            return Axios.post('/EqpManagement/DeleteParamGroupInfo', dataPost);
        },
        deleteParamInfo(modelId, paramId) {
            let dataPost = {
                'MODEL_ID': modelId,
                'PARA_ID': paramId
            };
            return Axios.post('/EqpManagement/DeleteParamInfo', dataPost);
        },
        deleteParamScale(recipeId, modelId, eqpId, paramId) {
            let dataPost = {
                'RECIPE_ID': recipeId,
                'MODEL_ID': modelId,
                'EQP_ID': eqpId,
                'PARA_ID': paramId
            };
            return Axios.post('/EqpManagement/DeleteParamScale', dataPost);
        },
        deleteAutoParam(modelId, paramId) {
            let dataPost = {
                'MODEL_ID': modelId,
                'PARA_ID': paramId
            };
            return Axios.post('/EqpManagement/DeleteAutoParam', dataPost);
        },
        deleteAlarmSpec(modelId, alarmId, eqpId) {
            let dataPost = {
                'MODEL_ID': modelId,
                'ALARM_ID': alarmId,
                'EQP_ID': eqpId
            };
            return Axios.post('/EqpManagement/DeleteAlarmSpec', dataPost);
        },
        deleteAlarmInfo(dataPost) {
            return Axios.post('/EqpManagement/DeleteAlarmInfo', dataPost);
        },
        deleteAlarmAttrInfo(modelId, alarmId) {
            let dataPost = {
                'MODEL_ID': modelId,
                'ALARM_ID': alarmId
            };
            return Axios.post('/EqpManagement/DeleteAlarmAttrInfo', dataPost);
        },
        deleteOvenDataInfo(recipeId, modelId,eqpId, prodType,paramId) {
            let dataPost = {
                'RECIPE_ID': recipeId,
                'MODEL_ID': modelId,
                'PARA_ID': paramId,
                'EQP_ID':eqpId,
                'PROD_TYPE':prodType,
                'RECIPE_VER':'001'
            };
            return Axios.post('/EqpManagement/DeleteOvenDataInfo', dataPost);
        },
        getCurBoardAlarm() {
            return Axios.get('/EqpManagement/GetCurBoardAlarm');
        },
        GetAllEqp() {
            return Axios.get('/EqpManagement/GetAllEqp');
        },
        //获取审批配置
        GetApproveConfig(params={}) {
            return Axios.get(`/Recipe/GetApproveConfig?${qs.stringify(params)}`);
        },
        //获取审核人员
        GetAllApprover(params={}) {
            return Axios.get('/Recipe/GetAllApprover');
        },
        // 保存审核设置
        SaveRecipeApproveConfig(params={}){
            return Axios.post('/Recipe/SaveRecipeApproveConfig',params)
        },
        //审批历史
        GetApproveConfigHistory(params={}){
            return Axios.get(`/Recipe/GetApproveConfigHistory?${qs.stringify(params)}`);
        },
        //审批后查看审批状态
        GetRecipeApproveHistory(params={}){
            return Axios.post(`/Recipe/GetRecipeApproveHistory`,params);
        },
        //设备版本管理 上表
        GetEQPLatestUpgrade(modelId,eqpId,softVersion) {
            return Axios.get('/EqpManagement/GetEQPLatestUpgrade?modelId=' + modelId + '&eqpId=' + eqpId+'&softVersion=' + softVersion);
        },
        //设备版本管理 下表
        GetEQPUpgradeHist(modelId,eqpId ) {
            return Axios.get('/EqpManagement/GetEQPUpgradeHist?modelId=' + modelId + '&eqpId=' + eqpId);
        },
        GetEqpInfo(eqpId, modelId, currentPage, pageSize){
            return Axios.get('/EqpManagement/GetEqpInfo?eqpId=' + eqpId 
                + '&modelId=' + modelId
                + '&Page=' + currentPage
                + '&Size=' + pageSize
            );
        },
        UpdateEqpInfo(param){
            return Axios.post('/EqpManagement/UpdateEqpInfo',param);
        }
    },
    board: {
        getAlarmReport4Board() {
            return Axios.get('Board/GetAlarmReport4Board');
        },
        GetGreenRateCount() {
            return Axios.get('Board/GetGreenRateCount');
        },
        GetGreenRateDayCount() {
            return Axios.get('Board/GetGreenRateDayCount');
        },
        getEqpTypeEffReport4Board() {
            return Axios.get('Board/GetEqpTypeEffReport4Board');
        },
        getAllOeeReport4Board() {
            return Axios.get('Board/GetAllOeeReport4Board');
        },
        getMtbaReport4Board() {
            return Axios.get('Board/GetMtbaReport4Board');
        },
        getOutPutSumBoard() {
            return Axios.get('Board/GetOutPutReportBoard');
        }
    },
    JobManagement: {
        getJobList() {
            return Axios.get('/Migration/GetSchedule');
        },
        exec(data) {
            return Axios.get('/Migration/ExecuteJob?id=' + data);
        },
        stop(data) {
            return Axios.get('/Migration/StopScheduleJob?id=' + data);
        },
        recover(data) {
            return Axios.get('/Migration/ResumeJob?id=' + data);
        },
        del(data) {
            return Axios.get('/Migration/DeleteSchedule?id=' + data);
        },
        add(data) {
            return Axios.post('/Migration/AddJobTask', data);
        },
        getJobLog(start, slen) {
            return Axios.get('/MigrationLog/GetLog/?start=' + start + '&length=' + slen);
        }
    },
    InterfaceManagement: {
        getInvReceiveData(data, isCorU) {
            return Axios.post('/ErpInitiativeConnector/InvExcute', { InvQuery: data, IsCorU: isCorU });
        },
        saveInvReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/SaveInv', data);
        },
        updateInvReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/UpdateInv', data);
        },
        getWoReceiveData(data, isCorU) {
            return Axios.post('/ErpInitiativeConnector/WoExcute', { WoQuery: data, IsCorU: isCorU });
        },
        saveWoReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/SaveWo', data);
        },
        updateWoReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/UpdateWo', data);
        },
        getBomReceiveData(data, isCorU) {
            return Axios.post('/ErpInitiativeConnector/BomExcute', { BomQuery: data, IsCorU: isCorU });
        },
        saveBomReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/SaveBom', data);
        },
        updateBomReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/UpdateBom', data);
        },
        getRLotReceiveData(data, isCorU) {
            return Axios.post('/ErpInitiativeConnector/RLotExcute', { RLotQuery: data, IsCorU: isCorU });
        },
        saveRLotReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/SaveRLot', data);
        },
        updateRLotReceiveData(data) {
            return Axios.post('/ErpInitiativeConnector/UpdateRLot', data);
        },
    },
    ServiceManagement: {
        //hostConfig
        GetHostMgrList() {
            return Axios.get('/Service/GetHostMgrList');
        },
        GetHostMgrContent(hostId) {
            return Axios.get('/Service/GetHostMgrContent?hostId=' + hostId);
        },
        SaveHostMgr(data) {
            return Axios.post('/Service/SaveHostMgr', data);
        },
        DelHostMgr(data) {
            return Axios.post('/Service/DelHostMgr', data);
        },
        ConfigUpdate(name, key, val) {
            return Axios.get('/Service/ConfigUpdate?name=' + name + '&key=' + key + '&val=' + val);
        },
        DisConnect(name, key) {
            return Axios.get('/Service/DisConnect?name=' + name + '&key=' + key);
        },
        ReConnect(name, key) {
            return Axios.get('/Service/ReConnect?name=' + name + '&key=' + key);
        },
        //scenarioConfig
        GetHostScnIoList() {
            return Axios.get('/Service/GetHostScnIoList');
        },
        SaveHostScnIo(data) {
            return Axios.post('/Service/SaveHostScnIo', data);
        },
        GetHostScenarioContent(scenarioId) {
            return Axios.get('/Service/GetHostScenarioContent?scenarioId=' + scenarioId);
        },
        DelHostScnIo(data) {
            return Axios.post('/Service/DelHostScnIo', data);
        },
        //SfmListConfig
        getSfmList() {
            return Axios.get('/Service/getSfmList');
        },
        SaveSfmList(formData) {
            return Axios.post('/Service/SaveSfmList', formData, { headers: { 'Content-Type': 'multipart/form-data' } });
        },
        DelSfm(key) {
            return Axios.post('/Service/DelSfm?key=' + key);
        },
        expSfmFun(key) {
            return Axios.post('/Service/ExportSfmFile?sfmKey=' + key);
        },
        GetEqpList() {
            return Axios.get('/Service/GetEqpList');
        },
        GetEqpListByEESMonitor(facId, modelId) {
            return Axios.get('/Service/GetEqpListByEESMonitor?facId=' + facId + '&modelId=' + modelId);
        },
        GetEqpListByRedisEESMonitor() {
            return Axios.get('/Service/GetEqpListByRedisEESMonitor');
        },
        AddEqpListByRedisEESMonitor(data) {
            return Axios.post('/Service/AddEqpListByRedisEESMonitor', data);
        },
        DelEqpListByRedisEESMonitor(data) {
            return Axios.post('/Service/DelEqpListByRedisEESMonitor', data);
        },
        GetEnumDefVal(enumId) {
            return Axios.get('/Service/GetEnumDefVal?enumId=' + enumId)
        },
        AddEqp(data) {
            return Axios.post('/Service/AddEqp', data);
        },
        EditEqp(data) {
            return Axios.post('/Service/EditEqp', data);
        },
        DelEqp(data) {
            return Axios.post('/Service/DelEqp', data);
        },
        GetEapObj(data) {
            return Axios.get('/Service/GetEapObj?eapObject=' + data);
        },
        AddEapObj(data) {
            return Axios.post('/Service/AddEapObj', data);
        },
        EditEapObj(data) {
            return Axios.post('/Service/EditEapObj', data);
        },
        DelEapObj(data) {
            return Axios.post('/Service/DelEapObj', data);
        },
        RefreshHostMgr(data) {
            return Axios.post('/Service/RefreshHostMgr', data);
        },
        RefreshServiceMgr(data) {
            return Axios.post('/Service/RefreshServiceMgr', data);
        },
        GetEqpNotExistsLink(data) {
            return Axios.get('/Service/GetEqpNotExistsLink?eapObject=' + data);
        },
        GetEapObjLink(eapId) {
            return Axios.get('/Service/GetEapObjLink?eapId=' + eapId);
        },
        AddEapObjLink(data) {
            return Axios.post('/Service/AddEapObjLink', data);
        },
        EditEapObjLink(data) {
            return Axios.post('/Service/EditEapObjLink', data);
        },
        DelEapObjLink(data) {
            return Axios.post('/Service/DelEapObjLink', data);
        },
        GetBgSvr() {
            return Axios.get('/Service/GetBgSvrList');
        },
        SaveBgSvr(data) {
            return Axios.post('/Service/SaveBgSvr', data);
        },
        GetEnumDefValFull(enumId, start, slen) {
            return Axios.get('/Service/GetEnumDefValFull?enumId=' + enumId + '&start=' + start + '&slen=' + slen)
        },
        GetEnumIds() {
            return Axios.get('/Service/GetEnumIds')
        },
        SaveEnumDefVal(data) {
            return Axios.post('/Service/SaveEnumDefVal', data);
        },
        delEnumDefVal(data) {
            return Axios.post('/Service/DelEnumDefVal', data);
        },
        GetRabbitMQConfig() {
            return Axios.get('/Service/GetRabbitMQConfig')
        },
        AddRabbitMQConfig(data) {
            return Axios.post('/Service/AddRabbitMQConfig', data);
        },
        EditRabbitMQConfig(data) {
            return Axios.post('/Service/EditRabbitMQConfig', data);
        },
        DelRabbitMQConfig(data) {
            return Axios.post('/Service/DelRabbitMQConfig', data);
        },
        RefreshRabbitMQMgr(data) {
            return Axios.post('/Service/RefreshRabbitMQMgr', data);
        },
    },
    Test: {
        ConfigUpdate(name, key) {
            return Axios.get('/test/ConfigUpdate?name=' + name + '&key=' + key);
        },
        DisConnect(name, key) {
            return Axios.get('/test/DisConnect?name=' + name + '&key=' + key);
        },
        ReConnect(name, key) {
            return Axios.get('/test/ReConnect?name=' + name + '&key=' + key);
        },
        IfsConfigUpdate(name, key) {
            return Axios.get('/test/IfsConfigUpdate?name=' + name + '&key=' + key);
        },
    },
    LogManagement: {
        getServiceLog(dbfile, starttime, endtime, start, slen, tagConn, logtype, svrs, loglv, tagmsg) {
            return Axios.get('/Log/GetLogList/?dbfile=' + dbfile + '&starttime=' + starttime + '&endtime=' + endtime + '&start=' + start + '&length=' + slen + '&tag=' + tagConn + '&logtype=' + logtype + '&svrs=' + svrs + '&loglv=' + loglv + '&tagmsg=' + tagmsg);
        },
        getEapObj() {
            return Axios.get('/Log/GetEapObj')
        },
        getEnumDef(enumId) {
            return Axios.get('/Log/GetEnumDef?enumId=' + enumId)
        }
    },
    Service: {
        getAllServiceList() {
            return Axios.get('/get_all_list', { baseURL: "service/" });
        },
        stopService(name) {
            return Axios.get('/stop?name=' + name, { baseURL: "service/" });
        },
        startService(name) {
            return Axios.get('/start?name=' + name, { baseURL: "service/" });
        },
        reloadService() {
            return Axios.post('/reload', {}, { baseURL: "service/" });
        },
        delService(name) {
            return Axios.delete('/del?name=' + name, { baseURL: "service/" });
        },
        addService(obj) {
            let o = {
                name: obj.name,
                command: obj.command,
                environ: obj.environ,
                dir: obj.directory,
                user: obj.user,
                retries: obj.startRetries
            };
            let par = createURL(o);
            return Axios.post('/add', par, {
                baseURL: "service/",
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
                    'Accept': '*/*'
                }
            });
        },
        updateService(obj) {
            obj.environ = obj.environ.split(',');
            return Axios.put('/update?name=' + obj.name, obj, { baseURL: "service/" });
        },
        getServiceInfo(name) {
            return Axios.get('/get_info?name=' + name, { baseURL: "service/" });
        },
    },
    StripMap: {
        QueryStripMapSum(lotId) {
            return Axios.get('/StripMap/QueryStripMapSum?lotId=' + lotId)
        },
        GetEQPTypeList() {
            return Axios.get('/StripMap/GetEQPTypeList')
        },
        GetEqpModelID(eqpType) {
            return Axios.get('/StripMap/GetEqpModelID?eqpType=' + eqpType)
        },
        GetEQPListByModel(eqpType, modelId) {
            return Axios.get('/StripMap/GetEQPListByModel?eqpType=' + eqpType + '&modelId=' + modelId)
        },
        GetStripMapEnumDef(enumId, defaultFlag) {
            return Axios.get('/StripMap/GetStripMapEnumDef?enumId=' + enumId + '&defaultFlag=' + defaultFlag)
        },
        GetCustDefectCodeColors() {
            return Axios.get('/StripMap/GetCustDefectCodeColors')
        },
        QueryStripHistModifyRecords(data) {
            return Axios.post('/StripMap/QueryStripHistModifyRecords', data)
        },
        QueryStripIDListByLot(data) {
            return Axios.post('/StripMap/QueryStripIDListByLot', data)
        },
        QueryStripMapHistByStripID(data) {
            return Axios.post('/StripMap/QueryStripMapHistByStripID', data)
        },
        // PostStripHist(data) {
        //     return Axios.post('/StripMap/GetStripHist', data)
        // },
        UpdateStripMapByStripId(stripPageV, manualAlarmList) {
            let data = {
                stripPageV: stripPageV,
                stripAlarmList: manualAlarmList
            }
            return Axios.post('/StripMap/UpdateStripMapByStripId', data)
        },
        QueryStripMapEditByLot(lotId, iStart, iLen) {
            return Axios.get('/StripMap/QueryStripMapEditByLot?lotId=' + lotId + '&iStart=' + iStart + '&iLen=' + iLen)
        },
        StripMapEditByLot(row) {
            return Axios.post('/StripMap/StripMapEditByLot', row)
        },
        QueryStripMapLotMerget(lotId, iStart, iLen) {
            return Axios.get('/StripMap/QueryStripMapLotMerget?lotId=' + lotId)
        },
        StripLotMerge(fromLotId, stripId, toLotId) {
            return Axios.get('/StripMap/StripLotMerge?fromLotId=' + fromLotId + '&stripId=' + stripId + '&toLotId=' + toLotId)
        },
        StripLotMergeAll(fromLotId, toLotId) {
            return Axios.get('/StripMap/StripLotMergeAll?fromLotId=' + fromLotId + '&toLotId=' + toLotId)
        },
        QueryStripGenerate(data) {
            return Axios.post('/StripMap/QueryStripGenerate', data)
        },
        GetGenerateCodeByEqpID(eqpId, lotOrderLine, lotId) {
            return Axios.get('/StripMap/GetGenerateCodeByEqpID?eqpId=' + eqpId + '&lotOrderLine=' + lotOrderLine + '&lotId=' + lotId)
        },
        GetStripMapByStripId(stripId, lotId, eqpId) {
            return Axios.get('/StripMap/GetStripMapByStripId?stripId=' + stripId + '&lotId=' + lotId + '&eqpId=' + eqpId)
        },
        GetStripMapByStripIdGenerate(data) {
            return Axios.post('/StripMap/GetStripMapByStripIdGenerate', data)
        },
        CreateStrip(data) {
            return Axios.post('/StripMap/CreateStripGenerate', data)
        },
        BatchGenerateStripMap(data){
            return Axios.post('/StripMap/BatchGenerateStripMap',data)
        },
        GetEasStripModify() {
            return Axios.get('/StripMap/GetEasStripModify')
        },
        StripMapGenerateUpload(data) {
            return Axios.post('/StripMap/StripMapGenerateUpload', data)
        },
        QueryStripEdit(data) {
            return Axios.post('/StripMap/QueryStripEdit', data)
        },
        QueryStripMapByStripId(data) {
            return Axios.post('/StripMap/QueryStripMapByStripId', data)
        },
        HandleManualAlarmList(data){
            return Axios.post('/StripMap/HandleManualAlarmList',data)
        },
        DealCellGrades(allCellGrades, dealCellGrades){
            let data = {
                allCellGrades: allCellGrades,
                dealCellGrades: dealCellGrades
            }
            return Axios.post('/StripMap/DealCellGrades', data)
        },
        QueryStripMapDelete(data) {
            return Axios.post('/StripMap/QueryStripMapDelete', data)
        },
        QueryStripMapDeleteY(data) {
            return Axios.post('/StripMap/QueryStripMapDeleteY', data)
        },
        DeleteStripMap(data) {
            return Axios.post('/StripMap/DeleteStripMap', data)
        },
        RestoreStripMap(data) {
            return Axios.post('/StripMap/RestoreStripMap', data)
        },
        //多选删除
        MultipleDeleteStrip(data){
            return Axios.post('/StripMap/MultipleDeleteStrip', data)
        },
        //多选还原
        MultipleRestoreStrip(data){
            return Axios.post('/StripMap/MultipleRestoreStrip', data)
        },
        QueryStripWaferListTrace(data) {
            return Axios.post('/StripMap/QueryStripWaferListTrace', data)
        },
        GetWaferBinList(data) {
            return Axios.post('/StripMap/GetWaferBinList', data)
        },
        QueryStripHistListOriginal(data) {
            return Axios.post('/StripMap/QueryStripHistListOriginal', data)
        },
        QueryStripMapUploadFailHist(data) {
            return Axios.post('/StripMap/QueryStripMapUploadFailHist', data)
        },
        GetWaferMapCustID() {
            return Axios.get('/StripMap/GetWaferMapCustID')
        },
        QueryStripMapDieTrace(dieId, custId, start, pageSize) {
            return Axios.get('/StripMap/QueryStripMapDieTrace?dieId=' + dieId + '&custId=' + custId + '&start=' + start + '&pageSize=' + pageSize)
        },
        ExportStripMapDieTrace(dieId, custId, start, pageSize) {
            return Axios.get('/StripMap/ExportStripMapDieTrace?dieId=' + dieId + '&custId=' + custId + '&start=' + start + '&pageSize=' + pageSize)
        },
        QueryStripMapDieIdSearch(stripId, rows, columns, start, pageSize) {
            return Axios.get('/StripMap/QueryStripMapDieIdSearch?stripId=' + stripId + '&rows=' + rows + '&columns=' + columns + '&start=' + start + '&pageSize=' + pageSize)
        },
        ExportStripMapDieIdSearch(stripId, rows, columns, start, pageSize) {
            return Axios.get('/StripMap/ExportStripMapDieIdSearch?stripId=' + stripId + '&rows=' + rows + '&columns=' + columns + '&start=' + start + '&pageSize=' + pageSize)
        },
        QueryStripMapByStripIdTrace(data) {
            return Axios.post('/StripMap/QueryStripMapByStripIdTrace', data)
        },
        HandleStripWaferOffSet(data) {
            return Axios.post('/StripMap/HandleStripWaferOffSet', data)
        },
        //new 4/24
        StripMapStripManualOut(data) {
            return Axios.post('/StripMap/StripMapStripManualOut', data)
        },
        SingleStripMapStripManualOut(stripId){
            return Axios.post('/StripMap/SingleStripMapStripManualOut?stripId=' + stripId)
        },
        GetSmtDieTraceList(data,page,size){
            return Axios.get('/StripMap/GetSmtDieTraceList?stripId=' + data.stripId + '&row=' + data.row + '&column=' + data.column + '&material=' + data.material + '&materialInfo=' + data.materialInfo + '&page='+page +'&size=' +size)
        },
        ExportSmtDieTraceList(data,page,size){
            return Axios.get('/StripMap/ExportSmtDieTraceList?stripId=' + data.stripId + '&row=' + data.row + '&column=' + data.column + '&material=' + data.material + '&materialInfo=' + data.materialInfo + '&page='+page +'&size=' +size)
        },
        //转移记录数据导出
        ExportStripTranserData(data){
            return Axios.post('/StripMap/ExportStripTranserData',data)
        },
        UpdateStripByStripId(data){
            return Axios.post('/StripMap/UpdateStripByStripId',data)
        },
        GetStripMapByStripIdFormStripMap(stripId) {
            return Axios.get('/StripMap/GetStripMapByStripIdFormStripMap?stripId=' + stripId)
        },
        CreateStripForTest(param){
            return Axios.post('/StripMap/CreateStripForTest',param)
        },
        UpdateStripMapByFileName(data){
            return Axios.post('/StripMap/UpdateStripMapByFileName',data)
        },
        GetMultiDieInfo(param) {
            return Axios.post('/StripMap/GetMultiDieInfo',param)
        },
        ExportMultiDieTransferData(param) {
            return Axios.post('/StripMap/ExportMultiDieTransferData',param)
        }
    },
    WaferMap: {
        QueryWaferMapLotLinkWafer(lotId, start, pageSize) {
            return Axios.get('/WaferMap/QueryWaferMapLotLinkWafer?lotId=' + lotId + '&start=' + start + '&pageSize=' + pageSize)
        },
        QueryWaferMapWaferMapView(waferId, custId, start, pageSize) {
            return Axios.get('/WaferMap/QueryWaferMapWaferMapView?waferId=' + waferId + '&custId=' + custId + '&start=' + start + '&pageSize=' + pageSize)
        },
        QueryWaferMapDownload(lotId, start, pageSize) {
            return Axios.get('/WaferMap/QueryWaferMapDownload?lotId=' + lotId + '&start=' + start + '&pageSize=' + pageSize)
        },
        DownloadWaferMapDownload(waferId, eqpId) {
            return Axios.get('/WaferMap/DownloadWaferMapDownload?waferId=' + waferId + '&eqpId=' + eqpId)
        },
        QueryWaferMapHistory(waferId, custId, start, pageSize) {
            return Axios.get('/WaferMap/QueryWaferMapHistory?waferId=' + waferId + '&custId=' + custId + '&start=' + start + '&pageSize=' + pageSize)
        },
        WaferMapWaferMapViewEdit(data)
        {
            return Axios.post('/WaferMap/WaferMapWaferMapViewEdit',data)
        },
        SaveWAFERMAP(data){
            return Axios.post('/WaferMap/SaveWAFERMAP',data)
         },//获取WaferMap的点位信息
         GetWaferMapPointInfo(data){
            return Axios.get('/WaferMap/GetWaferMapPointInfo?waferId='+data.WAFER_ID+'&CUST_ID='+data.CUST_ID+'&VERSION='+data.VERSION)
         },
        Query(WAFER_ID,VERSION,CUST_ID,LOT_ID,start,pageSize){
           return Axios.get('/WaferMap/GetWaferinfo?waferId='+WAFER_ID+'&version='+VERSION+'&custId='+CUST_ID+'&lotId='+LOT_ID+'&start='+start+'&pageSize='+pageSize)
        },
        Queryone(WAFER_ID,VERSION,CUST_ID,LOT_ID){
            return Axios.get('/WaferMap/GetOneWaferinfo?waferId='+WAFER_ID+'&version='+VERSION+'&custId='+CUST_ID+'&lotId='+LOT_ID)
         },
        QueryTopN(WAFER_ID,CUST_ID){//查询前N条记录
           return Axios.get('/WaferMap/GetWaferMapTopnew?waferId='+WAFER_ID+'&custId='+CUST_ID)
        },
        QueryTopN1(WAFER_ID,CUST_ID){//查询前N条记录
            return Axios.get('/WaferMap/GetWaferMapTopTwo?waferId='+WAFER_ID+'&custId='+CUST_ID)
         },
        Insert(data){//查询前N条记录
           return Axios.post('/WaferMap/Insert',data)
        },
        GetWaferEwi(eqpType, facId, venderId, waferType, dieType, ewiState, rowct, colct, fnloc, start, pageSize){//查询前N条记录
            return Axios.get('/WaferMap/GetWaferEwi?eqpType='+eqpType+'&facId='+facId+'&venderId='+venderId+'&waferType='+waferType+'&dieType='+dieType+'&facId='+facId+'&ewiState='+ewiState+'&rowct='+rowct+'&colct='+colct+'&fnloc='+fnloc+'&start='+start+'&pageSize='+pageSize)
         },
         GetWaferEwiPic(param){
            return Axios.post('/WaferMap/GetWaferEwiPic?',param)
         },
         createEwi(param){
            const formData=new FormData();
            Object.keys(param).forEach(key => {
                const value = param[key];
                formData.append(key, value);
            });
            return Axios.post('/WaferMap/createEwi?',formData,{
                'Content-Type': 'multipart/form-data',
            })
         },
         approveEwi(param){
            return Axios.post('/WaferMap/approveEwi?',param)  
         },
         deleteEwi(param){
            return Axios.post('/WaferMap/deleteEwi?',param)  
         },

    },
    Fdc: {
        GetAllTraceIdInFact(modelId, eqpId) {
            return Axios.get('/Fdc/GetAllTraceIdInFact?modelId=' + modelId + '&eqpId=' + eqpId)
        },
        GetCustFdcBaseRuleByTraceId(modelId, eqpId, traceId, currentPage, pageSize) {
            return Axios.get('/Fdc/GetCustFdcBaseRuleByTraceId?traceId=' + traceId + '&modelId=' + modelId + '&eqpId=' + eqpId + '&currentPage=' + currentPage + '&pageSize=' + pageSize)
        },
        GetCustFdcBaseParaByAttr(modelId, paraAttr) {
            return Axios.get('/Fdc/GetCustFdcBaseParaByAttr?modelId=' + modelId + '&paraAttr=' + paraAttr)
        },
        SaveCustFdcBaseRule(data) {
            return Axios.post('/Fdc/SaveCustFdcBaseRule', data)
        },
        //GetEqpReportLink
        GetEqpReportLink(modelId) {
            return Axios.get('/Fdc/GetEqpReportLink?modelId=' + modelId)
        },

    },
    Recipe: {
        //by机台的机型
        ModelList: [],
        GetRecipeAliasInfo(enumVal) {
            return Axios.get('/Recipe/GetRecipeAliasInfo?enumVal=' + enumVal)
        },
        GetRecipeDraftList(data) {
            return Axios.post('/Recipe/GetRecipeDraftList', data)
        },
        UploadRecipeAction(data) {
            return Axios.post('/Recipe/UploadRecipeAction', data)
        },
        //配方上传-前道
        UploadRecipeActionPre(data) {
            return Axios.post('/Recipe/UploadRecipeActionPre', data)
        },
        SaveMdmRecipeIdAlias(data) {
            return Axios.post('/Recipe/SaveMdmRecipeIdAlias', data)
        },
        InitComboRecipeList(modelId, eqpId) {
            return Axios.get('/Recipe/InitComboRecipeList?modelId=' + modelId + '&eqpId=' + eqpId)
        },
        InitComboProdType() {
            return Axios.get('/Recipe/InitComboProdType')
        },
        GetRecipeList4Download(eqpType, modelId, eqpId, recipeId, prodType) {
            return Axios.get('/Recipe/GetRecipeList4Download?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&recipeId=' + recipeId + '&prodType=' + prodType)
        },
        //用于配方下载页面
        GetRecipeListDownload(eqpType, modelId, eqpId, recipeId, prodType) {
            return Axios.get('/Recipe/GetRecipeListDownload?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&recipeId=' + recipeId + '&prodType=' + prodType)
        },
        GetRecipeList4DownloadSetup(eqpType, modelId, eqpId, recipeId, prodType) {
            return Axios.get('/Recipe/GetRecipeList4DownloadSetup?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&recipeId=' + recipeId + '&prodType=' + prodType)
        },
        DownloadRecipeAction(data) {
            return Axios.post('/Recipe/DownloadRecipeAction', data)
        },
        GetRecipeListAction(data) {
            return Axios.post('/Recipe/GetRecipeListAction', data)
        },
        GetRecipeParaCheckInfo(data) {
            return Axios.post('/Recipe/GetRecipeParaCheckInfo', data)
        },
        GetRecipeList4Download8Ver(eqpType, modelId, eqpId, recipeId, recipeState) {
            return Axios.get('/Recipe/GetRecipeList4Download8Ver?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&recipeId=' + recipeId + '&recipeState=' + recipeState)
        },
        DownloadRecipeAction8Ver(data) {
            return Axios.post('/Recipe/DownloadRecipeAction8Ver', data)
        },
        GetRecipeList(modelId, eqpId, version) {
            return Axios.get('/Recipe/GetRecipeList?modelId=' + modelId + '&eqpId=' + eqpId + '&version=' + version);
        },
        //获取所有该设备类型下的可以审批的recipe
        GetRecipeIDListFromDraft4Approve(modelId, eqpId) {
            return Axios.get('/Recipe/GetRecipeIDListFromDraft4Approve?modelId=' + modelId + '&eqpId=' + eqpId);
        },
        GetRecipeVerList(param) {
            return Axios.post('/Recipe/GetRecipeVerList', param);
        },
        queryRecipeListApprove(param) {
            return Axios.post('/Recipe/QueryRecipeListApprove', param)
        },
        ApproveRecipe(param) {
            return Axios.post('/Recipe/ApproveRecipe', param)
        },
        //程序审核-前道
        ApproveRecipeFab(param) {
            return Axios.post('/Recipe/ApproveRecipeFab', param)
        },
        ApproveRecipeByOneStep(param) {
            //代码审查后台接口ApproveRecipe与ApproveRecipeByOneStep除了名称不一样，其他都一样，故只保留其中一个即ApproveRecipe
            return Axios.post('/Recipe/ApproveRecipe', param)
        },
        GetParamSpecList(modelId, eqpId, recipeId, prodType, recipeVer) {
            return Axios.get('/Recipe/GetParamSpecList?&modelId=' + modelId + '&eqpId=' + eqpId + '&recipeId=' + recipeId + '&prodType=' + prodType + '&recipeVer=' + recipeVer)
        },
        GetParamSpecListPre(modelId, eqpId, recipeId, prodType, recipeVer) {
            return Axios.get('/Recipe/GetParamSpecListPre?&modelId=' + modelId + '&eqpId=' + eqpId + '&recipeId=' + recipeId + '&prodType=' + prodType + '&recipeVer=' + recipeVer)
        },
        GetRecipeID(modelId, eqpId) {
            return Axios.get('/Recipe/GetRecipeID?modelId=' + modelId + '&eqpId=' + eqpId);
        },
        LockRecipe(data) {
            return Axios.post('/Recipe/LockRecipe', data)
        },
        GetRecipeDataTree(param) {
            return Axios.post('/Recipe/GetRecipeDataTree', param);
        },
        GetRecipePara(param) {
            return Axios.post('/Recipe/GetRecipePara', param);
        },
        GetEqpRecipeChamberList(modelId, eqpId, prodType, recipeId, logicalId, physicalId, priority, currPage, pageSize) {
            let dataPost = {
                'MODEL_ID': modelId,
                'EQP_ID': eqpId,
                'PROD_TYPE': prodType,
                'RECIPE_ID': recipeId,
                'LOGICAL_ID': logicalId,
                'PHYSICAL_ID': physicalId,
                'PRIORITY': priority,
                'CURR_PAGE': currPage,
                'PAGE_SIZE': pageSize
            };
            return Axios.post('/Recipe/GetEqpRecipeChamberList', dataPost);
        },
        GetChamberListByEqpId(eqpId) {
            return Axios.get('/Recipe/GetChamberListByEqpId?eqpId=' + eqpId);
        },
        GetRecipeListByEqpId(eqpId) {
            return Axios.get('/Recipe/GetRecipeListByEqpId?eqpId=' + eqpId);
        },
        SaveRecipeChamber(data) {
            return Axios.post('/Recipe/SaveRecipeChamber', data);
        },
        InsertRecipeChamber(data) {
            return Axios.post('/Recipe/InsertRecipeChamber', data);
        },
        DelRecipeChamber(data) {
            return Axios.post('/Recipe/DelRecipeChamber', data);
        },
        SortChamberRecipe(data) {
            return Axios.post('/Recipe/SortChamberRecipe', data);
        },
        InitComboRecipeState() {
            return Axios.get('/Recipe/InitComboRecipeState')
        },
        GetRecipeList4Setting(param) {
            return Axios.post('/Recipe/GetRecipeList4Setting', param)
        },
        GetChamberList(eqpId, chamberId, chamberState, currPage, pageSize) {
            let dataPost = {
                'EQP_ID': eqpId,
                'CHAMBER_ID': chamberId,
                'CHAMBER_STATE': chamberState,
                'CURR_PAGE': currPage,
                'PAGE_SIZE': pageSize
            };
            return Axios.post('/Recipe/GetChamberList', dataPost);
        },
        SaveChamber(data) {
            return Axios.post('/Recipe/SaveChamber', data);
        },
        InsertChamber(data) {
            return Axios.post('/Recipe/InsertChamber', data);
        },
        DelChamber(data) {
            return Axios.post('/Recipe/DelChamber', data);
        },
        RecipeSettingUnlockAction(recipeState, modelId, eqpId, recipeId, mainRecipeId, prodType, recipeVer, remark, uploadEqpId, prodId, procPkgId) {
            return Axios.get('/Recipe/RecipeSettingUnlockAction?recipeState=' + recipeState + '&modelId=' + modelId + '&eqpId=' + eqpId +
                '&recipeId=' + recipeId + '&mainRecipeID=' + mainRecipeId + '&prodType=' + prodType + '&recipeVer=' + recipeVer + '&remark=' + remark +
                '&uploadEqpId=' + uploadEqpId + '&prodId=' + prodId + '&procPkgId=' + procPkgId)
        },
        RecipeSettingLockPreview(recipeState, modelId, eqpId, recipeId, prodType, recipeVer, remark) {
            return Axios.get('/Recipe/RecipeSettingLockPreview?recipeState=' + recipeState + '&modelId=' + modelId + '&eqpId=' + eqpId +
                '&recipeId=' + recipeId + '&prodType=' + prodType + '&recipeVer=' + recipeVer + '&remark=' + remark)
        },
        RecipeSettingLockAction(recipeState, modelId, eqpId, recipeId, mainRecipeId, prodType, recipeVer, remark, uploadEqpId, prodId, procPkgId) {
            return Axios.get('/Recipe/RecipeSettingLockAction?recipeState=' + recipeState + '&modelId=' + modelId + '&eqpId=' + eqpId +
                '&recipeId=' + recipeId + '&mainRecipeId=' + mainRecipeId + '&prodType=' + prodType + '&recipeVer=' + recipeVer + '&remark=' + remark +
                '&uploadEqpId=' + uploadEqpId + '&prodId=' + prodId + '&procPkgId=' + procPkgId)
        },
        GetEqpModelApprovers(modelId) {
            return Axios.get('/Recipe/GetEqpModelApprovers?modelId=' + modelId)
        },
        GetWbRecipeHistList(recipeId, eqpId, modelId,prodType, recipeState, pageSize, currPage){
            return Axios.get('/Recipe/GetWbRecipeHistList?recipeId=' + recipeId+'&eqpId='+eqpId+'&modelId='+modelId+'&prodType='+prodType+'&recipeState='+recipeState+'&pageSize='+pageSize+'&currPage='+currPage)
        },
        //获取ByOff文件
        GetByOffFiles(param){
            return Axios.post('/Recipe/GetByOffFiles',param);
        },
        //删除ByOff文件
        DelByOffFile(param){
            return Axios.post('/Recipe/DelByOffFile',param);
        },
        //下载ByOff文件
        DownLoadByOffFile(param){
            return Axios.post('/Recipe/DownLoadByOffFile',param,{ responseType: 'blob' });
        }
    },
    Home: {
        getCount() {
            return Axios.get('/HomeData/GetEqpCountReport')
        }

    },
    Ept: {
        // getEqpOeeByDay() {
        //     return Axios.get('/Ept/GetEqpOeeByDay?eqp_id=1');
        // },
        getAllModel(eqpType, facId) {
            return Axios.get('/Ept/GetAllModel', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        PlanReportSearch(eqpType, facId) {
            return Axios.get('/Ept/GetAllModel', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        saveModel(data) {
            return Axios.post('/Ept/SaveModel', data);
        },
        UpdateUphInfo(data) {
            return Axios.post('/Ept/UpdateUphInfo', data);
        },
        /*        InsertCheckList(lotId, eqpId, checkType, pkgGroup, custCode, deviceId, eventUser){
                    return Axios.post('/Paperless/InsertCheckList?lotId=' + lotId + '&eqpId=' + eqpId + '&checkType=' + checkType + '&pkgGroup=' + pkgGroup + '&custCode=' + custCode + '&deviceId=' + deviceId + '&eventUser=' + eventUser);
                }*/
        getEqpOeeByDay() {
            return Axios.get('/Ept/GetEqpOeeByDay', {
                params: {
                    eqp_id: 'E1100-0001',
                    model_id: 'YPM1080'
                }
            });
        },
        getEqpInfoBySaw() {
            return Axios.get('/Ept/GetEqpInfoBySaw');
        },
        getEqpOeeBySaw() {
            return Axios.get('/Ept/GetEqpOeeBySaw');
        },
        getEqpTypeRunTimePer(facId) {
            return Axios.get('/Ept/GetEqpTypeRunTimePer', {
                params: {
                    facId: facId
                }
            });
        },
        getFacIdDieBondEqpState(eqpType, facId) {

            return Axios.get('/Ept/getFacIdDieBondEqpState', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        getEqpDBChartAndTable(eqpType, facId) {
            return Axios.get('/Ept/getEqpDBChartAndTable', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        GetWBEQPInfo(eqpType, facId) {
            return Axios.get('/Ept/GetWBEQPInfo', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        getEqpHeaderInfo(eqpType, facId) {
            return Axios.get('/Ept/getFacIdDieBondHeaderInfo', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        GetOvenAllTempInfo(eqpType, facId) {
            return Axios.get('/Ept/GetCurrentAllOVENTempInfo', {
                params: {
                    eqpType: eqpType,
                    facId: facId
                }
            });
        },
        getEveryOvenTempChart(eqpId, recordTime) {
            return Axios.get('/Ept/getEveryOvenTempChart', {
                params: {
                    eqpId: eqpId,
                    recordTime: recordTime
                }
            });
        },
        AlarmReportSearch(starttime, endtime, facId, step, mctype) {
            return Axios.get('/Ept/GetAlarmReportRequest', {
                params: {
                    starttime: starttime,
                    endtime: endtime,
                    facId: facId,
                    step: step,
                    mctype: mctype
                }
            });
        },

        UpdateCheckList(CHECK_ITEM, CHECK_SPEC, CHECK_MODE, CHECK_TOOL) {
            return Axios.get('/Ept/UpdateCheckList', {
                params: {
                    CHECK_ITEM: CHECK_ITEM,
                    CHECK_SPEC: CHECK_SPEC,
                    CHECK_MODE: CHECK_MODE,
                    CHECK_TOOL: CHECK_TOOL,
                }
            });
        },
        GetAlarmReportList(starttime, endtime, facId, step, mctype) {
            return Axios.get('/Ept/GetAlarmReportList', {
                params: {
                    starttime: starttime,
                    endtime: endtime,
                    facId: facId,
                    step: step,
                    mctype: mctype
                }
            });
        },
        GetEqpReportList(facId, eqpType, modelId, dataType, endTime) {
            return Axios.get('/Ept/GetEqpReportList', {
                params: {
                    facId: facId,
                    eqpType: eqpType,
                    modelId: modelId,
                    dataType: dataType,
                    endTime: endTime
                }
            });
        },
        GetELReportRequest(starttime, endtime, facId, area, step, mctype) {
            return Axios.get('/Ept/GetELReportRequest', {
                params: {
                    starttime: starttime,
                    endtime: endtime,
                    facId: facId,
                    area: area,
                    step: step,
                    mctype: mctype
                }
            });
        },
        GetOutPutRequest(facId, endtime, eqpType) {
            return Axios.get('/Ept/GetOutPutRequest', {
                params: {
                    facId: facId,
                    eqpType: eqpType,
                    endtime: endtime,
                }
            });
        },
        PlanOutPutReportSearch(eqpType, facId) {
            return Axios.get('/Ept/GetPlanOutPutRequest', {
                params: {
                    eqpType: eqpType,
                    facId: facId,
                }
            });
        },
        GetCheckFailReport(starttime, endtime, facId, eqpType, modelId) {
            return Axios.get('/Ept/GetCheckFailReport', {
                params: {
                    starttime: starttime,
                    endtime: endtime,
                    facId: facId,
                    eqpType: eqpType,
                    modelId: modelId,
                }
            });
        },
        GetCheckFailNameInfoList(facId, eqpType, modelId, starttime, endTime) {
            return Axios.get('/Ept/GetCheckFailNameInfoList?facId=' + facId + '&eqpType=' + eqpType + '&modelId=' + modelId + '&starttime=' + starttime + '&endTime=' + endTime);
        },
        getEqpTypeData() {
            return Axios.get('Common/GetEqpType');
        },
        getEqpFactory() {
            return Axios.get('Common/GetEqpFactory');
        },
        //WebQueryConfig
        getWebQueryList() {
            return Axios.get('/Ept/getWebQueryList');
        },
        expWebQFun(QueryID, Version) {
            return Axios.post('/Ept/expWebQFun?WebQKey=' + QueryID + '&Version=' + Version);
        },
        DelWebQuery(QueryId, Version) {
            return Axios.post('/Ept/DelWebQuery?QueryId=' + QueryId + '&Version=' + Version);
        },
        SaveWebQList(formData) {
            return Axios.post('/Ept/SaveWebQList', formData, { headers: { 'Content-Type': 'multipart/form-data' } });
        },
        getWebQueryListByQueryId(QueryId) {
            return Axios.get('/Ept/getWebQueryListByQueryId', {
                params: {
                    QueryId: QueryId
                }
            });
        },
        getInfoFromAlarmSpec(modelId, alarmId,alarmText,start,pageSize) {
            return Axios.get('/Ept/GetInfoFromAlarmSpec?modelId=' + modelId + '&alarmId=' + alarmId + '&alarmText=' + alarmText + '&start=' + start + '&pageSize=' + pageSize);
        },
        GetInfoFromAlarmLockconfig(modelId, alarmId,alarmText,approveState,start,pageSize) {
            return Axios.get('/Ept/GetInfoFromAlarmLockconfig?modelId=' + modelId 
            + '&alarmId=' + alarmId 
            + '&alarmText=' + alarmText 
            + '&approveState=' + approveState 
            + '&start=' + start 
            + '&pageSize=' + pageSize);
        },
        insertInfoFromAlarmLockconfig(param) {
            return Axios.post('/Ept/insertInfoFromAlarmLockconfig',param);
        },
        getAllInfoAlarmLockconfig(modelId, alarmId,eqpId,alarmVer) {
            return Axios.get('/Ept/GetAllInfoFromAlarmLockconfig?modelId=' + modelId + '&alarmId=' + alarmId + '&eqpId=' + eqpId + '&alarmVer=' + alarmVer );
        },
        updataAlarmLockconfig(param) {
            return Axios.post('/Ept/UpdataAlarmLockconfig',param);
        },
        deleteAlarmLockconfig(param) {
            return Axios.post('/Ept/DeleteAlarmLockconfig',param);
        },
    },
    rms: {
        GetAllEqpCHRules(eqp_id, Page, Size) {
            return Axios.get('/Rms/GetAllEqpCHRules?eqp_id=' + eqp_id + '&Page=' + Page + '&Size=' + Size);
        },
        CreateOrUpdateEqpCHRule(param) {
            return Axios.post('/Rms/CreateOrUpdateEqpCHRule', param);
        },
        DeleteEqpCHRule(param) {
            return Axios.post('/Rms/DeleteEqpCHRule', param);
        },
        GetAllMesLogin(carrier_id, eqp_id, mes_user, begin_time, end_time, Page, Size) {
            return Axios.get('/Rms/GetAllMesLogin?carrier_id=' + carrier_id + '&eqp_id=' + eqp_id + '&mes_user=' + mes_user + '&begin_time=' + begin_time + '&end_time=' + end_time + '&Page=' + Page + '&Size=' + Size);
        },
        CreateOrUpdateMesLogin(param) {
            return Axios.post('/Rms/CreateOrUpdateMesLogin', param);
        },
        DelMesLogin(param) {
            return Axios.post('/Rms/DelMesLogin', param);
        },
        initComboChRuleSpec(isChamber,isDummy) {
            return Axios.get('/Rms/InitComboChRuleSpec?isChamber=' + isChamber + '&isDummy=' + isDummy);
        },
        GetAllEqpCHRulesSpec(RuleId, Page, Size) {
            return Axios.get('/Rms/GetAllEqpCHRulesSpec?RuleId=' + RuleId + '&Page=' + Page + '&Size=' + Size);
        },
        CreateOrUpdateEqpCHRuleSpec(param) {
            return Axios.post('/Rms/CreateOrUpdateEqpCHRuleSpec', param);
        },
        DeleteCHRuleSpec(param) {
            return Axios.post('/Rms/DeleteCHRuleSpec', param);
        },
        GetRecipeParamHist(params) {
            return Axios.post('/Rms/GetRecipeParamHist', params);
        },
        GetRecipeParamHistExportData(params) {
            return Axios.post('/Rms/GetRecipeParamHistExportData', params);
        },
        GetEqpParaList(params) {
            return Axios.post('/Rms/GetEqpParaList', params);
        },
        DeleteEqpPara(param) {
            return Axios.post('/Rms/DeleteEqpPara', param);
        },
        CreateOrUpdateEqpPara(params) {
            return Axios.post('/Rms/CreateOrUpdateEqpPara', params);
        },
        GetRecipeParamCheckHistList(modelId,eqpId,isResult,startTime,endTime,currentPage,pageSize){
            return Axios.get('/Rms/GetRecipeParamCheckHistList?modelId=' + modelId 
            + '&eqpId=' + eqpId 
            + '&isResult=' + isResult 
            + '&startTime=' + startTime 
            + '&endTime=' + endTime
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        GetRecipeParamCheckHist(timeKey,currentPage,pageSize){
            return Axios.get('/Rms/GetParaCheckResultHist?timeKey=' + timeKey
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        GetRecipeCoordinateCheck(timeKey,eqpId,recipeId,currentPage,pageSize){
            return Axios.get('/Rms/GetRecipeCoordinateCheck?timeKey=' + timeKey 
            + '&eqpId=' + eqpId 
            + '&recipeId=' + recipeId
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        GetRecipeWireCompareData(timeKey,eqpId,recipeId){
            return Axios.get('/Rms/GetRecipeWireCompareData?timeKey=' + timeKey + '&eqpId=' +eqpId + '&recipeId=' + recipeId)
        }, 
        DoRecipeManualCompareData(wireM,rectM){
            let dataPost = {
                wireM: wireM,
                rectM: rectM
            }
            return Axios.post('/Rms/DoRecipeManualCompareData', dataPost);
        }
    },
    eqpListenView: {
        //----------------------修改-------------
        getFMBQueryData(eqpType, modelId, facId) {//unLoad=true
            return Axios.get('/EqpListen/GetFMBQueryData?eqpType=' + eqpType + '&modelId=' + modelId + '&facId=' + facId);
        },
        getAlarmInfo(eqpId, modelId) {
            return Axios.get('/EqpListen/GetAlarmInfo?eqpId=' + eqpId + '&modelId=' + modelId);
        },
        searchOEEByModel(facId,epqType,modelId) {//unLoad=true
            return Axios.get('/EqpListen/SearchOEEByModel?eqpType=' + epqType + '&facId=' + facId+'&modelId='+modelId);
        }

    },
    interLock: {
        getHoldList(modelId, eqpId, eventTimeStart, eventTimeEnd) {
            return Axios.get('/InterLockManagement/GetHoldList?modelId=' + modelId + '&eqpId=' + eqpId + '&eventTimeStart=' + eventTimeStart + '&eventTimeEnd=' + eventTimeEnd);
        },
        getHoldHistoryList(facId, eqpType, modelId, eqpId, eventTimeStart, eventTimeEnd) {
            return Axios.get('/InterLockManagement/GetHoldHistoryList?facId=' + facId + '&eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&eventTimeStart=' + eventTimeStart + '&eventTimeEnd=' + eventTimeEnd);
        },
        releaseEqpHoldInfo(modelId, eqpId, holdCode, alarmId, rootCase, userName) {
            return Axios.get('/InterLockManagement/ReleaseEqpHoldInfo?modelId=' + modelId + '&eqpId=' + eqpId + '&holdCode=' + holdCode + '&alarmId=' + alarmId + '&rootCause=' + rootCase + '&userName=' + userName);
        }
    },
    FabEqp: {
        GetModelAndEqpList() {
            return Axios.get('/FabEqp/GetModelAndEqpList');
        },
        GetEqpWaferProcess(eqpId) {
            return Axios.get('/FabEqp/GetEqpWaferProcess?eqpId=' + eqpId);
        },
        NotifyEqp(eqpId) {
            return Axios.post('/FabEqp/NotifyEqp?eqpId=' + eqpId);
        }
    },
    ppc: {
        getExecTimeList(eqpType, modelId, facId) {
            return Axios.get('/Ppc/GetExecTimeList?eqpType=' + eqpType 
            + '&modelId=' + modelId 
            + '&facId=' + facId)
        },
        getPPCConfigList(eqpType, modelId, facId, execTime, eqpId, currentPage, pageSize){
            return Axios.get('/Ppc/GetPPCConfigList?eqpType=' + eqpType 
            + '&modelId=' + modelId 
            + '&facId=' + facId 
            + '&execTime=' + execTime 
            + '&eqpId=' + eqpId 
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        getEqpWithUnConfigPPC(eqpType, modelId, facId){
            return Axios.get('/Ppc/GetEqpWithUnConfigPPC?eqpType=' + eqpType 
            + '&modelId=' + modelId 
            + '&facId=' + facId)
        },
        batchUpdatePPCConfig(data){
            return Axios.post('/Ppc/BatchUpdatePPCConfig', {"ppcSwitchList":data})
        },
        updatePPCConfig(row){
            return Axios.post('/Ppc/UpdatePPCConfig', row)
        },
        delPPCConfig(eqpId){
            return Axios.post('/Ppc/DeletePPCConfig', {EQP_ID: eqpId})
        },
        execPPCCheck(data){
            return Axios.post('/Ppc/ExecPPCCheck', data)
        },
        getWbRecipeData(data){
            return Axios.post('/Ppc/GetWbRecipeData', data)
        },
        wbUpload(data){
            return Axios.post('/Ppc/WbUpload', data)
        },
        lockWbParam(uploadData,tableData){
            let data = {
                uploadData: uploadData,
                tableData: tableData
            }
            return Axios.post('/Ppc/LockWbParam', data)
        },
        getEqpAllAreaList(){
            return Axios.get('/Ppc/GetEqpAllAreaList')
        },
        getAllRecipeParam(){
            return Axios.get('/Ppc/GetRecipeParamList')
        },
        getRecipeModelEnumList(modelId){
            return Axios.get('/Ppc/GetRecipeModelEnumList?modelId=' + modelId)
        },
        getWBRecipeNameList(eqpType, modelId, eqpId, recipeId, currentPage, pageSize){
            return Axios.get('/Ppc/GetWBRecipeNameList?eqpType=' + eqpType 
            + '&modelId=' + modelId
            + '&eqpId=' + eqpId 
            + '&recipeId=' + recipeId 
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        updateWbRecipeName(oldData,newData){
            let dataPost = {
                oldData: oldData,
                newData: newData
            }
            return Axios.post('/Ppc/UpdateWbRecipeName', dataPost)
        },
        parseWbRecipeData(recipeId, eqpId, modelId, prodType, recipeVer){
            let dataPost = {
                'RECIPE_ID': recipeId,
                'EQP_ID': eqpId,
                'MODEL_ID': modelId,
                'PROD_TYPE': prodType,
                'RECIPE_VER': recipeVer
            };
            return Axios.post('/Ppc/ParseWbRecipeData', dataPost)
        },
        convertWbRecipeDataToBinary(data){
            return Axios.post('/Ppc/ConvertWbRecipeDataToBinary', data)
        },
        getWbAlarmList(eqpType, modelId, eqpId, facId, startTime, endTime, currentPage, pageSize){
            return Axios.get('/Ppc/GetWbAlarmList?eqpType=' + eqpType 
            + '&modelId=' + modelId
            + '&eqpId=' + eqpId 
            + '&facId=' + facId 
            + '&startTime=' + startTime 
            + '&endTime=' + endTime 
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        getWbAlarmColumns(eqpType,modelId,eqpId,facId){
            return Axios.get('/Ppc/GetWbAlarmColumns?eqpType=' + eqpType 
            + '&modelId=' + modelId
            + '&eqpId=' + eqpId 
            + '&facId=' + facId)
        },
        getGoldenRecipeList(eqpType, modelId, prodType){
            return Axios.get('/GoldenRecipeCompare/GetGoldenRecipeList?eqpType=' + eqpType 
            + '&modelId=' + modelId
            + '&prodType=' + prodType)
        },
        execGoldenRecipeCompare(data){
            return Axios.post('/GoldenRecipeCompare/ExecGoldenRecipeCompare', data)
        },        
        exportRecipeBodyData(modelId, eqpId, recipeId, recipeVersion, prodType){
            return Axios.post('/Ppc/ExportRecipeBodyData', {
                'MODEL_ID': modelId,
                'EQP_ID': eqpId,
                'RECIPE_ID': recipeId,
                'RECIPE_VER': recipeVersion,
                'PROD_TYPE': prodType
            })
            //,{responseType: 'blob'})
        },
        checkRecipeBodyData(checkForm){
            return Axios.post('/Ppc/CheckRecipeBodyData', checkForm)
        },
        wbOfflineUpload(uploadForm){
            return Axios.post('/Ppc/WbOfflineUpload', uploadForm)
        }
    },
    waferMapConvert: {
        //初始化下拉框数据
        initComboRuleId(){
            return Axios.get('/WmcRule/GetAllRuleIdList')
        },   
        initComboGroupId(){
            return Axios.get('/WmcRuleGroup/GetAllGroupIdList')
        },
        initComboEmailTemplateId(){
            return Axios.get('/WmcEmailSetting/GetAllEmailTemplateList')
        },
        initComboSmtpId(){
            return Axios.get('/WmcEmailSetting/GetAllEmailSmtpList')
        },
        //规则库
        getRuleList(custId, groupId, version, regSearch, currentPage, pageSize){
            return Axios.get('/WmcRule/GetWmcRuleList?custId=' + custId
            + '&groupId=' + groupId
            + '&version=' + version
            + '&regSearch=' + regSearch
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        getRuleHistory(ruleId, startTime, endTime, currentPage, pageSize){
            return Axios.get('/WmcRule/GetWmcRuleHistory?ruleId=' + ruleId
            + '&startTime=' + startTime
            + '&endTime=' + endTime
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        saveOrUpdateRule(row){
            return Axios.post('/WmcRule/SaveOrUpdateRule', row)
        },
        delWmsRule(ruleId){
            return Axios.delete('/WmcRule/DelWmsRule?ruleId=' + ruleId)
        },
        importWmcRule(wmcRuleFile){
            return Axios.post('/WmcRule/ImportWmcRule', wmcRuleFile)
        },
        //规则组
        getWmcGroup(custId, regGroup, version){
            return Axios.get('/WmcRuleGroup/GetWmcGroup?custId=' + custId
            + '&regGroup=' + regGroup
            + '&version=' + version)
        },
        getRuleGroupList(groupId, version, custId, currentPage, pageSize){
            return Axios.get('/WmcRuleGroup/GetWmcRuleGroupList?groupId=' + groupId
            + '&version=' + version
            + '&custId=' + custId
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        getGroupHistory(groupId, version, custId, startTime, endTime, currentPage, pageSize){
            return Axios.get('/WmcRuleGroup/GetGroupHistory?groupId=' + groupId
            + '&version=' + version
            + '&custId=' + custId
            + '&startTime=' + startTime
            + '&endTime=' + endTime
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        saveOrUpdateRuleGroup(row){
            return Axios.post('/WmcRuleGroup/SaveOrUpdateRuleGroup', row)
        },
        delWmsRuleGroup(row){
            return Axios.delete('/WmcRuleGroup/DelWmsRuleGroup',{data: row})
        },
        bindWmcRule(data){
            return Axios.post('/WmcRuleGroup/BindWmcRule', data)
        },
        getWmcBindList(groupId, version){
            return Axios.get('/WmcRuleGroup/GetWmcBindList?groupId=' + groupId
            + '&version=' + version)
        },
        getWmcBindHistory(groupId, groupName, version, startTime, endTime, currentPage, pageSize){
            return Axios.get('/WmcRuleGroup/GetWmcBindHistory?groupId=' + groupId
            + '&groupName=' + groupName
            + '&version=' + version
            + '&startTime=' + startTime
            + '&endTime=' + endTime
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        getWmcPreComparisonResultByFile(checkForm){
            return Axios.post('/WmcModify/GetWmcPreComparisonResultByFile', checkForm)
        },
        //MAP 转换界面(预览)
        getBeforeWmcWaferIdList(custId, ruleId){
            return Axios.get('/WmcModify/GetBeforeWmcWaferIdList?custId=' + custId
            + '&ruleId=' + ruleId)
        },
        getWmcPreComparisonResultByWaferId(checkForm){
            return Axios.post('/WmcModify/GetWmcPreComparisonResultByWaferId', checkForm)
        },
        //MAP信息查询、MAP变更履历
        getAfterWmcWaferIdList(custId, ruleId, startTime, endTime){
            return Axios.get('/WmcModify/GetAfterWmcWaferIdList?custId=' + custId
            + '&ruleId=' + ruleId
            + '&startTime=' + startTime
            + '&endTime=' + endTime)
        },  
        //MAP信息查询     
        getWmcBeforeComparisonResult(checkForm){ 
            return Axios.post('/WmcModify/GetWmcBeforeComparisonResult', checkForm)
        },
        //MAP变更履历
        getWmcAfterComparisonResult(checkForm){
            return Axios.post('/WmcModify/GetWmcAfterComparisonResult', checkForm)
        },
        //WMC转换失败查询界面
        getWmcFailedQuery(waferId, failedPath, failedCount, currentPage, pageSize) {
            return Axios.get('/WmcModify/GetAllWmcFailedHistory?waferId=' + waferId 
            + "&failedPath=" + failedPath 
            + "&failedCount=" + failedCount 
            + "&Page=" + currentPage 
            + "&Size=" + pageSize)
        },
        //WMC邮件配置        
        getEmailSettingList(custId, groupId, currentPage, pageSize){
            return Axios.get('/WmcEmailSetting/GetEmailSettingList?custId=' + custId 
            + "&groupId=" + groupId
            + "&Page=" + currentPage 
            + "&Size=" + pageSize)
        },
        getEmailSendList(custId, groupId, startTime, endTime, currentPage, pageSize){
            return Axios.get('/WmcEmailSetting/GetEmailSendList?custId=' + custId 
            + "&groupId=" + groupId
            + '&startTime=' + startTime
            + '&endTime=' + endTime
            + "&Page=" + currentPage 
            + "&Size=" + pageSize)
        },
        getSmtpConfig(smtpId){
            return Axios.get('/WmcEmailSetting/GetSmtpConfig?smtpId=' + smtpId )
        },  
        getEmailTemplateConfig(templateId){
            return Axios.get('/WmcEmailSetting/GetEmailTemplateConfig?templateId=' + templateId )
        },      
        saveOrUpdateEmailSetting(custSetting){
            return Axios.post('/WmcEmailSetting/SaveOrUpdateEmailSettings', custSetting)
        },
        saveOrUpdateSmtpConfig(smtpSetting){
            return Axios.post('/WmcEmailSetting/SaveOrUpdateSmtpConfig', smtpSetting)
        },
        saveOrUpdateEmaiTemplate(emailTemplate){
            return Axios.post('/WmcEmailSetting/SaveOrUpdateEmaiTemplate', emailTemplate)
        },
        delEmailSetting(row){
            return Axios.delete('/WmcEmailSetting/DelEmailSetting',{data: row})
        }
    },
    rejectCode: {
        //拒料代码(悬浮显示原因)
        getRejectCodeList(modelId, eventName, currentPage, pageSize){
            return Axios.get('/RejectCode/GetRejectCodeList?modelId=' + modelId
            + '&eventName=' + eventName
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        saveOrUpdateDefectCode(row){
            return Axios.post('/RejectCode/SaveOrUpdateDefectCode', row)
        },
        delRejectCode(row){
            return Axios.delete('/RejectCode/DelRejectCode', {data: row})
        }
    },
    rejectCodeColor: {
        //拒料代码(不同工步BIN颜色)
        getRejectCodeColorList(modelId, currentPage, pageSize){
            return Axios.get('/RejectCodeColor/GetRejectCodeColorList?modelId=' + modelId
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        saveOrUpdateDefectCodeColor(row){
            return Axios.post('/RejectCodeColor/SaveOrUpdateDefectCodeColor', row)
        },
        delRejectCodeColor(row){
            return Axios.delete('/RejectCodeColor/DelRejectCodeColor', {data: row})
        }
    },
    waferInProcess: {
        //获取设备正在作业的Wafer并实时预览
        getWaferInProcessByEqpId(connectionId, facId, eqpType, modelId, eqpId){
            return Axios.get('/WaferInProcess/GetWaferInProcessByEqpId?eqpType=' + eqpType 
            + '&modelId=' + modelId 
            + '&eqpId=' + eqpId
            + '&facId=' + facId
            + '&connectionId=' + connectionId);
        },
        getDieInProcessByEqpId(eqpId){
            return Axios.get('/WaferInProcess/GetDieInProcessByEqpId?eqpId=' + eqpId);
        }
    },
    bpm: {
        //获取DNO流程模板下拉框
        getProcessKindCombList(isShowAll){
            return Axios.get('/Bpm/GetProcessKindCombList?isShowAll=' + isShowAll)
        },
        //获取DNO流程模板列表
        getProcessKindList(templateId, currentPage, pageSize){
            return Axios.get('/Bpm/GetProcessKindList?templateId=' + templateId
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        //获取流程绑定关系
        getProcessBindList(approveType, templateId, facId, eqpType, modelId){
            return Axios.get('/Bpm/GetProcessBindList?approveType=' + approveType
            + '&templateId=' + templateId
            + '&facId=' + facId
            + '&eqpType=' + eqpType
            + '&modelId=' + modelId)
        },
        //获取DNO流程实例详情
        getProcessTraceInfo(processId){
            return Axios.get('/Bpm/GetProcessTraceInfo?processId=' + processId)
        },
        //获取DNO流程实例详情(只过滤出各级审批信息（审批人、审批时间、审批备注）)
        getApproveInfoGroupByNode(processId){
            return Axios.get('/Bpm/GetApproveInfoGroupByNode?processId=' + processId)
        },
        //获取获BPM待办事项
        getProcessTaskList(bpmTaskType, processName, ownerName, startTime, endTime, currentPage, pageSize){
            return Axios.get('/Bpm/GetProcessTaskList?bpmTaskType=' + bpmTaskType
            + '&processName=' + processName
            + '&ownerName=' + ownerName
            + '&startTime=' + startTime
            + '&endTime=' + endTime
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        //绑定流程模板
        bindBpmProcess(row){
            return Axios.post('/Bpm/BindBpmProcess', row)
        },
        //创建(发起)流程
        createBpmProcess(approveData,bpmConfig,approveType){
            let dataPost = {
                'approveType': approveType,
                'approveData': approveData,
                'bpmConfig': bpmConfig
            }
            return Axios.post('/Bpm/CreateBpmProcess', dataPost)
        },
        //启动流程
        startBpmProcess(row){
            return Axios.post('/Bpm/StartBpmProcess', row)
        },
        //流程处理（同意或拒绝）
        executeProcess(processId,isAgree,executeRemark){
            let bpmRequestUrl = ''
            if(isAgree){
                bpmRequestUrl = '/Bpm/ExecuteBpmProcessApprove'
            }else{
                bpmRequestUrl = '/Bpm/ExecuteBpmProcessRefuse'
            }
            return Axios.post(bpmRequestUrl, {
                processId: processId,
                executeRemark: executeRemark
            })
        }
    },
    ink: {
        getWaferInfo(lotId,waferId,scanSearch) {
            return Axios.get('/Ink/GetWaferInfo?lotId=' + lotId 
            + '&waferId=' + waferId
            + '&scanSearch=' + scanSearch)
        },
        inkPreview(inkV){
            return Axios.post('/Ink/InkPreview',inkV)
        },
        inkSave(waferMap){
            return Axios.post('/Ink/InkSave',waferMap)
        },
        getAllRuleList(searchParam){
            return Axios.get('/InkRule/GetAllInkRuleList?searchParam=' + searchParam)
        },
        getRuleList(inkWay, inkType, inkTurns, inkCode, currentPage, pageSize){
            return Axios.get('/InkRule/GetInkRuleList?inkWay=' + inkWay
            + '&inkType=' + inkType
            + '&inkTurns=' + inkTurns
            // + '&inkCode=' + inkCode
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        saveOrUpdateInkRule(row) {
            return Axios.post('/InkRule/SaveOrUpdateRule', row);
        },
        delInkRule(ruleId){
            return Axios.delete('/InkRule/DelInkRule?ruleId=' + ruleId)
        },
        GetWaferMapData(lotId, waferId) {
            return Axios.get('/Ink/GetWaferMapData?lotId=' + lotId + '&waferId=' + waferId)
        },
        GetWaferMap_Data(lotId, waferId) {
            return Axios.get('/Ink/GetWaferMapData?lotId=' + lotId + '&waferId=' + waferId)
        },
    },
    waferBinCodeSettings: {
        //获取客户waferBinCodeAndColor的相关设置
        getList(custId, currentPage, pageSize){
            return Axios.get('/WaferBinCodeSettings/GetList?custId=' + custId
            + '&Page=' + currentPage
            + '&Size=' + pageSize)
        },
        getBinRuleDetails(custId,ruleId){
            return Axios.get('/WaferBinCodeSettings/GetBinRuleDetails?custId=' + custId
            + '&ruleId=' + ruleId)
        },
        getWaferColor(lotId,waferId,waferVersion,custId){
            return Axios.get('/WaferBinCodeSettings/GetWaferMapColorSettings?custId=' + custId
            + '&lotId=' + lotId
            + '&waferId=' + waferId
            + '&waferVersion=' + waferVersion)
        },
        saveOrUpdateBinColorBase(waferMapCodeList) {
            return Axios.post('/WaferBinCodeSettings/SaveOrUpdateBinColorBase', waferMapCodeList)
        },
        saveOrUpdateBinColorWafer(binColorWafer) {
            return Axios.post('/WaferBinCodeSettings/SaveOrUpdateBinColorWafer', binColorWafer)
        },
        saveOrUpdateBinColorLot(binColorLot) {
            return Axios.post('/WaferBinCodeSettings/SaveOrUpdateBinColorLot', binColorLot)
        },
        delBinRule(row){
            return Axios.delete('/WaferBinCodeSettings/DelBinRule',{data: row})
        },
        enableBinRule(row){
            return Axios.post('/WaferBinCodeSettings/EnableBinRule',row)
        }
    },
    Mes:{
        GetOutSumData(cycle,starttime,endtime){
            return Axios.get("/Mes/GetOutSumData?cycle=" + cycle +"&starttime=" +starttime +"&endtime=" +endtime)
        },
        GetOutPutData(cycle,eqptype,shift,starttime,endtime){
            return Axios.get("/Mes/GetOutPutData?cycle=" + cycle +"&eqptype=" + eqptype +"&shift=" +shift + "&starttime=" + starttime +"&endtime=" + endtime
              )
        }
    }
}