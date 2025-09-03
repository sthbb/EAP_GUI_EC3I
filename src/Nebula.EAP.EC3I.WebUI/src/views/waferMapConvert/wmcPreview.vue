<template>
  <el-container>
    <el-header>
        <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
            <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
              <template v-slot>
                <vxe-input v-model="searchForm.CUST_ID" 
                  style="width:120px;" 
                  clearable 
                  :placeholder="$t('tg_placeholder_input')">
                </vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_reg_group')" field="REG_GROUP" reset-value="">
              <template v-slot>
                <vxe-select v-model="searchForm.REG_GROUP" style="width:120px;" clearable :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in wmcGroupIdList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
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
                    <li key="itemTitle">Wafer File</li>
                    <li v-for="(item,index) in waferIdList"  
                      :key="index" 
                      :id="item.value"   
                      :title="item.label"                   
                      @click="clickLiEvent">
                      {{ item.label }}
                    </li>
                </ul>
            </el-col>
            <el-col :span="20" class="wmc-main" style="overflow: auto;">  
                <el-row class="wmc-main-wafer-div" v-for="(item,index) in waferFileList" :key="index">
                  <el-col class="wmc-main-wafer-info-div">
                    <table>
                      <tbody>
                        <tr>
                          <th :colspan="1">
                            <i class="el-icon-tickets"></i> 
                            <span>WAFER ID</span>
                          </th>
                          <td :colspan="3">{{item.waferid}}</td>     
                          <th :colspan="1">
                            <i class="el-icon-tickets"></i> 
                            <span>LOT ID</span>
                          </th>
                          <td :colspan="3">{{item.lotId}}</td>   
                        </tr>
                        <tr>  
                          <th :colspan="1">
                            <i class="el-icon-tickets"></i> 
                            <span>GOOD BIN</span>
                          </th>
                          <td :colspan="7">{{item.goodBin.join(',')}}</td>      
                          <!-- <th :colspan="1">
                            <i class="el-icon-tickets"></i> 
                            <span>ROW</span>
                          </th>
                          <td :colspan="1">{{item.row}}</td>        
                          <th :colspan="1">
                            <i class="el-icon-tickets"></i> 
                            <span>COL</span>
                          </th>
                          <td :colspan="1">{{item.column}}</td>         -->
                        </tr>
                      </tbody>
                    </table> 
                  </el-col>
                  <el-col class="wmc-main-wafer-map-div">
                    <v-wafermap                    
                      :id="`waferMap${index+1}`"
                      :isCross="true"
                      :isTrace="true"
                      :wafermapdata="item">
                    </v-wafermap>    
                  </el-col>                    
                </el-row>                 
            </el-col>
        </el-row>
    </el-main>
  </el-container>
</template>

<script> 

