<template>
  <!-- 新版的WaferMap预览  -->
  <div
    style="
      min-width: 1000px;
      display: flex;
      flex-direction: column;
      height: 100%;
    "
  >
    <div>
      <vxe-form
        ref="SearchFomrRef"
        style="min-width: 1250px"
        @submit="handleSearch"
        :data="SearchFormData"
      >
        <div style="display: flex; justify-content: space-between">
          <div>
            <vxe-form-item
              :title="$t('tb_wafer_lotLinkWafer_waferId')"
              field="WAFER_ID"
              reset-value=""
            >
              <vxe-input
                v-model="SearchFormData.WAFER_ID"
                style="width: 150px; min-width: 110px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('tb_wafer_lotLinkWafer_custId')"
              field="CUST_ID"
              reset-value=""
            >
              <vxe-input
                v-model="SearchFormData.CUST_ID"
                style="width: 150px; min-width: 80px"
              ></vxe-input>
            </vxe-form-item>
          </div>
          <div>
            <vxe-form-item>
              <vxe-button type="submit">{{ $t("btn_query") }}</vxe-button>
              <vxe-button @click="handleReset">{{
                $t("btn_reset")
              }}</vxe-button>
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
                :disabled="false"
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
            :title="$t('frm_item_wafer_lotLinkWafer_eventTime')"
            field="EVENT_TIME"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{
                MyFormData.EVENT_TIME
              }}</el-tag>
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
            :title="$t('tb_version')"
            field="VERSION"
            title-width="66px"
            title-align="center"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ MyFormData.VERSION }}</el-tag>
            </template>
          </vxe-form-item>
        </el-row>
      </vxe-form>
    </div>
    <div>
      <el-row
        v-if="WaferMapData !== undefined && WaferMapData.sourceText.length > 0"
      >
        <el-col>
          <vxe-form
            @submit="handleChangeWaferMap"
            :data="ToolsFormData"
            title-align="right"
          >
            <div style="display: flex; justify-content: flex-start">
              <div style="display: flex; justify-content: flex-start">
                <vxe-form-item field="ROULE_ID" :title="$t('frm_item_rouleid')">
                  <vxe-select
                    v-model="ToolsFormData.ROULE_ID"
                    transfer
                    style="width: 150px; min-width: 120px !important"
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
                    >
                    </vxe-option>
                  </vxe-select>
                </vxe-form-item>
                <!-- <vxe-form-item
                  field="Size"
                  :title="$t('frm_item_Size')"
                  style="margin-left: 28px"
                >
                  <vxe-input
                    type="number"
                    v-model="ToolsFormData.Size"
                    min="2"
                    max="12"
                    style="width: 60px; min-width: 60px; margin-left: 5px"
                  ></vxe-input>
                </vxe-form-item> -->
                <vxe-form-item
                  field="hasGap"
                  :title="$t('frm_item_hasGap')"
                  style="margin-left: 28px"
                >
                  <vxe-checkbox
                    v-model="ToolsFormData.hasGap"
                    style="margin-left: 5px"
                  ></vxe-checkbox>
                </vxe-form-item>
              </div>
              <div style="margin-left: 25px">
                <vxe-form-item>
                  <vxe-button type="submit">{{ $t("btn_change") }}</vxe-button>
                </vxe-form-item>
              </div>
            </div>
          </vxe-form>
        </el-col>
      </el-row>
    </div>
    <div style="flex: auto; overflow: auto; min-width: 1250px">
      <WaferMap
        :isCross="true"
        :wafermapdata="WaferMapData"
        :isTrace="true"
        :interactive="true"
        :isShowLocation="true"
      />
    </div>
  </div>
</template>

