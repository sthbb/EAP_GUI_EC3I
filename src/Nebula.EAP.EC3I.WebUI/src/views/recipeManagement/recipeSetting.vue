<template>
<!-- 程序设置 -->
    <el-container class="content">
        <el-header height="auto">
            <el-row>
                <el-col :span="20">
                    <vxe-form :data="formDataRecipeSetting" style="padding-left: 10px;" class="bgTransparent">
                        <vxe-form-item :title="$t('frm_item_recipe_upload_eqpType')">
                            <template #default>
                                <vxe-select  class="content-input" v-model="formDataRecipeSetting.EqpType" :placeholder="$t('please_choose')" ><!--@change="eqpTypeChangedEvent"-->
                                    <vxe-option v-for="eqpType in eqpTypeList" :key="eqpType.value" :value="eqpType.value" :label="eqpType.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item :title="$t('frm_item_recipe_upload_modelId')">
                            <template #default>
                                <vxe-select  class="content-input" v-model="formDataRecipeSetting.ModelId" :placeholder="$t('please_choose')" > <!--@change="modelIdChangedEvent"-->
                                    <vxe-option v-for="modelId in modelIdList" :key="modelId.value" :value="modelId.value" :label="modelId.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item :title="$t('frm_item_eqpId')" >
                            <template #default>
                                <vxe-select  v-model="formDataRecipeSetting.EqpId" :placeholder="$t('please_choose')" > <!--@change="eqpIdChangedEvent"-->
                                <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value" :label="eqpId.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item :title="$t('frm_item_recipe_download_recipeIds')">
                            <template #default>
                                <vxe-select  class="content-input" v-model="formDataRecipeSetting.RecipeId" :placeholder="$t('please_choose')" @change="recipeIdChangeEvent">
                                    <vxe-option v-for="recipeId in recipeIdList" :key="recipeId.value" :value="recipeId.value" :label="recipeId.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>

                        <vxe-form-item :title="$t('frm_item_recipeVer')">
                            <template #default>
                                <vxe-select  :placeholder="$t('please_choose')" class="content-input" v-model="formDataRecipeSetting.RecipeVer">
                                <vxe-option v-for="recipeVer in recipeVerList" :key="recipeVer.value" :value="recipeVer.value" :label="recipeVer.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item :title="$t('frm_item_recipe_download_prodType')">
                            <template #default>
                                <vxe-select class="content-input" v-model="formDataRecipeSetting.ProdType" :placeholder="$t('please_choose')">
                                    <vxe-option v-for="prodType in prodTypeList" :key="prodType.value" :value="prodType.value" :label="prodType.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>

                        <vxe-form-item :title="$t('frm_item_recipeState')">
                            <template #default>
                                <vxe-select class="content-input" v-model="formDataRecipeSetting.RecipeState" :placeholder="$t('please_choose')">
                                    <vxe-option v-for="recipeState in recipeStateList" :key="recipeState.value" :value="recipeState.value" :label="recipeState.label"></vxe-option>
                                </vxe-select>
                            </template>
                        </vxe-form-item>

                        <vxe-form-item>
                            <template #default>
                                <span style="color: red;">{{stateExplain}}</span>
                            </template>
                        </vxe-form-item>
                    </vxe-form>
                </el-col>
                <el-col :span="4" style="display:flex;justify-content: flex-end;align-items: flex-end;">
                    <vxe-toolbar ref="Toolbar" custom style="position:absolute;bottom: 2px;right: 10px;">
                      <template v-slot:tools>
                              <vxe-button :content="$t('btn_recipe_download_query')" icon="fa fa-search" @click="queryRecipeSetting"></vxe-button>
                      </template>
                    </vxe-toolbar>
                </el-col>
            </el-row>
        </el-header>
        
        <el-main>
            <vxe-table
                border
                show-overflow
                highlight-hover-row    
                highlight-current-row
                resizable
                keep-source
                align="center"
                ref="xTableRecipeDraft"
                :auto-resize="true"
                :height="tableHeight"
                :loading="loading"
                :scroll-y="{gt: -1}"
                :data="tableDataRecipeDraft"
                :tree-config="{rowField:'RECIPE_ID', parentField:'UPPER_RECIPE_ID', accordion:true}">
                <vxe-table-column type="seq" width="60" :title="$t('tb_menu_index')" fixed="left" align="center"></vxe-table-column>
                <vxe-table-column field="RECIPE_ID" :title="$t('frm_item_recipe_download_recipeId')" min-width="240" align="left" tree-node></vxe-table-column>
                <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipeVer')" width="80"></vxe-table-column>
                <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipeState')" width="80"></vxe-table-column>
                <vxe-table-column :title="$t('tb_col_action')" width="120"  fixed="right" align="center">
                    <template v-slot="{ row }">
                    <vxe-button type="text" status="primary" icon="fa fa-eye" :title="$t('btn_recipe_setting_view')" @click="dialogRecipeApproveConfirm(row)"></vxe-button>
                    <vxe-button type="text" status="warning" icon="fa fa-lock" :title="$t('btn_recipe_setting_lock')"  v-show="row.RECIPE_STATE == 'Y'" @click="recipeSettingLock(row)"></vxe-button>
                    <vxe-button type="text" status="warning" icon="fa fa-unlock" :title="$t('btn_recipe_setting_unlock')" v-show="row.RECIPE_STATE == 'N'" @click="recipeSettingUnlock(row)"></vxe-button>
                    </template>
                </vxe-table-column>

                <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('frm_item_recipe_download_uploadEqpId')" min-width="120"></vxe-table-column>
                <vxe-table-column field="MODEL_ID" :title="$t('frm_item_recipe_download_modelId')" min-width="120"></vxe-table-column>
                <vxe-table-column field="EQP_ID" :title="$t('frm_item_eqpId')" width="120"></vxe-table-column>
                <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')" width="80"></vxe-table-column>
                <vxe-table-column field="IS_SEQUENCE" title="IS_SEQUENCE" width="120"></vxe-table-column>
                <vxe-table-column field="UPDATE_USER" :title="$t('frm_item_recipe_download_updateUser')" min-width="120"></vxe-table-column>
                <vxe-table-column field="UPDATE_TIME" :title="$t('frm_item_recipe_download_updateTime')" width="180"></vxe-table-column>
            </vxe-table>

            <!-- <vxe-pager
                    border
                    icon-prev-page="fa fa-angle-left"
                    icon-jump-prev="fa fa-angle-double-left"
                    icon-jump-next="fa fa-angle-double-right"
                    icon-next-page="fa fa-angle-right"
                    icon-jump-more="fa fa-ellipsis-h"
                    :loading="loading"
                    :current-page="tablePage.currentPage"
                    :page-size="tablePage.pageSize"
                    :total="tablePage.totalResult"
                    :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
                    @page-change="handlePageChange">
            </vxe-pager> -->

            <!-- <vxe-modal v-model="recipeDetailIsShow" id="myModal6" width="1378" height="966" min-width="1378" min-height="966" size="medium" resize storage transfer> -->
            <vxe-modal v-model="recipeDetailIsShow" id="myModal6" width="1024" min-width="1024" min-height="600" size="medium" resize storage transfer>
                <template #title>
                    <span style="color: red;" v-text="recipeDraftData.RECIPE_ID"></span>
                </template>
                <template v-slot>
                <el-container class="recipe-approve-confirm-container">
                    <el-aside class="recipe-approve-confirm-aside">
                        <el-scrollbar class="recipe-approve-confirm-scrollbar">
                            <template>
                                <vxe-form class="recipe-approve-confirm-frm"
                                        :data="recipeDraftData"
                                        title-align="center"
                                        title-width="108">
                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_modelId')">
                                        <template #default>
                                        <!-- <el-tooltip class="item" effect="light" :content="recipeDraftData.MODEL_ID" placement="right"> -->
                                        <vxe-input v-model="recipeDraftData.MODEL_ID" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        <!-- </el-tooltip> -->
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_eqpId')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.EQP_ID" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_prodType')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.PROD_TYPE" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_download_recipeIds')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.RECIPE_ID" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipeState')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.RECIPE_STATE" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipeVer')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.RECIPE_VER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>


                                    <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_approveState')">
                                        <template #default>
                                        <vxe-input v-model="approveButtonContent.approverState" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    

                                    <!-- <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_approve_recipeByoffUser')">
                                        <template #default>
                                            <vxe-input v-model="recipeDraftData.BYOFF_APPROVE_USER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_approve_recipeByoffTime')">
                                        <template #default>
                                            <vxe-input v-model="recipeDraftData.BYOFF_APPROVE_TIME" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item> -->

                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_approve_recipeFirstUser')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.F_APPROVE_USER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_approve_recipeFirstTime')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.F_APPROVE_TIME" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow"
                                                    :title="$t('frm_item_recipe_approve_recipeFirstRemark')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.F_APPROVE_DESC" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>

                                    <vxe-form-item class="vxe-frm-item-narrow"
                                                    :title="$t('frm_item_recipe_approve_recipeSecondUser')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.S_APPROVE_USER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow"
                                                    :title="$t('frm_item_recipe_approve_recipeSecondTime')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.S_APPROVE_TIME" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow"
                                                    :title="$t('frm_item_recipe_approve_recipeSecondRemark')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.S_APPROVE_DESC" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>

                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_approve_recipeThirdUser')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.T_APPROVE_USER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_approve_recipeThirdTime')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.T_APPROVE_TIME" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                    <vxe-form-item class="vxe-frm-item-narrow"
                                                    :title="$t('frm_item_recipe_approve_recipeThirdRemark')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.T_APPROVE_DESC" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>

                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_download_updateUser')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.UPDATE_USER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>

                                    <vxe-form-item class="vxe-frm-item-narrow" 
                                                    :title="$t('frm_item_recipe_download_updateTime')">
                                        <template #default>
                                        <vxe-input v-model="recipeDraftData.UPDATE_TIME" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                                        </template>
                                    </vxe-form-item>
                                </vxe-form>
                            </template>
                        </el-scrollbar>
                    </el-aside>

                    <el-container class="recipe-approve-confirm-container-main">
                    <el-scrollbar class="recipe-approve-confirm-scrollbar">
                        <template>
                        <el-header class="recipe-approve-confirm-container-header">
                                <div class="box1">
                                    <golden-para-card class="param-card" v-for="(item, index) in GoldenParaCardList" :key=index :info="item" :spec="item"></golden-para-card>
                                    
                                </div>
                        </el-header>
                        <el-main class="recipe-approve-confirm-main">
                        </el-main>
                        </template>
                    </el-scrollbar>
                    </el-container>

                </el-container>
                </template>
            </vxe-modal>
        </el-main>

        <el-footer style="height: auto;">
            <vxe-form :data="formDataTarget">
                <el-row class="rowRowHeight">
                    <el-col :span="14">
                        <vxe-form-item class="vxe-frm-item-wideMaxPlus2" :title="$t('frm_item_recipe_setting_reason')">
                            <template #default>
                            <vxe-input class="content-input" v-model="formDataTarget.tvRemark"></vxe-input>
                            </template>
                        </vxe-form-item>
                    </el-col>
                </el-row>

            </vxe-form>
        </el-footer>
    </el-container>
