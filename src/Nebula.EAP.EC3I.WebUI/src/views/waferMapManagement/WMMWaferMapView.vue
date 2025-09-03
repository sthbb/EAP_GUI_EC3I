<template>
  <!-- WaferMap预览 -->
  <el-container class="wafer-map-waferMapView-container">
    <el-header class="wafer-map-waferMapView-header">
      <el-row class="rowRowHeight">
        <vxe-form :data="formData" style="padding: 0 5px; width: 100%">
          <vxe-form-item
            class="vxe-frm-item"
            :title="$t('frm_item_wafer_waferMapView_waferId')"
            field="WaferId"
          >
            <template v-slot>
              <vxe-input
                v-model="formData.WaferId"
                :placeholder="$t('tg_placeholder_input')"
                style="width: 150px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item"
            :title="$t('frm_item_wafer_waferMapView_custId')"
            field="CustId"
          >
            <template v-slot>
              <vxe-input
                v-model="formData.CustId"
                style="width: 150px"
                :placeholder="$t('tg_placeholder_input')"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item style="float: right">
            <template v-slot>
              <vxe-button
                :content="$t('a_Query')"
                icon="fa fa-search"
                @click="queryWaferMapWaferMapView"
              ></vxe-button>
              <!-- 文件格式与wafer查询导入的文件格式不一致，暂时隐藏 -->
              <!-- <vxe-button
                :content="$t('btn_export')"
                icon="fa fa-sign-out"
                @click="exportWaferMapWaferMapView"
              ></vxe-button> -->
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-row>
      <vxe-form :data="rowData" style="padding: 0 0 0 5px; width: 100%">
        <el-row>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_waferId')"
            field="WAFER_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ rowData.WAFER_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_custId')"
            field="CUST_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ rowData.CUST_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_eqpId')"
            field="EQP_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ rowData.EQP_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wafer_rows')" field="ROWCT">
            <el-tag type="info" class="tag" style="min-width: 150px">{{
              rowData.ROWCT
            }}</el-tag>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_wafer_colct')" field="COLCT">
            <el-tag type="info" class="tag" style="min-width: 150px">{{
              rowData.COLCT
            }}</el-tag>
          </vxe-form-item>
        </el-row>
        <el-row>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_lotId')"
            field="LOT_ID"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ rowData.LOT_ID }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_devuceId')"
            field="DEVICE_ID"
          >
            <template v-slot>
              <el-tooltip
                :disabled="disabled"
                :content="rowData.DEVICE_ID"
                placement="bottom"
                effect="light"
                v-if="rowData.DEVICE_ID != undefined"
              >
                <el-tag type="info" class="tag">{{ rowData.DEVICE_ID }}</el-tag>
              </el-tooltip>
              <el-tag type="info" class="tag" v-else>{{
                rowData.DEVICE_ID
              }}</el-tag>
            </template>
          </vxe-form-item>

          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_eventTime')"
            field="EVENT_TIME"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ rowData.EVENT_TIME }}</el-tag>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_prdCt')"
            field="PRDCT"
          >
            <template v-slot>
              <el-tag type="info" class="tag">{{ rowData.PRDCT }}</el-tag>
            </template>
          </vxe-form-item>

          <vxe-form-item :title="$t('tb_googCode')" field="cmbBCEQUlstCodes">
            <template v-slot>
              <vxe-select
                style="width: 150px; height: 30px"
                multiple
                v-model="formData.lstCodes"
                @change="goodQtyChange"
              >
                <vxe-option
                  v-for="(item, index) in bcequList"
                  :key="index"
                  :value="item"
                  :label="item"
                ></vxe-option
              ></vxe-select>
            </template>
          </vxe-form-item>
          <!-- 坐标显示
          <vxe-form-item class="vxe-frm-item-small" :title="'X:'">
            <template v-slot>
              <vxe-input
                v-model="selectedBin.x"
                disabled
                style="width: 100px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-small" :title="'Y:'">
            <template v-slot>
              <vxe-input
                v-model="selectedBin.y"
                disabled
                style="width: 100px"
              ></vxe-input>
            </template>
          </vxe-form-item> -->
        </el-row>
      </vxe-form>
    </el-header>
    <el-main class="wafer-map-waferMapView-main">
      <v-wafermap
        ref="waferMapView"
        :isCross="true"
        :isTrace="isTrace"
        :wafermapdata="waferData"
      >
      </v-wafermap>
    </el-main>
  </el-container>
