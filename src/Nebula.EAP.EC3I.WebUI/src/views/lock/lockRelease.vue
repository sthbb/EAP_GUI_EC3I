<template>
  <!-- 解除锁定 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="18">
          <vxe-form
            ref="searchForm"
            :data="searchForm"
            @submit="searchEvent"
            @reset="resetEvent"
          >
            <vxe-form-item
              :title="$t('frm_item_recipe_download_eqpType')"
              field="EQP_TYPE"
            >
              <template v-slot>
                <vxe-select
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                >
                  <vxe-option
                    v-for="(item, index) in eqpTypeList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_recipe_upload_modelId')"
              field="MODEL_ID"
            >
              <template v-slot>
                <vxe-select
                  v-model="searchForm.MODEL_ID"
                  :placeholder="$t('tg_placeholder')"
                >
                  <vxe-option
                    v-for="(item, index) in eqpModelList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
              <template v-slot>
                <vxe-select
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                >
                  <vxe-option
                    v-for="(item, index) in eqpList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-frm-item"
              :title="$t('frm_item_strip_modifyRecords_dateRange')"
            >
              <el-date-picker
                v-model="searchForm.DateRange"
                type="daterange"
                :clearable="false"
                :range-separator="$t('tg_till')"
                :start-placeholder="
                  $t('frm_item_strip_modifyRecords_startTime')
                "
                :end-placeholder="$t('frm_item_strip_modifyRecords_endTime')"
              >
              </el-date-picker>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="6">
          <vxe-toolbar
            export
            custom
            ref="toolBar"
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template v-slot:tools>
              <vxe-button
                icon="fa fa-search"
                @click="searchEvent"
                style="margin-right: 10px"
                >{{ $t("a_Query") }}</vxe-button
              >
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main>
      <vxe-table
        border
        resizable
        auto-resize
        keep-source
        ref="xTable"
        :height="tableHeight"
        :edit-rules="validRules"
        :checkbox-config="{
          labelField: true,
          reserve: true,
          highlight: true,
          range: true,
        }"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
          showIcon: false,
        }"
        :export-config="{
          types: ['csv'],
        }"
        :highlight-hover-row="true"
        :data="tableData"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
          fixed="left"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_ID"
          :title="$t('frm_item_eqpId')"
          fixed="left"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EVENT_TIME"
          :title="$t('tb_event_time')"
          :edit-render="{ name: 'input' }"
          width="200"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_DESC"
          :title="$t('tb_addeqp_eqpdesc')"
          :edit-render="{ name: 'input' }"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="MODEL_ID"
          :title="$t('tb_type_id')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_STATE"
          :title="$t('tb_eqp_state')"
          :edit-render="{ name: 'input' }"
          width="80"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="CONTROL_STATE"
          :title="$t('tb_control_state')"
          :edit-render="{ name: 'input' }"
          width="80"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="HOLD_CODE"
          :title="$t('tb_hold_code')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="HOLD_ACTION"
          :title="$t('tb_hold_action')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="HOLD_DESC"
          :title="$t('tb_hold_desc')"
          :edit-render="{ name: 'input' }"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="ALARM_ID"
          :title="$t('tb_alarm_id')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ALARM_LEVEL"
          :title="$t('tb_alarm_level')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ALARM_TEXT"
          :title="$t('tb_alarm_text')"
          :edit-render="{ name: 'input' }"
          min-width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="LOT_ID"
          :title="$t('tb_strip_sum_lotId')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ITEM_TYPE"
          :title="$t('tb_project_type')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ITEM_ID"
          :title="$t('tb_eqp_project_num')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          :title="$t('a_action')"
          width="80"
          align="center"
          fixed="right"
          show-overflow
        >
          <template slot-scope="scope">
            <vxe-button
              status="success"
              size="mini"
              icon="fa fa-unlock"
              type="text"
              @click="btnEdit(scope.row)"
            ></vxe-button>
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
    <vxe-modal
      v-model="lockReleaseModal"
      :title="$t('btn_recipe_setting_unlock')"
      width="600"
      min-width="400"
      min-height="300"
      :loading="submitLoading"
      resize
      destroy-on-close
    >
      <template v-slot:default>
        <vxe-form
          ref="xForm"
          title-align="right"
          title-width="100"
          :data="selectRow"
          :rules="formRules"
          @submit="submitModalForm"
          @reset="resetModalForm"
        >
          <vxe-form-item :title="$t('tg_eqp_model')" field="MODEL_ID" span="24">
            <template>
              <vxe-input v-model="selectRow.MODEL_ID"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_eqp_name')" field="EQP_ID" span="24">
            <template>
              <vxe-input v-model="selectRow.EQP_ID"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_addeqp_eqpdesc')"
            field="EQP_DESC"
            span="24"
          >
            <template v-slot>
              <vxe-input v-model="selectRow.EQP_DESC"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_eqp_state')"
            field="EQP_STATE"
            span="24"
          >
            <template v-slot>
              <vxe-input v-model="selectRow.EQP_STATE"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_control_state')"
            field="CONTROL_STATE"
            span="24"
          >
            <template v-slot>
              <vxe-input v-model="selectRow.CONTROL_STATE"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_hold_code')"
            field="HOLD_CODE"
            span="24"
          >
            <template v-slot>
              <vxe-input v-model="selectRow.HOLD_CODE"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_alarm_id')" field="ALARM_ID" span="24">
            <template v-slot>
              <vxe-input v-model="selectRow.ALARM_ID"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_unlock_reason')"
            field="ROOT_CAUSE"
            span="24"
          >
            <template v-slot>
              <vxe-textarea
                v-model="selectRow.ROOT_CAUSE"
                clearable
              ></vxe-textarea>
            </template>
          </vxe-form-item>
          <vxe-form-item align="center" span="24">
            <template v-slot>
              <vxe-button type="submit" status="primary">{{
                $t("tg_submit")
              }}</vxe-button>
              <vxe-button type="cancel" @click="lockReleaseModal = false">{{
                $t("btn_cancel")
              }}</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
