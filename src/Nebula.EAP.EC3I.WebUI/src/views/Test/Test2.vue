<template>
    <div class="dashboard-container">
        <div class="dashboard-text">name: {{ this.$route.meta.title }}</div>

        <vxe-grid
                border
                resizable
                tree-config
                keep-source
                ref="xGrid"
                :toolbar="{id: 'toolbar_demo_1', refresh: true, export: true, zoom: true}"
                :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                :proxy-config="tableProxy">
            <vxe-table-column field="MENU_ID" title="ID" tree-node></vxe-table-column>
            <vxe-table-column field="INDEX" title="序号" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="NAME" title="显示名称" :edit-render="{name: 'input'  }"></vxe-table-column>
            <vxe-table-column field="URL" title="地址" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="ICON" align="center" title="图标" :edit-render="{name: 'icon'}"></vxe-table-column>
            <vxe-table-column field="PARENT_ID" title="父菜单ID" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="REMARKS" title="备注" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="PERMISSION_ID" title="本页API" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column :title="$t('btn_action')">
                <template v-slot="{ row }">
                    <template v-if="$refs.xGrid.isActiveByRow(row)">
                        <vxe-button @click="saveRowEvent(row)">{{$t('frm_item_strip_edit_save')}}</vxe-button>
                        <vxe-button @click="cancelRowEvent(row)">{{$t('btn_cancel')}}</vxe-button>
                    </template>
                    <template v-else>
                        <vxe-button @click="$refs.xGrid.setActiveRow(row)">编辑</vxe-button>
                    </template>
                </template>
            </vxe-table-column>
        </vxe-grid>
    </div>
</template>


<script>


    export default {
        data() {
            return {
                loading: false,
                tableProxy: {
                    ajax: {
                        // 处理树结构转换
                        query: () => {
                            return this.$api.getAllMenu().then(res => {
                                let a = this.$utils.toArrayTree(res.data, {key: 'MENU_ID', parentKey: 'PARENT_ID', children: 'children', sortKey: 'INDEX'})
                                //console.log(res.data, a)
                                return a;
                            })
                        }
                    }
                }
            }
        },
        created() {
        },
        methods: {
            saveRowEvent(row) {
                let xGrid = this.$refs.xGrid;
                xGrid.clearActived().then(() => this.$api.saveMenu(row).catch((e) => {
                    xGrid.setActiveRow(row)
                    console.error("保存失败", data.row)
                }))
            },
            cancelRowEvent(row) {
                let xGrid = this.$refs.xGrid;
                xGrid.clearActived().then(() => xGrid.revertData(row))
            }
        }
    }

</script>

<style lang="scss" scoped>
    .dashboard {
        &-container {
            margin: 30px;
        }

        &-text {
            font-size: 30px;
            line-height: 46px;
        }
    }
</style>
