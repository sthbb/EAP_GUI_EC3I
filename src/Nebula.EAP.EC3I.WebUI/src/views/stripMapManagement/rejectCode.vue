<template>
    <el-container>
      <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload"> 
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE" reset-value="">
            <template v-slot>
                <eqp-type v-model="searchForm.EQP_TYPE"
                    clearable              
                    styleStr="width: 100px;"
                    :placeholder="$t('tg_placeholder')"
                    @change="eqpTypeChange">
                </eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID" reset-value="">
            <template v-slot>
                <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID"
                    clearable
                    styleStr="width: 100px;"
                    :placeholder="$t('tg_placeholder')">
                </eqp-model>
            </template>
          </vxe-form-item>
          <!-- <vxe-form-item :title="$t('tb_event_name')" field="EVENT_NAME" reset-value="">
            <template v-slot>
              <vxe-input v-model="searchForm.EVENT_NAME" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item> -->
          <vxe-form-item> 
            <vxe-toolbar ref="xToolbar" style="height: auto;">
              <template v-slot:buttons>
                <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
                <vxe-button icon="fa fa-plus" @click="insertEvent()">{{$t('btn_add')}}</vxe-button>
              </template> 
            </vxe-toolbar> 
          </vxe-form-item>
        </vxe-form>
      </el-header>
      <el-main style="height: 100%;">      
        <vxe-table ref="xTable"
            border
            resizable
            keep-source
            highlight-current-row
            highlight-hover-row 
            auto-resize
            align="center"
            height="99%" 
            :column-config="{ minWidth: '140px' }"
            :edit-rules="validRules"            
            :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
            @edit-actived="editActivedEvent"
            :data="tableData">
          <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
          <vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')" :edit-render="{enabled: false, name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="EVENT_NAME" :title="$t('tb_event_name')" :edit-render="{enabled: columnEnabled, name: '$select', options: eventNameColumnList, defaultValue: 'StripModify'}"></vxe-table-column> 
          <vxe-table-column field="DEFECT_CODE" :title="$t('frm_item_strip_edit_reject_code')" :edit-render="{enabled: columnEnabled, name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="CODE_NAME" :title="$t('frm_item_strip_edit_reject_reason')" :edit-render="{name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="REMARK" :title="$t('frm_item_strip_edit_reject_details')" :edit-render="{name: 'input'}"></vxe-table-column> 
          <!-- <vxe-table-column field="GEM_DEFECT_CODE" :title="$t('tb_gem_defect_code')" :edit-render="{name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="PRE_DEFECT_CODE" :title="$t('tb_pre_defect_code')" :edit-render="{name: 'input'}"></vxe-table-column>
          <vxe-table-column field="LOT_ORDER_LINE" title="LOT_ORDER_LINE" :edit-render="{name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="REWORK_FLAG" title="REWORK_FLAG"></vxe-table-column>
          <vxe-table-column field="MULTI_MIX_FLAG" title="MULTI_MIX_FLAG" original="false" width="160"></vxe-table-column>
          <vxe-table-column field="CURR_PASS" title="当前工步"></vxe-table-column> -->
          <vxe-table-column :title="$t('tb_col_action')" width="160" fixed="right" align="center">
            <template #default="{ row }">
              <template v-if="$refs.xTable.isActiveByRow(row)">
                <vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="updateRowEvent(row)"></vxe-button>
                <vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent(row)"></vxe-button>
              </template>
              <template v-else>
                <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xTable.setActiveRow(row)"></vxe-button>
                <vxe-button type="text" icon="fa fa-trash" :title="$t('btn_del')" status="danger" @click="delRowEvent(row)"></vxe-button>                        
              </template>
            </template>
          </vxe-table-column>
        </vxe-table>
      </el-main>
      <el-footer>
        <vxe-pager style="background: #fff"
          :loading="loading" 
          :current-page="tablePage.currentPage" 
          :page-size="tablePage.pageSize" 
          :total="tablePage.totalResult" 
          :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
          @page-change="handlePageChange">
        </vxe-pager>
      </el-footer>
    </el-container>
</template>
<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";

export default {
  name: "rejectCode",
  components: {
    eqpType,
    eqpModel
  },
  data(){ 
    return {
        loading: false,
        showModelEdit: false,
        columnEnabled: false,
        eventNameColumnList: [
          { value:'StripModify', label:'StripModify' },
        ],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {
          EQP_TYPE: '',
          MODEL_ID: '',
          EVENT_NAME: ''
        },
        validRules: {
          MODEL_ID: [
            { required: true, message: this.$t("tb_validator_model_id") }
          ],
          EVENT_NAME: [
            { required: true, message: this.$t("tb_validator_event_name") }
          ],
          DEFECT_CODE: [
            { required: true, message: this.$t("tb_validator_defect_code") }
          ],
          CODE_NAME: [
            { required: true, message: this.$t("tb_validator_defect_reason") }
          ]
        }
    }
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.xToolbar)

      this.searchEvent()
    })
  },
  methods: { 
    eqpTypeChange() {
      this.searchForm.MODEL_ID = undefined;
      if (this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    }, 
    getTable(currentPage,pageSize) { 
      let modelId = this.searchForm.MODEL_ID??''
      let eventName = this.searchForm.EVENT_NAME??''
      return new Promise((resolve) => {
        this.$api.rejectCode.getRejectCodeList(modelId, eventName, currentPage, pageSize).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          this.tableData = res.data.List
          this.tablePage.totalResult = res.data.RecordsTotal
        })
        resolve(this.tableData)
      })
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      this.getTable(currentPage,pageSize)
    },
    editActivedEvent({ row }){ 
      const isInsert = this.$refs.xTable.isInsertByRow(row)
      if(!!isInsert){
        this.columnEnabled = true
        this.$refs.xTable.setActiveCell(row, 'DEFECT_CODE') 
      }else{
        this.columnEnabled = false
      }
    },
    searchEvent(){
      // 清除所有状态
      this.$refs.xTable.clearAll()
      // 获取新数据
      this.tablePage.currentPage = 1
      this.getTable(1,this.tablePage.pageSize)
    },
    async reload() { 
      //重置查询条件
      this.$refs.searchForm.reset()
      //查询表单
      this.searchEvent()  
    },
    async insertEvent(row) {
        let modelId = this.searchForm.MODEL_ID??''
        if(!modelId){
            this.$show.openWarning(this.$t("tb_validator_model_id"))
            return;
        } 
        let { row: newRow } = await this.$refs.xTable.insertAt({}, row)
        newRow.MODEL_ID = modelId
        this.$refs.xTable.setActiveRow(newRow)
    },
    async updateRowEvent(row){
      const errMap = await this.$refs.xTable.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      }
      this.$refs.xTable.clearActived().then(()=>{
        this.$api.rejectCode.saveOrUpdateDefectCode(row).then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          }
          this.reload()
        }) 
      }) 
    },
    cancelRowEvent(row){
      const xTable = this.$refs.xTable
      xTable.clearActived().then(() => { 
        // 还原行数据
        xTable.revertData(row)
      })
    },
    delRowEvent(row){
      if(!row.GUID){
        this.$refs.xTable.remove(row).then(()=>{
          this.$show.openSuccess('Delete sucess')
        })
        return;
      }
      this.$XModal.confirm(this.$t("alert_delete_confirm_01")).then((type) => {
        if (type === "confirm") {
          this.$api.rejectCode.delRejectCode(row)
              .then((res) => {
                  if(!res.data.IsOk){            
                      this.$show.openWarning(res.data.Msg)
                      return;
                  }
                  this.$show.openSuccess(res.data.Msg)
                  this.reload() 
              })
              .catch((e) => {
                  this.$show.execfailed()
                  console.error("执行失败：", e.message);
              })
        }
      })
    }
  }
}
</script>

<style lang="scss" scoped>
.el-header,.el-footer {
  padding: 0;
  height: max-content !important;
}
.el-main{
  padding: 0;
  height: 100% !important;
} 
/deep/ .vxe-toolbar .vxe-tools--operate{
    padding-left: .8em;
}
</style>