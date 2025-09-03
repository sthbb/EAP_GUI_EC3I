<template>
  <div height="100%">
    <el-header style="padding: 5px 5px 1px 5px" height="60px">
      <vxe-form ref="searchForm" :data="searchForm">
        <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
          <template v-slot>
            <eqp-type
              v-model="searchForm.EQP_TYPE"
              :placeholder="$t('tg_placeholder')"
              :clearable="true"
              @change="initComboEqpModel"
              @clear="eqpTypeClear"
              style="width: 100px"
            >
            </eqp-type>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_model_id')" field="MODEL_ID">
          <template v-slot>
            <eqp-model
              ref="eqpModel"
              v-model="searchForm.MODEL_ID"
              :placeholder="$t('tg_placeholder')"
              styleStr="width: 120px"
              @change="initComboEqpId"
              @clear="eqpModelClear"
              clearable
            ></eqp-model>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_wafer_history_eqpId')" field="EQP_ID">
          <template v-slot>
            <eqp-id
              ref="eqpId"
              v-model="searchForm.EQP_ID"
              :placeholder="$t('tg_placeholder')"
              styleStr="width: 120px"
              clearable
            ></eqp-id>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('frm_item_recipe_upload_recipeType')"
          field="PROD_TYPE"
        >
          <template>
            <vxe-select
              v-model="searchForm.PROD_TYPE"
              transfer
              size="small"
              style="width: 60px"
            >
              <vxe-option
                v-for="item in prodTypeList"
                :key="item.value"
                :value="item.value"
                :label="item.label"
              ></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>

        <vxe-form-item :title="$t('frm_item_recipeState')" field="RECIPE_STATE">
          <template>
            <vxe-select
              v-model="searchForm.RECIPE_STATE"
              transfer
              size="small"
              style="width: 60px"
            >
              <vxe-option
                v-for="item in recipeStateList"
                :key="item.value"
                :value="item.value"
                :label="item.label"
              ></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('frm_item_recipe_download_recipeId')"
          field="RECIPE_ID"
        >
          <template v-slot>
            <vxe-input
              v-model="searchForm.RECIPE_ID"
              :placeholder="$t('tg_placeholder_input')"
              size="small"
              style="width: 140px"
            >
            </vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template>
            <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
              $t("a_Query")
            }}</vxe-button>
            <vxe-button @click="compareEvent" icon="fa fa-adjust" square>{{
              $t("tb_contrast")
            }}</vxe-button>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-main style="padding: 0px 5px 5px 5px">
      <el-row>
        <vxe-table
          class="def-vxe-table"
          ref="xTable1"
          size="mini"
          :height="height1"
          align="center"
          border
          :highlight-hover-row="true"
          style="cursor: pointer"
          :data="tableData"
        >
          <vxe-table-column
            field="TIME_KEY"
            :title="$t('time_keyword')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="RECIPE_ID"
            :title="$t('frm_item_recipe_download_recipeIds')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="RECIPE_VER"
            :title="$t('frm_item_recipe_download_recipeVer')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="RECIPE_STATE"
            :title="$t('frm_item_recipeState')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="EQP_TYPE"
            :title="$t('frm_item_strip_modifyRecords_eqpType')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="EQP_ID"
            :title="$t('tb_strip_sum_eqpId')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="PROD_ID"
            :title="$t('tb_menu_prodid')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="PROD_TYPE"
            :title="$t('frm_item_recipe_download_prodType')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="UPLOAD_EQP_ID"
            :title="$t('tb_menu_uploadeqpid')"
            min-width="100"
          ></vxe-table-column>
          <vxe-table-column
            field="UPDATE_USER"
            :title="$t('tb_menu_updateuser')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="EVENT_TIME"
            :title="$t('tb_wafer_history_eventTime')"
            min-width="80"
          ></vxe-table-column>
          <vxe-table-column
            field="CUST_ID"
            :title="$t('tb_wafer_history_custId')"
            min-width="80"
          ></vxe-table-column>
        </vxe-table>
        <!-- <vxe-pager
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
        </vxe-pager> -->
      </el-row>
      <el-row style="padding-top: 1px">
        <el-col :span="12">
          <el-row style="padding-right: 1px">
            <vxe-toolbar
              ref="xToolbar1"
              class="bgTransparent"
              style="height: 40px"
            >
              <template v-slot:buttons>
                <label style="position: absolute; left: 10px; top: 10px"
                  >主程序</label
                >
                <vxe-button
                  @click="insertEvent"
                  icon="fa fa-plus"
                  style="position: absolute; right: 90px; top: 5px"
                  >{{ $t("btn_add") }}</vxe-button
                >
                <vxe-button
                  icon="fa fa-remove"
                  @click="btnCancel(scope.row)"
                  style="position: absolute; right: 10px; top: 5px"
                  >{{ $t("btn_del") }}</vxe-button
                >
              </template>
            </vxe-toolbar></el-row
          >
          <el-row>
            <vxe-table
              class="def-vxe-table"
              ref="xTable2"
              size="mini"
              :height="height2"
              align="center"
              border
              :highlight-hover-row="true"
              style="cursor: pointer"
              :data="tableData2"
            >
              <vxe-table-column
                field="TIME_KEY"
                :title="$t('time_keyword')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="RECIPE_ID"
                :title="$t('frm_item_recipe_download_recipeIds')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="RECIPE_VER"
                :title="$t('frm_item_recipe_download_recipeVer')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="RECIPE_STATE"
                :title="$t('frm_item_recipeState')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="EQP_TYPE"
                :title="$t('frm_item_strip_modifyRecords_eqpType')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="EQP_ID"
                :title="$t('tb_strip_sum_eqpId')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PROD_ID"
                :title="$t('tb_menu_prodid')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PROD_TYPE"
                :title="$t('frm_item_recipe_download_prodType')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="UPLOAD_EQP_ID"
                :title="$t('tb_menu_uploadeqpid')"
                min-width="100"
              ></vxe-table-column>
              <vxe-table-column
                field="UPDATE_USER"
                :title="$t('tb_menu_updateuser')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="EVENT_TIME"
                :title="$t('tb_wafer_history_eventTime')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="CUST_ID"
                :title="$t('tb_wafer_history_custId')"
                min-width="80"
              ></vxe-table-column>
            </vxe-table>
            <!-- <vxe-pager
              :loading="loading"
              :current-page="tablePage2.currentPage"
              :page-size="tablePage2.pageSize"
              :total="tablePage2.totalResult"
              :layouts="[
                'PrevPage',
                'JumpNumber',
                'NextPage',
                'FullJump',
                'Sizes',
                'Total',
              ]"
              @page-change="handlePageChange2"
            >
            </vxe-pager> -->
          </el-row>
        </el-col>
        <el-col :span="12">
          <vxe-toolbar
            ref="xToolbar2"
            class="bgTransparent"
            style="height: 40px"
          >
            <template v-slot:buttons>
              <label style="position: absolute; left: 10px; top: 10px"
                >对比程序</label
              >
              <vxe-button
                @click="insertEvent"
                icon="fa fa-plus"
                style="position: absolute; right: 90px; top: 5px"
                >{{ $t("btn_add") }}</vxe-button
              >
              <vxe-button
                icon="fa fa-remove"
                @click="btnCancel"
                style="position: absolute; right: 10px; top: 5px"
                >{{ $t("btn_del") }}</vxe-button
              >
            </template> </vxe-toolbar
          ><vxe-table
            ref="xTable3"
            size="mini"
            :height="height3"
            align="center"
            border
            :highlight-hover-row="true"
            style="cursor: pointer"
            :data="tableData3"
          >
            <vxe-table-column
              field="TIME_KEY"
              :title="$t('time_keyword')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="RECIPE_ID"
              :title="$t('frm_item_recipe_download_recipeIds')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="RECIPE_VER"
              :title="$t('frm_item_recipe_download_recipeVer')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="RECIPE_STATE"
              :title="$t('frm_item_recipeState')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_TYPE"
              :title="$t('frm_item_strip_modifyRecords_eqpType')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_ID"
              :title="$t('tb_strip_sum_eqpId')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="PROD_ID"
              :title="$t('tb_menu_prodid')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="PROD_TYPE"
              :title="$t('frm_item_recipe_download_prodType')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="UPLOAD_EQP_ID"
              :title="$t('tb_menu_uploadeqpid')"
              min-width="100"
            ></vxe-table-column>
            <vxe-table-column
              field="UPDATE_USER"
              :title="$t('tb_menu_updateuser')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_TIME"
              :title="$t('tb_wafer_history_eventTime')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="CUST_ID"
              :title="$t('tb_wafer_history_custId')"
              min-width="80"
            ></vxe-table-column>
          </vxe-table>
          <!-- <vxe-pager
            :current-page="tablePage3.currentPage"
            :page-size="tablePage3.pageSize"
            :total="tablePage3.totalResult"
            :layouts="[
              'PrevPage',
              'JumpNumber',
              'NextPage',
              'FullJump',
              'Sizes',
              'Total',
            ]"
            @page-change="handlePageChange3"
          >
          </vxe-pager> -->
        </el-col>
      </el-row>
    </el-main>
  </div>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";

