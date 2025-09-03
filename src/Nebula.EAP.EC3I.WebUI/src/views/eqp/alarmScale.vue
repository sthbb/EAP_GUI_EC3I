<template>
  <el-container class="content">
    <!-- 警报规格管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form
            ref="searchForm"
            :data="searchForm"
            @submit="searchEvent"
            @reset="resetEvent"
            class="bgTransparent"
            style="background:#fff;padding: 0 5px"
          >
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
              <template v-slot>
                <eqp-type v-model="searchForm.EQP_TYPE" 
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                  @change="initComboEqpModel"
                  ></eqp-type>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
              <template v-slot>
                <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID" 
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 100px"
                  clearable
                  @change="modelIdChange"
                  ></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
              <template v-slot>
                <vxe-select
                  clearable
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                  style="width: 120px"
                >
                  <vxe-option
                    v-for="(item, index) in eqpList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_alarm_id')" field="ALARM_ID">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ALARM_ID"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_menu_Alarmlevel')" field="ALARM_LEVEL">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ALARM_LEVEL"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar
            ref="xToolbar"
            style="position: absolute;bottom: 0;right: 10px;"
          >
            <template #tools>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
              <vxe-button @click="resetEvent" icon="fa fa-repeat" square
                >{{$t('a_Reset')}}</vxe-button
              >
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main style="height: 100%">
      <el-row style="height: 100%">
        <el-col :span="12" style="height: 100%">
          <el-container style="height: 100%">
            <el-header height="auto">
              <vxe-toolbar
                ref="toolbar"
                :refresh="{ query: reloadAlarmSpec }"
                custom
                style="padding: 5px;background: #fff"
              >
                <template #buttons>
                  <label>{{$t('tb_menu_Alarmdetails')}}</label>
                  <label style="font-size:0.7em;padding-left:30px;color:red;">
                    {{$t('tb_menu_Alarmdetailsbyeqpid')}}
                  </label>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main style="height: 100%">
              <vxe-table
                class="def-vxe-table-left"
                border
                resizable
                :highlight-hover-row="true"
                align="center"
                keep-source
                ref="xGrid"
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
                  fixed="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_ID"
                  :title="$t('tb_alarm_id')"
                  width="100px"
                ></vxe-table-column>
                <vxe-table-column
                  field="EQP_ID"
                  :title="$t('frm_item_eqpId')"
                  width="100px"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_LEVEL"
                  :title="$t('tb_alarm_level')"
                  width="100px"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_TEXT"
                  :title="$t('tb_alarm_text')"
                  width="400px"
                  align="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_STATE"
                  :title="$t('tb_menu_Alarmstatus')"
                  width="100px"
                ></vxe-table-column>
                <vxe-table-column
                  field="EVENT_TIME"
                  :title="$t('tb_event_time')"
                  width="150px"
                ></vxe-table-column>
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
        </el-col>

        <el-col :span="12" style="height: 100%">
          <el-container style="height: 100%">
            <el-header height="auto">
              <vxe-toolbar
                ref="xToolbar"
                :refresh="{ query: reloadAlarmSpecDefine }"
                custom
                style="padding: 5px;background: #fff"
              >
                <template #buttons>
                  <label>
                    {{$t('tb_menu_Alarmspecification')}}
                  </label>
                  <label style="font-size:0.7em;padding-left:30px;color:red;"
                    >{{$t('tb_menu_tb_menu_Alarmspecificationbyeqpid')}}</label
                  >
                </template>
                <template #tools>
                  <!-- <vxe-button @click="searchEvent" icon="fa fa-search" square>{{$t('a_Query')}}</vxe-button>
            <vxe-button @click="resetEvent" icon="fa fa-repeat" square:title="$t('tb_alarm_id')"/vxe-button> -->
                  <vxe-button
                    @click="insertEvent"
                    icon="fa fa-plus"
                    :disabled="ShowButton"
                    style="margin-right: 13px;padding-left:9px;"
                  >{{$t('btn_add')}}</vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main style="height: 100%">
              <vxe-table
                class="def-vxe-table2"
                border
                resizable
                :highlight-hover-row="true"
                keep-source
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
                :data="tableData2"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                  fixed="left"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_ID"
                  :title="$t('tb_alarm_id')"
                  width="120px"
                  :edit-render="{
                    name: 'input',
                    attrs: { disabled: !typeEnabled },
                  }"
                ></vxe-table-column>
                <vxe-table-column
                  field="MODEL_ID"
                  :title="$t('tb_type_id')"
                  width="100px"
                ></vxe-table-column>
                <vxe-table-column
                  field="EQP_ID"
                  :title="$t('frm_item_eqpId')"
                  width="100px"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_LEVEL"
                  :title="$t('tb_alarm_level')"
                  width="100px"
                  :edit-render="{ }"
                >
                  <template #edit="{ row }">
                    <vxe-select v-model="row.ALARM_LEVEL" clearable transfer >
                      <vxe-option  value="C" label="C" ></vxe-option>
                      <vxe-option  value="N" label="N" ></vxe-option>
                    </vxe-select>
                  </template>
                </vxe-table-column>
                <vxe-table-column
                  field="ALARM_TEXT"
                  :title="$t('tb_alarm_text')"
                  align="left"
                  width="400px"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="ALARM_CLEAR_CODE"
                  :title="$t('tb_menu_Alarmclearcode')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="EDIT_TIME"
                  :title="$t('tb_menu_edittime')"
                  width="300px"
                ></vxe-table-column>
                <vxe-table-column
                  field="EDIT_USER"
                  :title="$t('tb_menu_Edituser')"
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
                        icon="fa fa-trash"
                        status="danger"
                        @click="btnDelete(scope.row, '')"
                      ></vxe-button>
                    </template>
                  </template>
                </vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer>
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
      </el-row>
    </el-main>
  </el-container>
