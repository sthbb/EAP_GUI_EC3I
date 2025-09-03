<template>
    <div class="Oee-container">
        <div class="Oee-cont-search">
            <el-row :gutter="10">
                <el-col :span="24">
                    <div class="grid-content">
                        <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="facId" clearable :placeholder="$t('please_choose')"
                                       style="margin-right: 20px">
                                <el-option
                                        v-for="item in allFacId"
                                        :key="item"
                                        :label="item"
                                        :value="item">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpstation')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="eqpType" @change="cmbEqpType_RowSelected"  clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item, index) in eqpTypeList"
                                        :key="index"
                                        :label="item.lable"
                                        :value="item.value">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_eqpmodel:')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="modelId" @change="cmbModelId_RowSelected" clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item, index) in eqpModelList"
                                        :key="index"
                                        :label="item"
                                        :value="item">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_strip_trace_eqpId')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="eqpId" clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item,index) in eqpList"
                                        :key="index"
                                        :label="item.lable"
                                        :value="item.value">
                                </el-option>
                            </el-select>
                        </template>
                    </div>
                </el-col>
            </el-row>
            <el-row :gutter="10">
                <el-col :span="24">
                    <div class="grid-content">
                        <template>
                            <div class="block">
                                <el-link :underline="false" style="margin:0 10px">{{$t('tb_menu_startandendtime')}}</el-link>
                                <el-date-picker
                                        v-model="date_range"
                                        size="mini"
                                        type="datetimerange"
                                        :picker-options="pickerOptions"
                                        :range-separator="$t('tg_till')"
                                        :start-placeholder="$t('tb_menu_startdate')"
                                        :end-placeholder="$t('tb_menu_enddate')"
                                        format="yyyy-MM-dd 08:00:00"
                                        align="right">
                                </el-date-picker>
                                 <!-- <div style="display: inline-block;width: 290px;margin-bottom: 10px"> -->
                                    <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_Datetype')}}</el-link>
                                    <template>
                                        <el-radio-group v-model="chart_value.dataType" @change="elDataTypeChange" style="margin: 0  0px ">
                                        <el-radio :label="1" size="small">小时</el-radio>
                                        <el-radio :label="2" size="small">{{$t('tb_menu_day')}}</el-radio>
                                        <el-radio :label="3" size="small">班次</el-radio>
                                        
                                        </el-radio-group>
                                    </template>
                                    <!-- </div> -->

                                <!-- <div style="display: inline-block;width: 400px;margin-bottom: 10px"> -->
                                    <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_querytype')}}</el-link>
                                    <template>
                                    <el-radio-group v-model="chart_value.dataMode" style="margin: 0  0px " @change="dataModeChange">
                                        <el-radio :label="1" size="small">OEE</el-radio>
                                        <el-radio :label="2" size="medium">MTBA</el-radio>
                                    </el-radio-group>
                                    </template>
                                <!-- </div> -->
                                <vxe-button status="success" size="small" :style="self_vxeBtn"
                                            style="margin-left: 10px;"
                                            @click.native.prevent="getEqpOeeReportByEqp">{{$t('btn_strip_original_query')}}</vxe-button>
                                <vxe-button status="warning" size="small" :style="self_vxeBtn"
                                            style="margin-left: 10px;"
                                            @click="exportData">{{$t('tb_menu_dataexport')}}
                                </vxe-button>
                            </div>
                        </template>
                    </div>
                </el-col>
            </el-row>
        </div>
        <div class="alarm-cont-table"><br/>
            <!--            <vxe-toolbar refresh export/>-->
            <el-header>OEE时序表</el-header>
            <vxe-table
                    border
                    stripe
                    resizable
                    auto-resize
                    keep-source
                    ref="xTable"
                    size="mini"
                    :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
                    :data="tableData">
                <vxe-table-column field="FAC_ID" :title="$t('tb_menu_eqpfactory1')" ></vxe-table-column>
                <vxe-table-column field="EQP_TYPE" :title="$t('tb_addeqp_modelid')" ></vxe-table-column>
                <vxe-table-column field="EQP_ID" :title="$t('frm_item_eqpId')" ></vxe-table-column>
                <vxe-table-column field="DATA_BASE" :title="oeefiled" ></vxe-table-column>
                <vxe-table-column field="DATE_TIME" :title="$t('tb_log_time')" ></vxe-table-column>
                <vxe-table-column field="PRODMin" title="PRODTime" ></vxe-table-column>
                <vxe-table-column field="IDLEMin" title="IDLETime" ></vxe-table-column>
                <vxe-table-column field="SETUPMin" title="SETUPTime" ></vxe-table-column>
                <vxe-table-column field="DOWNALARMMin" title="DOWNALARMTime" ></vxe-table-column>
                <vxe-table-column field="DOWNSETUPMin" title="DOWNSETUPTime" ></vxe-table-column>
                <!-- <vxe-table-column field="IDLE" title="IDLE" ></vxe-table-column>
                <vxe-table-column field="SETUP" title="SETUP" ></vxe-table-column> -->
                <vxe-table-column field="DOWNALARM" title="DOWNALARMCount" ></vxe-table-column>
                <!-- <vxe-table-column field="DOWNSETUP" title="DOWNSETUP" ></vxe-table-column> -->
                <vxe-table-column field="TIME_INTERVAL" title="日期类型" ></vxe-table-column>
            </vxe-table>
            <vxe-pager
            :loading="loading"
            :current-page="tablePage1.currentPage"
            :page-size="tablePage1.pageSize"
            :total="tablePage1.totalResult"
            :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
            @page-change="handlePageChange1">
        </vxe-pager>
        </div>
        <el-col :span="24" style="border-radius: 4px">
        </el-col>
        <!--ConfigUpdate-->
        <el-row style="margin-bottom: 30px"  :gutter="20">

        </el-row>
    </div>
