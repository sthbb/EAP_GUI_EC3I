<template>
    <el-container>
      <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
          <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
            <template v-slot>
              <vxe-input style="width:120px;" v-model="searchForm.CUST_ID" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_reg_group')" field="GROUP_ID" reset-value="">
            <template v-slot>
              <vxe-select style="width:120px;" v-model="searchForm.GROUP_ID" :placeholder="$t('tg_placeholder')">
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
            <vxe-toolbar ref="xToolbar" style="height: auto;" import export custom>
              <template v-slot:buttons>
                <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
                <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
                <vxe-button icon="fa fa-plus" @click="insertEvent()">{{$t('btn_add')}}</vxe-button>                
              </template>
              <template v-slot:tools>
                <!-- <vxe-button circle icon="vxe-icon--upload" @click="$refs.xTable.importData()"></vxe-button> -->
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
            :import-config="importConfig"
            :column-config="{ minWidth: '140px' }"
            :edit-rules="validRules"            
            :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
            :checkbox-config="{labelField: 'REGULATION_ID', highlight: true, range: true}"
            :data="tableData">
          <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
          <template v-if="tRowSelected">
            <vxe-table-column field="REGULATION_ID" type="checkbox" :title="$t('tb_wmc_rule_id')" width="200"></vxe-table-column> 
          </template>
          <template v-else>
            <vxe-table-column field="REGULATION_ID" :title="$t('tb_wmc_rule_id')" width="165"></vxe-table-column> 
          </template>          
          <vxe-table-column field="REG_NAME" :title="$t('tb_wmc_rule_name')" :edit-render="{name: '$select', options: regNameColumnList, events: {change: regNameColumnChange}}"></vxe-table-column> 
          <vxe-table-column field="REG_DETAIL" :title="$t('tb_wmc_rule_regExp')" :edit-render="{name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="REG_TYPE" :title="$t('tb_wmc_rule_regType')" :edit-render="{name: '$select', options: regTypeColumnList}"></vxe-table-column> 
          <vxe-table-column field="REG_DESC" :title="$t('tb_wmc_rule_regDesc')" :edit-render="{name: 'input'}"></vxe-table-column>
          <vxe-table-column field="ACTION_TYPE" :title="$t('tb_wmc_rule_actionType')" :edit-render="{name: '$select', options: actionTypeColumnList, defaultValue: 'SAVE'}"></vxe-table-column> 
          <!-- <vxe-table-column field="ACTION_TYPE" title="动作" :edit-render="{type: 'default'}">
            <template v-slot:edit="{ row, rowIndex }">
              <vxe-select v-model="row.PARAM_TYPE_SUB" :transfer="true">
                <vxe-option v-for="(item, index) in forRowObj[rowIndex]" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-table-column> -->
          <vxe-table-column field="IS_ENABLE" :title="$t('tb_wmc_rule_isEnable')" :edit-render="{name: '$select', options: isEnableColumnList, defaultValue: 'N'}"></vxe-table-column> 
          <vxe-table-column field="OFFSET_OF_ROW" :title="$t('tb_wmc_offset_of_row')" :editRender="{ name: 'default' }">
            <template v-slot:edit="{ row }">
              <vxe-input v-model="row.OFFSET_OF_ROW" type="number"></vxe-input>
            </template>
          </vxe-table-column>
          <!-- <vxe-table-column field="UPDATE_USER" title="更新人员"></vxe-table-column>
          <vxe-table-column field="UPDATE_TIME" title="更新时间" original="false" width="160"></vxe-table-column>
          <vxe-table-column field="CREATE_USER" title="创建人员"></vxe-table-column>          
          <vxe-table-column field="CREATE_TIME" title="创建时间" original="false" width="160"></vxe-table-column>
          <vxe-table-column field="EVENT_USER" title="事件人员"></vxe-table-column>          
          <vxe-table-column field="EVENT_TIME" title="事件时间" original="false" width="160"></vxe-table-column> -->
          <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
            <template #default="{ row }">
              <template v-if="$refs.xTable.isActiveByRow(row)">
                <vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="updateRowEvent(row)"></vxe-button>
                <vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent(row)"></vxe-button>
              </template>
              <template v-else>
                <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xTable.setActiveRow(row)"></vxe-button>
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
      <vxe-modal class="def-vxe-modal" ref="myModel" v-model="showModelHistory"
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
          :title="$t('wmc_rule_history')"
          :confirm-button-text="$t('btn_close')">
        <template v-solt:default>
          <wmc-rule-history ref="wmcRuleHistory" :tRowSelected="selectRow"></wmc-rule-history>
        </template>
      </vxe-modal>
    </el-container>