export default {
  name: "wmcPreview",
  props: ["CUST_ID","REG_GROUP"],
  components: {
    "v-wafermap": ()=>import(`@/component/xwafer/rawcanvas/Wafer`)
  },
  data(){
    return {
        loading: false, 
        custIdList: [],
        wmcGroupIdList: [],
        waferIdList: [],   
        waferFileList: [],     
        bcequList: [],//好品数量
        beforeWmcFileTxt: '', 
        waferData: {
          waferid: '',
          row: 0,
          column: 0,
          sourceText: '',
          nullBin: [],
          goodBin: [],
          isShowLoacation: true, //显示坐标
        },
        searchForm: {
          CUST_ID: '',
          REG_GROUP: '',
          dateRange:  [new Date(new Date() - 24*60*60*1000*30*12*2), new Date(new Date() + 24*60*60*1000*30*12*2)]
        }, 
        editorOptions: {
          // 设置代码编辑器的样式
          wrap: false, // 换行
          enableBasicAutocompletion: true, //启用基本自动完成
          enableSnippets: true, // 启用代码段
          enableLiveAutocompletion: true, //智能补全
          tabSize: 2, //标签大小
          fontSize: '1em', //设置字号
          showPrintMargin: false, //去除编辑器里的竖线          
        }, 
    }
  },
  beforeCreate: function () {
     this.$options.components.VueDragPrintItem = require(`@/component/xwafer/rawcanvas/Wafer`).default
  },
  created() {
    this.$nextTick(() => {
      //初始化下拉框
      this.initComboGroupId()

      //初始化表单数据
      this.searchForm.CUST_ID = this.CUST_ID??''
      this.searchForm.REG_GROUP = this.REG_GROUP??''

      //查询
      if(!!this.CUST_ID && !!this.REG_GROUP){
        this.searchEvent()
      }
    })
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
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getBeforeWmcWaferIdList(custId, ruleId).then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          } 
          this.waferIdList = this.$utils.toArray(res.data.List).map((item)=>{
            return { 
              value: JSON.stringify(item), 
              label: item.WAFER_MAP_FILES 
            }
          }) 
        })
        resolve(this.waferIdList)
      })
    },
    searchEvent(){ 
      //清空数据  
      this.waferIdList = []
      this.waferFileList.sourceText =  ''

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
      let ruleId = selLi.CUST_RULE??''
      let waferId = selLi.WAFER_MAP_FILES??''

      const checkForm = new FormData()
      checkForm.append('custId', custId)
      checkForm.append('ruleId', ruleId) 
      checkForm.append('waferId', waferId) 
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getWmcPreComparisonResultByWaferId(checkForm).then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          } 
          this.waferFileList = res.data.List.map((reqData)=>{            
            return {
              lotId: reqData.LOT_ID,
              waferid: reqData.WAFER_ID,
              row: reqData.ROWCT,
              column: reqData.COLCT,
              sourceText: reqData.BIN_LIST,
              nullBin: reqData.NULL_BC.split('|'),
              goodBin: reqData.WAFER_GOOD_CODE.split('|'),
              isShowLoacation: true, //显示坐标
            }
          })          
        })
        resolve(this.waferFileList)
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
  //min-width: 1200px;
  border: 1px solid #e8eaec;
  background-color: white;
}
.wmc-aside{
  -webkit-box-shadow: 4px 0 4px 0 rgba(0,0,0,.12);
  box-shadow: 4px 0 4px 0 rgba(0,0,0,.12);
}  
.wmc-main-wafer-div{
  display: flex;
  flex-flow: row wrap;
}

.wmc-main-wafer-map-div{
  padding: 15px 30px 15px 30px;
}
.wmc-main-wafer-info-div{ 
  padding: 15px 30px 15px 30px;  
  table{
    width: 100%;
    border-collapse: collapse;
  }
  th,td{
    border: 1px solid #ebeef5;
    padding: 12px 10px;
    color: #909399;    
  }
  th{
    text-align: left;
    background: #fafafa;
  }
} 
ul.wmc-wafer-list{
  width: 100%;
  height: 100%; 
  text-align: center;   
  overflow: auto !important;  
  &>li{   
    &:first-child{
      text-align: center;
      padding: 0;
      background-color: #f8f8f9;
    } 
    position: relative;
    width: 100%;
    height: 38px;
    line-height: 38px;     
    white-space: nowrap; 
    overflow: hidden;
    text-overflow: ellipsis; 
    border-bottom: 1px solid #e8eaec;     
    &::after {
      content: attr(title);
      position: absolute;
      left: 100%;
      top: 0;
      white-space: nowrap;
      background-color: red;
      padding: 5px;
      border: 1px solid red;
      visibility: hidden;
      opacity: 0;
      transition: visibility 0s, opacity 0.5s linear;
    }
    &:hover::after {
      visibility: visible;
      opacity: 1;
    }
  }
}
.codeEditBox{
    width: 100%;
    height: 100%;
    border: 1px solid #dcdee2;
}
</style>