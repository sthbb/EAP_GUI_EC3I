<template>
<el-container>
    <el-aside style="width: 700px; border-right: 1px solid #E2DEE3; padding-right: 14px;">
        <el-row>
            <vxe-button type="text" content="PPC履历"></vxe-button>
            <vxe-button content="ORG" @click="$refs.svgDraw.orgShow()"></vxe-button>
            <vxe-button content="Golden Off" @click="$refs.svgDraw.goldenOff()"></vxe-button>
            <vxe-button content="Target Off" @click="$refs.svgDraw.targetOff()"></vxe-button>
            <vxe-button content="Wire Off" @click="$refs.svgDraw.changeLine()"></vxe-button>

            <vxe-button content="Scale Up" @click="scaleUp()"></vxe-button>
            <vxe-button content="Scale Down" @click="scaleDown()"></vxe-button>
        </el-row>      
        <el-divider></el-divider>    
        <el-row style="overflow: hidden;">
          <svgDraw ref="svgDraw"
            :width.sync="graphyList.basilarConfig.width"
            :height.sync="graphyList.basilarConfig.height"            
            :zoom.sync="graphyList.basilarConfig.zoom">
          </svgDraw>
        </el-row>  
        
        <template v-if="!hiddenFlag">
            <el-divider></el-divider>
            <el-row>
                <el-col :span="12">
                    <label>Pad Tolerance(mils):</label>
                    <vxe-input v-model="formData.data1" style="width:100px;" readonly></vxe-input>
                </el-col>
                <el-col :span="12">
                    <label>Lead Tolerance(mils):</label>
                    <vxe-input v-model="formData.data2" style="width:100px;" readonly></vxe-input>
                </el-col>
            </el-row> 
            <el-row style="margin-top: 2em;">
                <label>Compare Result</label>
            </el-row>
        </template>      
    </el-aside>
    <el-main style="padding: 0 0 0 1em;">
        <el-tabs v-model="activeName">
            <el-tab-pane :label="$t('para_check_result')" name="paraCheck">
                <vxe-table 
                    border
                    show-overflow 
                    resizable
                    auto-resize
                    :data="paraCheckData" 
                    height="480" 
                    :column-config="{minWidth:'100px'}">
                  <vxe-table-column :title="$t('time_keyword')" field="TIME_KEY" min-width="180"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_recipe_id')" field="RECIPE_ID" min-width="180"></vxe-table-column>
                  <vxe-table-column :title="$t('frm_item_recipeVer')" field="RECIPE_VER" align="center"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_wafer_history_eqpId')" field="EQP_ID"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_type_id')" field="MODEL_ID"></vxe-table-column>
                  <vxe-table-column :title="$t('frm_item_recipe_download_prodType')" field="PARA_TYPE"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_parametergroup')" field="PARA_GROUP"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_paraid')" field="PARA_ID"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_paraname')" field=""></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_parameterunit')" field="PARA_UNITS"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_paramode')" field="PARA_MODE"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_target')" field="TARGET"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_lowerlimit')" field="LOWER_LIMIT"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_menu_upperlimit')" field="UPPER_LIMIT"></vxe-table-column>
                  <vxe-table-column :title="$t('IS_RESULT_Label')" field="IS_RESULT"></vxe-table-column>
                  <vxe-table-column :title="$t('CURR_VAL_Label')" field="CURR_VAL"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_event_time')" field="EVENT_TIME"></vxe-table-column>
                </vxe-table>
                <vxe-pager style="background: #fff"
                  :loading="loading" 
                  :current-page="tablePage.currentPage" 
                  :page-size="tablePage.pageSize" 
                  :total="tablePage.totalResult" 
                  :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
                  @page-change="handlePageChange">
                </vxe-pager>
            </el-tab-pane>
            <el-tab-pane :label="$t('coordinate_check_result')" name="coordinateCheck">
                <vxe-table 
                    border
                    show-overflow 
                    resizable
                    auto-resize
                    height="480" 
                    :data="coordinateCheckData" 
                    :column-config="{minWidth:'120px'}">
                  <vxe-table-column :title="$t('time_keyword')" field="TIME_KEY" min-width="180"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_recipe_id')" field="RECIPE_ID" min-width="180"></vxe-table-column>
                  <vxe-table-column :title="$t('frm_item_recipeVer')" field="RECIPE_VER" align="center"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_wafer_history_eqpId')" field="EQP_ID"></vxe-table-column>
                  <vxe-table-column :title="$t('WIRE_ID_Label')" field="WIRE_ID"></vxe-table-column>
                  <vxe-table-column :title="$t('START_POINT_ATTRIBUTE_Label')" field="START_POINT_ATTRIBUTE"></vxe-table-column>
                  <vxe-table-column :title="$t('GOLDEN_START_POINT_X_Label')" field="GOLDEN_START_POINT_X" ></vxe-table-column>
                  <vxe-table-column :title="$t('CURRENT_START_POINT_X_Label')" field="CURRENT_START_POINT_X" min-width="130"></vxe-table-column>
                  <vxe-table-column :title="$t('START_POINT_X_OVER_Label')" field="START_POINT_X_OVER"></vxe-table-column>
                  <vxe-table-column :title="$t('GOLDEN_START_POINT_Y_Label')" field="GOLDEN_START_POINT_Y"></vxe-table-column>
                  <vxe-table-column :title="$t('CURRENT_START_POINT_Y_Label')" field="CURRENT_START_POINT" min-width="130"></vxe-table-column>
                  <vxe-table-column :title="$t('START_POINT_Y_OVER_Label')" field="START_POINT_Y_OVER"></vxe-table-column>
                  <vxe-table-column :title="$t('END_POINT_ATTRIBUTE_Label')" field="END_POINT_ATTRIBUTE"></vxe-table-column>
                  <vxe-table-column :title="$t('GOLDEN_END_POINT_X_Label')" field="GOLDEN_END_POINT_X"></vxe-table-column>
                  <vxe-table-column :title="$t('CURRENT_END_POINT_X_Label')" field="CURRENT_END_POINT_X" min-width="130"></vxe-table-column>
                  <vxe-table-column :title="$t('END_POINT_X_OVER_Label')" field="END_POINT_X_OVER"></vxe-table-column>
                  <vxe-table-column :title="$t('GOLDEN_END_POINT_Y_Label')" field="GOLDEN_END_POINT_Y"></vxe-table-column>
                  <vxe-table-column :title="$t('CURRENT_END_POINT_Y_Label')" field="CURRENT_END_POINT_Y" min-width="130"></vxe-table-column>
                  <vxe-table-column :title="$t('END_POINT_Y_OVER_Label')" field="END_POINT_Y_OVER"></vxe-table-column>
                  <vxe-table-column :title="$t('IS_RESULT_Label')" field="IS_PASS"></vxe-table-column>
                  <vxe-table-column :title="$t('tb_wafer_history_eventTime')" field="EVENT_TIME"></vxe-table-column>
                  <vxe-table-column :title="$t('ACTION_NAME_Label')" field="EVENT_NAME"></vxe-table-column>
                </vxe-table>
                <vxe-pager style="background: #fff"
                  :loading="loading1" 
                  :current-page="tablePage1.currentPage" 
                  :page-size="tablePage1.pageSize" 
                  :total="tablePage1.totalResult" 
                  :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
                  @page-change="handlePageChange1">
                </vxe-pager>
            </el-tab-pane>
        </el-tabs>
    </el-main>
