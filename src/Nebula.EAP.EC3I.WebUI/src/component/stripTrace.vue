<template>
    <el-container>
        <!-- strip追溯页面弹框组件 -->
        <el-main style="height:99%">
            <el-row>
                <vxe-form :data="formData">
                    <!--行-->
                    <vxe-form-item :title="$t('frm_item_strip_trace_row')">
                        <vxe-input type="number" class="inputBox" v-model="formData.row"></vxe-input>
                    </vxe-form-item>
                    <!--列-->
                    <vxe-form-item :title="$t('frm_item_strip_trace_column')">
                        <vxe-input type="number" class="inputBox" v-model="formData.col"></vxe-input>
                    </vxe-form-item>
                    <!-- Wafer角度 -->
                    <vxe-form-item :title="$t('lable_wafer_angle')">
                        <vxe-select v-model="formData.angle" class="inputBox">
                            <vxe-option v-for="(item, index) in AngleList" :key="index" :label="item.label"
                                :value="item.value">
                            </vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <!-- 预览按钮 重置按钮 -->
                    <vxe-form-item class="vxe-frm-item-small">
                        <template v-slot>
                            <vxe-button type="button" :content="$t('frm_item_strip_trace_preview')" @click="handleOffSet"
                                :disabled="isDisabled"></vxe-button>
                            <vxe-button type="button" :content="$t('frm_item_strip_trace_reset')"
                                @click="cleanParamAction"></vxe-button>
                        </template>
                    </vxe-form-item>
                    <el-row>
                        <el-col :span="15">
                            <div class="textContent">
                                <span>{{ $t(`label_strip_trace_02`) }}</span>
                                <span>&nbsp;{{ $t('label_strip_trace_03') }}&nbsp;{{ $t('label_strip_trace_04') }}</span>
                                <span style="color:red">&nbsp;{{ $t('label_strip_trace_05') }}</span>
                            </div>
                        </el-col>
                        <el-col :span="9">
                            <div>
                                <span>{{ $t('label_strip_trace_01') }}</span>
                                <span>X&nbsp;<vxe-input class="inputBox" type="number"
                                        v-model="formData.dieX"></vxe-input></span>
                                <span>&nbsp;Y&nbsp;<vxe-input class="inputBox" type="number"
                                        v-model="formData.dieY"></vxe-input></span>
                            </div>
                        </el-col>
                    </el-row>
                </vxe-form>
            </el-row>
            <el-row style="height:75%">
                <v-wafermap ref="waferMapView" :wafermapdata="waferData" :isCross="true" :isTrace="true" :interactive="true"
                    :selectBin="SelectBin" @dieclick="pointerPosition" :isMultiple="true"></v-wafermap>
            </el-row>
        </el-main>
    </el-container>
</template>
<script>
import waferMap from "../component/xwafer/rawcanvas/Wafer.vue";
export default ({
    components: {
        "v-wafermap": waferMap,
    },
    props: {
        waferData: {
            waferid: String,
            row: Number,
            column: Number,
            sourceText: String,
            goodBin: Array,
        },
        multiDieList: Array,//接收多die的坐标
    },
    data() {
        return {
            formData: {
                row: "", //行
                col: "", //列
                angle: "",//wafer角度
                dieX: "", //X 坐标
                dieX: "",//Y坐标
            },
            tableData: [],
            AngleList: [
                { value: "", label: "" },
                { value: 0, label: "0" },
                { value: 90, label: "90" },
                { value: 180, label: "180" },
                { value: 270, label: "270" }
            ],
            isDisabled: false,
            SelectBin: {
                X: null,
                Y: null,
            },
        }
    },
    methods: {
        //预览功能
        handleOffSet() {
            //判断是否有wafer图
            if (this.waferData.sourceText.length == 0) {
                this.$show.openWarning(this.$t('alert_strip_map_trace_005'));
                return;
            }
            //行、列的数据都是0
            if (this.formData.rowt == "0" && this.formData.col == "0") {
                if (String(this.formData.angle).length == 0) {
                    this.$show.openWarning(this.$t('alert_strip_map_trace_006')); //请输入行、列值或选中旋转角度的值！
                    return;
                }
            }
            // //判断是否选中wafer图中的Die
            // if (this.selectedBinInfoList.length == 0) {
            //     this.$show.openWarning(this.$t('alert_strip_tracelist_03'));
            //     return;
            // }
            //旋转角度有数据且行列值都不等于0
            if (this.editData.rowCount !== "0" || this.editData.columnCount !== "0") {
                if (String(this.editData.angle).length != 0) {
                    this.$show.openWarning(this.$t('label_strip_trace_05')); //行、列和旋转角度不能同时选择
                    return;
                }

            }
        },
        //重置功能
        cleanParamAction() {
            this.formData = {
                row: "", //行
                col: "", //列
                angle: "",//wafer角度
                dieX: "", //X 坐标
                dieX: "",//Y坐标
            }
        },
        //点击wafer图上的die
        pointerPosition(obj) {
            this.formData.dieX = obj.dieFixedAxisCasPos.dieX;
            this.formData.dieY = obj.dieFixedAxisCasPos.dieY;
        },
        //在wafer图上显示多die
        setMultiDiePosition(obj) {
            this.$refs.waferMapView.setMultipointShow(obj);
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
.el-aside,
.vxe-row,
.el-main {
    padding: 0px;
    margin-left: 5px;
}

.inputBox {
    width: 100px;
}

.textContent {
    // left: 33px;
    // top: 257px;
    width: 522px;
    height: 45px;
    color: rgba(16, 16, 16, 100);
    font-size: 14px;
    text-align: left;
    font-family: "SourceHanSansSC-regular";
    display: inline;
    padding-right: 25px;
}
</style>