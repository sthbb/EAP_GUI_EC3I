<template>
  <el-container class="content">
    <!-- 设备型号管理 -->
    <el-header height="auto">
      <vxe-toolbar ref="toolbar" custom style="background: #fff; padding: 0 5px">
        <!-- 设备工站 -->
        <template v-slot:buttons>
          <span>{{ $t("tb_eqp_type_kind") }}</span>
          <eqp-type ref="eqpType"
            v-model="searchForm.EQP_TYPE"
            :placeholder="$t('tg_placeholder')"
            :clearable="true"
            style="width: 120px">
          </eqp-type>
        </template>
        <template v-slot:tools>
          <vxe-button @click="searchEvent" icon="fa fa-search" square>{{ $t("a_Query") }}</vxe-button>
          <vxe-button @click="insertEvent" icon="fa fa-plus" square>{{ $t("a_add") }}</vxe-button>
        </template>
      </vxe-toolbar>
    </el-header>

    <el-main>
      <vxe-table ref="xTable"
        border 
        resizable 
        align="center" 
        keep-source          
        :highlight-hover-row="true" 
        :height="tableHeight" 
        :toolbar-config="{
          id: 'toolbarEqpType',
          refresh: true,
          export: true,
          zoom: true,
        }" 
        :edit-rules="validRules" 
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }" 
        :data="tableData">
        <!-- 序号 -->
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
        <!-- 设备型号 -->
        <vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled } }" width="200"></vxe-table-column>
        <!-- 设备工站 -->
        <vxe-table-column field="MODEL_TYPE" :title="$t('tb_eqp_type_kind')" width="120"></vxe-table-column>
        <!-- 类型描述 -->
        <vxe-table-column field="MODEL_DESC" align="left" :title="$t('tb_eqp_type_desc')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled } }"></vxe-table-column>
        <!-- 厂商编号 -->
        <vxe-table-column field="VENDOR_ID" :title="$t('tb_manufacturer_num')" :edit-render="{ name: 'input' }"></vxe-table-column>
        <!-- 厂商描述 -->
        <vxe-table-column field="VENDOR_DESC" align="left" :title="$t('tb_manufacturer_desc')" :edit-render="{ name: 'input' }"></vxe-table-column>
        <!-- 运营配方路经 -->
        <vxe-table-column field="RECIPE_PROD_PATH" align="left" :title="$t('tb_operational_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
        <!-- 工程配方路径 -->
        <vxe-table-column field="RECIPE_ENG_PATH" align="left" :title="$t('tb_engineering_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
        <!-- 操作 -->
        <vxe-table-column :title="$t('a_action')" width="150" show-overflow>
          <template slot-scope="scope">
            <template v-if="$refs.xTable.isActiveByRow(scope.row)">
              <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(scope.row)"></vxe-button>
              <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="btnCancel(scope.row)"></vxe-button>
            </template>
            <template v-else>
              <vxe-button type="text" icon="fa fa-pencil" @click="btnEdit(scope.row)"></vxe-button>
              <vxe-button type="text" icon="fa fa-plus" @click="addEqp(scope.row)"></vxe-button>
              <vxe-button type="text" icon="fa fa-trash" status="danger" @click="btnDelete(scope.row)"></vxe-button></template>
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
        @page-change="handlePageChange1">
      </vxe-pager>
    </el-footer>

    <vxe-modal
      v-model="eqpInfoModal"
      :title="$t('tg_eqp_list')"
      width="1024"
      min-width="1000"
      min-height="300"
      :loading="submitLoading"
      destroy-on-close>
      <template v-slot:default>
        <eqpInfo @addEqpInfo="addEqpInfo" :eqpRowSelected="selectRow">
        </eqpInfo>
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
import eqpInfo from "./eqpBaseInfo";
import eqpType from "@/component/select/eqpType/index";
export default {
  name: "eqpModel",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      submitLoading: false,
      eqpInfoModal: false,
      selectRow: null,
      tableData: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        EQP_TYPE: this.GLOBAL.eqpModel_EQP_TYPE,
        MODEL_ID:undefined,
      },
      validRules: {
        MODEL_ID: [{ required: true, message: this.$t("tb_menu_ne_") }],
        MODEL_TYPE: [{ required: true, message: this.$t("tb_menu_ne_") }],
        //MODEL_DESC: [{ required: true, message: this.$t("tb_menu_ne_") }],
      },
      typeEnabled: true,
    };
  },
  components: {
    eqpInfo: eqpInfo,
    eqpType: eqpType,
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.toolbar);

      //初始化下拉框
      this.initComboEqpType();
    });
  },
  methods: {
    //初始化设备工站
    initComboEqpType() {
      this.$api.Common.getAllEqpTypeInfo().then((res) => { 
        const arr = this.$utils.toArray(res.data) 
        this.$refs.eqpType.eqpTypeList = arr.map(m=>{
            return {
                id: m.trim(),
                value: m.trim(),
                label: m.trim(),
            }
        })
      });
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE ? this.searchForm.EQP_TYPE : "";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
        if (res.data && res.data.length > 0) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.tableData = res.data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = res.data.length;
        } else if (res.data.length == 0) {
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
      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement
          .saveOrUpdateEqpModel(row)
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
          let modelId = row["MODEL_ID"] ?? "";
          if (!modelId) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteEqpModel(modelId)
            .then((res) => {
              if(res.data==="Delete sucess"){
                this.$refs.xTable.remove(row);
                this.$show.execSuccess();
                }else{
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
    addEqp(row) {
      this.selectRow = row;
      this.eqpInfoModal = true;
    },
    searchEvent() {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("tb_menu_cho_eqptype"),
          status: "warning",
        });
        return;
      }
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      this.searchForm.EQP_TYPE= "";
    },
    insertEvent() {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("tb_menu_cho_eqptype"),
          status: "warning",
        });
        return;
      }
      this.typeEnabled = true;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          MODEL_TYPE: eqpType,
          MODEL_DESC: "",
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    addEqpInfo() {
      this.$XModal.message({
        message: this.$t("tb_menu_selectrow"),
        status: "success",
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