<script>
import WaferMap from "../../component/xwafer/rawcanvas/Wafer.vue";
let MapAppPreView = null;
export default {
  name: "WaferMapPreView",
  components: { WaferMap },
  data() {
    return {
      //#region 1.页面数据
      colorList: [], //颜色规则的List
      //Map图数据
      WaferMapData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        badColor: null,
        goodColor: null,
        borderWidth: null,
      },
      //#endregion
      MyFormData: {}, //展示数据
      //搜索表单
      SearchFormData: {
        WAFER_ID: "FUB193-03",
        CUST_ID: "LSN",
      },
      ToolsFormData: {
        hasGap: true,
        ROULE_ID: "", //颜色的规则
      },
      //#region 表单

      //#endregion

      //#region 4.其他
      app: null,
      //#endregion
    };
  },
  created() {
    this.reloadPage();
    //this.getData();
  },
  destroyed() {
    if (MapAppPreView !== null) {
      MapAppPreView.destroy({
        children: true,
        texture: true,
        baseTexture: true,
      });
      MapAppPreView = null;
    }
  },
  methods: {
    //#region 数据获取
    async initList() {
      const res = await this.$api.BIN_COLOR.Query("", "");
      this.colorList = res.data.data;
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
      const res = await this.$api.WaferMap.QueryTopN(
        this.SearchFormData.WAFER_ID,
        this.SearchFormData.CUST_ID
      );
      if (res.data.list.length === 0) {
        this.clearWafer();
        this.MyFormData = {};
        this.ToolsFormData = {
          hasGap: true,
          ROULE_ID: "", //颜色的规则
        };
        this.$show.openFailed(this.$t("tb_no_data"));
        return;
      }
      this.WaferMapData = {
        waferid: res.data.list[0].WAFER_ID,
        row: res.data.list[0].ROWCT,
        column: res.data.list[0].COLCT,
        sourceText: res.data.list[0].BIN_LIST,
        goodBin: res.data.waferGoodCode.split(""),
        isShowLoacation: true, //显示坐标
        badColor: null,
        goodColor: null,
        borderWidth: 1,
      };
      this.ToolsFormData = {
        hasGap: true,
        ROULE_ID: "", //颜色的规则
      };
      //去掉过大的数据
      delete res.data.list[0].BIN_LIST;
      this.MyFormData = res.data.list[0];
    },
    //#endregion
    //#region 处理事件
    handleSearch() {
      this.getData();
    },
    handleReset() {
      this.clearWafer();
      this.MyFormData = [];
      this.$refs.SearchFomrRef.reset();
      this.ToolsFormData = {
        hasGap: true,
        ROULE_ID: "", //颜色的规则
      };
      this.handleChangeWaferMap();
    },
    //#region WaferMap 工具栏相关事件
    //切换图的颜色
    async handleChangeWaferMap() {
      const res = await this.$api.BIN_COLOR.QueryDet(
        this.ToolsFormData.ROULE_ID
      );
      console.log(this.ToolsFormData.ROULE_ID);
      if (!res.data.IsOk) {
        this.$show.openFailed(this.$t("color_error"));
        return;
      }
      const ALLcolorList = res.data.list;
      if (this.ToolsFormData.ROULE_ID != "") {
        ALLcolorList.forEach((item) => {
          if (
            item.BIN_KEY === "BIN1" &&
            item.ROULE_ID === this.ToolsFormData.ROULE_ID
          ) {
            this.WaferMapData.badColor = item.COLOR;
          }
          if (
            item.BIN_KEY === "BIN2" &&
            item.ROULE_ID === this.ToolsFormData.ROULE_ID
          ) {
            this.WaferMapData.goodColor = item.COLOR;
          }
        });
      }
      console.log(this.ToolsFormData.hasGap);
      this.WaferMapData.borderWidth = this.ToolsFormData.hasGap ? 1 : 0;
      console.log(this.WaferMapData.borderWidth);
    },
    //#endregion

    //#endregion
    //#region 其他
    reloadPage() {
      this.initList();
    },
    clearWafer() {
      this.WaferMapData = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        badColor: null,
        goodColor: null,
        borderWidth: null,
      };
    },
    //#endregion
  },
};
</script>

<style scoped>
.tag {
  width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
}
</style>