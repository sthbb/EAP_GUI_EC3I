<template>
  <!-- 时序图 -->
  <div class="dashboard-container">
    <!--ConfigUpdate-->
    <el-row :gutter="1" class="basic">
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            $t("tb_menu_eqpfactory:")
          }}</el-link>
          <template>
            <fac v-model="facId"
              clearable
              :placeholder="$t('please_choose')"
              styleStr="width:150px">
            </fac>
          </template>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            $t("tb_menu_eqpstation")
          }}</el-link>
          <template>
            <el-select
              size="small"
              v-model="eqpType"
              @change="cmbEqpType_RowSelected"
              clearable
              :placeholder="$t('please_choose')"
            >
              <el-option
                v-for="(item, index) in eqpTypeList"
                :key="index"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </template>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            $t("tb_menu_eqpmodel:")
          }}</el-link>
          <template>
            <el-select
              size="small"
              v-model="modelId"
              @change="cmbModelId_RowSelected"
              clearable
              :placeholder="$t('please_choose')"
            >
              <el-option
                v-for="(item, index) in eqpModelList"
                :key="index"
                :label="item"
                :value="item"
              >
              </el-option>
            </el-select>
          </template>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            $t("tb_strip_trace_eqpId")
          }}</el-link>
          <template>
            <el-select
              size="small"
              v-model="eqpId"
              clearable
              :placeholder="$t('please_choose')"
            >
              <el-option
                v-for="(item, index) in eqpList"
                :key="index"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </template>
        </div>
      </el-col>
    </el-row>
    <el-row :gutter="1" class="basic">
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px">{{
            $t("tb_menu_Querydate1")
          }}</el-link>
          <template>
            <el-date-picker
              style="width: 150px"
              size="small"
              v-model="beginTime"
              type="date"
              :placeholder="$t('tg_choose_date')"
              :picker-options="pickerOptions"
            >
            </el-date-picker>
          </template>
        </div>
      </el-col>
      <el-col :span="6">
        <div class="grid-content">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            $t("tb_menu_querytype")
          }}</el-link>
          <template>
            <el-select
              size="small"
              v-model="searchType"
              :placeholder="$t('please_choose')"
            >
              <el-option label="Day" value="Day">Day</el-option>
              <el-option label="Week" value="Week">Week</el-option>
              <el-option label="Month" value="Month">Month</el-option>
            </el-select>
          </template>
        </div>
      </el-col>
      <el-col :span="6">
        <div
          class="grid-content"
          style="
            margin: 0 0px 0 10px;
            height: 36px;
            text-align: center;
            line-height: 36px;
            flex-direction: row;
            display: flex;
          "
        >
          <!--                    <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_Functiontype')}}</el-link>-->
          <template style="line-height: 40px; text-align: center">
            <el-radio-group v-model="searchModes">
              <el-radio label="0" style="line-height: 40px">OEE</el-radio>
              <el-radio label="1" style="line-height: 40px">MTBA</el-radio>
              <!--              <el-radio label="2" style="line-height: 40px">MTBF</el-radio>-->
            </el-radio-group>
          </template>
        </div>
      </el-col>
      <el-col :span="5" style="width: 110px">
        <div class="grid-content">
          <!--          <el-button type="primary" style="margin: 0  20px" v-on:click="getEqpDataInfo">{{$t('btn_strip_original_query')}}</el-button>-->
          <vxe-button
            status="success"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="getEqpDataInfo"
            >{{ $t("btn_strip_dieTrace_query") }}</vxe-button
          >
        </div>
      </el-col>
      <el-col :span="5" style="width: 110px">
        <div class="grid-content">
          <!--          <el-button type="primary" style="margin: 0  20px" v-on:click="exportEqpDataInfo">{{$t('tb_menu_dataexport')}}</el-button>-->
          <vxe-button
            status="warning"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="exportEqpDataInfo"
            >{{ $t("tb_menu_dataexport") }}
          </vxe-button>
        </div>
      </el-col>
    </el-row>
    <el-row>
      <el-container class="oee-cont-chart">
        <el-header>{{ title }}</el-header>
        <el-main>
          <v-echart
            class="v-echart"
            :autoresize="true"
            :options="report"
            theme="light"
            style="height: 300px"
          />

          <vxe-table
            border
            stripe
            resizable
            keep-source
            ref="xTable"
            size="mini"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="tableData"
          >
            <!--            <vxe-table-column align="center" minWidth="70" field="STATE" title="STATE"></vxe-table-column>-->
            <!--            <vxe-table-column v-for="item in run_header" align="center" minWidth="70" :field="item" :title="item"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="09:30" title="09:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="10:30" title="10:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="11:30" title="11:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="12:30" title="12:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="13:30" title="13:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="14:30" title="14:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="15:30" title="15:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="16:30" title="16:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="17:30" title="17:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="18:30" title="18:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="19:30" title="19:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="20:30" title="20:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="21:30" title="21:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="22:30" title="22:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="23:30" title="23:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="00:30" title="00:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="01:30" title="01:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="02:30" title="02:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="03:30" title="03:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="04:30" title="04:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="05:30" title="05:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="06:30" title="06:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="07:30" title="07:30"></vxe-table-column>-->
            <!--            <vxe-table-column align="center" minWidth="60" field="08:30" title="08:30"></vxe-table-column>-->
            <vxe-table-column
              align="center"
              v-for="(item, pos) in run_header"
              v-bind:minWidth="pos == 0 ? '70px' : '60px'"
              :field="item"
              :title="item"
              :key="item"
            ></vxe-table-column>
          </vxe-table>

          <vxe-table
            ref="myTable"
            style="display: none"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="export_table"
          >
            <vxe-table-column
              align="center"
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="MODEL_ID"
              :title="$t('tb_addeqp_modelid')"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EQP_TYPE"
              :title="$t('tb_eqp_type_kind')"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="MES_STATE"
              :title="$t('tb_strip_sum_mesState')"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="TOTAL_TIME"
              :title="$t('tb_menu_Totaltimes')"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="SUM_DATE"
              :title="$t('tb_menu_date')"
              :minWidth="200"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="SUM_HOUR"
              :title="$t('tb_menu_Hours')"
              :minWidth="200"
            ></vxe-table-column>
          </vxe-table>
        </el-main>
      </el-container>
    </el-row>
  </div>
