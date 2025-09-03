<template>
  <div> 
    <vxe-form ref="compForm" :data="searchForm" @submit="compFormSubmit"> 
        <vxe-form-item :span="6" :title="$t('tb_cust_id')" field="CUST_ID">
            <template v-slot>
                <vxe-input v-model="searchForm.CUST_ID" 
                  clearable 
                  :placeholder="$t('tg_placeholder_input')" 
                  :disabled="disabledFlag?'disabled':false">
                </vxe-input>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="8" :title="$t('tb_reg_group')" field="REG_GROUP">
            <template v-slot>
                <vxe-input v-model="searchForm.REG_GROUP" 
                  clearable 
                  :placeholder="$t('tg_placeholder_input')" 
                  :disabled="disabledFlag?'disabled':false">
                </vxe-input>
            </template>
        </vxe-form-item>   
        <vxe-form-item :span="6" :title="$t('version')" field="VERSION">
            <template v-slot>
                <vxe-input v-model="searchForm.VERSION" 
                  clearable
                  :placeholder="$t('tg_placeholder_input')" 
                  :disabled="disabledFlag?'disabled':false">
                </vxe-input>
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="4"> 
          <vxe-toolbar ref="xToolbar" style="height: auto;">
            <template v-slot:buttons>
              <vxe-button icon="fa fa-plus" @click="insertEvent()" :disabled="btnDisableFlag?'disabled':false">{{$t('btn_add')}}</vxe-button>
            </template> 
          </vxe-toolbar> 
        </vxe-form-item>
        <vxe-form-item :span="24">
            <template v-slot>
              <span style="color: red;">{{ $t('tb_wmc_convert_char_settings') }}</span>
              <span>{{ $t('tb_wmc_convert_char_settings_detail') }}</span>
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
        height="300" 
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
    <vxe-pager style="background: #fff"
      :loading="loading" 
      :current-page="tablePage.currentPage" 
      :page-size="tablePage.pageSize" 
      :total="tablePage.totalResult" 
      :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
      @page-change="handlePageChange">
    </vxe-pager>
  </div>
</template>

<script>
export default {
  name: 'wmcBinColor',
  props: ["tRowSelected"],
  data(){ 
    return {
      loading: false,
      disabledFlag: false,
      btnDisableFlag: false,
      ruleIdColumnList: [],
      custIdColumnList: [],
      wmcFormData: {
        BIN_CODE_LIST: []
      }, 
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0
      },
      searchForm: {
        CUST_ID: '',
        REG_GROUP: '',
        VERSION: ''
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
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.xToolbar)

      //初始化下拉框数据
      this.initComboGroupId()

      //表单初始化赋值
      this.$refs.compForm.$children.forEach((formItem) => {
        let fieldName = formItem["field"]
        this.$set(this.searchForm, fieldName, this.tRowSelected[fieldName]) 
      })
      this.disabledFlag = true

      //查询表单数据
      this.searchEvent()
    })
  },
  methods: {
    initComboGroupId(){
      return new Promise((resolve) => {
        this.$api.waferMapConvert.initComboGroupId().then((res) => {
          this.wmcGroupIdList = res.data.map(item =>{
            return {id:item.ENUM_ID+'---'+item.ENUM_VAL,value:item.ENUM_ID,label:item.ENUM_VAL}
          })
          resolve(this.wmcGroupIdList)
        })
      })
    },
    getTable(currentPage,pageSize) { 
      let custId = this.searchForm.CUST_ID??''
      let groupName = this.searchForm.REG_GROUP??''
      let version = this.searchForm.VERSION??''
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getWmcGroup(custId, groupName, version).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          let binCodeArr = JSON.parse(res.data.Dict['BIN_CODE_TRANSFER']??'[]')
          this.tableData = binCodeArr.slice((currentPage-1)*pageSize,currentPage*pageSize)
          this.tablePage.totalResult = binCodeArr.length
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
    async insertEvent(row) {
      let { row: newRow } = await this.$refs.xTable.insertAt({}, row)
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
          this.tablePage.totalResult = this.tablePage.totalResult + 1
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
        this.tablePage.totalResult = this.tablePage.totalResult - 1
      })
    },
    async compFormSubmit(){
      const that = this
      let validateFlag = false
      let binCodeArr = this.$utils.toArray(this.tableData)
      if(binCodeArr.length == 0){
        await that.$XModal.confirm({
          content: that.$t('msg_bincode_add_limit'),
          confirmButtonText: 'Y',
          cancelButtonText: 'N'})
          .then((type) => {//未定义BIN CODE转换规则，是否继续？
            if (type === "confirm") {
              validateFlag = true
            }else{
              validateFlag = false 
            } 
        })     
        that.$emit('compCommit', binCodeArr)
        return validateFlag
      }    

      validateFlag = true
      that.$emit('compCommit', binCodeArr)     
      return validateFlag 
    }
  }
}
</script>

<style>

</style>