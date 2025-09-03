<template>
  <el-container class="content">
    <!-- Strip生成 -->
    <el-header height="auto">
      <vxe-toolbar ref="toolbar" export custom style="background: #fff;padding: 0 5px">
        <template v-slot:buttons>
          <vxe-form>
            <el-row>
              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_lotId')" field="LotId">
                <template v-slot>
                  <vxe-input v-model="lotId" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>
            </el-row>
          </vxe-form>
        </template>
        <template v-slot:tools>
          <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStripMapGenerate"
            style="margin-right: 10px"></vxe-button>
        </template>
      </vxe-toolbar>
    </el-header>
    <el-main class="strip-map-generate-main">

      <vxe-table border align="center" show-overflow resizable keep-source ref="xTable" :highlight-hover-row="true"
        highlight-current-row :auto-resize="true" :height="tableHeight" :loading="loading" :data="tableData"
        :scroll-y="{ gt: -1 }" :export-config="tableExport" @cell-dblclick="editEvent">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="200">
        </vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="200">
        </vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="160">
        </vxe-table-column>
        <vxe-table-column field="GOOD_QTY" :title="$t('tb_strip_sum_goodQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="REJECT_QTY" :title="$t('tb_strip_sum_ngQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="DUMMY_QTY" :title="$t('tb_strip_sum_dummyQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="X_OUT_QTY" :title="$t('tb_strip_sum_xOutQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100">
        </vxe-table-column>
        <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100">
        </vxe-table-column>
        <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="120">
        </vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" min-width="120"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')" width="160">
        </vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager icon-prev-page="fa fa-angle-left" icon-jump-prev="fa fa-angle-double-left"
        icon-jump-next="fa fa-angle-double-right" icon-next-page="fa fa-angle-right" icon-jump-more="fa fa-ellipsis-h"
        :loading="loading" :current-page="tablePage.currentPage" :page-size="tablePage.pageSize"
        :total="tablePage.totalResult" :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]" style="background: #fff" @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>
    <!-- strip生成弹框 -->
    <vxe-modal v-model="modalShow" id="myModal" width="1248" height="600" min-width="1248" min-height="525"
      :title="$t('mu_stripgenerate')" storage transfer>
      <el-container>
        <!-- 基板列表 -->
        <el-aside style="width:200px;">
          <vxe-table show-overflow keep-source ref="xTableGrid" highlight-hover-row highlight-current-row height="500px"
            :auto-resize="true" :loading="loading" :data="stripList" @cell-click="handleStripidSelected"
            :scroll-y="{ gt: -1 }">
            <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="180px"></vxe-table-column>
          </vxe-table>
        </el-aside>
        <el-container>
          <!-- 生成数据信息 -->
          <el-aside>
            <vxe-form :data="formDataGenerate" title-align="right" title-width="100" :loading="loading">
              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_eqpId')" field="EqpId">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-normal" v-model="formDataGenerate.EqpId" disabled
                    :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>

              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_lotId')" field="lotId">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-normal" v-model="formDataGenerate.lotId" disabled
                    :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>

              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_stripId')" field="StripId">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-normal" v-model="formDataGenerate.StripId"
                    :placeholder="$t('frm_item_placeholder_txt')" @blur="StripIdBlurEvent"></vxe-input>
                </template>
              </vxe-form-item>

              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_rows')" field="Rows">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-narrow" v-model="formDataGenerate.Rows" disabled
                    :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>

              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_columns')" field="Columns">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-narrow" v-model="formDataGenerate.Columns" disabled
                    :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>

              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_block')" field="Block">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-narrow" v-model="formDataGenerate.Block" disabled
                    :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>
              <!-- 标记类型 标准化不需要该数据 暂时隐藏-->
              <!-- <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_markType')" field="MarkType">
                <template v-slot>
                  <vxe-input class="vxe-frm-input-small" v-model="formDataGenerate.MarkType"
                    :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item> -->
              <!-- 单个/全部 是MK文件上传时用到 标准化不需要该功能 暂时隐藏-->
              <!-- <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_generate_sglOrAll')" field="SglOrAll">
                <template v-slot>
                  <vxe-radio-group v-model="formDataGenerate.SglOrAll">
                    <vxe-radio-button label="Sgl" :content="$t('frm_item_strip_single')"></vxe-radio-button>
                    <vxe-radio-button label="All" :content="$t('frm_item_strip_Total')"></vxe-radio-button>
                  </vxe-radio-group>
                </template>
              </vxe-form-item> -->

              <vxe-form-item class="vxe-frm-item" style="text-align:center" :span="24">
                <!-- <template v-slot> -->
                <vxe-button style="text-align:center" type="button" status="primary"
                  :content="$t('frm_item_strip_generate_gnrt')" @click="createStripMapGenerate"></vxe-button>
                <!-- 批量上传功能 -->
                <el-upload :before-upload="batchGenerateStripMap" action="" :show-file-list="false"
                  accept="text/.xls/.xlsx" style="float:right">
                  <vxe-button type="primary" :content="$t('tb_batch_generate')"> </vxe-button>
                </el-upload>

                <!-- MK文件上传功能 标准化不需要该功能 暂时隐藏 -->
                <!-- <vxe-button type="button" status="primary" :content="$t('frm_item_strip_generate_upload')"
                    @click="insertStripMapUploadRecord"></vxe-button> -->
                <!-- </template> -->
              </vxe-form-item>
            </vxe-form>
          </el-aside>
          <!-- 基板图 -->
          <el-main>
            <v-stripmap id="stripmap" ref="stripMapView" :stripmapdata="stripdata" :isOffSetOne="true" :ww="ww"
              :isShowLoacation="true" :hh="hh" :gap="gap">
            </v-stripmap>
          </el-main>
        </el-container>
      </el-container>
    </vxe-modal>
  </el-container>
