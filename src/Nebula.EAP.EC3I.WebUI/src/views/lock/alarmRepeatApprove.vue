<template>
  <vxe-form :data="dataForm" :title-width="100" title-align="right">
    <el-row>
      <el-col :span="12" class="text-center">
        <div>
          <!-- 设备工站 -->
          <vxe-form-item
            span="24"
            :title="$t('tb_eqp_type_kind')"
            field="EQP_TYPE"
          >
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.EQP_TYPE"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 设备型号 -->
          <vxe-form-item
            span="24"
            :title="$t('tb_eqp_type_num')"
            field="MODEL_ID"
          >
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.MODEL_ID"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 设备编号 -->
          <vxe-form-item span="24" :title="$t('tb_eqp_id')" field="EQP_ID">
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.EQP_ID"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 警报编号 -->
          <vxe-form-item span="24" :title="$t('tb_alarm_id')" field="ALARM_ID">
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.ALARM_ID"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 警报等级 -->
          <vxe-form-item
            span="24"
            :title="$t('tb_alarm_level')"
            field="ALARM_LEVEL"
          >
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.ALARM_LEVEL"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 警报清除编码 -->
          <vxe-form-item
            span="24"
            :title="$t('tb_menu_Alarmclearcode')"
            field="ALARM_CLEAR_CODE"
          >
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.ALARM_CLEAR_CODE"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 时间段 -->
          <vxe-form-item
            span="24"
            :title="$t('tb_time_period')"
            field="REPEAT_TIME"
          >
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.REPEAT_TIME"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 单位 -->
          <vxe-form-item span="24" :title="$t('Unit')" field="REPEAT_UNIT">
            <template v-slot>
              <vxe-input
                size="mini"
                v-model="dataForm.REPEAT_UNIT"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
        </div>
      </el-col>
      <el-col :span="12" class="text-center">
        <!-- 次数 -->
        <vxe-form-item span="24" :title="$t('tb_count')" field="REPEAT_COUNT">
          <template v-slot>
            <vxe-input
              size="mini"
              v-model="dataForm.REPEAT_COUNT"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 动作 -->
        <vxe-form-item
          span="24"
          :title="$t('tb_lock_action')"
          field="REPEAT_ACTION"
        >
          <template v-slot>
            <vxe-input
              size="mini"
              v-model="dataForm.REPEAT_ACTION"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 审核版本 -->
        <vxe-form-item span="24" :title="$t('tb_ewi_ver')" field="ALARM_VER">
          <template v-slot>
            <vxe-input
              size="mini"
              v-model="dataForm.ALARM_VER"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 审核状态 -->
        <vxe-form-item
          span="24"
          :title="$t('frm_item_approveState')"
          field="APPROVE_STATE"
        >
          <template v-slot>
            <vxe-input
              size="mini"
              v-model="dataForm.APPROVE_STATE"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 一级审核人员 -->
        <vxe-form-item
          span="24"
          :title="$t('frm_item_recipe_approve_recipeFirstUser')"
          field="FIRST_AUDIT_USER"
        >
          <template v-slot>
            <vxe-input
              v-model="dataForm.FIRST_AUDIT_USER"
              size="mini"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 一级审核时间 -->
        <vxe-form-item
          span="24"
          :title="$t('frm_item_recipe_approve_recipeFirstTime')"
          field="FIRST_AUDIT_TIME"
        >
          <template v-slot>
            <vxe-input
              v-model="dataForm.FIRST_AUDIT_TIME"
              size="mini"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 二级审核人员 -->
        <vxe-form-item
          span="24"
          :title="$t('frm_item_recipe_approve_recipeSecondUser')"
          field="SECOND_AUDIT_USER"
        >
          <template v-slot>
            <vxe-input
              v-model="dataForm.SECOND_AUDIT_USER"
              size="mini"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
        <!-- 二级审核时间 -->
        <vxe-form-item
          span="24"
          :title="$t('frm_item_recipe_approve_recipeSecondTime')"
          field="SECOND_AUDIT_TIME"
        >
          <template v-slot>
            <vxe-input
              v-model="dataForm.SECOND_AUDIT_TIME"
              size="mini"
              disabled
            ></vxe-input>
          </template>
        </vxe-form-item>
      </el-col>
    </el-row>
    <el-row :span="24" class="rowCenter">
      <!-- 警报内容 -->
      <vxe-form-item span="24" :title="$t('tb_alarm_desc')" field="ALARM_TEXT">
        <template v-slot>
          <vxe-input
            v-model="dataForm.ALARM_TEXT"
            style="width: 350px"
            disabled
          ></vxe-input>
        </template>
      </vxe-form-item>
    </el-row>
    <el-row :span="24" class="rowCenter">
      <!-- 原因 -->
      <vxe-form-item span="24" :title="$t('tb_Audit_Reasons')" field="REMARK">
        <template v-slot>
          <vxe-input
            v-model="dataForm.REMARK"
            style="width: 350px"
          ></vxe-input>
        </template>
      </vxe-form-item>
    </el-row>
    <el-row :span="24" class="rowCenter" v-if="dataForm.isCheck === false">
      <vxe-form-item>
        <vxe-button
          v-if="dataForm.APPROVE_STATE != 'Y'"
          size="mini"
          status="primary"
         :content="$t('btn_approve')"
          @click="btnApprove(false)"
        ></vxe-button>
        <vxe-button
          size="mini"
          status="warning"
          :content="$t('btn_recipe_setting_lock')"
          @click="btnApprove(true)"
        ></vxe-button>
      </vxe-form-item>
    </el-row>
  </vxe-form>
