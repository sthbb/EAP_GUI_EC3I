<template>
  <div style="height: auto">
    <el-row style="background: #fff;border:1px solid red;">
      <el-col :span="20">
        <vxe-form
          ref="searchForm"
          :data="searchForm"
          @submit="searchEvent"
          @reset="resetEvent"
        >
          <vxe-form-item
            :title="$t('frm_item_recipe_upload_eqpType')"
            field="EQP_TYPE"
          >
            <template v-slot>
              <eqp-type v-model="searchForm.EQP_TYPE" 
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="modelTypeChange"
                  ></eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_recipe_upload_modelId')"
            field="MODEL_ID"
          >
            <template v-slot>
              <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID" 
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="modelIdChange"
                  ></eqp-model>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar custom ref="toolbar" style="position:absolute; bottom: 0;right: 10px">
          <template #tools>
            <vxe-button icon="fa fa-search" @click="searchEvent">{{
              $t("a_Query")
            }}</vxe-button>
            <vxe-button icon="fa fa-repeat" @click="resetEvent">{{
              $t("a_Reset")
            }}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>

    <el-row>
      <el-col :span="8">
        <vxe-table
          class="def-vxe-table"
          border
          resizable
          keep-source
          ref="xTable"
          header-align="center"
          highlight-current-row
          highlight-hover-row
          :height="tableHeight"
          @cell-click="cellClickEvent"
          :data="tableData"
        >
          <!--        <vxe-table-column field="FAC_ID" :title="$t('tb_addeqp_facid')" ></vxe-table-column>-->
          <vxe-table-column
            field="MODEL_ID"
            :title="$t('frm_item_recipe_upload_modelId')"
          ></vxe-table-column>
          <vxe-table-column
            field="MODEL_TYPE"
            :title="$t('frm_item_recipe_upload_eqpType')"
          ></vxe-table-column>
          <vxe-table-column
            field="F_APPROVE_USER_ID_A"
            :title="$t('frm_item_recipe_approve_recipeFirstUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="F_APPROVE_USER_NAME_A"
            :title="$t('frm_item_recipe_approve_recipeFirstUser')"
          ></vxe-table-column>
          <vxe-table-column
            field="F_APPROVE_USER_ID_B"
            :title="$t('frm_item_recipe_approve_recipeFirstUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="F_APPROVE_USER_NAME_B"
            :title="$t('frm_item_recipe_approve_recipeFirstUser')"
          ></vxe-table-column>
          <vxe-table-column
            field="F_APPROVE_USER_ID_C"
            :title="$t('frm_item_recipe_approve_recipeFirstUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="F_APPROVE_USER_NAME_C"
            :title="$t('frm_item_recipe_approve_recipeFirstUser')"
          ></vxe-table-column>

          <vxe-table-column
            field="S_APPROVE_USER_ID_A"
            :title="$t('frm_item_recipe_approve_recipeSecondUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="S_APPROVE_USER_NAME_A"
            :title="$t('frm_item_recipe_approve_recipeSecondUser')"
          ></vxe-table-column>
          <vxe-table-column
            field="S_APPROVE_USER_ID_B"
            :title="$t('frm_item_recipe_approve_recipeSecondUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="S_APPROVE_USER_NAME_B"
            :title="$t('frm_item_recipe_approve_recipeSecondUser')"
          ></vxe-table-column>
          <vxe-table-column
            field="S_APPROVE_USER_ID_C"
            :title="$t('frm_item_recipe_approve_recipeSecondUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="S_APPROVE_USER_NAME_C"
            :title="$t('frm_item_recipe_approve_recipeSecondUser')"
          ></vxe-table-column>

          <vxe-table-column
            field="T_APPROVE_USER_ID_A"
            :title="$t('frm_item_recipe_approve_recipeThirdUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="T_APPROVE_USER_NAME_A"
            :title="$t('frm_item_recipe_approve_recipeThirdUser')"
          ></vxe-table-column>
          <vxe-table-column
            field="T_APPROVE_USER_ID_B"
            :title="$t('frm_item_recipe_approve_recipeThirdUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="T_APPROVE_USER_NAME_B"
            :title="$t('frm_item_recipe_approve_recipeThirdUser')"
          ></vxe-table-column>
          <vxe-table-column
            field="T_APPROVE_USER_ID_C"
            :title="$t('frm_item_recipe_approve_recipeThirdUserId')"
          ></vxe-table-column>
          <vxe-table-column
            field="T_APPROVE_USER_NAME_C"
            :title="$t('frm_item_recipe_approve_recipeThirdUser')"
          ></vxe-table-column>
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
          style="background: #fff"
          @page-change="handlePageChange1"
        >
        </vxe-pager>
      </el-col>
      <el-col :span="16">
        <el-container>
          <el-header class="approver-manager-el-header">
            {{ $t("frm_item_recipe_approve_recipeThirdUser") }}
          </el-header>
          <el-main class="approver-manager-el-main">
            <template>
              <vxe-form
                class="recipe-approve-confirm-frm"
                :data="modelApprover"
                title-align="center"
                title-width="130"
                span="12"
                size="mini"
              >
                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_download_modelId')"
                >
                  <vxe-input
                    v-model="modelApprover.MODEL_ID"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_download_eqpType')"
                >
                  <vxe-input
                    v-model="modelApprover.MODEL_TYPE"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <!--                一级-->

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeFirstUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.F_APPROVE_USER_ID_A"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.F_APPROVE_USER_ID_A,
                        'F_APPROVE_USER_NAME_A'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  ref="test"
                  :title="$t('frm_item_recipe_approve_recipeFirstUser')"
                >
                  <vxe-input
                    v-model="modelApprover.F_APPROVE_USER_NAME_A"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeFirstUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.F_APPROVE_USER_ID_B"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.F_APPROVE_USER_ID_B,
                        'F_APPROVE_USER_NAME_B'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeFirstUser')"
                >
                  <vxe-input
                    v-model="modelApprover.F_APPROVE_USER_NAME_B"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeFirstUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.F_APPROVE_USER_ID_C"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.F_APPROVE_USER_ID_C,
                        'F_APPROVE_USER_NAME_C'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeFirstUser')"
                >
                  <vxe-input
                    v-model="modelApprover.F_APPROVE_USER_NAME_C"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <!--                二级-->

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeSecondUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.S_APPROVE_USER_ID_A"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.S_APPROVE_USER_ID_A,
                        'S_APPROVE_USER_NAME_A'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeSecondUser')"
                >
                  <vxe-input
                    v-model="modelApprover.S_APPROVE_USER_NAME_A"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeSecondUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.S_APPROVE_USER_ID_B"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.S_APPROVE_USER_ID_B,
                        'S_APPROVE_USER_NAME_B'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeSecondUser')"
                >
                  <vxe-input
                    v-model="modelApprover.S_APPROVE_USER_NAME_B"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeSecondUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.S_APPROVE_USER_ID_C"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.S_APPROVE_USER_ID_C,
                        'S_APPROVE_USER_NAME_C'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeSecondUser')"
                >
                  <vxe-input
                    v-model="modelApprover.S_APPROVE_USER_NAME_C"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <!--                三级-->

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeThirdUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.T_APPROVE_USER_ID_A"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.T_APPROVE_USER_ID_A,
                        'T_APPROVE_USER_NAME_A'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeThirdUser')"
                >
                  <vxe-input
                    v-model="modelApprover.T_APPROVE_USER_NAME_A"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeThirdUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.T_APPROVE_USER_ID_B"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.T_APPROVE_USER_ID_B,
                        'T_APPROVE_USER_NAME_B'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeThirdUser')"
                >
                  <vxe-input
                    v-model="modelApprover.T_APPROVE_USER_NAME_B"
                    disabled
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeThirdUserId')"
                >
                  <vxe-input
                    v-model="modelApprover.T_APPROVE_USER_ID_C"
                    :disabled="!inputCanEdit"
                    @blur="
                      inputSearchUserName(
                        modelApprover.T_APPROVE_USER_ID_C,
                        'T_APPROVE_USER_NAME_C'
                      )
                    "
                  ></vxe-input>
                </vxe-form-item>

                <vxe-form-item
                  class="vxe-frm-item-narrow"
                  :title="$t('frm_item_recipe_approve_recipeThirdUser')"
                >
                  <vxe-input
                    v-model="modelApprover.T_APPROVE_USER_NAME_C"
                    disabled
                  ></vxe-input>
                </vxe-form-item>
              </vxe-form>
            </template>
          </el-main>
          <el-footer class="approver-manager-el-footer">
            <el-row>
              <el-col :span="12" align="middle">
                <vxe-button
                  v-show="!submitCanShow"
                  :content="$t('btn_edit')"
                  type="button"
                  class="footer-vxe-button"
                  status="primary"
                  @click="btnEdit"
                ></vxe-button>
                <vxe-button
                  v-show="submitCanShow"
                  :content="$t('btn_save')"
                  type="button"
                  class="footer-vxe-button"
                  status="success"
                  @click="btnSave"
                ></vxe-button>
                <vxe-button
                  v-show="submitCanShow"
                  :content="$t('btn_cancel')"
                  type="button"
                  class="footer-vxe-button"
                  @click="btnCancel"
                ></vxe-button>
              </el-col>
            </el-row>
          </el-footer>
        </el-container>
      </el-col>
    </el-row>
  </div>
