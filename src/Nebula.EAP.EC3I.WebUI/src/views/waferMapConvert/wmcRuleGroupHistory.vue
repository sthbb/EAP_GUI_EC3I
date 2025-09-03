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
                <vxe-select v-model="searchForm.GROUP_ID" style="width:170px;" clearable :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in wmcGroupIdList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
            </template>
          </vxe-form-item>
          <br>
          <vxe-form-item :title="$t('tb_menu_startandendtime')">
            <template v-slot>
                <el-date-picker 
                    v-model="searchForm.dateRange" 
                    size="small" 
                    type="daterange"
                    :range-separator="$t('tg_till')" 
                    :start-placeholde="$t('tb_menu_startdate')"
                    :end-placeholde="$t('tb_menu_enddate')">
                </el-date-picker>
            </template>
          </vxe-form-item>
          <vxe-form-item> 
              <template v-slot>
                <vxe-button icon="fa fa-search" status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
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
          :column-config="{ minWidth: '140px' }"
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
                  <vxe-option v-for="(item, index) in waferIdGenerateStrateColumnList" 
                    :key="index" 
                    :value="item.value" 
                    :label="item.label">
                  </vxe-option>
                </vxe-select>
            </template>
          </vxe-table-column>
          <vxe-table-column field="UPDATE_USER" title="更新人员"></vxe-table-column>
          <vxe-table-column field="UPDATE_TIME" title="更新时间" original="false" width="160"></vxe-table-column>
          <vxe-table-column field="CREATE_USER" title="创建人员"></vxe-table-column>          
          <vxe-table-column field="CREATE_TIME" title="创建时间" original="false" width="160"></vxe-table-column>
          <vxe-table-column field="EVENT_NAME" title="事件名称"></vxe-table-column>
          <vxe-table-column field="EVENT_USER" title="事件人员"></vxe-table-column>          
          <vxe-table-column field="EVENT_TIME" title="事件时间" original="false" width="160"></vxe-table-column>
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
export default {
  name: "wmcGroupHistory",
  props: ["tRowSelected"],
  data(){
    return { 
        loading: false,
        wmcGroupIdList: [],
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
            VERSION: '',
            dateRange: [
                new Date(new Date() - 24*60*60*1000*30*12*2), 
                new Date(new Date().getTime() + 24*60*60*1000)
            ]
        },
    }
  },
  created() {
    this.$nextTick(() => {
        //表单初始化赋值
        this.searchForm.CUST_ID = this.tRowSelected.CUST_ID || ''
        this.searchForm.GROUP_ID = this.tRowSelected.REG_GROUP || ''

        //初始化下拉框数据
        this.initComboGroupId()

        //查询规则组更新履历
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
    getTable(currentPage,pageSize) { 
      let groupId = this.searchForm.GROUP_ID??''
      let version = this.searchForm.VERSION??''
      let custId = this.searchForm.CUST_ID??''
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd");
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd");
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getGroupHistory(groupId, version, custId, 
            startTime, endTime, currentPage, pageSize).then((res) => {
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