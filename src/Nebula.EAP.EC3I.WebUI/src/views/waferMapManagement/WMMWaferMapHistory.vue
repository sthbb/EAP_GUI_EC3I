<template>
  <!-- 历史记录 -->
  <el-container class="content">
    <el-header height="auto">
      <!-- <el-row class="rowRowHeight"> -->
      <el-row style="background: #fff">
        <el-col :span="20">
          <el-row>
            <vxe-form :data="formData" style="padding: 5px">
              <vxe-form-item
                :title="$t('frm_item_wafer_history_waferId')"
                field="WaferId"
              >
                <template v-slot>
                  <vxe-input
                    v-model="formData.WaferId"
                    :placeholder="$t('frm_item_placeholder_txt')"
                  ></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_wafer_history_custId')"
                field="CustId"
              >
                <template v-slot>
                  <vxe-input
                    v-model="formData.CustId"
                    :placeholder="$t('frm_item_placeholder_txt')"
                  ></vxe-input>
                </template>
              </vxe-form-item>
            </vxe-form>
          </el-row>
          <el-row>
            <vxe-form :data="rowData" style="padding: 5px">
              <vxe-form-item
                class="vxe-frm-item-wide"
                :title="$t('frm_item_wafer_history_waferId')"
                field="WAFER_ID"
              >
                <template v-slot>
                  <vxe-input
                    class="content-input"
                    v-model="rowData.WAFER_ID"
                    disabled
                    style="width: 180px"
                  ></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item
                class="vxe-frm-item-narrow"
                :title="$t('frm_item_wafer_history_custId')"
                field="CUST_ID"
              >
                <template v-slot>
                  <vxe-input
                    class="count-input"
                    v-model="rowData.CUST_ID"
                    disabled
                    style="width: 180px"
                  ></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item
                class="vxe-frm-item-narrow"
                :title="$t('frm_item_wafer_history_rowCt')"
                field="ROWCT"
              >
                <template v-slot>
                  <vxe-input
                    class="count-input"
                    v-model="rowData.ROWCT"
                    disabled
                    style="width: 100px"
                  ></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item
                class="vxe-frm-item-narrow"
                :title="$t('frm_item_wafer_history_colCt')"
                field="COLCT"
              >
                <template v-slot>
                  <vxe-input
                    class="count-input"
                    v-model="rowData.COLCT"
                    disabled
                    style="width: 100px"
                  ></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item
                class="vxe-frm-item-narrow"
                :title="$t('frm_item_wafer_history_prdCt')"
                field="PRDCT"
              >
                <template v-slot>
                  <vxe-input
                    class="count-input"
                    v-model="rowData.PRDCT"
                    disabled
                    style="width: 180px"
                  ></vxe-input>
                </template>
              </vxe-form-item>
            </vxe-form>
          </el-row>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar
            ref="toolBar"
            custom
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template v-slot:tools>
              <vxe-button
                icon="fa fa-search"
                :content="$t('a_Query')"
                @click="queryWaferMapHistory"
              ></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>

      <!-- </el-row> -->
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
        :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false, }" 
        :export-config="tableExport" 
        @current-change="currentChangeEvent">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left" align="center"></vxe-table-column>
        <vxe-table-column field="WAFER_ID" :title="$t('tb_wafer_history_waferId')" width="120" fixed="left" align="center"></vxe-table-column>
        <vxe-table-column field="VERSION" :title="$t('tb_version')" width="100" align="center"></vxe-table-column>
        <vxe-table-column field="CUST_ID" :title="$t('tb_wafer_history_custId')" width="80" align="center"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_wafer_history_eqpId')" width="80" align="center"></vxe-table-column>
        <vxe-table-column field="FNLOC" :title="$t('tb_wafer_history_fnLoc')" width="130" align="center"></vxe-table-column>
        <vxe-table-column field="ORLOC" :title="$t('tb_wafer_history_orLoc')" width="130" align="center"></vxe-table-column>
        <vxe-table-column field="PRAXI" :title="$t('tb_wafer_history_praxi')" width="100" align="center"></vxe-table-column>
        <vxe-table-column field="BCEQU" :title="$t('tb_wafer_history_bcequ')" width="200" align="center"></vxe-table-column>
        <vxe-table-column field="NULBC" :title="$t('tb_wafer_history_nulbc')" width="100" align="center"></vxe-table-column>
        <vxe-table-column field="ROWCT" :title="$t('tb_wafer_history_rowCt')" width="80" align="center"></vxe-table-column>
        <vxe-table-column field="COLCT" :title="$t('tb_wafer_history_colCt')" width="100" align="center"></vxe-table-column>
        <vxe-table-column field="PRDCT" :title="$t('tb_wafer_history_prdCt')" width="100" align="center"></vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_wafer_history_lotId')" width="100" align="center"></vxe-table-column>
        <vxe-table-column field="DEVICE_ID" :title="$t('tb_wafer_history_devuceId')" width="120" align="center"></vxe-table-column>
        <vxe-table-column field="MAPFILE_ID" :title="$t('tb_wafer_history_mapFileId')" width="200" align="center"></vxe-table-column>
        <vxe-table-column field="EVENT_USER" :title="$t('tb_wafer_history_eventUser')" width="120" align="center"></vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_wafer_history_eventName')" width="160" align="center"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_wafer_history_eventTime')" width="160" align="center"></vxe-table-column>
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
        :layouts="[ 'PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total', ]"
        style="background: #fff"
        @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "WMMWaferMapHistory",
  data() {
    return {
      activeName: "first",
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      lstDefectCodeColor: [],
      formData: {
        WaferId: "W7NC9UG",
        CustId: "LSN",
      },
      rowData: {
        WAFER_ID: "",
        CUST_ID: "",
        ROWCT: "",
        COLCT: "",
        PRDCT: "",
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
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  methods: {
    queryWaferMapHistory() {
      if (this.formData.WaferId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_history_001")); //"请输入查询的芯片号"
        return;
      }
      if (this.formData.CustId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_002")); //"请输入查询的客户代码"
        return;
      }
      let currPage = this.tablePage.currentPage;
      let start = 0;
      if (currPage === 1) start = 0;
      if (currPage > 1)
        start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      this.tableData = [];
      this.loading = true;
      this.$api.WaferMap.QueryWaferMapHistory(
        this.formData.WaferId,
        this.formData.CustId,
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
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryWaferMapHistory();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryWaferMapHistory();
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
.wafer-map-history-container .vxe-frm-item-wide >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.wafer-map-history-container .vxe-frm-item-narrow >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.wafer-map-history-container .vxe-frm-item-middle >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.vxe-form--item {
  padding: 0;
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
