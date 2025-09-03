<template>
  <el-container style="background-color:white">
    <el-aside width="40%" style="border-right: 1px solid #E2DEE3;">
      <el-row style="margin: 10px;height:auto; min-height: 40px;">
        <el-col :span="5">
          <h5 style="float:left;position:absolute: top:80%;">PPC履历</h5>
        </el-col>
        <el-col :span="19">
          <div>
            <vxe-button content="ORG"></vxe-button>
            <vxe-button content="Golden Off"></vxe-button>
            <vxe-button content="Target Off" style="margin-right:5px"></vxe-button>
            <vxe-button content="Wire Off"></vxe-button>
          </div>
        </el-col>
      </el-row>

      <el-row class="border_top">
        <div style="height:calc(98vh - 285px);width:97%;background-color: black;margin: 10px auto 10px auto;"></div>
      </el-row>

      <el-row class="border_top" style="height:80px">
        <vxe-form :data="formData">
          <vxe-form-item title="Pad Tolerance(mils):">
            <vxe-input v-model="formData.data1" style="width:100px"></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="Lead Tolerance(mils):">
            <vxe-input v-model="formData.data2" style="width:100px"></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="Compare Result"></vxe-form-item>
        </vxe-form>
      </el-row>
      
    </el-aside>
    <el-main width="60%">
      <template>
        <el-tabs v-model="activeName">
          <el-tab-pane label="参数比较结果" name="paraCheck">
            <vxe-table :data="paraCheckData" :column-config="{minWidth:'100px'}" :height="tableHeight" border resizable>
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
          </el-tab-pane>
          <el-tab-pane label="坐标比较结果" name="coordinateCheck">
            <vxe-table :data="coordinateCheckData" :column-config="{minWidth:'120px'}" :height="tableHeight" border>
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
          </el-tab-pane>
        </el-tabs>
      </template>
    </el-main>
  </el-container>
</template>

<script>
export default ({
  name:'wireCheckResult',
  props:{
    wireData:{
      type:Array,
    },
    Golden_ds:{
      type:Array,
    },
    Current_ds:{
      type:Array,
    },
    wireOff:{
      type:Boolean,
      default:false,
    },
    IsPadOnly:{
      type:Boolean,
      default:false,
    },
    currentDisplayType:{
      type:Number,
      default:0,
    },
    recipeType:{
      type:String,
    },
    type:{
      type:String,
    },
    eqpId:{
      type:String,
    },
    recipeId:{
      type:String,
    },
    timeKey:{
      type:String
    }
  },
  data(){
    return {
      formData:{
        data1:'',
        data2:'',
        data3:'',
      },
      activeName:'paraCheck',
      paraCheckData:[],
      coordinateCheckData:[],
      tableHeight:window.innerHeight - 240,
    }
  },

  mounted(){
    this.$nextTick(()=>{
      this.initParaCheckHist(this.timeKey);
      this.initCoordinateCheckHist(this.timeKey,this.recipeId,this.eqpId);
    });
    window.onresize = ()=>{
      this.tableHeight = window.innerHeight - 240
    }
  },
  methods:{
   
    //初始化“参数比较结果”表格的数据
    async initParaCheckHist(timeKey){
      const {data} = await this.$api.rms.GetRecipeParamCheckHist(timeKey);
      this.paraCheckData = data
    },
    //初始化“坐标比较结果”表格的数据
    async initCoordinateCheckHist(timeKey,recipeId,eqpId){
      const {data} = await this.$api.rms.GetRecipeCoordinateCheck(timeKey,eqpId,recipeId);
      this.coordinateCheckData = data;
    }
  }
})
</script>

<style lang="scss" scoped>
.float_right{
  float: right;
}
.border_top{
  border-top: 1px solid #E2DEE3;
}
.div_height{
  height: auto !important;
}
</style>
