<template>
    <el-container class="recipe-approve-container">
        <el-header class="recipe-approve-header">
            <vxe-form :data="formDataRecipeLock">
                <el-row class="rowRowHeight">
                    <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_eqpType')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.EqpType" placeholder="ALL"
                                    @change="eqpTypeChangedEvent">
                            <vxe-option v-for="eqpType in eqpTypeList" :key="eqpType.value" :value="eqpType.value"
                                        :label="eqpType.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_modelId')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.ModelId" placeholder="ALL"
                                    @change="modelIdChangedEvent">
                            <vxe-option v-for="modelId in modelIdList" :key="modelId.value" :value="modelId.value"
                                        :label="modelId.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item class="vxe-frm-item-wideMax" :title="$t('frm_item_recipe_download_recipeIds')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.RecipeId" placeholder="ALL"
                                    @change="recipeIdChangeEvent">
                            <vxe-option v-for="recipeId in recipeIdList" :key="recipeId.value" :value="recipeId.value"
                                        :label="recipeId.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_download_prodType')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.ProdType" placeholder="ALL">
                            <vxe-option v-for="prodType in prodTypeList" :key="prodType.value" :value="prodType.value"
                                        :label="prodType.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                </el-row>
                <el-row>
                    <vxe-form-item class="vxe-frm-item"
                                   :title="formDataRecipeLock.RecipeType=='3'?$t('frm_item_recipe_approve_unitRecipeState'):$t('frm_item_recipe_approve_motherRecipeState')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.RecipeState" placeholder="ALL">
                            <vxe-option v-for="recipeState in recipeStates" :key="recipeState.value" :value="recipeState.value"
                                        :label="recipeState.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item class="vxe-frm-item"
                                   :title="formDataRecipeLock.RecipeType=='3'?$t('frm_item_recipe_approve_unitRecipeVer'):$t('frm_item_recipe_approve_motherRecipeVer')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.RecipeVer" placeholder="ALL">
                            <vxe-option v-for="recipeVer in recipeVers" :key="recipeVer.value" :value="recipeVer.value"
                                        :label="recipeVer.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_approve_recipeType')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.RecipeType" placeholder="ALL"
                                    @change="recipeTypeChangeEvent">
                            <vxe-option v-for="recipeType in recipeTypes" :key="recipeType.value" :value="recipeType.value"
                                        :label="recipeType.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item v-if="formDataRecipeLock.RecipeType=='1'" class="vxe-frm-item"
                                   :title="$t('frm_item_recipe_approve_recipeType')" v-show="false">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.EqpId" placeholder="ALL" v-show="false">
                            <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                                        :label="eqpId.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item v-else-if="formDataRecipeLock.RecipeType=='2'" class="vxe-frm-item"
                                   :title="$t('frm_item_recipe_approve_unitRecipeState')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.UnitRecipeState" placeholder="ALL">
                            <vxe-option v-for="recipeState in recipeStates" :key="recipeState.value" :value="recipeState.value"
                                        :label="recipeState.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item v-else-if="formDataRecipeLock.RecipeType=='3'" class="vxe-frm-item"
                                   :title="$t('frm_item_recipe_approve_unitEqpId')">
                        <vxe-select class="content-input" v-model="formDataRecipeLock.EqpId" placeholder="ALL">
                            <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                                        :label="eqpId.label"></vxe-option>
                        </vxe-select>
                    </vxe-form-item>
                    <vxe-form-item class="vxe-frm-item">
                        <template v-slot>
                            <vxe-button type="button" status="primary" :content="$t('btn_recipe_download_query')"
                                        @click="queryRecipeApprove"></vxe-button>
                        </template>
                    </vxe-form-item>
                </el-row>
            </vxe-form>
        </el-header>


            <vxe-table
                    border
                    show-overflow
                    highlight-hover-row
                    highlight-current-row
                    resizable
                    keep-source
                    :auto-resize="true"
                    ref="xTableRecipeDraft"
                    style="width: 100%"
                    :loading="loading"
                    :height="tableHeight"
                    :data="tableDataRecipeDraft"
                    :scroll-y="{gt: -1}"
                    :edit-config="{trigger: 'manual', mode: 'row'}">
                <vxe-table-column field="RECIPE_ID" :title="$t('frm_item_recipe_download_recipeId')"
                                  width="330"></vxe-table-column>
                <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipe_download_recipeVer')"
                                  width="120"></vxe-table-column>
                <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipe_download_recipeState')"
                                  width="120" :edit-render="{name: '$select', options: stateList}"></vxe-table-column>
                <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('frm_item_recipe_download_uploadEqpId')"
                                  width="120"></vxe-table-column>
                <vxe-table-column field="MODEL_ID" :title="$t('frm_item_recipe_download_modelId')"
                                  width="120"></vxe-table-column>
                <vxe-table-column field="EQP_ID" :title="$t('frm_item_recipe_download_eqpId')" width="120"></vxe-table-column>
                //设备编号
                <vxe-table-column field="PROD_ID" :title="$t('frm_item_recipe_download_prodId')" width="160"></vxe-table-column>
                //产品编号
                <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')"
                                  width="120"></vxe-table-column>
                //产品型号
                <vxe-table-column field="UPDATE_USER" :title="$t('frm_item_recipe_download_updateUser')"
                                  width="100"></vxe-table-column>
                //更新用户
                <vxe-table-column  field="EVENT_DESC" title="启用/关闭原因"
                                  width="200" :edit-render="{name: 'input'}"></vxe-table-column>
                //更新时间

                <vxe-table-column
                        fixed="right"
                        :title="$t('a_action')"
                        width="170">
                    <template #default="{row}">
                        <template v-if="$refs.xTableRecipeDraft.isActiveByRow(row)">
                            <vxe-button @click="saveRowEvent(row)">{{$t('frm_item_strip_edit_save')}}</vxe-button>
                            <vxe-button @click="cancelRowEvent(row)">{{$t('btn_cancel')}}</vxe-button>
                        </template>
                        <template v-else>
                            <vxe-button icon="fa fa-cogs" status="primary" :title="$t('btn_approveRecipe')" @click="editRowEvent(row)"></vxe-button>
                        </template>
                    </template>
                </vxe-table-column>
            </vxe-table>


            <vxe-pager
                    :loading="loading"
                    :current-page="tablePage1.currentPage"
                    :page-size="tablePage1.pageSize"
                    :total="tablePage1.totalResult"
                    :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
                    @page-change="handlePageChange">
            </vxe-pager>

    </el-container>
