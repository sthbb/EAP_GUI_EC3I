<template>
  <!-- 新版的WaferMap编辑图 -->
  <div class="waferEdit">
    <div>
      <vxe-form ref="SearchFomrRef" title-align="left" title-width="auto" style="min-width: 1250px" :data="SearchFormData"
        @submit="handleSearch">
        <div style="display: flex; justify-content: space-between">
          <div>
            <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_waferId')" field="WAFER_ID" reset-value="">
              <vxe-input v-model="SearchFormData.WAFER_ID" style="width: 150px; min-width: 150px"
                :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_custId')" field="CUST_ID" reset-value="">
              <vxe-input v-model="SearchFormData.CUST_ID" style="width: 150px; min-width: 150px"
                :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </vxe-form-item>
          </div>
          <div>
            <vxe-form-item>
              <vxe-button type="submit">{{ $t("frm_item_query") }}</vxe-button>
              <vxe-button @click="handleReset">{{
                $t("btn_reset")
              }}</vxe-button>
            </vxe-form-item>
          </div>
        </div>
      </vxe-form>
    </div>
    <div style="margin-bottom: 20px;">
      <vxe-form :data="MyFormData" style="
                  padding: 0 0 0 5px;
                  width: 100%;
                  display: flex;
                  flex-direction: column;
                ">
        <el-row>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_waferId')" field="WAFER_ID">
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.WAFER_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_custId')" field="CUST_ID">
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.CUST_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_eqpId')" field="EQP_ID">
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.EQP_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wafer_rows')" field="ROWCT">
            <el-tag type="info" class="tag" style="min-width: 150px">{{
              MyFormData.ROWCT
            }}</el-tag>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wafer_colct')" field="COLCT">
            <el-tag type="info" class="tag" style="min-width: 150px">{{
              MyFormData.COLCT
            }}</el-tag>
          </vxe-form-item>
        </el-row>
        <el-row>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_lotId')" field="LOT_ID">
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.LOT_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')" field="FNLOC">
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.FNLOC }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_devuceId')" field="DEVICE_ID">
            <template v-slot>
              <el-tooltip :disabled="disabled" :content="MyFormData.DEVICE_ID" placement="bottom" effect="light"
                v-if="MyFormData.DEVICE_ID != undefined">
                <el-tag type="info" class="tag">{{
                  MyFormData.DEVICE_ID
                }}</el-tag>
              </el-tooltip>
              <el-tag type="info" class="tag" v-else>{{
                MyFormData.DEVICE_ID
              }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_prdCt')" field="PRDCT">
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.PRDCT }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_wafer_lotLinkWafer_eventTime')" field="EVENT_TIME">
            <template v-slot>
              <el-tag type="info" class="tag">{{
                MyFormData.EVENT_TIME
              }}</el-tag>
            </template>
          </vxe-form-item>
        </el-row>
        <el-row>
          <vxe-form-item v-if="editing" class="vxe-frm-item" size="middle" :title="$t('frm_item_strip_edit_defectCode')">
            <vxe-select v-model="targetCode" style="width: 85px" @change="()=>$refs.waferMapEdit && $refs.waferMapEdit.clearSelectDies()">
              <vxe-option v-for="item in modifyCode" :key="item.value" :value="item.value"
                :label="item.label"></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item v-if="!editing">
            <template v-slot>
              <vxe-button type="button" status="primary" icon="fa fa-edit" :content="$t('tb_menu_edit')"
                @click="ConfigUpdate"></vxe-button>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" v-if="editing">
            <template v-slot>
              <vxe-button type="button" status="info" icon="fa fa-repeat" :content="$t('frm_item_strip_edit_restore')"
                @click="handleResetEdit"></vxe-button>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" v-if="editing">
            <template v-slot>
              <vxe-button type="button" status="success" icon="fa fa-save" :content="$t('frm_item_strip_edit_save')"
                @click="handleSubmitEdit"></vxe-button>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_wafer_history_rowCt')" v-if="editing">
            <template v-slot>
              <vxe-input v-model="selectedBin.x" type="number" min="1" style="width: 100px"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_wafer_lotLinkWafer_colCt')" v-if="editing">
            <template v-slot>
              <vxe-input v-model="selectedBin.y" type="number" min="1" style="width: 100px"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item v-if="editing">
            <vxe-button type="button" status="primary" :content="$t('frm_item_strip_trace_preview')"
              @click="queryPosition"></vxe-button>
          </vxe-form-item>
          <vxe-form-item field="ROULE_ID" :title="$t('frm_item_rouleid')" v-if="editing">
            <vxe-select v-model="ToolsFormData.ROULE_ID" style="width: 120px; min-width: 120px; margin-right: 10px"
              size="middle">
              <vxe-option :label="$t('colorset_default')" value=""></vxe-option>
              <vxe-option v-for="item in filteredColorList(colorList)" :key="item" :label="item"
                :value="item"></vxe-option>
            </vxe-select>
            <vxe-button 
              type="button" 
              status="success" 
              @click="()=>showModelColor = true">
              {{ $t("tg_cubmit_color") }}
            </vxe-button>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" title="X">
            <template v-slot>
              <vxe-input v-model="wafer.x" style="width: 100px" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" title="Y" >
            <template v-slot>
              <vxe-input v-model="wafer.y" style="width: 100px" disabled></vxe-input>
            </template>
          </vxe-form-item>
        </el-row>
      </vxe-form>
    </div>
    <WaferMap ref="waferMapEdit" 
      :isEdit="true" 
      :isCross="false" 
      :wafermapdata="WaferMapData" 
      :isTrace="true" 
      :isMultiple="!!(editing && targetCode)" 
      :isFrameSelection="!!(editing && targetCode)" 
      :selectDies="OptRecord || []"
      @dieclick="PointClick" 
      @dbClick="dbClick" 
      @frameSelect="(dies)=>{editDie(dies)}" 
      @rightClick="OptRecord = []" 
      @deleteDie="data=>OptRecord=data">
    </WaferMap>

    <!-- 弹框确认binColor的精确程度-->
    <vxe-modal v-model="showModelColor"
      type="confirm"
      :title="$t('mu_wmc_bin')"
      destroy-on-close
      :esc-closable="true"
      :showFooter="true"
      :loading="submitColorLoading"
      :before-hide-method="beforeHideMethod"
      @confirm="confirmEvent">
      <template v-slot>
        <vxe-form>
          <vxe-form-item title="binColor的精确程度">
            <vxe-radio-group v-model="binColorToType">
            <vxe-radio label="Wafer" content="Wafer"></vxe-radio>
            <vxe-radio label="Lot" content="Lot"></vxe-radio>
          </vxe-radio-group>
          </vxe-form-item>
        </vxe-form>        
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import WaferMap from "@/component/xwafer/rawcanvas/Wafer.vue";
let MapAppEdit = null;
export default {
  name: "WaferMapEdit",
  components: { WaferMap },
  data() {
    return {
      showModelColor: false,
      submitColorLoading: false,
      binColorToType: 'Lot',

      //是否处于编辑状态
      editing: false,
      disabled: false,
      //#region 1.页面数据
      colorList: [], //颜色规则的List
      colorRule: {
        //当前的颜色规则
        rightColor: 0x00cc00,
        faultColor: 0xff0000,
        defaultColor: 0xffffff,
      },
      //展示数据
      MyFormData: {},

      //Map图数据
      WaferMapData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      },
      //操作步骤
      OptRecord: [],
      //#endregion

      //#region 表单
      SearchFormData: {
        WAFER_ID: this.GLOBAL.waferEdit_waferId,
        CUST_ID: this.GLOBAL.waferEdit_custId,
      },
      EditForm: {
        WaferX: 0,
        WaferY: 0,
        EditData: "1",
      },
      //#endregion

      //#region 2.状态控制
      isEditShow: true, //是否显示编辑对话框
      EditModalMode: "default",
      //#endregion

      //#region 3.规则
      SearchRules: {
        WAFER_ID: [{ required: true, message: this.$t("waferid_must") }],
        CUST_ID: [{ required: true, message: this.$t("custid_must") }],
      },
      //#endregion
      modifyCode: undefined,
      targetCode: undefined,
      goodCodes: undefined,
      nullBinCode: undefined,
      //追溯坐标输入
      selectedBin: {
        x: "",
        y: "",
      },
      ToolsFormData: {
        ROULE_ID: "", //颜色的规则
      },
      wafer:{
        x:null,
        y:null
      }
    };
  },
  watch: {
    "ToolsFormData.ROULE_ID": {
      handler(newVal, oldVal) {
        if(!!newVal){
          this.setBinCodeSettings(newVal)
        }
      }
    }
  },
  destroyed() {
    if (MapAppEdit !== null) {
      MapAppEdit.destroy({ children: true, texture: true, baseTexture: true });
      MapAppEdit = null;
    }
  },
  methods: {
    filteredColorList(colorList) {//过滤并去重
      return Array.from(new Set(this.$utils.toArray(colorList).map(v=>{return !!v && v['ROULE_ID']})))
    },
    getBinCodeSettings(lotId,waferId,waferVersion,custId) {
      this.$api.waferBinCodeSettings.getWaferColor(lotId,waferId,waferVersion,custId)
          .then((res) => {
              if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
              }
              this.colorList = res.data.List
              const ruleIdList = this.filteredColorList(res.data.List)
              const colorSetted = [...ruleIdList][0]
              if(!!colorSetted){
                this.ToolsFormData.ROULE_ID = colorSetted
                this.setBinCodeSettings(colorSetted)
              }
          })
    },
    setBinCodeSettings(ruleId){
      const binSettings = this.$utils.toArray(this.colorList).filter(v=> ruleId === v['ROULE_ID'])
      //
      const binGoodSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'GOOD_DIE_SET')
      this.WaferMapData.goodBin = binGoodSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      this.WaferMapData.goodColor = binGoodSettings[0]['BIN_COLOR']
      //
      const binBlankSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'BLANK_DIE_SET')
      this.WaferMapData.nullBin = binBlankSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      //
      let extraBinArr = binSettings.filter(v=>v['CODE_TYPE'].startsWith('OTHER_DIE_SET'))
                                                .map((v,index)=>{
                                                  return { 
                                                    extraBin: v['BIN_CODE'].split(','), 
                                                    extraColor: v['BIN_COLOR']
                                                  }
                                                })
      this.$set(this.WaferMapData,'extraBinArr',extraBinArr)
    },
    async getData() {
      if (this.SearchFormData.WAFER_ID.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_001")); //"请输入查询的芯片型号"
        return;
      }
      if (this.SearchFormData.CUST_ID.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_002")); //"请输入查询的客户代码"
        return;
      }
      
      //查询WaferMap信息
      const res = await this.$api.WaferMap.QueryTopN(
        this.SearchFormData.WAFER_ID,
        this.SearchFormData.CUST_ID
      );
      if (res.data.list.length === 0) {
        this.clearWafer();
        this.MyFormData = {};
        this.$show.openFailed(this.$t("tb_no_data"));
        return;
      }
      //查询该客户BIN颜色设置
      this.getBinCodeSettings(res.data.list[0].LOT_ID, 
                              res.data.list[0].WAFER_ID, 
                              res.data.list[0].VERSION,
                              res.data.list[0].CUST_ID)
      //记录wafer信息
      this.WaferMapData = {
        waferid: res.data.list[0].WAFER_ID,
        row: res.data.list[0].ROWCT,
        column: res.data.list[0].COLCT,
        sourceText: res.data.list[0].BIN_LIST,
        nullBin: res.data.waferNullCode.split(","),
        goodBin: res.data.waferGoodCode.split(","),
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      };
      this.modifyCode = res.data.lstCodes.map((item) => {
        return { id: item, value: item, label: item };
      });
      this.nullBinCode = res.data.waferNullCode.split(",");
      this.goodCodes = res.data.waferGoodCode.split(",");
      //去掉过大的数据
      delete res.data.list[0].BIN_LIST;
      this.MyFormData = res.data.list[0];
      this.OptRecord = [];
    },

    //#endregion0000

    //#region 事件处理

    handleSearch() {
      this.getData();
    },
    //重置表单
    handleReset() {
      this.editing = false;
      MapAppEdit = null;
      this.MyFormData = {};
      this.OptRecord = [];
      this.clearWafer();

      this.$refs.SearchFomrRef.reset();
    },
    //提交修改
    async handleSubmitEdit() {
      //取消编辑状态
      this.editing = false;
      if (this.OptRecord.length === 0) {
        this.$show.openWarning(this.$t("no_changes")); //"没有做任何更改"
        return;
      }
      let new_BIN_LIST = this.$binListUtils.formatBinListToArray(this.WaferMapData.sourceText)
      this.OptRecord.forEach((item) => {
        new_BIN_LIST[item.index * 1] = item.targetCode
      })

      //计算良品颗数
      let waferGoodCodeArr = this.WaferMapData.goodBin||[]
      let goodDieArr = new_BIN_LIST.filter(v=>waferGoodCodeArr.includes(v))
      this.MyFormData.PRDCT = (goodDieArr && goodDieArr.length)||0

      const submitData = {
        ...this.MyFormData,
        BIN_LIST: this.$binListUtils.formatBinListToStr(new_BIN_LIST),
      };
      const resp = await this.$api.WaferMap.WaferMapWaferMapViewEdit(
        submitData
      );
      if (resp.data.IsOk) {
        this.$show.saveSuccess();
        this.OptRecord = [];
        this.clearWafer();
        this.getData();
      } else {
        this.$show.openWarning(this.$t("Edit_failed"));
      }
      //重置targetCode
      this.targetCode = undefined;
    },

    //重置修改
    handleResetEdit() {
      this.OptRecord = [];
      this.clearWafer();
      this.getData();
      //重置targetCode
      this.targetCode = undefined;
    },

    //配置开始改编为修改状态
    ConfigUpdate() {
      if ((this.WaferMapData.sourceText ?? "").trim() === "") {
        this.$show.openWarning(this.$t("tb_query_wafer")); //"请查询出需要修改的wafer"
        return;
      }
      this.editing = true;
     
      //重置targetCode
      this.targetCode = undefined;
    },

    //#region 与子组件的交互
    PointClick(picDiePos) {
      this.wafer = {
        x: picDiePos.relativeOriginDie.dieX,
        y: picDiePos.relativeOriginDie.dieY,
      }
      this.editDie([{dieX:picDiePos.dieOriginPos.dieX,dieY:picDiePos.dieOriginPos.dieY,index:picDiePos.index}])
    },
    //选中Die
    editDie(dies=[]){
      if (!this.editing || !this.targetCode) {
        return;
      }
      // if (this.targetCode === this.WaferMapData.sourceText[picDiePos.index]) {
      //   this.$show.openWarning(this.$t("tb_data_wafer_same"));
      //   return;
      // }
      let targetColor = null;
      if (this.WaferMapData.goodBin.indexOf(this.targetCode) > -1) {
        targetColor = this.WaferMapData.goodColor ?? "#00cc00";
      } else if (this.nullBinCode === this.targetCode) {
        targetColor = "#ffffff";
      } else {
        targetColor = this.WaferMapData.badColor ?? "#ff0000";
      }
      dies.forEach(die=>{
        die.targetCode = this.targetCode;
        this.$refs.waferMapEdit.setDieColor(
          die.dieX,
          die.dieY,
          targetColor,
          "#000000"
        );
        this.OptRecord.push(die);
      })
    },
    dbClick(picDiePos) {
      console.log(this.OptRecord, "jiu");
      const isSelected = this.OptRecord.filter(v=>v.index === picDiePos.index).length > 0
      if(!isSelected){ //没有框选过
        return
      }
      let targetColor = null;
      if (
        this.WaferMapData.goodBin.indexOf(
          this.WaferMapData.sourceText[picDiePos.index]
        ) > -1
      ) {
        targetColor = this.WaferMapData.goodColor ?? "#00cc00";
      } else if (
        this.nullBinCode === this.WaferMapData.sourceText[picDiePos.index]
      ) {
        targetColor = "#ffffff";
      } else {
        targetColor = this.WaferMapData.badColor ?? "#ff0000";
      }
      this.$refs.waferMapEdit.setRawDieColor(
        picDiePos.dieX,
        picDiePos.dieY,
        targetColor
      );
      let temData = this.OptRecord.filter(item => item.index != picDiePos.index);
      this.OptRecord = temData;
    },
    //#endregion
    //Die预览
    queryPosition() {
      if (this.selectedBin.x === "") {
        this.$show.openWarning(this.$t("tb_enter_rows"));
        return;
      }
      if (this.selectedBin.y === "") {
        this.$show.openWarning(this.$t("tb_entering_cols"));
        return;
      }
      let dieOriginPos = {
        dieX: this.selectedBin.x * 1 - 1,
        dieY: this.selectedBin.y * 1 - 1,
      };
      this.$refs.waferMapEdit.setPrePositionShow(dieOriginPos);
    },
    //清空wafer图
    clearWafer() {
      this.WaferMapData = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      };
      this.$refs.waferMapEdit.resetWafer()
    },
    //切换图的颜色
    handleChangeWaferMap(binColorToType) {
      let binColorObj ={
        'binColorWafer': [{
          WAFER_ID: this.MyFormData.WAFER_ID,
          WAFER_VERSION: this.MyFormData.VERSION,
          CUST_ID: this.MyFormData.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID
        }],
        'binColorLot': [{
          LOT_ID: this.MyFormData.LOT_ID,
          CUST_ID: this.MyFormData.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID
        }]
      } 
      switch(binColorToType){
        case 'Wafer':
          this.$api.waferBinCodeSettings.saveOrUpdateBinColorWafer(binColorObj)
              .then((res)=>{
                if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
                }
                this.handleResetEdit()
              })
          break;
        default:
          this.$api.waferBinCodeSettings.saveOrUpdateBinColorLot(binColorObj)
              .then((res)=>{
                if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
                }
                this.handleResetEdit()
              })
          break;
      }
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
      this.binColorToType = 'Lot'
    }, 
    confirmEvent({ type, $modal, $event }){
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true
      
      this.submitColorLoading = true
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false

        //提交wafermap颜色设置
        this.handleChangeWaferMap(this.binColorToType)

        //手动关闭弹窗
        $modal.close(type)

        this.submitColorLoading = false
        resolve(this.submitColorLoading)
      })
    }
  }
}
</script>

<style scoped>
.EditModel_Header {
  display: flex;
  justify-content: space-between;
  width: 100%;
}

.vxeinput {
  width: 110px;
  min-width: 110px;
  margin-left: 5px;
}

.vxeinput1 {
  width: 80px;
  min-width: 80px;
  margin-left: 5px;
}

.tag {
  min-width: 150px;
  max-width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
}

.waferEdit {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-width: 1250px;
}
</style>
