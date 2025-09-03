<template>
  <!-- OEE报表 -->
    <div class="oee-container">
      <div class="oee-cont-search">
  
        <el-row :gutter="10">
          <el-col :span="24">
            <div class="grid-content">
              <div style="display: inline-block;width: 300px;margin-bottom: 10px">
                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</el-link>
                <template>
                  <fac v-model="facId"
                    clearable
                    :placeholder="$t('please_choose')">
                  </fac>
                </template>
              </div>
              <div style="display: inline-block;width: 300px;margin-bottom: 10px">
                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpstation')}}</el-link>
                <template>
                  <el-select size="small" v-model="eqpType" clearable :placeholder="$t('please_choose')">
                    <el-option
                        v-for="item in allEqpType"
                        :key="item"
                        :label="item"
                        :value="item">
                    </el-option>
                  </el-select>
                </template>
              </div>
              <div style="display: inline-block;width: 300px;margin-bottom: 10px">
                <el-link :underline="false" style="margin:0 10px">{{$t('tb_menu_eqpmodel:')}}</el-link>
                <template>
                  <el-select size="small" v-model="modelId" clearable :placeholder="$t('please_choose')">
                    <el-option
                        v-for="item in allModelId"
                        :key="item"
                        :label="item"
                        :value="item">
                    </el-option>
                  </el-select>
                </template>
              </div>
              <div style="display: inline-block;width: 290px;margin-bottom: 10px">
                <el-link :underline="false" style="margin:0 10px">{{$t('tb_menu_startandendtime')}}</el-link>
                <el-date-picker
                    v-model="endTime"
                    size="small"
                    align="right"
                    :type="elDateType"
                    :placeholder="$t('tg_choose_date')"
                    :picker-options="pickerOptions" style="width: 180px;">
                </el-date-picker>
              </div>
  
              <div style="display: inline-block;width: 290px;margin-bottom: 10px">
                <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_Datetype')}}</el-link>
                <template>
                  <el-radio-group v-model="chart_value.dataType" @change="elDataTypeChange" style="margin: 0  0px ">
                    <el-radio :label="1" size="small">{{$t('tb_menu_day')}}</el-radio>
                    <el-radio :label="2" size="mini">{{$t('tb_menu_week')}}</el-radio>
                    <el-radio :label="3" size="medium">{{$t('tb_menu_month')}}</el-radio>
                  </el-radio-group>
                </template>
              </div>
              <div style="display: inline-block;width: 400px;margin-bottom: 10px">
                <vxe-button status="success" size="small" :style="self_vxeBtn"
                            style="margin-left: 10px;"
                            @click="GetUtilizationChartByEqpTime">{{$t('btn_strip_original_query')}}</vxe-button>
                <vxe-button status="warning" size="small" :style="self_vxeBtn"
                            style="margin-left: 10px;"
                            @click="exportData">{{$t('tb_menu_dataexport')}}
                </vxe-button>
              </div>
            </div>
          </el-col>
        </el-row>
        <el-row :gutter="10">
          <el-col :span="24">
  
          </el-col>
        </el-row>
      </div>
      <div class="oee-cont-chart">
        <el-row :gutter="10">
          <el-col :span="chart_value.report_size" v-show="chart_value.report_month_show">
            <v-echart class="v-chart" :autoresize='true' :options="report_month_data"
                      style="padding: 0;height: 300px!important;"/>
          </el-col>
          <el-col :span="chart_value.report_size" v-show="chart_value.report_week_show">
            <v-echart class="v-chart" :autoresize='true' :options="report_week_data" style="height: 300px!important;"/>
          </el-col>
          <el-col :span="chart_value.report_size">
            <v-echart class="v-chart" :autoresize='true' :options="report_day_data" id="main"
                      style="height: 300px!important;"/>
          </el-col>
        </el-row>
      </div>
      <div class="oee-cont-table">
        <vxe-table
            border
            stripe
            resizable
            keep-source
            :sync-resize="resize_table"
            ref="xTable"
            :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
            :data="oee_table">
          <vxe-table-column align="center" v-for="(item,pos) in oee_header" :key="pos" :minWidth="pos==0?'100px':'80px'"
                            v-bind:field="item" v-bind:title="item"></vxe-table-column>
        </vxe-table>
  
      </div>
      <el-col :span="24" style="border-radius: 4px">
      </el-col>
      <!--ConfigUpdate-->
      <el-row style="margin-bottom: 30px" :gutter="20">
  
      </el-row>
      <el-col :span="20" style="border-radius: 4px">
        <vxe-table
            ref="tGrid"
            style="display: none"
            :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
            :data="eqp_hist">
          <vxe-table-column field="EQP_ID" minWidth="200px" align="center" :title="$t('frm_item_eqpId')"></vxe-table-column>
          <vxe-table-column field="MODEL_ID" minWidth="200px" align="center" :title="$t('tb_addeqp_modelid')"></vxe-table-column>
          <vxe-table-column field="EQP_TYPE" minWidth="500px" align="left" :title="$t('tb_eqp_type_kind')"></vxe-table-column>
          <vxe-table-column field="MES_STATE" minWidth="500px" align="left" :title="$t('tb_eqp_state')"></vxe-table-column>
          <vxe-table-column field="SHIFT_ITEM" minWidth="500px" align="left" :title="$t('tb_menu_Shift')"></vxe-table-column>
          <vxe-table-column field="SUM_HOUR" minWidth="500px" align="left" :title="$t('tb_menu_Totaltime')"></vxe-table-column>
          <vxe-table-column field="SUM_START_TIME" minWidth="500px" align="left" :title="$t('frm_item_strip_original_startTime')"></vxe-table-column>
          <vxe-table-column field="SUM_END_TIME" minWidth="500px" align="left" :title="$t('frm_item_strip_original_endTime')"></vxe-table-column>
          <vxe-table-column field="SUM_COUNT" minWidth="500px" align="left" :title="$t('tb_menu_Calculationtimes')"></vxe-table-column>
          <vxe-table-column field="SUM_TIME" minWidth="200px" align="center" :title="$t('tb_menu_Calculationdate')"></vxe-table-column>
        </vxe-table><!--用于导出数据用，不参与页面显示-->
      </el-col>
    </div>
  </template>
  
  <script>
  import fac from '@/component/select/facID/index';
  export default {
    components:{
      fac
    },
    name: 'EptEqpOeeReport',
    data() {
      return {
        eqp_hist: [],
        OeeWindowSize: 0,
        facId: this.GLOBAL.EptAlarmReport_FAC_ID,//'',
        resize_table: false,
        allFacId: [],
        allEqpType: [],
        allModelId: [],
        allEqpId: [],
        eqpType: this.GLOBAL.EptAlarmReport_EQP_TYPE,// '',
        modelId: '',
        eqpId: '',
        oee_table: [],
        oee_header: [],
        elDateType: 'date',
        chart_value: {
          dataType: 1,
          dataMode: 1,
          report_size: 24,
          report_week_show: false,
          report_month_show: false,
          report_day_show: false,
          chart_xAxis_day: ['2020-01-01', '2020-01-02', '2020-01-03', '2020-01-04', '2020-01-05', '2020-01-06', '2020-01-07']
        },
        report_day_data: {
          tooltip: {
            trigger: 'axis',
            axisPointer: {            // 坐标轴指示器，坐标轴触发有效
              type: 'line'        // 默认为直线，可选为：'line' | 'shadow'
            }
          },
          color: ['#B65708', '#276A7C', '#4D3B62', '#EF310B', '#006400', '#F97009', '#F4CCCC'],
  
          backgroundColor: 'transparent',
          legend: {
            data: ['IDLE', 'SETUP', 'DOWNSETUP', 'DOWNALARM', 'OEE', 'GOAL', 'MTBA'],
            show: true,
            itemWidth: 20,
            itemHeight: 10,
            textStyle: {
              fontSize: 12
            }
          },
          grid: {
            left: '0%',
            right: '0%',
            bottom: '3%',
            containLabel: true
          },
          xAxis: [
            {
              type: 'category',
              data: [],
              splitLine: {
                show: true,
                lineStyle: {
                  color: '#B3C0D1',
                  width: 1,
                  type: 'dashed'
                }
              }
            }
          ],
          yAxis: [
            {
              type: 'value',
              splitLine: {
                show: true,
                lineStyle: {
                  color: '#B3C0D1',
                  width: 1,
                  type: 'dashed'
                }
              }
            }
          ],
          series: [
            {
              name: 'IDLE',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'SETUP',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWNSETUP',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWNALARM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'OEE',
              type: 'line',
              stack: 'OEE',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'GOAL',
              type: 'line',
              stack: 'GOAL',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'MTBA',
              type: 'line',
              stack: 'MTBA',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
          ]
        },
        report_week_data: {
          tooltip: {
            trigger: 'axis',
            axisPointer: {            // 坐标轴指示器，坐标轴触发有效
              type: 'line'        // 默认为直线，可选为：'line' | 'shadow'
            }
          },
          color: ['#B65708', '#276A7C', '#4D3B62', '#f98c37', '#6FBDD1', '#FFFFFF', '#990000', '#006400', '#4D3B62', '#f97009'],
          backgroundColor: 'transparent',
          legend: {
            data: ['IDLE', 'SETUP', 'DOWNSETUP', 'DOWNALARM', 'COEE', 'OEE', 'GOAL'],
            show: true,
            itemWidth: 20,
            itemHeight: 10,
            textStyle: {
              fontSize: 12
            }
          },
          grid: {
            left: '0%',
            right: '0%',
            bottom: '3%',
            containLabel: true
          },
          xAxis: [
            {
              type: 'category',
              data: [],
              splitLine: {
                show: true,
                lineStyle: {
                  color: '#B3C0D1',
                  width: 1,
                  type: 'dashed'
                }
              }
            }
          ],
          yAxis: [
            {
              type: 'value',
              splitLine: {
                show: true,
                lineStyle: {
                  color: '#B3C0D1',
                  width: 1,
                  type: 'dashed'
                }
              }
            }
          ],
          series: [
            {
              name: 'IDLE',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWNSETUP',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'SETUP',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'PM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'EM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWN',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWNALARM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'COEE',
              type: 'line',
              stack: 'COEE',
              label: {
                show: true,
                position: 'bottom'
              },
              data: []
            },
            {
              name: 'OEE',
              type: 'line',
              stack: 'OEE',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'GOAL',
              type: 'line',
              stack: 'GOAL',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'MTBA',
              type: 'line',
              stack: 'MTBA',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'MTBF',
              type: 'line',
              stack: 'MTBF',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
          ]
        },
        report_month_data: {
          tooltip: {
            trigger: 'axis',
            axisPointer: {            // 坐标轴指示器，坐标轴触发有效
              type: 'line'        // 默认为直线，可选为：'line' | 'shadow'
            }
          },
          color: ['#B65708', '#276A7C', '#4D3B62', '#f98c37', '#6FBDD1', '#FFFFFF', '#990000', '#006400', '#4D3B62', '#f97009'],
          backgroundColor: 'transparent',
          legend: {
            data: ['IDLE', 'SETUP', 'DOWNSETUP', 'DOWNALARM', 'COEE', 'OEE', 'GOAL'],
            show: true,
            itemWidth: 20,
            itemHeight: 10,
            textStyle: {
              fontSize: 12
            }
          },
          grid: {
            left: '0%',
            right: '0%',
            bottom: '3%',
            containLabel: true
          },
          xAxis: [
            {
              type: 'category',
              data: [],
              splitLine: {
                show: true,
                lineStyle: {
                  color: '#B3C0D1',
                  width: 1,
                  type: 'dashed'
                }
              }
            }
          ],
          yAxis: [
            {
              type: 'value',
              splitLine: {
                show: true,
                lineStyle: {
                  color: '#B3C0D1',
                  width: 1,
                  type: 'dashed'
                }
              }
            }
          ],
          series: [
            {
              name: 'IDLE',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWNSETUP',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'SETUP',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'PM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'EM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWN',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'DOWNALARM',
              type: 'bar',
              stack: 'state',
              barWidth: 35,
              label: {
                show: false,
                position: 'top'
              },
              data: []
            },
            {
              name: 'COEE',
              type: 'line',
              stack: 'COEE',
              label: {
                show: true,
                position: 'bottom'
              },
              data: []
            },
            {
              name: 'OEE',
              type: 'line',
              stack: 'OEE',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'GOAL',
              type: 'line',
              stack: 'GOAL',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'MTBA',
              type: 'line',
              stack: 'MTBA',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
            {
              name: 'MTBF',
              type: 'line',
              stack: 'MTBF',
              label: {
                show: true,
                position: 'top'
              },
              data: []
            },
          ]
        },
        pickerOptions: {
          disabledDate(time) {
            return time.getTime() > Date.now();
          },
          shortcuts: [{
            text: this.$t('tb_menu_today'),
            onClick(picker) {
              picker.$emit('pick', new Date());
            }
          }, {
            text: this.$t('tb_menu_yesterday'),
            onClick(picker) {
              const date = new Date();
              date.setTime(date.getTime() - 3600 * 1000 * 24);
              picker.$emit('pick', date);
            }
          }, {
            text: this.$t('tb_menu_Aweekago'),
            onClick(picker) {
              const date = new Date();
              date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit('pick', date);
            }
          }]
        },
        endTime: this.GLOBAL.EptEqpOeeReport_STRAT_TIME,//new Date(),
        oeeDate: {
          DAY: {
            DATE_TYPE: '',
            INFO: [{
              DATA_TYPE:'',
              DATE_TIME: '',
              BASE_DATA: 0
            }]
          },
          WEEK: {
            DATE_TYPE: '',
            INFO: [{
              DATA_TYPE:'',
              DATE_TIME: '',
              BASE_DATA: 0
            }]
          },
          MONTH: {
            DATE_TYPE: '',
            INFO: [{
              DATA_TYPE:'',
              DATE_TIME: '',
              BASE_DATA: 0
            }]
          },
          TABLE: []
        },
        self_vxeBtn: {
          height: "33px"
        },
      };
    },
    created() {
    },
    methods: {
      //加载OEE
      GetEqpOeeInfo() {
  
        if (this.eqpType == "") {
          this.$message({
            message: this.$t('tb_menu_pe_eqptype1'),
            type: 'warning'
          });
          return;
        }
        this.clearOee();
          if (this.chart_value.dataMode == 1) {
            this.$ept.Report.GetEqpOeeInfo(this.facId, this.eqpType, this.modelId, this.chart_value.dataType, this.endTime.Format('yyyy-MM-dd')).then(res => {
              this.oeeDate = {};
              this.oeeDate = res.data;
              let list = null;
              switch (this.chart_value.dataType) {
                case 3:
                  list = this.oeeDate.MONTH;
                  break;
                case 2:
                  list = this.oeeDate.WEEK;
                  break;
                case 1:
                  list = this.oeeDate.DAY;
                  break;
              }
              if(list)
              {
                this.updateOeeChart(list);
                this.updateOeeTable();
                this.recalculate();
                return;
              }
              this.oee_table=[];
              this.$show.not_find_data();
            })
          }
      },
      recalculate() {
        this.$refs.xTable.refreshScroll();
        this.$refs.xTable.recalculate();
        this.resize_table = !this.resize_table;
      },
      clearOee() {
        for (let i = 0; i < this.report_day_data.series.length; i++) {
          this.report_day_data.series[i].data=[];
        }
      },
      updateOeeChart(list) {
        this.report_day_data.xAxis[0].data = [];
        for (let i = 0; list.length > 0 && i < list[0].INFO.length; i++) {
          this.report_day_data.xAxis[0].data.push(list[0].INFO[i].DATE_TIME);
        }
        for (let i = 0; i < list.length; i++) {
          const state = list[i].DATE_TYPE;
          const info = list[i].INFO;//时间
          for (let z = 0; z < list[i].INFO.length; z++) {
            for (let j = 0; j < this.report_day_data.series.length; j++) {
              if (this.report_day_data.series[j].name == state || (this.report_day_data.series[j].name === "OEE" && state === "PROD")) {
                this.report_day_data.series[j].data.push(info[z].BASE_DATA);
              }
            }
          }
        }
  
      },
      updateOeeTable() {
        this.oee_header = [];
        this.oee_header.push("STATE");
        switch (this.chart_value.dataType) {
          case 3:
            this.oee_header = this.oee_header.concat(this.report_day_data.xAxis[0].data);
            break;
          case 2:
            this.oee_header = this.oee_header.concat(this.report_day_data.xAxis[0].data);
            break;
          case 1:
            this.oee_header = this.oee_header.concat(this.report_day_data.xAxis[0].data);
            break;
        }
        this.oee_table = this.oeeDate.TABLE;
      },
      exportData() {
        this.$refs.xTable.exportData({
          type: 'csv',
          data: this.oee_table
        });
      },
      getEqpType() {
          this.$ept.Common.getEqpType().then(res => {
            this.allEqpType.push('');
            this.allEqpType = res.data;
        });
      },
      //查询OEE
      GetUtilizationChartByEqpTime() {
        this.GetEqpOeeInfo();
        switch (this.chart_value.dataType) {
          case 3:
            this.chart_value.report_size = 8;
            this.report_day_data.legend.itemHeight = this.report_week_data.legend.itemHeight = this.report_month_data.legend.itemHeight = 8;
            this.report_day_data.legend.itemWidth = this.report_week_data.legend.itemWidth = this.report_month_data.legend.itemWidth = 15;
            this.report_day_data.legend.textStyle.fontSize = this.report_week_data.legend.textStyle.fontSize = this.report_month_data.legend.textStyle.fontSize = 10;
            break;
          case 2:
            this.chart_value.report_size = 12;
            this.report_day_data.legend.itemHeight = this.report_week_data.legend.itemHeight = this.report_month_data.legend.itemHeight = 10;
            this.report_day_data.legend.itemWidth = this.report_week_data.legend.itemWidth = this.report_month_data.legend.itemWidth = 20;
            this.report_day_data.legend.textStyle.fontSize = this.report_week_data.legend.textStyle.fontSize = this.report_month_data.legend.textStyle.fontSize = 12;
            break;
          case 1:
            this.chart_value.report_size = 24;
            this.report_day_data.legend.itemHeight = this.report_week_data.legend.itemHeight = this.report_month_data.legend.itemHeight = 10;
            this.report_day_data.legend.itemWidth = this.report_week_data.legend.itemWidth = this.report_month_data.legend.itemWidth = 20;
            this.report_day_data.legend.textStyle.fontSize = this.report_week_data.legend.textStyle.fontSize = this.report_month_data.legend.textStyle.fontSize = 12;
            break;
        }
      },
      elDataTypeChange() {
        switch (this.chart_value.dataType) {
          case 3:
          case 2:
            this.elDateType = 'month';
            break;
          case 1:
            this.elDateType = 'date';
            break;
        }
      },
      initComboEqpType() {
        let facId = this.facId
          this.$api.Common.getEqpTypeByFacId(facId).then(res => {
            this.$utils.toArray(res.data).forEach(item =>{
              this.allEqpType = res.data;
            });
            this.allEqpType = res.data;
            if(this.allEqpType && this.allEqpType.length>0){
              this.allEqpType = this.allEqpType.reverse();
            }
          });
      },
      initComboEqpModel() {
        let eqpType = this.eqpType
        let facId = this.facId
          this.$api.Common.getEqpModelByTypeByFacId(facId, eqpType).then(res => {
            this.allModelId = res.data;
            this.modelId = ''
            });
},
    },
    mounted() {
      this.getEqpType();
      this.OeeWindowSize = window.onresize;
    },
    watch: {
      "eqpType": {
        handler(newVal, oldVal) {
          this.initComboEqpModel();
        }
      },
      "facId": {
        handler(newVal, oldVal) {
          this.initComboEqpType();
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
    &-cont-chart {
      margin: 10px 0;
      min-height: 100%;
    }
  
    &-cont-table {
      height: 100%;
    }
  }
  
  grid-content, el-radio-group {
    line-height: 40px;
    height: 40px;
  }
  
  .el-date-editor {
    height: 36px !important;
  }
  
  .block {
    display: inline;
    float: left;
  }
  
  .echarts {
    width: 100% !important;
    min-height: 200px !important;
  }
  
  /*.el-date-editor{*/
  /*    width: 180px;*/
  /*}*/
  .el-row {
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
    /*margin-bottom: 40px;*/
  }
  
  /*.el-container:nth-child(5) .el-aside,*/
  /*.el-container:nth-child(6) .el-aside {*/
  /*    line-height: 260px;*/
  /*}*/
  
  /*.el-container:nth-child(7) .el-aside {*/
  /*    line-height: 320px;*/
  /*}*/
  </style>
  