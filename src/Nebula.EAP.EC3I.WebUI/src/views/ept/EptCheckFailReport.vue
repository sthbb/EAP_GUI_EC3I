<template>
  <!-- 异常卡控报表 -->
  <div class="CheckFail-container">
    <div>
      <vxe-form ref="searchForm" :data="searchForm">
        <vxe-form-item :title="$t('tb_eqplv_facid')" field="FAC_ID">
          <template v-slot>
            <fac v-model="searchForm.facId" :placeholder="$t('tg_placeholder')">
            </fac>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('frm_item_strip_modifyRecords_eqpType')"
          field="EQP_TYPE"
        >
          <template v-slot>
            <eqp-type
              v-model="searchForm.eqpType"
              :placeholder="$t('tg_placeholder')"
              clearable
              @change="initComboEqpModel"
            ></eqp-type>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tg_eqp_model')" field="MODEL_ID">
          <template v-slot>
            <eqp-model
              ref="eqpModel"
              v-model="searchForm.modelId"
              :placeholder="$t('tg_placeholder')"
              clearable
            ></eqp-model>
          </template>
        </vxe-form-item>

        <vxe-form-item :title="$t('frm_item_strip_modifyRecords_dateRange')">
          <el-date-picker
            v-model="date_range"
            size="small"
            type="daterange"
            :picker-options="pickerOptions"
            :range-separator="$t('tg_till')"
            :start-placeholder="$t('tb_menu_startdate')"
            :end-placeholder="$t('tb_menu_enddate')"
            align="right"
          >
          </el-date-picker>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button
            status="success"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            v-on:click="CheckReportSearch()"
            >{{ $t("btn_strip_original_query") }}
          </vxe-button>
          <vxe-button
            status="warning"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="exportData"
            >{{ $t("tb_menu_dataexport") }}
          </vxe-button>
        </vxe-form-item>
      </vxe-form>
    </div>
    <el-container>
      <el-main style="padding: 0; height: 100%">
        <v-echart
          class="v-echart"
          :autoresize="true"
          :options="report"
          id="main"
          style="height: 250px"
        />
        <vxe-table
          border
          stripe
          resizable
          auto-resize
          sync-resize
          keep-source
          ref="xTable"
          size="mini"
          :toolbar="{
            id: 'toolbarMenu',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :data="ERROR_TABLE"
        >
          <vxe-table-column
            align="center"
            v-bind:field="item"
            v-bind:title="item"
            :key="item"
            v-for="item in NAMEABNORMALNAMEXAXIS"
            :minWidth="200"
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>
    <el-container>
      <el-main style="padding: 0; height: 100%">
        <v-echart
          class="v-echart"
          :autoresize="true"
          :options="report1"
          id="mai1"
          style="height: 250px"
        />
        <vxe-table
          border
          resizable
          tree-config
          keep-source
          ref="xGrid"
          :toolbar="{
            id: 'toolbar_demo_1',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :data="TYPE_TABLE"
        >
          <vxe-table-column
            align="center"
            :key="item"
            v-bind:field="item"
            v-bind:title="item"
            v-for="item in CHECKFAILTYPEXAXIS"
            :min-width="100"
          ></vxe-table-column>
        </vxe-table>
      </el-main>
    </el-container>
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table
        ref="GTable"
        style="display: none"
        :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }"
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
          field="ABNORMAL_DESC"
          :title="$t('tb_menu_alarmpara1')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="ABNORMAL_MSG"
          :title="$t('tb_alarm_text')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="ABNORMAL_ID"
          :title="$t('tb_alarm_id')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="LOT_ID"
          title="LOT_ID"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EVENT_TIME"
          :title="$t('tb_event_time')"
          :minWidth="200"
        ></vxe-table-column> </vxe-table
      ><!--用于导出数据用，不参与页面显示-->
    </el-col>
    <!--ConfigUpdate-->
    <el-row style="margin-bottom: 30px" :gutter="20"> </el-row>
  </div>
</template>

