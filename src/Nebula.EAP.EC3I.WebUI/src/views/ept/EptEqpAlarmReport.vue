<template>
    <div class="alarm-container">
        <!-- 设备报警记录 -->
        <div class="alarm-cont-search">
            <el-row :gutter="10">
                <el-col :span="24">
                    <div class="grid-content">
                        <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</el-link>
                        <template>
                            <fac v-model="facId"
                                :placeholder="$t('please_choose')">
                            </fac>
                        </template>
                        <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpstation')}}</el-link>
                        <template>
                            <el-select size="small" v-model="eqpType"  clearable :placeholder="$t('please_choose')">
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
                            <el-select size="small" v-model="modelId" clearable :placeholder="$t('please_choose')">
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
                            <el-select size="small" v-model="eqpId" clearable :placeholder="$t('please_choose')">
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
                                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_alarm_id')}}</el-link>
                                <el-input
                                        style="width: 150px"
                                        size="small"
                                        :placeholder="$t('frm_item_strip_trace_desc')"
                                        v-model="alarmId"
                                        clearable>
                                </el-input>
                                 <el-link :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_Alarm level:')}}</el-link>
                        <template>
                            <el-select size="small" v-model="alarmLevel" clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item,index) in alarmLevelList"
                                        :key="index"
                                        :label="item"
                                        :value="item">
                                </el-option>
                            </el-select>
                        </template>
                                <el-link :underline="false" style="margin:0 10px">{{$t('tb_menu_startandendtime')}}</el-link>
                                <el-date-picker
                                        v-model="date_range"
                                        size="small"
                                        type="datetimerange"
                                        :picker-options="pickerOptions"
                                        :range-separator="$t('tg_till')"
                                        :start-placeholder="$t('tb_menu_startdate')"
                                        :end-placeholder="$t('tb_menu_enddate')"
                                        format="MM-dd 08:00:00"
                                        align="right">
                                </el-date-picker>
                                <vxe-button status="success" size="small" :style="self_vxeBtn"
                                            style="margin-left: 10px;"
                                            @click.native.prevent="getEqpAlarmReportByEqp">{{$t('btn_strip_original_query')}}</vxe-button>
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
            <el-header>{{$t('tb_menu_Queryinformation')}}</el-header>
            <vxe-table
                    border
                    stripe
                    resizable
                    auto-resize
                    keep-source
                    ref="xTable"
                    size="mini"
                    :height="tableHeight"
                    :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
                    :data="tableData">
                <vxe-table-column v-for="(item,index) in alarm_header" :key="index"  :align="item.f === 'ALARM_TEXT'?'left':'center'" v-bind:field="item.f" v-bind:title="item.t" :minWidth="item.w" :fixed="item.fx" sortable></vxe-table-column>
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
    </div>
</template>

