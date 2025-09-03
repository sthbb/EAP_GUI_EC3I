<template>
  <el-container class="content">
    <!-- 程序审核-前道 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form :data="formDataRecipeApprove" style="padding-left: 10px;">
          <vxe-form-item :title="$t('frm_item_recipe_upload_eqpType')">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.EqpType"
                :placeholder="$t('please_choose')"
                style="width: 100px"
              >
                <!--@change="eqpTypeChangedEvent""-->
                <vxe-option
                  v-for="eqpType in eqpTypeList"
                  :key="eqpType.value"
                  :value="eqpType.value"
                  :label="eqpType.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipe_upload_modelId')">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.ModelId"
                :placeholder="$t('please_choose')"
                style="width: 100px"
              >
                <!--@change="modelIdChangedEvent"-->
                <vxe-option
                  v-for="modelId in modelIdList"
                  :key="modelId.value"
                  :value="modelId.value"
                  :label="modelId.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_eqpId')">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.EqpId"
                :placeholder="$t('please_choose')"
              >
                <!--@change="eqpIdChangedEvent""-->
                <vxe-option
                  v-for="eqpId in eqpIdList"
                  :key="eqpId.value"
                  :value="eqpId.value"
                  :label="eqpId.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipe_download_recipeIds')">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.RecipeId"
                :placeholder="$t('please_choose')"
                @change="recipeIdChangeEvent"
              >
                <vxe-option
                  v-for="recipeId in recipeIdList"
                  :key="recipeId.value"
                  :value="recipeId.value"
                  :label="recipeId.label"
                ></vxe-option>
                <!-- <el-input v-model="formDataRecipeApprove.RecipeId" placeholder="请输入配方编号" ></el-input> -->
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipeVer')" :visible="false">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.RecipeVer"
                :placeholder="$t('please_choose')"
                style="width: 100px"
              >
                <vxe-option
                  v-for="recipeVer in recipeVers"
                  :key="recipeVer.value"
                  :value="recipeVer.value"
                  :label="recipeVer.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipe_download_prodType')">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.ProdType"
                :placeholder="$t('please_choose')"
                style="width: 100px"
              >
                <vxe-option
                  v-for="prodType in prodTypeList"
                  :key="prodType.value"
                  :value="prodType.value"
                  :label="prodType.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_recipeState')">
            <template #default>
              <vxe-select
                class="content-input"
                v-model="formDataRecipeApprove.RecipeState"
                :placeholder="$t('please_choose')"
                style="width: 100px"
              >
                <vxe-option
                  v-for="recipeState in recipeStates"
                  :key="recipeState.value"
                  :value="recipeState.value"
                  :label="recipeState.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item style="display:flex;float:right;"> </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          custom
          style="position: absolute;bottom: 0;right: 10px;"
          ref="Toolbar"
        >
          <template v-slot:tools>
            <vxe-button
              :content="$t('btn_recipe_download_query')"
              icon="fa fa-search"
              @click="queryRecipeApprove"
            ></vxe-button>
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
      :scroll-y="{ gt: -1 }"
      :data="tableDataRecipeDraft"
      :tree-config="{
        rowField: 'RECIPE_ID',
        parentField: 'UPPER_RECIPE_ID',
        accordion: true,
      }"
    >
      <vxe-table-column
        type="seq"
        width="60"
        :title="$t('tb_menu_index')"
        align="center"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column
        field="RECIPE_ID"
        :title="$t('frm_item_recipe_download_recipeId')"
        min-width="240"
        tree-node
        align="left"
      ></vxe-table-column>
      <vxe-table-column
        field="RECIPE_VER"
        :title="$t('frm_item_recipeVer')"
        width="80"
      ></vxe-table-column>
      <vxe-table-column
        field="RECIPE_STATE"
        :title="$t('frm_item_recipeState')"
        width="80"
      ></vxe-table-column>

      <vxe-table-column
        field="UPLOAD_EQP_ID"
        :title="$t('frm_item_recipe_download_uploadEqpId')"
        width="120"
      ></vxe-table-column>
      <vxe-table-column
        field="MODEL_ID"
        :title="$t('frm_item_recipe_download_modelId')"
        width="120"
      ></vxe-table-column>
      <vxe-table-column
        field="EQP_ID"
        :title="$t('frm_item_eqpId')"
        width="120"
      ></vxe-table-column>
      <vxe-table-column
        field="PROD_TYPE"
        :title="$t('frm_item_recipe_download_prodType')"
        width="80"
      ></vxe-table-column>
      <vxe-table-column
        field="IS_SEQUENCE"
        title="IS_SEQUENCE"
        width="130"
      ></vxe-table-column>
      <!-- <vxe-table-column field="BYOFF_APPROVE_USER" :title="$t('frm_item_recipe_approve_recipeByoffUser')" width="150"></vxe-table-column> -->
      <!-- <vxe-table-column field="BYOFF_APPROVE_TIME" :title="$t('frm_item_recipe_approve_recipeByoffTime')" width="150"></vxe-table-column> -->
      <vxe-table-column
        field="REMARK"
        title="描述"
        width="150"
        align="left"
      ></vxe-table-column>
      <vxe-table-column
        field="F_APPROVE_USER"
        :title="$t('frm_item_recipe_approve_recipeFirstUser')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="F_APPROVE_TIME"
        :title="$t('frm_item_recipe_approve_recipeFirstTime')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="F_APPROVE_DESC"
        :title="$t('frm_item_recipe_approve_recipeFirstRemark')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="S_APPROVE_USER"
        :title="$t('frm_item_recipe_approve_recipeSecondUser')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="S_APPROVE_TIME"
        :title="$t('frm_item_recipe_approve_recipeSecondTime')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="S_APPROVE_DESC"
        :title="$t('frm_item_recipe_approve_recipeSecondRemark')"
        width="180"
      ></vxe-table-column>
      <vxe-table-column
        field="T_APPROVE_USER"
        :title="$t('frm_item_recipe_approve_recipeThirdUser')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="T_APPROVE_TIME"
        :title="$t('frm_item_recipe_approve_recipeThirdTime')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="T_APPROVE_DESC"
        :title="$t('frm_item_recipe_approve_recipeThirdRemark')"
        width="150"
      ></vxe-table-column>
      <vxe-table-column
        field="UPDATE_USER"
        :title="$t('frm_item_recipe_download_updateUser')"
        width="120"
      ></vxe-table-column>
      <vxe-table-column
        field="UPDATE_TIME"
        :title="$t('frm_item_recipe_download_updateTime')"
        width="180"
      ></vxe-table-column>
      <vxe-table-column
        :title="$t('tb_col_action')"
        width="120"
        fixed="right"
        align="center"
      >
        <template #default="{ row }">
          <vxe-button
            v-if="row.IS_SEQUENCE == 'Y'"
            icon="fa fa-pencil"
            type="text"
            :title="$t('btn_dialogRecipeApproveConfirm')"
            @click="dialogRecipeApproveConfirm(row)"
          ></vxe-button>
          <!-- v-show="row.IS_SEQUENCE == 'Y'" -->
          <vxe-button
            v-if="row.IS_SEQUENCE == 'Y'"
            icon="fa fa-check"
            type="text"
            status="success"
            :title="$t('btn_immediatelyApprove')"
            @click="approveRecipe(row)"
          ></vxe-button>
          <!-- v-show="row.IS_SEQUENCE == 'Y'" -->
          <!-- 取消使用 components 2021-12-14  -->
          <!-- <recipe-approve-confirm :ref="row.RECIPE_ID+row.PROD_TYPE+tableDataRecipeDraft.indexOf(row)"
                                    :recipe-draft-data="row"></recipe-approve-confirm> -->
        </template>
      </vxe-table-column>
    </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager
      :loading="loading"
      :current-page="tablePage1.currentPage"
      :page-size="tablePage1.pageSize"
      :total="tablePage1.totalResult"
      :layouts="[
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'FullJump',
        'Sizes',
        'Total',
      ]"
      style="background: #fff"
      @page-change="handlePageChange"
    >
    </vxe-pager>
    </el-footer>

    <vxe-modal
      v-model="recipeApproveConfirmIsShow"
      id="myModal6"
      width="1378"
      height="911"
      min-width="1378"
      min-height="911"
      size="medium"
      resize
      storage
      transfer
    >
      <template #title>
        <span style="color: red;" v-text="recipeDraftData.RECIPE_ID"></span>
      </template>
      <template v-slot>
        <el-container class="recipe-approve-confirm-container">
          <el-aside class="recipe-approve-confirm-aside">
            <el-scrollbar class="recipe-approve-confirm-scrollbar">
              <template>
                <!-- <el-tabs v-model="activeName1" type="border-card"
                          class="recipe-approve-confirm-tabs">
                    <el-tab-pane label="用户管理" name="first"> -->
                <!-- <template v-slot> -->
                <vxe-form
                  class="recipe-approve-confirm-frm"
                  :data="recipeDraftData"
                  title-align="center"
                  title-width="108"
                >
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_upload_modelId')"
                  >
                    <!-- <el-tooltip class="item" effect="light" :content="recipeDraftData.MODEL_ID" placement="right"> -->
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.MODEL_ID"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                    <!-- </el-tooltip> -->
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_eqpId')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.EQP_ID"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_download_prodType')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.PROD_TYPE"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_download_recipeIds')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.RECIPE_ID"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipeState')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.RECIPE_STATE"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipeVer')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.RECIPE_VER"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>

                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_approveState')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="approveButtonContent.approverState"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_btn_approve_info')">
                    <template #default>
                      <vxe-input v-model="recipeDraftData.REMARK"></vxe-input>
                    </template>
                  </vxe-form-item>

                  <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_btn_approve')">
                    <template #default>
                      <vxe-button
                        class="recipe-approve-confirm-btn"
                        status="primary"
                        :content="approveButtonContent.btnContent"
                        @click="approveAction(true)"
                      ></vxe-button>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_approve_btn_approve')">
                    <template #default>
                      <vxe-button
                        class="recipe-approve-confirm-btn"
                        status="warning"
                        :content="$t('tb_menu_fail')"
                        @click="approveAction(false)"
                      ></vxe-button>
                    </template>
                  </vxe-form-item>

                  <!-- <vxe-form-item class="vxe-frm-item-narrow" 
                                        :title="$t('frm_item_recipe_approve_recipeByoffUser')">
                            <vxe-input v-model="recipeDraftData.BYOFF_APPROVE_USER" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                          </vxe-form-item>
                          <vxe-form-item class="vxe-frm-item-narrow" 
                                        :title="$t('frm_item_recipe_approve_recipeByoffTime')">
                            <vxe-input v-model="recipeDraftData.BYOFF_APPROVE_TIME" :placeholder="$t('tb_menu_disabled')" disabled></vxe-input>
                          </vxe-form-item> -->

                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeFirstUser')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.F_APPROVE_USER"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeFirstTime')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.F_APPROVE_TIME"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeFirstRemark')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.F_APPROVE_DESC"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>

                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeSecondUser')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.S_APPROVE_USER"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeSecondTime')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.S_APPROVE_TIME"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeSecondRemark')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.S_APPROVE_DESC"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>

                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeThirdUser')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.T_APPROVE_USER"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeThirdTime')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.T_APPROVE_TIME"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_approve_recipeThirdRemark')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.T_APPROVE_DESC"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>

                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_download_updateUser')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.UPDATE_USER"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>

                  <vxe-form-item
                    class="vxe-frm-item-narrow"
                    :title="$t('frm_item_recipe_download_updateTime')"
                  >
                    <template #default>
                      <vxe-input
                        v-model="recipeDraftData.UPDATE_TIME"
                        :placeholder="$t('tb_menu_disabled')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                </vxe-form>
                <!-- </template> -->
                <!-- </el-tab-pane>
                  </el-tabs> -->
              </template>
            </el-scrollbar>
          </el-aside>

          <el-container class="recipe-approve-confirm-container-main">
            <el-scrollbar class="recipe-approve-confirm-scrollbar">
              <template>
                <el-header class="recipe-approve-confirm-container-header">
                  <div class="box1">
                    <golden-para-card
                      class="param-card"
                      v-for="(item, index) in GoldenParaCardList"
                      :key="index"
                      :info="item"
                      :spec="item"
                    ></golden-para-card>
                  </div>
                </el-header>
                <el-main class="recipe-approve-confirm-main"> </el-main>
              </template>
            </el-scrollbar>
          </el-container>
        </el-container>
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
//import recipeApproveConfirm from "./recipeApproveConfirm";
import ParamCard from "./ParamCard";
import GoldenParaCard from "./GoldenParaCard";