</template>

<script>
import WaferMap from "../../component/xwafer/rawcanvas/Wafer.vue";
export default {
  name: "WMMWaferMapView",
  components: {
    "v-wafermap": WaferMap,
  },
  data() {
    return {
      disabled: false,
      activeName: "first",
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      lstDefectCodeColor: [],
      formData: {
        LotId: this.GLOBAL.WMMWaferMapView_lotId,
        WaferId: this.GLOBAL.WMMWaferMapView_waferId,
        CustId: this.GLOBAL.WMMWaferMapView_custId,
        lstCodes: [],
      },
      rowData: {
        WAFER_ID: "",
        CUST_ID: "",
        EQP_ID: "",
        DEVICE_ID: "",
        LOT_ID: "",
        FNLOC: "",
        ROWCT: "",
        COLCT: "",
        PRDCT: "",
        EVENT_TIME: "",
        BIN_LIST: "",
      },
      isShowLocation: true,
      interactive: true,
      isTrace: true,
      todayStr: "",
      todayStrEnd: "",
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      submitLoading: false,
      selectRow: null,
      showEdit: false,
      waferData: {
        waferid: "FUB193-03",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      },
      //好品下拉框
      bcequList: [],
    };
  },
  created() {},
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
              this.setBinCodeSettings(res.data.List)
          })
    },
    setBinCodeSettings(ruleList){
      const ruleIdList = this.filteredColorList(ruleList)
      const colorSetted = [...ruleIdList][0]
      if(!colorSetted) return;
      const binSettings = this.$utils.toArray(ruleList).filter(v=> colorSetted === v['ROULE_ID'])
      //
      const binGoodSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'GOOD_DIE_SET')
      this.waferData.goodBin = binGoodSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      this.waferData.goodColor = binGoodSettings[0]['BIN_COLOR']
      //
      const binBlankSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'BLANK_DIE_SET')
      this.waferData.nullBin = binBlankSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      //
      let extraBinArr = binSettings.filter(v=>v['CODE_TYPE'].startsWith('OTHER_DIE_SET'))
                                                .map((v,index)=>{
                                                  return { 
                                                    extraBin: v['BIN_CODE'].split(','), 
                                                    extraColor: v['BIN_COLOR']
                                                  }
                                                })
      this.$set(this.waferData,'extraBinArr',extraBinArr)
    },
    queryWaferMapWaferMapView() {
      if (this.formData.WaferId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_001")); //"请输入查询的芯片型号"
        return;
      }
      if (this.formData.CustId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_002")); //"请输入查询的客户代码"
        return;
      }
      let currPage = this.tablePage.currentPage;
      let start = 0;
      if (currPage === 1) start = 0;
      if (currPage > 1)
        start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;
      this.rowData = {
        WAFER_ID: "",
        CUST_ID: "",
        EQP_ID: "",
        DEVICE_ID: "",
        LOT_ID: "",
        FNLOC: "",
        ROWCT: "",
        COLCT: "",
        PRDCT: "",
        EVENT_TIME: "",
        BIN_LIST: "",
      };
      this.tableData = [];
      this.loading = true;
      this.$api.WaferMap.QueryWaferMapWaferMapView(
        this.formData.WaferId,
        this.formData.CustId,
        start,
        this.tablePage.pageSize
      )
        .then((result) => {
          if (result.data.IsOk) {
            if (result.data.list.length > 0) {
              Object.assign(this.rowData, result.data.list[0]);
              console.log(result);
              this.tableData = result.data.list;
              this.tablePage.totalResult = result.data.recordsTotal;
              this.bcequList = result.data.lstCodes; 
              this.waferData = {
                waferid: result.data.waferdata.WAFER_ID,
                row: result.data.waferdata.ROWCT,
                column: result.data.waferdata.COLCT,
                sourceText: result.data.waferdata.BIN_LIST,
                nullBin: result.data.waferNullCode.split(","),
                goodBin: result.data.waferGoodCode.split(","),
                isShowLoacation: true, //显示坐标
              };
              this.getBinCodeSettings(result.data.waferdata.LOT_ID,
                        result.data.waferdata.WAFER_ID,
                        result.data.waferdata.VERSION, 
                        this.formData.CustId)
              this.formData.lstCodes = undefined;
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.list.length == 0) {
              this.tableData = [];
              this.tablePage.totalResult = 0;
              this.bcequList = [];
              this.waferData = {
                waferid: "",
                row: 0,
                column: 0,
                sourceText: "",
                goodBin: [],
                isShowLoacation: true, //显示坐标
              };
              this.$show.not_find_data();
            }
          } else {
            this.tableData = [];
            this.tablePage.totalResult = 0;
            this.bcequList = [];
            this.waferData = {
              waferid: "",
              row: 0,
              column: 0,
              sourceText: "",
              goodBin: [],
              isShowLoacation: true, //显示坐标
            };
            this.$show.openFailed(result.data.Msg);
          }
          this.loading = false;
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },
    exportWaferMapWaferMapView() {
      if (this.rowData.WAFER_ID.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_003")); // 未查询到Wafer信息，无法导出
        return;
      }

      // Todo 20201230 暂时注释
      // Wafer信息有误 注释4 Test
      // if (this.rowData.ROWCT * this.rowData.COLCT != this.rowData.BIN_LIST.length)
      // {
      //     this.$show.openWarning(this.$t('alert_wafer_map_waferMapView_004'))  // Wafer信息有误，导出失败
      //     return
      // }

      // this.$show.execSuccess();
      // let blob = new Blob([response.data[0].Value], {type: "text/plain;charset=utf-8"});
      // this.$fileSaver.saveAs(blob, response.data[0].Key + ".sfm");

      let header =
        "LOTID: " +
        this.rowData.LOT_ID +
        "\r\n" +
        "Customer Code:" +
        this.rowData.CUST_ID +
        "\r\n" +
        "Column:" +
        this.rowData.COLCT +
        "\r\n" +
        "Row:" +
        this.rowData.ROWCT +
        "\r\n";
      let binList = "";
      let binIdx = 0;
      for (binIdx; binIdx < this.rowData.BIN_LIST.length; binIdx++) {
        binList += this.rowData.BIN_LIST[binIdx];
        if ((binIdx + 1) % this.rowData.COLCT === 0) {
          binList += "\r\n";
        }
      }
      let blob = new Blob([header + binList], {
        type: "text/plain;charset=utf-8",
      });
      this.$fileSaver.saveAs(blob, this.rowData.WAFER_ID + ".txt");
      return;
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryWaferMapWaferMapView();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryWaferMapWaferMapView();
    },
    currentChangeEvent({ row }) {
      Object.assign(this.rowData, row);
    },
    getCurrentEvent() {
      this.$XModal.alert(JSON.stringify(this.$refs.xTable.getCurrentRecord()));
    },
    goodQtyChange() {
      let p = this.formData.lstCodes;
      let goodQty = 0;
      for (let index = 0; index < this.waferData.sourceText.length; index++) {
        if (
          p.includes(this.waferData.sourceText[index]) &&
          this.waferData.sourceText[index] != "."
        ) {
          goodQty++;
        }
      }
      this.rowData.PRDCT = goodQty;
      this.waferData.goodBin = p;
    },
  },
  mounted() {},
};
</script>

<style type="scss" scoped>
.wafer-map-waferMapView-container .wafer-map-waferMapView-main {
  padding: 20px 0 !important;
}

.wafer-map-waferMapView-container .wafer-map-waferMapView-header {
  height: auto !important;
}

.wafer-map-waferMapView-container .wafer-map-waferMapView-header .rowRowHeight {
  height: auto;
  display: float;
  align-items: center;
}

.wafer-map-waferMapView-container
  .wafer-map-waferMapView-main
  .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
}

.wafer-map-waferMapView-container .vxe-frm-item-wide >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.wafer-map-waferMapView-container .vxe-frm-item-narrow >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.wafer-map-waferMapView-container .vxe-frm-item-middle >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.el-header,
.el-main {
  padding: 0;
}
.tag {
  width: 150px;
  height: 30px;
  display: flex;
  justify-items: center;
  align-items: center;
  overflow: hidden;
}
</style>
