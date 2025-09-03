<template>
  <el-container style="min-width: fit-content;border: 1px solid #dcdfe6;background-color: white;">
    <el-aside style="width: 310px;margin-left: 10px;border-right: 1px solid #dcdfe6;overflow-x: hidden;"> 
        <el-tag class="my-tag">{{ $t('tag_wb_recipe_upload') }}</el-tag>
        <vxe-form
            ref="searchForm" 
            title-width="100"
            title-align="right"
            :rules="validRules"
            :data="searchForm">
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
                <eqp-type 
                    v-model="searchForm.EQP_TYPE" 
                    :placeholder="$t('tg_placeholder')"
                    clearable 
                    @change="eqpTypeChange">
                </eqp-type>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
                <eqp-model 
                    ref="eqpModel" 
                    v-model="searchForm.MODEL_ID" 
                    :placeholder="$t('tg_placeholder')"
                    clearable 
                    @change="modelIdChange">
                </eqp-model>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_area_id')" field="AREA_ID">
                <vxe-select v-model="searchForm.AREA_ID" :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in eqpAreaList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_upload_recipeType')" field="PROD_TYPE">
                <vxe-select v-model="searchForm.PROD_TYPE">
                    <vxe-option v-for="item in prodTypeList" 
                        :key="item.value" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_eqp_id')" field="EQP_ID">
                <eqp-id ref="eqpId" 
                    v-model="searchForm.EQP_ID"
                    :placeholder="$t('tg_placeholder')"
                    clearable>
                </eqp-id>
            </vxe-form-item>
            <vxe-form-item :title="$t('ppc_for_wb')" field="FOR_WB">
                <vxe-checkbox v-model="searchForm.FOR_WB" :content="$t('tb_lock_param_range')"></vxe-checkbox>
            </vxe-form-item>            
            <vxe-form-item class="my-vxe-form-item" :title="$t('frm_item_recipe_upload_macRecipe')" field="RECIPE_ID">
                <el-row>
                  <el-col :span="12">
                    <vxe-input style="width: 100%;" v-model="searchForm.RECIPE_ID"></vxe-input> 
                  </el-col>
                  <el-col :span="12">
                    <vxe-checkbox style="padding-left: 12px;" v-model="searchForm.FILE_UPLOAD" :content="$t('ppc_file_upload')"></vxe-checkbox>
                  </el-col>
                </el-row>
            </vxe-form-item>
            <vxe-form-item v-show="searchForm.FILE_UPLOAD" class="my-vxe-form-item" field="FILE_UPLOAD_DATA">
                <el-upload ref="xUpload"
                    action                                   
                    :drag="true"
                    :multiple="false" 
                    :show-file-list="true"
                    :auto-upload="true"
                    :before-upload="beforeUpload"                     
                    :http-request="checkRecipeBodyData"> 
                    <i class="el-icon-upload"></i>
                    <div class="el-upload__text">将文件拖到此处，或<em>点击上传</em></div>
                </el-upload>
            </vxe-form-item> 
            <vxe-form-item :title="$t('frm_item_recipe_upload_subOrSup')" title-width="auto" field="SubOrSup"> 
                <vxe-radio-group class="my-vxe-radio-group" v-model='searchForm.SubOrSup'>
                    <vxe-radio label='Sub' :content="$t('tb_menu_subroutine')"></vxe-radio>
                    <vxe-radio label='Sup' :content="$t('tb_menu_parentprogram')"></vxe-radio>
                </vxe-radio-group>
            </vxe-form-item>
            <vxe-form-item class="my-vxe-form-item" :title="$t('ppc_upload_reason')" field="REMARK"> 
                <vxe-input v-model="searchForm.REMARK"></vxe-input>
            </vxe-form-item>
            <vxe-form-item class="my-vxe-form-item" style="text-align:right;"> 
                <template v-if="searchForm.FOR_WB">
                    <vxe-button status="primary" :content="$t('btn_get_recipe')" @click="getWbRecipeData">{{$t('btn_get_recipe')}}</vxe-button>
                </template>
                <template v-else>
                    <vxe-button status="primary" :content="$t('btn_upload')" @click="wbUpload">{{$t('btn_upload')}}</vxe-button>
                </template>
            </vxe-form-item>
        </vxe-form>
    </el-aside>
    <el-main style="min-width: 440px;padding: 0 10px 10px 10px;">
        <el-row>
            <el-tag class="my-tag">{{ $t('tag_wb_recipe_param') }}</el-tag>
        </el-row>
        <el-row style="height: calc(100% - 133px)">
            <vxe-table class="my-vxe-table"
                    ref="xTable"
					border
					resizable
					keep-source
					highlight-current-row
					highlight-hover-row 
					auto-resize
					align="center"
                    height="100%"
					:data="tableData">
				<vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
				<vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')"></vxe-table-column>
				<vxe-table-column field="PARA_MODE" :title="$t('tb_menu_paramode')"></vxe-table-column>
				<vxe-table-column field="TARGET" :title="$t('param_card_para_target')"></vxe-table-column>
                <vxe-table-column field="UPPER_LIMIT" :title="$t('tb_menu_upper')"></vxe-table-column>
				<vxe-table-column field="LOWER_LIMIT" :title="$t('tb_menu_lower')"></vxe-table-column>
				<vxe-table-column field="PARA_UNITS" :title="$t('Unit')"></vxe-table-column>
                <vxe-table-column field="PARA_TYPE" :title="$t('tb_PARA_TYPE')"></vxe-table-column>
			</vxe-table>
        </el-row>
        <el-row>
            <vxe-pager style="background: #fff"
				:loading="loading" 
				:current-page="tablePage.currentPage" 
				:page-size="tablePage.pageSize" 
				:total="tablePage.totalResult" 
				:layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
				@page-change="handlePageChange">
			</vxe-pager>
        </el-row>
        <el-row style="float: right;">
          <vxe-button status="primary" @click="lockParamAndUpload">{{$t('btn_wb_upload')}}</vxe-button>
        </el-row>
    </el-main>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";

