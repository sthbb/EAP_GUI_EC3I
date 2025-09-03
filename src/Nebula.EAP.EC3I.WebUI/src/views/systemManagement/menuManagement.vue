<template>
    <div>
        <vxe-toolbar :refresh="{query: reload}"  custom style="background: #fff;padding: 0 5px;">
            <template v-slot:buttons>
                <vxe-button @click="$refs.xTree.setAllTreeExpansion(true)" icon="fa fa-angle-double-down">{{$t('a_tree_all_expansion')}}</vxe-button>
                <vxe-button @click="$refs.xTree.clearTreeExpand()" icon="fa fa-angle-double-up">{{$t('a_clear_tree_expand')}}</vxe-button>
            </template> 
            <template #tools>
                <vxe-button @click="insertEvent" icon="fa fa-plus" style="margin-right: 10px">{{$t('a_add')}}</vxe-button>
            </template>
        </vxe-toolbar>

        <vxe-table id="menuManagementTable"
                border
                resizable
                keep-source
                ref="xTree"
                highlight-hover-row
                :height="menuTableHight"
                :tree-config="{children: 'children'}"
                :export-config="tableExport"
                :custom-config="{storage:true}"                
                :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
                :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                :data="treeData">
            <vxe-table-column field="MENU_ID" :title="$t('tb_menu_id')" tree-node></vxe-table-column>
            <vxe-table-column field="MENU_TYPE" :title="$t('tb_menu_type')" 
                :edit-render="{name: '$select', options: menuTypeOptions, props: {clearable: false}}">
            </vxe-table-column>
            <vxe-table-column field="VIEW_TYPE" :title="$t('tb_view_type')" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="INDEX" :title="$t('tb_menu_index')" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="NAME" :title="$t('tb_menu_name')" :edit-render="{name: 'input'  }"></vxe-table-column>
            <vxe-table-column field="I18N_KEY" :title="$t('tb_menu_i18nkey')" :edit-render="{name: 'input'  }"></vxe-table-column>
            <vxe-table-column field="URL" :title="$t('tb_menu_url')" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="VIEW_URL" :title="$t('tb_menu_view')" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="FORM_NAME" :title="$t('tb_menu_winfrom_name')" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="ICON" :title="$t('tb_menu_icon')" :edit-render="{name: 'icon'}" align="center"></vxe-table-column>
            <vxe-table-column field="PARENT_ID" :title="$t('tb_menu_parent')" :edit-render="{name: 'input', props: {type: 'integer'}}"></vxe-table-column>
            <vxe-table-column field="REMARKS" :title="$t('tb_menu_remarks')" :edit-render="{name: 'input'}"></vxe-table-column>
            <vxe-table-column field="IS_SHOW" :title="$t('tb_menu_is_show')" align="center" width="100" :edit-render="{name: 'switch',disabled:true}"></vxe-table-column>
            <vxe-table-column :title="$t('a_action')" width="120" align="center" fixed="right">
                <template v-slot="{ row }">
                    <template v-if="$refs.xTree.isActiveByRow(row)">
                        <vxe-button status="success" size='mini' icon="fa fa-check" @click="save(row)"></vxe-button>
                        <vxe-button status="danger" size='mini' icon="fa fa-remove" @click="cancelRowEvent(row)"></vxe-button>
                    </template>
                    <template v-else>
                        <vxe-button type="text"  icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xTree.setActiveRow(row)"></vxe-button>
                        <vxe-button type="text" status="danger" icon="fa fa-trash" :title="$t('btn_del')" @click="DelMenu(row)"></vxe-button>
                    </template>
                    
                </template>
            </vxe-table-column>
        </vxe-table>
    </div>
</template>