</template>

<script>

import drawMap from "@/component/xstrip/strip.vue";
import XLSX from "xlsx"

export default {
  name: "stripMapGenerate",

  data() {
    return {
      selectedRow: null,
      isExist: false,
      modalShow: false,
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      sourceText: '',
      loading: false,
      lotId: this.GLOBAL.stripMapGenerate_lotID,
      formDataGenerate: {
        EqpId: this.GLOBAL.stripMapGenerate_eqpId,
        lotId: this.GLOBAL.stripMapGenerate_lotID,
        StripId: this.GLOBAL.stripMapGenerate_stripId,
        Rows: "",
        Columns: "",
        Block: "",
        MarkType: "T",
        SglOrAll: "Sgl",
      },
      tableData: [],
      stripMapList: [], // For StripMap Generate
      originStripMapList: [],//只用于存放查询时拿到的 该批次下的所有strip信息
      stripList: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      tableHeight: "100%",
      stripdata: {
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: {},
      },
      stripEqpInfo: {
        lot_CurrPass: "",
        lot_TotalPass: "",
        lot_CurrModelId: "",
        lot_CurrEqpType: "",
        lot_LotOrderLine: "",
        lot_StripEqpId: "",
      },
      colormapping: {},
      generateCode: "",
      ww: 20,
      hh: 20,
      gap: 2,
      newgenerateStripData: {
        EQP_ID: "",
        LOT_ID: "",
        STRIP_ID: "",
        ROWS: 0,
        COLUMNS: 0,
        BLOCK: 0,
        CELL_GRADES: "",
        EVENT_USER: "",
        CURR_PASS: "",
        TOTAL_PASS: "",
      },
    };
  },


  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.toolbar)
    })
  },
  components: {
    "v-stripmap": drawMap,
  },
  methods: {
    //查询StripId 是否存在
    find(source, stripId) {
      this.isExist = false;
      source.map(item => {
        if (item.STRIP_ID == stripId) {
          return this.isExist = true;
        }
      });
      return this.isExist;
    },
    //基板编号输入框失去焦点触发的事件
    StripIdBlurEvent() {
      this.newgenerateStripData = {
        EQP_ID: "",
        LOT_ID: "",
        STRIP_ID: "",
        ROWS: 0,
        COLUMNS: 0,
        BLOCK: 0,
        CELL_GRADES: "",
        EVENT_USER: "",
        CURR_PASS: "",
        TOTAL_PASS: "",
      };

      //判断输入的基板编号是否存在左侧的表格栏中
      if (this.find(this.originStripMapList, this.formDataGenerate.StripId)) {
        this.originStripMapList.forEach(item => {
          //如果存在则右侧的基板图显示存在的基板状态图
          if (item.STRIP_ID == this.formDataGenerate.StripId) {
            this.stripdata.cellGrades = item.CELL_GRADES;
            return;
          }
        });
        return;
      }
      this.generateStripMap();
    },
    //生成新的基板图
    async generateStripMap() {
      if (this.generateCode == "") {
        await this.$api.StripMap.GetGenerateCodeByEqpID(
          this.formDataGenerate.EqpId,
          this.stripEqpInfo.lot_LotOrderLine,
          this.formDataGenerate.lotId
        ).then((result) => {
          if (result) {
            if (result.data.IsOk == false) {
              this.$show.openWarning(result.data.Msg); //"Code不存在"
              return;
            }
            this.generateCode = result.data.generateCode;
            this.colormapping = result.data.colorMapping;
          }
        });
      }
      let row = Number(this.formDataGenerate.Rows);
      let column = Number(this.formDataGenerate.Columns);
      let block = Number(this.formDataGenerate.Block);
      this.sourceText = "";
      if (row > 0 && column > 0 && block > 0) {
        for (let y = 0; y < row; y++) {
          for (let x = 0; x < column * block; x++) {
            this.sourceText += this.generateCode + ",";
          }
        }
      }
      this.sourceText = this.sourceText.substr(0, this.sourceText.length - 1);
      console.log("this.sourceText", this.sourceText);
      this.stripdata = {
        stripid: this.formDataGenerate.StripId,
        cellGrades: this.sourceText,
        row: row,
        column: column,
        block: block,
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: this.colormapping,
      };

      this.newgenerateStripData = {
        EQP_ID: this.formDataGenerate.EqpId,
        LOT_ID: this.formDataGenerate.lotId,
        STRIP_ID: this.formDataGenerate.StripId,
        ROWS: Number(this.formDataGenerate.Rows),
        COLUMNS: Number(this.formDataGenerate.Columns),
        BLOCK: Number(this.formDataGenerate.Block),
        CELL_GRADES: this.sourceText,
        EVENT_USER: this.$storage.user.get().user_id,
        CURR_PASS: this.stripEqpInfo.lot_CurrPass,
        TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
      };
    },

    // 生成 Strip数据
    createStripMapGenerate() {
      this.newgenerateStripData = {
        EQP_ID: this.formDataGenerate.EqpId,
        LOT_ID: this.formDataGenerate.lotId,
        STRIP_ID: this.formDataGenerate.StripId,
        ROWS: Number(this.formDataGenerate.Rows),
        COLUMNS: Number(this.formDataGenerate.Columns),
        BLOCK: Number(this.formDataGenerate.Block),
        CELL_GRADES: this.sourceText,
        EVENT_USER: this.$storage.user.get().user_id,
        CURR_PASS: this.stripEqpInfo.lot_CurrPass,
        TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
      }
      //检查输入的基板号是否存在 
      if (this.find(this.originStripMapList, this.newgenerateStripData.STRIP_ID)) {
        this.$show.openWarning(this.$t('alert_strip_map_generate_007'));
        return;
      }
      //  检查输入的基板编号格式是否正确
      if (this.formDataGenerate.StripId.length != 18 || this.formDataGenerate.StripId.indexOf("-") < 0 || this.formDataGenerate.StripId.split("-")[0].length != 15 || this.formDataGenerate.StripId.split("-")[1].length != 2) {
        this.$show.openWarning(this.$t('Strip_Edit_Message_03'));
        return;
      }
      if (this.newgenerateStripData.STRIP_ID.isNullOrWhiteSpace()) {
        this.$show.openFailed(this.$t("alert_strip_map_dieIdSearch_001"));
        return;
      }
      if (this.newgenerateStripData.EQP_ID.isNullOrWhiteSpace()) {
        this.$show.openFailed(this.$t("msg_addeqp_002"));
        return;
      }
      if (this.newgenerateStripData.LOT_ID.isNullOrWhiteSpace()) {
        this.$show.openFailed(this.$t("Strip_Edit_Message_02"));
        return;
      }
      if (this.newgenerateStripData.BLOCK == 0 || this.newgenerateStripData.BLOCK == null) {
        this.$show.openFailed(this.$t("alert_strip_genarate_04"));
        return;
      }
      if (this.newgenerateStripData.BLOCK <= 0) {
        this.$show.openFailed(this.$t("alert_strip_generate_06"));
        return;
      }
      // if (this.newgenerateStripData.FILE_NAME.isNullOrWhiteSpace())  {
      //   this.$show.openFailed(this.$t("tb_file_name_not_empty"));
      //   return;}
      if (this.newgenerateStripData.COLUMNS == 0 || this.newgenerateStripData.COLUMNS == null) {
        this.$show.openFailed(this.$t("tb_colunms_notempty"));
        return;
      }
      if (this.newgenerateStripData.COLUMNS <= 0) {
        this.$show.openFailed(this.$t("tb_colunms_notempty"));
        return;
      }
      if (this.newgenerateStripData.ROWS == 0 || this.newgenerateStripData.ROWS == null) {
        this.$show.openFailed(this.$t("tb_rows_not_empty"));
        return;
      }
      if (this.newgenerateStripData.ROWS <= 0) {
        this.$show.openFailed(this.$t("tb_rows_000X"));
        return;
      }
      this.$XModal.confirm(this.$t("alert_strip_map_generate_002"))
        .then((type) => {
          //'是否确定生成StripMap并保存?'
          if (type === "confirm") {
            // Todo 20201221 后台数据更新待完成
            this.$api.StripMap.CreateStrip(this.newgenerateStripData)
              .then((result) => {
                if (result.data.IsOk == true) {
                  this.$show.execSuccess();
                  this.editEvent(this.selectedRow);
                  this.queryStripMapGenerate();
                } else if (result.data.IsOk == false) {
                  this.$show.openFailed(result.data.Msg);
                }
              })
              .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
              });
            this.newgenerateStripData = {
              EQP_ID: "",
              LOT_ID: "",
              STRIP_ID: "",
              ROWS: 0,
              COLUMNS: 0,
              BLOCK: 0,
              CELL_GRADES: "",
              EVENT_USER: "",
              CURR_PASS: "",
              TOTAL_PASS: "",
            };
          }
        });
    },

    // Mark文件上传
    insertStripMapUploadRecord() {
      if (!this.formDataGenerate.MarkType) {
        this.$show.openWarning(this.$t("alert_strip_map_generate_003")); //"请输入Mark类型!"
        return;
      }
      if (this.stripMapList.Count == 0) {
        this.$show.openWarning(this.$t("alert_strip_map_generate_004")); //"未查询得到StripMap信息!"
        return;
      }

      let listUploadStripMap = [];
      //MK文件生成并上传的功能只能上传基板的EVENT_NAME为StripCreate的基板
      if (this.formDataGenerate.SglOrAll === "All") {
        this.stripMapList.map(item => {
          if (item.EVENT_NAME == 'StripCreate') {
            listUploadStripMap.push(item);
          }
        })
      } else {//只上传一条数据
        this.stripMapList.map(item => {
          if (item.STRIP_ID === this.formDataGenerate.StripId && item.EVENT_NAME == 'StripCreate') {
            listUploadStripMap.push(item);
          }
        });
      }

      //判断是否有符合条件的数据
      if (listUploadStripMap.length == 0) {
        this.$show.openWarning(this.$t('alert_strip_map_generate_006'));
        return;
      }

      this.$XModal
        .confirm(this.$t("alert_strip_map_generate_005"))
        .then((type) => {
          //'确认上传StripMap文件至MARK?'
          if (type === "confirm") {
            //将数据封装 传到后端
            let para = { stripMap: listUploadStripMap, MKType: this.formDataGenerate.MarkType }
            this.$api.StripMap.StripMapGenerateUpload(para)
              .then((result) => {
                if (result.data.IsOk == true) {
                  this.$show.openSuccess(result.data.Msg);
                  this.queryStripMapGenerate();
                } else if (result.data.IsOk == false) {
                  this.$show.openFailed(result.data.Msg);
                }
              })
              .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
              });
          }
        });
    },

    // 查询 Strip数据
    queryStripMapGenerate() {
      var parm = {
        LOT_ID: this.lotId,
        START: this.tablePage.currentPage,
        PAGE_SIZE: this.tablePage.pageSize,
      };
      this.tableData = [];
      if (
        !this.lotId.indexOf(".") > 0 ||
        this.lotId.split(".")[0].length != 11 ||
        this.lotId.split(".")[1].length != 3
      ) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      this.$api.StripMap.QueryStripGenerate(parm)
        .then((result) => {
          const { data } = result;
          if (data.list) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (!data.list) {
            this.$show.not_find_data();
          }
          this.tableData = data.list;
          this.tablePage.totalResult = data.recordsTotal;
          this.originStripMapList = data.stripMapList;
          this.stripMapList = data.stripMapList;
          this.generateCode = data.generateCode;
          this.colormapping = data.colorMapping;
          this.stripEqpInfo = {
            lot_CurrPass: data.lot_CurrPass,
            lot_TotalPass: data.lot_TotalPass,
            lot_CurrModelId: data.lot_CurrModelId,
            lot_CurrEqpType: data.lot_CurrEqpType,
            lot_LotOrderLine: data.lot_LotOrderLine,
            lot_StripEqpId: data.lot_StripEqpId,
          };
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },


    //翻页事件
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryStripMapGenerate();
    },
    //清除基板图
    clearStripMap() {
      this.stripdata = {
        stripid: "",
        cellGrades: "",
        row: "",
        column: "",
        block: "",
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: null,
      };
    },

    // 弹框编辑 - 生成 StripMap
    async editEvent({ row }) {
      this.selectedRow = { row };
      this.formDataGenerate.lotId = row.LOT_ID;
      this.formDataGenerate.EqpId = row.EQP_ID;
      this.formDataGenerate.StripId = row.STRIP_ID;

      this.loading = true;
      const res = await this.$api.StripMap.GetStripMapByStripId(
        this.formDataGenerate.StripId,
        this.formDataGenerate.lotId,
        this.formDataGenerate.EqpId
      );

      if (res.status == 200) {
        this.modalShow = true;
        this.loading = false;
        if (this.$refs.stripMapView) {

        }
        this.formDataGenerate.Rows = res.data.map && res.data.map.length ? res.data.map[0].ROWS : 0;
        this.formDataGenerate.Columns = res.data.map && res.data.map.length ? res.data.map[0].COLUMNS : 0;
        this.formDataGenerate.Block = res.data.map && res.data.map.length ? res.data.map[0].BLOCK : 0;
        this.stripList = res.data.gridList;
        this.stripMapList = res.data.stripMapList;

        let parm = {
          STRIP_ID: row.STRIP_ID,
          MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
          EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
          CURR_PASS: this.stripEqpInfo.lot_CurrPass,
          TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
          LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine,
        };
        const result = await this.$api.StripMap.GetStripMapByStripIdGenerate(parm);
        if (result.status == 200 && result.data.IsOk) {

          this.stripdata = {
            stripid: result.data.stripMapInfo.STRIP_ID,
            cellGrades: result.data.stripMapInfo.CELL_GRADES,
            row: result.data.stripMapInfo.ROWS,
            column: result.data.stripMapInfo.COLUMNS,
            block: result.data.stripMapInfo.BLOCK,
            colormapping: result.data.colormapping,
            goodCode: result.data.gooddefectcode,
            dummyCode: result.data.dummydefectcode,
          };
        } else {
          this.$show.openFailed(result.data.Msg);
        }

      } else {
        this.$show.openFailed(result.data.Msg);
      }


    },
    //点击弹框中表格的数据触发的事件
    handleStripidSelected({ row }) {
      this.formDataGenerate.StripId = row.STRIP_ID;
      this.clearStripMap();
      this.$api.StripMap.GetStripMapByStripId(
        row.STRIP_ID,
        this.formDataGenerate.lotId,
        this.formDataGenerate.EqpId
      )
        .then((result) => {
          this.formDataGenerate.Rows = result.data.map[0].ROWS;
          this.formDataGenerate.Columns = result.data.map[0].COLUMNS;
          this.formDataGenerate.Block = result.data.map[0].BLOCK;
          this.stripList = result.data.gridList;
          let parm = {
            STRIP_ID: row.STRIP_ID,
            MODEL_ID: this.stripEqpInfo.lot_CurrModelId,
            EQP_TYPE: this.stripEqpInfo.lot_CurrEqpType,
            CURR_PASS: this.stripEqpInfo.lot_CurrPass,
            TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
            LOT_ORDERLINE: this.stripEqpInfo.lot_LotOrderLine,
          };
          this.$api.StripMap.GetStripMapByStripIdGenerate(parm).then(
            (result) => {
              const { data } = result;
              if (data.IsOk) {
                this.stripdata = {
                  stripid: data.stripMapInfo.STRIP_ID,
                  cellGrades: data.stripMapInfo.CELL_GRADES,
                  row: data.stripMapInfo.ROWS,
                  column: data.stripMapInfo.COLUMNS,
                  block: data.stripMapInfo.BLOCK,
                  colormapping: data.colormapping,
                  goodCode: data.gooddefectcode,
                  dummyCode: data.dummydefectcode,
                };
              } else {
                this.$show.openFailed(data.Msg);
              }
              this.loading = false;
            }
          );
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },
    //批量生成StripMap
    batchGenerateStripMap(file) {
      //获取上传的文件类型
      const fileSuffix = file.name.substring(file.name.lastIndexOf(".") + 1);
      //支持上传的文件类型
      let fileTypeList = ["xls", "xlsx", "txt"];
      //获取到的文件中的基板编号
      let allStripIdInFile = [];
      //已存在的基板编号
      let alreadyExistStripId = [];
      //批量生成的基板号
      let batchGenerateStripId = [];
      console.log("fileTypeList.indexOf(fileSuffix)", fileTypeList.indexOf(fileSuffix))
      //验证上传的文件类型是否正确
      if (fileTypeList.indexOf(fileSuffix) === -1) {
        this.$show.openWarning(this.$t('alert_strip_map_generate_008'));
        return false;
      }


      //读文件内容
      let reader = new FileReader();
      reader.readAsText(file);
      let _this = this;
      reader.onload = (e) => {
        let fileString = e.target.result;

        //传的是Excel文件
        if (fileTypeList.indexOf(fileSuffix) == 0 || fileTypeList.indexOf(fileSuffix) == 1) {
          let workbook = XLSX.read(fileString, { type: "binary", cellDates: true });//解析二进制格式数据
          let worksheet = workbook.Sheets[workbook.SheetNames[0]];
          let result = XLSX.utils.sheet_to_json(worksheet);
          console.log("result:", result);
        }
        allStripIdInFile = fileString.replaceAll("\r\n", "").split(",");

        //文件有数据
        if (allStripIdInFile.length != 0) {
          allStripIdInFile.map((item) => {
            //检查的基板号是否已存在 
            if (this.find(this.originStripMapList, item)) {
              alreadyExistStripId.push(item);
            } else {
              batchGenerateStripId.push(item);
            }
          })
        }
        //对即将要生成的基板编号的格式进行验证
        let isCorrect = true; //基板编号是否是对的
        batchGenerateStripId.map(item => {
          if (item.length != 18 || item.indexOf("-") < 0 || item.split("-")[0].length != 15 || item.split("-")[1].length != 2) {
            isCorrect = false;
          }
        });
        if (!isCorrect) {
          this.$show.openWarning(this.$t('alert_strip_map_trace_003'));//请检查基板编号是否正确
          return;
        }

        //有已存在的基板块
        if (alreadyExistStripId.length != 0 && batchGenerateStripId.length != 0) {
          this.$XModal.confirm(`已存在相同的基板号:${alreadyExistStripId.join(",")},是否继续生成基板号为:${batchGenerateStripId.join(",")}的基板`).then((type) => {
            if (type == "confirm") {
              //生成待料的基板图
              this.batchGenerateStripMapData(batchGenerateStripId);
              //批量生成
              this.$api.StripMap.BatchGenerateStripMap(this.generateStripData).then(res => {
                const { data } = res;
                if (data.IsOk) {
                  this.editEvent(this.selectedRow);
                  this.$show.openSuccess(data.Msg);
                } else {
                  this.$show.openFailed(data.Msg);
                }
              })
            }
          })
        }
        else if (batchGenerateStripId.length != 0) {//都是新的基板块
          this.$XModal.confirm(`是否继续生成基板号为:${batchGenerateStripId.join(",")}的基板`).then((type) => {
            if (type == "confirm") {
              //生成待料的基板图
              this.batchGenerateStripMapData(batchGenerateStripId);
              //批量生成
              this.$api.StripMap.BatchGenerateStripMap(this.generateStripData).then(res => {
                const { data } = res;
                if (data.IsOk) {
                  this.editEvent(this.selectedRow);
                  this.$show.openSuccess(data.Msg);
                } else {
                  this.$show.openFailed(data.Msg);
                }
              })
            }
          })
        }
      }
    },
    //批量生成待料基板数据
    batchGenerateStripMapData(batchGenerateStripId) {
      this.generateStripMap();
      this.generateStripData = {
        EQP_ID: this.formDataGenerate.EqpId,
        LOT_ID: this.formDataGenerate.lotId,
        stripIdList: batchGenerateStripId, //批量生成的基板编号
        ROWS: Number(this.formDataGenerate.Rows),
        COLUMNS: Number(this.formDataGenerate.Columns),
        BLOCK: Number(this.formDataGenerate.Block),
        CELL_GRADES: this.sourceText,
        EVENT_USER: this.$storage.user.get().user_id,
        CURR_PASS: this.stripEqpInfo.lot_CurrPass,
        TOTAL_PASS: this.stripEqpInfo.lot_TotalPass,
      };
    }
  }
};
</script>

<style type="scss" scoped>
.strip-map-generate-container .strip-map-generate-header .vxe-frm-item {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.strip-map-generate-container .strip-map-generate-header {
  height: auto !important;
}

.strip-map-generate-container .strip-map-generate-main {
  padding: 0;
}

.content {
  height: 100%;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
