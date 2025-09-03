<template>
  <el-container class="content">
    <!-- 配方SETUP下载 -->
    <el-header height="auto">
      <el-row style="background-color: #fff">
        <el-col :span="24">
          <vxe-form :data="formDataRecipeDownload">
            <vxe-form-item :title="$t('frm_item_recipe_upload_eqpType')">
              <vxe-select
                v-model="formDataRecipeDownload.EqpType"
                :placeholder="$t('please_choose')"
                @change="eqpTypeChangedEvent"
                style="width: 100px"
              >
                <vxe-option
                  v-for="eqpType in eqpTypeList"
                  :key="eqpType.value"
                  :value="eqpType.value"
                  :label="eqpType.label"
                ></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_upload_modelId')">
              <vxe-select
                v-model="formDataRecipeDownload.ModelId"
                :placeholder="$t('please_choose')"
                @change="modelIdChangedEvent"
                style="width: 100px"
              >
                <vxe-option
                  v-for="modelId in modelIdList"
                  :key="modelId.value"
                  :value="modelId.value"
                  :label="modelId.label"
                ></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_upload_eqpId')">
              <!-- <vxe-input  v-model="formDataRecipeDownload.EqpId" @keyup.enter.native="checkEquipId"
                           @blur="checkEquipId" placeholder="ALL"></vxe-input> -->
              <vxe-select
                v-model="formDataRecipeDownload.EqpId"
                :placeholder="$t('please_choose')"
                @change="checkEquipId"
                style="width: 100px"
              >
                <vxe-option
                  v-for="eqpId in eqpIdList"
                  :key="eqpId.value"
                  :value="eqpId.value"
                  :label="eqpId.label"
                ></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_upload_recipeType')">
              <vxe-select
                v-model="formDataRecipeDownload.RecipeType"
                :placeholder="$t('please_choose')"
                style="width: 100px"
              >
                <vxe-option
                  v-for="recipeType in recipeTypeList"
                  :key="recipeType.value"
                  :value="recipeType.value"
                  :label="recipeType.label"
                ></vxe-option>
              </vxe-select>
            </vxe-form-item>

            <vxe-form-item
              class="vxe-frm-item-wideMax"
              :title="$t('frm_item_recipe_download_recipeIds_filter')"
            >
              <vxe-input
                v-model="formDataRecipeDownload.RecipeIdFilter"
                :placeholder="$t('tg_placeholder_input')"
                style="width: 150px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-frm-item-wideMax"
              :title="$t('frm_item_recipe_download_recipeIds')"
            >
              <vxe-input
                v-model="formDataRecipeDownload.RecipeId"
                :placeholder="$t('tg_placeholder_input')"
                style="width: 150px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item
              class="vxe-frm-item-wideMax"
              :title="$t('frm_item_recipe_download_lotId')"
            >
              <vxe-input
                class="content-input"
                v-model="formDataRecipeDownload.LotId"
                @keyup.enter.native="getRecipeIdFromMes"
                @blur="getRecipeIdFromMes"
                :placeholder="$t('tg_placeholder_input')"
                style="width: 150px"
              ></vxe-input>
            </vxe-form-item>
            <vxe-form-item style="float: right">
              <vxe-button
                :content="$t('btn_recipe_download_query')"
                icon="fa fa-search"
                @click="queryRecipeDownload"
              ></vxe-button>
              <vxe-button
                :content="$t('btn_recipe_download_action')"
                icon="fa fa-download"
                @click="recipeDownloadAction"
              ></vxe-button>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <!-- <el-col :span="4">
          <vxe-toolbar ref="Toolbar" style="position:absolute;bottom: 0px;right: 10px;">
            <template v-slot:tools>
                    <vxe-button :content="$t('btn_recipe_download_query')" icon="fa fa-search" @click="queryRecipeDownload"></vxe-button>
                    <vxe-button :content="$t('btn_recipe_download_action')" icon="fa fa-download" @click="recipeDownloadAction"></vxe-button>
            </template>
          </vxe-toolbar>
          </el-col> -->
      </el-row>
    </el-header>
    <el-main style="height: 100%">
      <el-col :span="12" style="height: 99%">
        <el-container>
          <el-main style="height: 100%">
            <vxe-table
              border
              show-overflow
              highlight-hover-row
              highlight-current-row
              resizable
              keep-source
              ref="xTableRecipeDraft"
              align="center"
              :auto-resize="true"
              height="100%"
              :loading="loading"
              :data="tableDataRecipeDraft"
              header-align="center"
              @current-change="currentChangeEvent"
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
                :title="$t('frm_item_recipe_download_recipeId')"
                align="left"
                min-width="300"
              ></vxe-table-column>
              <vxe-table-column
                field="RECIPE_VER"
                :title="$t('frm_item_recipe_download_recipeVer')"
                width="80"
              ></vxe-table-column>
              <!--                <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipe_download_recipeState')" width="80"></vxe-table-column>-->
              <!--                <vxe-table-column field="EQP_TYPE" :title="$t('frm_item_recipe_download_eqpType')" width="120"></vxe-table-column>-->
              <vxe-table-column
                field="MODEL_ID"
                :title="$t('frm_item_recipe_download_modelId')"
                min-width="120"
              ></vxe-table-column>
              <vxe-table-column
                field="EQP_ID"
                :title="$t('frm_item_recipe_download_eqpId')"
                width="100"
              ></vxe-table-column>
              <!--                <vxe-table-column field="PROD_ID" :title="$t('frm_item_recipe_download_prodId')" width="160"></vxe-table-column>-->
              <!--                <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')" width="80"></vxe-table-column>-->
              <vxe-table-column
                field="UPLOAD_EQP_ID"
                :title="$t('frm_item_recipe_download_uploadEqpId')"
                width="120"
              ></vxe-table-column>
            </vxe-table>
          </el-main>
          <el-footer style="height: 48px">
            <vxe-pager
              :loading="loading"
              :current-page="tablePage.currentPage"
              :page-size="tablePage.pageSize"
              :total="tablePage.totalResult"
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
        </el-container>
      </el-col>
      <el-col :span="12" style="height: 99%">
        <el-container>
          <el-main style="height: 100%">
            <vxe-table
              border
              show-overflow
              highlight-hover-row
              highlight-current-row
              resizable
              keep-source
              align="center"
              ref="xTableRecipeRecipeParaSpec"
              :auto-resize="true"
              height="100%"
              :loading="loading"
              :data="tableDataRecipeParaSpec"

              header-align="center"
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
                :title="$t('tb_menu_recipeid1')"
                min-width="300"
                align="left"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_NAME"
                :title="$t('tb_menu_paraname')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="TARGET"
                :title="$t('tb_menu_target')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="LOWER_LIMIT"
                :title="$t('tb_menu_lowerlimit')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="UPPER_LIMIT"
                :title="$t('tb_menu_upperlimit')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_MODE"
                :title="$t('tb_menu_paramode')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_UNITS"
                :title="$t('tb_menu_parameterunit')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="MODEL_ID"
                :title="$t('tb_eqp_type_kind')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_ID"
                :title="$t('tb_menu_paraid')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_TYPE"
                :title="$t('tb_enum_id')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_GROUP"
                :title="$t('tb_menu_parametergroup')"
                min-width="80"
              ></vxe-table-column>
              <vxe-table-column
                field="PARA_DESC"
                :title="$t('tb_menu_paradesc')"
                min-width="80"
              ></vxe-table-column>
            </vxe-table>
          </el-main>
          <el-footer style="height: 48px">
            <vxe-pager
              :loading="loading"
              :current-page="tablePage2.currentPage"
              :page-size="tablePage2.pageSize"
              :total="tablePage2.totalResult"
              :layouts="[
                'PrevPage',
                'JumpNumber',
                'NextPage',
                'FullJump',
                'Sizes',
                'Total',
              ]"
              style="background: #fff"
              @page-change="handlePageChange2"
            >
            </vxe-pager>
          </el-footer>
        </el-container>
      </el-col>
    </el-main>
  </el-container>
