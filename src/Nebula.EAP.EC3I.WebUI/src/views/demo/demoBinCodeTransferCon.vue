<template>
  <div>
    <el-row style="background: #fff">
      <vxe-form ref="formData" :data="formData">
        <vxe-form-item title="客户编号" field="CUST_ID">
          <template v-slot>
            <vxe-select v-model="searchForm.CUST_ID" placeholder="客户编号">
              <vxe-option v-for="(item, index) in custIdList" :key="index" :value="item.value" :label="item.label"></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="规则编号" field="REGULATION_ID">
          <template v-slot>
            <vxe-select v-model="searchForm.REGULATION_ID" placeholder="规则编号">
              <vxe-option v-for="(item, index) in regIdList" :key="index" :value="item.value" :label="item.label"></vxe-option>
            </vxe-select>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-row>
    <el-row style="background: #fff">
    <vxe-toolbar ref="xToolbar">
      <template v-slot:tools>
        <vxe-button icon="fa fa-plus" @click="insertEvent">{{ $t("btn_insert") }}</vxe-button>
        <vxe-button icon="fa fa-repeat" @click="resetEvent">{{ $t("btn_reset") }}</vxe-button>
      </template>
    </vxe-toolbar>
  </el-row>
    <vxe-table
      highlight-hover-row
      highlight-current-row
      border
      :edit-config="{
      trigger: 'manual',
      mode: 'row',
      showStatus: true,
      autoClear: false,
      }"
      ref="xTable"
      align="center"
      keep-source: false
      :data="tableData">
      <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
      <vxe-table-column field="BIN_CODE_ITEM1" title="BIN Code" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="BIN_CODE_ITEM2" title="BIN Code" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column :title="$t('a_action')" width="180">
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(row)"></vxe-button>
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
  </div>
</template>
<script>
  export default {
    name: "demoBinCodeTransferCon",
    data() {
      return {
        custIdList: [],
        regNameList: [],
        regIdList: [],
        loading: false,
        binCodeList: [],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        },
        formData: {
          codeOrName: "",
        },
        searchForm: {
          CUST_ID: "",
          REGULATION_ID: "",
          BIN_CODE_ITEM1: "",
          BIN_CODE_ITEM2: "",
        },
      };
    },
    created() {
      this.$nextTick(() => {
        const xTable = this.$refs.xTable;
        // 将表格和工具栏进行关联
        xTable.connect(this.$refs.xToolbar);
      });
      this.initDemoCustIdList();
      //this.getTable();
    },
    watch: {
      "searchForm.CUST_ID": {
        handler(newVal, oldVal) {
          if (newVal)
            this.initRegIdWithRelated({ value: newVal, $event: MouseEvent });
        },
      },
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
      initDemoRegIdList(custId) {
        console.log("11111" + this.custId);
        return new Promise((resolve) => {
          this.$api.demo.getDemoRegIdList(custId).then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
              newList.push({
                id: item.REGULATION_ID,
                value: item.REGULATION_ID,
                label: item.REGULATION_ID,
              });
            });
            this.regIdList = newList;
            if (newList && newList.length > 0) {
              this.$set(this.searchForm, "REGULATION_ID", newList[0]["value"]);
            } else {
              this.$set(this.searchForm, "REGULATION_ID", "");
            }
            resolve(this.regIdList);
          });
        });
      },
      initRegIdWithRelated(elem) {
        let custId = elem.value;
        console.log(custId);
        this.initDemoRegIdList(custId);
      },
      insertEvent() {
        this.editFlag = false;
        const xTable = this.$refs.xTable;
        let custId = this.searchForm.CUST_ID??"";
        let regId = this.searchForm.REGULATION_ID??"";
        if (!custId) {
          this.$XModal.message({ message: this.$t('tb_menu_cn_custid'), status: "warning",});
          return;
        }
        if (!regId) {
          this.$XModal.message({ message: this.$t('tb_menu_cn_regid'), status: "warning",});
          return;
        }
        xTable.createRow({
          CUST_ID: this.searchForm.CUST_ID,
          REGULATION_ID: this.searchForm.REGULATION_ID,
          BIN_CODE_ITEM1: "",
          BIN_CODE_ITEM2: "",
        }).then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
      },
      async btnSave(row) {
      
        this.$refs.xTable.clearActived().then(() => {
          
          this.$api.demo.updateDemoWMCBinCodeConInfo(row).then(() => {
            this.reload();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t("a_save_failed"), e);
          });
        });
      },
      resetEvent() {
        this.loading = false;
        this.tableData = [];
        this.tablePage = {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        };
        this.formData = {
          codeOrName: "",
        };
      },
      handlePageChange({ currentPage, pageSize }) {
        this.tablePage.currentPage = currentPage;
        this.tablePage.pageSize = pageSize;
        this.getData();
      },
      reload() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
      },
    }
  }
   
</script>
<style scoped></style>