<template>
<!--AUTO参数管理-->
  <div>
    <vxe-form ref="searchForm" :data="searchForm" @submit="searchEvent" @reset="resetEvent">
      <vxe-form-item span="4" :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
        <template v-slot>
          <vxe-select v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')">
            <vxe-option v-for="(item, index) in eqpTypeList" :key="index" :value="item.value" :label="item.label"></vxe-option>
          </vxe-select>
        </template>
      </vxe-form-item>
      <vxe-form-item span="4" :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
        <template v-slot>
          <vxe-select v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')">
            <vxe-option v-for="(item, index) in eqpModelList" :key="index" :value="item.value" :label="item.label"></vxe-option>
          </vxe-select>
        </template>
      </vxe-form-item>
      <vxe-form-item style="float:left;">
        <template v-slot>
          <vxe-button type="submit" status="primary" icon="fa fa-search">{{$t('a_Query')}}</vxe-button>
          <vxe-button type="reset" status="info" icon="fa fa-repeat">{{$t('btn_reset')}}</vxe-button>
        </template>
      </vxe-form-item>
    </vxe-form>

    <vxe-toolbar ref="xToolbar" :refresh="{query: reload}" custom>
      <template v-slot:buttons>
        <vxe-button @click="insertEvent" status="success" icon="fa fa-plus">{{$t('a_add')}}</vxe-button>
      </template>
    </vxe-toolbar>

    <el-row>
      <el-col :span="20">
        <el-row>
          <vxe-table class="def-vxe-table"
              border
              resizable
              keep-source
              ref="xTable"
              :edit-rules="validRules"
              :edit-config="{trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
              :data="tableData"
              @cell-dblclick="rowSelectEvent">
            <vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')"></vxe-table-column>
            <vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA_ID" :title="$t('tb_menu_paraid')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA_TYPE" :title="$t('tb_enum_id')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA_MODE" :title="$t('tb_menu_paramode')" :edit-render="{name: '$select', options: paramModeSel}"></vxe-table-column>
            <vxe-table-column field="PARA1" title="UV(Y/N)" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA2" title="GaAs(Y/N)" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA3" title="芯片短边(≤2)" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA4" title="厚度" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA5" title="面积" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA6" title="胶型号" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA7" title="芯片位置" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA8" title="点胶头" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="LOWER_LIMIT" :title="$t('tb_menu_lowerlimit')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="UPPER_LIMIT" :title="$t('tb_menu_upperlimit')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="EVENT_TIME" title="维护时间" :edit-render="{name: '$input', props: {type: 'date'}}"></vxe-table-column>
            <vxe-table-column field="PARA_DESC" :title="$t('tb_menu_paradesc')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA_UNITS" :title="$t('tb_menu_parameterunit')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PRIORITY" :title="$t('tb_menu_priority')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA_ATTR" title="参数属性" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="UNIT_PROPORTION" title="倍率(除法)" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PARA_GROUP" :title="$t('tb_menu_parametergroup')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PROD_ID" :title="$t('tb_menu_prodid')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PROC_PKG_ID" title="包装编码" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="CUST_ID" title="客户编码" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column :title="$t('a_action')" width="200" show-overflow>
              <template slot-scope="scope">
                <template v-if="$refs.xTable.isActiveByRow(scope.row)">
                  <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(scope.row)"></vxe-button>
                  <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="btnCancel(scope.row)"></vxe-button>
                </template>
                <template v-else>
                  <vxe-button type="text" icon="fa fa-pencil" @click="btnEdit(scope.row)"></vxe-button>
                </template>
                <vxe-button type="text" status="danger" icon="fa fa-trash" @click="btnDelete(scope.row)"></vxe-button>
              </template>
            </vxe-table-column>
          </vxe-table>
        </el-row>
        <el-row>
          <vxe-pager
              :loading="loading"
              :current-page="tablePage1.currentPage"
              :page-size="tablePage1.pageSize"
              :total="tablePage1.totalResult"
              :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
              @page-change="handlePageChange1">
          </vxe-pager>
        </el-row>
      </el-col>
      <el-col :span="4">
        <vxe-grid class="def-vxe-table"
            ref="xTable2"
            :data="tableData2">
          <vxe-table-column field="PARA_TYPE" :title="$t('tb_enum_id')" :edit-render="{name: 'input'}"></vxe-table-column>
        </vxe-grid>
        <vxe-pager
            :loading="loading"
            :current-page="tablePage2.currentPage"
            :page-size="tablePage2.pageSize"
            :total="tablePage2.totalResult"
            :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
            @page-change="handlePageChange2">
        </vxe-pager>
      </el-col>
    </el-row>
  </div>
