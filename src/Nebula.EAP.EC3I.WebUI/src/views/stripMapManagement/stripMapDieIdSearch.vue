<template>
  <!-- strip追溯码查询 -->
  <el-container class="content" direction="vertical">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData">
            <el-row>
              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_dieIdSearch_stripId')" field="StripId">
                <template v-slot>
                  <vxe-input v-model="formData.StripId" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item class="vxe-frm-item-small" :title="$t('frm_item_strip_dieIdSearch_rows')" field="Rows">
                <template v-slot>
                  <vxe-input class="statis-input" v-model="formData.Rows"
                    :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item class="vxe-frm-item-small" :title="$t('frm_item_strip_dieIdSearch_columns')"
                field="Columns">
                <template v-slot>
                  <vxe-input class="statis-input" v-model="formData.Columns"
                    :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>

              <vxe-form-item class="vxe-frm-item-small" :title="$t('frm_item_strip_dieIdSearch_rows')" field="Rows">
                <el-tag type="success" style="min-width:40px">{{ formData.lblRows }}</el-tag>
              </vxe-form-item>
              <vxe-form-item class="vxe-frm-item-small" :title="$t('frm_item_strip_dieIdSearch_columns')"
                field="Columns">
                <el-tag type="success" style="min-width:40px">{{ formData.lblColumns }}</el-tag>
              </vxe-form-item>
              <vxe-form-item class="vxe-frm-item-small" :title="$t('frm_item_strip_dieIdSearch_total')" field="Total">
                <el-tag type="success" style="min-width:40px">{{ formData.lblTotal }}</el-tag>
              </vxe-form-item>
            </el-row>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar custom style="padding:0 5px" ref="toolBar">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('a_Query')" @click="tablePage.currentPage = 1;queryStripMapDieIdSearch()"></vxe-button>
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
        <vxe-table-column field="DIE_ID" :title="$t('tb_strip_dieIdSearch_dieId')" min-width="160"
          fixed="left"></vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_dieIdSearch_stripId')"
          min-width="180"></vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_dieIdSearch_lotId')" min-width="160"></vxe-table-column>
        <vxe-table-column field="STRIP_X" :title="$t('tb_strip_dieIdSearch_stripX')" min-width="100"></vxe-table-column>
        <vxe-table-column field="STRIP_Y" :title="$t('tb_strip_dieIdSearch_stripY')" min-width="100"></vxe-table-column>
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
        ]" @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "stripMapDieIdSearch",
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
        Rows: "",
        Columns: "",
        StripId: this.GLOBAL.stripMapDieIdSearch_stripId,
        DieId: this.GLOBAL.stripMapDieIdSearch_dieId, // '7E400101090202'
        lblRows: "",
        lblColumns: "",
        lblTotal: "",
      },
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      submitLoading: false,
      tableHeight: "100%"
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  methods: {
    //查询事件
    queryStripMapDieIdSearch() {
      if (this.formData.StripId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_strip_map_dieIdSearch_001")); //"请输入基板编号"
        return;
      }

      this.formData.lblRows = "";
      this.formData.lblColumns = "";
      this.formData.lblTotal = "";

      this.tableData = [];
      this.loading = true;
      this.$api.StripMap.QueryStripMapDieIdSearch(
        this.formData.StripId,
        this.formData.Rows,
        this.formData.Columns,
        (this.tablePage.currentPage - 1) * this.tablePage.pageSize,
        this.tablePage.pageSize
      ).then((result) => {
        if (result.data.IsOk) {
          if (result.data && result.data.list.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (result.data.list.length == 0) {
            this.$show.not_find_data();
          }
          this.tableData = result.data.list;
          this.tablePage.totalResult = result.data.recordsTotal;
          this.formData.lblRows = result.data.lb_row;
          this.formData.lblColumns = result.data.lb_column;
          this.formData.lblTotal = result.data.lb_total;
        } else {
          this.$show.openFailed(result.data.Msg);
        }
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
      this.queryStripMapDieIdSearch();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryStripMapDieIdSearch();
    },
  },
};
</script>

<style lang="scss" scoped>
.content {
  height: 100%;
  padding: 5px;
}

.el-main,
.el-footer,
.el-header {
  padding: 0;
}
</style>
