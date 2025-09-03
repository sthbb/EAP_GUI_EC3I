<template>
  <div>
    <el-container>
      <el-header style="width: 100%; background-color: white">
        <vxe-form
          ref="searchForm"
          style="width: 1150px; padding: 0.5em 0.8em"
          title-width="6em"
          title-align="right"
          :data="searchForm"
          @reset="reload"
        >
          <el-row>
            <!--  <vxe-form-item :title="$t('tb_lot_id')" field="SCAN_SEARCH" reset-value="">
                        <template v-slot>
                            <vxe-input style="width: 200px;" v-model="searchForm.SCAN_SEARCH" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item>-->
            <vxe-form-item span="4" :title="$t('tb_lot_id')" field="LOT_ID">
              <template v-slot>
                <el-select
                  v-model="searchForm.LOT_ID"
                  :placeholder="$t('please_choose')"
                  @change="GetWaderMapDataByWaferId"
                  filterable
                  clearable
                >
                  <el-option
                    v-for="(item, index) in lotIdList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  >
                  </el-option>
                </el-select>
              </template>
            </vxe-form-item>

            <vxe-form-item
              :title="$t('tb_wafer_history_waferId')"
              field="WAFER_ID"
              reset-value=""
            >
              <template v-slot>
                <el-select
                  v-model="searchForm.WAFER_ID"
                  :placeholder="$t('please_choose')"
                  @change="GetWaderMapDataByWaferId"
                  filterable
                  clearable
                >
                  <el-option
                    v-for="(item, index) in waferIdList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  >
                  </el-option>
                </el-select>
                <!-- <vxe-input style="width: 200px;" v-model="searchForm.WAFER_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input> -->
              </template>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-form-button"
              :title="$t('btn_query')"
              title-width=".1em"
              title-overflow=""
            >
              <template v-slot>
                <vxe-button
                  icon="fa fa-search"
                  status="primary"
                  @click="searchEvent"
                  >{{ $t("btn_query") }}</vxe-button
                >
                <vxe-button
                  @click="() => $refs.waferMapView.exportWaferData()"
                  status="success"
                  >{{ $t("btn_export") }}</vxe-button
                >
              </template>
            </vxe-form-item>
          </el-row>
          <el-row>
            <vxe-form-item
              :title="$t('tb_wmc_rule_search')"
              field="INK_RULE"
              reset-value=""
            >
              <template v-slot>
                <vxe-pulldown ref="xInkRuleSelect" transfer>
                  <template v-slot>
                    <vxe-input
                      style="width: 200px"
                      v-model="searchForm.INK_RULE"
                      clearable
                      prefix-icon="fa fa-search"
                      :placeholder="$t('tg_placeholder')"
                      @keyup="keyupEvent"
                      @focus="focusEvent"
                      @prefix-click="() => $refs.xInkRuleSelect.togglePanel()"
                    >
                    </vxe-input>
                  </template>
                  <template v-slot:dropdown>
                    <div class="my-dropdown4">
                      <vxe-grid
                        align="center"
                        highlight-hover-row
                        auto-resize
                        resizable
                        height="300"
                        :loading="loading"
                        :pager-config="tablePage"
                        :data="tableData"
                        :columns="tableColumn"
                        @cell-click="cellClickEvent"
                        @page-change="pageChangeEvent"
                      >
                      </vxe-grid>
                    </div>
                  </template>
                </vxe-pulldown>
              </template>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-form-button"
              title="Ink Preview"
              title-width=".1em"
              title-overflow=""
            >
              <template v-slot>
                <vxe-button status="primary" @click="inkPreviewEvent"
                  >Ink Preview</vxe-button
                >
                <vxe-button
                  v-if="waferInkConvert"
                  status="primary"
                  @click="inkSaveEvent"
                  >Ink Save</vxe-button
                >
              </template>
            </vxe-form-item>
            <vxe-form-item>
              <template v-slot>
                <div class="legendFive">
                  <span class="legend good-legend">GOOD</span>
                  <span class="legend dummy-legend">MARK</span>
                  <span class="legend no-die-legend">NODIE</span>
                  <span class="legend reject-legend">FAIL</span>
                  <span class="legend x-out-legend">INK</span>
                </div>
              </template>
            </vxe-form-item>
          </el-row>
        </vxe-form>
      </el-header>
      <el-main style="height: 100%">
        <v-wafermap
          ref="waferMapView"
          :wafermapdata="waferData"
          :isTrace="false"
          :isCross="false"
          :interactive="false"
          @handleRotateOutShow="handleRotateOutShow"
        >
        </v-wafermap>
      </el-main>
    </el-container>
    <vxe-modal
      v-model="exportModalFlg"
      type="confirm"
      :title="$t('tb_wafer_export')"
      width="1024"
      height="570"
      resize
      show-zoom
      :fullscreen="false"
      :destroy-on-close="true"
      :showFooter="true"
      :confirm-button-text="$t('tb_data_download')"
      @confirm="() => exportEvent()"
    >
      <template v-solt:default>
        <vxe-textarea
          v-model="textResult"
          style="height: 98%; overflow: auto"
        ></vxe-textarea>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import WaferMap from "@/component/xwafer/rawcanvas/Wafer";

