<!--监控主界面-->
<template>
  <div id="user-manage">
    <el-container>
      <el-header style="padding: 5px">
        <vxe-form
          ref="searchForm"
          style="background: transparent"
          :data="searchForm"
          @submit="searchEvent"
        >
          <vxe-form-item span="3" :title="$t('tb_eqplv_facid')" field="FAC_ID">
            <template v-slot>
              <fac
                v-model="searchForm.FAC_ID"
                :placeholder="$t('tg_placeholder')"
              >
              </fac>
            </template>
          </vxe-form-item>
          <vxe-form-item
            span="4"
            :title="$t('tb_eqp_type_kind')"
            field="EQP_TYPE"
          >
            <template v-slot>
              <vxe-select
                v-model="searchForm.EQP_TYPE"
                :placeholder="$t('tg_placeholder')"
                size="mini"
              >
                <vxe-option
                  v-for="(item, index) in eqpTypeList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item
            span="4"
            :title="$t('frm_item_recipe_download_modelId')"
            field="MODEL_ID"
          >
            <template v-slot>
              <vxe-select
                v-model="searchForm.MODEL_ID"
                :placeholder="$t('tg_placeholder')"
                size="mini"
                clearable
              >
                <vxe-option
                  v-for="(item, index) in eqpList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item
            span="4"
            :title="$t('tb_menu_automaticrefresh')"
            field="EQP_TYPE"
          >
            <template v-slot>
              <!-- @change="addTimer" -->
              <vxe-select v-model="searchForm.INTERVAL" size="mini">
                <vxe-option value="" label="">cron</vxe-option>
                <vxe-option value="2" :label="$t('tb_menu_2s')"
                  >cron</vxe-option
                >
                <vxe-option value="5" :label="$t('tb_menu_5s')"
                  >simple</vxe-option
                >
                <vxe-option value="10" :label="$t('tb_menu_10s')"
                  >simple</vxe-option
                >
                <vxe-option value="30" :label="$t('tb_menu_30s')"
                  >simple</vxe-option
                >
                <vxe-option value="60" :label="$t('tb_menu_60s')"
                  >simple</vxe-option
                >
                <vxe-option value="300" :label="$t('tb_menu_300s')"
                  >simple</vxe-option
                >
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item span="4" style="float: left">
            <template v-slot>
              <vxe-button
                type="submit"
                status="primary"
                icon="fa fa-refresh"
                size="mini"
                >{{ $t("tb_menu_datarefresh") }}</vxe-button
              >
              <vxe-button
                status="success"
                size="mini"
                @click="InitWidthAndHeight"
                >{{ $t("a_recover") }}</vxe-button
              >
            </template>
          </vxe-form-item>
          <vxe-form-item style="float: left">
            <template v-slot>
              <vxe-button
                type="text"
                :style="{
                  'background-color': bgColor_Run,
                  width: '15px',
                  height: '15px',
                  'border-radius': '2px',
                }"
              ></vxe-button
              ><span>RUN </span>
              <vxe-button
                type="text"
                :style="{
                  'background-color': bgColor_Idle,
                  width: '15px',
                  height: '15px',
                  'border-radius': '2px',
                }"
              ></vxe-button
              ><span>IDLE </span>
              <vxe-button
                type="text"
                :style="{
                  'background-color': bgColor_Down,
                  width: '15px',
                  height: '15px',
                  'border-radius': '2px',
                }"
              ></vxe-button
              ><span>DOWN </span>
              <vxe-button
                type="text"
                :style="{
                  'background-color': bgColor_Offline,
                  width: '15px',
                  height: '15px',
                  'border-radius': '2px',
                  border: '1px solid #B3C0D1',
                }"
              ></vxe-button
              ><span>OFFLINE </span>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-header>
      <el-container style="height: 90%">
        <el-main>
          <div @wheel="wheelEvent" class="el-main" style="height: 100%">
            <div
              style="
                display: block;
                min-height: 120px !important;
                max-height: 300px !important;
                height: min-content;
              "
              v-for="eqp in eqpDataList"
              :key="eqp.EQP_ID"
              :style="{
                margin: `5px`,
              }"
            >
              <div
                :style="{
                  width: imgWidth + 'px',
                  'background-color': '#409EFF',
                  color: 'white',
                  'font-size': '10px',
                  'overflow-x': 'hidden',
                  'border-radius': '3px 3px 0 0',
                }"
              >
                {{ eqp.EQP_ID }}
              </div>
              <el-popover
                :title="$t('tb_menu_devicedetails')"
                placement="bottom"
                width="250"
                trigger="manual"
                v-model="eqp.visible"
                :style="{}"
              >
                <ul class="ui_css">
                  <li>{{ $t("tb_eqp_name") }}: {{ eqp.EQP_ID }}</li>
                  <li>{{ $t("tb_control_state") }}: {{ eqp.CONTROL_STATE }}</li>
                  <li>{{ $t("tb_menu_recipe1") }}: {{ eqp.RECIPE_ID }}</li>
                  <li>
                    {{ $t("frm_item_strip_edit_lotId") }}: {{ eqp.LOT_ID }}
                  </li>
                  <li>{{ $t("tb_eqp_state") }}: {{ eqp.EQP_STATE }}</li>
                  <li>
                    {{ $t("tb_strip_trace_modelId") }}: {{ eqp.MODEL_ID }}
                  </li>
                  <li>{{ $t("bd_eqpMTBA") }}: {{ eqp.MTBA }}</li>
                  <li>{{ $t("bd_eqpMTBF") }}: {{ eqp.MTBF }}</li>
                  <li>{{ $t("tb_menu_runningtime") }}: {{ eqp.DT }}h</li>
                  <li>{{ $t("mu_epteqpoee") }}: {{ eqp.OEE }}%</li>
                  <li>{{ $t("tb_menu_dt") }}: {{ eqp.DT }}h</li>
                </ul>
                <el-image
                  lazy
                  slot="reference"
                  :style="{
                    width: imgWidth + 'px',
                    height: imgHeight + 'px',
                  }"
                  :class="[
                    selectedEqp != eqp.EQP_ID
                      ? mouseOverEqp != eqp.EQP_ID
                        ? default_css
                        : mouseover_css
                      : selected_css,
                    handOver,
                  ]"
                  :src="eqp.url"
                  fit="contain"
                  @mouseenter="mouseOver(eqp)"
                  @mouseout="mouseOut(eqp)"
                  @click="click(eqp)"
                  @dblclick="doubleClick(eqp)"
                >
                  <div slot="placeholder" class="image-slot">
                    <i class="el-icon-loading"></i>{{ $t("tb_menu_loading") }}
                  </div>
                  <div slot="error" class="image-slot">
                    <i class="el-icon-picture-outline"></i>
                  </div>
                </el-image>
              </el-popover>

              <div
                :style="{
                  width: imgWidth + 'px',
                  height: '40px',
                  'background-color': eqp.ProcessColor,
                  'margin-top': '-7px',
                  'font-size': '10px',
                  'border-radius': '0 0 3px 3px',
                }"
              >
                <el-row>
                  <el-col :span="24" style="overflow-x: hidden; height: 20px">
                    {{ eqp.RECIPE_ID }}</el-col
                  >
                </el-row>
                <el-row>
                  <el-col :span="12" style="overflow-x: hidden">
                    DT:{{ eqp.DT }}h</el-col
                  >
                  <el-col :span="12" style="overflow-x: hidden">
                    {{ eqp.OEE }}%</el-col
                  >
                </el-row>
              </div>
            </div>
          </div>
        </el-main>
        <el-aside width="30%">
          <div style="height: calc(100% - 350px)">
            <div style="border: 1px solid #cccfd4">
              <p>&nbsp;{{ eqpTypeInfo }}</p>
            </div>
            <div
              id="main0"
              style="
                border: 1px solid #cccfd4;
                float: left;
                width: 100%;
                height: calc(100% - 50px);
              "
            ></div>
          </div>

          <vxe-table
            border
            show-overflow
            highlight-hover-row
            highlight-current-row
            resizable
            keep-source
            ref="xTable"
            :auto-resize="true"
            height="350px"
            :data="tableDataList"
            :scroll-y="{ gt: -1 }"
          >
            <vxe-table-column
              field="ALARM_ID"
              :title="$t('tb_alarm_id')"
              width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_TEXT"
              :title="$t('tb_menu_alarmtext')"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_COUNT"
              :title="$t('tb_menu_alarmcount')"
              width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_STATE"
              :title="$t('tb_menu_alarmstate')"
              width="70"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_TIME"
              :title="$t('tb_menu_lastesttime')"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_LEVEL"
              :title="$t('tb_alarm_level')"
              width="80"
            ></vxe-table-column>
          </vxe-table>
        </el-aside>
      </el-container>
    </el-container>
  </div>
