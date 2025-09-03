<template>
    <el-container>
        <el-header>
            <vxe-form ref="searchForm" 
                :data="searchForm" 
                :rules="{}" 
                @submit="searchEvent" 
                @reset="reload">
                <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE" reset-value="">
                    <eqp-type 
                        v-model="searchForm.EQP_TYPE" 
                        :placeholder="$t('tg_placeholder')"
                        clearable                        
                        @change="eqpTypeChange">
                    </eqp-type>
                </vxe-form-item>
                <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID" reset-value="">
                    <eqp-model 
                        ref="eqpModel" 
                        v-model="searchForm.MODEL_ID" 
                        :placeholder="$t('tg_placeholder')"
                        clearable>
                    </eqp-model>
                </vxe-form-item>
                <vxe-form-item>
                    <template v-slot>
                        <vxe-button type="submit" icon="fa fa-search" status="primary">{{$t('btn_query')}}</vxe-button>
                        <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
                        <vxe-button 
                            icon="fa fa-plus" 
                            :disabled="btnDisableFlag?'disabled':false"
                            @click="insertEvent()"> 
                            {{$t('btn_add')}} 
                        </vxe-button>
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
                :edit-rules="validTableRules" 
                :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
                @edit-actived="editActivedEvent"
                :data="tableData">
                <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>        
                <vxe-table-column field="MODEL_ID" :title="$t('tb_model_id')"></vxe-table-column>
                <vxe-table-column field="DEFECTCODE" :title="$t('tb_defect_code')" 
                    :edit-render="{ enabled: columnEnabled, name: '$input' }">
                </vxe-table-column>
                <vxe-table-column field="DEFECTCODE_DESC" :title="$t('tb_defect_code_desc')" 
                    :edit-render="{ enabled: columnEnabled, name: '$select', options: defectCodeDescList}">
                </vxe-table-column>                
                <vxe-table-column field="DISPLAY_COLOR" :title="$t('tb_display_color')"  :edit-render="{ name: 'default' }">
                    <template v-slot:edit="{ row }">
						<vxe-input class="my-color-picker" 
                            v-model="row.DISPLAY_COLOR">
                            <template v-slot:suffix>
                                <input type="color" v-model="row.DISPLAY_COLOR">
                            </template>
                        </vxe-input>
					</template>
                </vxe-table-column>
                <vxe-table-column field="CURR_PASS" :title="$t('CURR_PASS_Label')" 
                    :edit-render="{ enabled: columnEnabled,name: 'input' }">
                </vxe-table-column>
                <vxe-table-column field="TOTAL_PASS" :title="$t('TOTAL_PASS_Label')" 
                    :edit-render="{ enabled: columnEnabled,name: 'input' }">
                </vxe-table-column>                
                <vxe-table-column field="IS_TOTAL_PASS" :title="$t('IS_TOTAL_PASS_Label')" 
                    :edit-render="{ enabled: columnEnabled, name: '$select', options: isTotalPassList, defaultValue: 'N'}">
                </vxe-table-column>
                <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
                    <template #default="{ row }">
                        <template v-if="$refs.xTable.isActiveByRow(row)">
                            <vxe-button 
                                icon="fa fa-check" 
                                status="success" 
                                :title="$t('btn_save')" 
                                @click="updateRowEvent(row)">
                            </vxe-button>
                            <vxe-button 
                                icon="fa fa-remove" 
                                status="warning" 
                                :title="$t('btn_cancel')" 
                                @click="cancelRowEvent(row)">
                            </vxe-button>
                        </template>
                        <template v-else>
                            <vxe-button 
                                type="text" 
                                icon="fa fa-pencil" 
                                :title="$t('btn_edit')" 
                                @click="$refs.xTable.setActiveRow(row)">
                            </vxe-button>
                            <vxe-button 
                                type="text" 
                                icon="fa fa-trash" 
                                :title="$t('btn_del')" 
                                status="danger" 
                                @click="delRowEvent(row)">
                            </vxe-button>             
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
    </el-container>
</template>
  
<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";

