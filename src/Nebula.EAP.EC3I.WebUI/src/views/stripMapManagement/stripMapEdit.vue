<template>
  <el-container>
    <!-- StripMap修改 -->
    <el-header height="auto">
      <vxe-form :data="formData">
        <el-row>
          <el-col :span="16">
            <!-- 批次号 -->
            <vxe-form-item class="vxe-frm-item" title-width="65" title-align="right"
              :title="$t('frm_item_strip_edit_lotId')" field="LotId">
              <template v-slot>
                <vxe-input v-model="formData.LOT_ID" :placeholder="$t('alert_strip_editByLot_01')" class="input-width">
                </vxe-input>
              </template>
            </vxe-form-item>
            <!-- 基板编号 -->
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_edit_stripId')" field="StripId">
              <template v-slot>
                <vxe-input v-model="formData.STRIP_ID" :placeholder="$t('alert_strip_map_dieIdSearch_001')"
                  class="input-width"></vxe-input>
              </template>
            </vxe-form-item>
            <!-- 来料编号 -->
            <vxe-form-item :title="$t('frm_item_strip_edit_income_stripId')" field="fileName">
              <template v-slot>
                <vxe-input v-model="formData.FILE_NAME" class="input-width"></vxe-input>
              </template>
            </vxe-form-item>
            <!-- 查询 -->
            <vxe-form-item>
              <template v-slot>
                <vxe-button type="button" status="primary" icon="fa fa-search" :content="$t('frm_item_query')"
                  @click="queryStripMapEdit"></vxe-button>
              </template>
            </vxe-form-item>
            <!-- 拒料代码 -->
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_edit_reject_code')">
              <vxe-select v-model="mesRejectCode" class="input-width">
                <vxe-option v-for="(item, index) in mesRejectCodeList" 
                  :key="index" 
                  :value="item.DEFECT_CODE"
                  :label="item.CODE_NAME+'---'+item.REMARK">
                </vxe-option>
              </vxe-select>
            </vxe-form-item>
            <!-- 拒料代码及不良原因 条件必填提示 -->
            <vxe-form-item>
              <template #default>
                <span style="color: red;">{{ $t('title_strip_edit_06') }}</span>
              </template>
            </vxe-form-item>
          </el-col>

          <el-col :span="8">
            <!-- NoDie数量 -->
            <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_strip_edit_noDieQty')" field="noDieQty">
              <template v-slot>
                <vxe-input class="statis-input" v-model="statisticsData.noDieQty" disabled style="width: 50px">
                </vxe-input>
              </template>
            </vxe-form-item>
            <!-- 好品数量 -->
            <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_strip_edit_goodQty')" field="goodQty">
              <template v-slot>
                <vxe-input class="statis-input" v-model="statisticsData.goodQty" disabled style="width: 50px">
                </vxe-input>
              </template>
            </vxe-form-item>
            <!-- 坏品数量 -->
            <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_strip_edit_ngQty')" field="ngQty">
              <template v-slot>
                <vxe-input class="statis-input" v-model="statisticsData.ngQty" disabled style="width: 50px"></vxe-input>
              </template>
            </vxe-form-item>
            <!-- XOUT数量 -->
            <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_strip_edit_xOutQty')" field="xOutQty">
              <template v-slot>
                <vxe-input class="statis-input" v-model="statisticsData.xOutQty" disabled style="width: 50px">
                </vxe-input>
              </template>
            </vxe-form-item>
            <!-- 待料数量 -->
            <vxe-form-item class="vxe-frm-item-small" :title="$t('tb_strip_edit_dummyQty')" field="dummyQty">
              <template v-slot>
                <vxe-input class="statis-input" v-model="statisticsData.dummyQty" disabled style="width: 50px">
                </vxe-input>
              </template>
            </vxe-form-item>
            <!-- 更多记录 -->
            <vxe-form-item class="vxe-frm-item-small">
              <template v-slot>
                <vxe-button type="button" status="primary" :content="$t('frm_item_see_more')" @click="getStripRecords">
                </vxe-button>
              </template>
            </vxe-form-item>
          </el-col>
        </el-row>

      </vxe-form>
    </el-header>
    <el-main>
      <el-container>
        <el-aside width="250px" class="strip-map-edit-aside">
          <vxe-table show-overflow keep-source ref="xTableGrid" highlight-current-row :height="tableHeight"
            :auto-resize="true" :loading="loading" :data="stripMapList" @cell-click="handleStripSelected"
            :scroll-y="{ gt: -1 }">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left" align="center">
            </vxe-table-column>
            <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="200"></vxe-table-column>
          </vxe-table>
        </el-aside>
        <el-container class="strip-map-edit-container-sub2">
          <el-header style="height: auto">
            <vxe-form :data="editData">
              <div style="display:flex; align-items:center;justify-content: space-between;">
                <div>
                  <!-- DefectCode -->
                  <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_edit_defectCode')"
                    :v-show="isEqpsLSSelectShow">
                    <vxe-select v-model="modifyCode" style="width:85px">
                      <vxe-option v-for="item in modifyCodeDescs" :key="item.value" :value="item.value"
                        :label="item.label" :disabled="item.disabled"></vxe-option>
                    </vxe-select>
                  </vxe-form-item>
                  <!-- 修改 -->
                  <vxe-form-item>
                    <template v-slot>
                      <vxe-button type="button" status="primary" icon="fa fa-edit"
                        :content="$t('frm_item_strip_edit_mdf')" @click="ConfigUpdate"></vxe-button>
                    </template>
                  </vxe-form-item>
                  <!-- 修改全部 -->
                  <vxe-form-item class="vxe-frm-item-small">
                    <template v-slot>
                      <vxe-button type="button" status="danger" icon="fa fa-edit"
                        :content="$t('frm_item_strip_edit_mdfAll')" @click="ConfigUpdateAll"></vxe-button>
                    </template>
                  </vxe-form-item>
                  <!-- 还原 -->
                  <vxe-form-item class="vxe-frm-item-small">
                    <template v-slot>
                      <vxe-button type="button" status="info" icon="fa fa-repeat"
                        :content="$t('frm_item_strip_edit_restore')" @click="ConfigRestore"></vxe-button>
                    </template>
                  </vxe-form-item>
                  <!-- 保存 -->
                  <vxe-form-item class="vxe-frm-item-small">
                    <template v-slot>
                      <vxe-button type="button" status="success" icon="fa fa-save"
                        :content="$t('frm_item_strip_edit_save')" @click="ConfigSave"></vxe-button>
                    </template>
                  </vxe-form-item>
                </div>
                <div style="display:flex; align-items:center;padding-right: 15px;">
                  <vxe-form-item class="vxe-frm-item-small" :title="$t('is_tile')">
                    <template v-slot>
                      <vxe-switch v-model="isTile" :open-label="$t('tb_menu_yes')" :close-label="$t('tb_menu_no')"></vxe-switch>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item class="vxe-frm-item-small" :title="'X:'">
                    <template v-slot>
                      <vxe-input class="location-input" v-model="selectedBin.x" :disabled="!!!clickStripRow" @blur="showLocation"></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item class="vxe-frm-item-small" :title="'Y:'">
                    <template v-slot>
                      <vxe-input class="location-input" v-model="selectedBin.y" :disabled="!!!clickStripRow" @blur="showLocation"></vxe-input>
                    </template>
                  </vxe-form-item>
                  <div class="legendFive">
                    <span class="legend good-legend">GOOD</span>
                    <span class="legend dummy-legend">DUMMY</span>
                    <span class="legend no-die-legend">NODIE</span>
                    <span class="legend reject-legend">REJECT</span>
                    <span class="legend x-out-legend">X-OUT</span>
                  </div>
                </div>
              </div>
            </vxe-form>
          </el-header>
          <el-main class="strip-map-edit-main">
            <v-stripmap id="stripmap" ref="stripMapView" :stripmapdata="stripdata" :interactive="interactive"
              :buttonMode="buttonMode" :ww="ww" :hh="hh" :gap="gap" :isShowLoacation="true" :isOffSetOne="true"
              :isShowStripDetail="true" :isCross="false" :isTrace="true" :isFrameSelection="true" :isTile="isTile"
              @handleSaveStrip="handleSaveStrip" @handleMouseOver="handleMouseOver" @HandleGradeIndexArr="HandleGradeIndexArr">
            </v-stripmap>
            <!-- <div>
              <stripmap-hist id="stripmapHist" ref="stripmapHistView" :stripmapdataList="isShowMore ? [] : stripMapHistDatas" :ww="ww"
                :hh="hh" :gap="gap" :isShowLoacation="true" :isOffSetOne="true" :isShowStripDetail="true">
              </stripmap-hist>
            </div> -->
          </el-main>
        </el-container>
      </el-container>
    </el-main>

    <!-- Strip履历弹框 -->
    <stripmap-hist-model v-if="isShowMore" ref="stripMapHistModel" :modalHeight="modalheight"
      :ww="ww" :gap="gap" @modelClose="modelClose"></stripmap-hist-model>
  </el-container>
