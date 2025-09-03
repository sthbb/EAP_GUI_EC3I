<template>
    <el-container>
      <el-header style="width:100%;background-color: white;">
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
          <vxe-form-item :title="$t('tb_ink_way')" field="INK_WAY" reset-value="">
            <template v-slot>
              <vxe-select style="width:120px;" v-model="searchForm.INK_WAY" :placeholder="$t('tg_placeholder')">
                  <vxe-option v-for="(item, index) in inkWayList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                  </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_ink_type')" field="INK_TYPE" reset-value="">
            <template v-slot>
              <vxe-select style="width:120px;" v-model="searchForm.INK_TYPE" :placeholder="$t('tg_placeholder')">
                  <vxe-option v-for="(item, index) in inkTypeList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                  </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_ink_turns')" field="INK_TURNS" reset-value="">
            <template v-slot>
              <vxe-select style="width:120px;" v-model="searchForm.INK_TURNS" :placeholder="$t('tg_placeholder')">
                  <vxe-option v-for="(item, index) in inkTurnsList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                  </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item> 
            <vxe-toolbar ref="xToolbar" style="height: auto;" export custom>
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
            :export-config="{}"
            :import-config="{}"
            :column-config="{ minWidth: '140px' }"
            :edit-rules="validRules"            
            :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
            :data="tableData">
          <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
          <vxe-table-column field="RULE_ID" :title="$t('tb_wmc_rule_id')" width="165"></vxe-table-column> 
          <vxe-table-column field="INK_WAY" :title="$t('tb_ink_way')" :edit-render="{name: '$select', options: inkWayList}"></vxe-table-column>
          <vxe-table-column field="INK_TYPE" :title="$t('tb_ink_type')" :edit-render="{name: '$select', options: inkTypeList}"></vxe-table-column>
          <vxe-table-column field="INK_TURNS" :title="$t('tb_ink_turns')" :edit-render="{name: '$select', options: inkTurnsList}"></vxe-table-column>
          <vxe-table-column field="INK_DIES" :title="$t('tb_die_continue')"></vxe-table-column>
          <vxe-table-column field="INK_CODE" :title="$t('tb_ink_code')"></vxe-table-column>
          <vxe-table-column field="BLANK_DIE_SET" :title="$t('tb_bin_null')"></vxe-table-column>
          <vxe-table-column field="MARK_DIE_SET" :title="$t('tb_bin_mark')"></vxe-table-column>
          <vxe-table-column field="GOOD_DIE_SET" :title="$t('tb_bin_good')"></vxe-table-column>
          <vxe-table-column field="FAIL_DIE_SET" :title="$t('tb_bin_fail')"></vxe-table-column>
          <vxe-table-column field="REMARK" :title="$t('tb_ink_remark')" show-overflow="tooltip"></vxe-table-column>
          <vxe-table-column field="EVENT_NAME" :title="$t('tb_event_name')"></vxe-table-column>
          <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" width="160"></vxe-table-column>
          <vxe-table-column field="EVENT_USER" :title="$t('tb_event_user')"></vxe-table-column>
          <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
            <template #default="{ row }">
              <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="updateRowEvent(row)"></vxe-button>
              <vxe-button type="text" icon="fa fa-trash" :title="$t('btn_del')" status="danger" @click="delRowEvent(row)"></vxe-button>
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
      <vxe-modal class="def-vxe-modal" ref="myModel" v-model="showModelEdit"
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
          :title="$t('mu_ink_rule')"
          :before-hide-method="beforeHideMethod"
          @confirm="confirmEvent">
        <template v-solt:default>
          <ink-rule-insert ref="inkRuleComp" :tRowSelected="selectRow" @compCommit="compCommit"></ink-rule-insert>
        </template>
    	</vxe-modal>
    </el-container>
</template>
<script>
import inkRuleInsert from "@/views/ink/inkRuleInsert";

