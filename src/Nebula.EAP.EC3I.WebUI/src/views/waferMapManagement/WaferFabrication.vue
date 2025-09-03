<template>
  <el-container>
    <el-header>
      <vxe-form ref="searchForm" :data="searchForm" @reset="reload">
        <vxe-form-item :title="$t('FactoryId')" field="FAC_ID">
					<template v-slot>
						<fac-id 
                v-model="searchForm.FAC_ID"
                clearable              
                styleStr="width: 100px;"
                :placeholder="$t('tg_placeholder')">
            </fac-id>
					</template>
				</vxe-form-item>
        <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
					<template v-slot>
						<eqp-type 
              v-model="searchForm.EQP_TYPE"
              clearable              
              styleStr="width: 100px;"
              :placeholder="$t('tg_placeholder')"
              @change="eqpTypeChange">
            </eqp-type>
					</template>
				</vxe-form-item>
        <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
					<template v-slot>
						<eqp-model 
              ref="eqpModel" 
              v-model="searchForm.MODEL_ID"
              clearable
              styleStr="width: 100px;"
              :placeholder="$t('tg_placeholder')"
              @change="modelIdChange">
            </eqp-model>
					</template>
				</vxe-form-item>
        <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
					<template v-slot>
            <eqp-id 
              ref="eqpId" 
              v-model="searchForm.EQP_ID"
              clearable
              styleStr="width: 100px;"
              :placeholder="$t('tg_placeholder')">
            </eqp-id>
					</template>
				</vxe-form-item> 
        <vxe-form-item> 
          <template v-slot>
            <vxe-button status="primary" @click="ANGLE = null;searchEvent(false)">{{$t('btn_query')}}</vxe-button>
            <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-container class="container">
      <el-aside class="eqp-wafer-side">
        <el-form ref="resultForm" :model="resultForm" label-width="100px">
          <el-form-item label="芯片刻号">
            <el-input v-model="resultForm.WAFER_ID" disabled></el-input>
          </el-form-item>
          <el-form-item label="客户编号">
            <el-input v-model="resultForm.CUST_ID" disabled></el-input>
          </el-form-item>
          <el-form-item label="批次编号">
            <el-input v-model="resultForm.LOT_ID" disabled></el-input>
          </el-form-item>
          <el-form-item label="良品颗数">
            <el-input v-model="getGoodNum" disabled></el-input>
          </el-form-item>
          <el-form-item label="MAP行数">
            <el-input v-model="resultForm.ROWCT" disabled></el-input>
          </el-form-item>
          <el-form-item label="MAP列数">
            <el-input v-model="resultForm.COLCT" disabled></el-input>
          </el-form-item>
          <el-form-item label="MAP角度">
            <el-input v-model="resultForm.FNLOC" disabled></el-input>
          </el-form-item>
          <el-form-item label="起始点">
            <el-select v-model="resultForm.ORLOC" :placeholder="$t('tg_placeholder')" disabled>
              <el-option
                v-for="item in orlocList"
                :key="item.value"
                :label="item.label"
                :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="参考点坐标"> 
            <el-row :gutter="12" type="flex" style="justify-content: space-between;">
              <el-col>
                <el-input v-model="resultForm.SAMPLE_X">
                  <template slot="prepend">X</template>
                </el-input>
              </el-col>
              <el-col>
                <el-input v-model="resultForm.SAMPLE_Y">
                  <template slot="prepend">Y</template>
                </el-input>
              </el-col>
            </el-row>            
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="confirmDie(true)" :disabled="!/^\d+$/.test(resultForm.SAMPLE_X) || !/^\d+$/.test(resultForm.SAMPLE_Y)">确认</el-button>
            <el-button type="primary" @click="confirmDie(false)" :disabled="highDies.length === 0">取消</el-button>
          </el-form-item>
          <el-form-item label="作业坐标">
            <el-row :gutter="12" type="flex" style="justify-content: space-between;">
              <el-col>
                <el-input v-model="resultForm.DO_X" disabled>
                  <template slot="prepend">X</template>
                </el-input>
              </el-col>
              <el-col>
                <el-input v-model="resultForm.DO_Y" disabled>
                  <template slot="prepend">Y</template>
                </el-input>
              </el-col>
            </el-row>
          </el-form-item>
          <el-form-item :label="$t('btn_Rotate')">
            <el-select v-model="ANGLE" style="width:118px;margin-right: 10px;">
              <el-option
                v-for="(item, index) in angleList"
                :key="index"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </el-form-item>
        </el-form>
      </el-aside>
      <el-main style="padding:20px">
        <v-wafermap                    
          ref="waferMapView"
          id="waferMapViewInProcess"
          :isCross="true"
          :isTrace="true"
          :isMove="true"
          :waferAngle="ANGLE"
          :wafermapdata="waferData">
        </v-wafermap>    
      </el-main>
    </el-container>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
