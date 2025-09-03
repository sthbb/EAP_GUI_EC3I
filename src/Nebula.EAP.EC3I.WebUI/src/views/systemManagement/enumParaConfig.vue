<template>
  <div>
    <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form>
          <vxe-form-item :title="$t('btn_enum_id')">
            <template #default>
              <el-select
                v-model="enumIds"
                size="small"
                collapse-tags
                :placeholder="$t('tg_placeholder')"
              >
                <el-option
                  v-for="item in enumIdOptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                >
                </el-option>
              </el-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar ref="toolbar" custom style="margin-right: 10px">
          <template #tools>
            <vxe-button icon="el-icon-search" @click="queryEnumEvent">{{
              $t("btn_enum_query")
            }}</vxe-button>
            <vxe-button
              icon="fa fa-plus"
              :content="$t('btn_enum_insert')"
              @click="addEnumEvent"
            ></vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>

    <vxe-table
      highlight-hover-row
      border
      header-align="center"
      resizable
      keep-source
      ref="xTable"
      :height="tableHeight"
      :scroll-y="{ gt: -1 }"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :edit-rules="validRulesComputed"
      :column-config="{ minWidth: '100px' }"
      :data="tableData"
    >
      <vxe-table-column
        type="seq"
        :title="$t('a_log_seq')"
        width="60"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="ENUM_ID"
        :title="$t('tb_enum_id')"
        :edit-render="{
          name: '$select',
          options: enumIdOptionsXAll,
          props: { clearable: false, disabled: editFlag },
          events: { change: roleChangeEvent },
        }"
      >
      </vxe-table-column>
      <vxe-table-column
        field="ENUM_VAL"
        :title="$t('tb_enum_val')"
        :edit-render="{
          name: 'input',
          require: true,
          attrs: { disabled: editFlag },
        }"
      ></vxe-table-column>
      <vxe-table-column
        field="ENUM_VAL_DESC"
        :title="$t('tb_enum_val_desc')"
        min-width="120"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="DEFAULT_FLAG"
        :title="$t('tb_enum_default_flag')"
        width="100"
        show-overflow
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="DISPLAY_COLOR"
        :title="$t('tb_enum_display_color')"
        width="100"
        show-overflow
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="SUPER"
        :title="$t('tb_enum_super')"
        width="100"
        show-overflow
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="SEQ"
        :title="$t('tb_enum_seq')"
        width="100"
        show-overflow
        :edit-render="{ name: 'input' }"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="ACTION_STR"
        :title="$t('tb_enum_action_str')"
        min-width="130"
        show-overflow
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        :title="$t('btn_enum_action')"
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
              @click="saveEnumEvent(row)"
            ></vxe-button>
            <vxe-button
              status="danger"
              size="mini"
              icon="fa fa-remove"
              @click="cancelEnumEvent(row)"
            ></vxe-button>
          </template>
          <template v-else>
            <vxe-button
              type="text"
              icon="fa fa-pencil"
              :title="$t('btn_edit')"
              @click="editEnumEvent(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              status="danger"
              icon="fa fa-trash"
              :title="$t('btn_del')"
              @click="delEnumEvent(row)"
            ></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>
    <vxe-pager
      :loading="loading"
      :current-page="tablePage.currentPage"
      :page-size="tablePage.pageSize"
      :total="tablePage.totalResult"
      :layouts="[
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'FullJump',
        'Sizes',
        'Total',
      ]"
      style="background: #fff"
      @page-change="handlePageChange"
    >
    </vxe-pager>
  </div>
</template>

