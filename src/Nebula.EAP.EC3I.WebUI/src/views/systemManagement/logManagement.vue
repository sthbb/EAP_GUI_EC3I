<template>
  <div>
    <vxe-toolbar
      :refresh="{ query: reload }"
      export
      custom
      style="background: #fff; padding:0 10px;"
    >
      <template v-slot:buttons>
        <vxe-select
          v-model="logFileName"
          :placeholder="$t('tb_log_file')"
          @change="reload"
        >
          <vxe-option
            v-for="o in fileList"
            :key="o"
            :value="o"
            :label="o"
          ></vxe-option>
        </vxe-select>
        <vxe-button @click="delEvent" icon="fa fa-remove" status="danger">{{
          $t("a_del")
        }}</vxe-button>
      </template>
    </vxe-toolbar>
    <vxe-table
      id="logManagementTable"
      class="def-vxe-table-no-page"
      highlight-hover-row
      border
      resizable
      keep-source
      ref="xTable"
      :height="tableHeight"
      show-overflow="ellipsis"
      :custom-config="{ storage: true }"
      :export-config="{}"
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
        field="Category"
        :title="$t('tb_log_category')"
      ></vxe-table-column>
      <vxe-table-column
        field="Content"
        :title="$t('tb_log_content')"
      ></vxe-table-column>
      <vxe-table-column
        field="Loglevel"
        :title="$t('tb_log_loglevel')"
        width="100"
        align="center"
      >
        <template #default="{row}">
          <span
            v-if="row['Loglevel'] == 'Trace'"
            :title="$t('Trace')"
            class="fa fa-arrows"
            style="color: #00FFFF;font-size: 24px;margin: 0 auto;"
          ></span>
          <span
            v-else-if="row['Loglevel'] == 'Debug'"
            :title="$t('Debug')"
            class="fa fa-sliders"
            style="color: #67C23A;font-size: 24px;margin: 0 auto;"
          ></span>
          <span
            v-else-if="row['Loglevel'] == 'Information'"
            :title="$t('Information')"
            class="fa fa-volume-off"
            style="color: #409EFF;font-size: 24px;margin: 0 auto;"
          ></span>
          <span
            v-else-if="row['Loglevel'] == 'Warning'"
            :title="$t('Warning')"
            class="fa fa-warning"
            style="color: #E6A23C;font-size: 24px;margin: 0 auto;"
          ></span>
          <span
            v-else-if="row['Loglevel'] == 'Error'"
            :title="$t('a_error')"
            class="fa fa-circle"
            style="color: #F56C6C;font-size: 24px;margin: 0 auto;"
          ></span>
          <span
            v-else-if="row['Loglevel'] == 'Critical'"
            :title="$t('Critical')"
            class="fa fa-flash"
            style="color: #FF0000;font-size: 24px;margin: 0 auto;"
          ></span>
          <span
            v-else
            :title="$t('else')"
            class="fa fa-ellipsis-h"
            style="color: #909399;font-size: 24px;margin: 0 auto;"
          ></span>
        </template>
      </vxe-table-column>
      <vxe-table-column
        field="Time"
        :title="$t('tb_log_time')"
        width="160"
        align="center"
      ></vxe-table-column>
      <vxe-table-column width="80" :title="$t('a_action')" align="center">
        <template #default="{row}">
          <vxe-button
            type="text"
            icon="fa fa-eye"
            @click="reviewDetail(row)"
            :title="$t('tg_sfm_showDetail')"
          ></vxe-button>
        </template>
      </vxe-table-column>
    </vxe-table>
    <vxe-modal
      class="logD"
      v-model="showLogDetailFlag"
      :title="$t('tg_sfm_showDetail')"
      width="1000"
      height="600"
      resize
    >
      <template #default>
        <p>
          {{ logDetailContent }}
        </p>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
export default {
  data() {
    return {
      loading: false,
      dtData: [],
      logFileName: "",
      fileList: [],
      showLogDetailFlag: false,
      logDetailContent: "",
      tableHeight: window.innerHeight - 180 + "px",
    };
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);

      //查询表单数据
      this.getData();
    });
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 180 + "px";
    };
  },
  methods: {
    getData() {
      this.$api.systemManagement.getFileList().then((res) => {
        this.fileList = res.data;
        //console.log(this.dtData);
      });
      return new Promise((resolve) => {
        this.$api.systemManagement.getLogData(this.logFileName).then((res) => {
          this.dtData = res.data;
          //console.log(this.dtData);
          resolve(this.dtData);
        });
      });
    },
    reviewDetail(row) {
      this.showLogDetailFlag = true;
      this.logDetailContent = row["Content"];
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getData();
    },
    delEvent() {
      this.$api.systemManagement.delLogFile(this.logFileName).then((res) => {
        this.logFileName = "";
        return this.getData();
      });
    },
  },
};
</script>

<style scoped></style>
