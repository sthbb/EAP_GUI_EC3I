<template>
  <el-container>
    <el-header>
      <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
        <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
          <template v-slot>
            <vxe-input v-model="searchForm.CUST_ID" style="width:120px;" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_reg_group')" field="GROUP_ID" reset-value="">
          <template v-slot>
            <vxe-select v-model="searchForm.GROUP_ID" style="width:120px;" clearable :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in wmcGroupIdList" 
                    :key="index" 
                    :value="item.value" 
                    :label="item.label">
                </vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
        <!-- <vxe-form-item title="版本(规则组)" field="VERSION" reset-value="">
          <template v-slot>
            <vxe-input v-model="searchForm.VERSION" style="width:120px;" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
        </vxe-form-item> -->
        <vxe-form-item> 
          <vxe-toolbar ref="xToolbar" style="height: auto;" custom>
            <template v-slot:buttons>
              <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
              <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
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
          :edit-rules="validTableRules"            
          :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
          :data="tableData">
        <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
        <vxe-table-column field="CUST_ID" :title="$t('tb_cust_id')" :edit-render="{name: '$input'}"></vxe-table-column> 
        <vxe-table-column field="REG_GROUP" :title="$t('tb_reg_group')" :edit-render="{name: '$input'}"></vxe-table-column> 
        <vxe-table-column field="ROOT_PATH" :title="$t('tb_wmc_root_path')" :edit-render="{name: '$input'}"></vxe-table-column> 
        <vxe-table-column field="COMBINATION_TYPE" :title="$t('tb_combination_type')" :edit-render="{name: '$select', options: combinationTypeColumnList, defaultValue: 'SINGLE'}"></vxe-table-column> 
        <vxe-table-column field="FAILED_PATH" :title="$t('tb_wmc_falied_path')" :edit-render="{name: '$input', defaultValue: 'FAILED'}"></vxe-table-column>
        <vxe-table-column field="SUCCESS_PATH" :title="$t('tb_wmc_ok_path')" :edit-render="{name: '$input', defaultValue: 'SUCCESS'}"></vxe-table-column> 
        <vxe-table-column field="BAK_PATH" :title="$t('tb_wmc_bak_path')" :edit-render="{name: '$input', defaultValue: 'BAK'}"></vxe-table-column>           
        <vxe-table-column field="FAULT_TOLERANCE_LIMIT" :title="$t('fault_tolerance_limit')" :edit-render="{ name: '$input', defaultValue: 3, props: { type: 'integer', min: 1, controls: false} }"></vxe-table-column> 
        <!-- <vxe-table-column field="VERSION" :title="$t('version')" :edit-render="{name: '$input', defaultValue: '001'}"></vxe-table-column>  -->
        <vxe-table-column field="IS_ENABLE" :title="$t('tb_wmc_rule_isEnable')" :edit-render="{name: '$select', options: isEnableColumnList, defaultValue: 'N'}"></vxe-table-column>       
        <vxe-table-column field="BIN_CODE_LENGTH" :title="$t('tb_bincode_length')" :edit-render="{name: '$input', props: { type: 'integer', min: 1, controls: false} }"></vxe-table-column>
        <vxe-table-column field="FILE_EXTENSION" :title="$t('tb_file_extension')" :edit-render="{name: '$input'}"></vxe-table-column> 
        <!-- <vxe-table-column field="SKIP_COLUMN" title="SKIP COLUMN" :edit-render="{name: 'input'}"></vxe-table-column>
        <vxe-table-column field="SKIP_ROW" title="SKIP ROW" :edit-render="{name: 'input'}"></vxe-table-column> -->
        <vxe-table-column field="BIN_CODE_SPLIT" :title="$t('tb_bincode_split')" :edit-render="{name: 'input'}"></vxe-table-column>
        <!-- <vxe-table-column field="SUBSTRATE_TYPE" title="SUBSTRATE TYPE" :edit-render="{name: '$input'}"></vxe-table-column>
        <vxe-table-column field="BIN_CODE_TRANSFER_CUR" title="BIN CODE TRANSFER CUR" :edit-render="{name: 'input'}"></vxe-table-column> -->
        <vxe-table-column field="GOOD_BC" :title="$t('tb_good_bc')" :edit-render="{name: '$input'}"></vxe-table-column>
        <vxe-table-column field="NULL_BC" :title="$t('tb_null_bc')" :edit-render="{name: '$input'}"></vxe-table-column>
        <!--后增加的字段-->
        <vxe-table-column field="WAFER_ID_GEN_STRATEGY" :title="$t('tb_waferId_generate_strategy')" :edit-render="{type: 'default'}">
          <template v-slot:edit="{ row }">
            <vxe-select v-model="row.WAFER_ID_GEN_STRATEGY" :transfer="true">
              <vxe-option v-for="(item, index) in waferIdGenerateStrateColumnList" :key="index" :value="item.value" :label="item.label"></vxe-option>
            </vxe-select>
          </template>
        </vxe-table-column>
        <!-- <vxe-table-column field="UPDATE_USER" title="更新人员"></vxe-table-column>
        <vxe-table-column field="UPDATE_TIME" title="更新时间" original="false" width="160"></vxe-table-column>
        <vxe-table-column field="CREATE_USER" title="创建人员"></vxe-table-column>          
        <vxe-table-column field="CREATE_TIME" title="创建时间" original="false" width="160"></vxe-table-column>
        <vxe-table-column field="EVENT_USER" title="事件人员"></vxe-table-column>          
        <vxe-table-column field="EVENT_TIME" title="事件时间" original="false" width="160"></vxe-table-column> -->
        <vxe-table-column :title="$t('tb_col_action')" width="240" fixed="right" align="center">
          <template #default="{ row }">
            <template v-if="$refs.xTable.isActiveByRow(row)">
              <vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="updateRowEvent(row)"></vxe-button>
              <vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent(row)"></vxe-button>
            </template>
            <template v-else>
              <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xTable.setActiveRow(row)"></vxe-button>
              <vxe-button type="text" icon="el-icon-connection" :title="$t('btn_bind_rule')" @click="bindEvent(row)"></vxe-button> 
              <vxe-button type="text" icon="fa fa-file-code-o" :title="$t('btn_bind_binCode')" @click="editBinCodeArr(row)"></vxe-button>
              <vxe-button type="text" icon="fa fa-history" :title="$t('btn_history')" @click="history(row)"></vxe-button>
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
    <vxe-modal class="def-vxe-modal-footer" ref="myModel" v-model="showModelEdit"
        type="alert"          
        width="1024"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="false"
        :loading="submitLoading"
        :title="$t('vxm_dialog_title_wmc')"
        :before-hide-method="beforeHideMethod">
      <template v-solt:default>
        <wmc-group-bind-rule ref="wmcBindComp" :tRowSelected="selectRow" @compCommit="compBindCommit"></wmc-group-bind-rule>
      </template>
      <template v-solt:footer>  
          <el-row style="position: absolute;bottom: 0;right: 0;" class="vxe-modal--footer">
            <vxe-button status="primary" @click="confirmAndClose(false)">{{ $t('btn_save_and_preview') }}</vxe-button>
            <vxe-button @click="confirmAndClose(true)">{{ $t('btn_save_and_close') }}</vxe-button>
            <vxe-button @click="$refs.myModel.close()">{{ $t('btn_close') }}</vxe-button>
          </el-row>  
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myModel2" v-model="showModelEdit2"
        type="confirm"          
        width="800"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :title="$t('vxm_dialog_title_wmc_bincode')"
        :before-hide-method="beforeHideMethod"
        @confirm="confirmEvent2">
      <template v-solt:default>
        <wmc-group-bind-code ref="wmcBinColorComp" :tRowSelected="selectRow" @compCommit="compBinColorCommit"></wmc-group-bind-code>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myModel3" v-model="showModelEdit3"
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
        :title="$t('map_preview')"
        :confirm-button-text="$t('btn_close')">
      <template v-solt:default>
        <wmc-preview-temp ref="wmcPreviewTempComp" :tRowSelected="selectRow"></wmc-preview-temp>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myModelHistory" v-model="showModelHistory"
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
        :title="$t('wmc_group_history')"
        :confirm-button-text="$t('btn_close')">
      <template v-solt:default>
        <wmc-group-history :tRowSelected="selectRow"></wmc-group-history>
      </template>
    </vxe-modal>
  </el-container>
