<template>
  <el-container class="content">
    <!-- 参数规格管理 -->
    <el-header height="auto">
      <el-row style="background: #fff; padding: 0 5px">
        <el-col :span="20">
          <vxe-form
            ref="searchForm"
            :data="searchForm"
            @submit="searchEvent"
            @reset="resetEvent"
          >
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
              <template v-slot>
                <eqp-type
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  :clearable="true"
                  @change="initComboEqpModel"
                  @clear="eqpTypeClear"
                  style="width: 120px"
                >
                </eqp-type>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
              <template v-slot>
                <eqp-model
                  ref="eqpModel"
                  v-model="searchForm.MODEL_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  @change="initComboEqpId"
                  @clear="eqpModelClear"
                  clearable
                ></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
              <template v-slot>
                <eqp-id
                  ref="eqpId"
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                ></eqp-id>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_recipe_download_prodType')"
              field="PROD_TYPE"
            >
              <template v-slot>
                <vxe-select
                  clearable
                  v-model="searchForm.PROD_TYPE"
                  :placeholder="$t('tg_placeholder')"
                >
                  <vxe-option
                    v-for="(item, index) in prodTypeList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <!-- <vxe-form-item span="4" :title="$t('frm_item_recipe_download_recipeIds')" field="RECIPE_ID">
            <template v-slot>
              <vxe-select v-model="searchForm.RECIPE_ID" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in recipeIdList" :key="index" :value="item.value"
                            :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item> -->
            <!-- <vxe-form-item span="4" :title="$t('tb_menu_parametergroup')" field="PARA_GROUP">
            <template v-slot>
              <vxe-select v-model="searchForm.PARA_GROUP" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in eqpParamGroupList" :key="index" :value="item.value"
                            :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item> -->
            <vxe-form-item :title="$t('tb_menu_paraid')" field="PARA_ID">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.PARA_ID"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar
            ref="xToolbar"
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template v-slot:tools>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
              <vxe-button @click="resetEvent" icon="fa fa-repeat" square>{{
                $t("btn_reset")
              }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main>
      <el-row style="height: 100%">
        <el-col :span="7" style="height: 100%">
          <el-container style="height: 100%">
            <el-header height="auto">
              <vxe-toolbar
                ref="xRecipeToolbar"
                custom
                :refresh="{ query: GetRecipeDataTree }"
                perfect
                style="padding: 0 5px"
              >
                <template v-slot:buttons>
                  <h4>{{ $t("tb_menu_Recipelist") }}</h4>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main>
              <vxe-table
                :highlight-hover-row="true"
                highlight-current-row
                resizable
                auto-resize
                sync-resize
                :scroll-x="{ enabled: false }"
                class="def-vxe-table-no-page"
                :height="contentHeight"
                align="center"
                ref="xRecipeTree"
                @cell-dblclick="RecipeClick"
                border
                show-overflow
                :scroll-y="{ gt: -1 }"
                :tree-config="{
                  rowField: 'RECIPE_ID',
                  parentField: 'UPPER_RECIPE_ID',
                  accordion: true,
                }"
                :data="RecipeDataTree"
                :row-config="{ isCurrent: true }"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                  fixed="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="RECIPE_ID"
                  :title="$t('frm_item_recipe_download_recipeIds')"
                  min-width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="PROD_TYPE"
                  :title="$t('tb_menu_producttype')"
                  min-width="80"
                ></vxe-table-column>
                <vxe-table-column
                  field="RECIPE_VER"
                  :title="$t('tb_version')"
                  width="80"
                ></vxe-table-column>
                <vxe-table-column
                  field="LOGICAL_ID"
                  title="LOGICAL_ID"
                  min-width="120"
                ></vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer>
              <vxe-pager
                :loading="loading"
                :current-page="RecipeDataPage.currentPage"
                :page-size="RecipeDataPage.pageSize"
                :total="RecipeDataPage.totalResult"
                :layouts="[
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'FullJump',
                  'Sizes',
                  'Total',
                ]"
                style="background: #fff"
                :page-change="handleRecipeDataTreePageChange"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
        </el-col>
        <el-col :span="17" style="height: 100%">
          <!-- <el-row style="height: 100%;" v-if="paraShow">
            <el-col :span="24" style="height: 50%" >  -->
          <el-container style="height: 50%" v-if="paraShow">
            <el-header height="auto">
              <vxe-toolbar
                ref="xParaToolbar"
                :refresh="{ query: GetRecipePara }"
                perfect
                style="padding: 0 5px"
              >
                <template v-slot:buttons>
                  <h4>{{ $t("tb_menu_Recipeparameterlist") }}</h4>
                </template>
                <template v-slot:tools style="float: left">
                  <vxe-button
                    @click="paraShow = false"
                    v-show="paraShow"
                    style="margin-right: 10px"
                  >
                    {{ $t("tb_menu_Hiderecipeparameters") }}
                  </vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main>
              <vxe-table
                :highlight-hover-row="true"
                highlight-current-row
                ref="xParaTable"
                resizable
                auto-resize
                sync-resize
                :height="contentHeight"
                :align="'Center'"
                border
                @cell-dblclick="copyTemplate"
                show-overflow
                :data="RecipeParaData"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                  fixed="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ID"
                  :title="$t('tb_menu_parameter')"
                  width="100"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_NAME"
                  :title="$t('tb_menu_paraname')"
                  min-width="100"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_UNITS"
                  :title="$t('Unit')"
                  width="100"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_VALUE"
                  :title="$t('tb_menu_value')"
                  width="100"
                ></vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer>
              <vxe-pager
                :loading="loading"
                :current-page="RecipeParaDataPage.currentPage"
                :page-size="RecipeParaDataPage.pageSize"
                :total="RecipeParaDataPage.totalResult"
                :layouts="[
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'FullJump',
                  'Sizes',
                  'Total',
                ]"
                style="background: #fff"
                @page-change="handleRecipeParaPageChange"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
          <!-- </el-col>
            <el-col :span="24" style="height: 50%"> -->
          <el-container style="height: 50%" v-if="paraShow">
            <el-header height="auto">
              <vxe-toolbar
                ref="xSpecToolbar"
                custom
                perfect
                style="padding: 0 5px"
              >
                <!-- :refresh="{ query: selectRecipeParamSpec }" -->
                <template v-slot:buttons>
                  <h4>{{ $t("tb_menu_Recipecomparisonparameterlist") }}</h4>
                </template>
                <template v-slot:tools style="float: left">
                  <vxe-button
                    @click="paraShow = true"
                    v-show="!paraShow"
                    style="margin-right: 10px"
                  >
                    展示配方参数
                  </vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main>
              <vxe-table
                :highlight-hover-row="true"
                border
                align="center"
                header-align="center"
                resizable
                auto-resize
                sync-resize
                keep-source
                :height="contentHeight"
                ref="xTableSpec"
                :edit-rules="validRules"
                :edit-config="{
                  trigger: 'manual',
                  mode: 'row',
                  showStatus: true,
                  autoClear: false,
                }"
                :data="RecipeParaSpecData"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                  fixed="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ID"
                  :title="$t('tb_menu_paraid')"
                  :edit-render="{
                    name: 'input',
                    attrs: { disabled: CreateOrEdit },
                  }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_NAME"
                  width="200"
                  show-overflow
                  :title="$t('tb_menu_paraname')"
                  :edit-render="{
                    name: 'input',
                    attrs: { disabled: CreateOrEdit },
                  }"
                ></vxe-table-column>

                <vxe-table-column
                  field="TARGET"
                  :title="$t('tb_menu_target')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="LOWER_LIMIT"
                  :title="$t('tb_menu_lowerlimit')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="UPPER_LIMIT"
                  :title="$t('tb_menu_upperlimit')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>

                <vxe-table-column
                  field="PARA_MODE"
                  :title="$t('tb_menu_paramode')"
                  :edit-render="{ name: 'select', options: paramModeSel }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_UNITS"
                  :title="$t('tb_menu_parameterunit')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="RECIPE_VER"
                  :title="$t('frm_item_recipeVer')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  :title="$t('a_action')"
                  width="120"
                  align="center"
                  fixed="right"
                >
                  <template slot-scope="scope">
                    <template v-if="$refs.xTableSpec.isActiveByRow(scope.row)">
                      <vxe-button
                        size="mini"
                        status="success"
                        icon="fa fa-check"
                        @click="btnSave(scope.row)"
                      ></vxe-button>
                      <vxe-button
                        size="mini"
                        status="danger"
                        icon="fa fa-remove"
                        @click="btnCancel(scope.row)"
                      ></vxe-button>
                    </template>
                    <template v-else>
                      <vxe-button
                        type="text"
                        icon="fa fa-pencil"
                        @click="btnEdit(scope.row)"
                      ></vxe-button>
                      <vxe-button
                        type="text"
                        icon="fa fa-trash"
                        status="danger"
                        @click="btnDelete(scope.row)"
                      ></vxe-button>
                    </template>
                  </template>
                </vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer>
              <vxe-pager
                :loading="loading"
                :current-page="RecipeParaSpecPage.currentPage"
                :page-size="RecipeParaSpecPage.pageSize"
                :total="RecipeParaSpecPage.totalResult"
                :layouts="[
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'FullJump',
                  'Sizes',
                  'Total',
                ]"
                style="background: #fff"
                @page-change="handleRecipeParamSpecPageChange"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
          <!-- </el-col> -->
          <!-- </el-row> -->
          <!-- <el-row style="height: 100%;" v-else>
            <el-col :span="24" style="height: 100%"> -->
          <el-container style="height: 100%" v-else>
            <el-header height="auto">
              <vxe-toolbar
                ref="xSpecToolbar"
                custom
                perfect
                style="padding: 0 5px"
              >
                <!-- :refresh="{ query: selectRecipeParamSpec }" -->
                <template v-slot:buttons>
                  <h4>配方对比参数列表</h4>
                </template>
                <template v-slot:tools style="float: left">
                  <vxe-button
                    @click="paraShow = true"
                    v-show="!paraShow"
                    style="margin-right: 10px"
                  >
                    {{ $t("tb_menu_Showrecipeparameters") }}
                  </vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main>
              <vxe-table
                style="height: 100%"
                :highlight-hover-row="true"
                border
                align="center"
                header-align="center"
                resizable
                auto-resize
                sync-resize
                keep-source
                :height="contentHeight"
                ref="xTableSpec"
                :edit-rules="validRules"
                :edit-config="{
                  trigger: 'manual',
                  mode: 'row',
                  showStatus: true,
                  autoClear: false,
                }"
                :data="RecipeParaSpecData"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                  fixed="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ID"
                  :title="$t('tb_menu_paraid')"
                  :edit-render="{
                    name: 'input',
                    attrs: { disabled: CreateOrEdit },
                  }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_NAME"
                  width="200"
                  show-overflow
                  :title="$t('tb_menu_paraname')"
                  :edit-render="{
                    name: 'input',
                    attrs: { disabled: CreateOrEdit },
                  }"
                ></vxe-table-column>

                <vxe-table-column
                  field="TARGET"
                  :title="$t('tb_menu_target')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="LOWER_LIMIT"
                  :title="$t('tb_menu_lowerlimit')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="UPPER_LIMIT"
                  :title="$t('tb_menu_upperlimit')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>

                <vxe-table-column
                  field="PARA_MODE"
                  :title="$t('tb_menu_paramode')"
                  :edit-render="{ name: 'select', options: paramModeSel }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_UNITS"
                  :title="$t('tb_menu_parameterunit')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  field="RECIPE_VER"
                  :title="$t('frm_item_recipeVer')"
                  :edit-render="{ name: 'input' }"
                  width="120"
                ></vxe-table-column>
                <vxe-table-column
                  :title="$t('a_action')"
                  width="120"
                  align="center"
                  fixed="right"
                >
                  <template slot-scope="scope">
                    <template v-if="$refs.xTableSpec.isActiveByRow(scope.row)">
                      <vxe-button
                        size="mini"
                        status="success"
                        icon="fa fa-check"
                        @click="btnSave(scope.row)"
                      ></vxe-button>
                      <vxe-button
                        size="mini"
                        status="danger"
                        icon="fa fa-remove"
                        @click="btnCancel(scope.row)"
                      ></vxe-button>
                    </template>
                    <template v-else>
                      <vxe-button
                        type="text"
                        icon="fa fa-pencil"
                        @click="btnEdit(scope.row)"
                      ></vxe-button>
                      <vxe-button
                        type="text"
                        icon="fa fa-trash"
                        status="danger"
                        @click="btnDelete(scope.row)"
                      ></vxe-button>
                    </template>
                  </template>
                </vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer>
              <vxe-pager
                :loading="loading"
                :current-page="RecipeParaSpecPage.currentPage"
                :page-size="RecipeParaSpecPage.pageSize"
                :total="RecipeParaSpecPage.totalResult"
                :layouts="[
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'FullJump',
                  'Sizes',
                  'Total',
                ]"
                style="background: #fff"
                @page-change="handleRecipeParamSpecPageChange"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
          <!-- </el-col>
          </el-row> -->
        </el-col>
      </el-row>
    </el-main>

    <vxe-modal
      v-model="eqpParamModal"
      :title="$t('mu_param_management')"
      width="49%"
      min-width="1000"
      min-height="300"
      :loading="submitLoading"
      resize
      destroy-on-close
    >
      <template v-slot:default>
        <eqpParam
          @addEqpConfig="addEqpConfig"
          :eqpRowSelected="selectRow"
        ></eqpParam>
      </template>
    </vxe-modal>
    <vxe-modal
      v-model="error"
      :title="$t('tb_menu_Importfailed')"
      type="confirm"
      status="error"
      min-width="600px"
      width="auto"
      min-height="300px"
      style="color: red"
    >
      <template #default>
        <div
          v-for="(item, index) in errorText"
          :key="index"
          style="font-size: 15px; color: #606266"
        >
          {{ item }}
        </div>
      </template>
    </vxe-modal>
  </el-container>
