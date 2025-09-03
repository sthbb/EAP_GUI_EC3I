<template>
<!-- 程序上传管理 -->
<!-- 配方上传-前道 -->
  <el-container class="recipe-upload-container">
    <el-container class="recipe-upload-container-sub">
      <el-aside class="recipe-upload-aside">
        <vxe-form class="recipe-upload-frm"
                  :data="formDataRecipeUpload"
                  title-align="center"
                  title-width="80">
          <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_eqpType')">
            <template #default>
              <vxe-select  class="content-input" v-model="formDataRecipeUpload.EqpType" style="width: 148px !important;"  :placeholder="$t('please_choose')"
                          @change="eqpTypeChangedEvent">
                <vxe-option v-for="eqpType in eqpTypeList" :key="eqpType.value" :value="eqpType.value"
                            :label="eqpType.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_modelId')">
            <template #default>
              <vxe-select  class="content-input" v-model="formDataRecipeUpload.ModelId" style="width: 148px !important;"  :placeholder="$t('please_choose')"
                        @change="modelIdChangedEvent">
                <vxe-option v-for="modelId in modelIdList" :key="modelId.value" :value="modelId.value"
                          :label="modelId.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_eqpId')">
            <template #default>
              <vxe-select  class="content-input" v-model="formDataRecipeUpload.EqpId" style="width: 148px !important;" :placeholder="$t('please_choose')" >
              <vxe-option v-for="eqpId in eqpIdList" :key="eqpId.value" :value="eqpId.value"
                            :label="eqpId.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_recipeType')">
            <template v-slot>
              <vxe-select  class="content-input" v-model="formDataRecipeUpload.RecipeType" :placeholder="$t('please_choose')" style="width: 148px !important;" 
                          > <!-- @change="recipeTypeChangedEvent" -->
                <vxe-option v-for="recipeType in recipeTypeList" :key="recipeType.value" :value="recipeType.value"
                          :label="recipeType.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>

          <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_macRecipe')" field="MacRecipe">
            <template v-slot>
              <vxe-textarea class="content-input" v-model="formDataRecipeUpload.MacRecipe"
                            resize="none" showWordCount maxlength="200" style="width:150px !important;"
                            :placeholder="$t('frm_item_recipe_upload_macRecipe')" rows="5" :autosize="{ minRows: 5, maxRows: 10 }"></vxe-textarea>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_mesRecipe')" field="MesRecipe">
            <template v-slot>
              <!-- resize="vertical" -->
              <vxe-textarea class="content-input" v-model="formDataRecipeUpload.MesRecipe"
                            resize="none" showWordCount maxlength="220" style="width:150px !important;"
                            :placeholder="$t('frm_item_recipe_upload_mesRecipe')" rows="5" :autosize="{ minRows: 5, maxRows: 10 }"></vxe-textarea>
            </template>
          </vxe-form-item>
          <vxe-form-item class="vxe-frm-item">
            <template v-slot>
              <vxe-button  type="button" status="primary" style="margin-left:20px;"
                          :content="$t('frm_item_btn_recipe_upload')" @click="uploadRecipe"></vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-aside>
      <el-main class="recipe-upload-main">
        <p style="margin-left: -20px;margin-top: -1px;">
          <vxe-radio-group v-model="selectTab">
            <vxe-radio-button label="tab1" content="GoldenPara"></vxe-radio-button>
            <vxe-radio-button label="tab2" content="ParaCheck"></vxe-radio-button>
            <!-- <vxe-radio-button label="tab3" content="ParaCheck"></vxe-radio-button> -->
          </vxe-radio-group>
        </p>

        <div v-show="selectTab === 'tab1'">
          <div class="box">
            <!-- <param-card class="item" v-for="(item, index) in ParamCardList" :key=index :info="item" :spec="item"></param-card> -->
            <golden-para-card class="item" v-for="(item, index) in GoldenParaCardList" :key=index :info="item" :spec="item"></golden-para-card>
          </div>
        </div>
        <div v-show="selectTab === 'tab2'">
          <div class="box">
            <!-- <param-card class="item" v-for="(item, index) in ParamCardList" :key=index :info="item" :spec="item"></param-card> -->
            <para-check-card class="item" v-for="(item, index) in ParaCheckCardList" :key=index :info="item" :spec="item"></para-check-card>
          </div>
        </div>
        <!-- <div v-show="selectTab === 'tab3'">
          <div class="box">
            <param-card class="item" v-for="(item, index) in ParaCheckCardList" :key=index :info="item" :spec="item"></param-card>
          </div>
        </div> -->

      </el-main>
    </el-container>
    <!-- <el-footer class="recipe-upload-footer">
      <vxe-form class="recipe-upload-frm" style="margin-top:-10px;">
        <el-row class="aside-btn-row">
            <vxe-form-item class="vxe-frm-item">
              <template v-slot>
                <vxe-button class="recipe-upload-btn" type="button" status="primary"
                            :content="$t('frm_item_btn_recipe_upload')" @click="uploadRecipe"></vxe-button>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item">
              <template v-slot>
                <vxe-button class="recipe-upload-btn" type="button" status="primary"
                            :content="$t('frm_item_btn_save_spec')" @click="saveRecipeParaSpec" v-show="false"></vxe-button>
              </template>
            </vxe-form-item>
        </el-row>
      </vxe-form>
      <vxe-modal v-model="showMdmRecipeIdLias" :title="$t('recipe_upload_modal_title')" width="800" min-width="600"
                :height="modalHeight" min-height="300" destroy-on-close>
        <template v-slot>
          <vxe-form
              :data="formDataRecipeUpload"
              height="2vh"
              title-align="center"
              title-width="108">
            <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_eqpType')">
              <vxe-input class="content-input" v-model="formDataRecipeUpload.EqpType" placeholder="ALL"
                        disabled></vxe-input>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item-narrow" :title="$t('frm_item_recipe_upload_modelId')">
              <vxe-input class="content-input" v-model="formDataRecipeUpload.ModelId" placeholder="ALL"
                        disabled></vxe-input>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item">
              <template v-slot>
                <vxe-button class="recipe-upload-btn" type="button" status="primary" :content="$t('btn_query')"
                            @click="mdmRecipeIdAliasQuery"></vxe-button>
              </template>
            </vxe-form-item>
          </vxe-form>

          <vxe-toolbar :refresh="{query: reload}" export custom>
          </vxe-toolbar>
          <vxe-table
              border
              show-overflow
              resizable
              keep-source
              ref="xTable"
              :height="aliasTableHeight"
              :auto-resize="true"
              :loading="loading"
              :data="mdmRecipeIdLiasData"
              :scroll-y="{gt: -1}"
              :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
              :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
              :export-config="tableExport">
            <vxe-table-column field="ENUM_VAL" :title="$t('tb_recipealias_enumVal')" width="35%"></vxe-table-column>
            <vxe-table-column field="ENUM_VAL_DESC" :title="$t('tb_recipealias_enumValDesc')"
                              width="15%"></vxe-table-column>
            <vxe-table-column field="DEFAULT_FLAG" :title="$t('tb_recipealias_defaultFlag')" width="25%"
                              :edit-render="{name: 'input', require: true}"></vxe-table-column>
            <vxe-table-column :title="$t('btn_action')" width="25%">
              <template v-slot="{ row }">
                <template v-if="$refs.xTable.isActiveByRow(row)">
                  <vxe-button @click="saveRowEvent(row)">{{$t('frm_item_strip_edit_save')}}</vxe-button>
                  <vxe-button @click="cancelRowEvent(row)">{{$t('btn_cancel')}}</vxe-button>
                </template>
                <template v-else>
                  <vxe-button @click="editRowEvent(row)">编辑</vxe-button>
                </template>
              </template>
            </vxe-table-column>
          </vxe-table>
        </template>
      </vxe-modal>
    </el-footer> -->
  </el-container>
