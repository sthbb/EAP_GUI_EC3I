<!-- 产出报表分析 -->
<template>
  <el-container
    style="height: 100%; background-color: #f0f0f0; display: flex; padding: 0"
  >
    <el-header
      style="
        height: 90px;
        background-color: #f0f0f0;
        float: left;
        padding: 0;
        text-align: left;
        line-height: normal;
      "
    >
      <vxe-form>
        <el-row style="height: 40px">
          <vxe-form-item :title="$t('tb_menu_Statisticstype')">
            <el-select
              size="small"
              v-model="TypeList.reportType"
              clearable
              :placeholder="$t('please_choose')"
            >
              <el-option
                v-for="(item, index) in reportTypeList"
                :key="index"
                :value="item.value"
                :label="item.label"
              >
              </el-option>
            </el-select>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_strip_modifyRecords_eqpType')"
            field="EQP_TYPE"
          >
            <template v-slot>
              <eqp-type
                v-model="TypeList.eqpType"
                :placeholder="$t('tg_placeholder')"
                clearable
              ></eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_menu_Shift')">
            <el-select
              size="small"
              v-model="TypeList.shiftType"
              clearable
              :placeholder="$t('please_choose')"
              style="width: 100px"
              :disabled="isShowShift"
            >
              <el-option
                v-for="(item, index) in shiftTypeList"
                :key="index"
                :value="item.value"
                :label="item.label"
              >
              </el-option>
            </el-select>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_menu_startandendtime')">
            <el-date-picker
              v-model="datevalue"
              type="datetimerange"
              style="width: 350px"
              range-separator="To"
              :start-placeholder="$t('frm_item_strip_original_startTime')"
              :end-placeholder="$t('frm_item_strip_original_endTime')"
              size="small"
              format="yyyy-MM-dd"
            >
            </el-date-picker>
          </vxe-form-item>
        </el-row>
        <el-row style="height: 50px">
        <vxe-form-item :title="$t('tb_menu_Datetype')">
          <el-radio-group
            v-model="cycle"
            @change="elDataTypeChange"
            style="margin: 0px 10px 0px 10px"
          >
            <el-radio :label="1" size="mini">{{ $t("tb_menu_day") }}</el-radio>
            <el-radio :label="2" size="mini">{{ $t("tb_menu_week") }}</el-radio>
            <el-radio :label="3" size="mini">{{
              $t("tb_menu_month")
            }}</el-radio>
            <el-radio :label="4" size="mini"> {{ $t("tb_year") }}</el-radio>
          </el-radio-group></vxe-form-item
        >

          <vxe-form-item>
            <vxe-button
              status="success"
              size="small"
              :style="self_vxeBtn"
              style="margin: 10px"
              @click="getOutData"
              >{{ $t("btn_strip_uploadFailHist_query") }}</vxe-button
            >
            <vxe-button
              status="warning"
              size="small"
              :style="self_vxeBtn"
              style="margin: 10px"
              @click="exportData"
              >{{ $t("tb_menu_dataexport") }}
            </vxe-button>
          </vxe-form-item>
        </el-row>
      </vxe-form>
    </el-header>
    <el-main style="padding: 5">
      <el-container style="height: 100%">
        <el-header
          style="
            height: 50px;
            font-size: 30px;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 0;
          "
          >{{ $t("tb_menu_Outputdiagram") }}</el-header
        >
        <el-main style="padding: 0">
          <el-container style="background-color: #f0f0f0; height: 100%">
            <el-header
              style="height: 250px; background-color: #f0f0f0; padding: 0"
            >
              <v-echart
                class="v-chart"
                style="
                  width: 100% !important;
                  height: 300px;
                  margin: -30px 0 -20px -30px;
                "
                :autoresize="true"
                :options="outchartdata"
              ></v-echart
            ></el-header>
            <el-main
              style="height: 100%; background-color: #f0f0f0; padding: 0"
            >
              <vxe-table
                border
                stripe
                resizable
                keep-source
                height="100%"
                ref="xTable"
                :toolbar="{
                  id: 'toolbarMenu',
                  refresh: true,
                  export: true,
                  zoom: true,
                }"
                :data="out_table"
              >
                <vxe-table-column
                  align="center"
                  v-for="(item, pos) in out_header"
                  :minWidth="pos == 0 ? '100px' : '80px'"
                  :field="item.value"
                  :title="item.i18n"
                  :key="pos"
                ></vxe-table-column> </vxe-table
            ></el-main>
            <el-footer
              style="background-color: #f0f0f0; padding: 0; height: 50px"
            >
              <vxe-pager
                style="height: 40px"
                :current-page="tablePage.Page"
                :page-size="tablePage.Size"
                :total="tablePage.totalResult"
                @page-change="handlePageChange"
                :layouts="[
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'FullJump',
                  'Sizes',
                  'Total',
                ]"
              >
              </vxe-pager
            ></el-footer>
          </el-container>
        </el-main>
      </el-container>
    </el-main>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
