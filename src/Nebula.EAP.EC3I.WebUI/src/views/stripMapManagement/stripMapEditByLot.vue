<template>
  <!-- Strip按批次修改 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData">
            <el-row>
              <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_editByLot_lotId')" field="LotId">
                <template v-slot>
                  <vxe-input v-model="formData.lotId" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>
                </template>
              </vxe-form-item>
            </el-row>
            <el-row>
              <el-col :span="24">
                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_editByLot_From')">
                  <vxe-select v-model="formData.FromDefect" :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="fromDefect in fromDefectList" :key="fromDefect.value" :value="fromDefect.value"
                      :label="fromDefect.label"></vxe-option>
                  </vxe-select>
                </vxe-form-item>
                <vxe-form-item>
                  <el-icon class="el-icon-right"></el-icon>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_editByLot_To')">
                  <vxe-select v-model="formData.ToDefect" :placeholder="$t('tg_placeholder')">
                    <vxe-option v-for="toDefect in toDefectList" :key="toDefect.value" :value="toDefect.value"
                      :label="toDefect.label"></vxe-option>
                  </vxe-select>
                </vxe-form-item>
                <vxe-form-item>
                  <template v-slot>
                    <vxe-button type="button" status="danger" icon="fa fa-edit" :content="$t('frm_item_modify')"
                      @click="stripMapEditByLotAction"></vxe-button>
                  </template>
                </vxe-form-item>
              </el-col>
            </el-row>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar export custom style="position: absolute; bottom: 0; right: 10px" align="right" ref="toolBar">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStripMapEditByLot"
                style="margin-right: 10px"></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border align="center" show-overflow highlight-current-row resizable keep-source ref="xTable"
        :highlight-hover-row="true" :auto-resize="true" :height="tableHeight" :loading="loading" :data="tableData"
        :scroll-y="{ gt: -1 }" :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }" :export-config="tableExport" @current-change="currentChangeEvent" @radio-change="radioChangeEvent">
        <vxe-table-column type="radio" width="50" fixed="left">
          <template v-slot:header>
            <vxe-button type="text" @click="clearRadioRowEevnt" :disabled="!selectRow">
              {{ $t("tb_btn_cancel") }}
            </vxe-button>
          </template>
        </vxe-table-column>
        <!--                <vxe-table-column type="checkbox" width="60" fixed="left"></vxe-table-column>-->
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" fixed="left"></vxe-table-column>
        <vxe-table-column field="STRIP_ID" :title="$t('tb_strip_sum_stripId')" width="200"
          fixed="left"></vxe-table-column>
        <vxe-table-column field="LOT_ID" :title="$t('tb_strip_sum_lotId')" width="200" fixed="left"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_strip_sum_eqpId')" width="160" fixed="left"></vxe-table-column>
        <vxe-table-column field="GOOD_QTY" :title="$t('tb_strip_sum_goodQty')" width="100"></vxe-table-column>
        <vxe-table-column field="DUMMY_QTY" :title="$t('tb_strip_sum_dummyQty')" width="120"></vxe-table-column>
        <vxe-table-column field="REJECT_QTY" :title="$t('tb_strip_sum_ngQty')" width="100"></vxe-table-column>
        <vxe-table-column field="NODIE_QTY" :title="$t('tb_strip_sum_noDieQty')" width="120"></vxe-table-column>
        <vxe-table-column field="X_OUT_QTY" :title="$t('tb_strip_sum_xOutQty')" width="100"></vxe-table-column>
        <vxe-table-column field="CURR_PASS" :title="$t('tb_strip_sum_currPass')" width="100"></vxe-table-column>
        <vxe-table-column field="TOTAL_PASS" :title="$t('tb_strip_sum_totalPass')" width="100"></vxe-table-column>
        <vxe-table-column field="EQP_TYPE" :title="$t('tb_strip_sum_currStation')" width="120"></vxe-table-column>
        <vxe-table-column field="MES_STATE" :title="$t('tb_strip_sum_mesState')" width="180"></vxe-table-column>
        <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="140"></vxe-table-column>
        <vxe-table-column field="EVENT_NAME" :title="$t('tb_strip_sum_eventName')" width="120"></vxe-table-column>
        <vxe-table-column field="EVENT_TIME" :title="$t('tb_strip_sum_eventTime')" width="160"></vxe-table-column>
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
        ]" style="background: #fff" @page-change="handlePageChange"></vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