</template>
<script>
import wmcRuleHistory from "@/views/waferMapConvert/wmcRuleHistory";
export default {
  name: "wmcRule",
  props: ["tRowSelected"],
  components:{
    'wmc-rule-history': wmcRuleHistory
  },
  data(){
    const regExpValid = ({ cellValue }) => {
      let res = false
      let wrapCellValue = `/${cellValue}/`
      try {
        res = !!(eval(wrapCellValue) instanceof RegExp)
      } catch(err){ 
        res = false
      } 
      if(!res){ 
        return new Error(this.$t("tb_validator_regExp"));
      }
    };

    return {
        loading: false,
        showModelEdit: false,
        showModelHistory: false,
        submitLoading: false,
        selectRow: null, 
        wmcGroupIdList: [],
        regNameColumnList: [
          { value:'BCEQU_CNT_COL', label:'BCEQU_CNT_COL', linkId:['1'] },
          { value:'BCEQU_COL', label:'BCEQU_COL', linkId:['1']  },
          { value:'BIN_MAP_COL', label:'BIN_MAP_COL', linkId:['2','3','4','5','6','7','19','20','21']  },
          { value:'COLCT_COL', label:'COLCT_COL', linkId:['12']  },
          { value:'DEVICE_ID_COL', label:'DEVICE_ID_COL', linkId:['1']  },
          { value:'FFROT_COL', label:'FFROT_COL', linkId:['1']  },
          { value:'FNLOC_COL', label:'FNLOC_COL', linkId:['1']  },
          { value:'FNLOCBOTTOM', label:'FNLOCBOTTOM', linkId:['8']  },
          { value:'FNLOCLEFT', label:'FNLOCLEFT', linkId:['9']  },
          { value:'FNLOCRIGHT', label:'FNLOCRIGHT', linkId:['10']  },
          { value:'FNLOCTOP', label:'FNLOCTOP', linkId:['11']  },
          { value:'IDTYP_COL', label:'IDTYP_COL', linkId:['1']  },
          { value:'IDTYPCASSETTE', label:'IDTYPCASSETTE', linkId:['13']  },
          { value:'IDTYPFILMFRAME', label:'IDTYPFILMFRAME', linkId:['14']  },
          { value:'IDTYPWAFER', label:'IDTYPWAFER', linkId:['15']  },
          { value:'LOT_ID_COL', label:'LOT_ID_COL', linkId:['1']  },
          { value:'MAPFT_COL', label:'MAPFT_COL', linkId:['1']  },
          { value:'MAPFTARRAYFORMAT', label:'MAPFTARRAYFORMAT', linkId:['16']  },
          { value:'MAPFTCOORDINATEFORMAT', label:'MAPFTCOORDINATEFORMAT', linkId:['17']  },
          { value:'MAPFTROWFORMAT', label:'MAPFTROWFORMAT', linkId:['18']  },
          { value:'NULBC_COL', label:'NULBC_COL', linkId:['1']  },
          { value:'ORLOC_COL', label:'ORLOC_COL', linkId:['1']  },
          { value:'ORLOCCT', label:'ORLOCCT', linkId:['22']  },
          { value:'ORLOCLL', label:'ORLOCLL', linkId:['23']  },
          { value:'ORLOCLR', label:'ORLOCLR', linkId:['24']  },
          { value:'ORLOCUL', label:'ORLOCUL', linkId:['25']  },
          { value:'ORLOCUR', label:'ORLOCUR', linkId:['26']  },
          { value:'PRAXI_COL', label:'PRAXI_COL', linkId:['1']  },
          { value:'PRAXICYLFTDEC', label:'PRAXICYLFTDEC', linkId:['27']  },
          { value:'PRAXICYLFTINC', label:'PRAXICYLFTINC', linkId:['28']  },
          { value:'PRAXICYRGTDEC', label:'PRAXICYRGTDEC', linkId:['29']  },
          { value:'PRAXICYRGTINC', label:'PRAXICYRGTINC', linkId:['30']  },
          { value:'PRAXIRXBTMDEC', label:'PRAXIRXBTMDEC', linkId:['31']  },
          { value:'PRAXIRXBTMINC', label:'PRAXIRXBTMINC', linkId:['32']  },
          { value:'PRAXIRXTOPDEC', label:'PRAXIRXTOPDEC', linkId:['33']  },
          { value:'PRAXIRXTOPINC', label:'PRAXIRXTOPINC', linkId:['34']  },
          { value:'PRDCT_COL', label:'PRDCT_COL', linkId:['1']  },
          { value:'ROWCT_COL', label:'ROWCT_COL', linkId:['12']  },
          { value:'WAFER_ID_COL', label:'WAFER_ID_COL', linkId:['1']  }
        ],
        regTypeColumnList: [],
        regTypeList: [
          { id: '1', value:'HEADER', label:'HEADER' },
          { id: '2', value:'BINMAPEND', label:'BINMAPEND' },
          { id: '3', value:'BINMAPLINEEND', label:'BINMAPLINEEND' },
          { id: '4', value:'BINMAPLINEREPLACE', label:'BINMAPLINEREPLACE' },
          { id: '5', value:'BINMAPLINESTART', label:'BINMAPLINESTART' },
          { id: '6', value:'BINMAPSTART', label:'BINMAPSTART' },
          { id: '7', value:'BODY', label:'BODY' },
          { id: '8', value:'FNLOCBOTTOM', label:'FNLOCBOTTOM' },
          { id: '9', value:'FNLOCLEFT', label:'FNLOCLEFT' },
          { id: '10', value:'FNLOCRIGHT', label:'FNLOCRIGHT' },
          { id: '11', value:'FNLOCTOP', label:'FNLOCTOP' },
          { id: '12', value:'FOOTER', label:'FOOTER' },
          { id: '13', value:'IDTYPCASSETTE', label:'IDTYPCASSETTE' },
          { id: '14', value:'IDTYPFILMFRAME', label:'IDTYPFILMFRAME' },
          { id: '15', value:'IDTYPWAFER', label:'IDTYPWAFER' },
          { id: '16', value:'MAPFTARRAYFORMAT', label:'MAPFTARRAYFORMAT' },
          { id: '17', value:'MAPFTCOORDINATEFORMAT', label:'MAPFTCOORDINATEFORMAT' },
          { id: '18', value:'MAPFTROWFORMAT', label:'MAPFTROWFORMAT' },
          { id: '19', value:'MULTIBINMAPDIVIDE', label:'MULTIBINMAPDIVIDE' },
          { id: '20', value:'MULTIBINMAPEND', label:'MULTIBINMAPEND' },
          { id: '21', value:'MULTIBINMAPSTART', label:'MULTIBINMAPSTART' },
          { id: '22', value:'ORLOCCT', label:'ORLOCCT' },
          { id: '23', value:'ORLOCLL', label:'ORLOCLL' },
          { id: '24', value:'ORLOCLR', label:'ORLOCLR' },
          { id: '25', value:'ORLOCUL', label:'ORLOCUL' },
          { id: '26', value:'ORLOCUR', label:'ORLOCUR' },
          { id: '27', value:'PRAXICYLFTDEC', label:'PRAXICYLFTDEC' },
          { id: '28', value:'PRAXICYLFTINC', label:'PRAXICYLFTINC' },
          { id: '29', value:'PRAXICYRGTDEC', label:'PRAXICYRGTDEC' },
          { id: '30', value:'PRAXICYRGTINC', label:'PRAXICYRGTINC' },
          { id: '31', value:'PRAXIRXBTMDEC', label:'PRAXIRXBTMDEC' },
          { id: '32', value:'PRAXIRXBTMINC', label:'PRAXIRXBTMINC' },
          { id: '33', value:'PRAXIRXTOPDEC', label:'PRAXIRXTOPDEC' },
          { id: '34', value:'PRAXIRXTOPINC', label:'PRAXIRXTOPINC' }
        ],
        actionTypeColumnList: [
          { value:'SAVE', label:'SAVE' },
          { value:'NOTSAVE', label:'NOTSAVE' }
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
        validRules: {
          REG_NAME: [
            { required: true, message: this.$t("tb_validator_wmc_rule_regName") }
          ],
          REG_DETAIL: [
            { required: true, message: this.$t("tb_validator_wmc_rule_regExp") },
            { validator: regExpValid }
          ],
          REG_TYPE: [
            { required: true, message: this.$t("tb_validator_wmc_rule_regType") }
          ],
          ACTION_TYPE: [
            { required: true, message: this.$t("tb_validator_wmc_rule_actionType") }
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
        },
        importConfig: {
          remote: true,
          message: true,
          types: ['xlsx','xls'],
          modes: ['insert'],
          importMethod: this.importEvent,          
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
      
      //表格初始化赋值-查询规则列表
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
    regNameColumnChange({row}){
      let linkIdArr = []
      row.REG_TYPE = ''
      this.regNameColumnList.filter(v=>v.value == row.REG_NAME)
                            .map(v=>{
                              linkIdArr = linkIdArr.concat(v.linkId)
                            })      
      this.regTypeColumnList = this.regTypeList.filter(v=>linkIdArr.includes(v.id))
    },
    getTable(currentPage,pageSize) { 
      let groupId = this.searchForm.GROUP_ID??''
      let version = this.searchForm.VERSION??''
      let custId = this.searchForm.CUST_ID??''
      let regSearch = this.searchForm.REG_NAME??'' 
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getRuleList(custId, groupId, 
        version, regSearch, currentPage, pageSize).then((res) => {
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
      await this.$refs.xTable.setActiveCell(newRow, 'REG_NAME')
    },
    async updateRowEvent(row){
      const errMap = await this.$refs.xTable.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      }  
      this.$refs.xTable.clearActived().then(()=>{
        this.$api.waferMapConvert.saveOrUpdateRule(row).then((res) => {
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
        if (!row.REGULATION_ID) {
          this.tableData.shift()
        }
        // 还原行数据
        xTable.revertData(row)
      })
    },
    delRowEvent(row){
      this.$api.waferMapConvert.delWmsRule(row.REGULATION_ID)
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
    history(row){
      this.selectRow = row
      this.showModelHistory = true
    },
    bindEvent(){
      const bindList = this.$refs.xTable.getCheckboxRecords()
      if(bindList.length == 0){
        this.$show.openWarning(this.$t('msg_bind_rule_limit'))
        return;
      }
      that.$emit('compCommit', bindList)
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
    },
    importEvent ({ file, options }) {
      const wmcRuleFile = new FormData()
      wmcRuleFile.append('file', file)
      return new Promise((resolve) => {
        this.$api.waferMapConvert.importWmcRule(wmcRuleFile).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(this.$t('import_fail'))
            return;
          }
          this.$show.openSuccess(this.$t('import_success'))          
          this.reload()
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