export default {
    name: "stripBinColor",
    components:{
        'eqpType': eqpType,
        'eqpModel': eqpModel
    },
    data(){
        return {
            loading: false,
            columnEnabled: false,
            btnDisableFlag: false,
            selectRow: null,
            defectCodeDescList: [
                { value:'DUMMY', label:'DUMMY' },
                { value:'NODIE', label:'NODIE' },                
                { value:'GOOD', label:'GOOD' },
                { value:'REJECT', label:'REJECT' },
                { value:'X-OUT', label:'X-OUT' },
                { value:'SPECIALGOOD', label:'SPECIALGOOD' },
                { value:'TraceModify', label:'TraceModify' },                
            ],
            isTotalPassList: [
                { value:'N', label:'N' },
                { value:'Y', label:'Y' },
            ],
            tableData: [],
            tablePage: {
                currentPage: 1,
                pageSize: this.GLOBAL.pageSize_global,
                totalResult: 0
            },
            searchForm: {
                EQP_TYPE: '',
                MODEL_ID: ''
            }
        }
    },
    computed:{
        validFormRules(){
            return {
                EQP_TYPE: [
                    { required: true, message: this.$t('tb_validator_eqpType') },
                ],
                MODEL_ID: [
                    { required: true, message: this.$t('tb_validator_model_id') },
                ]
            }
        },
        validTableRules(){
            return {
                MODEL_ID: [
                    { required: true, message: this.$t('tb_validator_model_id') },
                ],
                DEFECTCODE: [
                    { required: true, message: this.$t("tb_validator_defect_code") }
                ],
                DEFECTCODE_DESC: [
                    { required: true, message: this.$t("tb_validator_defect_code_desc") }
                ],
                CURR_PASS: [
                    { required: true, message: this.$t('tb_validator_current_step') },
                ],
                TOTAL_PASS: [
                    { required: true, message: this.$t("tb_validator_total_step") }
                ],
                IS_TOTAL_PASS: [
                    { required: true, message: this.$t("tb_validator_is_total_pass_or_not") }
                ],
                DISPLAY_COLOR: [
                    { required: true, message: this.$t("tb_validator_display_color") }
                ]
            }
        }
    },
    methods: {
        eqpTypeChange() {
            this.searchForm.MODEL_ID = undefined;
            if (this.searchForm.EQP_TYPE) {
                this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE)
            } else {
                this.$refs.eqpModel.eqpModelList = [];
            }
        },
        getTable(currentPage,pageSize) {
            let modelId = this.searchForm.MODEL_ID??''
            return new Promise((resolve) => {
                this.$api.rejectCodeColor.getRejectCodeColorList(
                    modelId, currentPage, pageSize).then((res) => {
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
        editActivedEvent({ row }){ 
            const isInsert = this.$refs.xTable.isInsertByRow(row)
            if(!!isInsert){
                this.columnEnabled = true
                this.$refs.xTable.setActiveCell(row, 'DEFECTCODE') 
            }else{
                this.columnEnabled = false                 
            }
        },
        async insertEvent(row) {
            let modelId = this.searchForm.MODEL_ID??''
            if(!modelId){
                this.$show.openWarning(this.$t("tb_validator_model_id"))
                return;
            } 

            let { row: newRow } = await this.$refs.xTable.insertAt({}, row)
            newRow.MODEL_ID = modelId
            await this.$refs.xTable.setActiveRow(newRow)

            this.btnDisableFlag = true
        },
        async updateRowEvent(row){      
            let xTable = this.$refs.xTable
            const errMap = await xTable.validate(row).catch(errMap => errMap)
            if (errMap) {
                return;
            } 
            this.$api.rejectCodeColor.saveOrUpdateDefectCodeColor(row)
                .then((res) => {
                    this.btnDisableFlag = false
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
            this.btnDisableFlag = false
        },
        delRowEvent(row){
            this.$XModal.confirm(this.$t('alert_sfm_004'))
                .then(type => {   // '您确定要删除数据吗?'
                    if (type === 'confirm') {
                        this.$api.rejectCodeColor.delRejectCodeColor(row)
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
/deep/ .vxe-modal--wrapper .vxe-modal--content{
    display: flex; 
    justify-content: center;
}
/deep/ .vxe-form .vxe-form--item {
    padding: 0.8em;
}

/deep/ .my-color-picker.vxe-input{
  &>.vxe-input--inner{
    padding-right: 40px;
  } 
  &>.vxe-input--suffix {
    input[type=color] {
      position: absolute;
      top: 0;
      right: -3px;
      width: 34px;
      height: 34px;
      border-color: #c8ccd6;
      cursor: pointer;
    }
  }
  
}
</style>