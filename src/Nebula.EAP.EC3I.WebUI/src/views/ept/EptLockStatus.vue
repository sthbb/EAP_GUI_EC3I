<template>
    <!-- 设备锁机状态 -->
        <div class="lock-container">
            <div class="lock-cont-search">
                <el-row :gutter="10">
                    <el-col :span="24">
                        <div class="grid-content">
                            <div style="min-width: 150px;display: inline-block;margin-bottom: 5px">
                                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</el-link>
                                <template>
                                    <fac v-model="facId"
                                        clearable
                                        :placeholder="$t('please_choose')">
                                    </fac>
                                </template>
                            </div>
                            <div style="min-width: 150px;display: inline-block;margin-bottom: 5px">
                                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpstation')}}</el-link>
                                <template>
                                    <eqp-type
                                        v-model="eqpType"
                                        :placeholder="$t('please_choose')"
                                        clearable
                                        >
                                    </eqp-type>
                                </template>
                            </div>
                            <div style="min-width: 150px;display: inline-block;margin-bottom: 5px">
                                <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_eqpmodel:')}}</el-link>
                                <template>
                                    <eqp-model
                                        ref="eqpModel"
                                        v-model="modelId"
                                        :placeholder="$t('please_choose')"
                                        clearable
                                        >
                                    </eqp-model>
                                </template>
                            </div>
                            <div style="min-width: 150px;display: inline-block;margin-bottom: 5px">
                                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_strip_trace_eqpId')}}</el-link>
                                <eqp
                                    ref="eqp"
                                    v-model="eqpId"
                                    :placeholder="$t('please_choose')"
                                    clearable
                                    >
                                </eqp>
                            </div>
                            <div style="min-width: 150px;display: inline-block;margin-bottom: 5px">
                                <template>
                                    <vxe-button status="success" size="small" :style="self_vxeBtn"
                                                style="margin: 0  5px"
                                                @click.native.prevent="SearchModelLockInfo()">{{$t('btn_strip_original_query')}}</vxe-button>
                                    <vxe-button status="danger" size="small" :style="self_vxeBtn"
                                                style="margin: 0  5px"
                                                @click.native.prevent="dialogFormVisible = true">{{$t('tb_menu_modifydocpermission')}}</vxe-button>
                                    <vxe-button status="warning" size="small" :style="self_vxeBtn"
                                                style="margin: 0  5px"
                                                @click.native.prevent="insertLockInfo()">{{$t('tb_menu_adddevice')}}</vxe-button>
                                </template>
                            </div>
                        </div>
                    </el-col>
                </el-row>
            </div>
            <div class="lock-cont-table">
                <el-header>{{$t('tb_menu_Locking status query')}}</el-header>
                <edc_table
                        :data="modelTableData"
                        ref="el_table"
                        :header="modelHeader"
                        @cell-click="SearchEqpLockInfo($event)">
                </edc_table>
                <div style="width: 100%;height: 5px"></div>
                <vxe-table
                        border
                        stripe
                        resizable
                        :height="tableHeight"
                        keep-source
                        auto-resize
                        sync-resize
                        :filter-config="{remote:true,filterMethod:filterEqpLockInfo}"
                        ref="xTable"
                        show-overflow
                        highlight-hover-row
                        highlight-current-row
                        :cell-style="cellStyle"
                        :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
                        :data="eqpTableData.slice((pager.currentPage-1)*pager.pageSize,pager.currentPage*pager.pageSize)">
                    <vxe-table-column align="center" v-for="(item,index) in eqpHeader"
                                      :field="item.p" :title="item.l" :width="item.w" :fixed="item.fx" :key="index"
                                      show-overflow>
                    </vxe-table-column>
    
                    <vxe-table-column :title="$t('btn_action')" width="100" align="center" show-overflow fixed = 'right'>
                        <template v-slot="{ row }">
                            <vxe-button type="text" icon="fa fa-edit" @click="editEqpLockInfo(row)"></vxe-button>
                            <vxe-button type="text" icon="fa fa-trash-o" @click="removeEqpLockInfo(row)"></vxe-button>
                        </template>
                    </vxe-table-column>
                </vxe-table>
                <vxe-pager
                        :current-page.sync="pager.currentPage"
                        :page-size="pager.pageSize"
                        :total="eqpTableData.length"
                        :layouts="['Sizes','PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Total']"
                        @page-change="handlePageChange">
                </vxe-pager>
                <vxe-modal v-model="showEdit" :title="selectRow ? this.$t('modal_addservices_right') : this.$t('tb_menu_addsave')" width="800" min-width="600" height="500" :loading="submitLoading" resize destroy-on-close>
                    <template v-slot>
                        <vxe-form :data="editLockInfo" :rules="formRules" title-align="right" title-width="130" @submit="submitLockInfo">
                            <el-header style="margin-bottom: 10px">Basic information</el-header>
                            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="eqpType">
                                <template #default="{ data }">
                                    <vxe-input v-model="data.eqpType" readonly></vxe-input>
                                </template>
                            </vxe-form-item>
                            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="eqpModel">
                                <template #default="{ data }">
                                    <vxe-input v-model="data.eqpModel" readonly></vxe-input>
                                </template>
                            </vxe-form-item>
                            <vxe-form-item :title="$t('tb_strip_trace_eqpId')" field="eqpId">
                                <template #default="{ data }">
                                    <vxe-input v-model="data.eqpId" ></vxe-input>
                                </template>
                            </vxe-form-item>
                            <el-header style="margin-bottom: 10px">Other information</el-header>
                            <vxe-form-item v-for="(item,index) in switchOptions" :key="item.value" :title="$t(item.label)" :field="eqpId">
                                <template #default="{ data }">
                                    <vxe-select v-model="data.switchSettings[index].switchValue">
                                        <vxe-option value="0" :label="$t('tb_menu_Nodemand')"></vxe-option>
                                        <vxe-option value="1" :label="$t('a_close')"></vxe-option>
                                        <vxe-option value="2" :label="$t('tb_menu_open')"></vxe-option>
                                    </vxe-select>
                                </template>
                            </vxe-form-item>
                            <vxe-form-item align="center" :span="24">
                                <template #default>
                                <vxe-button type="submit" status="primary" :content="$t('tg_submit')"></vxe-button>
                                </template>
                            </vxe-form-item>
                        </vxe-form>
                    </template>
                </vxe-modal>
            </div>
            <!--        dialog-->
            <el-dialog :title="$t('tb_menu_Statusdetails')"
                       :visible.sync="dialogFormVisible"
                       width="850px"
                       @opened="openDetailDialog"
                       >
                <div style="height: 500px;min-width: 800px!important;">
                    <el-header style="margin-bottom: 10px">{{$t('tb_menu_querycriteria')}}</el-header>
                    <el-row :gutter="20">
                        <el-col :span="10">
                            <div class="lock_dialog">
                                <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('switch_name')}}：</el-link>
                                <template  style="width: 400px">
                                <vxe-select v-model="batchSaveData.switchId" :placeholder="$t('please_choose')" style="min-width: 100px" @change="clearBatchData();">
                                    <vxe-option
                                            v-for="item in switchOptions"
                                            :key="item.value"
                                            :label="item.label"
                                            :value="item.value">
                                    </vxe-option>
                                </vxe-select>
                            </template>
                            </div>
                        </el-col>
                        <el-col :span="14">
                            <div>
                                <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_eqpfactory:')}}</el-link>
                                <template>
                                    <fac v-model="batchSaveData.facId"
                                        clearable
                                        :placeholder="$t('tg_placeholder')">
                                    </fac>
                                </template>
                            </div>
                        </el-col>
                    </el-row>
                    <el-row :gutter="20">
                        <el-col :span="10">
                            <div>
                                <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_eqpstation')}}</el-link>
                                <template>
                                    <eqp-type
                                        v-model="batchSaveData.eqpType"
                                        :placeholder="$t('please_choose')"
                                        clearable
                                        >
                                    </eqp-type>
                                </template>
                            </div>
                        </el-col>
                        <el-col :span="14">
                            <div>
                                <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_eqpmodel:')}}</el-link>
                                <template>
                                    <eqp-model
                                        ref="eqpModelDialog"
                                        v-model="batchSaveData.eqpModel"
                                        :placeholder="$t('please_choose')"
                                        clearable
                                        >
                                    </eqp-model>
                                </template>
                            </div>
                        </el-col>
                    </el-row>
                    <el-row :gutter="20">
                        <el-col :span="10">
                            <div>
                            <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_permissionswitching')}}</el-link>
                            <template>
                                <el-select v-model="batchSaveData.switchValue" clearable :placeholder="$t('please_choose')">
                                    <el-option
                                            v-for="item in all_fun_state"
                                            :key="item.label"
                                            :label="item.label"
                                            :value="item.value">
                                    </el-option>
                                </el-select>
                            </template>
                        </div>
                        </el-col>
                        <el-col :span="14">
                            <div>
                                <el-button type="primary" style="margin-left: 20px" @click.native.prevent="getSwitchAndEqp()">{{$t('btn_strip_original_query')}}</el-button>
                            </div>
                        </el-col>
                    </el-row>
                    <el-header style="margin-bottom: 10px">{{$t('tb_menu_Functionpermissionsettings')}}</el-header>
                    <div style=" margin: 10px 20px">
    
                        <template>
                            <el-transfer
                                    filterable
                                    :titles="[this.$t('tb_menu_Allequipment'), this.$t('specify_device')]"
                                    :filter-method="filterMethod"
                                    :filter-placeholder="$t('tb_menu_pe_filtercontent')"
                                    v-model="batchSaveData.eqpIds"
                                    :data="allEqpInfo">
                            </el-transfer>
                        </template>
                    </div>
                </div>
                <div slot="footer" class="dialog-footer">
                    <el-button @click="dialogFormVisible = false">{{$t('a_close')}}</el-button>
                    <el-button type="primary" @click.native.prevent="saveBatchEqpLockInfo()">{{$t('btn_save')}}</el-button>
                </div>
            </el-dialog>
        </div>
    </template>
    <script>
        import fac from '@/component/select/facID/index';
        import eqpType from "@/component/select/eqpType/index";
        import eqpModel from "@/component/select/eqpModel/index";
        import eqp from "@/component/select/eqpId/index";
        import Edc_table from "../../component/edc_table";
        export default {
            name: 'EptLockStatus',
            components: {Edc_table,fac,eqpType,eqpModel,eqp},
            data() {
                return {
                    tableHeight: window.innerHeight -360 ,
                    switchOptions:[],
                    facId:undefined,//'',
                    eqpType: undefined,//'',
                    modelId: undefined,//'',
                    eqpId: undefined,//'',
                    batchSaveData:{
                        facId:undefined,
                        eqpType:undefined,
                        eqpModel:undefined,
                        switchId:undefined,
                        switchValue:'0',
                        eqpIds:[],
                    },
                    modelTableData:[],
                    eqpTableData:[],
                    dialogFormVisible: false,
                    modelRow: null,
                    defaultModelHeader:[
                        {p:'eqpType',l:this.$t('frm_item_recipe_upload_eqpType'),w:'100px',fx:'left'}, 
                        {p:'modelId',l:this.$t('tb_addeqp_modelid'),w:'120px',fx:'left'} ,
                        {p:'eqpCount',l:this.$t('tb_menu_Numberofequipment'),w:'120px',fx:'left'} , 
                        {p:'allFunc',l:this.$t('tb_menu_Allfunctions'),w:'120px',fx:'left'} ,
                        ],
                    modelHeader:[],
                    defaultEqpHeader:[
                        {p:'eqpType',l:this.$t('frm_item_recipe_upload_eqpType'),w:'100px',fx:'left'}, 
                        {p:'modelId',l:this.$t('tb_addeqp_modelid'),w:'120px',fx:'left'} ,
                        {p:'eqpId',l:this.$t('tb_strip_trace_eqpId'),w:'120px',fx:'left'} , 
                        {p:'allFunc',l:this.$t('tb_menu_Allfunctions'),w:'120px',fx:'left'} ,
                        ],
                    eqpHeader:[],
                    pager: {
                        currentPage: 1,
                        pageSize: 50
                    },
                    submitLoading: false,
                    tableData: [],
                    selectRow: null,
                    showEdit: false,
                    editLockInfo: {
                        facId:'',
                        eqpType:'',
                        eqpModel:'',
                        eqpId:'',
                        switchSettings:[],
                    },
                    formRules:{
                        eqpId: [
                            { required: true, message: this.$t('tb_menu_pe_eqpid') }
                        ],
                    },
                    fun_state:'0',
                    all_fun_state :[{ label: this.$t('tb_menu_Nodemand'), value: '0' },{ label: this.$t('a_close'), value: '1' },{ label: this.$t('tb_menu_open'), value: '2' }],
                    self_vxeBtn: {
                        height: "33px"
                    },
                    date_range: [],
                    allEqpInfo:[],
                    filterMethod(query, item) {
                        return item.label.indexOf(query) > -1;
                    }
                };
            },
            computed: {},
            methods: {
                cmbEqpType_RowSelected(key1, key2){
    
                },
                cmbModelId_RowSelected(key1, key2){
    
                },
                //获取开关配置
                getSwitchConfigData()
                {
                    this.$api.systemManagement.
                    getSwitchConfigOptions().then(res=>{
                        this.switchOptions=res.data;
                        if(!this.switchOptions)
                        {
                            return;
                        }
                        //初始化标题头以及开关选项
                        this.editLockInfo.switchSettings=[];
                        this.modelHeader=[];
                        this.defaultModelHeader.forEach(mh=>{
                            this.modelHeader.push(mh);
                        });
                        this.eqpHeader=[];
                        this.defaultEqpHeader.forEach(eh=>{
                            this.eqpHeader.push(eh);
                        });
                        this.batchSaveData.switchId=this.switchOptions[0].value;
                        res.data.forEach(d => {
                            //设置开挂选项值默认为开启
                            this.editLockInfo.switchSettings.push({
                                switchId:d.value,
                                switchValue:'2'
                            });
                            //设置表格显示列
                            this.modelHeader.push({
                                p:d.value,
                                l:this.$t(d.label),
                                fx:'left'
                            });
                            this.eqpHeader.push({
                                p:d.value,
                                l:this.$t(d.label),
                                fx:'left'
                            });
                        });
                    });
                },
                //获取型号对应的锁机状态汇总
                SearchModelLockInfo() {
                    if(!this.DataValid()){
                        return;
                    }
                    this.$ept.MDM.getModelFunManagerSummary(this.eqpType, this.modelId, this.facId).then(res => {
                        this.modelTableData = res.data;
                    })
                },
                DataValid(){
                    if (this.facId == null || this.facId == "") {
                        this.$notify({
                            type: "warning",
                            message: '设备厂别不能为空',
                        });
                        return false;
                    }
                    if (this.eqpType == null || this.eqpType == "") {
                        this.$notify({
                            type: "warning",
                            message: '设备工站不能为空',
                        });
                        return false;
                    }
                    return true;
                },
                //获取设备对应的锁机状态汇总
                SearchEqpLockInfo(value){
                    this.modelRow = value;
                    this.$ept.MDM.getEqpFunManagerSummary(value.eqpType,value.modelId,this.eqpId,this.facId).then(res=>{
                        this.eqpTableData = res.data;
                        this.eqpTableData.forEach(d=>{
                            //如果是开关属性，值要处理成中文
                            this.switchOptions.forEach(sc=>{
                                var switchVal=d[sc.value];
                                if(switchVal=="0")
                                {
                                    d[sc.value]=this.$t('tb_menu_Nodemand');
                                }
                                else if(switchVal=="1")
                                {
                                    d[sc.value]=this.$t('a_close');
                                }
                                else if(switchVal=="2")
                                {
                                    d[sc.value]=this.$t('tb_menu_open');
                                }
                                else
                                {
                                    d[sc.value]=this.$t('tb_lock_unconfigured');
                                }
                            })
                        });
                    })
                },
                handlePageChange ({ currentPage, pageSize }) {
                    this.pager.currentPage = currentPage
                    this.pager.pageSize = pageSize
                },
                openDetailDialog() {
                    this.batchSaveData.facId=this.facId;
                    this.batchSaveData.eqpType=this.eqpType;
                    this.batchSaveData.eqpModel=this.modelId;
                },
                filterEqpLockInfo({ value, row, column }){
                    this.$show.openSuccess("111");
                    return true;
                },
                saveBatchEqpLockInfo(){
                    if(this.batchSaveData.eqpIds.length==0)
                    {
                        this.$show.openWarning(this.$t('no_device_specified'))
                        return;
                    }
                    this.$confirm(this.$t('tb_menu_Confirmmodifypermission?'), this.$t('notice'), {
                        confirmButtonText: this.$t('login_button_confirm'),
                        cancelButtonText: this.$t('a_cancel'),
                        type: 'warning'
                    }).then(() => {
                        this.$ept.MDM.saveBatchEqpLockInfo(this.batchSaveData).then(res => {
                            this.$show.saveSuccess();
                            this.dialogFormVisible=false;
                            this.clearBatchData();
                        });
                    });
                },
                cellStyle(row,column,rowIndex,columnIndex){//根据报警级别显示颜色
                    if (row.row[row.column.property]===this.$t('tb_menu_Notopen') ){
                         return 'background-color:#ff0000;color:#fff'
                    }else if (row.row[row.column.property]===this.$t('tb_menu_Nodemand') ){
                         return 'background-color:#FFF800;'
                    }
                },
                insertLockInfo () {
                    if (this.modelId == null || this.modelId == ""){
                        this.$show.openWarning(this.$t('tb_menu_pc_modelfirst'));
                        return;
                    }
                    this.editLockInfo.facId=this.facId;
                    this.editLockInfo.eqpType = this.eqpType;
                    this.editLockInfo.eqpModel = this.modelId;
                    this.editLockInfo.eqpId = '';
                    this.selectRow = null;
                    this.showEdit = true;
                },
                removeEqpLockInfo (row) {
                    let _this = this;
                    this.$confirm(this.$t('tb_menu_Confirmmodifypermission?'), this.$t('notice'), {
                        confirmButtonText: this.$t('login_button_confirm'),
                        cancelButtonText: this.$t('a_cancel'),
                        type: 'warning'
                    }).then(() => {
                        _this.$ept.MDM.deleteEqpFuncManager(row.eqpId).then(res => {
                            _this.$show.execSuccess();
                            this.SearchModelLockInfo();
                            this.SearchEqpLockInfo(this.modelRow);
                        });
                    });
                },
                editEqpLockInfo (row) {
                    //获取最新开关配置项
                    this.getSwitchConfigData();
                    this.$ept.MDM.getEqpFunManager(row.eqpType,row.modelId,row.eqpId,this.facId).then(res=>{
                        if(res.data||res.data.length>0)
                        {
                            this.editLockInfo.eqpType=row.eqpType;
                            this.editLockInfo.eqpModel=row.modelId;
                            this.editLockInfo.eqpId=row.eqpId;
                            this.editLockInfo.facId=this.facId;
                            this.editLockInfo.switchSettings.forEach(s=>{
                                let eapFuncData=res.data.find(f=>f.SwitchId==s.switchId);
                                if(eapFuncData)
                                {
                                    s.switchValue=eapFuncData.SwitchValue;
                                }
                            });
                            this.showEdit=true;
                            return;
                        }
                        this.$show.openWarning(this.$t('record_not_exists'))
                    });
                    
                },
                submitLockInfo () {
                    let _this = this;
                    this.$confirm(this.$t('tb_menu_Confirmmodifypermission?'), this.$t('notice'), {
                        confirmButtonText: this.$t('login_button_confirm'),
                        cancelButtonText: this.$t('a_cancel'),
                        type: 'warning'
                    }).then(() => {
                        _this.submitLoading = true
                        _this.$ept.MDM.saveEqpLockInfo(this.editLockInfo).then(res => {
                            _this.$show.openSuccess(this.$t('tb_menu_Updatesuccessful'));
                            _this.submitLoading = false
                            _this.showEdit = false
                            if (this.modelRow){
                                this.SearchEqpLockInfo(this.modelRow);
                            }
                        }).catch(e=>{
                            _this.submitLoading = false
                        });
                    });
                },
                //获取已设置指定开关的设备
                getSetEqpIds()
                {
                    this.$ept.MDM.getSetEqpIds(this.batchSaveData.switchId).then(res=>{
                        this.batchSaveData.eqpIds=res.data;
                    });
                },
                //查询设备和开关状态
                getSwitchAndEqp()
                {
                    this.getAllEapInfo();
                    this.getSetEqpIds();
                },
                //清空数据
                clearBatchData()
                {
                    this.allEqpInfo=[];
                    this.batchSaveData.eqpIds=[];
                },
                //获取所有设备
                getAllEapInfo()
                {
                    this.$api.eqpManagement.getAllEqpInfo(this.batchSaveData.eqpType,this.batchSaveData.eqpModel).then(res=>{
                        this.allEqpInfo=res.data.map(m=>{return {label:m.EQP_ID,key:m.EQP_ID}});
                    })
                }
            },
        mounted() {
            this.getSwitchConfigData();
            window.onresize = () => {
                this.tableHeight = window.innerHeight - 360 
            };
        },
            watch:{
                eqpType:function () {
                    this.$refs.eqpModel.initComboEqpModel(this.eqpType);
                },
                'batchSaveData.eqpType':function () {
                    this.$refs.eqpModelDialog.initComboEqpModel(this.batchSaveData.eqpType);
                },
                modelId:function () {
                    this.$refs.eqp.initComboEqpId(this.eqpType,this.modelId);
                },
    
            }
        }
    </script>
    
    <style lang="scss" scoped>
    /deep/ .app-main{
        height: auto !important;
    }
    .column-config{
            min-width: 200px;
        }
        .lock {
            &-container {
                /*margin: 30px;*/
                min-width: 1080px;
            }
    
            &-text {
                font-size: 30px;
                line-height: 46px;
            }
            &-cont-search{
                margin-top: 20px;
                margin-bottom: 20px;
            }
            &-cont-chart{
                margin: 10px 0;
                min-height: 100%;
            }
            &-cont-table{
                height: 100%;
                text-align: center;
            }
    
        }
        .lock_dialog{
            .el-input,.el-input--suffix{
                width: 300px!important;
            }
        }
        grid-content,el-radio-group{
            line-height: 40px;
            height: 40px;
        }
        .el-date-editor{
            height: 36px !important;
        }
        .block{
            display:inline;
            float: left;
        }
        .echarts {
            width: 100% !important;
            min-height: 200px !important;
        }
    
        .el-row {
            margin-bottom: 20px;
            width: 100%;
            &:last-child {
                margin-bottom: 0;
            }
        }
        .el-col {
            border-radius: 4px;
        }
        .el-select{
            max-width: 140px;
            .el-input{
                .el-input__inner{
                    min-width: 130px;
                }
            }
        }
        .grid-content {
            border-radius: 4px;
            min-height: 36px;
        }
        .row-bg {
            padding: 10px 0;
            background-color: #f9fafc;
        }
        .el-header, .el-footer {
            background-color: #B3C0D1;
            color: #333;
            text-align: center;
            height: 40px !important;
            line-height: 40px;
        }
    
        .el-aside {
            background-color: #D3DCE6;
            color: #333;
            text-align: center;
            line-height: 200px;
        }
    
        .el-main {
            background-color: #E9EEF3;
            color: #333;
            text-align: center;
            line-height: 160px;
        }
    
        body > .el-container {
            height: 260px;
            /*margin-bottom: 40px;*/
        }
    
    </style>