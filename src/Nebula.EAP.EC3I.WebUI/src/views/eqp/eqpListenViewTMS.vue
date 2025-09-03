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
              <vxe-select
                v-model="searchForm.FAC_ID"
                :placeholder="$t('tg_placeholder')"
                size="mini"
              >
                <vxe-option
                  v-for="(item, index) in facList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item span="4" :title="$t('tb_menu_station')" field="EQP_TYPE">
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
          <vxe-form-item span="4" :title="$t('frm_item_recipe_download_modelId')" field="MODEL_ID">
            <template v-slot>
              <vxe-select
                v-model="searchForm.EQP_ID"
                :placeholder="$t('tg_placeholder')"
                size="mini"
                clearable
              >
                <!-- <vxe-option label="All" value="ALL"></vxe-option> -->
                <vxe-option
                  v-for="(item, index) in eqpList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item span="4" :title="$t('tb_menu_automaticrefresh')" field="EQP_TYPE">
            <template v-slot>
              <!-- @change="addTimer" -->
              <vxe-select v-model="searchForm.INTERVAL" size="mini">
                <vxe-option value="" label="">cron</vxe-option>
                <vxe-option value='2' :label="$t('tb_menu_2s')">cron</vxe-option>
                        <vxe-option value='5' :label="$t('tb_menu_5s')">simple</vxe-option>
                        <vxe-option value='10' :label="$t('tb_menu_10s')">simple</vxe-option>
                        <vxe-option value='30' :label="$t('tb_menu_30s')">simple</vxe-option>
                        <vxe-option value='60' :label="$t('tb_menu_60s')">simple</vxe-option>
                        <vxe-option value='300' :label="$t('tb_menu_300s')">simple</vxe-option>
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
                >{{$t('tb_menu_datarefresh')}}</vxe-button
              >
              <vxe-button
                status="success"
                size="mini"
                @click="InitWidthAndHeight"
                >{{$t('a_recover')}}</vxe-button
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
          <div class="frame">
            <template v-for="item in EQP_LINKS">
              <div
                class="frame_main"
                :id="item"
                :key="item"
                v-if="elselink_id.indexOf(item) == -1"
              >
                <div>
                  <div class="frame_hd_main">
                    <template v-for="eqp in eqpDataList">
                      <template
                        v-if="
                          eqp.EQP_LINK_ID &&
                          MAIN.indexOf(item + eqp.EQP_ID) != -1 &&
                          eqp.EQP_LINK_ID == item
                        "
                      >
                        <div
                          :key="eqp.EQP_ID"
                          :style="{
                            'box-shadow': ' 0 0 6px ' + eqp.ProcessColor,
                            'background-color': eqp.ProcessColor,
                            width: imgWidth + 23 + 'px',
                          }"
                        >
                          <div
                            :style="{
                              width: imgWidth + 22 + 'px',
                              'background-color': eqp.ProcessColor,
                              color: 'white',
                              'font-size': '10px',
                              'overflow-x': 'hidden',
                              'margin-left': '0px',
                            }"
                          >
                            {{ eqp.EQP_ID }}
                          </div>
                          <el-popover
                            :title="$t('tb_menu_devicedetails')"
                            placement="bottom"
                            width="165"
                            trigger="manual"
                            v-model="eqp.visible"
                          >
                            <ul class="ui_css">
                              <li>设备组别： {{ eqp.EQP_LINK_ID }}</li>
                              <li>设备名称: {{ eqp.EQP_ID }}</li>
                              <li>设备类别: {{ eqp.EQP_TYPE1 }}</li>
                              <li>生产批次: {{ eqp.LOT_ID }}</li>
                              <li>停机时间:{{ eqp.DOWN_TIM }}</li>
                              <li>良品数: {{ eqp.PASS_QTY }}</li>
                              <li>设备时产能： {{ eqp.UPH }}</li>
                              <li>设备状态: {{ eqp.EQP_STATE }}</li>
                            </ul>

                            <el-image
                              lazy
                              slot="reference"
                              :style="{
                                width: imgWidth + 20 + 'px',
                                height: imgHeight + 15 + 'px',
                                'background-color': IMGBG[eqp.ProcessColor],
                                padding: '1vh 5%',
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
                                <i class="el-icon-loading"></i>{{$t('tb_menu_loading')}}
                              </div>
                              <div slot="error" class="image-slot">
                                <i class="el-icon-picture-outline"></i>
                              </div>
                            </el-image>
                          </el-popover>

                          <div
                            :style="{
                              width: imgWidth + 23 + 'px',
                              height: imgWidth + 'px',
                              padding: '0 2%',
                              height: '40px',
                              'background-color': eqp.ProcessColor,
                              'font-size': '10px',
                            }"
                          >
                            <el-row>
                              <el-col
                                style="
                                  overflow: hidden;
                                  width: 100%;
                                  white-space: nowrap;
                                  height: 20px;
                                "
                              >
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
                      </template>
                      <template v-else></template>
                    </template>
                  </div>
                  <div class="frame_hd">
                    <template v-for="eqp in eqpDataList">
                      <div
                        v-if="
                          eqp.EQP_LINK_ID &&
                          AUXILIARY.indexOf(item + eqp.EQP_ID) != -1 &&
                          eqp.EQP_LINK_ID == item
                        "
                        :key="eqp.EQP_ID"
                        :class="[
                          selectedEqp != eqp.EQP_ID
                            ? mouseOverEqp != eqp.EQP_ID
                              ? default_css
                              : mouseover_css
                            : selected_css,
                          handOver,
                        ]"
                        :style="{
                          width: imgWidth + 45 + 'px',
                        }"
                      >
                        <div
                          :key="eqp.EQP_ID"
                          :style="{
                            'background-color': eqp.ProcessColor,
                            'border-radius': '3px',
                            width: imgWidth + 15 + 'px',
                          }"
                        >
                          <div
                            :style="{
                              'background-color': eqp.ProcessColor,
                              color: 'white',
                              'font-size': '10px',
                              'overflow-x': 'hidden',
                            }"
                          >
                            {{ eqp.EQP_ID }}
                          </div>

                          <el-popover
                            :title="$t('tb_menu_devicedetails')"
                            placement="bottom"
                            width="165"
                            trigger="manual"
                            v-model="eqp.visible"
                          >
                            <ul class="ui_css">
                              <li>设备组别： {{ eqp.EQP_LINK_ID }}</li>
                              <li>设备名称: {{ eqp.EQP_ID }}</li>
                              <li>设备类别: {{ eqp.EQP_TYPE1 }}</li>
                              <li>生产批次: {{ eqp.LOT_ID }}</li>
                              <li>停机时间:{{ eqp.DOWN_TIM }}</li>
                              <li>良品数: {{ eqp.PASS_QTY }}</li>
                              <li>设备时产能： {{ eqp.UPH }}</li>
                              <li>设备状态: {{ eqp.EQP_STATE }}</li>
                            </ul>

                            <el-image
                              lazy
                              slot="reference"
                              :style="{
                                width: imgWidth + 12 + 'px',
                                height: imgHeight + 12 + 'px',
                                'background-color': IMGBG[eqp.ProcessColor],
                                padding: '1vh 5%',
                              }"
                              :src="eqp.url"
                              fit="contain"
                              @mouseenter="mouseOver(eqp)"
                              @mouseout="mouseOut(eqp)"
                              @click="click(eqp)"
                              @dblclick="doubleClick(eqp)"
                            >
                              <div slot="placeholder" class="image-slot">
                                <i class="el-icon-loading"></i>{{$t('tb_menu_loading')}}
                              </div>
                              <div slot="error" class="image-slot">
                                <i class="el-icon-picture-outline"></i>
                              </div>
                            </el-image>
                          </el-popover>

                          <div
                            :style="{
                              width: imgWidth + 14 + 'px',
                              height: '40px',
                              'background-color': eqp.ProcessColor,
                              'font-size': '10px',
                            }"
                          >
                            <el-row>
                              <el-col
                                :span="24"
                                style="overflow: hidden; height: 20px"
                              >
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
                      <template v-else> </template>
                    </template>
                  </div>
                </div>
              </div>
            </template>
            <template v-if="eqpDataList.length > 0">
              <template
                class="frame_main"
                style="display: flex; box-shadow: none"
              >
                <div class="other">
                  <template v-for="eqp in eqpDataList">
                    <template v-if="!eqp.EQP_LINK_ID">
                      <template>
                        <div
                          :key="eqp.EQP_ID"
                          :style="{
                            'background-color': eqp.ProcessColor,
                            'border-radius': ' 3px',
                            'box-shadow': ' 0 0 8px #000000 ',
                            width: imgWidth + 17 + 'px',
                          }"
                        >
                          <div
                            :style="{
                              width: imgWidth + 17 + 'px',
                              'background-color': eqp.ProcessColor,
                              color: 'white',
                              'font-size': '10px',
                              'overflow-x': 'hidden',
                            }"
                          >
                            {{ eqp.EQP_ID }}
                          </div>
                          <el-popover
                            :title="$t('tb_menu_devicedetails')"
                            placement="bottom"
                            width="165"
                            trigger="manual"
                            v-model="eqp.visible"
                          >
                            <ul class="ui_css">
                              <li>设备组别： {{ eqp.EQP_LINK_ID }}</li>
                              <li>设备名称: {{ eqp.EQP_ID }}</li>
                              <li>设备类别: {{ eqp.EQP_TYPE1 }}</li>
                              <li>生产批次: {{ eqp.LOT_ID }}</li>
                              <li>停机时间:{{ eqp.DOWN_TIM }}</li>
                              <li>良品数: {{ eqp.PASS_QTY }}</li>
                              <li>设备时产能： {{ eqp.UPH }}</li>
                              <li>设备状态: {{ eqp.EQP_STATE }}</li>
                            </ul>
                            <el-image
                              lazy
                              slot="reference"
                              :style="{
                                width: imgWidth + 13 + 'px',
                                height: imgHeight + 13 + 'px',
                                'background-color': IMGBG[eqp.ProcessColor],
                                padding: '0 3%',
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
                                <i class="el-icon-loading"></i>{{$t('tb_menu_loading')}}
                              </div>
                              <div slot="error" class="image-slot">
                                <i class="el-icon-picture-outline"></i>
                              </div>
                            </el-image>
                          </el-popover>

                          <div
                            :style="{
                              width: imgWidth + 17 + 'px',
                              height: '40px',
                              'background-color': eqp.ProcessColor,
                              'font-size': '10px',
                            }"
                          >
                            <el-row>
                              <el-col
                                :span="24"
                                style="overflow: hidden; height: 20px"
                              >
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
                      </template>
                    </template>
                  </template>
                </div>
              </template>
            </template>
          </div>
        </el-main>

        <el-aside width="30%">
          <div style="height: 48%">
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
            border="false"
            show-overflow
            highlight-hover-row
            highlight-current-row
            resizable
            keep-source
            header-align="left"
            ref="xTable"
            :auto-resize="true"
            height="48%"
            align="center"
            :data="tableDataList"
            :scroll-y="{ gt: -1 }"
          >
            <vxe-table-column
              field="ALARM_ID"
              :title="$t('tb_alarm_id')"
              min-width="50"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_TEXT"
              :title="$t('tb_menu_alarmtext')"
              min-width="76"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_COUNT"
              :title="$t('tb_menu_alarmcount')"
              min-width="76"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_STATE"
              :title="$t('tb_menu_alarmstate')"
              min-width="50"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_TIME"
              :title="$t('tb_menu_lastesttime')"
              min-width="76"
            ></vxe-table-column>
            <vxe-table-column
              field="ALARM_LEVEL"
              :title="$t('tb_alarm_level')"
              min-width="50"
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
export default {
  name: "eqpListenView",
  data() {
    return {
      stopListen: false,
      dbClickFlag: false,
      searchForm: {
        EQP_TYPE: "",
        EQP_ID: "",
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
      IMGBG: {},
      MAIN: [],
      AUXILIARY: [],
      EQP_LINKS: [],
      elselink_id: [],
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
    this.getEqpFactory();
     this.addTimer();
  },

  mounted() {
    if (document.addEventListener) {
      document.addEventListener("DOMMouseScroll", this.scrollFunc, false);
    }
    //滚动滑轮触发scrollFunc方法
    window.onmousewheel = document.onmousewheel = this.scrollFunc; //IE/Opera/Chrome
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
    "searchForm.EQP_ID": {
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
    typeManage(res) {
      res.forEach((e) => {
        if (e.EQP_TYPE1 == "MAIN") {
          this.MAIN.push(e.EQP_LINK_ID + e.EQP_ID);
        } else {
          this.AUXILIARY.push(e.EQP_LINK_ID + e.EQP_ID);
        }
      });
    },

    idManage(res) {
      var data2s = [];
      res.forEach((e) => {
        if (e.EQP_LINK_ID) {
          data2s.push(e.EQP_LINK_ID);
        }
      });
      this.EQP_LINKS = data2s.filter(function (value, index, self) {
        return self.indexOf(value) === index;
      });
    },

    initComboEqpType() {
      return new Promise((resolve) => {
        this.$api.Common.getEqpType().then((res) => {
          this.$utils.toArray(res.data).forEach((item) => {
            this.eqpTypeList = res.data;
          });
          this.eqpTypeList = res.data;
          if (this.eqpTypeList && this.eqpTypeList.length > 0) {
            this.$set(this.searchForm, "EQP_TYPE", this.eqpTypeList[0]);
          }
        });
        this.searchForm.EQP_ID = "";
      });
    },

    initComboEqpModel(eqpType) {
      return new Promise((resolve) => {
        let facId = this.searchForm.FAC_ID;
        this.$api.Common.getEqpModelByTypeByFacId(facId, eqpType).then(
          (res) => {
            this.$utils.toArray(res.data).forEach((item) => {
              this.eqpList = res.data;
            });

            if (this.eqpList && this.eqpList.length > 0) {
              this.$set(this.searchForm, "EQP_ID", "");
            }
            if (res.data == "") {
              this.eqpList = "";
              this.searchForm.EQP_ID = "";
              this.$message({
                message: "未查找到相应机台！",
                type: "warning",
              });
            }
          }
        );
      });
    },
    initModelWithRelated(elem) {
      let eqpType = elem.value;
      this.initComboEqpModel(eqpType);
    },

    getEqpFactory() {
      return new Promise((resolve) => {
        this.$api.Common.getEqpFactory().then((res) => {
          this.$utils.toArray(res.data).forEach((item) => {
            this.facList = res.data;
          });

          this.facList = res.data;
          if (this.facList && this.facList.length > 0) {
            this.facList = this.facList.reverse();
            this.$set(this.searchForm, "FAC_ID", this.facList[0]);
          }
        });
      });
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
      let eqpType = this.$refs.searchForm.data.EQP_TYPE
        ? this.$refs.searchForm.data.EQP_TYPE
        : "";
      let eqpId = this.$refs.searchForm.data.EQP_ID
        ? this.$refs.searchForm.data.EQP_ID
        : "";

      let facId = this.$refs.searchForm.data.FAC_ID
        ? this.$refs.searchForm.data.FAC_ID
        : "";
      let data = [];
      this.eqpDataList = [];
      this.EQP_LINKS = [];
      this.eqpDataListCopy = [];
      this.initPieData();
      this.drawChart();
      new Promise((resolve) => {
        this.$api.Common.getdata(eqpType, eqpId, facId).then((res) => {
          if (res.data.IsOk === true) {
            let color = [];
            this.setEqpData(res.data.list);

            res.data.pieData.forEach((e) => {
              let colors = this.bgColor_Default;
              if (e.label == "RUN") {
                colors = this.bgColor_Run;
                color.push({
                  name: e.label,
                  value: e.value,
                  itemStyle: { color: colors },
                });
              } else if (e.label == "IDLE") {
                colors = this.bgColor_Idle;
                color.push({
                  name: e.label,
                  value: e.value,
                  itemStyle: { color: colors },
                });
              } else if (e.label == "DOWN") {
                colors = this.bgColor_Down;
                color.push({
                  name: e.label,
                  value: e.value,
                  itemStyle: { color: colors },
                });
              } else if (e.label == "OFFLINE") {
                colors = this.bgColor_Offline;
                color.push({
                  name: e.label,
                  value: e.value,
                  itemStyle: { color: colors },
                });
              }
            });
            data = color;
            color = [];
            this.pieData = data;
            data = [];
            this.drawChart();
          } else {
            this.$show.openWarning(res.data.Msg);
          }
        });
      });
      this.searchOEEByModel();
    },

    refurbishData() {
      let eqpType = this.$refs.searchForm.data.EQP_TYPE ? this.$refs.searchForm.data.EQP_TYPE: "";
      let eqpId = this.$refs.searchForm.data.EQP_ID ? this.$refs.searchForm.data.EQP_ID : "";
      let facId = this.$refs.searchForm.data.FAC_ID ? this.$refs.searchForm.data.FAC_ID : "";
      let data = [];
      let color = [];
      var g = 0;
      new Promise((resolve) => {
        this.$api.Common.getdata(eqpType, eqpId, facId).then((res) => {
          this.setEqpData(res.data.list);
          for (var i = 0; i < res.data.list; i++) {
            if (res.data.list[i].EQP_ID != this.eqpDataList[i].EQP_ID) { g = 1;break; }
          }
          if (g == 1) { this.searchEvent();} 
          else {
              res.data.pieData.forEach((e) => {
              let colors = this.bgColor_Default;
              if (e.label == "RUN") {
                colors = this.bgColor_Run;
                color.push({name: e.label,value: e.value,itemStyle: { color: colors },
                });
              } else if (e.label == "IDLE") {
                colors = this.bgColor_Idle;
                color.push({name: e.label,value: e.value,itemStyle: { color: colors },});
              } else if (e.label == "DOWN") {
                colors = this.bgColor_Down;
                color.push({ name: e.label,value: e.value,itemStyle: { color: colors },});
              } else if (e.label == "OFFLINE") {
                colors = this.bgColor_Offline;
                color.push({name: e.label,value: e.value,itemStyle: { color: colors }, });
              }
            });
            data = color;
            color = [];
            this.pieData = data;
            data = [];
            this.searchOEEByModel();
          }
        });
      });
    },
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
              this.IMGBG[item.ProcessColor] = "#EAF6E6";
              break;
            case "IDLE":
              item.ProcessColor = this.bgColor_Idle;
              this.IMGBG[item.ProcessColor] = "#FBF3E5";
              break;
            case "DOWN":
            case "PM":
              item.ProcessColor = this.bgColor_Down;
              this.IMGBG[item.ProcessColor] = "#F8E6E8";
              break;
            default:
              item.ProcessColor = "#EFF1F2";
              this.IMGBG["#EFF1F2"] = "white";
              break;
          }
        } else {
          item.ProcessColor = this.bgColor_Offline;
          this.IMGBG[item.ProcessColor] = "#ECECEE";
        }
      });
      this.eqpDataList = data;
      this.eqpDataListCopy = JSON.parse(JSON.stringify(this.eqpDataList));

      this.idManage(this.eqpDataList);
      this.typeManage(this.eqpDataList);
    },

    scrollFunc(e) {
      if (this.stopListen) {return;}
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
      if (direction > 0) { rate = 0.99; }//缩小
      this.imgWidth = this.imgWidth * rate;
      this.imgHeight = this.imgHeight * rate;
    },

    InitWidthAndHeight() {
      this.elselink_id = [];
      this.imgWidth = 100;
      this.imgHeight = 80;
      this.eqpDataList = JSON.parse(JSON.stringify(this.eqpDataListCopy));
    },

    mouseOver(eqp) {
      this.mouseOverEqp = eqp.EQP_ID;
      this.popNum += 1;
      if (this.popNum > 1) {
        //有弹窗未关闭
        this.eqpDataList.forEach(function (element) {
          if (element.visible) {element.visible = false;}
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
        if (!this.flag) { this.clickEvent(eqp); }
      }, 300);
    },

    doubleClick(eqp) {
      this.dbClickFlag = true;
      this.$storage.eqp.set(eqp);
      this.$emit("toPath", "eqpStateHist");
    },

    async clickEvent(eqp) {
      this.tableDataList = [];
      if (this.selectedEqp != eqp.EQP_ID) {
        this.selectedEqp = eqp.EQP_ID;
      } else {
        this.selectedEqp = "";
      }
      return new Promise((resolve) => {
        this.$api.eqpListenView
          .getAlarmInfo(eqp.EQP_ID, eqp.MODEL_ID)
          .then((res) => {
            if (res.data.IsOk === true) {
              this.tableDataList = res.data.list;
            } else {
              this.$show.openWarning(res.data.Msg);
            }
          });
      });
    },

    async searchOEEByModel() {
      //this.eqpTypeInfo = "";
      return new Promise((resolve) => {
        this.$api.Common.SearchOEE_TMS(
          this.searchForm.EQP_TYPE,
          this.searchForm.FAC_ID,
          this.searchForm.MODEL_ID
        ).then((res) => {
          if (res.data.IsOk) {
            this.eqpTypeInfo = res.data.Msg;
            this.drawChart();
          }
        });
      });
    },

    initChartEvent() {
      this.myChart = echarts.init(document.getElementById("main0"));
      let self = this;
      this.myChart.on("click", function (params) {
        let list = [],link_id = [];
        if (params.name == "OFFLINE") {
          list = self.eqpDataListCopy.filter((item) => item.CONTROL_STATE === params.name);
        } else if (params.name == "DOWN") {
          list = self.eqpDataListCopy.filter((item) => 
          item.CONTROL_STATE !== "OFFLINE" &&(item.EQP_STATE === "DOWN" || item.EQP_STATE === "PM"));
        } else {
          list = self.eqpDataListCopy.filter( (item) =>
              item.CONTROL_STATE !== "OFFLINE" && item.EQP_STATE === params.name
          );
        }

        list.forEach((e) => {
          if (e.EQP_LINK_ID) { link_id.push(e.EQP_LINK_ID);}
        });
        link_id = Array.from(new Set(link_id));

        self.elselink_id = [];
        self.eqpDataListCopy.forEach((e) => {
          if (e.EQP_LINK_ID && link_id.indexOf(e.EQP_LINK_ID) == -1) { self.elselink_id.push(e.EQP_LINK_ID); }
        });
        self.elselink_id = Array.from(new Set(self.elselink_id));
        self.eqpDataListCopy.forEach((e) => {
          link_id.forEach((element) => {
            if (e.EQP_LINK_ID == element && list.indexOf(e) == -1) {list.push(e);}
          });
        });
        self.eqpDataList = list;
        list = [];
        link_id = [];
      });
    },

    // 绘制图表
    drawChart() {
      var first = this.eqpTypeInfo.indexOf("：");
      var last = this.eqpTypeInfo.indexOf("台");
      var num = this.eqpTypeInfo.substr(first + 1, last - 1).replace(/(^\s*)|(\s*$)/g, "");
      this.myChart.setOption({
        title: {
          text: "总计在线",
          textStyle: {
            color: "#B6BABF",
            fontSize: "10",
          },
          subtext: num,
          subtextStyle: {
            color: "#5E646F",
            fontSize: "12",
          },
          left: "center",
          top: "40%",
        },

        tooltip: {
          trigger: "item",
        },

        legend: {
          icon: "circle",
          orient: "horizontal",
          x: "left",
          y: " center",
          width: "100",
          itemWidth: 30,
          textStyle: {
            color: "#000",
          },
        },
        series: [
          {
            name: "",
            type: "pie",
            radius: ["40%", "70%"],
            avoidLabelOverlap: false,
            label: {
              show: false,
              position: "center",
            },
            emphasis: {
              label: {
                show: false,
                fontSize: "10",
              },
            },
            labelLine: {
              show: false,
            },
            data: this.pieData,
          },
        ],
      });
    },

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
    clearTimer() {
      if (this.timer) {clearInterval(this.timer); this.timer = null; }
    },
  },

  destroyed: function () {
    if (document.addEventListener) {
      window.removeEventListener("DOMMouseScroll", this.scrollFunc); //  离开页面清除（移除）滚轮滚动事件
    }
    window.onmousewheel = document.onmousewheel = null;
    this.stopListen = true;
    this.clearTimer();
  },
};
</script>
<style lang="scss" scoped>
#user-manage {
  height: 100%;
  width: 100%;
  background-color: white; //rgb(195, 230, 195);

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
    font-size: 15px;
    text-align: center;
    display: flex;
    display: -webkit-flex;
    flex-direction: column;
    flex-wrap: wrap;
    justify-content: space-between;
    padding: 5px;
    height: 100%;
  }

  .el-main {
    color: rgb(51, 51, 51);
    text-align: center;
    display: flex;
    display: -webkit-flex;
    flex-direction: column;
    flex-wrap: wrap;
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
  border: 3px solid red !important;
  box-shadow: 0px 0px 6px red !important;
}
.mouseover_css {
  border: 2px solid #4ca7fe !important;
  box-shadow: 0px 0px 3px #4ca7fe inset !important;
}
.frame {
  width: 100%;
  height: auto;
  display: flex;
  padding: 1vh 1%;
  flex-wrap: wrap;
  align-items: center;
}
.frame_main {
  margin: 1.5vh;
  margin-left: 1%;
  border: 1px solid #c7c7c7;
  box-shadow: 0px 0px 5px #b9b9ba inset;
  border-radius: 4px;
  overflow: auto;
  max-width: 31%;
  display: flex;
}

