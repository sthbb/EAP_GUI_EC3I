<template>
  <!-- 规则维护界面&履历 -->
  <div>
    <el-row style="background: #fff">
      <el-col :span="12">
        <vxe-form ref="formData" :data="formData">
          <vxe-form-item title="客户编号" field="CUST_ID">
            <template v-slot>
              <vxe-select v-model="searchForm.CUST_ID" placeholder="客户编号">
                <vxe-option v-for="(item, index) in custIdList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="12">
        <vxe-toolbar ref="xToolbar" style="padding-right: 10px">
          <template v-slot:tools>
            <vxe-button type="submit" icon="fa fa-search" @click="getTable ">{{ $t("a_Query") }}</vxe-button >
            <vxe-button icon="fa fa-plus" @click="insertEvent">{{ $t("btn_insert") }}</vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    <vxe-table
      :height="tableHeight"    
      highlight-hover-row
      highlight-current-row
      border
      :edit-config="{
      trigger: 'manual',
      mode: 'row',
      showStatus: true,
      autoClear: false,
      }"
      :edit-rules="validRules"
      ref="xTable"
      align="center"
      keep-source: false
      :data="tableData">
      <vxe-table-column field="REGULATION_ID" :title="$t('reg_id')" ></vxe-table-column> 
      <vxe-table-column field="COMBINATION_TYPE" :title="$t('combination_type')" :edit-render="{ name: 'select', options: combinationTypeList }"></vxe-table-column>
      <vxe-table-column field="ROOT_PATH" :title="$t('root_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="CUST_ID" :title="$t('cust_id')" :edit-render="{ name: 'input', attrs: { disabled: editFlag } }"></vxe-table-column>
      <vxe-table-column field="FAILED_PATH" :title="$t('failed_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="SUCCESS_PATH" :title="$t('success_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAULT_TOLERANCE_LIMIT" :title="$t('fault_tolerance_limit')" :edit-render="{ name: 'select', options: faultToleranceList }"></vxe-table-column>
      <vxe-table-column field="BIN_CODE_LENGTH" :title="$t('bin_code_length')" :edit-render="{ name: 'select', options: binCodeLengthList }"></vxe-table-column>
      <vxe-table-column field="FILE_EXTENSION" :title="$t('file_extension')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="VERSION" :title="$t('version')" :edit-render="{ name: 'input', attrs: { disabled: editFlag } }"></vxe-table-column>
      <vxe-table-column field="UPDATE_USER" title="更新用户" ></vxe-table-column>
      <vxe-table-column field="UPDATE_TIME" :title="$t('update_time')" ></vxe-table-column>
      <vxe-table-column field="CREATE_USER" :title="$t('create_user')" ></vxe-table-column>
      <vxe-table-column field="CREATE_TIME" :title="$t('create_time')" ></vxe-table-column>

      <vxe-table-column :title="$t('a_action')" width="180">
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(row)"></vxe-button>
            <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="cancelRowEvent(row)"></vxe-button>
          </template>
          <template v-else>
            <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="editEvent(row)"></vxe-button>
            <vxe-button type="text" icon="fa fa-trash" status="danger" :title="$t('btn_del')" @click="delData(row)"></vxe-button>
            <vxe-button type="text" icon="fa fa-align-justify" title="Bin" @click="showEdit=true"></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>
    <!-- 底层页码 -->
    <vxe-pager
      background
      size="medium"
      :loading="loading"
      :current-page="tablePage.currentPage"
      :page-size="tablePage.pageSize"
      :total="tablePage.totalResult"
      :page-sizes="[5, 10, 20, 50, 100]"
      :layouts="[
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'FullJump',
        'Sizes',
        'Total',
      ]"
      @page-change="handlePageChange">
    </vxe-pager>

    <vxe-modal v-model="showEdit" title="BinCode转换配置" width="800" min-width="600" min-height="1000" :loading="loading" destroy-on-close>
      <template #default>
				<bincodetransfer ref="demoBinCode"></bincodetransfer>
			</template>
    </vxe-modal>

  </div>
