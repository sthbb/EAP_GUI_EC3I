<template>
  <el-container class="body">
    <!-- 配方查询 -->
    <el-header height="auto">
        <el-row style="background: #fff">
            <el-col :span="20">
                <vxe-form ref="searchForm" :data="searchForm" @submit="searchEvent">
                    <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
                        <template v-slot>
                            <vxe-select v-model="searchForm.EQP_TYPE" size="small" :placeholder="$t('tg_placeholder')">
                                <vxe-option v-for="(item, index) in eqpTypeList" 
                                  :key="index" 
                                  :value="item.value" 
                                  :label="item.label">
                                </vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
                        <template v-slot>
                            <vxe-select v-model="searchForm.MODEL_ID" size="small" :placeholder="$t('tg_placeholder')">
                                <vxe-option v-for="(item, index) in eqpModelList" 
                                  :key="index" 
                                  :value="item.value" 
                                  :label="item.label">
                                </vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_menu_eqp')" field="EQP_ID">
                        <template v-slot>
                            <vxe-select style="width: 100%;" v-model="searchForm.EQP_ID" filterable :placeholder="$t('please_choose')">
                                <vxe-option v-for="item in EqpFliterList" 
                                  :key="item.EQP_ID" 
                                  :label="item.EQP_ID" 
                                  :value="item.EQP_ID">
                                </vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_recipe_id')" field="RECIPE_ID">
                        <template v-slot>
                            <vxe-input v-model="searchForm.RECIPE_ID" :placeholder="$t('tb_menu_pe_recipeid')" clearable></vxe-input>
                        </template>
                    </vxe-form-item>
                </vxe-form>
            </el-col>
            <el-col :span="4">
                <vxe-toolbar custom ref="Toolbar" style="position:absolute;bottom:0;right: 10px">
                    <template v-slot:tools>
                        <vxe-button type="submit" icon="fa fa-search" @click="searchEvent">{{ $t("a_Query") }}</vxe-button>
                    </template>
                </vxe-toolbar>
            </el-col>
        </el-row>
    </el-header>
    <el-main style="height:100%">
        <el-row style="height: 100%">
            <el-col :span="12" style="height: 100%">
                <el-container style="height:100%">
                    <el-main>
                        <vxe-table class="def-vxe-table-no-page" 
                                ref="xTree"
                                border
                                resizable
                                show-overflow
                                highlight-current-row 
                                highlight-hover-row
                                :height="TableH" 
                                :auto-resize="true"
                                :data="RecipeDataTree"
                                :tree-config="{ transform: true, expandAll: false }"
                                @cell-click="GetRecipePara">
                          <vxe-table-column type="seq" width="100" :title="$t('tb_menu_index')" tree-node></vxe-table-column>
                          <vxe-table-column field="RECIPE_ID" :title="$t('frm_item_recipe_download_recipeIds')"></vxe-table-column>
                          <vxe-table-column field="RECIPE_VER" :title="$t('tb_version')" align="center" width="80"></vxe-table-column>
                          <vxe-table-column field="LOGICAL_ID" title="LOGICAL_ID"></vxe-table-column>
                        </vxe-table>
                    </el-main>
                    <el-footer>
                        <vxe-pager style="background: #fff"
                              :loading="loading" 
                              :current-page="tablePage.currentPage" 
                              :page-size="tablePage.pageSize" 
                              :total="tablePage.totalResult" 
                              :layouts="[ 'PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"                            
                              @page-change="handleRecipePageChange">
                        </vxe-pager>
                    </el-footer>
                </el-container>
            </el-col>
            <el-col :span="12" style="height: 100%">
                <el-container style="height:99%">
                    <el-main>
                        <vxe-table class="def-vxe-table-no-page"
                                border 
                                resizable
                                show-overflow 
                                highlight-current-row 
                                highlight-hover-row 
                                :height="TableH" 
                                :auto-resize="true"
                                :data="RecipeParaData">
                          <vxe-table-column type="seq" width="80" :title="$t('tb_menu_index')" align="center"></vxe-table-column>
                          <vxe-table-column field="RECIPE_ID" :title="$t('frm_item_recipe_download_recipeIds')"></vxe-table-column>
                          <vxe-table-column field="RECIPE_VER" :title="$t('tb_version')" width="80" align="center"></vxe-table-column>
                          <vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')"></vxe-table-column>
                        </vxe-table>
                    </el-main>
                </el-container>
            </el-col>
        </el-row>
    </el-main>
  </el-container>
</template>