</template>

<script>
import drawMap from "@/component/xstrip/strip.vue";
import stripMapHist from "@/component/xstrip/stripHist.vue";
import stripMapHistModel from "@/component/VStripHistModal.vue";
export default {
  name: "stripMapEdit",
  data() {
    return {
      selectedBin: {
        x: "",
        y: "",
      },
      loading: false,
      mesRejectCodeList: [],
      isEqpsLSSelectShow: false,
      statisticsData: {
        goodQty: "",
        ngQty: "",
        noDieQty: "",
        xOutQty: "",
        dummyQty: "",
      },
      formData: {
        EQP_ID: "",
        LOT_ID: this.GLOBAL.stripMapEdit_lotID,
        STRIP_ID: "",
      },
      editData: {
        defectCode: "",
      },
      stripMapList: [], // For StripMap Generate
      stripdata: {
        stripid: "",
        eqpId: "",
        modelId: "",
        eqpType: "",
        eventUser: "",
        eventName: "",
        eventTime: "",
        cellGrades: "",
        rejectRemark: [],
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        colormapping: {},
      },
      stripMapLaser: "", //打标机的CellGrades
      stripEqpInfo: {
        searchForm_LotId: "",
        lot_CurrPass: "",
        lot_TotalPass: "",
        lot_CurrModelId: "",
        lot_CurrEqpType: "",
        lot_LotOrderLine: "",
        lot_StripEqpId: "",
      },
      ww: 20,
      hh: 20,
      gap: 2,
      interactive: true,
      buttonMode: false,
      modifyCode: "",
      modifyCodeDescs: [],
      rejectCode: "R",
      nodieCode: "N",
      xoutCode: "9",
      mesRejectCode: '',//拒料代码 
      clickStripRow: null,
      formItems: [],
      stripList: [],
      showEdit: false,
      submitLoading: false,
      modalwidth: (screen.width * 2) / 3,
      modalheight: (screen.height * 2) / 3,
      tableHeight: window.innerHeight - 230, 
      dealCellGrades: [], //基板块对应的编码(用DEFECT_CODE替换后的编码)集合
      containerName: undefined,
      tablePage: {
        currentPage: 1,
        pageSize: 5,
        totalResult: 0,
      },
      pageSizes: [5, 10, 20, 30],
      stripMapHistDatas: [],//上一工站的基板历史数据
      isShowMore: false,
      isTile:true
    };
  },
  components: {
    "v-stripmap": drawMap,
    "stripmap-hist": stripMapHist,
    "stripmap-hist-model": stripMapHistModel,
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 230
    }
  },
  methods: {
    //查询
    queryStripMapEdit() {
      this.clearStripData();//清除基板图
      this.stripMapHistDatas = []; //清除上一站基板图
      this.clearStatisticsData();
      //清空基板列表数据
      this.stripMapList = [];
      //清空拒料代码
      this.mesRejectCodeList = []; 
      //清空dealCellGrades
      this.dealCellGrades = []
      if (!this.formData.LOT_ID && !this.formData.STRIP_ID && !this.formData.FILE_NAME) {
        this.$show.openWarning(this.$t("alert_strip_map_generate_001")); //"请输入基板编号或者批次编号!"
        return;
      }
      else {
        //判断批次号的格式
        if (!this.formData.LOT_ID.isNullOrWhiteSpace()) {
          if ((!this.formData.LOT_ID.indexOf('.') > 0 || this.formData.LOT_ID.split('.')[0].length != 11 || this.formData.LOT_ID.split('.')[1].length != 3)) {
            this.$show.openWarning(this.$t('alert_strip_map_sum_002'))  //"输入的批次编号不正确"
            return
          }
        }
        //判断基板号格式
        if (!this.formData.STRIP_ID.isNullOrWhiteSpace()) {
          console.log(this.formData.STRIP_ID.split("-")[0].split(".")[0].length != 11, this.formData.STRIP_ID.split("-")[0].split(".")[1].length != 3);
          if (!this.formData.STRIP_ID.indexOf(".") > 0 || this.formData.STRIP_ID.split("-")[0].split(".")[0].length != 11 || this.formData.STRIP_ID.split("-")[0].split(".")[1].length != 3) {
            this.$show.openWarning(this.$t("alert_strip_map_trace_003")); //"输入的基板编号不正确！"
            return;
          }
        }
      }

      this.loading = true;
      const _$this = this
      this.$api.StripMap.QueryStripEdit(_$this.formData)
        .then((result) => {
          this.loading = false;
          const { data } = result;
 
          this.isEqpsLSSelectShow = data.isEqpsLSSelectShow;
          this.stripMapList = data.colStripIds;
          this.mesRejectCodeList = data.lstMesRejectCode;
          this.stripEqpInfo = {
            searchForm_LotId: _$this.formData.LOT_ID,
            lot_CurrModelId: data.lot_CurrModelId,
            lot_CurrEqpType: data.lot_CurrEqpType,
            lot_CurrPass: data.lot_CurrPass,
            lot_TotalPass: data.lot_TotalPass,
            lot_LotOrderLine: data.lot_LotOrderLine,
            lot_StripEqpId: data.lot_StripEqpId,
          };
          this.clickStripRow = null;
          this.selectedBin.x = null;
          this.selectedBin.y = null;
        })
        .catch(function (error) {
          console.log(error);
          this.clearStatisticsData();
          //_this.$show.openWarning(error)
          this.loading = false;
        });
    },
    //双击“基板列表”表格单元行触发的事件
    handleStripSelected({ row }) {
      this.stripMapLaser = "";
      this.modifyCodeDescs = [];
      this.stripMapHistDatas = [];//清空基板历史数据信息 
      this.dealCellGrades = [];//重置this.dealCellGrades中的数据
      this.selectedBin.x = "";
      this.selectedBin.y = "";
      this.clickStripRow = row;
      let parm = {
        STRIP_ID: row.STRIP_ID,
        LOT_ID: this.stripEqpInfo.searchForm_LotId,
        MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
        EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
        CURR_PASS: this.stripEqpInfo.lot_CurrPass,
        TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
        LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine,
        LOT_STATE: this.stripEqpInfo.lot_MesLotState,
      };
      this.loading = true;
      this.$api.StripMap.QueryStripMapByStripId(parm)
        .then((result) => {
          const { data } = result;
          if (!data.IsOk) {
            this.clearStripData();
            this.statisticsData = {
              goodQty: 0,
              dummyQty: 0,
              xOutQty: 0,
              ngQty: 0,
              noDieQty: 0,
            };
            this.$show.openFailed(data.Msg);
            this.loading = false;
            return;
          }
          this.stripMapLaser = data.stripmaplaser;
          let newModifyCodes = [];
          for (let key in data.modifycodelist) {
            newModifyCodes.push({
              label: key,
              value: data.modifycodelist[key],
              disabled:key === 'X-OUT'
            });
          }
 
          this.modifyCodeDescs = newModifyCodes;
          this.stripdata = {
            stripid: data.stripMapInfo.STRIP_ID,
            eqpId: data.stripMapInfo.EQP_ID,
            modelId: data.stripMapInfo.MODEL_ID,
            eqpType: data.stripMapInfo.EQP_TYPE,
            eventUser: data.stripMapInfo.EVENT_USER,
            eventName: data.stripMapInfo.EVENT_NAME,
            eventTime: data.stripMapInfo.EVENT_TIME,
            cellGrades: data.stripMapInfo.CELL_GRADES,
            rejectRemark: data.currStripAlarmHist,
            row: data.stripMapInfo.ROWS,
            column: data.stripMapInfo.COLUMNS,
            block: data.stripMapInfo.BLOCK,
            colormapping: data.colormapping,
            goodCode: data.gooddefectcode,
            dummyCode: data.dummydefectcode,
            currentPass: data.stripMapInfo.CURR_PASS,
          };
          // console.log("基板信息", this.stripdata);
          let newQty = {
            goodQty: data.goodqty,
            dummyQty: data.dummyqty,
            xOutQty: data.xoutqty,
            ngQty: data.rejectqty,
            noDieQty: data.nodieqty,
          };
          this.statisticsData = newQty;
          if (data.stripmapInfohist) {
            this.stripMapHistDatas.push({
              stripid: data.stripmapInfohist.STRIP_ID,
              eqpId: data.stripmapInfohist.EQP_ID,
              modelId: data.stripmapInfohist.MODEL_ID,
              eqpType: data.stripmapInfohist.EQP_TYPE,
              eventName: data.stripmapInfohist.EVENT_NAME,
              eventTime: data.stripmapInfohist.EVENT_TIME,
              eventUser: data.stripmapInfohist.EVENT_USER,
              cellGrades: data.stripmapInfohist.CELL_GRADES,
              rejectRemark: data.lastStripAlarmHist,
              row: data.stripmapInfohist.ROWS,
              column: data.stripmapInfohist.COLUMNS,
              block: data.stripmapInfohist.BLOCK,
              goodCode: "",
              dummyCode: "",
              rejectCode: "",
              nodieCode: "",
              xoutCode: "",
              colormapping: data.colormappinghist,
            });
            // console.log("基板历史信息", this.stripMapHistDatas);
          } else {
            this.stripMapHistDatas = [];
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
      this.loading = false;
    },
    //修改基板块的状态
    handleSaveStrip(val) {
      this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
        if (type === "confirm") {
          let stripPageV = {
            STRIP_ID: this.stripdata.stripid,
            LOT_ID: this.stripEqpInfo.searchForm_LotId,
            CELL_GRADES: val,
            EVENT_USER: this.$storage.user.get().user_id,
            MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
            EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
            CURR_PASS: this.stripEqpInfo.lot_CurrPass,
            TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
            LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine,
            EQP_ID: this.stripEqpInfo.lot_StripEqpId,
            GOODCODE: this.stripdata.goodCode,
            DUMMYCODE: this.stripdata.dummyCode,
            EVENT_NAME: "StripModify",
            CELL_GRADES_LAST: this.stripMapHistDatas[0]?.cellGrades,
            CELL_GRADES_LASER: this.stripMapLaser,
          };
          
          let manualAlarmList = [] 
          //该批次号有拒料代码 需要保存拒料信息
          if (this.mesRejectCodeList.length != 0) {
            manualAlarmList = this.$utils.toArray(this.dealCellGrades) 
          }
          this.$api.StripMap.UpdateStripMapByStripId(stripPageV,manualAlarmList).then((result) => {
            if (result.data.IsOk) { 
              this.$show.execSuccess();
              //reload
              this.handleStripSelected({ row: this.clickStripRow })
            } else {
              this.$show.openFailed(result.data.Msg);
            }
          });
        }
      });
    },
    handleMouseOver(val) {
      if (val != null && val != undefined) {
        this.selectedBin.x = val.split(",")[0];
        this.selectedBin.y = val.split(",")[1];
      }
    },
    //修改
    async ConfigUpdate() {
      //如果DefectCode为空 则不能修改
      if (!this.modifyCode) {
        this.$show.openWarning(this.$t('alert_strip_view_multi_03'))
        return;
      } 
      //判断该批次号是否有拒料信息
      if (this.mesRejectCodeList.length != 0) {
        //任何状态修改成坏品（NoDie,X-out,R）都需要记录每个点的不良原因
        if (['N','9','R'].includes(this.modifyCode) && !this.mesRejectCode) {
          this.$show.openWarning(this.$t('alert_strip_view_multi_10'))
          return;
        }
      }
      this.$refs.stripMapView.ConfigUpdate(this.modifyCode);
      this.mesRejectCode = null; 
    },
    //处理是坏品（NoDie,X-out,R）的基板块 
    HandleGradeIndexArr(val){
      if (!val) {
        return;
      }
      for (let i = 0; i < val.length; i++) {
        let param = {
          stripInfo: this.clickStripRow,
          selectedGrades: val[i] + ';' + this.mesRejectCode,
        }
        this.dealCellGrades.push(param);
      }
    }, 
    //修改全部
    async ConfigUpdateAll() {
      //如果DefectCode为空 则不能修改
      if (!this.modifyCode) {
        this.$show.openWarning(this.$t('alert_strip_view_multi_03'))
        return;
      } 
      //判断该批次号是否有拒料信息
      if (this.mesRejectCodeList.length != 0) {
        //任何状态修改成坏品（NoDie,X-out,R）都需要记录每个点的不良原因
        if (['N','9','R'].includes(this.modifyCode) && !this.mesRejectCode) {
          this.$show.openWarning(this.$t('alert_strip_view_multi_10'))
          return;
        }
      }
      //全部修改成坏品（NoDie,X-out,R）的基板  
      if (['N','9','R'].includes(this.modifyCode)) { 
        let allCellGrades = this.stripdata['cellGrades'].split(",") 
        this.dealCellGrades = this.$utils.toArray(allCellGrades).map((item,index)=>{
          let param = {
            stripInfo: this.clickStripRow,
            selectedGrades: index + ';' + this.mesRejectCode,
          }
          return param;
        }) 
      }else{ 
        this.dealCellGrades = []
      }    
      this.$refs.stripMapView.ConfigUpdateAll(this.modifyCode);
    },
    //还原
    ConfigRestore() { 
      this.dealCellGrades = []
      this.$refs.stripMapView.ConfigRestore()
    },
    //保存
    ConfigSave() {
      this.$refs.stripMapView.ConfigSave();
    },
    //更多记录
    getStripRecords() {
      if (this.clickStripRow == null) {
        this.$show.openWarning(this.$t('alert_strip_map_edit_01'));//请选中基板列表数据
        return;
      }
      let parm = {
        STRIP_ID: this.clickStripRow.STRIP_ID,
        LOT_ID: this.formData.LOT_ID,
      };
      this.isShowMore = true;
      this.$nextTick(() => {
        this.$refs.stripMapHistModel.showModel(parm);
      });

    },
    //清除好品数量、坏品数量、待料数量、Nodie数量的数据
    clearStatisticsData() {
      this.statisticsData = {
        goodQty: "",
        ngQty: "",
        noDieQty: "",
        xOutQty: "",
        dummyQty: "",
      }
    },
    //清除基板数据信息
    clearStripData() {
      this.stripdata = {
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
      };
    },
    modelClose() {
      this.isShowMore = false;
    },
    // 回显坐标
    showLocation(){
      if(/^\d+$/.test(this.selectedBin.x) && /^\d+$/.test(this.selectedBin.y)){
        this.$refs.stripMapView.ShowBin(`${this.selectedBin.x},${this.selectedBin.y}`)
      }
    }
  },
};
</script>