export default {
  name: "recipeApprove",
  components: {
    // recipeApproveConfirm,
    ParamCard,
    GoldenParaCard,
  },
  data() {
    return {
      loading: false,
      isShow: false,
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      formDataRecipeApprove: {
        EqpType: this.GLOBAL.recipeApprovePre_eqpType,
        ModelId: this.GLOBAL.recipeApprovePre_eqpModel,
        EqpId: this.GLOBAL.recipeApprovePre_eqpId,
        RecipeId: "",
        ProdType: "P",
        RecipeState: "A",
        RecipeVer: "",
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
        { label: this.$t('tb_menu_tobereviewed'), value: "A" },
        { label: this.$t('tb_menu_reviewed'), value: "Y" },
      ],
      recipeVers: [],
      // recipeTypes: [
      //   {label: this.$t('tb_menu_parentprogram'), value: "1"},
      //   {label: this.$t('tb_menu_subroutine'), value: "2"},
      //   {label: this.$t('tb_menu_subroutine1'), value: "3"},
      // ],
      tableHeight: "100%",
      tableDataRecipeDraft: [],

      // ...

      recipeApproveConfirmIsShow: false,
      activeName1: "first",
      activeName2: "first",
      paramCardList: [],
      GoldenParaCardList: [],
      approveButtonStatus: this.$t('tb_menu_byoffaudit'),
      approverList: [],
      recipeDraftData: {
        RECIPE_ID: "",
        RECIPE_VER: "",
        RECIPE_STATE: "",
        UPLOAD_EQP_ID: "",
        MODEL_ID: "",
        EQP_ID: "",
        //设备编号
        PROD_ID: "",
        //产品编号
        PROD_TYPE: "",
        //产品型号
        BYOFF_APPROVE_USER: "",
        //ByOff维护人员
        BYOFF_APPROVE_TIME: "",
        //ByOff维护时间
        REMARK: "",
        //ByOff维护描述
        F_APPROVE_USER: "",
        //一级审核人员
        F_APPROVE_TIME: "",
        //一级审核时间
        F_APPROVE_DESC: "",
        //一级审核描述
        S_APPROVE_USER: "",
        //二级审核人员
        S_APPROVE_TIME: "",
        //二级审核时间
        S_APPROVE_DESC: "",
        //二级审核描述
        T_APPROVE_USER: "",
        //三级审核人员
        T_APPROVE_TIME: "",
        //三级审核时间
        T_APPROVE_DESC: "",
        //三级审核描述
        UPDATE_USER: "",
        //更新用户
        UPDATE_TIME: "",
        NEW_RECIPE_STATE: "",
      },
    };
  },
  
  watch: {
    "formDataRecipeApprove.EqpType": {
      handler(newVal, oldVal) {
        if (newVal) this.eqpTypeChangedEvent();
      },
    },
    "formDataRecipeApprove.ModelId": {
      handler(newVal, oldVal) {
        if (newVal) this.modelIdChangedEvent();
      },
    },
    "formDataRecipeApprove.EqpId": {
      handler(newVal, oldVal) {
        // if(newVal)
        this.eqpIdChangedEvent();
      },
    },
  },
  methods: {
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.queryRecipeApprove();
    },
    getEQPTypeList() {
      this.eqpTypeList = [];
      //this.eqpTypeList.push({value:'',label:'ALL'})
      //this.$api.StripMap.GetEQPTypeList()
      this.$api.eqpManagement
        .getAllEqpTypeInFact()
        .then((result) => {
          if (result) {
            console.log(result);
            result.data.forEach((item) => {
              //this.eqpTypeList.push({value: item.EQP_TYPE, label: item.EQP_TYPE})
              this.eqpTypeList.push({
                id: item.value,
                value: item.value,
                label: item.label,
              });
            });

            if (this.eqpTypeList && this.eqpTypeList.length > 0) {
              this.$set(
                this.formDataRecipeApprove,
                "EqpType",
                this.eqpTypeList[0]["value"]
              );
            }
          }
        })
        .catch(function(error) {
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
      //this.$api.StripMap.GetEqpModelID(this.formDataRecipeApprove.EqpType)
      this.$api.eqpManagement
        .getAllEqpModelInFact(this.formDataRecipeApprove.EqpType)
        .then((result) => {
          if (result) {
            console.log(result);
            result.data.forEach((item) => {
              //this.modelIdList.push({value: item.MODEL_ID, label: item.MODEL_ID})
              this.modelIdList.push({
                id: item.value,
                value: item.value,
                label: item.label,
              });
            });

            if (this.modelIdList && this.modelIdList.length > 0) {
              this.$set(
                this.formDataRecipeApprove,
                "ModelId",
                this.modelIdList[0]["value"]
              );
            } else {
              this.$set(this.formDataRecipeApprove, "ModelId", "");
            }
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    modelIdChangedEvent() {
      this.getEQPListByModel();
      this.formDataRecipeApprove.EqpId = "";
      this.formDataRecipeApprove.RrcipeId = "";
      this.formDataRecipeApprove.RecipeVer = "";

      this.recipeIdList = [];
      // this.eqpIdList = []
      // this.recipeVers = [];
      // this.formDataRecipeApprove.RecipeId = ''
      // this.formDataRecipeApprove.EqpId = '';
      // this.formDataRecipeApprove.RecipeVer = ''
      // this.getEQPListByModel();
      // this.$api.Recipe.GetRecipeIDListFromDraft4Approve(this.formDataRecipeApprove.ModelId, '')
      //     .then(result => {
      //       if (result) {
      //         result.data.list.forEach(item => {
      //           this.recipeIdList.push({label: item.RECIPE_ID, value: item.RECIPE_ID})
      //         })
      //       }
      //     })
      // // this.$api.Recipe.GetRecipeList(this.formDataRecipeApprove.ModelId, '',"0002")
      // //     .then(result=>{
      // //         if(result){
      // //             result.data.list.forEach(item=>{
      // //                 this.recipeIdList.push({label:item.RECIPE_ID,value:item.RECIPE_ID})
      // //             })
      // //         }
      // //     })
    },
    getEQPListByModel() {
      this.formDataRecipeApprove.EqpId = "";
      this.eqpIdList = [];
      //this.$api.StripMap.GetEQPListByModel(this.formDataRecipeApprove.EqpType, this.formDataRecipeApprove.ModelId)
      this.$api.eqpManagement
        .getAllEqpIdInFact(
          this.formDataRecipeApprove.EqpType,
          this.formDataRecipeApprove.ModelId
        )
        .then((result) => {
          if (result) {
            console.log(result);
            this.eqpIdList.push({ value: "", label: "ALL" });
            result.data.forEach((item) => {
              //this.eqpIdList.push({value: item.EQP_ID, label: item.EQP_ID})
              this.eqpIdList.push({
                id: item.value,
                value: item.value,
                label: item.label,
              });
            });

            if (this.eqpIdList && this.eqpIdList.length > 0) {
              this.$set(
                this.formDataRecipeApprove,
                "EqpId",
                this.eqpIdList[0]["value"]
              );
            } else {
              this.$set(this.formDataRecipeApprove, "EqpId", "");
            }
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    eqpIdChangedEvent() {
      this.recipeIdList = [];
      this.recipeVers = [];
      this.formDataRecipeApprove.RecipeId = "";
      this.formDataRecipeApprove.RecipeVer = "";
      this.$api.Recipe.InitComboRecipeList(
        this.formDataRecipeApprove.ModelId,
        this.formDataRecipeApprove.EqpId,
        false,
        this.formDataRecipeApprove.ProdType
      ).then((result) => {
        if (result) {
          if (result.data.IsOk === true) {
            result.data.list.forEach((item) => {
              this.recipeIdList.push({
                label: item.RECIPE_ID,
                value: item.RECIPE_ID,
              });
              // this.recipeIdList.push({label: item.MAIN_RECIPE_ID, value: item.MAIN_RECIPE_ID})
            });
          }
        }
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
          EQP_ID: this.formDataRecipeApprove.EqpId,
          RECIPE_ID: this.formDataRecipeApprove.RecipeId,
          MODEL_ID: this.formDataRecipeApprove.ModelId,
          PROD_TYPE: this.formDataRecipeApprove.ProdType,
        };
        this.$api.Recipe.GetRecipeVerList(param).then((result) => {
          if (result) {
            if (result.data.IsOk) {
              result.data.List.forEach((item) => {
                this.recipeVers.push({ label: item.label, value: item.value });
              });

              this.recipeVers.unshift({ value: "", label: "ALL" });
              // if (result.data.list.length > 1) {
              //   if (this.formDataRecipeApprove.RecipeType != "1") {  //!=母程序
              //     this.formDataRecipeApprove.RecipeVer = result.data.list[1].RECIPE_VER;
              //   } else {
              //     this.formDataRecipeApprove.RecipeVer = result.data.list[0].RECIPE_VER;
              //   }
              // }
            }
          }
        });
      }
    },
    approveRecipe(row) {
      if (row.RECIPE_STATE == "N" || row.RECIPE_STATE == "Y") {
        this.$show.openFailed(this.$t('tb_menu_conpleted'));
        return;
      }

      this.$confirm(this.$t("alert_recipe_approve_008")).then((type) => {
        //'确认审核该程序？'
        if (type === "confirm") {
          let param = {
            RECIPE_ID: row.RECIPE_ID, //row.MAIN_RECIPE_ID,    //  row.RECIPE_ID
            RECIPE_STATE: row.RECIPE_STATE,
            RECIPE_VER: row.RECIPE_VER,
            EQP_ID: row.EQP_ID,
            MODEL_ID: row.MODEL_ID,
            PROD_TYPE: row.PROD_TYPE,
            NEW_RECIPE_STATE: "Y",
            EVENT_NAME: "ApproveRecipe",
          };
          console.log(param);
          //Todo 三级审核

          //直接审核
          this.$api.Recipe.ApproveRecipeFab(param).then((result) => {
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
      // if (this.formDataRecipeApprove.RecipeType == '2' && this.formDataRecipeApprove.RecipeId.isNullOrWhiteSpace()) {         //子母程序
      //   this.$show.openFailed(this.$t('alert_recipe_approve_0004'));    //查看子母程序需先选择母程序名称
      //   return;
      // }
      // if (this.formDataRecipeApprove.RecipeType == '2' && this.formDataRecipeApprove.RecipeVer.isNullOrWhiteSpace() && !this.formDataRecipeApprove.RecipeId.isNullOrWhiteSpace()) {         //子母程序
      //   this.$show.openFailed(this.$t('alert_recipe_approve_0005'));    //查看子母程序需先选择母程序版本
      //   return;
      // }

      let param = {
        EQP_TYPE: this.formDataRecipeApprove.EqpType,
        MODEL_ID: this.formDataRecipeApprove.ModelId,
        // RECIPE_ID: this.formDataRecipeApprove.RecipeId,  -->  改为 MAIN_RECIPE_ID  20211213
        MAIN_RECIPE_ID: this.formDataRecipeApprove.RecipeId,
        RECIPE_VER: this.formDataRecipeApprove.RecipeVer,
        // EQP_ID: this.formDataRecipeApprove.RecipeType == '3' ? this.formDataRecipeApprove.EqpId : 'ALL',
        EQP_ID: this.formDataRecipeApprove.EqpId,
        PROD_TYPE: this.formDataRecipeApprove.ProdType,
        RECIPE_TYPE: this.formDataRecipeApprove.RecipeType,
        RECIPE_STATE:
          this.formDataRecipeApprove.RecipeState.indexOf("O") > 0
            ? "O"
            : this.formDataRecipeApprove.RecipeState,
        UNIT_RECIPE_STATE:
          this.formDataRecipeApprove.UnitRecipeState.indexOf("O") > 0
            ? "O"
            : this.formDataRecipeApprove.UnitRecipeState,
        PAGE_SIZE: this.tablePage1.pageSize,
        CURR_PAGE: this.tablePage1.currentPage,
      };
      this.$api.Recipe.queryRecipeListApprove(param).then((result) => {
        if (result) {
          if (result.data.IsOk) {
            result.data.list.forEach((item) => {
              //item.PARENT_ID = item.UPPER_RECIPE_ID == "" ? null : item.UPPER_RECIPE_ID;
              item.KEY_ID = item.RECIPE_ID + item.RECIPE_VER;
              item.PARENT_ID =
                item.UPPER_RECIPE_ID == ""
                  ? null
                  : item.UPPER_RECIPE_ID + item.RECIPE_VER;
            });
            console.log(result.data.list);
            this.tableDataRecipeDraft = this.$utils.toArrayTree(
              result.data.list,
              {
                key: "KEY_ID",
                parentKey: "PARENT_ID",
              }
            );
            if (result.data.list.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.list.length == 0) {
              this.$show.not_find_data();
            }

            //this.tableDataRecipeDraft = result.data.list;
            this.tablePage1.totalResult = result.data.totalRecords;
          } else {
            this.tableDataRecipeDraft = [];
            //this.tablePage1.totalResult = 0;
            this.$show.openFailed(this.$t('tb_menu_datafail'));
          }
        }
      });
    },
    dialogRecipeApproveConfirm(row) {
      // console.log(this.$refs[this.getConfirmRefId(row)])
      this.recipeApproveConfirmIsShow = true;
      this.recipeDraftData = row;

      /*刷新数据*/
      this.getRecipeParamData(this.recipeDraftData);
      this.getApproveUsers();
    },
    getConfirmRefId(row) {
      return (
        row.RECIPE_ID + row.PROD_TYPE + this.tableDataRecipeDraft.indexOf(row)
      );
    },
    getRecipeStateList() {
      this.recipeStates = [];
      this.$api.Recipe.InitComboRecipeState()
        .then((result) => {
          if (result) {
            console.log(result);
            if (result.data.IsOk === true) {
              result.data.list.forEach((item) => {
                //this.recipeStates.push({value:item.ENUM_VAL,label:item.ENUM_VAL})
              });
            }
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    getProdTypeList() {
      this.prodTypeList = [];
      this.$api.Recipe.InitComboProdType()
        .then((result) => {
          if (result) {
            console.log(result);
            if (result.data.IsOk === true) {
              result.data.list.forEach((item) => {
                this.prodTypeList.push({
                  value: item.ENUM_VAL,
                  label: item.ENUM_VAL,
                });
              });
            }
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    handleClick(tab, event) {
      console.log(tab, event);
    },
    getRecipeParamData(recipeDraftData) {
      // this.paramCardList = [];
      this.GoldenParaCardList = [];
      console.log(recipeDraftData.RECIPE_ID);
      this.$api.Recipe.GetParamSpecList(
        recipeDraftData.MODEL_ID,
        recipeDraftData.EQP_ID,
        recipeDraftData.RECIPE_ID,
        recipeDraftData.PROD_TYPE,
        recipeDraftData.RECIPE_VER
      ).then((result) => {
        if (result) {
          if (result.data.IsOk === true) {
            // var newList = [];
            // result.data.List.forEach((paramCard) => {
            //   newList.push(paramCard);
            // });

            // this.GoldenParaCardList = newList;
            this.GoldenParaCardList = result.data.ParaList;
          }
        }
      });
    },
    approveAction(approveRes) {
      // approveRes  true 审核通过    false 审核不通过

      // console.log("ByOff审核"===this.approveButtonStatus);
      // if ("ByOff审核"===this.approveButtonStatus) {
      //   this.approveButtonStatus = "审核完成";
      // } else{
      //   this.approveButtonStatus = "ByOff审核";
      // }

      console.log(approveRes);

      if (
        this.recipeDraftData.RECIPE_STATE == "Y" ||
        this.recipeDraftData.RECIPE_STATE == "N"
      ) {
        this.$show.openFailed(this.$t('tb_menu_conpleted'));
        return;
      }

      if (approveRes === false) {
        if (!this.recipeDraftData.REMARK) {
          this.$show.openFailed(this.$t('tb_menu_auditreason'));
          return;
        } else {
          console.log(this.recipeDraftData.REMARK);
          this.recipeDraftData.NEW_RECIPE_STATE = "N";
        }
      } else {
        if (this.recipeDraftData.RECIPE_STATE == "A") {
          //     this.recipeDraftData.NEW_RECIPE_STATE = 'O';//新状态
          // }
          // else if (this.recipeDraftData.RECIPE_STATE == 'O')
          // {
          this.recipeDraftData.NEW_RECIPE_STATE = "O1";
        } else if (this.recipeDraftData.RECIPE_STATE == "O1") {
          this.recipeDraftData.NEW_RECIPE_STATE = "O2";
        } else if (this.recipeDraftData.RECIPE_STATE == "O2") {
          this.recipeDraftData.NEW_RECIPE_STATE = "Y";
        } else {
          this.$show.openFailed("sssssssssssssssssssssssssssssssssssssssssssss");
          return;
        }
        // if (recipeDraft.RECIPE_STATE == RECIPE_STATE.A.ToString() && (!hasSaveAllByoff || !hasUploadAllPis) && mRecipeDraft.MODEL_ID != "HANMI_2WDA")
        // {
        //     this.$show.openFailed("请先添加ByOff数据！");
        //     return;
        // }
      }

      this.$confirm(this.$t("alert_recipe_approve_008")).then((type) => {
        //'确认审核该程序？'
        if (type === "confirm") {
          let param = {
            RECIPE_ID: this.recipeDraftData.RECIPE_ID, //this.recipeDraftData.MAIN_RECIPE_ID,   // this.recipeDraftData.RECIPE_ID
            RECIPE_STATE: this.recipeDraftData.RECIPE_STATE,
            RECIPE_VER: this.recipeDraftData.RECIPE_VER,
            EQP_ID: this.recipeDraftData.EQP_ID,
            MODEL_ID: this.recipeDraftData.MODEL_ID,
            PROD_TYPE: this.recipeDraftData.PROD_TYPE,
            NEW_RECIPE_STATE: this.recipeDraftData.NEW_RECIPE_STATE,
            EVENT_NAME: "ApproveRecipe",
            REMARK: this.recipeDraftData.REMARK,
          };

          //Todo 三级审核

          this.$api.Recipe.ApproveRecipe(param).then((result) => {
            if (result) {
              if (result.data.IsOk) {
                this.recipeApproveConfirmIsShow = false;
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

    getApproveUsers() {
      console.log(this.recipeDraftData.MODEL_ID);
      this.$api.Recipe.GetEqpModelApprovers(this.recipeDraftData.MODEL_ID).then(
        (result) => {
          if (result) {
            if (result.data.IsOk === true) {
              result.data.List.forEach((approver) => {
                this.approverList.push(approver);
              });
            }
          }
        }
      );
    },
  },
  created() {
    this.getProdTypeList();
    this.getEQPTypeList();
    //this.getRecipeStateList();
    this.$nextTick(() => {
      this.$refs.xTableRecipeDraft.connect(this.$refs.Toolbar);
    });
  },
  computed: {
    approveButtonContent() {
      let obj = {
        approverState: "",
        btnContent: "",
      };
      if (this.recipeDraftData.RECIPE_STATE == "A") {
        //     obj.approverState = "未审核";
        //     obj.btnContent = "ByOff维护";
        // }
        // else if (this.recipeDraftData.RECIPE_STATE == 'O')
        // {
        //obj.approverState = "ByOff维护通过";
        obj.approverState = this.$t('tb_menu_notapproved');
        obj.btnContent = this.$t('tb_menu_firstaudit');
      } else if (this.recipeDraftData.RECIPE_STATE == "O1") {
        obj.approverState = this.$t('tb_menu_firstauditpass');
        obj.btnContent = this.$t('tb_menu_secondaudit');
      } else if (this.recipeDraftData.RECIPE_STATE == "O2") {
        obj.approverState = this.$t('tb_menu_secondauditpass');
        obj.btnContent = this.$t('tb_menu_thirdaudit');
      } else if (this.recipeDraftData.RECIPE_STATE == "Y") {
        obj.approverState = this.$t('tb_menu_thirdauditpass');
        obj.btnContent = this.$t('tb_menu_auditover');
      } else {
        obj.approverState = this.$t('tb_menu_thirdauditfail');
        obj.btnContent = this.$t('tb_menu_auditfail');
      }

      return obj;
    },
  },
};
</script>

<style scoped>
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
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-confirm-container
  .recipe-approve-confirm-aside
  .vxe-frm-item-wide
  .content-input {
  width: 270px !important;
}

.recipe-approve-confirm-container .vxe-frm-item-middle {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}

.recipe-approve-confirm-container
  .recipe-approve-confirm-aside
  .vxe-frm-item-middle
  .content-input {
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

.recipe-approve-confirm-container
  .recipe-approve-confirm-main
  .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
}

.recipe-approve-confirm-container
  .recipe-approve-confirm-footer
  .recipe-uplaod-btn {
  width: 114px !important;
}

.recipe-approve-confirm-container
  .recipe-approve-confirm-footer
  .aisde-btn-row
  .vxe-frm-item {
  padding: 0.5em 0.8em 0.5em 0.2em !important;
}

.recipe-approve-confirm-container .recipe-approve-confirm-footer {
  padding: 0px !important;
}

.recipe-approve-confirm-container
  .recipe-approve-confirm-main
  .recipe-approve-confirm-frm {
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
  width: 180px !important;
  height: 35px !important;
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
