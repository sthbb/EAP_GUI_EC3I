<template>
  <el-container class="content">
    <!-- 状态履历 -->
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
          <vxe-form-item :title="$t('frm_item_strip_modifyRecords_dateRange')">
            <el-date-picker style="width:300px" 
              v-model="searchForm.DateRange"
              type="daterange"              
              :clearable="false"
              :range-separator="$t('tg_till')"
              :start-placeholder="$t('frm_item_strip_modifyRecords_startTime')"
              :end-placeholder="$t('frm_item_strip_modifyRecords_endTime')">
            </el-date-picker>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar ref="xToolbar" custom style="position:absolute;bottom: 0;right: 10px">
          <template v-slot:tools>
            <vxe-button @click="searchEvent" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
            <vxe-button @click="resetEvent" icon="fa fa-repeat">{{ $t('btn_reset') }}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
    
    <el-main>
      <vxe-table ref="xTable"
          border
          show-overflow
          highlight-hover-row
          resizable
          keep-source
          align="center"
          :auto-resize="true"
          :height="tableHeight"
          :loading="loading"
          :data="tableData"
          :scroll-y="{ gt: -1 }">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_TYPE" :title="$t('frm_item_recipe_upload_eqpType')"></vxe-table-column>
        <vxe-table-column field="MODEL_ID" :title="$t('tb_type_id')"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_trace_eqpId')"></vxe-table-column>
        <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')"></vxe-table-column>
        <vxe-table-column field="STATE_CODE" :title="$t('tb_state_code')"></vxe-table-column>
        <vxe-table-column field="FAC_ID" :title="$t('FactoryId')"></vxe-table-column>
        <vxe-table-column field="EQP_STATE" :title="$t('tb_eqp_state')"></vxe-table-column>
        <vxe-table-column field="CONTROL_STATE" :title="$t('tb_control_state')"></vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_event_name')"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" width="160"></vxe-table-column>
      </vxe-table>
    </el-main>
    
    <el-footer style="height: max-content;">
      <vxe-pager
        :loading="loading"
        :current-page="tablePage.currentPage"
        :page-size="tablePage.pageSize"
        :total="tablePage.totalResult"
        :layouts="['PrevPage','JumpNumber','NextPage','FullJump','Sizes','Total']"
        style="background: #fff"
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
  name: "eqpStateReport",
  components: {
    eqpType: eqpType,
    eqpModel: eqpModel,
    eqpId: eqpId,
  },
  data() {
    return {
      loading: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],      
      tableHeight: "100%",
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        EQP_TYPE: '',
        MODEL_ID: '',
        EQP_ID: '',
        DateRange: [new Date().getTime() - 365 * 3600 * 1000 * 24, new Date()],
      }
    }
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable      
      xTable.connect(this.$refs.xToolbar)
    })
    //初始化下拉框
    this.initComboEqpType();
  },
  activated(){
    if(!this.$route.query) return;
    //下拉框赋初始值
    this.searchForm.EQP_TYPE = this.$route.query.eqpType;
    this.searchForm.MODEL_ID = this.$route.query.eqpModel;
    this.searchForm.EQP_ID = this.$route.query.eqpId;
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
      this.$set(this.searchForm, "EQP_TYPE", '')
      this.$set(this.searchForm, "MODEL_ID", '')
      this.$set(this.searchForm, "EQP_ID", '')
      this.$set(this.searchForm, "DateRange", [new Date().getTime() - 365 * 3600 * 1000 * 24, new Date()])
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      this.getTable()
    },
    searchEvent() {
      // 清除所有状态
      this.$refs.xTable.clearAll()
      // 获取新数据
      this.getTable()
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE??""
      let eqpId = this.searchForm.EQP_ID??""
      let modelId = this.searchForm.MODEL_ID??""
      let eventTimeStart = this.searchForm.DateRange[0]??""
      let eventTimeEnd = this.searchForm.DateRange[1]??""
      
      let param = {
        EQP_TYPE: eqpType,
        MODEL_ID: modelId,
        EQP_ID: eqpId,
        EVENT_TIME_START: this.$utils.toDateString(eventTimeStart),
        EVENT_TIME_END: this.$utils.toDateString(eventTimeEnd),
        CURR_PAGE: this.tablePage.currentPage,
        PAGE_SIZE: this.tablePage.pageSize,
      }

      return new Promise((resolve) => {
        this.$api.eqpManagement.GetEQPHistList(param).then((res) => {
          if (res.data&&res.data.list.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (res.data.list.length == 0) {
              this.$show.not_find_data()
            }
          this.tableData = res.data.list
          this.tablePage.totalResult = res.data.total
          this.loading = false
          resolve()
        })
      })
    },
  },
}
</script>

<style scoped>
.el-header, .el-main, .el-footer {
  padding: 0;
}
</style>
