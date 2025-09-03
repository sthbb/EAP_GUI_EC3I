<template>
  <div>
    <!-- wafermapconvert失败查询界面 -->
    <el-row style="background: #fff">
      <el-col :span="12">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item title="wafer编号" field="WAFER_ID">
            <template v-slot>
              <vxe-select v-model="searchForm.WAFER_ID" placeholder="wafer编号">
                <vxe-option v-for="(item, index) in waferIdList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="失败路径" field="FAILED_PATH">
            <template v-slot>
              <vxe-select v-model="searchForm.FAILED_PATH" placeholder="失败路径">
                <vxe-option v-for="(item, index) in failedPathList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="失败总数" field="FAILED_COUNT">
            <template v-slot>
              <vxe-select v-model="searchForm.FAILED_COUNT" placeholder="失败总数">
                <vxe-option v-for="(item, index) in failedCountList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="12">
        <vxe-toolbar ref="xToolbar" style="padding-right: 10px">
          <template v-slot:tools>
            <vxe-button type="submit" icon="fa fa-search" @click="getTable">{{ $t("a_Query") }}</vxe-button >
            <vxe-button icon="fa fa-repeat" @click="resetEvent">{{ $t("btn_reset") }}</vxe-button>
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
      ref="xTable"
      align="center"
      keep-source: false
      :data="tableData">
      <vxe-table-column field="WAFER_ID" title="wafer编号" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="CUST_ID" title="客户编号" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="MAPFILE_ID" title="MAP文件编号" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAILED_PATH" title="失败路径" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAILED_TIME" title="失败时间" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAILED_REG_ID" title="失败规则编号" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAILED_REG_DETAIL" title="失败规则细节" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAILED_COUNT" title="失败总数" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="FAILED_LEVEL" title="失败层级" :edit-render="{ name: 'input' }"></vxe-table-column>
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
    name: "demoWaferMapConvertFailed",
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
        searchForm: {
          WAFER_ID: "",
          FAILED_PATH: "",
          FAILED_COUNT: "",
        },
        waferIdList: [],
        failedPathList: [],
        failedCountList: [],
      };
    },
    created() {
      this.$nextTick(() => {
        // 将表格和工具栏进行关联
        const xTable = this.$refs.xTable
        xTable.connect(this.$refs.xToolbar)
      }) 
      this.initComboWaferId();
    },
    watch: {
      "searchForm.WAFER_ID": {
        handler(newVal, oldVal) {
          if (newVal)
            this.initComboFailedPath({ value: newVal, $event: MouseEvent });
        },
      },
      "searchForm.FAILED_PATH": {
        handler(newVal, oldVal) {
          if (newVal)
            this.initPathWithRelated({ value: newVal, $event: MouseEvent });
        },
      },
    },
    methods: {
      initComboWaferId() {
        return new Promise((resolve) => {
          this.$api.demo.getAllFailedWaferId().then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
              newList.push({
                id: item.ENUM_VAL,
                value: item.ENUM_VAL,
                label: item.ENUM_VAL,
              });
            });
            this.waferIdList = newList;
            resolve(this.waferIdList);
          });
        });
      },
      initComboFailedPath(elem) {
        let waferId = elem.value;
        return new Promise((resolve) => {
          this.$api.demo.getAllFailedPath(waferId).then((res) => {
            console.log("11111" + this.waferId);
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
              newList.push({
                id: item.FAILED_PATH,
                value: item.FAILED_PATH,
                label: item.FAILED_PATH,
              });
            });
            this.failedPathList = newList;
            if (newList && newList.length > 0) {
              this.$set(this.searchForm, "FAILED_PATH", newList[0]["value"]);
            } else {
              this.$set(this.searchForm, "FAILED_PATH", "");
            }
            resolve(this.failedPathList);
          });
        });
      },
      initComboFailedCount(failedPath) {
        let waferId = this.$refs.searchForm.data.WAFER_ID ? this.$refs.searchForm.data.WAFER_ID : "";
        return new Promise((resolve) => {
          this.$api.demo.getAllFailedCount(waferId, failedPath).then((res) => {
            let newList = [];
            if (res.status == "200" && res.statusText == "OK") {
              this.$utils.toArray(res.data).forEach((item, index) => {
                newList.push({
                  id: item.FAILED_COUNT,
                  value: item.FAILED_COUNT,
                  label: item.FAILED_COUNT,
                });
              });
            }
            this.failedCountList = this.$utils.toArray(newList);
            if (newList && newList.length > 0) {
              this.$set(this.searchForm, "FAILED_COUNT", newList[0]["value"]);
            } else {
              this.$set(this.searchForm, "FAILED_COUNT", "");
            }
            resolve(this.failedCountList);
          });
        });
      },
      initPathWithRelated(elem) {
        let failedPath = elem.value;
        this.initComboFailedCount(failedPath);
      },
      resetEvent() {
        this.$set(this.searchForm, "WAFER_ID", '')
        this.$set(this.searchForm, "FAILED_PATH", '')
        this.$set(this.searchForm, "FAILED_COUNT", '')
        this.loading = false;
        this.tableData = [];
        this.tableHeight = window.innerHeight - 221;
        this.tablePage = {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        };
        this.getTable();
      },
      getTable() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        let waferId = this.searchForm.WAFER_ID??"";
        let failedPath = this.searchForm.FAILED_PATH??"";
        let failedCount = this.searchForm.FAILED_COUNT??"";
        let currentPage = this.tablePage.currentPage;
        let pageSize = this.tablePage.pageSize;
        this.loading = true;
        this.$api.demo.getWmcFailedQuery(
          waferId,
          failedPath,
          failedCount,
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
      reload() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        return this.getData();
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