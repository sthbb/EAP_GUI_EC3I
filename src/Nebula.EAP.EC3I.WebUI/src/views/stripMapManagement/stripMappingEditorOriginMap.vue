<template>
    <!-- strip来料修改 -->
    <div>
        <el-container>
            <el-header>
                <vxe-form>
                    <vxe-form-item :title="$t('tb_strip_dieTrace_substrateId')" title-width="90" title-align="right">
                        <vxe-input v-model="substrateID" :placeholder="$t('title_strip_edit_07')"></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item>
                        <template #default>
                            <vxe-button status="primary" :content="$t('btn_query')" @click="queryStripMapEdit">
                            </vxe-button>
                        </template>
                    </vxe-form-item>
                </vxe-form>
                <el-row style="padding:5px">
                    <el-col :span="17">
                        <template #default>
                            Defect Code
                            <vxe-select v-model="defectCode">
                                <vxe-option v-for="(item, index) in defectedList" :key="index" :label="item.label"
                                    :value="item.value"></vxe-option>
                            </vxe-select>

                            <vxe-button type="button" status="primary" icon="fa fa-edit"
                                :content="$t('frm_item_strip_edit_mdf')" @click="ConfigUpdate"></vxe-button>
                            <vxe-button type="button" status="danger" icon="fa fa-edit"
                                :content="$t('frm_item_strip_edit_mdfAll')" @click="ConfigUpdateAll"></vxe-button>
                            <vxe-button type="button" status="info" icon="fa fa-repeat"
                                :content="$t('frm_item_strip_edit_restore')" @click="ConfigRestore"></vxe-button>
                            <vxe-button type="button" status="success" icon="fa fa-save"
                                :content="$t('frm_item_strip_edit_save')" @click="ConfigSave"></vxe-button>
                        </template>
                    </el-col>
                    <el-col :span="7">
                        <div style="float:right;padding-right: 10px;">
                            <span class="legend dummy-legend">DUMMY</span>
                            <span class="legend reject-legend">REJECT</span>
                            <span class="legend x-out-legend">X-OUT</span>
                        </div>
                    </el-col>
                </el-row>
            </el-header>

            <el-main style="margin-top:20px">
                <v-stripmap id="stripmap" ref="stripMapView" :stripmapdata="stripdata" :interactive="interactive"
                    :buttonMode="buttonMode" @handleSaveStrip="handleSaveStrip" :ww="ww" :hh="hh" :gap="gap"
                    :isShowLoacation="true" :isOffSetOne="true" :isTrace="true" :isFrameSelection="true">
                </v-stripmap>
            </el-main>

        </el-container>


    </div>
</template>
  