<style type="scss" scoped>
.strip-map-edit-container .strip-map-edit-header .vxe-frm-item {
  padding: 0 !important;
}

.strip-map-edit-container .strip-map-edit-main .vxe-frm-item {
  padding: 0 !important;
}

.strip-map-edit-container .strip-map-edit-header .vxe-frm-item-small {
  padding: 0 !important;
}

.strip-map-edit-container .strip-map-edit-header .vxe-frm-item-small .statis-input {
  width: 60px !important;
}

.location-input {
  width: 40px !important;
}

.strip-map-edit-container .strip-map-edit-header .vxe-frm-item-small .vxe-form--item-title {
  width: 120px !important;
}

.strip-map-edit-container {
  background-color: transparent;
}
.strip-map-edit-main{
  overflow: hidden;
}
.strip-map-edit-main .legend {
  display: inline-block;
  width: 60px;
  height: 20px;
  text-align: center;
  float: right;
}

.good-legend {
  background-color: limegreen;
  border: 1px solid black;
}

.dummy-legend {
  background-color: yellow;
  border: 1px solid black;
}

.no-die-legend {
  background-color: transparent;
  border: 1px solid black;
}

.reject-legend {
  background-color: red;
  border: 1px solid black;
}

.x-out-legend {
  background-color: dodgerblue;
  border: 1px solid black;
}

.strip-map-edit-container .strip-map-edit-header {
  /*background-color: blueviolet;*/
  height: auto !important;
  padding: 0;
}

.strip-map-edit-container .strip-map-edit-container-sub,
.strip-map-edit-container-sub2 {
  /*background-color: yellowgreen;*/
  height: 100%;
}


.strip-map-edit-container-sub .strip-map-edit-aside {
  /*background-color: #20a0ff;*/
  height: 100%;
}

.strip-map-edit-footer {
  /* background-color: greenyellow; */
  height: 30vh !important;
  padding: 0;
}

.bottomArrow {
  float: left;
  margin-left: 50%;
}

.strip-map-edit-container-sub2 .strip-map-edit-main .stripMapShow {
  background-color: lemonchiffon;
  /* width: 100%;
  height: 100% !important;
  text-align: left;
  vertical-align: bottom; */
}

.strip-map-edit-container-sub2 .strip-map-edit-main .stripMapShowHigh {
  background-color: lemonchiffon;
  /* width: 100%;
  height: 100% !important;
  text-align: left;
  vertical-align: bottom; */
}

.content {
  height: 100%;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}

/* 查询条件中的输入框和下拉框的长度 */
.input-width {
  width: 165px;
}
</style>