</template>
<script>
import wmcRuleGroupInsert from "@/views/waferMapConvert/wmcRuleGroupInsert";
import wmcBinColor from "@/views/waferMapConvert/wmcBinColor"; 
import wmcPreviewTemp from "@/views/waferMapConvert/wmcPreviewTemp";
import wmcGroupHistory from "@/views/waferMapConvert/wmcRuleGroupHistory";

export default {
  name: "wmcRuleGroup",
  components:{
    'wmc-group-bind-rule': wmcRuleGroupInsert,
    'wmc-group-bind-code': wmcBinColor,
    'wmc-preview-temp': wmcPreviewTemp,
    'wmc-group-history': wmcGroupHistory
  },
  data(){
    const faultToleranceLimitValid = ({ cellValue }) => {
      let num = Number(cellValue);
      var reg = /^\+?[1-9][0-9]*$/;
      if (reg.test(num)) {
      } else {
        return new Error(this.$t("tb_valid_number_faultTolerance"));
      }
    };

    return {
        loading: false,
        showModelEdit: false,
        showModelEdit2: false,
        showModelEdit3: false,
        showModelHistory: false,
        submitLoading: false,
        preventEvent: false,
        selectRow: null,        
        custIdColumnList: [],
        wmcGroupIdList: [],
        ruleIdColumnList: [],
        wmcFormData: {
          CUST_ID: '',
          ROOT_PATH: '',
          REG_GROUP: '',
          REGULATION_ID: '',
          COMBINATION_TYPE: '',
          FAILED_PATH: '',
          SUCCESS_PATH: '',
          BAK_PATH: '',
          FAULT_TOLERANCE_LIMIT: '',
          VERSION: '',
          IS_ENABLE: ''
        },
        combinationTypeColumnList: [
          { value:'SINGLE', label:'SINGLE' },
          { value:'MULTI', label:'MULTI' }
        ],
        waferIdGenerateStrateColumnList: [
          { id: 'RegexGrab', value:'RegexGrab', label:'RegexGrab' },
          { id: 'CombineWithLot', value:'CombineWithLot', label:'CombineWithLot' },
          { id: 'CombineWithLotUnder', value:'CombineWithLotUnder', label:'CombineWithLotUnder' },
          { id: 'FileName', value:'FileName', label:'FileName' }
        ],
        isEnableColumnList: [
          { value:'N', label:'N' },
          { value:'Y', label:'Y' }
        ],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {
          CUST_ID: '',
          GROUP_ID: '',
          VERSION: ''
        },
        validTableRules: {
          REG_GROUP: [
            { required: true, message: this.$t("tb_validator_rule_group") }
          ],
          COMBINATION_TYPE: [
            { required: true, message: this.$t("tb_validator_combination_type") }
          ],
          VERSION: [
            { required: true, message: this.$t("tb_validator_version") }
          ],
          CUST_ID: [
            { required: true, message: this.$t("tb_validator_cust_id") }
          ],
          ROOT_PATH: [
            { required: true, message: this.$t("tb_validator_root_path") }
          ],
          FAILED_PATH: [
            { required: true, message: this.$t("tb_validator_failed_path") }
          ],
          SUCCESS_PATH: [
            { required: true, message: this.$t("tb_validator_success_path") }
          ],
          BAK_PATH: [
            { required: true, message: this.$t("tb_validator_bak_path") }
          ],
          FAULT_TOLERANCE_LIMIT: [
            { required: true, message: this.$t("tb_validator_fault_tolerance") },
            { validator: faultToleranceLimitValid }
          ],
          IS_ENABLE: [
            { required: true, message: this.$t("tb_validator_enable") }
          ],
          GOOD_BC: [
            { required: true, message: this.$t("tb_validator_goodDie") }
          ]
        }
    }
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.xToolbar)

      //初始化下拉框数据
      this.initComboGroupId()
      //this.initComboRuleId()

      this.searchEvent()
    })
  },
  methods: {
    initComboGroupId(){
      return new Promise((resolve) => {
        this.$api.waferMapConvert.initComboGroupId().then((res) => {
          this.wmcGroupIdList = res.data.map((item,index) =>{
            return {id:index,value:item.value,label:item.label}
          })
          resolve(this.wmcGroupIdList)
        })
      })
    },
    initComboRuleId(){
      return new Promise((resolve) => {
        this.$api.waferMapConvert.initComboRuleId().then((res) => {
          this.ruleIdColumnList = res.data.map(item =>{
            return {id:item.ENUM_ID+'---'+item.ENUM_VAL,value:item.ENUM_ID,label:item.ENUM_VAL}
          })
          resolve(this.ruleIdColumnList)
        })
      })
    },
    getTable(currentPage,pageSize) { 
      let groupId = this.searchForm.GROUP_ID??''
      let version = this.searchForm.VERSION??''
      let custId = this.searchForm.CUST_ID??''
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getRuleGroupList(
          groupId, version, custId, currentPage, pageSize).then((res) => {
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
      let { row: newRow } = await this.$refs.xTable.insertAt({}, row)
      newRow.WAFER_ID_GEN_STRATEGY = 'FileName'
      await this.$refs.xTable.setActiveCell(newRow, 'CUST_ID') 
    },
    history(row){
      this.selectRow = row
      this.showModelHistory = true
    },
    bindEvent(row){
      this.selectRow = row
      this.showModelEdit = true
    },
    editBinCodeArr(row){
      this.selectRow = row
      this.showModelEdit2 = true
    },
    async updateRowEvent(row){
      const errMap = await this.$refs.xTable.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      }  
      this.$refs.xTable.clearActived().then(()=>{
        this.$api.waferMapConvert.saveOrUpdateRuleGroup(row).then((res) => {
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
        if (!row.ID) {
          this.tableData.shift()
        }
        // 还原行数据
        xTable.revertData(row)
      })
    },
    delRowEvent(row){
      this.$api.waferMapConvert.delWmsRuleGroup(row)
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
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    }, 
    async confirmAndClose(isClose){
      const that=this 
      //异步操作前，阻止弹窗关闭
      that.preventEvent = true

      //异步校验提交表单(基本页面、参数页面)
      const compForm = this.$refs.wmcBindComp.$refs['compForm'] 
      const validateFlag1 = await compForm.$listeners.submit() 
      if(!validateFlag1){
        //重置 阻止弹窗关闭 标识
        that.preventEvent = false
        return ;
      }  
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        that.preventEvent = false
        //组装数据，发送请求
        that.$api.waferMapConvert.bindWmcRule(that.wmcFormData).then(res => {
          if(!res.data.IsOk){            
              that.$show.openWarning(res.data.Msg)
              return;
          } 
          if(isClose){
            //手动关闭弹窗
            that.$refs.myModel.close()
            that.reload()
          }else{
            that.showModelEdit3 = true
          }			
          that.$show.openSuccess(res.data.Msg) 
          resolve() 
        })
      })
    },
    async confirmEvent2({ type, $modal, $event }){
      const that = this 
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true

      //异步校验提交表单(基本页面、参数页面)
      const compForm = this.$refs.wmcBinColorComp.$refs['compForm'] 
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
        this.$api.waferMapConvert.saveOrUpdateRuleGroup(this.selectRow).then(res => {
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
    compBindCommit(wmcFormData){
      this.wmcFormData = Object.assign({}, wmcFormData)
    },
    compBinColorCommit(binCodeArr){   
      let binCOdeArr = this.$utils.toArray(binCodeArr).map((row)=>{
        return {Item1: row.Item1, Item2: row.Item2}
      })
      let binCodeStr = binCOdeArr.length == 0?'[]':JSON.stringify(binCOdeArr)
      this.selectRow = Object.assign({}, this.selectRow, {'BIN_CODE_TRANSFER': binCodeStr})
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
/deep/ .def-vxe-modal-footer>.vxe-modal--content{
margin-bottom: 55px;
overflow: hidden !important;
}
</style>