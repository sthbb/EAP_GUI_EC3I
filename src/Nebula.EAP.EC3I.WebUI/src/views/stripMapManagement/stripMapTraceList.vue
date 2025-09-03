<template>
  <!-- STRIP追溯 -->
  <el-container>
    <el-header height="auto">
      <!-- 查询条件 -->
      <vxe-form>
        <vxe-form-item :title="$t('frm_item_strip_trace_lotId')">
          <vxe-input v-model="lotId" :placeholder="$t('Strip_Edit_Message_02')"></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="$t('frm_item_strip_trace_stripId')">
          <vxe-input v-model="stripId" :placeholder="$t('alert_strip_map_dieIdSearch_001')"></vxe-input>
        </vxe-form-item>
        <vxe-button :content="$t('frm_item_query')" status="primary" @click="getStripList"></vxe-button>
        <vxe-button :content="$t('btn_export_point')" @click="exportTransferData"></vxe-button>
      </vxe-form>
    </el-header>
    <el-main>
      <el-container>
        <el-aside style="width:250px;">
          <vxe-table :data="stripDataList" :height="tableHeight" border align="center" highlight-current-row
            highlight-hover-column @cell-click="handleStripSelected">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
            <vxe-table-column :title="$t('tb_strip_sum_stripId')" field="STRIP_ID">
            </vxe-table-column>
          </vxe-table>
        </el-aside>
        <el-main :style="{ height: tableHeight }">
          <el-container>
            <el-main>
              <v-stripmap id="stripmap" ref="stripMapView" :stripmapdata="stripdata" :interactive="interactive"
                :isMultiSelected="false" :isOffSetOne="true" :isShowLoacation="true" :buttonMode="buttonMode" :ww="ww"
                :hh="hh" :gap="gap" :isTrace="true" @HandleTrace="handleStripTrace">
              </v-stripmap>
            </el-main>
            <el-footer style="height: 51%;">
              <vxe-table :data="waferTraceList" :height="0.5 * tableHeight" border align="center" resizable
                @cell-dblclick="getWaferDetailInfo">
                <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
                <vxe-table-column :title="$t('tb_wafer_history_waferId')" field="WAFER_ID" fixed="left"
                  min-width="130px"></vxe-table-column>
                <vxe-table-column :title="$t('tb_layout')" field="LAYOUT" fixed="left"></vxe-table-column>
                <vxe-table-column :title="$t('frm_item_eqpId')" field="EQP_ID" width="110px"></vxe-table-column>
                <vxe-table-column :title="$t('tb_strip_trace_modelId')" field="MODEL_ID" width="100px"></vxe-table-column>
                <vxe-table-column :title="$t('tb_strip_trace_currPass')" field="CURR_PASS"
                  width="80px"></vxe-table-column>
                <vxe-table-column :title="$t('tb_strip_trace_totalPass')" field="TOTAL_PASS"
                  width="65px"></vxe-table-column>
                <vxe-table-column :title="$t('DEVICE_ID_Label')" field="DEVICE_ID" width="80"></vxe-table-column>
                <vxe-table-column :title="$t('tb_strip_trace_fnloc')" field="FNLOC"></vxe-table-column>
                <vxe-table-column :title="$t('tb_strip_trace_ffrot')" field="FFROT"></vxe-table-column>
                <vxe-table-column :title="$t('tb_dieCoordinate')" field="DIEPOS"></vxe-table-column>
                <vxe-table-column :title="$t('CUST_ID_Label')" field="CUST_ID" :visible="false"></vxe-table-column>
              </vxe-table>
            </el-footer>
          </el-container>
        </el-main>
      </el-container>
    </el-main>
    <vxe-modal v-model="modalShow" :title="$t('mu_TraceList')" width="1180" min-width="1180" height="700" resize>
      <el-container>
        <el-main>
          <el-container>
            <el-aside style="width:210px;">
              <vxe-table :data="tableData" height="90%" border align="center">
                <vxe-table-column :title="$t('tb_menu_index')" type="seq" width="50px"></vxe-table-column>
                <vxe-table-column :title="$t('tb_dieCoordinate')" field="DIEPOS" width="80px"></vxe-table-column>
                <vxe-table-column :title="$t('tb_layout')" field="LAYOUT" width="80px"></vxe-table-column>
              </vxe-table>
            </el-aside>
            <el-main>
              <el-container>
                <el-header style="height:25px;padding-right: 10px;">
                  <el-tag type="success" style="margin-left: 30px;">
                    {{ $t('tb_wafer_history_waferId') }}: {{waferData.waferid }};
                    {{ $t('tb_wafer_history_stripId') }} : {{stripdata.stripid}};
                    {{ $t('tb_wafer_history_stripId_loc') }} : {{stripLocation}};
                  </el-tag>
                </el-header>
                <el-main>
                  <v-wafermap ref="waferMapView" :wafermapdata="waferData" :isCross="false" :isTrace="false"
                    :interactive="true" :isMultiple="false" :isShowRuler="false"></v-wafermap>
                </el-main>
              </el-container>
            </el-main>
          </el-container>
        </el-main>
      </el-container>
    </vxe-modal>
    <!--用于导出数据用，不参与页面显示-->
    <vxe-table ref="GTable" style="display: none" align="center"
      :toolbar="{ id: 'toolbarMenu', refresh: true, export: true, zoom: true }">
      <vxe-table-column field="STRIP_ID" title="基板编号" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="WAFER_ID" title="晶圆编号" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="LAYOUT" title="芯片层级" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="CURR_PASS" title="当前工步" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="TOTAL_PASS" title="总工步" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="EQP_ID" title="设备编号" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="TRANSFER_POINT" title="提示的转移点位" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="ORIGIN_POINT" title="上报的转移点位" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="WAFER_X" title="晶圆X坐标" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="WAFER_Y" title="晶圆Y坐标" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="STRIP_X" title="基板X坐标" :minWidth="200"></vxe-table-column>
      <vxe-table-column field="STRIP_Y" title="基板Y坐标" :minWidth="200"></vxe-table-column>
    </vxe-table>
  </el-container>
