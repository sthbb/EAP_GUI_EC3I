<template>
  <el-container>
    <el-header>
        <vxe-form ref="searchForm" :data="searchForm">
            <vxe-form-item :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
                <template v-slot>
                    <vxe-select 
                      v-model="searchForm.CUST_ID" 
                      style="width:120px;" 
                      clearable 
                      :placeholder="$t('tg_placeholder')"
                      :disabled="disabledFlag?'disabled':false">
                        <vxe-option v-for="(item, index) in custIdList" 
                            :key="index" 
                            :value="item.value" 
                            :label="item.label">
                        </vxe-option>
                    </vxe-select>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_reg_group')" field="REG_GROUP" reset-value="">
              <template v-slot>
                <vxe-select 
                  v-model="searchForm.REG_GROUP"  
                  style="width:120px;" 
                  clearable 
                  :placeholder="$t('tg_placeholder')"
                  :disabled="disabledFlag?'disabled':false">
                    <vxe-option v-for="(item, index) in wmcGroupIdList" 
                        :key="index" 
                        :value="item.value" 
                        :label="item.label">
                    </vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item> 
            <vxe-form-item > 
                <template v-slot>
                  <el-upload ref="xUpload"
                      action                                   
                      :drag="false"
                      :multiple="false" 
                      :show-file-list="true"
                      :auto-upload="true"
                      :before-upload="beforeUpload"                     
                      :http-request="checkWmcData"> 
                      <el-button size="small" type="primary">{{$t('btn_upload')}}</el-button>
                  </el-upload>
                </template> 
            </vxe-form-item>
        </vxe-form>
    </el-header>
    <el-main>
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
    </el-main>
  </el-container>
</template>

<script>
import formatViewer from "@/component/formatViewer.vue";

export default {
  name: "wmcPreviewTemp",
  props: ["tRowSelected"],
  components: {
    "v-wafermap": ()=>import(`@/component/xwafer/rawcanvas/Wafer`),
    "format-viewer": formatViewer
  },
  data(){
    return {
      loading: false,
      isTrace: true,
      disabledFlag: false,
      custIdList: [],
      wmcGroupIdList: [],
      waferIdList: [],
      waferFileList: [],  
      bcequList: [],//好品数量
      fileCountLimit: 1,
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
      }
    }
  },
  created() {
    this.$nextTick(() => {
      //初始化下拉框
      this.initComboGroupId()

      //初始化表单数据
      this.searchForm.CUST_ID = this.tRowSelected?.CUST_ID??''
      this.searchForm.REG_GROUP = this.tRowSelected?.REG_GROUP??''
      this.disabledFlag = true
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
    checkWmcData(params) {  
      this.isValidFile = false
      let custId = this.searchForm.CUST_ID??''
      let ruleId = this.searchForm.REG_GROUP??'' 
      const checkForm = new FormData()
      checkForm.append('custId', custId)
      checkForm.append('ruleId', ruleId) 
      //checkForm.append('waferId', 'LUX928 (0)76')       
      checkForm.append('file', params.file) 

      this.$api.waferMapConvert.getWmcPreComparisonResultByFile(checkForm).then((res) => {
        if(!res.data.IsOk){
          this.$show.openWarning(res.data.Msg)
          return;
        } 
        this.isValidFile = true
        this.$show.openSuccess(res.data.Msg)
        // this.BCEQU_LIST = [
        //       ".",
        //       "1",
        //       "X"
        //   ]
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
        // this.$refs.xAceEditor.setValue(reqData.WAFER_MAP_FILE_LINES,"Text",false,true) 
      })  
    }, 
    beforeUpload(file) {  
        const xUpload = this.$refs.xUpload
        const isLtCount = xUpload.uploadFiles.length <= this.fileCountLimit
        const isLtSize = file.size / 1024 / 1024 / 1024 < 1 

        if(!isLtCount){
            this.$show.openFailed(`当前限制选择 ${this.fileCountLimit} 个文件!`)
        }            
        if (!isLtSize) {
            this.$show.openFailed('文件大小不能超过 1GB!')
        }
        return isLtSize && isLtCount;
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
.codeEditBox{
    width: 100%;
    height: 100%;
    border: 1px solid #dcdee2;
}
</style>