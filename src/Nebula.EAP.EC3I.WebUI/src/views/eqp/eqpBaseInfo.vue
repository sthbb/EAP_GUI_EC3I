<template>
  <!-- 设备信息 -->
  <div>
    <vxe-toolbar
      ref="xToolbar"
      :refresh="{ query: reload }"
      custom
      class="bgTransparent"
    >
      <template v-slot:buttons>
        <vxe-form
          :data="searchForm"
          @submit="searchEvent"
          @reset="resetEvent"
          align="center"
          class="bgTransparent"
        >
          <vxe-form-item span="6" :title="$t('tb_eqp_type_kind')">
            <template v-slot>
              <vxe-select
                v-model="searchForm.EQP_TYPE"
                disabled
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="item in eqpTypeList"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item span="6" :title="$t('tb_addeqp_modelid')">
            <template v-slot>
              <vxe-select
                v-model="searchForm.MODEL_ID"
                disabled
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in eqpModelList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
                <!-- <vxe-option v-for="item in eqpModelList" :key="item.value" :value="item.value" :label="item.label"></vxe-option> -->
              </vxe-select>
            </template>
          </vxe-form-item>
          <!-- <vxe-form-item style="float:left;">d
        <template v-slot>
          <vxe-button type="submit" status="primary" icon="fa fa-search">{{
            $t("a_Query")
          }}</vxe-button>
          <vxe-button type="reset" status="info" icon="fa fa-repeat"
            >{{$t('btn_reset')}}</vxe-button
          >
        </template>
      </vxe-form-item> -->
        </vxe-form>
      </template>
      <template v-slot:tools>
        <vxe-button
          @click="insertEvent"
          icon="fa fa-plus"
          square
          style="margin-right: 10px"
          >{{ $t("a_add") }}</vxe-button
        >
      </template>
    </vxe-toolbar>
    <vxe-table
      border
      align="center"
      :highlight-hover-row="true"
      show-overflow
      auto-resize
      resizable
      keep-source
      ref="xTable"
      :height="tableHeight"
      :checkbox-config="{
        labelField: true,
        reserve: true,
        highlight: true,
        range: true,
      }"
      :edit-rules="validRules"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :data="tableData"
      @edit-actived="editActivedEvent"
    >
      <vxe-table-column
        type="seq"
        :title="$t('tb_menu_index')"
        width="60"
        align="center"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column
        field="EQP_TYPE"
        :title="$t('tb_eqp_type_kind')"
        :edit-render="{}"
      >
        <template #edit="{ row }">
          <vxe-input
            v-model="row.EQP_TYPE"
            :disabled="typeDisabled"
          ></vxe-input>
        </template>
      </vxe-table-column>
      <vxe-table-column
        field="MODEL_ID"
        :title="$t('tb_eqp_type_num')"
        :edit-render="{}"
      >
        <template #edit="{ row }">
          <vxe-input
            v-model="row.MODEL_ID"
            :disabled="modelDisabled"
          ></vxe-input>
        </template>
      </vxe-table-column>
      <vxe-table-column
        field="EQP_ID"
        :title="$t('tb_eqp_id')"
        :edit-render="{ name: 'input', enabled: typeEnabled }"
      >
        <template #edit="{ row }">
          <!-- <vxe-input
            v-model="row.EQP_ID"
            :disabled="eqpDisabled"
          ></vxe-input> -->
          <vxe-input v-model="row.EQP_ID"></vxe-input>
        </template>
      </vxe-table-column>
      <!-- <vxe-table-column field="EQP_OBJ_ID" :title="$t('tb_eqp_obj_id')" :edit-render="{name: 'input'}"></vxe-table-column> -->
      <!-- <vxe-table-column field="UPPER_EQP_ID" :title="$t('tb_upper_eqp_id')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="UPPER_EQP_OBJ_ID" :title="$t('tb_upper_eqp_obj_id')" :edit-render="{name: 'input'}"></vxe-table-column> -->
      <vxe-table-column
        field="FAC_ID"
        :title="$t('FactoryId')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <!-- <vxe-table-column field="AREA_ID" :title="$t('tb_area_id')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="EQP_DESC" :title="$t('tb_addeqp_eqpdesc')" :edit-render="{name: 'input'}"></vxe-table-column> -->
      <vxe-table-column
        field="EQP_STATE"
        :title="$t('tb_eqp_state')"
        :edit-render="{ name: 'select', options: eqpStateList }"
      ></vxe-table-column>
      <vxe-table-column
        field="CONTROL_STATE"
        :title="$t('tb_control_state')"
        :edit-render="{ name: 'select', options: controlStateList }"
      ></vxe-table-column>
      <!-- <vxe-table-column field="STATE_CODE" :title="$t('tb_state_code')" :edit-render="{name: 'input'}"></vxe-table-column> -->
      <vxe-table-column
        field="RECIPE_ID"
        align="left"
        :title="$t('tb_recipe_id')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <!-- <vxe-table-column field="MAT_ID" :title="$t('tb_mat_id')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="MAT_TYPE" :title="$t('tb_mat_type')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="MAINT_FLAG" :title="$t('tb_maint_flag')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="REPAIRE_FLAG" :title="$t('tb_repaire_flag')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="BUFFER_OUT" :title="$t('tb_buffer_out')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="BUFFER_OUT_TYPE" :title="$t('tb_buffer_out_type')" :edit-render="{name: 'input'}"></vxe-table-column> -->
      <vxe-table-column
        :title="$t('a_action')"
        width="120"
        show-overflow
        align="center"
        fixed="right"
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
            ></vxe-button
            ><vxe-button
              type="text"
              icon="fa fa-trash"
              status="danger"
              @click="btnDelete(scope.row)"
            ></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>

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
      @page-change="handlePageChange1"
    >
    </vxe-pager>
  </div>
