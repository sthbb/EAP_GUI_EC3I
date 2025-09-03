<template>
  <!-- 设备配置信息 -->
  <div>
    <vxe-toolbar ref="xToolbar" custom>
      <template v-slot:tools>
        <vxe-button @click="insertEvent" icon="fa fa-plus" square>{{
          $t("a_add")
        }}</vxe-button>
        <!-- <vxe-button :icon="fullscreen?'vxe-icon--zoomout':'vxe-icon--zoomin'" circle @click="screen"></vxe-button> -->
      </template>
    </vxe-toolbar>

    <vxe-table
      height="80%"
      header-align="center"
      highlight-hover-row
      border
      resizable
      auto-resize
      keep-source
      show-overflow
      ref="xTable"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :edit-rules="validRules"
      :data="tableData"
    >
      <vxe-table-column
        type="seq"
        width="60"
        align="center"
        :title="$t('tb_menu_index')"
      ></vxe-table-column>
      <vxe-table-column
        field="EQP_ID"
        :title="$t('tb_eqp_id')"
        :edit-render="{
          name: 'input',
          options: configTypeSel,
          attrs: { disabled: true },
        }"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="CONFIG_TYPE"
        :title="$t('tb_addeqp_configtype')"
        :edit-render="{
          name: 'select',
          options: configTypeSel,
          attrs: { disabled: CreateOrEdit },
        }"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="CONFIG_ITEM"
        :title="$t('tb_config_item')"
        :edit-render="{
          name: 'select',
          options: configItemSel,
          attrs: { disabled: CreateOrEdit },
        }"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="CONFIG_VAL"
        :title="$t('tb_config_info')"
        :edit-render="{ name: 'input' }"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="CONFIG_DESC"
        :title="$t('tb_config_desc')"
        :edit-render="{ name: 'input' }"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        :title="$t('a_action')"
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
              status="danger"
              type="text"
              icon="fa fa-trash"
              @click="btnDelete(scope.row)"
            ></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>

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
      @page-change="handlePageChange1"
    >
    </vxe-pager>
  </div>
</template>

<script>
export default {
  name: "eqpConfig",
  props: ["eqpRowSelected"],
  data() {
    return {
      loading: false,
      fullscreen: false,
      tableData: [],
      configTypeSel: [
        { id: "SECS", value: "SECS", label: "SECS" },
        { id: "MODBUS_TCP", value: "MODBUS_TCP", label: "MODBUS_TCP" },
        { id: "TCP", value: "TCP", label: "TCP" },
      ],
      configItemSel: [
        { id: "DEVICE", value: "DEVICE", label: "DEVICE" },
        { id: "IP", value: "IP", label: "IP" },
        { id: "PORT", value: "PORT", label: "PORT" },
      ],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      CreateOrEdit: false,
      validRules: {
        EQP_ID: [{ required: true, message: this.$t("tb_menu_pe_eqpid") }],
      },
    };
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      // 自定义表头列宽
      let cols = xTable.getColumns().forEach((item) => {
        let itemTemp = item;
        itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
        return itemTemp;
      });
      xTable.refreshColumn(cols);
      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
      //获取表格数据
      this.getTable();
    });
  },
  methods: {
    getTable() {
      let eqpId = this.eqpRowSelected ? this.eqpRowSelected.EQP_ID : "";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      if (!eqpId) {
        return;
      }
      this.$api.eqpManagement.getAllEqpConfig(eqpId).then((res) => {
        this.tableData = res.data.slice(pageStart, pageEnd);
        this.tablePage1.totalResult = res.data.length;
        this.loading = false;
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    btnSave(row) {
      this.validEvent(row);
    },
    btnEdit(row) {
      this.CreateOrEdit = true;
      this.$refs.xTable.setActiveRow(row);
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
      });
      this.reload();
    },
    btnDelete(row) {
      this.$confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          let eqpId = row["EQP_ID"] ?? "";
          let configItem = row["CONFIG_ITEM"] ?? "";
          let configType = row["CONFIG_TYPE"] ?? "";
          if (!eqpId || !configItem || !configType) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteEqpConfig(eqpId, configItem, configType)
            .then((res) => {
              if (res.status == "200" && res.statusText == "OK") {
                this.$refs.xTable.remove(row);
                this.reload();
                this.$show.execSuccess();
              }
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      }).catch(()=>{});
    },
    insertEvent() {
      this.CreateOrEdit = false;
      let eqpId = this.eqpRowSelected ? this.eqpRowSelected.EQP_ID : "";
      let rowSelected = this.eqpRowSelected;
      if (rowSelected) {
        this.$emit("addEqpConfig");
      }
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          EQP_ID: eqpId,
          CONFIG_TYPE: "SESC",
          CONFIG_ITEM: "DEVICE",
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
      this.getTable();
    },
    screen() {
      let element = document.documentElement;
      if (this.fullscreen) {
        if (document.exitFullscreen) {
          document.exitFullscreen();
        } else if (document.webkitCancelFullScreen) {
          document.webkitCancelFullScreen();
        } else if (document.mozCancelFullScreen) {
          document.mozCancelFullScreen();
        } else if (document.msExitFullscreen) {
          document.msExitFullscreen();
        }
      } else {
        if (element.requestFullscreen) {
          element.requestFullscreen();
        } else if (element.webkitRequestFullScreen) {
          element.webkitRequestFullScreen();
        } else if (element.mozRequestFullScreen) {
          element.mozRequestFullScreen();
        } else if (element.msRequestFullscreen) {
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen = !this.fullscreen;
    },
    async validEvent(row) {
      const $table = this.$refs.xTable;
      const errMap = await $table.validate().catch((errMap) => errMap);
      if (errMap) {
        this.$message({
          message: this.$t("tb_verificate"),
          type: "warning",
        });
        return;
      } else {
        this.$refs.xTable.clearActived().then(() => {
          this.$api.eqpManagement
            .saveOrUpdateEqpConfig(row)
            .then(() => {
              this.reload();
              this.$show.saveSuccess();
            })
            .catch((e) => {
              this.$show.savefailed();
              console.error(this.$t("a_save_failed"), e);
            });
        });
      }
    },
  },
};
</script>
