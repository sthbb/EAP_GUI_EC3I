<template>
  <el-container>
    <el-header>
      <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
        <vxe-form-item :title="$t('mu_task_search')" field="BPM_TASK_TYPE" reset-value="TODO">
          <template v-slot>
            <vxe-select 
                v-model="searchForm.BPM_TASK_TYPE" 
                clearable
                transfer
                :placeholder="$t('tg_placeholder')">
                <vxe-option value="APPLY" label="个人申请"></vxe-option>
                <vxe-option value="ALL" label="所有任务"></vxe-option>
                <vxe-option value="TODO" label="待办任务"></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('process_name')" field="TL_NAME" reset-value="">
          <template v-slot>
            <vxe-input style="width:120px;" v-model="searchForm.TL_NAME" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('lbl_owner')" field="OWNER_NAME" reset-value="">
          <template v-slot>
            <vxe-input style="width:120px;" v-model="searchForm.OWNER_NAME" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_startandendtime')">
            <template v-slot>
                <el-date-picker v-model="searchForm.dateRange" size="small" type="datetimerange"
                    :range-separator="$t('tg_till')" :start-placeholde="$t('tb_menu_startdate')"
                    :end-placeholde="$t('tb_menu_enddate')">
                </el-date-picker>
            </template>
        </vxe-form-item> 
        <vxe-form-item> 
          <template v-slot>
            <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
            <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
          </template>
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
          :data="tableData">
        <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>        
        <vxe-table-column field="TL_NAME" :title="$t('process_name')"></vxe-table-column> 
        <vxe-table-column field="BPM_PROC_ID" :title="$t('process_instance')"></vxe-table-column> 
        <vxe-table-column field="OWNER_NAME" :title="$t('lbl_owner')"></vxe-table-column> 
        <vxe-table-column field="CREATE_TIME" :title="$t('tb_menu_startdate')"></vxe-table-column> 
        <vxe-table-column field="STATUS" :title="$t('bpm_process_status')" :edit-render="{name: '$select', options: bpmProcessStatusList}"></vxe-table-column> 
        <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
          <template #default="{ row }"> 
            <vxe-button type="text" icon="fa fa-eye" status="primary" :title="$t('tb_check_details')" @click="detailEvent(row.BPM_PROC_ID)"></vxe-button>
            <template v-if="row.STATUS === 1">
              <vxe-button type="text" icon="fa fa-check" status="success" :title="$t('btn_bpm_approve')" @click="executeEvent(row.BPM_PROC_ID,true)"></vxe-button>
              <vxe-button type="text" icon="fa fa-remove" status="danger" :title="$t('btn_bpm_refuse')" @click="executeEvent(row.BPM_PROC_ID,false)"></vxe-button>
            </template>
            <template v-else>
              <vxe-button type="text" icon="fa fa-check" status="success" :title="$t('btn_bpm_approve')" disabled></vxe-button>
              <vxe-button type="text" icon="fa fa-remove" status="danger" :title="$t('btn_bpm_refuse')" disabled></vxe-button>
            </template>
            <!-- <vxe-button type="text" icon="fa fa-mail-reply" :title="$t('btn_bpm_goback')" @click="goBackEvent(row)"></vxe-button>
            <vxe-button type="text" icon="fa fa-handshake-o" :title="$t('btn_bpm_handshake')" @click="reassignEvent(row)"></vxe-button> -->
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
    <vxe-modal class="def-vxe-modal" ref="myModelDetail" v-model="showModelDetail"
        type="alert"
        :title="$t('btn_trace_proc')"
        width="1024"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :before-hide-method="beforeHideMethod"
        :confirm-button-text="$t('btn_close')">
      <template v-solt:default> 
        <bpm-select ref="bpmSelectComp" :processId="processId"></bpm-select> 
      </template>
    </vxe-modal>
  </el-container>
</template>
<script>
import bpmSelect from "@/views/bpm/threeAuditSelect";  

export default {
  name: "bpmTaskList",
  components: {
    'bpm-select': bpmSelect
  },
  data(){ 
    return {
        loading: false,
        submitLoading: false,
        showModelDetail: false,
        processId: '',
        bpmProcessStatusList: [
          { value:'1', label:'审批中' },
          { value:'2', label:'审批通过' },
          { value:'3', label:'审批拒绝' }
        ],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {
          BPM_TASK_TYPE: 'TODO',
          TL_NAME: '',
          OWNER_NAME: '',
          dateRange: [
            new Date(new Date().getTime() - 24 * 60 * 60 * 1000 * 30), 
            new Date(new Date().getTime() + 24 * 60 * 60 * 1000 * 30)
          ]
        }
    }
  }, 
  methods: { 
    getTable(currentPage,pageSize) { 
      let bpmTaskType = this.searchForm.BPM_TASK_TYPE??'TODO'
      let processName = this.searchForm.TL_NAME??''
      let ownerName = this.searchForm.OWNER_NAME??''
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd hh:mm:ss")
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd hh:mm:ss")
      return new Promise((resolve) => {
        this.$api.bpm.getProcessTaskList(bpmTaskType,processName,ownerName,
          startTime,endTime,currentPage,pageSize).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          this.tableData = JSON.parse(res.data.List)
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
    detailEvent(processId){
      this.processId = processId
      this.showModelDetail = true
    },
    showConfirmModal(remark) {
      return new Promise((resolve,reject) => {
        this.$confirm(this.$t('tb_menu_remarks'),this.$t('bpm_execute_confirm'), {
          showClose: false,//MessageBox 是否显示右上角关闭按钮
          distinguishCancelAndClose: true,//是否将取消（点击取消按钮）与关闭（点击关闭按钮或遮罩层、按下 ESC 键）进行区分
          showInput: true,//是否显示输入框
          inputType: 'text',//输入框的类型
          inputValue: remark,//输入框的初始文本          
          inputPlaceholder: this.$t('tg_placeholder_input'),//输入框的占位符
          beforeClose: (action, instance, done) => {
            switch(action){
              case 'confirm':
                if (!/\S+/.test(instance.inputValue)) {
                  this.$show.openWarning(this.$t('tb_validator_remark'))
                  return; 
                }
                done()
                break;
              case 'cancel':
                done()
                break;
              case 'close':
                break;
            }        
          }
        }).then(({ value }) => {
          value = value?value.trim():''
          resolve(value)
        }).catch(() => {
          reject()     
        })
      })
    },
    async executeEvent(processId,isAgree){ 
      let remark = !!isAgree?'同意':'拒绝'
      let flag = await this.showConfirmModal(remark)
                          .then((res)=>{
                            remark = !!res
                            return true
                          },()=>false)
      if(!flag){
        return;
      }
      return new Promise((resolve) => {
        this.$api.bpm.executeProcess(processId,isAgree,remark).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            this.reload()
            return;
          }
          this.$show.execSuccess()
          this.reload()
        })
        resolve()
      })
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    },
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