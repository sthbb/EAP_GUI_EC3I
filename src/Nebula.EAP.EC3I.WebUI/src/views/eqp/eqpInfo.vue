<template>
  <!-- 设备列表 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="16">
          <vxe-form ref="searchForm" :data="searchForm" @submit="searchEvent" @reset="resetEvent">
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
              <template v-slot>
                <eqp-type v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')" :clearable="true"
                  @change="initComboEqpModel" style="width: 120px">
                </eqp-type>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_model_id')" field="MODEL_ID">
              <template v-slot>
                <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px" clearable></eqp-model>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="8">
          <vxe-toolbar ref="xToolbar" custom style="position: absolute; bottom: 0; right: 10px">
            <template #tools>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
              <!-- <vxe-button @click="editEqpControlAddress" icon="fa fa-plus">{{
              $t("mu_eqp_addressList")
            }}</vxe-button>  -->
              <vxe-button @click="editEqpConfig" icon="fa fa-plus">{{
                $t("mu_eqp_config")
              }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border show-overflow resizable keep-source ref="xTable" :auto-resize="true" :height="tableHeight"
        :checkbox-config="{
          labelField: true,
          reserve: true,
          highlight: true,
          range: true,
        }" :edit-config="{
  trigger: 'manual',
  mode: 'row',
  showStatus: true,
  autoClear: false,
  showIcon: false,
}" :highlight-hover-row="true" :data="tableData">
        <vxe-table-column type="checkbox" width="40" align="center" fixed="left"></vxe-table-column>
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center"
          fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_eqp_id')" :edit-render="{ name: 'input' }" align="center"
          width="100" fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_OBJ_ID" :title="$t('tb_eqp_obj_id')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')" :edit-render="{ name: 'input' }" width="120"
          align="center"></vxe-table-column>
        <vxe-table-column field="EQP_TYPE" :title="$t('tb_eqp_type_kind')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="UPPER_EQP_ID" :title="$t('tb_upper_eqp_id')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="UPPER_EQP_OBJ_ID" :title="$t('tb_upper_eqp_obj_id')" :edit-render="{ name: 'input' }"
          align="center" width="150"></vxe-table-column>
        <vxe-table-column field="FAC_ID" :title="$t('FactoryId')" :edit-render="{ name: 'input' }" align="center"
          width="120"></vxe-table-column>
        <vxe-table-column field="AREA_ID" :title="$t('tb_area_id')" :edit-render="{ name: 'input' }" align="center"
          width="120"></vxe-table-column>
        <vxe-table-column field="EQP_DESC" :title="$t('tb_addeqp_eqpdesc')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="EQP_STATE" :title="$t('tb_eqp_state')" :edit-render="{ name: 'input' }" align="center"
          width="120"></vxe-table-column>
        <vxe-table-column field="CONTROL_STATE" :title="$t('tb_control_state')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="STATE_CODE" :title="$t('tb_state_code')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" :edit-render="{ name: 'input' }" align="center"
          width="120"></vxe-table-column>
        <vxe-table-column field="MAT_ID" :title="$t('tb_mat_id')" :edit-render="{ name: 'input' }" align="center"
          width="120"></vxe-table-column>
        <vxe-table-column field="MAT_TYPE" :title="$t('tb_mat_type')" :edit-render="{ name: 'input' }" align="center"
          width="120"></vxe-table-column>
        <vxe-table-column field="MAINT_FLAG" :title="$t('tb_maint_flag')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="REPAIR_FLAG" :title="$t('tb_repaire_flag')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="BUFFER_OUT" :title="$t('tb_buffer_out')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
        <vxe-table-column field="BUFFER_OUT_TYPE" :title="$t('tb_buffer_out_type')" :edit-render="{ name: 'input' }"
          align="center" width="120"></vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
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

    <vxe-modal v-model="eqpConfigModal" :title="$t('mu_eqp_config')" width="1024" min-width="1000" min-height="300"
      :loading="submitLoading" resize destroy-on-close>
      <template v-slot:default>
        <eqpConfig @addEqpConfig="addEqpConfig" :eqpRowSelected="selectRow">
        </eqpConfig>
      </template>
    </vxe-modal>

    <vxe-modal v-model="eqpControlAddressModal" :title="$t('mu_eqp_addressList')" width="1024" min-width="1000"
      min-height="300" :loading="submitLoading" resize destroy-on-close style="height: 100%">
      <template v-slot:default>
        <eqpControlAddress @addEqpConfig="addEqpConfig" :eqpRowSelected="selectRow">
        </eqpControlAddress>
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
import eqpConfig from "./eqpConfig";
import eqpControlAddress from "./eqpControlAddress";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
export default {
  name: "eqpInfo",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      fullscreen: false,
      submitLoading: false,
      eqpConfigModal: false,
      eqpControlAddressModal: false,
      eqpTypeList: [],
      eqpModelList: [],
      tableData: [],
      selectRow: {},
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: this.GLOBAL.eqpInfo_MODEL_ID,
        EQP_TYPE: this.GLOBAL.eqpInfo_EQP_TYPE,
      },
    };
  },
  components: {
    eqpConfig: eqpConfig,
    eqpControlAddress: eqpControlAddress,
    eqpType: eqpType,
    eqpModel: eqpModel,
  },

  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
    });
  },
  methods: {
    initComboEqpModel(elem) {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(elem);
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
    },

    getTable() {
      let eqpType = this.$refs.searchForm.data.EQP_TYPE ?? "";
      let modelId = this.$refs.searchForm.data.MODEL_ID ?? "";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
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
    searchEvent() {
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("rms_tip_equipment_station"),
          status: "warning",
        });
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t("tb_menu_cho_eqptype"),
          status: "warning",
        });
        return;
      }
      let modelId = this.$refs.searchForm.data.MODEL_ID;
      if (!modelId) {
        return;
      }
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      this.searchForm.MODEL_ID = "";
      this.searchForm.EQP_TYPE = "";
    },
    editEqpControlAddress() {
      let selectRecords = this.$refs.xTable.getCheckboxRecords();
      if (selectRecords.length != 1) {
        this.$XModal.message({
          message: this.$t("alert_msg_001"),
          status: "warning",
        });
        return;
      }
      this.selectRow = selectRecords[0];
      this.eqpControlAddressModal = true;
    },
    addEqpConfig() {
      this.$XModal.message({
        message: this.$t("tb_menu_selectrow"),
        status: "success",
      });
    },
    editEqpConfig() {
      let selectRecords = this.$refs.xTable.getCheckboxRecords();
      if (selectRecords.length != 1) {
        this.$XModal.message({
          message: this.$t("alert_msg_001"),
          status: "warning",
        });
        return;
      }
      this.selectRow = selectRecords[0];
      this.eqpConfigModal = true;
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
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
  },
};
</script>


<style lang="scss" scoped>
.content {
  height: 100%;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>

