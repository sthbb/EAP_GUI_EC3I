<template>
  <el-container>
    <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
            <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
              <template v-slot>
                <vxe-input style="width:120px;" 
                  v-model="searchForm.CUST_ID" 
                  clearable 
                  :placeholder="$t('tg_placeholder_input')">
                </vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_reg_group')" field="REG_GROUP" reset-value="">
              <template v-slot>
                <vxe-select v-model="searchForm.REG_GROUP" style="width:120px;" clearable :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in wmcGroupIdList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item> 
                <vxe-toolbar ref="xToolbar" style="height: auto;" custom>
                    <template v-slot:buttons>
                        <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
                        <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
                        <vxe-button icon="fa fa-plus" @click="insertEvent()" :disabled="btnDisableFlag?'disabled':false">{{$t('btn_add')}}</vxe-button>
                        <vxe-button @click="()=>{showModelEmailTemplate = true}">{{$t('btn_add_template')}}</vxe-button>
                        <vxe-button @click="()=>{showModelSmtp = true}">{{$t('btn_smtp_config')}}</vxe-button>                    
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
            :column-config="{ minWidth: '240px' }"
            :edit-rules="validTableRules"
					  :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
            :data="tableData"> 
            <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
            <vxe-table-column field="CUST_ID" :title="$t('tb_cust_id')" :edit-render="{name: 'input', attrs: {disabled: !btnDisableFlag}}"></vxe-table-column>
            <vxe-table-column field="REG_GROUP" :title="$t('tb_reg_group')" :edit-render="{name: '$select', options: this.wmcGroupIdList, props: {disabled: !btnDisableFlag}}"></vxe-table-column>
            <vxe-table-column field="TEMPLATE_ID" :title="$t('tb_email_template')" :edit-render="{name: '$select', options: this.wmcEmailTemplateList}"></vxe-table-column>
            <vxe-table-column field="IS_SEND_SUCCESS_EMAIL" :title="$t('tb_wmc_email_notice_sucess')" :edit-render="{ name: 'default'}">
              <template v-slot:edit="{ row }">
                <vxe-switch v-model="row.IS_SEND_SUCCESS_EMAIL" 
                  open-label="On" open-value="Y" 
                  close-label="Off" close-value="N">
                </vxe-switch>
              </template>
            </vxe-table-column>
            <vxe-table-column field="IS_SEND_FAIL_EMAIL" :title="$t('tb_wmc_email_notice_fail')" :edit-render="{ name: 'default'}">
              <template v-slot:edit="{ row }">
                <vxe-switch v-model="row.IS_SEND_FAIL_EMAIL" 
                  open-label="On" open-value="Y" 
                  close-label="Off" close-value="N">
                </vxe-switch>
              </template>
            </vxe-table-column>      
            <vxe-table-column field="RECEIVER_LIST" :title="$t('tb_email_to')" :edit-render="{name: '$input'}"></vxe-table-column>
            <vxe-table-column field="IS_ENABLE" :title="$t('tb_wmc_rule_isEnable')" :edit-render="{ name: 'default'}">
              <template v-slot:edit="{ row }">
                <vxe-switch v-model="row.IS_ENABLE" 
                  open-label="On" open-value="Y" 
                  close-label="Off" close-value="N">
                </vxe-switch>
              </template>
            </vxe-table-column>      
            <vxe-table-column field="IS_DEFAULT" :title="$t('tb_isDefault')" :edit-render="{ name: 'default'}">
              <template v-slot:edit="{ row }">
                <vxe-switch v-model="row.IS_DEFAULT" 
                  open-label="On" open-value="Y" 
                  close-label="Off" close-value="N">
                </vxe-switch>
              </template>
            </vxe-table-column>      
            <!-- <vxe-table-column field="CC_LIST" :title="$t('tb_email_cc')" :edit-render="{name: '$input'}"></vxe-table-column> -->
            <!-- <vxe-table-column field="MODIFY_BY" :title="$t('tb_update_user')"></vxe-table-column>          
            <vxe-table-column field="MODIFY_TIME" :title="$t('tb_update_time')" original="false" width="160"></vxe-table-column>
            <vxe-table-column field="CREATE_BY" :title="$t('tb_create_user')"></vxe-table-column>          
            <vxe-table-column field="CREATE_TIME" :title="$t('tb_create_time')" original="false" width="160"></vxe-table-column> -->
            <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
              <template #default="{ row }">
                <template v-if="$refs.xTable.isActiveByRow(row)">
                  <vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="saveOrUpdateEmailSetting(row)"></vxe-button>
                  <vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent(row)"></vxe-button>
                </template>
                <template v-else>
                  <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="editRowEvent(row)"></vxe-button>
                  <vxe-button type="text" :title="$t('btn_email_records')" @click="emailHistory(row)">
                    <span style="font-size: .5em;" class="fa-stack"> 
                      <i class="fa fa-paper-plane fa-stack-1x"></i>  
                      <i class="fa fa-file-o fa-rotate-270 fa-stack-2x"></i>
                    </span>
                  </vxe-button>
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
    <vxe-modal class="def-vxe-modal" ref="myModelSmtp" v-model="showModelSmtp"
        type="confirm"          
        width="1024"
        height="570"
        resize
        :show-zoom="true"
        :fullscreen="false"
        :destroy-on-close="true"
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :title="$t('dialog_smtp_config')"
        :before-hide-method="beforeHideMethod"
        @confirm="confirmEvent">
      <template v-solt:default>
        <wmc-smtp-config ref="wmcSmtpComp" @compCommit="compSmftCommit"></wmc-smtp-config>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myModelSmtp" v-model="showModelEmailHistory"
        type="alert"          
        width="1024"
        height="570"
        resize
        :show-zoom="true"
        :fullscreen="false"
        :destroy-on-close="true"
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :title="$t('dialog_email_records')"
        :confirm-button-text="$t('btn_close')">
      <template v-solt:default>
        <wmc-email-history ref="wmcEmailHistory" 
          :CUST_ID="!!selectRow?selectRow.CUST_ID:''" 
          :REG_GROUP="!!selectRow?selectRow.REG_GROUP:''">
        </wmc-email-history>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myModelTemplate" v-model="showModelEmailTemplate"
        type="confirm"          
        width="1024"
        height="570"
        resize
        :show-zoom="true"
        :fullscreen="false"
        :destroy-on-close="true"
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :title="$t('btn_add_template')"
        :before-hide-method="beforeHideMethod"
        @confirm="confirmTemplateEvent">
      <template v-solt:default>
        <wmc-email-template ref="wmcEmailTemplate" @compCommit="compTemplateCommit"></wmc-email-template>
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
import wmcSmtpConfig from "@/views/waferMapConvert/wmcSmtpConfig"; 
import wmcEmailHistory from "@/views/waferMapConvert/wmcEmailHistory";
import wmcEmailTemplate from "@/views/waferMapConvert/wmcEmailTemplateInsert";

