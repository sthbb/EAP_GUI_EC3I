<template>
  <div>
    <vxe-form ref="compForm" 
      style="padding-left: .8em;" 
      title-align="left"  
      :data="searchForm" 
      :rules="validFormRules"
      @submit="compFormSubmit">   
      <vxe-form-item :span="8" :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
          <template v-slot>
              <vxe-input 
                v-model="searchForm.CUST_ID" 
                clearable 
                :placeholder="$t('tg_placeholder_input')"
                :disabled="disabledFlag?'disabled':false">
              </vxe-input>
          </template>
      </vxe-form-item>
      <vxe-form-item :span="8" :title="$t('tb_reg_group')" field="REG_GROUP" reset-value="">
          <template v-slot>
              <vxe-input 
                v-model="searchForm.REG_GROUP" 
                clearable 
                :placeholder="$t('tg_placeholder_input')"
                :disabled="disabledFlag?'disabled':false">
              </vxe-input>
          </template>
      </vxe-form-item>
      <vxe-form-item :span="8" :title="$t('tb_wmc_root_path')" field="ROOT_PATH" reset-value="">
          <template v-slot>
              <vxe-input v-model="searchForm.ROOT_PATH" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
      </vxe-form-item>      
      <vxe-form-item :span="8" :title="$t('tb_combination_type')" field="COMBINATION_TYPE" reset-value="">
          <template v-slot>
              <vxe-select v-model="searchForm.COMBINATION_TYPE" :placeholder="$t('tg_placeholder')">
                  <vxe-option v-for="(item, index) in combinationTypeList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                  </vxe-option>
              </vxe-select>
          </template>
      </vxe-form-item>      
      <vxe-form-item :span="8" :title="$t('tb_wmc_falied_path')" field="FAILED_PATH" reset-value="">
          <template v-slot>
              <vxe-input v-model="searchForm.FAILED_PATH" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
      </vxe-form-item>
      <vxe-form-item :span="8" :title="$t('tb_wmc_ok_path')" field="SUCCESS_PATH" reset-value="">
          <template v-slot>
              <vxe-input v-model="searchForm.SUCCESS_PATH" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
      </vxe-form-item>
      <vxe-form-item :span="8" :title="$t('tb_wmc_bak_path')" field="BAK_PATH" reset-value="">
          <template v-slot>
              <vxe-input v-model="searchForm.BAK_PATH" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
      </vxe-form-item>
      <vxe-form-item :span="8" :title="$t('fault_tolerance_limit')" field="FAULT_TOLERANCE_LIMIT" reset-value="">
          <template v-slot>
            <vxe-input v-model="searchForm.FAULT_TOLERANCE_LIMIT" 
              type="number" 
              min="1" 
              max="5"
              clearable 
              :placeholder="$t('tg_placeholder_input')"></vxe-input>
          </template>
      </vxe-form-item>
      <!-- <vxe-form-item :span="4" :title="$t('version')" field="VERSION" reset-value="">
          <template v-slot>
              <vxe-input v-model="searchForm.VERSION" 
                clearable
                :placeholder="$t('tg_placeholder_input')" 
                :disabled="disabledFlag?'disabled':false">
              </vxe-input>
          </template>
      </vxe-form-item> -->
      <vxe-form-item :span="4" :title="$t('tb_wmc_rule_isEnable')" field="IS_ENABLE" reset-value="">
          <template v-slot>
              <vxe-switch v-model="searchForm.IS_ENABLE" 
                open-label="是" open-value="Y" 
                close-label="否" close-value="N">
              </vxe-switch>
          </template>
      </vxe-form-item>
    </vxe-form> 
    <vxe-table ref="xTable"
        border
        resizable
        keep-source
        highlight-current-row
        highlight-hover-row 
        auto-resize
        align="center"
        height="260"
        :column-config="{ minWidth: '240px' }"
        :edit-rules="validTableRules"            
        :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
        :data="tableData">
        <vxe-table-colgroup header-class-name="xtable-colgroup">
          <template v-slot:header> 
            <vxe-button status="primary" icon="fa fa-plus" @click="()=>{showModelBind=true}">{{$t('btn_bind_rule')}}</vxe-button>
            <vxe-button icon="fa fa-history" @click="()=>{showModelHistory=true}">{{$t('btn_history')}}</vxe-button>
            <vxe-button @click="()=>{showModelPreView=true}">
              <span style="font-size: .6em;" class="fa-stack"> 
                <i class="fa fa-eye fa-stack-1x"></i> 
                <i class="fa fa-file-o fa-stack-2x"></i> 
              </span>
              <span>{{$t('mu_wmc_mapConvertPreview')}}</span>
            </vxe-button>
          </template>
          <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
          <vxe-table-column field="REGULATION_ID" :title="$t('tb_wmc_rule_id')" width="165"></vxe-table-column> 
          <vxe-table-column field="REG_NAME" :title="$t('tb_wmc_rule_name')"></vxe-table-column> 
          <vxe-table-column field="REG_DETAIL" :title="$t('tb_wmc_rule_regExp')"></vxe-table-column> 
          <vxe-table-column field="REG_TYPE" :title="$t('tb_wmc_rule_regType')"></vxe-table-column> 
          <vxe-table-column field="REG_DESC" :title="$t('tb_wmc_rule_regDesc')"></vxe-table-column>
          <vxe-table-column field="ACTION_TYPE" :title="$t('tb_wmc_rule_actionType')"></vxe-table-column> 
          <vxe-table-column field="IS_ENABLE" :title="$t('tb_wmc_rule_isEnable')"></vxe-table-column>     
          <vxe-table-column field="OFFSET_OF_ROW" :title="$t('tb_wmc_offset_of_row')" :editRender="{ name: 'default' }">
            <template v-slot:edit="{ row }">
              <vxe-input v-model="row.OFFSET_OF_ROW" type="number"></vxe-input>
            </template>
          </vxe-table-column>      
        </vxe-table-colgroup>
        <vxe-table-column :title="$t('tb_col_action')" fixed="right" width="140" align="center">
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
    <vxe-pager style="background: #fff"
      :loading="loading" 
      :current-page="tablePage.currentPage" 
      :page-size="tablePage.pageSize" 
      :total="tablePage.totalResult" 
      :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
      @page-change="handlePageChange">
    </vxe-pager> 
    <vxe-modal class="def-vxe-modal" ref="myBindModel" v-model="showModelBind"
        type="confirm"          
        width="1024"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :title="$t('mu_wmc_rule')" 
        :before-hide-method="beforeHideMethod"
        @confirm="confirmEvent">
      <template v-solt:default>
        <wmc-rule ref="wmcBindRuleComp" :tRowSelected="tRowSelected"></wmc-rule>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myPreViewModel" v-model="showModelPreView"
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
        :title="$t('mu_mapconvertviewpre')"
        @confirm="({type, $modal, $event }) => $modal.close(type)">
      <template v-solt:default>
        <wmc-preview ref="wmcPreViewComp" 
          :CUST_ID="tRowSelected.CUST_ID" 
          :REG_GROUP="tRowSelected.REG_GROUP">
        </wmc-preview>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myHistoryModel" v-model="showModelHistory"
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
        :title="$t('wmc_bind_history')">
      <template v-solt:default>
        <wmc-bind-history :tRowSelected="tRowSelected"></wmc-bind-history>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import wmcRule from "@/views/waferMapConvert/wmcRule";
