<template>
  <el-container style="padding: 0;">
    <!-- 报警履历 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <template v-slot>
              <eqp-type
                v-model="searchForm.EQP_TYPE"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable
                @change="eqpTypeChange"
                @clear="eqpTypeClear">
              </eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
            <template v-slot>
              <eqp-model
                ref="eqpModel"
                v-model="searchForm.MODEL_ID"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable                
                @change="modelIdChange"
                @clear="eqpModelClear">
              </eqp-model>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
            <template v-slot>
              <eqp-id
                  ref="eqpId"
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable>
              </eqp-id>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_dateRange')">
            <el-date-picker v-model="searchForm.DateRange" 
              type="daterange" 
              :clearable="false" 
              :range-separator="$t('tg_till')" 
              :start-placeholder="$t('frm_item_strip_modifyRecords_startTime')" 
              :end-placeholder="$t('frm_item_strip_modifyRecords_endTime')" 
              style="width: 300px">
            </el-date-picker>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar ref="xToolbar" custom style="position: absolute;bottom: 0;right: 10px;">
          <template v-slot:tools>
              <vxe-button @click="searchEvent" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
              <vxe-button @click="resetEvent" icon="fa fa-repeat">{{ $t('btn_reset') }}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
    
    <el-main style="height:100%;overflow:hidden;">
      <vxe-table 
          border 
          resizable 
          auto-resize 
          keep-source            
          highlight-hover-row 
          ref="xTable"
          align="center"
          :height="tableHeight" 
          :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false, showIcon: false }" 
          :data="tableData">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center" fixed="left"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" width="200px" :edit-render="{ name: 'input' }"></vxe-table-column>
        <vxe-table-column field="ALARM_ID" :title="$t('tb_alarm_id')" :edit-render="{ name: 'input' }" width="200px"></vxe-table-column>
        <vxe-table-column field="ALARM_LEVEL" :title="$t('tb_alarm_level')" width="200px" :edit-render="{ name: 'input' }"></vxe-table-column>
        <vxe-table-column field="ALARM_TEXT" align="left" :title="$t('tb_alarm_text')" :edit-render="{ name: 'input' }"></vxe-table-column>
        <vxe-table-column field="ALARM_STATE" :title="$t('tb_menu_Alarmstatus')" width="200px" :edit-render="{ name: 'input' }"></vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer style="height:max-content;">
      <vxe-pager style="background: #fff"
        :loading="loading" 
        :current-page="tablePage1.currentPage" 
        :page-size="tablePage1.pageSize" 
        :total="tablePage1.totalResult" 
        :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
        @page-change="handlePageChange1">
      </vxe-pager>
    </el-footer>    
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";

export default {
  name: "alarmReport",
  components: {
    eqpType: eqpType,
    eqpModel: eqpModel,
    eqpId: eqpId,
  },
  data() {
    return {
      loading: false,
      fullscreen: false,
      tableHeight: "100%",
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      searchForm: {
        EQP_TYPE: this.GLOBAL.alarmReport_EQP_TYPE,
        MODEL_ID: this.GLOBAL.alarmReport_MODEL_ID,
        EQP_ID: this.GLOBAL.alarmReport_EQP_ID,
        EVENT_TIME_START: new Date().getTime() - 365 * 3600 * 1000 * 24,
        EVENT_TIME_END: new Date(),
        DateRange: [new Date().getTime() -  365 * 3600 * 1000 * 24, new Date()]
      },
      tableData: [],
    };
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.xToolbar);
    });
    //初始化下拉框
    this.initComboEqpType();
  },
  methods: {
    initComboEqpType() { 
      this.$api.eqpManagement.getAllEqpType().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          }
        }) 
      })
    },
    eqpTypeChange() {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE); 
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
    resetEvent() {
      this.$set(this.searchForm, "MODEL_ID", "");
      this.$set(this.searchForm, "EQP_TYPE", "");
      this.$set(this.searchForm, "EQP_ID", "");
      this.$set(this.searchForm, "EVENT_TIME_START", "");
      this.$set(this.searchForm, "EVENT_TIME_END", "");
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
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE??"";
      let eqpId = this.searchForm.EQP_ID??"";
      let modelId = this.searchForm.MODEL_ID??"";
      let eventTimeStart = this.searchForm.DateRange[0]??"";
      let eventTimeEnd = this.searchForm.DateRange[1]??"";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t('alert_recipe_upload_001'),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t('alert_recipe_upload_002'),
          status: "warning",
        });
        return;
      }
      if (!eqpId) {
        this.$XModal.message({
          message: this.$t('alert_recipe_upload_002'),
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
      let param = {
        EQP_TYPE: eqpType,
        MODEL_ID: modelId,
        EQP_ID: eqpId,
        EVENT_TIME_START: this.$utils.toDateString(eventTimeStart),
        EVENT_TIME_END: this.$utils.toDateString(eventTimeEnd),
        CURR_PAGE: this.tablePage1.currentPage,
        PAGE_SIZE: this.tablePage1.pageSize,
      };

      return new Promise((resolve) => {
        let newList = [];
        this.$api.eqpManagement.GetAlarmHistList(param).then((res) => {
          if (res.data&&res.data.list.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (res.data.list.length == 0) {
            this.$show.not_find_data();
          }
          res.data.list.forEach((item, index) => {
            if (pageStart <= index && index < pageEnd) {
              newList.push({
                EVENT_TIME: item.EVENT_TIME,
                ALARM_ID: item.ALARM_ID,
                ALARM_LEVEL: item.ALARM_LEVEL,
                ALARM_TEXT: item.ALARM_TEXT,
                ALARM_STATE: item.ALARM_STATE,
              });
            }
          });
          this.tableData = newList;
          this.tablePage1.totalResult = res.data.list.length;
          this.loading = false;
          resolve();
        });
      });
    },
  },
};
</script>

<style scoped lang="scss">
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
