<template>
    <el-container>
        <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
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
            :column-config="{ minWidth: '240px' }"
            :data="tableData"> 
            <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
            <vxe-table-column field="REGULATION_ID" :title="$t('tb_wmc_rule_id')" width="165"></vxe-table-column> 
            <vxe-table-column field="REG_NAME" :title="$t('tb_wmc_rule_name')"></vxe-table-column> 
            <vxe-table-column field="REG_DETAIL" :title="$t('tb_wmc_rule_regExp')"></vxe-table-column> 
            <vxe-table-column field="REG_TYPE" :title="$t('tb_wmc_rule_regType')"></vxe-table-column> 
            <vxe-table-column field="REG_DESC" :title="$t('tb_wmc_rule_regDesc')"></vxe-table-column>
            <vxe-table-column field="ACTION_TYPE" :title="$t('tb_wmc_rule_actionType')"></vxe-table-column> 
            <vxe-table-column field="IS_ENABLE" :title="$t('tb_wmc_rule_isEnable')"></vxe-table-column>     
            <vxe-table-column field="OFFSET_OF_ROW" :title="$t('tb_wmc_offset_of_row')"></vxe-table-column>
            <!-- <vxe-table-column field="UPDATE_USER" title="更新人员"></vxe-table-column>
            <vxe-table-column field="UPDATE_TIME" title="更新时间" original="false" width="160"></vxe-table-column>
            <vxe-table-column field="CREATE_USER" title="创建人员"></vxe-table-column>          
            <vxe-table-column field="CREATE_TIME" title="创建时间" original="false" width="160"></vxe-table-column> -->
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
  name: "wmcBindHistory",
  props: ["tRowSelected"],
  data(){
    return { 
        loading: false,
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {
            dateRange: [
                new Date(new Date() - 24*60*60*1000*30*12*2), 
                new Date(new Date().getTime() + 24*60*60*1000)
            ]
        },
    }
  },
  created() {
    this.$nextTick(() => {
        this.searchEvent()
    })
  },
  methods: {
    getTable(currentPage,pageSize) { 
      let groupId = this.tRowSelected['ID']??''
      let groupName = this.tRowSelected['REG_GROUP']??''
      let version = this.tRowSelected['VERSION']??'' 
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd");
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd");
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getWmcBindHistory(groupId, groupName, version, 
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