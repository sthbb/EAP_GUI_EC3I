<template>
  <!-- 新版的WaferMap预览  -->
  <div
    style="
      min-width: 1250px;
      flex-direction: column;
      display: flex;
      height: 100%;
    "
  >
    <div style="">
      <vxe-form
        ref="SearchFomrRef"
        title-width="auto"
        title-align="left"
        :data="SearchFormData"
        @submit="handleSearch"
      >
        <div style="display: flex; justify-content: space-between">
          <div>
            <vxe-form-item
              :title="$t('tb_strip_trace_waferId')"
              field="WAFER_ID"
              reset-value=""
            >
              <vxe-input
                v-model="SearchFormData.WAFER_ID"
                style="width: 150px; min-width: 100px"
                :placeholder="$t('tg_placeholder_input')"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('tb_wafer_lotLinkWafer_custId')"
              field="CUST_ID"
              reset-value=""
            >
              <vxe-input
                v-model="SearchFormData.CUST_ID"
                style="width: 100px; min-width: 100px"
                :placeholder="$t('tg_placeholder_input')"
              ></vxe-input>
            </vxe-form-item>
          </div>
          <div>
            <vxe-form-item>
              <vxe-button type="submit" status="primary">{{
                $t("frm_item_query")
              }}</vxe-button>
              <!-- <vxe-button @click="handleReset">{{
                $t("btn_reset")
              }}</vxe-button> -->
            </vxe-form-item>
          </div>
        </div>
      </vxe-form>
    </div>
    <div>
      <vxe-form :data="MyFormData" style="padding: 0 0 0 5px; width: 100%">
        <el-row>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_waferId')"
            field="WAFER_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.WAFER_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_custId')"
            field="CUST_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.CUST_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_eqpId')"
            field="EQP_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.EQP_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wafer_rows')" field="ROWCT">
            <el-tag type="info" class="tag">{{ MyFormData.ROWCT }}</el-tag>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wafer_colct')" field="COLCT">
            <el-tag type="info" class="tag">{{ MyFormData.COLCT }}</el-tag>
          </vxe-form-item>
        </el-row>
        <el-row>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_lotId')"
            field="LOT_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.LOT_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_devuceId')"
            field="DEVICE_ID"
          >
            <template v-slot>
              <el-tooltip
                :disabled="disabled"
                :content="MyFormData.DEVICE_ID"
                placement="bottom"
                effect="light"
                v-if="MyFormData.DEVICE_ID != undefined"
              >
                <el-tag type="info" class="tag">{{
                  MyFormData.DEVICE_ID
                }}</el-tag>
              </el-tooltip>
              <el-tag type="info" class="tag" v-else>{{
                MyFormData.DEVICE_ID
              }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
            field="FNLOC"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.FNLOC }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_prdCt')"
            field="PRDCT"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.PRDCT }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_eventTime')"
            field="EVENT_TIME"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{
                MyFormData.EVENT_TIME
              }}</el-tag>
            </template>
          </vxe-form-item>
        </el-row>
      </vxe-form>
    </div>
    <div>
      <el-row
        style="display: flex; align-items: center; background-color: white"
        v-if="WaferMapData.sourceText != ''"
      >
        <div style="width: 100%">
          <vxe-form
            title-align="left"
            title-width="auto"
            title-colon
            :data="RotateForm"
          >
            <vxe-form-item field="ROULE_ID" :title="$t('frm_item_rouleid')">
              <vxe-select
                v-model="ToolsFormData.ROULE_ID"
                style="width: 120px; min-width: 120px; margin-right: 10px"
                size="middle">
                <vxe-option :label="$t('colorset_default')" value=""></vxe-option>
                <vxe-option
                  v-for="item in filteredColorList(colorList)"
                  :key="item"
                  :label="item"
                  :value="item">
                </vxe-option>
              </vxe-select>
              <vxe-button
                type="button"
                status="success"
                @click="()=>showModelColor = true">
                {{ $t("tg_cubmit_color") }}
              </vxe-button>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-select v-model="RotateForm.angle">
                <vxe-option
                  v-for="(item, index) in AngleList"
                  :key="index"
                  :label="item.label"
                  :value="item.value"
                >
                </vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-button @click="handleRotate" status="primary">{{
                $t("btn_Rotate")
              }}</vxe-button>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-button @click="handleRotateDataOut" status="success">{{
                $t("btn_export")
              }}</vxe-button>
            </vxe-form-item>
          </vxe-form>
        </div>
      </el-row>
    </div>

    <div style="margin-top: 20px; flex: auto;overflow: hidden;">
      <WaferMap
        :isCross="true"
        ref="waferMap"
        :wafermapdata="WaferMapData"
        :isTrace="true"
        :interactive="true"
        :isShowLocation="true"
        :waferAngle="rotateAngle"
        @handleRotateOutShow="handleRotateOutShow"
      />
    </div>

    <!-- 弹框确认导出Wafer数据-->
    <vxe-modal
      :title="$t('tb_wafer_export')"
      show-zoom
      width="70%"
      height="90%"
      resize
      position="center"
      :fullscreen="false"
      :destroy-on-close="true"
      v-model="exportModalFlg"
    >
      <div style="height: 100%; display: flex; flex-direction: column">
        <div style="display: flex; justify-content: flex-end; padding: 20px 0">
          <vxe-button @click="handleExportHide">{{
            $t("tb_close_window")
          }}</vxe-button>
          <vxe-button @click="handleExport" icon="fa fa-download">{{
            $t("tb_data_download")
          }}</vxe-button>
        </div>
        <div style="flex: auto">
          <vxe-textarea v-model="textResult" style="height: 100%">
          </vxe-textarea>
        </div>
      </div>
    </vxe-modal>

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
import WaferMap from "../../component/xwafer/rawcanvas/Wafer.vue";
let MapAppRotate = null;
export default {
  name: "WaferMapPreView",
  components: { WaferMap },
  data() {
    return {
      showModelColor: false,
      submitColorLoading: false,
      binColorToType: 'Lot',

      colorList: [], //颜色规则的List
      ToolsFormData: {
        ROULE_ID: "", //颜色的规则
      },
      disabled: false,
      //#region 1.页面数据
      //Map图数据
      WaferMapData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        goodColor: null,
        badColor: null,
      },
      rotateAngle: 0,
      //#endregion
      MyFormData: {}, //展示数据
      //搜索表单
      SearchFormData: {
        // WAFER_ID: "A027147-01",
        // CUST_ID: "RC0394",
        WAFER_ID: "WGRYN011ESE3", 
        CUST_ID: "S0001",
      },
      RotateForm: {
        angle: 0,
      },
      AngleList: [
        //组件限制传0，会不旋转
        { value: 0, label: "0" },
        { value: 90, label: "90" },
        { value: 180, label: "180" },
        { value: 270, label: "270" },
      ],

      //#region 2.状态控制
      exportModalFlg: false,
      //#endregion

      //#region 4.其他
      app: null,
      textResult: "", //显示wafermap的原始输出
      //#endregion
    };
  },
  destroyed() {
    if (MapAppRotate !== null) {
      MapAppRotate.destroy({
        children: true,
        texture: true,
        baseTexture: true,
      });
      MapAppRotate = null;
    }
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
      if (!this.SearchFormData.WAFER_ID) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_001")); //"请输入查询的芯片型号"
        return;
      }
      if (!this.SearchFormData.CUST_ID) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_002")); //"请输入查询的客户代码"
        return;
      }
      const res = await this.$api.WaferMap.QueryTopN(
        this.SearchFormData.WAFER_ID,
        this.SearchFormData.CUST_ID
      );
      if (res.data.list.length === 0) {
        this.clearWafer();
        this.MyFormData = {};
        this.$show.openFailed(this.$t("tb_no_data"));
        return;
      } else {
        this.WaferMapData = {
          waferid: res.data.list[0].WAFER_ID,
          row: res.data.list[0].ROWCT,
          column: res.data.list[0].COLCT,
          sourceText: res.data.list[0].BIN_LIST,
          goodBin: res.data.waferGoodCode.split(","),
          isShowLoacation: true, //显示坐标
          goodColor: null,
          badColor: null,
        };
        delete res.data.list[0].BIN_LIST;

        this.RotateForm.angle = 0;
        this.MyFormData = { ...res.data.list[0] };
        this.getBinCodeSettings(res.data.list[0].LOT_ID,
                                res.data.list[0].WAFER_ID,
                                res.data.list[0].VERSION,
                                this.SearchFormData.CUST_ID)
      }
    },
    //#endregion
    //#region 处理事件
    handleSearch() {
      this.getData();
    },
    handleReset() {},
    //#region WaferMap 工具栏相关事件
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
              })
          break;
        default:
          this.$api.waferBinCodeSettings.saveOrUpdateBinColorLot(binColorObj)
              .then((res)=>{
                if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
                }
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
    },
    //处理Wafrt图的转角度问题
    async handleRotate() {
      this.rotateAngle = this.RotateForm.angle;
    },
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
  },
    //#endregion

    //#region 处理导出的方法
    //handleExportHide
    handleExportHide() {
      this.loading = true;
      this.exportModalFlg = false;
    },
    //导出
    handleExport() {
      var export_blob = new Blob([this.textResult]);
      var save_link = document.createElement("a");
      save_link.href = window.URL.createObjectURL(export_blob);
      save_link.download =
        this.MyFormData.WAFER_ID +
        "_" +
        new Date().Format("yyyy-MM-dd hh:mm:ss") +
        ".txt";
      var ev = document.createEvent("MouseEvents");
      ev.initMouseEvent(
        "click",
        true,
        false,
        window,
        0,
        0,
        0,
        0,
        0,
        false,
        false,
        false,
        false,
        0,
        null
      );
      save_link.dispatchEvent(ev);
      this.exportModalFlg = false;
    },
    //处理导出弹窗事件
    handleRotateDataOut() {
      this.$refs.waferMap.exportWaferData();
    },
    //显示出导出当前的数据 并且预览
    handleRotateOutShow(data) {
      let { LOT_ID, CUST_ID, WAFER_ID, EQP_ID, PRDCT, DEVICE_ID } =
        this.MyFormData;

      this.textResult = `TIME:${new Date().Format("yyyy-MM-dd hh:mm:ss")}
WAFER_ID:${WAFER_ID ?? ""}
CUST_ID:${CUST_ID ?? ""}
EQP_ID:${EQP_ID ?? ""}
LOT_ID:${LOT_ID ?? ""}
DEVICE_ID:${DEVICE_ID ?? ""}
COLCT:${data.column ?? 0} 
ROWCT:${data.row ?? 0}
FNLOC:${data.fnloc ?? 0}
PRDCT:${PRDCT ?? 0}
GoodBinCode: ${this.WaferMapData.goodBin ?? ["1"]}

${data.BIN_LIST}`;
      this.loading = false;
      this.exportModalFlg = true;
    },
  },
};
</script>

<style lang="scss" scoped>
.tag {
  width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
}
/deep/ .vxe-textarea--inner{
    white-space: nowrap;
}
</style>