</template>

<script>
import eqpType from '@/component/select/eqpType/index';
import eqpModel from '@/component/select/eqpModel/index';
export default {
  name: "approverManager",
  components:{
    eqpType,
    eqpModel,
  },
  data() {
    return {
      inputCanEdit: false,
      submitCanShow: false,
      loading: false,
      submitLoading: false,
      selectRow: null,
      modelApprover: {
        MODEL_ID: "",
        MODEL_TYPE: "",
        F_APPROVE_USER_ID_A: "",
        F_APPROVE_USER_NAME_A: "",
        F_APPROVE_USER_ID_B: "",
        F_APPROVE_USER_NAME_B: "",
        F_APPROVE_USER_ID_C: "",
        F_APPROVE_USER_NAME_C: "",
        S_APPROVE_USER_ID_A: "",
        S_APPROVE_USER_NAME_A: "",
        S_APPROVE_USER_ID_B: "",
        S_APPROVE_USER_NAME_B: "",
        S_APPROVE_USER_ID_C: "",
        S_APPROVE_USER_NAME_C: "",
        T_APPROVE_USER_ID_A: "",
        T_APPROVE_USER_NAME_A: "",
        T_APPROVE_USER_ID_B: "",
        T_APPROVE_USER_NAME_B: "",
        T_APPROVE_USER_ID_C: "",
        T_APPROVE_USER_NAME_C: "",
      },
      tableData: [],
      tableData2: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        FAC_ID: "",
        MODEL_TYPE: "",
        MODEL_ID: "",
      },
      tableHeight: window.innerHeight - 220,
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
      xTable.connect(this.$refs.toolbar)
    });
    this.initComboEqpType();
  },
  methods: {
    modelTypeChange() {
      this.searchForm.MODEL_ID=undefined;
      if(this.searchForm.EQP_TYPE){
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      }
      else{
        this.$refs.eqpModel.eqpModelList=[];
      }
    },
    searchEvent() {
      let modelType = this.searchForm.MODEL_TYPE;
      let modelId = this.searchForm.MODEL_ID;
      if (!modelType) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_eqptype'),
          status: "warning",
        });
        return;
      }
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable(modelType, modelId);
    },
    resetEvent() {
      this.$set(this.searchForm, "MODEL_TYPE", null);
      this.$set(this.searchForm, "MODEL_ID", null);
    },
    getTable(modelType, modelId) {
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.systemManagement
        .getAllEqpModelApproverLinkEapModel(modelType, modelId)
        .then((res) => {
          this.tableData = res.data.slice(pageStart,pageEnd);
          this.tablePage1.totalResult = this.$utils.toArray(res.data).length;
          this.loading = false;
        });
    },
    cellClickEvent({ row }) {
      if (this.submitCanShow != true) {
        this.modelApprover = this.$refs.xTable.getCurrentRecord();
      }
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    async btnSave(row) {
      //TODO  一人不可跨两级
      let f = [
        this.modelApprover.F_APPROVE_USER_ID_A,
        this.modelApprover.F_APPROVE_USER_ID_B,
        this.modelApprover.F_APPROVE_USER_ID_C,
      ];
      let s = [
        this.modelApprover.S_APPROVE_USER_ID_A,
        this.modelApprover.S_APPROVE_USER_ID_B,
        this.modelApprover.S_APPROVE_USER_ID_C,
      ];
      let t = [
        this.modelApprover.T_APPROVE_USER_ID_A,
        this.modelApprover.T_APPROVE_USER_ID_B,
        this.modelApprover.T_APPROVE_USER_ID_C,
      ];

      for (let i = 0; i < f.length; i++) {
        if (f[i] && f[i] != "") {
          if (s.indexOf(f[i]) > -1 || t.indexOf(f[i]) > -1) {
            this.$show.openInfo(this.$t("alert_model_approver_manager_002"));
            return;
          }
          if (s[i] && s[i] != "") {
            if (t.indexOf(s[i]) > -1) {
              this.$show.openInfo(this.$t("alert_model_approver_manager_002"));
              return;
            }
          }
        }
      }

      this.$api.systemManagement
        .saveEqpModelApprover(this.modelApprover)
        .then((res) => {
          // console.log(res);
          if (res.status == "200" && res.statusText == "OK") {
            this.$show.saveSuccess();
            //输入框不可编辑
            this.inputCanEdit = false;
            //隐藏保存
            this.submitCanShow = false;
            this.searchEvent();
          } else {
            this.$show.savefailed();
          }
        });
    },
    btnEdit() {
      let row = this.$refs.xTable.getCurrentRecord();
      if (row == null) {
        this.$XModal.message({
          message: "请先选择机台型号！",
          status: "warning",
        });
        return;
      }
      //输入框可编辑
      this.inputCanEdit = true;
      //显示保存
      this.submitCanShow = true;
    },
    btnCancel() {
      //输入框不可编辑
      this.inputCanEdit = false;
      //隐藏保存
      this.submitCanShow = false;
      //记录原始状态
      let modelId = this.modelApprover.MODEL_ID;
      // 清除所有状态
      this.tableData = this.$options.data().tableData;
      this.modelApprover = this.$options.data().modelApprover;

      this.getTable(
        this.searchForm.MODEL_TYPE,
        this.searchForm.MODEL_ID
      ).then(() => {
        for (let i = 0; i < this.tableData.length; i++) {
          if (this.tableData[i].MODEL_ID == modelId) {
            this.modelApprover = this.tableData[i];
            break;
          }
        }
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    inputSearchUserName(editUserId, userNameKey) {
      if (editUserId != null && editUserId != "") {
        //查询出对应userName
        this.$api.systemManagement.getUserByUserId(editUserId).then((res) => {
          let userList = this.$utils.toArray(res.data);
          if (userList.length > 0) {
            this.$set(this.modelApprover, userNameKey, userList[0].USER_NAME);
          } else {
            this.$show.openFailed(this.$t("alert_model_approver_manager_001")); //"User Id有误或不存在！请检查后再试！"
            let userIdKey = userNameKey.replace("_NAME_", "_ID_");
            this.$set(this.modelApprover, userNameKey, "");
            this.$set(this.modelApprover, userIdKey, "");
          }
        });
      } else {
        this.$set(this.modelApprover, userNameKey, "");
      }
    },
  },
};
</script>

<style scoped>
/*.vxe-form{background-color:transparent;}*/
.approver-manager-el-header {
  background-color: #f8f8f9;
  height: 48px !important;
  border: 1px solid #e7e7e7;
  background-color: #f8f8f9;
  color: #606266;
  text-align: center;
  line-height: 48px;
  font-weight: bold;
}

.approver-manager-el-main {
  background-color: #ffffff;
  height: 480px !important;
}

.approver-manager-el-footer {
  background-color: transparent;
  height: 60px !important;
  border: 1px solid #e7e7e7;
}

.vxe-frm-item-narrow {
  font-size: 12px;
}

.footer-vxe-button {
  margin: 13px;
  width: 100px;
}
</style>
