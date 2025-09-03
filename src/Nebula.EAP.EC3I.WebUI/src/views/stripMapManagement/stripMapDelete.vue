<template>
  <!-- strip删除 -->
  <el-container class="content" direction="vertical">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData">
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_lotId')" field="LotId">
              <template v-slot>
                <vxe-input v-model="formData.lotId" :placeholder="$t('tg_placeholder_input')"></vxe-input>
              </template>
            </vxe-form-item>

            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_delete_isDeleted')">
              <vxe-select v-model="formData.IsDeleted" placeholder="ALL" @change="isDeletedChanged" style="width: 80px">
                <vxe-option v-for="isDeleted in isDeletedList" :key="isDeleted.value" :value="isDeleted.value"
                  :label="isDeleted.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>

            <vxe-form-item v-show="formData.IsDeleted == 'Y'" class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_dateRange')">
              <el-date-picker v-model="formData.DateRange" type="daterange" :clearable="false"
                :range-separator="$t('tg_till')" :start-placeholder="
                  $t('frm_item_strip_modifyRecords_startTime')
                " :end-placeholder="$t('frm_item_strip_modifyRecords_endTime')" style="width: 280px">
              </el-date-picker>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar ref="toolbar" export custom style="position: absolute; bottom: 0;right: 5px;">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="tablePage.currentPage = 1; queryStripMapDelete()"
                style="margin-right: 10px"></vxe-button>
              <vxe-button :content="formData.IsDeleted == 'N' ? $t('btn_multi_delete') : $t('btn_multi_restore')"
                @click="multipleEvent"></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border align="center" show-overflow resizable keep-source :highlight-hover-row="true" ref="xTable"
        :auto-resize="true" :height="tableHeight" :loading="loading" :data="tableData" :scroll-y="{ gt: -1 }"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }" :export-config="tableExport">
        <vxe-table-column type="checkbox" width="40" fixed="left"></vxe-table-column>
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="170" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="150" fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="120" fixed="left">
        </vxe-table-column>
        <vxe-table-column field="GOOD_QTY" :title="$t('tb_strip_sum_goodQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="DUMMY_QTY" :title="$t('tb_strip_sum_dummyQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="REJECT_QTY" :title="$t('tb_strip_sum_ngQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="X_OUT_QTY" :title="$t('tb_strip_sum_xOutQty')" width="100">
        </vxe-table-column>
        <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100">
        </vxe-table-column>
        <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100">
        </vxe-table-column>
        <vxe-table-column field="EQP_TYPE" :title="$t('tb_strip_sum_currStation')" width="120">
        </vxe-table-column>
        <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="140">
        </vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" width="120"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')" min-width="180">
        </vxe-table-column>
        <vxe-table-column :title="$t('tb_col_action')" width="80" fixed="right">
          <template v-slot="{ row }">
            <vxe-button icon="fa fa-trash" status="danger" :title="$t('btn_del')" type="text"
              @click="deleteRowEvent(row)" v-if="formData.IsDeleted === 'N'"></vxe-button>
            <vxe-button icon="fa fa-undo" status="warning" :title="$t('btn_restore')" type="text"
              @click="restoreRowEvent(row)" v-if="formData.IsDeleted === 'Y'"></vxe-button>
          </template>
        </vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager icon-prev-page="fa fa-angle-left" icon-jump-prev="fa fa-angle-double-left"
        icon-jump-next="fa fa-angle-double-right" icon-next-page="fa fa-angle-right" icon-jump-more="fa fa-ellipsis-h"
        :loading="loading" :current-page="tablePage.currentPage" :page-size="tablePage.pageSize"
        :total="tablePage.totalResult" :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]" style="background: #fff" @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "stripMapDelete",
  data() {
    return {
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      isDeletedList: [
        { value: "Y", label: "Y" },
        { value: "N", label: "N" },
      ],
      formData: {
        lotId: this.GLOBAL.stripMapDel_lotID,
        IsDeleted: "N",
        DateRange: [new Date().getTime() - 3600 * 1000 * 24 * 365, new Date()],
      },
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      tableHeight: "100%",
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolbar);
    });
  },

  methods: {
    //查询条件中“是否已删除”的数据改变时触发
    isDeletedChanged() {
      this.queryStripMapDelete();
    },
    //查询事件
    queryStripMapDelete() {
      let start = 0;
      start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      let fDate = new Date(this.formData.DateRange[0]);
      let tDate = new Date(this.formData.DateRange[1]);

      if (!this.formData.lotId || this.formData.lotId === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"请输入基板编号或者批次编号!"
        return;
      } else if (!this.formData.lotId.indexOf(".") > 0 || this.formData.lotId.split(".")[0].length != 11 || this.formData.lotId.split(".")[1].length != 3) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      var parm = {
        LOT_ID: this.formData.lotId,
        EVENT_TIME_START: fDate.Format("yyyy-MM-dd"), //'202002010800000000',//this.formData.DateRange[0],
        EVENT_TIME_END: tDate.Format("yyyy-MM-dd"), //'202012140800000000',//this.formData.DateRange[1],
        START: start,
        PAGE_SIZE: this.tablePage.pageSize,
      };
      this.tableData = [];
      this.loading = true;
      if (this.formData.IsDeleted === "Y") {//查询已删除的数据
        this.$api.StripMap.QueryStripMapDeleteY(parm)
          .then((result) => {
            if (result.data && result.data.list?.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.list?.length == 0) {
              this.$show.not_find_data();
            }
            this.$nextTick(() => {
              this.tablePage.totalResult = result.data.recordsTotal;
              this.tableData = result.data.list;
            });
            this.loading = false;
          })
          .catch((error) => {
            console.log(error);
            this.loading = false;
            this.$show.openFailed(error);
          });
      } else if (this.formData.IsDeleted === "N") {//查询未删除的数据
        this.$api.StripMap.QueryStripMapDelete(parm).then((result) => {
          if (result.data.list?.length > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (result.data.list.length == 0) {
            this.$show.not_find_data();
          }
          this.$nextTick(() => {
            this.tablePage.totalResult = result.data.recordsTotal;
            this.tableData = result.data.list;
          });
          this.loading = false;
        })
          .catch((error) => {
            console.log(error);
            this.loading = false;
            this.$show.openFailed(error);
          });
      }
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryStripMapDelete();
    },

    // 删除Strip数据
    deleteRowEvent(row) {
      this.$XModal.confirm(this.$t("confirm_del")).then((type) => {
        //'您确定要删除该STRIP数据?'
        if (type === "confirm") {
          this.loading = true;
          this.$api.StripMap.DeleteStripMap({ STRIP_ID: row["STRIP_ID"] }).then((result) => {
            if (result.data.IsOk == true) {
              this.$show.execSuccess();
              this.queryStripMapDelete();
            } else if (result.data.IsOk == false) {
              this.$show.openFailed(result.data.Msg);
            }
            this.loading = false;
          });
        }
      });
    },

    // 还原Strip数据
    restoreRowEvent(row) {
      this.$XModal.confirm(this.$t("alert_strip_map_delete_002")).then((type) => {
        //'您确定要还原该STRIP数据?'
        if (type === "confirm") {
          this.loading = true;
          this.$api.StripMap.RestoreStripMap(row).then((result) => {
            if (result.data.IsOk == true) {
              this.$show.execSuccess();
              this.queryStripMapDelete();
            } else if (result.data.IsOk == false) {
              this.$show.openFailed(result.data.Msg);
            }
            this.loading = false;
          })
            .catch((error) => {
              console.log(error);
              this.$show.openFailed(error);
              this.loading = false;
            });
        }
      });
    },

    //多选删除和多选还原操作
    async multipleEvent() {
      //判断复选框是否选中数据
      const records = this.$refs.xTable.getCheckboxRecords();
      if (records.length == 0) {
        this.$show.openWarning(this.$t('tb_select_recode'));
        return;
      }
      else {
        this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
          if (type == "confirm") {
            //判断是进行多选删除还是多选还原操作
            if (this.formData.IsDeleted == 'N') {
              //多选删除操作
              this.$api.StripMap.MultipleDeleteStrip(records).then((res) => {
                const { data } = res;
                if (data.IsOk) {
                  this.$show.openSuccess(data.Msg);
                  this.queryStripMapDelete();
                }
                else {
                  this.$show.openFailed(data.Msg);
                }
              });
            } else {//多选还原操作
              //去除重复的数据 防止后台执行事务时报错 20221101
              //前端需求变更 查询时只查最新的数据 该行代码可以注释掉 后续需要在取消注释 20221109
              // var duplicateResult = this.arrayDeduplication(records);
              this.$api.StripMap.MultipleRestoreStrip(records).then((res) => {
                const { data } = res;
                if (data.IsOk) {
                  this.$show.openSuccess(data.Msg);
                  this.queryStripMapDelete();
                }
                else {
                  this.$show.openFailed(data.Msg);
                }
              });
            }
          }
        })
      }
    },

    //数组内容去重20221101
    //前端需求变更 查询时只查最新的数据 该行代码可以注释掉 后续需要在取消注释 20221109
    // arrayDeduplication(arr){
    //   var temp = [];
    //   arr.forEach((item) => {
    //     var check = temp.every((e) =>{
    //       return item.STRIP_ID != e.STRIP_ID;
    //     })
    //     check ? temp.push(item):''
    //   });
    //   return temp;
    // },

    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
    },
  },
};
</script>

<style lang="scss" scoped>
.content {
  height: 100%;
}

.el-footer,
.el-main,
.el-header {
  padding: 0;
}
</style>
