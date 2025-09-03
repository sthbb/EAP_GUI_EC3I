<script type="text/javascript">
/*
本文件作用域为全局，所有需要默认静态变量的页面都可以在此设置，
为了方便维护，请按照规则生成默认静态变量。
ps：默认静态变量在测试环境中，可按开发者需求，自由设置，
在生产环境中，这些默认变量则全部为空字符串，为了方便开发者减少不必要的操作，
请在编辑默认静态变量时区分测试和生产环境，process.env.NODE_ENV === "production"?'xxx':'xxx'。
*/
/*
命名规则：
所有命名规则遵从驼峰命名法。
若该变量适用于所有页面，则按照：XXX_Global的格式命名，例如：mainColor_Global；("xxx"指代特有功能或特有描述);
若该变量仅适用于某个模块的所有页面，则按照：xx模块_xxx的格式命名，例如：stripMap_ModelID,则stripMap_ModelID指的是stripMap模块所有页面默认的编号id；
若该变量仅适用于某个模块的某个页面，则按照：xx页面_xxx的格式命名，例如：eqpInfo_ModelID，同上；
本文件已区分好各模块编辑区域，若有需要，可自建新的区域已便于区分。

命名规则仅供参考，若有更好的命名方法，欢迎提供指导。
qianwei@wuxixinxiang.com 2022/05/09
*/
/* 
使用方法：
****************
this.GLOBAL.XXX
****************
*/

//<全局静态变量>*********
const defaultColor = "#fff";
const pageSize_global = 15;
//*********</全局静态变量>

//<报表管理>*********
//TOP10报警记录 
const EptAlarmReport_FAC_ID = process.env.NODE_ENV === "production" ? '' : "CZHY-C"
const EptAlarmReport_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//设备报警记录
const EptEqpAlarmReport_START_TIME = process.env.NODE_ENV === "production" ? new Date() : new Date(2021, 1, 1, 10, 10)
//OEE报表
const EptEqpOeeReport_STRAT_TIME = process.env.NODE_ENV === "production" ? new Date() : new Date(2021, 10, 1, 10, 10)
//程序参数对比
const EptRecipeParaCheckReport_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "WaferSaw"
//设备锁机状态
const EptLockStatus_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const EptLockStatus_EQP_ID = process.env.NODE_ENV === "production" ? '' : "HDB005"
//产出报表分析
const EptOutPutReport_REPORT_TYPE = process.env.NODE_ENV === "production" ? '' : "output"

//*********</报表管理>

//<看板>*********

//*********</看板>

//<设备基准信息>*********
//设备列表
const eqpInfo_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const eqpInfo_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//设备型号管理
const eqpModel_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//厂别管理
const factory_FAC_ID = process.env.NODE_ENV === "production" ? '' : "FAC_1"
//参数管理
const eqpParam_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const eqpParam_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//参数组管理
const paramGroup_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const paramGroup_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
const paramGroup_PARA_TYPE = process.env.NODE_ENV === "production" ? '' : "ALL"
//参数规格管理
const paramScale_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "Endura_Multi_Cathode"
const paramScale_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "PVD"
const paramScale_EQP_ID = process.env.NODE_ENV === "production" ? '' : "MJA01"
const paramScale_PROD_TYPE = process.env.NODE_ENV === "production" ? '' : "P"
//警报规格管理
const alarmScale_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const alarmScale_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//关键报警属性
const alarmProps_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const alarmProps_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
//烤箱参数管理
const ovenParam_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "JAGUAR-A6"
const ovenParam_RECIPE_ID = process.env.NODE_ENV === "production" ? '' : "JJKK"
//报警履历
const alarmReport_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const alarmReport_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
const alarmReport_EQP_ID = process.env.NODE_ENV === "production" ? '' : "ALL"
//状态履历
const eqpStateReport_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "AD830"
const eqpStateReport_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "DieBond"
const eqpStateReport_EQP_ID = process.env.NODE_ENV === "production" ? '' : "ALL"
//设备参数管理
const eqpParamManage_MODEL_ID = process.env.NODE_ENV === "production" ? '' : "Endura_Multi_Cathode"
const eqpParamManage_EQP_TYPE = process.env.NODE_ENV === "production" ? '' : "PVD"
const eqpParamManage_EQP_ID = process.env.NODE_ENV === "production" ? '' : "MJA01"


