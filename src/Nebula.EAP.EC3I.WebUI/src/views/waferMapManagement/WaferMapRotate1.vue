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
    <div style="border-bottom: 2px solid #f0f0f0">
      <vxe-form
        ref="SearchFomrRef"
        title-width="auto"
        title-align="left"
        title-colon
        :data="SearchFormData"
        :valid-config="{ autoPos: true }"
        :rules="SearchRules"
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
                style="width: 100px; min-width: 100px"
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
              ></vxe-input>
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
    <div>
      <vxe-form
        title-width="auto"
        title-align="left"
        title-colon
        size="small"
        :data="MyFormData"
      >
        <div style="padding-left: 12px">
          <vxe-form-item
            :title="$t('tb_wafer_lotLinkWafer_waferId')"
            field="WAFER_ID"
          >
            <vxe-input
              readonly
              v-model="MyFormData.WAFER_ID"
              style="width: 100px; min-width: 100px; margin-left: 5px"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_wafer_lotLinkWafer_custId')"
            field="CUST_ID"
            style="margin-left: 13px"
          >
            <vxe-input
              readonly
              v-model="MyFormData.CUST_ID"
              style="width: 100px; min-width: 100px; margin-left: 5px"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
            field="FNLOC"
            style="margin-left: 13px"
          >
            <vxe-input
              readonly
              v-model="MyFormData.FNLOC"
              style="width: 80px; min-width: 80px; margin-left: 5px"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_strip_generate_columns')"
            field="COLCT"
          >
            <vxe-input
              readonly
              v-model="MyFormData.COLCT"
              style="width: 80px; min-width: 80px; margin-left: 5px"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item__devuceId')"
            field="DEVICE_ID"
            style="margin-left: 13px"
          >
            <vxe-input
              readonly
              v-model="MyFormData.DEVICE_ID"
              style="min-width: 170px; margin-left: 5px"
            ></vxe-input>
          </vxe-form-item>
        </div>
        <div
          style="display: flex; justify-content: flex-start; padding-left: 12px"
        >
          <div>
            <vxe-form-item
              :title="$t('frm_item_recipe_download_lotId')"
              field="LOT_ID"
            >
              <vxe-input
                readonly
                v-model="MyFormData.LOT_ID"
                style="width: 100px; min-width: 100px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_eqpId')"
              field="EQP_ID"
              style="margin-left: 13px"
            >
              <vxe-input
                readonly
                v-model="MyFormData.EQP_ID"
                style="width: 100px; min-width: 100px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('tb_wafer_lotLinkWafer_prdCt')"
              field="PRDCT"
              style="margin-left: 13px"
            >
              <vxe-input
                readonly
                v-model="MyFormData.PRDCT"
                style="width: 80px; min-width: 80px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_strip_generate_rows')"
              field="ROWCT"
            >
              <vxe-input
                readonly
                v-model="MyFormData.ROWCT"
                style="width: 80px; min-width: 80px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_wafer_lotLinkWafer_eventTime')"
              field="EVENT_TIME"
              style="margin-left: 13px"
            >
              <vxe-input
                readonly
                v-model="MyFormData.EVENT_TIME"
                style="width: 150px; min-width: 150px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_version')" field="VERSION">
              <vxe-input
                readonly
                v-model="MyFormData.VERSION"
                style="width: 60px; min-width: 60px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
          </div>
        </div>
      </vxe-form>
    </div>
    <div>
      <el-row
        v-if="WaferMapData !== undefined && WaferMapData.BIN_LIST.length > 0"
        style="display: flex; align-items: center; background-color: white"
      >
        <div style="width: 100%; padding-left: 12px">
          <vxe-form
            :data="ToolsFormData"
            title-align="left"
            title-width="auto"
            title-colon
            @submit="handleChangeWaferMap"
          >
            <div style="display: flex; justify-content: flex-start">
              <div>
                <vxe-form-item field="ROULE_ID" :title="$t('frm_item_rouleid')">
                  <vxe-select
                    v-model="ToolsFormData.ROULE_ID"
                    transfer
                    style="width: 120px; min-width: 120px"
                  >
                    <vxe-option
                      :label="$t('colorset_default')"
                      value=""
                    ></vxe-option>
                    <vxe-option
                      v-for="item in colorList"
                      :key="item.ROULE_ID"
                      :label="item.ROULE_ID"
                      :value="item.ROULE_ID"
                    ></vxe-option>
                  </vxe-select>
                </vxe-form-item>
                <vxe-form-item
                  field="FNLOC"
                  :title="$t('frm_item_fnloc')"
                  style="margin-left: -10px"
                >
                  <vxe-input
                    v-model="RotateForm.FNLOC"
                    type="number"
                    :controls="false"
                    readonly
                    style="width: 60px; min-width: 60px"
                  ></vxe-input>
                </vxe-form-item>
                <vxe-form-item field="hasGap" :title="$t('frm_item_hasGap')">
                  <vxe-checkbox v-model="ToolsFormData.hasGap"></vxe-checkbox>
                </vxe-form-item>
                <vxe-form-item
                  field="Size"
                  :title="$t('frm_item_Size')"
                  style="margin-left: -10px"
                >
                  <vxe-input
                    type="number"
                    v-model="ToolsFormData.Size"
                    min="2"
                    max="12"
                    style="width: 60px; min-width: 60px; margin-left: 5px"
                  ></vxe-input>
                </vxe-form-item>
              </div>
              <div style="margin-left: 25px">
                <vxe-form-item>
                  <vxe-button type="submit">{{ $t("btn_change") }}</vxe-button>
                </vxe-form-item>
                <vxe-form-item>
                  <vxe-button @click="handleRotate"
                    >{{ $t("btn_Rotate") }}90</vxe-button
                  >
                </vxe-form-item>
                <vxe-form-item>
                  <vxe-button @click="handleRotateOutShow">{{
                    $t("btn_export")
                  }}</vxe-button>
                </vxe-form-item>
              </div>
            </div>
          </vxe-form>
        </div>
      </el-row>
    </div>

    <div style="overflow: auto; flex: auto">
      <WaferMap
        :app="app"
        Model="Preview"
        mapId="WaferMapID"
        :setApp="setApp"
        :getApp="getApp"
        :WaferMapData="WaferMapData"
      />
    </div>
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
  </div>
