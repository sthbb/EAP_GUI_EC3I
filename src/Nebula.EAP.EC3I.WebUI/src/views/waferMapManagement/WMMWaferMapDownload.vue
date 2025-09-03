<template>
  <!-- 远程下载 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData" style="padding: 0 5px" align="center">
            <el-row class="rowRowHeight">
              <vxe-form-item
                class="vxe-frm-item"
                :title="$t('frm_item_wafer_download_lotId')"
                field="LotId"
              >
                <template v-slot>
                  <vxe-input
                    v-model="formData.LotId"
                    :placeholder="$t('tg_placeholder_input')"
                  ></vxe-input>
                </template>
              </vxe-form-item>
            </el-row>
            <el-row class="rowRowHeight">
              <vxe-form-item
                class="vxe-frm-item"
                :title="$t('frm_item_wafer_download_eqpId')"
                field="EqpId"
              >
                <template v-slot>
                  <vxe-input
                    v-model="formData.EqpId"
                    :placeholder="$t('tg_placeholder_input')"
                  ></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item class="vxe-frm-item">
                <template v-slot>
                  <vxe-button
                    type="button"
                    status="success"
                    :content="$t('btn_wafer_download_download')"
                    @click="downloadWaferMapDownload"
                    style="margin: 0 10px"
                  ></vxe-button>
                </template>
              </vxe-form-item>
            </el-row>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar
            ref="toolBar"
            custom
            style="position: absolute; bottom: 0; right: 5px"
          >
            <template v-slot:tools>
              <vxe-button
                icon="fa fa-search"
                :content="$t('a_Query')"
                @click="queryWaferMapDownload"
              ></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table
        border
        show-overflow
        highlight-hover-row
        highlight-current-row
        resizable
        keep-source
        ref="xTable"
        :auto-resize="true"
        :height="tableHeight"
        :loading="loading"
        :data="tableData"
        :scroll-y="{ gt: -1 }"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }"
        :export-config="tableExport"
        @current-change="currentChangeEvent"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
          fixed="left"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="WAFER_ID"
          :title="$t('tb_wafer_lotLinkWafer_waferId')"
          width="120"
          fixed="left"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="CUST_ID"
          :title="$t('tb_wafer_lotLinkWafer_custId')"
          width="80"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="FNLOC"
          :title="$t('tb_wafer_lotLinkWafer_fnLoc')"
          width="130"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ROWCT"
          :title="$t('tb_wafer_lotLinkWafer_rowCt')"
          width="80"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="COLCT"
          :title="$t('tb_wafer_lotLinkWafer_colCt')"
          width="100"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="PRDCT"
          :title="$t('tb_wafer_lotLinkWafer_prdCt')"
          width="100"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="LOT_ID"
          :title="$t('tb_wafer_lotLinkWafer_lotId')"
          width="100"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="DEVICE_ID"
          :title="$t('tb_wafer_lotLinkWafer_devuceId')"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="MAPFILE_ID"
          :title="$t('tb_wafer_lotLinkWafer_mapFileId')"
          min-width="300"
        ></vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager
        icon-prev-page="fa fa-angle-left"
        icon-jump-prev="fa fa-angle-double-left"
        icon-jump-next="fa fa-angle-double-right"
        icon-next-page="fa fa-angle-right"
        icon-jump-more="fa fa-ellipsis-h"
        :loading="loading"
        :current-page="tablePage.currentPage"
        :page-size="tablePage.pageSize"
        :total="tablePage.totalResult"
        :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]"
        style="background: #fff"
        @page-change="handlePageChange"
      >
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "WMMWaferMapDownload",
  data() {
    return {
      // activeName: 'first',
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      lstDefectCodeColor: [],
      formData: {
        LotId: this.GLOBAL.WMMWaferMapDownload_lotId,
        EqpId: "",
      },
      rowData: {
        WAFER_ID: "",
        CUST_ID: "",
        EQP_ID: "",
        DEVICE_ID: "",
        LOT_ID: "",
        FNLOC: "",
        ROWCT: "",
        COLCT: "",
        PRDCT: "",
        EVENT_TIME: "",
        BIN_LIST: "",
      },
      todayStr: "",
      todayStrEnd: "",
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      submitLoading: false,
      selectRow: null,
      showEdit: false,
      tableHeight: "100%",
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  methods: {
    queryWaferMapDownload() {
      if (this.formData.LotId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_download_001")); //"请输入查询的批次号"
        return;
      }

      let currPage = this.tablePage.currentPage;
      let start = 0;
      if (currPage === 1) start = 0;
      if (currPage > 1)
        start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      this.tableData = [];
      this.loading = true;
      this.$api.WaferMap.QueryWaferMapDownload(
        this.formData.LotId,
        start,
        this.tablePage.pageSize
      )
        .then((result) => {
          if (result.data && result.data.list.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (result.data.list.length == 0) {
            this.$show.not_find_data();
          }
          this.tableData = result.data.list;
          this.tablePage.totalResult = result.data.recordsTotal;
          this.loading = false;
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },

    downloadWaferMapDownload() {
      let downloadRow = this.$refs.xTable.getCurrentRecord();

      if (!downloadRow) {
        this.$show.openWarning(this.$t("alert_wafer_map_download_002")); //"请选择需要下载的WaferMap"
        return;
      }

      if (this.formData.EqpId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_download_003")); //"请输入设备名称"
        return;
      }

      let waferId = downloadRow.WAFER_ID;
      let eqId = this.formData.EqpId;

      this.$XModal
        .confirm(this.$t("alert_wafer_map_download_004"))
        .then((type) => {
          //'确认下载WaferMap到机台?'
          if (type === "confirm") {
            this.loading = true;
            this.$api.WaferMap.DownloadWaferMapDownload(waferId, eqId)
              .then((result) => {
                if (result.data.IsOk == true) {
                  this.$show.execSuccess();
                } else if (result.data.IsOk == false) {
                  this.$show.openFailed(result.data.Msg);
                }
                this.loading = false;
              })
              .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
              });
          }
        });
    },

    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryWaferMapDownload();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryWaferMapDownload();
    },
    currentChangeEvent({ row }) {
      Object.assign(this.rowData, row);
    },
    getCurrentEvent() {
      this.$XModal.alert(JSON.stringify(this.$refs.xTable.getCurrentRecord()));
    },
  },
};
</script>

<style type="scss" scoped>
.wafer-map-download-container .wafer-map-download-header {
  height: auto !important;
}
.wafer-map-download-container
  .wafer-map-download-header
  .vxe-frm-item-narrow
  .count-input {
  width: auto !important;
}

.wafer-map-download-container
  .wafer-map-download-header
  .vxe-frm-item-wide
  .content-input {
  width: 300px !important;
}

.wafer-map-download-container
  .wafer-map-download-header
  .vxe-frm-item-middle
  .content-input {
  width: 220px !important;
}

.wafer-map-download-container .wafer-map-download-header .rowRowHeight {
  height: 50px !important;
  display: flex;
  align-items: center;
}

.wafer-map-download-container .wafer-map-download-main .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
}

.wafer-map-download-container .vxe-frm-item-wide >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.wafer-map-download-container .vxe-frm-item-narrow >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.wafer-map-download-container .vxe-frm-item-middle >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.content {
  height: 100%;
}
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
