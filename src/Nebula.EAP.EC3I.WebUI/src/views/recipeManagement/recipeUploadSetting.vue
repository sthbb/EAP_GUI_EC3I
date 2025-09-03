<template>
    <el-container>
        <!-- <el-container class="recipe-downloadByVer-container"> -->
        <!-- 配方配置上传 -->
        <el-header height="auto">
            <el-row style="background: #fff">
                <el-col :span="20">
                    <vxe-form :data="formDataRecipeDownload" class="bgTransparent">
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_eqpType')">
                            <vxe-select class="content-input" v-model="formDataRecipeDownload.EqpType"
                                :placeholder="$t('please_choose')" @change="eqpTypeChangedEvent">
                                <vxe-option v-for="eqpType in eqpTypeList" :key="eqpType.value" :value="eqpType.value"
                                    :label="eqpType.label">
                                </vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_modelId')">
                            <vxe-select class="content-input" v-model="formDataRecipeDownload.ModelId"
                                :placeholder="$t('please_choose')" @change="modelIdChangedEvent">
                                <vxe-option v-for="modelId in modelIdList" :key="modelId.value" :value="modelId.value"
                                    :label="modelId.label">
                                </vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_eqpId')">
                            <vxe-select class="content-input" v-model="formDataRecipeDownload.EqpId"
                                :placeholder="$t('please_choose')" @change="eqpIdChangedEvent">
                                <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                                    :label="eqpId.label">
                                </vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_downloadByVer_recipeState')">
                            <vxe-select class="content-input" v-model="formDataRecipeDownload.RecipeState"
                                :placeholder="$t('please_choose')">
                                <vxe-option v-for="recipeState in recipeStateList" :key="recipeState.value"
                                    :value="recipeState.value" :label="recipeState.label">
                                </vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                        <vxe-form-item class="vxe-frm-item-wideMax-white"
                            :title="$t('frm_item_recipe_download_recipeIds')">
                            <vxe-select class="content-input" v-model="formDataRecipeDownload.RecipeId"
                                :placeholder="$t('please_choose')">
                                <vxe-option v-for="recipeId in recipeIdList" :key="recipeId.value"
                                    :value="recipeId.value" :label="recipeId.label">
                                </vxe-option>
                            </vxe-select>
                        </vxe-form-item>
                    </vxe-form>
                </el-col>
                <el-col :span="4">
                    <vxe-toolbar custom ref="Toolbar" style="position:absolute; bottom: 0; right: 10px">
                        <template v-slot:tools>
                            <vxe-button :content="$t('btn_recipe_download_query')" icon="fa fa-search"
                                @click="queryRecipeDownload"></vxe-button>
                        </template>
                    </vxe-toolbar>
                </el-col>
            </el-row>
        </el-header>
        <el-main>
            <vxe-table ref="xTableRecipeDraft" border show-overflow highlight-hover-row highlight-current-row resizable
                keep-source align="center" :auto-resize="true" :height="tableHeight" :loading="loading"
                :data="tableDataRecipeDraft" :scroll-y="{ gt: -1 }" @cell-dblclick="dbClickEvent">
                <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
                <vxe-table-column field="RECIPE_ID" :title="$t('frm_item_recipe_download_recipeId')" width="300"
                    align="left"></vxe-table-column>
                <vxe-table-column field="EQP_ID" :title="$t('frm_item_recipe_download_eqpId')"
                    width="100"></vxe-table-column>
                <vxe-table-column field="MODEL_ID" :title="$t('frm_item_recipe_download_modelId')"
                    width="120"></vxe-table-column>
                <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_recipeType')"
                    width="80"></vxe-table-column>
                <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipe_download_recipeVer')"
                    width="80"></vxe-table-column>
                <!-- <vxe-table-column field="EQP_TYPE" :title="$t('frm_item_recipe_download_eqpType')" width="120"></vxe-table-column>-->
                <vxe-table-column field="PROD_ID" :title="$t('frm_item_recipe_download_prodId')"
                    width="160"></vxe-table-column>
                <vxe-table-column field="PROC_PKG_ID" :title="$t('frm_item_recipe_download_pkgId')"
                    width="120"></vxe-table-column>
                <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('frm_item_recipe_download_uploadEqpId')"
                    width="120"></vxe-table-column>
                <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipe_download_recipeState')"
                    width="80"></vxe-table-column>
                <vxe-table-column field="REMARK" :title="$t('frm_item_recipe_download_remark')"
                    min-width="200"></vxe-table-column>
                <vxe-table-column field="UPDATE_USER" :title="$t('frm_item_recipe_download_updateUser')"
                    width="100"></vxe-table-column>
                <vxe-table-column field="UPDATE_TIME" :title="$t('frm_item_recipe_download_updateTime')"
                    width="180"></vxe-table-column>
                <vxe-table-column :title="$t('tb_col_action')" width="100" fixed="right">
                    <template v-slot="{ row }">
                        <!-- <template v-if="$refs.xTable.isActiveByRow(row)">-->
                        <!--  <vxe-button icon="fa fa-save" status="success" :title="$t('btn_save')" circle @click="saveRowEvent(row)"></vxe-button>-->
                        <!--  <vxe-button icon="fa fa-warning" status="warning" :title="$t('btn_cancel')" circle @click="cancelRowEvent(row)"></vxe-button>-->
                        <!-- </template>-->
                        <!-- <template v-else>-->
                        <!--  <vxe-button icon="fa fa-edit" status="primary" :title="$t('btn_edit')" circle @click="editRowEvent(row)"></vxe-button>-->
                        <!-- </template>-->
                        <vxe-button icon="fa fa-cogs" type="text" status="primary" :title="$t('btn_viewParam')"
                            @click="viewRecipeParams(row)"></vxe-button>
                    </template>
                </vxe-table-column>
            </vxe-table>
        </el-main>
        <el-footer height="auto">
            <vxe-form :data="formDataTarget">
                <!-- <el-row class="rowRowHeight">-->
                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_eqpType')">
                    <vxe-select class="content-input" v-model="formDataTarget.EqpType" placeholder="ALL" disabled>
                        <vxe-option v-for="eqpType in eqpTypeList" :key="eqpType.value" :value="eqpType.value"
                            :label="eqpType.label">
                        </vxe-option>
                    </vxe-select>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_modelId')">
                    <vxe-select class="content-input" v-model="formDataTarget.ModelId" placeholder="ALL" disabled>
                        <vxe-option v-for="modelId in modelIdList" :key="modelId.value" :value="modelId.value"
                            :label="modelId.label">
                        </vxe-option>
                    </vxe-select>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_eqpId')">
                    <vxe-select class="content-input" v-model="formDataTarget.EqpId" :placeholder="$t('please_choose')">
                        <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                            :label="eqpId.label">
                        </vxe-option>
                    </vxe-select>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item">
                    <template v-slot>
                        <vxe-button type="button" status="primary" :content="$t('btn_recipe_download_action')"
                            @click="recipeDownloadAction" v-show="isDownloadBtn"></vxe-button>
                    </template>
                </vxe-form-item>
                <!-- </el-row>-->
            </vxe-form>
            <vxe-form :data="recipeDraft" height="300px">
                <vxe-form-item class="vxe-frm-item-wideMax" :title="$t('frm_item_recipe_download_recipeId')"
                    field="RECIPE_ID">
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.RECIPE_ID"
                            :placeholder="$t('frm_item_recipe_download_recipeId')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrowMin" :title="$t('frm_item_recipe_download_recipeVer')"
                    field="RECIPE_VER">
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.RECIPE_VER"
                            :placeholder="$t('frm_item_recipe_download_recipeVer')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrowMin" :title="$t('frm_item_recipe_download_recipeState')"
                    field="RECIPE_STATE">
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.RECIPE_STATE"
                            :placeholder="$t('frm_item_recipe_download_recipeState')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_eqpType')"
                    field="EQP_TYPE">
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.EQP_TYPE"
                            :placeholder="$t('frm_item_recipe_download_eqpType')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_modelId')"
                    field="MODEL_ID">
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.MODEL_ID"
                            :placeholder="$t('frm_item_recipe_download_modelId')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_eqpId')" field="EQP_ID"
                    collapse-node>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.EQP_ID"
                            :placeholder="$t('frm_item_recipe_download_eqpId')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-middle" :title="$t('frm_item_recipe_download_prodId')"
                    field="PROD_ID" folding>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.PROD_ID"
                            :placeholder="$t('frm_item_recipe_download_prodId')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_recipeType')"
                    field="RECIPE_TYPE" folding>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.PROD_TYPE"
                            :placeholder="$t('frm_item_recipe_download_recipeType')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_uploadEqpId')"
                    field="UPLOAD_EQP_ID" folding>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.UPLOAD_EQP_ID"
                            :placeholder="$t('frm_item_recipe_download_uploadEqpId')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_updateUser')"
                    field="UPDATE_USER" folding>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.UPDATE_USER"
                            :placeholder="$t('frm_item_recipe_download_updateUser')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-middle" :title="$t('frm_item_recipe_download_updateTime')"
                    field="UPDATE_TIME" folding>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.UPDATE_TIME"
                            :placeholder="$t('frm_item_recipe_download_updateTime')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item-middle" :title="$t('frm_item_recipe_download_remark')" field="REMARK"
                    folding>
                    <template v-slot>
                        <vxe-input class="content-input" v-model="recipeDraft.REMARK"
                            :placeholder="$t('frm_item_recipe_download_remark')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
            </vxe-form>
        </el-footer>
        <vxe-modal v-model="modalViewParam" id="myModal6" width="1298" height="525" min-width="1298" min-height="525"
            storage transfer>
            <template v-slot:title>
                <span style="color: red;">{{ $t("rms_recipeParamItems") }}</span>
            </template>
            <template v-slot>
                <el-container class="recipe-downloadByVer-modal-container">
                    <el-aside class="recipe-downloadByVer-modal-aside">
                        <vxe-form :data="formDataRecipeInfo" title-align="right" title-width="80">
                            <el-row>
                                <el-col :span="24">
                                    <vxe-form-item class="vxe-frm-item-middle"
                                        :title="$t('frm_item_recipe_upload_modelId')" field="ModelId">
                                        <template v-slot>
                                            <vxe-input class="content-input" v-model="formDataRecipeInfo.MODEL_ID"
                                                :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                </el-col>
                            </el-row>
                            <el-row>
                                <el-col :span="24">
                                    <vxe-form-item class="vxe-frm-item-middle"
                                        :title="$t('frm_item_recipe_upload_eqpId')" field="EqpId">
                                        <template v-slot>
                                            <vxe-input class="content-input" v-model="formDataRecipeInfo.EQP_ID"
                                                :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                </el-col>
                            </el-row>
                            <el-row>
                                <el-col :span="24">
                                    <vxe-form-item class="vxe-frm-item-middle"
                                        :title="$t('frm_item_recipe_upload_recipeType')" field="ProdType">
                                        <template v-slot>
                                            <vxe-input class="content-input" v-model="formDataRecipeInfo.PROD_TYPE"
                                                :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                </el-col>
                            </el-row>
                            <el-row>
                                <el-col :span="24">
                                    <vxe-form-item class="vxe-frm-item-middle"
                                        :title="$t('frm_item_recipe_download_recipeId')" field="RecipeId">
                                        <template v-slot>
                                            <vxe-textarea class="content-input" v-model="formDataRecipeInfo.RECIPE_ID"
                                                :placeholder="$t('frm_item_placeholder_txt')" resize="vertical"
                                                disabled></vxe-textarea>
                                        </template>
                                    </vxe-form-item>
                                </el-col>
                            </el-row>
                            <el-row>
                                <el-col :span="24">
                                    <vxe-form-item class="vxe-frm-item-middle"
                                        :title="$t('frm_item_recipe_download_recipeVer')" field="RecipeVer">
                                        <template v-slot>
                                            <vxe-input class="content-input" v-model="formDataRecipeInfo.RECIPE_VER"
                                                :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                </el-col>
                            </el-row>
                            <el-row>
                                <el-col :span="24">
                                    <vxe-form-item class="vxe-frm-item-middle"
                                        :title="$t('frm_item_recipe_download_remark')" field="Remark">
                                        <template v-slot>
                                            <vxe-textarea class="content-input" v-model="formDataRecipeInfo.REMARK"
                                                resize="vertical" disabled>123</vxe-textarea>
                                        </template>
                                    </vxe-form-item>
                                </el-col>
                            </el-row>
                        </vxe-form>
                    </el-aside>
                    <el-main class="recipe-downloadByVer-modal-main">
                        <div class="box">
                            <template v-if="ParamItemList && ParamItemList.length">
                                <param-item class="item" v-for="(item, index) in ParamItemList" :info="item"
                                    :spec="item" :key="index">
                                </param-item>
                            </template>
                            <template v-else>
                                <param-item class="item"></param-item>
                            </template>
                            <!-- <param-item class="item" v-for="item in ParamItemList" :info="item" :spec="item">

                            </param-item> -->
                        </div>
                    </el-main>
                </el-container>
            </template>
        </vxe-modal>
    </el-container>
