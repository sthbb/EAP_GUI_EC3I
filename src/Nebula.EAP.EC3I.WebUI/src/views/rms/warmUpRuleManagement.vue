<template>
  <el-container class="content">
    <!-- 规则管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item :title="$t('tb_menu_Rule')" field="RULE_ID">
            <template v-slot>
              <vxe-input
                v-model="searchForm.RULE_ID"
                :placeholder="$t('tb_menu_pe_Rule')"
                type="text"
              ></vxe-input>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          custom
          ref="Toolbar"
          style="position:absolute;bottom: 0;right: 10px"
        >
          <template v-slot:tools>
            <vxe-button
              type="submit"
              icon="fa fa-search"
              @click="searchEvent"
              >{{ $t("a_Query") }}</vxe-button
            >
            <vxe-button icon="fa fa-plus" @click="showCreateOrEdit">{{
              $t("a_add")
            }}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
    
    <el-main>
      <vxe-table
      border
      show-header-overflow
      show-overflow
      highlight-hover-row
      highlight-current-row
      ref="xTable"
      :height="WarmUpSpecTableH"
      :align="'center'"
      :data="WarmUpSpecData"
    >
      <vxe-table-column
        type="seq"
        :title="$t('tb_menu_index')"
        width="60"
      ></vxe-table-column>
      <vxe-table-column
        field="RULE_ID"
        :title="$t('tb_menu_Rule')"
      ></vxe-table-column>
      <vxe-table-column
        field="IDLE_TIME"
        :title="$t('tb_menu_IdleTime')"
      ></vxe-table-column>
      <vxe-table-column
        field="QTY"
        :title="$t('tb_menu_Qty')"
      ></vxe-table-column>
      <vxe-table-column field="IS_DUMMY" :title="$t('tb_menu_Dum/Seaon')">
        <template #default="{row}">
          <span v-if="row.IS_DUMMY == 'true'">Dummy</span>
          <span v-else>Season</span>
        </template>
      </vxe-table-column>
      <vxe-table-column field="IS_CHAMBER" :title="$t('tb_menu_IS_CHAMBER')">
        <template #default="{row}">
          <span v-if="row.IS_CHAMBER == 'true'">{{ $t("tb_menu_yes") }}</span>
          <span v-else>{{ $t("tb_menu_no") }}</span>
        </template>
      </vxe-table-column>
      <vxe-table-column field="EVENT_USER" :title="$t('a_action')" width="120">
        <template v-slot="{ row }">
          <vxe-button
            type="text"
            icon="fa fa-pencil"
            :title="$t('btn_edit')"
            @click="OpenEditModal(row)"
          ></vxe-button>
          <vxe-button
            type="text"
            icon="fa fa-trash"
            status="danger"
            :title="$t('btn_del')"
            @click="delWarmUpSpec(row)"
          ></vxe-button>
        </template>
      </vxe-table-column>
    </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager
      :loading="loading"
      :current-page="WarmUpSpectablePage.currentPage"
      :page-size="WarmUpSpectablePage.pageSize"
      :total="WarmUpSpectablePage.totalResult"
      :layouts="[
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'FullJump',
        'Sizes',
        'Total',
      ]"
      style="background: #fff"
      @page-change="handleWarmUpSpecPageChange"
    >
    </vxe-pager>
    </el-footer>
    
    <vxe-modal
      :title="editDisable ? $t('a_edit') : $t('btn_enum_insert')"
      v-model="CreateOrEditdialogVisible"
      width="400px"
      destroy-on-close
      :close-on-click-modal="false"
      :before-close="handleCreateOrEditClose"
    >
      <vxe-form
        ref="WarmUpSpecForm"
        :data="WarmUpSpecFormObj"
        title-width="120px"
        title-align="right"
        :rules="WarmUpSpecRules"
      >
        <vxe-form-item :title="$t('tb_menu_Rule')" field="RULE_ID">
          <vxe-input
            v-model="WarmUpSpecFormObj.RULE_ID"
            :disabled="editDisable"
            :placeholder="$t('tb_menu_pe_Rule')"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_IdleTime')" field="IDLE_TIME">
          <vxe-input
            v-model="WarmUpSpecFormObj.IDLE_TIME"
            type="number"
            min="0"
            :placeholder="$t('tb_menu_pe_FreeTime')"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_Qty')" field="QTY">
          <vxe-input
            v-model="WarmUpSpecFormObj.QTY"
            type="number"
            min="0"
            :placeholder="$t('tb_menu_pe_Qty')"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_Dum/Seaon')" field="IS_DUMMY">
          <vxe-radio-group v-model="WarmUpSpecFormObj.IS_DUMMY">
            <vxe-radio-button :label="true" content="Dummy"></vxe-radio-button>
            <vxe-radio-button :label="false" content="Season"></vxe-radio-button>
          </vxe-radio-group>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_IS_CHAMBER')" field="IS_CHAMBER">
          <vxe-switch
            v-model="WarmUpSpecFormObj.IS_CHAMBER"
          ></vxe-switch> </vxe-form-item
        ><br />
        <vxe-form-item style="float: right">
          <el-button @click="handleCreateOrEditClose">{{
            $t("btn_cancel")
          }}</el-button>
          <el-button type="primary" @click="onSubmit">{{
            $t("login_button_confirm")
          }}</el-button>
        </vxe-form-item>
      </vxe-form>
    </vxe-modal>
  </el-container>