</template>

<script>
import paramItem from "./ParamItem";

export default {
  name: "recipeDownload",
  components: {
    paramItem,
  },
  data() {
    return {
      ModelList: [],
      activeName: "first",
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      lstDefectCodeColor: [],
      eqpTypeList: [],
      modelIdList: [],
      eqpIdList: [],
      recipeTypeList: [],
      // [
      //     {value:'P',label:'P'},
      //     {value:'E',label:'E'}
      // ],
      recipeIdList: [],
      formDataRecipeDownload: {
        EqpType: this.GLOBAL.recipeDownloadBySetup_eqpType,
        ModelId: this.GLOBAL.recipeDownloadBySetup_eqpModel,
        EqpId: this.GLOBAL.recipeDownloadBySetup_eqpId,
        // EqpId: 'D1500-0470',
        RecipeType: "P", // P
        RecipeId: "", //PQR\12-P25Q32LCWFHX-EM760-12-120-270
        // ???
        // MarkType:'',
        MacRecipe: "",
        MesRecipe: "",
        SubOrSup: "Sub",
        RenewSpec: "False",
        RecipeIdFilter: "SingleOven/SCPL/test0425/22C30",
        LotId: "",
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
      tableDataRecipeParaSpec: [],
      tablePage: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: 15,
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
      this.$refs.xTableRecipeRecipeParaSpec.connect(this.$refs.Toolbar);
    });
  },
  methods: {
    recipeDownloadAction() {
      if (this.formDataRecipeDownload.EqpType.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_recipe_download_005")); // 请选择目标设备类型
        return;
      }
      if (this.formDataRecipeDownload.ModelId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_recipe_download_006")); // 请选择目标设备型号
        return;
      }
      if (this.formDataRecipeDownload.EqpId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_recipe_download_007")); // 请选择目标设备名称
        return;
      }
      if (this.formDataRecipeDownload.LotId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_recipe_download_012")); // 请选择目标设备名称
        return;
      }
      if (this.formDataRecipeDownload.RecipeId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_recipe_download_011")); // 请填入的配方名称！
        return;
      }
      //确认RECIPE_VER
      let eqpId =
        this.ModelList.indexOf(this.formDataRecipeDownload.ModelId) > -1
          ? this.formDataRecipeDownload.EqpId
          : "ALL";
      this.$api.Recipe.GetRecipeList4Download(
        this.formDataRecipeDownload.EqpType,
        this.formDataRecipeDownload.ModelId,
        this.formDataRecipeDownload.EqpId,
        this.formDataRecipeDownload.RecipeId,
        this.formDataRecipeDownload.RecipeType
      )
        .then((result) => {
          let recipeVer = "";
          if (result && result.data.IsOk === true) {
            // console.log(result.data.list[0].RECIPE_VER);
            recipeVer = result.data.list[0].RECIPE_VER;
          }
          return recipeVer;
        })
        .then((recipeVer) => {
          if (recipeVer.isNullOrWhiteSpace()) {
            this.$show.openFailed(this.$t("alert_recipe_download_010"));
            return;
          }
          this.$XModal
            .confirm(this.$t("alert_recipe_download_008"))
            .then((type) => {
              //'确认下载程序到机台操作？'
              if (type === "confirm") {
                let downloadRecipeDraft = {
                  EQP_ID: this.formDataRecipeDownload.EqpId,
                  RECIPE_ID: this.formDataRecipeDownload.RecipeId,
                  PROD_TYPE: this.formDataRecipeDownload.RecipeType,
                  RECIPE_VER: recipeVer,
                  DOWN_EQP_ID: this.formDataRecipeDownload.EqpId,
                  LOT_ID: this.formDataRecipeDownload.LotId,
                  MODEL_ID: this.formDataRecipeDownload.ModelId,
                };
                this.loading = true;
                this.$api.Recipe.DownloadRecipeAction(downloadRecipeDraft)
                  .then((result) => {
                    if (result) {
                      // console.log(result)
                      if (result.data.IsOk === true) {
                        this.$show.openSuccess(result.data.Msg);
                        //初始化数据
                        this.formDataRecipeDownload.LotId = "";
                        this.formDataRecipeDownload.EqpId = "";
                        this.formDataRecipeDownload.RecipeId = "";
                      } else {
                        this.$show.openFailed(result.data.Msg);
                      }
                    }
                    this.loading = false;
                  })
                  .catch(function (error) {
                    console.log(error);
                    this.$show.openFailed(error);
                    this.loading = false;
                    return;
                  });
              }
            });
        });
    },
    queryRecipeDownload() {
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
        if (
          this.$api.Recipe.ModelList.indexOf(
            this.formDataRecipeDownload.ModelId
          ) >= 0
        ) {
          if (this.formDataRecipeDownload.EqpId.isNullOrWhiteSpace()) {
            // 请选择查询的设备名称！
            this.$show.openWarning(this.$t("alert_recipe_download_003"));
            return;
          }
        }
      }
      if (this.formDataRecipeDownload.RecipeIdFilter.isNullOrWhiteSpace()) {
        // 请选择查询的程序名称！
        this.$show.openWarning(this.$t("alert_recipe_download_004"));
        return;
      }
      this.loading = true;
      // let eqpId = this.ModelList.indexOf(this.formDataRecipeDownload.ModelId) > -1 ? this.formDataRecipeDownload.EqpId : "ALL";
      let eqpId =
        this.formDataRecipeDownload.ModelId.length > -1
          ? this.formDataRecipeDownload.EqpId
          : "ALL";
      //查询所有的RECIPE
      this.$api.Recipe.GetRecipeList4DownloadSetup(
        this.formDataRecipeDownload.EqpType,
        this.formDataRecipeDownload.ModelId,
        eqpId,
        this.formDataRecipeDownload.RecipeIdFilter,
        this.formDataRecipeDownload.RecipeType
      )
        .then((result) => {
          if (result) {
            console.log(result);
            if (result.data.IsOk === true) {
              let currentPage = this.tablePage.currentPage;
              let pageSize = this.tablePage.pageSize;
              let pageStart = (currentPage - 1) * pageSize;
              let pageEnd = pageStart + pageSize;
              let newList = [];
              if (result.data.list.length > 0) {
                this.$utils.toArray(result.data.list).forEach((item, index) => {
                  if (pageStart <= index && index < pageEnd) {
                    // console.log(item);
                    newList.push(item);
                  }
                });
                this.tableDataRecipeDraft = this.$utils.toArray(newList);
                this.tablePage.totalResult = result.data.list.length;
              } else {
                this.$show.openWarning(this.$t("alert_recipe_download_010"));
              }
              this.$notify({
                type: "success",
                message: this.$t("alert_querySuccess"),
              });
            } else {
              this.$show.openWarning(result.data.Msg);
            }
          }
          this.loading = false;
        })
        .then(() => {
          // console.log(this.tableDataRecipeDraft.length>0);
          if (this.tableDataRecipeDraft.length > 0) {
            let recipeInfo = this.tableDataRecipeDraft[0];
            this.bindRecipeParaSpec(recipeInfo);
          }
        })
        .catch(function (error) {
          console.log(error);
          this.loading = false;
          this.$show.openFailed(error);
        });
    },
    bindRecipeParaSpec(recipeInfo) {
      this.$api.eqpManagement
        .getAllEqpParamScaleInfo(
          recipeInfo.EQP_TYPE,
          recipeInfo.MODEL_ID,
          recipeInfo.EQP_ID,
          recipeInfo.PROD_TYPE,
          recipeInfo.RECIPE_ID,
          "",
          "ALL",
          ""
        )
        .then((result) => {
          let currentPage = this.tablePage2.currentPage;
          let pageSize = this.tablePage2.pageSize;
          let pageStart = (currentPage - 1) * pageSize;
          let pageEnd = pageStart + pageSize;
          let newList = [];
          if (result.data.length > 0) {
            this.$utils.toArray(result.data).forEach((item, index) => {
              if (pageStart <= index && index < pageEnd) {
                // console.log(item);
                newList.push(item);
              }
            });
            this.tableDataRecipeParaSpec = this.$utils.toArray(newList);
            this.tablePage2.totalResult = result.data.length;
          } else {
            console.log(
              this.$t("tb_menu_no datainrecipespec") + recipeInfo.recipeId
            );
            this.tableDataRecipeParaSpec = [];
          }
        });
    },
    getProdTypeList() {
      this.recipeTypeList = [];
      this.$api.Recipe.InitComboProdType()
        .then((result) => {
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
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    getEQPTypeList() {
      this.eqpTypeList = [];
      //this.eqpTypeList.push({value:'',label:'ALL'})
      this.$api.StripMap.GetEQPTypeList()
        .then((result) => {
          if (result) {
            console.log(result);
            result.data.forEach((item) => {
              this.eqpTypeList.push({
                value: item.EQP_TYPE,
                label: item.EQP_TYPE,
              });
            });
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    getEqpModelID() {
      this.modelIdList = [];
      //this.modelIdList.push({value:'',label:'ALL'})
      console.log(this.formDataRecipeDownload.EqpType);
      this.$api.StripMap.GetEqpModelID(this.formDataRecipeDownload.EqpType)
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
    getEQPListByModel() {
      this.eqpIdList = [];
      this.eqpIdList.push({ value: "ALL", label: "ALL" });
      console.log(this.formDataRecipeDownload.EqpType);
      console.log(this.formDataRecipeDownload.ModelId);
      this.$api.StripMap.GetEQPListByModel(
        this.formDataRecipeDownload.EqpType,
        this.formDataRecipeDownload.ModelId
      )
        .then((result) => {
          if (result) {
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
    eqpTypeChangedEvent() {
      this.getEqpModelID();
      this.formDataRecipeDownload.ModelId = "";
      this.formDataRecipeDownload.EqpId = "";
    },
    modelIdChangedEvent() {
      this.getEQPListByModel();
      this.formDataRecipeDownload.EqpId = "";
    },
    eqpIdChangedEvent() {
      this.recipeIdList = [];
      this.$api.Recipe.InitComboRecipeList(
        this.formDataRecipeDownload.ModelId,
        this.formDataRecipeDownload.EqpId
      )
        .then((result) => {
          if (result) {
            console.log(result);
            if (result.data.IsOk === true) {
              result.data.list.forEach((item) => {
                this.recipeIdList.push({
                  value: item.RECIPE_ID,
                  label: item.RECIPE_ID,
                });
              });
              if (result.data.list.length > 0) {
                this.formDataRecipeDownload.RecipeId =
                  result.data.list[0].RECIPE_ID;
              }
            }
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      // this.queryWaferMapWaferMapView()
    },
    handlePageChange2({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      // this.queryWaferMapWaferMapView()
    },
    getRecipeIdFromMes() {
      //这里从mes获取recipeId prodType prodId
      console.log(this.$t("tb_menu_getrecipeidfrommes"));
      //同时更新界面数据
    },
    currentChangeEvent({ row }) {
      console.log("currentChangeEvent" + row.RECIPE_ID);
      this.bindRecipeParaSpec(row);
    },
    checkEquipId() {
      // console.log(this.formDataRecipeDownload.EqpType)
      // console.log(this.formDataRecipeDownload.ModelId)
      if (this.formDataRecipeDownload.EqpId.isNullOrWhiteSpace()) {
        return;
      }
      this.$api.StripMap.GetEQPListByModel(
        this.formDataRecipeDownload.EqpType,
        this.formDataRecipeDownload.ModelId
      )
        .then((result) => {
          let checkResult = false;
          if (result) {
            // console.log(result)
            result.data.forEach((item) => {
              // console.log(item.EQP_ID);
              if (item.EQP_ID == this.formDataRecipeDownload.EqpId) {
                checkResult = true;
                // console.log(true)
              }
            });
            return checkResult;
          }
        })
        .then((checkResult) => {
          // console.log("checkResult"+checkResult);
          if (!checkResult) {
            this.$show.openWarning(this.$t("alert_recipe_download_009"));
            this.formDataRecipeDownload.EqpId = "";
          }
        })
        .catch(function (error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
  },
};
</script>

<style type="scss">

.el-main,
.el-header,
.el-footer {
  padding: 0;
}

.content {
  height: 100%;
}
</style>