//*********</设备基准信息>

//<Strip管理>*********
const stripMapEdit_lotID = process.env.NODE_ENV === "production" ? '' : 'AHX2219M026.003'
const stripMapDel_lotID = process.env.NODE_ENV === "production" ? '' : "AHX2219M026.003"
const stripMapDieIdSearch_stripId = process.env.NODE_ENV === "production" ? '' : "LSN2118M025.001-01";
const stripMapDieIdSearch_dieId = process.env.NODE_ENV === "production" ? '' : "01400101090202";
const stripMapDieTrace_dieId = process.env.NODE_ENV === "production" ? '' : "07602501010101";
const stripMapDieTrace_custId = process.env.NODE_ENV === "production" ? '' : "LSN";
const stripMapEditByLot_lotID = process.env.NODE_ENV === "production" ? '' : "LSN2118M025.001";
const stripMapGenerate_lotID = process.env.NODE_ENV === "production" ? '' : "AHX2219M026.003";//"LSN2118M025.001";
const stripMapGenerate_eqpId = process.env.NODE_ENV === "production" ? '' : "D1500-0470";
const stripMapGenerate_stripId = process.env.NODE_ENV === "production" ? '' : "LSN2118M025.001-01";
const stripMapLotMerget_leftLotId = process.env.NODE_ENV === "production" ? '' : "AHX2219M026.003";
const stripMapLotMerget_rightLotId = process.env.NODE_ENV === "production" ? '' : "BVE2213M292.004";
const stripMapModifyRecords_lotId = process.env.NODE_ENV === "production" ? '' : "AHX";
const stripMapOriginal_stripId = process.env.NODE_ENV === "production" ? '' : "A36096_01-19-06";
const stripMapSummary_lotId = process.env.NODE_ENV === "production" ? '' : "AHX2219M026.003";
const stripMapTraceList_waferId = process.env.NODE_ENV === "production" ? '' : "FUB193-03";
const stripMapUploadFailHist_lotId = process.env.NODE_ENV === "production" ? '' : "BVE2035M556.008";
const stripMappingMergeOriginFile_lotId = process.env.NODE_ENV === "production" ? '' : "CRS2245N006.007"
const stripMappingMergeStripFile_stripId = process.env.NODE_ENV === "production" ? '' : "CRS2245N006.007-01"
//*********</Strip管理>

//<Wafer管理>*********
const WMMWaferMapView_lotId = process.env.NODE_ENV === "production" ? '' : "T4YS96.00";
const WMMWaferMapView_waferId = process.env.NODE_ENV === "production" ? '' : "FUB193-03";
const WMMWaferMapView_custId = process.env.NODE_ENV === "production" ? '' : "LSN";
const WMMWaferMapHistory_waferId = process.env.NODE_ENV === "production" ? '' : "K5CNA-04";
const WMMWaferMapHistory_custId = process.env.NODE_ENV === "production" ? '' : "AGB";
const WMMWaferMapDownload_lotId = process.env.NODE_ENV === "production" ? '' : "FUB193.1";
const WMMLotLinkWithWafer_lotId = process.env.NODE_ENV === "production" ? '' : "LSN2112M037.011-08";
const waferEdit_waferId = process.env.NODE_ENV === "production" ? '' : "WGRYN011ESE3";
const waferEdit_custId = process.env.NODE_ENV === "production" ? '' : "S0001";
const eMapWiRowct= process.env.NODE_ENV === "production" ? '' : "208";
//*********</Wafer管理>