</el-container>
</template>

<script>
import svgDraw from '@/views/svgView/svgDraw.vue';

export default {
  name:'wbWire',
  components: { svgDraw },
  props: {
    eqpId:{
      type: String,
      default: () => ''
    },
    recipeId:{
      type: String,
      default: () => ''
    },
    timeKey:{
      type: String,
      default: () => ''
    },
    wireM: {
      type: Array,
      default: () => []
    },
    rectM: {
      type: Array,
      default: () => []
    },
    paraHistM: {
      type: Array,
      default: () => []
    },
  },
  data(){
    return {
      hiddenFlag: true,
      loading: false,
      loading1: false,
      formData:{
        data1:'',
        data2:'',
        data3:'',
      },
      activeName:'paraCheck',
      paraCheckData:[],
      coordinateCheckData:[],
      tableHeight: '100%',
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0
      },
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0
      },
      graphyList: {
        // 基板配置
        basilarConfig: {
          topX: 35,
          topY: 20,
          offsetX: 0,
          offsetY: 0,
          goldenColor: 'yellow', //Gold  颜色
          goldenColorPoint: 'yellow', //Gold 点  颜色
          targetColor: 'white', //target  颜色
          targetColorPoint: 'white', //target 点 颜色
          rectColorLeft: 'pink', //矩形左上角顶点  颜色
          rectColorRight: 'red', //矩形右下角顶点  颜色
          basilarColorLeft: 'white', //基板左上角顶点  颜色
          basilarColorRight: 'white', //基板右下角顶点  颜色
          width: 560, //默认宽度
          height: 530, //默认高度
          zoom: 100, //默认缩放比例
        },
        goldenSet: {
          GoldrectList: [],
          goldenList: [],
        },
        targetSet: {
          targetRectList: [],
          vlineList: [],
        },
      }
    }
  },
  mounted(){
    this.$nextTick(()=>{
      //清空画板数据
      this.$refs.svgDraw.clear();

      //加载弹窗画板数据和表格数据
      //初始化“参数比较结果”表格的数据
      this.initParaCheckHist(this.timeKey);
      //初始化“坐标比较结果”表格的数据
      this.initCoordinateCheckHist(this.timeKey,this.recipeId,this.eqpId);
      //初始化“WB焊线图”的数据
      if(!!this.timeKey){  
        this.initRecipeWireCompareData(this.timeKey,this.recipeId,this.eqpId);
      }else{
        this.initManualCompareData(this.wireM,this.rectM)
      } 
    });    
  },
  methods:{
    scaleUp(){
      this.graphyList.basilarConfig.zoom+=5;
    },
    scaleDown(){
        this.graphyList.basilarConfig.zoom-=5;
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      if(!!this.timeKey){
        this.initParaCheckHist(this.timeKey);
      }else{
        let pageStart = ( currentPage - 1 ) * pageSize
        let pageEnd = pageStart + pageSize      
        this.paraCheckData = this.paraHistM.slice(pageStart, pageEnd)
        this.tablePage.totalResult = this.paraHistM.length
      } 
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage
      this.tablePage1.pageSize = pageSize
      if(!!this.timeKey){
        this.initCoordinateCheckHist(this.timeKey,this.recipeId,this.eqpId);
      }else{
        let pageStart = ( currentPage - 1 ) * pageSize
        let pageEnd = pageStart + pageSize      
        this.coordinateCheckData = this.wireM.slice(pageStart, pageEnd)
        this.tablePage1.totalResult = this.wireM.length
      } 
    },
    //初始化“参数比较结果”表格的数据
    async initParaCheckHist(timeKey){
      if(!!timeKey){
        const {data} = await this.$api.rms.GetRecipeParamCheckHist(timeKey,this.tablePage.currentPage,this.tablePage.pageSize);
        if(!data.IsOk){
            this.$show.openWarning(data.Msg)
            return;
        } 
        this.paraCheckData = data.List
        this.tablePage.totalResult = data.RecordsTotal
      }else{
        let pageStart = ( this.tablePage.currentPage - 1 ) * this.tablePage.pageSize
        let pageEnd = pageStart + this.tablePage.pageSize      
        this.paraCheckData = this.paraHistM.slice(pageStart, pageEnd)
        this.tablePage.totalResult = this.paraHistM.length
      } 
    },
    //初始化“坐标比较结果”表格的数据
    async initCoordinateCheckHist(timeKey,recipeId,eqpId){
      if(!!timeKey){
        const {data} = await this.$api.rms.GetRecipeCoordinateCheck(timeKey,eqpId,recipeId,this.tablePage1.currentPage,this.tablePage1.pageSize);
        if(!data.IsOk){
            this.$show.openWarning(data.Msg)
            return;
        } 
        this.coordinateCheckData = data.List;
        this.tablePage1.totalResult = data.RecordsTotal
      }else{
        let pageStart = ( this.tablePage1.currentPage - 1 ) * this.tablePage1.pageSize
        let pageEnd = pageStart + this.tablePage1.pageSize     
        this.coordinateCheckData = this.wireM.slice(pageStart, pageEnd)
        this.tablePage1.totalResult = this.wireM.length
      } 
    },
    //初始化“WB焊线图”的数据
    async initRecipeWireCompareData(timeKey,recipeId,eqpId){
      const {data} = await this.$api.rms.GetRecipeWireCompareData(timeKey,eqpId,recipeId);
      this.doRecipeCompareData(data);
    },
    //初始化PPC手动校验的数据
    async initManualCompareData(wireM,rectM){
      const {data} = await this.$api.rms.DoRecipeManualCompareData(wireM,rectM); 
      this.doRecipeCompareData(data);  
    },
    doRecipeCompareData(data) {
      let goldenWire=data.Golden_ds['WIRE'].map((item) => {
        return {
          WIRE_ID: item['WIRE_ID'],
          COLOR: item['COLOR'],
          START_PLATE_ID: '',
          START_ATTRIBUTE: item['START_ATTRIBUTE'],
          START_BOND_ID: '',
          fromX: item['START_X'],
          fromY: item['START_Y'],
          END_PLATE_ID: '',
          END_ATTRIBUTE: item['END_ATTRIBUTE'],
          END_BOND_ID: '',
          toX: item['END_X'],
          toY: item['END_Y'],
          PARAMETER_GROUP_ID: '',
          COMPARE_COUNT: item['COMPARE_COUNT'],
        };
      });
      this.$set(this.graphyList.goldenSet, "goldenList", goldenWire);

      let goldenRect=data.Golden_ds['PLATE_ALIGN_POINT'].map((item) => {
        return {
          COLOR: item['COLOR'],
          fromX: item['ALIGN_X1'],
          fromY: item['ALIGN_Y1'],
          toX: item['ALIGN_X2'],
          toY: item['ALIGN_Y2']
        };
      });
      this.$set(this.graphyList.goldenSet, "GoldrectList", goldenRect);

      let targetWire=data.Current_ds['WIRE'].map((item) => {
        return {
          WIRE_ID: item['WIRE_ID'],
          COLOR: item['COLOR'],
          START_PLATE_ID: '',
          START_ATTRIBUTE: item['START_ATTRIBUTE'],
          START_BOND_ID: '',
          fromX: item['START_X'],
          fromY: item['START_Y'],
          END_PLATE_ID: '',
          END_ATTRIBUTE: item['END_ATTRIBUTE'],
          END_BOND_ID: '',
          toX: item['END_X'],
          toY: item['END_Y'],
          PARAMETER_GROUP_ID: '',
          COMPARE_COUNT: item['COMPARE_COUNT'],
        };
      });
      this.$set(this.graphyList.targetSet, "vlineList", targetWire);

      let targetRect=data.Current_ds['PLATE_ALIGN_POINT'].map((item, index) => {
        return {
          COLOR: item['COLOR'],
          fromX: item['ALIGN_X1'],
          fromY: item['ALIGN_Y1'],
          toX: item['ALIGN_X2'],
          toY: item['ALIGN_Y2']
        };
      });
      this.$set(this.graphyList.targetSet, "targetRectList", targetRect);

      const max1x=Math.max(...this.graphyList.goldenSet.GoldrectList.map(m => m.fromX));
      const max2x=Math.max(...this.graphyList.goldenSet.goldenList.map(m => m.fromX));
      const max3x=Math.max(...this.graphyList.targetSet.targetRectList.map(m => m.fromX));
      const max4x=Math.max(...this.graphyList.targetSet.vlineList.map(m => m.fromX));
      const max5x=Math.max(...this.graphyList.goldenSet.GoldrectList.map(m => m.toX));
      const max6x=Math.max(...this.graphyList.goldenSet.goldenList.map(m => m.toX));
      const max7x=Math.max(...this.graphyList.targetSet.targetRectList.map(m => m.toX));
      const max8x=Math.max(...this.graphyList.targetSet.vlineList.map(m => m.toX));
      const maxx=Math.max(max1x, max2x, max3x, max4x, max5x, max6x, max7x, max8x);

      const min1x=Math.min(...this.graphyList.goldenSet.GoldrectList.map(m => m.fromX));
      const min2x=Math.min(...this.graphyList.goldenSet.goldenList.map(m => m.fromX));
      const min3x=Math.min(...this.graphyList.targetSet.targetRectList.map(m => m.fromX));
      const min4x=Math.min(...this.graphyList.targetSet.vlineList.map(m => m.fromX));

      const min5x=Math.min(...this.graphyList.goldenSet.GoldrectList.map(m => m.toX));
      const min6x=Math.min(...this.graphyList.goldenSet.goldenList.map(m => m.toX));
      const min7x=Math.min(...this.graphyList.targetSet.targetRectList.map(m => m.toX));
      const min8x=Math.min(...this.graphyList.targetSet.vlineList.map(m => m.toX));

      const minx=Math.min(min1x, min2x, min3x, min4x, min5x, min6x, min7x, min8x);

      //const w = maxx-minx+20;
      const offsetW = 20;
      const w = minx>maxx? 0:maxx+offsetW;

      const max1y=Math.max(...this.graphyList.goldenSet.GoldrectList.map(m => m.fromY));
      const max2y=Math.max(...this.graphyList.goldenSet.goldenList.map(m => m.fromY));
      const max3y=Math.max(...this.graphyList.targetSet.targetRectList.map(m => m.fromY));
      const max4y=Math.max(...this.graphyList.targetSet.vlineList.map(m => m.fromY));
      const max5y=Math.max(...this.graphyList.goldenSet.GoldrectList.map(m => m.toY));
      const max6y=Math.max(...this.graphyList.goldenSet.goldenList.map(m => m.toY));
      const max7y=Math.max(...this.graphyList.targetSet.targetRectList.map(m => m.toY));
      const max8y=Math.max(...this.graphyList.targetSet.vlineList.map(m => m.toY));
      const maxy=Math.max(max1y, max2y, max3y, max4y, max5y, max6y, max7y, max8y);

      const min1y=Math.min(...this.graphyList.goldenSet.GoldrectList.map(m => m.fromY));
      const min2y=Math.min(...this.graphyList.goldenSet.goldenList.map(m => m.fromY));
      const min3y=Math.min(...this.graphyList.targetSet.targetRectList.map(m => m.fromY));
      const min4y=Math.min(...this.graphyList.targetSet.vlineList.map(m => m.fromY));
      const min5y=Math.min(...this.graphyList.goldenSet.GoldrectList.map(m => m.toY));
      const min6y=Math.min(...this.graphyList.goldenSet.goldenList.map(m => m.toY));
      const min7y=Math.min(...this.graphyList.targetSet.targetRectList.map(m => m.toY));
      const min8y=Math.min(...this.graphyList.targetSet.vlineList.map(m => m.toY));

      const miny=Math.min(min1y, min2y, min3y, min4y, min5y, min6y, min7y, min8y);

      //const h = maxy-miny+20;
      const offsetH = 20;
      const h = miny>maxy? 0:maxy+offsetH;

      this.graphyList.basilarConfig.width=w>5000? w:5000;
      this.graphyList.basilarConfig.height=h>0? h:540;

      this.$refs.svgDraw.setGraphy(this.graphyList);
    }
  }
}
</script>

<style lang="scss" scoped>
/deep/ .el-divider--horizontal {
    margin: 0.6em 0;
}
/deep/ .vxe-icon--more{
    width: 2em;
}
</style>
