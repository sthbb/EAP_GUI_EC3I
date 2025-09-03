<template>
  <el-container class="content">
    <!-- 配方审核履历 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form ref="searchForm" :data="searchForm" class="bgTransparent" style="padding-left:5px;">
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <template v-slot>
              <vxe-select v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in eqpTypeList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
            <template v-slot>
              <vxe-select v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in eqpModelList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
            <template v-slot>
              <vxe-select v-model="searchForm.EQP_ID" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in eqpList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipe_download_recipeIds')" field="RECIPE_ID">
            <template v-slot>
              <vxe-input v-model="searchForm.RECIPE_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item><br>
          <vxe-form-item :title="$t('frm_item_recipeVer')" field="RECIPE_VER" style="width:260px;">
            <template v-slot>
              <vxe-input v-model="searchForm.RECIPE_VER" :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_menu_operationtype')" field="EVENT_NAME" >
            <template v-slot>
              <vxe-select v-model="searchForm.EVENT_NAME" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in operationTypeList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_strip_modifyRecords_dateRange')">
              <el-date-picker
                v-model="searchForm.DateRange"
                type="daterange"
                :range-separator="$t('tg_till')"
                :start-placeholder="$t('tb_menu_startdate')"
                :end-placeholder="$t('tb_menu_enddate')">
              </el-date-picker>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar  ref="xToolbar" custom style="position:absolute;bottom: 0;right: 10px;">
          <template v-slot:tools>
              <vxe-button @click="searchEvent" icon="fa fa-search">{{$t('a_Query')}}</vxe-button>
              <vxe-button icon="fa fa-sign-out"  style="margin-left: 10px;" @click="exportData">{{$t('tb_menu_dataexport')}}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>      
    </el-row>
    </el-header>
    
    <el-main>
      <vxe-table class="def-vxe-table"
        border
        resizable
        keep-source
        align="center"
        highlight-current-row
        highlight-hover-row
        :auto-resize="true"
        ref="xTable"
        :height="tableHeight"
        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
        :column-config="{minWidth:'80px'}"
        :data="tableData">
      <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center" fixed="left"></vxe-table-column>
      <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" min-width="300" align="left"></vxe-table-column>
      <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipeVer')" align="center"></vxe-table-column>
      <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipeState')" align="center"></vxe-table-column>
      <vxe-table-column field="EQP_TYPE" :title="$t('tb_eqplv_eqptype')"></vxe-table-column>
      <vxe-table-column field="MODEL_ID" :title="$t('tb_type_id')" min-width="180"></vxe-table-column>
      <vxe-table-column field="EQP_ID" :title="$t('frm_item_eqpId')"></vxe-table-column>
      <vxe-table-column field="PROD_ID" :title="$t('tb_menu_prodid')"></vxe-table-column>
      <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')" align="center"></vxe-table-column>
      <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('tb_menu_uploadeqpid')" width="130"></vxe-table-column>
      <vxe-table-column field="UPDATE_USER" :title="$t('tb_menu_updateuser')"></vxe-table-column>
      <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" width="180" align="center"></vxe-table-column>
    </vxe-table>
    </el-main>
    
    <el-footer>
      <vxe-pager
        :loading="loading"
        :current-page="tablePage1.currentPage"
        :page-size="tablePage1.pageSize"
        :total="tablePage1.totalResult"
        :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
        style="background: #fff"
        @page-change="handlePageChange1">
    </vxe-pager>
    </el-footer>
    
  </el-container>
</template>