//<配方操作>*********
///配方下载
const recipeDownload_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeDownload_eqpModel = process.env.NODE_ENV === "production" ? '' : 'ESEC2100'
const recipeDownload_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
const recipeDownload_recipeId = process.env.NODE_ENV === "production" ? '' : 'recipeUpload/recipe_002'
///配方版本下载
const recipeDownloadByVer_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeDownloadByVer_eqpModel = process.env.NODE_ENV === "production" ? '' : 'ESEC2100'
const recipeDownloadByVer_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
const recipeDownloadByVer_recipeState = process.env.NODE_ENV === "production" ? '' : 'Y'
const recipeDownloadByVer_recipeId = process.env.NODE_ENV === "production" ? '' : 'recipeUpload/recipe_002'
///配方配置上传
const recipeUploadSetting_eqpType = process.env.NODE_ENV === "production" ? '' : 'PVD'
const recipeUploadSetting_eqpModel = process.env.NODE_ENV === "production" ? '' : 'Endura_Multi_Cathode'
const recipeUploadSetting_eqpId = process.env.NODE_ENV === "production" ? '' : 'MJA01'
const recipeUploadSetting_recipeState = process.env.NODE_ENV === "production" ? '' : 'A'
const recipeUploadSetting_recipeId = process.env.NODE_ENV === "production" ? '' : 'SingleOven/SCPL/test0425_02/22'
///程序审核
const recipeApprove_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeApprove_eqpModel = process.env.NODE_ENV === "production" ? '' : 'ESEC2100'
const recipeApprove_recipeId = process.env.NODE_ENV === "production" ? '' : 'recipeUpload/recipe_001.dbrcp'
const recipeApprove_prodType = process.env.NODE_ENV === "production" ? '' : 'P'
const recipeApprove_recipeState = process.env.NODE_ENV === "production" ? '' : 'A'
const recipeApprove_recipeVer = process.env.NODE_ENV === "production" ? '' : '001'
///程序审核前道
const recipeApprovePre_eqpType = process.env.NODE_ENV === "production" ? '' : 'PVD'
const recipeApprovePre_eqpModel = process.env.NODE_ENV === "production" ? '' : 'Endura_Multi_Cathode'
const recipeApprovePre_eqpId = process.env.NODE_ENV === "production" ? '' : 'MJA01'
///配方SETUP
const recipeDownloadBySetup_eqpType = process.env.NODE_ENV === "production" ? '' : 'PVD'
const recipeDownloadBySetup_eqpModel = process.env.NODE_ENV === "production" ? '' : 'Endura_Multi_Cathode'
const recipeDownloadBySetup_eqpId = process.env.NODE_ENV === "production" ? '' : 'MJA01'
///程序设置
const recipeSetting_eqpType = process.env.NODE_ENV === "production" ? '' : 'PVD'
const recipeSetting_eqpModel = process.env.NODE_ENV === "production" ? '' : 'Endura_Multi_Cathode'
const recipeSetting_eqpId = process.env.NODE_ENV === "production" ? '' : 'MJA01'
const recipeSetting_recipeId = process.env.NODE_ENV === "production" ? '' : 'SingleOven/SCPL/test0425_02/22'
const recipeSetting_recipeState = process.env.NODE_ENV === "production" ? '' : 'A'
//*********</配方操作>

//<配方履历>*********
///卡控拦截记录
const abnormalRecord_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const abnormalRecord_eqpModel = process.env.NODE_ENV === "production" ? '' : 'AD830'
const abnormalRecord_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
///参数校验履历
const paramCheckHistory_eqpType = process.env.NODE_ENV === "production" ? '' : 'WaferSaw'
const paramCheckHistory_eqpModel = process.env.NODE_ENV === "production" ? '' : 'DFD6362'
const paramCheckHistory_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
const paramCheckHistory_RecipeId = process.env.NODE_ENV === "production" ? '' : '701-MCU05A'
///配方上传履历
const recipeUploadHistory_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeUploadHistory_eqpModel = process.env.NODE_ENV === "production" ? '' : 'ESEC2100'
const recipeUploadHistory_eqpId = process.env.NODE_ENV === "production" ? '' : 'All'
const recipeUploadHistory_recipeState = process.env.NODE_ENV === "production" ? '' : 'A'
///配方下载履历
const recipeDownloadHistory_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeDownloadHistory_eqpModel = process.env.NODE_ENV === "production" ? '' : 'AD830'
const recipeDownloadHistory_eqpId = process.env.NODE_ENV === "production" ? '' : 'All'
///配方审核履历
const recipeApproveHistory_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeApproveHistory_eqpModel = process.env.NODE_ENV === "production" ? '' : 'ESEC2100'
const recipeApproveHistory_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
///配方设置履历
const recipeSettingHistory_eqpType = process.env.NODE_ENV === "production" ? '' : 'DieBond'
const recipeSettingHistory_eqpModel = process.env.NODE_ENV === "production" ? '' : 'AD830'
const recipeSettingHistory_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
///参数管理
const recipeManagementHistory_eqpModel = process.env.NODE_ENV === "production" ? '' : 'LAM_2300E6'
//*********</配方履历>

