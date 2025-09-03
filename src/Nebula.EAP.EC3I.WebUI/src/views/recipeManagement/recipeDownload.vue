<template>
  <el-container>
    <!-- 配方下载 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form
          :data="searchForm"
        >
          <vxe-form-item
            class="vxe-frm-item"
            :title="$t('frm_item_recipe_upload_eqpType')"
          >
            <vxe-select
              class="content-input"
              v-model="searchForm.EqpType"
              :placeholder="$t('please_choose')"
              @change="eqpTypeChangedEvent"
            >
              <vxe-option
                v-for="eqpType in eqpTypeList"
                :key="eqpType.value"
                :value="eqpType.value"
                :label="eqpType.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item"
            :title="$t('frm_item_recipe_upload_modelId')"
          >
            <vxe-select
              class="content-input"
              v-model="searchForm.ModelId"
              :placeholder="$t('please_choose')"
              @change="modelIdChangedEvent"
            >
              <vxe-option
                v-for="modelId in modelIdList"
                :key="modelId.value"
                :value="modelId.value"
                :label="modelId.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item"
            :title="$t('frm_item_recipe_upload_eqpId')"
          >
            <vxe-select
              class="content-input"
              v-model="searchForm.EqpId"
              :placeholder="$t('please_choose')"
              @change="eqpIdChangedEvent"
            >
              <vxe-option
                v-for="eqpId in eqpIdList"
                :key="eqpId.value"
                :value="eqpId.value"
                :label="eqpId.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item
            class="vxe-frm-item"
            :title="$t('frm_item_recipe_upload_recipeType')"
          >
            <vxe-select
              class="content-input"
              v-model="searchForm.RecipeType"
              :placeholder="$t('please_choose')"
              @change="eqpIdChangedEvent"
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
            :title="$t('frm_item_recipe_download_recipeIds')"
          >
            <vxe-select
              class="content-input"
              v-model="searchForm.RecipeId"
              :placeholder="$t('please_choose')"
            >
              <vxe-option
                v-for="recipeId in recipeIdList"
                :key="recipeId.value"
                :value="recipeId.value"
                :label="recipeId.label"
              ></vxe-option>
            </vxe-select>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          custom
          ref="Toolbar"
          style="position:absolute; bottom: 0;right: 10px;"
        >
          <template v-slot:tools>
            <vxe-button icon="fa fa-search" status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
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
      ref="xTable"
      :auto-resize="true"
      :height="tableHeight"
      :loading="loading"
      :data="tableDataRecipeDraft"
      @cell-click="handleClick"
      align="center"
      :scroll-y="{ gt: -1 }"
    >
      <vxe-table-column
        type="seq"
        :title="$t('tb_menu_index')"
        width="60"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column
        field="RECIPE_ID"
        :title="$t('frm_item_recipe_download_recipeId')"
        width="340"
        align="left"
      ></vxe-table-column>
      <vxe-table-column
        field="RECIPE_VER"
        :title="$t('frm_item_recipe_download_recipeVer')"
        width="80"
      ></vxe-table-column>
      <vxe-table-column
        field="RECIPE_STATE"
        :title="$t('frm_item_recipe_download_recipeState')"
        width="80"
      ></vxe-table-column>
      <vxe-table-column
        field="EQP_TYPE"
        :title="$t('frm_item_recipe_download_eqpType')"
        width="120"
      ></vxe-table-column>
      <vxe-table-column
        field="MODEL_ID"
        :title="$t('frm_item_recipe_download_modelId')"
        min-width="130"
      ></vxe-table-column>
      <vxe-table-column
        field="EQP_ID"
        :title="$t('frm_item_recipe_download_eqpId')"
        width="100"
      ></vxe-table-column>
      <vxe-table-column
        field="PROD_ID"
        :title="$t('frm_item_recipe_download_prodId')"
        width="160"
      ></vxe-table-column>
      <vxe-table-column
        field="PROD_TYPE"
        :title="$t('frm_item_recipe_download_prodType')"
        width="80"
      ></vxe-table-column>
      <vxe-table-column
        field="UPLOAD_EQP_ID"
        :title="$t('frm_item_recipe_download_uploadEqpId')"
        width="120"
      ></vxe-table-column>
      <vxe-table-column
        field="UPDATE_USER"
        :title="$t('frm_item_recipe_download_updateUser')"
        width="100"
      ></vxe-table-column>
      <vxe-table-column
        field="UPDATE_TIME"
        :title="$t('frm_item_recipe_download_updateTime')"
        width="180"
      ></vxe-table-column>
      <vxe-table-column
        field="REMARK"
        :title="$t('frm_item_recipe_download_remark')"
        min-width="200"
      ></vxe-table-column>

    </vxe-table>

    
    </el-main>
    <el-footer>
      <vxe-form :data="formDataTarget">
      <vxe-form-item
        class="vxe-frm-item"
        :title="$t('frm_item_recipe_upload_eqpType')"
      >
        <vxe-select
          class="content-input"
          v-model="formDataTarget.EqpType"
          placeholder="ALL"
          disabled
        >
          <vxe-option
            v-for="eqpType in eqpTypeList"
            :key="eqpType.value"
            :value="eqpType.value"
            :label="eqpType.label"
          ></vxe-option>
        </vxe-select>
      </vxe-form-item>
      <vxe-form-item
        class="vxe-frm-item"
        :title="$t('frm_item_recipe_upload_modelId')"
      >
        <vxe-select
          class="content-input"
          v-model="formDataTarget.ModelId"
          placeholder="ALL"
          disabled
        >
          <vxe-option
            v-for="modelId in modelIdList"
            :key="modelId.value"
            :value="modelId.value"
            :label="modelId.label"
          ></vxe-option>
        </vxe-select>
      </vxe-form-item>
      <vxe-form-item
        class="vxe-frm-item"
        :title="$t('frm_item_recipe_upload_eqpId')"
      >
        <vxe-select
          class="content-input"
          v-model="formDataTarget.EqpId"
          :placeholder="$t('please_choose')"
        >
          <vxe-option
            v-for="eqpId in eqpIdList"
            :key="eqpId.value"
            :value="eqpId.value"
            :label="eqpId.label"
          ></vxe-option>
        </vxe-select>
      </vxe-form-item>
      <vxe-form-item class="vxe-frm-item">
        <template v-slot>
          <vxe-button status="primary" @click="downloadRecipeAction" v-show="isDownloadBtn">{{ $t('btn_recipe_download_action') }}</vxe-button>
        </template>
      </vxe-form-item>
      <vxe-form-item class="vxe-frm-item">
        <template v-slot>
          <vxe-button status="primary" @click="exportRecipeBodyData" v-show="isDownloadBtn">{{ $t('btn_export_recipe_body_data') }}</vxe-button>
        </template>
      </vxe-form-item>         
    </vxe-form>
    </el-footer>

    <vxe-modal
      v-model="modalViewParam"
      id="myModal6"
      width="1298"
      height="525"
      min-width="1298"
      min-height="525"
      storage
      transfer
    >
      <template v-slot:title>
        <span style="color: red;">RMS_RecipeParamItems</span>
      </template>
      <template v-slot>
        <el-container class="recipe-download-modal-container">
          <el-aside class="recipe-download-modal-aside">
            <vxe-form
              :data="formDataRecipeInfo"
              title-align="right"
              title-width="80"
            >
              <el-row>
                <el-col :span="24">
                  <vxe-form-item
                    class="vxe-frm-item-middle"
                    :title="$t('frm_item_recipe_upload_modelId')"
                    field="ModelId"
                  >
                    <template v-slot>
                      <vxe-input
                        class="content-input"
                        v-model="formDataRecipeInfo.MODEL_ID"
                        :placeholder="$t('frm_item_placeholder_txt')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <vxe-form-item
                    class="vxe-frm-item-middle"
                    :title="$t('frm_item_recipe_upload_eqpId')"
                    field="EqpId"
                  >
                    <template v-slot>
                      <vxe-input
                        class="content-input"
                        v-model="formDataRecipeInfo.EQP_ID"
                        :placeholder="$t('frm_item_placeholder_txt')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <vxe-form-item
                    class="vxe-frm-item-middle"
                    :title="$t('frm_item_recipe_upload_recipeType')"
                    field="ProdType"
                  >
                    <template v-slot>
                      <vxe-input
                        class="content-input"
                        v-model="formDataRecipeInfo.PROD_TYPE"
                        :placeholder="$t('frm_item_placeholder_txt')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <vxe-form-item
                    class="vxe-frm-item-middle"
                    :title="$t('frm_item_recipe_download_recipeId')"
                    field="RecipeId"
                  >
                    <template v-slot>
                      <vxe-textarea
                        class="content-input"
                        v-model="formDataRecipeInfo.RECIPE_ID"
                        :placeholder="$t('frm_item_placeholder_txt')"
                        resize="vertical"
                        disabled
                      ></vxe-textarea>
                    </template>
                  </vxe-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <vxe-form-item
                    class="vxe-frm-item-middle"
                    :title="$t('frm_item_recipe_download_recipeVer')"
                    field="RecipeVer"
                  >
                    <template v-slot>
                      <vxe-input
                        class="content-input"
                        v-model="formDataRecipeInfo.RECIPE_VER"
                        :placeholder="$t('frm_item_placeholder_txt')"
                        disabled
                      ></vxe-input>
                    </template>
                  </vxe-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <vxe-form-item
                    class="vxe-frm-item-middle"
                    :title="$t('frm_item_recipe_download_remark')"
                    field="Remark"
                  >
                    <template v-slot>
                      <vxe-textarea
                        class="content-input"
                        v-model="formDataRecipeInfo.REMARK"
                        :placeholder="$t('frm_item_placeholder_txt')"
                        resize="vertical"
                        disabled
                      ></vxe-textarea>
                    </template>
                  </vxe-form-item>
                </el-col>
              </el-row>
            </vxe-form>
          </el-aside>
          <el-main class="recipe-download-modal-main">
            <div class="box">
              <param-item
                class="item"
                v-for="(item, index) in ParamItemList"
                :key="index"
                :info="item"
                :spec="item"
              >
              </param-item>
            </div>
          </el-main>
        </el-container>
      </template>
    </vxe-modal>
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
      searchForm: {
        EqpType: this.GLOBAL.recipeDownload_eqpType,
        ModelId: this.GLOBAL.recipeDownload_eqpModel,
        EqpId: this.GLOBAL.recipeDownload_eqpId,
        // EqpId: 'D1500-0470',
        RecipeType: "P", // P
        RecipeId: this.GLOBAL.recipeDownload_recipeId, //PQR\12-P25Q32LCWFHX-EM760-12-120-270
        // ???
        // MarkType:'',
        MacRecipe: "",
        MesRecipe: "",
        SubOrSup: "Sub",
        RenewSpec: "False",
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
      loading: false,
      submitLoading: false,
      selectRow: null,
      showEdit: false,
      tableHeight: "99%",
    };
  },
  created() {
    this.getProdTypeList();
    this.getEQPTypeList();
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.Toolbar);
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

      this.$api.Recipe.GetRecipeParaCheckInfo(this.formDataRecipeInfo)
        .then((result) => {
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
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
          return;
        });
    },
    downloadRecipeAction() {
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

      this.$XModal
        .confirm(this.$t("alert_recipe_download_008"))
        .then((type) => {
          //'确认下载程序到机台操作？'
          if (type === "confirm") {
            console.log(this.recipeDraft);
            let downloadRecipeDraft = {
              EQP_ID: this.recipeDraft.EQP_ID,
              RECIPE_ID: this.recipeDraft.RECIPE_ID,
              PROD_TYPE: this.recipeDraft.PROD_TYPE,
              RECIPE_VER: this.recipeDraft.RECIPE_VER,
              DOWN_EQP_ID: this.formDataTarget.EqpId,
              MODEL_ID: this.recipeDraft.MODEL_ID,
              UPLOAD_EQP_ID: this.recipeDraft.UPLOAD_EQP_ID,
            };

            this.loading = true;
            this.$api.Recipe.DownloadRecipeAction(downloadRecipeDraft)
              .then((result) => {
                if (result.data.IsOk === true) {
                  this.$show.execSuccess()
                } else {
                  this.$show.openFailed(result.data.Msg);
                }

                this.loading = false;
              })
              .catch(function(error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
                return;
              });
          }
        });
    },     
    exportRecipeBodyData(){
      let row = this.$refs.xTable.getCurrentRecord()
      if(!!row){
        let eqpType = row.EQP_TYPE??''
        let modelId = row.MODEL_ID??''
        let eqpId = row.EQP_ID??''
        let recipeId = row.RECIPE_ID??''
        let recipeVersion = row.RECIPE_VER??''
        let prodType = row.PROD_TYPE??''

        this.$refs.xTable.clearCurrentRow().then(()=>{
          this.$api.ppc.exportRecipeBodyData(
            modelId,eqpId,recipeId,recipeVersion,prodType).then((res)=>{ 
              if(!res.data.IsOk){
                this.$show.openWarning(res.data.Msg)
                return;
              }  
              let nowP = new Date();
              let timeFmt = nowP.Format("yyyyMMddHHmm");
              const fileName=`RECIPE_${modelId}_${recipeVersion}_${timeFmt}`;
              let recipeBase64Str = JSON.parse(res.data.Dict);
              
              this.$recipeStrUtils.saveAsFile(recipeBase64Str,fileName)
          })
        })
      }else{
        this.$show.openWarning(this.$t('alert_ifsrabbit_001'))
      }
    },
    searchEvent() {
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
      if (this.searchForm.EqpType.isNullOrWhiteSpace()) {
        // 请选择查询的设备类型！
        this.$show.openWarning(this.$t("alert_recipe_download_001"));
        return;
      }
      if (this.searchForm.ModelId.isNullOrWhiteSpace()) {
        // 请选择查询的设备型号！
        this.$show.openWarning(this.$t("alert_recipe_download_002"));
        return;
      } else {
        if (
          this.$api.Recipe.ModelList.indexOf(
            this.searchForm.ModelId
          ) >= 0
        ) {
          if (this.searchForm.EqpId.isNullOrWhiteSpace()) {
            // 请选择查询的设备名称！
            this.$show.openWarning(this.$t("alert_recipe_download_003"));
            return;
          }
        }
      }
      if (this.searchForm.RecipeId.isNullOrWhiteSpace()) {
        // 请选择查询的程序名称！
        this.$show.openWarning(this.$t("alert_recipe_download_004"));
        return;
      }
      this.loading = true;
      // this.$api.Recipe.GetRecipeList4Download(
      this.$api.Recipe.GetRecipeListDownload(
        this.searchForm.EqpType,
        this.searchForm.ModelId,
        this.searchForm.EqpId,
        this.searchForm.RecipeId,
        this.searchForm.RecipeType
      )
        .then((result) => {
          if (result) {
            console.log(result);
            if (result.data.IsOk === true) {
              this.tableDataRecipeDraft = result.data.list;
              console.log(this.tableDataRecipeDraft);
              if (result.data.list.length > 0) {
                this.recipeDraft = result.data.list[0];
                this.recipeDraft.EQP_TYPE = this.searchForm.EqpType;

                this.formDataTarget.EqpType = this.recipeDraft.EQP_TYPE;
                this.formDataTarget.ModelId = this.recipeDraft.MODEL_ID;
                //this.formDataTarget.EqpId = this.recipeDraft.EQP_ID

                this.isDownloadBtn = true;
              }
              this.$notify({
                type: "success",
                message: this.$t('alert_querySuccess'),
              });
            } else {
              this.$notify({
                type: "warning",
                message: result.data.Msg,
              });
            }
          }
          this.loading = false;
        })
        .catch(function(error) {
          console.log(error);
          this.loading = false;
          this.isDownloadBtn = false;
          this.$show.openFailed(error);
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
        .catch(function(error) {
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
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    getEqpModelID() {
      this.modelIdList = [];
      //this.modelIdList.push({value:'',label:'ALL'})
      console.log(this.searchForm.EqpType);
      this.$api.StripMap.GetEqpModelID(this.searchForm.EqpType)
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
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    getEQPListByModel() {
      this.eqpIdList = [];
      this.eqpIdList.push({ value: "ALL", label: "ALL" });
      console.log(this.searchForm.EqpType);
      console.log(this.searchForm.ModelId);
      this.$api.StripMap.GetEQPListByModel(
        this.searchForm.EqpType,
        this.searchForm.ModelId
      )
        .then((result) => {
          if (result) {
            console.log(result);
            result.data.forEach((item) => {
              this.eqpIdList.push({ value: item.EQP_ID, label: item.EQP_ID });
            });
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    eqpTypeChangedEvent() {
      this.getEqpModelID();
      this.recipeIdList = [];
      this.searchForm.RecipeId = "";
      this.searchForm.ModelId = "";
      this.searchForm.EqpId = "";
    },
    modelIdChangedEvent() {
      this.getEQPListByModel();
      this.searchForm.EqpId = "";
      this.recipeIdList = [];
      this.searchForm.RecipeId = "";
    },
    eqpIdChangedEvent() {
      this.recipeIdList = [];
      this.searchForm.RecipeId = "";
      this.$api.Recipe.InitComboRecipeList(
        this.searchForm.ModelId,
        this.searchForm.EqpId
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
                this.searchForm.RecipeId =
                  result.data.list[0].RECIPE_ID;
              }
            }
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
        });
    },
    handleClick({ row }) {
      this.recipeDraft = {
        RECIPE_ID: row.RECIPE_ID,
        RECIPE_VER: row.RECIPE_VER,
        EQP_ID: row.EQP_ID,
        PROD_TYPE: row.PROD_TYPE,
        DOWN_EQP_ID: this.formDataTarget.EqpId,
        MODEL_ID: row.MODEL_ID,
        UPLOAD_EQP_ID: row.UPLOAD_EQP_ID,
      };
    },
    queryWaferMapWaferMapView() {
      if (this.formData.WaferId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_001")); //"请输入查询的芯片型号"
        return;
      }
      if (this.formData.CustId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_002")); //"请输入查询的客户代码"
        return;
      }

      let currPage = this.tablePage.currentPage;
      let start = 0;
      if (currPage === 1) start = 0;
      if (currPage > 1)
        start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      var parm = {
        // DIE_ID: this.formData.DieId,
        WAFER_ID: this.formData.WaferId,
        CUST_ID: this.formData.CustId,
        START: start,
        PAGE_SIZE: this.tablePage.pageSize,
      };
      this.rowData = {
        WAFER_ID: "",
        CUST_ID: "",
        EQP_ID: "",
        DEVICE_ID: "",
        LOT_ID: "",
        FNLOC: "",
        ROWCT: "",
        COLCT: "",
        PRDCT: "",
        EVENT_TIME: "",
        BIN_LIST: "",
      };
      this.tableData = [];
      this.loading = true;
      this.$api.WaferMap.QueryWaferMapWaferMapView(
        this.formData.WaferId,
        this.formData.CustId,
        start,
        this.tablePage.pageSize
      )
        .then((result) => {
          if (result) {
            console.log(result);
            this.tableData = result.data.list;
            this.tablePage.totalResult = result.data.recordsTotal;
            if (result.data.list.length > 0) {
              Object.assign(this.rowData, result.data.list[0]);
            }
          }
          this.loading = false;
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },
    exportWaferMapWaferMapView() {
      if (this.rowData.WAFER_ID.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_003")); // 未查询到Wafer信息，无法导出
        return;
      }

      // Todo 20201230 暂时注释
      // Wafer信息有误 注释4 Test
      // if (this.rowData.ROWCT * this.rowData.COLCT != this.rowData.BIN_LIST.length)
      // {
      //     this.$show.openWarning(this.$t('alert_wafer_map_waferMapView_004'))  // Wafer信息有误，导出失败
      //     return
      // }

      // this.$show.execSuccess();
      // let blob = new Blob([response.data[0].Value], {type: "text/plain;charset=utf-8"});
      // this.$fileSaver.saveAs(blob, response.data[0].Key + ".sfm");

      let header =
        "LOTID: " +
        this.rowData.LOT_ID +
        "\r\n" +
        "Customer Code:" +
        this.rowData.CUST_ID +
        "\r\n" +
        "Column:" +
        this.rowData.COLCT +
        "\r\n" +
        "Row:" +
        this.rowData.ROWCT +
        "\r\n";
      let binList = "";
      let binIdx = 0;
      for (binIdx; binIdx < this.rowData.BIN_LIST.length; binIdx++) {
        binList += this.rowData.BIN_LIST[binIdx];
        if ((binIdx + 1) % this.rowData.COLCT === 0) {
          binList += "\r\n";
        }
      }

      let blob = new Blob([header + binList], {
        type: "text/plain;charset=utf-8",
      });
      this.$fileSaver.saveAs(blob, this.rowData.WAFER_ID + ".txt");

      return;

      // 是否再次查询
      if (this.formData.WaferId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_001")); //"请输入查询的芯片型号"
        return;
      }
      if (this.formData.CustId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t("alert_wafer_map_waferMapView_002")); //"请输入查询的客户代码"
        return;
      }

      let currPage = this.tablePage.currentPage;
      let start = 0;
      if (currPage === 1) start = 0;
      if (currPage > 1)
        start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      var parm = {
        // DIE_ID: this.formData.DieId,
        WAFER_ID: this.formData.WaferId,
        CUST_ID: this.formData.CustId,
        START: start,
        PAGE_SIZE: this.tablePage.pageSize,
      };
      this.tableData = [];
      this.loading = true;
      this.$api.WaferMap.QueryWaferMapWaferMapView(
        this.formData.WaferId,
        this.formData.CustId,
        start,
        this.tablePage.pageSize
      )
        .then((result) => {
          if (result) {
            console.log(result);
            this.tableData = result.data.list;
            this.tablePage.totalResult = result.data.recordsTotal;
          }
          this.loading = false;
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryWaferMapWaferMapView();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryWaferMapWaferMapView();
    },
    currentChangeEvent({ row }) {
      Object.assign(this.rowData, row);
    },
    getCurrentEvent() {
      this.$XModal.alert(JSON.stringify(this.$refs.xTable.getCurrentRecord()));
    }
  } 
}
</script>

<style type="scss" scoped>
.recipe-download-container {
  padding: 0px 20px 5px 20px !important;
}
.recipe-download-container .recipe-download-header {
  height: 105px !important;
}
.recipe-download-container .recipe-download-footer {
  height: 70px !important;
}
.recipe-download-container .vxe-frm-item {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}
.recipe-download-container .vxe-frm-item-narrow {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}
.recipe-download-container .vxe-frm-item-wide {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}
.recipe-download-container .vxe-frm-item-wideMax {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}
.recipe-download-container .vxe-frm-item-middle {
  padding: 0.5em 0.8em 0.5em 0.5em !important;
}
.recipe-download-container
  .recipe-download-main
  .vxe-frm-item-narrow
  .content-input,
.recipe-download-container
  .recipe-download-header
  .vxe-frm-item-narrow
  .content-input {
  width: 120px !important;
}
.recipe-download-container
  .recipe-download-main
  .vxe-frm-item-narrowMin
  .content-input,
.recipe-download-container
  .recipe-download-header
  .vxe-frm-item-narrowMin
  .content-input {
  width: 80px !important;
}
.recipe-download-container
  .recipe-download-main
  .vxe-frm-item-wideMax
  .content-input,
.recipe-download-container
  .recipe-download-header
  .vxe-frm-item-wideMax
  .content-input {
  width: 370px !important;
}
.recipe-download-container
  .recipe-download-main
  .vxe-frm-item-wide
  .content-input,
.recipe-download-container
  .recipe-download-header
  .vxe-frm-item-wide
  .content-input {
  width: 300px !important;
}
.recipe-download-container
  .recipe-download-main
  .vxe-frm-item-middle
  .content-input,
.recipe-download-container
  .recipe-download-header
  .vxe-frm-item-middle
  .content-input {
  width: 220px !important;
}

.recipe-download-container .recipe-download-header .rowRowHeight {
  height: 60px !important;
}
.recipe-download-container .recipe-download-main .rowRowHeight {
  height: 10px !important;
}

.recipe-download-container .vxe-frm-item-wideMax >>> .vxe-input--inner {
  /* color: #606266; */
  background-color: white;
}
.recipe-download-container .vxe-frm-item-narrowMin >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.recipe-download-container .vxe-frm-item-wide >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.recipe-download-container .vxe-frm-item-narrow >>> .vxe-input--inner {
  color: #606266;
  background-color: #f3f3f3;
}
.recipe-download-container .vxe-frm-item-middle >>> .vxe-input--inner {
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
.recipe-download-modal-container .recipe-download-modal-main {
  padding: 1px 20px 5px 20px !important;
}

.recipe-download-modal-container
  .recipe-download-modal-aside
  .vxe-frm-item-narrow
  .content-input {
  width: 120px !important;
}
.recipe-download-modal-container
  .recipe-download-modal-aside
  .vxe-frm-item-narrowMin
  .content-input {
  width: 80px !important;
}
.recipe-download-modal-container
  .recipe-download-modal-aside
  .vxe-frm-item-wideMax
  .content-input {
  width: 370px !important;
}
.recipe-download-modal-container
  .recipe-download-modal-aside
  .vxe-frm-item-wide
  .content-input {
  width: 300px !important;
}
.recipe-download-modal-container
  .recipe-download-modal-aside
  .vxe-frm-item-middle
  .content-input {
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