<script>
export default {
  name: "recipeApproveHistory",
  data(){
    return {
      tableHeight: "100%",
      loading: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      operationTypeList: [
        {id:'ApproveRecipe',value:'ApproveRecipe',label:this.$t('btn_approve')},
        {id:'ByOffRecipe',value:'ByOffRecipe',label:'ByOff'}
      ],
      tableData: [],
      selectRow: null,
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0
      },
      searchForm: {
        MODEL_ID: this.GLOBAL.recipeApproveHistory_eqpModel,
        EQP_TYPE: this.GLOBAL.recipeApproveHistory_eqpType ,
        EQP_ID: this.GLOBAL.recipeApproveHistory_eqpId,
        RECIPE_ID: '',
        RECIPE_VER: '',
        EVENT_NAME: '',
        DateRange: [new Date().setDate(new Date().getDate() - 365),new Date()]
      }
    }
  },  
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable
      // 自定义表头列宽
      // let cols=xTable.getColumns().forEach((item) =>{
      //   let itemTemp=item
      //   itemTemp['minWidth']=this.$flexColumnWidth(itemTemp['title'])
      //   return itemTemp;
      // })
      // xTable.refreshColumn(cols);

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar)
    })
    this.initComboEqpType()
    this.initComboOperationType()
  },
  watch:{
    "searchForm.EQP_TYPE":{
      handler(newVal,oldVal){
        this.initComboEqpModel({value: newVal, $event: MouseEvent})
      }
    },
    "searchForm.MODEL_ID":{
      handler(newVal,oldVal){
        this.initModelWithRelated({value: newVal, $event: MouseEvent})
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
    initComboEqpId(modelId){
      let eqpType=this.searchForm.EQP_TYPE?this.searchForm.EQP_TYPE:''
      return new Promise(resolve => {
        this.$api.eqpManagement.getAllEqpInfo(eqpType,modelId).then(res => {
          let newList = [];
          newList.push({id:'ALL',value:'ALL',label:'ALL'})
          if(res.status=='200' && res.statusText=='OK'){
            this.$utils.toArray(res.data).forEach((item,index) =>{
              newList.push({id:item.EQP_ID,value:item.EQP_ID,label:item.EQP_ID});
            });
          }
          this.eqpList = this.$utils.toArray(newList)
          if(newList && newList.length>0){
            this.$set(this.searchForm, 'EQP_ID', newList[0]["value"])
          }else {
            this.$set(this.searchForm, 'EQP_ID', '')
          }
          resolve(this.eqpList)
        })
      })
    },
    initComboOperationType(){
      this.$set(this.searchForm, 'EVENT_NAME', this.operationTypeList[0]["value"])
    },
    initModelWithRelated(elem){
      let modelId=elem.value
      this.initComboEqpId(modelId)
    },
    getTable() {
      let eqpType=this.searchForm.EQP_TYPE??''
      let eqpId=this.searchForm.EQP_ID??''
      let modelId=this.searchForm.MODEL_ID??''
      let recipeId=this.searchForm.RECIPE_ID??''
      let recipeVer=this.searchForm.RECIPE_VER??''
      let eventName=this.searchForm.EVENT_NAME??''
      let eventTimeStart=this.searchForm.DateRange[0]??''
      let eventTimeEnd=this.searchForm.DateRange[1]??''
      if(!eqpType){
        this.$XModal.message({ message: this.$t('alert_recipe_download_001'), status: 'warning' })
        return;
      }
      if(!modelId){
        this.$XModal.message({ message: this.$t('alert_recipe_download_002'), status: 'warning' })
        return;
      }
      if(!eventTimeStart){
        this.$XModal.message({ message: this.$t('tb_menu_cho_starttime'), status: 'warning' })
        return;
      }
      if(!eventTimeEnd){
        this.$XModal.message({ message: this.$t('tn_menu_cho_endtime'), status: 'warning' })
        return;
      }
      if(eventTimeStart > eventTimeEnd){
        this.$XModal.message({ message: this.$t('tb_menu_cho_correcttime'), status: 'warning' })
        return;
      }
      let currentPage = this.tablePage1.currentPage
      let pageSize = this.tablePage1.pageSize
      let pageStart = (currentPage-1)*pageSize
      let pageEnd = pageStart+pageSize

      return new Promise(resolve => {
        let newList = []
        this.$api.eqpManagement.getRecipeHistList(modelId,eqpId,recipeId,recipeVer,null,eventName,
            this.$utils.toDateString(eventTimeStart),this.$utils.toDateString(eventTimeEnd),currentPage,pageSize).then(res => {
          this.$utils.toArray(res.data).forEach((item,index) =>{
              newList.push(item);
          });
          this.tableData = this.$utils.toArray(newList)
          this.tablePage1.totalResult= newList[0]?.TOTAL;
          this.loading = false
          if(res.status == 200){
            if (res.data&&res.data.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (res.data.length == 0) {
              this.$show.not_find_data();
            }
          }
          resolve()
        })
      })
    },
    handlePageChange1 ({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage
      this.tablePage1.pageSize = pageSize
      this.getTable()
    },
    searchEvent(){
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent(){
      this.$set(this.searchForm, 'MODEL_ID', '')
      this.$set(this.searchForm, 'EQP_TYPE', '')
      this.$set(this.searchForm, 'EQP_ID', '')
      this.$set(this.searchForm, 'RECIPE_ID', '')
      this.$set(this.searchForm, 'RECIPE_VER', '')
      this.$set(this.searchForm, 'EVENT_NAME', '')
      this.$set(this.searchForm, DateRange[0], new Date().setDate(new Date().getDate() - 365))
      this.$set(this.searchForm, DateRange[1], new Date())
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    exportData(){
      let eqpType=this.searchForm.EQP_TYPE??''
      let eqpId=this.searchForm.EQP_ID??''
      let modelId=this.searchForm.MODEL_ID??''
      let recipeId=this.searchForm.RECIPE_ID??''
      let recipeVer=this.searchForm.RECIPE_VER??''
      let eventName=this.searchForm.EVENT_NAME??''
      let eventTimeStart=this.searchForm.DateRange[0]??''
      let eventTimeEnd=this.searchForm.DateRange[1]??''
      if(!eqpType){
        this.$XModal.message({ message: this.$t('alert_recipe_download_001'), status: 'warning' })
        return;
      }
      if(!modelId){
        this.$XModal.message({ message: this.$t('alert_recipe_download_002'), status: 'warning' })
        return;
      }
      if(!eventTimeStart){
        this.$XModal.message({ message: this.$t('tb_menu_cho_starttime'), status: 'warning' })
        return;
      }
      if(!eventTimeEnd){
        this.$XModal.message({ message: this.$t('tn_menu_cho_endtime'), status: 'warning' })
        return;
      }
      if(eventTimeStart > eventTimeEnd){
        this.$XModal.message({ message: this.$t('tb_menu_cho_correcttime'), status: 'warning' })
        return;
      }
      return new Promise(resolve => {
        this.$api.eqpManagement.getRecipeHistListExportData(modelId,eqpId,recipeId,recipeVer,null,eventName,
            this.$utils.toDateString(eventTimeStart),this.$utils.toDateString(eventTimeEnd)).then(res => {
              this.$refs.xTable.exportData({
                type:'csv',
                data:res.data
              })

          this.loading = false
          resolve()
        })
      })
    }
  }
}
</script>
<style lang="scss" scoped>
.el-main, .el-header, .el-footer {
 padding: 0;
}

.content {
  height: 100%;
}
</style>