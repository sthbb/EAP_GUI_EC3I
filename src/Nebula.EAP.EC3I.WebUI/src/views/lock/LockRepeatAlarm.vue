<template>
  <!-- <div class="efficiency-container" style="min-height: 840px;min-width: 940px"> -->
  <el-container class="content">
    <!-- 重复报警锁机管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item
            :title="$t('frm_item_recipe_upload_eqpType')"
            field="eqpType"
          >
            <template v-slot>
              <vxe-select
                v-model="searchForm.eqpType"
                :placeholder="$t('tg_placeholder')"
                @change="getEqpModelByType"
              >
                <vxe-option
                  v-for="(item, index) in allEqpType"
                  :key="index"
                  :value="item"
                  :label="item ? item : $t('no_data')"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>

          <vxe-form-item :title="$t('tg_eqp_model')" field="modelId">
            <template v-slot>
              <vxe-select
                v-model="searchForm.modelId"
                :placeholder="$t('tg_placeholder')"
                @change="getAlarmSpec"
              >
                <vxe-option
                  v-for="(item, index) in allModelId"
                  :key="index"
                  :value="item"
                  :label="item ? item : $t('no_data')"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_alarm_id')" field="alarmId">
            <template v-slot>
              <vxe-input
                v-model="searchForm.alarmId"
                :placeholder="$t('tg_placeholder_input')"
                @keyup.enter.native="getAlarmSpec"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_alarm_name')" field="alarmText">
            <template v-slot>
              <vxe-input
                v-model="searchForm.alarmText"
                :placeholder="$t('tg_placeholder_input')"
                @keyup.enter.native="getAlarmSpec"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_lock_configured')" field="isSetAction">
            <template v-slot>
              <vxe-select
                v-model="searchForm.isSetAction"
                :placeholder="$t('tg_placeholder')"
                @change="getAlarmSpec"
                style="width: 100px"
              >
                <vxe-option
                  v-for="(item, index) in allIsSetAction"
                  :key="index"
                  :value="item.value"
                  :label="item.label ? item.label : $t('no_data')"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_approveState')"
            field="alarmState"
          >
            <template v-slot>
              <vxe-select
                v-model="searchForm.alarmState"
                :placeholder="$t('tg_placeholder')"
                @change="getAlarmSpec"
                style="width: 100px"
              >
                <vxe-option
                  v-for="(item, index) in allAlarmState"
                  :key="index"
                  :value="item.value"
                  :label="item.label ? item.label : $t('no_data')"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          ref="toolbar"
          custom
          style="position: absolute;bottom: 0;right: 10px;"
        >
          <template #tools>
            <vxe-button
              icon="fa fa-search"
              @click.native.prevent="getAlarmSpec()"
              >{{ $t("btn_query") }}
            </vxe-button>
            <vxe-button
              icon="fa fa-save"
              @click.native.prevent="InsertOrUpdateAlarmSpec()"
              >{{ $t("btn_save") }}
            </vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
    
    <el-main>
      <vxe-table
      border
      show-overflow
      resizable
      keep-source
      auto-resize
      highlight-current-row
      ref="xTree"
      :height="tableHeight"
      :toolbar="{ id: 'toolbarMenu', refresh: true, zoom: true }"
      :edit-config="{
        trigger: 'click',
        mode: 'row',
        showStatus: true,
        showIcon: false,
        activeMethod: activeCellMethod,
      }"
      :highlight-hover-row="true"
      :checkbox-config="{ highlight: true }"
      :edit-rules="validRules"
      @edit-closed="editClosedEvent"
      :data="
        treeData.slice(
          (tablePage1.currentPage - 1) * tablePage1.pageSize,
          tablePage1.currentPage * tablePage1.pageSize
        )
      "
    >
      <vxe-table-column
        align="center"
        type="checkbox"
        width="40"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column
        align="center"
        width="120"
        field="EQP_ID"
        :title="$t('frm_item_eqpId')"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column
        align="center"
        width="120"
        field="ALARM_ID"
        :title="$t('tb_alarm_id')"
      ></vxe-table-column>
      <vxe-table-column
        minWidth="300"
        field="ALARM_TEXT"
        :title="$t('tb_alarm_desc')"
      ></vxe-table-column>
      <vxe-table-column
        align="center"
        minWidth="50"
        field="REPEAT_TIME"
        :title="$t('tb_time_period')"
        :edit-render="{ name: 'input', attrs: { type: 'number' } }"
      ></vxe-table-column>
      <vxe-table-column
        align="center"
        width="160"
        field="REPEAT_UNIT"
        :title="$t('Unit')"
      >
        <template v-slot="row">
          <el-select
            style="width:100%"
            v-model="row.row.REPEAT_UNIT"
            collapse-tags
            :placeholder="getSelectLabel(row.row.REPEAT_UNIT)"
            clearable
            :disabled="searchForm.alarmState !== 'Y'"
          >
            <el-option
              v-for="item in ClassList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </template>
      </vxe-table-column>
      <vxe-table-column
        align="center"
        width="100"
        field="REPEAT_COUNT"
        :title="$t('tb_count')"
        :edit-render="{ name: 'input', attrs: { type: 'number' } }"
      ></vxe-table-column>
      <vxe-table-column
        align="center"
        width="160"
        field="REPEAT_ACTION"
        :title="$t('tb_lock_action')"
      >
        <template v-slot="row">
          <el-select
            style="width:100%"
            v-model="row.row.REPEAT_ACTION"
            collapse-tags
            :placeholder="getSelectLabel(row.row.REPEAT_ACTION)"
            clearable
            :disabled="searchForm.alarmState !== 'Y'"
          >
            <el-option
              v-for="item in actionList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </template>
      </vxe-table-column>
      <vxe-table-column
        align="center"
        width="100"
        field="ALARM_STATE"
        :title="$t('frm_item_approveState')"
      ></vxe-table-column>
    </vxe-table>
    </el-main>
    
    <el-footer>
      <vxe-pager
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
export default {
  name: "LockRepeatAlarm",
  data() {
    return {
      tableHeight: "100%",
      editUser: "",
      treeData: [],
      allEqpType: [],
      allModelId: [],
      allAlarmState: [],
      allIsSetAction: [],
      actionList: [
        {
          label: "Notify",
          value: "Notify",
        },
        {
          label: "Send Email",
          value: "Send Email",
        },
        {
          label: "Stop Eqp",
          value: "Stop Eqp",
        },
        {
          label: "Hold Lot",
          value: "Hold Lot",
        },
      ],
      ClassList: [
        {
          label: this.$t("tb_lock_class"),
          value: "Shift",
        },
        {
          label: this.$t("tb_lock_min"),
          value: "Min",
        },
        {
          label: this.$t("tb_lock_hour"),
          value: "Hour",
        },
      ],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      validRules: {
        REPEAT_TIME: [
          {
            pattern: "^[1-9]*[1-9][0-9]*$",
            message: this.$t("tb_lock_incorrect_format"),
          },
        ],
        REPEAT_COUNT: [
          {
            pattern: "^[1-9]*[1-9][0-9]*$",
            message: this.$t("tb_lock_incorrect_format"),
          },
        ],
      },
      originalData: [],
      audited: true,
      searchForm: {
        eqpType: "",
        modelId: "",
        alarmId: "",
        alarmText: "",
        isSetAction: "NO",
        alarmState: "Y",
      },
    };
  },
  created() {
    this.allIsSetAction = this.$CommonUtils.isSaveAlarmAction;
    this.allAlarmState = this.$CommonUtils.alarmState;
    this.getEqpType();
    this.username();
    this.$nextTick(() => {
      this.$refs.xTree.connect(this.$refs.toolbar)
    })
  },
  methods: {
    activeCellMethod({ row }) {
      return this.searchForm.alarmState === "Y";
    },
    getEqpType() {
      return new Promise((resolve) => {
        this.$ept.Common.getEqpType().then((res) => {
          this.allEqpType = res.data;
          if (this.allEqpType.length > 0) {
            this.searchForm.eqpType = this.allEqpType[0];
          } else {
            this.searchForm.eqpType = "";
          }
        });
      });
    },
    getEqpModelByType() {
      this.searchForm.modelId = "";
      this.allModelId = [];
      if (this.searchForm.eqpType === "") {
        return;
      }
      return new Promise((resolve) => {
        this.$ept.Common.getEqpModelByType(this.searchForm.eqpType).then(
          (res) => {
            this.allModelId = res.data;
          }
        );
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
    },
    getAlarmSpec() {
      this.originalData = [];
      if (this.searchForm.modelId === "") {
        this.$message({
          message: this.$t("tg_placeholder_input"),
          type: "warning",
        });
        return;
      }
      return new Promise((resolve) => {
        this.$ept.Report.getAlarmSpec(
          this.searchForm.modelId,
          this.searchForm.alarmId,
          this.searchForm.alarmText,
          this.searchForm.isSetAction,
          this.searchForm.alarmState
        ).then((res) => {
          // console.log("查询数据",res.data)
          //保存原始记录，留作以后对比
           if (res.data&&res.data.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (res.data.length == 0) {
              this.$show.not_find_data();
            }
          res.data.forEach((e) => {
            this.originalData.push({
              EQP_ID: e.EQP_ID,
              ALARM_ID: e.ALARM_ID,
              ALARM_TEXT: e.ALARM_TEXT,
              REPEAT_ACTION: e.REPEAT_ACTION,
              REPEAT_COUNT: e.REPEAT_COUNT,
              REPEAT_TIME: e.REPEAT_TIME,
              REPEAT_UNIT: e.REPEAT_UNIT,
              MODEL_ID: e.MODEL_ID,
              ALARM_STATE: e.ALARM_STATE,
              EVENT_NAME: e.EVENT_NAME,
            });
          });
          this.treeData = res.data;
          this.tablePage1.totalResult = this.treeData.length;
          this.tablePage1.currentPage = 1;
        });
      });
    },
    //下拉框回显内容
    getSelectLabel(value) {
      let result = "";
      if (value == "") {
        result = this.$t("tb_lock_unconfigured");
      } else {
        result = value;
      }
      return result;
    },
    saveAlarmSpec() {
      if (this.searchForm.alarmState !== "Y") return;
      let selectRecords = this.$refs.xTree.getCheckboxRecords();
      if (selectRecords.length === 0)
        this.$message.warning(this.$t("tb_lock_no_data_selected"));
      let data = [],
        insertIndex = 0,
        changedIndex = 0,
        alarmState = ["INSERT", "DELETE", "MODIFY"];
      try {
        selectRecords.forEach((record) => {
          this.getAlarmState(record.ALARM_ID);
          //判断是否新增记录或修改记录
          insertIndex = this.originalData.findIndex(
            ({
              ALARM_ID,
              REPEAT_TIME,
              REPEAT_UNIT,
              REPEAT_COUNT,
              REPEAT_ACTION,
            }) =>
              record.ALARM_ID === ALARM_ID &&
              this.$StringUtils.isEmptyOrNull(REPEAT_TIME) &&
              this.$StringUtils.isEmptyOrNull(REPEAT_UNIT) &&
              this.$StringUtils.isEmptyOrNull(REPEAT_COUNT) &&
              this.$StringUtils.isEmptyOrNull(REPEAT_ACTION)
          );
          //与源数据对比
          changedIndex = this.originalData.findIndex(
            ({
              ALARM_ID,
              REPEAT_TIME,
              REPEAT_UNIT,
              REPEAT_COUNT,
              REPEAT_ACTION,
            }) =>
              record.ALARM_ID === ALARM_ID &&
              record.REPEAT_TIME === REPEAT_TIME &&
              record.REPEAT_UNIT === REPEAT_UNIT &&
              record.REPEAT_COUNT === REPEAT_COUNT &&
              record.REPEAT_ACTION === REPEAT_ACTION
          );
          let subItem = Object.assign({}, record);
          setTimeout(() => {
            if (!this.audited) {
              data = [];
              this.$message.error(
                this.$t("tb_alarm_id") +
                  record.ALARM_ID +
                  this.$t("tb_lock_unaudited_warning")
              );
              throw new Error("EndIterative");
            }
            //如果为清空记录
            if (
              record.REPEAT_TIME === "" &&
              record.REPEAT_UNIT === "" &&
              record.REPEAT_COUNT === "" &&
              record.REPEAT_ACTION === "" &&
              insertIndex === -1
            ) {
              subItem.ALARM_STATE = "A";
              subItem.EVENT_NAME = alarmState[1];
              subItem.EDIT_USER = this.editUser;
              data.push(subItem);
              return;
            }
            //存在信息为空的情况 返回
            if (
              this.$StringUtils.isEmptyOrNull(record.REPEAT_TIME) ||
              this.$StringUtils.isEmptyOrNull(record.REPEAT_UNIT) ||
              this.$StringUtils.isEmptyOrNull(record.REPEAT_COUNT) ||
              this.$StringUtils.isEmptyOrNull(record.REPEAT_ACTION)
            ) {
              this.$message.warning(
                this.$t("tb_alarm_id") +
                  record.ALARM_ID +
                  this.$t("tb_lock_no_data_selected")
              );
              data = [];
              throw new Error("EndIterative");
            }
            //与原始数据对比，没有变化就退出，有变化往下走
            if (changedIndex > -1) {
              this.$message.info(this.$t("tb_lock_saved_origin_compare"));
              return;
            }
            subItem.ALARM_STATE = insertIndex > -1 ? "Y" : "A";
            subItem.EVENT_NAME =
              insertIndex > -1 ? alarmState[0] : alarmState[2];
            subItem.EDIT_USER = this.editUser;
            data.push(subItem);
          }, 400);
        });
      } catch (e) {
        if (e.message !== "EndIterative") throw e;
      }
      setTimeout(() => {
        if (data.length > 0) {
          this.InsertAlarmSpec(data);
        }
      }, 800);
    },
    //查询是否存在未审核记录
    getAlarmState(alarmId) {
      return new Promise((resolve) => {
        this.$ept.Report.getAuditState(this.searchForm.modelId, alarmId).then(
          (res) => {
            this.audited = res.data.length === 0;
            console.log(this.audited);
          }
        );
      });
    },
    //保存
    InsertAlarmSpec(data) {
      return new Promise((resolve) => {
        this.$ept.Report.InsertAlarmSpec(data)
          .then(() => {
            this.getAlarmSpec();
            this.$message({
              message: this.$t("tb_lock_notify_review"),
              type: "warning",
            });
          })
          .catch(() => {
            this.$show.savefailed();
          });
      });
    },
    InsertOrUpdateAlarmSpec() {
      if (this.searchForm.alarmState !== "Y") return;
      let selectRecords = this.$refs.xTree.getCheckboxRecords();
      if (selectRecords.length === 0)
        this.$message.warning(this.$t("tb_lock_saved_origin_compare"));
      for (let i = 0; i < selectRecords.length; i++) {
        this.$api.eqpManagement
          .InsertOrUpdateAlarmSpec(selectRecords[i])
          .then((res) => {
            if (res.data === "Update sucess") {
              this.$show.saveSuccess();
              this.getAlarmSpec();
            } else {
              this.$show.savefailed();
            }
          });
      }
    },
    //一级审核或二级审核通过
    agreeEvent() {
      let selectRecords = this.$refs.xTree.getCheckboxRecords();
      if (selectRecords.length === 0) {
        this.$message.warning(this.$t("tb_lock_saved_origin_compare"));
        return;
      }
      if (this.searchForm.alarmState === "Y") return;
      this.$ept.Report.agreeEventPower(
        this.searchForm.eqpType,
        this.searchForm.modelId
      ).then((res) => {
        let query = res.data.info;
        let alarmStates = [];
        selectRecords.forEach((item) => {
          if (alarmStates.findIndex((i) => i === item.ALARM_STATE) === -1)
            alarmStates.push(item.ALARM_STATE);
        }); //查询选中的列表里所有的审核状态
        let index1 = query.findIndex(
          ({ AUDIT_MODE, USER_ID }) =>
            AUDIT_MODE === "FirstLevelUser" && USER_ID === this.editUser
        ); //是否为一级审核人员
        let index2 = query.findIndex(
          ({ AUDIT_MODE, USER_ID }) =>
            AUDIT_MODE === "SecondLevelUser" && USER_ID === this.editUser
        ); //是否为二级审核人员
        //如果勾选列表存在两种审核状态，需两级权限；如果分别只有A/O1，只需对应的一级、二级权限
        if (
          (alarmStates.length > 1 && index1 > -1 && index2 > -1) ||
          (alarmStates.length === 1 &&
            ((alarmStates[0] === "A" && index1 > -1) ||
              (alarmStates[0] === "O1" && index2 > -1)))
        ) {
          this.updateAlarmSpec();
        } else {
          this.$message({
            message: this.$t("tb_lock_insufficient_permission"),
            type: "warning",
          });
        }
      });
    },
    updateAlarmSpec() {
      let selectRecords = this.$refs.xTree.getCheckboxRecords();
      selectRecords.map((item) => {
        item.EDIT_USER = this.editUser;
      });
      return new Promise((resolve) => {
        this.$ept.Report.updateAlarmSpec(selectRecords)
          .then(() => {
            this.getAlarmSpec();
            this.$message.info(this.$t("tb_lock_secondary_audit_waiting"));
          })
          .catch(() => {
            this.$show.savefailed();
          });
      });
    },
    //驳回请求
    disagreeEvent() {
      if (this.alarmState === "Y") return;
      let selectRecords = this.$refs.xTree.getCheckboxRecords();
      if (selectRecords.length === 0)
        this.$message.warning(this.$t("tb_lock_saved_origin_compare"));
      selectRecords.map((item) => {
        item.EDIT_USER = this.editUser;
      });
      return new Promise((resolve) => {
        this.$ept.Report.rejectAlarmSpec(selectRecords)
          .then(() => {
            this.getAlarmSpec();
            this.$message.warning(this.$t("tb_lock_request_rejected"));
          })
          .catch(() => {
            this.$show.savefailed();
          });
      });
    },
    async editClosedEvent({ row, column }) {
      const errMap = await this.$refs.xTree
        .validate()
        .catch((errMap) => errMap);
      if (errMap) {
        this.$XModal.message({
          status: "error",
          message: this.$t("tb_lock_incorrect_format"),
        });
      } else {
        // this.$XModal.message({ status: 'success', message: '校验成功！' })
      }
      let xTree = this.$refs.xTree;
      let field = column.property;
      // 判断单元格值是否被修改
      if (xTree.isUpdateByRow(row, field)) {
        setTimeout(() => {
          // 局部更新单元格为已保存状态
          this.$refs.xTree.reloadRow(row, null, field);
        }, 100);
      }
    },
    username() {
      let username = this.$storage.user.get();
      if (username) {
        let name = "";
        name =
          username.lang === "EN"
            ? username.user_name
              ? username.user_name
              : username.user_id
            : username.user_name_en
            ? username.user_name_en
            : username.user_id;
        this.editUser = name;
        return name;
      } else return "anonymous";
    },
  },
  watch: {
    eqpType: function() {
      this.getEqpModelByType();
    },
  },
};
</script>

<style lang="scss" scoped>
.el-main,
.el-header,
.el-footer {
 padding: 0;
}

.content {
  height: 100%;
}
</style>
