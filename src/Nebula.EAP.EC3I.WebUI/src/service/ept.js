/**
 *
 *   API中心, 所有API都应该在这里定义.
 *
 */

import Axios from "axios";
import router from "../router"
import i18n from '../commn/i18n'
import el from 'element-ui'

export default {
    Common: {
        getEqpType() {
            return Axios.get('/Common/GetEqpType');
        },
        getEqpModelByType(eqpType) {
            return Axios.get('/Common/GetEqpModelByType', {
                params: {
                    eqp_type: eqpType
                }
            });
        },
        getEqpIdByModel(modelId) {
            return Axios.get('/Common/GetEqpIdByModel', {
                params: {
                    model_id: modelId
                }
            });
        },
        getEqpIdByModelAndFacId(modelId, facId) {
            return Axios.get('/Common/getEqpIdByModelAndFacId', {
                params: {
                    model_id: modelId,
                    fac_id: facId
                }
            });
        },
        GetCustEqpTypeInfo(eqpType) {
            return Axios.get('/Common/GetCustEqpTypeInfo', {
                params: {
                    eqpType: eqpType
                }
            });
        },
        GetEqpFacId(eqpType,modelId,facId) {
            return Axios.get('/Common/GetEqpFacId', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    facId: facId
                }
            });
        },
        GetEqpInfoList(eqpType,modelId,eqpId,facId,controlState,cimEqp) {
            return Axios.get('/Common/GetEqpInfoList', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    eqpId: eqpId,
                    facId: facId,
                    controlState: controlState,
                    cimEqp: cimEqp,
                }
            });
        },
        UpdateEqpInfo(data){
            return Axios.post('/Common/UpdateEqpInfo', data);
        },
        RemovePadInfo(data){
            return Axios.post('/Common/UpdatePadInfo', data);
        },
        AddPadInfo(data){
            return Axios.post('/Common/AddPadInfo', data);
        },
        GetAssetsInfoList(assetsId,eqpType,modelId,facId) {
            return Axios.get('/Common/GetAssetsInfoList', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    assetsId: assetsId,
                    facId: facId,
                }
            });
        },
        RemoveEmailInfo(data){
            return Axios.post('/Common/UpdateEmailInfo', data);
        },
        AddEmailInfo(data){
            return Axios.post('/Common/AddEmailInfo', data);
        },
        GetEmailInfoList(userId,eqpType,modelId,facId,currentPage,pageSize) {
            return Axios.get('/Common/GetEmailInfoList', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    userId: userId,
                    facId: facId,
                    currentPage: currentPage,
                    pagerCount:pageSize,
                }
            });
        },
        GetAllUser() {
            return Axios.get('/Common/GetAllUser', {
                params: {
                }
            });
        },
        CheckUserInfo(userId) {
            return Axios.get('/Common/CheckUserInfo', {
                params: {
                    userId: userId,
                }
            });
        },
    },
    Report: {
        // getEqpOeeByDay() {
        //     return Axios.get('/Ept/GetEqpOeeByDay?eqp_id='+dat1 +'mod='+dat2);
        // },
        GetEqpOeeInfo(facId,eqpType,modelId,dataType,endTime) {
            return Axios.get('/Ept/GetEqpOeeInfo',{
                params:{
                    facId :facId,
                    eqpType :eqpType,
                    modelId:modelId,
                    dataType:dataType,
                    endTime:endTime
                }
            });
        },
        GetEqpCoeeOeeInfo(facId,eqpType,modelId,eventTime){
            return Axios.get('/Ept/GetEqpCoeeOeeInfo',{
                params:{
                    facId :facId,
                    eqpType :eqpType,
                    modelId:modelId,
                    eventTime:eventTime
                }
            });
        },
        getEqpReportInfo(facId,eqpType,modelId,dataType,endTime,searchType) {
            return Axios.get('/Ept/GetEqpReportInfo',{
                params:{
                    facId :facId,
                    eqpType :eqpType,
                    modelId:modelId,
                    dataType:dataType,
                    endTime:endTime,
                    searchType:searchType,
                }
            });
        },
        GetEqpRunTimePercentageInfo(facId,eqpType,modelId,eqpId,dateTime,dateType) {
            return Axios.get('/Ept/GetEqpRunTimePercentageInfo',{
                params:{
                    facId :facId,
                    eqpType :eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    dateTime:dateTime,
                    dateType:dateType,
                }
            });
        },
        GetEqpMtbafByHour(facId,eqpType,modelId,eqpId,dateTime,dataType) {
            return Axios.get('/Ept/GetEqpMtbafByHour',{
                params:{
                    facId :facId,
                    eqpType :eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    dateTime:dateTime,
                    dataType:dataType,
                }
            });
        },
        GetEqpOeeChartInfo(eqpType,modelId,startTime,endTime,facId) {
            return Axios.get('/Ept/GetEqpOeeChartInfo', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    startTime: startTime,
                    endTime: endTime,
                    facId: facId
                }
            });
        },
        GetEqpHist(eqpType,modelId,startTime,endTime,facId) {
            return Axios.get('/Ept/GetEqpHist', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    startTime: startTime,
                    endTime: endTime,
                    facId: facId
                }
            });
        },
        GetEqpGlrChartInfo(eqpType,modelId,facId,dateTime) {
            return Axios.get('/Ept/GetEqpGlrChartInfo', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                    facId: facId,
                    dateTime: dateTime,
                }
            });
        },
        GetOeeEqpStateHist(eqpType,startTime,endTime,facId,modelId) {
            return Axios.get('/Ept/GetOeeEqpStateHist', {
                params: {
                    eqpType: eqpType,
                    startTime: startTime,
                    endTime: endTime,
                    facId: facId,
                    modelId : modelId
                }
            });
        },
        getEqpEfficiencyStateByModel(modelId) {
            return Axios.get('/Ept/GetEqpEfficiencyStateByModel', {
                params: {
                    model_id: modelId
                }
            });
        },
        getEqpEfficiencyStateCountByModel(modelId) {
            return Axios.get('/Ept/GetEqpEfficiencyStateCountByModel', {
                params: {
                    model_id: modelId
                }
            });
        },
        getEqpEfficiencyStateCountDetByModel(modelId) {
            return Axios.get('/Ept/GetEqpEfficiencyStateCountDetByModel', {
                params: {
                    model_id: modelId
                }
            });
        },
        getRecipeParaCheckNG(startTime, endTime, modelId, eqpId){
            return Axios.get('/Ept/getRecipeParaCheckNG',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    modelId:modelId,
                    eqpId:eqpId
                }
            });
        },
        getEqpGreenRate(startTime, endTime, eqpType, currentPage, pageSize){
            return Axios.get('/Ept/GetEqpGreenRate',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    eqpType:eqpType,
                    Page:currentPage, 
                    Size:pageSize
                }
            })
        },
        exportEqpDataInfo(startTime, endTime, eqpType){
            return Axios.get('/Ept/GetEqpGreenRateChart',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    eqpType:eqpType,
                }
            });

        },
        GetEqpOeeInfoC(facId,eqpType,modelId,eqpId,startTime,endTime,dataType,dataMode){
            return Axios.get('/Ept/GetEqpOeeInfoC',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    dataType:dataType,
                    dataMode:dataMode
                }
            });
        },
        getEqpAlarmReportByEqp(facId,eqpType,modelId,eqpId,startTime, endTime,alarmId,alarmLevel, currentPage,pageSize){
            return Axios.get('/Ept/GetEqpAlarmReportByEqp',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    alarmId:alarmId,
                    alarmLevel:alarmLevel,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });

        },
        getEqpAlarmReportChart(facId,eqpType,modelId,eqpId,startTime, endTime,alarmId,alarmLevel){
            return Axios.get('/Ept/GetEqpAlarmReporChart',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    alarmId:alarmId,
                    alarmLevel:alarmLevel,
                }
            });

        },
        getRepeatAlarmReportByEqp(facId, eqpType, modelId, eqpId, startTime, endTime, alarmId, currentPage, pageSize){
            return Axios.get('/Ept/GetRepeatAlarmReportByEqp',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    alarmId:alarmId,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });
        },
        getRepeatAlarmReportChart(facId,eqpType,modelId,eqpId,startTime, endTime){
            return Axios.get('/Ept/GetRepeatAlarmReporChart',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                }
            });

        },
        PostOutPutImage(sendEmailFac) {
            let formData = new FormData();
            // formData.append('base64url', base64url);
           for (let i=0;i<sendEmailFac.length;i++){
               formData.append('FAC_ID', sendEmailFac[i].facId);
               formData.append('EQP_TYPE', sendEmailFac[i].eqpType);
               formData.append('IMAGE', sendEmailFac[i].image);
           }
            let config = {
                headers: {
                    'Content-Type': 'multipart/form-data'
                }
            }
            return Axios.post('/Ept/PostOutPutImage', formData,config);
            // return  Axios({
            //     method: 'post',
            //     url: '/Ept/PostOutPutImage',
            //     data: {
            //         base64url:base64url,
            //         eqpType:eqpType
            //     }
            // });

        },
        GetEqpLotUphInfo(facId,eqpType,modelId,eqpId,startTime, endTime,recipeId,diePart, pkgSize,custId,currentPage,pageSize){
            return Axios.get('/Ept/GetEqpLotUphInfo',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    recipeId:recipeId,
                    diePart:diePart,
                    pkgSize:pkgSize,
                    custId:custId,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });

        },
        GetEqpLotUphRecord(facId,eqpType,modelId,eqpId,startTime, endTime,recipeId,diePart,pkgSize,custId,currentPage,pageSize){
            return Axios.get('/Ept/GetEqpLotUphRecord',{
                params:{
                    startTime:startTime,
                    endTime:endTime,
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    recipeId:recipeId,
                    diePart:diePart,
                    pkgSize:pkgSize,
                    custId:custId,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });

        },
        GetLotProgressInfo(facId, eqpType, modelId, eqpId, lotId,lotState,searchTime, currentPage, pageSize){
            return Axios.get('/Ept/GetLotProgressInfo',{
                params:{
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    lotId:lotId,
                    lotState:lotState,
                    searchTime:searchTime,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });
        },
        GetLotProgressList(facId, eqpType, modelId, eqpId, lotId,lotState,searchTime, currentPage, pageSize){
            return Axios.get('/Ept/GetLotProgressList',{
                params:{
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    lotId:lotId,
                    lotState:lotState,
                    searchTime:searchTime,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });
        },
        getTop20ParaCheckNgList() {
            return Axios.get('/Ept/getTop20ParaCheckNgList');
        },
        getRecipeNgListByRecipeId(recipeId,facId,beginTime,endTime){
            return Axios.get('/Ept/getRecipeNgListByRecipeId?recipeId=' + recipeId+ '&facId=' + facId + '&beginTime=' + beginTime + '&endTime=' + endTime);
        },
        getRecipeNgListByRecipeIdModelId(recipeId,modelId,facId,beginTime,endTime){
            return Axios.get('/Ept/getRecipeNgListByRecipeIdModelId?recipeId=' + recipeId + '&modelId=' + modelId+ '&facId=' + facId + '&beginTime=' + beginTime + '&endTime=' + endTime);
        },
        getRecipeNgListQueryByCriteria(facId,eqpType,modelId,eqpId,beginTime,endTime){
            return Axios.get('/Ept/getRecipeNgListQueryByCriteria?facId=' + facId + '&eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&beginTime=' + beginTime + '&endTime=' + endTime);
        },
        getRecipeNgListInfo(facId,eqpType,modelId,eqpId,beginTime,endTime){
            return Axios.get('/Ept/getRecipeNgListInfo?facId=' + facId + '&eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&beginTime=' + beginTime + '&endTime=' + endTime);
        },
        GetCheckFailNameInfoList(facId,eqpType,modelId,starttime,endTime){
            return Axios.get('/Ept/GetCheckFailNameInfoList?facId=' + facId + '&eqpType=' + eqpType + '&modelId=' + modelId  + '&starttime=' + starttime + '&endTime=' + endTime);
        },
        getRecipeParaNgDetailDataByRecipeIdModelId(recipeId,modelId){
            return Axios.get('/Ept/getRecipeParaNgDetailDataByRecipeIdModelId?recipeId=' + recipeId + '&modelId=' + modelId);
        },
        getUtilizationBaseDataQueryByCriteria(eqpType,modelId,eqpId,mesState,beginTime,endTime){
            return Axios.get('/Ept/getUtilizationBaseDataQueryByCriteria?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId + '&mesState=' + mesState + '&beginTime=' + beginTime + '&endTime=' + endTime);
        },
        getUtilizationData(facId,eqpType,modelId,eqpId,mesState,beginTime,endTime){
            return Axios.get('/Ept/getUtilizationData?eqpType=' + eqpType + '&modelId=' + modelId + '&eqpId=' + eqpId  + '&mesState=' + mesState + '&beginTime=' + beginTime + '&endTime=' + endTime + '&facId=' + facId );
        },

        getFacIdDieBondEqpState() {
            return Axios.get('/Ept/getFacIdDieBondEqpState');
        },
        getAlarmSpec(modelId,alarmId,alarmText,isSetAction,alarmState) {
            return Axios.get('/Ept/GetAlarmSpec',{
                params:{
                    modelId:modelId,
                    alarmId:alarmId,
                    alarmText:alarmText,
                    isSetAction:isSetAction,
                    alarmState:alarmState,
                }
            });
        },
        InsertAlarmSpec(data) {
            return Axios.get('/Ept/InsertAlarmSpec', data);
        },
        rejectAlarmSpec(selectRecords) {
            return Axios.get('/Ept/RejectAlarmSpec',selectRecords);
        },
        getAuditState(modelId,alarmId) {
            return Axios.get('/Ept/GetAuditState',{
                params:{
                    modelId:modelId,
                    alarmId:alarmId,
                }
            });
        },
        updateAlarmSpec(selectRecords) {
            return Axios.post('/Ept/UpdateAlarmSpec',selectRecords);
        },
        agreeEventPower(eqpType,modelId) {
            return Axios.get('/Ept/GetEqpGlrChartInfo', {
                params: {
                    eqpType: eqpType,
                    modelId: modelId,
                }
            });
        },
        GetCheckServerList(facId, eqpType, modelId, eqpId, currentPage, pageSize){
            return Axios.get('/Ept/GetCheckServerList',{
                params:{
                    facId:facId,
                    eqpId:eqpId,
                    eqpType:eqpType,
                    modelId:modelId,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                }
            });
        },

    },
    MDM: {
        getEqpModelByType(eqpType) {
            return Axios.get('/Common/GetEqpModelByType', {
                params: {
                    eqp_type: eqpType
                }
            });
        },
        //获取设备对应的开关设置汇总
        getEqpFunManager(eqpType,modelId,eqpId,facId)
        {
            let url='/Ept/GetEqpFunManager?eqpType='+eqpType+'&facId='+facId;
            if(modelId)
            {
                url+='&modelId='+modelId;
            }
            if(eqpId)
            {
                url+='&eqpId='+eqpId;
            }
            return Axios.get(url);
        },
        //保存设备开关状态
        saveEqpLockInfo(saveData){
            return Axios.post('/Ept/SaveEqpLockInfo', saveData);
        },
        //批量保存开关状态
        saveBatchEqpLockInfo(batchSaveData){
            return Axios.post('/Ept/SaveBatchEqpLockInfo', batchSaveData);
        },
        //获取已设置开关的设备
        getSetEqpIds(switchId){
            return Axios.get('/Ept/GetSetEqpIds?switchId='+switchId);
        },
        //获取设备型号对应的开关设置汇总
        getModelFunManagerSummary(eqpType,modelId,facId)
        {
            let url='/Ept/GetModelFunManagerSummary?eqpType='+eqpType+'&facId='+facId;
            if(modelId)
            {
                url+='&modelId='+modelId;
            }
            return Axios.get(url);
        },
        //获取设备对应的开关设置汇总
        getEqpFunManagerSummary(eqpType,modelId,eqpId,facId)
        {
            let url='/Ept/GetEqpFunManagerSummary?eqpType='+eqpType+'&facId='+facId;
            if(modelId)
            {
                url+='&modelId='+modelId;
            }
            if(eqpId)
            {
                url+='&eqpId='+eqpId;
            }
            return Axios.get(url);
        },
        //删除设备开关设置
        deleteEqpFuncManager(eqpId){
            return Axios.delete('/Ept/DeleteEqpFuncManager?eqpId='+eqpId);
        },
        GetRecipeList(facId,eqpType,modelId,eqpId,recipeId,BDId,pkgType,prodType,lotType) {
            return Axios.get('/Ept/GetRecipeList', {
                params: {
                    modelId: modelId,
                    eqpId: eqpId,
                    facId: facId,
                    eqpType: eqpType,
                    recipeId: recipeId,
                    BDId: BDId,
                    pkgType: pkgType,
                    prodType: prodType,
                    lotType: lotType,
                }
            });
        },
    },
    //*************************************
    Paperless:{
        getEqpType() {
            return Axios.get('/Paperless/GetEqpType');
        },
        getEqpModelByType(eqpType) {
            return Axios.get('/Paperless/GetEqpModelByType', {
                params: {
                    eqp_type: eqpType
                }
            });
        },
        getEqpInfoById(eqpId){
            return Axios.get('/Paperless/GetEqpInfoById', {
                params: {
                    eqpId: eqpId
                }
            });
        },
        GetEqpInfo(eqpId,lotId,step,microIp){
            return Axios.get('/Paperless/GetEqpInfo', {
                params: {
                    eqpId: eqpId,
                    lotId: lotId,
                    step: step,
                    microIp: microIp,
                }
            });
        },
        getFormType() {
            return Axios.get('/Paperless/GetFormType');
        },
        getPkgGroup() {
            return Axios.get('/Paperless/GetPkgGroup');
        },
        getCustCode() {
            return Axios.get('/Paperless/getCustCode');
        },
        getMatType() {
            return Axios.get('/Paperless/getMatType');
        },
        getDeviceId() {
            return Axios.get('/Paperless/getDeviceId');
        },
        getCustDevice() {
            return Axios.get('/Paperless/getCustDevice');
        },
        getCheckCode() {
            return Axios.get('/Paperless/getCheckCode');
        },
        GetLotId(eqpId) {
            return Axios.get('/Paperless/GetLotId',{
                params: {
                    eqpId: eqpId,
                }});
        },
        GetImage(url){
            return Axios.get('/Paperless/GetImage',{params:{
                url:url
            }});
        },
        GetFile(url){
            return Axios.get('/Paperless/GetFile',{params:{
                    url:url
                }},{responseType: 'blob'});
        },
        getSpotCheckList(eqpType,modelId, checkType, eqpId,  lotId,recipeId, pkgGroup, custCode, position,deviceId,matType){
            return Axios.get('/Paperless/GetSpotCheckList',{
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    checkType:checkType,
                    eqpId:eqpId,
                    lotId:lotId,
                    recipeId:recipeId,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    position:position,
                    deviceId:deviceId,
                    matType:matType,
                }});
        },
        getSpotCheckSpec(eqpType, modelId,eqpId,checkType,lotId,recipeId, pkgGroup, custCode, position,deviceId,matType){
            return Axios.get('/Paperless/GetSpotCheckSpec',{
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    checkType:checkType,
                    lotId:lotId,
                    recipeId:recipeId,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    position:position,
                    deviceId:deviceId,
                    matType:matType,
                }});
        },
        InsertSpotCheckListHist(list){
            //list['CHECK_TYPE_CODE']=checkType
            //console.log(list,list.CHECK_TYPE_CODE,checkType)
            return Axios.post('/Paperless/InsertSpotCheckListHist',
                list,
            );
        },
        UpdateSpotCheckList(list){
            return Axios.post('/Paperless/UpdateSpotCheckList',
                list,
            );
        },
        InsertCheckSpec(list){
            return Axios.post('/Paperless/InsertCheckSpec',
                list,
            );
        },
        UpdateCheckSpec(list){
            return Axios.post('/Paperless/UpdateCheckSpec',
                list,
            );
            //console.log(list)
        },
        UpdateCheckSpecByItem(list){
            return Axios.post('/Paperless/UpdateCheckSpecByItem',
                list,
            );
            //console.log(list)
        },
        getCheckCodeByEqptype(eqpType) {
            return Axios.get('/Paperless/getCheckCodeByEqptype',{params:{eqpType:eqpType}});
        },
        GetCheckSpecList(eqpType,modelId,FormType,PkgGroup,CustCode,MatType,DeviceId,CustDevice){
            return Axios.get('/Paperless/GetCheckSpecList',{
            params:{
                eqpType:eqpType,
                modelId:modelId,
                FormType:FormType,
                PkgGroup:PkgGroup,
                CustCode:CustCode,
                MatType:MatType,
                DeviceId:DeviceId,
                CustDevice:CustDevice
            }});
        },
        GetCheckFormList1(eqpType,modelId,FormType,PkgGroup,CustCode,CheckTypeCode, currentPage,pageSize){
            return Axios.get('/Paperless/GetCheckFormList1',{
            params:{
                eqpType:eqpType,
                modelId:modelId,
                FormType:FormType,
                PkgGroup:PkgGroup,
                CustCode:CustCode,
                CheckTypeCode:CheckTypeCode,
                currentPage:currentPage,
                pagerCount:pageSize
            }});
        },
        GetCheckRelationList1(eqpType,modelId,FormType,PkgGroup,CustCode,CheckTypeCode,eventUser){
            return Axios.get('/Paperless/GetCheckRelationList1',{
            params:{
                eqpType:eqpType,
                modelId:modelId,
                FormType:FormType,
                PkgGroup:PkgGroup,
                CustCode:CustCode,
                CheckTypeCode:CheckTypeCode,
            }});
        },
        GetCheckFormList(eqpType,modelId,FormType,PkgGroup,CustCode,CheckTypeCode,MatType,DeviceId,CustDevice){
            return Axios.get('/Paperless/GetCheckFormList',{
            params:{
                eqpType:eqpType,
                modelId:modelId,
                FormType:FormType,
                PkgGroup:PkgGroup,
                CustCode:CustCode,
                MatType:MatType,
                DeviceId:DeviceId,
                CustDevice:CustDevice,
                CheckTypeCode:CheckTypeCode
            }});
        },
        GetCheckRelationList(eqpType,modelId,FormType,PkgGroup,CustCode,CheckTypeCode,position,deviceId,matType,custDevice){
            return Axios.get('/Paperless/GetCheckRelationList',{
            params:{
                eqpType:eqpType,
                modelId:modelId,
                FormType:FormType,
                PkgGroup:PkgGroup,
                CustCode:CustCode,
                CheckTypeCode:CheckTypeCode,
                position:position,
                deviceId:deviceId,
                matType:matType,
                custDevice:custDevice,
            }});
        },
        GetCheckStateInfo(FacId,eqpType,TypeCode,FormType,startTime,endTime){
            return Axios.get('/Paperless/GetCheckStateInfoList',{
                params:{
                    FacId:FacId,
                    eqpType:eqpType,
                    TypeCode:TypeCode,
                    FormType:FormType,
                    startTime:startTime,
                    endTime:endTime,
                }});
        },
        PostCheckRelation(list){
            return Axios.post('/Paperless/PostCheckRelation',
                list,

            );
        },
        DeleteCheckRelation(list){
            return Axios.delete('/Paperless/DeleteCheckRelation',
                {data:list},
            );
        },
        DeleteCheckSpecList(list){
            return Axios.delete('/Paperless/DeleteCheckSpecList',
                {data:list},
            );
        },
        ImportCheckSpec(checkspec){
            return Axios.post('/Paperless/ImportCheckSpec',
                checkspec,
            );
        },
        getCheckSpec(eqpType, modelId,eqpId,checkType,lotId,recipeId,pkgGroup,custCode,position,cv,deviceId,matType,lot,waferType,microId,measure){
            return Axios.get('/Paperless/getCheckSpec',
            {
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    checkType:checkType,
                    lotId:lotId,
                    recipeId:recipeId,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    position:position,
                    cv:cv,
                    deviceId:deviceId,
                    matType:matType,
                    lot:lot,
                    waferType:waferType,
                    microId:microId,
                    measure:measure,
                }});
        },
        getHeaderTitle(facId,eqpType, modelId,formType,checkType,fileVersion){
            return Axios.get('/Paperless/GetHeaderTitle',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType,
                    checkType:checkType,
                    fileVersion:fileVersion,
                }});
        },
        getQaCheckSpec(eqpType, modelId,eqpId,checkType,lotId,pkgGroup,custCode,cv,custDevice){
            return Axios.get('/Paperless/getQaCheckSpec',{
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    checkType:checkType,
                    lotId:lotId,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    cv:cv,
                    custDevice:custDevice,
                }});
        },
        getCheckList(setupGuid){
            return Axios.get('/Paperless/getCheckList',{
                params:{
                    setupGuid:setupGuid
                }});
        },
        getQaCheckList(eqpType,modelId,checkType, eqpId, lotId, recipeId,pkgGroup,custCode,shiftitem,custDevice){
            return Axios.get('/Paperless/getQaCheckList',{
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    checkType:checkType,
                    pkgGroup:pkgGroup,
                    eqpId:eqpId,
                    lotId:lotId,
                    recipeId:recipeId,
                    custCode:custCode,
                    shiftitem:shiftitem,
                    custDevice:custDevice,
                }});
        },
        getPlanReport(step,department, datatime){
            return Axios.get('/Paperless/getPlanReport',{
                params:{
                    modelType:step,
                    department:department,
                    duedate:datatime,
                }});
        },
        InsertQaCheckListHist(list){
            //list['CHECK_TYPE_CODE']=checkType
            //console.log(list,list.CHECK_TYPE_CODE,checkType)
            return Axios.post('/Paperless/InsertQaCheckListHist',
                list,
            );
        },
        InsertPlanReportHist(list){
            //list['CHECK_TYPE_CODE']=checkType
            //console.log(list,list.CHECK_TYPE_CODE,checkType)
            return Axios.post('/Paperless/InsertPlanReportHist',
                list,
            );
        },
        UpdatePlanReport(list){
            return Axios.post('/Paperless/UpdatePlanReport',
                list,
            );
            // console.log(list)
        },
        UpdateQaCheckList(list){
            return Axios.post('/Paperless/UpdateQaCheckList',
                list,
            );
            // console.log(list)
        },
        InsertCheckListHist(list){
            //list['CHECK_TYPE_CODE']=checkType
            //console.log(list,list.CHECK_TYPE_CODE,checkType)
            return Axios.post('/Paperless/InsertCheckListHist',
                list,
            );
        },
        InsertSpotCheckList(lotId, eqpId, checkType, pkgGroup, custCode, recipeId, eventUser){
            return Axios.post('/Paperless/InsertSpotCheckList?lotId=' + lotId + '&eqpId=' + eqpId + '&checkType=' + checkType + '&pkgGroup=' + pkgGroup + '&custCode=' + custCode + '&recipeId=' + recipeId + '&eventUser=' + eventUser);
        },
        refreshPara(eqpId,pid){
            return Axios.get('/Paperless/refreshPara',{
                params:{
                    eqpId:eqpId,
                    pid:pid
                }});
        },
        checkResult(list){
            return Axios.post('/Paperless/CheckResult',
                list,
            );
            // console.log(list)
        },
        UpdateCheckList(list){
            return Axios.post('/Paperless/UpdateCheckList',
                list,
            );
            // console.log(list)
        },
        updateSkipFlag(list){
            return Axios.post('/Paperless/UpdateSkipFlag',list);
            // console.log(list)
        },
        updateCheckUser(list){
            return Axios.post('/Paperless/UpdateCheckUser',list);
            // console.log(list)
        },
        // upload(path){
        //     // console.log(path);
        //     return Axios.get('/Paperless/upload',{
        //         params: {
        //             path: path,
        //         }}
        //     );
        // }
        PostImage(data) {
            let formData = new FormData();
            // console.log(data[0].NAME)
            for (let i=0;i<data.length;i++){
                formData.append('NAME', data[i].NAME);
                formData.append('IMAGE', data[i].IMAGE);
                formData.append('MODEL_ID', data[i].MODEL_ID);
            }
            let config = {
                headers: {
                    'Content-Type': 'multipart/form-data'
                }
            }
            // console.log(formData)
            return Axios.post('/Paperless/PostImage', formData,config);
        },
        PostFile(data) {
            let formData1 = new FormData();
            console.log(data[0].FILE)
            formData1.append('NAME', data[0].NAME);
            formData1.append('FILE', data[0].FILE);
            formData1.append("file", data[0].FILE);
            let config = {
                headers: {
                    'Content-Type': 'multipart/form-data'
                }
            }
            // console.log(formData)
            return Axios.post('/Paperless/PostFile', formData1,config, {responseType: 'arraybuffer'}).then(this.ExportFile).catch(function (error)
            {
                console.log(error)
            });
        },
        getMESLOTInfo(lotId){
            return Axios.get('/Paperless/GetMESLOTInfo',{
                params:{
                    lotId:lotId,
                }
            });
        },
        getCheckType(eqpType) {
            return Axios.get('/Paperless/getCheckType',{
                params:{
                    eqpType:eqpType,
                }
            });
        },
        getCheckTypeCode(eqpType,modelId,formType) {
            return Axios.get('/Paperless/getCheckTypeCode',{
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType,
                }
            });
        },
        getAllMicroId(microIp) {
            return Axios.get('/Paperless/GetAllMicroId',{
                params:{
                    microIp:microIp
                }
            });
        },
        CheckDirectory(destFilePath){
            return Axios.post('/Paperless/CheckDirectoryAndMakeMyWilson3?destFilePath=/Tools/CIMTEST/'+destFilePath);
        },
        GetCheckHist(facId, eqpType, modelId, eqpId, formType,lotId, shiftItem, pkgGroup, custCode,
                     startTime, endTime,checkType,eventUser,deviceId, currentPage,pageSize,type,fileVersion){
            return Axios.get('/Paperless/GetCheckHist',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    formType:formType,
                    lotId:lotId,
                    shiftItem:shiftItem,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    startTime:startTime,
                    endTime:endTime,
                    checkType:checkType,
                    eventUser:eventUser,
                    deviceId:deviceId,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                    type:type,
                    fileVersion:fileVersion,
                }});
        },
        GetCheckReport(facId, eqpType, modelId, eqpId, formType,lotId, shiftItem, pkgGroup, custCode,
                     startTime, endTime,checkType,eventUser,deviceId, currentPage,pageSize,type,fileVersion){
            return Axios.get('/Paperless/GetCheckReport',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    eqpId:eqpId,
                    formType:formType,
                    lotId:lotId,
                    shiftItem:shiftItem,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    startTime:startTime,
                    endTime:endTime,
                    checkType:checkType,
                    eventUser:eventUser,
                    deviceId:deviceId,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                    type:type,
                    fileVersion:fileVersion,
                }});
        },
        getItemInfo(facId, eqpType, modelId, formType, pkgGroup, custCode){
            return Axios.get('/Paperless/getItemInfo',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType,
                    pkgGroup:pkgGroup,
                    custCode:custCode
                }});
        },
        getPosition(eventUser){
            return Axios.get('/Paperless/getPosition',{
                params:{
                    eventUser:eventUser,
                }
            });
        },
        getMicroscopeData(checkType, checkItem, lotId){
            return Axios.get('/Paperless/getMicroscopeData',{
                params:{
                    checkType:checkType,
                    checkItem:checkItem,
                    lotId:lotId,
                }
            });
        },
        checkEqpId_HANMI_2WDA(eqpId){
            return Axios.get('/Paperless/checkEqpId_HANMI_2WDA',{
                params:{
                    eqpId:eqpId,
                }
            });
        },
        checkEqpId_GS600(eqpId){
            return Axios.get('/Paperless/checkEqpId_GS600',{
                params:{
                    eqpId:eqpId,
                }
            });
        },
        getFileVersion(eqpType, modelId, formType){
            return Axios.get('/Paperless/getFileVersion',{
                params:{
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType
                }
            });
        },
        getEdcFormTitle(facId, eqpType, modelId, formType, checkTypeCode, fileVersion){
            return Axios.get('/Paperless/getEdcFormTitle',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType,
                    checkTypeCode:checkTypeCode,
                    fileVersion:fileVersion
                }
            });
        },
        getExportFormTitle(facId, eqpType){
            return Axios.get('/Paperless/getExportFormTitle',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                }
            });
        },
        importFormTitleList(list){
            return Axios.post('/Paperless/importFormTitleList', list);
        },
        postCheckFormTitle(list){
            return Axios.post('/Paperless/postCheckFormTitle',
                list
            );
        },
        postDeleteCheckFormTitle(list){
            return Axios.post('/Paperless/postDeleteCheckFormTitle',
                list
            );
        },
        getRECheckList(eqpType){
            return Axios.get('/Paperless/GetRECheckList',{
                params:{
                    eqpType:eqpType,
                }});
        },
        deleteRECheckList(list){
            return Axios.delete('/Paperless/DeleteRECheckList',
                {data:list},
            );
        },

        saveRECheckInfo(list){
            return Axios.post('/Paperless/UpdateRECheckList',list);
        },
        getBDCheckItem() {
            return Axios.get('/Paperless/getBDCheckItem');
        },
        getBDName() {
            return Axios.get('/Paperless/GetBDName');
        },
        getSubList() {
            return Axios.get('/Paperless/GetSubList');
        },
        saveSubList(list){
            return Axios.post('/Paperless/SaveSubList',list);
        },
        ImportSubList(list){
            return Axios.post('/Paperless/ImportSubList', list);
        },
        getCheckItems(checkCondition){
            return Axios.get('/Paperless/GetCheckItems',{
                params:{
                    checkCondition:checkCondition,
                }
            });
        },
        getValues(checkCondition, checkItem){
            return Axios.get('/Paperless/GetValues',{
                params:{
                    checkCondition:checkCondition,
                    checkItem:checkItem,
                }
            });
        },
        getRecipeSpec(eqpType,formType,recipeId){
            return Axios.get('/Paperless/GetRecipeSpec',{
                params:{
                    eqpType:eqpType,
                    formType:formType,
                    recipeId:recipeId
                }
            });
        },
        getRecipeItems(eqpType,formType,pkgGroup,custCode,recipeId){
            return Axios.get('/Paperless/GetRecipeItems',{
                params:{
                    eqpType:eqpType,
                    formType:formType,
                    pkgGroup:pkgGroup,
                    custCode:custCode,
                    recipeId:recipeId
                }
            });
        },
        saveRecipeSpec(list){
            return Axios.post('/Paperless/SaveRecipeSpec',list);
        },
        getAllRecipe(eqpType,formType,recipeId){
            return Axios.get('/Paperless/GetAllRecipe',{
                params:{
                    eqpType:eqpType,
                    formType:formType,
                    recipeId:recipeId
                }
            });
        },
        deleteRecipeSpec(list){
            return Axios.delete('/Paperless/DeleteRecipeSpec',
                {data:list},
            );
        },
        UpdateCheckReport(list){
            return Axios.post('/Paperless/UpdateCheckReport',list);
        },
        getEdcMesCode(eqpType){
            return Axios.get('/Paperless/getEdcMesCode',{
                params:{
                    eqpType:eqpType
                }
            });
        },
        getEdcCodeLink(facId, eqpType, modelId, formType, mesCheckName, checkName){
            return Axios.get('/Paperless/getEdcCodeLink',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType,
                    mesCheckName:mesCheckName,
                    checkName:checkName
                }
            });
        },
        getExportCheckMesCodeBinding(facId, eqpType){
            return Axios.get('/Paperless/getExportCheckMesCodeBinding',{
                params:{
                    facId:facId,
                    eqpType:eqpType
                }
            });
        },
        postCheckMesCodeBinding(list){
            return Axios.post('/Paperless/postCheckMesCodeBinding',
                list
            );
        },

        importCheckMesCodeBindingList(list){
            return Axios.post('/Paperless/importCheckMesCodeBindingList',
                list
            );
        },
        getCheckStateSummaryList(facId, eqpType, modelId, formType, eqpId, recipeId, lotId, checkTypeList,
                                 formStateList, startTime, endTime,currentPage,pageSize, checkTypeList2){
            return Axios.get('/Paperless/getCheckStateSummaryList',{
                params:{
                    facId:facId,
                    eqpType:eqpType,
                    modelId:modelId,
                    formType:formType,
                    eqpId:eqpId,
                    recipeId:recipeId,
                    lotId:lotId,
                    checkTypeList:checkTypeList,
                    formStateList:formStateList,
                    startTime:startTime,
                    endTime:endTime,
                    currentPage:currentPage,
                    pagerCount:pageSize,
                    checkTypeList2:checkTypeList2,
                }
            });
        },
        // getCheckStateList(eqpType, modelId, formType, eqpId, lotId,workStation,){
        //     return Axios.get('/Paperless/GetCheckStateList',{
        //         params:{
        //             eqpType:eqpType,
        //             modelId:modelId,
        //             formType:formType,
        //             eqpId:eqpId,
        //             lotId:lotId,
        //             workStation:workStation
        //         }
        //     });
        // }
        getCheckStateList(setupGuid){
            return Axios.get('/Paperless/GetCheckStateList',{
                params:{
                    setupGuid:setupGuid
                }
            });
        },
        getWebClientIp(){
            return Axios.get('/Paperless/GetWebClientIp');
        },
        getAllCheckItems(eqpType,formType){
            return Axios.get('/Paperless/GetAllCheckItems',{
                params:{
                    eqpType:eqpType,
                    formType:formType
                }
            });
        },
        saveRangeList(list){
            return Axios.post('/Paperless/SaveRangeList',list);
        },
        getAllRange(eqpType,formType,condition){
            return Axios.get('/Paperless/GetAllRange',{
                params:{
                    eqpType:eqpType,
                    formType:formType,
                    condition:condition,
                }
            });
        },
    },
    FabEqp: {
        NotifyEqp(eqpId){
            return Axios.post('/FabEqp/NotifyEqp?eqpId=' + eqpId); 
        }
    }

}