</template>
<script>
import paramItem from "./ParamItem";
export
    default {
        name: "recipeUploadSetting",
        components: {
            paramItem,
        },
        data() {
            return {
                tableExport: {
                    // 默认选中类型
                    type: "csv",
                    // 自定义类型
                    types: ["csv", "html", "xml", "txt"], // 'xlsx',
                },
                loading: false,
                eqpTypeList: [],
                modelIdList: [],
                eqpIdList: [],
                recipeTypeList: [],
                recipeIdList: [],
                recipeStateList: [
                    {
                        value: "Y",
                        label: "Y"
                    },
                    {
                        value: "A",
                        label: "A"
                    },
                    {
                        value: "N",
                        label: "N"
                    }
                ],
                formDataRecipeDownload: {
                    EqpType: this.GLOBAL.recipeUploadSetting_eqpType,
                    ModelId: this.GLOBAL.recipeUploadSetting_eqpModel,
                    EqpId: this.GLOBAL.recipeUploadSetting_eqpId,
                    RecipeState: this.GLOBAL.recipeUploadSetting_recipeState,
                    RecipeId: this.GLOBAL.recipeUploadSetting_recipeId, //'PQR\\12-P25Q32LCWFHX-EM760-12-120-270',  //PQR\12-P25Q32LCWFHX-EM760-12-120-270
                },
                recipeDraft: {
                    RECIPE_ID: "",
                    RECIPE_VER: "",
                    RECIPE_STATE: "",
                    EQP_TYPE: "",
                    MODEL_ID: "",
                    EQP_ID: "",
                    PROD_ID: "",
                    PROD_TYPE: "",
                    UPLOAD_EQP_ID: "",
                    UPDATE_USER: "",
                    UPDATE_TIME: "",
                    REMARK: "",
                },
                formDataTarget: {
                    EqpType: "",
                    ModelId: "",
                    EqpId: "",
                },
                formDataRecipeInfo: {
                    MODEL_ID: "",
                    EQP_ID: "",
                    PROD_TYPE: "",
                    RECIPE_ID: "",
                    RECIPE_VER: "",
                    REMARK: "",
                },
                isDownloadBtn: false,
                modalViewParam: false,
                ParamItemList: [],
                todayStr: "",
                todayStrEnd: "",
                tableDataRecipeDraft: [],
                tablePage: {
                    currentPage: 1,
                    pageSize: 10,
                    totalResult: 0,
                },
                submitLoading: false,
                selectRow: null,
                showEdit: false,
                tableHeight: "100%",
            };
        },
        created() {
            this.getProdTypeList();
            this.getEQPTypeList();
            this.$nextTick(() => {
                this.$refs.xTableRecipeDraft.connect(this.$refs.Toolbar);
            });
        },
        methods: {
            viewRecipeParams(row) {
                this.formDataRecipeInfo = {
                    MODEL_ID: row.MODEL_ID,
                    EQP_ID: row.EQP_ID,
                    PROD_TYPE: row.PROD_TYPE,
                    RECIPE_ID: row.RECIPE_ID,
                    RECIPE_VER: row.RECIPE_VER,
                    REMARK: row.REMARK,
                };
                this.$api.Recipe.GetRecipeParaCheckInfo(this.formDataRecipeInfo).then((result) => {
                    if (result) {
                        console.log(result);
                        if (result.data.IsOk === true) {
                            this.ParamItemList = result.data.list;
                            this.modalViewParam = true;
                            this.$show.execSuccess();
                        } else {
                            this.$show.openFailed(result.data.Msg);
                        }
                    }
                    this.loading = false;
                }).
                    catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                        this.loading = false;
                        return;
                    });
            },
            recipeDownloadAction() {
                console.log(this.formDataTarget);
                if (this.formDataTarget.EqpType.isNullOrWhiteSpace()) {
                    this.$show.openWarning(this.$t("alert_recipe_download_005")); // 请选择目标设备类型
                    return;
                }
                if (this.formDataTarget.ModelId.isNullOrWhiteSpace()) {
                    this.$show.openWarning(this.$t("alert_recipe_download_006")); // 请选择目标设备型号
                    return;
                }
                if (this.formDataTarget.EqpId.isNullOrWhiteSpace()) {
                    this.$show.openWarning(this.$t("alert_recipe_download_007")); // 请选择目标设备名称
                    return;
                }
                this.$XModal.confirm(this.$t("alert_recipe_download_008")).then((type) => {
                    //'确认下载程序到机台操作？'
                    if (type === "confirm") {
                        let downloadRecipeDraft = {
                            EQP_ID: this.formDataTarget.EqpId,
                            RECIPE_ID: this.recipeDraft.RECIPE_ID,
                            PROD_TYPE: this.recipeDraft.PROD_TYPE,
                            RECIPE_VER: this.recipeDraft.RECIPE_VER,
                            DOWN_EQP_ID: this.recipeDraft.EQP_ID,
                            RECIPE_STATE: this.recipeDraft.RECIPE_STATE,
                            // EVENT_USER: '', // 后台获取
                            // EVENT_NAME: '', // 后台获取
                            // RECIPE_STATE: '',
                            // EQP_TYPE: '',
                            // MODEL_ID: '',
                            // PROD_ID: '',
                            // UPLOAD_EQP_ID: '',
                            // UPDATE_USER: '',
                            // UPDATE_TIME: '',
                            // REMARK: ''
                        };
                        this.loading = true;
                        this.$api.Recipe.DownloadRecipeAction8Ver(downloadRecipeDraft).then((result) => {
                            if (result) {
                                // console.log(result)
                                if (result.data.IsOk === true) {
                                    this.$show.execSuccess();
                                } else {
                                    this.$show.openFailed(result.data.Msg);
                                }
                            }
                            this.loading = false;
                        }).
                            catch(function (error) {
                                console.log(error);
                                this.$show.openFailed(error);
                                this.loading = false;
                                return;
                            });
                    }
                });
            },
            queryRecipeDownload() {
                this.recipeDraft = {
                    RECIPE_ID: "",
                    RECIPE_VER: "",
                    RECIPE_STATE: "",
                    EQP_TYPE: "",
                    MODEL_ID: "",
                    EQP_ID: "",
                    PROD_ID: "",
                    PROD_TYPE: "",
                    UPLOAD_EQP_ID: "",
                    UPDATE_USER: "",
                    UPDATE_TIME: "",
                    REMARK: "",
                };
                this.formDataTarget = {
                    EqpType: "",
                    ModelId: "",
                    EqpId: "",
                };
                this.isDownloadBtn = false;
                this.tableDataRecipeDraft = [];
                if (this.formDataRecipeDownload.EqpType.isNullOrWhiteSpace()) {
                    // 请选择查询的设备类型！
                    this.$show.openWarning(this.$t("alert_recipe_download_001"));
                    return;
                }
                if (this.formDataRecipeDownload.ModelId.isNullOrWhiteSpace()) {
                    // 请选择查询的设备型号！
                    this.$show.openWarning(this.$t("alert_recipe_download_002"));
                    return;
                } else {
                    if (this.$api.Recipe.ModelList.indexOf(this.formDataRecipeDownload.ModelId) >= 0) {
                        if (this.formDataRecipeDownload.EqpId.isNullOrWhiteSpace()) {
                            // 请选择查询的设备名称！
                            this.$show.openWarning(this.$t("alert_recipe_download_003"));
                            return;
                        }
                    }
                }
                if (this.formDataRecipeDownload.RecipeId.isNullOrWhiteSpace()) {
                    // 请选择查询的程序名称！
                    this.$show.openWarning(this.$t("alert_recipe_download_004"));
                    return;
                }
                this.loading = true;
                this.$api.Recipe.GetRecipeList4Download8Ver(this.formDataRecipeDownload.EqpType, this.formDataRecipeDownload.ModelId, this.formDataRecipeDownload.EqpId, this.formDataRecipeDownload.RecipeId, this.formDataRecipeDownload.RecipeState).then((result) => {
                    if (result) {
                        if (result.data.IsOk === true) {
                            this.tableDataRecipeDraft = result.data.list;
                            if (result.data.list.length > 0) {
                                Object.assign(this.recipeDraft, result.data.list[0]);
                                this.recipeDraft.EQP_TYPE = this.formDataRecipeDownload.EqpType;
                                this.formDataTarget.EqpType = this.recipeDraft.EQP_TYPE;
                                this.formDataTarget.ModelId = this.recipeDraft.MODEL_ID;
                                this.formDataTarget.EqpId = this.recipeDraft.EQP_ID;
                                this.isDownloadBtn = true;
                            }
                            this.$notify({
                                type: "success",
                                message: this.$t("alert_querySuccess"),
                            });
                        } else {
                            this.$notify({
                                type: "warning",
                                message: result.data.Msg,
                            });
                        }
                    }
                    this.loading = false;
                }).
                    catch((error) => {
                        console.log(error);
                        this.loading = false;
                        this.isDownloadBtn = false;
                        this.$show.openFailed(error);
                    });
            },
            getProdTypeList() {
                this.recipeTypeList = [];
                this.$api.Recipe.InitComboProdType().then((result) => {
                    if (result) {
                        console.log(result);
                        if (result.data.IsOk === true) {
                            result.data.list.forEach((item) => {
                                this.recipeTypeList.push({
                                    value: item.ENUM_VAL,
                                    label: item.ENUM_VAL,
                                });
                            });
                        }
                    }
                }).
                    catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                    });
            },
            getEQPTypeList() {
                this.eqpTypeList = [];
                //this.eqpTypeList.push({value:'',label:'ALL'})
                this.$api.StripMap.GetEQPTypeList().then((result) => {
                    if (result) {
                        result.data.forEach((item) => {
                            this.eqpTypeList.push({
                                value: item.EQP_TYPE,
                                label: item.EQP_TYPE,
                            });
                        });
                    }
                }).
                    catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                    });
            },
            getEqpModelID() {
                this.modelIdList = [];
                //this.modelIdList.push({value:'',label:'ALL'})
                console.log(this.formDataRecipeDownload.EqpType);
                this.$api.StripMap.GetEqpModelID(this.formDataRecipeDownload.EqpType).then((result) => {
                    if (result) {
                        result.data.forEach((item) => {
                            this.modelIdList.push({
                                value: item.MODEL_ID,
                                label: item.MODEL_ID,
                            });
                        });
                    }
                }).
                    catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                    });
            },
            getEQPListByModel() {
                this.eqpIdList = [];
                this.eqpIdList.push({ value: '', label: 'ALL' })
                console.log(this.formDataRecipeDownload.EqpType);
                console.log(this.formDataRecipeDownload.ModelId);
                this.$api.StripMap.GetEQPListByModel(this.formDataRecipeDownload.EqpType, this.formDataRecipeDownload.ModelId).then((result) => {
                    if (result) {
                        result.data.forEach((item) => {
                            this.eqpIdList.push({
                                value: item.EQP_ID,
                                label: item.EQP_ID
                            });
                        });
                    }
                }).
                    catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                    });
            },
            eqpTypeChangedEvent() {
                this.getEqpModelID();
                this.formDataRecipeDownload.ModelId = "";
                this.formDataRecipeDownload.EqpId = "";
                this.formDataRecipeDownload.RecipeId = "";
            },
            modelIdChangedEvent() {
                this.getEQPListByModel();
                this.formDataRecipeDownload.EqpId = "";
                this.formDataRecipeDownload.RecipeId = "";
                // if(!this.formDataRecipeDownload.ModelId.isNullOrWhiteSpace())
                // {
                //     let modelIdStr = this.formDataRecipeDownload.ModelId
                //
                //     if ("DFD6750" === modelIdStr)
                //     {
                //         this.formDataRecipeDownload.MesRecipe = "";
                //         this.mesRecipeAlias = true;
                //         this.btnViewRecipe = true;
                //     }
                //     else
                //     {
                //         this.formDataRecipeDownload.MesRecipe = this.$t('tb_menu_machine');
                //         this.mesRecipeAlias = false;
                //         this.btnViewRecipe = false;
                //     }
                //
                //     if(this.ModelList.indexOf(modelIdStr) > 0){
                //         this.modelOnly = true
                //     }
                //     else{
                //         this.modelOnly = false
                //         this.formDataRecipeDownload.SubOrSup = "Sub"
                //     }
                //
                //     if (this.formDataRecipeDownload.RecipeType === "P" && ("ESEC2100" === modelIdStr || "AD8312PLUS" === modelIdStr))
                //     {
                //         this.dieBondOnly = true
                //     }
                //     else
                //     {
                //         this.dieBondOnly = false
                //         this.formDataRecipeDownload.lotId = ""
                //         this.formDataRecipeDownload.RenewSpec = "False"
                //         this.formDataRecipeDownload.FnLoc = "O"
                //     }
                // }
            },
            eqpIdChangedEvent() {
                this.recipeIdList = [];
                this.$api.Recipe.InitComboRecipeList(this.formDataRecipeDownload.ModelId, this.formDataRecipeDownload.EqpId).then((result) => {
                    if (result) {
                        console.log(result);
                        this.formDataRecipeDownload.RecipeId = "";
                        if (result.data.IsOk === true) {
                            result.data.list.forEach((item) => {
                                this.recipeIdList.push({
                                    value: item.RECIPE_ID,
                                    label: item.RECIPE_ID,
                                });
                            });
                        }
                    }
                }).
                    catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                    });
            },
            dbClickEvent({ row }) {
                const curRow = row;
                Object.assign(this.recipeDraft, curRow);
                // this.recipeDraft.EQP_TYPE = this.formDataRecipeDownload.EqpType
                //
                // this.formDataTarget.EqpType = this.recipeDraft.EQP_TYPE
                // this.formDataTarget.ModelId = this.recipeDraft.MODEL_ID
                // this.formDataTarget.EqpId = this.recipeDraft.EQP_ID
                this.isDownloadBtn = true;
            },
        },
    };
