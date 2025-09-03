<template>
    <!-- STRIP转移记录导出 -->
    <el-container class="content">
        <el-header height="auto" v-if="!waferMapShow">
            <vxe-form :data="formData" style="padding: 0 5px">
                <el-row>
                    <el-col :span="24">
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_lotId')" field="LotId">
                            <template v-slot>
                                <vxe-input v-model="formData.lotId" :placeholder="$t('Strip_Edit_Message_02')"></vxe-input>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_waferId')" field="StripId">
                            <template v-slot>
                                <vxe-input v-model="formData.WaferId"></vxe-input>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_stripId')" field="StripId">
                            <template v-slot>
                                <vxe-input v-model="formData.StripId"
                                    :placeholder="$t('alert_strip_map_dieIdSearch_001')"></vxe-input>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item>
                            <template v-slot>
                                <vxe-button type="button" status="primary" icon="fa fa-search"
                                    :content="$t('frm_item_query')" @click="queryStripMapTrace"></vxe-button>
                                <vxe-button type="button" status="primary" icon="fa fa-print"
                                    :content="$t('frm_item_print')" @click="printStripMap"></vxe-button>
                                <vxe-button type="button" status="primary" :content="$t('frm_item_dieQuery')" :disabled="!editData.xAxis || !editData.yAxis"
                                    @click="queryPosition">
                                </vxe-button>
                                <!-- 转移记录导出 -->
                                <vxe-button type="button" status="primary" :content="$t('btn_export_point')"
                                    @click="exportPointEvent">
                                </vxe-button>
                            </template>
                        </vxe-form-item>

                    </el-col>
                </el-row>
                <el-row>
                    <el-col :span="24">
                        <!-- 作业方向 -->
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_direction')">
                            <vxe-select v-model="formData.OperaDirec">
                                <vxe-option v-for="operaDirec in WalkDirection" :key="operaDirec.value"
                                    :value="operaDirec.value" :label="operaDirec.label"></vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_waferAngle')">
                            <vxe-select v-model="formData.WaferAngle" @change="eqpWorkAngle">
                                <!-- <vxe-option v-for="wfAngle in WaferAngleList" :key="wfAngle.value" :value="wfAngle.value" :label="wfAngle.label"></vxe-option> -->
                                <vxe-option v-for="wfAngle in AngleList" :key="wfAngle.value" :value="wfAngle.value"
                                    :label="wfAngle.label"></vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                    </el-col>
                </el-row>
            </vxe-form>
        </el-header>
        <el-main>
            <el-container>
                <el-aside width="260px" class="strip-map-trace-aside">
                    <vxe-table border align="center" show-overflow keep-source ref="xTableGrid" :highlight-hover-row="true"
                        resizable height="54%" :auto-resize="true" :loading="loading" :data="waferMapList"
                        @cell-dblclick="waferCellDblClick" :scroll-y="{ gt: -1 }">
                        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left">
                        </vxe-table-column>
                        <!--sw.WAFER_ID,EQ.MODEL_ID,EQ.EQP_ID,SW.CURR_PASS,SW.TOTAL_PASS-->
                        <vxe-table-column field="WAFER_ID" :title="$t('tb_strip_trace_waferId')" width="100"
                            fixed="left"></vxe-table-column>
                        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_trace_eqpId')" width="100">
                        </vxe-table-column>
                        <vxe-table-column field="MODEL_ID" :title="$t('tb_strip_trace_modelId')" width="100">
                        </vxe-table-column>
                        <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_trace_currPass')" width="100">
                        </vxe-table-column>
                        <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_trace_totalPass')" width="100">
                        </vxe-table-column>
                        <vxe-table-column field="DEVICE_ID" :title="$t('tb_strip_trace_deviceid')" width="100">
                        </vxe-table-column>
                        <vxe-table-column field="FNLOC" :title="$t('tb_strip_trace_fnloc')" width="100">
                        </vxe-table-column>
                        <vxe-table-column field="FFROT" :title="$t('tb_strip_trace_ffrot')" width="100">
                        </vxe-table-column>
                    </vxe-table>

                    <!--Todo 20201225 ShowWaferMap 中获取数据 -->
                    <vxe-table show-overflow keep-source ref="xTableGrid" highlight-current-row height="46%"
                        :auto-resize="true" :loading="loading" :data="stripList" @cell-dblclick="stripCellDblClick"
                        :scroll-y="{ gt: -1 }" align="center" border>
                        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"
                            fixed="left"></vxe-table-column>
                        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_trace_stripId')">
                        </vxe-table-column>
                    </vxe-table>
                </el-aside>

                <el-main>
                    <el-container>
                        <el-header>
                            <vxe-form :data="editData">
                                <!-- 行 -->
                                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_row')" field="RowCount"
                                    :span="3">
                                    <vxe-input class="narrow-input" v-model="editData.rowCount" type="number"></vxe-input>
                                </vxe-form-item>
                                <!-- 列 -->
                                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_column')"
                                    field="ColumnCount" :span="3">
                                    <vxe-input class="narrow-input" v-model="editData.columnCount"
                                        type="number"></vxe-input>
                                </vxe-form-item>
                                <!-- Wafer角度 -->
                                <vxe-form-item class="vxe-frm-item" :title="$t('lable_wafer_angle')" field="angle"
                                    :span="4">
                                    <template v-slot>
                                        <vxe-select v-model="editData.angle">
                                            <vxe-option v-for="(item, index) in AngleList" :key="index" :label="item.label"
                                                :value="item.value">
                                            </vxe-option>
                                        </vxe-select>
                                    </template>
                                </vxe-form-item>

                                <!-- 预览功能 -->
                                <vxe-form-item class="vxe-frm-item-small" :span="5">
                                    <template v-slot>
                                        <vxe-button type="button" status="primary" icon="fa fa-file-image-o"
                                            :content="$t('frm_item_strip_trace_preview')" @click="handleOffSet"
                                            :disabled="isDisabled"></vxe-button>
                                        <vxe-button type="button" status="warning" icon="fa fa-refresh"
                                            :content="$t('frm_item_strip_trace_reset')"
                                            @click="cleanParamAction"></vxe-button>
                                    </template>
                                </vxe-form-item>
                                <!-- X 和Y坐标 -->
                                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_x')" field="xAxis"
                                    :span="4">
                                    <template v-slot>
                                        <vxe-input class="narrow-input" type="number" v-model="editData.xAxis">
                                        </vxe-input>
                                    </template>
                                </vxe-form-item>
                                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_trace_y')" field="yAxis"
                                    :span="4">
                                    <template v-slot>
                                        <vxe-input class="narrow-input" type="number" v-model="editData.yAxis">
                                        </vxe-input>
                                    </template>
                                </vxe-form-item>
                                <vxe-form-item class="vxe-frm-item-small" :span="1" align="right">
                                    <template v-slot>
                                        <vxe-button type="button" status="info"
                                            :icon="waferMapShow ? 'fa fa-compress' : 'fa fa-expand'"
                                            @click="expandAction"></vxe-button>
                                    </template>
                                </vxe-form-item>

                            </vxe-form>
                        </el-header>
                        <el-main>
                            <el-container>
                                <el-main>
                                    <v-wafermap ref="waferMapView" :wafermapdata="waferData" :interactive="interactive"
                                        :isCross="true" :waferAngle="priewAngle" :isTrace="isTrace"
                                        @HandleTrace="handleWaferTrace" @dieclick="pointerPosition" :selectBin="SelectBin">
                                    </v-wafermap>
                                </el-main>
                                <el-footer style="resize: vertical;overflow: auto;">
                                    <el-container>
                                        <el-main v-if="stripdata && stripdata.stripid" v-show="collapse">
                                            <v-stripmap id="stripmap" ref="stripMapView" :stripmapdata="stripdata"
                                                :interactive="interactive" :isShowLoacation="true" :buttonMode="buttonMode"
                                                :ww="ww" :hh="hh" :gap="gap" :isTrace="isTrace"
                                                @HandleTrace="handleStripTrace">
                                            </v-stripmap>
                                        </el-main>
                                    </el-container>
                                </el-footer>
                            </el-container>
                        </el-main>
                    </el-container>
                </el-main>

            </el-container>
        </el-main>

        <vxe-modal :width="modelWidth" :height="modelHeight" v-model="modelshow" :destroy-on-close="true" resize>
            <el-container>
                <el-header>
                    <vxe-button @click="PrintCanvas" content="打印"></vxe-button>
                </el-header>
                <el-main>
                    <!-- 基板图 -->
                    <!-- <template> -->
                    <stripmap-hist ref="stripMapHis" :stripMapDatas="printStripData" :ww="ww" :total="printStripDataCount"
                        :hh="hh" :gap="gap">
                    </stripmap-hist>
                    <!-- </template> -->

                </el-main>
            </el-container>

        </vxe-modal>
        <!--用于导出数据用，不参与页面显示-->
        <vxe-table ref="GTable" style="display: none" align="center"
            :toolbar="{ id: 'toolbarMenu', refresh: true, export: true, zoom: true }">
            <vxe-table-column field="STRIP_ID" title="基板编号" :minWidth="200"></vxe-table-column>
            <vxe-table-column field="WAFER_ID" title="晶圆编号" :minWidth="200"></vxe-table-column>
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
// import waferMap from "@/component/VWafer.vue";
import waferMap from "../../component/xwafer/rawcanvas/Wafer.vue";
import stripMap from "@/component/xstrip/strip.vue";
// import stripMapHist from "@/component/xstrip/stripHist.vue";
import stripMapHist from "@/component/VstripHistWithPage.vue";
export default {
    name: "stripMapTraceList",
    components: {
        "v-stripmap": stripMap,
        "v-wafermap": waferMap,
        "stripmap-hist": stripMapHist,
    },
    data() {
        return {
            modelshow: false,
            modelWidth: window.innerWidth * 0.8,
            modelHeight: window.innerHeight * 0.98,
            isDisabled: false,//预览按钮 是否禁用
            selectRow: {},
            priewAngle: 0,//预览的角度
            collapse: true,
            loading: false,
            formData: {
                EqpId: "",
                lotId: "",
                WaferId: this.GLOBAL.stripMapTraceList_waferId,
                StripId: "",
                OperaDirec: "TopRight",
                WaferAngle: "",
            },
            WalkDirection: [
                { label: "TopRight", value: "TopRight" },
                { label: "TopLeft", value: "TopLeft" },
                { label: "BottomRight", value: "BottomRight" },
                { label: "BottomLeft", value: "BottomLeft" },
                { label: "LeftDown", value: "LeftDown" },
                { label: "LeftUp", value: "LeftUp" },
                { label: "RightDown", value: "RightDown" },
                { label: "RightUp", value: "RightUp" },
            ],
            WaferAngleList: [
                { value: "Bottom", label: "0" },
                { value: "Left", label: "90" },
                { value: "Top", label: "180" },
                { value: "Right", label: "270" },
            ],
            AngleList: [
                { value: "", label: "" },
                { value: 0, label: "0" },
                { value: 90, label: "90" },
                { value: 180, label: "180" },
                { value: 270, label: "270" }],
            editData: {
                rowCount: "0",
                columnCount: "0",
                angle: "",
                xAxis: "",
                yAxis: "",
            },
            SelectBin: {
                X: null,
                Y: null,
            },
            waferData: {
                waferid: this.GLOBAL.stripMapTraceList_waferId,
                row: 0,
                column: 0,
                sourceText: "",
                goodBin: [],
            },
            stripdata: {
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
            waferMapList: [], // For StripMap Generate
            stripList: [],
            ww: 20,
            hh: 20,
            gap: 2,
            interactive: true,
            buttonMode: false,
            isTrace: true, //是否是strip与wafer的Trace
            stripToWafer: {}, //对应关系
            waferImgToEqpLocation: {}, //wafer网页位置和设备坐标的对应关系
            waferImgToPersonLocation: {}, //wafer网页位置和人视角坐标的对应关系
            stripImgToEqpLocation: {}, //strip网页位置和设备坐标的对应关系
            WaferBinPointList: {},
            stripTransferMap: {},
            waferinfo: {
                WAFER_ID: "",
                MODEL_ID: "",
                DEVICE_ID: "",
                EQP_ID: "",
                CURR_PASS: "",
            },
            transferStripId: "", //wafer点对应的stripid
            selectedBinInfoList: [], //wafer选中Die的list
            colormapping: {},
            StripDataList: [],
            currPass: "",
            waferMapShow: false, //wafermap最大化显示
            printStripData: [],//需要打印的基板数据
            printStripDataCount: 0 //需要打印的基板数量
        };
    },
    methods: {
        //重置方法
        cleanParamAction() {
            this.isDisabled = false;
            this.clearParams();
            this.stripList = [];//清除基板列表的数据
            this.waferCellDblClick(this.selectRow);
            this.priewAngle = 0;
        },
        //清楚行、列、旋转角度、芯片坐标X、芯片坐标Y的数据
        clearParams() {
            this.editData = {
                rowCount: "0",
                columnCount: "0",
                angle: '',
                xAxis: "",
                yAxis: "",
            };
        },
        //清除基板图数据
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
            this.priewAngle = 0;//清除wafer图数据 也要重置wafer角度
        },
        //接收到子组件传来的 X和Y坐标的值
        pointerPosition(obj) {
            //芯片坐标X和Y
            // this.editData.xAxis = obj.dieFixedAxisCasPos.dieX;
            // this.editData.yAxis = obj.dieFixedAxisCasPos.dieY;
            this.editData.xAxis = obj.relativeOriginDie.dieX;
            this.editData.yAxis = obj.relativeOriginDie.dieY;
            //逗号后面要加一个空格 不然wafer图点击后追溯不到基板的坐标
            let dieTracePos = `${obj.dieOriginPos.dieX}, ${obj.dieOriginPos.dieY}`;
            this.handleWaferTrace(dieTracePos);
        },
        expandAction() {
            this.waferMapShow = !this.waferMapShow;
            this.collapse = !this.collapse
        },
        //查询功能
        queryStripMapTrace() {
            //点击查询按钮 需要对wafer图、基板图、基板列表表格数据进行重置（如果数据存在的话）
            this.clearParams();
            this.stripList = [];//清除基板列表的数据
            this.waferMapList = [];//清除wafer列表数据
            //wafer图中是否有数据 有则销毁掉
            if (this.stripdata.sourceText != "" && this.waferData.sourceText != undefined) {
                // this.$refs.waferMapView.destoryApp();
                this.$refs.waferMapView.resetWafer();
                this.clearWaferData();
            }

            //基板图中是否有数据，有则销毁掉
            if (this.stripdata.cellGrades != "" && this.stripdata.cellGrades != undefined) {
                // this.$refs.stripMapView.destoryApp();
                this.clearStripData();
            }

            var parm = {
                STRIP_ID: this.formData.StripId,
                LOT_ID: this.formData.lotId,
                WAFER_ID: this.formData.WaferId,
            };

            if (this.formData.lotId.isNullOrWhiteSpace() && this.formData.StripId.isNullOrWhiteSpace() && this.formData.WaferId.isNullOrWhiteSpace()) {
                this.$show.openWarning(this.$t("alert_strip_map_trace_001")); //"需输入批次编号或晶圆编号或基板编号!!"
                return;
            }
            if (this.formData.StripId) {
                //判断输入的基板编号格式是否正确
                if (!this.formData.StripId.indexOf(".") > 0 || this.formData.StripId.split("-")[0].split(".")[0].length != 11 || this.formData.StripId.split("-")[0].split(".")[1].length != 3) {
                    this.$show.openWarning(this.$t("alert_strip_map_trace_003")); //"请输入AOLot的基板编号！"
                    return;
                }
            }

            if (this.formData.lotId) {
                //判断输入的批次编号的格式
                if (!this.formData.lotId.indexOf(".") > 0 || this.formData.lotId.split(".")[0].length != 11 || this.formData.lotId.split(".")[1].length != 3) {
                    this.$show.openWarning(this.$t("alert_strip_map_trace_004")); //"输入的批次编号不正确"
                    return;
                }
            }

            this.$api.StripMap.QueryStripWaferListTrace(parm)
                .then((result) => {
                    if (result.data.recordsTotal > 0) {
                        if (result.data?.list.length > 0) {
                            this.$show.openSuccess(this.$t("alert_querySuccess"));
                        } else if (result.data?.list.length == 0) {
                            this.$show.not_find_data();
                        }
                        this.waferMapList = result.data?.list;
                    } else {
                        this.$show.openWarning(this.$t('no_data'));//暂无数据
                    }

                })
                .catch(function (error) {
                    console.log(error);
                    this.$show.openFailed(error);
                });
        },
        //双击wafer列表数据
        waferCellDblClick({ row }) {
            this.isDisabled = false;//可以重新预览
            this.selectRow = { row };
            let parm = {
                WAFER_ID: row.WAFER_ID,
                MODEL_ID: row.MODEL_ID,
                DEVICE_ID: row.DEVICE_ID,
                EQP_ID: row.EQP_ID,
                CURR_PASS: row.CURR_PASS,
                TOTAL_PASS: row.TOTAL_PASS,
                PRAXI: this.formData.OperaDirec ?? "",
                WAFER_ANGLE: this.formData.WaferAngle ?? ""
            };
            this.currPass = row.CURR_PASS;
            this.trasferStripId = "";
            this.waferinfo = parm;
            this.waferImgToEqpLocation = {};
            this.waferImgToPersonLocation = {};
            this.stripTransferMap = {};
            this.loading = true;
            this.colormapping = {};
            this.StripDataList = [];
            this.stripImgToEqpLocation = {};
            this.stripList = [];//清空基板列表
            this.clearStripData();
            this.$api.StripMap.GetWaferBinList(parm)
                .then((result) => {
                    const { data } = result;
                    var waferMapInfo = data.WaferMapInfo;
                    if (data.IsOk) {

                        this.waferData.row = waferMapInfo.ROWS * 1;
                        this.waferData.column = waferMapInfo.COLUMNS * 1;
                        this.waferData.sourceText = waferMapInfo.BIN_LIST

                        //晶圆角度值
                        this.formData.WaferAngle = data.waferAngle;
                        //重置wafer图的晶圆角度
                        this.priewAngle = this.formData.WaferAngle

                        this.waferData.waferid = waferMapInfo.WAFER_ID;
                        this.waferData.goodBin = waferMapInfo.EQ_BCEQU.split(",");

                        this.WaferBinPointList = data.WaferBinPointList;
                        this.waferImgToEqpLocation = data.WaferImgLocationToEqpLocation;
                        this.waferImgToPersonLocation = data.WaferImgLocationToPersonLocation;
                        this.stripTransferMap = data.stripTransferMap;
                        this.stripImgToEqpLocation = data.StripImgLocationToEqpLocation;
                        this.colormapping = data.colormapping;
                        this.StripDataList = data.StripDataList;
                    } else {
                        this.waferData = {
                            waferid: "",
                            fnloc: "",
                            ffrot: "",
                            row: "",
                            column: "",
                            sourceText: "",
                            goodBin: "",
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

        //点击基板编号表格数据触发
        stripCellDblClick({ row }) {
            let parm = {
                STRIP_ID: row.STRIP_ID,
                MODEL_ID: this.modelId,
            };
            this.collapse = true;
            var strip = this.StripDataList.find(
                (item) => (item.STRIP_ID == row.STRIP_ID)
            );
            console.log("双击基板编号的基板数据：", strip, this.StripDataList);
            if (strip) {
                this.stripdata = {
                    eqpId: strip.EQP_ID,
                    modelId: strip.MODEL_ID,
                    eqpType: strip.EQP_TYPE,
                    eventUser: strip.EVENT_USER,
                    eventName: strip.EVENT_NAME,
                    eventTime: strip.EVENT_TIME,
                    stripid: strip.STRIP_ID, cellGrades: strip.CELL_GRADES, row: strip.ROWS,
                    column: strip.COLUMNS, block: strip.BLOCK, colormapping: this.colormapping
                };
                console.log("this.stripdata", this.stripdata);
            }
        },
        //通过基板编号查StripMap的追溯数据
        QueryStripMapByStripIdTrace() {
            let parm = {
                STRIP_ID: this.transferStripId,
                MODEL_ID: this.modelId,
            };
            this.$api.StripMap.QueryStripMapByStripIdTrace(parm)
                .then((result) => {
                    const { data } = result;
                    if (data.IsOk == false) {
                        this.$show.openFailed(data.Msg);
                    } else {
                        this.stripImgToEqpLocation = {};
                        let newdata = {
                            stripid: data.stripmapinfo.STRIP_ID,
                            cellGrades: data.stripmapinfo.CELL_GRADES,
                            row: data.stripmapinfo.ROWS,
                            column: data.stripmapinfo.COLUMNS,
                            block: data.stripmapinfo.BLOCK,
                            colormapping: data.colormapping,
                        };
                        this.stripdata = newdata;
                        this.stripImgToEqpLocation = data.ImgLocationToEqpLocation;
                    }
                })
                .catch(function (error) {
                    console.log(error);
                    this.$show.openFailed(error);
                });
        },
        //通过基板中的基板块追溯基板块对应的wafer图的坐标
        handleStripTrace(striplocation) {
            let locations = striplocation.split(',');

            striplocation = `${locations[0]}, ${locations[1]}`;
            let stripEqpLocation = this.stripImgToEqpLocation[`${locations[0]}, ${locations[1]}`];
            if (stripEqpLocation != undefined) {
                console.log("handleStripTrace", this.stripTransferMap);
                console.log(
                    this.stripdata.stripid + "," + striplocation.replace(" ", "") + "," + this.currPass
                );
                let waferEqpLocation = this.stripTransferMap[
                    this.stripdata.stripid + "," + stripEqpLocation.replace(" ", "") + "," + this.currPass
                ];
                console.log(waferEqpLocation, "waferEqpLocation");

                if (waferEqpLocation != undefined) {
                    let weLocations = waferEqpLocation.split(',');
                    let waferImgLocation = this.findKey(
                        `${weLocations[0]}, ${weLocations[1]}`,
                        // `${weLocations[0] + 1}, ${weLocations[1] + 1}`,
                        this.waferImgToEqpLocation
                    );
                    console.log(waferImgLocation);
                    if (waferImgLocation) {
                        let wlocations = waferImgLocation.split(',');
                        //设置行和列对应的Die显示
                        // this.$refs.waferMapView.setNewPositionShow({ dieX: wlocations[0] * 1, dieY: wlocations[1] * 1 });
                        this.$refs.waferMapView.setPrePositionShow({ dieX: wlocations[0] * 1, dieY: wlocations[1] * 1 });
                    }
                } else {
                    this.$show.openFailed("No Data");
                }
            } else {
                this.$show.openFailed("No Data");
            }
        },
        //点击wafer饼图后触发
        handleWaferTrace(val) {
            console.log("wafer图上的坐标", val);
            //获取被选中的bin的信息

            let stripTransferMapInfo = this.findKey(
                this.waferImgToEqpLocation[val]?.replace(/\s*/g, ""), //将数据中的空格替换掉
                this.stripTransferMap
            );
            console.log("stripTransferMapInfo", stripTransferMapInfo);
            if (stripTransferMapInfo != undefined) {
                let selectedStripId = stripTransferMapInfo.split(",")[0];
                let strip = this.StripDataList.find(
                    (item) => item.STRIP_ID == selectedStripId
                );
                let isExist = false;
                this.stripList.forEach((item) => {
                    //判断wafer图上被选中的Die对应的基板编号是否存在基板列表表格中
                    if (item.STRIP_ID == selectedStripId) {
                        isExist = true;
                    }
                });
                if (!isExist) {
                    //wafer图上被选中的Die对应基板编号不存在表格中，则往表格中添加该基板列表
                    this.stripList.push({ STRIP_ID: selectedStripId });
                }

                //基板图有数据 将基板图显示出来

                this.stripdata = {
                    eqpId: strip.EQP_ID,
                    modelId: strip.MODEL_ID,
                    eqpType: strip.EQP_TYPE,
                    eventUser: strip.EVENT_USER,
                    eventName: strip.EVENT_NAME,
                    eventTime: strip.EVENT_TIME,
                    stripid: strip.STRIP_ID,
                    cellGrades: strip.CELL_GRADES,
                    row: strip.ROWS,
                    column: strip.COLUMNS,
                    block: strip.BLOCK,
                    colormapping: this.colormapping,
                };
                this.collapse = true;

                //获取对应的设备基板坐标
                let transferStripLocation = stripTransferMapInfo.split(",")[1] + ", " + stripTransferMapInfo.split(",")[2];
                let stripLocation = this.findKey(
                    transferStripLocation,
                    this.stripImgToEqpLocation
                );
                if (stripLocation != undefined) {
                    this.$nextTick(()=>{
                        //将坐标中的空格去掉
                        this.$refs.stripMapView.ShowBin(stripLocation?.replace(" ", ''));
                    })
                }

                let selectedStrip = {
                    STRIP_ID: selectedStripId,
                    X: this.waferImgToEqpLocation[val].split(",")[0],
                    Y: this.waferImgToEqpLocation[val].split(",")[1],
                };
                if (JSON.stringify(this.selectedBinInfoList).indexOf(JSON.stringify(selectedStrip)) === -1) {
                    //不存在相同的数据 
                    this.selectedBinInfoList.push({
                        STRIP_ID: selectedStripId,
                        X: this.waferImgToEqpLocation[val].split(",")[0],
                        Y: this.waferImgToEqpLocation[val].split(",")[1],
                    });
                }
            } else {
                this.collapse = false;
            }
            console.log("基板上的坐标", this.selectedBinInfoList);
        },

        //预览功能 输入行列值点击 
        handleOffSet() {
            //判断是否有wafer图
            if (this.waferData.sourceText.length == 0) {
                this.$show.openWarning(this.$t('alert_strip_map_trace_005'));
                return;
            }
            //行、列的数据都是0
            if (this.editData.rowCount == "0" && this.editData.columnCount == "0") {
                if (String(this.editData.angle).length == 0) {
                    this.$show.openWarning(this.$t('alert_strip_map_trace_006')); //请输入行、列值或选中旋转角度的值！
                    return;
                }
            }

            //判断是否选中wafer图中的Die
            if (this.selectedBinInfoList.length == 0) {
                this.$show.openWarning(this.$t('alert_strip_tracelist_03'));
                return;
            }
            //旋转角度有数据且行列值都不等于0
            if (this.editData.rowCount !== "0" || this.editData.columnCount !== "0") {
                if (String(this.editData.angle).length != 0) {
                    this.$show.openWarning(this.$t('label_strip_trace_05')); //行、列和旋转角度不能同时选择
                    return;
                }

            }

            this.isDisabled = true; //点击多次会将缓存的数据更新乱掉 所以预览只能在最原始的数据上预览一次；想再次预览必须要点击重置按钮或者双击wafer列表

            let para = {
                X: this.editData.columnCount,
                Y: this.editData.rowCount,
                WAFER_ID: this.waferinfo.WAFER_ID,
                MODEL_ID: this.waferinfo.MODEL_ID,
                DEVICE_ID: this.waferinfo.DEVICE_ID,
                EQP_ID: this.waferinfo.EQP_ID,
                CURR_PASS: this.waferinfo.CURR_PASS,
                BIN_SELECTED: this.selectedBinInfoList,
                WAFER_ANGLE: this.editData.angle, //角度预览
                WaferBinPointList: this.WaferBinPointList
            };

            //预览前将基板图隐藏
            this.collapse = false;

            this.$api.StripMap.HandleStripWaferOffSet(para).then((result) => {
                const { data } = result;
                this.WaferBinPointList = data.WaferBinPointList //更新Wafer坐标所对应的Bin信息
                this.StripDataList = data.StripDataList;//更新当前Wafer所对应的所有Strip数据
                this.stripTransferMap = data.stripTransferMap;
                this.waferImgToEqpLocation = data.LocationToImgMapping;
                if (this.editData.angle != "") { //如果旋转角度有值则赋值
                    this.priewAngle = this.editData.angle;
                }
                this.editData.xAxis = +this.editData.xAxis + (+this.editData.columnCount)
                this.editData.yAxis = +this.editData.yAxis + (+this.editData.rowCount)
                const origin = this.$refs.waferMapView.transformLoc(`${this.editData.xAxis},${this.editData.yAxis}`)
                this.handleWaferTrace(origin.split(",").join(", "));
                this.queryPosition()
            });
        },

        findKey(value, obj, compare = (a, b) => a == b) {
            return Object.keys(obj).find((k) =>
                compare(obj[k], value)
            );
        },

        //打印功能
        printStripMap() {
            //判断“基板编号”表格中是否有数据
            if (this.stripList.length == 0) {
                this.$show.openWarning(this.$t('alert_strip_tracelist_02'));
                return;
            }
            else {
                this.modelshow = true;
                this.printStripData = [];
                this.stripList.map(item => {
                    this.StripDataList.map(e => {
                        if (item.STRIP_ID == e.STRIP_ID) {
                            let stripMapData = {
                                stripId: e.STRIP_ID,
                                eqpId: e.EQP_ID,
                                modelId: e.MODEL_ID,
                                eventTime: e.EVENT_TIME,
                                cellGrades: e.CELL_GRADES,
                                row: e.ROWS,
                                column: e.COLUMNS,
                                block: e.BLOCK,
                                colormapping: this.colormapping,
                            }

                            this.printStripData.push(stripMapData);
                        }
                    })
                })
                this.printStripDataCount = this.printStripData.length;
                console.log("printStripData", this.printStripData);
                //调用组件的打印方法
                // this.$refs.stripMapHis.printCanvas()

            }
        },
        //打印
        PrintCanvas() {
            this.$refs.stripMapHis.printSvg();
        },
        //转移记录导出
        exportPointEvent() {
            // const $wafermap = this.$refs.waferMapView;
            // if (!$wafermap) {
            if (this.StripDataList.length == 0 || this.waferImgToEqpLocation == 0) {
                this.$show.openWarning('请选择Wafer列表后,在导出数据!');
            } else {
                var param = {
                    StripDataList: this.StripDataList,
                    WaferBinPointList: this.WaferBinPointList,
                    waferImgToEqpLocation: this.waferImgToEqpLocation,
                    waferImgToPersonLocation: this.waferImgToPersonLocation,
                }
                this.$api.StripMap.ExportStripTranserData(param).then((result => {
                    this.$refs.GTable.exportData({
                        type: 'csv',
                        data: result.data.list
                    });
                }))
            }
        },


        //Die查找
        queryPosition() {
            this.SelectBin.X = Number(this.editData.xAxis);
            this.SelectBin.Y = Number(this.editData.yAxis);
            // let dieFixedAxisCasPos = {
            //     dieX: this.SelectBin.X,
            //     dieY: this.SelectBin.Y,
            // };
            try{
                // this.$refs.waferMapView.setDiePositionShow(dieFixedAxisCasPos);
                this.$refs.waferMapView.setDiePositionShow(`${this.SelectBin.X},${this.SelectBin.Y}`);
            }catch(error){
                this.$show.openWarning(error.message)
            }
        },
        //设备实际作业角度旋转
        eqpWorkAngle() {
            if (this.formData.WaferAngle || this.formData.WaferAngle == 0) {
                this.priewAngle = this.formData.WaferAngle;
            }
        },
        //校验只要是数字（包含正负整数，0以及正负浮点数）就返回true
        isNumber(val) {
            var regPos = /^[0-9]+.?[0-9]*/; //判断是否是数字
            if (regPos.test((val))) {
                return true;
            } else {
                return false;
            }
        },
        mounted: function () {
            // 获取浏览器窗口大小
            window.onresize = () => {
                return (() => {
                    window.screenHeight = window.innerHeight;
                    this.screenHeight = window.screenHeight;
                    this.modelWidth = window.innerWidth * 0.8;
                    this.modelHeight = window.innerHeight * 0.98;
                })();
            };
        },
    },
}
</script>
  
<style type="scss" scoped>
.strip-map-trace-container .strip-map-trace-header .vxe-frm-item-small .statis-input {
    width: 60px !important;
}

.strip-map-trace-container .strip-map-trace-header .vxe-frm-item-small .vxe-form--item-title {
    width: 120px !important;
}

.strip-map-trace-container {
    background-color: transparent;
    height: 88vh;
}

.strip-map-trace-container .strip-map-trace-main .vxe-frm-item .narrow-input {
    width: 50px !important;
}

.strip-map-trace-main .legend {
    display: inline-block;
    width: 60px;
    height: 20px;
    text-align: center;
    float: right;
}

.strip-map-trace-main .legendFive {
    margin-top: 15px;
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

.strip-map-trace-container .strip-map-trace-header {
    padding: 0;
}

.strip-map-trace-container-sub2 .strip-map-trace-main {
    background-color: transparent;
    padding: 0;
    height: 100%;
}

.strip-map-trace-footer {
    height: 20vh !important;
    padding: 0;
}

.bottomArrow {
    float: left;
    margin-left: 50%;
}

.strip-map-trace-container-sub2 .strip-map-trace-main .stripMapShow {
    background-color: lemonchiffon;
    width: 100%;
    height: 100% !important;
    text-align: center;
    vertical-align: bottom;
}

.strip-map-trace-container-sub2 .strip-map-trace-main .stripMapShowHigh {
    background-color: lemonchiffon;
    width: 100%;
    height: 88% !important;
    text-align: center;
    vertical-align: bottom;
}

.el-header {
    padding: 0;
}

.strip-map-trace-container-sub2 {
    width: 100%;
    height: 100%;
}

.content {
    /* height: 100%; */
    overflow-y: hidden;
}

.el-header,
.el-main,
.el-footer {
    padding: 0;
}

.el-footer {
    min-height: 200px;
}
</style>