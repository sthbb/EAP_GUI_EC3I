<template>
  <el-container class="content">
    <!-- strip上传失败记录 -->
    <el-header>
      <el-row style="background: #fff">
        <el-col :span="20" height="auto">
          <vxe-form :data="formData">
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_uploadFailHist_lotId')" field="LotId">
              <template v-slot>
                <vxe-input v-model="formData.lotId" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_uploadFailHist_dateRange')">
              <el-date-picker v-model="formData.DateRange" type="daterange" :clearable="false"
                :range-separator="$t('tg_till')" :start-placeholder="
                  $t('frm_item_strip_uploadFailHist_startTime')
                " :end-placeholder="$t('frm_item_strip_uploadFailHist_endTime')">
              </el-date-picker>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar export custom style="background: #fff;position: absolute;bottom: 0;right: 10px" ref="toolBar">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('btn_strip_uploadFailHist_query')"
                @click="queryStripMapUploadFailHist" style="margin-right: 10px"></vxe-button>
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
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="120" fixed="left"></vxe-table-column>
        <vxe-table-column field="ABNORMAL_MSG" :title="$t('tb_abnormal_msg')" min-width="200"></vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="160"></vxe-table-column>
        <vxe-table-column field="ABNORMAL_DESC" :title="$t('tb_strip_sum_eventName')" width="160"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')" width="160"></vxe-table-column>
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
  name: "stripMapUploadFailHist",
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
        EqpType: "",
        ModelId: "",
        EqpId: "",
        lotId: this.GLOBAL.stripMapUploadFailHist_lotId,
        StripId: "",
        CurrPass: "",
        EventName: "",
        StartTime: "",
        EndTime: "",
        DateRange: [new Date().getTime() - 3600 * 1000 * 24 * 365 * 2, new Date()],
      },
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
      eventQueryCondition: {
        enumId: "2DStripModifyEventName",
        defaultFlag: "Label",
      },
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  methods: {
    queryStripMapUploadFailHist() {

      let fDate = new Date(this.formData.DateRange[0]);
      var fDateStr = fDate.Format("yyyyMMddhhmmssSSSSSS");
      let tDate = new Date(this.formData.DateRange[1]);
      var tDateStr = tDate.Format("yyyyMMddhhmmssSSSSSS");

      var parm = {
        STRIP_ID: this.formData.StripId,
        LOT_ID: this.formData.lotId,
        EQP_TYPE: this.formData.EqpType,
        MODEL_ID: this.formData.ModelId,
        EQP_ID: this.formData.EqpId,
        CURR_PASS: this.formData.CurrPass,
        EVENT_TIME_START: fDateStr, //'202002010800000000',//this.formData.DateRange[0],
        EVENT_TIME_END: tDateStr, //'202012140800000000',//this.formData.DateRange[1],
        EVENT_NAME: this.formData.EventName,
        START: (this.tablePage.currentPage - 1) * this.tablePage.pageSize,
        PAGE_SIZE: this.tablePage.pageSize,
      };
      this.tableData = [];
      this.$api.StripMap.QueryStripMapUploadFailHist(parm)
        .then((result) => {
          if (result.data && result.data.list.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (result.data.list.length == 0) {
            this.$show.not_find_data();
          }
          this.tableData = result.data.list;
          this.tablePage.totalResult = result.data.recordsTotal;
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryStripMapUploadFailHist();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryStripMapUploadFailHist();
    },
  },
};
</script>

<style type="scss" scoped>
/* .content {
  height: 100%;
} */

.el-header {
  height: auto !important;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
