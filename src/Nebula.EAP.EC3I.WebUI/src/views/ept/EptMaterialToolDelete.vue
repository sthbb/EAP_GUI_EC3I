<template >
    <div class="MaterialTool-container" style="min-height: 500px">
        <el-header>{{$t('tb_menu_querycriteria')}}</el-header>
        <div class = "MaterialTool-container" style="margin-top: 10px">
            <el-row style="margin-bottom: 10px;" :gutter="20">
                <el-col :span="24">
<!--                    <vxe-form ref="searchForm" style="background-color: #DCDCDC;">-->
                        <el-link span="5" :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="facId" clearable :placeholder="$t('please_choose')"
                                       style="margin-right: 20px">
                                <el-option
                                        v-for="item in allFacId"
                                        :key="item"
                                        :label="item"
                                        :value="item">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link span="5" :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpstation')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="eqpType" @change="cmbEqpType_RowSelected"  clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item, index) in eqpTypeList"
                                        :key="index"
                                        :label="item.lable"
                                        :value="item.value">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link span="5" :underline="false" style="margin:0 10px 0 20px">{{$t('tb_menu_eqpmodel:')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="modelId" @change="cmbModelId_RowSelected" clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item, index) in eqpModelList"
                                        :key="index"
                                        :label="item"
                                        :value="item">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link span="5" :underline="false" style="margin:0 10px 0 20px">{{$t('tb_strip_trace_eqpId')}}</el-link>
                        <template>
                            <el-select size="mini" v-model="eqpId" clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item,index) in eqpList"
                                        :key="index"
                                        :label="item.lable"
                                        :value="item.value">
                                </el-option>
                            </el-select>
                        </template>
<!--                    </vxe-form>-->
                </el-col>
            </el-row>
            <el-row :gutter="20">
                <el-col :span="24">
<!--                    <vxe-form ref="searchForm" style="background-color: #DCDCDC;">-->
                        <el-link span="5" :underline="false" style="margin:0 10px 0 10px">检测结果：</el-link>
                        <template>
                            <el-select size="mini" v-model="itemtype" clearable :placeholder="$t('please_choose')">
                                <el-option
                                        v-for="(item,index) in itemtypeList"
                                        :key="index"
                                        :label="item"
                                        :value="item">
                                </el-option>
                            </el-select>
                        </template>
                        <el-link span="5" :underline="false" style="margin:0 10px 0 30px">{{$t('tb_menu_Startdate1')}}</el-link>
                        <el-date-picker
                                v-model="startTime"
                                size="mini"
                                type="date"
                                style="width: 168px;margin-right: 10px"
                                format="yyyy-MM-dd"
                                value-format="yyyy-MM-dd"

                                :placeholder="$t('tg_choose_date')">
                        </el-date-picker>
                        <el-link span="5" :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_Enddate1')}}</el-link>
                        <el-date-picker
                                v-model="endTime"
                                size="mini"
                                type="date"
                                style="width: 168px;margin-right: 10px"
                                format="yyyy-MM-dd"
                                value-format="yyyy-MM-dd"
                                :placeholder="$t('tg_choose_date')">
                        </el-date-picker>
                        <vxe-button status="success" size="small" :style="self_vxeBtn"
                                    style="width: 100px; margin-left: 10px;"
                                    @click.native.prevent="getMaterialToolDelete">{{$t('btn_strip_original_query')}}
                        </vxe-button>
<!--                    </vxe-form>-->
                </el-col>
            </el-row>
        </div>
        <div class="tms-cont-table"><br/>
            <el-header>材料信息</el-header>
            <vxe-table
                    border
                    stripe
                    resizable
                    auto-resize
                    keep-source
                    ref="xTable"
                    size="mini"
                    :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
                    :data="tableData">
                <vxe-table-column align="center" field="EQP_ID"  :title="$t('frm_item_eqpId')" ></vxe-table-column>
                <vxe-table-column align="center" field="HOLD_CODE"  title="持有编号" ></vxe-table-column>
                <vxe-table-column align="center" field="LOT_ID"  title="批次号" ></vxe-table-column>
                <vxe-table-column align="center" field="ITEM_TYPE"  title="管控类型" ></vxe-table-column>
                <vxe-table-column align="center" field="ITEM_ID"  title="有效寿命" ></vxe-table-column>
                <vxe-table-column align="center" field="EVENT_TIME"  :title="$t('tb_event_time')" ></vxe-table-column>
                <vxe-table-column align="center" field="HOLD_FLAG"  title="检测结果" ></vxe-table-column>
                <vxe-table-column align="center" field="ITEM_TAG"  title="模具标签" ></vxe-table-column>
                <vxe-table-column align="center" field="HOLD_TYPE"  title="管控类型" ></vxe-table-column>
                <vxe-table-column align="center" field="LIFE1"  title="1号腔体寿命" ></vxe-table-column>
                <vxe-table-column align="center" field="LIFE2"  title="2号腔体寿命" ></vxe-table-column>
                <vxe-table-column align="center" field="LIFE3"  title="3号腔体寿命" ></vxe-table-column>
                <vxe-table-column align="center" field="LAST_COUNT"  title="设备显示次数" ></vxe-table-column>
                <vxe-table-column align="center" field="CURR_COUNT"  title="设备使用次数" ></vxe-table-column>
            </vxe-table>
            <vxe-pager
                    :loading="loading"
                    :current-page="tablePage1.currentPage"
                    :page-size="tablePage1.pageSize"
                    :total="tablePage1.totalResult"
                    :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
                    @page-change="handlePageChange1">
            </vxe-pager>
        </div>
    </div>
</template>

<script>
    export default {
        name: "EptMaterialToolDelete",
        data() {
            return {
                loading: false,
                eqpTypeList: [],
                eqpModelList: [],
                eqpList: [],
                facId: '',
                facList: [],
                allEqpType:[],
                allFacId:[],
                allModelId:[],
                allEqpId:[],
                itemtypeList:[],
                eqpType: '',
                modelId: '',
                eqpId: '',
                itemtype: '',
                lotid: '',
                startTime: null,
                endTime: null,
                tableData: [],
                totalPager: 0,
                tablePage1: {
                    currentPage: 1,
                    pageSize: 15,
                    totalResult: 0
                },
                data_type:1,
                report_size:8,
                report_week:true,
                report_month:true,
                pickerOptions: {
                    shortcuts: [{
                        text: this.$t('tb_menu_Lastweek'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
                            picker.$emit('pick', [start, end]);
                        }
                    }, {
                        text: this.$t('tb_menu_Lastmonth'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
                            picker.$emit('pick', [start, end]);
                        }
                    }, {
                        text: this.$t('tb_menu_Lastthreemonths'),
                        onClick(picker) {
                            const end = new Date();
                            const start = new Date();
                            start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
                            picker.$emit('pick', [start, end]);
                        }
                    }]
                },
                self_vxeBtn: {
                    height: "33px"
                },
                ifSearch:false,
                date_range: [],
            };
        },
        methods: {
            cmbEqpType_RowSelected(key1, key2) {

            },
            cmbModelId_RowSelected(key1, key2) {

            },
            getMaterialToolDelete(){

            },
            handlePageChange1 ({ currentPage, pageSize }) {
                this.tablePage1.currentPage = currentPage
                this.tablePage1.pageSize = pageSize
                this.getTable()
            },
        }
    }
</script>

<style lang="scss" scoped>
    .el-header, .el-footer {
        background-color: #B3C0D1;
        color: #333;
        height: 40px !important;
        line-height: 40px;
    }
</style>