</template>

<script>
import { format } from 'echarts/lib/export';
    export default {
        name: 'EptEqpAlarmReport',
        data() {
            return {
                oeefiled:'OEE',
                loading: false,
                eqpTypeList: [],
                eqpModelList: [],
                eqpList: [],
                OeeWindowSize:0,
                facId: '',
                facList: [],
                allEqpType:[],
                allFacId:[],
                allModelId:[],
                allEqpId:[],
                eqpType: '',
                modelId: '',
                eqpId: '',
                tableData: [],
                totalPager: 0,
                tablePage1: {
                    currentPage: 1,
                    pageSize: 15,
                    totalResult: 0
                },
                chart_value: {
                    dataType: 1,
                    dataMode: 1,
                    report_size: 24,
                    report_month_show: false,
                    report_day_show: false,
                   
                },
                data_type:1,
                report_size:8,
                report_week:true,
                report_month:true,
                pickerOptions: {
                    shortcuts: [{
                        text: this.$t('tb_menu_Lastweek'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
                            picker.$emit('pick', [start, end]);
                        }
                    }, {
                        text: this.$t('tb_menu_Lastmonth'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
                            picker.$emit('pick', [start, end]);
                        }
                    }]
                },
                self_vxeBtn: {
                    height: "33px"
                },
                ifSearch:false,
                date_range: [],
  
            };
        },
        created() {
            this.getEqpFactory();
            const end = new Date();
            const start = new Date();
            start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
            // end = moment(this.end).value("2021-12-21 08:00:00")
            // start = moment(this.start).value("2021-12-21 08:00:00")
            
            this.date_range = [start,end];
            this.initComboEqpType()
        },
        computed: {},
        methods: {
            dataModeChange(obj){
                this.oeefiled='OEE';
                if(obj==2)
                this.oeefiled='MTBA'
            },
            cmbEqpType_RowSelected(key1, key2){

            },
            cmbModelId_RowSelected(key1, key2){

            },

            elDataTypeChange() {
            switch (this.chart_value.dataType) {
                case 2:
                this.elDateType = 'date';
                break;
                case 1:
                this.elDateType = 'hour';
                break;
               }
            },

            getEqpFactory(){
                return new Promise(resolve => {
                    this.$api.Common.getEqpFactory().then(res => {
                        this.$utils.toArray(res.data).forEach(item =>{
                            this.facList = res.data;
                        });

                        this.allFacId = res.data;
                        if(this.allFacId && this.allFacId.length>0){
                            this.allFacId = this.allFacId.reverse();
                        }
                    });
                })
            },
            initComboEqpType(){
                return new Promise(resolve => {
                    this.$api.eqpManagement.getAllEqpType().then(res => {
                    let newList = [];
                    this.$utils.toArray(res.data).forEach(item =>{
                        newList.push({id:item.ENUM_VAL,value:item.ENUM_VAL,label:item.ENUM_VAL});
                    });
                    this.eqpTypeList = newList;
                    resolve(this.eqpTypeList);
                    });
                })
            },
            initComboEqpModel(){
                let eqpType=this.eqpType
                let facId = this.facId
                return new Promise(resolve => {
                    this.$api.Common.getEqpModelByTypeByFacId(facId,eqpType).then(res => {
                    if(res.data == ''){
                        this.eqpModelList = ''
                    }
                    this.eqpModelList = res.data;
                    this.modelId = ''
                    });
                })
            },
            initComboEqpId(modelId){
                let facId = this.facId?this.facId:''
                let eqpType=this.eqpType?this.eqpType:''
                return new Promise(resolve => {
                    this.$api.Common.getEqpId(facId,eqpType,modelId).then(res => {
                    let newList = [];
                    if(res.status=='200' && res.statusText=='OK'){
                        this.$utils.toArray(res.data).forEach((item,index) =>{
                        newList.push({id:item,value:item,label:item});
                        });
                    }
                    this.eqpList = this.$utils.toArray(newList)
                    if(newList && newList.length>0){
                        this.eqpId = ""
                    }else {
                        this.eqpId = ""
                    }
                    resolve(this.eqpList)
                    })
                })
            },
            initModelWithRelated(elem){
                let modelId=elem.value
                this.initComboEqpId(modelId)
            },
           getEqpOeeReportByEqp(){
               if (this.facId===''){
                    this.showTip('请选择设备厂别')
                    return;
                }
                if (this.eqpType===''){
                    this.showTip(this.$t('please_choose_recipe_upload_eqpType'))
                    return;
                }
                if (this.modelId===''){
                    this.showTip('请选择设备型号')
                    return;
                }
                if (this.eqpId===''){
                    this.showTip('请选择设备编号')
                    return;
                }
                if (this.date_range.length==0){
                    this.showTip(this.$t('tb_menu_pe_setime'))
                    return;
                } 
                let currentPage = this.tablePage1.currentPage
                let pageSize = this.tablePage1.pageSize
                let pageStart = (currentPage-1)*pageSize
                let pageEnd = pageStart+pageSize
                     return new Promise(resolve => {
                    let newList = []
                    this.$ept.Report.GetEqpOeeInfoC(this.facId,this.eqpType,this.modelId,this.eqpId,this.date_range[0].Format('yyyy-MM-dd hh:mm:ss'),this.date_range[1].Format('yyyy-MM-dd hh:mm:ss'),this.chart_value.dataType,this.chart_value.dataMode).then(res => {
                    
                    this.$utils.toArray(res.data.TABLE).forEach((item,index) =>{
                        this.ifSearch=true;
                        if(pageStart <= index && index < pageEnd){
                        newList.push(item);
                        }
                    });
                    this.tableData = this.$utils.toArray(newList)
                   
                    this.tablePage1.totalResult = this.$utils.toArray(res.data.TABLE).length
                    this.loading = false
                    })
                }) 
            },
            handlePageChange1 ({ currentPage, pageSize }) {
            this.tablePage1.currentPage = currentPage
            this.tablePage1.pageSize = pageSize
            this.getEqpOeeReportByEqp()
            },
            exportData(){
                if(!this.ifSearch)
                {
                    this.showTip(this.$t('tb_menu_pc_querybeforedata'));
                    return;
                }
                return new Promise(resolve=>{
                    this.$ept.Report.GetEqpOeeInfoC(this.facId,this.eqpType,this.modelId,this.eqpId,this.date_range[0].Format('yyyy-MM-dd hh:mm:ss'),this.date_range[1].Format('yyyy-MM-dd hh:mm:ss'),this.chart_value.dataType,this.chart_value.dataMode).then(res=>{
                        this.$refs.xTable.setCurrentRow(res.data[0])
                        this.$refs.xTable.exportData({
                            type: 'csv',
                            data: res.data.TABLE
                            
                        });
                    })
                });

            },
            showTip(msg){
                this.$message( {
                    message: msg,
                    type: 'warning'
                });
            }

        },
       
        mounted() {
             this.initComboEqpType();
            this.OeeWindowSize = window.onresize;
        },
        watch:{
            "eqpType": {
                handler(newVal,oldVal){
                    this.initComboEqpModel({value:newVal,$event:MouseEvent })
                    this.initComboEqpId(this.modelId)
                }
            },
            "modelId":{
                handler(newVal,oldVal){
                    this.initModelWithRelated({value: newVal, $event: MouseEvent})
                }
            },
            "facId":{
                handler(newVal,oldVal){
                    this.initComboEqpModel()
                    this.initComboEqpId(this.modelId)
                }
            }
    }
}
</script>

<style lang="scss" scoped>
    .oee {
        &-container {
            /*margin: 30px;*/
            min-width: 1080px;
        }

        &-text {
            font-size: 30px;
            line-height: 46px;
        }
        /*&-cont-search{*/
        /*    height: 80px;*/
        /*}*/
        &-cont-chart{
            margin: 10px 0;
            min-height: 100%;
        }
        &-cont-table{
            height: 100%;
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
        text-align: left;
        height: 40px !important;
        line-height: 40px;
    }

    .el-aside {
        background-color: #D3DCE6;
        color: #333;
        text-align: center;
        line-height: 200px;
    }

    .el-header {
  background-color: #B3C0D1;
  color: #333;
  text-align: center;
  line-height: 50px;
  font-size: 30px;
  block-size: auto;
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