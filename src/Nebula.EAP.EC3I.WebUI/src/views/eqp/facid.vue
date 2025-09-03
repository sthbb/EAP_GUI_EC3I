<template>
  <el-container class="content">
    <!-- 厂别管理 -->
    <el-header height="auto">
      <vxe-toolbar custom style="background: #fff; padding: 0 5px" ref="toolbar">
        <!-- 设备工站 -->
        <template v-slot:buttons>
          <span>{{ $t("tb_FAC_ID") }}</span>
          <el-select size="small" v-model="searchForm.FAC_ID" clearable :placeholder="$t('please_choose')"
            style="margin-right: 20px">
            <el-option v-for="item in facIdList" :key="item" :label="item" :value="item">
            </el-option>
          </el-select>
        </template>
        <template v-slot:tools>
          <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
            $t("a_Query")
          }}</vxe-button>
          <vxe-button @click="insertEvent" icon="fa fa-plus" square>{{
            $t("a_add")
          }}</vxe-button>
        </template>
      </vxe-toolbar>
    </el-header>
    <el-main style="height: 100%">
      <vxe-table border resizable align="center" auto-resize keep-source ref="xTable" :highlight-hover-row="true"
        height="100%" :toolbar-config="{
          id: 'toolbarFACINFO',
          refresh: true,
          export: true,
          zoom: true,
        }" :edit-rules="validRules" :edit-config="{
  trigger: 'manual',
  mode: 'row',
  showStatus: true,
  autoClear: false,
}" :data="tableData">
        <!-- 序号 -->
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
        <!-- 工厂名 -->
        <vxe-table-column field="FAC_ID" :title="$t('FAC_ID_Label')"
          :edit-render="{ name: '$input', attrs: { disabled: !typeEnabled } }" width="140"
          fixed="left"></vxe-table-column>
        <!-- 说明 -->
        <vxe-table-column field="FAC_DESC" :title="$t('DESC_Label')" :edit-render="{ name: '$input' }" width="200"
          fixed="left"></vxe-table-column>
        <!-- 工厂种类 -->
        <vxe-table-column field="FAC_TYPE" :title="$t('FAC_TYPE_Label')" :edit-render="{ name: '$input' }" width="120"
          fixed="left"></vxe-table-column>
        <!--分部ID-->
        <vxe-table-column field="SITE_ID" :title="$t('SITE_ID_Label')" :edit-render="{ name: '$input' }" width="120"
          fixed="left"></vxe-table-column>
        <!--数据编辑状态-->
        <vxe-table-column field="EDIT_STATE" :title="$t('EDIT_STATE_Label')" width="120"></vxe-table-column>
        <!-- 数据编辑时间 -->
        <vxe-table-column field="EDIT_TIME" :title="$t('EVENT_TIME_Label')" width="120"></vxe-table-column>
        <!-- 数据编辑用户 -->
        <vxe-table-column field="EDIT_USER" :title="$t('EDIT_USER_Label')" width="200"></vxe-table-column>
        <!-- 事件 -->
        <vxe-table-column field="EVENT" :title="$t('EVENT_Label')" width="200"></vxe-table-column>
        <!-- 事件Key -->
        <vxe-table-column field="EVENT_KEY" :title="$t('EVENT_KEY_Label')" width="200"></vxe-table-column>
        <!--事件发生时间-->
        <vxe-table-column field="EVENT_TIME" :title="$t('EVENT_TIME_Label')" width="120"></vxe-table-column>
        <!--用户-->
        <vxe-table-column field="EVENT_USER" :title="$t('EVENT_USER_Label')" width="120"></vxe-table-column>
        <!-- 事件消息 -->
        <vxe-table-column field="EVENT_MSG" :title="$t('EVENT_MSG_Label')" width="200"></vxe-table-column>
        <!--创建时间-->
        <vxe-table-column field="CREATE_TIME" :title="$t('CREATE_TIME_Label')" width="120"></vxe-table-column>
        <!--创建用户-->
        <vxe-table-column field="CREATE_USER" :title="$t('CREATE_USER_Label')" width="120"></vxe-table-column>
        <!-- 操作 -->
        <vxe-table-column :title="$t('a_action')" width="150" fixed="left" show-overflow>
          <template slot-scope="scope">
            <template v-if="$refs.xTable.isActiveByRow(scope.row)">
              <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(scope.row)"></vxe-button>
              <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="btnCancel(scope.row)"></vxe-button>
            </template>
            <template v-else>
              <vxe-button type="text" icon="fa fa-pencil" @click="btnEdit(scope.row)"></vxe-button>
              <vxe-button type="text" icon="fa fa-trash" status="danger"
                @click="btnDelete(scope.row)"></vxe-button></template>
          </template>
        </vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer style="height: 48px">
      <vxe-pager :loading="loading" :current-page="tablePage1.currentPage" :page-size="tablePage1.pageSize"
        :total="tablePage1.totalResult" :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]" style="background: #fff" @page-change="handlePageChange1">
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "facid",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      submitLoading: false,
      eqpInfoModal: false,
      selectRow: null,
      facIdList: [],
      tableData: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        user: "",
        totalResult: 0,
      },
      searchForm: {
        FAC_ID: this.GLOBAL.factory_FAC_ID,
      },
      validRules: {
        FAC_ID: [{ required: true, message: this.$t("tb_menu_ne_") }],
      },
      typeEnabled: true,
    };
  },
  created() {
    this.getEqpFactory();
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.toolbar);
    });
  },
  methods: {
    getEqpFactory() {
      this.$api.Common.getFactory().then((res) => {
        this.facIdList = res.data;
        this.searchForm.FAC_ID = "";
      });
    },
    getTable() {
      let facID = this.searchForm.FAC_ID ? this.searchForm.FAC_ID : " ";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement.getAllFacID(facID).then((res) => {
        if (res.data && res.data.length > 0) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.tableData = res.data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = res.data.length;
        } else if (res.data.length == 0) {
          this.tableData = [];
          this.$show.not_find_data();
        }
        this.loading = false;
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }
      this.$api.eqpManagement
        .saveOrUpdateFACTORY(row)
        .then(() => {
          this.reload();
          this.getEqpFactory();
          this.$show.saveSuccess();
        })
        .catch((e) => {
          this.$show.savefailed();
          console.error(this.$t("a_save_failed"), e);
        });
    },
    btnEdit(row) {
      this.$refs.xTable.setActiveRow(row);
      this.typeEnabled = false;
    },
    btnCancel(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        // 还原行数据
        // xTable.revertData(row)
        this.tableData.shift(row);
        this.reload();
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          let facID = row["FAC_ID"] ?? "";
          if (!facID) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteFACTORY(facID)
            .then((res) => {
              if (res.data === "Delete sucess") {
                this.$refs.xTable.remove(row);
                this.$show.execSuccess();
              } else {
                this.$show.execfailed();
              }
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      });
    },
    searchEvent() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      this.searchForm.FAC_ID = "";
    },
    insertEvent() {
      this.typeEnabled = true;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
  },
};
</script>

<style scoped lang="scss">
.content {
  height: 100%;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>