export default {
    components: {
        eqpType: eqpType,
        eqpModel: eqpModel,
        eqpId: eqpId,
    },
    data(){
        return{
            loading: false,
            isValidFile: false,
            eqpTypeList: [],
            eqpModelList: [],
            eqpAreaList: [],
            prodTypeList: [],
            fileCountLimit: 1,
            getRecipeDataList: [],
            tableData: [],
            tablePage: {
                currentPage: 1,
                pageSize: this.GLOBAL.pageSize_global,
                totalResult: 0
            },
            searchForm: {        
                EQP_TYPE: '',
                MODEL_ID: '',
                AREA_ID: '',
                PROD_TYPE: '',
                EQP_ID: '',
                FOR_WB: false,
                RECIPE_ID: '',
                FILE_UPLOAD: '',
                REMARK: '',
                SubOrSup: 'Sub'
            },
            validRules: {
                EQP_TYPE: [
                    { required: true, message: this.$t("tb_validator_eqpType") }
                ],
                MODEL_ID: [
                    { required: true, message: this.$t("tb_validator_model_id") }
                ],
                PROD_TYPE: [
                    { required: true, message: this.$t("tb_validator_prodType") }
                ],
                EQP_ID: [
                    { required: true, message: this.$t("tb_validator_eqp_id") }
                ],
                RECIPE_ID: [
                    { required: true, message: this.$t("tb_validator_recipe_id") }
                ],
                SubOrSup: [
                    { required: true, message: this.$t("tb_validator_subOrSup") }
                ]
            }
        }
    },
    created() {
        this.$nextTick(() => {
            this.initComboEqpArea()
            this.initComboProdType() 
        })
    },
    methods: {
        eqpTypeChange() {
            this.searchForm.MODEL_ID = undefined;
            if (this.searchForm.EQP_TYPE) {
                this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE)
            } else {
                this.$refs.eqpModel.eqpModelList = [];
            }
        },
        modelIdChange() {
            this.searchForm.EQP_ID = undefined;
            if (this.searchForm.EQP_TYPE && this.searchForm.MODEL_ID) {
                this.$refs.eqpId.initComboEqpId(
                this.searchForm.EQP_TYPE,
                this.searchForm.MODEL_ID
                )
            } else {
                this.$refs.eqpId.eqpIdList = [];
            }
        },
        initComboEqpArea() {
            this.$api.ppc.getEqpAllAreaList().then((res) => {
                this.eqpAreaList = res.data.map((item) => {
                    return {
                        id: item.value,
                        value: item.value,
                        label: item.label,
                    };
                })
            })
        },
        initComboProdType() {
            this.$api.eqpManagement.getProdTypeList().then((res) => {
                this.prodTypeList = res.data.map((item) => {
                    return {
                        id: item.ENUM_VAL,
                        value: item.ENUM_VAL,
                        label: item.ENUM_VAL,
                    };
                })
                this.searchForm.PROD_TYPE = "P";
            })
        },
        getTable(currentPage,pageSize) {  
            let pageStart = (currentPage >=1 ? currentPage - 1 : 0) * pageSize;
            let pageEnd = pageStart + pageSize;
            return new Promise((resolve) => {
                this.tableData = this.getRecipeDataList.slice(pageStart,pageEnd)
                resolve(this.tableData)
            })
        },
        handlePageChange({ currentPage, pageSize }) {
            this.tablePage.currentPage = currentPage
            this.tablePage.pageSize = pageSize
            this.getTable(currentPage,pageSize)
        },
        async getWbRecipeData() {
            //校验表单必填项
            const errMap = await this.$refs.searchForm.validate().catch((errMap) => errMap)
            if (errMap) {
                return;
            }
            //获取文件流
            const checkForm = new FormData() 
            if(!!this.searchForm.FILE_UPLOAD){                
                let xUploadFileList = this.$refs.xUpload['uploadFiles'] 
                if(xUploadFileList.length > 0){
                    checkForm.append('file', xUploadFileList[0]['raw'])
                }else{
                    //msg_recipe_data_invalid 请上传有效配方文件！
                    this.$show.openWarning(this.$t('msg_recipe_data_invalid'))
                    return;
                }
                checkForm.append('isUploadFile', 'Y')
            }else{
                checkForm.append('isUploadFile', 'N')
            }
            //获取表单其他参数
            let eqpId = this.searchForm.SubOrSup=='Sup'?'ALL':this.searchForm.EQP_ID;  
            let modelId = this.searchForm.MODEL_ID;            
            checkForm.append('modelId', modelId)
            checkForm.append('eqpId', eqpId)
            checkForm.append('recipeId', this.searchForm.RECIPE_ID)
            checkForm.append('prodType', this.searchForm.PROD_TYPE)
            //发送请求
            this.$api.ppc.getWbRecipeData(checkForm).then(async(res) => {
                if(!res.data.IsOk){
                    this.$show.openWarning(res.data.Msg)
                    return;
                }
                const _Dict = this.$utils.toArray(res.data.Dict['PARAMETER'])
                if(_Dict.length == 0){
                    this.$show.not_find_data()
                    return;
                }          
                const modeRes = await this.$api.ppc.getRecipeModelEnumList(modelId) 
                if(!modeRes.data.IsOk){
                    this.$show.openWarning(modeRes.data.Msg)
                    return;
                } 
                this.$api.ppc.getAllRecipeParam(modelId).then((result) => {
                    let vaildTableData = []
                    this.$utils.toArray(_Dict).map((item)=>{
                        const selItem = result.data.List.find((resultItem)=>resultItem.PARA_NAME == item.PARAMETER_NAME)
                        if(!!selItem){
                            const paramMode = (selItem['PARA_MODE']||'').toString().trim().toLowerCase();
                            let min=item.MIN??0,max=item.MAX??0;
                            switch(paramMode){
                                case 'range_fixed':
                                    min = this.$mathUtils.num_subtract(item.VALUE,modeRes.data.List[0]['label']??'')
                                    max = this.$mathUtils.num_add(item.VALUE,modeRes.data.List[0]['label']??'')
                                    break;
                                case 'range_percent':
                                    min = this.$mathUtils.num_subtract(item.VALUE,modeRes.data.Dict[0]['label']??'')
                                    max = this.$mathUtils.num_add(item.VALUE,modeRes.data.Dict[0]['label']??'')
                                    break;
                            } 
                            vaildTableData.push({
                                PARA_ID: selItem.PARA_ID,
                                PARA_ATTR: selItem.PARA_ATTR,
                                PRIORITY: selItem.PRIORITY,
                                PARA_GROUP: item.PARAMETER_GROUP_ID,
                                PARA_NAME: item.PARAMETER_NAME,
                                PARA_MODE: selItem.PARA_MODE,
                                TARGET: item.VALUE,
                                UPPER_LIMIT: max,
                                LOWER_LIMIT: min,
                                PARA_UNITS: item.UNITS,
                                PARA_TYPE: item.PARAMETER_TYPE
                            })
                        }
                    })
                    this.getRecipeDataList = vaildTableData                    
                    this.tablePage.totalResult = vaildTableData.length
                    this.getTable(this.tablePage.currentPage,this.tablePage.pageSize)   
                    if(vaildTableData.length == 0){
                        this.$show.openWarning(this.$t('msg_recipe_param_unmatched'))
                    }                 
                })
            })
        },
        async wbUpload() {
            //校验表单必填项
            const errMap = await this.$refs.searchForm.validate().catch((errMap) => errMap)
            if (errMap) {
                return;
            }
            //校验子母程序
            const isEnableUploadObj = await this.validateSubOrSup()   
            if (!isEnableUploadObj.isOk) {
                this.$show.openWarning(isEnableUploadObj.msg)
                return;
            }  
            let eqpId = this.searchForm.SubOrSup=='Sup'?'ALL':this.searchForm.EQP_ID 
            if(!!this.searchForm.FILE_UPLOAD){
                let xUploadFileList = this.$refs.xUpload['uploadFiles']  
                if(xUploadFileList.length > 0){
                    const uploadForm = new FormData()
                    uploadForm.append('recipeId', this.searchForm.RECIPE_ID)
                    uploadForm.append('modelId', this.searchForm.MODEL_ID)
                    //uploadForm.append('areaId', this.searchForm.AREA_ID)
                    uploadForm.append('eqpId', eqpId)
                    uploadForm.append('prodType', this.searchForm.PROD_TYPE)
                    uploadForm.append('file', xUploadFileList[0]['raw'])
                    //uploadForm.append('remark', this.searchForm.REMARK)

                    this.$api.ppc.wbOfflineUpload(uploadForm).then((res) => {
                        if(!res.data.IsOk){
                            this.$show.openWarning(res.data.Msg)
                            return;
                        } 
                        this.$show.openSuccess(res.data.Msg)
                    })
                }else{
                    //msg_recipe_data_invalid 请上传有效配方文件！
                    this.$show.openWarning(this.$t('msg_recipe_data_invalid'))
                    return;
                } 
            }else{                
                this.$api.ppc.wbUpload({
                    MODEL_ID: this.searchForm.MODEL_ID,
                    EQP_ID: eqpId,
                    AREA_ID: this.searchForm.AREA_ID,
                    RECIPE_ID: this.searchForm.RECIPE_ID,
                    PROD_TYPE: this.searchForm.PROD_TYPE,
                    REMARK: this.searchForm.REMARK
                }).then((res) => {
                    if(!res.data.IsOk){
                        this.$show.openWarning(res.data.Msg)
                        return;
                    } 
                })
            }            
        },
        async lockParamAndUpload(){    
            const errMap = await this.$refs.searchForm.validate().catch((errMap) => errMap)
            if (errMap) {
                return;
            }
            if(this.getRecipeDataList.length == 0){
                //msg_recipe_param_empty 程序参数不能为空！
                this.$show.openWarning(this.$t('msg_recipe_param_empty'))
                return;
            }
            let eqpId = this.searchForm.SubOrSup=='Sup'?'ALL':this.searchForm.EQP_ID
            this.$api.ppc.lockWbParam({
                MODEL_ID: this.searchForm.MODEL_ID,
                EQP_ID: eqpId,
                AREA_ID: this.searchForm.AREA_ID,
                RECIPE_ID: this.searchForm.RECIPE_ID,
                PROD_TYPE: this.searchForm.PROD_TYPE,
                REMARK: this.searchForm.REMARK
            },this.getRecipeDataList).then((res) => {
                if(!res.data.IsOk){
                    this.$show.openWarning(res.data.Msg)
                    return;
                } 
            }).then(() => {
                this.wbUpload()
            })
        },
        async validateSubOrSup(){
            let checkObj = {isOk: false, msg: this.$t('alert_recipe_upload_020')}
            let param = {
                EQP_ID: 'ALL',
                MODEL_ID: this.searchForm.MODEL_ID,
                PROD_TYPE: this.searchForm.PROD_TYPE,
                RECIPE_ID: this.searchForm.RECIPE_ID
            } 
            checkObj = await this.$api.Recipe.GetRecipeDraftList(param)
                .then(result => { 
                    if (!!result.data.IsOk) {
                        //1.判断是否有母程序为审核状态
                        if (result.data.list.length > 0) {
                            let recipeDraft = result.data.list[0];
                            let recipeState = recipeDraft.RECIPE_STATE;
                            if (recipeState != 'Y' && this.searchForm.SubOrSup === 'Sub') {
                                //"最新版本的母程序审核未通过,不可上传子程序!\r\n如需上传,需将此程序审核通过,母程序状态：" + recipeDraft.RECIPE_STATE+",版本："+recipeDraft.RECIPE_VER
                                checkObj.msg = this.$t('alert_recipe_upload_009')
                                return checkObj 
                            }

                            if (recipeState != 'N' && recipeState != 'Y' && this.searchForm.SubOrSup === 'Sup') {
                                //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
                                checkObj.msg = this.$t('alert_recipe_upload_010')
                                return checkObj 
                            }
                            if (this.searchForm.SubOrSup === 'Sup') {
                                let isConfirmMulti = false
                                return new Promise((resolve) => {
                                    this.$XModal.confirm(this.$t('alert_recipe_upload_011')).then(type => {  //'母程序已审核通过，继续上传，可能会影响其它机台正常改机，确定上传吗？'
                                        if (type === 'confirm') {
                                            isConfirmMulti = true
                                        }  
                                        resolve(isConfirmMulti)                               
                                    })                                                                        
                                })
                                .then((res)=>{                                    
                                    return new Promise((resolve) => {
                                        if(!!res){
                                            this.$XModal.confirm(this.$t('alert_recipe_upload_012')).then(type => {  //'再次警告：继续上传，可能会影响其它机台正常改机，确定上传吗？'
                                                if (type === 'confirm') {
                                                    isConfirmMulti = true
                                                }else{
                                                    isConfirmMulti = false
                                                } 
                                                resolve(isConfirmMulti)
                                            })  
                                        }else{
                                            resolve(res)
                                        }                                                 
                                    })                                    
                                })
                                .then((res)=>{ 
                                    return new Promise((resolve) => {
                                        if(!!res){
                                            this.$XModal.confirm(this.$t('alert_recipe_upload_013')).then(type => {  //'最终警告：确定上传吗？'
                                                if (type === 'confirm') {
                                                    isConfirmMulti = true
                                                }else{
                                                    isConfirmMulti = false
                                                }
                                                resolve(isConfirmMulti)
                                            })
                                        }else{
                                            resolve(res)
                                        }        
                                    })                         
                                })
                                .then((res)=>{ 
                                    if(!!res){
                                        checkObj.isOk = true
                                    }
                                    return checkObj
                                })
                            } else {
                                return new Promise((resolve) => {
                                    this.$XModal.confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                                        if (type === 'confirm') {
                                            checkObj.isOk = true
                                        }
                                        resolve(checkObj)
                                    })
                                })
                            }
                        }else if(this.searchForm.SubOrSup === 'Sub') {
                            //"母程序未上传过,不可上传子程序!\r\n请先上传母程序"
                            checkObj.msg = this.$t('alert_recipe_upload_008') 
                            return checkObj 
                        } else {
                            return new Promise((resolve) => {
                                this.$XModal.confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                                    if (type === 'confirm') {
                                        checkObj.isOk = true 
                                    }
                                    resolve(checkObj)
                                })
                            })
                        }
                    } 
                })
                .catch(error => {
                    checkObj.isOk = false
                    checkObj.msg = error
                    return checkObj 
                }) 
            return checkObj 
        },
        checkRecipeBodyData(params) { 
            //暂时缺少 文件内容是否合法的校验接口
            // this.isValidFile = false
            // let recipeId = this.searchForm.RECIPE_ID??''
            // let modelId = this.searchForm.MODEL_ID??''
            // let eqpId = this.searchForm.EQP_ID??''
            // let prodType = this.searchForm.PROD_TYPE??'' 
             
            // const checkForm = new FormData()
            // checkForm.append('recipeId', recipeId)
            // checkForm.append('modelId', modelId)
            // checkForm.append('eqpId', eqpId)
            // checkForm.append('prodType', prodType)
            // checkForm.append('file', params.file)
            // this.$api.ppc.checkRecipeBodyData(checkForm).then((res) => {
            //     if(!res.data.IsOk){
            //         this.$show.openWarning(res.data.Msg)
            //         return;
            //     }
            //     this.isValidFile = true
            //     this.$show.openSuccess(res.data.Msg)
            // })
        },
        beforeUpload(file) {  
            const xUpload = this.$refs.xUpload
            const isLtCount = xUpload.uploadFiles.length <= this.fileCountLimit
            const isLtSize = file.size / 1024 / 1024 / 1024 < 1 

            if(!isLtCount){
                this.$show.openFailed(`当前限制选择 ${this.fileCountLimit} 个文件!`)
            }            
            if (!isLtSize) {
                this.$show.openFailed('文件大小不能超过 1GB!')
            }
            return isLtSize && isLtCount;
        }
    }
}
</script>