</template>

<script>
import eqpType from '@/component/select/eqpType/index';
import eqpModel from '@/component/select/eqpModel/index';
export default {
  name: "alarmScale",
  components:{
    eqpType,
    eqpModel,
  },
  data() {
    var validatePass = (rule, value, callback) => {
      if (value === "") {
        callback(new Error(this.$t('tb_menu_pe_alarmscale')));
      } else {
        console.log(value);
        callback();
      }
    };
    return {
      typeEnabled: true,
      ShowButton: false,
      tableHeight: "100%",
      loading: false,
      submitLoading: false,
      selectRow: null,
      eqpList: [],
      eqpTypeList: [],
      eqpModelList: [],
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
        MODEL_ID: undefined,
        EQP_TYPE: undefined,
        EQP_ID: "",
        ALARM_ID: "",
        ALARM_LEVEL: "",
      },
      validRules: {
        MODEL_ID: [{ required: true, message: this.$t('tb_menu_typenumbernoempty') }],
        PARA_ID: [{ required: true, message: this.$t('tb_menu_ne_paraid') }],
        ALARM_ID: [{ required: true, message: this.$t('tb_menu_alarmnumberempty') }],

      },
    };
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      const xGrid = this.$refs.xGrid;
      // 自定义表头列宽
      let cols = xTable.getColumns().map((item) => {
        let itemTemp = item;
        itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
        return itemTemp;
      });
      let xCols = xGrid.getColumns().map((item) => {
        let itemTemp = item;
        itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
        return itemTemp;
      });
      xTable.refreshColumn(cols);
      xGrid.refreshColumn(xCols);

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
      xGrid.connect(this.$refs.toolbar)
    });
  },
  methods: {
    initComboEqpModel(elem) {
      this.searchForm.MODEL_ID=undefined;
      this.searchForm.EQP_ID=undefined;
      if(this.searchForm.EQP_TYPE){
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      }
      else{
        this.$refs.eqpModel.eqpModelList=[];
      }
      this.eqpList=[];
    },
    initComboEqpId(modelId) {
      let eqpType = this.searchForm.EQP_TYPE;
        this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
          this.eqpList = res.data.map(m=>{
            return {
                id: m.EQP_ID,
                value: m.EQP_ID,
                label: m.EQP_ID,
            }
          });
        });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE;
      let modelId = this.searchForm.MODEL_ID;
      let eqpId = this.searchForm.EQP_ID;
      let alarmId = this.searchForm.ALARM_ID
      let alarmLevel = this.searchForm.ALARM_LEVEL;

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
      let dataPost = {
          EQP_TYPE: eqpType,
          MODEL_ID: modelId,
          EQP_ID: eqpId,
          ALARM_ID: alarmId,
          ALARM_LEVEL: alarmLevel,
          CURR_PAGE:currentPage,
          PAGE_SIZE:pageSize,
      };
      this.$api.eqpManagement
        .getAlarmSpecDefine(dataPost)
        .then((res) => {
          let data = res.data;
          let dataLength = data.length;
          if (data && dataLength > 0) {
            this.$show.openSuccess(`报警明细：${this.$t("alert_querySuccess")}`)
          } else if (dataLength == 0) {
            this.$show.openWarning(`报警明细：${this.$t('Not_Find_Data')}`)
          }
          this.tableData = data;
          this.tablePage1.totalResult = data.length;
          this.loading = false;
        });
    },
    bindGrid(modelId) {
      let currentPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
        this.$api.eqpManagement.getAlarmSpec("", modelId, "").then((res) => {
          let data = res.data
          let dataLength = data.length
          if (data && dataLength > 0) {
            this.$show.openSuccess(`报警规格：${this.$t("alert_querySuccess")}`)
          } else if (dataLength == 0) {
            this.$show.openWarning(`报警规格：${this.$t('Not_Find_Data')}`)
          }
          this.tableData2 = data.slice(pageStart,pageEnd)
          this.tablePage2.totalResult = dataLength
          this.loading = false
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
      this.bindGrid(this.searchForm.MODEL_ID);
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);

      if (errMap) {
        return;
      }
      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement
          .saveOrUpdateAlarmSpec(row)
          .then(() => {
            this.ShowButton = false;
            this.reloadAlarmSpecDefine();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t('a_save_failed'), e);
          });
      });
    },
    btnEdit(row) {
      this.ShowButton = false;
      this.typeEnabled = false;
      const $table = this.$refs.xTable;
      $table.setActiveRow(row);
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        this.tableData2.shift(row);
        this.ShowButton = false;
        this.reloadAlarmSpecDefine();
      });
    },
    btnDelete(row, flag) {
      this.$XModal.confirm(this.$t('tb_menu_enterdel')).then((type) => {
        if (type === "confirm") {
            if (type === "confirm") {
              if (flag === "LEFT") {
                this.$api.eqpManagement
                  .deleteAlarmInfo(row)
                  .then((res) => {
                      if (res.data === "Delete sucess") {
                        this.reloadAlarmSpec();
                        this.$show.saveSuccess();
                      } else {
                        this.$show.execfailed(res.data);
                      }
                  })
                  .catch((e) => {
                    this.$show.execfailed();
                    console.error(this.$t('tb_menu_deletefaild'), e);
                  });
              } else {
                let modelId = row["MODEL_ID"] ??"";
                let alarmId = row["ALARM_ID"] ??"";
                let eqpId = row["EQP_ID"] ??"";
                this.$api.eqpManagement
                  .deleteAlarmSpec(modelId, alarmId, eqpId)
                  .then((res) => {
                      this.$refs.xTable.remove(row);
                      this.$show.execSuccess();
                      this.reloadAlarmSpecDefine();
                  })
                  .catch((e) => {
                    this.$show.execfailed();
                    console.error(this.$t('tb_menu_deletefaild'), e);
                  });
              }
            }
        }
      });
    },
    searchEvent() {
      //默认不禁用添加按钮，这边不设置会出现插入后禁用，再点查询一直禁用
      this.ShowButton=false;
      let eqpType = this.searchForm.EQP_TYPE;
      let modelId = this.searchForm.MODEL_ID;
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

      // 清除所有状态
      this.$refs.xGrid.clearAll();
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
      // 获取关联表格数据
      this.bindGrid(modelId);
    },
    resetEvent() {
      this.searchForm.EQP_TYPE=undefined;
      this.searchForm.MODEL_ID=undefined;
      this.$refs.eqpModel.eqpModelList=[];
      this.searchForm.EQP_ID=undefined;
      this.eqpList=[];
    },
    insertEvent() {
      this.ShowButton = true;
      this.typeEnabled = true;
      let eqpid = "ALL";

      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          MODEL_ID: this.searchForm.MODEL_ID,
          EQP_ID: eqpid,
          PARA_MODE: "Exact",
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData2.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    reloadAlarmSpec() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    reloadAlarmSpecDefine() {
      // 清除所有状态
      this.$refs.xGrid.clearAll();
      return this.bindGrid(this.searchForm.MODEL_ID);
    },
    //设备型号改变事件
    modelIdChange(){
      if(this.searchForm.MODEL_ID){
        this.initComboEqpId(this.searchForm.MODEL_ID);
      }
      else
      {
        this.eqpList=[];
      }
      this.searchForm.EQP_ID=undefined;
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