</template>

<script>
import WaferMap from "../../component/WaferMap.vue";
let MapAppRotate = null;
export default {
  name: "WaferMapPreView",
  components: { WaferMap },
  data() {
    return {
      //#region 1.页面数据
      colorList: [], //颜色规则的List
      //Map图数据
      WaferMapData: {
        BAD_BIN: [],
        GOOD_BIN: [],
        NULL_BIN: [],
        rightColor: 0x00cc00,
        faultColor: 0xff0000,
        defaultColor: 0xffffff,
        row: 0,
        column: 0,
        BIN_LIST: [],
      },
      //#endregion
      MyFormData: {}, //展示数据
      //搜索表单
      SearchFormData: {
        WAFER_ID: "FUB193-03",
        CUST_ID: "LSN",
      },
      ToolsFormData: {
        Size: 6,
        hasGap: true,
        ROULE_ID: "", //颜色的规则
      },
      RotateForm: {
        degress: 0,
      },
      //#region 表单

      //#endregion

      //#region 2.状态控制
      exportModalFlg: false,
      //#endregion

      //#region 3.规则
      SearchRules: {
        WAFER_ID: [{ required: true, message: this.$t("waferid_must") }],
        CUST_ID: [{ required: true, message: this.$t("custid_must") }],
      },
      //#endregion

      //#region 4.其他
      app: null,
      textResult: "", //显示wafermap的原始输出
      //#endregion
    };
  },
  created() {
    this.reloadPage();
    this.getData(this);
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
  methods: {
    //#region 数据获取
    async initList() {
      const res = await this.$api.BIN_COLOR.Query("", "");
      console.log(res);
      if (res.data.IsOk === true) {
        this.colorList = res.data.data;
      } else {
        //错误
        this.$show.openFailed(this.$t("NETWORK_FAIL"));
      }
    },
    async getData(_this) {
      const res = await _this.$api.WaferMap2.QueryTopN(
        this.SearchFormData.WAFER_ID,
        this.SearchFormData.CUST_ID
      );
      if (res.data.list.length === 0) {
        _this.WaferMapData = {
          BAD_BIN: [],
          GOOD_BIN: [],
          NULL_BIN: [],
          rightColor: 0x00cc00,
          faultColor: 0xff0000,
          defaultColor: 0xffffff,
          row: 0,
          column: 0,
          BIN_LIST: [],
        };
        _this.MyFormData = {};
        this.$show.openFailed(this.$t("tb_no_data"));
        return;
      }
      let Row = res.data.list[0].ROWCT * 1;
      let Col = res.data.list[0].COLCT * 1;

      let new_BIN_LIST = res.data.list[0].BIN_LIST.split("");
      let BeforeBIN_LIST = [];
      //将行和列 处置成单数处理
      if (Col > Row && Col % 2 === 0) {
        let temp_BinList = [];
        for (let i = 0; i < Row * Col; i++) {
          temp_BinList.push(new_BIN_LIST[i]);
          if ((i + 1) % Col === 0) {
            temp_BinList.push("*");
          }
        }
        Col += 1;
        new_BIN_LIST = temp_BinList;
      } else if (Row > Col && Row % 2 === 0) {
        for (let i = 0; i < Col; i++) {
          new_BIN_LIST.push("*");
        }
        Row += 1;
      }

      //将行和列 处置成相等处理
      if (Row < Col) {
        let beforeTotal = Math.floor((Col - Row) / 2);
        let afterTotal = Math.ceil((Col - Row) / 2);
        for (let x = 0; x < Col * beforeTotal; x++) {
          BeforeBIN_LIST.push("*");
        }
        new_BIN_LIST = [...BeforeBIN_LIST, ...new_BIN_LIST];
        for (let x = 0; x < Col * afterTotal; x++) {
          new_BIN_LIST.push("*");
        }
        Row = Col;
      } else if (Col < Row) {
        let temp_BinList = [];
        let beforeTotal = Math.floor((Row - Col) / 2);
        let afterTotal = Math.ceil((Row - Col) / 2);
        for (let i = 0; i < Row * Col; i++) {
          if (i % Col === 0) {
            for (let j = 0; j < beforeTotal; j++) {
              temp_BinList.push("*");
            }
          }
          temp_BinList.push(new_BIN_LIST[i]);
          if ((i + 1) % Col === 0) {
            for (let j = 0; j < afterTotal; j++) {
              temp_BinList.push("*");
            }
          }
        }
        new_BIN_LIST = temp_BinList;
        Col = Row;
      }
      //坐标从0开始 所以中心点要-1
      const centerX = (Col % 2 === 1 ? (Col + 1) / 2 : Col / 2) - 1;
      const centerY = (Row % 2 === 1 ? (Row + 1) / 2 : Row / 2) - 1;
      _this.WaferMapData = {
        ..._this.WaferMapData,
        centerX,
        centerY,
        ww: 6,
        hh: 6,
        gap: 1,
        BAD_BIN: ["0"],
        GOOD_BIN: ["1"],
        NULL_BIN: [".", " ", "*"],
        BIN_LIST: new_BIN_LIST,
        Row,
        Col,
      };
      //去掉过大的数据
      delete res.data.list[0].BIN_LIST;
      //计算中心点 Row Col
      /*
        RotateForm:{
        centerX:0,
        centerY:0,
        degress:0
      },
        */

      this.RotateForm = { FNLOC: res.data.list[0].FNLOC };
      this.MyFormData = { ...res.data.list[0] };
      //
    },
    //#endregion
    //#region 处理事件
    handleSearch() {
      this.getData(this);
    },
    handleReset() {
      //
      this.DestoryApp(MapAppRotate);
      MapAppRotate = null;
      this.MyFormData = [];
      (this.WaferMapData = {
        BAD_BIN: [],
        GOOD_BIN: [],
        NULL_BIN: [],
        rightColor: 0x00cc00,
        faultColor: 0xff0000,
        defaultColor: 0xffffff,
        row: 0,
        column: 0,
        BIN_LIST: [],
      }),
        (this.RotateForm = {
          degress: 0,
        });
      this.ToolsFormData = {
        Size: 6,
        hasGap: true,
        ROULE_ID: "", //颜色的规则
      };
      this.$refs.SearchFomrRef.reset();
      this.handleChangeWaferMap();
    },
    //#region WaferMap 工具栏相关事件
    //更改Wafer图的外贸
    async handleChangeWaferMap() {
      const { ToolsFormData } = this;
      //获取颜色 colorList
      const findObj = this.colorList.find(
        (item) => item.ROULE_ID === ToolsFormData.ROULE_ID
      );
      const res = await this.$api.BIN_COLOR.QueryDet(
        this.ToolsFormData.ROULE_ID
      );
      if (!res.status.IsOk) {
        this.$show.openFailed(this.$t("color_error"));
        return;
      }
      const ALLcolorList = res.data.list;
      let ColorTemp = {}; //用于临时存放颜色规则
      if (findObj === undefined) {
        ColorTemp.faultColor = 0xff0000;
        ColorTemp.rightColor = 0x00cc00;
      } else {
        ALLcolorList.forEach((item) => {
          if (item.COLOR.indexOf("#") >= 0) {
            item.COLOR = parseInt(item.COLOR.slice(1), 16);
          }
          if (item.BIN_KEY === "BIN1" && item.ROULE_ID === findObj.ROULE_ID) {
            ColorTemp.faultColor = item.COLOR;
          }
          if (item.BIN_KEY === "BIN2" && item.ROULE_ID === findObj.ROULE_ID) {
            ColorTemp.rightColor = item.COLOR;
          }
        });
      }

      if (ColorTemp.faultColor === "") {
        ColorTemp.faultColor = 0xff0000;
      }
      if (ColorTemp.rightColor === "") {
        ColorTemp.rightColor = 0x00cc00;
      }
      let gap = ToolsFormData.hasGap ? 1 : 0;
      this.WaferMapData = {
        ...this.WaferMapData,
        ww: ToolsFormData.Size,
        hh: ToolsFormData.Size,
        gap,
        ...ColorTemp,
      };
    },
    //处理Wafrt图的转角度问题
    async handleRotate() {
      let { Row, Col, centerX, centerY, BIN_LIST } = this.WaferMapData;
      var newBIN_LIST = [];

      //确保单数的逻辑
      // if(Row%2===0) {//确保都是单数
      //   Row++;
      //   centerX = (Row+1)/2;

      // }
      // if(Col%2===0) {//确保都是单数
      //   Col++;
      //   centerY = (Col+1)/2;
      // }
      // for(let y=0;y<Row;y++){
      //   for(let x=0;x<Col;x++){
      //     newBIN_LIST.push('.');
      //   }
      // }

      for (let y = 0; y < Row; y++) {
        for (let x = 0; x < Col; x++) {
          const Index = y * Col + x;
          const newOrign = this.CalcRotate(x, y, centerX, centerY, 90);
          const newIndex = newOrign.y * Col + newOrign.x;
          newBIN_LIST[newIndex] = BIN_LIST[Index];
        }
      }
      this.WaferMapData = {
        ...this.WaferMapData,
        BIN_LIST: newBIN_LIST,
        centerX,
        centerY,
      };
      let FNLOC = this.RotateForm.FNLOC * 1 + 90;
      FNLOC = FNLOC !== 360 ? FNLOC : 0;
      this.RotateForm = {
        FNLOC: FNLOC !== 360 ? FNLOC : 0,
      };
      if (FNLOC === this.MyFormData.FNLOC) {
        this.isSaveRotate = false;
      } else {
        this.isSaveRotate = true;
      }
    },
    //#endregion

    //#region 和子组件交互
    setApp(target) {
      MapAppRotate = target;
    },
    getApp() {
      return MapAppRotate;
    },
    DestoryApp(target) {
      if (target !== null) {
        target.destroy({ children: true, texture: true, baseTexture: true });
      }
    },
    //#endregion

    //#endregion

    reloadPage() {
      this.initList();
    },
    //根据x1,y1 x2,y2, 角度deg 返回坐标 x,y
    CalcRotate(x1, y1, x2, y2, deg) {
      let x =
        (x1 - x2) * Math.cos((deg * Math.PI) / 180).toFixed(12) -
        (y1 - y2) * Math.sin((deg * Math.PI) / 180).toFixed(4) +
        x2;
      let y =
        (y1 - y2) * Math.cos((deg * Math.PI) / 180).toFixed(12) +
        (x1 - x2) * Math.sin((deg * Math.PI) / 180).toFixed(4) +
        y2;
      return { x, y };
    },
    //转90度的方法
    CalcRotate90(x1, y1, x2, y2) {
      let x = (y1 - y2) * 1 + x2;
      let y = (x1 - x2) * 1 + y2;
      return { x, y };
    },
    //#region 处理导出的方法
    //handleExportHide
    handleExportHide() {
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
    //显示出导出当前的数据 并且预览
    handleRotateOutShow() {
      let {
        ROWCT: Row,
        COLCT: Col,
        LOT_ID,
        CUST_ID,
        WAFER_ID,
        VERSION,
        EQP_ID,
      } = this.MyFormData;
      let { BIN_LIST } = this.WaferMapData;
      //this.MyFormData.FNLOC 原来的角度
      //RotateForm.FNLOC 转过的角度;
      //相等说明没有旋转过 或者旋转成了原来的角度 提示
      //相加 =90,270 要转换Col和Row
      let FNLOC = this.MyFormData.FNLOC * 1 + this.RotateForm.FNLOC * 1;
      if (FNLOC === 90 || FNLOC === 270) {
        let temp = Row;
        Row = Col;
        Col = temp;
      }
      Row *= 1;
      Col *= 1;
      let newBIN_LIST = BIN_LIST.join("").replaceAll("*", "").split("");

      let exportnBIN_LIST = this.getExportMapData(newBIN_LIST, Row, Col);
      this.textResult = `TIME:${new Date().Format("yyyy-MM-dd hh:mm:ss")}
WAFER_ID:${WAFER_ID}
CUST_ID:${CUST_ID}
VERSION:${VERSION}
EQP_ID:${EQP_ID}
LOT_ID:${LOT_ID}
Customer Code: ${CUST_ID} 
Column: ${Col} 
Row: ${Row}
FNLOC: ${FNLOC}

${exportnBIN_LIST}`;
      this.exportModalFlg = true;
      //
      //将图的数据包装成导出的数据 加换行
      /*
      MyFormData
      LOT_ID
      CUST_ID
      Col
      Row
      FNLOC
      newBIN_LIST
      */

      //
      // 将导出的图显示到页面上 看页面的图对不对 用于做测试用的代码
      // 去掉这个方法getExportMapData 直接用 newBIN_LIST
      //const centerX = (Col % 2 === 1 ? (Col + 1) / 2 : Col / 2) - 1;
      //const centerY = (Row % 2 === 1 ? (Row + 1) / 2 : Row / 2) - 1;
      // this.WaferMapData = {
      //   ...this.WaferMapData,
      //   BIN_LIST: newBIN_LIST,
      //   Row,
      //   Col,
      //   centerX,
      //   centerY,
      // };
      //90+90=180 不需要转换Col和Row
    },

    //#endregion
    //#region 其他
    //将图的数据包装成导出的数据 加换行
    getExportMapData(BIN_LIST, Row, Col) {
      //在每行的结尾加入\r\n
      let newBIN_LIST = "";
      for (let i = 0; i < Row * Col; i++) {
        newBIN_LIST += BIN_LIST[i];
        if ((i + 1) % Col === 0) {
          newBIN_LIST += "\n";
        }
      }
      return newBIN_LIST;
    },
    //#endregion
  },
};
</script>

<style scoped>
</style>