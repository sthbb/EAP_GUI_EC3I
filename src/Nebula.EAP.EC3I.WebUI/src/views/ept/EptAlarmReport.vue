<template xmlns:el-col="https://www.w3.org/1999/html">
    <div class="dashboard-container">
        <!-- Top10报警记录 -->
        <el-row style="margin-bottom: 10px;" :gutter="20">
            <el-col :span="24">
                <vxe-form ref="searchForm" style="background:transparent;" :data="searchForm">
                    <vxe-form-item span="3" :title="$t('tb_eqplv_facid')" field="FAC_ID">
                        <template v-slot>
                            <fac v-model="searchForm.FAC_ID"
                                :placeholder="$t('please_choose')">
                            </fac>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item span="4" :title="$t('tb_menu_station')" field="EQP_TYPE" >
                        <template v-slot>
                            <vxe-select v-model="searchForm.EQP_TYPE"  :placeholder="$t('tg_placeholder')" size="small">
                                <vxe-option v-for="(item, index) in eqpTypeList" :key="index" :value="item" :label="item"></vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item span="4" :title="$t('frm_item_recipe_download_modelId')" field="MODEL_ID">
                        <template v-slot>
                            <vxe-select v-model="searchForm.EQP_ID"  :placeholder="$t('tg_placeholder')" size="small" clearable>
                                <vxe-option v-for="(item, index) in eqpList" :key="index" :value="item" :label="item"></vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                </vxe-form>
            </el-col>
        </el-row>
        <el-row style="margin-bottom: 10px" :gutter="20">
            <el-col :span="24">
                <div class="block">
                    <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_querytype')}}</el-link>
                    <template >
                    <el-radio-group v-model="searchType"  style="margin: 0  20px 0 0 ">
                        <el-radio label="alarm" size="small">{{$t('tb_menu_eqpalarm')}}</el-radio>
                    </el-radio-group>
                    </template>
                    <el-link :underline="false" style="margin:0 10px">{{$t('tb_menu_startandendtime')}}</el-link>
                    <el-date-picker
                            v-model="date_range"
                            size="small"
                            type="daterange"
                            :picker-options="pickerOptions"
                            :range-separator="$t('tg_till')"
                            :start-placeholder="$t('tb_menu_startdate')"
                            :end-placeholder="$t('tb_menu_enddate')"
                            style="margin:0  10px"
                            align="right">
                    </el-date-picker>
                    <vxe-button status="success" size="small" :style="self_vxeBtn"
                                style="margin-left: 10px;"
                                @click.native.prevent="ReportSearch()">{{$t('btn_strip_original_query')}}</vxe-button>
                    <vxe-button status="warning" size="small" :style="self_vxeBtn"
                                style="margin-left: 10px;"
                                @click="exportData">{{$t('tb_menu_dataexport')}}
                    </vxe-button>
                </div>
            </el-col>
        </el-row>

        <el-container>
            <el-header v-show="searchRes=='alarm'">{{$t('tb_menu_top10alarms')}}</el-header>
            <el-header v-show="searchRes=='el'">{{$t('tb_menu_mtbaloweqp')}}</el-header>
            <el-main>
                <v-echart class="v-chart" style="width: 100%!important;height:400px" :autoresize = 'true' :options="alarmchartdata" autoresize></v-echart>
                <vxe-table
                        border
                        resizable
                        auto-resize
                        v-show="searchRes=='alarm'"
                        sync-resize
                        tree-config
                        keep-source
                        ref="xTable"
                        size="mini"
                        :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                        :data="alarmdata">
                        <vxe-table-column field="ALARM_ID" minWidth="200px" align="center" :title="$t('tb_alarm_id')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                        <vxe-table-column field="ALARM_TEXT" minWidth="500px"  align="left" headerAlign = "center" :title="$t('tb_menu_Alarmdetails')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                        <vxe-table-column field="ALARM_COUNT" minWidth="200px" align="center"  :title="$t('tb_menu_alarms')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                </vxe-table>
                <vxe-table
                        border
                        resizable
                        auto-resize
                        v-show="searchRes=='el'"
                        sync-resize
                        tree-config
                        keep-source
                        ref="xTable"
                        :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                        :data="mtbaInfo">
                    <vxe-table-column field="TYPE" align="center"  :title="$t('tb_menu_Project')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP1" align="center"  title="TOP1" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP2" align="center"  title="TOP2" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP3" align="center"  title="TOP3" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP4" align="center"  title="TOP4" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP5" align="center"  title="TOP5" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP6" align="center"  title="TOP6" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP7" align="center"  title="TOP7" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP8" align="center"  title="TOP8" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP9" align="center"  title="TOP9" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP10" align="center"  title="TOP10" :edit-render="{name:'input'}" sortable></vxe-table-column>
                </vxe-table>
            </el-main>
        </el-container>

        <el-container>
            <el-header v-show="searchRes=='alarm'">{{$t('tb_menu_top10eqpalarms')}}</el-header>
            <el-header v-show="searchRes=='el'">{{$t('tb_menu_mtbaloweqp')}}</el-header>
            <el-main>
                <v-echart class="v-chart"  style="width: 100%!important;height:400px"  :options="eqpalarmchartdata" autoresize ></v-echart>
                <vxe-table
                        border
                        resizable
                        auto-resize
                        sync-resize
                        tree-config
                        keep-source
                        ref="xTable"
                        v-show="searchRes=='alarm'"
                        :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                        :data="eqpalarmdata">

                    <vxe-table-column align="center"  field="MODEL_ID" :title="$t('tb_addeqp_modelid')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column align="center"  field="EQP_ID" :title="$t('frm_item_eqpId')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column align="center" field="ALARM_COUNT" :title="$t('tb_menu_alarms')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                </vxe-table>
                <vxe-table
                        border
                        resizable
                        auto-resize
                        v-show="searchRes=='el'"
                        sync-resize
                        tree-config
                        keep-source
                        ref="xTable"
                        :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                        :data="mtbfInfo">
                    <vxe-table-column field="TYPE" align="center"  :title="$t('tb_menu_Project')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP1" align="center"  title="TOP1" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP2" align="center"  title="TOP2" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP3" align="center"  title="TOP3" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP4" align="center"  title="TOP4" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP5" align="center"  title="TOP5" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP6" align="center"  title="TOP6" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP7" align="center"  title="TOP7" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP8" align="center"  title="TOP8" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP9" align="center"  title="TOP9" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP10" align="center"  title="TOP10" :edit-render="{name:'input'}" sortable></vxe-table-column>
                </vxe-table>
            </el-main>
        </el-container>

        <el-container>
            <el-header v-show="searchRes=='alarm'">{{$t('tb_menu_top10ngtimes')}}</el-header>
            <el-header v-show="searchRes=='el'">{{$t('tb_menu_oeeloweqp')}}</el-header>
            <el-main>
                <v-echart class="v-chart"  style="width: 100%!important;height:400px" :options="rcpalarmchartdata" autoresize></v-echart>
                <vxe-table
                        border
                        resizable
                        auto-resize
                        tree-config
                        keep-source
                        v-show="searchRes=='alarm'"
                        ref="xTable"
                        size="mini"
                        :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                        :data="rcpalarmdata">

                    <vxe-table-column align="left"  field="RECIPE_ID" :title="$t('tb_menu_ProgramName')" :edit-render="{name:'input'}"></vxe-table-column>
                    <vxe-table-column align="center" field="MODEL_ID" :title="$t('tb_addeqp_modelid')" :edit-render="{name:'input'}"></vxe-table-column>
                    <vxe-table-column align="center" field="ALARM_COUNT" :title="$t('tb_menu_alarms')" :edit-render="{name:'input'}"></vxe-table-column>
                </vxe-table>
                <vxe-table
                        border
                        resizable
                        auto-resize
                        tree-config
                        keep-source
                        v-show="searchRes=='el'"
                        ref="xTable"
                        size="mini"
                        :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                        :data="oeeInfo">

                    <vxe-table-column field="TYPE" align="center"  :title="$t('tb_menu_Project')" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP1" align="center"  title="TOP1" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP2" align="center"  title="TOP2" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP3" align="center"  title="TOP3" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP4" align="center"  title="TOP4" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP5" align="center"  title="TOP5" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP6" align="center"  title="TOP6" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP7" align="center"  title="TOP7" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP8" align="center"  title="TOP8" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP9" align="center"  title="TOP9" :edit-render="{name:'input'}" sortable></vxe-table-column>
                    <vxe-table-column field="TOP10" align="center"  title="TOP10" :edit-render="{name:'input'}" sortable></vxe-table-column>
                </vxe-table>
            </el-main>
        </el-container>
        <el-col :span="20" style="border-radius: 4px">
            <vxe-table
                    ref="tGrid"
                    style="display: none"
                    :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}">
                <vxe-table-column field="EQP_TYPE" minWidth="200px" align="center" :title="$t('tb_eqp_type_kind')" ></vxe-table-column>
                <vxe-table-column field="MODEL_ID" minWidth="200px" align="center" :title="$t('tb_addeqp_modelid')" ></vxe-table-column>
                <vxe-table-column field="EQP_ID" minWidth="200px" align="center" :title="$t('frm_item_eqpId')" ></vxe-table-column>
                <vxe-table-column field="ALARM_ID" minWidth="200px" align="center" :title="$t('tb_alarm_id')" ></vxe-table-column>
                <vxe-table-column field="ALARM_TEXT" minWidth="500px"  align="left" headerAlign = "center" :title="$t('tb_menu_Alarmdetails')"></vxe-table-column>
                <vxe-table-column field="EVENT_TIME" minWidth="200px" align="center"  title="EVENT_TIME" ></vxe-table-column>
            </vxe-table><!--用于导出数据用，不参与页面显示-->
        </el-col>
    </div>
