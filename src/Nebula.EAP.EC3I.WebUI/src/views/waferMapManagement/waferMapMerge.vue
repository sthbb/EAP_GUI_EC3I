<template>
  <!-- WaferMapMerge 合并2 -->
  <div
    style="
      display: flex;
      height: 100%;
      display: flex;
      flex-direction: column;
      min-width: 1200px;
    "
  >
    <div>
      <vxe-form
        ref="SearchFomrRef"
        title-width="100"
        title-align="right"
        title-colon
        :data="SearchFormData"
        @submit="handleSearch"
        :valid-config="{ autoPos: true }"
        :rules="SearchRules"
      >
        <div
          style="display: flex; justify-content: space-between; padding: 10px 0"
        >
          <div style="display: flex">
            <vxe-form-item
              :title="$t('tb_wafer_lotLinkWafer_waferId')"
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
                  v-for="item in filteredColorList(colorList)"
                  :key="item"
                  :label="item"
                  :value="item"
                >
                </vxe-option>
              </vxe-select>
            </vxe-form-item>
          </div>
          <div style="display: flex">
            <div>
              <vxe-form-item>
                <vxe-button type="submit">{{
                  $t("frm_item_query")
                }}</vxe-button>
                <vxe-button @click="handleReset">{{
                  $t("btn_reset")
                }}</vxe-button>
                <template v-if="OptRecord.length > 0">
                  <vxe-button @click="handleSubmitEdit">{{
                    $t("colorset_submit_changes")
                  }}</vxe-button>
                  <vxe-button @click="handleResetEdit">{{
                    $t("Reset_operation")
                  }}</vxe-button>
                </template>
              </vxe-form-item>
            </div>
            <div>
              <vxe-form-item>
                <vxe-button @click="() => (showModelColor = true)">{{
                  $t("tg_cubmit_color")
                }}</vxe-button>
              </vxe-form-item>
            </div>
          </div>
        </div>
      </vxe-form>
    </div>
    <div>
      <vxe-table
        border
        show-overflow
        auto-resize
        resizable
        highlight-current-row
        highlight-hover-row
        keep-source
        align="center"
        ref="xTable"
        @checkbox-change="handleSelectChange"
        @checkbox-all="handleSelectAll"
        :data="tableData"
      >
        <vxe-column type="checkbox" width="60"></vxe-column>
        <vxe-column
          field="VERSION"
          :title="$t('tb_wafer_versions')"
          width="80"
        ></vxe-column>
        <vxe-column
          field="WAFER_ID"
          :title="$t('tb_strip_trace_waferId')"
        ></vxe-column>
        <vxe-column field="EQP_ID" :title="$t('tb_eqp_id')"></vxe-column>
        <vxe-column
          field="DEVICE_ID"
          :title="$t('frm_item__devuceId')"
        ></vxe-column>
        <vxe-column
          field="LOT_ID"
          :title="$t('tb_wafer_lotLinkWafer_lotId')"
        ></vxe-column>
        <vxe-column
          field="FNLOC"
          :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
        ></vxe-column>
        <vxe-column
          field="ROWCT"
          :title="$t('tb_wafer_lotLinkWafer_rowCt')"
        ></vxe-column>
        <vxe-column
          field="COLCT"
          :title="$t('tb_wafer_lotLinkWafer_colCt')"
        ></vxe-column>
        <vxe-column
          field="PRDCT"
          :title="$t('tb_wafer_lotLinkWafer_prdCt')"
        ></vxe-column>
      </vxe-table>
    </div>
    <!-- 表格区域 -->

    <div style="flex: auto; overflow: hidden">
      <div style="display: flex; flex-direction: column; height: 100%">
        <div class="wafer-container">
          <div class="wafer-container-item">
            <div>{{ $t("tb_version:") }}{{ WaferMapData2.VERSION }}</div>

            <WaferMap
              :id="'waferMap1'"
              :wafermapdata="WaferMapData2"
              :isEdit="false"
              :isTrace="true"
              :interactive="true"
              :isCross="false"
              :isShowRuler="false"
            />
          </div>
          <div class="wafer-container-item">
            <div>{{ $t("tb_version") }}:{{ WaferMapData1.VERSION }}</div>
            <!-- <vxe-button status="primary" size="mini" style="float: right;"></vxe-button> -->
            <WaferMap
              :id="'waferMap2'"
              :wafermapdata="WaferMapData1"
              :isEdit="false"
              :isTrace="true"
              :interactive="true"
              :isCross="false"
              :isShowRuler="false"
            />
          </div>
        </div>
        <div class="wafer-container">
          <div class="wafer-container-item">
            <div>{{ $t("tb_after_merger") }}:</div>
            <WaferMap
              :id="'waferMap3'"
              :isEdit="false"
              :isCross="false"
              @dieclick="dieclick"
              :wafermapdata="WaferMapData3"
              :isTrace="true"
              :interactive="true"
              :isShowRuler="false"
            />
          </div>
        </div>
      </div>
    </div>
    <vxe-modal
      v-model="PointEditFlg"
      :title="$t('tb_point_editing')"
      width="550"
      height="300"
      resize
      position="center"
      min-width="550"
      min-height="800"
      mask-closable
      destroy-on-close
    >
      <vxe-form
        title-align="right"
        title-width="100"
        :data="PointEditForm"
        ref="PointForm"
      >
        <div style="height: 5%; display: flex; align-items: center">
          <el-row v-if="PointEditList.length > 0">
            <vxe-form-item :title="$t('WAFER_DEFECT_coordinate') + ':'">
              <template>
                <label
                  >({{ PointEditList[0].X_COORD }},{{
                    PointEditList[0].Y_COORD
                  }})</label
                >
              </template>
            </vxe-form-item>
          </el-row>
        </div>
        <template field="checked" :span="24">
          <div
            v-for="(item, index) in PointEditList"
            :key="index"
            style="
              display: flex;
              align-items: center;
              justify-content: center;
              padding: 5% 0;
            "
          >
            <div style="margin-right: 3%">{{ item.VERSION }}</div>
            <vxe-radio-group v-model="PointEditForm.checked">
              <vxe-radio :label="index + ''"
                >{{ $t("WAFER_DEFECT_REASON_CODE") }}: {{ item.REASON_CODE }},{{
                  $t("WAFER_DEFECT_REASON_DESC")
                }}:{{ item.REASON_DESC }}
              </vxe-radio>
            </vxe-radio-group>
          </div>
        </template>
        <div
          style="
            display: flex;
            justify-content: center;
            align-items: center;
            height: 8%;
          "
        >
          <vxe-button @click="PointEditSubmit">{{
            $t("tb_confirm_changes")
          }}</vxe-button>
        </div>
      </vxe-form>
    </vxe-modal>

    <!-- 弹框确认binColor的精确程度-->
    <vxe-modal
      v-model="showModelColor"
      type="confirm"
      :title="$t('mu_wmc_bin')"
      destroy-on-close
      :esc-closable="true"
      :showFooter="true"
      :loading="submitColorLoading"
      :before-hide-method="beforeHideMethod"
      @confirm="confirmEvent"
    >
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
export default {
  name: "waferMapMerge",
  components: { WaferMap },
  data() {
    return {
      showModelColor: false,
      submitColorLoading: false,
      binColorToType: "Lot",

      zoomsize: 1,
      //#region 页面数据
      colorList: [], //颜色规则的List
      ColorRule: {
        //当前的颜色规则
        goodColor: null,
        badColor: null,
      },
      tableData: [],
      mapPoints: [], //点位的信息 原始的
      mapPoints_now: [], //点位信息 可能会做更改
      OptRecord: [], //操作记录
      //#endregion
      //#region 表单
      SearchFormData: {
        //搜索表单
        WAFER_ID: "Test003",
        CUST_ID: "LSN",
      },
      ToolsFormData: {
        ROULE_ID: "", //颜色的规则
      },
      PointEditForm: {
        //点位编辑的表单
        checked: "0", //默认选第0个
      },
      PointEditList: [
        //编辑表单 点位信息的来源
      ],
      WaferMapData1: {
        waferid: "",
        VERSION: null,
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      }, //当前两个版本的数据
      WaferMapData2: {
        waferid: "",
        VERSION: null,
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      }, //当前两个版本的数据
      WaferMapData3: {
        waferid: "",
        VERSION: null,
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      }, //合并后的主数据
      //#endregion
      //#region ui
      WaferMapHeight: 0,
      //#endregion
      //#region 规则
      SearchRules: {
        WAFER_ID: [{ required: true, message: this.$t("waferid_must") }],
        CUST_ID: [{ required: true, message: this.$t("custid_must") }],
      },
      //#endregion
      //#region 状态控制
      PointEditFlg: false,
      isWafer1: false, //是否显示第一张图
      isWafer2: false, //是否显示第二张图
      isWafer3: false, //是否显示合并后的图
      //#endregion
    };
  },
  watch: {
    "ToolsFormData.ROULE_ID": {
      handler(newVal, oldVal) {
        let selectRecords = this.$refs.xTable.getCheckboxRecords();
        if (!!newVal) {
          let findFlg1 = selectRecords.find(
            (item) => this.WaferMapData1.VERSION === item.VERSION
          );
          let findFlg2 = selectRecords.find(
            (item) => this.WaferMapData2.VERSION === item.VERSION
          );
          if (!!findFlg1 && !!findFlg2) {
            this.setBinCodeSettings(newVal, 1);
            this.setBinCodeSettings(newVal, 2);
          } else if (findFlg2) {
            this.setBinCodeSettings(newVal, 2);
          } else if (findFlg1) {
            this.setBinCodeSettings(newVal, 1);
          } else {
            this.setBinCodeSettings(newVal, 3);
          }
        }
      },
    },
  },
  created() {
    if (window.innerHeight > 600) {
      this.WaferMapHeight = window.innerHeight - 480;
    } else {
      this.WaferMapHeight = 300;
    }
  },
  methods: {
    //#region 数据获取
    filteredColorList(colorList) {
      //过滤并去重
      return Array.from(
        new Set(
          this.$utils.toArray(colorList).map((v) => {
            return !!v && v["ROULE_ID"];
          })
        )
      );
    },
    getBinCodeSettings(
      lotId,
      waferId,
      waferVersion,
      custId,
      WaferMapDataIndex
    ) {
      this.$api.waferBinCodeSettings
        .getWaferColor(lotId, waferId, waferVersion, custId)
        .then((res) => {
          if (!res.data.IsOk) {
            this.$show.openWarning(res.data.Msg);
            return;
          }
          this.colorList = res.data.List;
          const ruleIdList = this.filteredColorList(res.data.List);
          const colorSetted = [...ruleIdList][0];
          if (!!colorSetted) {
            this.ToolsFormData.ROULE_ID = colorSetted;
            this.setBinCodeSettings(colorSetted, WaferMapDataIndex);
          }
        });
    },
    setBinCodeSettings(ruleId, WaferMapDataIndex) {
      const binSettings = this.$utils
        .toArray(this.colorList)
        .filter((v) => ruleId === v["ROULE_ID"]);
      //
      const binGoodSettings = binSettings.filter(
        (v) => v["CODE_TYPE"] == "GOOD_DIE_SET"
      );
      this["WaferMapData" + WaferMapDataIndex].goodBin = binGoodSettings
        .map((v) => {
          return v["BIN_CODE"];
        })
        .join(",")
        .split(",");
      this["WaferMapData" + WaferMapDataIndex].goodColor =
        binGoodSettings[0]["BIN_COLOR"];
      //
      const binBlankSettings = binSettings.filter(
        (v) => v["CODE_TYPE"] == "BLANK_DIE_SET"
      );
      this["WaferMapData" + WaferMapDataIndex].nullBin = binBlankSettings
        .map((v) => {
          return v["BIN_CODE"];
        })
        .join(",")
        .split(",");
      //
      let extraBinArr = binSettings
        .filter((v) => v["CODE_TYPE"].startsWith("OTHER_DIE_SET"))
        .map((v, index) => {
          return {
            extraBin: v["BIN_CODE"].split(","),
            extraColor: v["BIN_COLOR"],
          };
        });
      this.$set(
        this["WaferMapData" + WaferMapDataIndex],
        "extraBinArr",
        extraBinArr
      );
    },
    //获取主数据
    async getData() {
      //1 获取最新版本的两个图
      const res = await this.$api.WaferMap.QueryTopN1(
        this.SearchFormData.WAFER_ID,
        this.SearchFormData.CUST_ID
      );
      console.log(res);
      //这里要判断 没有获取到数据的问题
      if (res.data.IsOk === false) {
        //没有获取到数据
        this.OptRecord = [];
        this.clerWafers();
        //this.MyFormData = {};
        this.tableData = [];
        this.$show.openWarning(this.$t("tb_no_wafer"));
        return;
      }
      let VERSION = res.data.list[0].VERSION + "," + res.data.list[1].VERSION;

      //获取点位信息
      let Points = await this.$api.WaferMap.GetWaferMapPointInfo({
        WAFER_ID: res.data.list[0].WAFER_ID,
        CUST_ID: res.data.list[0].CUST_ID,
        VERSION,
      });
      this.mapPoints = Points.data.list;
      this.mapPoints_now = Points.data.list;
      this.tableData = res.data.list;
      //合并A和B
      this.WaferMapData1 = {
        waferid: res.data.list[1].WAFER_ID,
        VERSION: res.data.list[1].VERSION,
        row: res.data.list[1].ROWCT,
        column: res.data.list[1].COLCT,
        sourceText: res.data.list[1].BIN_LIST,
        nullBin: res.data.waferNullCode2.split(","),
        goodBin: res.data.waferGoodCode2.split(","),
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      };

      this.WaferMapData2 = {
        waferid: res.data.list[0].WAFER_ID,
        VERSION: res.data.list[0].VERSION,
        row: res.data.list[0].ROWCT,
        column: res.data.list[0].COLCT,
        sourceText: res.data.list[0].BIN_LIST,
        nullBin: res.data.waferNullCode1.split(","),
        goodBin: res.data.waferGoodCode1.split(","),
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      };

      this.OptRecord = [];
      this.WaferMapData3 = {
        waferid: res.data.list[0].WAFER_ID,
        row: res.data.list[0].ROWCT,
        column: res.data.list[0].COLCT,
        sourceText: this.MergeWafer(this.WaferMapData1, this.WaferMapData2),
        goodBin: res.data.waferGoodCode1.split(""),
        nullBin: [
          ...new Set([
            ...this.WaferMapData2.nullBin,
            ...this.WaferMapData1.nullBin,
          ]),
        ], //空点临时补丁，bug:合并后的图无法正常显示 非 . 空点显示为红
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
      };
      //查询该客户BIN颜色设置
      this.getBinCodeSettings(
        res.data.list[1].LOT_ID,
        res.data.list[1].WAFER_ID,
        res.data.list[1].VERSION,
        res.data.list[1].CUST_ID,
        1
      );
      this.getBinCodeSettings(
        res.data.list[0].LOT_ID,
        res.data.list[0].WAFER_ID,
        res.data.list[0].VERSION,
        res.data.list[0].CUST_ID,
        2
      );
      setTimeout(() => {
        let maxVersion = res.data.list[0].VERSION ?? 0;
        let newVersion = this.$mathUtils.num_add(maxVersion, 1);
        let str1 = res.data.list[0].LOT_ID;
        let str2 = res.data.list[1].LOT_ID;
        let motherLotId = (str1.startsWith(str2) ? str2 : "").substr(
          0,
          Math.min(str1.length, str2.length)
        );
        this.getBinCodeSettings(
          motherLotId,
          res.data.list[0].WAFER_ID,
          newVersion,
          res.data.list[0].CUST_ID,
          3
        );
      }, 200);
    },
    //#endregion
    //#region 处理事件
    //#region 主表格相关事件
    handleSearch() {
      this.getData();
    },
    //重置表单
    handleReset() {
      this.OptRecord = [];
      this.SearchFormData.WAFER_ID = "";
      this.SearchFormData.CUST_ID = "";
      this.ToolsFormData.ROULE_ID = ""; //颜色的规则
      //清空表格
      this.tableData = [];
      this.clerWafers();
      //this.$refs.SearchFomrRef.reset();
    },
    //表格选择事件
    handleSelectChange({ selection }) {
      //WaferMapData1
      let findFlg1 = selection.find(
        (item) => this.WaferMapData1.VERSION === item.VERSION
      );
      let findFlg2 = selection.find(
        (item) => this.WaferMapData2.VERSION === item.VERSION
      );
      if (findFlg1) {
        this.isWafer1 = true;
      }
      if (findFlg2) {
        this.isWafer2 = true;
      }
      if (findFlg1 && findFlg2) {
        this.isWafer3 = true;
      }
    },
    //表格全选事件
    handleSelectAll({ selection }) {},
    //提交表格的修改
    async handleSubmitEdit() {
      if (true === true) {
        let i = 0;
      }
      let selectRecords = this.$refs.xTable.getCheckboxRecords();
      if (selectRecords.length < 2) {
        this.$show.openWarning(this.$t("Alert_WaferMapMerge_002"));
        return;
      }
      const type = await this.$XModal.confirm(
        this.$t("Alert_WaferMapMerge_001")
      );
      if (type === "confirm") {
        //const newWaferdata = this.MergeWafer(this.$refs.tableData.selection);
        let formdata = this.tableData[1];
        formdata.BIN_LIST = this.WaferMapData3.sourceText;
        const res = await this.$api.WaferMap.SaveWAFERMAP({
          ...formdata,
          PointInfo: this.OptRecord,
        });
        if (res.data.Msg === "1") {
          this.$XModal.message({
            message: this.$t("merge_success"),
            status: "warning",
          });
          this.reloadPage();
          this.OptRecord = [];
        } else {
          this.$notify({ message: res.data, type: "error" });
        }
      }
    },
    //重置表格的修改
    handleResetEdit() {
      this.OptRecord = [];
      this.getData();
    },
    //#endregion

    //#endregion
    //#region map图相关事件
    handleChangeWaferMap(binColorToType) {
      let binColorObj = {
        binColorWafer: [],
        binColorLot: [],
      };
      let selectRecords = this.$refs.xTable.getCheckboxRecords();
      let findFlg1 = selectRecords.find(
        (item) => this.WaferMapData1.VERSION === item.VERSION
      );
      let findFlg2 = selectRecords.find(
        (item) => this.WaferMapData2.VERSION === item.VERSION
      );
      if (!!findFlg1 && !!findFlg2) {
        //
        binColorObj.binColorWafer.push({
          WAFER_ID: findFlg1.WAFER_ID,
          CUST_ID: findFlg1.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
          WAFER_VERSION: findFlg1.VERSION,
        });
        binColorObj.binColorWafer.push({
          WAFER_ID: findFlg2.WAFER_ID,
          CUST_ID: findFlg2.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
          WAFER_VERSION: findFlg2.VERSION,
        });

        //
        binColorObj.binColorLot.push({
          LOT_ID: findFlg1.LOT_ID,
          CUST_ID: findFlg1.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
        });
        binColorObj.binColorLot.push({
          LOT_ID: findFlg2.LOT_ID,
          CUST_ID: findFlg2.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
        });
      } else if (findFlg2) {
        binColorObj.binColorWafer.push({
          WAFER_ID: findFlg2.WAFER_ID,
          CUST_ID: findFlg2.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
          WAFER_VERSION: findFlg2.VERSION,
        });
        binColorObj.binColorLot.push({
          LOT_ID: findFlg2.LOT_ID,
          CUST_ID: findFlg2.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
        });
      } else if (findFlg1) {
        binColorObj.binColorWafer.push({
          WAFER_ID: findFlg1.WAFER_ID,
          CUST_ID: findFlg1.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
          WAFER_VERSION: findFlg1.VERSION,
        });
        binColorObj.binColorLot.push({
          LOT_ID: findFlg1.LOT_ID,
          CUST_ID: findFlg1.CUST_ID,
          ROULE_ID: this.ToolsFormData.ROULE_ID,
        });
      } else {
        let arr = this.$utils.toArray(this.tableData).map((item) => {
          return parseInt(item["VERSION"]);
        });
        let maxVersion = arr.length > 0 ? Math.max(...arr) : 0;
        let newVersion = this.$mathUtils.num_add(maxVersion, 1);
        let findFlg3 = this.$utils
          .toArray(this.tableData)
          .find((item) => maxVersion === item.VERSION);
        if (!!findFlg3) {
          binColorObj.binColorWafer.push({
            WAFER_ID: findFlg3.WAFER_ID,
            CUST_ID: findFlg3.CUST_ID,
            ROULE_ID: this.ToolsFormData.ROULE_ID,
            WAFER_VERSION: newVersion,
          });
          binColorObj.binColorLot.push({
            LOT_ID: findFlg3.LOT_ID,
            CUST_ID: findFlg3.CUST_ID,
            ROULE_ID: this.ToolsFormData.ROULE_ID,
          });
        }
      }
      if (binColorObj.binColorWafer.length == 0) {
        this.$show.openWarning(this.$t("msg_wafer_info_empty")); //"未查询到Wafer信息！"
        return;
      }

      switch (binColorToType) {
        case "Wafer":
          this.$api.waferBinCodeSettings
            .saveOrUpdateBinColorWafer(binColorObj)
            .then((res) => {
              if (!res.data.IsOk) {
                this.$show.openWarning(res.data.Msg);
                return;
              }
              this.handleResetEdit();
            });
          break;
        default:
          this.$api.waferBinCodeSettings
            .saveOrUpdateBinColorLot(binColorObj)
            .then((res) => {
              if (!res.data.IsOk) {
                this.$show.openWarning(res.data.Msg);
                return;
              }
              this.handleResetEdit();
            });
          break;
      }
    },
    beforeHideMethod() {
      if (this.preventEvent) {
        return new Error();
      }
      this.binColorToType = "Lot";
    },
    confirmEvent({ type, $modal, $event }) {
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true;

      this.submitColorLoading = true;
      return new Promise((resolve) => {
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false;

        //提交wafermap颜色设置
        this.handleChangeWaferMap(this.binColorToType);

        //手动关闭弹窗
        $modal.close(type);

        this.submitColorLoading = false;
        resolve(this.submitColorLoading);
      });
    },

    //#endregion
    //#region 和子组件通信
    //点位的点击事件
    dieclick(data) {
      const { dieX, dieY } = data.dieOriginPos;
      //找到要编辑的点的信息
      this.PointEditList = this.mapPoints.filter((item) => {
        if (item.X_COORD * 1 === dieX * 1 && item.Y_COORD * 1 === dieY * 1) {
          return true;
        } else {
          return false;
        }
      });
      //如果>=2说明该点需要选择
      if (this.PointEditList.length >= 2) {
        //找操作记录是否有该点
        const findIndex = this.OptRecord.find(
          (item) =>
            item.X_COORD * 1 === dieX * 1 && item.Y_COORD * 1 === dieY * 1
        );
        if (findIndex !== undefined) {
          this.PointEditForm = { checked: "1" };
        } else {
          this.PointEditForm = { checked: "0" };
        }
        this.PointEditFlg = true;
      }
    },
    //开启点位编辑器
    EditModalShow(PointData) {
      //查看历史记录中是否有编辑过他
      const findIndex = this.PointEdit_Info.find(
        (item) =>
          item.X_COORD === PointData[0].X_COORD &&
          item.Y_COORD === PointData[0].Y_COORD
      );

      if (findIndex !== undefined) {
        this.EditForm = { checked: "1" };
      }
      this.PointEdit = PointData;
      this.EditModalFlg = true;
    },
    //#region 点位相关事件
    PointEditSubmit() {
      let checkVersionIndex = this.PointEditForm.checked * 1;
      const OptObj = this.PointEditList[checkVersionIndex];
      if (checkVersionIndex === 1) {
        this.OptRecord.push(OptObj);
      } else {
        this.OptRecord = this.OptRecord.filter(
          (item, index) =>
            item.X_COORD !== OptObj.X_COORD || item.Y_COORD !== OptObj.Y_COORD
        );
      }
      this.PointEditFlg = false;
      this.$show.openWarning(this.$t("tb_operation_success"));
    },
    //#endregion
    //#endregion
    //#region 其他
    reloadPage() {
      this.initList();
      this.getData();
    },
    //合并Wafer图 返回Wafer数据
    MergeWafer() {
      //做合并操作
      const sourceTextArr1 = this.$binListUtils.formatBinListToArray(
        this.WaferMapData1.sourceText
      );
      const sourceTextArr2 = this.$binListUtils.formatBinListToArray(
        this.WaferMapData2.sourceText
      );
      const new_BIN_LIST = new Array(sourceTextArr1.length);
      for (let index = 0; index < sourceTextArr1.length; index++) {
        const firstCode = sourceTextArr1[index]; //第一个晶粒
        const secondCode = sourceTextArr2[index]; //第二个晶粒

        //默认合并后的code为第二张wafer中DIE的编码
        let newCode = secondCode;
        //两张wafer中只要有一张显示此DIE为坏品，则此DIE就是坏的
        const firstGoodBin = this.WaferMapData1.goodBin;
        const secondGoodBin = this.WaferMapData2.goodBin;
        const firstNullBin = this.WaferMapData1.nullBin;
        const secondNullBin = this.WaferMapData2.nullBin;
        if (
          !firstGoodBin.includes(firstCode) &&
          !firstNullBin.includes(secondCode)
        ) {
          newCode = firstCode;
        }
        if (
          !secondGoodBin.includes(firstCode) &&
          !secondNullBin.includes(secondCode)
        ) {
          newCode = firstCode;
        }
        new_BIN_LIST[index] = newCode;
      }
      let newWafer = this.$binListUtils.formatBinListToStr(new_BIN_LIST);
      return newWafer;
    },
    clerWafers() {
      this.WaferMapData1 = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
        VERSION: null,
      };

      this.WaferMapData2 = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
        VERSION: null,
      };

      this.WaferMapData3 = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
        goodColor: null,
        badColor: null,
        VERSION: null,
      };
    },
    //#endregion
  },
};
</script>

<style scoped lang="scss">
.wafer-container {
  display: flex;
  flex: 1;
  margin: 20px 0;
  gap: 10px;
  overflow: hidden;
  .wafer-container-item {
    flex: 1;
    display: flex;
    overflow: hidden;
    flex-direction: column;
    > div:last-child {
      flex: 1;
    }
  }
}
</style>