export default {
  name: "wmcEmailSetting",
  components:{
    'wmc-smtp-config': wmcSmtpConfig,
    'wmc-email-history': wmcEmailHistory,
    'wmc-email-template': wmcEmailTemplate
  },
  data(){
    return { 
        loading: false,
        submitLoading: false,
        preventEvent: false,
        showModelSmtp: false,
        showModelEmailHistory: false,
        showModelEmailTemplate: false,
        btnDisableFlag: false,
        selectRow: null,
        smtpFormData: null,
        emailTemplateData: null,
        SMTP_ID: '',
        wmcGroupIdList: [],
        wmcEmailTemplateList: [],
        tableData: [],
        tablePage: {
            currentPage: 1,
            pageSize: this.GLOBAL.pageSize_global,
            totalResult: 0
        },
        searchForm: {
            CUST_ID: '',
            REG_GROUP: ''
        },
    }
  },
  created() {
    this.$nextTick(() => {
        // 将表格和工具栏进行关联
        const xTable = this.$refs.xTable
        xTable.connect(this.$refs.xToolbar)

        //初始化下拉框数据
        this.initComboGroupId()
        this.initComboEmailTemplateId()

        this.searchEvent()
    })
  },
  computed:{
    validTableRules(){
      return {
        CUST_ID: [
          { required: true, message: this.$t("tb_validator_cust_id") }
        ],
        REG_GROUP: [
          { required: true, message: this.$t("tb_validator_rule_group") }
        ],
        TEMPLATE_ID: [
          { required: true, message: this.$t("tb_validator_email_template") }
        ],
        RECEIVER_LIST: [
          { required: true, message: this.$t("tb_validator_email_receiver") }
        ],
        IS_SEND_SUCCESS_EMAIL: [
          { required: true, message: this.$t("tb_validator_notice_sucess") }
        ],
        IS_SEND_FAIL_EMAIL: [
          { required: true, message: this.$t("tb_validator_notice_fail") }
        ]
      }
    }
  },
  methods: {
    initComboGroupId(){
      return new Promise((resolve) => {
        this.$api.waferMapConvert.initComboGroupId().then((res) => {
          this.wmcGroupIdList = res.data.map((item,index) =>{
            return {id:index,value:item.label,label:item.label}
          })
          resolve(this.wmcGroupIdList)
        })
      })
    },
    initComboEmailTemplateId(){
      return new Promise((resolve) => {
        this.$api.waferMapConvert.initComboEmailTemplateId().then((res) => {
          this.wmcEmailTemplateList = res.data.map((item,index) =>{
            return {id:index,value:item.value,label:item.label}
          })
          resolve(this.wmcEmailTemplateList)
        })
      })
    },
    getTable(currentPage,pageSize) {  
        let custId = this.searchForm.CUST_ID??''
        let groupId = this.searchForm.REG_GROUP??''
        return new Promise((resolve) => {
            this.$api.waferMapConvert.getEmailSettingList(
                custId, groupId, currentPage, pageSize).then((res) => {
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
      this.btnDisableFlag = true
      let { row: newRow } = await this.$refs.xTable.insertAt({}, row)
      newRow.TEMPLATE_ID = '9999999-9999-9999-9999-999999999999 '
      newRow.IS_DEFAULT = 'N'
      newRow.IS_DELETE = 'N'
      newRow.IS_ENABLE = 'N'
      newRow.IS_SEND_SUCCESS_EMAIL = 'N'
      newRow.IS_SEND_FAIL_EMAIL = 'N'
      await this.$refs.xTable.setActiveCell(newRow, 'CUST_ID')
    },
    async saveOrUpdateEmailSetting(row){
      const errMap = await this.$refs.xTable.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      }
      this.$refs.xTable.clearActived().then(()=>{
        this.$api.waferMapConvert.saveOrUpdateEmailSetting(row)
        .then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          } 
          this.reload()
        })
        .catch((e) => {
          this.$show.savefailed()
        }).finally(()=>{
          this.btnDisableFlag = false;
        })
      })		
    },
    cancelRowEvent(row) {
      const xTable = this.$refs.xTable
      //根据 row 获取相对于 data 中的索引
      let rowIndex = xTable.getRowIndex(row) 
      xTable.clearActived().then(() => {
        if (rowIndex == '-1') {
          xTable.remove(row)
        }
        // 还原行数据
        xTable.revertData(row)
      })
      this.btnDisableFlag = false;
    }, 
    editRowEvent(row){
      this.btnDisableFlag = false;
      this.$refs.xTable.setActiveRow(row);
    },
    delRowEvent(row){
      this.$api.waferMapConvert.delEmailSetting(row)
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
        })
    },
    emailHistory(row){
      this.selectRow = row
      this.showModelEmailHistory = true
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    }, 
    async confirmEvent({ type, $modal, $event }){
      const that = this 
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true

      //异步校验提交表单(基本页面、参数页面)
      const compForm = this.$refs.wmcSmtpComp.$refs['compForm'] 
      const validateFlag1 = await compForm.$listeners.submit() 
      if(!validateFlag1){
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        return ;
      }  
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        //组装数据，发送请求
        this.$api.waferMapConvert.saveOrUpdateSmtpConfig(this.smtpFormData).then(res => {
          if(!res.data.IsOk){            
              this.$show.openWarning(res.data.Msg)
              return;
          }
          //手动关闭弹窗
          $modal.close(type)
          this.$show.openSuccess(res.data.Msg)
          this.reload() 
          resolve() 
        })
      })
    },
    async confirmTemplateEvent({ type, $modal, $event }){
      const that = this 
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true

      //异步校验提交表单(基本页面、参数页面)
      const compForm = this.$refs.wmcEmailTemplate.$refs['compForm'] 
      const validateFlag1 = await compForm.$listeners.submit() 
      if(!validateFlag1){
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        return ;
      }  
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        //组装数据，发送请求
        this.$api.waferMapConvert.saveOrUpdateEmaiTemplate(this.emailTemplateData).then(res => {
          if(!res.data.IsOk){            
              this.$show.openWarning(res.data.Msg)
              return;
          }
          //手动关闭弹窗
          $modal.close(type)
          this.$show.openSuccess(res.data.Msg)
          this.initComboEmailTemplateId()
          resolve() 
        })
      })
    },
    compSmftCommit(smtpFormData){
      this.smtpFormData = Object.assign({}, smtpFormData)
    },
    compTemplateCommit(emailTemplateData){
      this.emailTemplateData = Object.assign({}, emailTemplateData)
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
/deep/ .vxe-cell .vxe-default-input[disabled], 
.vxe-cell .vxe-default-textarea[disabled], 
.vxe-cell .vxe-default-select[disabled], 
.vxe-table--filter-wrapper .vxe-default-input[disabled], 
.vxe-table--filter-wrapper .vxe-default-textarea[disabled], 
.vxe-table--filter-wrapper .vxe-default-select[disabled] {
    color: #bfbfbf;
    background-color: #f3f3f3;
}
</style>