<template>
  <div>
    <!-- wafermapconvert失败查询界面 -->
    <el-row style="background: #fff">
      <el-col :span="12">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item :title="$t('tb_strip_dieTrace_waferId')" field="WAFER_ID" reset-value="">
            <template v-slot>
              <vxe-input style="width:120px;" v-model="searchForm.WAFER_ID" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wmc_fail_path')" field="FAILED_PATH" reset-value="">
            <template v-slot>
              <vxe-input style="width:120px;" v-model="searchForm.FAILED_PATH" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wmc_fail_count')" field="FAILED_COUNT" reset-value="">
            <template v-slot>
              <vxe-input 
                v-model="searchForm.FAILED_COUNT"               
                clearable 
                type="number" 
                min="0"
                style="width:120px;"               
                :placeholder="$t('tg_placeholder_input')">
              </vxe-input>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="12">
        <vxe-toolbar ref="xToolbar" style="padding-right: 10px">
          <template v-slot:tools>
            <vxe-button type="submit" icon="fa fa-search" @click="getTable">{{ $t("a_Query") }}</vxe-button >
            <vxe-button icon="fa fa-repeat" @click="resetEvent">{{ $t("btn_reset") }}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    <vxe-table
      :height="tableHeight"    
      highlight-hover-row
      highlight-current-row
      border
      ref="xTable"
      align="center"
      keep-source: false
      :data="tableData">
      <vxe-table-column field="WAFER_ID" :title="$t('tb_strip_dieTrace_waferId')"></vxe-table-column>
      <vxe-table-column field="CUST_ID" :title="$t('tb_cust_id')"></vxe-table-column>
      <vxe-table-column field="MAPFILE_ID" :title="$t('tb_wmc_mapfile_id')"></vxe-table-column>
      <vxe-table-column field="FAILED_PATH" :title="$t('tb_wmc_fail_path')"></vxe-table-column>
      <vxe-table-column field="FAILED_TIME" :title="$t('tb_wmc_fail_time')"></vxe-table-column>
      <vxe-table-column field="FAILED_REG_ID" :title="$t('tb_wmc_fail_reg_id')"></vxe-table-column>
      <vxe-table-column field="FAILED_REG_DETAIL" :title="$t('tb_wmc_fail_reg_detail')"></vxe-table-column>
      <vxe-table-column field="FAILED_COUNT" :title="$t('tb_wmc_fail_count')"></vxe-table-column>
      <vxe-table-column field="FAILED_LEVEL" :title="$t('tb_wmc_fail_level')"></vxe-table-column>
    </vxe-table>
    <vxe-pager style="background: #fff"
      :loading="loading" 
      :current-page="tablePage.currentPage" 
      :page-size="tablePage.pageSize" 
      :total="tablePage.totalResult" 
      :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
      @page-change="handlePageChange">
    </vxe-pager>
  </div>
</template>
<script>
  export default {
    name: "wmcFailHist",
    data() {
      return {
        loading: false,
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        },
        tableHeight: window.innerHeight - 221,
        searchForm: {
          WAFER_ID: "",
          FAILED_PATH: "",
          FAILED_COUNT: "",
        },
        waferIdList: [],
        failedPathList: [],
        failedCountList: [],
      }
    },
    created() {
      this.$nextTick(() => {
        // 将表格和工具栏进行关联
        const xTable = this.$refs.xTable
        xTable.connect(this.$refs.xToolbar)
      }) 
    }, 
    methods: {  
      resetEvent() { 
        //重置查询条件
        this.$refs.searchForm.reset()
        //查询表单
        this.getTable();
      },
      getTable() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        let waferId = this.searchForm.WAFER_ID??"";
        let failedPath = this.searchForm.FAILED_PATH??"";
        let failedCount = this.searchForm.FAILED_COUNT??"";
        let currentPage = this.tablePage.currentPage;
        let pageSize = this.tablePage.pageSize;
        this.loading = true;
        this.$api.waferMapConvert.getWmcFailedQuery(
          waferId,
          failedPath,
          failedCount,
          currentPage,
          pageSize
        ).then((res) => {
          this.tableData = res.data.List
          this.tablePage.totalResult = res.data.RecordsTotal
          this.loading = false;
          if (res.data.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (res.data.length == 0) {
            this.$show.not_find_data();
          }
        });
      },
      reload() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        return this.getData();
      },
      handlePageChange({ currentPage, pageSize }) {
        this.tablePage.currentPage = currentPage;
        this.tablePage.pageSize = pageSize;
        this.getTable();
      },
    }
  }
</script>
<style scoped></style>