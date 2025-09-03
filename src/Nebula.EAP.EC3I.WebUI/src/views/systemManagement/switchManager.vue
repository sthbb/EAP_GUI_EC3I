<template>
  <el-container class="content">
    <!-- 开关管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="18">
          <vxe-form ref="searchForm" :data="searchForm">
            <vxe-form-item :title="$t('switch_id')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.switchId"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('switch_name')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.switchName"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="6">
          <vxe-toolbar
            ref="xToolbar"
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template v-slot:tools>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
              <vxe-button @click="resetEvent" icon="fa fa-repeat" square>{{
                $t("btn_reset")
              }}</vxe-button>
              <vxe-button @click="insertEvent" icon="fa fa-plus" square>{{
                $t("a_add")
              }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main>
      <vxe-table
        class="def-vxe-table"
        border
        resizable
        :highlight-hover-row="true"
        keep-source
        align="center"
        ref="xTable"
        :height="tableHeight"
        :edit-rules="validRules"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }"
        :data="tableData"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
          align="center"
          fixed="left"
        ></vxe-table-column>
        <vxe-table-column
          field="SwitchId"
          :title="$t('switch_id')"
          width="200"
          :edit-render="{ name: 'input', attrs: { disabled: !editable } }"
        >
        </vxe-table-column>
        <vxe-table-column
          field="SwitchName"
          :title="$t('switch_name')"
          width="200"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="SwitchDesc"
          :title="$t('switch_desc')"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="CreateTime"
          width="200"
          :title="$t('tb_create_time')"
        ></vxe-table-column>
        <vxe-table-column
          field="CreateUser"
          width="120"
          :title="$t('create_user')"
        ></vxe-table-column>
        <vxe-table-column
          :title="$t('a_action')"
          fixed="right"
          width="120"
          show-overflow
          align="center"
        >
          <template slot-scope="scope">
            <template v-if="$refs.xTable.isActiveByRow(scope.row)">
              <vxe-button
                status="success"
                size="mini"
                icon="fa fa-check"
                @click="btnSave(scope.row)"
              ></vxe-button>
              <vxe-button
                status="danger"
                size="mini"
                icon="fa fa-remove"
                @click="btnCancel(scope.row)"
              ></vxe-button>
            </template>
            <template v-else>
              <vxe-button
                type="text"
                icon="fa fa-pencil"
                @click="btnEdit(scope.row)"
              ></vxe-button>
              <vxe-button
                type="text"
                status="danger"
                icon="fa fa-trash"
                @click="btnDelete(scope.row)"
              ></vxe-button>
            </template>
          </template>
        </vxe-table-column>
      </vxe-table>
    </el-main>

    <el-footer>
      <vxe-pager
        :loading="loading"
        :current-page="tablePage1.currentPage"
        :page-size="tablePage1.pageSize"
        :total="tablePage1.totalResult"
        :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]"
        style="background: #fff"
        @page-change="handlePageChange1"
      >
      </vxe-pager>
    </el-footer>
  </el-container>
</template>
  
  <script>
export default {
  name: "switchManager",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      submitLoading: false,
      tableData: [],
      editable: true,
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        switchId: undefined, //开关编号
        switchName: undefined, //开关名称
      },
      validRules: {
        SwitchId: [{ required: true, message: this.$t("switch_id_required") }],
        SwitchName: [
          { required: true, message: this.$t("switch_name_required") },
        ],
      },
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
  },
  methods: {
    getTable() {
      let switchId = this.searchForm.switchId;
      let switchName = this.searchForm.switchName;
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      this.$api.systemManagement
        .getSwitchConfigs(switchId, switchName)
        .then((res) => {
          let data = res.data;
          let dataLength = res.data.length;
          if (data && dataLength > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (dataLength == 0) {
            this.$show.not_find_data();
          }
          this.tableData = data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = this.$utils.toArray(res.data).length;
          this.loading = false;
        });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    searchEvent() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      //this.$refs.searchForm.resetFields();
      this.searchForm.switchId = undefined;
      this.searchForm.switchName = undefined;
    },
    insertEvent() {
      this.editable = true;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          switchId: undefined,
          switchName: undefined,
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }

      this.$refs.xTable.clearActived().then(() => {
        this.$api.systemManagement
          .saveSwitchConfig(row)
          .then(() => {
            this.reload();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t("a_save_failed"), e);
          });
      });
    },
    btnEdit(row) {
      this.editable = false;
      this.$refs.xTable.setActiveRow(row);
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
        this.reload();
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          let switchId = row["SwitchId"] ?? "";
          if (!switchId) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.systemManagement
            .delSwitchConfig(switchId)
            .then((res) => {
              this.$refs.xTable.remove(row);
              this.getTable();
              this.$show.execSuccess();
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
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
  