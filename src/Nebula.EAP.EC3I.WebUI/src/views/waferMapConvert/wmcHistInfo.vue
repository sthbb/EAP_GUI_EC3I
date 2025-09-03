<template>
  <el-container>
    <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
            <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
              <template v-slot>
                <vxe-input style="width:120px;" 
                  v-model="searchForm.CUST_ID" 
                  clearable 
                  :placeholder="$t('tg_placeholder_input')">
                </vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_reg_group')" field="REG_GROUP" reset-value="">
              <template v-slot>
                <vxe-select v-model="searchForm.REG_GROUP"  style="width:120px;" clearable :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in wmcGroupIdList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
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
                    <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button> 
                    <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
                </template> 
            </vxe-form-item>
        </vxe-form>
    </el-header>
    <el-main>
        <el-row type="flex" class="wmc-container">
            <el-col :span="4" class="wmc-aside">
                <ul class="wmc-wafer-list" v-infinite-scroll="loading">
                    <li key="itemTitle" class="infinite-list-item">Wafer ID</li>
                    <li class="infinite-list-item" 
                      v-for="(item,index) in waferIdList"  
                      :key="index" 
                      :id="item.value"                      
                      @click="clickLiEvent">
                      {{ item.label }}
                    </li>
                </ul>
            </el-col>
            <el-col :span="20" class="wmc-main">   
                <el-row type="flex" class="wmc-main-root-div">
                    <el-col class="wmc-main-child-div" style="white-space: pre-wrap;">
                      <format-viewer ref="xAceEditor"></format-viewer>
                    </el-col>
                    <el-col class="wmc-main-child-div">
                        <v-wafermap
                          ref="waferMapView"
                          :isCross="true"
                          :isTrace="isTrace"
                          :wafermapdata="waferData">
                        </v-wafermap>
                    </el-col>
                </el-row>  
            </el-col>
        </el-row>
    </el-main>
  </el-container>
</template>

<script>
import waferMap from "@/component/xwafer/rawcanvas/Wafer";
import formatViewer from "@/component/formatViewer.vue";

export default {
  name: "wmcHistInfo",
  components: {
    "v-wafermap": waferMap,
    "format-viewer": formatViewer
  },
  data(){
    return {
      loading: false,
      isTrace: true,
      wmcGroupIdList: [],
      waferIdList: [],
      bcequList: [],//好品数量
      waferData: {
          waferid: '',
          row: 0,
          column: 0,
          sourceText: '',
          goodBin: [],
          isShowLoacation: true, //显示坐标
      },
      searchForm: {
        CUST_ID: 'BW_CUST_TEST',
        REG_GROUP: 'R1',
        dateRange:  [new Date(new Date() - 24*60*60*1000*30*12*2), new Date(new Date() + 24*60*60*1000*30*12*2)]
      }
    }
  },
  created() {
    this.$nextTick(() => {
      //初始化下拉框
      this.initComboGroupId()

      this.searchEvent()
    })
  },
  watch: {
    "searchForm.REG_GROUP": {
      handler(newVal, oldVal) {
        this.searchEvent()
      }
    }
  },
  methods: { 
    initComboGroupId(){
      let tempObj = {} 
      return new Promise((resolve) => {
        this.$api.waferMapConvert.initComboGroupId().then((res) => {          
          this.wmcGroupIdList =  this.$utils.toArray(res.data).reduce((cur,next) => {
            tempObj[next.label]?'': tempObj[next.label]=true && cur.push({id:next.label,value:next.label,label:next.label})
            return cur;
          },[]) //设置cur默认类型为数组，并且初始值为空的数组
          resolve(this.wmcGroupIdList)
        })
      })
    },
    initComboWaferId() { 
      let custId = this.searchForm.CUST_ID??''
      let ruleId = this.searchForm.REG_GROUP??''
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd")
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd")
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getAfterWmcWaferIdList(
          custId, ruleId, startTime, endTime).then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          } 
          this.waferIdList = this.$utils.toArray(res.data.List).map((item)=>{
            return { 
              value: JSON.stringify(item), 
              label: item.WAFER_ID 
            }
          }) 
        })
        resolve(this.waferIdList)
      })
    },
    searchEvent(){ 
      //清空数据      
      this.waferIdList = []
      this.waferData.sourceText =  ''
      this.$refs.xAceEditor.setValue('','Text',false,true)

      //查询相关数据
      this.initComboWaferId()
    },
    async reload() { 
      //重置查询条件
      this.$refs.searchForm.reset()
      //查询表单
      this.searchEvent()  
    },
    clickLiEvent(el) { 
      let selLi = JSON.parse(el.target.id)
      let custId = selLi.CUST_ID??''
      let mapFileId = selLi.MAPFILE_ID??'' 
      let ruleId = selLi.CUST_RULE?selLi.CUST_RULE:(this.searchForm.REG_GROUP??'')
      let waferId = selLi.WAFER_ID??''
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd")
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd")

      const checkForm = new FormData()
      checkForm.append('custId', custId)
      checkForm.append('ruleId', ruleId) 
      checkForm.append('waferId', waferId)       
      checkForm.append('mapFileId', mapFileId) 
      checkForm.append('startTime', startTime) 
      checkForm.append('endTime', endTime) 

      return new Promise((resolve) => {
        this.$api.waferMapConvert.getWmcAfterComparisonResult(checkForm).then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          }
          const reqData = res.data.List[0]
          this.waferData = {
            waferid: reqData.WAFER_ID,
            row: reqData.ROWCT,
            column: reqData.COLCT,
            sourceText: reqData.BIN_LIST,
            nullBin: reqData.NULL_BC.split('|'),
            goodBin: reqData.WAFER_GOOD_CODE.split('|'),
            isShowLoacation: true, //显示坐标
          }
          this.$refs.xAceEditor.setValue(reqData.WAFER_MAP_FILE_LINES,"Text",false,true)
          setTimeout(() => {
            this.$refs.xAceEditor.search(waferId,true)
          }, 1000)
        })
        resolve()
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
.wmc-container{
  height: 100%;
  min-width: 1200px;
  border: 1px solid #e8eaec;
  background-color: white;
}
.wmc-aside{
  -webkit-box-shadow: 4px 0 4px 0 rgba(0,0,0,.12);
  box-shadow: 4px 0 4px 0 rgba(0,0,0,.12);
} 
.wmc-main-root-div{
  height: 100% !important; 
  flex-direction: column;
}
.wmc-main-child-div{
  height: 50% !important;
  &:first-child{
    border-bottom: 1px solid #e8eaec;
  }
}
ul.wmc-wafer-list{
  height: 100%;
  text-align: center;
  overflow: auto !important;
  &>li{
    &:first-child{
      text-align: center;
      padding: 0;
      background-color: #f8f8f9;
    }
    line-height: 38px;
    padding-left: .5em;
    border-bottom: 1px solid #e8eaec;
  }
}
.codeEditBox{
    width: 100%;
    height: 100%;
    border: 1px solid #dcdee2;
}
</style>