export default {
  components: {
    eqpType: eqpType,
    eqpModel: eqpModel,
    eqpId: eqpId,
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable2.connect(this.$refs.xToolbar1);
      this.$refs.xTable3.connect(this.$refs.xToolbar2);
    });
    this.initComboProdType();
    this.getRecipeStateList();
  },
  data() {
    return {
      searchForm: {
        MODEL_ID: undefined,
        EQP_TYPE: undefined,
        EQP_ID: undefined,
        RECIPE_ID: undefined,
        PROD_TYPE: undefined,
        RECIPE_STATE: "A",
      },
      prodTypeList: [],
      recipeStateList: [],
      recipeIdList: [],
      tableData: [],
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      tableData2: [],
      tablePage2: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      tableData3: [],
      tablePage3: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      loading: false,
      height1: window.innerHeight * 0.5 - 115 + "px",
      height2: window.innerHeight * 0.5 - 105 + "px",
      height3: window.innerHeight * 0.5 - 105 + "px",
    };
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
      this.$refs.eqpId.eqpIdList = [];
      this.searchForm.EQP_ID = undefined;
    },
    initComboEqpId(elem) {
      this.searchForm.EQP_ID = undefined;
      this.$refs.eqpId.initComboEqpId(this.searchForm.EQP_TYPE, elem);
    },
    //设备型号清空事件
    eqpModelClear() {
      this.$refs.eqpId.eqpIdList = [];
      this.searchForm.EQP_ID = undefined;
    },
    initComboProdType() {
      this.$api.eqpManagement.getProdTypeList().then((res) => {
        this.prodTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
        this.searchForm.PROD_TYPE = "P";
      });
    },
    getRecipeStateList() {
      this.recipeStateList = [];
      this.$api.Recipe.InitComboRecipeState()
        .then((result) => {
          if (result) {
            if (result.data.IsOk === true) {
              this.recipeStateList = result.data.list.map((item) => {
                return {
                  value: item.ENUM_VAL,
                  label: item.ENUM_VAL,
                };
              });
            }
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    searchEvent() {
      if (!this.searchForm.EQP_TYPE) {
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        return;
      }
      if (!this.searchForm.EQP_ID) {
        return;
      }
      this.GetWbRecipeHistList();
    },
    compareEvent() {},
    GetWbRecipeHistList() {
      let recipeId = this.searchForm.RECIPE_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let recipeState = this.searchForm.RECIPE_STATE ?? "";
      let prodType=this.searchForm.PROD_TYPE ?? "";
      let pageSize = this.tablePage1.pageSize;
      let currentPage = this.tablePage1.currentPage;
      this.$api.Recipe.GetWbRecipeHistList(
        recipeId,
        eqpId,
        modelId,
        prodType,
        recipeState,
        pageSize,
        currentPage
      ).then((res) => {
        this.tableData = res.data.recordsFiltered;
        this.tablePage1.totalResult = res.data.recordsTotal;
      });
    },
    handlePageChange1() {},
    handlePageChange2() {},
    handlePageChange3() {},
    insertEvent() {},
    btnCancel() {},
  },
};
</script>

<style>
</style>