</template>

<script>
export default {
  name: "autoParam",
  data() {
    return {
      loading: false,
      submitLoading: false,
      selectRow: null,
      eqpTypeList: [],
      eqpModelList: [],
      paramModeSel:[
        {id:'Exact',value:'Exact',label:'Exact'},
        {id:'Range',value:'Range',label:'Range'},
        {id:'None',value:'None',label:'None'}
      ],
      tableData: [],
      tableData2: [],
      tablePage1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0
      },
      tablePage2: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0
      },
      searchForm: {
        MODEL_ID: '',
        EQP_TYPE: ''
      },
      validRules: {
        MODEL_ID: [
          { required: true, message: '类型编号是主键，不能为空！' }
        ],
        PARA_ID: [
          { required: true, message: '参数编号是主键，不能为空！' }
        ]
      }
    }
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable
      // 自定义表头列宽
      let cols=xTable.getColumns().forEach((item) =>{
        let itemTemp=item
        itemTemp['minWidth']=this.$flexColumnWidth(itemTemp['title'])
        return itemTemp;
      })
      xTable.refreshColumn(cols);

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar)
    })
    this.initComboEqpType();
  },
  watch:{
    "searchForm.EQP_TYPE":{
      handler(newVal,oldVal){
        this.initComboEqpModel({value: newVal, $event: MouseEvent})
      }
    }
  },
  methods: {
    initComboEqpType(){
      return new Promise(resolve => {
        this.$api.eqpManagement.getAllEqpType().then(res => {
          let newList = [];
          this.$utils.toArray(res.data).forEach(item =>{
            newList.push({id:item.ENUM_VAL,value:item.ENUM_VAL,label:item.ENUM_VAL});
          });
          this.eqpTypeList = newList;
          if(newList && newList.length>0){
            this.$set(this.searchForm, 'EQP_TYPE', newList[0]["value"])
          }
          resolve(this.eqpTypeList);
        });
      })
    },
    initComboEqpModel(elem){
      let eqpType=elem.value
      return new Promise(resolve => {
        this.$api.eqpManagement.getAllEqpModel(eqpType).then(res => {
          let newList = [];
          this.$utils.toArray(res.data).forEach(item =>{
            newList.push({id:item.MODEL_ID,value:item.MODEL_ID,label:item.MODEL_ID});
          });
          this.eqpModelList = newList;
          if(newList && newList.length>0){
            this.$set(this.searchForm, 'MODEL_ID', newList[0]["value"])
          }else {
            this.$set(this.searchForm, 'MODEL_ID', '')
          }
          resolve(this.eqpModelList);
        });
      })
    },
    getTable() {
      let eqpType=this.$refs.searchForm.data.EQP_TYPE?this.$refs.searchForm.data.EQP_TYPE:''
      let modelId=this.$refs.searchForm.data.MODEL_ID?this.$refs.searchForm.data.MODEL_ID:''
      if (!eqpType){
        this.$XModal.message({ message: this.$t('tb_menu_cn_eqptype'), status: 'warning' })
        return;
      }
      if (!modelId) {
        this.$XModal.message({ message: this.$t('tb_menu_cn_modelid'), status: 'warning' })
        return;
      }

      let currentPage = this.tablePage1.currentPage
      let pageSize = this.tablePage1.pageSize
      let pageStart = (currentPage-1)*pageSize
      let pageEnd = pageStart+pageSize

      return new Promise(resolve => {
        let newList = [];
        this.$api.eqpManagement.getAutoRecipeParamList(eqpType,modelId).then(res => {
          if(res.status=='200' && res.statusText=='OK'){
            if (res.data&&res.data.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (res.data.length == 0) {
              this.$show.not_find_data();
            }
            this.$utils.toArray(res.data).forEach((item,index) =>{
              if(pageStart <= index && index < pageEnd){
                newList.push(item);
              }
            });
          }
          this.tableData = this.$utils.toArray(newList)
          this.tablePage1.totalResult = this.$utils.toArray(res.data).length
          this.loading = false
          resolve()
        })
      })
    },
    bindRecipeParamGroup(modelId,paramType){
      let currentPage = this.tablePage2.currentPage
      let pageSize = this.tablePage2.pageSize
      let pageStart = (currentPage-1)*pageSize
      let pageEnd = pageStart+pageSize

      return new Promise(resolve => {
        let newList = []
        this.$api.eqpManagement.getRecipeParamGroupList(modelId,'')
            .then(res => {
              this.$utils.toArray(res.data).forEach((item,index) =>{
                if(pageStart <= index && index < pageEnd){
                  newList.push(item);
                }
              });
              this.tableData2 = this.$utils.toArray(newList)
              this.tablePage2.totalResult = this.$utils.toArray(res.data).length
              this.loading = false
              resolve()
            })
      })
    },
    handlePageChange1 ({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage
      this.tablePage1.pageSize = pageSize
      this.getTable()
    },
    handlePageChange2 ({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage
      this.tablePage2.pageSize = pageSize
      this.bindRecipeParamGroup('','')
    },
    async btnSave(row){
      const errMap = await this.$refs.xTable.validate(row).catch(errMap => errMap)
      if (errMap) {
        return;
      }

      let cellValue=row['PARA_MODE']
      if (['Range'].includes(cellValue)){
        if (!row['UPPER_LIMIT']){
          this.$XModal.message({ message: '参数上限不能为空', status: 'warning' })
          return;
        }
        if (!row['LOWER_LIMIT']){
          this.$XModal.message({ message: '参数下限不能为空', status: 'warning' })
          return;
        }
        if (row['UPPER_LIMIT'] < row['LOWER_LIMIT']){
          this.$XModal.message({ message: '参数上限不能小于参数下限', status: 'warning' })
          return;
        }
      }

      this.$XModal.message({ message: '新增修改功能未开启！', status: 'warning' })
      return;
      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement.saveOrUpdateAutoParam(row)
            .then(() => {
              this.reload()
              this.$show.saveSuccess();
            })
            .catch((e) => {
              this.$show.savefailed();
              console.error(this.$t('a_save_failed'), e)
            })
      })
    },
    btnEdit(row) {
      this.$refs.xTable.setActiveRow(row)
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row)
      })
    },
    btnDelete(row){
      this.$XModal.confirm(this.$t('tb_menu_sd_record')).then(type => {
        if (type === 'confirm') {
          let modelId=row['MODEL_ID']?row['MODEL_ID']:''
          let paramId=row['PARA_ID']?row['PARA_ID']:''
          if(!modelId || !paramId){
            this.$refs.xTable.remove(row)
            return;
          }
          this.$api.eqpManagement.deleteAutoParam(modelId,paramId)
              .then(res => {
                if(res.status=='200' && res.statusText=='OK'){
                  this.$refs.xTable.remove(row)
                  this.$show.execSuccess();
                }
              })
              .catch((e) => {
                this.$show.execfailed();
                console.error(this.$t('tb_menu_deletefaild'), e)
              })
        }
      })
    },
    searchEvent(){
      let eqpType=this.$refs.searchForm.data.EQP_TYPE?this.$refs.searchForm.data.EQP_TYPE:''
      if (!eqpType)
      {
        this.$XModal.message({ message: this.$t('tb_menu_cho_eqptype'), status: 'warning' })
        return;
      }

      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent(){
      this.$set(this.searchForm, 'EQP_TYPE', '')
    },
    insertEvent() {
      let modelId=this.$refs.searchForm.data.MODEL_ID?this.$refs.searchForm.data.MODEL_ID:''

      const xTable = this.$refs.xTable
      xTable.createRow({
        isNew: true,
        MODEL_ID: modelId,
        PARA_MODE: 'Exact'
      }).then(newRow => {
        // 插入到第一行
        this.tableData.unshift(newRow)
        xTable.syncData().then(() => xTable.setActiveRow(newRow))
      })
    },
    rowSelectEvent({ row, rowIndex, $rowIndex, column, columnIndex, $columnIndex, $event }){
      let modelId=row['MODEL_ID']?row['MODEL_ID']:''
      let paramType=row['PARA_TYPE']?row['PARA_TYPE']:''
      if(!modelId || !paramType){
        // 清除所有状态
        this.$refs.xTable2.clearAll();
        return;
      }
      this.bindRecipeParamGroup(modelId,paramType)
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    }
  }
}
</script>

<style scoped>
.vxe-form{background-color:transparent;}
</style>