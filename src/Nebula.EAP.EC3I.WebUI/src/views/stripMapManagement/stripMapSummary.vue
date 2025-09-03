<template>
  <el-container class="content">
    <!-- strip统计 -->
    <el-header height="auto">
      <vxe-toolbar ref="toolbar" export custom style="background: #fff;padding: 0 5px">
        <template v-slot:buttons>
          <vxe-form>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_sum_lotId')" field="LotId">
              <template v-slot>
                <vxe-input v-model="lotId" :placeholder="$t('tg_placeholder_input')"></vxe-input>
              </template>
            </vxe-form-item>
          </vxe-form>
        </template>
        <template v-slot:tools>
          <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStripMapSum"></vxe-button>
          <vxe-button :content="$t('frm_item_strip_sum_singleStripOut')" @click="SingleStripManualOut"
            style="margin-right: 10px"></vxe-button>
          <vxe-button :content="$t('frm_item_strip_sum_stripOut')" @click="btnStripMapStripManualOut"
            style="margin-right: 10px"></vxe-button>
        </template>
      </vxe-toolbar>
    </el-header>
    <el-main>
      <vxe-table border show-overflow resizable keep-source highlight-current-row :highlight-hover-row="true"
        ref="xTable" :auto-resize="true" :height="tableHeight" :loading="loading" :data="tableData"
        :scroll-y="{ gt: -1 }" :toolbar="{
          id: 'toolbarMenu',
          refresh: true,
          export: true,
          zoom: true,
        }" :edit-config="{
  trigger: 'manual',
  mode: 'row',
  showStatus: true,
  autoClear: false,
}" :radio-config="{ highlight: true }" @radio-change="radioChangeEvent" :export-config="tableExport"
        @cell-dblclick="editEvent" align="center">
        <vxe-table-column type="radio" width="60" fixed="left">
          <template #header>
            <vxe-button type="text" @click="clearRadioEvent" :disabled="!selectRow">{{ $t('btn_cancel') }}</vxe-button>
          </template>
        </vxe-table-column>
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="200" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="200" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="160" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="GOOD_QTY" :title="$t('tb_strip_sum_goodQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="DUMMY_QTY" :title="$t('tb_strip_sum_dummyQty')" width="120">
        </vxe-table-column>
        <vxe-table-column field="REJECT_QTY" :title="$t('tb_strip_sum_ngQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="NODIE_QTY" :title="$t('tb_strip_sum_noDieQty')" width="120">
        </vxe-table-column>
        <vxe-table-column field="X_OUT_QTY" :title="$t('tb_strip_sum_xOutQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100">
        </vxe-table-column>
        <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100">
        </vxe-table-column>
        <vxe-table-column field="EQP_TYPE" :title="$t('tb_strip_sum_currStation')" width="120">
        </vxe-table-column>
        <vxe-table-column field="MES_STATE" :title="$t('tb_strip_sum_mesState')" width="180">
        </vxe-table-column>
        <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="140">
        </vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" width="120">
        </vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')" min-width="180">
        </vxe-table-column>
      </vxe-table>
    </el-main>

    <el-footer height="auto">
      <vxe-form>
        <vxe-form-item class="vxe-frm-item" :title="$t('tb_strip_sum_goodQty')">
          <template v-slot>
            <vxe-input class="statis-input" v-model="statisticsData.goodQty" disabled></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item" :title="$t('tb_strip_sum_ngQty')">
          <template v-slot>
            <vxe-input class="statis-input" v-model="statisticsData.ngQty" disabled></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item" :title="$t('tb_strip_sum_noDieQty')">
          <template v-slot>
            <vxe-input class="statis-input" v-model="statisticsData.noDieQty" disabled></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item" :title="$t('tb_strip_sum_xOutQty')">
          <template v-slot>
            <vxe-input class="statis-input" v-model="statisticsData.xOutQty" disabled></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item" :title="$t('tb_strip_sum_dummyQty')">
          <template v-slot>
            <vxe-input class="statis-input" v-model="statisticsData.dummyQty" disabled></vxe-input>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-footer>
    <vxe-modal v-model="showEdit" :title="$t('btn_recipe_setting_view')" width="1024" height="570"
      :loading="submitLoading" resize destroy-on-close>
      <el-container style="height: 100%">
        <el-aside width="200px">
          <vxe-table class="strip-base-list" show-overflow keep-source ref="sumTable" highlight-current-row
            height="100%" :auto-resize="true" :loading="loading" :data="tableData" @cell-click="handleStripidSelected">
            <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="200"></vxe-table-column>
          </vxe-table>
        </el-aside>
        <el-container style="height: 100%">
          <el-main>
            <el-row>
              <el-col :span="23">
                <div style="float:right">
                  <span class="legend good-legend">GOOD</span>
                  <span class="legend dummy-legend">DUMMY</span>
                  <span class="legend no-die-legend">NODIE</span>
                  <span class="legend reject-legend">REJECT</span>
                  <span class="legend x-out-legend">X-OUT</span>
                </div>
              </el-col>
            </el-row>
            <div :class="{ stripMapShow: collapse, stripMapShowHigh: !collapse }">
              <div>
                <v-stripmap id="stripmap" ref="stripMapView" :stripmapdata="stripdata" :interactive="interactive"
                  :buttonMode="buttonMode" :ww="ww" :hh="hh" :gap="gap" :isShowLoacation="true" :isOffSetOne="true"
                  :isShowStripDetail="true">
                </v-stripmap>
              </div>
            </div>
            <div v-show="collapse" :class="{ 'strip-map-edit-footer': collapse }">
              <v-stripmaphist id="stripmapHist" ref="stripmapHistView" :stripmapdataList="stripMapDatas" :ww="ww"
                :hh="hh" :gap="gap" :isShowLoacation="true" :isOffSetOne="true">
              </v-stripmaphist>
            </div>

            <div class="bottomArrow" @click="switchCollapse">
              <i class="fa fa-angle-double-down" v-show="collapse"></i>
              <i class="fa fa-angle-double-up" v-show="!collapse"></i>
            </div>
          </el-main>
        </el-container>
      </el-container>
    </vxe-modal>
  </el-container>
