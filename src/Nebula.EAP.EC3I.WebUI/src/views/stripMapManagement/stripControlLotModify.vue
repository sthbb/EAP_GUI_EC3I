<template>
  <el-container>
    <!-- ControlLOT修改 -->
    <el-header style="height:auto">
      <vxe-form ref="searchForm" :data="searchForm" style="padding: 0px">
        <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
          <template v-slot>
            <vxe-select v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')" size="mini"
              @change="initComboEqpModel" style="width: 150px" clearable>
              <vxe-option v-for="(item, index) in eqpTypeList" :key="index" :value="item" :label="item"></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
          <template v-slot>
            <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')"
              styleStr="width: 150px" @change="initComboEqpId" @clear="eqpModelClear" clearable></eqp-model>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
          <template v-slot>
            <eqp-id ref="eqpId" v-model="searchForm.EQP_ID" :placeholder="$t('tg_placeholder')" styleStr="width: 150px"
              clearable></eqp-id>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button @click="tablePage.currentPage = 1;searchEvent()" icon="fa fa-search" square>{{
            $t("a_Query")
          }}</vxe-button>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-main style="height:100%;">
      <vxe-table border :highlight-hover-row="true" resizable auto-resize show-overflow import align="center" ref="xTable"
        :height="tableHeight" :data="tableData" :edit-config="{
          trigger: 'manual',
          mode: 'row',
        }">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" min-width="60px" align="center"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_eqp_id')" align="center" min-width="100px"></vxe-table-column>
        <vxe-table-column field="FAC_ID" :title="$t('tb_eqplv_facid')" align="center" min-width="80px"></vxe-table-column>
        <vxe-table-column field="AREA_ID" :title="$t('tb_area_id')" align="center" min-width="140px"></vxe-table-column>
        <vxe-table-column field="EQP_STATE" :title="$t('tb_eqp_state')" align="center"
          min-width="120px"></vxe-table-column>
        <vxe-table-column field="CONTROL_STATE" :title="$t('tb_control_state')" align="center"
          min-width="130px"></vxe-table-column>
        <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" align="center"
          min-width="190px"></vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('frm_item_strip_edit_lotId')" min-width="130"></vxe-table-column>
        <vxe-table-column field="SOFT_VERSION" :title="$t('tb_version')" min-width="130"></vxe-table-column>
        <vxe-table-column field="CONTROL_LOT" title="CONTROL_LOT" :edit-render="{ name: 'input' }"
          min-width="150"></vxe-table-column>
        <vxe-table-column :title="$t('a_action')" min-width="140" fixed="right">
          <template slot-scope="scope">
            <template v-if="$refs.xTable.isActiveByRow(scope.row)">
              <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(scope.row)"></vxe-button>
              <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="btnCancel(scope.row)"></vxe-button>
            </template>
            <template v-else>
              <vxe-button type="text" icon="fa fa-pencil" @click="btnEdit(scope.row)"></vxe-button>
            </template>
          </template>
        </vxe-table-column>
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
        ]" style="background: #fff" @page-change="handlePageChange"></vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
export default {
  data() {
    return {
      searchForm: {
        EQP_TYPE: "",
        EQP_ID: "",
        MODEL_ID: "",
      },
      eqpTypeList: [],
      tableHeight: "100%",
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      loading: false,
    };
  },
  components: {
    eqpModel: eqpModel,
    eqpId: eqpId,
  },
  created() {
    this.initComboEqpType();
  },
  methods: {
    //初始化设备工站
    initComboEqpType() {
      this.$api.Common.getEqpType().then((res) => {
        this.eqpTypeList = res.data;
        if (this.eqpTypeList && this.eqpTypeList.length > 0) {
          this.searchForm.EQP_TYPE = this.eqpTypeList[0];
        }
      });
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpId.eqpIdList = [];
      this.searchForm.EQP_ID = undefined;
    },
    //初始化设备型号
    initComboEqpModel(elem) {
      if (this.searchForm.EQP_TYPE === null) {
        this.eqpTypeClear();
      }
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },

    //初始化设备
    initComboEqpId(modelId) {
      this.$refs.eqpId.initComboEqpId(
        this.searchForm.EQP_TYPE,
        this.searchForm.MODEL_ID
      );
      this.searchForm.EQP_ID = "";
    },
    eqpModelClear() {
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.EQP_ID = undefined;
      this.$refs.eqpId.eqpIdList = [];
    },
    searchEvent() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let currentPage = this.tablePage.currentPage
      let pageSize = this.tablePage.pageSize
      this.$api.eqpManagement.GetEqpInfo(eqpId, modelId, currentPage, pageSize)
      .then((res) => { 
        if (res.data.List.length == 0) {
          this.$show.not_find_data()
        }
        this.$show.openSuccess(this.$t("alert_querySuccess"))

        this.tableData = res.data.List
        this.tablePage.totalResult = res.data.RecordsTotal
      });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.searchEvent();
    },
    btnEdit(row) {
      this.$refs.xTable.setActiveRow(row);
    },
    btnSave(row) {
      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement.UpdateEqpInfo(row).then((res) => {
          if (res.data === "Update sucess") {
            this.$show.saveSuccess();
            this.searchEvent();
          } else {
            this.$show.savefailed();
          }
        });
      });
    },
    btnCancel(row) {
      this.$refs.xTable.clearActived().then(() => {
        // 还原行数据
        this.$refs.xTable.revertData(row);
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>