export default {
  name: "inkRule",
  components:{
    'ink-rule-insert': inkRuleInsert
  },
  data(){
    return {
        loading: false,
        showModelEdit: false,
        submitLoading: false,
        selectRow: null,   
        inkWayList: [
          { value:'AROUND', label:'围点', linkId:['1'] },
          { value:'LINE', label:'直线', linkId:['2'] },
          { value:'GRID', label:'九宫格', linkId:['3'] },
          { value:'CUSTOM_BIN_ZERO', label:'指定失效BIN1', linkId:['3'] },
          { value:'CUSTOM_BIN_TEN', label:'指定失效BIN2', linkId:['3'] },
          { value:'CUSTOM_BIN_SUM', label:'指定失效BIN3', linkId:['3'] },
          { value:'CUSTOM_SUM', label:'连续失效BIN', linkId:['3'] },
          { value:'MARGIN', label:'去边', linkId:['4'] },
        ],
        inkTypeList: [
          { id: '1', value:'POINT', label:'点形', isHidden: 'false' },
          { id: '2', value:'LINE', label:'线形', isHidden: 'false' },
          { id: '3', value:'CIRCLE', label:'圈形', isHidden: 'false' }, 
          { id: '4', value:'MARGIN', label:'去边', isHidden: 'false' },
        ],
        inkTurnsList: [
          { value:'0', label:'0' },
          { value:'1', label:'1' },
          { value:'2', label:'2' },
          { value:'3', label:'3' },
        ],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {
            INK_WAY: '',
            INK_TYPE: '',
            INK_TURNS: ''
        },
        validRules: {
          INK_WAY: [
            { required: true, message: this.$t("tb_validator_ink_inkWay") }
          ],
          INK_TYPE: [
            { required: true, message: this.$t("tb_validator_ink_inkType") }
          ],
          INK_TURNS: [
            { required: true, message: this.$t("tb_validator_ink_inkTurns") }
          ],
          INK_CODE: [
            { required: true, message: this.$t("tb_validator_ink_inkCode") }
          ]
        },
        exportConfig: {
          // 开启后exportMethod生效
          remote: true,
          // 默认选中类型
          types: ['xlsx'],
          // 自定义数据量列表
          modes: ['current'],
          // 自定义导出方法
          exportMethod: this.exportEvent
        }
    }
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.xToolbar)
      
      //表格初始化赋值-查询规则列表
      this.searchEvent()
    })
  },
  methods: {
    getTable(currentPage,pageSize) { 
      let inkWay = this.searchForm.INK_WAY??''
      let inkType = this.searchForm.INK_TYPE??''
      let inkTurns = this.searchForm.INK_TURNS??''
      let inkCode = this.searchForm.INK_CODE??'' 
      return new Promise((resolve) => {
        this.$api.ink.getRuleList(inkWay, inkType, 
        inkTurns, inkCode, currentPage, pageSize).then((res) => {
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
      this.selectRow = null
      this.showModelEdit = true
    },
    async updateRowEvent(row){
      this.selectRow = row
      this.showModelEdit = true
    },
    cancelRowEvent(row){
      const xTable = this.$refs.xTable
      xTable.clearActived().then(() => {
        if (!row.RULE_ID) {
          this.tableData.shift()
        }
        // 还原行数据
        xTable.revertData(row)
      })
    },
    delRowEvent(row){
      this.$XModal.confirm(this.$t('alert_sfm_004'))
          .then(type => {   // '您确定要删除数据吗?'
            if (type === 'confirm') {
              this.$api.ink.delInkRule(row.RULE_ID)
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
      this.preventEvent = true

      //异步校验提交表单(基本页面、参数页面)
      const compForm = this.$refs.inkRuleComp.$refs['compForm'] 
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
        this.$api.ink.saveOrUpdateInkRule(this.selectRow).then(res => {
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
    compCommit(formdata){ 
      this.selectRow = this.$deepCopy(formdata)
    },
    exportEvent({options}) {       
      //此处Promise不能省，exportEvent需要返回值
      return new Promise((resolve) => {   
        // this.$refs.xTable.exportData(options)  //报错没解决呢
        // 自定义导出xlsx   
        import("@/commn/xlsx-export.js").then((excel) => {  
          if (this.tableData.length === 0) {
            this.$message.not_find_data()
            return;
          }        
          let exportColumns = {}
          this.$utils.toArray(options.columns).map((item) => {
            exportColumns[item["property"]] = item["title"]
          }) 
          excel.export_json_to_excel({
            json: options.data,
            fields: exportColumns,
            fileName: options.filename,
          })
        })
        resolve()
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