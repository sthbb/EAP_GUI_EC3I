<template>
  <el-container class="content">
    <!-- 程序审核 -->
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formDataRecipeApprove">
            <!-- 增加工厂编号是为了查配方审核的权限 -->
            <vxe-form-item span="3" :title="$t('tb_eqplv_facid')" field="FAC_ID">
              <template v-slot>
                <fac v-model="formDataRecipeApprove.FAC_ID" :placeholder="$t('please_choose')">
                </fac>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_eqpType')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.EqpType"
                :placeholder="$t('please_choose')" @change="eqpTypeChangedEvent" style="width: 100px">
                <vxe-option v-for="(item, index) in eqpTypeList" :key="index" :value="item" :label="item"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_upload_modelId')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.ModelId"
                :placeholder="$t('please_choose')" @change="modelIdChangedEvent" style="width: 100px">
                <vxe-option v-for="modelId in modelIdList" :key="modelId.value" :value="modelId.value"
                  :label="modelId.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_download_recipeIds')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.RecipeId"
                :placeholder="$t('please_choose')" @change="recipeIdChangeEvent">
                <vxe-option v-for="recipeId in recipeIdList" :key="recipeId.value" :value="recipeId.value"
                  :label="recipeId.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_download_prodType')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.ProdType"
                :placeholder="$t('please_choose')" style="width: 100px">
                <vxe-option v-for="prodType in prodTypeList" :key="prodType.value" :value="prodType.value"
                  :label="prodType.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>

            <vxe-form-item class="vxe-frm-item" :title="
              formDataRecipeApprove.RecipeType == '3'
                ? $t('frm_item_recipe_approve_unitRecipeState')
                : $t('frm_item_recipe_approve_motherRecipeState')
            ">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.RecipeState"
                :placeholder="$t('please_choose')" style="width: 100px">
                <vxe-option v-for="recipeState in recipeStates" :key="recipeState.value" :value="recipeState.value"
                  :label="recipeState.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="
              formDataRecipeApprove.RecipeType == '3'
                ? $t('frm_item_recipe_approve_unitRecipeVer')
                : $t('frm_item_recipe_approve_motherRecipeVer')
            ">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.RecipeVer"
                :placeholder="$t('please_choose')" style="width: 100px">
                <vxe-option v-for="recipeVer in recipeVers" :key="recipeVer.value" :value="recipeVer.value"
                  :label="recipeVer.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_recipe_approve_recipeType')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.RecipeType"
                :placeholder="$t('please_choose')" @change="recipeTypeChangeEvent">
                <vxe-option v-for="recipeType in recipeTypes" :key="recipeType.value" :value="recipeType.value"
                  :label="recipeType.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item v-if="formDataRecipeApprove.RecipeType == '1'" class="vxe-frm-item"
              :title="$t('frm_item_recipe_approve_recipeType')" v-show="false">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.EqpId" :placeholder="$t('please_choose')"
                v-show="false" style="width: 100px">
                <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                  :label="eqpId.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item v-else-if="formDataRecipeApprove.RecipeType == '2'" class="vxe-frm-item"
              :title="$t('frm_item_recipe_approve_unitRecipeState')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.UnitRecipeState"
                :placeholder="$t('please_choose')" style="width: 100px">
                <vxe-option v-for="recipeState in recipeStates" :key="recipeState.value" :value="recipeState.value"
                  :label="recipeState.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item v-else-if="formDataRecipeApprove.RecipeType == '3'" class="vxe-frm-item"
              :title="$t('frm_item_recipe_approve_unitEqpId')">
              <vxe-select class="content-input" v-model="formDataRecipeApprove.EqpId" placeholder="ALL"
                style="width: 100px">
                <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                  :label="eqpId.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar custom style="position: absolute; bottom: 0; right: 10px" ref="toolbar">
            <template v-slot:tools>
              <vxe-button :content="$t('btn_recipe_download_query')" icon="fa fa-search"
                @click="queryRecipeApproveAction"></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border show-overflow highlight-hover-row highlight-current-row resizable keep-source
        :auto-resize="true" ref="xTable" :loading="loading" :height="tableHeight" :data="tableDataRecipeDraft"
        :row-class-name="tableRowClassName" align="center" :scroll-y="{ gt: -1 }"
        :column-config="{ minWidth: '120px' }">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
        <vxe-table-column field="RECIPE_ID" :title="$t('frm_item_recipe_download_recipeId')" fixed="left"
          align="left"></vxe-table-column>
        <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipe_download_recipeVer')"></vxe-table-column>
        <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipe_download_recipeState')"></vxe-table-column>
        <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('frm_item_recipe_download_uploadEqpId')"></vxe-table-column>
        <vxe-table-column field="MODEL_ID" :title="$t('frm_item_recipe_download_modelId')"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('frm_item_recipe_download_eqpId')"></vxe-table-column>
        //设备编号
        <vxe-table-column field="PROD_ID" :title="$t('frm_item_recipe_download_prodId')"></vxe-table-column>
        //产品编号
        <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')"></vxe-table-column>
        //产品型号
        <vxe-table-column field="BYOFF_APPROVE_USER" width="160" :title="$t('frm_item_recipe_approve_recipeByoffUser')"></vxe-table-column>
        //ByOff维护人员
        <vxe-table-column field="BYOFF_APPROVE_TIME" width="160" :title="$t('frm_item_recipe_approve_recipeByoffTime')"></vxe-table-column>
        //ByOff维护时间
        <vxe-table-column field="REMARK" :title="$t('frm_item_recipe_approve_recipeByoffRemark')" width="160"></vxe-table-column>
        //ByOff维护描述

        //三级审核描述
        <vxe-table-column field="UPDATE_USER" :title="$t('frm_item_recipe_download_updateUser')" width="100"></vxe-table-column> //更新用户
        <vxe-table-column field="UPDATE_TIME" :title="$t('frm_item_recipe_download_updateTime')" width="180" align="center"></vxe-table-column> //更新时间
        <vxe-table-column field="BPM_PROC_ID" :title="$t('process_instance')" width="180"></vxe-table-column>
        <vxe-table-column fixed="right" :title="$t('a_action')" align="center" width="260">
          <template v-slot="{ row }">
            <template v-if="(row.RECIPE_STATE == 'A' && !row.BPM_PROC_ID) || row.RECIPE_STATE == 'N'">
              <vxe-button 
                icon="fa fa-play-circle-o" 
                title="发起审批" 
                type="text" 
                status="primary" 
                @click="createBpmProcess(row)">
              </vxe-button>
            </template>
            <template v-else>
              <vxe-button icon="fa fa-play-circle-o" title="发起审批" type="text" disabled></vxe-button>            
            </template>
            <template v-if="!!row.BPM_PROC_ID">
              <vxe-button 
                type="text" 
                icon="fa fa-connectdevelop" 
                status="primary" 
                :title="$t('tb_check_details')" 
                @click="detailEvent(row.BPM_PROC_ID)">
              </vxe-button>
            </template>
            <template v-else>
              <vxe-button icon="fa fa-connectdevelop" :title="$t('tb_check_details')" type="text" disabled></vxe-button>            
            </template>
            <vxe-button 
              icon="fa fa-cloud-upload" 
              :title="$t('byoff_manage')" 
              type="text" 
              status="primary"
              @click="dialogByOff(row)">
            </vxe-button>
            <vxe-button 
              icon="fa fa-cogs " 
              :title="$t('btn_approveRecipe')" 
              type="text" 
              status="primary"
              @click="dialogRecipeApproveConfirm(row)">
            </vxe-button>
            <!-- 一键审核 -->
            <template v-if="!!row.BPM_PROC_ID">
              <vxe-button 
                :label="$t('btn_approveRecipe')" 
                :title="$t('one_approval')" 
                icon="fa fa-check" 
                type="text" 
                disabled>
              </vxe-button>
            </template>
            <template v-else>
              <vxe-button v-if="row.RECIPE_STATE !== 'Y' && row.RECIPE_STATE !== 'N'" 
                :label="$t('btn_approveRecipe')"
                :title="$t('one_approval')" 
                icon="fa fa-check" 
                type="text" 
                status="success"
                @click="approveRecipe(row)">
              </vxe-button>
              <vxe-button v-else 
                :label="$t('btn_approveRecipe')" 
                :title="$t('one_approval')" 
                icon="fa fa-check" 
                type="text" 
                disabled>
              </vxe-button>
            </template>
            <!-- 审核流程查看 -->
              <el-popover
                v-if="approveConfigs&&approveConfigs.length>0"
                placement="top-start"
                trigger="hover"
                @show="toView(row)">
                <BaseApproval 
                  :approvalUsers="approvalUsers"
                  :approvalConfig="approveConfigs || []" approvalType="see"
                  :showState="true" />
                <vxe-button icon="fa fa-eye" :title="$t('btn_recipe_setting_view')" :label="$t('btn_recipe_setting_view')" type="text" status="primary"  slot="reference"></vxe-button>
              </el-popover>
            <recipe-approve-confirm :ref="row.RECIPE_ID + row.PROD_TYPE + tableDataRecipeDraft.indexOf(row)" 
              :recipe-draft-data="row" 
              :queryRecipeApprove="queryRecipeApproveAction">
            </recipe-approve-confirm>
            <by-off-file :ref="'byOffFile'+row.RECIPE_ID +row.RECIPE_VER+ row.PROD_TYPE + tableDataRecipeDraft.indexOf(row)" :recipeInfo="row"></by-off-file>
          </template>
        </vxe-table-column>
      </vxe-table>
    </el-main>

    <el-footer>
      <vxe-pager :loading="loading" :current-page="tablePage1.currentPage" :page-size="tablePage1.pageSize"
        :total="tablePage1.totalResult" :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]" style="background: #fff" @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>
    <vxe-modal class="def-vxe-modal" ref="myModelTrace" v-model="showModelTrace"
        type="alert"
        :title="$t('btn_trace_proc')"
        width="1024"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :before-hide-method="beforeHideMethod"
        :confirm-button-text="$t('btn_close')">
      <template v-solt:default> 
        <bpm-select ref="bpmSelectComp" :processId="processId"></bpm-select> 
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
import bpmSelect from "@/views/bpm/threeAuditSelect";
import recipeApproveConfirm from "./recipeApproveConfirm";
import fac from '@/component/select/facID/index';
import BaseApproval from "@/component/baseApproval.vue";
import byOffFile from "./byOffFile.vue"
import { re } from 'mathjs';
export default {
  name: "recipeApprove",
  components: {
    recipeApproveConfirm,
    fac,
    BaseApproval,
    byOffFile,
    bpmSelect
  },
  mounted() {
    console.log('recipeApprove','mounted');
    window.setTimeout(()=>{
      this.recipeTypes = [
      { label: this.$t("tb_menu_parentprogram"), value: "1" },
      { label: this.$t("tb_menu_subroutine"), value: "2" },
      { label: this.$t("tb_menu_subroutine1"), value: "3" },
    ];
    },10);
  },
  data() {
    return {
      loading: false,
      submitLoading: false,
      preventEvent: false,
      isShow: false,
      showModelTrace: false,
      processId: '',
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      formDataRecipeApprove: {
        FAC_ID: "",
        EqpType: this.GLOBAL.recipeApprove_eqpType,
        ModelId: this.GLOBAL.recipeApprove_eqpModel,
        EqpId: "",
        RecipeId: this.GLOBAL.recipeApprove_recipeId,
        ProdType: this.GLOBAL.recipeApprove_prodType,
        RecipeState: this.GLOBAL.recipeApprove_recipeState,
        RecipeVer: this.GLOBAL.recipeApprove_recipeVer,
        RecipeType: "1",
        UnitRecipeState: "",
      },
      eqpTypeList: [],
      modelIdList: [],
      eqpIdList: [],
      recipeIdList: [],
      prodTypeList: [
        { label: "P", value: "P" },
        { label: "E", value: "E" },
      ],
      recipeStates: [
        { label: "A", value: "A" },
        { label: "O1", value: "O1" },
        { label: "O2", value: "O2" },
        { label: "Y", value: "Y" },
        // { label: "O,O1,O2", value: "O,O1,O2" },
        { label: "N", value: "N" },
      ],
      recipeVers: [],
      recipeTypes: [
        { label: this.$t('tb_menu_parentprogram'), value: "1" },
        { label: this.$t('tb_menu_subroutine'), value: "2" },
        { label: this.$t('tb_menu_subroutine1'), value: "3" },
      ],
      tableHeight: "100%",
      tableDataRecipeDraft: [],
      needHighLightRowIndex: [],
      needHighLightBtnIndex: [],
      approveConfigs:[],
      approvalUsers: [],
    };
  },

  methods: {
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.queryRecipeApprove();
    },
    queryRecipeApproveAction() {
      this.tablePage1.currentPage = 1;
      this.queryRecipeApprove();
    },
    getEQPTypeList() {
      this.eqpTypeList = [];
      //this.eqpTypeList.push({value:'',label:'ALL'})
      this.$api.Common.getEqpType().then((result) => {
        this.eqpTypeList = result.data;
      })
        .then(() => {
          // this.$nextTick(() => {
          //   this.$refs.xTableRecipeDraft.doLayout();//解决错位问题
          // });
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    eqpTypeChangedEvent() {
      this.modelIdList = [];
      this.recipeIdList = [];
      this.eqpIdList = [];
      this.recipeVers = [];
      this.getEqpModelID();
      this.formDataRecipeApprove.ModelId = "";
      this.formDataRecipeApprove.RecipeId = "";
      this.formDataRecipeApprove.EqpId = "";
      this.formDataRecipeApprove.RecipeVer = "";
    },
    getEqpModelID() {
      this.modelIdList = [];
      //this.modelIdList.push({value:'',label:'ALL'})
      console.log(this.formDataRecipeApprove.EqpType);
      this.$api.StripMap.GetEqpModelID(this.formDataRecipeApprove.EqpType)
        .then((result) => {
          if (result) {
            console.log(result);
            result.data.forEach((item) => {
              this.modelIdList.push({
                value: item.MODEL_ID,
                label: item.MODEL_ID,
              });
            });
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    modelIdChangedEvent() {
      this.recipeIdList = [];
      this.eqpIdList = [];
      this.recipeVers = [];
      this.formDataRecipeApprove.RecipeId = "";
      this.formDataRecipeApprove.EqpId = "";
      this.formDataRecipeApprove.RecipeVer = "";
      this.getEQPListByModel();
      this.$api.Recipe.GetRecipeIDListFromDraft4Approve(
        this.formDataRecipeApprove.ModelId,
        ""
      ).then((result) => {
        if (result) {
          result.data.list.forEach((item) => {
            this.recipeIdList.push({
              label: item.RECIPE_ID,
              value: item.RECIPE_ID,
            });
          });
        }
      });
      // this.$api.Recipe.GetRecipeList(this.formDataRecipeApprove.ModelId, '',"0002")
      //     .then(result=>{
      //         if(result){
      //             result.data.list.forEach(item=>{
      //                 this.recipeIdList.push({label:item.RECIPE_ID,value:item.RECIPE_ID})
      //             })
      //         }
      //     })
    },
    getEQPListByModel() {
      this.formDataRecipeApprove.EqpId = "";
      this.eqpIdList = [];
      this.$api.StripMap.GetEQPListByModel(
        this.formDataRecipeApprove.EqpType,
        this.formDataRecipeApprove.ModelId
      )
        .then((result) => {
          if (result) {
            console.log(result);
            result.data.forEach((item) => {
              this.eqpIdList.push({ value: item.EQP_ID, label: item.EQP_ID });
            });
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    recipeTypeChangeEvent() {
      this.getRecipeVer();
      if (
        this.$api.Recipe.ModelList.indexOf(this.formDataRecipeApprove.ModelId) <
        0 ||
        this.formDataRecipeApprove.RecipeType == "1" ||
        this.formDataRecipeApprove.RecipeType == "3"
      ) {
        this.formDataRecipeApprove.RecipeVer = "";
      } else {
        if (this.recipeVers.length > 1) {
          this.formDataRecipeApprove.RecipeVer = this.recipeVers[1].value;
        }
      }
    },
    recipeIdChangeEvent() {
      this.getRecipeVer();
    },
    getRecipeVer() {
      this.recipeVers = [];
      if (!this.formDataRecipeApprove.RecipeId.isNullOrWhiteSpace()) {
        let param = {
          EQP_ID: this.formDataRecipeApprove.RecipeType == "3" ? "" : "ALL", //3 子程序
          RECIPE_ID: this.formDataRecipeApprove.RecipeId,
          MODEL_ID: this.formDataRecipeApprove.ModelId,
        };
        this.$api.Recipe.GetRecipeVerList(param).then((result) => {
          if (result) {
            if (result.data.IsOk) {
              result.data.list.forEach((item) => {
                this.recipeVers.push({
                  label: item.RECIPE_VER,
                  value: item.RECIPE_VER,
                });
              });
              if (result.data.list.length > 0) {
                if (this.formDataRecipeApprove.RecipeType != "1") {
                  //!=母程序
                  this.formDataRecipeApprove.RecipeVer =
                    result.data.list[1].RECIPE_VER;
                } else {
                  this.formDataRecipeApprove.RecipeVer =
                    result.data.list[0].RECIPE_VER;
                }
              }
            }
          }
        });
      }
    },
    //一键审核
    approveRecipe(row) {
      if (row.EQP_ID != "ALL") {
        this.$show.openInfo(this.$t("alert_recipe_approve_0006")); //子程序自动审核，不需要手动审核
        return;
      }
      if (row.RECIPE_STATE == "Y" || row.RECIPE_STATE == "N") {
        this.$show.openInfo(this.$t("alert_recipe_approve_0012")); //已经审核完成，无需再次一键审核!
        return;
      }

      this.$XModal
        .confirm(this.$t("alert_recipe_approve_0008"))
        .then((type) => {
          //'确认审核该程序？'
          if (type === "confirm") {
            // let param = {
            //   RECIPE_ID: row.RECIPE_ID,
            //   RECIPE_STATE: row.RECIPE_STATE,
            //   PROD_ID: row.PROD_ID,
            //   RECIPE_VER: row.RECIPE_VER,
            //   EQP_ID: row.EQP_ID,
            //   MODEL_ID: row.MODEL_ID,
            //   PROD_TYPE: row.PROD_TYPE,
            //   NEW_RECIPE_STATE: 'Y',
            //   EVENT_NAME: 'ApproveRecipe',
            // }
            let username = this.$storage.user.get().userId;
            let param = {
              RECIPE_ID: row.RECIPE_ID,
              RECIPE_STATE: row.RECIPE_STATE,
              PROD_ID: row.PROD_ID,
              RECIPE_VER: row.RECIPE_VER,
              EQP_ID: row.EQP_ID,
              MODEL_ID: row.MODEL_ID,
              PROD_TYPE: row.PROD_TYPE,
              NEW_RECIPE_STATE: "Y",
              EVENT_NAME: "ApproveRecipe",
              UPLOAD_EQP_ID: row.UPLOAD_EQP_ID,
              // BYOFF_APPROVE_USER: username,
              BYOFF_APPROVE_TIME: row.BYOFF_APPROVE_TIME??"",
              REMARK: "",
              // F_APPROVE_USER: row.F_APPROVE_USER ? row.F_APPROVE_USER : "",
              // F_APPROVE_TIME: row.F_APPROVE_TIME ? row.F_APPROVE_TIME : "",
              // F_APPROVE_DESC: row.F_APPROVE_DESC ? row.F_APPROVE_DESC : "",
              // S_APPROVE_USER: row.S_APPROVE_USER ? row.S_APPROVE_USER : "",
              // S_APPROVE_TIME: row.S_APPROVE_TIME ? row.S_APPROVE_TIME : "",
              // S_APPROVE_DESC: row.S_APPROVE_DESC ? row.S_APPROVE_DESC : "",
              // T_APPROVE_USER: row.T_APPROVE_USER ? row.T_APPROVE_USER : "",
              // T_APPROVE_TIME: row.T_APPROVE_TIME ? row.T_APPROVE_TIME : "",
              // T_APPROVE_DESC: row.T_APPROVE_DESC ? row.T_APPROVE_DESC : "",
              F_APPROVE_USER: username,
              S_APPROVE_USER: username,
              T_APPROVE_USER: username,
              UPDATE_USER: row.UPDATE_USER ? row.UPDATE_USER : "",
              UPDATE_TIME: row.UPDATE_TIME ? row.UPDATE_TIME : "",
            };

            //Todo 一键审核
            //直接审核
            this.$api.Recipe.ApproveRecipeByOneStep(param).then((result) => {
              if (result) {
                if (result.data.IsOk) {
                  this.queryRecipeApprove();
                  this.$show.execSuccess();
                } else {
                  this.$show.openFailed(result.data.Msg);
                }
              }
            });
          }
        });
    },
    queryRecipeApprove() {
      if (this.formDataRecipeApprove.EqpType.isNullOrWhiteSpace()) {
        this.$show.openFailed(this.$t("alert_recipe_approve_0001")); //请选择查询的设备类型
        return;
      }
      if (this.formDataRecipeApprove.ModelId.isNullOrWhiteSpace()) {
        this.$show.openFailed(this.$t("alert_recipe_approve_0002")); //请选择查询的设备型号
        return;
      }
      if (
        this.formDataRecipeApprove.RecipeState.isNullOrWhiteSpace() &&
        this.formDataRecipeApprove.RecipeId.isNullOrWhiteSpace()
      ) {
        this.$show.openFailed(this.$t("alert_recipe_approve_0003")); //请选择查询的程序状态
        return;
      }
      if (
        this.formDataRecipeApprove.RecipeType == "2" &&
        this.formDataRecipeApprove.RecipeId.isNullOrWhiteSpace()
      ) {
        //子母程序
        this.$show.openFailed(this.$t("alert_recipe_approve_0004")); //查看子母程序需先选择母程序名称
        return;
      }
      if (
        this.formDataRecipeApprove.RecipeType == "2" &&
        this.formDataRecipeApprove.RecipeVer.isNullOrWhiteSpace() &&
        !this.formDataRecipeApprove.RecipeId.isNullOrWhiteSpace()
      ) {
        //子母程序
        this.$show.openFailed(this.$t("alert_recipe_approve_0005")); //查看子母程序需先选择母程序版本
        return;
      }
      
      let param = {
        EQP_TYPE: this.formDataRecipeApprove.EqpType,
        MODEL_ID: this.formDataRecipeApprove.ModelId,
        RECIPE_ID: this.formDataRecipeApprove.RecipeId || "NULL",
        RECIPE_VER: this.formDataRecipeApprove.RecipeVer || "NULL",
        EQP_ID: `${this.formDataRecipeApprove.RecipeType === "3"
          ? this.formDataRecipeApprove.EqpId : "ALL"}`,
        PROD_TYPE: this.formDataRecipeApprove.ProdType,
        RECIPE_TYPE: this.formDataRecipeApprove.RecipeType,
        RECIPE_STATE: this.formDataRecipeApprove.RecipeState,
        UNIT_RECIPE_STATE: `${this.formDataRecipeApprove.RecipeType === "2"
          ? this.formDataRecipeApprove.UnitRecipeState
          : ''}`,
        PAGE_SIZE: this.tablePage1.pageSize,
        CURR_PAGE: this.tablePage1.currentPage,
      };
      this.tableDataRecipeDraft = []
      this.$api.Recipe.queryRecipeListApprove(param)
        .then((result) => {
          if (result) {
            if (result.data.IsOk) {
              if (result.data.list.length > 0) {
                this.$show.openSuccess(this.$t('tb_menu_datasuccess'));
                this.tableDataRecipeDraft = result.data.list;
                this.tablePage1.totalResult = result.data.totalRecords;
              } else if (result.data.list.length == 0) {
                this.$show.not_find_data();
              } else {
                this.tableDataRecipeDraft = [];
                this.tablePage1.totalResult = 0;
                this.$show.openFailed(this.$t('tb_menu_datafail'));
              }
            }
          }
        })
        .then(() => {
          //高亮展示当前用户需要审批的RECIPE
          //this.changeApproverSettingByUser(param);
        })
        .then(() => {
          //el-table用到此处注释
          // this.$nextTick(() => {
          //   this.$refs.xTableRecipeDraft.doLayout();//解决错位问题
          // });
        });
    },
    async dialogRecipeApproveConfirm(row) {
      const xRecipeApprovenfirm = this.$refs[this.getConfirmRefId(row)]
      //显示弹窗
      xRecipeApprovenfirm.recipeApproveConfirmIsShow = true;
      //查询审批详细信息
      const wfDict = await this.getApproveInfoGroupByNode(row['BPM_PROC_ID'])
      if(!!wfDict){ 
        Object.keys(wfDict)
              .map((wfNodeId,index)=>{
                let approveArr = this.$utils.toArray(wfDict[wfNodeId])    
                let approveUserStr = approveArr.map(item=>{ return item['HANDLER_NAME']; }).join(',')
                let lastFinishTime = approveArr.map(item=>{ return item['FINISH_TIME']; })
                                            //排序后的数组中第一个元素是最早的时间，最后一个元素是最新的时间
                                            .sort((a, b) => { return new Date(a) - new Date(b); })
                                            //返回只包含最后一个元素的新数组
                                            .slice(-1)[0];       
                switch(index){
                  case 0:
                    xRecipeApprovenfirm.recipeDraftData['F_APPROVE_USER'] = approveUserStr
                    xRecipeApprovenfirm.recipeDraftData['F_APPROVE_TIME'] = lastFinishTime
                    break;
                  case 1:
                    xRecipeApprovenfirm.recipeDraftData['S_APPROVE_USER'] = approveUserStr
                    xRecipeApprovenfirm.recipeDraftData['S_APPROVE_TIME'] = lastFinishTime
                    break;
                  case 2:
                    xRecipeApprovenfirm.recipeDraftData['T_APPROVE_USER'] = approveUserStr
                    xRecipeApprovenfirm.recipeDraftData['T_APPROVE_TIME'] = lastFinishTime
                    break;
                }
              })
      } 
    },
    dialogByOff(row){
      this.$refs[this.getByOffId(row)].isShow = true;
    },
    getByOffId(row) {
      return (
        'byOffFile'+row.RECIPE_ID+row.RECIPE_VER + row.PROD_TYPE + this.tableDataRecipeDraft.indexOf(row)
      );
    },
    getConfirmRefId(row) {
      return (
        row.RECIPE_ID + row.PROD_TYPE + this.tableDataRecipeDraft.indexOf(row)
      );
    },
    //根据用户 改变审核设置
    changeApproverSettingByUser(param) {
      if (this.tableDataRecipeDraft.length == 0) {
        return;
      }
      let username = this.$storage.user.get().userId;
      //查看当前工厂、工站、设备型号下的审核权限
      const { GetApproveConfig } = this.$api.eqpManagement;
      GetApproveConfig({
        approveType: 'Recipe',
        facId: this.formDataRecipeApprove.FAC_ID,
        modelId: this.formDataRecipeApprove.ModelId,
        eqpType: this.formDataRecipeApprove.EqpType
      }).then((res) => {
        if(!res.data.list)
        {
          this.$show.openWarning(this.$t('not_set_third_auditor'));
          return;
        }
        let isApprover = false; //当前用户是否是审核人员
        let approverLevel = ""; //当前用户的审核级别
        this.approveConfigs=res.data.list.APPROVE_CONFIG;
        let approveState=param.RECIPE_STATE.replaceAll('%','');
        console.log('------审核状态',approveState);
        let approveCfg=undefined;//审核配置
        if(approveState=='A')
        {
          approverLevel=1;
          //查询用户对应的审核配置是否存在
          approveCfg=this.approveConfigs.find(w=>w.APPROVE_USERS.indexOf(username)!=-1&&w.APPROVE_LEVEL==approverLevel);
          console.log()
          if(approveCfg)
          {
            isApprover=true;
          }
        }
        else if(approveState!='Y'&&approveState!='N')
        {
          //查询当前状态对应的配置信息
          approveCfg=this.approveConfigs.find(w=>w.APPROVE_STATE==approveState);
          if(approveCfg)
          {
            approverLevel=approveCfg.APPROVE_LEVEL+1;
            //查询下一级别是否可审核
            approveCfg=this.approveConfigs.find(w=>w.APPROVE_USERS.indexOf(username)!=-1&&w.APPROVE_LEVEL==approverLevel);
            if(approveCfg)
            {
              isApprover=true;
            }
          }
        }
        if (isApprover) {//是审核人员
          this.tableDataRecipeDraft.forEach((item) => {
            this.showApproveBtn(item);
          })
          return;
        }
        this.tableDataRecipeDraft.forEach((item) => {
            this.hiddenApproveBtn(item);
          })
      })
    },
    highLightRow(row) {
      //高亮行
      this.needHighLightRowIndex.push(this.getConfirmRefId(row));
      //修改按钮背景
      console.log(this.$refs[this.getConfirmRefId(row) + "btn"]);
      this.$refs[this.getConfirmRefId(row) + "btn"].$el.style.backgroundColor = "#FFC0CB";
      this.$refs[this.getConfirmRefId(row) + "btn"].$el.style.border =
        "#FFC0CB";
    },
    showApproveBtn(row) {
      //显示升级按钮
      console.log(this.$refs[this.getConfirmRefId(row)]);
      this.$refs[this.getConfirmRefId(row)].approveButtonIsShow = true;
    },
    hiddenApproveBtn(row) {
      //隐藏升级按钮
      console.log(1243345, this.getConfirmRefId(row));

      this.$refs[this.getConfirmRefId(row)].approveButtonIsShow = false;
      //还原原始按钮背景
      // this.$refs[this.getConfirmRefId(row) + "btn"].$el.style.backgroundColor = "#409EFF";
      // this.$refs[this.getConfirmRefId(row) + "btn"].$el.style.border = "#409EFF";
    },
    //高亮显示人员待审核的
    tableRowClassName({ row, rowIndex }) {
      console.log("tableRowClassName=" + row.RECIPE_ID);
      // console.log(row);
      if (this.needHighLightRowIndex.indexOf(this.getConfirmRefId(row)) > -1) {
        console.log("tableRowClassName=" + true);
        return "warning-row";
      } else {
        return "success-row";
      }
    },
    clearStatus() {
      //清楚之前的高亮状态
      this.needHighLightRowIndex = [];
    },
    // 查看审核
    async toView(data) {
      if(!this.approveConfigs)
      {
        return;
      }
      if(data.RECIPE_STATE=='Y')
      {
        this.approveConfigs.forEach(c=>{
          this.$set(c,"IS_APPROVE",true);
          this.$set(c,"FiNANL_APPROVE_USER",data.F_APPROVE_USER);
        });
        return;
      }
      let firstApproveCfg=this.approveConfigs[0]
      if(data.F_APPROVE_USER&&firstApproveCfg)
      {
        this.$set(firstApproveCfg,"IS_APPROVE",true);
        this.$set(firstApproveCfg,"FiNANL_APPROVE_USER",data.F_APPROVE_USER);
      }
      let secondApproveCfg=this.approveConfigs[1];
      if(data.S_APPROVE_USER&&secondApproveCfg)
      {
        this.$set(secondApproveCfg,"IS_APPROVE",true);
        this.$set(secondApproveCfg,"FiNANL_APPROVE_USER",data.S_APPROVE_USER);
      }
      let thirdApproveCfg=this.approveConfigs[2];
      if(data.T_APPROVE_USER&&thirdApproveCfg)
      {
        this.$set(thirdApproveCfg,"IS_APPROVE",true);
        this.$set(thirdApproveCfg,"FiNANL_APPROVE_USER",data.T_APPROVE_USER);
      }
      
    },
    //审核人员
    async getAllApprover() {
      const { GetAllApprover } = this.$api.eqpManagement;
      const { data: { list = [] } = {} } = (await GetAllApprover()) || {};
      this.approvalUsers = list;
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    },
    createBpmProcess(row){
      let facId = this.formDataRecipeApprove.FAC_ID??''
      let eqpType = this.formDataRecipeApprove.EqpType??'' 
      let modelId = this.formDataRecipeApprove.ModelId??''
      if(!facId){
        this.$show.openWarning(this.$t('alert_fac_id_error'))        
        return;
      }
      if(!modelId || row['MODEL_ID'] != modelId){        
        this.$show.openWarning(this.$t('tb_menu_cn_modelid'))
        return;
      }
      return new Promise((resolve) => {
        this.$api.bpm.getProcessBindList('Recipe', '', facId, eqpType, modelId)
            .then((res) => {
              if(!res.data.IsOk){            
                this.$show.openWarning(res.data.Msg)
                return;
              } 
              const bpmConfig = res.data.List[0]
              if(!bpmConfig){
                this.$show.openWarning('请先绑定流程！')
                return;
              }
              this.$api.bpm.createBpmProcess(row,bpmConfig,'Recipe').then((res) => {
                if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
                }
                this.formDataRecipeApprove.RecipeState = 'A'
                this.$show.execSuccess()
                this.queryRecipeApprove()        
              })
              resolve()
            }) 
            
      })
    },
    detailEvent(processId){
      this.processId = processId
      this.showModelTrace = true
    },
    getApproveInfoGroupByNode(processId) { 
      if(!processId){
        return;
      }
      this.loading = true
      return new Promise((resolve) => {
        this.$api.bpm.getApproveInfoGroupByNode(processId).then((res) => {
          this.loading = false
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          resolve(res.data.Dict)
        }) 
      })
    } 
  },
  created() {
    this.getEQPTypeList();
    this.getAllApprover();
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.toolbar)
    })
  }
};
</script>
<style>
.warning-row {
  background: #fff0f5;
}

.success-row {
  background: #ffffff;
}

.warning-btn {
  background: #fff0f5;
  border: #fff0f5;
}
</style>

<style scoped>
.recipe-approve-container .recipe-approve-main {
  padding: 1px 20px 5px 20px !important;
}

.recipe-approve-container .recipe-approve-header {
  height: 105px !important;
}

.recipe-approve-container .recipe-download-footer {
  height: 70px !important;
}

.recipe-approve-container .vxe-frm-item {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-container .vxe-frm-item-narrow {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-container .vxe-frm-item-wide {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-container .vxe-frm-item-wideMax {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-container .vxe-frm-item-middle {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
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
  width: 250px !important;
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
  height: 50px !important;
}

.recipe-approve-container .recipe-approve-main .rowRowHeight {
  height: 60px !important;
}

.recipe-approve-container .vxe-frm-item-wideMax>>>.vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.recipe-approve-container .vxe-frm-item-narrowMin>>>.vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.recipe-approve-container .vxe-frm-item-wide>>>.vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.recipe-approve-container .vxe-frm-item-narrow>>>.vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.recipe-approve-container .vxe-frm-item-middle>>>.vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}

.box {
  display: flex;
  flex-wrap: wrap;
  width: 911px;
  height: 423px;
}

.item {
  margin: 8px 4px 0px 4px;
  align-self: center;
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