</template>

<script>
import GoldenParaCard from "./GoldenParaCard";

export default {
    name: "recipeSetting",
    components: {
        GoldenParaCard
    },
    data () {
        return {
            stateExplain: this.$t('tb_menu_Statusdescription'),   //O ByOff维护通过，
            loading: false,
            eqpTypeList: [],
            modelIdList: [],
            eqpIdList: [],
            prodTypeList: [],

            recipeIdList: [],
            recipeStateList: [
                {value:'O',label:'O,O1,O2'},
                {value:'A',label:'A'},
                {value:'N',label:'N'},
                {value:'Y',label:'Y'}
            ],
            recipeVerList: [
            ],
            formDataRecipeSetting: {
                EqpType: this.GLOBAL.recipeSetting_eqpType,
                ModelId: this.GLOBAL.recipeSetting_eqpModel,
                EqpId: this.GLOBAL.recipeSetting_eqpId,
                ProdType: 'P',
                RecipeState: this.GLOBAL.recipeSetting_recipeState,
                RecipeId:this.GLOBAL.recipeSetting_recipeId, 
                RecipeVer: '',

            },
            recipeDraftData: {
                RECIPE_ID: '',
                RECIPE_VER: '',
                RECIPE_STATE: '',
                UPLOAD_EQP_ID: '',
                MODEL_ID: '',
                EQP_ID: '',
                PROD_ID: '',
                PROD_TYPE: '',
                BYOFF_APPROVE_USER: '',
                BYOFF_APPROVE_TIME: '',
                REMARK: '',
                F_APPROVE_USER: '',
                F_APPROVE_TIME: '',
                F_APPROVE_DESC: '',
                S_APPROVE_USER: '',
                S_APPROVE_TIME: '',
                S_APPROVE_DESC: '',
                T_APPROVE_USER: '',
                T_APPROVE_TIME: '',
                T_APPROVE_DESC: '',
                UPDATE_USER: '',
                UPDATE_TIME: '',
                NEW_RECIPE_STATE: '',
            },
            formDataTarget: {
                EqpType: '',
                ModelId: '',
                EqpId: '',
                tvRemark: ''
            },
            tableDataRecipeDraft: [],
            tablePage: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0
            },
            submitLoading: false,
            showEdit: false,
            tableHeight: "100%",
            recipeDetailIsShow : false,
            GoldenParaCardList:[]
        }
    },
    created () {
        this.getProdTypeList()
        this.getEQPTypeList()
        this.getRecipeStateList()
        this.$nextTick(()=>{
            this.$refs.xTableRecipeDraft.connect(this.$refs.Toolbar)
        })
    },
    computed:{
        approveButtonContent() {
        let obj = {
            approverState:'',
            btnContent:''
        };
        if (this.recipeDraftData.RECIPE_STATE == 'A')
        {
        //     obj.approverState = "未审核";
        //     obj.btnContent = "ByOff维护";
        // }
        // else if (this.recipeDraftData.RECIPE_STATE == 'O')
        // {
            //obj.approverState = "ByOff维护通过";
            obj.approverState = this.$t('tb_menu_notapproved');
            obj.btnContent = this.$t('tb_menu_firstaudit');
        }
        else if (this.recipeDraftData.RECIPE_STATE == 'O1')
        {
            obj.approverState = this.$t('tb_menu_firstauditpass');
            obj.btnContent = this.$t('tb_menu_secondaudit');
        }
        else if (this.recipeDraftData.RECIPE_STATE == 'O2')
        {
             obj.approverState = this.$t('tb_menu_secondauditpass');
            obj.btnContent = this.$t('tb_menu_thirdaudit');
        }
        else if (this.recipeDraftData.RECIPE_STATE == 'Y')
        {
            obj.approverState = this.$t('tb_menu_thirdauditpass');
            obj.btnContent = this.$t('tb_menu_auditover');
        }
        else
        {
            obj.approverState = this.$t('tb_menu_thirdauditfail');
            obj.btnContent = this.$t('tb_menu_auditfail');
        }

        return obj;
        }
    },
    watch:{
        "formDataRecipeSetting.EqpType":{
        handler(newVal,oldVal){
            if(newVal)
            this.eqpTypeChangedEvent()
        }
        },
        "formDataRecipeSetting.ModelId":{
        handler(newVal,oldVal){
            if(newVal)
            this.modelIdChangedEvent()
        }
        },
        "formDataRecipeSetting.EqpId":{
        handler(newVal,oldVal){
            // if(newVal)
            this.eqpIdChangedEvent()
        }
        }
    },
    methods: {
        recipeSettingLock(row) {
            console.log(row.RECIPE_VER);
            if(row.RECIPE_STATE!='Y'){
                this.$show.openWarning(this.$t('tb_menu_unabletolock'))
                return
            }

            if(this.formDataTarget.tvRemark ===''){
                this.$show.openWarning(this.$t('tb_menu_unabletolock1'))
                return
            }
            this.$confirm(this.$t('alert_recipe_setting_001')).then(type => {  //'确认此操作？'
                if (type === 'confirm') {
                    this.loading = true;
                    this.$api.Recipe.RecipeSettingLockPreview(row.RECIPE_STATE, row.MODEL_ID, row.EQP_ID, row.MAIN_RECIPE_ID, row.PROD_TYPE, row.RECIPE_VER, this.formDataTarget.tvRemark //curRow.REMARK   // row.RECIPE_ID
                        ).then(result => {
                        if (result) {
                            console.log(result)
                            if (result.data.IsOk === true) {
                                this.$confirm(this.$t('alert_recipe_setting_001') + result.data.Msg).then(type => {
                                    if (type === 'confirm') {
                                        this.loading = true;
                                        let prodId = row.PROD_ID === undefined ? "" :  row.PROD_ID
                                        let procPkgId = row.PROC_PKG_ID === undefined ? "" :  row.PROC_PKG_ID
                                        // this.$api.Recipe.RecipeSettingLockAction(row.RECIPE_STATE, row.MODEL_ID, row.EQP_ID, row.MAIN_RECIPE_ID, row.PROD_TYPE, row.RECIPE_VER, this.formDataTarget.tvRemark //curRow.REMARK   // row.RECIPE_ID
                                        this.$api.Recipe.RecipeSettingLockAction(row.RECIPE_STATE, row.MODEL_ID, row.EQP_ID, row.RECIPE_ID,  row.MAIN_RECIPE_ID,row.PROD_TYPE, row.RECIPE_VER, this.formDataTarget.tvRemark //curRow.REMARK   // row.RECIPE_ID
                                            , row.UPLOAD_EQP_ID, prodId, procPkgId).then(result => {
                                            if (result) {
                                                console.log(result)
                                                if (result.data.IsOk === true) {
                                                    this.$show.execSuccess()
                                                    this.queryRecipeSetting();
                                                } else if (result.data.IsOk === false) {
                                                    this.$show.openFailed(result.data.Msg)
                                                }
                                                this.loading = false;
                                            }
                                        })
                                            .catch(function (error) {
                                                console.log(error);
                                                this.$show.openFailed(error);
                                                this.loading = false;
                                            });
                                    }
                                });
                            } else if (result.data.IsOk === false) {
                                this.$show.openFailed(result.data.Msg)
                            }
                            this.loading = false;
                        }
                    })
                        .catch(function (error) {
                            console.log(error);
                            this.$show.openFailed(error);
                            this.loading = false;
                        });
                }
            });


        },
        dialogRecipeApproveConfirm(row) {
            //this.recipeDraftData = row;
            console.log(row.RECIPE_VER);
            const curRow = row
            this.recipeDraftData = {};
            Object.assign(this.recipeDraftData, curRow)
            
            console.log(this.recipeDraftData.RECIPE_VER);

            /*刷新数据*/
            this.getRecipeParamData();
            this.recipeDetailIsShow = true;
        },
        getRecipeParamData() {
            this.GoldenParaCardList = [];
            console.log(this.recipeDraftData.RECIPE_ID)
            this.$api.Recipe.GetParamSpecListPre(this.recipeDraftData.MODEL_ID, this.recipeDraftData.EQP_ID, this.recipeDraftData.RECIPE_ID, this.recipeDraftData.PROD_TYPE, this.recipeDraftData.RECIPE_VER)
                .then(result => {
                    if (result) {
                        if(result.data.IsOk === true){
                            console.log(result.data.List);
                            this.GoldenParaCardList =  result.data.List;
                        }
                        else if(result.data.Msg){
                            this.$notify({
                                type:'warning',
                                message:result.data.Msg
                            })
                        }
                    }
                })
        },
        recipeSettingUnlock(row) {
            console.log(row.RECIPE_VER);
            if(row.RECIPE_STATE!='N'){
                //ExceptionMsgBox.This.ShowMessageBox(MessageType.Warning, "当前状态不符合,无法锁定！", this.Text);
                this.$show.openWarning(this.$t('tb_menu_unabletounlock'))
                return
            }

            if(this.formDataTarget.tvRemark ===''){
                //ExceptionMsgBox.This.ShowMessageBox(MessageType.Warning, "当前状态不符合,无法锁定！", this.Text);
                this.$show.openWarning(this.$t('tb_menu_unabletounlock1'))
                return
            }
            this.$confirm(this.$t('alert_recipe_setting_001')).then(type => {  //'确认此操作？'
                if (type === 'confirm') {
                    this.loading = true;
                    let prodId = row.PROD_ID === undefined ? "" :  row.PROD_ID
                    let procPkgId = row.PROC_PKG_ID === undefined ? "" :  row.PROC_PKG_ID
                    // this.$api.Recipe.RecipeSettingUnlockAction(row.RECIPE_STATE, row.MODEL_ID, row.EQP_ID, row.MAIN_RECIPE_ID, row.PROD_TYPE, row.RECIPE_VER, this.formDataTarget.tvRemark //row.REMARK   //row.RECIPE_ID
                    this.$api.Recipe.RecipeSettingUnlockAction(row.RECIPE_STATE, row.MODEL_ID, row.EQP_ID, row.RECIPE_ID,row.MAIN_RECIPE_ID, row.PROD_TYPE, row.RECIPE_VER, this.formDataTarget.tvRemark //row.REMARK   //row.RECIPE_ID
                        , row.UPLOAD_EQP_ID, prodId, procPkgId).then(result => {
                        if (result) {
                            console.log(result)
                            if (result.data.IsOk === true) {
                                this.$show.execSuccess()
                                this.queryRecipeSetting();
                            } else if (result.data.IsOk === false) {
                                this.$show.openFailed(result.data.Msg)
                            }
                            this.loading = false;
                        }
                    })
                        .catch(function (error) {
                            console.log(error);
                            this.$show.openFailed(error);
                            this.loading = false;
                        });
                }
            });
        },
        queryRecipeSetting() {
            this.formDataTarget = {
                EqpType: '',
                ModelId: '',
                EqpId: '',
                tvRemark: ''
            }
            this.tableDataRecipeDraft = []
            if(this.formDataRecipeSetting.EqpType.isNullOrWhiteSpace())   // 请选择查询的设备类型！
            {
                this.$show.openWarning(this.$t('alert_recipe_download_001'))
                return
            }
            if(this.formDataRecipeSetting.ModelId.isNullOrWhiteSpace())   // 请选择查询的设备型号！
            {
                this.$show.openWarning(this.$t('alert_recipe_download_002'))
                return
            }

            let currPage = this.tablePage.currentPage;
            let start = 0;
            if(currPage === 1)
                start = 0;
            if(currPage > 1)
                start = (this.tablePage.currentPage -1) * this.tablePage.pageSize;

            let param = {
                EQP_TYPE: this.formDataRecipeSetting.EqpType,
                MODEL_ID: this.formDataRecipeSetting.ModelId,
                // RECIPE_ID: this.formDataRecipeApprove.RecipeId,  -->  改为 MAIN_RECIPE_ID  20211213
                MAIN_RECIPE_ID: this.formDataRecipeSetting.RecipeId,
                RECIPE_VER: this.formDataRecipeSetting.RecipeVer,
                EQP_ID: this.formDataRecipeSetting.EqpId,
                PROD_TYPE: this.formDataRecipeSetting.ProdType,
                RECIPE_STATE: (this.formDataRecipeSetting.RecipeState.indexOf('O') > 0 ? 'O' : this.formDataRecipeSetting.RecipeState),
                PAGE_SIZE: this.tablePage.pageSize,
                CURR_PAGE: this.tablePage.currentPage,
                }

            this.loading = true
            this.$api.Recipe.GetRecipeList4Setting(param)
                .then(result => {
                    if (result) {
                        console.log(result)
                        if(result.data.IsOk === true){
                            result.data.list.forEach(item => {
                                item.KEY_ID = item.RECIPE_ID + '_' + item.RECIPE_VER;
                                item.PARENT_ID = item.UPPER_RECIPE_ID == "" ? null : item.UPPER_RECIPE_ID + '_' + item.RECIPE_VER;
                            })
                            console.log(result.data.list)
                            this.tableDataRecipeDraft = this.$utils.toArrayTree(result.data.list, {
                                key: 'KEY_ID',
                                parentKey: 'PARENT_ID'
                            })
                            this.$notify({
                                type:'success',
                                message:this.$t('alert_querySuccess')
                            })
                        }

                    else if (result.data.IsOk === false) {
                            this.$show.openFailed(result.data.Msg)
                        }
                    }
                    this.loading = false
                })
                .catch(function (error) {
                    console.log(error)
                    this.loading = false
                    this.$show.openFailed(error)
                })
        },
        handlePageChange ({ currentPage, pageSize }) {
            this.tablePage.currentPage = currentPage
            this.tablePage.pageSize = pageSize
            this.queryRecipeSetting()
        },
        getProdTypeList() {
            this.prodTypeList = []
            this.$api.Recipe.InitComboProdType()
                .then(result => {
                    if (result) {
                        console.log(result)
                        if(result.data.IsOk === true){
                            result.data.list.forEach(item => {
                                this.prodTypeList.push({value:item.ENUM_VAL,label:item.ENUM_VAL})
                            })
                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
        },
        getEQPTypeList () {
            this.eqpTypeList = []
            //this.$api.Recipe.GetEQPTypeList()
            this.$api.eqpManagement.getAllEqpTypeInFact()
                .then(result => {
                    if (result) {
                        console.log(result)
                        result.data.forEach(item => {
                            //this.eqpTypeList.push({value:item.EQP_TYPE,label:item.EQP_TYPE})
                            this.eqpTypeList.push({id:item.value,value:item.value,label:item.label})
                        })

                        if(this.eqpTypeList && this.eqpTypeList.length>0){
                            this.$set(this.formDataRecipeSetting, 'EqpType', this.eqpTypeList[0]["value"])
                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
        },
        getEqpModelID () {
            this.modelIdList = []
            console.log(this.formDataRecipeSetting.EqpType)
            //this.$api.StripMap.GetEqpModelID(this.formDataRecipeSetting.EqpType)
            this.$api.eqpManagement.getAllEqpModelInFact(this.formDataRecipeSetting.EqpType)
                .then(result => {
                    if (result) {
                        console.log(result)
                        result.data.forEach(item => {
                            //this.modelIdList.push({value:item.MODEL_ID,label:item.MODEL_ID})
                            this.modelIdList.push({id:item.value,value:item.value,label:item.label})
                        })
                        if(this.modelIdList && this.modelIdList.length>0){
                            this.$set(this.formDataRecipeSetting, 'ModelId', this.modelIdList[0]["value"])
                        }else {
                            this.$set(this.formDataRecipeSetting, 'ModelId', '')
                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
        },
        getEQPListByModel () {
            this.eqpIdList = []
            console.log(this.formDataRecipeSetting.EqpType)
            console.log(this.formDataRecipeSetting.ModelId)
            //this.$api.StripMap.GetEQPListByModel(this.formDataRecipeSetting.EqpType,this.formDataRecipeSetting.ModelId)
            this.$api.eqpManagement.getAllEqpIdInFact(this.formDataRecipeSetting.EqpType, this.formDataRecipeSetting.ModelId)
                .then(result => {
                    if (result) {
                        console.log(result)
                        this.eqpIdList.push({value:'',label:'ALL'})
                        result.data.forEach(item => {
                            //this.eqpIdList.push({value:item.EQP_ID,label:item.EQP_ID})
                            this.eqpIdList.push({id:item.value,value:item.value,label:item.label})
                        })

                        if(this.eqpIdList && this.eqpIdList.length>0){
                            this.$set(this.formDataRecipeSetting, 'EqpId', this.eqpIdList[0]["value"])
                        }else {
                            this.$set(this.formDataRecipeSetting, 'EqpId', '')
                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
        },
        eqpTypeChangedEvent () {
            this.getEqpModelID()
            this.formDataRecipeSetting.ModelId = ''
            this.formDataRecipeSetting.EqpId = ''
            this.formDataRecipeSetting.RrcipeId = ''
            this.formDataRecipeSetting.RecipeVer = ''
        },
        modelIdChangedEvent () {
            this.getEQPListByModel()
            this.formDataRecipeSetting.EqpId = ''
            this.formDataRecipeSetting.RrcipeId = ''
            this.formDataRecipeSetting.RecipeVer = ''
            // this.recipeIdList = []
            // this.$api.Recipe.InitComboRecipeList(this.formDataRecipeSetting.ModelId, 'ALL') //this.formDataRecipeSetting.EqpId
            //     .then(result => {
            //         if (result) {
            //             console.log(result)
            //             if(result.data.IsOk === true){
            //                 result.data.list.forEach(item => {
            //                     this.recipeIdList.push({value:item.RECIPE_ID,label:item.RECIPE_ID})
            //                 })
            //             }
            //         }
            //     })
            //     .catch(function (error) {
            //         console.log(error)
            //         this.$show.openFailed(error)
            //     })
        },
        eqpIdChangedEvent () {
            this.formDataRecipeSetting.RecipeId = ''
            this.formDataRecipeSetting.RecipeVer = ''
            this.recipeIdList = []
            this.$api.Recipe.InitComboRecipeList(this.formDataRecipeSetting.ModelId, this.formDataRecipeSetting.EqpId, true, this.formDataRecipeSetting.ProdType)
                .then(result => {
                    if (result) {
                        if(result.data.IsOk === true){
                            result.data.list.forEach(item => {
                                this.recipeIdList.push({value:item.RECIPE_ID,label:item.RECIPE_ID})
                                // this.recipeIdList.push({value:item.MAIN_RECIPE_ID,label:item.MAIN_RECIPE_ID})
                            })
                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
        },

        recipeIdChangeEvent() {
            this.recipeVerList = []
            if (!this.formDataRecipeSetting.RecipeId.isNullOrWhiteSpace()) {
                let param = {
                    //EQP_ID: this.formDataRecipeApprove.RecipeType == "3" ? "" : "ALL", //3 子程序
                    EQP_ID: this.formDataRecipeSetting.EqpId,
                    RECIPE_ID: this.formDataRecipeSetting.RecipeId,
                    MODEL_ID: this.formDataRecipeSetting.ModelId,
                    PROD_TYPE:  this.formDataRecipeSetting.ProdType,
                }
                //this.$api.Recipe.InitComboRecipeVerList(this.formDataRecipeSetting.RecipeId, this.formDataRecipeSetting.EqpId, this.formDataRecipeSetting.ModelId)
                this.$api.Recipe.GetRecipeVerList(param)
                .then(result => {
                    if (result) {
                        if(result.data.IsOk === true){
                            if(result.data.list.length > 0){
                                result.data.list.forEach(item => {
                                    this.recipeVerList.push({value:item.RECIPE_VER,label:item.RECIPE_VER})
                                    // this.recipeVerList.push({label: item.label, value: item.value})                                    
                                })
                                this.recipeVerList.unshift({value: '',label:'ALL'})
                            }


                            // if(this.formDataRecipeSetting.RecipeType === 'Sup'){
                            //     this.formDataRecipeSetting.RecipeVer = this.recipeVerList.length>0?this.recipeVerList[0].value:''
                            // }
                            // else{
                            //     this.formDataRecipeSetting.RecipeVer = this.recipeVerList.length>1?this.recipeVerList[1].value:(this.recipeVerList.length>0?this.recipeVerList[0].value:'')
                            // }

                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
            
            }
                
        },

        getRecipeStateList() {
            this.recipeStateList = []
            this.$api.Recipe.InitComboRecipeState()
                .then(result => {
                    if (result) {
                        console.log(result)
                        if(result.data.IsOk === true){
                            result.data.list.forEach(item => {
                                this.recipeStateList.push({value:item.ENUM_VAL,label:item.ENUM_VAL})
                            })
                        }
                    }
                })
                .catch(function (error) {
                    console.log(error)
                    this.$show.openFailed(error)
                })
        }
    }
}
</script>

<style type="scss" scoped>
    .recipe-setting-container .recipe-setting-header {
        height: auto !important;
    }
    .recipe-setting-container .recipe-setting-footer {
        height: 70px!important;
    }
    .recipe-setting-container  .vxe-frm-item {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container  .vxe-frm-item-narrow {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container  .vxe-frm-item-wide {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container  .vxe-frm-item-wideMax {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container  .vxe-frm-item-wideMaxPlus {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container  .vxe-frm-item-wideMaxPlus2 {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container  .vxe-frm-item-middle {
        padding: .5em .8em .5em .5em!important;
    }
    .recipe-setting-container .recipe-setting-main  .vxe-frm-item-narrow .content-input,
    .recipe-setting-container .recipe-setting-header  .vxe-frm-item-narrow .content-input{
        width:120px!important;
    }
    .recipe-setting-container .recipe-setting-main  .vxe-frm-item-narrowMin .content-input,
    .recipe-setting-container .recipe-setting-header  .vxe-frm-item-narrowMin .content-input{
        width:80px!important;
    }
    .recipe-setting-container .recipe-setting-main  .vxe-frm-item-wideMax .content-input,
    .recipe-setting-container .recipe-setting-header  .vxe-frm-item-wideMax .content-input{
        width:370px!important;
    }
    .recipe-setting-container .recipe-setting-main  .vxe-frm-item-wideMaxPlus .content-input,
    .recipe-setting-container .recipe-setting-header  .vxe-frm-item-wideMaxPlus .content-input{
        width:666px!important;
    }

    .recipe-setting-container .recipe-setting-footer  .vxe-frm-item-wideMaxPlus2 .content-input{
        width:30vw!important;
    }
    .recipe-setting-container .recipe-setting-main  .vxe-frm-item-wide .content-input,
    .recipe-setting-container .recipe-setting-header  .vxe-frm-item-wide .content-input{
        width:300px!important;
    }
    .recipe-setting-container .recipe-setting-main  .vxe-frm-item-middle .content-input,
    .recipe-setting-container .recipe-setting-header  .vxe-frm-item-middle .content-input{
        width:220px!important;
    }

    .recipe-setting-container .recipe-setting-header .rowRowHeight {
        height: 60px!important;
    }
    .recipe-setting-container .recipe-setting-main .rowRowHeight {
        height: 60px!important;
    }

    .rowRowHeightModal {
        height: 40px!important;
    }
    .rowRowHeightModalX {
        height: 80px!important;
    }

    .recipe-setting-container  .vxe-frm-item-wideMax >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }
    .recipe-setting-container  .vxe-frm-item-narrowMin >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }
    .recipe-setting-container  .vxe-frm-item-wide >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }
    .recipe-setting-container  .vxe-frm-item-narrow >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }
    .recipe-setting-container  .vxe-frm-item-middle >>> .vxe-input--inner {
        color: #606266;
        background-color: #f3f3f3;
    }
    .recipe-setting-container  .vxe-frm-item-wideMaxPlus >>> .vxe-input--inner {
        color: #db4245;
        background-color: #ffffff;
        border-style: none;
    }
    .recipe-setting-container  .vxe-frm-item-wideMaxPlus2 >>> .vxe-input--inner {
        color: #db4245;
        background-color: #ffffff;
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
        height:423px;
    }
    .item {
        /*width: 20px;*/
        /*height: 30px;*/
        /*background-color: red;*/
        margin: 8px 4px 0px 4px;
        align-self: center;
    }
    .recipe-setting-modal-container .recipe-setting-modal-main {
        padding: 1px 20px 5px 20px!important;
    }

    .recipe-setting-modal-container .recipe-setting-modal-aside  .vxe-frm-item-narrow .content-input{
        width:120px!important;
    }
    .recipe-setting-modal-container .recipe-setting-modal-aside  .vxe-frm-item-narrowMin .content-input{
        width:80px!important;
    }
    .recipe-setting-modal-container .recipe-setting-modal-aside  .vxe-frm-item-wideMax .content-input{
        width:370px!important;
    }
    .recipe-setting-modal-container .recipe-setting-modal-aside  .vxe-frm-item-wide .content-input{
        width:300px!important;
    }
    .recipe-setting-modal-container .recipe-setting-modal-aside  .vxe-frm-item-middle .content-input{
        width:200px!important;
    }

    .el-header,.el-footer, .el-main{padding: 0;}

    
    .recipe-approve-confirm-container {
    height: 100%;
    }

    .recipe-approve-confirm-container-main {
    height: 100%;
    }

    .recipe-approve-confirm-container-header {
    padding: 0px;
    height: 90vh;
    }


    .recipe-approve-confirm-main {
    padding: 1px 20px 5px 20px !important;
    /*background-color: #1f2d3d;*/
    width: 1378;
    /*background-color: #ffffff;*/
    height: 100%;
    }

    /*.recipe-approve-confirm-main-main{*/
    /*  background-color: #ffffff;*/
    /*  width: 1400px;*/
    /*  !*background-color: #ffffff;*!*/
    /*  height: 600px;*/
    /*}*/

    .recipe-approve-confirm-aside {
    width: 320px !important;
    background-color: #ffffff;
    height: 100%;
    }

    .recipe-approve-confirm-scrollbar {
    height: 100%;
    }

    /*隐藏x轴滚动条*/
    .recipe-approve-confirm-scrollbar >>> .el-scrollbar__wrap {
    overflow-x: hidden;
    }


    .recipe-approve-confirm-container .vxe-frm-item-narrow {
    padding: .5em .8em .5em .5em !important;
    }


    .recipe-approve-confirm-container .recipe-approve-confirm-aside .vxe-frm-item-wide .content-input {
    width: 270px !important;
    }

    .recipe-approve-confirm-container .vxe-frm-item-middle {
    padding: .5em .8em .5em .5em !important;
    }


    .recipe-approve-confirm-container .recipe-approve-confirm-aside .vxe-frm-item-middle .content-input {
    width: 220px !important;
    }

    .recipe-approve-confirm-tabs {
    width: 90% !important;
    height: 100% !important;
    }

    .recipe-approve-confirm-main-tabs {
    width: 100%;
    height: 100%;
    }

    .recipe-approve-confirm-main-pane {
    width: 100%;
    height: 100%;
    }


    .recipe-approve-confirm-container .recipe-approve-confirm-aside .rowRowHeight {
    height: 45px !important;
    }

    .recipe-approve-confirm-container .recipe-approve-confirm-main .vxe-toolbar-low {
    margin-top: -7px !important;
    margin-bottom: -6px !important;
    }

    .recipe-approve-confirm-container .vxe-frm-item-wide >>> .vxe-input--inner {
    /*color: #606266;*/
    /*background-color: #f3f3f3;*/
    }

    .recipe-approve-confirm-container .vxe-frm-item-narrow >>> .vxe-input--inner {
    /*color: #606266;*/
    /*background-color: #f3f3f3;*/
    }

    .recipe-approve-confirm-container .vxe-frm-item-middle >>> .vxe-input--inner {
    /*color: #606266;*/
    /*background-color: #f3f3f3;*/
    }

    .recipe-approve-confirm-container .recipe-approve-confirm-footer .recipe-uplaod-btn {
    width: 114px !important;
    }

    .recipe-approve-confirm-container .recipe-approve-confirm-footer .aisde-btn-row .vxe-frm-item {
    padding: .5em .8em .5em .2em !important;
    }

    .recipe-approve-confirm-container .recipe-approve-confirm-footer {
    padding: 0px !important;
    }

    .recipe-approve-confirm-container .recipe-approve-confirm-main .recipe-approve-confirm-frm {
    height: 100% !important;
    }

    .box {
    display: flex;
    overflow: auto;
    /* background-color: #ffffff; */
    height: 80vh;
    border-style: solid;
    }

    .box1 {
    /* display: flex;
    overflow: auto;
    flex-wrap: wrap;
    background-color: #1f2d3d;
    height: 80vh;
    width:auto; */

    
    /* height: 100%;
    width:100%; */
    flex-direction: row;
    justify-content: left;
    align-items: center;
    align-content: center;
    background-color: #1f2d3d;
    /* !*margin-left: -5px;*! */
    display: flex;
    flex-wrap: wrap;
    /* overflow: auto; */
    }

    .param-card {
    margin: 8px 8px 8px 8px;
    align-self: center;
    }

    .recipe-approve-confirm-btn {
    width: 180px!important;
    height: 35px !important;
    }
    .el-row{
        background-color: #fff;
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