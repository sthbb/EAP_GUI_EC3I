<template>
    <el-container>
      <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
          <vxe-form-item :title="$t('tb_wmc_rule_id')" field="REGULATION_ID" reset-value="">
            <template v-slot>
              <vxe-input style="width:180px;" v-model="searchForm.REGULATION_ID" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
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
          <vxe-table-column field="REGULATION_ID" :title="$t('tb_wmc_rule_id')" width="165"></vxe-table-column>
          <vxe-table-column field="REG_NAME" :title="$t('tb_wmc_rule_name')" :edit-render="{name: '$select', options: regNameColumnList, events: {change: regNameColumnChange}}"></vxe-table-column> 
          <vxe-table-column field="REG_DETAIL" :title="$t('tb_wmc_rule_regExp')" :edit-render="{name: 'input'}"></vxe-table-column> 
          <vxe-table-column field="REG_TYPE" :title="$t('tb_wmc_rule_regType')" :edit-render="{name: '$select', options: regTypeColumnList}"></vxe-table-column> 
          <vxe-table-column field="REG_DESC" :title="$t('tb_wmc_rule_regDesc')" :edit-render="{name: 'input'}"></vxe-table-column>
          <vxe-table-column field="ACTION_TYPE" :title="$t('tb_wmc_rule_actionType')" :edit-render="{name: '$select', options: actionTypeColumnList, defaultValue: 'SAVE'}"></vxe-table-column> 
          <vxe-table-column field="IS_ENABLE" :title="$t('tb_wmc_rule_isEnable')" :edit-render="{name: '$select', options: isEnableColumnList, defaultValue: 'N'}"></vxe-table-column> 
          <vxe-table-column field="OFFSET_OF_ROW" :title="$t('tb_wmc_offset_of_row')" :editRender="{ name: 'default' }">
            <template v-slot:edit="{ row }">
              <vxe-input v-model="row.OFFSET_OF_ROW" type="number"></vxe-input>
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
  name: "wmcRuleHistory",
  props: ["tRowSelected"],
  data(){
    return {
        loading: false,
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
            REGULATION_ID: '',
            dateRange: [
                new Date(new Date() - 24*60*60*1000*30*12*2), 
                new Date(new Date().getTime() + 24*60*60*1000)
            ]
        },
    }
  },
  created() {
    this.$nextTick(() => {
        this.searchForm.REGULATION_ID = this.tRowSelected.REGULATION_ID || ''
      
        //表格初始化赋值-查询规则列表
        this.searchEvent()
    })
  },
  methods: {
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
      let ruleId = this.searchForm.REGULATION_ID??''
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd");
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd");
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getRuleHistory(
          ruleId, startTime, endTime, currentPage, pageSize).then((res) => {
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
    searchEvent(){
      // 清除所有状态
      this.$refs.xTable.clearAll()
      // 获取新数据
      this.tablePage.currentPage = 1
      this.getTable(1,this.tablePage.pageSize)
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      this.getTable(currentPage,pageSize)
    },
    async reload() { 
      //重置查询条件
      this.$refs.searchForm.reset()
      //查询表单
      this.searchEvent()  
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