export default {
  name: "inkConvert",
  components: {
    "v-wafermap": WaferMap,
  },
  data() {
    return {
      loading: false,
      waferInkConvert: false,
      exportModalFlg: false,
      textResult: "", //显示wafermap的原始输出
      lotIdList: [],
      waferIdList: [],
      inkWayList: [
        { value: "AROUND", label: "围点", linkId: ["1"] },
        { value: "LINE", label: "直线", linkId: ["2"] },
        { value: "GRID", label: "九宫格", linkId: ["3"] },
        { value: "CUSTOM_BIN_ZERO", label: "指定失效BIN1", linkId: ["3"] },
        { value: "CUSTOM_BIN_TEN", label: "指定失效BIN2", linkId: ["3"] },
        { value: "CUSTOM_BIN_SUM", label: "指定失效BIN3", linkId: ["3"] },
        { value: "CUSTOM_SUM", label: "连续失效BIN", linkId: ["3"] },
        { value: "MARGIN", label: "去边", linkId: ["4"] },
      ],
      inkTypeList: [
        { id: "1", value: "POINT", label: "点形", isHidden: "false" },
        { id: "2", value: "LINE", label: "线形", isHidden: "false" },
        { id: "3", value: "CIRCLE", label: "圈形", isHidden: "false" },
        { id: "4", value: "MARGIN", label: "去边", isHidden: "false" },
      ],
      searchForm: {
        SCAN_SEARCH: "XJ23IK8_71",
        WAFER_ID: "",
        CUST_ID: "",
        EQP_ID: "",
        ROWCT: "",
        COLCT: "",
        LOT_ID: "",
        DEVICE_ID: "",
        FNLOC: "",
        INK_RULE: "",
      },
      waferDataG: null,
      waferData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      },
      tableColumn: [
        {
          field: "SEQ",
          type: "seq",
          title: this.$t("tb_menu_index"),
          width: 60,
        },
        {
          field: "RULE_ID",
          title: this.$t("tb_wmc_rule_id"),
          width: 200,
          showOverflow: "tooltip",
        },
        {
          field: "INK_WAY",
          title: this.$t("tb_ink_way"),
          width: 120,
          editRender: { name: "$select", options: this.inkWayList },
        },
        {
          field: "INK_TYPE",
          title: this.$t("tb_ink_type"),
          width: 120,
          editRender: { name: "$select", options: this.inkTypeList },
        },
        { field: "INK_TURNS", title: this.$t("tb_ink_turns"), width: 120 },
        { field: "INK_CODE", title: this.$t("tb_ink_code"), width: 120 },
        { field: "BLANK_DIE_SET", title: this.$t("tb_bin_null"), width: 120 },
        { field: "MARK_DIE_SET", title: this.$t("tb_bin_mark"), width: 120 },
        { field: "GOOD_DIE_SET", title: this.$t("tb_bin_good"), width: 120 },
        { field: "FAIL_DIE_SET", title: this.$t("tb_bin_fail"), width: 120 },
        {
          field: "REMARK",
          title: this.$t("tb_ink_remark"),
          width: 200,
          showOverflow: "tooltip",
        },
      ],
      tableData: [],
      tableList: [],
      tablePage: {
        total: 0,
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
      },
    };
  },
  created() {
    this.GetWaderMapData();
    this.$nextTick(() => {
      this.initTableData();
    });
  },
  methods: {
    initTableData() {
      return new Promise((resolve) => {
        this.$api.ink.getAllRuleList().then((res) => {
          if (!res.data.IsOk) {
            this.$show.openWarning(res.data.Msg);
            return;
          }
          this.tableList = this.$utils.toArray(res.data.List);

          let ruleId = this.searchForm.INK_RULE ?? "";
          this.tableData = this.tableList.filter(
            (row) => row.RULE_ID.indexOf(ruleId) > -1
          );
          this.tablePage.total = this.tableData.length;
          resolve();
        });
      });
    },
    searchEvent() {
      this.waferInkConvert = false;
      // let scanSearch = this.searchForm.SCAN_SEARCH??''
      // if (!scanSearch) {
      //     this.$show.openWarning(this.$t("msg_lot_wafer_no")); //"请输入批次号或Wafer刻号!"
      //     return;
      // }
      this.loading = true;
      return new Promise((resolve) => {
        this.$api.ink
          .getWaferInfo(this.searchForm.LOT_ID, this.searchForm.WAFER_ID, "")
          .then((res) => {
            //暂存查询到的Wafer数据
            this.waferDataG = this.$deepCopy(res.data.Dict);
            //调用Wafer图组件
            this.waferData = {
              lotId: res.data.Dict.LOT_ID,
              waferid: res.data.Dict.WAFER_ID,
              row: res.data.Dict.ROWCT,
              column: res.data.Dict.COLCT,
              sourceText: res.data.Dict.BIN_LIST,
              nullBin: res.data.Dict.INK_NULBC?.split(",") || ["."],
              goodBin: res.data.Dict.INK_GOODBC?.split(","),
              markBin: res.data.Dict.INK_MARKBC?.split(","),
              isShowLoacation: true, //显示坐标
            };

            setTimeout(() => {
              this.$refs.waferMapView.InkDie(res.data.inkCodeArr);
            }, 300);
            this.loading = false;
          });
        resolve(this.waferData);
      });
    },
    async reload() {
      //重置查询条件
      this.$refs.searchForm.reset();
      //查询表单
      this.searchEvent();
    },
    //显示出导出当前的Wafer数据 并且预览
    handleRotateOutShow(data) {
      if (!data.BIN_LIST) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_003"));
        return;
      }
      let { LOT_ID, CUST_ID, WAFER_ID, EQP_ID, PRDCT, DEVICE_ID } =
        this.waferDataG;
      this.textResult =
        `TIME:${new Date().Format("yyyy-MM-dd hh:mm:ss")}\r\n` +
        `WAFER_ID:${WAFER_ID ?? ""}\r\n` +
        `CUST_ID:${CUST_ID ?? ""}\r\n` +
        `EQP_ID:${EQP_ID ?? ""}\r\n` +
        `LOT_ID:${LOT_ID ?? ""}\r\n` +
        `DEVICE_ID:${DEVICE_ID ?? ""}\r\n` +
        `COLCT:${data.column ?? 0}\r\n` +
        `ROWCT:${data.row ?? 0}\r\n` +
        `FNLOC:${data.fnloc ?? 0}\r\n` +
        `PRDCT:${PRDCT ?? 0}\r\n` +
        `GoodBinCode: ${this.waferData.goodBin.join(",")}\r\n\r\n` +
        `${data.BIN_LIST}`;
      this.loading = false;
      this.exportModalFlg = true;
    },
    //导出
    exportEvent() {
      var export_blob = new Blob([this.textResult]);
      var save_link = document.createElement("a");
      save_link.href = window.URL.createObjectURL(export_blob);
      save_link.download =
        this.waferDataG.WAFER_ID +
        "_" +
        new Date().Format("yyyy-MM-dd hh:mm:ss") +
        ".txt";
      var ev = document.createEvent("MouseEvents");
      ev.initMouseEvent(
        "click",
        true,
        false,
        window,
        0,
        0,
        0,
        0,
        0,
        false,
        false,
        false,
        false,
        0,
        null
      );
      save_link.dispatchEvent(ev);
      this.exportModalFlg = false;
    },
    inkPreviewEvent() {
      let ruleId = this.searchForm.INK_RULE ?? "";
      var inkRuleArr = this.tableList.filter(
        (row) => row.RULE_ID.indexOf(ruleId) > -1
      );
      if (!ruleId || inkRuleArr.length == 0) {
        this.$show.openWarning(this.$t("msg_bind_rule_limit")); //"请至少选择一条转换规则！"
        return;
      }
      if (!this.waferData.sourceText || !this.waferData.waferid) {
        this.$show.openWarning(this.$t("msg_wafer_info_empty")); //"未查询到Wafer信息！"
        return;
      }
      let inkV = {
        waferMap: this.waferDataG,
        inkRuleList: inkRuleArr,
      };
      return new Promise((resolve) => {
        this.$api.ink.inkPreview(inkV).then((res) => {
          if (!res.data.IsOk) {
            this.$show.openWarning(res.data.Msg);
            return;
          }
          this.waferInkConvert = true;
          this.waferDataG = res.data.Dict;
          this.waferData = {
            lotId: res.data.Dict.LOT_ID,
            waferid: res.data.Dict.WAFER_ID,
            row: res.data.Dict.ROWCT,
            column: res.data.Dict.COLCT,
            sourceText: res.data.Dict.BIN_LIST,
            nullBin: res.data.Dict.INK_NULBC.split(","),
            goodBin: res.data.Dict.INK_GOODBC.split(","),
            markBin: res.data.Dict.INK_MARKBC.split(","),
            // goodColor: 'white',
            // badColor: 'black',
            // markColor: 'yellow',
            isShowLoacation: true, //显示坐标
          };
          setTimeout(() => {
            this.$refs.waferMapView.InkDie(res.data.inkCodeArr);
          }, 300);
          resolve();
        });
      });
    },
    inkSaveEvent() {
      this.$api.ink.inkSave(this.waferDataG).then((res) => {
        if (!res.data.IsOk) {
          this.$show.openWarning(res.data.Msg);
          return;
        }
        this.searchEvent();
      });
    },
    keyupEvent() {
      let ruleId = this.searchForm.INK_RULE ?? "";
      this.loading = true;
      setTimeout(() => {
        this.loading = false;
        if (!!ruleId) {
          this.tableData = this.tableList.filter(
            (row) => row.RULE_ID.indexOf(ruleId) > -1
          );
        } else {
          this.tableData = this.tableList;
        }
        this.tablePage.total = this.tableData.length;
      }, 100);
    },
    focusEvent() {
      this.initTableData().then(() => {
        this.$refs.xInkRuleSelect.showPanel();
      });
    },
    cellClickEvent({ row }) {
      this.searchForm.INK_RULE = row.RULE_ID;
      this.$refs.xInkRuleSelect.hidePanel();
    },
    pageChangeEvent({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
    },
    GetWaderMapDataByWaferId() {
      this.waferIdList = [];
      return new Promise((resolve) => {
        this.$api.ink
          .GetWaferMap_Data(this.searchForm.LOT_ID, this.searchForm.WAFER_ID)
          .then((res) => {
            console.log(res);
            res.data.data.forEach((item) => {
              this.waferIdList.push({
                value: item.WAFER_ID,
                label: item.WAFER_ID,
              });
            });
          });
      });
    },
    GetWaderMapData() {
      this.waferIdList = [];
      return new Promise((resolve) => {
        this.$api.ink
          .GetWaferMapData(this.searchForm.LOT_ID, this.searchForm.WAFER_ID)
          .then((res) => {
            res.data.data.forEach((item) => {
              this.lotIdList.push({ value: item.LOT_ID, label: item.LOT_ID });
              //  this.waferIdList.push({ value: item.WAFER_ID, label: item.WAFER_ID });
            });
          });
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.el-header,
.el-footer {
  padding: 0;
  height: max-content !important;
}
.el-main {
  padding: 0;
  height: 100% !important;
}

/deep/ .vxe-form-button.vxe-form--item span.vxe-form--item-title-label {
  color: transparent;
}

.good-legend {
  background-color: limegreen;
  border: 1px solid black;
}

.dummy-legend {
  background-color: yellow;
  border: 1px solid black;
}

.no-die-legend {
  background-color: transparent;
  border: 1px solid black;
}

.reject-legend {
  background-color: red;
  border: 1px solid black;
}

.x-out-legend {
  background-color: dodgerblue;
  border: 1px solid black;
}
/deep/ .vxe-textarea--inner {
  white-space: nowrap;
}
</style>