</template>

<script>
    export default {
        name: "recipeLock",

        data() {
            return {
                stateList : [
                    {label:'Y',value:'Y'},
                    {label:'N',value:'N'}
                ],
                tableHeight: (window.innerHeight - 338),
                loading: false,
                tablePage1: {
                    currentPage: 1,
                    pageSize: 10,
                    totalResult: 0
                },
                formDataRecipeLock: {
                    EqpType: '',
                    ModelId: '',
                    EqpId: '',
                    RecipeId: '',
                    ProdType: 'P',
                    RecipeState: 'Y',
                    RecipeVer: '',
                    RecipeType: '1',
                    UnitRecipeState: '',
                },
                eqpTypeList: [],
                modelIdList: [],
                eqpIdList: [],
                recipeIdList: [],
                prodTypeList: [
                    {label: "P", value: "P"},
                    {label: "E", value: "E"},
                ],
                recipeStates: [
                    {label: "Y", value: "Y"},
                    {label: "N", value: "N"},
                ],
                recipeVers: [],
                recipeTypes: [
                    {label: this.$t('tb_menu_parentprogram'), value: "1"},
                    {label: this.$t('tb_menu_subroutine'), value: "2"},
                    {label: this.$t('tb_menu_subroutine1'), value: "3"},
                ],
                tableDataRecipeDraft: [],
            }
        },

        created() {
            this.getEQPTypeList();
        },

        methods : {
            editRowEvent (row) {
                const $table = this.$refs.xTableRecipeDraft
                $table.setActiveRow(row)
            },
            saveRowEvent (row) {
                const $table = this.$refs.xTableRecipeDraft
                $table.clearActived().then(() => {
                    this.$api.Recipe.LockRecipe(row).then(()=>{
                        this.queryRecipeApprove();
                    })
                })
            },
            cancelRowEvent (row) {
                const $table = this.$refs.xTableRecipeDraft
                $table.clearActived().then(() => {
                    // 还原行数据
                    $table.revertData(row)
                })
            },
            handlePageChange({currentPage, pageSize}) {
                this.tablePage1.currentPage = currentPage
                this.tablePage1.pageSize = pageSize
                this.queryRecipeApprove()
            },
            getEQPTypeList() {
                this.eqpTypeList = []
                this.$api.StripMap.GetEQPTypeList()
                    .then(result => {
                        if (result) {
                            console.log(result)
                            result.data.forEach(item => {
                                this.eqpTypeList.push({value: item.EQP_TYPE, label: item.EQP_TYPE})
                            })
                        }
                    })
                    .then(()=>{
                    })
                    .catch(function (error) {
                        console.log(error)
                        this.$show.openFailed(error)
                    })
            },
            eqpTypeChangedEvent() {
                this.modelIdList = [];
                this.recipeIdList = [];
                this.eqpIdList = [];
                this.recipeVers = [];
                this.getEqpModelID();
                this.formDataRecipeLock.ModelId = '';
                this.formDataRecipeLock.RecipeId = '';
                this.formDataRecipeLock.EqpId = '';
                this.formDataRecipeLock.RecipeVer = ''
            },
            getEqpModelID() {
                this.modelIdList = []
                //this.modelIdList.push({value:'',label:'ALL'})
                console.log(this.formDataRecipeLock.EqpType)
                this.$api.StripMap.GetEqpModelID(this.formDataRecipeLock.EqpType)
                    .then(result => {
                        if (result) {
                            console.log(result)
                            result.data.forEach(item => {
                                this.modelIdList.push({value: item.MODEL_ID, label: item.MODEL_ID})
                            })
                        }
                    })
                    .catch(function (error) {
                        console.log(error)
                        this.$show.openFailed(error)
                    })
            },
            modelIdChangedEvent() {
                this.recipeIdList = [];
                this.eqpIdList = []
                this.recipeVers = [];
                this.formDataRecipeLock.RecipeId = ''
                this.formDataRecipeLock.EqpId = '';
                this.formDataRecipeLock.RecipeVer = ''
                this.getEQPListByModel();
                this.$api.Recipe.GetRecipeID(this.formDataRecipeLock.ModelId, '')
                    .then(result => {
                        if (result) {
                            result.data.list.forEach(item => {
                                this.recipeIdList.push({label: item.RECIPE_ID, value: item.RECIPE_ID})
                            })
                        }
                    })
            },
            getEQPListByModel() {
                this.formDataRecipeLock.EqpId = '';
                this.eqpIdList = []
                this.$api.StripMap.GetEQPListByModel(this.formDataRecipeLock.EqpType, this.formDataRecipeLock.ModelId)
                    .then(result => {
                        if (result) {
                            console.log(result)
                            result.data.forEach(item => {
                                this.eqpIdList.push({value: item.EQP_ID, label: item.EQP_ID})
                            })
                        }
                    })
                    .catch(function (error) {
                        console.log(error)
                        this.$show.openFailed(error)
                    })
            },

            recipeTypeChangeEvent() {
                this.getRecipeVer();
                if (this.$api.Recipe.ModelList.indexOf(this.formDataRecipeLock.ModelId) < 0 || this.formDataRecipeLock.RecipeType == '1' || this.formDataRecipeLock.RecipeType == '3') {
                    this.formDataRecipeLock.RecipeVer = '';
                } else {
                    if (this.recipeVers.length > 1) {
                        this.formDataRecipeLock.RecipeVer = this.recipeVers[1].value;
                    }
                }
            },
            recipeIdChangeEvent() {
                this.getRecipeVer();
            },
            getRecipeVer() {
                this.recipeVers = [];
                if (!this.formDataRecipeLock.RecipeId.isNullOrWhiteSpace()) {
                    let param = {
                        EQP_ID: this.formDataRecipeLock.RecipeType == "3" ? "" : "ALL", //3 子程序
                        RECIPE_ID: this.formDataRecipeLock.RecipeId,
                        MODEL_ID: this.formDataRecipeLock.ModelId
                    }
                    this.$api.Recipe.GetRecipeVerList(param)
                        .then(result => {
                            if (result) {
                                if (result.data.IsOk) {
                                    result.data.list.forEach(item => {
                                        this.recipeVers.push({label: item.RECIPE_VER, value: item.RECIPE_VER});
                                    })
                                    if (result.data.list.length > 1) {
                                        if (this.formDataRecipeLock.RecipeType != "1") {  //!=母程序
                                            this.formDataRecipeLock.RecipeVer = result.data.list[1].RECIPE_VER;
                                        } else {
                                            this.formDataRecipeLock.RecipeVer = result.data.list[0].RECIPE_VER;
                                        }
                                    }
                                }
                            }
                        })
                }
            },

            queryRecipeApprove() {
                if (this.formDataRecipeLock.EqpType.isNullOrWhiteSpace()) {
                    this.$show.openFailed(this.$t('alert_recipe_approve_0001'));    //请选择查询的设备类型
                    return;
                }
                if (this.formDataRecipeLock.ModelId.isNullOrWhiteSpace()) {
                    this.$show.openFailed(this.$t('alert_recipe_approve_0002'));    //请选择查询的设备型号
                    return;
                }
                if (this.formDataRecipeLock.RecipeState.isNullOrWhiteSpace() && this.formDataRecipeLock.RecipeId.isNullOrWhiteSpace()) {
                    this.$show.openFailed(this.$t('alert_recipe_approve_0003'));    //请选择查询的程序状态
                    return;
                }
                if (this.formDataRecipeLock.RecipeType == '2' && this.formDataRecipeLock.RecipeId.isNullOrWhiteSpace()) {         //子母程序
                    this.$show.openFailed(this.$t('alert_recipe_approve_0004'));    //查看子母程序需先选择母程序名称
                    return;
                }
                if (this.formDataRecipeLock.RecipeType == '2' && this.formDataRecipeLock.RecipeVer.isNullOrWhiteSpace() && !this.formDataRecipeLock.RecipeId.isNullOrWhiteSpace()) {         //子母程序
                    this.$show.openFailed(this.$t('alert_recipe_approve_0005'));    //查看子母程序需先选择母程序版本
                    return;
                }

                let param = {
                    EQP_TYPE: this.formDataRecipeLock.EqpType,
                    MODEL_ID: this.formDataRecipeLock.ModelId,
                    RECIPE_ID: this.formDataRecipeLock.RecipeId,
                    RECIPE_VER: this.formDataRecipeLock.RecipeVer,
                    EQP_ID: this.formDataRecipeLock.RecipeType == '3' ? this.formDataRecipeLock.EqpId : 'ALL',
                    PROD_TYPE: this.formDataRecipeLock.ProdType,
                    RECIPE_TYPE: this.formDataRecipeLock.RecipeType,
                    RECIPE_STATE: '%' + (this.formDataRecipeLock.RecipeState.indexOf('O') > 0 ? 'O' : this.formDataRecipeLock.RecipeState) + '%',
                    UNIT_RECIPE_STATE: '%' + (this.formDataRecipeLock.UnitRecipeState.indexOf('O') > 0 ? 'O' : this.formDataRecipeLock.UnitRecipeState) + '%',
                    PAGE_SIZE: this.tablePage1.pageSize,
                    CURR_PAGE: this.tablePage1.currentPage,
                }
                this.$api.Recipe.queryRecipeListApprove(param)
                    .then(result => {
                            if (result) {
                                if (result.data.IsOk) {
                                    this.tableDataRecipeDraft = result.data.list;
                                    this.tablePage1.totalResult = result.data.totalRecords;
                                } else {
                                    this.tableDataRecipeDraft = [];
                                    this.tablePage1.totalResult = 0;
                                }
                            }
                        }
                    )
            },
        }
    }
