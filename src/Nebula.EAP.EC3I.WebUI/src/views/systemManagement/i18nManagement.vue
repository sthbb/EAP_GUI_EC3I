<template>
  <div>
    <el-row style="background: #fff">
      <el-col :span="18">
        <vxe-form
          ref="SearchForm"
          :data="formData"
          @submit="getData"
          @reset="resetEvent"
          title-align="right"
        >
          <vxe-form-item :title="$t('keyword')">
            <template v-slot>
              <vxe-input
                ref="codeOrName"
                v-model="formData.codeOrName"
                @keyup.enter.native="getData"
                placeholder="请输入关键字"
              ></vxe-input>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="6">
        <vxe-toolbar :refresh="{ query: reload }" style="padding-right: 10px">
          <template v-slot:tools>
            <vxe-button icon="fa fa-search" @click="getData">{{
              $t("a_Query")
            }}</vxe-button>
            <vxe-button icon="fa fa-repeat" @click="resetEvent">{{
              $t("btn_reset")
            }}</vxe-button>
            <vxe-button
              @click="insertEvent"
              icon="fa fa-plus"
              style="margin-right: 10px"
              >{{ $t("btn_insert") }}</vxe-button
            >
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>

    <vxe-table
      id="i18nManagementTable"
      :height="tableHeight"
      highlight-hover-row
      highlight-current-row
      border
      resizable
      keep-source
      ref="xTable"
      :custom-config="{ storage: true }"
      :export-config="tableExport"
      :toolbar="{ refresh: true, export: true, zoom: true }"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :data="dtData"
    >
      <vxe-table-column
        type="seq"
        :title="$t('tb_menu_index')"
        width="60"
      ></vxe-table-column>
      <vxe-table-column
        field="KEY"
        :title="$t('i18n_key')"
        :edit-render="{ name: 'input' }"
        :filters="[{ data: null }]"
        :filter-render="{ name: 'f_input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="CN"
        :title="$t('i18n_cn')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="EN"
        :title="$t('i18n_en')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="KO"
        :title="$t('i18n_ko')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <!--<vxe-table-column field="TW" title="繁体" :edit-render="{name: 'input' }"></vxe-table-column>
            <vxe-table-column field="JP" title="日语" :edit-render="{name: 'input' }"></vxe-table-column>-->
      <vxe-table-column
        :title="$t('a_action')"
        width="120"
        align="center"
        fixed="right"
      >
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button
              status="success"
              size="mini"
              icon="fa fa-check"
              @click="save(row)"
            ></vxe-button>
            <vxe-button
              status="danger"
              size="mini"
              icon="fa fa-remove"
              @click="cancelRowEvent(row)"
            ></vxe-button>
          </template>
          <template v-else>
            <vxe-button
              type="text"
              icon="fa fa-pencil"
              :title="$t('btn_edit')"
              @click="$refs.xTable.setActiveRow(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              status="danger"
              icon="fa fa-trash"
              :title="$t('btn_del')"
              @click="del(row)"
            ></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>

    <vxe-pager
      background
      size="medium"
      :loading="loading"
      :current-page="tablePage.currentPage"
      :page-size="tablePage.pageSize"
      :total="tablePage.totalResult"
      :page-sizes="[10, 20, 50, 100]"
      :layouts="[
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'FullJump',
        'Sizes',
        'Total',
      ]"
      @page-change="handlePageChange"
    >
    </vxe-pager>
  </div>
</template>

<script>
import el from "element-ui";
export default {
  data() {
    return {
      loading: false,
      dtData: [],
      tableHeight: window.innerHeight - 221,
      tablePage: {
        currentPage: 1,
        pageSize: 20,
        totalResult: 0,
      },
      formData: {
        codeOrName: "",
      },
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"],
      },
    };
  },
  created() {
    this.getData();
  },
  methods: {
    getData() {
      this.$api.systemManagement
        .getI18nByPage(
          this.formData.codeOrName,
          this.tablePage.currentPage,
          this.tablePage.pageSize
        )
        .then((res) => {
          console.log(res.data);
          if (res.data.length == 0) {
            this.dtData = res.data;
            this.tablePage.totalResult = 0;
          } else {
            this.dtData = res.data;
            this.tablePage.totalResult = res.data[0]["TOTAL"];
          }
        });
    },
    resetEvent() {
      this.loading = false;
      this.dtData = [];
      this.tableHeight = window.innerHeight - 221;
      this.tablePage = {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      };
      this.formData = {
        codeOrName: "",
      };
      this.getData();
      this.getFocus();
    },
    save(row) {
      if (this.$utils.isEmpty(row.KEY)) {
        el.Notification.warning({
          title: this.$t("Warning"),
          message: this.$t("keyword_require") + "！",
          position: "bottom-right",
        });
        return;
      }
      this.$refs.xTable.clearActived().then(() => {
        this.$api.systemManagement
          .saveI18n(row)
          .then(() => {
            this.reload();
            el.Notification.success({
              title: this.$t("notice"),
              message: this.$t("a_exec_success"),
              position: "bottom-right",
            });
          })
          .catch((e) => {
            el.Notification.error({
              title: this.$t("a_error"),
              message: this.$t("a_exec_failed"),
              position: "bottom-right",
            });
            console.error(this.$t("a_save_failed"), e);
          });
      });
    },
    cancelRowEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        if (Number(row.KEY) == 0) {
          this.dtData.shift();
        }
        // 还原行数据
        xTable.revertData(row);
      });
    },
    del(row) {
      if (row.KEY == 0) {
        this.cancelRowEvent(row);
        return;
      }
      this.$confirm(
        this.$t("confirm_del") + "：" + row.KEY + "?",
        this.$t("notice"),
        {
          confirmButtonText: this.$t("confirm"),
          cancelButtonText: this.$t("a_cancel"),
          type: "warning",
        }
      )
        .then(() => {
          this.$refs.xTable.clearActived().then(() => {
            this.$api.systemManagement
              .delI18n(row)
              .then(() => {
                this.reload();
                el.Notification.success({
                  title: this.$t("notice"),
                  message: this.$t("a_exec_success"),
                  position: "bottom-right",
                });
              })
              .catch((e) => {
                el.Notification.error({
                  title: this.$t("a_error"),
                  message: this.$t("a_exec_failed"),
                  position: "bottom-right",
                });
                console.error(this.$t("a_save_failed"), e);
              });
          });
        })
        .catch((err) => {
          // console.log(err);
        });
    },
    insertEvent() {
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          KEY: "",
          CN: "",
          EN: "",
          KO: "",
        })
        .then((newRow) => {
          // 插入到第一行
          this.dtData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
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
      this.getData();
    },
    getFocus() {
      this.$refs.codeOrName.focus();
    },
  },
  activated() {
    this.getFocus();
  },
};
</script>

<style scoped></style>
