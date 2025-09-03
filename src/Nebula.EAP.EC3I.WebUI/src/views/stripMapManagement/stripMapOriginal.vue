<template>
  <!-- Strip来料查询 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData">
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_original_stripId')" field="StripId">
              <template v-slot>
                <vxe-input v-model="formData.StripId" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_original_dateRange')">
              <el-date-picker v-model="formData.DateRange" type="daterange" :clearable="false"
                :range-separator="$t('tg_till')" :start-placeholder="$t('frm_item_strip_original_startTime')"
                :end-placeholder="$t('frm_item_strip_original_endTime')">
              </el-date-picker>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar export custom style="background: #fff; position: absolute;bottom: 0;right: 10px;" ref="toolBar">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('btn_strip_original_query')" @click="queryStripMapOriginal"
                style="margin-right: 10px"></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border align="center" show-overflow resizable keep-source ref="xTable" :highlight-hover-row="true"
        :auto-resize="true" :height="tableHeight" :loading="loading" :data="tableData" :scroll-y="{ gt: -1 }"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }" :export-config="tableExport">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="70" fixed="left"></vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="200"
          fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="120"></vxe-table-column>
        <vxe-table-column field="ORIG_LOCATION" :title="$t('tb_strip_original_origLocation')"
          width="120"></vxe-table-column>
        <vxe-table-column field="ROWS" :title="$t('tb_strip_original_rows')" width="80"></vxe-table-column>
        <vxe-table-column field="COLUMNS" :title="$t('tb_strip_original_columns')" width="80"></vxe-table-column>
        <vxe-table-column field="BLOCK" :title="$t('tb_strip_original_block')" width="80"></vxe-table-column>
        <vxe-table-column field="FILE_NAME" :title="$t('tb_strip_original_fileName')"
          min-width="160"></vxe-table-column>
        <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="120"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')" width="160"></vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" min-width="100"></vxe-table-column>
        <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100"></vxe-table-column>
        <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100"></vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager icon-prev-page="fa fa-angle-left" icon-jump-prev="fa fa-angle-double-left"
        icon-jump-next="fa fa-angle-double-right" icon-next-page="fa fa-angle-right" icon-jump-more="fa fa-ellipsis-h"
        :loading="loading" :current-page="tablePage.currentPage" :page-size="tablePage.pageSize"
        :total="tablePage.totalResult" :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]" style="background: #fff" @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "stripMapOriginal",
  data() {
    return {
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      formData: {
        StripId: this.GLOBAL.stripMapOriginal_stripId,
        StartTime: "",
        EndTime: "",
        DateRange: [new Date().getTime() - 3600 * 1000 * 24 * 365, new Date()],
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
    // this.initialDateRange();
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  methods: {
    //查询功能
    queryStripMapOriginal() {
      let start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;
      var parm = {
        STRIP_ID: this.formData.StripId,
        EVENT_TIME_START: new Date(this.formData.DateRange[0]).Format("yyyy-MM-dd hh:mm:ss"),
        EVENT_TIME_END: new Date(this.formData.DateRange[1]).Format("yyyy-MM-dd hh:mm:ss"),
        START: start,
        PAGE_SIZE: this.tablePage.pageSize,
      };
      this.tableData = [];
      this.loading = true;
      this.$api.StripMap.QueryStripHistListOriginal(parm)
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
        .catch((error) => {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },

    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryStripMapOriginal();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryStripMapOriginal();
    },
  },
};
</script>

<style type="scss" scoped>
.content {
  height: 100%;
  padding: 0px;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}

.el-main {
  overflow: hidden;
}
</style>
