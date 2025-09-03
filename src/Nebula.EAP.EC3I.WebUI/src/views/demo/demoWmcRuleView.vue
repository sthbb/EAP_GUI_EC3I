<template>
  <div>
    <el-row style="background: #fff">
      <el-col :span="12">
        <vxe-form ref="formData" :data="formData">
          <vxe-form-item title="规则" field="REG_NAME">
            <template v-slot>
              <vxe-select v-model="searchForm.REG_NAME" placeholder="规则">
                <vxe-option v-for="(item, index) in regNameList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="12">
        <vxe-toolbar ref="xToolbar" style="padding-right: 10px" export import>
          <template v-slot:tools>
            <vxe-button type="submit" icon="fa fa-search" @click="getTable ">{{ $t("a_Query") }}</vxe-button >
            <vxe-button icon="fa fa-repeat" @click="resetEvent">{{ $t("btn_reset") }}</vxe-button>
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
      :export-config="exportConfig"
      :import-config="importConfig"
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
      <vxe-table-column field="REGULATION_ID" :title="$t('reg_id')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="REG_NAME" :title="$t('reg_name')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="REG_DETAIL" :title="$t('reg_detail')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="REG_TYPE" :title="$t('reg_type')" :edit-render="{ name: 'select', options: regTypeList }"></vxe-table-column>
      <vxe-table-column field="REG_DESC" :title="$t('reg_desc')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="ACTION_TYPE" :title="$t('action_type')" :edit-render="{ name: 'select', options: actionTypeList }"></vxe-table-column>
      <vxe-table-column field="UPDATE_USER" title="更新用户" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="UPDATE_TIME" :title="$t('update_time')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="CREATE_USER" :title="$t('create_user')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column field="CREATE_TIME" :title="$t('create_time')" :edit-render="{ name: 'input' }"></vxe-table-column>
      <vxe-table-column :title="$t('a_action')" width="120">
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(row)"></vxe-button>
            <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="cancelRowEvent(row)"></vxe-button>
          </template>
          <template v-else>
            <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" 
              @click="$refs.xTable.setActiveRow(row)"></vxe-button>
            <vxe-button type="text" icon="fa fa-trash" status="danger" :title="$t('btn_del')" 
              @click="delData(row)"></vxe-button>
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
  import el from 'element-ui';
  export default {
    name: "wmcRuleView",
    data() {
      return {
        loading: false,
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        },
        exportConfig: {
          // 开启后exportMethod生效
          //remote: true,
          // 默认选中类型
          types: ['xlsx'],
          // 自定义数据量列表
          modes: ['current'],
          // 自定义导出方法
          //exportMethod: this.exportEvent
        },
        importConfig: {
          remote: true,
          message: true,
          types: ['xlsx','xls'],
          modes: ['insert'],
          importMethod: this.importEvent,
        },
        tableHeight: window.innerHeight - 221,
        formData: {
          codeOrName: "",
          REG_NAME: ""
        },
        searchForm: {
          REG_NAME: "",
        },
        regNameList: [],
        uploadData: [],
        regTypeList: [
          { label: 'HEADER', value: 'HEADER'},
          { label: 'BODY', value: 'BODY'},
          { label: 'FNLOCBOTTOM', value: 'FNLOCBOTTOM'},
          { label: 'FNLOCBOTTOM', value: 'FNLOCBOTTOM'}
        ],
        actionTypeList: [
          { label: 'SAVE', value: 'SAVE'},
          { label: 'NOTSAVE', value: 'NOTSAVE'},
        ]
      };
    },
    created() {
      this.$nextTick(() => {
        // 将表格和工具栏进行关联
        const xTable = this.$refs.xTable
        xTable.connect(this.$refs.xToolbar)
      }) 
      this.initDemoRegNameList();
    },
    methods: {
      initDemoRegNameList() {
        return new Promise((resolve) => {
          this.$api.demo.getAllDemoRegNameList().then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
              newList.push({
                id: item.ENUM_VAL,
                value: item.ENUM_VAL,
                label: item.ENUM_VAL,
              });
            });
            this.regNameList = newList;
            resolve(this.regNameList);
          });
        });
      },
      resetEvent() {
        this.$set(this.searchForm, "REG_NAME", '')
        this.loading = false;
        this.tableData = [];
        this.tableHeight = window.innerHeight - 221;
        this.tablePage = {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        };
        this.formData = {
          codeOrName: "",
        };
        this.getTable();
      },
      getTable() {
        let regName = this.searchForm.REG_NAME??"";
        console.log("regName:" + regName);
        let currentPage = this.tablePage.currentPage;
        let pageSize = this.tablePage.pageSize;
        this.loading = true;
        this.$api.demo.getDemoWMCRuleList(
          regName,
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
      insertEvent() {
        const xTable = this.$refs.xTable;

        // var date = new Date();
        // let year = date.getFullYear();
        // var month = date.getMonth() + 1;
        // var dat = date.getDate();
        // var hour = date.getHours();
        // var minutes = date.getMinutes();
        // var second = date.getSeconds();
        // this.timer = year + '-' + month + '-' + dat + ' ' + hour + ':' + minutes + ':' + second;

        xTable.createRow({
          REGULATION_ID: "",
          REG_NAME: "",
          REG_DETAIL: "",
          REG_TYPE: "",
          REG_DESC: "",
          ACTION_TYPE: "",
          UPDATE_USER: "",
          UPDATE_TIME: "",
          CREATE_USER: "",
          // CREATE_TIME: this.timer,
          CREATE_TIME: "",
          IS_ENABLE: "Y",
          IS_DELETE: "Y",
        }).then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
      },
      async btnSave(row) {
        this.$refs.xTable.clearActived().then(() => {
          this.$api.demo.saveOrUpdateWMCRule(row).then(() => {
            this.reload();
            // this.getAllEqpTypeInfo();
            this.getTable();
            this.$show.saveSuccess();
          }).catch((e) => {
            this.$show.savefailed();
            console.error(this.$t("a_save_failed"), e);
          });
        });
      },
      // save(row) {
      //   if (this.$utils.isEmpty(row.REG_NAME)) {
      //     el.Notification.warning({
      //       title: this.$t("Warning"),
      //       message: this.$t("keyword_require") + "!",
      //       position: "bottom-right",
      //     });
      //     return;
      //   }
      //   this.$refs.xTable.clearActived().then(() => {
      //     this.$api.demo.saveWMCRuleViewData(row).then(() => {
      //       this.reload();
      //       el.Notification.success({
      //         title: this.$t("notice"),
      //         message: this.$t("a_exec_success"),
      //         position: "bottom-right",
      //       });
      //     }).catch((e) => {
      //       el.Notification.error({
      //         title: this.$t("a_error"),
      //         message: this.$t("a_exec_failed"),
      //         position: "bottom-right",
      //       });
      //       console.error(this.$t("a_save_failed"), e);
      //     });
      //   });
      // },
      cancelRowEvent(row) {
        const xTable = this.$refs.xTable;
        xTable.clearActived().then(() => {
          if (Number(row.REG_NAME) == 0) {
            this.tableData.shift();
          }
          // 还原行数据
          xTable.revertData(row);
        });
      },
      delData(row) {
        if (row.REG_NAME == 0) {
          this.cancelRowEvent(row);
          return;
        }
        this.$confirm(
          this.$t("confirm_del") + ":" + row.REG_NAME + "?",
          this.$t("notice"),
          {
            confirmButtonText: this.$t("confirm"),
            cancelButtonText: this.$t("a_cancel"),
            type: "warning",
          }
        ).then(() => {
          this.$refs.xTable.clearActived().then(() => {
            this.$api.demo.delWMCRuleViewData(row).then(() => {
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
      exportData(){
        this.$refs.xTable.exportData({
          type: 'xlsx',
          types: [ 'csv', 'xlsx'],
          data: this.out_table
        });
        console.log(this.tableData);
      },
      importEvent ({ file, options }) {
        const wmcRuleFile = new FormData()
        wmcRuleFile.append('file', file)
        return new Promise((resolve) => {
          this.$api.demo.importWMCRule(wmcRuleFile).then((res) => {
            if(!res.data.IsOk){
              this.$show.openWarning(this.$t('import_fail'))
              return;
            }
            this.$show.openSuccess(this.$t('import_success'))
            this.reload()
          })
          resolve()
        })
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