</template>
<script>
  import el from 'element-ui';
  import bincodetransfer from "@/views/demo/demoBinCodeTransferCon";
  export default {
    components:{
      'bincodetransfer': bincodetransfer
    },
    data() {
      return {
        loading: false,
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        },
        tableHeight: window.innerHeight - 221,
        formData: {
          codeOrName: "",
        },
        searchForm: {
        },
        custIdList: [],
        combinationTypeList: [
          { label: 'SINGLE', value: 'SINGLE' },
          { label: 'DUAL', value: 'DUAL' },
        ],
        faultToleranceList: [
          { label: 1, value: 1 },
          { label: 2, value: 2 },
          { label: 3, value: 3 },
        ],
        binCodeLengthList: [
          { label: 1, value: 1 },
          { label: 2, value: 2 },
        ],
        editFlag: true, //用于判断是新增还是修改操作 新增：false  修改：true
        validRules: {
          COMBINATION_TYPE: [{ required: true }],
          ROOT_PATH: [{ required: true }],
          CUST_ID: [{ required: true }],
          FAILED_PATH: [{ required: true }],
          SUCCESS_PATH: [{ required: true }],
          FAULT_TOLERANCE_LIMIT: [{ required: true }],
          VERSION: [{ required: true }],
          CREATE_TIME: [{ required: true }],
          CREATE_USER: [{ required: true }],
        },
        showEdit: false,
      };
    },
    created() {
      this.$nextTick(() => {
        // 将表格和工具栏进行关联
        const xTable = this.$refs.xTable
        xTable.connect(this.$refs.xToolbar)
      }) 
      this.initDemoCustIdList();
    },
    methods: {
      initDemoCustIdList() {
        return new Promise((resolve) => {
          this.$api.demo.getAllDemoCustIdList().then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
              newList.push({
                id: item.ENUM_VAL,
                value: item.ENUM_VAL,
                label: item.ENUM_VAL,
              });
            });
            this.custIdList = newList;
            resolve(this.custIdList);
          });
        });
      },
      getTable() {
        let custId = this.searchForm.CUST_ID??"";
        console.log("custId:" + custId);
        let currentPage = this.tablePage.currentPage;
        let pageSize = this.tablePage.pageSize;
        this.loading = true;
        this.$api.demo.getDemoRuleProtViewHistQuery(
          custId,
          currentPage,
          pageSize
        ).then((res) => {
          console.log(res.data);
          this.tableData = this.$utils.toArray(res.data);
          this.tablePage.totalResult = res.data[0]["TOTAL"];
          this.loading = false;
          if (res.data.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (res.data.length == 0) {
            this.$show.not_find_data();
          }
        });
      },
      editEvent(row) {
        this.editFlag = true;
        this.$refs.xTable.setActiveRow(row);
      },
      insertEvent() {
        this.editFlag = false;
        const xTable = this.$refs.xTable;
        let custId = this.searchForm.CUST_ID??"";
        if (!custId) {
          this.$XModal.message({ message: this.$t('tb_menu_cn_custid'), status: "warning",});
          return;
        }
        xTable.createRow({
          REG_NAME: "",
          ID: "",
          VERSION: "",
          REGULATION_ID: "",
          COMBINATION_TYPE: "",
          ROOT_PATH: "",
          CUST_ID: this.searchForm.CUST_ID,
          FAILED_PATH: "FAILED",
          SUCCESS_PATH: "SUCCESS",
          BAK_PATH: "BAK",
          FAULT_TOLERANCE_LIMIT: "",
          IS_ENABLE: "Y",
          CREATE_TIME: "",
          CREATE_USER: "",
          UPDATE_TIME: "",
          UPDATE_USER: "",
          BIN_CODE_TRANSFER: "[]"
        }).then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
      },
      async btnSave(row) {
        this.$refs.xTable.clearActived().then(() => {
          this.$api.demo.saveOrUpdateDemoRulePVH(row).then(() => {
            this.reload();
            this.getTable();
            this.$show.saveSuccess();
          }).catch((e) => {
            this.$show.savefailed();
            console.error(this.$t("a_save_failed"), e);
          });
        });
      },
      cancelRowEvent(row) {
        const xTable = this.$refs.xTable;
        xTable.clearActived().then(() => {
          if (Number(row.VERSION) == 0) {
            this.tableData.shift();
          }
          // 还原行数据
          xTable.revertData(row);
        });
      },
      delData(row) {
        if (row.CUST_ID == 0) {
          this.cancelRowEvent(row);
          return;
        }
        this.$confirm(
          this.$t("confirm_del") + ":" + row.CUST_ID + "?",
          this.$t("notice"),
          {
            confirmButtonText: this.$t("confirm"),
            cancelButtonText: this.$t("a_cancel"),
            type: "warning",
          }
        ).then(() => {
          this.$refs.xTable.clearActived().then(() => {
            this.$api.demo.delDemoRuleProtViewHistData(row).then(() => {
              this.reload();
              el.Notification.success({
                title: this.$t("notice"),
                message: this.$t("a_exec_success"),
                position: "bottom-right",
              });
            }).catch((e) => {
              el.Notification.error({
                title: this.$t("a_error"),
                message: this.$t("a_exec_failed"),
                position: "bottom-right",
              });
              console.error(this.$t("a_save_failed"), e);
            });
          });
        }).catch((err) => {
           console.log(err);
        });
      }, 
      reload() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        return this.getTable();
      },
      handlePageChange({ currentPage, pageSize }) {
        this.tablePage.currentPage = currentPage;
        this.tablePage.pageSize = pageSize;
        this.getTable();
      },
    }
  }
</script>
<style scoped></style>