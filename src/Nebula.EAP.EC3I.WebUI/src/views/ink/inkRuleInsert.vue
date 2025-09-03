<template>
<div>
    <vxe-form ref="compForm" 
        style="padding-right: 2em;" 
        title-width="8em"
        title-align="right"  
        :data="searchForm" 
        :rules="validFormRules"
        @submit="compFormSubmit">  
        <vxe-form-item :span="8" :title="$t('tb_wmc_rule_id')" field="RULE_ID" reset-value="">
            <template v-slot>
                <vxe-input v-model="searchForm.RULE_ID" disabled></vxe-input>
            </template>
        </vxe-form-item>     
        <vxe-form-item :span="8" :title="$t('tb_ink_way')" field="INK_WAY" reset-value="">
            <template v-slot>
                <vxe-select v-model="searchForm.INK_WAY" :placeholder="$t('tg_placeholder')">
                  <vxe-option v-for="(item, index) in inkWayList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                  </vxe-option>
              </vxe-select>
            </template>
        </vxe-form-item>      
        <vxe-form-item :span="8" :title="$t('tb_ink_type')" field="INK_TYPE" reset-value="">
            <template v-slot>
                <vxe-select v-model="searchForm.INK_TYPE" :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in inkTypeList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label"
                        :disabled="item.isHidden?'disabled':false">
                    </vxe-option>
                </vxe-select>
            </template>
        </vxe-form-item>        
        <vxe-form-item :span="8" :title="$t('tb_die_continue')" field="INK_DIES" reset-value="0">
            <template v-slot>
                <vxe-input type="integer" v-model="searchForm.INK_DIES" min="0"></vxe-input>
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="8" :title="$t('tb_ink_code')" field="INK_CODE" reset-value="">
            <template v-slot>
                <vxe-input 
                    v-model="searchForm.INK_CODE" 
                    :placeholder="$t('tg_placeholder_input')">
                    <template v-slot:suffix>
                        <vxe-button 
                            type="text" 
                            icon="fa fa-plus" 
                            :title="$t('btn_add')"
                            @click="insertEvent()" 
                            :disabled="btnDisableFlag?'disabled':false">
                        </vxe-button>
                    </template>
                </vxe-input>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="8" :title="$t('tb_ink_turns')" field="INK_TURNS" reset-value="">
            <template v-slot>
                <el-select
                    v-model="searchForm.INK_TURNS"
                    clearable                                        
                    filterable
                    allow-create
                    default-first-option 
                    :multiple="false"
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in inkTurnsList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="12" :title="$t('tb_bin_null')" field="BLANK_DIE_SET" reset-value="">
            <template v-slot>
                <el-select style="width: 100%;"
                    v-model="searchForm.BLANK_DIE_SET"
                    clearable
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in binNullCodeList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="12" :title="$t('tb_bin_mark')" field="MARK_DIE_SET" reset-value="">
            <template v-slot>
                <el-select style="width: 100%;"
                    v-model="searchForm.MARK_DIE_SET"
                    clearable
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in binMarkCodeList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="12" :title="$t('tb_bin_good')" field="GOOD_DIE_SET" reset-value="">
            <template v-slot>
                <el-select style="width: 100%;"
                    v-model="searchForm.GOOD_DIE_SET"
                    clearable
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in binGoodCodeList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="12" :title="$t('tb_bin_fail')" field="FAIL_DIE_SET" reset-value="">
            <template v-slot>
                <el-select style="width: 100%;"
                    v-model="searchForm.FAIL_DIE_SET"
                    clearable
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in binFailCodeList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item>        
        <vxe-form-item :span="24" :title="$t('tb_ink_remark')" field="REMARK" reset-value="">
            <template v-slot>
                <vxe-textarea v-model="searchForm.REMARK"
                    rows="3" 
                    resize="none" 
                    showWordCount
                    maxlength="500" 
                    style="width:100%"
                    :autosize="{ minRows: 2, maxRows: 3 }"
                    :placeholder="$t('frm_item_placeholder_txt')">
                </vxe-textarea>            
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
        height="160" 
        :column-config="{ minWidth: '140px' }"
        :edit-rules="validTableRules" 
        :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
        :data="tableData">
      <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
      <vxe-table-column field="Item1" :title="$t('tb_old_binCode')" :edit-render="{name: 'input'}"></vxe-table-column> 
      <vxe-table-column field="Item2" :title="$t('tb_new_binCode')" :edit-render="{name: 'input'}"></vxe-table-column> 
      <vxe-table-column :title="$t('tb_col_action')" width="120" fixed="right" align="center">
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
</div>
</template>
  