<style lang="scss" scoped>
/deep/ .vxe-radio>input+.vxe-radio--icon {
    border-radius: unset;
}
/deep/ .vxe-radio>input:checked+.vxe-radio--icon:before {
    content: "\2714";
    font-weight: normal;
    color: white;
    background-color: unset; 
    border-radius: unset;
    height: unset; 
    width: unset;
}
/deep/ .vxe-checkbox>input:checked+.vxe-checkbox--icon:before {
    font-weight: normal;
    position: relative;
    left: 0;
    top: -2px;
    content: "\2714";
    color: white;
    border: 0;
}
/deep/ .vxe-checkbox .vxe-checkbox--label{
    max-width: 170px;
    white-space: pre-wrap;
}
.my-vxe-radio-group .vxe-radio{
    margin: 0 0 10px 0 !important;
    &:nth-child(1) {
        margin-right: 10px !important;
    }
}
/deep/ .vxe-form .my-vxe-form-item{
    width: 260px;
    padding-right: 0;
}

/deep/ .el-upload-dragger { 
    width: 280px !important; 
    height: 120px !important;
    .el-icon-upload {
        margin: 16px 0 16px !important;
    }
}
.my-tag{
    height: 35px;
    line-height: 35px;
    font-size: 1em;
    margin-top: 10px;
}
</style>