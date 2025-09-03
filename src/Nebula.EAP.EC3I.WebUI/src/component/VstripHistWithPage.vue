<template>
    <el-container>
        <el-main>
            <!-- 基板图 -->
            <stripmap-hist ref="stripMapHis"
                :stripmapdataList="stripMapDatas.slice((tablePage.currentPage - 1) * tablePage.pageSize, tablePage.currentPage * tablePage.pageSize)"
                :ww="ww" :hh="hh" :gap="gap" :isShowLoacation="true" :isOffSetOne="true" :isShowStripDetail="true"
                :interactive="true" :isTrace="true" :isPrint="true">
            </stripmap-hist>
        </el-main>
        <el-footer>
            <vxe-pager icon-prev-page="fa fa-angle-left" icon-jump-prev="fa fa-angle-double-left"
                icon-jump-next="fa fa-angle-double-right" icon-next-page="fa fa-angle-right"
                icon-jump-more="fa fa-ellipsis-h" :current-page="tablePage.currentPage" :page-size="tablePage.pageSize"
                :total="total" :page-sizes="pageSizes" :layouts="[
                    'PrevPage',
                    'JumpNumber',
                    'NextPage',
                    'FullJump',
                    'Sizes',
                    'Total',
                ]" style="background: #fff" @page-change="handlePageChange">
            </vxe-pager>
        </el-footer>
    </el-container>
</template>

<script>
import stripMapHist from "@/component/xstrip/stripHist.vue";
export default ({
    name: 'stripMapHistWithPage',
    components: {
        "stripmap-hist": stripMapHist,
    },
    props: {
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
        },
        stripMapDatas: { //基板映射数据集合
            type: Array,
            default: [],
        },
        total: {        // //该基板编号总共有多少条对应的历史记录
            type: Number,
            default: 0,
        }
    },
    data() {
        return {
            tablePage: {
                currentPage: 1,
                pageSize: 5,
                totalResult: 0,
            },
            pageSizes: [5, 10, 20, 30],
        }
    },
    methods: {
        //分页操作
        handlePageChange(pageObj) {
            this.tablePage.currentPage = pageObj.currentPage;
            this.tablePage.pageSize = pageObj.pageSize;
        },
        //打印svg
        printSvg() {
            this.$refs.stripMapHis.printSvg();
        }
    }
})
</script>
