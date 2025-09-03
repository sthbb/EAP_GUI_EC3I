<template>
  <div class="recipe-approval">
    <vxe-form ref="approvalForm" :data="approvalForm" title-width="100px" :rules="approvalFormRule"
      @submit="submitForm">
      <div>
        <vxe-form-item :title="$t('approve_type')" field="APPROVE_TYPE">
          <template #default="{ data }">
            <vxe-select v-model="data.APPROVE_TYPE" :placeholder="$t('tg_placeholder')"
              :disabled="approvalType === 'see'" @change="getApproveConfig">
              <vxe-option value="Recipe" :label="$t('recipe')"></vxe-option>
              <vxe-option value="EWI" label="EWI"></vxe-option>
              <vxe-option value="AlarmRepeat" :label="$t('alarm_repeat')"></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
      </div>
      <div>
        <vxe-form-item :title="$t('factory')" field="FAC_ID">
          <template #default="{ data }">
            <fac v-model="data.FAC_ID" :placeholder="$t('tg_placeholder')" :disabled="approvalType === 'see'"
              @change="getApproveConfig">
            </fac>
          </template>
        </vxe-form-item>
      </div>
      <div>
        <vxe-form-item :title="$t('frm_item_recipe_upload_eqpType')" field="EQP_TYPE">
          <template #default="{ data }">
            <eqp-type v-model="data.EQP_TYPE" :placeholder="$t('tg_placeholder')" filterable clearable
              :disabled="approvalType === 'see'" @change="changeEqpType"></eqp-type>
          </template>
        </vxe-form-item>
      </div>
      <div>
        <vxe-form-item :title="$t('tb_eqp_type_num')" field="MODEL_ID">
          <eqp-model ref="eqpModel" v-model="approvalForm.MODEL_ID" filterable :placeholder="$t('tg_placeholder')"
            clearable :disabled="approvalType === 'see'" @change="getApproveConfig"></eqp-model>
        </vxe-form-item>
      </div>
      <div>
        <vxe-form-item :title="$t('approval_setting')" field="APPROVE_CONFIG">
          <div style="width: 180px">
            <BaseApproval :approvalUsers="approvalUsers" @change="confrimApproval"
              :approvalConfig="approvalForm.APPROVE_CONFIG || []" :approvalType="approvalType"
              :showState="approvalType === 'see'" />
          </div>
        </vxe-form-item>
      </div>

      <div>
        <vxe-form-item>
          <template #default>
            <vxe-button status="primary" type="submit" v-if="approvalType === 'edit'" class="confirm-approval">{{
                $t("confirm")
            }}</vxe-button>
            <el-button @click="viewHistory" v-if="approvalType === 'edit'">{{
                $t("approval_history")
            }}</el-button>
          </template>
        </vxe-form-item>
      </div>
    </vxe-form>

    <el-dialog :title="$t('approval_history')" :visible.sync="dialogVisible" width="40%" :before-close="
      () => {
        dialogVisible = false;
      }
    ">
      <div>
        <el-table :data="tableData" border>
          <el-table-column v-for="item in getColumn" :key="item.prop" :label="item.label" :prop="item.prop"
            align="center" />
          <el-table-column :label="$t('a_action')" align="center">
            <template slot-scope="scope">
              <el-popover placement="right" width="300" popper-class="approval-box" trigger="click">
                <div style="width: 276px">
                  <BaseApproval :approvalUsers="approvalUsers" :approvalConfig="approveConfig(scope.row)"
                    approvalType="see" />
                </div>
                <el-button slot="reference" v-if="
                  scope.row.APPROVE_CONFIG &&
                  scope.row.APPROVE_CONFIG.length > 0
                ">{{ $t("btn_recipe_setting_view") }}</el-button>
              </el-popover>
            </template>
          </el-table-column>
        </el-table>
        <div style="margin-top: 20px">
          <el-pagination @size-change="
            (e) => {
              handleHistoryChange(e, 1);
            }
          " @current-change="
  (e) => {
    handleHistoryChange(e, 2);
  }
