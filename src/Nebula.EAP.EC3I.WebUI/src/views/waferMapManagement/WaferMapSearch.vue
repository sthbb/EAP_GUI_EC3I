<template>
  <!-- WaferMap查询 -->
  <div
    style="
      height: 100%;
      display: flex;
      min-width: 1000px;
      flex-direction: column;
    "
  >
    <vxe-form ref="SearchFomrRef" :data="SearchFormData" @submit="handleSearch">
      <div
        style="
          display: flex;
          align-items: center;
          flex-wrap: wrap;
          justify-content: space-between;
        "
      >
        <div>
          <vxe-form-item :title="$t('tb_strip_trace_waferId')" field="WAFER_ID">
            <vxe-input
              v-model="SearchFormData.WAFER_ID"
              style="width: 120px; min-width: 120px"
              :placeholder="$t('tg_placeholder_input')"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_wafer_lotLinkWafer_custId')"
            field="CUST_ID"
          >
            <vxe-input
              v-model="SearchFormData.CUST_ID"
              style="width: 120px; min-width: 120px"
              :placeholder="$t('tg_placeholder_input')"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_recipe_download_lotId')"
            field="LOT_ID"
          >
            <vxe-input
              v-model="SearchFormData.LOT_ID"
              style="width: 120px; min-width: 120px"
              :placeholder="$t('tg_placeholder_input')"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_version')"
            field="VERSION"
            reset-value=""
          >
            <vxe-input
              type="number"
              v-model="SearchFormData.VERSION"
              min="1"
              clearable
              :placeholder="$t('tg_placeholder_input')"
              style="width: 120px; min-width: 60px"
            ></vxe-input>
          </vxe-form-item>
        </div>
        <div style="display: flex !important; align-items: center">
          <vxe-button type="submit">{{
            $t("btn_recipe_download_query")
          }}</vxe-button>
          <vxe-button @click="handleReset">{{ $t("btn_reset") }}</vxe-button>
          <vxe-button icon="fa fa-upload" @click="handleImportantShow">{{
            $t("btn_upload")
          }}</vxe-button>
          <vxe-toolbar
            custom
            ref="xToolbar"
            :refresh="{ query: reloadPage }"
            style="background-color: white; margin-left: 15px"
          ></vxe-toolbar>
        </div>
      </div>
    </vxe-form>
    <div style="flex: auto">
      <div style="display: flex; flex-direction: column; height: 100%">
        <div style="flex: auto">
          <vxe-table
            border
            show-overflow
            auto-resize
            keep-source
            highlight-current-row
            highlight-hover-row
            resizable
            ref="xTable"
            align="center"
            height="auto"
            :loading="loading"
            :data="tableData"
          >
            <vxe-column
              type="seq"
              :title="$t('a_log_seq')"
              min-width="60"
              fixed="left"
            ></vxe-column>
            <vxe-column
              field="WAFER_ID"
              :title="$t('tb_strip_trace_waferId')"
              min-width="130"
            ></vxe-column>
            <vxe-column
              field="CUST_ID"
              :title="$t('tb_wafer_lotLinkWafer_custId')"
              min-width="140"
            ></vxe-column>
            <vxe-column
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              min-width="130"
            ></vxe-column>
            <vxe-column
              field="VERSION"
              :title="$t('tb_version')"
              min-width="70"
            ></vxe-column>
            <vxe-column
              field="LOT_ID"
              :title="$t('frm_item_recipe_download_lotId')"
              min-width="200"
            ></vxe-column>
            <vxe-column
              field="DEVICE_ID"
              min-width="110"
              :title="$t('frm_item__devuceId')"
            ></vxe-column>
            <vxe-column
              field="FNLOC"
              :title="$t('tb_wafer_lotLinkWafer_fnLoc')"
              min-width="100"
            ></vxe-column>
            <vxe-column
              field="PRDCT"
              :title="$t('tb_wafer_lotLinkWafer_prdCt')"
              min-width="100"
            ></vxe-column>
            <!--<vxe-column   field="PRDCT"  :title="$t('frm_item_DEFECT')" min-width="120"  ></vxe-column>-->
            <vxe-column
              field="ROWCT"
              :title="$t('frm_item_strip_generate_rows')"
              width="80"
            ></vxe-column>
            <vxe-column
              field="COLCT"
              :title="$t('frm_item_strip_generate_columns')"
              width="80"
            ></vxe-column>
            <vxe-column field="right" :title="$t('tb_col_action')" width="100">
              <template #default="{ row }">
                <vxe-button
                  type="text"
                  @click="haandlePreViewShow(row)"
                  icon="fa fa-eye"
                ></vxe-button>
                <!-- <vxe-button type="text" icon="fa fa-pencil-square-o"></vxe-button> -->
              </template>
            </vxe-column>
          </vxe-table>
        </div>
        <div>
          <vxe-pager
            :loading="loading"
            :current-page="tablePage.Page"
            :page-size="tablePage.Size"
            :total="tablePage.totalResult"
            @page-change="handlePageChange"
          >
          </vxe-pager>
        </div>
      </div>
    </div>
    <vxe-modal
      v-model="addModalFlg"
      :title="$t('import_chip')"
      show-zoom
      width="81%"
      height="90%"
      resize
      position="center"
      :fullscreen="false"
      :destroy-on-close="true"
      @close="handleAddModalHide"
    >
      <div
        style="
          display: flex;
          flex-direction: column;
          height: 100%;
          min-width: 1200px;
          overflow: auto;
        "
      >
        <div>
          <vxe-form
            ref="AddFormRef"
            :data="addFormData"
            @submit="handleAddFormSubmit"
            :rules="addFormRules"
            title-align="right"
            aria-readonly=""
            title-colon
          >
            <div>
              <vxe-form-item
                :title="$t('tb_strip_trace_waferId')"
                field="WAFER_ID"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.WAFER_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('tb_wafer_lotLinkWafer_custId')"
                field="CUST_ID"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.CUST_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
                <vxe-input
                  disabled
                  v-model="addFormData.EQP_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item__devuceId')"
                field="DEVICE_ID"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.DEVICE_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_strip_generate_rows')"
                field="ROWCT"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.ROWCT"
                  style="width: 80px; min-width: 80px"
                ></vxe-input>
              </vxe-form-item>
            </div>
            <div>
              <vxe-form-item
                :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
                field="FNLOC"
                style="margin-left: 12px"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.FNLOC"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('tb_wafer_lotLinkWafer_prdCt')"
                field="PRDCT"
                style="margin-left: 12px"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.PRDCT"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('frm_item_DEFECT')" field="DEFECT">
                <vxe-input
                  disabled
                  v-model="addFormData.DEFECT"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_recipe_download_lotId')"
                field="LOT_ID"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.LOT_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>

              <vxe-form-item
                :title="$t('frm_item_strip_generate_columns')"
                field="COLCT"
              >
                <vxe-input
                  disabled
                  v-model="addFormData.COLCT"
                  style="width: 80px; min-width: 80px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('tb_version')" field="VERSION">
                <vxe-input
                  disabled
                  v-model="addFormData.VERSION"
                  style="width: 80px; min-width: 80px"
                ></vxe-input>
              </vxe-form-item>
            </div>

            <el-row
              type="flex"
              style="
                display: flex;
                align-items: center;
                justify-content: space-between;
              "
            >
              <el-col>
                <vxe-form-item
                  :title="$t('tg_sfm_filename')"
                  title-colon
                  style="margin-left: 13px"
                >
                  <template v-if="addFormData_FileList.length > 0" #default>
                    {{ addFormData_FileList[0].fileName }}
                  </template>
                </vxe-form-item>
              </el-col>
              <el-col style="display: flex; justify-content: flex-end">
                <el-upload
                  action=""
                  list-type="text"
                  accept="text/plain"
                  :show-file-list="false"
                  :before-upload="handleAddFormImportant"
                  :file-list="addFormData_FileList"
                >
                  <vxe-button icon="fa fa-upload"
                    >{{ $t("btn_upload") }}txt</vxe-button
                  >
                </el-upload>
                <vxe-button
                  style="margin-left: 15px"
                  type="submit"
                  :disabled="addFormData.WAFER_ID === ''"
                  icon="fa fa-plus"
                  >{{ $t("confirm_import") }}</vxe-button
                >
                <vxe-button icon="fa fa-repeat" @click="resetting">{{
                  $t("btn_reset")
                }}</vxe-button>
              </el-col>
            </el-row>
            <el-divider content-position="center">{{
              $t("mu_wafer_map_view")
            }}</el-divider>
          </vxe-form>
        </div>
        <div class="PreViewMapContainer">
          <WaferMap
            :isCross="true"
            :wafermapdata="WaferMapData"
            :isTrace="true"
            :interactive="true"
            :isShowLocation="true"
          />
        </div>
      </div>
    </vxe-modal>
    <vxe-modal
      v-model="preViewModalFlg"
      :title="$t('map_preview')"
      show-zoom
      width="70%"
      height="90%"
      resize
      position="center"
      :fullscreen="false"
      destroy-on-close
    >
      <div
        style="
          display: flex;
          flex-direction: column;
          height: 100%;
          min-width: 1050px;
          overflow: auto;
        "
      >
        <div>
          <vxe-form
            ref="preViewFormRef"
            :data="preViewFormData"
            title-align="right"
            aria-readonly=""
            title-colon
          >
            <div>
              <vxe-form-item
                :title="$t('tb_strip_trace_waferId')"
                field="WAFER_ID"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.WAFER_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('tb_wafer_lotLinkWafer_custId')"
                field="CUST_ID"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.CUST_ID"
                  style="width: 80px; min-width: 80px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('tb_wafer_lotLinkWafer_prdCt')"
                field="PRDCT"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.PRDCT"
                  style="width: 70px; min-width: 70px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_strip_generate_rows')"
                field="ROWCT"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.ROWCT"
                  style="width: 70px; min-width: 70px"
                ></vxe-input>
              </vxe-form-item>

              <vxe-form-item
                :title="$t('frm_item__devuceId')"
                field="DEVICE_ID"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.DEVICE_ID"
                  style="width: 200px; min-width: 200px"
                ></vxe-input>
              </vxe-form-item>
            </div>
            <div>
              <!-- <div> -->
              <vxe-form-item
                :title="$t('frm_item_recipe_download_lotId')"
                field="LOT_ID"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.LOT_ID"
                  style="width: 110px; min-width: 110px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_wafer_lotLinkWafer_fnLoc')"
                field="FNLOC"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.FNLOC"
                  style="width: 80px; min-width: 80px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('frm_item_DEFECT')" field="DEFECT">
                <vxe-input
                  disabled
                  v-model="preViewFormData.DEFECT"
                  style="width: 70px; min-width: 70px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item
                :title="$t('frm_item_strip_generate_columns')"
                field="COLCT"
              >
                <vxe-input
                  disabled
                  v-model="preViewFormData.COLCT"
                  style="width: 70px; min-width: 70px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
                <vxe-input
                  disabled
                  v-model="preViewFormData.EQP_ID"
                  style="width: 130px; min-width: 130px"
                ></vxe-input>
              </vxe-form-item>
              <vxe-form-item :title="$t('tb_version')" field="VERSION">
                <vxe-input
                  disabled
                  v-model="preViewFormData.VERSION"
                  style="width: 70px; min-width: 70px"
                ></vxe-input>
              </vxe-form-item>
              <!-- </div> -->
              <!-- <div> <vxe-form-item >
                     <vxe-button @click="handlePreviewModalHide">{{$t('tb_close_window')}} </vxe-button>
                  </vxe-form-item>
                 </div> -->
            </div>
          </vxe-form>
        </div>
        <div class="PreViewMapContainer">
          <WaferMap
            :isCross="true"
            :wafermapdata="WaferMapDataPreView"
            :isTrace="true"
            :interactive="true"
            :isShowLocation="true"
          />
        </div>
      </div>
    </vxe-modal>
  </div>
