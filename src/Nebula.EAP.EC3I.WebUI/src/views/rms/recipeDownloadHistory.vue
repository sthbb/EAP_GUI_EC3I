<template>
<!-- 配方下载履历 -->
  <el-container class="content">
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
          </vxe-form-item>
          <br>
          <vxe-form-item :title="$t('frm_item_recipeVer')" field="RECIPE_VER" style="width:260px;" >
            <template v-slot>
              <vxe-input v-model="searchForm.RECIPE_VER" :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipeState')" field="RECIPE_STATE" >
            <template v-slot>
              <vxe-select v-model="searchForm.RECIPE_STATE" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in recipeStateList" :key="index" :value="item.value" :label="item.label"></vxe-option>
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
        :auto-resize="true"
        :height="tableHeight"
        highlight-current-row
        highlight-hover-row
        ref="xTable"
        :column-config="{minWidth:'80px'}"
        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
        :data="tableData">
      <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center" fixed="left"></vxe-table-column>
      <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" min-width="300" align="left"></vxe-table-column>
      <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipeVer')" align="center" width="80"></vxe-table-column>
      <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipeState')" align="center" width="80"></vxe-table-column>
      <vxe-table-column field="EQP_TYPE" :title="$t('tb_eqplv_eqptype')" ></vxe-table-column>
      <vxe-table-column field="MODEL_ID" :title="$t('tb_type_id')" min-width="120"></vxe-table-column>
      <vxe-table-column field="EQP_ID" :title="$t('frm_item_eqpId')" min-width="120"></vxe-table-column>
      <vxe-table-column field="PROD_ID" :title="$t('tb_menu_prodid')" ></vxe-table-column>
      <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')" align="center" width="80"></vxe-table-column>
      <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('tb_menu_uploadeqpid')" width="120"></vxe-table-column>
      <vxe-table-column field="UPDATE_USER" :title="$t('tb_menu_updateuser')" ></vxe-table-column>
      <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" width="180" align="center"></vxe-table-column>
    </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager
        :current-page="tablePage1.currentPage"
        :page-size="tablePage1.pageSize"
        :total="tablePage1.totalResult"
        :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
        style="background:#fff"
        @page-change="handlePageChange1">
    </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "recipeDownloadHistory",
  data(){
    return {
      loading: false,
      tableHeight: "100%",
      fullscreen: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      recipeStateList: [],
      tableData: [],
      selectRow: null,
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0
      },
      searchForm: {
        MODEL_ID: this.GLOBAL.recipeDownloadHistory_eqpModel,
        EQP_TYPE: this.GLOBAL.recipeDownloadHistory_eqpType,
        EQP_ID: this.GLOBAL.recipeDownloadHistory_eqpId,
        RECIPE_ID: '',
        RECIPE_VER: '',
        RECIPE_STATE: '',
        DateRange: [new Date().setDate(new Date().getDate() - 365),new Date()]
      }
    }
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable
      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar)
    })
    this.initComboEqpType()
    this.initComboRecipeState()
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
      let eqpType=this.$refs.searchForm.data.EQP_TYPE?this.$refs.searchForm.data.EQP_TYPE:''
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
    initComboRecipeState(){
      return new Promise(resolve => {
        this.$api.eqpManagement.getRecipeStateList().then(res => {
          let newList = [];
          if(res.status=='200' && res.statusText=='OK'){
            this.$utils.toArray(res.data).forEach((item,index) =>{
              newList.push({id:item.ENUM_VAL,value:item.ENUM_VAL,label:item.ENUM_VAL});
            });
          }
          this.recipeStateList = this.$utils.toArray(newList)
          resolve(this.recipeStateList)
        })
      })
    },
    initModelWithRelated(elem){
      let modelId=elem.value
      this.initComboEqpId(modelId)
    },
    getTable() {
      let eqpType=this.$refs.searchForm.data.EQP_TYPE?this.$refs.searchForm.data.EQP_TYPE:''
      let eqpId=this.$refs.searchForm.data.EQP_ID?this.$refs.searchForm.data.EQP_ID:''
      let modelId=this.$refs.searchForm.data.MODEL_ID?this.$refs.searchForm.data.MODEL_ID:''
      let recipeId=this.$refs.searchForm.data.RECIPE_ID?this.$refs.searchForm.data.RECIPE_ID:''
      let recipeVer=this.$refs.searchForm.data.RECIPE_VER?this.$refs.searchForm.data.RECIPE_VER:''
      let recipeState=this.$refs.searchForm.data.RECIPE_STATE?this.$refs.searchForm.data.RECIPE_STATE:''
      let eventTimeStart=this.$refs.searchForm.data.DateRange[0]?this.$refs.searchForm.data.DateRange[0]:''
      let eventTimeEnd=this.$refs.searchForm.data.DateRange[1]?this.$refs.searchForm.data.DateRange[1]:''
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

      this.loading = true
      return new Promise(resolve => {
        this.$api.eqpManagement.getRecipeHistList(modelId,eqpId,recipeId,recipeVer,recipeState,"DownloadRecipe",
            this.$utils.toDateString(eventTimeStart),this.$utils.toDateString(eventTimeEnd),currentPage,pageSize).then(res => {
          if(res.status == 200){
                if(res.data&&res.data.length >0){
                  this.$show.openSuccess(this.$t('alert_querySuccess'))
                }else if(res.data.length == 0){
                  this.$show.not_find_data()
                }
          }
          this.tableData = this.$utils.toArray(res.data)
          this.tablePage1.totalResult= res.data[0]?.TOTAL;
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
      this.$set(this.searchForm, 'ABNORMAL_TYPE', '')
      this.$set(this.searchForm, DateRange[0], new Date().setDate(new Date().getDate() - 365))
      this.$set(this.searchForm, DateRange[1], new Date())
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    screen() {
      let  element = document.documentElement;
      if (this.fullscreen){
        if (document.exitFullscreen){
          document.exitFullscreen();
        }else if (document.webkitCancelFullScreen){
          document.webkitCancelFullScreen();
        }else if (document.mozCancelFullScreen){
          document.mozCancelFullScreen();
        }else if (document.msExitFullscreen){
          document.msExitFullscreen();
        }
      }
      else {
        if (element.requestFullscreen){
          element.requestFullscreen();
        }else if(element.webkitRequestFullScreen){
          element.webkitRequestFullScreen();
        }else if(element.mozRequestFullScreen){
          element.mozRequestFullScreen();
        }else if(element.msRequestFullscreen){
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen= !this.fullscreen;
    },
    exportData(){
      let eqpType=this.$refs.searchForm.data.EQP_TYPE?this.$refs.searchForm.data.EQP_TYPE:''
      let eqpId=this.$refs.searchForm.data.EQP_ID?this.$refs.searchForm.data.EQP_ID:''
      let modelId=this.$refs.searchForm.data.MODEL_ID?this.$refs.searchForm.data.MODEL_ID:''
      let recipeId=this.$refs.searchForm.data.RECIPE_ID?this.$refs.searchForm.data.RECIPE_ID:''
      let recipeVer=this.$refs.searchForm.data.RECIPE_VER?this.$refs.searchForm.data.RECIPE_VER:''
      let recipeState=this.$refs.searchForm.data.RECIPE_STATE?this.$refs.searchForm.data.RECIPE_STATE:''
      let eventTimeStart=this.$refs.searchForm.data.DateRange[0]?this.$refs.searchForm.data.DateRange[0]:''
      let eventTimeEnd=this.$refs.searchForm.data.DateRange[1]?this.$refs.searchForm.data.DateRange[1]:''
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
        this.$api.eqpManagement.getRecipeHistListExportData(modelId,eqpId,recipeId,recipeVer,recipeState,"DownloadRecipe",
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
.el-main,
.el-header,
.el-footer {
 padding: 0;
}

.content {
  height: 100%;
}
</style>