export default {
  name: "lockRelease",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      submitLoading: false,
      fullscreen: false,
      lockReleaseModal: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      tableData: [],
      selectRow: {
        MODEL_ID: "",
        EQP_ID: "",
        EQP_DESC: "",
        EQP_STATE: "",
        CONTROL_STATE: "",
        HOLD_CODE: "",
        ALARM_ID: "",
        ROOT_CAUSE: "",
      },
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: this.GLOBAL.lockRemove_ModleId,
        EQP_TYPE: this.GLOBAL.lockRemove_EqpType,
        EQP_ID: "",
        PARA_TYPE: "",
        EVENT_TIME_START: new Date().getTime() - 3600 * 1000 * 24,
        EVENT_TIME_END: new Date(),
        DateRange: [this.GLOBAL.EptEqpAlarmReport_START_TIME, new Date()],
      },
      validRules: {
        PARA_TYPE: [{ required: true, message: this.$t("msg_enum_001") }],
        PARA_GROUP: [{ required: true, message: this.$t("msg_enum_001") }],
      },
      formRules: {
        EQP_ID: [{ required: true, message: this.$t("alert_lock_select_msg") }],
        HOLD_CODE: [{ required: true, message: this.$t("msg_enum_001") }],
        LOCK_RELEASE_REASON: [
          { required: true, message: this.$t("alert_lock_input_reason") },
        ],
        ROOT_CAUSE: [
          { required: true, message: this.$t("alert_lock_input_reason") },
        ],
      },
    };
  },
  created() {
    this.initComboEqpType();
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
  },
  watch: {
    "searchForm.EQP_TYPE": {
      handler(newVal, oldVal) {
        this.initComboEqpModel({ value: newVal, $event: MouseEvent });
      },
    },
    "searchForm.MODEL_ID": {
      handler(newVal, oldVal) {
        this.initModelWithRelated({ value: newVal, $event: MouseEvent });
      },
    },
  },
  methods: {
    initComboEqpType() {
      this.$api.eqpManagement.getAllEqpType().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
      });
    },
    initComboEqpModel(elem) {
      let eqpType = elem.value;
      this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
        this.eqpModelList = res.data.map((item) => {
          return {
            id: item.MODEL_ID,
            value: item.MODEL_ID,
            label: item.MODEL_ID,
          };
        });
        this.searchForm.MODEL_ID = "";
      });
    },
    initComboEqpId(modelId) {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
        this.eqpList = res.data.map((item) => {
          return {
            id: item.EQP_ID,
            value: item.EQP_ID,
            label: item.EQP_ID,
          };
        });
        this.searchForm.EQP_ID = "";
      });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eventTimeStart = this.searchForm.DateRange[0] || "";
      let eventTimeEnd = this.searchForm.DateRange[1] || "";
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }
      if (!eventTimeStart) {
        this.$XModal.message({
          message: this.$t("prompt_start_time"),
          status: "warning",
        });
        return;
      }
      if (!eventTimeEnd) {
        this.$XModal.message({
          message: this.$t("prompt_end_time"),
          status: "warning",
        });
        return;
      }
      if (eventTimeStart > eventTimeEnd) {
        this.$XModal.message({
          message: this.$t("prompt_time_comptime"),
          status: "warning",
        });
        return;
      }
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      this.$api.interLock
        .getHoldList(
          modelId,
          eqpId,
          this.$utils.toDateString(eventTimeStart),
          this.$utils.toDateString(eventTimeEnd)
        )
        .then((res) => {
          if (res.data && res.data.length > 0) {
            this.tableData = res.data.slice(pageStart, pageEnd);
            this.tablePage1.totalResult = res.data.length;
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (res.data.length == 0) {
            this.tableData = [];
            this.tablePage1.totalResult = 0;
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
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      this.searchForm.MODEL_ID = "";
      this.searchForm.EQP_TYPE = "";
      this.searchForm.PARA_TYPE = "";
    },
    btnEdit(row) {
      // let selectRecords = this.$refs.xTable.getCheckboxRecords();
      // if (selectRecords.length != 1) {
      //   this.$XModal.message({
      //     message: this.$t("alert_msg_001"),
      //     status: "warning",
      //   });
      //   return;
      // }
      this.selectRow = row;
      this.lockReleaseModal = true;
    },
    submitModalForm() {
      // this.$XModal.message({ message: '表单提交成功', status: 'warning' })
      let userName = this.$storage.user.get().user_name;
      console.log(
        this.selectRow.MODEL_ID,
        this.selectRow.EQP_ID,
        this.selectRow.HOLD_CODE,
        this.selectRow.ALARM_ID,
        this.selectRow.ROOT_CAUSE,
        userName
      );
      this.$api.interLock
        .releaseEqpHoldInfo(
          this.selectRow.MODEL_ID ?? "",
          this.selectRow.EQP_ID ?? "",
          this.selectRow.HOLD_CODE ?? "",
          this.selectRow.ALARM_ID ?? "",
          this.selectRow.ROOT_CAUSE ?? "",
          userName
        )
        .then((res) => {
          if (res) {
            if (res.data.indexOf("OK")) {
              this.lockReleaseModal = false;
              this.$XModal.message({ message: res.data, status: "success" });
              this.getTable();
            } else {
              this.$XModal.message({ message: res.data, status: "warning" });
            }
          }
        });
    },
    resetModalForm() {},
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

<style scoped lang="scss">
.content {
  height: 100%;
}
.el-main,
.el-footer,
.el-header {
  padding: 0;
}
</style>
