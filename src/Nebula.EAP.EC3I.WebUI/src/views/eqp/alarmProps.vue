<template>
  <el-container>
    <!-- 关键报警属性 -->
    <el-header>
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form
            ref="searchForm"
            :data="searchForm"
            style="background: #fff; padding: 0 5px"
          >
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
              <template v-slot>
                <eqp-type
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="initComboEqpModel"
                  @clear="eqpTypeClear"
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
                  styleStr="width: 100px"
                  clearable
                >
                </eqp-model>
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
              <vxe-button @click="searchEvent" icon="fa fa-search">{{
                $t("a_Query")
              }}</vxe-button>
              <vxe-button @click="resetEvent" icon="fa fa-repeat">{{
                $t("btn_reset")
              }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main>
      <el-row style="height: 100%">
        <el-col :span="12" style="height: 100%">
          <el-container style="height: 100%">
            <el-header height="auto">
              <vxe-toolbar
                ref="xToolbar2"
                custom
                :refresh="{ query: reload2 }"
                style="background: #fff; padding: 0 5px"
              >
                <template v-slot:buttons>
                  <label> {{ $t("tb_menu_Alarmspecification") }} </label>
                  <label
                    style="font-size: 0.7em; padding-left: 30px; color: red"
                    >{{ $t("tb_menu_nnoedite_alarmdetails") }}</label
                  >
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main style="height: 100%">
              <vxe-grid
                ref="xGrid"
                border
                resizable
                auto-resize
                highlight-hover-row
                highlight-current-row
                align="center"
                :height="tableHeight"
                :data="tableData2"
                @cell-dblclick="getTable"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_ID"
                  width="100px"
                  :title="$t('tb_alarm_id')"
                ></vxe-table-column>
                <vxe-table-column
                  field="EQP_ID"
                  width="100px"
                  :title="$t('frm_item_eqpId')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_LEVEL"
                  width="100px"
                  :title="$t('tb_alarm_level')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_TEXT"
                  align="left"
                  :title="$t('tb_alarm_text')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
              </vxe-grid>
            </el-main>
            <el-footer>
              <vxe-pager
                style="background: #fff"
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
                @page-change="handlePageChange2"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
        </el-col>
        <el-col :span="12" style="height: 100%">
          <el-row style="height: 100%">
            <el-container style="height: 100%">
              <el-header height="auto">
                <vxe-toolbar
                  class="bgTransparent"
                  ref="xToolbar"
                  custom
                  :refresh="{ query: reload }"
                >
                  <template v-slot:buttons>
                    <label> {{ $t("mu_alarmprops") }} </label>
                    <label
                      style="font-size: 0.7em; padding-left: 30px; color: red"
                      >{{ $t("tb_menu_recipientsandcc") }}</label
                    >
                  </template>
                  <template v-slot:tools>
                    <vxe-button
                      style="margin-right: 13px; padding-left: 9px"
                      icon="fa fa-plus"
                      @click="insertEvent"
                    >
                      {{ $t("btn_add") }}
                    </vxe-button>
                  </template>
                </vxe-toolbar>
              </el-header>
              <el-main>
                <vxe-table
                  ref="xTable"
                  border
                  resizable
                  auto-resize
                  keep-source
                  header-align="center"
                  align="center"
                  highlight-hover-row
                  highlight-current-row
                  :height="tableHeight"
                  :edit-rules="validRules"
                  :edit-config="{
                    trigger: 'manual',
                    mode: 'row',
                    showStatus: true,
                    autoClear: false,
                  }"
                  :data="tableData"
                >
                  <vxe-table-column
                    type="seq"
                    :title="$t('tb_menu_index')"
                    width="60"
                    align="center"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="ALARM_ID"
                    width="120"
                    :title="$t('tb_alarm_id')"
                    :edit-render="{
                      name: 'input',
                      attrs: { disabled: !typeEnabled },
                    }"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="MODEL_ID"
                    width="120"
                    :title="$t('tb_type_id')"
                    :edit-render="{ name: 'input', attrs: { disabled: true } }"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="EQP_ID"
                    width="120"
                    :title="$t('frm_item_eqpId')"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="ALARM_LIMIT"
                    width="120"
                    :title="$t('tb_menu_alarmlimit')"
                    :edit-render="{ name: 'input' }"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="MAIL_TO"
                    width="100"
                    :edit-render="{ name: 'input' }"
                    :title="$t('tb_menu_addressee')"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="MAIL_CC"
                    width="100"
                    :title="$t('tb_menu_cc')"
                    :edit-render="{ name: 'input' }"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="PRIORITY"
                    width="120"
                    :title="$t('tb_menu_priority')"
                    :edit-render="{ name: 'input' }"
                  ></vxe-table-column>
                  <vxe-table-column
                    field="EDIT_TIME"
                    width="160"
                    :title="$t('tb_menu_edittime')"
                    :edit-render="{ name: '' }"
                  ></vxe-table-column>
                  <vxe-table-column
                    :title="$t('a_action')"
                    width="120"
                    show-overflow
                    fixed="right"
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
                        ></vxe-button>
                      </template>
                    </template>
                  </vxe-table-column>
                </vxe-table>
              </el-main>
              <el-footer>
                <vxe-pager
                  style="background: #fff"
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
                  @page-change="handlePageChange1"
                >
                </vxe-pager>
              </el-footer>
            </el-container>
          </el-row>
        </el-col>
      </el-row>
    </el-main>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import { reject } from "q";
