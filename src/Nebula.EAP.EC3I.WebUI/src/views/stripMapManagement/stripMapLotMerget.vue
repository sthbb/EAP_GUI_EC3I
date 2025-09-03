<template>
  <!-- Strip批次变更 -->
  <el-container class="content">
    <el-row style="width: 100%">
      <el-col :span="12" style="height: 100%;padding-right: 5px;">
        <el-container style="height: 99%">
          <el-header height="auto">
            <vxe-toolbar ref="toolbarLeft" custom style="background: #fff;padding: 0 5px;">
              <template v-slot:buttons>
                <vxe-form>
                  <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_lotMerget_Lot_left')" field="LotId">
                    <template v-slot>
                      <vxe-input v-model="lotIdFrom" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item>
                    <template v-slot>
                      <vxe-button type="button" status="primary" icon="vxe-icon--arrow-right"
                        :content="$t('btn_strip_lotMerget_sglMerget')" @click="sglMergetEvent"></vxe-button>
                      <vxe-button type="button" status="primary" icon="vxe-icon--d-arrow-right"
                        :content="$t('btn_strip_lotMerget_allMerget')" @click="allMergetEvent"></vxe-button>
                    </template>
                  </vxe-form-item>
                </vxe-form>
              </template>
              <template v-slot:tools>
                <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStripMapLotMergetLeft">
                </vxe-button>
              </template>
            </vxe-toolbar>
          </el-header>
          <el-main>
            <vxe-table border resizable keep-source highlight-current-row ref="xTableLeft" :highlight-hover-row="true"
              :auto-resize="true" :height="tableHeight" :loading="loadingLeft" :data="tableDataLeft"
              :scroll-y="{ gt: -1 }" :toolbar="{
  id: 'toolbarMenu',
  refresh: true,
  export: true,
  zoom: true,
}" @radio-change="radioChangeEvent" align="center" show-overflow="tooltip">
              <vxe-table-column type="radio" width="50" fixed="left">
                <template v-slot:header>
                  <vxe-button type="text" @click="clearRadioRowEevnt" :disabled="!selectRow">{{ $t("tb_btn_cancel") }}
                  </vxe-button>
                </template>
              </vxe-table-column>
              <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left">
              </vxe-table-column>
              <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" min-width="165"
                fixed="left"></vxe-table-column>
              <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="160"></vxe-table-column>
              <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="120"></vxe-table-column>
              <vxe-table-column field="GOOD_QTY" :title="$t('tb_strip_sum_goodQty')" width="100"></vxe-table-column>
              <vxe-table-column field="DUMMY_QTY" :title="$t('tb_strip_sum_dummyQty')" width="100"></vxe-table-column>
              <vxe-table-column field="REJECT_QTY" :title="$t('tb_strip_sum_ngQty')" width="100"></vxe-table-column>
              <vxe-table-column field="X_OUT_QTY" :title="$t('tb_strip_sum_xOutQty')" width="100"></vxe-table-column>
              <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100"></vxe-table-column>
              <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100"></vxe-table-column>
              <vxe-table-column field="EQP_TYPE" :title="$t('tb_strip_sum_currStation')" width="120"></vxe-table-column>
              <vxe-table-column field="FILE_NAME" :title="$t('FILE_NAME_Label')" width="160"></vxe-table-column>
              <vxe-table-column field="MES_STATE" :title="$t('tb_strip_sum_mesState')" width="160"></vxe-table-column>
              <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="120"></vxe-table-column>
              <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" width="120">
              </vxe-table-column>
              <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')"
                min-width="160"></vxe-table-column>
            </vxe-table>
          </el-main>
        </el-container>
      </el-col>

      <el-col :span="12" style="height: 100%">
        <el-container style="height: 99%">
          <el-header height="auto">
            <vxe-toolbar ref="toolbarRight" custom style="background: #fff;padding: 0 5px;">
              <template v-slot:buttons>
                <vxe-form>
                  <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_lotMerget_Lot_right')" field="LotId">
                    <vxe-input v-model="lotIdTo" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                  </vxe-form-item>
                </vxe-form>
              </template>
              <template v-slot:tools>
                <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStripMapLotMergetRight">
                </vxe-button>
              </template>
            </vxe-toolbar>
          </el-header>
          <el-main>
            <vxe-table border align="center" resizable keep-source highlight-current-row ref="xTableRight"
              :highlight-hover-row="true" :auto-resize="true" :height="tableHeight" :loading="loadingRight"
              :data="tableDataRight" show-overflow="tooltip" :scroll-y="{ gt: -1 }" :toolbar="{
  id: 'toolbarMenu',
  refresh: true,
  export: true,
  zoom: true,
}">
              <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left">
              </vxe-table-column>
              <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" fixed="left"
                width="165"></vxe-table-column>
              <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="160"></vxe-table-column>
              <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" sortable
                width="120"></vxe-table-column>
              <vxe-table-column field="GOOD_QTY" :title="$t('tb_strip_sum_goodQty')" width="100"></vxe-table-column>
              <vxe-table-column field="DUMMY_QTY" :title="$t('tb_strip_sum_dummyQty')" width="100"></vxe-table-column>
              <vxe-table-column field="REJECT_QTY" :title="$t('tb_strip_sum_ngQty')" width="100"></vxe-table-column>
              <vxe-table-column field="X_OUT_QTY" :title="$t('tb_strip_sum_xOutQty')" width="100"></vxe-table-column>
              <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100"></vxe-table-column>
              <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100"></vxe-table-column>
              <vxe-table-column field="EQP_TYPE" :title="$t('tb_strip_sum_currStation')" width="120"></vxe-table-column>
              <vxe-table-column field="FILE_NAME" :title="$t('FILE_NAME_Label')" width="160"></vxe-table-column>
              <vxe-table-column field="MES_STATE" :title="$t('tb_strip_sum_mesState')" width="160"></vxe-table-column>
              <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="120"></vxe-table-column>
              <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" width="120"></vxe-table-column>
              <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')"
                min-width="160"></vxe-table-column>
            </vxe-table>
          </el-main>
        </el-container>
      </el-col>
    </el-row>
  </el-container>