</template>
  
  <script>
  import fac from '@/component/select/facID/index';
export default {
  name: "EptGLRByHourReport",
  components:{fac},
  data() {
    return {
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      showHeader: false,
      title: this.$t("tb_menu_productioneqp"),
      facId: this.GLOBAL.EptAlarmReport_FAC_ID, //'',
      allArea: [],
      allDate: [],
      allEqpType: [],
      allModelId: [],
      allEqpId: [],
      allSearchType: ["Day", "Week", "Month"],
      allSearchMode: ["GLR", "MTBA", "MTBF"],
      searchType: "Day",
      searchModes: "0",
      eqpType: this.GLOBAL.EptAlarmReport_EQP_TYPE, // '',
      modelId: "",
      eqpId: "",
      Start_Time: "",
      End_Time: "",
      icon: "",
      tableData: [],
      export_table: [],
      run_header: [
        "STATE",
        "09:00",
        "10:00",
        "11:00",
        "12:00",
        "13:00",
        "14:00",
        "15:00",
        "16:00",
        "17:00",
        "18:00",
        "19:00",
        "20:00",
        "21:00",
        "22:00",
        "23:00",
        "00:00",
        "01:00",
        "02:00",
        "03:00",
        "04:00",
        "05:00",
        "06:00",
        "07:00",
        "08:00",
      ],
      // run_header: ["STATE", "09:30", "10:30", "11:30", "12:30", "13:30", "14:30", "15:30", "16:30", "17:30",
      //   "18:30", "19:30", "20:30", "21:30", "22:30", "23:30", "01:30", "02:30", "03:30", "094:30", "05:30", "06:30", "07:30", "08:30"],
      report: {
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: ["#4D3B62", "#f97009", "#512C96", "#FF0000"],
        // backgroundColor: '',
        legend: {
          data: ["PROD", "GOAL", "MTBA", "MTBF"],
          show: true,
          selected: { MTBA: true, MTBF: true },
        },
        grid: {
          left: "0%",
          right: "0%",
          bottom: "3%",
          containLabel: true,
        },
        xAxis: [
          {
            type: "category",
            data: [],
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
          },
        ],
        yAxis: [
          {
            type: "value",
            max: 100,
            min: 0,
            minInterVal: 20,
            name: "%",
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
          },
          {
            type: "value",
            scale: true,
            name: "",
            // max: 10,
            min: 0,
            splitLine: {
              show: false,
            },
          },
        ],
        series: [
          {
            name: "PROD",
            type: "line",
            stack: "PROD",
            xAxisIndex: 0,
            yAxisIndex: 0,
            label: {
              show: true,
              position: "top",
            },
            data: [],
          },
          {
            name: "GOAL",
            type: "line",
            stack: "GOAL",
            xAxisIndex: 0,
            yAxisIndex: 0,
            label: {
              show: true,
              position: "top",
            },
            data: [],
          },
          {
            name: "MTBA",
            type: "line",
            stack: "MTBA",
            xAxisIndex: 0,
            yAxisIndex: 1,
            label: {
              show: true,
              position: "top",
            },
            data: [],
          },
          {
            name: "MTBF",
            type: "line",
            stack: "MTBF",
            xAxisIndex: 0,
            yAxisIndex: 1,
            label: {
              show: true,
              position: "top",
            },
            data: [],
          },
        ],
      },
      self_vxeBtn: {
        height: "33px",
      },
      pickerOptions: {
        disabledDate(time) {
          return time.getTime() > Date.now();
        },
      },
      beginTime: this.GLOBAL.EptEqpOeeReport_STRAT_TIME, // new Date(),
      endTime: new Date(),
      date_range: "",
      runDate: {
        CHART: {
          DATE_TYPE: "",
          INFO: [],
        },
        TABLE: [],
      },
    };
  },
  created() {
    this.initComboEqpType();
  },
  computed: {},
  methods: {
    initComboEqpType() {
      this.$api.eqpManagement.getAllEqpType().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
      });
    },
    initComboEqpModel() {
      let eqpType = this.eqpType;
      let facId = this.facId;
      this.$api.Common.getEqpModelByTypeByFacId(facId, eqpType).then((res) => {
        this.eqpModelList = res.data;
        this.modelId = "";
      });
    },
    initComboEqpId(modelId) {
      let facId = this.facId ?? "";
      let eqpType = this.eqpType ?? "";
      this.$api.Common.getEqpId(facId, eqpType, modelId).then((res) => {
        this.eqpList = res.data.map((item) => {
          return { id: item, value: item, label: item };
        });
      });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
    },
    getEqpDataInfo() {
      if (this.eqpType == "") {
        this.$message({
          message: this.$t("tb_menu_pe_eqptype1"),
          type: "warning",
        });
        return;
      }
      return new Promise((resolve) => {
        this.report.series[0].data = [];
        this.report.series[1].data = [];
        this.report.series[2].data = [];
        this.report.series[3].data = [];
        this.report.legend.data = [];
        this.runDate = {};
        this.tableData = [];
        if (this.searchModes.indexOf("0") != -1) {
          this.report.legend.data.push("PROD");
          this.report.legend.data.push("GOAL");
        }
        if (this.searchModes.indexOf("1") != -1) {
          this.report.legend.data.push("MTBA");
        }

        if (this.eqpType != "WireBond") {
          if (this.searchModes.indexOf("2") != -1) {
            this.report.legend.data.push("MTBF");
          }
        }
        if (this.searchModes.indexOf("0") != -1) {
          // this.$ept.Report.GetEqpOeeInfo(this.facId, this.eqpType, this.modelId, this.chart_value.dataType, this.endTime.Format('yyyy-MM-dd')).then(res => {
          //
          //   this.runDate = res.data;
          //   this.updateRunByDay();
          //   this.updateRunTable();
          // })
          this.$ept.Report.GetEqpRunTimePercentageInfo(
            this.facId,
            this.eqpType,
            this.modelId,
            this.eqpId,
            this.beginTime.Format("yyyy-MM-dd"),
            this.searchType
          ).then((res) => {
            if(JSON.stringify(res.data)=="{}")
            {
              this.$show.not_find_data();
              return;
            }
            this.runDate = res.data;
            this.updateRunByDay();
            this.updateRunTable();
          });
        }
        if (
          this.searchModes.indexOf("1") != -1 ||
          this.searchModes.indexOf("2") != -1
        ) {
          this.$ept.Report.GetEqpRunTimePercentageInfo(
            this.facId,
            this.eqpType,
            this.modelId,
            this.eqpId,
            this.beginTime.Format("yyyy-MM-dd"),
            this.searchType
          ).then((res) => {
            this.runDate = res.data;
            this.updateRunByDay();
            this.updateRunTable();
            if (this.searchModes.indexOf("1") != -1) {
              this.report.legend.selected.MTBA = true;
            } else {
              this.report.legend.selected.MTBA = false;
            }
            if (this.searchModes.indexOf("2") != -1) {
              this.report.legend.selected.MTBF = true;
            } else {
              this.report.legend.selected.MTBF = false;
            }
          });
        }
      });
    },
    exportEqpDataInfo() {
      if (this.eqpType === "") {
        this.$message({
          message: this.$t("tb_menu_pe_eqptype1"),
          type: "warning",
        });
        return;
      }
      this.$confirm(this.$t("tb_menu_pe_excelfile"), this.$t("notice"), {
        confirmButtonText: this.$t("login_button_confirm"),
        cancelButtonText: this.$t("btn_cancel"),
        type: "warning",
      })
        .then(() => {
          this.$refs.xTable.exportData({
            type: "csv",
            data: this.tableData,
          });
          // let mesState = 'PROD';
          // let day = 0;
          // let day1 = 0
          // let end = new Date();
          // let start = this.beginTime;
          // if (this.searchModes == "0") {
          //   mesState = 'PROD';
          // } else if (this.searchModes == "1") {
          //   mesState = 'MTBAALARM';
          // } else if (this.searchModes == "2") {
          //   mesState = 'MTBFALARM';
          // }
          // if (this.searchType == 'Week') {
          //   console.log("search type" + this.searchType);
          //   start = this.beginTime
          //   day = start.getDay() - 1
          //   start.setTime(start.getTime() - 3600 * 1000 * 24 * day)//本周周一
          //   console.log("start time " + start)
          //   end.setTime(start.getTime() + 3600 * 1000 * 24 * 6)  //本周周日
          //   console.log("end time " + end);
          //   this.$ept.Report.getUtilizationData(this.facId, this.eqpType, this.modelId, this.eqpId, mesState, start.Format('yyyy-MM-dd'), end.Format('yyyy-MM-dd')).then(res => {
          //     this.$refs.myTable.setCurrentRow(res.data[0])
          //     this.$refs.myTable.exportData({
          //       type: 'csv',
          //       data: res.data
          //     });
          //   })
          // } else if (this.searchType == 'Month') {
          //   start = this.beginTime
          //   end = this.beginTime
          //   start.setDate(1)
          //   let month = parseInt(start.getMonth() + 1);
          //   let day = start.getDate()
          //   if (month < 10) month = '0' + month
          //   if (day < 10) day = '0' + day
          //   start = start.getFullYear() + '-' + month + '-' + day
          //   console.log("月初：" + start)
          //
          //   let month1 = end.getMonth() + 1
          //   month1 = month1 < 10 ? '0' + month1 : month1
          //   let day1 = new Date(end.getFullYear(), month1, 0)
          //   end = end.getFullYear() + '-' + month1 + '-' + day1.getDate()
          //   console.log("月末：" + end)
          //
          //   this.$ept.Report.getUtilizationData(this.facId, this.eqpType, this.modelId, this.eqpId, mesState, start, end).then(res => {
          //     this.$refs.myTable.setCurrentRow(res.data[0])
          //     this.$refs.myTable.exportData({
          //       type: 'csv',
          //       data: res.data
          //     });
          //   })
          // } else if (this.searchType == 'Day') {
          //   console.log("search type" + this.searchType);
          //   this.$ept.Report.getUtilizationData(this.facId, this.eqpType, this.modelId, this.eqpId, mesState, this.beginTime.Format('yyyy-MM-dd'), this.endTime.Format('yyyy-MM-dd')).then(res => {
          //     this.$refs.myTable.setCurrentRow(res.data[0])
          //     this.$refs.myTable.exportData({
          //       type: 'csv',
          //       data: res.data
          //     });
          //   })
          // }
        })
        .catch(() => {});
    },
    cmbEqpType_RowSelected(key1, key2) {},
    cmbModelId_RowSelected(key1, key2) {},
    updateRunByDay() {
      this.report.xAxis[0].data = [];
      for (
        let i = 0;
        this.runDate.CHART.length > 0 && i < this.runDate.CHART[0].INFO.length;
        i++
      ) {
        this.report.xAxis[0].data.push(this.runDate.CHART[0].INFO[i].DATE_TIME);
      }
      for (let i = 0; i < this.runDate.CHART.length; i++) {
        const state = this.runDate.CHART[i].DATE_TYPE;
        const info = this.runDate.CHART[i].INFO; //时间
        for (let z = 0; z < this.runDate.CHART[i].INFO.length; z++) {
          if (this.searchModes.indexOf("0") != -1) {
            if (state === "PROD") {
              this.report.series[0].data.push(info[z].BASE_DATA);
            } else if (state === "GOAL") {
              this.report.series[1].data.push(info[z].BASE_DATA);
            }
          } else if (this.searchModes.indexOf("1") != -1) {
            if (state === "MTBA") {
              this.report.series[2].data.push(info[z].BASE_DATA);
            }
          } else if (this.searchModes.indexOf("2") != -1) {
            if (state === "MTBF") {
              this.report.series[3].data.push(info[z].BASE_DATA);
            }
          }
        }
      }
    },
    updateRunTable() {
      this.run_header = [];
      this.run_header.push("STATE");
      this.run_header = this.run_header.concat(this.report.xAxis[0].data);
      this.tableData = this.tableData.concat(this.runDate.TABLE);
    },
    getEqpType() {
        this.$ept.Common.getEqpType().then((res) => {
          this.allEqpType = res.data;
          this.eqpType = "";
          this.modelId = "";
          this.eqpId = "";
        });
    },
    getEqpModelByType() {
        this.$ept.Common.getEqpModelByType(this.eqpType).then((res) => {
          this.allModelId = res.data;
          this.modelId = "";
          this.eqpId = "";
        });
    },
    getEqpIdByModel() {
        this.$ept.Common.getEqpIdByModel(this.modelId).then((res) => {
          this.allEqpId = res.data;
          this.eqpId = "";
        });
    },
  },
  mounted() {
    this.getEqpType();
    // this.getEqpDataInfo();
  },

  watch: {
    eqpType: {
      handler(newVal, oldVal) {
        this.initComboEqpModel({ value: newVal, $event: MouseEvent });
        this.initComboEqpId(this.modelId);
      },
    },
    modelId: {
      handler(newVal, oldVal) {
        this.initModelWithRelated({ value: newVal, $event: MouseEvent });
      },
    },
    facId: {
      handler(newVal, oldVal) {
        this.initComboEqpModel();
      },
    },
  },
};
</script>
  
  <style lang="scss" scoped>
.dashboard {
  &-container {
    min-width: 1080px;
    /*border:2px solid #000;*/
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }
}

.oee-cont-chart {
  margin-top: 10px;
}

.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  line-height: 60px;
  font-size: 30px;
  block-size: auto;
}

.el-main {
  background-color: #e9eef3;
  color: #333;
  text-align: center;
  line-height: 160px;
  padding: 0;
}

.el-row .el-col {
  margin-top: 10px;
  max-width: 268px;
}

.basic {
  min-width: 500px;
}

.el-select {
  width: 150px;
}

.el-select .el-input {
  .el-input {
    min-width: 150px;

    .el-input__inner {
      min-width: 130px;
    }
  }
}

.el-link {
  width: 75px;
}

.echarts {
  width: 100% !important;
}
</style>
  