</script>

<style type="scss" scoped>
    .recipe-approve-container {
    }

    .recipe-approve-container .recipe-approve-main {
        padding: 1px 20px 5px 20px !important;
    }

    .recipe-approve-container .recipe-approve-header {
        height: 135px !important;
    }

    .recipe-approve-container .recipe-download-footer {
        height: 70px !important;
    }

    .recipe-approve-container .vxe-frm-item {
        padding: .5em .8em .5em .5em !important;
    }

    .recipe-approve-container .vxe-frm-item-narrow {
        padding: .5em .8em .5em .5em !important;
    }

    .recipe-approve-container .vxe-frm-item-wide {
        padding: .5em .8em .5em .5em !important;
    }

    .recipe-approve-container .vxe-frm-item-wideMax {
        padding: .5em .8em .5em .5em !important;
    }

    .recipe-approve-container .vxe-frm-item-middle {
        padding: .5em .8em .5em .5em !important;
    }

    .recipe-approve-container .recipe-approve-main .vxe-frm-item-narrow .content-input,
    .recipe-approve-container .recipe-approve-header .vxe-frm-item-narrow .content-input {
        width: 120px !important;
    }

    .recipe-approve-container .recipe-approve-main .vxe-frm-item-narrowMin .content-input,
    .recipe-approve-container .recipe-approve-header .vxe-frm-item-narrowMin .content-input {
        width: 80px !important;
    }

    .recipe-approve-container .recipe-approve-main .vxe-frm-item-wideMax .content-input,
    .recipe-approve-container .recipe-approve-header .vxe-frm-item-wideMax .content-input {
        width: 370px !important;
    }

    .recipe-approve-container .recipe-approve-main .vxe-frm-item-wide .content-input,
    .recipe-approve-container .recipe-approve-header .vxe-frm-item-wide .content-input {
        width: 300px !important;
    }

    .recipe-approve-container .recipe-approve-main .vxe-frm-item-middle .content-input,
    .recipe-approve-container .recipe-approve-header .vxe-frm-item-middle .content-input {
        width: 220px !important;
    }

    .recipe-approve-container .recipe-approve-header .rowRowHeight {
        height: 60px !important;
    }

    .recipe-approve-container .recipe-approve-main .rowRowHeight {
        height: 60px !important;
    }

    .recipe-approve-container .vxe-frm-item-wideMax >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }

    .recipe-approve-container .vxe-frm-item-narrowMin >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }

    .recipe-approve-container .vxe-frm-item-wide >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }

    .recipe-approve-container .vxe-frm-item-narrow >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }

    .recipe-approve-container .vxe-frm-item-middle >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }
</style>