</template>

<script>
import paraCheckCard from './ParaCheckCard'
import goldenParaCard from "./GoldenParaCard";


// import paramCard from './ParamCard'

export default {
  name: "recipeUpload",
  components: {
    paraCheckCard, goldenParaCard  //,paramCard
  },
  data() {
    return {
      selectTab:'tab1',
      showMdmRecipeIdLias: false,
      eqpTypeList: [],
      modelIdList: [],
      eqpIdList: [],
      recipeTypeList: 
      [
          {value:'P',label:'P'},
          {value:'E',label:'E'}
      ],
      formDataRecipeUpload: {
        EqpType: '',
        ModelId: '',
        EqpId: '',
        RecipeType: 'E',
        lotId: '',   // 不使用
        StripId: '',   // 不使用
        Rows: '11',  // 不使用
        Columns: '33',  // 不使用
        Block: '1',   // 不使用
        MacRecipe: 'WaferFlow/PRD/MONITOR/ARC29TK760',
        MesRecipe: 'WaferFlow/PRD/MONITOR/ARC29TK760',
        SubOrSup: 'Sub',   // 不使用
        RenewSpec: 'false',   // 不使用
        FnLoc: 'P'    // 不使用
      },
      radioALL: false,
      btnViewRecipe: false,
      mesRecipeAlias: false,
      modelOnly: false,
      dieBondOnly: false,
      ModelList: ["DFD6361"]
      , ParamFormData: {
        PARA_NAME: 'DefaultName',
        CURR_VAL: 19,
        PARA_MODE: 'Exact',
        LOWER_LIMIT: 17,
        UPPER_LIMIT: 23,
        UNIT_PROPORTION: 0.01,
        PARA_UNITS: 'mm',
        TARGET: 20,
        IS_RESULT: '',
        PARA_ID: '',
        MODEL_ID: '',
        RECIPE_ID: '',
        NONE:'NoneControl'
      }
      , ParaCheckCardList: [
      ]
      , GoldenParaCardList:[
      ]
      , mdmRecipeIdLiasData: []
      , tableExport: {
        // 默认选中类型
        type: 'csv',
        // 自定义类型
        types: ['csv', 'html', 'xml', 'txt']  // 'xlsx',
      }
      , loading: false
      , aliasTableHeight: (window.innerHeight - 588)
      , modalHeight: 600
    }
  },
  created() {
    this.getProdTypeList()
    this.getEQPTypeList()
  },
  methods: {
    getProdTypeList() {
      this.recipeTypeList = []
      this.$api.Recipe.InitComboProdType()
          .then(result => {
            if (result) {
              if (result.data.IsOk === true) {
                result.data.list.forEach(item => {
                  this.recipeTypeList.push({value: item.ENUM_VAL, label: item.ENUM_VAL})
                })
              }
            }
          })
          .catch(function (error) {
            console.log(error)
            this.$show.openFailed(error)
          })
    },
    getEQPTypeList() {
      this.eqpTypeList = []
      this.modelIdList = []
      this.eqpIdList = []
      this.formDataRecipeUpload.EqpType = ''
      this.formDataRecipeUpload.ModelId = ''
      this.formDataRecipeUpload.EqpId = ''
      //this.eqpTypeList.push({value:'',label:'ALL'})
      this.$api.eqpManagement.getAllEqpTypeInFact()
          .then(result => {
            if (result) {
              result.data.forEach(item => {
                this.eqpTypeList.push({value: item.value, label: item.label})
              })
            }
          })
          .catch(function (error) {
            console.log(error)
            this.$show.openFailed(error)
          })
    },
    getEqpModelID() {
      this.modelIdList = []
      this.eqpIdList = []
      this.formDataRecipeUpload.ModelId = ''
      this.formDataRecipeUpload.EqpId = ''
      //this.modelIdList.push({value:'',label:'ALL'})
      this.$api.eqpManagement.getAllEqpModelInFact(this.formDataRecipeUpload.EqpType)
          .then(result => {
            if (result) {
              console.log(result)
              result.data.forEach(item => {
                this.modelIdList.push({value: item.value, label: item.label})
              })
            }
          })
          .catch(function (error) {
            console.log(error)
            this.$show.openFailed(error)
          })
    },
    getEQPListByModel() {
      this.eqpIdList = []
      this.formDataRecipeUpload.EqpId = ''
      //this.eqpIdList.push({value:'',label:'ALL'})
      this.$api.eqpManagement.getAllEqpIdInFact(this.formDataRecipeUpload.EqpType, this.formDataRecipeUpload.ModelId)
      //this.$api.StripMap.GetEQPListByModel(this.formDataRecipeUpload.EqpType, this.formDataRecipeUpload.ModelId)
          .then(result => {
            if (result) {
              console.log(result)
              result.data.forEach(item => {
                this.eqpIdList.push({value: item.value, label: item.label})
              })
            }
          })
          .catch(function (error) {
            console.log(error)
            this.$show.openFailed(error)
          })
    },
    eqpTypeChangedEvent() {
      this.getEqpModelID()
    },
    modelIdChangedEvent() {
      this.getEQPListByModel()
    },
    recipeTypeChangedEvent() {
      // if (!this.formDataRecipeUpload.ModelId.isNullOrWhiteSpace()) {
      //   let modelIdStr = this.formDataRecipeUpload.ModelId
      //   if (this.formDataRecipeUpload.RecipeType === "P" && ("Endura_Multi_Cathode" === modelIdStr || "TWINSCAN_NXT_1965Ci" === modelIdStr)) {
      //     this.dieBondOnly = true
      //   } else {
      //     this.dieBondOnly = false
      //     this.formDataRecipeUpload.lotId = ""
      //     this.formDataRecipeUpload.RenewSpec = "False"
      //     this.formDataRecipeUpload.FnLoc = "O"
      //   }
      // }
    },

    viewRecipeIds() {
      this.showMdmRecipeIdLias = true
    },
    // 不使用
    uploadRecipeByEqp() {
      let param = {
        EQP_ID: 'ALL',
        MODEL_ID: this.formDataRecipeUpload.ModelId,
        PROD_TYPE: this.formDataRecipeUpload.RecipeType,
        RECIPE_ID: this.formDataRecipeUpload.ModelId.equalStr("ICOS_T380") ? "/component/" + this.formDataRecipeUpload.MacRecipe.trim() : (
            this.formDataRecipeUpload.ModelId.equalStr("LAM_2300E6") ? this.formDataRecipeUpload.MesRecipe.trim() : this.formDataRecipeUpload.MacRecipe.trim()
        )
      }
      this.$api.Recipe.GetRecipeDraftList(param)
          .then(result => {
            console.log(result)
            if (result) {
              console.log(result.data.IsOk);
              if (result.data.IsOk === true) {
                //1.判断是否有母程序为审核状态
                if (result.data.list.length > 0) {
                  let recipeDraft = result.data.list[0];
                  let recipeState = recipeDraft.RECIPE_STATE;
                  if (recipeState != 'Y' && this.formDataRecipeUpload.SubOrSup === 'Sub') {
                    this.$show.openWarning(this.$t('alert_recipe_upload_009'))  //"最新版本的母程序审核未通过,不可上传子程序!\r\n如需上传,需将此程序审核通过,母程序状态：" + recipeDraft.RECIPE_STATE+",版本："+recipeDraft.RECIPE_VER
                    console.log(this.$t('alert_recipe_upload_009'))
                    return;
                  }
                  console.log(this.formDataRecipeUpload.SubOrSup);
                  console.log("Sup".equalStr(this.formDataRecipeUpload.SubOrSup))

                  if (recipeState != 'N' && recipeState != 'Y' && this.formDataRecipeUpload.SubOrSup === 'Sup') {
                    this.$show.openWarning(this.$t('alert_recipe_upload_010'))  //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
                    console.log(this.$t('alert_recipe_upload_010'))
                    return;
                  }
                  if (this.formDataRecipeUpload.SubOrSup === 'Sup') {
                    this.$confirm(this.$t('alert_recipe_upload_011')).then(type => {  //'母程序已审核通过，继续上传，可能会影响其它机台正常改机，确定上传吗？'
                      if (type === 'confirm') {
                        this.$confirm(this.$t('alert_recipe_upload_012')).then(type => {  //'再次警告：继续上传，可能会影响其它机台正常改机，确定上传吗？'
                          if (type === 'confirm') {
                            this.$confirm(this.$t('alert_recipe_upload_013')).then(type => {  //'最终警告：确定上传吗？'
                              if (type === 'confirm') {
                                this.uploadRecipeAction()
                              }
                            });
                          }
                        });
                      }
                    });
                  } else {
                    this.$confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                      if (type === 'confirm') {
                        this.uploadRecipeAction()
                      }
                    });
                  }
                }
              } else {
                if (this.formDataRecipeUpload.SubOrSup === 'Sub') {
                  this.$show.openWarning(this.$t('alert_recipe_upload_008'))  //"母程序未上传过,不可上传子程序!\r\n请先上传母程序"
                } else {
                  this.$confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                    if (type === 'confirm') {
                      this.uploadRecipeAction()
                    }
                  });
                }
              }
            }
          })
          .catch(error => {
            this.$show.openFailed(error)
            return;
          })
    },
    // 不使用
    uploadRecipeByModel() {
      let param = {
        EQP_ID: 'ALL',
        MODEL_ID: this.formDataRecipeUpload.ModelId,
        PROD_TYPE: this.formDataRecipeUpload.RecipeType,
        // RECIPE_ID: this.formDataRecipeUpload.ModelId.equalStr("ICOS_T380") ? "/component/" + this.formDataRecipeUpload.MacRecipe.trim() : (
        //     this.formDataRecipeUpload.ModelId.equalStr("LAM_2300E6") ? this.formDataRecipeUpload.MesRecipe.trim() : this.formDataRecipeUpload.MacRecipe.trim()
        // )
        RECIPE_ID: this.formDataRecipeUpload.MesRecipe.trim()
      }
      this.$api.Recipe.GetRecipeDraftList(param)
          .then(result => {
            console.log(result)
            if (result.data.list!=null && result.data.list.length > 0) {
              let recipeDraft = result.data.list[0];
              let recipeState = recipeDraft.RECIPE_STATE;
              if (recipeState != 'N' && recipeState != 'Y') {
                this.$show.openWarning(this.$t('alert_recipe_upload_010'))  //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
                console.log(this.$t('alert_recipe_upload_010'))
                return;
              }
              
              this.$confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                  if (type === 'confirm') {
                    this.uploadRecipeAction()
                  }
                });
            }
            else
            {
              this.$confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                  if (type === 'confirm') {
                    this.uploadRecipeAction()
                  }
                });
            }
          })
          .catch(error => {
            this.$show.openFailed(error)
            return;
          })
    },
    uploadRecipeByEqpNew() {
      let param = {
        EQP_ID: this.formDataRecipeUpload.EqpId,
        MODEL_ID: this.formDataRecipeUpload.ModelId,
        PROD_TYPE: this.formDataRecipeUpload.RecipeType,
        RECIPE_ID: this.formDataRecipeUpload.MacRecipe.trim()
      }
      this.$api.Recipe.GetRecipeDraftList(param)
          .then(result => {
            console.log(result)
            if (result.data.list!=null && result.data.list.length > 0) {
              let recipeDraft = result.data.list[0];
              let recipeState = recipeDraft.RECIPE_STATE;
              if (recipeState != 'N' && recipeState != 'Y') {
                this.$show.openWarning('有未审核的最新版本, 请先在审核界面处理！')  //"最新版本的母程序在审核中,不可重复上传母程序!\r\n如需上传,需将最新母程序先锁定或通过审核,程序状态：" + recipeDraft.RECIPE_STATE + ",版本：" + recipeDraft.RECIPE_VER
                console.log(this.$t('alert_recipe_upload_010'))
                return;
              }
              else{
                this.$confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                    if (type === 'confirm') {
                      this.uploadRecipeAction()
                    }
                  });
              }
            }
            else
            {
              this.$confirm(this.$t('alert_recipe_upload_017')).then(type => {  //'确认上传程序操作'
                  if (type === 'confirm') {
                    this.uploadRecipeAction()
                  }
                });
            }
          })
          .catch(error => {
            this.$show.openFailed(error)
            return;
          })
    },
    uploadRecipe() {
      console.log('uploadRecipe')
      if (this.formDataRecipeUpload.EqpType.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t('alert_recipe_upload_001'))  //"请选择查询的设备类型"
        return
      }
      if (this.formDataRecipeUpload.ModelId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t('alert_recipe_upload_002'))  //"请选择查询的设备型号"
        return
      }
      if (this.formDataRecipeUpload.EqpId.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t('alert_recipe_upload_003'))  //"请选择查询的设备名称"
        return
      }
      if (this.formDataRecipeUpload.RecipeType.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t('alert_recipe_upload_004'))  //"请选择查询的配方型号"
        return
      }
      if (this.formDataRecipeUpload.MacRecipe.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t('alert_recipe_upload_005'))  //"请输入要上传的机台配方编号"
        return
      }
      if (this.formDataRecipeUpload.MesRecipe.isNullOrWhiteSpace()) {
        this.$show.openWarning(this.$t('alert_recipe_upload_006'))  //"请输入要上传的MES配方编号"
        return
      }
      this.uploadRecipeByEqpNew();
    },
    uploadRecipeAction() {
      console.log('uploadRecipeAction');
      // Todo 此处测试时前后台核对一下
      let RecipeParamDraft = {
        RECIPE_ID: this.formDataRecipeUpload.MacRecipe,
        EQP_ID: this.formDataRecipeUpload.EqpId,
        MODEL_ID: this.formDataRecipeUpload.ModelId,
        PROD_TYPE: this.formDataRecipeUpload.RecipeType,
        UPDATE_SPEC: this.formDataRecipeUpload.RenewSpec,  // 不使用
        DIE_STYLE: this.formDataRecipeUpload.FnLoc,   // 不使用
        RECIPE_ID_MES: this.formDataRecipeUpload.MesRecipe,
        UPLOAD_MOTHER_RECIPE: this.formDataRecipeUpload.SubOrSup === 'Sup' ? "true" : "false",    // 不使用
      }

      this.$api.Recipe.UploadRecipeActionPre(RecipeParamDraft)
          .then(result => {
            if (result) {
              console.log(result)
              if (result.data.IsOk === true) {
                // console.log(result.data.Dict)
                // console.log(result.data.Dict.listInfo)
                this.ParaCheckCardList = [];
                // console.log(result.data.list)
                // result.data.list.forEach((item, index) => {
                result.data.Dict.listInfo.forEach((item, index) => {
                  // //item 就是当日按循环到的对象
                  // //index是循环的索引，从0开始
                  item.NONE = "NoneControl"
                  this.ParaCheckCardList.push(item)  // 箭头函数可用 this  function this指代当前函数
                })
                this.GoldenParaCardList = [];
                result.data.Dict.listGolden.forEach((item, index) => {

                  this.GoldenParaCardList.push(item)
                })

                // this.$show.openSuccess(result.data.Msg);
                this.$notify({
                  type:'success',
                  message:'result.data.Msg'
                })
              } else {
                this.ParaCheckCardList = [];
                this.GoldenParaCardList = [];
                console.log(result);
                this.$show.openFailed(result.data.Msg);
              }
            }
          })
          .catch(function (error) {
            console.log(error)
            this.$show.openFailed(error)
            return
          })
    },
    saveRecipeParaSpec() {
      // alert('003')
      // Todo 保存操作  20210106
      console.log(this.ParaCheckCardList)
    },
    mdmRecipeIdAliasQuery() {
      this.$api.Recipe.GetRecipeAliasInfo('')
          .then(result => {
            if (result) {
              console.log(result)
              if (result.data.IsOk === true) {
                if (result.data.list.length > 0) {
                  this.mdmRecipeIdLiasData = result.data.list
                }
              }
            }
          })
          .catch(function (error) {
            console.log(error)
            this.$show.openFailed(error)
            return
          })

    },
    editRowEvent(row) {
      this.$refs.xTable.setActiveRow(row)
    },
    saveRowEvent(row) {
      this.$refs.xTable.clearActived().then(() => {
        this.loading = true;
        console.log(row);
        if (row.ENUM_VAL.length > 0) {
          this.$api.Recipe.SaveMdmRecipeIdAlias(row).then(result => {
            if (result) {
              console.log(result)
              if (result.data.IsOk == true) {
                this.$show.execSuccess()
                this.mdmRecipeIdAliasQuery();
              } else if (result.data.IsOk == false) {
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
        } else {
          this.$show.openWarning(this.$t('alert_recipe_upload_018'))  //"MES RecipeId 不能为空"
          this.mdmRecipeIdAliasQuery();
          return;
        }
      })
    },
    cancelRowEvent(row) {
      const xTable = this.$refs.xTable
      xTable.clearActived().then(() => {
        // 还原行数据
        xTable.revertData(row)
      })
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll()
      return this.mdmRecipeIdAliasQuery()
    },

  },
  mounted() {
    const that = this
    window.onresize = () => {
      return (() => {
        window.screenHeight = document.body.clientHeight
        that.screenHeight = window.screenHeight
        this.aliasTableHeight = (window.innerHeight - 588)
      })()
    }
  }
}
</script>

<style type="scss" scoped>
.recipe-upload-container .recipe-upload-main {
  padding: 1px 20px 5px 20px !important;
  background-color: #1f2d3d;
  /* height: 81vh; */
  height: 87vh;
}

.recipe-upload-container .recipe-upload-aside {
  width: 250px !important;
  background-color: #99a9bf;
  /* height: 81vh; */
  height: 87vh;
  overflow-x: hidden;
}

.recipe-upload-container .recipe-upload-container-sub {
  /* height: 81vh; */
  height: 87vh;
}

.recipe-upload-container {
  height: 6vh !important;
  /* background-color: red; */
  background-color: white;
}

.recipe-upload-container .vxe-frm-item {
  padding: .5em .8em .5em .5em !important;
}

.recipe-upload-container .vxe-frm-item-narrow {
  padding: .5em .8em .5em .5em !important;
}

.recipe-upload-container .recipe-upload-aside .vxe-frm-item-narrow .content-input {
  width: 100px !important;
}

.recipe-upload-container .vxe-frm-item-wide {
  padding: .5em .8em .5em .5em !important;
}

.recipe-upload-container .recipe-upload-aside .vxe-frm-item-wide .content-input {
  width: 270px !important;
}

.recipe-upload-container .vxe-frm-item-middle {
  padding: .5em .8em .5em .5em !important;
}

.recipe-upload-container .recipe-upload-aside .vxe-frm-item-middle .content-input {
  width: 220px !important;
}

.recipe-upload-container .recipe-upload-aside .rowRowHeight {
  height: 45px !important;
}

.recipe-upload-container .recipe-upload-main .vxe-toolbar-low {
  margin-top: -7px !important;
  margin-bottom: -6px !important;
}

.recipe-upload-container .recipe-upload-btn {
  margin-left:10px !important;
  width: 114px !important;
}

.recipe-upload-container .aside-btn-row .vxe-frm-item {
  padding: .5em .8em .5em .2em !important;
}

.recipe-upload-container .recipe-upload-aside .recipe-upload-frm {
  height: 100% !important;
}

.recipe-upload-container {
  padding: 0px !important;
}

.recipe-upload-container .recipe-upload-frm {
  height: 100% !important;
}

.box {
  /* height: 100%;
  width:100%; */
  flex-direction: row;
  justify-content: left;
  align-items: center;
  align-content: center;
  background-color: transparent;
  /* !*margin-left: -5px;*! */
  display: flex;
  flex-wrap: wrap;
}

.item {
  /*width: 20px;*/
  /*height: 30px;*/
  /*background-color: red;*/
  margin: 8px 4px 8px 4px;
  align-self: center;
}

</style>