import wmcRulePreView from "@/views/waferMapConvert/wmcPreview";
import wmcBindHistory from "@/views/waferMapConvert/wmcBindHistory";

export default {
  name: "wmcRuleGroupInsert",
  props: ["tRowSelected"],
  components:{
    'wmc-rule': wmcRule,
    'wmc-preview': wmcRulePreView,
    'wmc-bind-history': wmcBindHistory
  },
  data(){
    const faultToleranceLimitValid = ({ itemValue }) => {
      let num = Number(itemValue);
      var reg = /^\+?[1-9][0-9]*$/;
      if (reg.test(num)) {
      } else {
        return new Error(this.$t("tb_valid_number_faultTolerance"));
      }
    };

    return {
        loading: false,
        showModelBind: false,
        showModelPreView: false,
        showModelHistory: false,
        submitLoading: false,
        preventEvent: false,
        disabledFlag: false,        
        bindRuleList: [],
        combinationTypeList: [
          { value:'SINGLE', label:'SINGLE' },
          { value:'MULTI', label:'MULTI' }
        ],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {        
            CUST_ID: '',
            ROOT_PATH: '',
            REG_GROUP: '',
            REGULATION_ID: [],
            COMBINATION_TYPE: 'SINGLE',
            FAILED_PATH: 'FAILED',
            SUCCESS_PATH: 'SUCCESS',
            BAK_PATH: 'BAK',
            FAULT_TOLERANCE_LIMIT: '3',
            VERSION: '001',
            IS_ENABLE: 'N',
            DISABLED_FLAG: false,
            IS_NEW_VERSION: false
        },
        validFormRules: {
            CUST_ID: [
                { required: true, message: this.$t("tb_validator_cust_id") }
            ],
            ROOT_PATH: [
                { required: true, message: this.$t("tb_validator_root_path") }
            ],
            REG_GROUP: [
                { required: true, message: this.$t("tb_validator_rule_group") }
            ],
            REGULATION_ID: [
                { required: true, message: this.$t("tb_validator_rule_id") }
            ],
            COMBINATION_TYPE: [
                { required: true, message: this.$t("tb_validator_combination_type") }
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
            VERSION: [
                { required: true, message: this.$t("tb_validator_version") }
            ],
            IS_ENABLE: [
                { required: true, message: this.$t("tb_validator_enable") }
            ]
        },
        validTableRules: {
          REG_NAME: [
            { required: true, message: this.$t("tb_validator_wmc_rule_regName") }
          ],
          REG_DETAIL: [
            { required: true, message: this.$t("tb_validator_wmc_rule_regExp") }
          ],
          REG_TYPE: [
            { required: true, message: this.$t("tb_validator_wmc_rule_regType") }
          ],
          ACTION_TYPE: [
            { required: true, message: this.$t("tb_validator_wmc_rule_actionType") }
          ]
        }
    }
  },
  created() {
    this.$nextTick(() => { 
      //选中行数据特殊处理
      this.$set(this.tRowSelected,'GROUP_ID',this.tRowSelected['ID'])

      //表单初始化赋值
      this.$refs.compForm.$children.forEach((formItem) => {
        let fieldName = formItem["field"]
        this.searchForm[fieldName]=this.tRowSelected[fieldName]
      }) 
      this.disabledFlag = true

      //表格初始化赋值-查询规则组绑定的规则列表
      this.searchEvent()
    })
  },
  watch: {
    "bindRuleList": {
      handler(newVal, oldVal) {
        //逻辑分页
        let currentPage = this.currentPage??'1'
        let pageSize = this.pageSize??'15'
        let pageStart = (currentPage - 1) * pageSize
        let pageEnd = pageStart + pageSize
        this.tableData = newVal.slice(pageStart, pageEnd)
        this.tablePage.totalResult = newVal.length 
      }
    }
  },
  methods: {
    getTable(){
      let groupId = this.tRowSelected['ID']??''
      let version = this.tRowSelected['VERSION']??''
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getWmcBindList(groupId,version).then((res) => {
            if(!res.data.IsOk){            
              this.$show.openWarning(res.data.Msg)
              return;
            }
            this.bindRuleList = res.data.List
            resolve()
        })
      })
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      let pageStart = (currentPage - 1) * pageSize
      let pageEnd = pageStart + pageSize
      this.tableData = this.bindRuleList.slice(pageStart, pageEnd)
    },
    searchEvent(){
      // 清除所有状态
      this.$refs.xTable.clearAll()
      // 获取新数据
      this.tablePage.currentPage = 1
      this.getTable()
    },
    async updateRowEvent(row){
      const errMap = await this.$refs.xTable.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      }  
      this.$refs.xTable.clearActived().then(() => {
        this.$utils.toArray(this.bindRuleList)
                 .filter((item)=> item.REGULATION_ID == row.REGULATION_ID)
                 .map(item=>{
                    item.OFFSET_OF_ROW = row.OFFSET_OF_ROW
                 })
      }) 
    },
    cancelRowEvent(row){
      const xTable = this.$refs.xTable
      xTable.clearActived().then(() => {
        if (!row.REGULATION_ID) {
          this.tableData.shift()
        }
        // 还原行数据
        xTable.revertData(row)
      })
    },
    delRowEvent(row){
      const xTable = this.$refs.xTable
      const delIndex = this.bindRuleList.findIndex(item=>item.REGULATION_ID == row.REGULATION_ID)
      xTable.clearActived().then(() => {
        xTable.remove(row)
        if(delIndex != -1){
          this.bindRuleList.splice(delIndex,1)
        }
      })
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    },
    async confirmEvent({ type, $modal, $event }){
      const that = this 
      //异步操作前，阻止弹窗关闭
      that.preventEvent = true

      //异步校验提交表单
      const compTable = this.$refs.wmcBindRuleComp.$refs['xTable'] 
      const checkRuleList = compTable.getCheckboxRecords()
      if(checkRuleList.length == 0){
        //重置 阻止弹窗关闭 标识
        that.preventEvent = false
        that.$show.openWarning(this.$t('msg_bind_rule_limit'))
        return;
      }
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        that.preventEvent = false
        //保存选中的规则并去重
        let tempObj = {} 
        let contactArr = [...that.bindRuleList, ...checkRuleList]        
        that.bindRuleList = contactArr.reduce((cur,next) => {
          tempObj[next.REGULATION_ID]?'': tempObj[next.REGULATION_ID]=true && cur.push(next)
          return cur;
        },[]) //设置cur默认类型为数组，并且初始值为空的数组

        //手动关闭弹窗
        $modal.close(type)
        resolve() 
      })
    },
    async compFormSubmit(){
      const that = this
      let validateFlag = false
      this.searchForm.REGULATION_ID = this.$utils.toArray(this.bindRuleList)
      const errMap = await that.$refs.compForm.validate().catch(errMap => errMap)
      if (errMap) {
        validateFlag = false
        that.$show.openFailed(that.$t('msg_verification_failed'))
      } else {   
        //暂时没有新增版本的业务需求     
        // await that.$XModal.confirm({
        //   content: that.$t('msg_exsit_new_version'),
        //   confirmButtonText: 'Y',
        //   cancelButtonText: 'N'})
        //   .then((type) => {//若记录已存在，是否定义新版本？
        //     if (type === "confirm") {
        //       that.searchForm.IS_NEW_VERSION = true  
        //     }else{
        //       that.searchForm.IS_NEW_VERSION = false 
        //     } 
        // })  
        that.searchForm.IS_NEW_VERSION = false   
        validateFlag = true 
        that.$emit('compCommit',that.searchForm)      
      }
      return validateFlag
    }
  }
}
</script>

<style lang="scss" scoped>

/deep/ .vxe-header--column.col--group .vxe-cell{ 
  text-align: left !important; 
}
</style>