export default {
  components: {
    eqpType,
  },
  data() {
    return {
      self_vxeBtn: {
        height: "30px",
      },
      TypeList: {
        reportType: this.GLOBAL.EptOutPutReport_REPORT_TYPE, //'',
        eqpType: this.GLOBAL.EptAlarmReport_EQP_TYPE, // '',
        dateType: "",
        outdateType: "",
        shiftType: "",
      },
      reportTypeList: [
        { label: this.$t("tb_menu_Regionaloutput"), value: "output" },
        { label: this.$t("bd_shipment"), value: "outcount" },
      ],
      eqpTypeList: [
        { label: "BackGrind", value: "BackGrind" },
        { label: "WaferSaw", value: "WaferSaw" },
        { label: "DieBond", value: "DieBond" },
        { label: "WireBond", value: "WireBond" },
      ],
      dateTypeList: [
        { label: this.$t("bd_yearship"), value: "year" },
        { label: this.$t("bd_monthship"), value: "month" },
        { label: this.$t("tb_menu_Weeklyshipment"), value: "week" },
        { label: this.$t("bd_daliyout"), value: "day" },
      ],
      outdateTypeList: [
        { label: this.$t("tb_menu_Annualoutput"), value: "year" },
        { label: this.$t("tb_menu_Monthlyoutput"), value: "month" },
        { label: this.$t("tb_menu_Weeklyshipment"), value: "week" },
        { label: this.$t("tb_menu_Dailyoutput"), value: "day" },
      ],
      shiftTypeList: [
        {
          label: this.$t("tb_menu_dayshift"),
          value: this.$t("tb_menu_dayshift"),
        },
        {
          label: this.$t("tb_menu_nightshift"),
          value: this.$t("tb_menu_nightshift"),
        },
      ],
      isShowType: false,
      isShowDate: false,
      isShowOutDate: false,
      isShowShift: false,
      outdata: "",
      cycle: 1,
      elDateType: "day",

      datevalue: [this.GLOBAL.EptEqpAlarmReport_START_TIME, new Date()], //'',

      out_table: [],
      out_header: [],
      exportDatas: [],
      out_x: [],
      out_y: [],

      //echart产出图表
      outchartdata: {
        color: ["#FF0000"],
        grid: {
          right: 0,
          x: 100,
        },
        xAxis: {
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
        yAxis: {
          type: "value",
          axisLabel: {
            formatter: "{value}KK",
          },
          splitLine: {
            show: true,
            lineStyle: {
              color: "#B3C0D1",
              width: 1,
              type: "dashed",
            },
          },
        },
        series: [
          {
            data: [],
            type: "bar",
            barGap: "-100%",
            barCategoryGap: "40%",
            smooth: true,
            label: {
              show: true,
              position: "top",
            },
            animation: false,
            backgroundStyle: {
              color: "rgba(220, 220, 220, 0.8)",
            },
          },
        ],
      },
      tablePage: {
        //分页器
        Page: 1,
        Size: 10,
        totalResult: 0,
      },
    };
  },
  created() {
    //this.daterange = [0,0]
  },
  watch: {
    "TypeList.reportType": {
      handler(newVal, oldVal) {
        if (newVal == "output") {
          this.isShowType = false;
          this.isShowDate = true;
          this.isShowOutDate = false;
          this.isShowShift = false;
        } else {
          this.isShowType = true;
          this.isShowDate = false;
          this.isShowOutDate = true;
          this.isShowShift = true;
        }
      },
    },

    datevalue: {
      handler(newVal, oldVal) {
        console.log(newVal[0].Format("yyyy-MM-dd 00：00：00"));
      },
    },
  },
  methods: {
    elDataTypeChange() {
      switch (this.cycle) {
        case 4:
          this.elDateType = "year";
          break;
        case 3:
          this.elDateType = "month";
          break;
        case 2:
          this.elDateType = "week";
          break;
        case 1:
          this.elDateType = "day";
          break;
      }
    },

    getOutData() {
      if (this.TypeList.reportType == "") {
        this.showTip(this.$t("tb_menu_Pleaseselectthestatisticstype"));
        return;
      }

      if (this.datevalue == "") {
        this.showTip(this.$t("tb_menu_Please selectastartandenddate"));
        return;
      }

      let type = this.TypeList.reportType;
      let cycle = this.elDateType;
      let eqptype = this.TypeList.eqpType;
      let shift = this.TypeList.shiftType;
      let starttime = this.datevalue[0].Format("yyyy-MM-dd 00:00:00");
      let endtime = this.datevalue[1].Format("yyyy-MM-dd 00:00:00");

      this.out_x = [];
      this.out_y = [];
      let currentPage = this.tablePage.Page;
      let pageSize = this.tablePage.Size;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      if (type == "output") {
        if (this.TypeList.eqpType == "") {
          this.showTip(this.$t("please_choose_recipe_upload_eqpType"));
          return;
        }
        this.$api.Mes.GetOutPutData(
          cycle,
          eqptype,
          shift,
          starttime,
          endtime
        ).then((res) => {
          if (res.data.length === 0) {
            this.$show.not_find_data();
          }
          this.exportDatas = res.data;
          this.out_table = res.data.slice(pageStart, pageEnd);
          this.tablePage.totalResult = res.data.length;
          this.out_header = [
            {
              value: "STEP",
              i18n: this.$t("frm_item_strip_modifyRecords_currPass"),
            },
            { value: "EQP_TYPE", i18n: this.$t("tb_eqp_type_kind") },
            { value: "DATES", i18n: this.$t("tb_time_period") },
            { value: "SHIFT", i18n: this.$t("tb_menu_Shift") },
            { value: "QTY", i18n: this.$t("tb_menu_Qty") },
          ];
          for (var i = 0; i < res.data.length; i++) {
            this.out_y.push((res.data[i]["QTY"] / 1000000).toFixed(2));
            this.out_x.push(res.data[i]["DATES"] + res.data[i]["SHIFT"]);
          }
          this.out_x = this.out_x.reverse().slice(0, 7).reverse();
          this.out_y = this.out_y.reverse().slice(0, 7).reverse();
          this.outchartdata.xAxis["data"] = this.out_x;
          this.outchartdata.series.forEach((item) => {
            item.data = this.out_y;
          });
        });
      }

      if (type == "outcount") {
        this.$api.Mes.GetOutSumData(cycle, starttime, endtime).then((res) => {
          if (res.data.length === 0) {
            this.$show.not_find_data();
          }
          this.exportDatas = res.data;
          this.out_table = res.data.slice(pageStart, pageEnd);
          this.tablePage.totalResult = res.data.length;
          this.out_header = [
            { value: "QTY", i18n: this.$t("tb_menu_Qty") },
            { value: "DATES", i18n: this.$t("tb_time_period") },
          ];
          for (var i = 0; i < res.data.length; i++) {
            this.out_y.push((res.data[i]["QTY"] / 1000000).toFixed(2));
            this.out_x.push(res.data[i]["DATES"]);
          }
          this.out_x = this.out_x.reverse().slice(0, 7).reverse();
          this.out_y = this.out_y.reverse().slice(0, 7).reverse();
          this.outchartdata.xAxis["data"] = this.out_x;
          this.outchartdata.series.forEach((item) => {
            item.data = this.out_y;
          });
        });
      }
    },
    exportData() {
      if (this.exportDatas === []) {
        this.$show.openWarning(this.$t("tb_no_data_not_export"));
        return;
      }
      this.$refs.xTable.exportData({
        type: "csv",
        data: this.exportDatas,
      });
    },
    showTip(msg) {
      this.$message({
        message: msg,
        type: "warning",
      });
    },
    //处理分页
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.Page = currentPage;
      this.tablePage.Size = pageSize;
      this.getOutData();
    },
  },
};
</script>

<style lang="scss" scoped>
.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  block-size: auto;
  font-size: 30px;
}
.el-main {
  padding: 5px;
}
</style>