import facId from "@/component/select/facID/index";
import WaferMap from "@/component/xwafer/rawcanvas/Wafer.vue";

export default {
  name: "WaferFabrication",
  components: {
    "eqp-type": eqpType,
    "eqp-model": eqpModel,
    "eqp-id": eqpId,
    "fac-id": facId,
    "v-wafermap": WaferMap,
  },
  data(){ 
    return {
      loading: false,
      autoSubmitCount: 0,
      facList: [],
      eqpTypeList: [],
      eqpModelList: [],
      eqpIdList: [],
      groupName: 'D1100-0042',
      orlocList: [
        { value:'0', label:'Center' },
        { value:'1', label:'UpRight' },
        { value:'2', label:'UpLeft' },
        { value:'3', label:'DownLeft' },
        { value:'4', label:'DownRight' }
      ],
      searchForm: {        
        EQP_TYPE: 'DieBond',
        MODEL_ID: 'AD8312PLUS',
        FAC_ID: '',
        EQP_ID: 'D1100-0042'
      },  
      angleList: [
        //组件限制传0，会不旋转
        { value: 0, label: "0" },
        { value: 90, label: "90" },
        { value: 180, label: "180" },
        { value: 270, label: "270" },
      ],
      resultForm: {        
        WAFER_ID: '',
        CUST_ID: '',
        LOT_ID: '',
        BCEQU: '',
        ROWCT: '',
        COLCT: '',
        FNLOC: '',
        ORLOC: '3',//为了便于作业人员查看，起始点默认左下
        SAMPLE_X: '',
        SAMPLE_Y: '',
        DO_X: '',
        DO_Y: '',
      },
      waferData: {
        waferid: "",
        row: 0,
        column: 0,
        nullBin: ['.'],
        goodBin: [],        
        sourceText: "", 
      },
      pickDies:[],// 捡起过的点
      highDies:[], // 高亮过的点
      ANGLE:null
    }
  },
  mounted() {      
    this.$bus.$on('signalR_Status', () => this.startWrapServiceMonitorListener(this.groupName))
    this.startWrapServiceMonitorListener(this.groupName)
  },
  created() {
    this.$nextTick(() => {
      // 初始化下拉框
      this.eqpTypeChange()
    })
  },
  watch:{  
    "searchForm.EQP_ID": {
      handler(newVal,oldVal){
        if(!!newVal){
          this.groupName = newVal
        }
      },
      immediate: true
    },
    "groupName": {
      handler(newVal,oldVal){
        if(!!newVal){
          this.stopWrapServiceMonitorListener(oldVal)
          this.startWrapServiceMonitorListener(newVal)          
        }
      },
      immediate: true
    },
    "ANGLE": {
      handler(){
        setTimeout(() => {
          this.$refs.waferMapView.highPickDie(this.pickDies) 
        }, 100)
      },
    }
  },
  computed:{
    getGoodNum(){
      return this.resultForm.GOOD_DIE_NUM && Math.max(this.resultForm.GOOD_DIE_NUM - this.pickDies.length,0)
    }
  },
  methods: {
    mergeChunks(chunks) {
      return chunks?.reduce((prev, curr) => prev.concat(curr), []);
    },
    eqpTypeChange() {
      this.searchForm.MODEL_ID = undefined;
      if (!!this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    modelIdChange() {
      this.searchForm.EQP_ID = undefined;
      if (!!this.searchForm.EQP_TYPE && !!this.searchForm.MODEL_ID) {
        this.$refs.eqpId.initComboEqpId(
          this.searchForm.EQP_TYPE,
          this.searchForm.MODEL_ID
        );
      } else {
        this.$refs.eqpId.eqpIdList = [];
      }
    },
    searchEvent(isAutoSubmit){
      let facId = this.searchForm.FAC_ID??''
      let eqpType = this.searchForm.EQP_TYPE??''
      let modelId = this.searchForm.MODEL_ID??''
      let eqpId = this.searchForm.EQP_ID??''
      let connectionId = this.$signalR.connection.connectionId??''
      //此逻辑不能省略。否则不能及时拿到仅推送一次的历史点信息（前端赋值时，后端已推送完毕）
      if(!eqpId){
        this.$message({type:'warning', message: this.$t('tb_menu_cho_eqpid')})
        return;
      }

      //每自动查询正在作业Wafer坐标一次，增加相应的查询次数（手动查询时，次数归零）
      this.autoSubmitCount = isAutoSubmit?++this.autoSubmitCount:0
      //当自动查询次数超过限定次数时，不再发起请求，减轻服务器压力
      if(this.autoSubmitCount>5){
        return;
      } 
      return new Promise((resolve) => {
        this.$api.waferInProcess.getWaferInProcessByEqpId(
          connectionId, facId, eqpType, modelId, eqpId).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }     
          //计算好品编码及数量 
          let waferGoodCodeArr = res.data.waferGoodCode.split(",")||[]
          let goodDieArr = this.$binListUtils.formatBinListToArray(res.data.Dict.BIN_LIST)
                            .filter(v=>waferGoodCodeArr.includes(v)) 
          this.resultForm = {
            WAFER_ID: res.data.Dict.WAFER_ID??'',
            CUST_ID: res.data.Dict.CUST_ID??'',
            LOT_ID: res.data.Dict.LOT_ID??'',
            GOOD_DIE_NUM: goodDieArr.length,
            ROWCT: res.data.Dict.ROWCT??'',
            COLCT: res.data.Dict.COLCT??'',
            FNLOC: res.data.Dict.FNLOC??'',
            ORLOC: res.data.Dict.ORLOC??'3',//为了便于作业人员查看，起始点默认左下
            DO_X: '',
            DO_Y: ''
          }  
          this.waferData = {
            waferid: res.data.Dict.WAFER_ID,
            row: res.data.Dict.ROWCT,
            column: res.data.Dict.COLCT, 
            nullBin: res.data.waferNullCode.split(","),
            goodBin: waferGoodCodeArr,
            sourceText: res.data.Dict.BIN_LIST, 
          }     
          this.pickDies = []
        })
        resolve()
      })
    },
    async reload() { 
      //重置查询条件
      this.$refs.searchForm.reset()
      //查询表单
      this.searchEvent(false)  
    },
    // 确认参考点
    async confirmDie(isConfirm){
      if(!isConfirm){
        // 在组件中调用 resetHighDies
        this.$refs.waferMapView.resetHighDies(this.highDies,this.pickDies)
        this.highDies = []
        return
      }
      const loc = this.$refs.waferMapView.transformLoc(this.resultForm.SAMPLE_X+','+this.resultForm.SAMPLE_Y)
      this.highDies.push(loc)
      this.$refs.waferMapView.lightUpDie(loc)
    },
    stopWrapServiceMonitorListener(groupName){
      if(!!groupName){
        this.$bus.$off("WaferInProcessWithDiePoints")
        this.$signalR.stopServiceMonitorListener(groupName, "WaferInProcessWithDiePoints")
      }
    },
    startWrapServiceMonitorListener(groupName){
      this.$signalR.startServiceMonitorListener(groupName, "WaferInProcessWithDiePoints")
      // 将SignalR发来的数据 绑定到wafer数据
      this.$bus.$on("WaferInProcessWithDiePoints", async (obj=null) => {
        //此逻辑不能省略。否则不能及时拿到仅推送一次的历史点信息（前端赋值时，后端已推送完毕）
        if(!this.resultForm.WAFER_ID || !this.searchForm.EQP_ID){
          return
        }
        const allPointMap = JSON.parse(obj)?.Message
        
        // 移动到目标Die
        const moveToPoint = allPointMap.moveToPoint || {} 
        const hasMoveLoc = moveToPoint.WAFER_ID === this.resultForm.WAFER_ID
        const nextLoc = hasMoveLoc ? moveToPoint.X+','+moveToPoint.Y: ''
        if(!!nextLoc){
          const transferLoc = this.$refs.waferMapView.transformLoc(nextLoc)
          this.resultForm.DO_X = +transferLoc.split(",")[0]
          this.resultForm.DO_Y = +transferLoc.split(",")[1]
          this.$refs.waferMapView.highDie(nextLoc)  
        }
        // 当前捡起来的die
        const pickUpPoint = allPointMap.pickUpPoint || {}
        const hasloc = pickUpPoint.WAFER_ID === this.resultForm.WAFER_ID
        const curLoc = hasloc ? pickUpPoint.X+','+pickUpPoint.Y: '' 
        // 捡起过的所有的die(不再每次都推送，只有点击【查询】按钮或机台作业下一张Wafer时推送) 
        const diePointList = this.mergeChunks(allPointMap.diePointList) || []
        // 暂存获取到的捡起历史点
        let pickAllLocs = [] 
        // 这次推送中需要处理的捡起来的die
        let pickCurLocs = []
        // 拿到推送的历史点的集合取拿到的新数据，拿不到时取本地保存的点集合      
        if(diePointList.length>0){   
          const hasAllLoc = diePointList[0].WAFER_ID === this.resultForm.WAFER_ID
          if(!hasAllLoc){
            this.searchEvent(true)
            return;
          }      
          // 每次拿到历史捡起点的集合，重置Die        
          this.$refs.waferMapView.resetHighDies(this.pickDies) 
          this.pickDies = []
          // 捡起过的die和当前要捡的die的集合 当前要捡的die和要当前的移动的die几乎是同时产生  所以移动当前die的时候，需要同步处理当前捡起来的die
          pickAllLocs = [...(hasAllLoc?diePointList:[]),{X:curLoc.split(',')[0],Y:curLoc.split(',')[1]}].map(v=>`${v.X},${v.Y}`)
          pickCurLocs = pickAllLocs.filter(v=>!this.pickDies.includes(v))
          // 对 pickAllLocs 中的元素进行去重
          this.pickDies = [...new Set(pickAllLocs)]
        }else{
          pickCurLocs.push(curLoc)
          this.pickDies = [...new Set(this.pickDies.concat([curLoc]))]
        }
        // 置灰捡起来过的die
        pickCurLocs.length > 0 && this.$refs.waferMapView.highPickDie(pickCurLocs)
        // 切换Wafer
        if(!hasMoveLoc && !hasloc && allPointMap.EQP_ID === this.searchForm.EQP_ID){
          this.stopWrapServiceMonitorListener(this.groupName)
          this.$XModal.confirm({
            id: 'unique1',
            message: '数据库机台作业Wafer: '+ this.resultForm.WAFER_ID +'\n机台实际作业Wafer:' + moveToPoint.WAFER_ID + '\n两者不匹配，需要再次查询Wafer信息吗？'
          }).then(type => {
              if (type === 'confirm') {
                  this.startWrapServiceMonitorListener(this.groupName)
                  this.searchEvent(false) 
              }
              this.$XModal.close('unique1')
          })
        }
      })
    }
  },
  activated(){
    if(this.resultForm.DO_X && this.resultForm.DO_Y ){
      this.searchEvent(false)
    }
    this.startWrapServiceMonitorListener(this.groupName)
  },
  deactivated(){
    this.stopWrapServiceMonitorListener(this.groupName)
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
/deep/ .el-input-group__prepend{
  padding: 0 12px !important;
}
.eqp-wafer-side{
  width:320px !important; 
  padding: 15px 15px 0 0;   
  border-top: 1px solid #dcdfe6; 
  background: white;
  overflow: auto; 
}
.container{
  overflow: hidden;
}
html {
  scroll-behavior: smooth;
}
</style>