export default {
  name: "alarmProps",
  components: {
    eqpType,
    eqpModel,
  },
  data() {
    //验证正整数
    const positiveIntegerValidate = (cellValue) => {
      if(!cellValue)return;
      if(!new RegExp(/^[1-9]\d*$/).test(cellValue))
      {
        return new Error(this.$t("positive_integer_error"));
      }
    };
    //验证邮箱
    const emailValidate = (cellValue) => {
      if(!cellValue)return;
      if(!new RegExp(/^([\w-_]+(?:\.[\w-_]+)*)@((?:[a-z0-9]+(?:-[a-zA-Z0-9]+)*)+\.[a-z]{2,6})$/i).test(cellValue))
      {
        return new Error(this.$t("email_error"));
      }
    };
    return {
      typeEnabled: true,
      loading: false,
      submitLoading: false,
      selectRow: null,
      eqpTypeList: [],
      eqpModelList: [],
      tableHeight: "100%",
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
        EQP_TYPE: this.GLOBAL.alarmProps_EQP_TYPE,
        MODEL_ID: this.GLOBAL.alarmProps_MODEL_ID,
      },
      validRules: {
        MODEL_ID: [
          { required: true, message: this.$t("tb_menu_typenumbernoempty") },
        ],
        ALARM_ID: [
          { required: true, message: this.$t("tb_menu_alarmnumberempty") },
        ],
        ALARM_LIMIT: [
          { 
            validator({cellValue}){
              return positiveIntegerValidate(cellValue);
            }
          }
        ],
        MAIL_TO: [
          { 
            validator({cellValue}){
              return emailValidate(cellValue);
            }
          }
        ],
        MAIL_CC: [
          { 
            validator({cellValue}){
              return emailValidate(cellValue);
            }
          }
        ],
        PRIORITY: [
          { 
            validator({cellValue}){
              return positiveIntegerValidate(cellValue);
            }
          }
        ],
      },
    };
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      const xGrid = this.$refs.xGrid;

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
      xGrid.connect(this.$refs.xToolbar2);
    });
    this.initComboEqpType();
  },
  methods: {
    initComboEqpType() {
      this.$api.eqpManagement.getAllEqpTypeInFact().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.value,
            value: item.value,
            label: item.label,
          };
        });
      });
    },
    initComboEqpModel(elem) {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      this.tableData = [];
      this.tablePage1.totalResult = 0;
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
      this.$api.eqpManagement.getAlarmAttrList(modelId).then((res) => {
        if (res.data && res.data.length > 0) {
          this.tableData = res.data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = res.data.length;
          this.$show.openSuccess(this.$t("alert_querySuccess"));
        } else if (res.data.length == 0) {
          this.tableData = [];
          this.tablePage1.totalResult = 0;
          this.$show.not_find_data();
        }
        this.loading = false;
      });
    },
    bindGrid() {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";

      let currentPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement.getAlarmSpec(eqpType, modelId, "").then((res) => {
        this.tableData2 = res.data.slice(pageStart, pageEnd);
        this.tablePage2.totalResult = res.data.length;
        this.loading = false;
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    handlePageChange2({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      this.bindGrid();
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }

      this.$refs.xTable.clearActived().then(() => {
        this.saveOrUpdateAlarm(row);
      });
    },
    async saveOrUpdateAlarm(row) {
      const res = await this.$api.eqpManagement.saveOrUpdateAlarmAttr(row);
      if (
        (res.data && res.data.includes("sucess")) ||
        (res.data && res.data.includes("success"))
      ) {
        this.$show.execSuccess();
      } else {
        this.$show.execfailed();
      }
    },
    btnEdit(row) {
      (this.typeEnabled = false), this.$refs.xTable.setActiveRow(row);
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
      });
      this.reload();
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          let modelId = row["MODEL_ID"] ?? "";
          let alarmId = row["ALARM_ID"] ?? "";
          if (!modelId || !alarmId) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteAlarmAttrInfo(modelId, alarmId)
            .then((res) => {
              if (res.data === "Delete sucess") {
                this.$refs.xTable.remove(row);
                this.reload();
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
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("tb_menu_cho_eqptype"),
          status: "warning",
        });
        return;
      }

      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
      // 获取关联表格数据
      this.bindGrid();
    },
    resetEvent() {
      this.searchForm.EQP_TYPE = "";
      this.searchForm.MODEL_ID = "";
      this.tableData = [];
      this.tableData2 = [];
    },
    insertEvent() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      const highlightRow = this.$refs.xGrid.getCurrentRecord();
      if (!highlightRow) {
        this.$XModal.message({
          message: this.$t("tb_menu_pc_leftfirst"),
          status: "warning",
        });
        return;
      }
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          ALARM_ID: highlightRow["ALARM_ID"],
          MODEL_ID: modelId,
          FAC_ID: "ALL",
          EQP_ID: highlightRow["EQP_ID"],
          // EDIT_TIME: this.$utils.toDateString(new Date(), 'yyyy-MM-dd')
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
    reload2() {
      // 清除所有状态
      this.$refs.xGrid.clearAll();
      return this.bindGrid();
    },
  },
};
</script>

<style lang="scss" scoped>
.vxe-form {
  background-color: transparent;
}
.bgTransparent {
  background: #fff;
  padding: 5px;
}
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
