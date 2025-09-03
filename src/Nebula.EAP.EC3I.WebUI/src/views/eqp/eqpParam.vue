<template>
  <el-container class="content">
    <!-- 参数管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="18">
          <vxe-form ref="searchForm" :data="searchForm">
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
              <template v-slot>
                <eqp-type
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="initComboEqpModel"
                ></eqp-type>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
              <template v-slot>
                <eqp-model
                  ref="eqpModel"
                  v-model="searchForm.MODEL_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="modelIdChange"
                ></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_menu_paraid')" field="PARA_ID">
              <template v-slot>
                <vxe-select
                  v-model="searchForm.PARA_ID"
                  :placeholder="$t('tg_placeholder')"
                  clearable
                >
                  <vxe-option
                    v-for="(item, index) in eqpParamList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_enum_id')" field="PARA_TYPE">
              <template v-slot>
                <vxe-select
                  v-model="searchForm.PARA_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  clearable
                >
                  <vxe-option
                    v-for="(item, index) in paramTypeList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('tb_menu_paramode')"
              field="PARA_MODE"
              clearable
            >
              <template v-slot>
                <vxe-input
                  v-model="searchForm.PARA_MODE"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="6">
          <vxe-toolbar
            ref="xToolbar"
            import
            custom
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template v-slot:buttons> </template>
            <template v-slot:tools>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
              <vxe-button @click="resetEvent" icon="fa fa-repeat" square>{{
                $t("btn_reset")
              }}</vxe-button>
              <vxe-button
                @click="insertEvent"
                icon="fa fa-plus"
                square
                style="margin-right: 10px"
                >{{ $t("a_add") }}</vxe-button
              >
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main>
      <vxe-table
        class="def-vxe-table"
        border
        :highlight-hover-row="true"
        resizable
        keep-source
        import
        align="center"
        ref="xTable"
        :height="tableHeight"
        :edit-rules="validRules"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }"
        :import-config="{
          remote: true,
          importMethod: this.importEvent,
          types: ['xls', 'xlsx'],
          modes: ['insert'],
        }"
        :data="tableData"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
          align="center"
          fixed="left"
        ></vxe-table-column>
        <vxe-table-column
          field="MODEL_ID"
          :title="$t('tb_type_id')"
        ></vxe-table-column>
        <vxe-table-column
          field="PARA_ID"
          :title="$t('tb_menu_paraid')"
          :edit-render="{ name: 'input' }"
        >
          <template #edit="{ row }">
            <vxe-input
              v-model="row.PARA_ID"
              :disabled="!typeEnabled"
            ></vxe-input>
          </template>
        </vxe-table-column>
        <vxe-table-column
          field="PARA_GROUP"
          :title="$t('tb_menu_parametergroup')"
          :edit-render="{}"
          :width="200"
        >
          <template #edit="{ row }">
            <vxe-select
              v-model="row.PARA_GROUP"
              clearable
              transfer
              @change="paraGroupChange(row, $event)"
              :disabled="!typeEnabled">
              <vxe-option
                v-for="item in paramGroupList"
                :key="item.PARA_GROUP + '_' + item.PARA_TYPE"
                :value="item.PARA_GROUP"
                :label="item.PARA_GROUP + '(' + item.PARA_TYPE + ')'"
              ></vxe-option>
            </vxe-select>
          </template>
        </vxe-table-column>
        <vxe-table-column
          field="PARA_TYPE"
          :title="$t('tb_enum_id')"
          :edit-render="{ name: 'input', enabled: typeEnabled }"
        ></vxe-table-column>
        <!--      <vxe-table-column field="PROD_ID" title="PROD_ID" :edit-render="{name: 'input'}"></vxe-table-column>-->
        <!--      <vxe-table-column field="PROC_PKG_ID" title="PROC_PKG_ID" :edit-render="{name: 'input'}"></vxe-table-column>-->
        <!--      <vxe-table-column field="CUST_ID" title="CUST_ID" :edit-render="{name: 'input'}"></vxe-table-column>-->
        <vxe-table-column
          field="PARA_NAME"
          :title="$t('tb_menu_paraname')"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="PARA_DESC"
          :title="$t('tb_menu_paradesc')"
          align="left"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="PARA_ATTR"
          :title="$t('tb_menu_Parameterproperties')"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="PARA_MODE"
          :title="$t('tb_menu_paramode')"
          :edit-render="{ name: '$select', options: paramModeSel }"
        ></vxe-table-column>
        <vxe-table-column
          field="PARA_UNITS"
          :title="$t('tb_menu_parameterunit')"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="TARGET"
          :title="$t('tb_menu_target')"
          :edit-render="{ name: '$input' }"
        ></vxe-table-column>
        <vxe-table-column
          field="LOWER_LIMIT"
          :title="$t('tb_menu_lowerlimit')"
          :edit-render="{ name: '$input', props: { type: 'double' } }"
        ></vxe-table-column>
        <vxe-table-column
          field="UPPER_LIMIT"
          :title="$t('tb_menu_upperlimit')"
          :edit-render="{ name: '$input', props: { type: 'double' } }"
        ></vxe-table-column>
        <vxe-table-column
          field="PRIORITY"
          :title="$t('tb_menu_priority')"
          :edit-render="{ name: 'input' }"
        ></vxe-table-column>
        <vxe-table-column
          :title="$t('a_action')"
          width="120"
          fixed="right"
          show-overflow
          align="center"
        >
          <template slot-scope="scope">
            <template v-if="$refs.xTable.isActiveByRow(scope.row)">
              <vxe-button
                status="success"
                size="mini"
                icon="fa fa-check"
                @click="btnSave(scope.row)"
              ></vxe-button>
              <vxe-button
                status="danger"
                size="mini"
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
                status="danger"
                icon="fa fa-trash"
                @click="btnDelete(scope.row)"
              ></vxe-button> </template
          ></template>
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
        @page-change="handlePageChange1"
      >
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
export default {
  name: "eqpParam",
  components: {
    eqpType,
    eqpModel,
  },
  props: ["eqpRowSelected"],
  data() {
    // const lowerLimitValid = ({ cellValue }) => {
    //   let num = Number(cellValue);
    //   var reg = /^[0-9]+\.?[0-9]*$/;
    //   if (!cellValue || reg.test(num)) {
    //   } else {
    //     console.log(typeof cellValue);
    //     return new Error(this.$t("tb_menu_lowernotvalidnumber"));
    //   }
    // };
    // const upperLimitValid = ({ cellValue }) => {
    //   let num = Number(cellValue); 
    //   var reg = /^[0-9]+\.?[0-9]*$/;
    //   if (!cellValue || reg.test(num)) {
    //   } else {
    //     return new Error(this.$t("tb_menu_uppernotvalidnumber"));
    //   }
    // };
    // const targetLimitValid = ({ cellValue }) => {
    //   let num = Number(cellValue); 
    //   var reg = /^[0-9]+\.?[0-9]*$/;
    //   if (!cellValue || reg.test(num)) {
    //   } else {
    //     return new Error(this.$t("tb_menu_uppernotvalidnumber"));
    //   }
    // };

    return {
      tableHeight: "99%",
      loading: false,
      fullscreen: false,
      submitLoading: false,
      eqpParamList: [],
      paramTypeList: [],
      paramModeList: [],
      paramGroupList: [],
      paramModeSel: [
        { id: "Exact", value: "Exact", label: "Exact" },
        { id: "Range", value: "Range", label: "Range" },
        { id: "None", value: "None", label: "None" },
      ],
      tableData: [],
      selectRow: {},
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: undefined,
        EQP_TYPE: undefined,
        PARA_ID: "",
        PARA_TYPE: "",
        PARA_MODE: "",
      },
      validRules: {
        MODEL_ID: [
          {
            required: true,
            trigger: "change",
            message: this.$t("tb_menu_typenumbernoempty"),
          },
        ],
        PARA_ID: [
          {
            required: true,
            trigger: "change",
            message: this.$t("tb_menu_ne_paraid"),
          },
        ],
        PARA_TYPE: [
          { required: true, message: this.$t("tb_menu_ne_paratype") },
        ],
        PARA_GROUP: [
          { required: true, message: this.$t("tb_menu_ne_paragroup") },
        ],
        LOWER_LIMIT: [
          { message: this.$t("tb_validator_lower_limit"), trigger: "blur"  },
          // { validator: lowerLimitValid }
        ],
        UPPER_LIMIT: [
          { message: this.$t("tb_validator_upper_limit"), trigger: "blur"  },
          // { validator: upperLimitValid }
        ],
        TARGET: [
          { message: this.$t("tb_validator_target"), trigger: "blur" },
          // { validator: targetLimitValid }
        ]
      },
      typeEnabled: true,
    };
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      // 自定义表头列宽
      // let cols = xTable.getColumns().forEach((item) => {
      //   let itemTemp = item;
      //   itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
      //   return itemTemp;
      // });
      let cols = xTable.getColumns().map((item) => {
        let itemTemp = item;
        itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
        return itemTemp;
      });
      xTable.refreshColumn(cols);

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
    });
    let eqpType = this.eqpRowSelected ? this.eqpRowSelected.EQP_TYPE : "";
    let modelId = this.eqpRowSelected ? this.eqpRowSelected.MODEL_ID : "";
    let rowSelected = this.eqpRowSelected;
    if (rowSelected) {
      this.$set(this.searchForm, "MODEL_ID", modelId);
      this.$set(this.searchForm, "EQP_TYPE", eqpType);
      this.$emit("addEqpConfig");
    }
    this.getTable();
  },
  methods: {
    initComboEqpModel() {
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.PARA_ID = undefined;
      if (this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
      this.eqpParamList = [];
    },
    initComboParamID() {
      let modelId = this.searchForm.MODEL_ID;
      if (modelId) {
        this.$api.eqpManagement
          .getAllEqpParamId(this.searchForm.MODEL_ID)
          .then((res) => {
            this.eqpParamList = res.data.map((m) => {
              return {
                id: m.PARA_ID,
                value: m.PARA_ID,
                label: m.PARA_ID,
              };
            });
          });
      }
    },
    initComboParamType() {
      this.$api.eqpManagement
        .GetParamTypeByModelId(
          this.searchForm.MODEL_ID,
          this.searchForm.PARA_ID
        )
        .then((res) => {
          this.paramTypeList = res.data.map((m) => {
            return {
              id: m.PARA_TYPE,
              value: m.PARA_TYPE,
              label: m.PARA_TYPE,
            };
          });
        });
      this.searchForm.PARA_TYPE = undefined;
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE;
      let modelId = this.searchForm.MODEL_ID;
      let paramId = this.searchForm.PARA_ID;
      let paramType = this.searchForm.PARA_TYPE;
      let paramMode = this.searchForm.PARA_MODE;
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
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement
        .getAllEqpParamInfo(eqpType, modelId, paramId, paramType, paramMode)
        .then((res) => {
          let data = res.data;
          let dataLength = res.data.length;
          if (data && dataLength > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (dataLength == 0) {
            this.$show.not_find_data();
          }
          this.tableData = data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = dataLength;
          this.loading = false;
        });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    searchEvent() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      this.searchForm = {
        MODEL_ID: "",
        EQP_TYPE: "",
        PARA_ID: "",
        PARA_TYPE: "",
        PARA_MODE: "",
      };
    },
    insertEvent() {
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }
      this.typeEnabled = true;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          MODEL_ID: this.searchForm.MODEL_ID,
          PARA_MODE: "Exact",
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    importEvent({ file }) {
      this.$api.eqpManagement.ImportEqpParamInfo(file).then((res) => {
        this.reload();
        this.$show.success(this.$t("import_success"));
      });
      // return new Promise((resolve, reject) => {
      //   console.log(file);
      //   resolve();
      // });
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }

      let cellValue = row["PARA_MODE"];
      if (["Range"].includes(cellValue)) {
        if (!row["UPPER_LIMIT"]) {
          this.$XModal.message({
            message: this.$t("tb_validator_upper_limit"),
            status: "warning",
          });
          return;
        }
        if (!row["LOWER_LIMIT"]) {
          this.$XModal.message({
            message: this.$t("tb_validator_lower_limit"),
            status: "warning",
          });
          return;
        }
        if (row["UPPER_LIMIT"] < row["LOWER_LIMIT"]) {
          this.$XModal.message({
            message: this.$t("tb_menu_limit_beless"),
            status: "warning",
          });
          return;
        }
      } else if (["Exact"].includes(cellValue)) {
        if (!row["TARGET"]) {
          this.$XModal.message({
            message: this.$t("tb_validator_target"),
            status: "warning",
          });
          return;
        }
      }
      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement
          .saveOrUpdateEqpParamInfo(row)
          .then(() => {
            this.reload();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t("a_save_failed"), e);
          });
      });
    },
    btnEdit(row) {
      this.typeEnabled = false;
      this.$refs.xTable.setActiveRow(row);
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
          let modelId = row["MODEL_ID"] ?? "";
          let paramId = row["PARA_ID"] ?? "";
          if (!modelId || !paramId) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteParamInfo(modelId, paramId)
            .then((res) => {
              this.$refs.xTable.remove(row);
              this.$show.execSuccess();
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    //获取参数组查询列表
    getParamGroupList() {
      this.$api.eqpManagement
        .getEqpParamGroup(this.searchForm.EQP_TYPE, this.searchForm.MODEL_ID)
        .then((res) => {
          this.paramGroupList = res.data;
        });
    },
    //参数组改变事件
    paraGroupChange(selectedRow, selectedOption) {
      let selectedParamGroup = this.paramGroupList.find(
        (w) => w.PARA_GROUP == selectedOption.value
      );
      if (selectedParamGroup) {
        selectedRow.PARA_TYPE = selectedParamGroup.PARA_TYPE;
        //使用清除激活再重新设置激活行，不然参数类型文本框值不会显示
        this.$refs.xTable.clearActived();
        this.$refs.xTable.setActiveRow(selectedRow);
      }
    },
    //设备型号改变事件
    modelIdChange() {
      this.initComboParamType();
      this.initComboParamID();
      this.getParamGroupList();
      this.searchForm.PARA_TYPE = undefined;
    },
  },
};
</script>

<style scoped lang="scss">
.content {
  height: 100%;
}
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
