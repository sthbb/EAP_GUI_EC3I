<template>
    <div>
        <!-- smtDie元件追溯 -->
        <el-row style="background: #fff">
            <el-col :span="20">
                <vxe-form :data="formData">
                    <vxe-form-item :title="$t('frm_trace_stripid')">
                        <vxe-input v-model="formData.stripId"></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item title="X">
                        <vxe-input v-model="formData.row" class="width_100"></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item title="Y">
                        <vxe-input v-model="formData.column" class="width_100"></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('MatInfo')">
                        <vxe-select v-model="formData.material" class="width_100">
                            <vxe-option v-for="(item, index) in materialList" :key="index" :value="item.value"
                                :label="item.label"></vxe-option>
                        </vxe-select>
                        <vxe-input v-model="formData.materialInfo" :placeholder="$t('plh_Input_materialInfo')">
                        </vxe-input>
                    </vxe-form-item>
                </vxe-form>
            </el-col>
            <el-col :span="2">
                <vxe-toolbar ref="xToolbar" custom style="position: absolute;bottom: 0;right: 10px;">
                    <template v-slot:tools>
                        <vxe-button @click="serchEvent" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
                        <vxe-button @click="getExportData" icon="fa fa-share">{{ $t("btn_strip_dieTrace_export") }}
                        </vxe-button>
                    </template>
                </vxe-toolbar>
            </el-col>
        </el-row>
        <el-row>
            <el-col :span="24">
                <vxe-table :data="tableData" ref="xTable" border :height="tableHeight" highlight-hover-row resizable
                    align="center" :column-config="{ minWidth: 100 }">
                    <vxe-table-column :title="$t('tb_menu_index')" type="seq" width="60"> </vxe-table-column>
                    <vxe-table-column :title="$t('SN_Label')" field="SN" width="170"></vxe-table-column>
                    <vxe-table-column :title="$t('X')" field="ROW" width="60"></vxe-table-column>
                    <vxe-table-column :title="$t('Y')" field="COLUMN" width="60"></vxe-table-column>
                    <vxe-table-column :title="$t('DIEID_Label')" field="DIEID" width="160"></vxe-table-column>
                    <vxe-table-column :title="$t('LINE_NAME_Label')" field="LINE_NAME"></vxe-table-column>
                    <vxe-table-column :title="$t('UNIT_LOCATION_Label')" field="UNIT_LOCATION">
                    </vxe-table-column>
                    <vxe-table-column :title="$t('NODE_Label')" field="NODE"></vxe-table-column>
                    <vxe-table-column :title="$t('GANTRY_ID_Label')" field="GANTRY_ID"></vxe-table-column>
                    <vxe-table-column :title="$t('FEEDER_SEAT_Label')" field="FEEDER_SEAT"></vxe-table-column>
                    <vxe-table-column :title="$t('MATER_LOT_Label')" field="MATER_LOT" width="175"></vxe-table-column>
                    <vxe-table-column :title="$t('MATER_CODE_Label')" field="MATER_CODE" width="160"></vxe-table-column>
                    <vxe-table-column :title="$t('MATER_SPEC_Label')" field="MATER_SPEC" width="150"></vxe-table-column>
                    <vxe-table-column :title="$t('MATER_PN_Label')" field="MATER_PN" width="160"></vxe-table-column>
                    <vxe-table-column :title="$t('MATER_VALIDITY_Label')" field="MATER_VALIDITY" width="150">
                    </vxe-table-column>
                    <vxe-table-column :title="$t('SUPPLIER_CODING_Label')" field="SUPPLIER_CODING" width="120">
                    </vxe-table-column>
                    <vxe-table-column :title="$t('MATER_QTY_Label')" field="MATER_QTY"></vxe-table-column>
                    <vxe-table-column :title="$t('SUPPLY_OP_Label')" field="SUPPLY_OP"></vxe-table-column>
                    <vxe-table-column :title="$t('COMPLETION_TIME_Label')" field="COMPLETION_TIME" width="160">
                    </vxe-table-column>
                    <vxe-table-column :title="$t('DP_NUMBER_Label')" field="DP_NUMBER"></vxe-table-column>
                    <vxe-table-column :title="$t('NOZLE_TYPE_Label')" field="NOZLE_TYPE"></vxe-table-column>
                </vxe-table>
                <vxe-pager :current-page="tablePage.currentPage" :page-size="tablePage.pageSize"
                    :total="tablePage.totalResult" :layouts="[
                        'PrevPage',
                        'JumpNumber',
                        'NextPage',
                        'FullJump',
                        'Sizes',
                        'Total',
                    ]" @page-change="handlePageChange">
                </vxe-pager>
            </el-col>
        </el-row>
    </div>
</template>

<script>
export default {
    data() {
        return {
            formData: {
                stripId: 'AHX2219M026.003-08',
                row: '',
                column: '',
                material: '',
                materialInfo: '',
            },
            materialList: [
                { value: '', label: '' },
                { value: '批号', label: '批号' },
                { value: '编码', label: '编码' },
                { value: '料号', label: '料号' },
                { value: '供应商编码', label: '供应商编码' },
            ],
            tableData: [],
            tableHeight: window.innerHeight - 220,
            tablePage: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
        }
    },
    mounted() {
        window.onresize = () => {
            this.tableHeight = window.innerHeight - 220
        }
    },
    methods: {
        serchEvent() {
            let stripID = this.formData.stripId
            if (!stripID) {
                this.$show.openWarning(this.$t('alert_stripXML_Message_01'));
                return;
            }
            //判断输入的基板编号格式是否正确
            if (stripID.length != 18 || stripID.indexOf("-") < 0 || stripID.split("-")[0].length != 15 || stripID.split("-")[1].length != 2) {
                this.$show.openWarning(this.$t('Strip_Edit_Message_03'));
                return;
            }
            //判断如果物料信息不为空 则对应的物料信息输入框的数据为必填的 
            if (this.formData.material !== "" && (this.formData.materialInfo).replace(/\s*/g, "").length == 0) {
                this.$show.openWarning(this.$t('plh_Input_materialInfo'));
                return;
            }
            this.$api.StripMap.GetSmtDieTraceList(this.formData, this.tablePage.currentPage, this.tablePage.pageSize).then((res) => {
                const { data } = res;
                if (data.IsOk) {
                    this.tableData = data.list;
                    this.tablePage.totalResult = data.total;
                    this.$show.openSuccess(data.Msg);
                } else {
                    this.$show.openFailed(data.Msg);
                }
            })
        },
        handlePageChange({ currentPage, pageSize }) {
            this.tablePage.currentPage = currentPage;
            this.tablePage.pageSize = pageSize;
            this.serchEvent();
        },
        //导出数据
        getExportData() {
            this.$api.StripMap.ExportSmtDieTraceList(this.formData, this.tablePage.currentPage, this.tablePage.pageSize).then((res) => {
                const { data } = res;
                if (data.IsOk) {
                    this.$refs.xTable.exportData({
                        type: 'csv',
                        data: data.list
                    });
                } else {
                    this.$show.openFailed(data.Msg);
                }
            })

        }
    }
}
</script>

<style scoped lang="scss">
.width_100 {
    width: 100px;
}
</style>