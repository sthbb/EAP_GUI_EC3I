<template>
  <el-container>
    <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
            <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
                <template v-slot>
                    <vxe-input v-model="searchForm.CUST_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item>
                <template v-slot>
                    <vxe-button icon="fa fa-search" status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
                    <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
                    <vxe-button icon="fa fa-plus" @click="addEvent">{{$t('btn_add')}}</vxe-button>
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
        <vxe-table-column field="ROULE_ID" :title="$t('tb_wmc_rule_id')"></vxe-table-column> 
        <vxe-table-column field="CUST_ID" :title="$t('tb_cust_id')"></vxe-table-column>
        <vxe-table-column field="IS_DEFAULT" :title="$t('tb_isDefault')"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')"></vxe-table-column>
        <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
            <template #default="{ row }">
                <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="editRowEvent(row)"></vxe-button>
                <vxe-button type="text" icon="fa fa-trash" :title="$t('btn_del')" status="danger" @click="delRowEvent(row)"></vxe-button>                        
                <template v-if="row.IS_DEFAULT == 'Y'">
                    <vxe-button type="text" icon="fa fa-toggle-on" :title="$t('btn_enable')" status="primary" disabled="disabled"></vxe-button>
                </template>
                <template v-else>
                    <vxe-button type="text" icon="fa fa-toggle-on" :title="$t('btn_enable')" status="primary" @click="toggleEvent(row)"></vxe-button>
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
    <vxe-modal class="def-vxe-modal" ref="myModel" v-model="showModelEdit"
        type="confirm"
        :title="$t('mu_wmc_bin')"
        width="1024"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :before-hide-method="beforeHideMethod"
        @confirm="confirmEvent">
        <template v-solt:default>
          <wafer-bin-color ref="binCodeComp" :tRowSelected="selectRow" @compCommit="compCommit"></wafer-bin-color>
        </template>
    </vxe-modal>
  </el-container>
</template>

<script>
import waferBinColorInsert from "@/views/waferMapManagement/WaferBinColorInsert";

export default {
    name: "WaferBinColor",
    components:{
        'wafer-bin-color': waferBinColorInsert
    },
    data(){
        return {
            loading: false, 
            submitLoading: false,
            showModelEdit: false,
            selectRow: null,
            waferMapCodeList: [],
            tableData: [],
            tablePage: {
                currentPage: 1,
                pageSize: this.GLOBAL.pageSize_global,
                totalResult: 0
            },
            searchForm: {
                CUST_ID: '',
                dateRange: [new Date(new Date() - 24*60*60*1000*30), new Date()]
            }
        }
    },
    methods: {
        getTable(currentPage,pageSize) {
            let custId = this.searchForm.CUST_ID??''
            return new Promise((resolve) => {
                this.$api.waferBinCodeSettings.getList(custId, currentPage, pageSize)
                .then((res) => {
                    if(!res.data.IsOk){            
                        this.$show.openWarning(res.data.Msg)
                        return;
                    }
                    this.tableData = res.data.List
                    this.tablePage.totalResult = res.data.RecordsTotal
                })
                resolve()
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
            this.getTable(1,10)
        },
        async reload() {
            //重置查询条件
            this.$refs.searchForm.reset()
            //查询表单
            this.searchEvent()  
        },
        addEvent(){
            this.selectRow = null
            this.showModelEdit = true
        },
        editRowEvent(row){
            this.selectRow = row
            this.showModelEdit = true
        },
        delRowEvent(row){
            this.$XModal.confirm(this.$t('alert_sfm_004'))
                .then(type => {   // '您确定要删除数据吗?'
                    if (type === 'confirm') {
                        this.$api.waferBinCodeSettings.delBinRule(row)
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
        toggleEvent(row){
            this.$api.waferBinCodeSettings.enableBinRule(row)
                .then((res) => {
                    if(!res.data.IsOk){            
                        this.$show.openWarning(res.data.Msg)
                        return;
                    }
                    this.$show.openSuccess(res.data.Msg)
                    this.reload() 
                })
        },
        beforeHideMethod(){
            if (this.preventEvent) {
                return new Error()
            }
        }, 
        async confirmEvent({ type, $modal, $event }){	
            //异步操作前，阻止弹窗关闭
            this.preventEvent = true

            //异步校验提交表单
            const compForm = this.$refs.binCodeComp.$refs['compForm'] 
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
                this.$api.waferBinCodeSettings.saveOrUpdateBinColorBase(this.waferMapCodeList).then(res => {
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
            this.waferMapCodeList = this.$deepCopy(formdata)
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
/deep/ .vxe-modal--wrapper .vxe-modal--content{
    display: flex; 
    justify-content: center;
}
</style>