</template>
<script>
let echarts = require("echarts/lib/echarts");
require("echarts/lib/chart/pie");
require("echarts/lib/component/title");
import fac from "@/component/select/facID/index";
export default {
  name: "eqpListenView",
  components: {
    fac,
  },
  data() {
    return {
      scale: 1,
      stopListen: false,
      dbClickFlag: false,
      searchForm: {
        EQP_TYPE: "",
        MODEL_ID: "",
        FAC_ID: "CZHY-C",
        INTERVAL: "60",
      },
      timer: null,
      eqpTypeInfo: "",
      pieData: [],
      eqpTypeList: [],
      eqpList: [],
      facList: [],
      selectedEqp: "",
      mouseOverEqp: "",

      IMG_AD8312PLUS: require("@/assets/eqp_images/AD8312PLUS.png"),
      DPF_MIJD20: require("@/assets/eqp_images/DPF_MIJD20.png"),
      SOP8_12R: require("@/assets/eqp_images/SOP8_12R.png"),
      SOT23: require("@/assets/eqp_images/SOT23.png"),
      NT_S450A: require("@/assets/eqp_images/NT_S450A.png"),
      FSTM450_7HS: require("@/assets/eqp_images/NT_S450A.png"),
      SYM_LSSP_2000_0787: require("@/assets/eqp_images/SYM_LSSP_2000_0787.png"),
      SYM_LSSP_2000_0894: require("@/assets/eqp_images/SYM_LSSP_2000_0787.png"),
      NTASM120_3PS: require("@/assets/eqp_images/NTASM120_3PS.png"),
      NTASM180_3PS: require("@/assets/eqp_images/NTASM120_3PS.png"),
      DSI_S_LM5000: require("@/assets/eqp_images/DSI_S_LM5000.png"),
      IMG_EQ: require("@/assets/eqp_images/EQ.png"),
      AD830: require("@/assets/eqp_images/AD830.png"),
      AD832i: require("@/assets/eqp_images/AD832i.png"),
      AD838: require("@/assets/eqp_images/AD838.png"),
      ASM_GOCU: require("@/assets/eqp_images/ASM_GOCU.png"),
      ASM_IHAWK: require("@/assets/eqp_images/ASM_IHAWK.png"),
      CONNX_ELITE: require("@/assets/eqp_images/CONNX_ELITE.png"),
      CONNX_PLUS: require("@/assets/eqp_images/CONNX_PLUS.png"),
      DAD3350: require("@/assets/eqp_images/DAD3350.png"),
      DFD6362: require("@/assets/eqp_images/DFD6362.png"),
      EAGLE_AERO: require("@/assets/eqp_images/EAGLE_AERO.png"),
      EAGLE_XPRESS_GOCU: require("@/assets/eqp_images/EAGLE_XPRESS_GOCU.png"),
      EAGLE_XTREME_GOCU: require("@/assets/eqp_images/EAGLE_XTREME_GOCU.png"),
      EAGLE_XTREME: require("@/assets/eqp_images/EAGLE_XTREME.png"),
      ICONN_LA: require("@/assets/eqp_images/ICONN_LA.png"),
      IHAWK_AERO: require("@/assets/eqp_images/IHAWK_AERO.png"),
      IHAWK_XPRESS_GOCU: require("@/assets/eqp_images/IHAWK_XPRESS_GOCU.png"),
      IHAWK_XTREME_GOCU: require("@/assets/eqp_images/IHAWK_XTREME_GOCU.png"),
      IHAWK_XTREME: require("@/assets/eqp_images/IHAWK_XTREME.png"),
      LASER_1205: require("@/assets/eqp_images/LASER_1205.png"),
      HX2100TRI: require("@/assets/eqp_images/HX2100_TRI.png"),
      HX2100TW: require("@/assets/eqp_images/HX2100_TW.png"),
      HX3100SP2: require("@/assets/eqp_images/HX3100_SP2.png"),
      HX3600A: require("@/assets/eqp_images/HX3600A.png"),
      DS9100: require("@/assets/eqp_images/DS9100.png"),

      eqpDataList: [],
      eqpDataListCopy: [],
      tableDataList: [],
      default_css: "default_css",
      selected_css: "selected_css",
      mouseover_css: "mouseover_css",
      handOver: "handOver",
      imgWidth: 100,
      imgHeight: 80,
      popNum: 0,
      bgColor_Run: "#67C23A",
      bgColor_Idle: "#FFCC00",
      bgColor_Down: "#F56C6C",
      bgColor_Offline: "gray",
      bgColor_Default: "white",
      myChart: null,
    };
  },
  created() {
    this.initComboEqpType();
    this.addTimer();
  },
  mounted() {
    // if (document.addEventListener) {
    //   document.addEventListener("DOMMouseScroll", this.scrollFunc, false);
    // }
    // //滚动滑轮触发scrollFunc方法
    // window.onmousewheel = document.onmousewheel = this.scrollFunc; //IE/Opera/Chrome
    this.initChartEvent();
    setTimeout(() => {
      //this.searchEvent()
    }, 500);
  },

  watch: {
    //添加路由监听， 当离开当前页面时停止监听数据
    $route(to) {
      if (to.path !== "/eqpListenView") {
        this.stopListen = true;
        this.clearTimer();
      } else {
        this.stopListen = false;
        this.addTimer();
      }
    },
    "searchForm.EQP_TYPE": {
      handler(newVal, oldVal) {
        this.initModelWithRelated({ value: newVal, $event: MouseEvent });
        this.searchEvent();
      },
    },
    "searchForm.FAC_ID": {
      handler(newVal, oldVal) {
        this.initModelWithRelated({
          value: this.searchForm.EQP_TYPE,
          $event: MouseEvent,
        });
        this.searchEvent();
      },
    },
    "searchForm.MODEL_ID": {
      handler(newVal, oldVal) {
        this.searchEvent();
      },
    },
    "searchForm.INTERVAL": {
      handler(newVal, oldVal) {
        this.addTimer();
      },
    },
  },

  methods: {
    //滚动事件
    wheelEvent(event) {
      if (this.imgWidth < 100 && event.deltaY < 0) return;
      if (this.imgWidth > 250 && event.deltaY > 0) return;
      this.imgWidth = this.imgWidth + event.deltaY * 0.1;
      this.imgHeight = this.imgHeight + event.deltaY * 0.1;
    },
    //查询设备工站（设备表存在的工站才会显示并且限制厂别）
    initComboEqpType() {
      this.$api.Common.getEqpType().then((res) => {
        this.eqpTypeList = res.data;
        if (this.eqpTypeList && this.eqpTypeList.length > 0) {
          this.searchForm.EQP_TYPE = this.eqpTypeList[0];
          return;
        }
        this.searchForm.EQP_ID = "";
      });
    },
    //查询设备型号（设备表存在的型号才会显示并且限制厂别、工站）
    initComboEqpModel(eqpType) {
      let facId = this.searchForm.FAC_ID;
      this.$api.Common.getEqpModelByTypeByFacId(facId, eqpType).then((res) => {
        this.eqpList = res.data;
        if (this.eqpList && this.eqpList.length > 0) {
          this.searchForm.MODEL_ID = this.eqpList[0];
          return;
        }
        this.eqpList = "";
        this.searchForm.MODEL_ID = "";
      });
    },
    initModelWithRelated(elem) {
      let eqpType = elem.value;
      this.initComboEqpModel(eqpType);
    },
    initPieData() {
      this.pieData = [
        { name: "RUN", value: 0, itemStyle: { color: this.bgColor_Run } },
        { name: "IDLE", value: 0, itemStyle: { color: this.bgColor_Idle } },
        { name: "DOWN", value: 0, itemStyle: { color: this.bgColor_Down } },
        {
          name: "OFFLINE",
          value: 0,
          itemStyle: { color: this.bgColor_Offline },
        },
      ];
      this.drawChart();
    },
    searchEvent() {
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let facId = this.searchForm.FAC_ID ?? "";

      let data = [];
      this.eqpDataList = [];
      this.eqpDataListCopy = [];
      this.initPieData();
      this.drawChart();
      this.$api.eqpListenView
        .getFMBQueryData(eqpType, modelId, facId)
        .then((res) => {
          if (res.data.IsOk === true) {
            this.setEqpData(res.data.list);
            res.data.pieData.forEach((element) => {
              let colors = this.bgColor_Default;
              if (element.label == "RUN") {
                colors = this.bgColor_Run;
              } else if (element.label == "IDLE") {
                colors = this.bgColor_Idle;
              } else if (element.label == "DOWN") {
                colors = this.bgColor_Down;
              } else if (element.label == "OFFLINE") {
                colors = this.bgColor_Offline;
              }
              data.push({
                name: element.label,
                value: element.value,
                itemStyle: { color: colors },
              });
            });
            this.pieData = data;
            this.drawChart();
          } else {
            this.$show.openWarning(res.data.Msg);
          }
        });
      this.searchOEEByModel();
    },
    //-----------------------------------添加
    refurbishData() {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let facId = this.searchForm.FAC_ID ?? "";
      let data = [];
      var g = 0;
      this.$api.eqpListenView
        .getFMBQueryData(eqpType, modelId, facId)
        .then((res) => {
          this.setEqpData(res.data.list);
          for (var i = 0; i < res.data.list; i++) {
            if (res.data.list[i].EQP_ID != this.eqpDataList[i].EQP_ID) {
              g = 1;
              break;
            }
          }
          if (g == 1) {
            this.searchEvent();
          } else {
            res.data.pieData.forEach((element) => {
              let colors = this.bgColor_Default;
              if (element.label == "RUN") {
                colors = this.bgColor_Run;
              } else if (element.label == "IDLE") {
                colors = this.bgColor_Idle;
              } else if (element.label == "DOWN") {
                colors = this.bgColor_Down;
              } else if (element.label == "OFFLINE") {
                colors = this.bgColor_Offline;
              }
              data.push({
                name: element.label,
                value: element.value,
                itemStyle: { color: colors },
              });
            });
            this.pieData = data;
            data = [];
            this.searchOEEByModel();
          }
        });
    },
    //-------------------------------------
    setEqpData(data) {
      this.$utils.toArray(data).forEach((item) => {
        item.visible = false;
        switch (item.MODEL_ID) {
          case "AD8312PLUS":
            item.url = this.IMG_AD8312PLUS;
            break;
          case "AD830":
            item.url = this.AD830;
            break;
          case "AD832i":
            item.url = this.AD832i;
            break;
          case "AD838":
            item.url = this.AD838;
            break;
          case "ASM_GOCU":
            item.url = this.ASM_GOCU;
            break;
          case "ASM_IHAWK":
            item.url = this.ASM_IHAWK;
            break;
          case "CONNX_ELITE":
            item.url = this.CONNX_ELITE;
            break;
          case "CONNX_PLUS":
            item.url = this.CONNX_PLUS;
            break;
          case "DAD3350":
            item.url = this.DAD3350;
            break;
          case "DFD6362":
            item.url = this.DFD6362;
            break;
          case "EAGLE_AERO":
            item.url = this.EAGLE_AERO;
            break;
          case "EAGLE_XPRESS_GOCU":
            item.url = this.EAGLE_XPRESS_GOCU;
            break;
          case "EAGLE_XTREME_GOCU":
            item.url = this.EAGLE_XTREME_GOCU;
            break;
          case "EAGLE_XTREME":
            item.url = this.EAGLE_XTREME;
            break;
          case "ICONN_LA":
            item.url = this.ICONN_LA;
            break;
          case "IHAWK_AERO":
            item.url = this.IHAWK_AERO;
            break;
          case "IHAWK_XPRESS_GOCU":
            item.url = this.IHAWK_XPRESS_GOCU;
            break;
          case "IHAWK_XTREME_GOCU":
            item.url = this.IHAWK_XTREME_GOCU;
            break;
          case "IHAWK_XTREME":
            item.url = this.IHAWK_XTREME;
            break;
          case "LASER_1205":
            item.url = this.LASER_1205;
            break;
          case "DPF_MIJD20":
            item.url = this.DPF_MIJD20;
            break;
          case "SOP8_12R":
            item.url = this.SOP8_12R;
            break;
          case "SOT23":
            item.url = this.SOT23;
            break;
          case "NT_S450A":
            item.url = this.NT_S450A;
            break;
          case "FSTM450_7HS":
            item.url = this.FSTM450_7HS;
            break;
          case "SYM_LSSP_2000_0787":
            item.url = this.SYM_LSSP_2000_0787;
            break;
          case "SYM_LSSP_2000_0894":
            item.url = this.SYM_LSSP_2000_0894;
            break;
          case "NTASM120_3PS":
            item.url = this.NTASM120_3PS;
            break;
          case "NTASM180_3PS":
            item.url = this.NTASM180_3PS;
            break;
          case "DSI_S_LM5000":
            item.url = this.DSI_S_LM5000;
            break;
          case "HX3100SP2":
            item.url = this.HX3100SP2;
            break;
          case "HX2100TW":
            item.url = this.HX2100TW;
            break;
          case "HX2100TRI":
            item.url = this.HX2100TRI;
            break;
          case "HX3600A":
            item.url = this.HX3600A;
            break;
          case "DS9100":
            item.url = this.DS9100;
            break;
          default:
            item.url = this.IMG_EQ;
            break;
        }

        if (item.CONTROL_STATE != "OFFLINE") {
          switch (item.EQP_STATE) {
            case "RUN":
              item.ProcessColor = this.bgColor_Run;
              break;
            case "IDLE":
              item.ProcessColor = this.bgColor_Idle;
              break;
            case "DOWN":
            case "PM":
              item.ProcessColor = this.bgColor_Down;
              break;
            default:
              item.ProcessColor = this.bgColor_Default;
              break;
          }
        } else {
          item.ProcessColor = this.bgColor_Offline;
        }
      });
      this.eqpDataList = data;
      this.eqpDataListCopy = JSON.parse(JSON.stringify(this.eqpDataList));
    },
    scrollFunc(e) {
      if (this.stopListen) {
        return;
      }
      e = e || window.event;
      if (e.wheelDelta) {
        //判断浏览器IE，谷歌滑轮事件
        this.zoomEqpImg(e.wheelDelta); //e.wheelDelta > 0 滑轮向上滚动
      } else if (e.detail) {
        //Firefox滑轮事件
        this.zoomEqpImg(e.detail); //e.detail > 0 滑轮向上滚动
      }
    },
    zoomEqpImg(direction) {
      var rate = 1.01;
      if (direction > 0) {
        //缩小
        rate = 0.99;
      }
      this.imgWidth = this.imgWidth * rate;
      this.imgHeight = this.imgHeight * rate;
    },
    InitWidthAndHeight() {
      this.imgWidth = 100;
      this.imgHeight = 80;
      this.eqpDataList = JSON.parse(JSON.stringify(this.eqpDataListCopy));
    },
    mouseOver(eqp) {
      if (this.$route.path != "/eqpListenView") {
        eqp.visible = false;
        return;
      }
      this.mouseOverEqp = eqp.EQP_ID;
      this.popNum += 1;
      if (this.popNum > 1) {
        //有弹窗未关闭
        this.eqpDataList.forEach(function (element) {
          if (element.visible) {
            element.visible = false;
          }
        });
      }
      eqp.visible = true;
    },
    mouseOut(eqp) {
      eqp.visible = false;
      this.popNum -= 1;
      this.mouseOverEqp = "";
    },
    click(eqp) {
      this.dbClickFlag = false;
      setTimeout(() => {
        if (!this.flag) {
          this.clickEvent(eqp);
        }
      }, 300);
    },

    doubleClick(eqp) {
      this.dbClickFlag = true;
      this.$emit("toPath", "eqpStateHist", {
        eqpType: eqp.EQP_TYPE,
        eqpModel: eqp.MODEL_ID,
        eqpId: eqp.EQP_ID,
      });
    },

    async clickEvent(eqp) {
      this.tableDataList = [];
      if (this.selectedEqp != eqp.EQP_ID) {
        this.selectedEqp = eqp.EQP_ID;
      } else {
        this.selectedEqp = "";
      }
      this.$api.eqpListenView
        .getAlarmInfo(eqp.EQP_ID, eqp.MODEL_ID)
        .then((res) => {
          if (res.data.IsOk === true) {
            this.tableDataList = res.data.list;
          } else {
            this.$show.openWarning(res.data.Msg);
          }
        });
    },
    //--------------------------修改
    async searchOEEByModel() {
      this.$api.eqpListenView
        .searchOEEByModel(
          this.searchForm.FAC_ID,
          this.searchForm.EQP_TYPE,
          this.searchForm.MODEL_ID
        )
        .then((res) => {
          if (res.data.IsOk) {
            this.eqpTypeInfo = res.data.Msg;
            this.drawChart(); //添加
          }
        });
    },
    //-------------------------------
    initChartEvent() {
      this.myChart = echarts.init(document.getElementById("main0"));
      let self = this;
      this.myChart.on("click", function (params) {
        if (params.name == "OFFLINE") {
          self.eqpDataList = self.eqpDataListCopy.filter(
            (item) => item.CONTROL_STATE === params.name
          );
        } else if (params.name == "DOWN") {
          self.eqpDataList = self.eqpDataListCopy.filter(
            (item) =>
              item.CONTROL_STATE !== "OFFLINE" &&
              (item.EQP_STATE === "DOWN" || item.EQP_STATE === "PM")
          );
        } else {
          self.eqpDataList = self.eqpDataListCopy.filter(
            (item) =>
              item.CONTROL_STATE !== "OFFLINE" && item.EQP_STATE === params.name
          );
        }
      });
    },

    // 绘制图表
    drawChart() {
      let data = this.pieData;
      this.myChart.setOption({
        title: {
          text: "",
          left: "center",
          top: "5px",
        },
        tooltip: {
          trigger: "item",
          showContent: true,
        },
        series: [
          {
            type: "pie",
            left: "-25px",
            top: "6px",
            radius: "80%",
            height: "100%",
            width: "120%",
            data: data,
            emphasis: {
              itemStyle: {
                shadowBlur: 10,
                shadowOffsetX: 0,
                shadowColor: "rgba(0, 0, 0, 0.5)",
              },
            },
            label: {
              alignTo: "edge",
              formatter: "{name|{b}}\n{time|{c}}",
              minMargin: 5,
              edgeDistance: 10,
              lineHeight: 10,
              rich: {
                time: {
                  fontSize: 10,
                  color: "#999",
                },
              },
            },
            labelLine: {
              length: 15,
              length2: 80,
              maxSurfaceAngle: 80,
            },
            labelLayout: function (params) {
              const isLeft = params.labelRect.x < myChart.getWidth() / 2;
              const points = params.labelLinePoints;
              // Update the end point.
              points[2][0] = isLeft
                ? params.labelRect.x
                : params.labelRect.x + params.labelRect.width;
              return {
                labelLinePoints: points,
              };
            },
          },
        ],
      });
    },
    //-------------------------------------------------------更改
    addTimer() {
      this.clearTimer();
      const self = this;
      if (this.searchForm.INTERVAL && this.searchForm.INTERVAL > 0) {
        this.timer = setInterval(() => {
          // self.searchEvent();
          self.refurbishData();
        }, this.searchForm.INTERVAL * 1000);
      }
    },
    //-------------------------------------------------------
    clearTimer() {
      if (this.timer) {
        clearInterval(this.timer);
        this.timer = null;
      }
    },
  },
  destroyed: function () {
    // if (document.addEventListener) {
    //   window.removeEventListener("DOMMouseScroll", this.scrollFunc); //  离开页面清除（移除）滚轮滚动事件
    // }
    // window.onmousewheel = document.onmousewheel = null;
    this.stopListen = true;
    this.clearTimer();
  },
};
</script>
<style lang="scss" scoped>
#user-manage {
  height: 100%;
  width: 100%;
  background-color: white;
  .el-container {
    height: 100%;
  }
  .el-header,
  .el-footer {
    color: #333;
    text-align: center;
    height: 60px !important;
  }

  .el-aside {
    color: rgb(51, 51, 51);
    text-align: center;
    display: flex;
    display: -webkit-flex;
    flex-direction: column;
    flex-wrap: wrap;
    padding: 5px;
    height: 100%;
  }

  .el-main {
    color: rgb(51, 51, 51);
    text-align: center;
    display: flex;
    display: -webkit-flex;
    flex-direction: row;
    flex-wrap: wrap;
    align-content: flex-start;

    padding: 5px;
  }
}

.ui_css {
  font-size: 10px;
  list-style: none;
  li {
    margin-left: 0px;
  }
}

.handOver:hover {
  cursor: pointer;
}

.default_css {
  border: none;
}

.selected_css {
  border: 3px solid red;
  box-shadow: 0px 0px 6px red;
}
.mouseover_css {
  border: 3px solid rgb(86, 224, 7);
  box-shadow: 0px 0px 6px rgb(86, 224, 7);
}
</style>