<script>
export default {
  name: "enumParaConfig",
  data() {
    return {
      tableHeight: window.innerHeight - 210,
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      enumIds: [],
      enumIdOptions: [],
      enumIdOptionsXAll: [],
      editFlag: false, //用于判断是新增还是修改操作 新增：false  修改：true
    };
  },
  computed: {
    validRulesComputed() {
      return {
        ENUM_VAL: [
          { required: true, message: this.$t("msg_enum_001") }, //'此项不能为空'
        ],
      };
    },
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      this.$refs.xTable.connect(this.$refs.toolbar)
      // 自定义表头列宽
      let cols = xTable.getColumns().forEach((item) => {
        let itemTemp = item;
        let title = itemTemp["title"];
        let minWidth = this.$flexColumnWidth(title);
        if (title.indexOf(this.$t('tb_log_time')) != -1) {
          let subNum = minWidth.substring(0, minWidth.lastIndexOf("px"));
          minWidth = subNum > 160 ? minWidth : "160px";
        }
        itemTemp["minWidth"] = minWidth;
        return itemTemp;
      });
      xTable.refreshColumn(cols);
    });
    this.GetEnumIds();
    this.queryEnumEvent();
  },
  methods: {
    GetEnumIds() {
      this.loading = true;
      this.$api.systemManagement
        .GetEnumIds()
        .then((result) => {
          if (result) {
            Object.assign(this.enumIdOptionsXAll, result.data); //编辑时使用
            this.enumIdOptions = result.data;
            this.enumIdOptions.unshift({ label: "ALL", value: "ALL" });
            this.enumIds = "ALL";
            this.loading = false;
          }
        })
        .catch(function(error) {
          console.log(error);
          this.loading = false;
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryEnumEvent();
    },
    queryEnumEvent() {
      this.loading = true;
      let currPage = this.tablePage.currentPage;
      if (currPage == 1) currPage = 0;
      if (currPage > 1)
        currPage = (this.tablePage.currentPage - 1) * this.tablePage.pageSize; //当页首行在总数居中的位置
      this.$api.systemManagement
        .GetEnumDefValFull(this.enumIds, currPage, this.tablePage.pageSize)
        .then((result) => {
          if (result) {
            console.log(result);
            this.tableData = result.data.list;
            this.tablePage.totalResult = result.data.recordsTotal;
            this.loading = false;
          }
        })
        .catch(function(error) {
          console.log(error);
          this.loading = false;
        });
    },
    addEnumEvent() {
      this.editFlag = false;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          ENUM_ID: this.enumIds
            ? this.enumIds
            : this.enumIdOptionsXAll[0].value,
          ENUM_VAL: "",
          ENUM_VAL_DESC: "",
          DEFAULT_FLAG: "",
          DISPLAY_COLOR: "",
          SUPER: "",
          SEQ: "",
          ACTION_STR: "",
          isNew: true,
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    editEnumEvent(row) {
      this.editFlag = true;
      this.$refs.xTable.setActiveRow(row);
    },
    saveEnumEvent(row) {
      this.$refs.xTable.clearActived().then(() => {
        this.loading = true;
        if (row.ENUM_VAL.length > 0) {
          if (this.editFlag) {
            this.editEnum(row);
          } else {
            this.saveEnum(row);
          }
        } else {
          this.$show.openWarning(this.$t("alert_enum_001")); //"枚举数据值不能为空"
          return;
        }
      });
    },
    editEnum(row) {
      //修改
      this.$api.systemManagement
        .EditEnumDefVal(row)
        .then((result) => {
          if (result) {
            if (result.data.IsOk == true) {
              this.$show.execSuccess();
              this.queryEnumEvent();
            } else if (result.data.IsOk == false) {
              this.$show.openFailed(result.data.Msg);
            }
            this.loading = false;
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },

    saveEnum(row) {
      this.$api.systemManagement
        .SaveEnumDefVal(row)
        .then((result) => {
          if (result) {
            if (result.data.isOk == true) {
              this.$show.execSuccess();
              this.queryEnumEvent();
            } else if (result.data.isOk == false) {
              this.$show.openFailed(result.data.message);
            }
            this.loading = false;
          }
        })
        .catch(function(error) {
          console.log(error);
          this.$show.openFailed(error);
          this.loading = false;
        });
    },

    cancelEnumEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        // 还原行数据
        xTable.revertData(row);
      });
      this.queryEnumEvent();
    },
    roleChangeEvent() {
      console.log("roleChangeEvent...");
    },

    delEnumEvent(row) {
      this.$confirm(this.$t("alert_enum_002")).then((type) => {
        //'您确定要删除该枚举数据?'
        if (type === "confirm") {
          this.loading = true;
          console.log(row);
          this.$api.systemManagement
            .delEnumDefVal(row)
            .then((result) => {
              if (result) {
                if (result.data.isOk == true) {
                  this.$show.execSuccess();
                  this.queryEnumEvent();
                } else if (result.data.isOk == false) {
                  this.$show.openFailed(result.data.message);
                }
                this.loading = false;
              }
            })
            .catch(function(error) {
              console.log(error);
              this.$show.openFailed(error);
              this.loading = false;
            });
        }
      });
    },
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 210 + "px";
    };
  },
};
</script>