</template>

<script>
import WaferMap from "../../component/xwafer/rawcanvas/Wafer.vue";
let MapAppSearch = null;
let MapAppSearch_Preview = null;
export default {
  name: "WaferMapSearch",
  components: { WaferMap },
  data() {
    return {
      zoomsize: 1,
      //#region 页面数据
      //主表
      tableData: [],
      //颜色下拉
      // colorList: [],
      //#endregion
      //#region 表单数据
      //搜索的表单
      SearchFormData: {
        WAFER_ID: "",
        VERSION: "",
        CUST_ID: "",
        LOT_ID: "",
      },
      //添加数据的表单
      // 同时还用这个属性做了上传文件的 key值验证
      addFormData: {
        WAFER_ID: "",
        // VERSION: "",
        //数据库用这个
        CUST_ID: "",
        //文件用这个
        "Customer Code": "",
        GoodBinCode: null,
        EQP_ID: "",
        IDTYP: "",
        MAPFT: "",
        FNLOC: 0,
        FFROT: "",
        ORLOC: "",
        PRAXI: "",
        BCEQU: "",
        NULBC: "",
        RPSEL: "",
        REFP1_X: "",
        REFP1_Y: "",
        REFP2_X: "",
        REFP2_Y: "",
        //数据库用这个做行
        ROWCT: "",
        //文件用这个做行
        Row: "",
        //数据库用这个做列
        COLCT: "",
        //文件用的是这个做列
        Column: "",
        PRDCT: "",
        STRP_X: "",
        STRP_Y: "",
        BIN_LIST: "",
        LOT_ID: "",
        DEVICE_ID: "",
        MAPFILE_ID: "",
        EVENT_KEY: "",
        EVENT_USER: "",
        EVENT_NAME: "",
        EVENT_TIME: "",
        EQ_BCEQU: "",
        EQ_NULBC: "",
        ORIGIN_BINLIST: "",
        TIME: "",
      },
      //里面的上传文件列表
      addFormData_FileList: [],
      preViewFormData: {
        WAFER_ID: "",
        CUST_ID: "",
        EQP_ID: "",
        DEVICE_ID: "",
        LOT_ID: "",
        FNLOC: "",
        PRDCT: "",
        DEFECT: "",
        ROWCT: "",
        COLCT: "",
        // VERSION: "",
        newbin_list: [],
      },
      //#endregion
      WaferMapData: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      },
      //预览功能里面的Wafer
      WaferMapDataPreView: {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
        isShowLoacation: true, //显示坐标
      },
      addFormRules: {
        WAFER_ID: [{ required: true, message: this.$t("waferid_tip") }],
        CUST_ID: [{ required: true, message: this.$t("custid_tip") }],
        ROWCT: [{ required: true, message: this.$t("rowct_tip") }],
        COLCT: [{ required: true, message: this.$t("column_must") }],
      },

      //#region 状态控制
      addModalFlg: false, //是否显示导入对话框
      preViewModalFlg: false,
      loading: false, //表格的loading
      tablePage: {
        //分页器
        Page: 1,
        Size: 10,
        totalResult: 0,
      },
      //#endregion
    };
  },
  created() {
    this.reloadPage();
    this.$nextTick(() => {
      //#region 界面初始化
      //连接表和工具类

      this.$refs.xTable.connect(this.$refs.xToolbar);
      //#endregion
    });
  },
  destroyed() {},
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
      this.WaferMapDataPreView.goodBin = binGoodSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      this.WaferMapDataPreView.goodColor = binGoodSettings[0]['BIN_COLOR']
      //
      const binBlankSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'BLANK_DIE_SET')
      this.WaferMapDataPreView.nullBin = binBlankSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
      //
      let extraBinArr = binSettings.filter(v=>v['CODE_TYPE'].startsWith('OTHER_DIE_SET'))
                                                .map((v,index)=>{
                                                  return { 
                                                    extraBin: v['BIN_CODE'].split(','), 
                                                    extraColor: v['BIN_COLOR']
                                                  }
                                                })
      this.$set(this.WaferMapDataPreView,'extraBinArr',extraBinArr)
    },
    //#region 获取数据
    async getData() {
      if (!this.SearchFormData.WAFER_ID) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_001")); //"请输入查询的芯片型号"
        return;
      }
      const Page = this.tablePage.Page;
      const Size = this.tablePage.Size;
      let pageStart = (Page - 1) * Size;
      const res = await this.$api.WaferMap.Query(
        this.SearchFormData.WAFER_ID,
        this.SearchFormData.VERSION,
        this.SearchFormData.CUST_ID,
        this.SearchFormData.LOT_ID,
        pageStart,
        Size
      );
      try {
        if (res.data.list.length != 0) {
          this.tableData = res.data.list;
          this.tablePage.totalResult = res.data.total;
        } else {
          this.tableData = [];
          this.tablePage.totalResult = 0;
          this.$show.not_find_data();
        }
      } catch (error) {
        this.$show.openFailed(this.$t("NETWORK_FAIL"));
      } finally {
        this.loading = false;
      }
    },
    //#endregion
    //#region 事件处理
    //#region 主表相关事件
    //查询
    handleSearch() {
      this.tablePage.Page = 1;
      this.tablePage.Size = 10;
      this.getData();
    },
    handleReset() {
      this.SearchFormData.WAFER_ID = "";
      this.SearchFormData.VERSION = "";
      this.SearchFormData.CUST_ID = "";
      this.SearchFormData.LOT_ID = "";
      this.tableData = [];
      this.tablePage.totalResult = 0;
    },
    //处理分页
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.Page = currentPage;
      this.tablePage.Size = pageSize;
      this.getData();
    },
    //显示导入对话框
    handleImportantShow() {
      //this.zoomsize = 1;
      this.addModalFlg = true;
    },
    //显示预览的对话框
    haandlePreViewShow(row) {
      //{...row,BIN_LIST:row.BIN_LIST.split('')};
      //this.zoomsize = 1;
      this.getDataone(row);
    },

    async getDataone(row) {
      const res = await this.$api.WaferMap.Queryone(
        row.WAFER_ID,
        row.VERSION,
        row.CUST_ID,
        row.LOT_ID
      );
      if(!res.data.IsOk){            
        this.$show.openWarning(res.data.Msg)
        return;
      }
      this.newbin_list = res.data.list[0].BIN_LIST.split("");
      this.preViewModalFlg = true;
      this.$nextTick(() => {
        this.WaferMapDataPreView = {
          waferid: res.data.list[0].WAFER_ID,
          row: res.data.list[0].ROWCT,
          column: res.data.list[0].COLCT,
          sourceText: res.data.list[0].BIN_LIST,
          nullBin: res.data.waferNullCode.split(","),
          goodBin: res.data.waferGoodCode.split(","),
          isShowLoacation: true, //显示坐标
        }
        this.preViewFormData = { ...row }
        this.getBinCodeSettings(res.data.list[0].LOT_ID,
                                res.data.list[0].WAFER_ID,
                                res.data.list[0].VERSION,
                                row.CUST_ID)
      });
    },

    //#endregion
    //#region 导入Wafer相关的事件
    //关闭导入的窗口
    handleAddModalHide() {
      this.clearAddFormData();
      this.addModalFlg = false;
      if (this.addFormData_FileList.length != 0) {
        this.addFormData_FileList[0].fileName = "";
      }
    },
    resetting() {
      if (this.addFormData_FileList.length != 0) {
        this.addFormData_FileList[0].fileName = "";
      }
      this.clearAddFormData();
      this.WaferMapData = {
        waferid: "",
        row: 0,
        column: 0,
        sourceText: "",
        goodBin: [],
      };
    },
    clearAddFormData() {
      this.addFormData = {
        WAFER_ID: "",
        VERSION: "",
        //数据库用这个
        CUST_ID: "",
        //文件用这个
        "Customer Code": "",
        GoodBinCode: null,
        EQP_ID: "",
        IDTYP: "",
        MAPFT: "",
        FNLOC: 0,
        FFROT: "",
        ORLOC: "",
        PRAXI: "",
        BCEQU: "",
        NULBC: "",
        RPSEL: "",
        REFP1_X: "",
        REFP1_Y: "",
        REFP2_X: "",
        REFP2_Y: "",
        //数据库用这个做行
        ROWCT: "",
        //文件用这个做行
        Row: "",
        //数据库用这个做列
        COLCT: "",
        //文件用的是这个做列
        Column: "",
        PRDCT: "",
        STRP_X: "",
        STRP_Y: "",
        BIN_LIST: "",
        LOT_ID: "",
        DEVICE_ID: "",
        MAPFILE_ID: "",
        EVENT_KEY: "",
        EVENT_USER: "",
        EVENT_NAME: "",
        EVENT_TIME: "",
        EQ_BCEQU: "",
        EQ_NULBC: "",
        ORIGIN_BINLIST: "",
        TIME: "",
      };
    },
    //导入文件
    handleAddFormImportant(file) {
      //text/plain
      if (file.type !== "text/plain") {
        this.$show.openWarning(this.$t("tb_file_txt"));
        this.resetting()
        return false;
      }
      var reader = new FileReader();
      reader.readAsText(file);
      let _this = this;
      //file.name
      reader.onload = function () {
        let newTarget = {};
        //这里排除文件可能使用\r\n做换行的
        let strs = reader.result.replaceAll("\r", "").split("\n");
        let firstReadTextLine = -1;
        let result = 0;
        //#region 逐行读取属性 并且验证
        for (let i = 0; i < strs.length; i++, firstReadTextLine++) {
          let Element = strs[i];
          if (Element !== "") {
            result = firstReadTextLine * 1 + 2;
            //做的是读属性操作
            Element = Element.replaceAll("\t", ""); //这里排除掉
            //排除掉用 中文状态的 ：
            if (Element.indexOf("：").length >= 0) {
              _this.$show.openWarning(
                `${
                  _this.$t("tb_check_fileNo") +
                  result +
                  _this.$t("tb_symbol_en")
                }`
              );
              _this.resetting()
              return;
            }
            //排除掉 : 分隔后 不存在值的
            Element = Element.split(":");
            if (Element.length < 2) {
              _this.$show.openWarning(
                `${
                  _this.$t("tb_check_fileNo") +
                  result +
                  _this.$t("tb_file_line_valid")
                }`
              );
              _this.resetting()
              return;
            }
            let ObjKey = Element[0];
            let ObjVal = Element[1];
            //排除掉没有出现过的属性
            if (!_this.addFormData.hasOwnProperty(ObjKey)) {
              _this.$show.openWarning(
                `${
                  _this.$t("tb_check_fileNo") +
                  result +
                  _this.$t("tb_line_no_attribute") +
                  "【" +
                  ObjKey +
                  "】"
                }`
              );
              _this.resetting()
              return;
            }
            newTarget[ObjKey] = ObjVal;
          } else {
            break; //这里找到第一个空格行的位置
          }
        }
        //#endregion

        let lastReadTextLine = firstReadTextLine + 1;

        //#region 其他错误排除
        //这里排除掉属性和底下的矩阵可能出现多个回车行的问题
        for (
          let i = firstReadTextLine;
          i < strs.length;
          i++, lastReadTextLine++
        ) {
          const Element = strs[i];
          if (Element !== "") {
            //这里找到最后一个空格行的位置
            break;
          }
        }
        lastReadTextLine += 1; //移动到矩阵的那一行
        //判断一下接下来的必要属性row col是否存在
        if (newTarget.hasOwnProperty("ROWCT") === false) {
          _this.$show.openWarning(this.$t("tb_file_error3"));
          _this.resetting()
          return;
        }
        if (newTarget.hasOwnProperty("COLCT") === false) {
          _this.$show.openWarning(this.$t("tb_file_error2"));
          _this.resetting()
          return;
        }
        if (!newTarget.hasOwnProperty("ROWCT")) {
          newTarget.ROWCT = newTarget["ROWCT"] * 1;
        }
        if (!newTarget.hasOwnProperty("COLCT")) {
          newTarget.COLCT = newTarget["COLCT"] * 1;
        }
        if (!newTarget.hasOwnProperty("CUST_ID")) {
          newTarget.CUST_ID = newTarget["CUST_ID"];
        }
        if (!newTarget.hasOwnProperty("goodBin")) {
          newTarget.goodBin = newTarget["GoodBinCode"];
        }
        if (!newTarget.hasOwnProperty("PRDCT")) {
          newTarget.PRDCT = newTarget["PRDCT"];
        }
        if (!newTarget.hasOwnProperty("DEVICE_ID")) {
          newTarget.DEVICE_ID = newTarget["DEVICE_ID"];
        }
        //判断一下 文件用哪个去做行和列
        let Row = newTarget.ROWCT;
        let Col = newTarget.COLCT;

        //#endregion
        let newBIN_LIST = []; //矩阵数据放这里
        //从第1行读到最后一行 然后验证数据的合法性 是否出现Row，Col和文件里面的不同
        let MapRowNow = 0; //当前在Map图的第几行
        for (let j = lastReadTextLine; j < strs.length; j++, MapRowNow++) {
          const Elements = strs[j];
          if (Elements === "") {
            break;
          }
          if (Elements.length != Col) {
            _this.$show.openWarning(
              `${
                _this.$t("tb_menu_wafer_txt1") +
                (j + 1) +
                _this.$t("tb_menu_wafer_txt2") +
                MapRowNow +
                _this.$t("tb_menu_wafer_txt3")
              }`
            );
            _this.resetting()
            return;
          }
          newBIN_LIST += Elements;
        }
        if (MapRowNow != Number(Row)) {
          _this.$show.openWarning(this.$t("tb_file_error1"));
          _this.resetting()
        }
        newTarget.VERSION = 1;
        newTarget.BIN_LIST = newBIN_LIST;
        newTarget.ORIGIN_BINLIST = newBIN_LIST;

        let p = newTarget.goodBin;
        // let goodQty = 0;
        let badQty = 0;
        for (let index = 0; index < newBIN_LIST.length; index++) {
          // if (
          //   p.includes(newTarget.BIN_LIST[index]) &&
          //   newTarget.BIN_LIST[index] != "."
          // ) {
          //   goodQty++;
          // }
          if (
            !p.includes(newTarget.BIN_LIST[index]) &&
            newTarget.BIN_LIST[index] != "."
          ) {
            badQty++;
          }
        }
        // newTarget.PRDCT = goodQty;
        newTarget.DEFECT = badQty;

        _this.addFormData = newTarget;
        _this.WaferMapData = {
          waferid: "",
          row: Number(Row),
          column: Number(Col),
          sourceText: newBIN_LIST,
          goodBin: newTarget.goodBin,
          isShowLoacation: true, //显示坐标
        };
        _this.addFormData_FileList = [{ fileName: file.name }];
        //BIN_LIST
      };
      return false;
    },
    //将当前的图提交
    async handleAddFormSubmit() {
      //addFormData
      this.addFormData.EVENT_USER = JSON.parse(sessionStorage.User).user_id;
      const res = await this.$api.WaferMap.Insert(this.addFormData);
      if (res.status === 200 && res.data.status === 200) {
        this.addModalFlg = false;
        this.$show.openSuccess(this.$t("colorset_add_ok"));
        // this.$XModal.message({
        //   message: this.$t("colorset_add_ok"),
        //   status: "success",
        // });
        this.reloadPage();
      } else {
        // this.$XModal.message({ message: res.data.msg, status: "error" });
        this.$show.openWarning(res.data.msg);
      }
    },
    //#region 预览窗口的相关事件
    handlePreviewModalHide() {
      this.preViewModalFlg = false;
    },
    //#endregion

    //#region 其他
    //只负责重新获取数据 不做其他逻辑
    reloadPage() {
      // this.initList();
      this.getData();
    },
    //#endregion
  },
};
</script>

<style scoped>
.PreViewMapContainer {
  overflow: auto;
  flex: auto;
  border: 1px solid #ebebeb;
  border-radius: 3px;
}
</style>