<template>
    <!-- Strip履历弹框 -->
    <vxe-modal v-model="isShow" :title="$t('mu_striphist')" width="80%" :height="modalHeight" resize
        :loading="loading" @close="modelClose">
        <el-container>
            <el-aside style="width:180px;">
                <!-- 左侧基板列表 -->
                <div style="width: 180px;height: 100%;float: left">
                    <vxe-table show-overflow keep-source ref="xTableGrid" highlight-current-row :auto-resize="true"
                        :data="stripDatas" @cell-click="handleStripidSelected" :scroll-y="{ gt: -1 }">
                        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')"
                            width="200"></vxe-table-column>
                    </vxe-table>
                </div>
            </el-aside>
            <el-main>
                <stripmap-hist :ww="ww" :hh="hh" :gap="gap" :stripMapDatas="stripMapDatas"
                    :total="totalResult"></stripmap-hist>
            </el-main>

        </el-container>

    </vxe-modal>
</template>

<script>
import stripMapHist from "@/component/VstripHistWithPage.vue";
export default {
    name: 'stripMapHistModel',
    components: {
        "stripmap-hist": stripMapHist,
    },
    props: {
        modalWidth: {            //弹框宽度
            type: Number,
            default: 600
        },
        modalHeight: {           //弹框高度
            type: Number,
            default: 500
        },
        ww: {                    //单元格宽度
            type: Number,
            default: 20,
        },
        hh: {                    //单元格高度
            type: Number,
            default: 20,
        },
        gap: {                   //单元格间隔
            type: Number,
            default: 2,
        }
    },
    data() {
        return {
            stripDatas: [],      //基板基本数据集合
            stripMapDatas: [],   //基板映射数据集合
            isShow: false,       //是否显示
            totalResult: 0,
            loading: false,
        }
    },
    methods: {
        //显示弹框
        async showModel(parm) {
            this.isShow = true;
            this.$nextTick(async () => {
                this.loading = true;
                await this.getStripDatas(parm);
                await this.getStripMapDatas(parm);
            });

        },
        //获取基板数据
        async getStripDatas(parm) {
            this.$api.StripMap.QueryStripIDListByLot(parm).then((res) => {
                if (res.data.IsOk) {
                    this.stripDatas = res.data.list;

                }
            });
        },
        //获取基板映射数据
        async getStripMapDatas(parm) {
            this.loading = true;
            this.$api.StripMap.QueryStripMapHistByStripID(parm).then((res) => {
                if (res.data.IsOk) {
                    this.stripMapDatas = res.data.list.map((item) => {
                        return {
                            stripId: item.StripMap.STRIP_ID,
                            eqpId: item.StripMap.EQP_ID,
                            modelId: item.StripMap.MODEL_ID,
                            eqpType: item.StripMap.EQP_TYPE,
                            eventName: item.StripMap.EVENT_NAME,
                            eventTime: item.StripMap.EVENT_TIME,
                            eventUser: item.StripMap.EVENT_USER,
                            cellGrades: item.StripMap.CELL_GRADES,
                            row: item.StripMap.ROWS,
                            column: item.StripMap.COLUMNS,
                            block: item.StripMap.BLOCK,
                            goodCode: "",
                            dummyCode: "",
                            rejectCode: "",
                            nodieCode: "",
                            xoutCode: "",
                            colormapping: item.colormapping,
                        };
                    });
                    this.totalResult = this.stripMapDatas.length;//该基板编号总共有多少条对应的历史记录
                    this.$nextTick(() => {
                        this.reInit();
                        this.loading = false;
                    });
                }
            });
        },
        //双击strip履历弹框中基板列表数据触发
        async handleStripidSelected({ row }) {
            this.stripMapDatas = [];
            let parm = {
                STRIP_ID: row.STRIP_ID,
                LOT_ID: row.LOT_ID,
            };
            await this.getStripMapDatas(parm);
        },

        //重新初始化
        reInit() {
            this.$nextTick(() => {
                // this.$refs.stripMapHis.destoryApp();
                // this.$refs.stripMapView.loadStrip();
                // this.$refs.stripMapHis.initPixi();
            });
        },
        modelClose() {
            this.$emit('modelClose');
        }
    },
    destroyed() {
        // this.$refs.stripMapHis.destoryApp();
    }
}
</script>

<style scoped lang="scss">
/deep/ .vxe-table--render-default .vxe-body--row.row--current{
    background-color: #409eff;
    color: #fff;
}

</style>