<script>
export default {
    name: "inkRuleInsert",
    props: ["tRowSelected"],
    data(){ 
        return {
            loading: false,
            disabledFlag: false,    
            btnDisableFlag: false,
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
            binGoodCodeList: [
                { value:'1', label:'1' },
            ],
            binFailCodeList: [
                { value:'3', label:'3' },
                { value:'4', label:'4' },
                { value:'5', label:'5' },
                { value:'6', label:'6' },
                { value:'7', label:'7' },
                { value:'8', label:'8' },
            ],
            binNullCodeList: [
                { value:'0', label:'0' },
            ],
            binMarkCodeList: [
                { value:'2', label:'2' },
            ],
            tableData: [],
            searchForm: {     
                RULE_ID: '',   
                INK_WAY: '',
                INK_TYPE: '',
                INK_TURNS: '',
                INK_DIES: '0',
                INK_CODE: '',
                INK_BIN_LIST: '',
                BLANK_DIE_SET: '',
                GOOD_DIE_SET: '',
                MARK_DIE_SET: '',
                FAIL_DIE_SET: '',
                REMARK: ''
            },
            validFormRules: {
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
                ],
                BIN_NULL_CODE: [
                    { required: true, message: this.$t("tb_validator_nullBin") }
                ],
                BIN_MARK_CODE: [
                    { required: true, message: this.$t("tb_validator_markBin") }
                ],
                BIN_GOOD_CODE: [
                    { required: true, message: this.$t("tb_validator_goodBin") }
                ],
                BIN_FAIL_CODE: [
                    { required: true, message: this.$t("tb_validator_failBin") }
                ]
            },
            validTableRules: {
                Item1: [
                    { required: true, message: this.$t("tb_validator_bincode_item") }
                ],
                Item2: [
                    { required: true, message: this.$t("tb_validator_bincode_item") }
                ]
            }
        }
    },
    created() {
        this.$nextTick(() => { 
            //表单初始化赋值
            this.$refs.compForm.$children.forEach((formItem) => {
                let fieldName = formItem["field"] 
                if(!fieldName) return;
                if(fieldName.endsWith('_SET')){
                    this.$set(this.searchForm,fieldName,this.tRowSelected[fieldName]?.split(',')||[]) 
                }else{
                    this.$set(this.searchForm,fieldName,this.tRowSelected[fieldName])
                }
            }) 
            this.tableData = JSON.parse(this.tRowSelected['INK_BIN_LIST']||{})||[]
            this.disabledFlag = true
        })
    },
    watch: {
        "searchForm.INK_WAY": {
            handler(newValue, oldValue) {
                let linkIdArr = []
                this.inkWayList.filter(v=>v.value == newValue)
                        .map(v=>{
                            linkIdArr = linkIdArr.concat(v.linkId)
                        })      
                this.inkTypeList.map(v=>{
                        if(linkIdArr.includes(v.id)){
                            v['isHidden'] = false
                        }else{
                            v['isHidden'] = true
                        }                        
                    })           
            }
        },
    },
    methods: {
        async insertEvent(row) {
            let inkCode = this.searchForm.INK_CODE??''            
            let { row: newRow } = await this.$refs.xTable.insertAt({}, row)
            if(!!inkCode){
                newRow['Item2'] = inkCode
            }
            await this.$refs.xTable.setActiveCell(newRow, 'Item1') 
            this.btnDisableFlag = true
        },
        async updateRowEvent(row){      
            let xTable = this.$refs.xTable
            const errMap = await xTable.validate(row).catch(errMap => errMap)
            if (errMap) {
                return;
            } 
            //根据 row 获取相对于 data 中的索引
            let rowIndex = xTable.getRowIndex(row) 
            xTable.clearActived().then(() => {
                if (xTable.isInsertByRow(row)) {
                    //向数组的开头添加一个或更多元素，并返回新的长度
                    this.tableData.unshift(row)
                } else {
                    this.tableData[rowIndex] = row
                }
            }) 
            this.btnDisableFlag = false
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
            const xTable = this.$refs.xTable
            let rowIndex = xTable.getRowIndex(row)  
            xTable.clearActived().then(() => {
                xTable.remove(row)        
                this.tableData.splice(rowIndex,1)
            })
        },
        async compFormSubmit(){
            const that = this
            let validateFlag = false
            const errMap = await that.$refs.compForm.validate().catch(errMap => errMap)
            if (errMap) {
                validateFlag = false
                that.$show.openFailed(that.$t('msg_verification_failed'))
            } else {  
                validateFlag = true  

                //表格数据去重
                that.searchForm.INK_BIN_LIST = Array.from(
                        new Set(this.tableData.map(row => JSON.stringify(row)))
                    )
                    .map(item => JSON.parse(item))
     
                //集合转字符串
                that.searchForm.BLANK_DIE_SET = that.searchForm.BLANK_DIE_SET.join(',')
                that.searchForm.GOOD_DIE_SET = that.searchForm.GOOD_DIE_SET.join(',')
                that.searchForm.MARK_DIE_SET = that.searchForm.MARK_DIE_SET.join(',')
                that.searchForm.FAIL_DIE_SET = that.searchForm.FAIL_DIE_SET.join(',')
                that.searchForm.INK_BIN_LIST = JSON.stringify(that.searchForm.INK_BIN_LIST||[])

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