<script>
import drawMap from "@/component/xstrip/strip.vue";
export default ({
    components: {
        "v-stripmap": drawMap,
    },
    data() {
        return {
            substrateID: 'S115492543-01-09',//来料基板编号
            defectCode: '',
            defectCodeList: [],
            ww: 20,
            hh: 20,
            gap: 2,
            stripdata: {
                stripid: "",
                cellGrades: "",
                row: 0,
                column: 0,
                block: 0,
                goodCode: "",
                dummyCode: "",
                colormapping: {},
            },
            interactive: true,
            buttonMode: false,
            defectedList: [{ label: "DUMMY", value: '0' }, { label: "REJECT", value: 'R' }, { label: "X-OUT", value: '1' }], //参考EES Defect Code写死 
            colorMapping: { 0: "FFFF00", 1: "0000FF", R: "FF0000" },
            stripOtherData: { //用于接收查询出来的strip信息，便于提供保存所需的参数
                CURR_PASS: "",
                TOTAL_PASS: "",
                EQP_ID: "",
                ORIG_LOCATION: "",
                CELL_STATES: "",
                FILE_NAME: ""
            }
        }
    },
    methods: {
        //根据来料基板编号查询
        queryStripMapEdit() {
            //判断输入的来料基板编号格式是否正确
            // if (this.substrateID.length != 18 || this.substrateID.indexOf("-") < 0 || this.substrateID.split("-")[0].length != 15 || this.substrateID.split("-")[1].length != 2) {
            //     this.$show.openWarning(this.$t('Strip_Edit_Message_03'));
            //     return;
            // }
            if (this.substrateID.length == 0) {
                this.$show.openWarning(this.$t('title_strip_edit_07'));
                return;
            }
            this.clearStripInfo();
            this.$api.StripMap.GetStripMapByStripId(this.substrateID, null, null).then((res) => {

                const { data } = res;
                //判断输入的来料基板号是不是来料基板号（来料基板号的设备编号字段中应该没有数据）
                // if ("EQP_ID" in data.map[0]) {
                //     this.$show.openWarning(this.$t('alert_strip_map_editOriginMap_01'));
                //     return;
                // }
                if (data.recordsTotal != 0) {
                    this.stripdata = {
                        stripid: data.map[0].STRIP_ID,
                        cellGrades: data.map[0].CELL_GRADES,
                        row: data.map[0].ROWS,
                        column: data.map[0].COLUMNS,
                        block: data.map[0].BLOCK,
                        colormapping: this.colorMapping,
                    };
                    this.stripOtherData = {
                        CURR_PASS: data.map[0].CURR_PASS,
                        TOTAL_PASS: data.map[0].TOTAL_PASS,
                        EQP_ID: data.map[0].EQP_ID,
                        ORIG_LOCATION: data.map[0].ORIG_LOCATION,
                        CELL_STATES: data.map[0].CELL_STATES,
                        FILE_NAME: data.map[0].FILE_NAME
                    }
                } else if (data.recordsTotal == 0) {
                    this.$show.not_find_data();
                }
            })
        },
        //单个修改
        ConfigUpdate() {
            //如果DefectCode为空 则不能修改
            if (!this.defectCode) {
                this.$show.openWarning(this.$t('alert_strip_view_multi_03'));
                return;
            }
            this.$refs.stripMapView.ConfigUpdate(this.defectCode);
        },
        //全部修改
        ConfigUpdateAll() {
            //如果DefectCode为空 则不能修改
            if (!this.defectCode) {
                this.$show.openWarning(this.$t('alert_strip_view_multi_03'));
                return;
            }
            this.$refs.stripMapView.ConfigUpdateAll(this.defectCode);
        },
        //还原
        ConfigRestore() {
            this.$refs.stripMapView.ConfigRestore();
        },
        //保存
        ConfigSave() {
            this.$refs.stripMapView.ConfigSave();

        },
        //修改基板块的状态
        handleSaveStrip(val) {
            this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
                //'确认修改？'
                if (type === "confirm") {
                    let parm = {
                        STRIP_ID: this.substrateID,
                        CELL_GRADES: val,
                        EVENT_USER: this.$storage.user.get().user_id,
                        CURR_PASS: this.stripOtherData.CURR_PASS,
                        TOTAL_PASS: this.stripOtherData.TOTAL_PASS,
                        EQP_ID: this.stripOtherData.EQP_ID,
                        ROWS: this.stripdata.row,
                        COLUMNS: this.stripdata.column,
                        BLOCK: this.stripdata.block,
                        CELL_STATES: this.stripdata.CELL_STATES,
                        FILE_NAME: this.stripdata.FILE_NAME
                    };
                    this.$api.StripMap.UpdateStripMapByFileName(parm).then((result) => {
                        if (result) {
                            if (result.data.IsOk) {
                                this.$show.execSuccess();
                                this.queryStripMapEdit();
                            } else {
                                this.$show.openFailed(result.data.Msg);
                            }
                        }
                    });
                }
            });
        },
        //清除基板的信息
        clearStripInfo() {
            this.stripdata = {
                stripid: "",
                cellGrades: "",
                row: 0,
                column: 0,
                block: 0,
                goodCode: "",
                dummyCode: "",
                colormapping: {},
            };
        }
    }
})
</script>
  
<style lang="scss" scoped>
.el-row {
    background-color: white;
}

.legend {
    display: inline-block;
    text-align: center;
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

.el-container .el-header {
    padding: 0;
}
</style>