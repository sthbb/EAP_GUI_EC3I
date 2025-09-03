<template>
    <!-- 新版的WaferMap编辑图 -->
    <div
      style="
        display: flex;
        flex-direction: column;
        height: 100%;
        min-width: 1250px;
      "
    >
      <div>
        <vxe-form
          ref="SearchFomrRef"
          title-align="left"
          title-colon
          title-width="auto"
          style="min-width: 1250px; border-bottom: 2px solid #f0f0f0"
          :data="SearchFormData"
          @submit="handleSearch"
          :valid-config="{ autoPos: true }"
          :rules="SearchRules"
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
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('tb_wafer_lotLinkWafer_custId')"
                field="CUST_ID"
                reset-value=""
              >
                <vxe-input
                  v-model="SearchFormData.CUST_ID"
                  style="width: 110px; min-width: 110px"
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
          title-align="right"
          title-colon
          size="small"
          style="min-width: 1250px"
          :data="MyFormData"
          @submit="handleSearch"
        >
          <div style="padding-left: 12px">
            <vxe-form-item :title="$t('tb_strip_trace_waferId')" field="WAFER_ID">
              <vxe-input
                readonly
                v-model="MyFormData.WAFER_ID"
                class="vxeinput"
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
                class="vxeinput"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
              field="FNLOC"
            >
              <vxe-input
                readonly
                v-model="MyFormData.FNLOC"
                class="vxeinput1"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_wafer_history_rowCt')"
              field="ROWCT"
            >
              <vxe-input
                readonly
                v-model="MyFormData.ROWCT"
                class="vxeinput1"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item__devuceId')" field="DEVICE_ID">
              <vxe-input
                readonly
                v-model="MyFormData.DEVICE_ID"
                style="width: 230px; min-width: 230px; margin-left: 5px"
              ></vxe-input>
            </vxe-form-item>
          </div>
  
          <div>
            <div style="padding-left: 12px">
              <vxe-form-item
                :title="$t('frm_item_recipe_download_lotId')"
                field="LOT_ID"
              >
                <vxe-input
                  readonly
                  v-model="MyFormData.LOT_ID"
                  class="vxeinput"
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
                  class="vxeinput"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('tb_wafer_lotLinkWafer_prdCt')"
                field="PRDCT"
              >
                <vxe-input
                  readonly
                  v-model="MyFormData.PRDCT"
                  class="vxeinput1"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_wafer_history_colCt')"
                field="COLCT"
              >
                <vxe-input
                  readonly
                  v-model="MyFormData.COLCT"
                  class="vxeinput1"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_wafer_lotLinkWafer_eventTime')"
                field="EVENT_TIME"
              >
                <vxe-input
                  readonly
                  v-model="MyFormData.EVENT_TIME"
                  style="width: 140px; min-width: 140px; margin-left: 5px ;"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('tb_version')" field="VERSION">
                <vxe-input
                  readonly
                  v-model="MyFormData.VERSION"
                  class="vxeinput1"
                ></vxe-input>
              </vxe-form-item>
            </div>
          </div>
        </vxe-form>
      </div>
      <div style="min-width: 1250px">
        <el-row
          v-if="WaferMapData !== undefined && WaferMapData.BIN_LIST.length > 0"
        >
          <el-col>
            <vxe-form
              @submit="handleChangeWaferMap"
              :data="ToolsFormData"
              title-align="right"
              title-width="100"
              title-colon
            >
              <div style="display: flex; justify-content: flex-start">
                <div
                  style="
                    display: flex;
                    justify-content: flex-start;
                    padding-left: 12px;
                  "
                >
                  <vxe-form-item
                    field="ROULE_ID"
                    :title="$t('frm_item_rouleid')"
                    title-width="auto"
                    title-align="left"
                  >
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
                </div>
                <div style="margin-left: 8px">
                  <vxe-form-item>
                    <vxe-button type="submit">{{
                      $t("tg_cubmit_color")
                    }}</vxe-button>
                    <template v-if="OptRecord.length > 0">
                      <vxe-button @click="handleSubmitEdit">{{
                        $t("colorset_submit_changes")
                      }}</vxe-button>
                      <vxe-button @click="handleResetEdit">{{
                        $t("colorset_reset-modify")
                      }}</vxe-button>
                    </template>
                  </vxe-form-item>
                </div>
              </div>
            </vxe-form>
          </el-col>
        </el-row>
      </div>
  
      <div style="flex: auto; overflow: auto">
        <WaferMap
          Model="Edit"
          mapId="WaferMapID"
          :PointClick="PointClick"
          :setApp="setApp"
          :getApp="getApp"
          :WaferMapData="WaferMapData"
        />
      </div>
    </div>
  </template>
   
  <script>
  import WaferMap from "../../component/WaferMap.vue";
  let MapAppEdit = null;
  export default {
    name: "WaferMapEdit",
    components: { WaferMap },
    data() {
      return {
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
          BAD_BIN: [],
          GOOD_BIN: [],
          NULL_BIN: [],
          Row: 0,
          Col: 0,
          BIN_LIST: [],
        },
        //操作步骤
        OptRecord: [],
        //#endregion
  
        //#region 表单
        SearchFormData: {
          WAFER_ID: "Test003",
          CUST_ID: "LSN",
        },
        EditForm: {
          WaferX: 0,
          WaferY: 0,
          EditData: "1",
        },
        ToolsFormData: {
          ROULE_ID: "", //颜色的规则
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
      };
    },
    created() {
      this.reloadPage();
      //this.getData();
    },
    destroyed() {
      if (MapAppEdit !== null) {
        MapAppEdit.destroy({ children: true, texture: true, baseTexture: true });
        MapAppEdit = null;
      }
    },
    methods: {
      //#region 获取数据
      async initList() {
        const res = await this.$api.BIN_COLOR.Query("", "");
        this.colorList = res.data.data;
      },
      async getData() {
        const res = await this.$api.WaferMap2.QueryTopN(
          this.SearchFormData.WAFER_ID,
          this.SearchFormData.CUST_ID
        );
        if (res.data.list.length === 0) {
          this.WaferMapData = {
            BAD_BIN: [],
            GOOD_BIN: [],
            NULL_BIN: [],
            Row: 0,
            Col: 0,
            BIN_LIST: [],
          };
          this.MyFormData = {};
          this.$show.openFailed(this.$t("tb_no_data"));
          return;
        }
        this.WaferMapData = {
          ...this.colorRule,
          ww: 6,
          hh: 6,
          gap: 1,
          BAD_BIN: ["0"],
          GOOD_BIN: ["1", "S", "2"],
          NULL_BIN: [" ", "."],
          BIN_LIST: res.data.list[0].BIN_LIST,
          Row: res.data.list[0].ROWCT,
          Col: res.data.list[0].COLCT,
        };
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
        this.DestoryApp(MapAppEdit);
        MapAppEdit = null;
        this.MyFormData = [];
        this.OptRecord = [];
        this.WaferMapData = {
          BAD_BIN: [],
          GOOD_BIN: [],
          NULL_BIN: [],
          Row: 0,
          Col: 0,
  
          BIN_LIST: [],
        };
        this.$refs.SearchFomrRef.reset();
        this.ToolsFormData = {
          ROULE_ID: "", //颜色的规则
        };
        this.handleChangeWaferMap();
      },
      //变更弹出的编辑对话框大小
      handel_Edit_Resize() {
        if (this.EditModalMode === "mini") {
          this.EditModalMode = "default";
        } else {
          this.EditModalMode = "mini";
        }
      },
      //提交修改
      async handleSubmitEdit() {
        if (this.OptRecord.length === 0) {
          this.$show.openWarning(this.$t("no_changes")); //"没有做任何更改"
          return;
        }
        let new_BIN_LIST = this.WaferMapData.BIN_LIST.split("");
        this.OptRecord.forEach((item) => {
          let TargetIndex =
            item.WaferX * 1 + this.WaferMapData.Col * 1 * item.WaferY * 1;
          new_BIN_LIST[TargetIndex * 1] = this.WaferMapData.GOOD_BIN[0];
        });
        const submitData = {
          ...this.MyFormData,
          BIN_LIST: new_BIN_LIST.join(""),
        };
  
        const resp = await this.$api.WaferMap2.WaferMapWaferMapViewEdit(
          submitData
        );
        if (resp.data.IsOk) {
          this.$show.saveSuccess();
          this.OptRecord = [];
          this.getData();
        } else {
          this.$notify({ message: this.$t("Edit_failed"), type: "error" });
        }
      },
      //重置修改
      handleResetEdit() {
        this.OptRecord = [];
        this.getData();
      },
      //#region WaferMap 工具栏相关事件
      async handleChangeWaferMap() {
        const { ToolsFormData } = this;
        //获取颜色 colorList
        const findObj = this.colorList.find(
          (item) => item.ROULE_ID === ToolsFormData.ROULE_ID
        );
        const res = await this.$api.BIN_COLOR.QueryDet(
          this.ToolsFormData.ROULE_ID
        );
        if (!res.data.IsOk) {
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
        ColorTemp.defaultColor = 0xffffff;
        this.colorRule = ColorTemp;
        this.WaferMapData = { ...this.WaferMapData, ...this.colorRule };
      },
      //#endregion
  
      //#endregion
  
      //#region 与子组件的交互
      PointClick(target) {
        target.beginFill(this.WaferMapData.rightColor);
        target.drawRect(
          10,
          10,
          this.WaferMapData.ww - this.WaferMapData.gap,
          this.WaferMapData.hh - this.WaferMapData.gap
        );
        target.endFill();
        this.OptRecord.push(target.OtherData);
      },
      setApp(target) {
        MapAppEdit = target;
      },
      getApp() {
        return MapAppEdit;
      },
      DestoryApp(target) {
        if (target !== null) {
          target.destroy({ children: true, texture: true, baseTexture: true });
        }
      },
      //#endregion
      //#region 其他
      reloadPage() {
        this.initList();
      },
  
      //#endregion
    },
  };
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
  </style>