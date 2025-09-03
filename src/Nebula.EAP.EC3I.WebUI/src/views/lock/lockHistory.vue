<template>
  <!-- 锁定历史记录 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form ref="searchForm" :data="searchForm">
            <vxe-form-item :title="$t('tb_eqplv_facid')" field="FAC_ID">
              <template v-slot>
                <fac
                  v-model="searchForm.FAC_ID"
                  :placeholder="$t('tg_placeholder')"
                >
                </fac>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_strip_modifyRecords_eqpType')"
              field="EQP_TYPE"
            >
              <template v-slot>
                <eqp-type
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="initComboEqpModel"
                ></eqp-type>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tg_eqp_model')" field="MODEL_ID">
              <template v-slot>
                <eqp-model
                  ref="eqpModel"
                  v-model="searchForm.MODEL_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="modelIdChange"
                ></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
              <template v-slot>
                <eqp-id
                  ref="eqpId"
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                >
                </eqp-id>
              </template>
            </vxe-form-item>

            <vxe-form-item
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
        <el-col :span="4">
          <vxe-toolbar
            ref="xToolbar"
            custom
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template v-slot:tools>
              <vxe-button @click="searchEvent" icon="fa fa-search">{{
                $t("a_Query")
              }}</vxe-button>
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
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
          showIcon: false,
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
        >
        </vxe-table-column>
        <vxe-table-column
          field="TIME_KEY"
          :title="$t('time_keyword')"
          :edit-render="{ name: 'input' }"
          width="120"
          fixed="left"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EVENT_NAME"
          :title="$t('tb_event_name')"
          fixed="left"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EVENT_USER"
          :title="$t('lock_unlock_username')"
          :edit-render="{ name: 'input' }"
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
          field="EQP_ID"
          :title="$t('frm_item_eqpId')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_DESC"
          :title="$t('tb_addeqp_eqpdesc')"
          :edit-render="{ name: 'input' }"
          width="120"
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
          width="80"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ALARM_TEXT"
          :title="$t('tb_alarm_text')"
          :edit-render="{ name: 'input' }"
          width="120"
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
          width="80"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="ITEM_ID"
          :title="$t('tb_eqp_project_num')"
          :edit-render="{ name: 'input' }"
          width="120"
          align="center"
        ></vxe-table-column>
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
import fac from "@/component/select/facID/index";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
export default {
  name: "lockHistory",
  components: {
    fac,
    eqpType,
    eqpModel,
    eqpId,
  },
  data() {
    return {
      tableHeight: "auto",
      facList: [],
      loading: false,
      fullscreen: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      tableData: [],
      selectRow: null,
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        FAC_ID: this.GLOBAL.lockHistory_facId,
        MODEL_ID: this.GLOBAL.lockHistory_ModleId,
        EQP_TYPE: this.GLOBAL.lockHistory_EqpType,
        EQP_ID: "",
        PARA_TYPE: "",
        EVENT_TIME_START: new Date().getTime() - 3600 * 1000 * 24,
        EVENT_TIME_END: new Date(),
        DateRange: [this.GLOBAL.EptEqpAlarmReport_START_TIME,new Date()],
      },
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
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
    initComboEqpModel() {
      this.searchForm.MODEL_ID = undefined;
      if (this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    modelIdChange() {
      this.searchForm.EQP_ID = undefined;
      this.$refs.eqpId.initComboEqpId(
        this.searchForm.EQP_TYPE,
        this.searchForm.MODEL_ID
      );
    },
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
    },
    eqpModelClear() {
      this.$refs.eqpId.eqpList = [];
      this.searchForm.EQP_ID = undefined;
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
    },
    getTable() {
      let facId = this.searchForm.FAC_ID ?? "";
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eventTimeStart = this.searchForm.DateRange[0] ?? "";
      let eventTimeEnd = this.searchForm.DateRange[1] ?? "";
      if (!facId) {
        this.$XModal.message({
          message: this.$t("a_selectEmpty"),
          status: "warning",
        });
        return;
      }
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("a_selectEmpty"),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t("a_selectEmpty"),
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
        .getHoldHistoryList(
          facId,
          eqpType,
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
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