<script>
import fac from "@/component/select/facID/index";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
export default {
  name: "EptCheckFailReport",
  components: {
    fac,
    eqpType,
    eqpModel,
  },
  data() {
    return {
      searchForm: {
        facId: "",
        eqpType: "",
        modelId: "",
      },
      allFacId: [],
      allEqpType: [],
      allModelId: [],
      NAMEABNORMALNAMEXAXIS: [],
      NAMEABNORMALIDYAXIS: [],
      CHECKFAILTYPEXAXIS: [],
      CHECKFAILTYPEYAXIS: [],
      ERROR_TABLE: [],
      TYPE_TABLE: [],
      report: {
        color: ["#FF0000"],
        // backgroundColor: '#E2F6FF',
        grid: {
          left: "3%",
          right: "1%",
          top: 20,
          bottom: 30,
          // bottom:110
        },
        xAxis: [
          {
            type: "category",
            data: [],
            splitLine: {
              show: true,
              lineStyle: {
                color: "#DDD",
                width: 1,
                type: "dashed",
              },
            },
          },
        ],
        yAxis: [
          {
            type: "value",
            splitLine: {
              show: true,
              lineStyle: {
                color: "#DDD",
                width: 1,
                type: "dashed", //soliddashed
              },
            },
          },
        ],
        series: [
          {
            data: [],
            type: "bar",
            barWidth: 25,
            label: {
              show: true,
              position: "top",
            },
            // itemStyle: {
            //     normal: {
            //         //这里是重点
            //         color: function(params) {
            //             //注意，如果颜色太少的话，后面颜色不会自动循环，最好多定义几个颜色
            //             var colorList = ['#FF0000','#FF9900','#FFFF00','#00FF00','#00FF66','#0000FF','#CC00FF','#996666','#66FFFF','#FF0066','#FFAC14','#32FFC9','#c23531','#2f4554', '#61a0a8', '#d48265', '#91c7ae','#749f83', '#ca8622'];
            //             return colorList[params.dataIndex]
            //         }
            //     }
            // }
          },
        ],
      },
      report1: {
        color: ["#FF0000"],
        // backgroundColor: '#ffffff',
        grid: {
          left: "3%",
          right: "1%",
          top: 20,
          bottom: 30,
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
        series: [
          {
            data: [],
            type: "bar",
            barWidth: 25,
            label: {
              show: true,
              position: "top",
            },
            // itemStyle: {
            //     normal: {
            //         //这里是重点
            //         color: function(params) {
            //             //注意，如果颜色太少的话，后面颜色不会自动循环，最好多定义几个颜色
            //             var colorList = ['#FF0000','#FF9900','#FFFF00','#00FF00','#00FF66','#0000FF','#CC00FF','#996666','#c23531','#2f4554', '#61a0a8', '#d48265', '#91c7ae','#749f83', '#ca8622'];
            //             return colorList[params.dataIndex]
            //         }
            //     }
            // }
          },
        ],
      },
      pickerOptions: {
        shortcuts: [
          {
            text: this.$t("tb_menu_Lastweek"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            },
          },
          {
            text: this.$t("tb_menu_Lastmonth"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            },
          },
          {
            text: this.$t("tb_menu_Lastthreemonths"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            },
          },
        ],
      },
      self_vxeBtn: {
        height: "33px",
      },
      date_range: [this.GLOBAL.EptEqpAlarmReport_START_TIME, new Date()],
    };
  },
  computed: {},
  methods: {
    initComboEqpModel() {
      this.searchForm.modelId = undefined;
      if (this.searchForm.eqpType) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.eqpType);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.modelId = undefined;
    },

    exportData() {
      this.$ept.Report.GetCheckFailNameInfoList(
        this.searchForm.facId,
        this.searchForm.eqpType,
        this.searchForm.modelId,
        this.date_range[0].Format("yyyy-MM-dd"),
        this.date_range[1].Format("yyyy-MM-dd")
      ).then((res) => {
        this.$refs.GTable.setCurrentRow(res.data[0]);
        this.$refs.GTable.exportData({
          type: "csv",
          data: res.data,
        });
      });
      console.log(
        this.$t("tb_log_time"),
        this.date_range[0].Format("yyyy-MM-dd"),
        this.date_range[1].Format("yyyy-MM-dd")
      );
    },
    CheckReportSearch() {
      if (this.date_range.length > 0) {
        this.$api.Ept.GetCheckFailReport(
          this.date_range[0].Format("yyyy-MM-dd"),
          this.date_range[1].Format("yyyy-MM-dd"),
          this.searchForm.facId,
          this.searchForm.eqpType,
          this.searchForm.modelId
        ).then((res) => {
          if (res.data.ids.length === 0) {
            this.$show.not_find_data();
          }
          this.report.xAxis[0].data = res.data.NAMEABNORMALNAMEXAXIS;
          this.report.series[0].data = this.NAMEABNORMALIDYAXIS =
            res.data.NAMEABNORMALIDYAXIS;
          this.NAMEABNORMALNAMEXAXIS = res.data.ids;
          this.ERROR_TABLE = res.data.ERROR_TABLE;
          console.log(this.ERROR_TABLE);
          this.report1.xAxis[0].data = res.data.CHECKFAILTYPEXAXIS;
          this.report1.series[0].data = res.data.CHECKFAILTYPEYAXIS;
          this.CHECKFAILTYPEXAXIS = res.data.CHECKFAILTYPEXAXIS;
          this.TYPE_TABLE = res.data.CHECKFAILDATA;
        });
      }
    },
  },
  created() {},
  mounted() {
    this.CheckReportSearch();
  },
  watch: {},
};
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
    text-align: center;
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
.v-echart {
  height: 160px;
}
.el-radio-group {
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
.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  height: 40px !important;
  line-height: 40px;
}

.el-aside {
  background-color: #d3dce6;
  color: #333;
  text-align: center;
  line-height: 200px;
}

.el-main {
  background-color: #e9eef3;
  color: #333;
  text-align: center;
  line-height: 160px;
}

body > .el-container {
  height: 260px;
  *margin-bottom: 40px;
}

/*.el-container:nth-child(5) .el-aside,*/
/*.el-container:nth-child(6) .el-aside {*/
/*    line-height: 260px;*/
/*}*/

/*.el-container:nth-child(7) .el-aside {*/
/*    line-height: 320px;*/
/*}*/
</style>