</template>

<script>
import stripMap from "@/component/xstrip/strip.vue";
import waferMap from "@/component/xwafer/rawcanvas/Wafer.vue";
export default ({
  components: {
    "v-stripmap": stripMap,
    "v-wafermap": waferMap
  },
  data() {
    return {
      lotId: "WXXX1211080.215",//this.GLOBAL.stripMapEdit_lotID,
      stripId: "",
      stripDataList: [],
      waferTraceList: [],
      waferTraceData: {
        WAFER_ID: "",
        LAYOUT: "",
        EQP_ID: "",
        EQP_TYPE: "",
        CURR_PASS: "",
        TOTAL_PASS: "",
        DEVICE_ID: "",
        FNLOC: "",
        FFROT: "",
        DIEPOS: "",//Die坐标
        CUST_ID: "",//客户编号
      },
      waferData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      },
      multiDieList: [],//多die坐标集合
      tableHeight: window.innerHeight - 170,
      stripdata: {  //基本图数据
        stripid: "",
        eqpId: "",
        modelId: "",
        eqpType: "",
        eventUser: "",
        eventName: "",
        eventTime: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        colormapping: {},
      },
      ww: 20,
      hh: 20,
      gap: 2,
      interactive: true,
      buttonMode: false,
      stripEqpInfo: {
        lot_CurrPass: "",
        lot_TotalPass: "",
        lot_CurrModelId: "",
        lot_CurrEqpType: "",
        lot_LotOrderLine: "",
        lot_StripEqpId: "",
      },
      stripTraceMap: [],//基板上基板块对应的wafer信息
      stripImgLoacationToEqpLoacation: [],//Strip Img和设备对应关系
      modalShow: false,//控制弹框是否显示
      tableData: [],
      stripLocation:''
    }
  },
  methods: {
    //查询功能
    getStripList() {
      this.stripDataList = [];
      this.clearStripdata();
      this.waferTraceList = [];
      if (!this.lotId && !this.stripId) {
        this.$show.openWarning(this.$t('alert_strip_map_trace_002')); //请输入基板编号或者批次编号!
        return;
      }
      //判断输入的批次编号的格式是否正确
      if ((this.lotId ?? '') !== '' && (!this.lotId.indexOf(".") > 0 || this.lotId.split(".")[0]?.length != 11 || this.lotId.split(".")[1]?.length != 3)) {
        this.$show.openWarning(this.$t('Strip_Edit_Message_05')); //输入的批次编号格式不正确，请检查后重新输入！
        return;
      }
      //判断输入的基板编号格式是否正确
      if ((this.stripId ?? '') !== '' && (!this.stripId.indexOf(".") > 0 || this.stripId.split("-")[0].split(".")[0]?.length != 11 || this.stripId.split("-")[0].split(".")[1]?.length != 3)) {
        this.$show.openWarning(this.$t('alert_strip_map_trace_003')); //基板编号格式不正确！请检查！
        return;
      }

      let param = { LOT_ID: this.lotId, STRIP_ID: this.stripId }
      this.$api.StripMap.QueryStripEdit(param).then(res => {
        const { data } = res;
        if (data.colStripIds.length == 0) {
          this.$show.not_find_data();
        } else {
          this.stripDataList = data.colStripIds;
          this.stripEqpInfo.lot_CurrPass = data.lot_CurrPass;
          this.stripEqpInfo.lot_TotalPass = data.lot_TotalPass;
          this.stripEqpInfo.lot_CurrModelId = data.lot_CurrModelId;
          this.stripEqpInfo.lot_CurrEqpType = data.lot_CurrEqpType;
          this.stripEqpInfo.lot_LotOrderLine = data.lot_LotOrderLine;
          this.stripEqpInfo.lot_StripEqpId = data.lot_StripEqpId;
        }
      })
    },
    //双击表格行触发功能
    handleStripSelected({ row }) {
      let parm = {
        STRIP_ID: row.STRIP_ID,
        MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
        EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
        CURR_PASS: this.stripEqpInfo.lot_CurrPass,
        TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
        LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine
      };
      this.$api.StripMap.GetMultiDieInfo(parm).then(result => {
        const { data } = result;
        if (!data.IsOk) {
          this.$show.openFailed(data?.Msg);
          return;
        } else {
          this.stripdata = {
            stripid: data.stripMapInfo.STRIP_ID,
            eqpId: data.stripMapInfo.EQP_ID,
            modelId: data.stripMapInfo.MODEL_ID,
            eqpType: data.stripMapInfo.EQP_TYPE,
            eventUser: data.stripMapInfo.EVENT_USER,
            eventName: data.stripMapInfo.EVENT_NAME,
            eventTime: data.stripMapInfo.EVENT_TIME,
            cellGrades: data.stripMapInfo.CELL_GRADES,
            row: data.stripMapInfo.ROWS,
            column: data.stripMapInfo.COLUMNS,
            block: data.stripMapInfo.BLOCK,
            colormapping: data.colormapping,
            goodCode: data.gooddefectcode,
            dummyCode: data.dummydefectcode,
          };
          this.stripTraceMap = data.stripTraceMap;
          this.stripImgLoacationToEqpLoacation = data.stripImgLoacationToEqpLoacation;
        }
      })
    },
    //通过基板中的基板块追溯基板块对应的wafer信息
    handleStripTrace(val) {
      this.waferTraceList = [];
      //将人视角对应的基板坐标转换为设备上的基板坐标
      let location = this.addWhiteSpace(val);
      this.stripLocation = location
      let stripEqpLocation = this.stripImgLoacationToEqpLoacation[location];
      //将基板块对应的所有wafer信息找出来
      this.stripTraceMap.map(item => {
        let stripTraceInfo = this.findKey(stripEqpLocation, item.stripTraceMap);
        //判断stripTraceInfo是否有数据
        if ((stripTraceInfo ?? '') !== '') {
          stripTraceInfo = location.replaceAll(" ","") + stripTraceInfo.slice(3)
          //组装表格信息
          this.getTableData(stripTraceInfo);
        }
      });
      if (this.waferTraceList.length == 0) {
        this.$show.not_find_data();
      }
    },
    //组装表格信息
    getTableData(val) {
      this.clearWaferTraceData();
      let transferData = val.split(',');
      this.waferTraceData.DIEPOS = transferData[0] + ',' + transferData[1] + ',' + transferData[2] + ',' + transferData[3];
      this.waferTraceData.WAFER_ID = transferData[4];
      this.waferTraceData.EQP_ID = transferData[5];
      this.waferTraceData.MODEL_ID = transferData[6];
      this.waferTraceData.CURR_PASS = transferData[7];
      this.waferTraceData.TOTAL_PASS = transferData[8];
      this.waferTraceData.DEVICE_ID = transferData[9];
      this.waferTraceData.FNLOC = transferData[10];
      this.waferTraceData.FFROT = transferData[11];
      this.waferTraceData.LAYOUT = transferData[12];
      this.waferTraceData.CUST_ID = transferData[13];
      this.waferTraceList.push(this.waferTraceData);
    },
    //重置waferTraceData的数据
    clearWaferTraceData() {
      this.waferTraceData = {
        WAFER_ID: "",
        LAYOUT: "",
        EQP_ID: "",
        EQP_TYPE: "",
        CURR_PASS: "",
        TOTAL_PASS: "",
        DEVICE_ID: "",
        FNLOC: "",
        FFROT: "",
        DIEPOS: "",//Die坐标
      }
    },
    //重置基板图数据
    clearStripdata() {
      this.stripdata = {  //基本图数据
        stripid: "",
        eqpId: "",
        modelId: "",
        eqpType: "",
        eventUser: "",
        eventName: "",
        eventTime: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        colormapping: {},
      }
    },
    //清除wafer数据
    clearWaferData() {
      this.waferData = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      };
      // this.priewAngle = 0;//清除wafer图数据 也要重置wafer角度
    },
    /**
     * 往坐标字符串中加空格
     * 例如坐标(5,6)经过该方法后变为(5, 6)
     */
    addWhiteSpace(val) {
      let locations = val.split(',');
      return `${locations[0]}, ${locations[1]}`
    },
    //去掉字符串里的空格
    delWhiteSpace(val) {
      return val?.replace(/\s*/g, "")
    },
    findKey(value, obj) {
      let traceInfo = "";
      Object.keys(obj).find((k) => {
        if (k == value) {
          traceInfo = obj[k];
          return obj[k];
        }
      })
      return traceInfo;
    },
    //双击表格 查询对应的wafer详细信息
    getWaferDetailInfo({ row }) {
      this.modalShow = true;
      this.multiDieList = [];
      this.tableData = [];
      let parm = {
        WAFER_ID: row.WAFER_ID,
        MODEL_ID: row.MODEL_ID,
        DEVICE_ID: row.DEVICE_ID,
        EQP_ID: row.EQP_ID,
        CURR_PASS: row.CURR_PASS
      };
      this.$api.StripMap.GetWaferBinList(parm).then(res => {
        const { data } = res;
        var waferMapInfo = data.WaferMapInfo;
        if (data.IsOk) {
          this.waferData.row = waferMapInfo.ROWS * 1;
          this.waferData.column = waferMapInfo.COLUMNS * 1;
          this.waferData.sourceText = waferMapInfo.BIN_LIST
          this.waferData.waferid = waferMapInfo.WAFER_ID;
          this.waferData.goodBin = waferMapInfo.EQ_BCEQU.split(",");
          //将waferTraceDataList中与被选中的WaferId相同的数据筛选出来
          let multiDieTrace = this.waferTraceList.filter(item => item.WAFER_ID == row.WAFER_ID);
          //组装 多die的数据
          multiDieTrace.map(item => {
            let position = item.DIEPOS.split(',');
            let waferPos = { dieX: position[2], dieY: position[3] };

            let traceData = { "LAYOUT": item.LAYOUT, "DIEPOS": position[2] + ',' + position[3] };
            this.tableData.push(traceData);
            this.multiDieList.push(waferPos);
          });
        }
      });
    },
    //转移记录导出功能
    exportTransferData() {
      let that = this
      let param = {
        LOT_ID: this.lotId,
        STRIP_ID: this.stripId
      }
      this.$api.StripMap.ExportMultiDieTransferData(param).then(res => {
        let exArr = that.$utils.toArray(res.data.list)
        this.$refs.GTable.exportData({
          type: 'csv',
          data: exArr
        });
      })
    },
    //在wafer图上显示多die
    setMultiDiePosition(obj) {
      this.$refs.waferMapView.setMultipointShow(obj);
    }
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 170
    }
  },
  watch: {
    waferData: {
      handler(newVal) {
        console.log("waferData数据变化", newVal);
        this.$nextTick(() => {
          if (newVal.row != 0) {
            this.setMultiDiePosition(this.multiDieList);
          }
        })
      },
      deep: true,
    },
  }
})
</script>

<style lang="scss" scoped>
.el-header,
.el-main,
.el-footer,
.el-container {
  padding: 0 !important;
}
</style>