</script>
<style type="scss" scoped>
.recipe-downloadByVer-container .recipe-downloadByVer-main {
    padding: 1px 20px 5px 20px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-header {
    height: 105px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-footer {
    height: 70px !important;
}

.recipe-downloadByVer-container .vxe-frm-item {
    padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-downloadByVer-container .vxe-frm-item-narrow {
    padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-downloadByVer-container .vxe-frm-item-wide {
    padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-downloadByVer-container .vxe-frm-item-wideMax .vxe-frm-item-wideMax-white {
    padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-downloadByVer-container .vxe-frm-item-middle {
    padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-main .vxe-frm-item-narrow .content-input,
.recipe-downloadByVer-container .recipe-downloadByVer-header .vxe-frm-item-narrow .content-input {
    width: 120px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-main .vxe-frm-item-narrowMin .content-input,
.recipe-downloadByVer-container .recipe-downloadByVer-header .vxe-frm-item-narrowMin .content-input {
    width: 80px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-main .vxe-frm-item-wideMax .vxe-frm-item-wideMax-white .content-input,
.recipe-downloadByVer-container .recipe-downloadByVer-header .vxe-frm-item-wideMax .vxe-frm-item-wideMax-white .content-input {
    width: 370px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-main .vxe-frm-item-wide .content-input,
.recipe-downloadByVer-container .recipe-downloadByVer-header .vxe-frm-item-wide .content-input {
    width: 300px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-main .vxe-frm-item-middle .content-input,
.recipe-downloadByVer-container .recipe-downloadByVer-header .vxe-frm-item-middle .content-input {
    width: 220px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-header .rowRowHeight {
    height: 60px !important;
}

.recipe-downloadByVer-container .recipe-downloadByVer-main .rowRowHeight {
    height: 60px !important;
}

.recipe-downloadByVer-container .vxe-frm-item-wideMax>>>.vxe-input--inner {
    color: #606266;
    background-color: #f3f3f3;
}

.recipe-downloadByVer-container .vxe-frm-item-narrowMin>>>.vxe-input--inner {
    color: #606266;
    background-color: #f3f3f3;
}

.recipe-downloadByVer-container .vxe-frm-item-wide>>>.vxe-input--inner {
    color: #606266;
    background-color: #f3f3f3;
}

.recipe-downloadByVer-container .vxe-frm-item-narrow>>>.vxe-input--inner {
    color: #606266;
    background-color: #f3f3f3;
}

.recipe-downloadByVer-container .vxe-frm-item-middle>>>.vxe-input--inner {
    color: #606266;
    background-color: #f3f3f3;
}

.box {
    /*height: 100%;*/
    /*width:100%;*/
    /*display: flex;*/
    /*!*flex-direction: row;*!*/
    /*flex-wrap: wrap;*/
    /*justify-content: space-between;;*/
    /*align-items: center;*/
    /*align-content: center;*/
    /*background-color: transparent;*/
    /*!*margin-left: -5px;*!*/
    display: flex;
    flex-wrap: wrap;
    width: 911px;
    height: 423px;
}

.item {
    /*width: 20px;*/
    /*height: 30px;*/
    /*background-color: red;*/
    margin: 8px 4px 0px 4px;
    align-self: center;
}

.recipe-downloadByVer-modal-container .recipe-downloadByVer-modal-main {
    padding: 1px 20px 5px 20px !important;
}

.recipe-downloadByVer-modal-container .recipe-downloadByVer-modal-aside .vxe-frm-item-narrow .content-input {
    width: 120px !important;
}

.recipe-downloadByVer-modal-container .recipe-downloadByVer-modal-aside .vxe-frm-item-narrowMin .content-input {
    width: 80px !important;
}

.recipe-downloadByVer-modal-container .recipe-downloadByVer-modal-aside .vxe-frm-item-wideMax .content-input {
    width: 370px !important;
}

.recipe-downloadByVer-modal-container .recipe-downloadByVer-modal-aside .vxe-frm-item-wide .content-input {
    width: 300px !important;
}

.recipe-downloadByVer-modal-container .recipe-downloadByVer-modal-aside .vxe-frm-item-middle .content-input {
    width: 200px !important;
}

.el-main,
.el-header,
.el-footer {
    padding: 0;
}

.content {
    height: 100%;
}
</style>