<script>
    import fac from '@/component/select/facID/index';
    export default {
        components:{
            fac
        },
        name: 'EptEqpAlarmReport',
        data() {
            return {
                tableHeight:window.innerHeight - 320,
                loading: false,
                eqpTypeList: [],
                eqpModelList: [],
                eqpList: [],
                OeeWindowSize:0,
                facId: this.GLOBAL.EptAlarmReport_FAC_ID,
                facList: [],
                allEqpType:[],
                allFacId:[],
                allModelId:[],
                allEqpId:[],
                alarmLevelList:[],
                alarmLevel: '',
                eqpType: this.GLOBAL.EptAlarmReport_EQP_TYPE,
                modelId: '',
                eqpId: '',
                
                tableData: [],
                totalPager: 0,
                alarm_header: [
                    {f:'ALARM_ID',t:this.$t('tb_menu_Alarmid1'),w:'100px'},
                    {f:'EQP_ID',t:this.$t('tb_strip_trace_eqpId'),w:'120px'},
                    {f:'ALARM_LEVEL',t:this.$t('tb_menu_Alarm level'),w:'100px'},
                    {f:'ALARM_TEXT',t:this.$t('tb_menu_Alarm information'),w:'440px'},
                    {f:'ALARM_STATE',t:this.$t('tb_menu_Alarmstatus1'),w:'100px'},
                    {f:'EVENT_TIME',t:this.$t('tb_event_time'),w:'130px'},
                    {f:'ALARM_DUR',t:this.$t('tb_menu_duration'),w:'100px'} ],
                tablePage1: {
                    currentPage: 1,
                    pageSize: 15,
                    totalResult: 0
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
                    }, {
                        text: this.$t('tb_menu_Lastthreemonths'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
                            picker.$emit('pick', [start, end]);
                        }
                    }]
                },
                self_vxeBtn: {
                    height: "33px"
                },
                ifSearch:false,
                date_range: [],
                alarmId:'',
            };
        },
        created() {
            this.date_range = [this.GLOBAL.EptEqpAlarmReport_START_TIME,new Date()];
            this.initComboEqpType();
            this.getEqpAlarmLevel();
        },
        computed: {},
        methods: {

            getEqpAlarmLevel(){
                this.$api.Common.getEqpAlarmLevel().then(res => {
                    this.alarmLevelList = res.data;
                });
            },
            initComboEqpType(){
                this.$api.eqpManagement.getAllEqpType().then(res => {
                    this.eqpTypeList = res.data.map(m=>{
                        return {
                            id:m.ENUM_VAL,
                            value:m.ENUM_VAL,
                            label:m.ENUM_VAL
                        }
                    });
                });
            },
            initComboEqpModel(){
                let eqpType=this.eqpType
                let facId = this.facId
                this.$api.Common.getEqpModelByTypeByFacId(facId,eqpType).then(res => {
                if(res.data == ''){
                    this.eqpModelList = ''
                }
                this.eqpModelList = res.data;
                this.modelId = ''
                });
            },
            initComboEqpId(modelId){
                let facId = this.facId?this.facId:''
                let eqpType=this.eqpType?this.eqpType:''
                this.$api.Common.getEqpId(facId,eqpType,modelId).then(res => {
                    this.eqpList = res.data.map(m=>{
                        return {
                            id:m,
                            value:m,
                            label:m
                        }
                    })
                })
            },
            initModelWithRelated(elem){
                let modelId=elem.value
                this.initComboEqpId(modelId)
            },
            getEqpAlarmReportByEqp(){
                if (this.date_range.length==0){
                    this.showTip(this.$t('tb_menu_pe_setime'))
                    return;
                }

                if (this.eqpType===''){
                    this.showTip(this.$t('please_choose_recipe_upload_eqpType'))
                    return;
                }
                let currentPage = this.tablePage1.currentPage
                let pageSize = this.tablePage1.pageSize
                let pageStart = (currentPage-1)*pageSize
                let pageEnd = pageStart+pageSize
                this.$ept.Report.getEqpAlarmReportByEqp(this.facId,this.eqpType,this.modelId,this.eqpId,this.date_range[0].Format('yyyy-MM-dd 08:00:00'),this.date_range[1].Format('yyyy-MM-dd 08:00:00'),this.alarmId,this.alarmLevel).then(res => {
                    this.ifSearch=true;
                    this.tableData = res.data.alarm.slice(pageStart, pageEnd);
                    this.tablePage1.totalResult = res.data.alarm.length
                    if (this.tableData.length == 0) {
                        this.$show.not_find_data();
                    }
                    this.loading = false
                })
            },
            handlePageChange1 ({ currentPage, pageSize }) {
            this.tablePage1.currentPage = currentPage
            this.tablePage1.pageSize = pageSize
            this.getEqpAlarmReportByEqp()
            },
            exportData(){
                if(!this.ifSearch)
                {
                    this.showTip(this.$t('tb_menu_pc_querybeforedata'));
                    return;
                }
                this.$ept.Report.getEqpAlarmReportChart(this.facId,this.eqpType,this.modelId,this.eqpId,this.date_range[0].Format('yyyy-MM-dd 08:00:00'),this.date_range[1].Format('yyyy-MM-dd 08:00:00'),this.alarmId,this.alarmLevel).then(res=>{
                    this.$refs.xTable.setCurrentRow(res.data[0])
                    this.$refs.xTable.exportData({
                        type: 'csv',
                        data: res.data
                        
                    });
                })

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
            window.onresize = ()=>{
                this.tableHeight = window.innerHeight - 320;
            }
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
            min-width: 1080px;
        }

        &-text {
            font-size: 30px;
            line-height: 46px;
        }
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
        margin-bottom: 10px;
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

    .el-main {
        background-color: #E9EEF3;
        color: #333;
        text-align: center;
        line-height: 160px;
    }

    body > .el-container {
        height: 260px;
    }
</style>