export default {
  name: "stripMapEditByLot",
  data() {
    return {
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      formData: {
        lotId: this.GLOBAL.stripMapEditByLot_lotID,
        FromDefect: "",
        ToDefect: "",
      },
      fromDefectList: [
        { label: "GOOD", value: "GOOD" },
        { label: "DUMMY", value: "DUMMY" }
      ],
      toDefectList: [
        { label: "GOOD", value: "GOOD" },
        { label: "DUMMY", value: "DUMMY" },
        { label: "REJECT", value: "REJECT" },
      ],
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      submitLoading: false,
      selectRow: null,
      showEdit: false,
      tableHeight: "100%",
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolBar);
    });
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
  methods: {
    queryStripMapEditByLot() {
      // Table数据清空
      this.tableData = [];

      // let currPage = this.tablePage.currentPage;
      // let start = 0;
      // if (currPage === 1) start = 0;
      // if (currPage > 1)
      //   start = (this.tablePage.currentPage - 1) * this.tablePage.pageSize;

      if (!this.formData.lotId || this.formData.lotId === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (
        !this.formData.lotId.indexOf(".") > 0 ||
        this.formData.lotId.split(".")[0].length != 11 ||
        this.formData.lotId.split(".")[1].length != 3
      ) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }

      this.loading = true;
      this.$api.StripMap.QueryStripMapEditByLot(
        this.formData.lotId,
        this.tablePage.currentPage,
        this.tablePage.pageSize
      )
        .then((result) => {
          if (result) {
            // console.log(result);
            if (result.data && result.data.list.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.list.length == 0) {
              this.$show.not_find_data();
            }
            this.tableData = result.data.list;
            this.tablePage.totalResult = result.data.recordsTotal;
            this.loading = false;
          }
        })
        .catch((error)=>{
          this.loading = false;
        })
    },
    stripMapEditByLotAction() {
      // let row = this.tableData[0]

      let row = this.selectRow;

      if (!row || !row.STRIP_ID) {
        this.$show.openWarning(this.$t("alert_strip_map_edtByLot_005")); //"请选择需要修改的行"
        return;
      }

      if (!this.formData.lotId || this.formData.lotId === "") {
        this.$show.openWarning(this.$t("alert_strip_map_sum_001")); //"批次编号不能为空"
        return;
      }
      if (
        !this.formData.lotId.indexOf(".") > 0 ||
        this.formData.lotId.split(".")[0].length != 11 ||
        this.formData.lotId.split(".")[1].length != 3
      ) {
        this.$show.openWarning(this.$t("alert_strip_map_sum_002")); //"输入的批次编号不正确"
        return;
      }
      if (!this.formData.FromDefect) {
        this.$show.openWarning(this.$t("alert_strip_map_edtByLot_006")); //"修改前的DefectCode不能为空！"
        return;
      }
      if (!this.formData.ToDefect) {
        this.$show.openWarning(this.$t("alert_strip_map_edtByLot_007")); //"修改后的DefectCode不能为空！"
        return;
      }
      if (this.formData.FromDefect === this.formData.ToDefect) {
        this.$show.openWarning(this.$t("alert_strip_map_edtByLot_003")); //"修改前后的DefectCode一致，无法修改，请重新选择！"
        return;
      }

      this.$XModal
        .confirm(this.$t("alert_strip_map_edtByLot_004"))
        .then((type) => {
          //'确认此操作？'
          if (type === "confirm") {
            this.loading = true;
            // console.log(row);

            var objx = {
              FROM_DEFECT_CODE: this.formData.FromDefect,
              TO_DEFECT_CODE: this.formData.ToDefect,
            };

            Object.assign(row, objx);

            // console.log(row);
            // console.log(objx);

            this.$api.StripMap.StripMapEditByLot(row)
              .then((result) => {
                if (result) {
                  console.log(result);
                  if (result.data.actionResult == true) {
                    this.$show.execSuccess();
                    this.queryStripMapEditByLot();
                  } else if (result.data.actionResult == false) {
                    this.$show.openWarning(result.data.resultMsg);
                  }
                  this.loading = false;
                  // this.$XModal.message({ message: '保存成功', status: 'success' })
                }
              })
              .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
              });
          }
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryStripMapEditByLot();
    },
    radioChangeEvent({ row, $rowIndex }) {
      this.selectRow = row;
      // console.log('单选事件')
      // console.log($rowIndex)
      this.$refs.xTable.setCurrentRow(this.tableData[$rowIndex]);
    },
    clearRadioRowEevnt() {
      this.selectRow = null;
      this.$refs.xTable.clearRadioRow();
      this.$refs.xTable.setCurrentRow(null);
      this.$refs.xTable.setRadioRow(null);
    },
    currentChangeEvent({ row, $rowIndex }) {
      // console.log('行选中事件')
      // console.log($rowIndex)
      this.$refs.xTable.setRadioRow(this.tableData[$rowIndex]);
      this.selectRow = row.Key !== "autorepXXX" ? row : this.selectRow;
    },

    // 弹框

    // 行内
    editRowEvent(row) {
      this.$refs.xTable.setActiveRow(row);
    },
    saveRowEvent(row) {
      this.$refs.xTable.clearActived().then(() => {
        // this.loading = true;
        // console.log(row);
        // if(row.ENUM_VAL.length > 0) {
        //     this.$api.ServiceManagement.SaveEnumDefVal(row).then(result => {
        //         if (result) {
        //             console.log(result)
        //             if (result.data.IsOk == true) {
        //                 this.$show.execSuccess()
        //                 this.queryEnumEvent();
        //             } else if (result.data.IsOk == false) {
        //                 this.$show.openFailed(result.data.Msg)
        //             }
        //             this.loading = false;
        //         }
        //     })
        //         .catch(function (error) {
        //             console.log(error);
        //             this.$show.openFailed(error);
        //             this.loading = false;
        //         });
        // }
        // else
        // {
        //     this.$show.openWarning(this.$t('alert_enum_001'))  //"枚举数据值不能为空"
        //     //this.queryEnumEvent();
        //     return;
        // }
      });
    },
    cancelRowEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        // 还原行数据
        xTable.revertData(row);
      });
      //this.queryEnumEvent();
    },
    roleChangeEvent() {
      console.log("roleChangeEvent...");
    },
    delRowEvent(row) {
      this.$XModal.confirm(this.$t("alert_enum_002")).then((type) => {
        //'您确定要删除该枚举数据?'
        if (type === "confirm") {
          // this.loading = true;
          // console.log(row);
          // this.$api.ServiceManagement.delEnumDefVal(row).then(result => {
          //     if (result) {
          //         console.log(result)
          //         if (result.data.IsOk == true) {
          //             this.$show.execSuccess()
          //             this.queryEnumEvent();
          //         } else if (result.data.IsOk == false) {
          //             this.$show.openFailed(result.data.Msg)
          //         }
          //         this.loading = false;
          //         //this.$XModal.message({ message: '保存成功', status: 'success' })
          //     }
          // })
          // .catch(function (error) {
          //     console.log(error);
          //     this.$show.openFailed(error);
          //     this.loading = false;
          // });
        }
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.queryStripMapEditByLot();
    },
  },
};
</script>

<style lang="scss" scoped>
.content {
  height: 100%;
}

.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