</template>
<script>
import drawMap from "@/component/xstrip/strip.vue";
import drawMapHist from "@/component/xstrip/stripHist.vue";
export default {
  name: "stripMapSummary",
  data() {
    return {
      collapse: true,
      modalwidth: screen.width,
      modalheight: screen.height,
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      statisticsData: {
        goodQty: "",
        ngQty: "",
        noDieQty: "",
        xOutQty: "",
        dummyQty: "",
      },
      lotId: this.GLOBAL.stripMapSummary_lotId,
      tableData: [],
      submitLoading: false,
      selectRow: null,
      showEdit: false,
      tableHeight: "99%",
      modifyCode: "",
      modifyCodeDescs: [],
      ww: 20,
      hh: 20,
      gap: 2,
      interactive: true,
      buttonMode: false,
      stripdata: {
        stripid: "",
        eqpId: "",
        modelId: "",
        eqpType: "",
        eventUser: "",
        eventName: "",
        eventTime: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        colormapping: {},
      },
      stripEqpInfo: {
        lot_CurrPass: "",
        lot_TotalPass: "",
        lot_CurrModelId: "",
        lot_CurrEqpType: "",
        lot_LotOrderLine: "",
        lot_StripEqpId: "",
      },
      stripMapLaser: "", //打标机的CellGrades
      stripMapDatas: [],
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.toolbar)
    })
  },
  components: {
    "v-stripmap": drawMap,
    "v-stripmaphist": drawMapHist,
  },
  methods: {
    switchCollapse() {
      this.collapse = !this.collapse;
    },
    clearStatisticsData() {
      this.statisticsData.dummyQty = "";
      this.statisticsData.xOutQty = "";
      this.statisticsData.noDieQty = "";
      this.statisticsData.ngQty = "";
      this.statisticsData.goodQty = "";
    },
    //strip统计页面 查询功能
    queryStripMapSum() {
      // 总计数据清空
      this.clearStatisticsData();
      // Table数据清空
      this.tableData = [];


      if (!this.lotId || this.lotId === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (
        !this.lotId.indexOf(".") > 0 ||
        this.lotId.split(".")[0].length != 11 ||
        this.lotId.split(".")[1].length != 3
      ) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      this.loading = true;
      this.$api.StripMap.QueryStripMapSum(this.lotId).then((result) => {
        const { data } = result;
        if (data.IsOk) {
          if (data.list.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (data.list.length == 0) {
            this.$show.not_find_data();
          }
          this.tableData = data.list;
          this.statisticsData.goodQty = data.statisData.totalGoodQty;
          this.statisticsData.ngQty = data.statisData.totalRejectQty;
          this.statisticsData.noDieQty = data.statisData.totalNoDieQty;
          this.statisticsData.xOutQty = data.statisData.totalXOutQty;
          this.statisticsData.dummyQty = data.statisData.totalDummyQty;

          this.stripEqpInfo = {
            lot_CurrEqpType: data.stripeqpinfo.lot_CurrEqpType,
            lot_CurrModelId: data.stripeqpinfo.lot_CurrModelId,
            lot_CurrPass: data.stripeqpinfo.lot_CurrPass,
            lot_TotalPass: data.stripeqpinfo.lot_TotalPass,
            lot_LotOrderLine: data.stripeqpinfo.lot_LotOrderLine,
            lot_StripEqpId: data.stripeqpinfo.lot_StripEqpId,
          };
        } else {
          this.$show.openFailed(data.Msg);
        }
        this.loading = false;
      })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },
    //整批stripout
    btnStripMapStripManualOut() {
      console.log();
      //判断如果表格没有数据 则返回
      if (this.$refs.xTable.tableData.length == 0) {
        this.$show.openWarning(this.$t('tb_select_recode'));
        return;
      }
      this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
        //'确认修改？'
        if (type === "confirm") {
          let parm = {
            STRIP_ID: this.stripdata.stripid,
            LOT_ID: this.lotId,
            EVENT_USER: this.$storage.user.get().user_id,
            MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
            EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
            CURR_PASS: this.stripEqpInfo.lot_CurrPass,
            TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
            LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine,
            EQP_ID: this.stripEqpInfo.lot_StripEqpId,
            EVENT_NAME: "StripManualOut",
          };
          this.$api.StripMap.StripMapStripManualOut(parm).then((result) => {
            if (result.data.IsOk) {
              this.$show.execSuccess();
              this.queryStripMapSum();
            } else {
              this.$show.openFailed(result.data.Msg);
            }
          });
        }
      });
    },
    //单条stripout
    SingleStripManualOut() {
      var records = this.$refs.xTable.getRadioRecord();
      if (!records) {
        this.$show.openWarning(this.$t('tb_select_recode'));
        return;
      }
      if (records.EVENT_NAME != "StripIn") {
        this.$show.openWarning("只能修改状态为StripIn的基板！");
        return;
      }
      this.$XModal.confirm(this.$t("alert_single_stripout")).then((type) => {
        if (type == 'confirm') {
          this.$api.StripMap.SingleStripMapStripManualOut(this.selectRow.STRIP_ID).then((res) => {
            const { data } = res;
            if (data.IsOk) {
              this.$show.openSuccess(data.Msg);
              this.queryStripMapSum();
            }
            else {
              this.$show.openFailed(data.Msg);
            }
          });
        }
      })
    },
    // 弹框编辑
    editEvent({ row }) {
      this.handleStripidSelected({ row });

      this.selectRow = row;
      this.showEdit = true;
    },
    //双击表格行触发事件
    handleStripidSelected({ row }) {
      this.stripMapLaser = "";
      this.modifyCodeDescs = [];
      let parm = {
        STRIP_ID: row.STRIP_ID,
        MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
        EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
        CURR_PASS: this.stripEqpInfo.lot_CurrPass,
        TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
        LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine,
      };
      this.loading = true;
      this.$api.StripMap.QueryStripMapByStripId(parm)
        .then((result) => {
          const { data } = result;
          if (!result.data.IsOk) {
            this.stripdata = {
              stripid: "",
              eqpId: "",
              modelId: "",
              eqpType: "",
              eventUser: "",
              eventName: "",
              eventTime: "",
              cellGrades: "",
              row: 0,
              column: 0,
              block: 0,
              goodCode: "",
              dummyCode: "",
              colormapping: {},
            };
            this.statisticsData = {
              goodQty: 0,
              dummyQty: 0,
              xOutQty: 0,
              ngQty: 0,
              noDieQty: 0,
            };
            this.$show.openFailed(data.Msg);
            this.loading = false;
            return;
          }
          this.tableData.forEach((item) => {
            if (item.STRIP_ID == row.STRIP_ID) {
              this.$refs.sumTable.setCurrentRow(item);
            }
          });
          this.stripMapLaser = data.stripmaplaser;
          let newModifyCodes = [];
          for (let key in data.modifycodelist) {
            newModifyCodes.push({
              label: key,
              value: data.modifycodelist[key],
            });
          }
          this.modifyCodeDescs = newModifyCodes;
          this.stripdata = {
            eqpId: data.stripMapInfo.EQP_ID,
            modelId: data.stripMapInfo.MODEL_ID,
            eqpType: data.stripMapInfo.EQP_TYPE,
            eventUser: data.stripMapInfo.EVENT_USER,
            eventName: data.stripMapInfo.EVENT_NAME,
            eventTime: data.stripMapInfo.EVENT_TIME,
            colormapping: data.colormapping,

            stripid: data.stripMapInfo.STRIP_ID,
            cellGrades: data.stripMapInfo.CELL_GRADES,
            row: data.stripMapInfo.ROWS,
            column: data.stripMapInfo.COLUMNS,
            block: data.stripMapInfo.BLOCK,
            colormapping: data.colormapping,
            goodCode: data.gooddefectcode,
            dummyCode: data.dummydefectcode,
          };
          this.statisticsData = {
            goodQty: data.goodqty,
            dummyQty: data.dummyqty,
            xOutQty: data.xoutqty,
            ngQty: data.rejectqty,
            noDieQty: data.nodieqty,
          };
          if (data.stripmapInfohist) {
            this.stripMapDatas = [];
            this.stripMapDatas.push({
              stripId: data.stripmapInfohist.STRIP_ID,
              eqpId: data.stripmapInfohist.EQP_ID,
              modelId: data.stripmapInfohist.MODEL_ID,
              eqpType: data.stripmapInfohist.EQP_TYPE,
              eventName: data.stripmapInfohist.EVENT_NAME,
              eventTime: data.stripmapInfohist.EVENT_TIME,
              eventUser: data.stripmapInfohist.EVENT_USER,
              cellGrades: data.stripmapInfohist.CELL_GRADES,
              row: data.stripmapInfohist.ROWS,
              column: data.stripmapInfohist.COLUMNS,
              block: data.stripmapInfohist.BLOCK,
              goodCode: "",
              dummyCode: "",
              rejectCode: "",
              nodieCode: "",
              xoutCode: "",
              colormapping: data.colormapping,
            });
            this.$nextTick(() => {
              console.log(this.stripMapDatas);
              this.stripMapDatas = [];
              // this.$refs.stripmapHistView.initPixi();
            });
          } else {
            this.stripMapDatas = [];
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
      this.loading = false;
    },
    radioChangeEvent({ row }) {
      this.selectRow = row
    },
    clearRadioEvent() {
      this.selectRow = null;
      this.$refs.xTable.clearRadioRow();
    }
  },
};
</script>

<style lang="scss" scoped>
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

.content {
  height: 100%;
  padding: 5px;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}

.dialog-strip {
  width: 100%;
  height: calc(100% - 50px);
  max-height: max-content;
  overflow: scroll;
  background-color: #cccccc;
}

/deep/ .strip-base-list .vxe-table--body-wrapper {
  overflow-y: auto;
  overflow-x: hidden !important;
}
</style>
