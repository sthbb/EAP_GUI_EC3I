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
      <vxe-form
        ref="SearchFomrRef"
        title-colon
        :rules="SearchFormRules"
        :data="SearchFormData"
        @submit="handleSearch"
      >
        <div
          style="
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            justify-content: space-between;
            padding: 0 1%;
          "
        >
          <div>
            <vxe-form-item :title="$t('tb_strip_trace_waferId')" field="WAFER_ID">
              <vxe-input
                v-model="SearchFormData.WAFER_ID"
                style="width: 120px; min-width: 120px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('tb_wafer_lotLinkWafer_custId')"
              field="CUST_ID"
            >
              <vxe-input
                v-model="SearchFormData.CUST_ID"
                style="width: 120px; min-width: 120px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_recipe_download_lotId')"
              field="LOT_ID"
            >
              <vxe-input
                v-model="SearchFormData.LOT_ID"
                style="width: 120px; min-width: 120px"
              ></vxe-input>
            </vxe-form-item>
            <!-- <vxe-form-item
              :title="$t('tb_version')"
              field="VERSION"
              reset-value=""
            >
              <vxe-input
                type="number"
                v-model="SearchFormData.VERSION"
                :controls="false"
                style="width: 60px; min-width: 60px"
              ></vxe-input>
            </vxe-form-item> -->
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
              <!-- <vxe-column
                field="VERSION"
                :title="$t('tb_version')"
                min-width="70"
              ></vxe-column> -->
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
        destroy-on-close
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
                    v-model="addFormData.WAFER_ID"
                    style="width: 110px; min-width: 110px"
                  ></vxe-input>
                </vxe-form-item>
                <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
                  <vxe-input
                    disabled
                    v-model="addFormData.WAFER_ID"
                    style="width: 110px; min-width: 110px"
                  ></vxe-input>
                </vxe-form-item>
                <vxe-form-item
                  :title="$t('frm_item__devuceId')"
                  field="DEVICE_ID"
                >
                  <vxe-input
                    disabled
                    v-model="addFormData.WAFER_ID"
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
                    v-model="addFormData.WAFER_ID"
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
                    v-model="addFormData.WAFER_ID"
                    style="width: 110px; min-width: 110px"
                  ></vxe-input>
                </vxe-form-item>
                <vxe-form-item :title="$t('frm_item_DEFECT')" field="DEFECT">
                  <vxe-input
                    disabled
                    v-model="addFormData.WAFER_ID"
                    style="width: 110px; min-width: 110px"
                  ></vxe-input>
                </vxe-form-item>
                <vxe-form-item
                  :title="$t('frm_item_recipe_download_lotId')"
                  field="LOT_ID"
                >
                  <vxe-input
                    disabled
                    v-model="addFormData.WAFER_ID"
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
                <!-- <vxe-form-item :title="$t('tb_version')" field="VERSION">
                  <vxe-input
                    disabled
                    v-model="addFormData.VERSION"
                    style="width: 80px; min-width: 80px"
                  ></vxe-input>
                </vxe-form-item> -->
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
                  <vxe-button @click="handleAddModalHide"
                    >{{ $t("tb_close_window") }}
                  </vxe-button>
                </el-col>
              </el-row>
              <el-divider content-position="center">{{
                $t("mu_wafer_map_view")
              }}</el-divider>
            </vxe-form>
          </div>
          <div class="PreViewMapContainer" @mousewheel="wafermapsize">
            <WaferMap
              Model="Preview"
              mapId="WaferMapID"
              :setApp="setApp"
              :getApp="getApp"
              :WaferMapData="WaferMapData"
              :style="{ zoom: zoomsize }"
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
                <!-- <vxe-form-item :title="$t('tb_version')" field="VERSION">
                  <vxe-input
                    disabled
                    v-model="preViewFormData.VERSION"
                    style="width: 70px; min-width: 70px"
                  ></vxe-input>
                </vxe-form-item> -->
                <!-- </div> -->
                <!-- <div> <vxe-form-item >
                       <vxe-button @click="handlePreviewModalHide">{{$t('tb_close_window')}} </vxe-button>
                    </vxe-form-item>
                   </div> -->
              </div>
            </vxe-form>
          </div>
          <!-- <div class="PreViewMapContainer" @mousewheel="wafermapsize">
            <WaferMap
              Model="Preview"
              mapId="WaferMapID2"
              :setApp="setApp2"
              :getApp="getApp2"
              :WaferMapData="WaferMapDataPreView"
              :style="{ zoom: zoomsize }"
            />
          </div> -->
          <div class="PreViewMapContainer">
            <WaferMap
              :isCorss="true"
              id="aaa"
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
  import WaferMap1 from "../../component/WaferMap.vue";
  import WaferMap from "../../component/VWafer.vue";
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
          // VERSION: "",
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
        //#region 规则
        SearchFormRules: {
          WAFER_ID: [{ required: true, message: this.$t("waferid_must") }],
        },
        WaferMapData: {},
        //预览功能里面的Wafer
        WaferMapDataPreView: {},
        addFormRules: {
          WAFER_ID: [{ required: true, message: this.$t("waferid_tip") }],
          CUST_ID: [{ required: true, message: this.$t("custid_tip") }],
          ROWCT: [{ required: true, message: this.$t("rowct_tip") }],
          COLCT: [{ required: true, message: this.$t("column_must") }],
        },
        //#endregion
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
    destroyed() {
      this.DestoryApp(MapAppSearch);
      MapAppSearch = null;
      this.DestoryApp(MapAppSearch_Preview);
      MapAppSearch_Preview = null;
    },
    methods: {
      wafermapsize(e) {
        let dir = e.deltaY > 0 ? "up" : "DOWN";
        if (dir == "up") {
          if (this.zoomsize <= 2) {
            this.zoomsize += 0.1;
          }
        } else {
          if (this.zoomsize > 0.3) {
            this.zoomsize -= 0.1;
          }
        }
      },
      //#region 获取数据
      async getData() {
        const Page = this.tablePage.Page;
        const Size = this.tablePage.Size;
        let pageStart = (Page - 1) * Size;
        // const res = await this.$api.WaferMap2.Query(
        //   this.SearchFormData.WAFER_ID,
        //   this.SearchFormData.VERSION,
        //   this.SearchFormData.CUST_ID,
        //   this.SearchFormData.LOT_ID
        // );
        const res = await this.$api.WaferMap2.Query(
          this.SearchFormData.WAFER_ID,
          1,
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
        //this.SearchFormData.VERSION = "";
        this.SearchFormData.CUST_ID = "";
        this.SearchFormData.LOT_ID = "";
      },
      //处理分页
      handlePageChange({ currentPage, pageSize }) {
        this.tablePage.Page = currentPage;
        this.tablePage.Size = pageSize;
        this.getData();
      },
      //显示导入对话框
      handleImportantShow() {
        this.zoomsize = 1;
        this.addModalFlg = true;
      },
      //显示预览的对话框
      haandlePreViewShow(row) {
        //{...row,BIN_LIST:row.BIN_LIST.split('')};
        this.zoomsize = 1;
        this.getDataone(row);
      },
  
      async getDataone(row) {
        const res = await this.$api.WaferMap2.Queryone(
          row.WAFER_ID,
          1,
          // row.VERSION,
          row.CUST_ID,
          row.LOT_ID
        );
  
        this.newbin_list = res.data.list[0].BIN_LIST.split("");
        this.preViewModalFlg = true;
        this.$nextTick(() => {
          this.WaferMapDataPreView = {
            waferid: res.data.list[0].WAFER_ID,
            row: res.data.list[0].ROWCT,
            column: res.data.list[0].COLCT,
            sourceText: res.data.list[0].BIN_LIST,
            goodBin: res.data.waferGoodCode.split(""),
            isShowLoacation: true, //显示坐标
          }
          // this.WaferMapDataPreView = {
          //   ...row,
          //   ww: 8,
          //   hh: 8,
          //   gap: 1,
          //   BAD_BIN: ["0"],
          //   GOOD_BIN: ["1"],
          //   NULL_BIN: ["*", " ", "."],
          //   BIN_LIST: this.newbin_list,
          //   Row: row.ROWCT * 1,
          //   Col: row.COLCT * 1,
          //   rightColor: 0x00cc00,
          //   faultColor: 0xff0000,
          //   defaultColor: 0xffffff,
          // };
          this.preViewFormData = { ...row };
        });
      },
  
      //#endregion
      //#region 导入Wafer相关的事件
      //关闭导入的窗口
      handleAddModalHide() {
        this.$refs.AddFormRef.reset();
        this.addModalFlg = false;
        this.addFormData_FileList[0].fileName = "";
        this.addFormData.ROWCT = "";
        this.addFormData.COLCT = "";
      },
      resetting() {
        this.addFormData_FileList[0].fileName = "";
        this.addFormData.ROWCT = "";
        this.addFormData.COLCT = "";
        this.$refs.AddFormRef.reset();
        this.WaferMapData = "";
      },
      //重新导入文件
      handleAddFormReset() {
        this.$refs.AddFormRef.reset();
      },
      //导入文件
      handleAddFormImportant(file) {
        //text/plain
        if (file.type !== "text/plain") {
          this.$XModal.message({
            message: this.$t("tb_file_txt"),
            status: "warning",
          });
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
  
          //#region 逐行读取属性 并且验证
          for (let i = 0; i < strs.length; i++, firstReadTextLine++) {
            let Element = strs[i];
            if (Element !== "") {
              //做的是读属性操作
              Element = Element.replaceAll("\t", ""); //这里排除掉
              //排除掉用 中文状态的 ：
              if (Element.indexOf("：").length >= 0) {
                _this.$XModal.message({
                  message: `请检查文件第${
                    firstReadTextLine + 1
                  }行,请输入英文状态的 【;】 符号`,
                  status: "warning",
                });
                return;
              }
              //排除掉 : 分隔后 不存在值的
              Element = Element.split(":");
              if (Element.length < 2) {
                _this.$XModal.message({
                  message: `请检查文件第${firstReadTextLine + 1}行的合法性`,
                  status: "warning",
                });
                return;
              }
              let ObjKey = Element[0];
              let ObjVal = Element[1];
              //排除掉没有出现过的属性
              if (!_this.addFormData.hasOwnProperty(ObjKey)) {
                _this.$XModal.message({
                  message: `请检查文件第${
                    firstReadTextLine + 1
                  }行的,出现了不存在的属性 【 ${ObjKey} 】`,
                  status: "warning",
                });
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
          if (
            newTarget.hasOwnProperty("Row") === false &&
            newTarget.hasOwnProperty("ROWCT") === false
          ) {
            _this.$XModal.message({
              message: this.$t("tb_file_error3"),
              status: "warning",
            });
            return;
          }
          if (
            newTarget.hasOwnProperty("COLCT") === false &&
            newTarget.hasOwnProperty("Column") === false
          ) {
            _this.$XModal.message({
              message: this.$t("tb_file_error2"),
              status: "warning",
            });
            return;
          }
          if (!newTarget.hasOwnProperty("ROWCT")) {
            newTarget.ROWCT = newTarget["Row"] * 1;
          }
          if (!newTarget.hasOwnProperty("COLCT")) {
            newTarget.COLCT = newTarget["Column"] * 1;
          }
          if (!newTarget.hasOwnProperty("CUST_ID")) {
            newTarget.CUST_ID = newTarget["Customer Code"];
          }
  
          //判断一下 文件用哪个去做行和列
          let Row = newTarget.ROWCT;
          let Col = newTarget.COLCT;
  
          //#endregion
          let newBIN_LIST = []; //矩阵数据放这里
          //从第1行读到最后一行 然后验证数据的合法性 是否出现Row，Col和文件里面的不同
          let MapRowNow = 0; //当前在Map图的第几行
          for (let i = lastReadTextLine; i < strs.length; i++, MapRowNow++) {
            const Element = strs[i];
            if (Element === "") {
              break;
            }
            if (Element.length != Col) {
              _this.$XModal.message({
                message:
                  this.$t("tb_menu_wafer_txt1") +
                  $(i + 1) +
                  this.$t("tb_menu_wafer_txt2") +
                  $(MapRowNow) +
                  this.$t("tb_menu_wafer_txt3"),
                status: "warning",
              });
              return;
            }
            newBIN_LIST += Element;
          }
          if (MapRowNow !== Row) {
            _this.$XModal.message({
              message: this.$t("tb_file_error1"),
              status: "warning",
            });
          }
          newTarget.VERSION = 1;
          newTarget.BIN_LIST = newBIN_LIST;
          newTarget.ORIGIN_BINLIST = newBIN_LIST;
          _this.addFormData = newTarget;
          _this.WaferMapData = {
            ww: 8,
            hh: 8,
            gap: 1,
            BAD_BIN: ["0"],
            GOOD_BIN: ["1"],
            NULL_BIN: ["*", " ", "."],
            BIN_LIST: newBIN_LIST,
            Row,
            Col,
            rightColor: 0x00cc00,
            faultColor: 0xff0000,
            defaultColor: 0xffffff,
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
        const res = await this.$api.WaferMap2.Insert(this.addFormData);
        if (res.status === 200 && res.data.status === 200) {
          this.addModalFlg = false;
          this.$XModal.message({
            message: this.$t("colorset_add_ok"),
            status: "success",
          });
          this.reloadPage();
        } else {
          this.$XModal.message({ message: res.data.msg, status: "error" });
        }
      },
  
      //#endregion
      //#region 预览窗口的相关事件
      handlePreviewModalHide() {
        this.preViewModalFlg = false;
      },
      //#endregion
      //#endregion
      //#region 和子组件通信
      setApp(target) {
        MapAppSearch = target;
      },
      getApp() {
        return MapAppSearch;
      },
      setApp2(target) {
        MapAppSearch_Preview = target;
      },
      getApp2() {
        return MapAppSearch_Preview;
      },
      DestoryApp(target) {
        if (target !== null) {
          target.destroy({ children: true, texture: true, baseTexture: true });
        }
      },
      //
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