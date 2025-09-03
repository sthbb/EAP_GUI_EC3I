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
                <vxe-toolbar ref="xToolbar" style="height: auto;" custom>
                    <template v-slot:buttons>
                        <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
                        <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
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
            show-overflow="tooltip"
            align="center"
            height="99%"
            :column-config="{ minWidth: '240px' }"
            :data="tableData"> 
            <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
            <vxe-table-column field="EMAIL_SUBJECT" :title="$t('tb_email_subject')"></vxe-table-column> 
            <vxe-table-column field="EMAIL_BODY" :title="$t('tb_email_body')"></vxe-table-column>
            <vxe-table-column field="SEND_TIME" :title="$t('tb_send_time')" original="false" width="160"></vxe-table-column>
            <vxe-table-column field="SEND_STATUS" :title="$t('tb_send_status')" :edit-render="{name: '$select', options: this.sendStatusList}"></vxe-table-column>            
            <vxe-table-column field="RETRY_COUNT" :title="$t('tb_retry_count')"></vxe-table-column>
            <vxe-table-column field="SEND_COUNT" :title="$t('tb_send_count')"></vxe-table-column>
            <vxe-table-column field="RECEIVED_BY" :title="$t('tb_email_to')" ></vxe-table-column>
            <vxe-table-column field="COPY_BY" :title="$t('tb_email_cc')"></vxe-table-column> 
            <vxe-table-column field="REMARK" :title="$t('tb_remark')"></vxe-table-column>
            <vxe-table-column field="CUST_ID" :title="$t('tb_cust_id')"></vxe-table-column>
            <vxe-table-column field="REG_GROUP" :title="$t('tb_reg_group')"></vxe-table-column>            
            <vxe-table-column field="CREATE_BY" :title="$t('tb_create_user')"></vxe-table-column>          
            <vxe-table-column field="CREATE_TIME" :title="$t('tb_create_time')" original="false" width="160"></vxe-table-column>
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
    name: "wmcEmailHistory",
    props: ["CUST_ID","REG_GROUP"],
    data(){
        return { 
            loading: false,
            wmcGroupIdList: [],
            sendStatusList: [
                {id:'0',value:'0',label:''},
                {id:'1',value:'1',label:'发送成功'},
                {id:'2',value:'2',label:'发送失败'}
            ],
            tableData: [],
            tablePage: {
                currentPage: 1,
                pageSize: this.GLOBAL.pageSize_global,
                totalResult: 0
            },
            searchForm: {
                CUST_ID: '',
                REG_GROUP: '',
                dateRange: [
                    new Date(new Date() - 24*60*60*1000*30*12*2), 
                    new Date(new Date().getTime() + 24*60*60*1000)
                ]
            },
        }
    },
    created() {
        this.$nextTick(() => {
            this.searchForm.CUST_ID = this.CUST_ID || ''
            this.searchForm.REG_GROUP = this.REG_GROUP || ''
        
            //表格初始化赋值-查询邮件发送列表
            this.searchEvent()
        })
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
        getTable(currentPage,pageSize) {  
            let custId = this.searchForm.CUST_ID??''
            let groupId = this.searchForm.REG_GROUP??''
            // let matchedItem = this.wmcGroupIdList.find(item => item.value === groupId)
            // let regGroup = matchedItem ? matchedItem.label : '';
            let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd");
            let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd");
            return new Promise((resolve) => {
                this.$api.waferMapConvert.getEmailSendList( custId, groupId, 
                    startTime, endTime, currentPage, pageSize)
                .then((res) => {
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
    },
};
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