</template>

<script>
export default {
  props: {
    dataForm: {
      type: Object,
      default: function () {
        return {
          isCheck: true,
          FAC_ID: "",
          EQP_TYPE: "",
          ALARM_ID: "",
          MODEL_ID: "",
          EQP_ID: "",
          ALARM_LEVEL: "",
          ALARM_TEXT: "",
          ALARM_CLEAR_CODE: "",
          REPEAT_TIME: "",
          REPEAT_COUNT: "",
          REPEAT_ACTION: "",
          NOTIFY_EMAIL: "",
          REPEAT_UNIT: "",
          APPROVE_STATE: "",
          FIRST_AUDIT_USER: "",
          FIRST_AUDIT_TIME: "",
          SECOND_AUDIT_USER: "",
          SECOND_AUDIT_TIME: "",
          REMARK: "",
        };
      },
    },
  },
  methods: {
    btnApprove(data) {
      let param = {
        IsLock: data,
        FAC_ID: this.dataForm.FAC_ID ?? "",
        EQP_TYPE: this.dataForm.EQP_TYPE ?? "",
        ALARM_ID: this.dataForm.ALARM_ID ?? "",
        MODEL_ID: this.dataForm.MODEL_ID ?? "",
        EQP_ID: this.dataForm.EQP_ID ?? "",
        ALARM_VER: this.dataForm.ALARM_VER ?? "",
        ALARM_LEVEL: this.dataForm.ALARM_LEVEL ?? "",
        ALARM_TEXT: this.dataForm.ALARM_TEXT ?? "",
        ALARM_CLEAR_CODE: this.dataForm.ALARM_CLEAR_CODE ?? "",
        REPEAT_TIME: this.dataForm.REPEAT_TIME ?? "",
        REPEAT_COUNT: this.dataForm.REPEAT_COUNT ?? "",
        REPEAT_ACTION: this.dataForm.REPEAT_ACTION ?? "",
        NOTIFY_EMAIL: this.dataForm.NOTIFY_EMAIL ?? "",
        REPEAT_UNIT: this.dataForm.REPEAT_UNIT ?? "",
        APPROVE_STATE: this.dataForm.APPROVE_STATE ?? "",
        FIRST_AUDIT_USER: this.dataForm.FIRST_AUDIT_USER ?? "",
        FIRST_AUDIT_TIME: this.dataForm.FIRST_AUDIT_TIME ?? "",
        SECOND_AUDIT_USER: this.dataForm.SECOND_AUDIT_USER ?? "",
        SECOND_AUDIT_TIME: this.dataForm.SECOND_AUDIT_TIME ?? "",
        REMARK: this.dataForm.REMARK ?? "",
      };
      if (!data) {
        this.$XModal.confirm(this.$t("tb_confirm_approve")).then((type) => {
          //'确认审核通过？'
          if (type === "confirm") {
            this.$emit("approveAlarm", param);
          }
        });
      } else {
        if (!this.dataForm.REMARK) {
          this.$XModal.message({
            message: this.$t("tb_enter_lock_reason"),
            status: "warning",
          });
          return;
        }
        this.$XModal.confirm(this.$t("tb_lock_confirm")).then((type) => {
          if (type === "confirm") {
            this.$emit("approveAlarm", param);
          }
        });
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.text-center {
  text-align: center;
}
.rowCenter {
  display: flex;
  align-items: center;
  justify-content: center;
}
</style>