</template>

<script>
export default {
  name: "warmUpRuleManagement",
  data() {
    const checkNumber = (rule, value, callback) => {
      if (value < 0) {
        callback(new Error("$t('tb_menu_pe_great')"));
      }
    };
    return {
      searchForm: {
        RULE_ID: "",
      },
      WarmUpSpecTableH: "100%",
      WarmUpSpecData: [],
      WarmUpSpectablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      loading: false,
      CreateOrEditdialogVisible: false,
      WarmUpSpecFormObj: {
        RULE_ID: "",
        IDLE_TIME: 0,
        QTY: 0,
        IS_DUMMY: "false",
        IS_CHAMBER: true,
        EVENT_TIME: "",
      },
      editDisable: false,
      WarmUpSpecRules: {
        RULE_ID: [
          {
            required: true,
            message: this.$t("tb_menu_pe_Rule"),
            trigger: "blur",
          },
        ],
        IDLE_TIME: [
          {
            required: true,
            message: this.$t("tb_menu_pe_FreeTime"),
            trigger: "blur",
          },
          // {validator: checkNumber, trigger: 'blur'},
        ],
        QTY: [
          {
            required: true,
            message: this.$t("tb_menu_pe_Qty"),
            trigger: "blur",
          },
          // {validator: checkNumber, trigger: 'blur'},
        ],
      },
    };
  },
  created() {
    this.searchEvent(true);
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.Toolbar);
    });
  },
  methods: {
    searchEvent(isShowMsg) {
      this.$api.rms
        .GetAllEqpCHRulesSpec(
          this.searchForm.RULE_ID,
          this.WarmUpSpectablePage.currentPage,
          this.WarmUpSpectablePage.pageSize
        )
        .then((res) => {
          if (res.data.isOk) {
            this.WarmUpSpecData = res.data.data;
            this.WarmUpSpectablePage.totalResult = res.data["total"];
            if (res.data&&res.data.total == 0) {
              this.$show.not_find_data();
            } else {
              this.$show.showMsg(res);
            }
          } else {
            this.WarmUpSpecData = [];
            this.WarmUpSpectablePage.totalResult = 0;
          }
        })
        .catch(function(error) {
          this.$show.openFailed(error);
        });
    },
    resetEvent() {
      this.searchForm = {
        RULE_ID: "",
      };
      this.searchEvent(true);
    },
    showCreateOrEdit() {
      this.WarmUpSpecFormObj = {
        RULE_ID: "",
        IDLE_TIME: 0,
        QTY: 0,
        IS_DUMMY: "false",
        IS_CHAMBER: true,
        EVENT_TIME: "",
      };
      this.editDisable = false;
      this.CreateOrEditdialogVisible = true;
    },
    handleWarmUpSpecPageChange({ currentPage, pageSize }) {
      this.WarmUpSpectablePage.currentPage = currentPage;
      this.WarmUpSpectablePage.pageSize = pageSize;
      this.searchEvent(true);
    },
    handleCreateOrEditClose() {
      this.CreateOrEditdialogVisible = false;
    },
    async onSubmit() {
      const errMap = await this.$refs.WarmUpSpecForm.validate().catch(
        (errMap) => errMap
      );
      if (errMap) {
        return;
      }
      let params = {
        RULE_ID: this.WarmUpSpecFormObj.RULE_ID,
        IDLE_TIME: this.WarmUpSpecFormObj.IDLE_TIME,
        QTY: this.WarmUpSpecFormObj.QTY,
        IS_DUMMY: this.WarmUpSpecFormObj.IS_DUMMY,
        IS_CHAMBER: this.WarmUpSpecFormObj.IS_CHAMBER,
        EVENT_TIME: this.WarmUpSpecFormObj.EVENT_TIME,
      };
      this.$api.rms.CreateOrUpdateEqpCHRuleSpec(params).then((res) => {
        this.$show.showMsg(res);
        if (res.data.isOk) {
          this.searchEvent(false);
          this.CreateOrEditdialogVisible = false;
        }
      });
    },
    OpenEditModal(row) {
      this.WarmUpSpecFormObj = {
        RULE_ID: row.RULE_ID,
        IDLE_TIME: row.IDLE_TIME,
        QTY: row.QTY,
        IS_DUMMY: row.IS_DUMMY == "true" ? true : false,
        IS_CHAMBER: row.IS_CHAMBER == "true" ? true : false,
        EVENT_TIME: row.EVENT_TIME,
      };
      this.editDisable = true;
      this.CreateOrEditdialogVisible = true;
    },
    delWarmUpSpec(row) {
      this.$confirm(this.$t("tb_menu_del_data")).then((type) => {
        //'您确定要删除该数据?'
        if (type === "confirm") {
          this.loading = true;
          let param = {
            list: [
              {
                RULE_ID: row.RULE_ID,
              },
            ],
          };
          this.$api.rms
            .DeleteCHRuleSpec(param)
            .then((res) => {
              this.$show.showMsg(res);
              if (res.data.isOk) {
                this.searchEvent(false);
              }
              this.loading = false;
            })
            .catch(function(error) {
              this.$show.openFailed(error);
              this.loading = false;
            });
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.content {
  height: 100%;
}
.el-header, .el-main, .el-footer {
  padding: 0;
}
</style>