</template>
<script>
import eqpParam from "./eqpParam";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";

export default {
  name: "paramScale",
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      fullscreen: false,
      submitLoading: false,
      eqpParamModal: false,
      eqpParamIdModal: false,
      error: false,
      errorText: [],
      eqpList: [{ id: "", value: "", label: "ALL" }],
      eqpTypeList: [],
      eqpModelList: [],
      prodTypeList: [
        { id: "E", value: "E", label: "E" },
        { id: "P", value: "P", label: "P" },
      ],
      recipeIdList: [],
      eqpParamGroupList: [],
      paramModeSel: [
        { id: "Exact", value: "Exact", label: "Exact" },
        { id: "Range", value: "Range", label: "Range" },
        { id: "None", value: "None", label: "None" },
      ],
      selectRow: null,
      exportRowData: [],
      searchForm: {
        MODEL_ID: this.GLOBAL.paramScale_MODEL_ID,
        EQP_TYPE: this.GLOBAL.paramScale_EQP_TYPE,
        EQP_ID: this.GLOBAL.paramScale_EQP_ID,
        PROD_TYPE: this.GLOBAL.paramScale_PROD_TYPE,
        RECIPE_ID: "",
        PARA_GROUP: "",
        PARA_ID: "",
      },
      validRules: {
        RECIPE_ID: [
          { required: true, message: this.$t("tb_menu_ne_recipeid") },
        ],
        MODEL_ID: [{ required: true, message: this.$t("tb_menu_ne_modelid") }],
        EQP_ID: [{ required: true, message: this.$t("tb_menu_ne_eqpid") }],
        TARGET: [{ required: true, message: this.$t("tb_menu_ne_target") }],
        LOWER_LIMIT: [
          { required: true, message: this.$t("tb_menu_ne_lowerlimit") },
        ],
        UPPER_LIMIT: [
          { required: true, message: this.$t("tb_menu_ne_upperlimit") },
        ],
      },
      contentHeight: "100%",
      SpcHeight: "100%",
      paraHeight: "100%",
      RecipeParaSpecData: [],
      RecipeDataTree: [],
      RecipeParaData: [],
      RecipeParaSpecPage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      RecipeDataPage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      RecipeParaDataPage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      paraShow: true,
      CreateOrEdit: true,
      RecipeObj: null,
      copyObject: null,
    };
  },
  components: {
    eqpParam: eqpParam,
    eqpType: eqpType,
    eqpModel: eqpModel,
    eqpId: eqpId,
  },
  created() {
    this.$nextTick(() => {
      const xTableSpec = this.$refs.xTableSpec;
      // 自定义表头列宽
      let cols = xTableSpec.getColumns().forEach((item) => {
        let itemTemp = item;
        itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
        return itemTemp;
      });
      xTableSpec.refreshColumn(cols);
      // 将表格和工具栏进行关联
      this.$refs.xTableSpec.connect(this.$refs.xSpecToolbar);
      this.$refs.xRecipeTree.connect(this.$refs.xRecipeToolbar);
    });
  },
  watch: {},
  methods: {
    //配方页面change事件
    handleRecipeDataTreePageChange({ currentPage, pageSize }) {
      this.RecipeDataPage.currentPage = currentPage;
      this.RecipeDataPage.pageSize = pageSize;
      this.GetRecipeDataTree(true);
    },
    //配方参数页面change事件
    handleRecipeParaPageChange({ currentPage, pageSize }) {
      this.RecipeParaDataPage.currentPage = currentPage;
      this.RecipeParaDataPage.pageSize = pageSize;
      this.GetRecipePara();
    },
    //获取配方参数
    GetRecipePara() {
      if (this.RecipeObj == null) {
        this.$message({
          type: "warning",
          message: this.$t("tb_menu_cho_recipe"),
        });
        return;
      }
      let row = this.RecipeObj;
      let param = {
        RECIPE_ID: row.RECIPE_ID,
        RECIPE_VER: row.RECIPE_VER,
        EQP_ID: row.EQP_ID,
        Page: this.RecipeParaDataPage.currentPage,
        Size: this.RecipeParaDataPage.pageSize,
      };
      this.$api.Recipe.GetRecipePara(param).then((res) => {
        this.RecipeParaData = res.data.data;
        this.RecipeParaDataPage.totalResult = res.data.total;
      });
    },
    //复制选择配方参数添加到配方对比参数列表
    copyTemplate({ row }) {
      let filterList = [];
      this.RecipeParaSpecData.forEach((item) => {
        if (item.PARA_ID == row.PARA_ID) filterList.push(item);
      });
      if (filterList.length > 0) {
        this.$message({
          type: "warning",
          message: this.$t("tb_menu_ae_para"),
        });
        return;
      }
      this.copyObject = row;
      const xTableSpec = this.$refs.xTableSpec;
      xTableSpec
        .createRow({
          isNew: true,
          RECIPE_ID: this.RecipeObj.RECIPE_ID,
          PARA_NAME: row.PARA_NAME,
          PARA_ID: row.PARA_ID,
          TARGET: row.PARA_VALUE,
          LOWER_LIMIT: 0,
          UPPER_LIMIT: 0,
          MODEL_ID: this.searchForm.MODEL_ID,
          EQP_ID: this.searchForm.EQP_ID,
          PROD_TYPE: this.RecipeObj.PROD_TYPE,
          PARA_GROUP: "",
          PARA_TYPE: "",
          PARA_ATTR: "",
          PARA_MODE: "Exact",
          PARA_UNITS: row.PARA_UNITS,
          RECIPE_VER: "V1",
        })
        .then((newRow) => {
          // 插入到第一行
          this.RecipeParaSpecData.unshift(newRow);
          xTableSpec.syncData().then(() => xTableSpec.setActiveRow(newRow));
        });
    },
    GetRecipeDataTree(isShowMsg) {
      if (this.searchForm.MODEL_ID.length == 0) {
        this.$show.openWarning(this.$t("please_choose_epq_num"));
        return;
      }
      // if (this.searchForm.EQP_ID.length == 0) {
      //   this.$show.openWarning(this.$t("please_choose_epq_id"));
      //   return;
      // }
      if (this.searchForm.MODEL_ID.length == 0) {
        this.$show.openWarning(this.$t("please_choose_epq_num"));
        return;
      }
      let param = {
        // RECIPE_ID: this.searchForm.RECIPE_ID,
        EQP_ID: this.searchForm.EQP_ID,
        MODEL_ID: this.searchForm.MODEL_ID,
        PROD_TYPE: this.searchForm.PROD_TYPE,
        Page: this.RecipeDataPage.currentPage,
        Size: this.RecipeDataPage.pageSize,
      };
      this.$api.Recipe.GetRecipeDataTree(param).then((res) => {
        if (res.data && res.data.data.length > 0) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.RecipeDataTree = this.$utils.toArrayTree(res.data.data, {
            key: "RECIPE_ID",
            parentKey: "UPPER_RECIPE_ID",
          });
          this.RecipeDataPage.totalResult = res.data.total;
        } else if (res.data.data.length == 0) {
          this.$show.not_find_data();
        }
      });
    },
    //配方点击查询配方对比参数列表，配方参数列表（由程序上传）
    RecipeClick({ row }) {
      this.RecipeParaSpecData = [];
      this.RecipeObj = row;
      this.searchForm.RECIPE_ID = row.RECIPE_ID;
      this.GetRecipePara();
      this.selectRecipeParamSpec(row.RECIPE_ID);
      const tree = this.$refs.xRecipeTree;
      tree.setCurrentRow(row);
    },
    handleRecipeParamSpecPageChange({ currentPage, pageSize }) {
      this.RecipeParaSpecPage.currentPage = currentPage;
      this.RecipeParaSpecPage.pageSize = pageSize;
      this.selectRecipeParamSpec(this.searchForm.RECIPE_ID);
    },
    //初始化设备型号
    initComboEqpModel(elem) {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eapId.eqpIdList = [];
    },
    //初始化设备
    initComboEqpId(modelId) {
      this.$refs.eqpId.initComboEqpId(
        this.searchForm.EQP_TYPE,
        this.searchForm.MODEL_ID
      );
      this.searchForm.EQP_ID = "";
    },
    eqpModelClear() {
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.EQP_ID = undefined;
      this.$refs.eapId.eqpIdList = [];
    },
    initComboProdType() {
      this.$api.eqpManagement.getProdTypeList().then((res) => {
        this.prodTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
      });
    },
    //暂时不知道这个是什么作用
    initComboRecipeID(modelId) {
      if (!modelId) {
        return;
      }
      this.$api.eqpManagement.getRecipeIDData(modelId).then((res) => {
        this.recipeIdList = res.data.forEach((item) => {
          return {
            id: item.RECIPE_ID,
            value: item.RECIPE_ID,
            label: item.RECIPE_ID,
          };
        });
      });
    },
    initComboParamGroup(modelId) {
      this.$api.eqpManagement.getParamGroupList(modelId).then((res) => {
        this.eqpParamGroupList = res.data.map((item) => {
          return {
            id: item.PARA_GROUP,
            value: item.PARA_GROUP,
            label: item.PARA_GROUP,
          };
        });
      });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
      this.initComboParamGroup(modelId);
      this.initComboRecipeID(modelId);
    },
    checkImportData(importData) {
      let errorMsgArr = [];
      let okList = [];
      importData.forEach((item, index) => {
        let msg =
          item["RECIPE_ID"] +
          "-" +
          item["MODEL_ID"] +
          "-" +
          "ALL" +
          "-" +
          item["PROD_TYPE"] +
          "-" +
          item["PARA_ID"];
        if (!okList.includes(msg)) {
          okList.push(msg);
        } else {
          errorMsgArr.push(
            this.$t("tb_menu_tx_recipeid") +
              item["RECIPE_ID"] +
              this.$t("tb_tx_modelid") +
              item["MODEL_ID"] +
              this.$t("tb_tx_prodtype") +
              item["PROD_TYPE"] +
              this.$t("tb_menu_tx_paraid") +
              item["PARA_ID"] +
              this.$t("tb_menu_tx_repeated")
          );
        }
        if (!item["RECIPE_ID"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("frm_item_strip_trace_row")
          );
          errorMsgArr.push(this.$t("tb_menu_er_recipeid"));
        }
        if (!item["MODEL_ID"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("frm_item_strip_trace_row")
          );
          errorMsgArr.push(this.$t("tb_menu_er_modelid"));
        }
        if ("P" != item["PROD_TYPE"] && "E" != item["PROD_TYPE"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("frm_item_strip_trace_row")
          );
          errorMsgArr.push(this.$t("tb_menu_er_prodtype"));
        }
        if (!item["PARA_ID"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("frm_item_strip_trace_row")
          );
          errorMsgArr.push(this.$t("tb_menu_er_paraid"));
        }
        if (
          "Exact" != item["PARA_MODE"] &&
          "Range" != item["PARA_MODE"] &&
          "None" != item["PARA_MODE"]
        ) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("frm_item_strip_trace_row")
          );
          errorMsgArr.push(this.$t("tb_menu_er_paramodel"));
        }
        if ("Exact" == item["PARA_MODE"]) {
          if (!item["TARGET"] && item["TARGET"] !== 0) {
            errorMsgArr.push(
              this.$t("tb_menu_tx_Number") +
                (index + 2) +
                this.$t("frm_item_strip_trace_row")
            );
            errorMsgArr.push(this.$t("tb_menu_er_paraid1"));
          }
        } else if ("Range" == item["PARA_MODE"]) {
          let upperLimit =
            item["UPPER_LIMIT"] || item["UPPER_LIMIT"] === 0
              ? Number(item["UPPER_LIMIT"])
              : 0;
          let lowerLimit =
            item["LOWER_LIMIT"] || item["LOWER_LIMIT"] === 0
              ? Number(item["LOWER_LIMIT"])
              : 0;
          if (upperLimit <= lowerLimit) {
            errorMsgArr.push(
              this.$t("tb_menu_tx_Number") +
                (index + 2) +
                this.$t("frm_item_strip_trace_row")
            );
            errorMsgArr.push(this.$t("tb_menu_er_limitmorethan"));
          }
        }
        if (item["RECIPE_VER"]) {
          const regInteger = /^(-|\+)?\d+$/;
          if (regInteger.test(item["RECIPE_VER"])) {
            errorMsgArr.push(
              this.$t("tb_menu_tx_Number") +
                (i + 2) +
                this.$t("frm_item_strip_trace_row")
            );
            errorMsgArr.push(this.$t("tb_menu_er_recipeversion"));
          }
        }
      });
      return errorMsgArr.join();
    },
    getTable() {
      let recipeId = this.searchForm.RECIPE_ID ?? "";
      this.selectRecipeParamSpec(recipeId);
    },
    selectRecipeParamSpec(recipeId) {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let prodType = this.searchForm.PROD_TYPE ?? "";
      let paramGroup = this.searchForm.PARA_GROUP ?? "";
      let paramId = this.searchForm.PARA_ID ?? "";
      let currentPage = this.RecipeParaSpecPage.currentPage;
      let pageSize = this.RecipeParaSpecPage.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }
      if (!recipeId) {
        this.RecipeParaSpecData = [];
        this.$XModal.message({
          message: this.$t("tb_menu_ne_recipeid"),
          status: "warning",
        });
        return;
      }
      this.$api.eqpManagement
        .getAllEqpParamScaleInfo(
          eqpType,
          modelId,
          eqpId,
          prodType,
          recipeId,
          "",
          paramGroup,
          paramId
        )
        .then((res) => {
          if (!res.data) {
            this.RecipeParaSpecData = [];
            this.RecipeParaSpecPage.totalResult = 0;
            this.loading = false;
          } else {
            this.exportRowData = res.data;
            this.RecipeParaSpecData = res.data.slice(pageStart, pageEnd);
            this.RecipeParaSpecPage.totalResult = res.data.length;
            this.loading = false;
          }
        });
    },
    searchEvent() {
      this.GetRecipeDataTree(true);
    },
    resetEvent() {
      this.searchForm.EQP_TYPE = "";
      this.searchForm.EQP_ID = "";
      this.searchForm.PROD_TYPE = "";
      this.searchForm.RECIPE_ID = "";
      this.searchForm.PARA_GROUP = "";
      this.searchForm.PARA_ID = "";
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTableSpec
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }
      let cellValue = row["PARA_MODE"];
      if (["Range"].includes(cellValue)) {
        if (!row["UPPER_LIMIT"]) {
          this.$XModal.message({
            message: this.$t("tb_menu_ne_upperlimit"),
            status: "warning",
          });
          return;
        }
        if (!row["LOWER_LIMIT"]) {
          this.$XModal.message({
            message: this.$t("tb_menu_ne_lowerlimit"),
            status: "warning",
          });
          return;
        }
        console.log("UPPER_LIMIT");
        console.log(row["UPPER_LIMIT"]);
        console.log(row["LOWER_LIMIT"]);
        if (eval(row["UPPER_LIMIT"]) < eval(row["LOWER_LIMIT"])) {
          this.$XModal.message({
            message: this.$t("tb_menu_limit_beless"),
            status: "warning",
          });
          return;
        }
      } else if (["Exact"].includes(cellValue)) {
        if (!row["TARGET"]) {
          this.$XModal.message({
            message: this.$t("tb_menu_ne_target"),
            status: "warning",
          });
          return;
        }
      } else if (["None"].includes(cellValue)) {
        this.$XModal.message({
          message: this.$t("tb_menu_cardcontrolcancel"),
          status: "warning",
        });
      } else {
        this.$XModal.message({
          message: this.$t("tb_menu_ne_cardcontrol"),
          status: "warning",
        });
        return;
      }

      this.$refs.xTableSpec.clearActived().then(() => {
        row["UPDATE_USER"] = this.$storage.user.get().user_id;
        this.saveOrUpdateEqpParam(row);
      });
    },
    async saveOrUpdateEqpParam(row) {
      const res = await this.$api.eqpManagement.saveOrUpdateEqpParamScale(row);
      if (res.data.includes("sucess") || res.data.includes("success")) {
        this.$show.openSuccess(res.data);
      } else {
        this.$show.openFailed(res.data);
      }
    },
    btnEdit(row) {
      this.$refs.xTableSpec.setActiveRow(row);
    },
    btnCancel(row) {
      const tableData = this.$refs.xTableSpec;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
        this.reload();
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          let recipeId = row["RECIPE_ID"] ?? "";
          let modelId = row["MODEL_ID"] ?? "";
          let eqpId = row["EQP_ID"] ?? "";
          let paramId = row["PARA_ID"] ?? "";
          if (!recipeId || !modelId || !eqpId || !paramId) {
            this.$refs.xTableSpec.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteParamScale(recipeId, modelId, eqpId, paramId)
            .then((res) => {
              if (res.data === "Delete sucess") {
                this.$refs.xTableSpec.remove(row);
                this.$show.execSuccess();
                this.selectRecipeParamSpec(row.recipeId);
              } else {
                this.$show.execfailed();
              }
            })
            .catch((e) => {
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      });
    },
    addEqpConfig() {
      this.$XModal.message({
        message: this.$t("tb_menu_selectrow"),
        status: "success",
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTableSpec.clearAll();
      return this.getTable();
    },
    screen() {
      let element = document.documentElement;
      if (this.fullscreen) {
        if (document.exitFullscreen) {
          document.exitFullscreen();
        } else if (document.webkitCancelFullScreen) {
          document.webkitCancelFullScreen();
        } else if (document.mozCancelFullScreen) {
          document.mozCancelFullScreen();
        } else if (document.msExitFullscreen) {
          document.msExitFullscreen();
        }
      } else {
        if (element.requestFullscreen) {
          element.requestFullscreen();
        } else if (element.webkitRequestFullScreen) {
          element.webkitRequestFullScreen();
        } else if (element.mozRequestFullScreen) {
          element.mozRequestFullScreen();
        } else if (element.msRequestFullscreen) {
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen = !this.fullscreen;
    },
  },
};
</script>

<style lang="scss" scoped>
.content {
  height: 100%;
}
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
