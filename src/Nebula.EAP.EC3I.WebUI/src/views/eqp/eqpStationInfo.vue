<template>
  <el-container class="content">
    <!-- 设备工站管理 -->
    <el-header height="auto">
      <vxe-toolbar ref="toolbar" custom style="background: #fff; padding: 0 5px">
        <!-- 设备工站 -->
        <template v-slot:buttons>
          <span>{{ $t("tb_eqp_type_kind") }}</span>
          <eqp-Type ref="eqpType"
            v-model="searchForm.EQP_TYPE"
            :placeholder="$t('tg_placeholder')"
            :clearable="true"
            style="width: 120px">
          </eqp-Type>
        </template>
        <template v-slot:tools>
          <vxe-button @click="searchEvent" icon="fa fa-search" square>{{ $t("a_Query") }}</vxe-button>
          <vxe-button @click="insertEvent" icon="fa fa-plus" square>{{ $t("a_add") }}</vxe-button>
        </template>
      </vxe-toolbar>
    </el-header>
    <el-main>
      <vxe-table 
        border 
        resizable 
        align="center" 
        auto-resize 
        keep-source 
        ref="xTable" 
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
        <!-- 设备工站 -->
        <vxe-table-column field="EQP_TYPE" :title="$t('tb_eqp_type_kind')" width="120" fixed="left"></vxe-table-column>
        <!-- 设备型号 -->
        <vxe-table-column field="EQP_MODEL" :title="$t('tb_addeqp_modelid')" width="120" fixed="left" clearable :edit-render="{}">
          <template #edit="{ row }">
            <vxe-select v-model="row.EQP_MODEL" 
              :disabled="!typeEnabled" 
              @change="modelIdChange(searchForm.EQP_TYPE, row.EQP_MODEL)">
              <vxe-option v-for="(item, index) in filteredEqpModelList(row.EQP_TYPE)" 
                :key="index" 
                :value="item.value" 
                :label="item.label">
              </vxe-option>
            </vxe-select>
          </template>
        </vxe-table-column>
        <!-- 小站别 -->
        <vxe-table-column field="EQP_STATION" :title="$t('tb_eqp_station')" :edit-render="{ name: 'input' }" width="120" fixed="left"></vxe-table-column>
        <!-- 设备编号 -->
        <vxe-table-column 
          field="EQP_ID" 
          :title="$t('tb_addeqp_eqpid')" 
          width="120" 
          fixed="left" 
          :edit-render="{
            name: '$select',
            options: eqpList,
            props: { clearable: true },
          }">
        </vxe-table-column>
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
        @page-change="handlePageChange1"
      >
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
export default {
  name: "eqpStationInfo",
  components: {
    eqpType,
    eqpModel,
  },
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      submitLoading: false,
      facIdList: [],
      tableData: [],
      eqpModelList: [],
      eqpList: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        EQP_TYPE: this.GLOBAL.eqpModel_EQP_TYPE,
      },
      validRules: {
        EQP_TYPE: [{ required: true, message: this.$t("tb_menu_ne_") }],
        EQP_MODEL: [{ required: true, message: this.$t("tb_menu_ne_") }],
        EQP_STATION: [{ required: true, message: this.$t("tb_menu_ne_") }],
        EQP_ID: [{ required: true, message: this.$t("tb_menu_ne_") }],
      },
      typeEnabled: true,
      typeEnabled0: true,
    };
  },
  created() {    
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.toolbar);

      //初始化下拉框
      this.initComboEqpType();
      this.initComboEqpModel();
    })    
  },
  methods: {
    modelIdChange(eqpType, modelId) {
      this.$api.Common.getAllEqpIdInfo(eqpType, modelId).then((res) => {
        this.eqpList = res.data.map((m) => {
          return {
            id: m,
            value: m,
            label: m,
          };
        });
      });
    },
    //初始化设备型号
    initComboEqpModel() {
      this.$api.eqpManagement.getAllEqpModel('').then((res) => {
        this.eqpModelList = res.data
      })
    },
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
        if (arr.length > 0) {
          this.$set(this.searchForm, "EQP_TYPE", "");
        }
      });
    },
    filteredEqpModelList(eqpType) {
      return this.eqpModelList.filter(v=>{return !!eqpType && eqpType == v['MODEL_TYPE']})
                              .map(item=>{ 
                                return {
                                  id: item.MODEL_ID,
                                  value: item.MODEL_ID,
                                  label: item.MODEL_ID,
                                }
                              })
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE??'';
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement.getAllEqpStationInfo(eqpType).then((res) => {
        if (res.data && res.data.length > 0) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.tableData = res.data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = res.data.length;
        } else if (res.data.length == 0) {
          this.$show.not_find_data();
          this.tableData = [];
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
          .saveOrUpdateEqpStationInfo(row)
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
      this.typeEnabled0 = false;
      this.modelIdChange(this.searchForm.EQP_TYPE, row.EQP_MODEL);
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
          let eqpType = row["EQP_TYPE"] ?? "";
          if (!!eqpType) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement.deleteEqpStationInfo(row).then((res) => {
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
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    insertEvent() {
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      this.typeEnabled0 = false;
      this.typeEnabled = true;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          EQP_TYPE: this.searchForm.EQP_TYPE,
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