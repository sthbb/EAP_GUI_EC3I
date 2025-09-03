<template>
  <!-- 清单查询 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row>
        <vxe-form :data="formData" style="padding: 5px 5px 0px 5px">
          <vxe-form-item
            :title="$t('frm_item_wafer_lotLinkWafer_lotId')"
            field="LotId"
          >
            <vxe-input
              v-model="formData.LotId"
              :placeholder="$t('tg_placeholder_input')"
              style="width: 180px"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item style="float: right">
            <vxe-button
              icon="fa fa-search"
              :content="$t('a_Query')"
              @click="queryWaferMapLotLinkWafer"
            ></vxe-button>
          </vxe-form-item>
        </vxe-form>
      </el-row>
      <el-row>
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
                  <el-tag type="info" class="tag">{{
                    rowData.DEVICE_ID
                  }}</el-tag>
                </el-tooltip>
                <el-tag type="info" class="tag" v-else>{{
                  rowData.DEVICE_ID
                }}</el-tag>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
              field="FNLOC"
            >
              <template v-slot>
                <el-tag type="info" class="tag">{{ rowData.FNLOC }}</el-tag>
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
            <vxe-form-item
              :title="$t('frm_item_wafer_lotLinkWafer_eventTime')"
              field="EVENT_TIME"
            >
              <template v-slot>
                <el-tag type="info" class="tag">{{
                  rowData.EVENT_TIME
                }}</el-tag>
              </template>
            </vxe-form-item>
          </el-row>
        </vxe-form>
      </el-row>
    </el-header>
    <el-main>
      <el-tabs
        class="WaferMapTab"
        v-model="activeName"
        style="background: #fff; padding: 0 5px; height: 100%;overflow: hidden;">
        <el-tab-pane label="WaferMap" name="first">
          <vxe-table 
            border 
            show-overflow 
            highlight-hover-row 
            highlight-current-row 
            resizable 
            keep-source 
            ref="xTable" 
            :auto-resize="true" 
            :height="tableHeight" 
            :loading="loading" 
            :data="tableData" 
            :scroll-y="{ gt: -1 }" 
            :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false, }" 
            :export-config="tableExport" 
            @current-change="currentChangeEvent">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left" align="center"></vxe-table-column>
            <vxe-table-column field="WAFER_ID" :title="$t('tb_wafer_lotLinkWafer_waferId')" width="120" fixed="left" align="center"></vxe-table-column>
            <vxe-table-column field="VERSION" :title="$t('tb_version')" width="100" align="center"></vxe-table-column>
            <vxe-table-column field="CUST_ID" :title="$t('tb_wafer_lotLinkWafer_custId')" width="80" align="center"></vxe-table-column>
            <vxe-table-column field="FNLOC" :title="$t('tb_wafer_lotLinkWafer_fnLoc')" width="120" align="center"></vxe-table-column>
            <vxe-table-column field="ROWCT" :title="$t('tb_wafer_lotLinkWafer_rowCt')" width="120" align="center"></vxe-table-column>
            <vxe-table-column field="COLCT" :title="$t('tb_wafer_lotLinkWafer_colCt')" width="120" align="center"></vxe-table-column>
            <vxe-table-column field="PRDCT" :title="$t('tb_wafer_lotLinkWafer_prdCt')" width="120" align="center"></vxe-table-column>
            <vxe-table-column field="LOT_ID" :title="$t('tb_wafer_lotLinkWafer_lotId')" width="120" align="center"></vxe-table-column>
            <vxe-table-column field="DEVICE_ID" :title="$t('tb_wafer_lotLinkWafer_devuceId')" width="120" align="center"></vxe-table-column>
            <vxe-table-column field="MAPFILE_ID" :title="$t('tb_wafer_lotLinkWafer_mapFileId')" min-width="200"></vxe-table-column>
          </vxe-table>
          <vxe-pager
            border
            icon-prev-page="fa fa-angle-left"
            icon-jump-prev="fa fa-angle-double-left"
            icon-jump-next="fa fa-angle-double-right"
            icon-next-page="fa fa-angle-right"
            icon-jump-more="fa fa-ellipsis-h"
            :loading="loading"
            :current-page="tablePage.currentPage"
            :page-size="tablePage.pageSize"
            :total="tablePage.totalResult"
            :layouts="[ 'PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total', ]"
            @page-change="handlePageChange">
          </vxe-pager>
        </el-tab-pane>
        <el-tab-pane :label="$t('mu_wafer_map_view')" name="second">
          <div style="width: 100%; height: 100%">
            <v-wafermap
              ref="waferMapView"
              :isCross="false"
              :wafermapdata="waferData"
              :isTrace="false"
              :interactive="false">
            </v-wafermap>
          </div>
        </el-tab-pane>
      </el-tabs>
    </el-main>
  </el-container>