</template>

<script>
export default {
  name: "eqpBaseInfo",
  props: ["eqpRowSelected"],
  data() {
    return {
      tableHeight: window.innerHeight - 260,
      loading: false,
      selectRow: null,
      tableData: [],
      eqpTypeList: [],
      eqpModelList: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      // eqpRowSelected:{
      //  MODEL_ID:'',
      //  MODEL_TYPE:''
      // },
      searchForm: {
        MODEL_ID: this.eqpRowSelected.MODEL_ID,
        EQP_TYPE: this.eqpRowSelected.MODEL_TYPE,
      },
      validRules: {
        EQP_ID: [{ required: true, message: this.$t("tb_menu_ne_eqpid") }],
      },
      typeDisabled: false,
      eqpDisabled: false,
      modelDisabled: false,
      typeEnabled: true,
      controlStateList: [
        { id: "LOCAL", value: "LOCAL", label: "LOCAL" },
        { id: "OFFLINE", value: "OFFLINE", label: "OFFLINE" },
        { id: "REMOTE", value: "REMOTE", label: "REMOTE" },
      ],
      eqpStateList: [
        { id: "IDLE", value: "IDLE", label: "IDLE" },
        { id: "RUN", value: "RUN", label: "RUN" },
        { id: "DOWN", value: "DOWN", label: "DOWN" },
      ],
    };
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 260;
    };
  },
  created() {
    this.getTable();
    this.initComboEqpType();
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      // 自定义表头列宽
      let cols = xTable.getColumns().forEach((item) => {
        let itemTemp = item;
        itemTemp["minWidth"] = this.$flexColumnWidth(itemTemp["title"]);
        return itemTemp;
      });
      xTable.refreshColumn(cols);

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
    });
  },
  watch: {
    "searchForm.EQP_TYPE": {
      handler(newVal, oldVal) {
        this.initComboEqpModel({ value: newVal, $event: MouseEvent });
      },
    },
    eqpRowSelected: {
      handler(newVal, oldVal) {
        // this.$set(this.searchForm, 'MODEL_ID', newVal['MODEL_ID'])
        // this.$set(this.searchForm, 'EQP_TYPE', newVal['MODEL_TYPE'])
        this.searchEvent();
      },
      immediate: true,
      deep: true,
    },
  },
  methods: {
    initComboEqpType() {
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpType().then((res) => {
          let newList = [];
          this.$utils.toArray(res.data).forEach((item) => {
            newList.push({
              id: item.ENUM_VAL,
              value: item.ENUM_VAL,
              label: item.ENUM_VAL,
            });
          });

          this.eqpTypeList = newList;

          if (newList && newList.length > 0) {
            return;
          }
          resolve(this.eqpTypeList);
        });
      });
    },
    initComboEqpModel(elem) {
      let eqpType = elem.value;
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
          let newList = [];
          this.$utils.toArray(res.data).forEach((item) => {
            newList.push({
              id: item.MODEL_ID,
              value: item.MODEL_ID,
              label: item.MODEL_ID,
            });
          });
          this.eqpModelList = newList;
          if (newList && newList.length > 0) {
            this.$set(this.searchForm, "MODEL_ID", newList[0]["value"]);
          } else {
            this.$set(this.searchForm, "MODEL_ID", "");
          }
          resolve;
        });
      });
    },
    getTable() {
      let eqpType = this.searchForm["EQP_TYPE"]
        ? this.searchForm["EQP_TYPE"]
        : "";
      let modelId = this.searchForm["MODEL_ID"]
        ? this.searchForm["MODEL_ID"]
        : "";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
          let newList = [];
          if (res.status == "200" && res.statusText == "OK") {
            this.$utils.toArray(res.data).forEach((item, index) => {
              if (pageStart <= index && index < pageEnd) {
                newList.push(item);
              }
            });
          }
          this.tableData = this.$utils.toArray(newList);
          this.tablePage1.totalResult = this.$utils.toArray(res.data).length;
          this.loading = false;
          resolve();
        });
      });
    },
    resetEvent() {
      this.$set(this.searchForm, "EQP_TYPE", "");
      this.$set(this.searchForm, "MODEL_ID", "");
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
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
          .saveOrUpdateEqpInfo(row)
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
      this.eqpDisabled = false;
      this.typeDisabled = false;
      this.modelDisabled = false;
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
          let eqpId = row["EQP_ID"] ? row["EQP_ID"] : "";
          if (!eqpId) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteEqpInfo(eqpId)
            .then((res) => {
              if (res.status == "200" && res.statusText == "OK") {
                this.$refs.xTable.remove(row);
                this.$show.execSuccess();
                this.reload();
              }
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
        this.getTable();
      });
    },
    searchEvent() {
      let eqpType = this.searchForm["EQP_TYPE"]
        ? this.searchForm["EQP_TYPE"]
        : "";
      if (!eqpType) {
        return;
      }

      const xTable = this.$refs.xTable;
      if (xTable) {
        // 清除所有状态
        xTable.clearAll();
      }

      // 获取新数据
      this.getTable();
    },
    insertEvent() {
      let modelId = this.eqpRowSelected ? this.eqpRowSelected.MODEL_ID : "";
      let eqpType = this.eqpRowSelected ? this.eqpRowSelected.MODEL_TYPE : "";

      this.eqpDisabled = false;
      this.typeDisabled = false;
      this.modelDisabled = false;
      this.typeEnabled = true;

      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          MODEL_ID: modelId,
          EQP_TYPE: eqpType,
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
    editActivedEvent({ row }) {
      this.modelDisabled = row.MODEL_ID == "" ? false : true;
      this.typeDisabled = row.EQP_TYPE == "" ? false : true;
      this.eqpDisabled = row.EQP_ID == "" ? false : true;
    },
  },
};
</script>

<style scoped>
.bgTransparent {
  display: flex;
  align-items: center;
}
</style>