</template>

<script>
    import fac from '@/component/select/facID/index';
    export default {
        name: "EptAlarmReport",
        components:{
            fac
        },
        data(){
            return{
                searchForm: {
                    EQP_TYPE: this.GLOBAL.EptAlarmReport_EQP_TYPE,
                    EQP_ID:'',
                    FAC_ID: this.GLOBAL.EptAlarmReport_FAC_ID,
                },
                eqpTypeList: [],
                eqpModelList: [],
                date_range:[],
                endtime:"",
                facId:"",
                area:"",
                mctype:"",
                eqpList:[],
                facList:[],
                searchType:'alarm',
                searchRes:'alarm',
                allSearchType:[{
                    label:this.$t('tb_menu_eqpalarm'),
                    value:"alarm"
                },{
                    label:this.$t('tb_menu_Equipment efficiency'),
                    value:"el"
                }],
                eqtypes:[],
                models:[],
                alarmchartdata:{
                    color:['#FF0000'],
                    grid:{
                        left:'3%',
                        right:0,
                    },
                    xAxis: {
                        type: 'category',
                        data: [],
                        splitLine: {
                            show: true,
                            lineStyle:{
                                color: '#B3C0D1',
                                width: 1,
                                type: 'dashed'
                            }
                        }
                    },
                    yAxis: {
                        type: 'value',
                        splitLine: {
                            show: true,
                            lineStyle:{
                                color: '#B3C0D1',
                                width: 1,
                                type: 'dashed',
                            }
                        },
                    },
                    series: [{
                        data:[],
                        type: 'bar',
                        barGap:'-100%',
                        barCategoryGap: '40%',
                        smooth: true,
                        label:{
                            show:true,
                            position:"top",
                        },
                        animation:false,
                        backgroundStyle: {
                            color: 'rgba(220, 220, 220, 0.8)'
                        },
                    }]
                },
                eqpalarmchartdata:{
                    color:['#FF0000'],
                    grid:{
                        left:'3%',
                        right:0
                    },
                    xAxis: {
                        type: 'category',
                        data: [],
                        splitLine: {
                            show: true,
                            lineStyle:{
                                color: '#B3C0D1',
                                width: 1,
                                type: 'dashed'
                            }
                        }
                    },
                    yAxis: {
                        type: 'value',
                        splitLine: {
                            show: true,
                            lineStyle:{
                                color: '#B3C0D1',
                                width: 1,
                                type: 'dashed'
                            }
                        }
                    },
                    series: [{
                        data:[],
                        type: 'bar',
                        barGap:'-100%',
                        barCategoryGap: '40%',
                        smooth: true,
                        label:{
                            show:true,
                            position:"top",
                        },
                        animation:false,
                        backgroundStyle: {
                            color: 'rgba(220, 220, 220, 0.8)'
                        },
                    }]
                },
                rcpalarmchartdata:{
                    color:['#FF0000'],
                    grid:{
                        left:'2%',
                        right:0
                    },
                    xAxis: {
                        type: 'category',
                        data: [],
                        splitLine: {
                            show: true,
                            lineStyle:{
                                color: '#B3C0D1',
                                width: 1,
                                type: 'dashed'
                            }
                        }
                    },
                    yAxis: {
                        type: 'value',
                        splitLine: {
                            show: true,
                            lineStyle:{
                                color: '#B3C0D1',
                                width: 1,
                                type: 'dashed'
                            }
                        }
                    },
                    series: [{
                        data:[],
                        type: 'bar',
                        barGap:'-100%',
                        barCategoryGap: '40%',
                        smooth: true,
                        label:{
                            show:true,
                            position:"top",
                        },
                        animation:false,
                        backgroundStyle: {
                            color: 'rgba(220, 220, 220, 0.8)'
                        },
                    }]
                },
                self_vxeBtn: {
                    height: "33px"
                },
                alarmdata:[],
                eqpalarmdata:[],
                rcpalarmdata:[],
                mtbaInfo:[],
                mtbfInfo:[],
                oeeInfo:[],
                pickerOptions: {
                    shortcuts: [{
                        text: this.$t('tb_menu_Lastweek'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            end.setTime(end.getTime() )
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
            };
        },
        created() {
            this.initComboEqpType();
        },
        methods:{
            initComboEqpType(){
                this.$api.Common.getEqpType().then(res => {
                    this.eqpTypeList = res.data;
                });
                this.searchForm.EQP_ID=''
            },

            initComboEqpModel(eqpType){
                let facId = this.searchForm.FAC_ID
                this.$api.Common.getEqpModelByTypeByFacId(facId,eqpType).then(res => {
                    if(res.data == ""){
                        this.eqpList = ""
                        this.searchForm.EQP_ID = ""
                        this.$message( {
                            message: this.$t('tb_menu_nofoundmachine'),
                            type: 'warning'
                        });
                        return;
                    }
                    this.eqpList = res.data;
                    if( this.eqpList && this.eqpList.length>0){
                        this.$set(this.searchForm, 'EQP_ID', "")
                    }
                    
                });
            },
            initModelWithRelated(elem){
                let eqpType=elem.value
                this.initComboEqpModel(eqpType)
            },
            ReportSearch(){
                if( this.searchForm.EQP_TYPE == null || this.searchForm.EQP_TYPE == undefined || this.searchForm.EQP_TYPE == ""
                   ) {
                    this.openalarm();
                    return;
                }
                if(this.date_range.length==0)
                {
                    this.openalarm();
                    return;
                }

                if (this.searchType =="alarm"){
                    this.AlarmReportSearch();
                }else {
                    this.ELReportSearch();
                }
            },
            exportData(){
                if (this.searchType =="alarm")
                {
                    this.$api.Ept.GetAlarmReportList(this.date_range[0].Format('yyyy-MM-dd'),this.date_range[1].Format('yyyy-MM-dd') ,this.searchForm.FAC_ID,this.searchForm.EQP_TYPE,this.searchForm.EQP_ID).then(res => {
                        this.$refs.tGrid.exportData({
                            type: 'csv',
                            data: res.data.ALARMCOUNTDATA,
                        });
                    })
                }

            },

            AlarmReportSearch(){
                this.$api.Ept.AlarmReportSearch(this.date_range[0].Format('yyyy-MM-dd'),this.date_range[1].Format('yyyy-MM-dd') ,this.searchForm.FAC_ID,this.searchForm.EQP_TYPE,this.searchForm.EQP_ID).then(res=>
                {
                    if(res.data.ALARMCOUNTDATA.length==0&&res.data.ALARMCOUNTXAXIS.length==0
                        &&res.data.ALARMCOUNTYAXIS.length==0&&res.data.EQPALARMDATA.length==0
                        &&res.data.EQPALARMXAXIS.length==0&&res.data.EQPALARMYAXIS.length==0
                        &&res.data.RECIPEPARACHECKNGDATA.length==0&&res.data.RECIPEPARACHECKNGXAXIS.length==0
                        &&res.data.RECIPEPARACHECKNGYAXIS.length==0)
                        {
                            this.$show.not_find_data();
                        }
                    this.alarmchartdata.series[0].data = [];
                    this.alarmchartdata.xAxis.data=[];
                    this.searchRes = this.searchType;
                    this.alarmdata = res.data.ALARMCOUNTDATA;
                    this.alarmchartdata.xAxis.data = res.data.ALARMCOUNTXAXIS;
                    this.alarmchartdata.series[0].data = res.data.ALARMCOUNTYAXIS;
                    this.eqpalarmdata = res.data.EQPALARMDATA;
                    this.eqpalarmchartdata.xAxis.data = res.data.EQPALARMXAXIS;
                    this.eqpalarmchartdata.series[0].data = res.data.EQPALARMYAXIS;
                    this.rcpalarmdata = res.data.RECIPEPARACHECKNGDATA;
                    this.rcpalarmchartdata.xAxis.data = res.data.RECIPEPARACHECKNGXAXIS;
                    this.rcpalarmchartdata.series[0].data = res.data.RECIPEPARACHECKNGYAXIS;
                    
                    this.$refs.xTable.recalculate();
                })
            },
            ELReportSearch(){
                this.$api.Ept.GetELReportRequest(this.date_range[0].Format('yyyy-MM-dd'),this.date_range[1].Format('yyyy-MM-dd') ,this.searchForm.FAC_ID,this.area,this.searchForm.EQP_TYPE,this.searchForm.EQP_ID).then(res=>
                {
                    this.searchRes = this.searchType;
                     this.mtbaInfo = res.data.mtbaInfo;
                     this.mtbfInfo = res.data.mtbfInfo;
                     this.oeeInfo = res.data.oeeInfo;
                    this.alarmchartdata.series[0].data = [];
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP1)?"": this.mtbaInfo[1].TOP1);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP2)?"":this.mtbaInfo[1].TOP2);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP3)?"":this.mtbaInfo[1].TOP3);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP4)?"":this.mtbaInfo[1].TOP4);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP5)?"":this.mtbaInfo[1].TOP5);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP6)?"":this.mtbaInfo[1].TOP6);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP7)?"":this.mtbaInfo[1].TOP7);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP8)?"":this.mtbaInfo[1].TOP8);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP9)?"":this.mtbaInfo[1].TOP9);
                    this.alarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP10)?"":this.mtbaInfo[1].TOP10);
                    this.alarmchartdata.xAxis.data=[];
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP1)?"": this.mtbaInfo[0].TOP1);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP2)?"": this.mtbaInfo[0].TOP2);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP3)?"": this.mtbaInfo[0].TOP3);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP4)?"": this.mtbaInfo[0].TOP4);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP5)?"": this.mtbaInfo[0].TOP5);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP6)?"": this.mtbaInfo[0].TOP6);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP7)?"": this.mtbaInfo[0].TOP7);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP8)?"": this.mtbaInfo[0].TOP8);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP9)?"": this.mtbaInfo[0].TOP9);
                    this.alarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbaInfo[1].TOP10)?"": this.mtbaInfo[0].TOP10);

                    this.eqpalarmchartdata.series[0].data = [];
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP1)?"":this.mtbfInfo[1].TOP1);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP2)?"":this.mtbfInfo[1].TOP2);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP3)?"":this.mtbfInfo[1].TOP3);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP4)?"":this.mtbfInfo[1].TOP4);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP5)?"":this.mtbfInfo[1].TOP5);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP6)?"":this.mtbfInfo[1].TOP6);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP7)?"":this.mtbfInfo[1].TOP7);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP8)?"":this.mtbfInfo[1].TOP8);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP9)?"":this.mtbfInfo[1].TOP9);
                    this.eqpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[1].TOP10)?"":this.mtbfInfo[1].TOP10);
                    this.eqpalarmchartdata.xAxis.data=[];
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP1)?"": this.mtbfInfo[0].TOP1);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP2)?"":this.mtbfInfo[0].TOP2);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP3)?"":this.mtbfInfo[0].TOP3);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP4)?"":this.mtbfInfo[0].TOP4);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP5)?"":this.mtbfInfo[0].TOP5);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP6)?"":this.mtbfInfo[0].TOP6);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP7)?"":this.mtbfInfo[0].TOP7);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP8)?"":this.mtbfInfo[0].TOP8);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP9)?"":this.mtbfInfo[0].TOP9);
                    this.eqpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.mtbfInfo[0].TOP10)?"":this.mtbfInfo[0].TOP10);

                    this.rcpalarmchartdata.series[0].data = [];
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP1)?"":this.oeeInfo[1].TOP1);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP2)?"":this.oeeInfo[1].TOP2);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP3)?"":this.oeeInfo[1].TOP3);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP4)?"":this.oeeInfo[1].TOP4);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP5)?"":this.oeeInfo[1].TOP5);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP6)?"":this.oeeInfo[1].TOP6);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP7)?"":this.oeeInfo[1].TOP7);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP8)?"":this.oeeInfo[1].TOP8);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP9)?"":this.oeeInfo[1].TOP9);
                    this.rcpalarmchartdata.series[0].data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[1].TOP10)?"":this.oeeInfo[1].TOP10);
                    this.rcpalarmchartdata.xAxis.data=[];
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP1)?"":this.oeeInfo[0].TOP1+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP2)?"":this.oeeInfo[0].TOP2+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP3)?"":this.oeeInfo[0].TOP3+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP4)?"":this.oeeInfo[0].TOP4+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP5)?"":this.oeeInfo[0].TOP5+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP6)?"":this.oeeInfo[0].TOP6+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP7)?"":this.oeeInfo[0].TOP7+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP8)?"":this.oeeInfo[0].TOP8+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP9)?"":this.oeeInfo[0].TOP9+"");
                    this.rcpalarmchartdata.xAxis.data.push(this.$StringUtils.isEmptyOrNull(this.oeeInfo[0].TOP10)?"":this.oeeInfo[0].TOP10+"");
                    this.$refs.xTable.recalculate();
                })
            },
            openalarm(){
                this.$message( {
                    message: this.$t('tb_menu_pe_query1'),
                    type: 'warning'
                });
            },
            time(date) {
			var y = date.getFullYear()
			var m = date.getMonth() + 1
			m = m < 10 ? '0' + m : m
			var d = date.getDate()
			d = d < 10 ? '0' + d : d
			return y + '-' + m + '-' + d + ' ' + '00' + ':' + '00' + ':' + '00' + '.000'
            },
        },
        reload() {
            return this.getEqpTypeData();
        },
        mounted() {
            let currentYear=new Date().getFullYear();
            this.date_range = [new Date(currentYear-1,0,1,10,10),new Date()];
        },
        watch: {
            "searchForm.EQP_TYPE":{
                handler(newVal,oldVal){
                    this.initModelWithRelated({value: newVal, $event: MouseEvent})
                }
            },
            "searchForm.FAC_ID":{
                handler(newVal,oldVal){
                    this.initModelWithRelated({value: this.searchForm.EQP_TYPE, $event: MouseEvent})
                }
            },
        }
    }
</script>

<style lang="scss" scoped>
    .dashboard {
        &-container {
            min-width: 1080px;
        }

        &-text {
            font-size: 30px;
            line-height: 46px;
        }
    }
    .el-header, .el-footer {
        background-color: #B3C0D1;
        color: #333;
        text-align: center;
        line-height: 60px;
        block-size: auto;
        font-size: 30px;
    }

    .el-main {
        background-color: #E9EEF3;
        color: #333;
        text-align: center;
        //line-height: 160px;
        height:auto;
    }
    .el-date-editor .el-range-separator{
        line-height: 28px;
    }
    .el-select,.el-date-picker{
        width: 200px;
    }

</style>