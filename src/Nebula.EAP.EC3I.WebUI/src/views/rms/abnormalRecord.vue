<template>
  <el-container class="content">
    <!-- 卡控拦截记录 -->
    <el-header height="auto">
       <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form
          ref="searchForm"
          :data="searchForm"
        >
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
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
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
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
          <vxe-form-item :title="$t('WAFER_DEFECT_REASON_CODE')" field="ABNORMAL_TYPE">
            <template v-slot>
              <vxe-select
                v-model="searchForm.ABNORMAL_TYPE"
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in eqpAbnormalStateList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>

          <vxe-form-item :title="$t('frm_item_strip_modifyRecords_dateRange')">
            <el-date-picker
              v-model="searchForm.DateRange"
              type="daterange"
              :range-separator="$t('tg_till')"
              :start-placeholder="$t('tb_menu_startdate')"
              :end-placeholder="$t('tb_menu_enddate')"
            >
            </el-date-picker>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          custom
          ref="xToolbar"
          style="position:absolute;bottom: 0; right: 10px"
        >
          <template v-slot:tools>
            <vxe-button @click="searchEvent" icon="fa fa-search">{{
              $t("a_Query")
            }}</vxe-button>
            <vxe-button icon="fa fa-sign-out" @click="exportData"
              >{{$t('tb_menu_dataexport')}}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
   
    <el-main>
      <vxe-table
      class="def-vxe-table"
      border
      resizable
      highlight-current-row
      highlight-hover-row
      keep-source
      align="center"
      :auto-resize="true"
      :loading="loading"
      show-overflow="tooltip"
      ref="xTable"
      :height="tableHeight"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :data="tableData"
    >
      <vxe-table-column
        type="seq"
        width="60"
        :title="$t('tb_menu_index')"
        align="center"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column field="EQP_ID" :title="$t('frm_item_eqpId')"></vxe-table-column>
      <vxe-table-column
        field="ABNORMAL_TYPE"
        :title="$t('tb_menu_informationtype')"
      ></vxe-table-column>
      <vxe-table-column
        field="ABNORMAL_MSG"
        :title="$t('tb_menu_promptinformation')"
        min-width="400"
        align="left"
      ></vxe-table-column>
      <vxe-table-column field="EQP_TYPE" :title="$t('tb_eqp_type_kind')"></vxe-table-column>
      <vxe-table-column field="MODEL_ID" :title="$t('tb_eqplv_eqptype')"></vxe-table-column>
      <vxe-table-column
        field="FAC_ID"
        :title="$t('tb_FAC_ID')"
        width="100"
      ></vxe-table-column>
      <vxe-table-column
        field="ABNORMAL_MODE"
        :title="$t('tb_menu_systemtype')"
      ></vxe-table-column>
      <vxe-table-column
        field="ABNORMAL_NAME"
        :title="$t('tb_menu_excetiontype')"
      ></vxe-table-column>
      <vxe-table-column
        field="ABNORMAL_DESC"
        :title="$t('tb_menu_interfacetype')"
      ></vxe-table-column>
      <vxe-table-column field="WORK_FLOW" :title="$t('tb_menu_eventtype')"></vxe-table-column>
      <vxe-table-column
        field="EVENT_TIME"
        :title="$t('tb_event_time')"
        width="180"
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
export default {
  name: "abnormalRecord",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      fullscreen: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      eqpAbnormalStateList: [],
      tableData: [],
      selectRow: null,
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: '',
        EQP_TYPE: '',
        EQP_ID: '',
        ABNORMAL_TYPE: '',
        DateRange: [new Date().setDate(new Date().getDate() - 365), new Date()],
      },
    };
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
    });
    this.initComboEqpType();
    this.initComboEqpAbnormalState();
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
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpType().then((res) => {
          let newList = [];
          this.$utils.toArray(res.data).forEach((item) => {
            newList.push({
              id: item.ENUM_VAL,
              value: item.ENUM_VAL,
              label: item.ENUM_VAL,
            });
          });
          this.eqpTypeList = newList;
          resolve(this.eqpTypeList);
        });
      });
    },
    initComboEqpModel(elem) {
      let eqpType = elem.value;
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
          let newList = [];
          this.$utils.toArray(res.data).forEach((item) => {
            newList.push({
              id: item.MODEL_ID,
              value: item.MODEL_ID,
              label: item.MODEL_ID,
            });
          });
          this.eqpModelList = newList;
          if (newList && newList.length > 0) {
            this.$set(this.searchForm, "MODEL_ID", newList[0]["value"]);
          } else {
            this.$set(this.searchForm, "MODEL_ID", "");
          }
          resolve(this.eqpModelList);
        });
      });
    },
    initComboEqpId(modelId) {
      let eqpType = this.searchForm.EQP_TYPE??"";
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
          let newList = [];
          newList.push({ id: "ALL", value: "ALL", label: "ALL" });
          if (res.status == "200" && res.statusText == "OK") {
            this.$utils.toArray(res.data).forEach((item, index) => {
              newList.push({
                id: item.EQP_ID,
                value: item.EQP_ID,
                label: item.EQP_ID,
              });
            });
          }
          this.eqpList = this.$utils.toArray(newList);
          if (newList && newList.length > 0) {
            this.$set(this.searchForm, "EQP_ID", newList[0]["value"]);
          } else {
            this.$set(this.searchForm, "EQP_ID", "");
          }
          resolve(this.eqpList);
        });
      });
    },
    initComboEqpAbnormalState() {
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAbnormalSpec().then((res) => {
          let newList = [];
          newList.push({ id: "ALL", value: "ALL", label: "ALL" });
          if (res.status == "200" && res.statusText == "OK") {
            this.$utils.toArray(res.data).forEach((item, index) => {
              newList.push({
                id: item.ABNORMAL_ID,
                value: item.ABNORMAL_ID,
                label: item.ABNORMAL_ID,
              });
            });
          }
          this.eqpAbnormalStateList = this.$utils.toArray(newList);
          resolve(this.eqpAbnormalStateList);
        });
      });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE??"";
      let eqpId = this.searchForm.EQP_ID??"";
      let modelId = this.searchForm.MODEL_ID??"";
      let abnormalType = this.searchForm.ABNORMAL_TYPE??"";
      let eventTimeStart = this.searchForm.DateRange[0]||"";
      let eventTimeEnd = this.searchForm.DateRange[1]||"";
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_eqptype'),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_modelid'),
          status: "warning",
        });
        return;
      }
      if (!eventTimeStart) {
        this.$XModal.message({
          message: this.$t('tb_menu_cho_starttime'),
          status: "warning",
        });
        return;
      }
      if (!eventTimeEnd) {
        this.$XModal.message({
          message: this.$t('tn_menu_cho_endtime'),
          status: "warning",
        });
        return;
      }
      if (eventTimeStart > eventTimeEnd) {
        this.$XModal.message({
          message: this.$t('tb_menu_cho_correcttime'),
          status: "warning",
        });
        return;
      }
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;

      this.loading = true;
      this.$api.eqpManagement
        .getAbnormalRecordList(
          null,
          eqpId,
          modelId,
          abnormalType,
          null,
          this.$utils.toDateString(eventTimeStart),
          this.$utils.toDateString(eventTimeEnd),
          currentPage,
          pageSize
        )
        .then((res) => {
          this.tableData = this.$utils.toArray(res.data);
          this.tablePage1.totalResult = res.data[0]?.TOTAL;
          this.loading = false;

          if (res.data.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (res.data.length == 0) {
            this.$show.not_find_data();
          }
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
      // this.$set(this.searchForm, 'MODEL_ID', '')
      // this.$set(this.searchForm, 'EQP_TYPE', '')
      // this.$set(this.searchForm, 'EQP_ID', '')
      // this.$set(this.searchForm, 'ABNORMAL_TYPE', '')
      this.searchForm.MODEL_ID = "";
      this.searchForm.EQP_TYPE = "";
      this.searchForm.EQP_ID = "";
      this.searchForm.ABNORMAL_TYPE = "";
      this.searchForm.DateRange[0] = new Date().setDate(
        new Date().getDate() - 365
      );
      this.searchForm.DateRange[1] = new Date();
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
    exportData() {
      let eqpType = this.searchForm.EQP_TYPE??"";
      let eqpId = this.searchForm.EQP_ID??"";
      let modelId = this.searchForm.MODEL_ID??"";
      let eventTimeStart = this.searchForm.DateRange[0]||"";
      let eventTimeEnd = this.searchForm.DateRange[1]||"";
      let abnormalType = this.searchForm.ABNORMAL_TYPE??"";
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_eqptype'),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_modelid'),
          status: "warning",
        });
        return;
      }
      if (!eventTimeStart) {
        this.$XModal.message({
          message: this.$t('tb_menu_cho_starttime'),
          status: "warning",
        });
        return;
      }
      if (!eventTimeEnd) {
        this.$XModal.message({
          message: this.$t('tn_menu_cho_endtime'),
          status: "warning",
        });
        return;
      }
      if (eventTimeStart > eventTimeEnd) {
        this.$XModal.message({
          message: this.$t('tb_menu_cho_correcttime'),
          status: "warning",
        });
        return;
      }
      return new Promise((resolve) => {
        this.$api.eqpManagement
          .getAbnormalRecordListExportData(
            null,
            eqpId,
            modelId,
            abnormalType,
            null,
            this.$utils.toDateString(eventTimeStart),
            this.$utils.toDateString(eventTimeEnd)
          )
          .then((res) => {
            this.$refs.xTable.exportData({
              type: "csv",
              data: res.data,
            });

            this.loading = false;
            resolve();
          });
      });
    },
  },
};
</script>
<style scoped>
.el-main,
.el-header,
.el-footer {
 padding: 0;
}

.content {
  height: 100%;
}
</style>