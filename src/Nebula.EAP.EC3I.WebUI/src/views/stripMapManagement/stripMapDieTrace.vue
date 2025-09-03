<template>
  <!-- Strip单颗追溯 -->
  <el-container class="content" direction="vertical">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData">
            <el-row>
              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_dieTrace_custId')">
                <vxe-select v-model="formData.CustId" placeholder="ALL">
                  <vxe-option v-for="custId in custIdList" :key="custId.value" :value="custId.value"
                    :label="custId.label"></vxe-option>
                </vxe-select>
              </vxe-form-item>
              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_dieTrace_dieId')" field="DieId">
                <template v-slot>
                  <vxe-input v-model="formData.DieId" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>
            </el-row>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar export custom style="padding: 0 5px" ref="toolBar">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('btn_strip_dieTrace_query')" @click="tablePage.currentPage = 1; queryStripMapDieTrace()"
                style="margin-right: 10px"></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border show-overflow resizable keep-source ref="xTable" :highlight-hover-row="true"
        :height="tableHeight" :loading="loading" :data="tableData" :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }" :export-config="tableExport" header-align="center" align="center">
        <vxe-table-column type="seq" align="center" :title="$t('tb_menu_index')" width="60"
          fixed="left"></vxe-table-column>
        <vxe-table-column field="DIE_ID" :title="$t('tb_strip_dieTrace_dieId')" width="140"
          fixed="left"></vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_dieTrace_stripId')" width="180"></vxe-table-column>
        <vxe-table-column field="SUBSTRATE_ID" :title="$t('tb_strip_dieTrace_substrateId')"
          width="120"></vxe-table-column>
        <!-- <vxe-table-column field="MK_EQP_ID" :title="$t('tb_strip_dieTrace_mkEqpId')" width="120"></vxe-table-column> -->
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_dieTrace_lotId')" width="160"></vxe-table-column>
        <!-- <vxe-table-column field="SMT_EQP_ID" :title="$t('tb_strip_dieTrace_smtEqpId')" width="120"></vxe-table-column> -->
        <!-- <vxe-table-column field="CP_LOT" :title="$t('tb_strip_dieTrace_cpLot')" width="100"></vxe-table-column> -->
        <!-- <vxe-table-column field="CP_TYPE" :title="$t('tb_strip_dieTrace_cpType')" width="120"></vxe-table-column> -->
        <vxe-table-column field="WAFER_TYPE" :title="$t('tb_strip_dieTrace_waferType')" width="200"></vxe-table-column>
        <vxe-table-column field="WAFER_LOT" :title="$t('tb_strip_dieTrace_waferLot')" width="120"></vxe-table-column>
        <vxe-table-column field="WAFER_ID" :title="$t('tb_strip_dieTrace_waferId')" width="140"></vxe-table-column>
        <vxe-table-column field="DB_EQP_ID" :title="$t('tb_strip_dieTrace_dbEqpId')" width="120"></vxe-table-column>
        <vxe-table-column field="DB_CURR_PASS" :title="$t('tb_strip_dieTrace_dbCurrPass')"
          width="120"></vxe-table-column>
        <vxe-table-column field="DB_TOTAL_PASS" :title="$t('tb_strip_dieTrace_dbTotalPass')"
          width="120"></vxe-table-column>
        <vxe-table-column field="WAFER_X" :title="$t('tb_strip_dieTrace_waferX')" width="100"></vxe-table-column>
        <vxe-table-column field="WAFER_Y" :title="$t('tb_strip_dieTrace_waferY')" width="100"></vxe-table-column>
        <vxe-table-column field="STRIP_BLOCK" :title="$t('tb_strip_dieTrace_stripBlock')"
          width="100"></vxe-table-column>
        <vxe-table-column field="STRIP_X" :title="$t('tb_strip_dieTrace_stripX')" width="100"></vxe-table-column>
        <vxe-table-column field="STRIP_Y" :title="$t('tb_strip_dieTrace_stripY')" width="100"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_dieTrace_eventTime')" width="160"></vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager :loading="loading" :current-page="tablePage.currentPage" :page-size="tablePage.pageSize"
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
  name: "stripMapDieTrace",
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
        CustId: this.GLOBAL.stripMapDieTrace_custId,
        DieId: this.GLOBAL.stripMapDieTrace_dieId, // '7E400101090202'
      },
      custIdList: [],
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
    this.getWaferMapCustID();
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  methods: {
    //获取客户代码
    getWaferMapCustID() {
      this.custIdList = [];
      this.custIdList.push({ value: "", label: "ALL" });
      this.$api.StripMap.GetWaferMapCustID()
        .then((result) => {
          result.data.forEach((item) => {
            this.custIdList.push({
              value: item.CUST_ID,
              label: item.CUST_ID,
            });
          });
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    //查询事件
    queryStripMapDieTrace() {
      if (this.formData.DieId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_strip_map_dieTrace_001")); //"请输入追溯编号"
        return;
      }
      let start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      this.tableData = [];
      this.loading = true;
      this.$api.StripMap.QueryStripMapDieTrace(
        this.formData.DieId,
        this.formData.CustId,
        start,
        this.tablePage.pageSize
      ).then((result) => {
        if (result.data.IsOk == true) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
        } else if (result.data.IsOk == false) {

          if (result.data.Msg === '未查找到对应基板号，请确认ID是否存在!') {
            this.loading = false;
            this.$show.openWarning(this.$t("alert_strip_dieTrace_01"));
          }
          else {
            this.loading = false;
            this.$show.openFailed(this.$t("Not_Find_Data"));
          }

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
    //数据导出功能，可以在前端增加按钮使用该方法（目前是使用组件自带的导出数据方法）
    exportStripMapDieTrace() {
      if (this.formData.DieId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_strip_map_dieTrace_001")); //"请输入追溯编号"
        return;
      }

      let start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      this.tableData = [];
      this.loading = true;
      this.$api.StripMap.ExportStripMapDieTrace(
        this.formData.DieId,
        this.formData.CustId,
        start,
        this.tablePage.pageSize
      ).then((result) => {
        this.tableData = result.data.list;
        this.tablePage.totalResult = result.data.recordsTotal;
        //增加导出
        this.$refs.xTable.exportData({
          type: "csv",
          data: result.data.list,
        });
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
      this.queryStripMapDieTrace();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryStripMapDieTrace();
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