//<配方管理>*********
///配方查询
const recipeView_eqpType = process.env.NODE_ENV === "production" ? '' : 'PVD'
const recipeView_eqpModel = process.env.NODE_ENV === "production" ? '' : 'Endura_Multi_Cathode'
const recipeView_eqpId = process.env.NODE_ENV === "production" ? '' : 'MJA01'
///配方优先级
const chamberRecipeManagement_eqpType = process.env.NODE_ENV === "production" ? '' : 'PVD'
const chamberRecipeManagement_eqpModel = process.env.NODE_ENV === "production" ? '' : 'Endura_Multi_Cathode'
const chamberRecipeManagement_eqpId = process.env.NODE_ENV === "production" ? '' : 'ALL'
//*********</配方管理>

//<锁定管理>*********
///锁定历史记录
const lockHistory_facId = process.env.NODE_ENV === "production" ? '' : "CZHY-C";
const lockHistory_EqpType = process.env.NODE_ENV === "production" ? '' : "WireBond";
const lockHistory_ModleId = process.env.NODE_ENV === "production" ? '' : "EAGLE_XTREME_GOCU";
const lockRemove_facId = process.env.NODE_ENV === "production" ? '' : "CZHY-C";
const lockRemove_EqpType = process.env.NODE_ENV === "production" ? '' : "DieBond";
const lockRemove_ModleId = process.env.NODE_ENV === "production" ? '' : "AD830";
const lockRepeat_facId = process.env.NODE_ENV === "production" ? '' : "FAC_1";
//*********</锁定管理>

//<系统管理>*********

//*********</系统管理>