</template>

<script>
export default {
  name: "stripMapLotMerget",
  data() {
    return {
      lotIdFrom: this.GLOBAL.stripMapLotMerget_leftLotId, //源批次编号
      lotIdTo: this.GLOBAL.stripMapLotMerget_rightLotId,//目标批次编号
      loadingLeft: false,
      loadingRight: false,
      tableDataLeft: [],
      tableDataRight: [],
      selectRow: null,
      tableHeight: "100%",
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTableLeft.connect(this.$refs.toolbarLeft)
      this.$refs.xTableRight.connect(this.$refs.toolbarRight)
    })
  },

  methods: {
    //查询左表的数据
    queryStripMapLotMergetLeft() {
      // Table数据清空
      this.tableDataLeft = [];
      this.selectRow = null;

      if (!this.lotIdFrom || this.lotIdFrom === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (
        !this.lotIdFrom.indexOf(".") > 0 ||
        this.lotIdFrom.split(".")[0].length != 11 ||
        this.lotIdFrom.split(".")[1].length != 3
      ) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      this.loadingLeft = true;
      this.$api.StripMap.QueryStripMapLotMerget(this.lotIdFrom)
        .then((result) => {
          if (result) {
            if (result.data && result.data.recordsTotal > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.recordsTotal == 0) {
              this.$show.not_find_data();
            }
            console.log(result);
            this.tableDataLeft = result.data.list;
            this.loadingLeft = false;
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loadingLeft = false;
        });
    },
    //查询右表的数据
    queryStripMapLotMergetRight() {
      // Table数据清空
      this.tableDataRight = [];

      if (!this.lotIdTo || this.lotIdTo === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (
        !this.lotIdTo.indexOf(".") > 0 ||
        this.lotIdTo.split(".")[0].length != 11 ||
        this.lotIdTo.split(".")[1].length != 3
      ) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      this.loadingRight = true;
      this.$api.StripMap.QueryStripMapLotMerget(this.lotIdTo).then((result) => {
        if (result.data && result.data.recordsTotal > 0) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.tableDataRight = result.data.list;
        } else if (result.data.recordsTotal == 0) {
          this.$show.not_find_data();
        }
        this.loadingRight = false;
      })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loadingRight = false;
        });
    },
    //单选按钮改变事件
    radioChangeEvent({ row, $rowIndex }) {
      this.selectRow = row;
      this.$refs.xTableLeft.setCurrentRow(this.tableDataLeft[$rowIndex]);
    },
    //清除单选选中行事件
    clearRadioRowEevnt() {
      this.selectRow = null;
      this.$refs.xTableLeft.clearRadioRow();
      this.$refs.xTableLeft.setCurrentRow(null);
      this.$refs.xTableLeft.setRadioRow(null);
    },

    // 20201105 checkBox和currentRow Highlight  //--END
    //单条变更
    sglMergetEvent() {

      if (!this.lotIdFrom || this.lotIdFrom === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (!this.lotIdFrom.indexOf(".") > 0 || this.lotIdFrom.split(".")[0].length != 11 || this.lotIdFrom.split(".")[1].length != 3) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      if (!this.lotIdTo || this.lotIdTo === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (!this.lotIdTo.indexOf(".") > 0 || this.lotIdTo.split(".")[0].length != 11 || this.lotIdTo.split(".")[1].length != 3) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      if (this.lotIdTo === this.lotIdFrom) {
        this.$show.openWarning(this.$t("alert_strip_map_lotMerget_005")); // "变更前后LOT_ID相同"
        return;
      }

      let fromRow = this.selectRow;
      if (!fromRow || !fromRow.STRIP_ID || fromRow.STRIP_ID === "" || !fromRow.LOT_ID || fromRow.LOT_ID === "") {
        this.$show.openWarning(this.$t("alert_strip_map_lotMerget_003")); //"请在左侧选择所需变更的行数据"
        return;
      }

      this.$XModal
        .confirm(this.$t("alert_strip_map_lotMerget_004"))
        .then((type) => {
          //'确认将左边数据的LOT_ID变更为右边的LOT_ID?'
          if (type === "confirm") {
            this.loading = true;

            // Todo 20201216 后台数据更新待完成
            this.$api.StripMap.StripLotMerge(fromRow.LOT_ID, fromRow.STRIP_ID, this.lotIdTo).then((result) => {
              if (result) {
                if (result.data.IsOk == true) {
                  this.$show.execSuccess();
                  this.queryStripMapLotMergetLeft();
                  this.queryStripMapLotMergetRight();
                } else if (result.data.IsOk == false) {
                  this.$show.openFailed(result.data.Msg);
                }
                this.loading = false;
              }
            })
              .catch(function (error) {
                this.$show.openFailed(error);
                this.loading = false;
              });
          }
        });
    },
    //全部变更
    allMergetEvent() {
      //判断左表中是否有数据
      if (this.$refs.xTableLeft.tableData.length == 0) {
        this.$show.openWarning(this.$t('tb_no_data_no_export'));
        return;
      }
      if (!this.lotIdFrom || this.lotIdFrom === "" || !this.lotIdTo || this.lotIdTo === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (!this.lotIdFrom.indexOf(".") > 0 || this.lotIdFrom.split(".")[0].length != 11 || this.lotIdFrom.split(".")[1].length != 3) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      if (!this.lotIdTo.indexOf(".") > 0 || this.lotIdTo.split(".")[0].length != 11 || this.lotIdTo.split(".")[1].length != 3) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      if (this.lotIdTo === this.lotIdFrom) {
        this.$show.openWarning(this.$t("alert_strip_map_lotMerget_005")); // "变更前后LOT_ID相同"
        return;
      }

      this.$XModal
        .confirm(this.$t("alert_strip_map_lotMerget_006"))
        .then((type) => {
          //'确认将左边所有数据的LOT_ID变更为右边的LOT_ID?'
          if (type === "confirm") {
            this.loading = true;

            // Todo 20201216 后台数据更新待完成
            this.$api.StripMap.StripLotMergeAll(this.lotIdFrom, this.lotIdTo).then((result) => {
              if (result) {
                if (result.data.IsOk == true) {
                  this.$show.execSuccess();
                  this.queryStripMapLotMergetLeft();
                  this.queryStripMapLotMergetRight();
                } else if (result.data.IsOk == false) {
                  this.$show.openFailed(result.data.Msg);
                }
                this.loading = false;
              }
            })
              .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
              });
          }
        });
    },
  },
};
</script>

<style type="scss" scoped>
.content {
  height: 100%;
  padding: 0;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
