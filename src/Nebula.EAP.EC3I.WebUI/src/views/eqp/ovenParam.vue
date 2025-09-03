<template>
  <!--烤箱参数管理-->
  <el-container>
    <el-header height="50px">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form ref="searchForm" :data="searchForm">
              <vxe-form-item :title="$t('tb_menu_nonsecsmodelid')" field="MODEL_ID">
                <template v-slot>
                  <vxe-select v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in eqpModelList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                    </vxe-option>
                  </vxe-select>
                </template>
              </vxe-form-item>
              <vxe-form-item :title="$t('tb_menu_recipeparanumber')" field="RECIPE_ID">
                <template v-slot>
                  <vxe-select v-model="searchForm.RECIPE_ID" :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="(item, index) in eqpParamSpecList" 
                      :key="index" 
                      :value="item.value" 
                      :label="item.label">
                    </vxe-option>
                  </vxe-select>
                </template>
              </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar ref="xToolbar" custom style="position: absolute; bottom: 0; right: 10px">
            <template v-slot:tools>
                <vxe-button @click="searchEvent" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
                <vxe-button @click="insertEvent" icon="fa fa-plus">{{ $t("a_add") }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main style="background: #fff">
      <el-row style="height:100%;">
        <el-col style="height:100%;" :span="14">
          <vxe-table
              border
              highlight-hover-row
              highlight-current-row            
              resizable
              auto-resize
              keep-source
              ref="xTable"
              align="center"
              :height="tableHeight"
              :edit-rules="validRulesComputed"
              :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false, }" 
              :column-config="{ minWidth: '135'}"
              :data="tableData">
            <vxe-table-column type="seq" width="60" :title="$t('tb_menu_index')" align="center"></vxe-table-column>
            <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')"></vxe-table-column>
            <vxe-table-column field="MODEL_ID" :title="$t('tb_type_id')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled }, }"></vxe-table-column>
            <vxe-table-column field="EQP_ID" :title="$t('frm_item_eqpId')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled }, }"></vxe-table-column>
            <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled }, }"></vxe-table-column>
            <vxe-table-column field="PARA_GROUP" min-width="120" :title="$t('tb_menu_parametergroup')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled }, }"></vxe-table-column>
            <vxe-table-column field="PARA_TYPE" :title="$t('tb_enum_id')" :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled }, }"></vxe-table-column>
            <vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_DESC" min-width="110" align="left" :title="$t('tb_menu_paradesc')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_ID" min-width="120" :title="$t('tb_menu_paraid')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_MODE" :title="$t('tb_menu_paramode')" :edit-render="{ name: '$select', options: paramModeSel }"></vxe-table-column>
            <vxe-table-column field="PARA_UNITS" :title="$t('tb_menu_parameterunit')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="TARGET" :title="$t('tb_menu_target')" :edit-render="{ name: '$input', props: { type: 'double' } }"></vxe-table-column>
            <vxe-table-column field="LOWER_LIMIT" :title="$t('tb_menu_lowerlimit')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="UPPER_LIMIT" :title="$t('tb_menu_upperlimit')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipeVer')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="UPDATE_USER" :title="$t('tb_menu_updateuser')"></vxe-table-column>
            <vxe-table-column field="UPDATE_TIME" :title="$t('tb_strip_sum_eventTime')"></vxe-table-column>
            <vxe-table-column :title="$t('a_action')" min-width="120" fixed="right">
                <template slot-scope="scope">
                    <template v-if="$refs.xTable.isActiveByRow(scope.row)">
                        <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(scope.row)"></vxe-button>
                        <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="btnCancel(scope.row)"></vxe-button>
                    </template>
                    <template v-else>
                        <vxe-button type="text" icon="fa fa-pencil" @click="btnEdit(scope.row)"></vxe-button>
                        <vxe-button type="text" status="danger" icon="fa fa-trash" @click="btnDelete(scope.row)"></vxe-button>
                    </template>
                </template>
            </vxe-table-column>
          </vxe-table>          
        </el-col>
        <el-col style="height:100%;" :span="10">
          <vxe-table
              ref="xGrid"
              border
              highlight-hover-row
              resizable
              auto-resize
              align="center"            
              :height="tableHeight"
              :edit-config="{ trigger: 'dblclick', mode: 'row', enabled: false, activeMethod: activeMethod }"
              :column-config="{ minWidth: '135'}"
              :data="tableData2">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center"></vxe-table-column>
            <vxe-table-column field="MODEL_ID" :title="$t('tb_type_id')"></vxe-table-column>
            <vxe-table-column field="PARA_ID" min-width="110" :title="$t('tb_menu_paraid')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_TYPE" :title="$t('tb_enum_id')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_DESC" min-width="115" :title="$t('tb_menu_paradesc')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_MODE" :title="$t('tb_menu_paramode')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="PARA_UNITS" :title="$t('tb_menu_parameterunit')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="TARGET" :title="$t('tb_menu_target')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="LOWER_LIMIT" :title="$t('tb_menu_lowerlimit')" :edit-render="{ name: 'input' }"></vxe-table-column>
            <vxe-table-column field="UPPER_LIMIT" :title="$t('tb_menu_upperlimit')" :edit-render="{ name: 'input' }"></vxe-table-column>
          </vxe-table>          
        </el-col>
      </el-row>
    </el-main>
    <el-footer style="height: max-content;">
      <el-row>
        <el-col :span="14">
          <vxe-pager style="background: #fff"
            :loading="loading"
            :current-page="tablePage1.currentPage"
            :page-size="tablePage1.pageSize"
            :total="tablePage1.totalResult"
            :layouts="[ 'PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"            
            @page-change="handlePageChange1">
          </vxe-pager>
        </el-col>
        <el-col :span="10">
          <vxe-pager style="background: #fff"
            :loading="loading"
            :current-page="tablePage2.currentPage"
            :page-size="tablePage2.pageSize"
            :total="tablePage2.totalResult"
            :layouts="[ 'PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
            @page-change="handlePageChange2">
          </vxe-pager>
        </el-col>
      </el-row>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "ovenParam",
  data() {    
    return {
      typeEnabled: true,
      tableHeight: '100%',
      loading: false,
      submitLoading: false,
      selectRow: null,
      eqpModelList: [],
      eqpParamSpecList: [],
      paramIdSel: [],
      paramModeSel: [
        { id: "Exact", value: "Exact", label: "Exact" },
        { id: "Range", value: "Range", label: "Range" },
        { id: "None", value: "None", label: "None" },
      ],
      tableData: [],
      tableData2: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: this.GLOBAL.ovenParam_MODEL_ID,
        RECIPE_ID: this.GLOBAL.ovenParam_RECIPE_ID,
      }
    }
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.xToolbar);
    });
    //初始化下拉框数据
    this.initComboEqpModel();
    this.initComboOvenRecipeID(this.GLOBAL.ovenParam_MODEL_ID);
  },
  computed: {
    validRulesComputed() {
      const paramIdValid = this.paramIdValid;
      const targetValid = this.targetValid;
      return {
        RECIPE_ID: [
          { required: true, message: this.$t("tb_menu_ne_recipeid") },
        ],
        MODEL_ID: [
          { required: true, message: this.$t("tb_menu_typenumbernoempty") },
        ],
        EQP_ID: [
          { required: true, message: this.$t("tb_menu_ne_eqpid") }
        ],
        PROD_TYPE: [
          { required: true, message: this.$t("tb_menu_ne_prod id") }
        ],
        PARA_GROUP: [
          { required: true, message: this.$t("tb_menu_ne_paragroup") },
        ],
        PARA_TYPE: [
          { required: true, message: this.$t("tb_menu_ne_paratype") },
        ],
        PARA_ID: [
          { required: true, trigger: "change", message: this.$t("tb_menu_ne_paraid") }, 
          {
            validator({cellValue}){
              return paramIdValid(cellValue);
            }
          }
        ],
        TARGET: [
          {
            validator({cellValue}){
              return targetValid(cellValue);
            }
          }
        ]
      }
    },
  },
  watch: {
    "tableData.length": {
      handler(newVal, oldVal) {
        if (newVal.length == 0) {
          let modelId = this.searchForm.MODEL_ID ?? "";
          this.initComboOvenRecipeID(modelId);
        }
      },
    },
    "searchForm.MODEL_ID": {
      handler(newVal, oldVal) {
        this.initModelWithRelated({ value: newVal, $event: MouseEvent });
      }
    }
  },
  methods: {
    paramIdValid(cellValue){
      if (cellValue) {
        let index = this.paramIdSel.indexOf(cellValue);
        if (index == "-1") {
          return new Error(this.$t("tb_menu_valid_paraid"));
        }
      }
    },
    targetValid(cellValue){
      let num = Number(cellValue);
      var reg = /^[0-9]+\.?[0-9]*$/;
      if (reg.test(num)) {
      } else {
        return new Error(this.$t("tb_menu_valid_value"));
      }
    },
    initComboEqpModel() {
      this.$api.eqpManagement.getOvenModeId().then((res) => {
        this.eqpModelList = res.data.map((item) => {
          return {
            id: item.MODEL_ID,
            value: item.MODEL_ID,
            label: item.MODEL_ID,
          };
        });
      });
    },
    initComboOvenRecipeID(modelId) {
      if (!modelId) {
        return;
      }
      this.$api.eqpManagement.getOvenRecipeID(modelId).then((res) => {
        this.eqpParamSpecList = res.data.map((item,index) => {
          return {
            id: item.RECIPE_ID,
            value: item.RECIPE_ID,
            label: item.RECIPE_ID,
          };
        });
        this.searchForm.RECIPE_ID = this.eqpParamSpecList[0]?(this.eqpParamSpecList[0]['value']??''):'';
      });
    },
    initComboParamID() {
      this.$api.eqpManagement
        .getAllEqpParamId(this.searchForm.MODEL_ID)
        .then((res) => {
          this.paramIdSel = res.data.map((item) => {
            return item.PARA_ID;
          });
        });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;      
      this.initComboOvenRecipeID(modelId);
    },
    async getTable() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      let recipeId = this.searchForm.RECIPE_ID ?? "";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      let res = await this.$api.eqpManagement.getOvenData(modelId, recipeId);
      if (res.data && res.data.length > 0) {
        this.$show.openSuccess(this.$t("alert_querySuccess"));        
      } else if (res.data.length == 0) {
        this.$show.not_find_data();
      }
      this.tableData = res.data.slice(pageStart, pageEnd);
      this.tablePage1.totalResult = res.data.length;
      this.loading = false;
    },
    async bindGrid(modelId) {
      let currentPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      let data = await this.$api.eqpManagement.getRecipeParamData(modelId, currentPage, pageSize);     
      this.tableData2 = data.data.list.slice(pageStart, pageEnd);
      this.tablePage2.totalResult = data.data.count;

      this.loading = false;
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    handlePageChange2({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      this.bindGrid("");
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }

      let ovenDataList = [];
      let tempList = [];
      let _tempList = [];
      let tempList_ = [];
      this.$api.eqpManagement
        .getOvenData(row["MODEL_ID"], row["RECIPE_ID"])
        .then((res) => {
          ovenDataList = res.data;
        });
      ovenDataList.forEach((item, index) => {
        if (item.PARA_ID == row["PARA_ID"]) {
          tempList.push(item);
        }
      });
      if (tempList.length > 0) {
        this.$XModal.message({
          message: this.$t("tb_menu_ovenstagecreated"),
          status: "warning",
        });
        return;
      }

      if (row["PARA_TYPE"] != "X") {
        ovenDataList.forEach((item, index) => {
          if (item.PARA_ID == "PARA_017" || item.PARA_ID == "PARA_018") {
            _tempList.push(item);
          }
        });
        if (_tempList.length > 0) {
          let paraType = _tempList[0].PARA_TYPE ? _tempList[0].PARA_TYPE : 1;
          let ovenParaType = row["PARA_TYPE"] ? row["PARA_TYPE"] : 1;
          if (ovenParaType >= paraType) {
            this.$XModal.message({
              message: this.$t("tb_menu_beforeotherstages"),
              status: "warning",
            });
            return;
          }
        }
      } else if (row["PARA_TYPE"] == "X") {
        if (ovenDataList.length == 0) {
          this.$XModal.message({
            message: this.$t("tb_menu_heatingstage"),
            status: "warning",
          });
          return;
        }
        ovenDataList.forEach((item, index) => {
          if (item.PARA_ID != "PARA_017" && item.PARA_ID != "PARA_018") {
            tempList_.push(item);
          }
        });
        tempList_.sort(function (a, b) {
          let x = a["PARA_TYPE"];
          let y = b["PARA_TYPE"];
          return x < y ? -1 : x > y ? 1 : 0;
        });
        let paraType = tempList_.slice(-1)[0]["PARA_TYPE"];
        paraType = paraType ? paraType : 1;
        row["PARA_TYPE"] = paraType + 1 + "";
      }

      let rowLink = JSON.parse(JSON.stringify(row));
      rowLink.EQP_ID = "ALL";
      rowLink.RECIPE_VER = "001";
      rowLink.RECIPE_STATE = "A";
      rowLink.PROD_ID = null;
      rowLink.PROC_PKG_ID = null;
      rowLink.UPLOAD_EQP_ID = null;
      rowLink.UPDATE_USER = this.$storage.user.get().user_id;

      this.$refs.xTable.clearActived().then(() => {
        this.saveOrUpdate(row, rowLink);
      });
      // this.reload();
    },
    async saveOrUpdate(row, rowLink) {
      const res = await this.$api.eqpManagement.saveOrUpdateOvenData(row, rowLink);
      if (res) {
        if (res.data.indexOf("success") || res.data.indexOf("sucess")) {
          this.searchEvent();
          this.$show.execSuccess();
        } else {
          this.$show.execfailed();
        }
      }
    },
    btnEdit(row) {
      this.$refs.xTable.setActiveRow(row);
      this.typeEnabled = false;
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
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
          let paramId = row["PARA_ID"] ?? "";
          let eqpId = row["EQP_ID"] ?? "";
          let prodType = row["PROD_TYPE"] ?? "";

          if (!modelId || !paramId || !recipeId) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteOvenDataInfo(recipeId, modelId, eqpId, prodType, paramId)
            .then((res) => {
              if (res.data === "Delete sucess") {
                this.$refs.xTable.remove(row);
                this.$show.execSuccess();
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
    searchEvent() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      if (!modelId) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }

      // 清除所有状态
      this.$refs.xTable.clearAll();
      this.initComboParamID();
      // 获取新数据
      this.getTable();
      // 获取关联表格数据
      this.bindGrid(modelId);
    },
    resetEvent() {
      this.searchForm.MODEL_ID = "";
      this.searchForm.RECIPE_ID = "";
    },
    insertEvent() {
      this.typeEnabled = true;
      let modelId = this.searchForm.MODEL_ID ?? "";
      let recipeId = this.searchForm.RECIPE_ID ?? "";

      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          RECIPE_ID: recipeId,
          MODEL_ID: modelId,
          EQP_ID: "ALL",
          PARA_MODE: "Exact",
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    activeMethod({ row }){
      const editRecord = this.$refs.xTable.getActiveRecord();
      const editRecordIndex = editRecord?editRecord['rowIndex']:'-1';
      if(editRecordIndex > -1){
        const editRow = Object.assign({}, this.tableData[editRecordIndex]);       
        editRow['PARA_NAME'] = row['PARA_NAME']; 
        editRow['PARA_DESC'] = row['PARA_DESC']; 
        editRow['PARA_ID'] = row['PARA_ID']; 
        editRow['PARA_MODE'] = row['PARA_MODE']; 
        editRow['PARA_UNITS'] = row['PARA_UNITS']; 
        editRow['TARGET'] = row['TARGET']; 
        editRow['LOWER_LIMIT'] = row['LOWER_LIMIT']; 
        editRow['UPPER_LIMIT'] = row['UPPER_LIMIT']; 
        this.$set(this.tableData,editRecordIndex,editRow);
        this.$refs.xTable.setActiveRow(editRow);
      }else{
        console.log("左侧无编辑状态行，双击右侧行数据无效！！！");
      }      
      return false;
    }
  }
};
</script>

<style scoped lang="scss">
.el-header, .el-main, .el-footer {
  padding: 0;
}
</style>