.frame_main > div {
  display: flex;
  //flex-direction: column;
  align-items: center;
  padding: 0.5vh 0;
  justify-content: space-between;
}
.frame_hd_main {
  width: auto;
  display: flex;
  align-items: center;
}
.frame_hd_main > div {
  margin: 6px;
}

.frame_hd {
  display: flex;
  margin: 0 5px;
  align-items: center;
}

.frame_hd > div {
  border-radius: 4px !important;
  border: 2px solid white;
  box-shadow: 0px 0px 5px #b9b9ba inset;
  padding: 2vh 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  margin: 5px;
}

.frame_hd > div > div > div {
  border-radius: 4px !important;
}

.other {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  padding-left: 1%;
}
.other > div {
  display: flex;
  flex-direction: column;
  @media screen and (max-width: 1440px) {
    margin: 2vh 6px !important;
  }
  @media screen and (min-width: 1440px) {
    margin: 2vh 12px !important;
  }
}

.frame_hd_main > div,
.other > div > div {
  border-radius: 4px !important;
}
.frame_hd_main > div > div,
.other > div > div > div {
  border-radius: 4px !important;
}

.vxe-table .vxe-header--column {
  background-color: #f6f6f7;
  font-size: 12px;
  text-align: left;
  font-weight: bolder;
}

.frame_main::-webkit-scrollbar-thumb {
  background-color: #e0e0e0;
}

.frame_main::-webkit-scrollbar {
  height: 1vh;
  width: 1%;
}
.frame_main::-webkit-scrollbar-thumb {
  background-color: #e0e0e0;
}
</style>