export default {
  //<全局静态变量>*********
  defaultColor,
  pageSize_global,
  //*********</全局静态变量>

  //<报表管理>*********
  EptAlarmReport_FAC_ID,
  EptAlarmReport_EQP_TYPE,
  EptEqpAlarmReport_START_TIME,
  EptEqpOeeReport_STRAT_TIME,
  EptRecipeParaCheckReport_EQP_TYPE,
  EptLockStatus_MODEL_ID,
  EptLockStatus_EQP_ID,
  EptOutPutReport_REPORT_TYPE,
  //*********</报表管理>

  //<看板>*********

  //*********</看板>

  //<设备基准信息>*********

  eqpInfo_MODEL_ID,
  eqpInfo_EQP_TYPE,
  eqpModel_EQP_TYPE,
  factory_FAC_ID,
  eqpParam_MODEL_ID,
  eqpParam_EQP_TYPE,
  paramGroup_MODEL_ID,
  paramGroup_EQP_TYPE,
  paramGroup_PARA_TYPE,
  paramScale_MODEL_ID,
  paramScale_EQP_TYPE,
  paramScale_EQP_ID,
  paramScale_PROD_TYPE,
  alarmScale_MODEL_ID,
  alarmScale_EQP_TYPE,
  alarmProps_MODEL_ID,
  alarmProps_EQP_TYPE,
  ovenParam_MODEL_ID,
  ovenParam_RECIPE_ID,
  alarmReport_MODEL_ID,
  alarmReport_EQP_TYPE,
  alarmReport_EQP_ID,
  eqpStateReport_MODEL_ID,
  eqpStateReport_EQP_TYPE,
  eqpStateReport_EQP_ID,
  eqpParamManage_MODEL_ID,
  eqpParamManage_EQP_TYPE,
  eqpParamManage_EQP_ID,
  //*********</设备基准信息>

  //<Strip管理>*********
  stripMapEdit_lotID,
  stripMapDel_lotID,
  stripMapDieIdSearch_stripId,
  stripMapDieIdSearch_dieId,
  stripMapDieTrace_dieId,
  stripMapDieTrace_custId,
  stripMapEditByLot_lotID,
  stripMapGenerate_lotID,
  stripMapGenerate_eqpId,
  stripMapGenerate_stripId,
  stripMapLotMerget_leftLotId,
  stripMapLotMerget_rightLotId,
  stripMapModifyRecords_lotId,
  stripMapOriginal_stripId,
  stripMapSummary_lotId,
  stripMapTraceList_waferId,
  stripMapUploadFailHist_lotId,
  stripMappingMergeOriginFile_lotId,
  stripMappingMergeStripFile_stripId,
  //*********</Strip管理>

  //<Wafer管理>*********
  WMMWaferMapView_lotId,
  WMMWaferMapView_waferId,
  WMMWaferMapView_custId,
  WMMWaferMapHistory_waferId,
  WMMWaferMapHistory_custId,
  WMMWaferMapDownload_lotId,
  WMMLotLinkWithWafer_lotId,
  waferEdit_custId,
  waferEdit_waferId,
  eMapWiRowct,
  //*********</Wafer管理>

  //<配方操作>*********
  recipeDownload_eqpType,
  recipeDownload_eqpModel,
  recipeDownload_eqpId,
  recipeDownload_recipeId,
  recipeDownloadByVer_eqpType,
  recipeDownloadByVer_eqpModel,
  recipeDownloadByVer_eqpId,
  recipeDownloadByVer_recipeState,
  recipeDownloadByVer_recipeId,
  recipeUploadSetting_eqpType,
  recipeUploadSetting_eqpModel,
  recipeUploadSetting_eqpId,
  recipeUploadSetting_recipeState,
  recipeUploadSetting_recipeId,
  recipeApprove_eqpType,
  recipeApprove_eqpModel,
  recipeApprove_recipeId,
  recipeApprove_prodType,
  recipeApprove_recipeState,
  recipeApprove_recipeVer,
  recipeApprovePre_eqpType,
  recipeApprovePre_eqpModel,
  recipeApprovePre_eqpId,
  recipeDownloadBySetup_eqpType,
  recipeDownloadBySetup_eqpModel,
  recipeDownloadBySetup_eqpId,
  recipeSetting_eqpType,
  recipeSetting_eqpModel,
  recipeSetting_eqpId,
  recipeSetting_recipeId,
  recipeSetting_recipeState,
  //*********</配方操作>

  //<配方履历>*********
  abnormalRecord_eqpType,
  abnormalRecord_eqpModel,
  abnormalRecord_eqpId,
  paramCheckHistory_eqpType,
  paramCheckHistory_eqpModel,
  paramCheckHistory_eqpId,
  paramCheckHistory_RecipeId,
  recipeUploadHistory_eqpType,
  recipeUploadHistory_eqpModel,
  recipeUploadHistory_eqpId,
  recipeUploadHistory_recipeState,
  recipeDownloadHistory_eqpType,
  recipeDownloadHistory_eqpModel,
  recipeDownloadHistory_eqpId,
  recipeApproveHistory_eqpType,
  recipeApproveHistory_eqpModel,
  recipeApproveHistory_eqpId,
  recipeSettingHistory_eqpType,
  recipeSettingHistory_eqpModel,
  recipeSettingHistory_eqpId,
  recipeManagementHistory_eqpModel,
  //*********</配方履历>

  //<配方管理>*********
  recipeView_eqpType,
  recipeView_eqpModel,
  recipeView_eqpId,
  chamberRecipeManagement_eqpType,
  chamberRecipeManagement_eqpModel,
  chamberRecipeManagement_eqpId,


  //*********</配方管理>

  //<锁定管理>*********
  lockHistory_facId,
  lockRepeat_facId,
  lockRemove_ModleId,
  lockRemove_EqpType,
  lockRemove_facId,
  lockHistory_ModleId,
  lockHistory_EqpType
  //*********</锁定管理>

  //<系统管理>*********

  //*********</系统管理>
};
</script>