<script>
    import el from "element-ui";

    export default {
        data() {
            return {
                loading: false,
                treeData: [],
                menuTableHight:window.innerHeight-177,
                tableExport: {
                    // 默认选中类型
                    type: 'csv',
                    // 自定义类型
                    types: ['csv', 'html', 'xml', 'txt']
                },
                menuTypeOptions:[],
                showMenuType:''
            }
        },
        created() {
            this.getMenuType()
            this.getTree()
        },
        methods: {
            getMenuType() {
                this.loading = true;    
                this.$api.systemManagement.getMenuType().then(result => {
                    if (result) {
                        this.menuTypeOptions = result.data.MENU_TYPE
                        this.showMenuType = result.data.SHOW_MENU_TYPE
                        this.loading = false
                    }
                }).catch(function (error) {
                    console.log(error)
                    this.loading = false
                });
            },
            getTree() {
                this.$api.systemManagement.getAllMenu().then(res => {
                    this.treeData = this.$utils.toArrayTree(res.data, {
                        key: 'MENU_ID', 
                        parentKey: 'PARENT_ID', 
                        children: 'children', 
                        sortKey: 'INDEX'
                    })
                })
            },
            save(row) {
                this.$refs.xTree.clearActived().then(() => {
                    row.MENU_ID = Number(row.MENU_ID);
                    row.PARENT_ID = Number(row.PARENT_ID);
                    if (isNaN(row.MENU_ID)) {
                        // this.$show.savefailed("菜单编号必须为数字！");
                        el.Notification.warning({
                            title: this.$t('Warning'),
                            message: this.$t('Menu_Numbers_Require'),
                            position: 'bottom-right'
                        });
                        return;
                    }
                    if (isNaN(row.PARENT_ID)) {
                        // this.$show.savefailed("上级菜单必须为数字！");
                        el.Notification.warning({
                            title: this.$t('Warning'),
                            message: this.$t('parent_menu_Require'),
                            position: 'bottom-right'
                        });
                        return;
                    }
                    this.$api.systemManagement.saveMenu(row)
                        .then(() => {
                            this.reload()
                            // this.$show.saveSuccess();
                            el.Notification.success({
                                title: this.$t('notice'),
                                message: this.$t('a_exec_success'),
                                position: 'bottom-right'
                            });
                        })
                        .catch((e) => {
                            el.Notification.error({
                                title: this.$t('a_error'),
                                message: this.$t('a_exec_failed'),
                                position: 'bottom-right'
                            });
                            // this.$show.savefailed();
                            console.error("保存失败")
                        })
                })
            },
            DelMenu(row) {
                if (row.MENU_ID == 0) {
                    this.cancelRowEvent(row);
                    return;
                }
                if (row.children.length > 0) {
                    // this.$show.openWarning("该菜单存在子菜单，不可以删除！");
                    el.Notification.warning({
                        title: this.$t('Warning'),
                        message: this.$t('Pmenu_cannot_be_deleted'),
                        position: 'bottom-right'
                    });
                    return;
                }
                row.MENU_ID = Number(row.MENU_ID);
                if (isNaN(row.MENU_ID)) {
                    // this.$show.savefailed("菜单编号必须为数字！");
                    el.Notification.warning({
                        title: this.$t('Warning'),
                        message: this.$t('Menu_Numbers_Require'),
                        position: 'bottom-right'
                    });
                    return;
                }

                this.$confirm(this.$t('confirm_del')+"：" + row.NAME + "?", this.$t('notice'), {
                    confirmButtonText: this.$t('confirm'),
                    cancelButtonText: this.$t('a_cancel'),
                    type: 'warning',
                }).then(() => {
                    this.$refs.xTree.clearActived().then(() => {
                        this.$api.systemManagement.DelMenu(row)
                            .then(() => {
                                this.reload()
                                // this.$show.openSuccess("删除成功！");
                                el.Notification.success({
                                    title: this.$t('notice'),
                                    message: this.$t('a_exec_success'),
                                    position: 'bottom-right'
                                });
                            })
                            .catch((e) => {
                                // this.$show.openFailed("删除失败!");
                                el.Notification.error({
                                    title: this.$t('a_error'),
                                    message: this.$t('a_exec_failed'),
                                    position: 'bottom-right'
                                });
                                console.error("删除失败");
                            })
                    })
                })

            },
            cancelRowEvent(row) {
                const xTree = this.$refs.xTree;
                xTree.clearActived().then(() => {
                    if (Number(row.MENU_ID) == 0) {
                        this.treeData.shift();
                    }
                    // 还原行数据
                    xTree.revertData(row)
                })
            },
            insertEvent() {
                let hasPublic = this.menuTypeOptions.some(e=>e.value=="PUBLIC")
                //let hasPublic = this.menuTypeOptions.includes("PUBLIC")
                const xTree = this.$refs.xTree
                xTree.createRow({
                    MENU_ID: '',
                    MENU_TYPE: hasPublic?"PUBLIC":this.menuTypeOptions[0].value,
                    PARENT_ID: 0,
                    isNew: true,
                    VIEW_TYPE: "MENU"
                }).then(newRow => {
                    // 插入到第一行
                    this.treeData.unshift(newRow)
                    xTree.syncData().then(() => xTree.setActiveRow(newRow))
                })
            },
            reload() {
                // 清除所有状态
                this.$refs.xTree.clearAll()
                return this.getTree()
            },
        },
        mounted() {
            window.onresize=()=>{
                this.menuTableHight=window.innerHeight-177;
            }
        }
    }
</script>

<style scoped>

</style>