<script>
export default {
  name: "RecipeView",
  data() {
    return {
      searchForm: {
        MODEL_ID: '',
        EQP_TYPE: '',
        EQP_ID: '',
        RECIPE_ID: '',
        PROD_TYPE: '',
      },
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      RecipeDataTree: [],
      eqpTypeList: [],
      eqpModelList: [],
      EqpFliterList: [],
      EqpList: [],
      TableH: "100%",
      loading: false,
      RecipeParaData: [],
    };
  },
  watch: {
    "searchForm.EQP_TYPE": {
      handler(newVal, oldVal) {
        this.initComboEqpModel({ value: newVal, $event: MouseEvent })
      },
    },
    "searchForm.MODEL_ID": {
      handler(newVal, oldVal) {
        if (!!newVal) {
          var copyObj = JSON.parse(JSON.stringify(this.EqpList));
          var newArr = copyObj.filter((item) => {
            if ( item.MODEL_ID == this.searchForm.MODEL_ID &&
              item.EQP_TYPE == this.searchForm.EQP_TYPE) {
              return item;
            }
          });
          this.EqpFliterList = newArr
          if (newArr && newArr.length > 0) {
            this.$set(this.searchForm, "EQP_ID", newArr[0].EQP_ID)
          } else {
            this.$set(this.searchForm, "EQP_ID", '')
          }
          // this.getParaTemplateData();
        }
      },
    },
    "RecipeDataTree": {
      handler(newVal, oldVal) {
        this.RecipeParaData = []
      }
    }
  }, 
  created() {
    this.$nextTick(() => {
      this.$refs.xTree.connect(this.$refs.Toolbar)
    })

    //初始化下拉框
    this.initComboEqpType()
    this.GetAllEqp()

    //赋初始值
    this.searchForm.EQP_TYPE = this.GLOBAL.recipeView_eqpType
  },
  methods: {
    initComboEqpType() {
      this.$api.eqpManagement.getAllEqpType().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          }
        })
      })
    },
    initComboEqpModel(elem) {
      let eqpType = elem.value
      this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
        const newList = res.data.map((item) => {
          return {
            id: item.MODEL_ID,
            value: item.MODEL_ID,
            label: item.MODEL_ID,
          }
        })
        this.eqpModelList = newList
        if (newList && newList.length > 0) {
          this.$set(this.searchForm, "MODEL_ID", newList[0]["value"])
        } else {
          this.$set(this.searchForm, "MODEL_ID", "")
        }
      })
    },
    GetAllEqp() {
      this.$api.eqpManagement.GetAllEqp().then((res) => {
        this.EqpFliterList = res.data;
        this.EqpList = res.data;
      });
    },
    searchEvent() {
      this.RecipeDataTree = [];
      this.GetRecipeDataTree(true);
    },
    GetRecipeDataTree(isShowMsg) {
      if (!this.searchForm.MODEL_ID) {
        this.$show.openWarning(this.$t("please_choose_epq_num"));
        return;
      }
      if (!this.searchForm.EQP_ID) {
        this.$show.openWarning(this.$t("please_choose_epq_id"));
        return;
      }
      let param = {
        RECIPE_ID: this.searchForm.RECIPE_ID,
        EQP_ID: this.searchForm.EQP_ID,
        MODEL_ID: this.searchForm.MODEL_ID,
        PROD_TYPE: this.searchForm.PROD_TYPE,
        Page: this.tablePage.currentPage,
        Size: this.tablePage.pageSize,
      };
      this.$api.Recipe.GetRecipeDataTree(param).then((res) => {
        res.data.data.forEach((item) => {
          item.PARENT_ID = item.UPPER_RECIPE_ID??null;
        });
        this.RecipeDataTree = this.$utils.toArrayTree(res.data.data, {
          key: "RECIPE_ID",
          parentKey: "PARENT_ID",
        });
        this.tablePage.totalResult = res.data.total;
        if (isShowMsg) {
          if (res.data.total == 0) {
            this.$show.not_find_data();
          } else {
            this.$show.showMsg(res);
          }
        }
      });
    },
    handleRecipePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.searchEvent();
    },
    GetRecipePara({ row }) {
      let param = {
        RECIPE_ID: row.RECIPE_ID,
        RECIPE_VER: row.RECIPE_VER,
        EQP_ID: row.EQP_ID,
        Page: this.tablePage2.currentPage,
        Size: this.tablePage2.pageSize,
      };
      this.$api.Recipe.GetRecipePara(param).then((res) => {
        this.RecipeParaData = res.data.data;
        this.tablePage2.totalResult = res.data.total;
        this.$show.showMsg(res);
      });
    }
  }
};
</script>

<style scoped lang="scss">
.content {
  height: 100%;
}
.el-header, .el-main, .el-footer {
  padding: 0;
}
</style>