</template>

<script>
import WaferMap from "@/component/xwafer/rawcanvas/Wafer.vue";

export default {
  name: "WMMLotLinkWithWafer",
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
        LotId: this.GLOBAL.WMMLotLinkWithWafer_lotId,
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
      interactive: false,
      isTrace: false,
      todayStr: "",
      todayStrEnd: "",
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      submitLoading: false,
      selectRow: null,
      showEdit: false,
      tableHeight: window.innerHeight - 400,
      waferData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      },
    };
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
      const goodBin = binGoodSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      const goodColor = binGoodSettings[0]['BIN_COLOR']
      this.$set(this.waferData,'goodBin',goodBin)
      this.$set(this.waferData,'goodColor',goodColor)
      //
      const binBlankSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'BLANK_DIE_SET')
      const nullBin = binBlankSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      this.$set(this.waferData,'nullBin',nullBin)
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
    queryWaferMapLotLinkWafer() {
      if (this.formData.LotId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_lotLinkWafer_001")); //"请输入查询的批次号"
        return;
      }
      this.activeName = "first";
      let currPage = this.tablePage.currentPage;
      let start = 0;
      if (currPage === 1) start = 0;
      if (currPage > 1)
        start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;
      this.tableData = [];
      this.loading = true;
      this.$api.WaferMap.QueryWaferMapLotLinkWafer(
        this.formData.LotId,
        start,
        this.tablePage.pageSize
      )
        .then((result) => {
          if (result.data && result.data.list.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
            this.tableData = result.data.list;
            this.tablePage.totalResult = result.data.recordsTotal;
          } else if (result.data.list.length == 0) {
            this.tableData = [];
            this.tablePage.totalResult = 0;
            this.$show.not_find_data();
          }
          this.waferData = {
            waferid: "",
            row: 0,
            column: 0,
            sourceText: "",
            goodBin: [],
            isShowLoacation: true, //显示坐标
          };
          this.loading = false;
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryWaferMapLotLinkWafer();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryWaferMapLotLinkWafer();
    },
    currentChangeEvent({ row }) {
      this.requestWaferData(row);
      Object.assign(this.rowData, row);
    },
    getCurrentEvent() {
      this.$XModal.alert(JSON.stringify(this.$refs.xTable.getCurrentRecord()));
    },
    requestWaferData(row) {
      this.$api.WaferMap.QueryWaferMapWaferMapView(
        row.WAFER_ID,
        row.CUST_ID,
        0,
        1
      )
        .then((result) => {
          if (result.data.IsOk) {
            if (result.data && result.data.list.length > 0) {
              let newdata = {
                waferid: result.data.waferdata.WAFER_ID,
                row: result.data.waferdata.ROWCT,
                column: result.data.waferdata.COLCT,
                sourceText: result.data.waferdata.BIN_LIST,
                nullBin: result.data.waferNullCode.split(","),
                goodBin: result.data.waferGoodCode.split(","),
              };
              this.waferData = newdata;
              this.getBinCodeSettings(row.LOT_ID,row.WAFER_ID,row.VERSION,row.CUST_ID)
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.list.length == 0) {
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
  },
};
</script>

<style lang="scss" scoped>
.wafer-map-lotLinkWafer-container .wafer-map-lotLinkWafer-header {
  height: auto !important;
}

.wafer-map-lotLinkWafer-container .wafer-map-lotLinkWafer-header .count-input {
  width: 120px !important;
}
.wafer-map-lotLinkWafer-container
  .wafer-map-lotLinkWafer-header
  .content-input {
  width: 300px !important;
}
.wafer-map-lotLinkWafer-container {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}
.wafer-map-lotLinkWafer-container
  .wafer-map-lotLinkWafer-header
  .content-input {
  width: 220px !important;
}

.wafer-map-lotLinkWafer-container .wafer-map-lotLinkWafer-header .rowRowHeight {
  height: 45px !important;
}

.wafer-map-lotLinkWafer-container
  .wafer-map-lotLinkWafer-main
  .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
}

.wafer-map-lotLinkWafer-container >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.wafer-map-lotLinkWafer-container >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.wafer-map-lotLinkWafer-container >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.content {
  height: 100%;
}
.el-header,
.el-main,
.el-footer {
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
.WaferMapTab{
  /deep/ .el-tabs__content{
    height: calc(100% - 55px);
    > div{
      height: 100%;
    }
  }
}
</style>