" :current-page.sync="historyParams.page" :page-sizes="[10, 20, 30, 50, 100]" :page-size="10"
            layout="total, sizes, prev, pager, next, jumper" :total="historyParams.total">
          </el-pagination>
        </div>
      </div>
      <span slot="footer">
        <el-button type="primary" @click="dialogVisible = false">{{
            $t("a_close")
        }}</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import fac from "@/component/select/facID/index";
import BaseApproval from "@/component/baseApproval.vue";
export default {
  components: {
    BaseApproval,
    eqpType,
    eqpModel,
    fac,
  },
  data() {
    return {
      approvalForm: {
        MODEL_ID: "",
        EQP_TYPE: "",
        APPROVE_TYPE: "",
        FAC_ID: "",
        APPROVE_CONFIG: [],
      },
      approvalFormRule: {
        APPROVE_TYPE: [
          { required: true, message: this.$t("please_choose_approve_type") },
        ],
        FAC_ID: [{ required: true, message: this.$t("please_choose_factory") }],
        APPROVE_CONFIG: [
          {
            required: true,
            message: this.$t("please_setting_approval_process"),
          },
        ],
        EQP_TYPE: [
          {
            required: true,
            message: this.$t("please_choose_recipe_upload_eqpType"),
          },
        ],
        MODEL_ID: [
          { required: true, message: this.$t("please_choose_epq_num") },
        ],
      },
      eqpTypeList: [],
      eqpModelList: [],
      dialogVisible: false,
      historyParams: {
        page: 1,
        size: 10,
        total: 0,
      },
      approvalUsers: [
        { USER_NAME: "hee", USER_ID: 1 },
        { USER_NAME: "heeee", USER_ID: 2 },
        { USER_NAME: "heeeee", USER_ID: 3 },
      ],
      tableData: [],
      approvalType: "see",
    };
  },
  async created() {
    this.initData(this.$route.query);
    this.getAllApprover();
  },
  mounted() { },
  computed: {
    getColumn() {
      return [
        {
          prop: "APPROVE_TYPE",
          label: this.$t("approve_type"),
        },
        {
          prop: "FAC_ID",
          label: this.$t("factory"),
        },
        {
          prop: "EQP_TYPE",
          label: this.$t("frm_item_recipe_upload_eqpType"),
        },
        {
          prop: "MODEL_ID",
          label: this.$t("tb_eqp_type_num"),
        },
        {
          prop: "EVENT_TIME",
          label: this.$t("tb_strip_sum_eventTime"),
        },
        {
          prop: "EVENT_USER",
          label: this.$t("tb_menu_operator"),
        },
      ];
    },
    approveConfig() {
      return function (data) {
        return data.APPROVE_CONFIG ? JSON.parse(data.APPROVE_CONFIG) : [];
      };
    },
  },
  methods: {
    // 初始化数据
    initData(query) {
      const { type = 'edit' } = query
      const getData = localStorage.getItem("currentRecipeApproval");
      const currentRecipeApproval = getData ? JSON.parse(getData) : { MODEL_ID: '', EQP_TYPE: '', APPROVE_TYPE: "", FAC_ID: '', APPROVE_CONFIG: [] };
      this.approvalType = type;
      // this.$refs["approvalForm"]?.resetFields();
      this.clearApprovalForm();
      this.getAllEqpType()
      this.approvalForm = currentRecipeApproval;
      type === 'see' && localStorage.removeItem("currentRecipeApproval");


    },
    //清空approvalForm表单的数据
    clearApprovalForm() {
      this.approvalForm = {
        MODEL_ID: "",
        EQP_TYPE: "",
        APPROVE_TYPE: "",
        FAC_ID: "",
        APPROVE_CONFIG: []
      }
    },
    //从子级获取配置
    confrimApproval(data) {
      this.approvalForm.APPROVE_CONFIG = data;
    },
    // 保存
    async submitForm() {
      // this.$refs[formName].validate(async (valid) => {
      //   if (!valid) {
      //     return;
      //   }
      if (this.approvalForm.APPROVE_CONFIG.length === 0) {
        this.$XModal.message({
          message: this.$t("tb_enter_approve_config"),
          status: "warning",
        });
        return;
      }
      const { SaveRecipeApproveConfig } = this.$api.eqpManagement;
      const { data: { IsOk = false } = {} } =
        (await SaveRecipeApproveConfig(this.approvalForm)) || {};
      IsOk
        ? this.$show.success(this.$t("a_exec_success"))
        : this.$show.openFailed(this.$t("a_exec_failed"));
      // });
    },
    // 设备类型
    async getAllEqpType() {
      const { getAllEqpType } = this.$api.eqpManagement;
      const { data = [] } = (await getAllEqpType()) || {};
      this.eqpTypeList = data;
    },
    // 设备类型筛选
    changeEqpType() {
      this.approvalForm = { ...this.approvalForm, MODEL_ID: "" };
      if (this.approvalForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.approvalForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
      this.getApproveConfig();
    },
    //审批配置
    async getApproveConfig() {
      //审核类型、厂别、设备工站、设备型号有一个没有选择就不请求查询
      if (
        !this.approvalForm.APPROVE_TYPE ||
        !this.approvalForm.FAC_ID ||
        !this.approvalForm.MODEL_ID ||
        !this.approvalForm.EQP_TYPE
      ) {
        return;
      }
      const { GetApproveConfig } = this.$api.eqpManagement;
      const { data: { list = {} } = {} } =
        (await GetApproveConfig({
          approveType: this.approvalForm.APPROVE_TYPE,
          facId: this.approvalForm.FAC_ID,
          modelId: this.approvalForm.MODEL_ID,
          eqpType: this.approvalForm.EQP_TYPE,
        })) || {};
      this.approvalForm = {
        ...this.approvalForm,
        APPROVE_CONFIG: list?.APPROVE_CONFIG || [],
      };
    },
    //审核人员
    async getAllApprover() {
      const { GetAllApprover } = this.$api.eqpManagement;
      const { data: { list = [] } = {} } = (await GetAllApprover()) || {};
      this.approvalUsers = list;
    },
    //去审批历史
    async viewHistory() {
      if (
        !this.approvalForm.APPROVE_TYPE ||
        !this.approvalForm.FAC_ID ||
        !this.approvalForm.MODEL_ID ||
        !this.approvalForm.EQP_TYPE
      ) {
        this.$show.openWarning(this.$t("please_choose_approve_required"));
        return;
      }
      this.changeHistoryParams({
        approveType: this.approvalForm.APPROVE_TYPE,
        facId: this.approvalForm.FAC_ID,
        modelId: this.approvalForm.MODEL_ID,
        eqpType: this.approvalForm.EQP_TYPE,
      });
      await this.getApproveConfigHistory();
    },
    // 审批历史参数
    changeHistoryParams(params) {
      this.historyParams = { ...this.historyParams, ...params };
    },
    // 审批历史
    async getApproveConfigHistory() {
      const { GetApproveConfigHistory } = this.$api.eqpManagement;
      const { data: { list = [], total = 0 } = {} } =
        (await GetApproveConfigHistory(this.historyParams)) || {};
      if (list.length == 0) {
        this.$show.not_find_data();
      } else {
        this.dialogVisible = true;
      }
      this.tableData = list;
      this.historyParams.total = total;
    },
    // 审批历史分页
    handleHistoryChange(e, n) {
      const params = { ...(n === 1 ? { size: e, page: 1 } : { page: e }) };
      this.changeHistoryParams(params);
      this.getApproveConfigHistory();
    },
  },
  watch: {
    $route(to, from) {
      //监听路由是否变化
      to.query.type !== from.query.type && this.initData(to.query);
    },
  },
};
</script>
<style lang="scss" scoped>
/deep/ .vxe-form {
  .vxe-form-item {
    display: grid;
    grid-template-columns: auto auto 1fr;
  }
}

.recipe-approval {
  background: #fff;
  width: 100%;
  min-height: 700px;
  height: 100%;
  padding: 20px;
  border-radius: 10px;

  .confirm-approval {
    margin-left: 100px;
    // font-size: 18px;
    width: 160px;
  }
}
</style>
