<template>
  <el-container class="content">
    <!-- Strip履历 -->
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form :data="formData">
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_eqpType')">
              <template v-slot>
                <eqp-type v-model="formData.EqpType" :placeholder="$t('tg_placeholder')" :clearable="true"
                  @change="initComboEqpModel" style="width: 120px">
                </eqp-type>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_modelId')">
              <template v-slot>
                <eqp-model ref="eqpModel" v-model="formData.ModelId" @change="initComboEqpId"
                  :placeholder="$t('tg_placeholder')" styleStr="width: 120px" clearable></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_eqpId')">
              <template v-slot>
                <eqp-id ref="eqpId" v-model="formData.EqpId" :placeholder="$t('tg_placeholder')" styleStr="width: 120px"
                  clearable></eqp-id>
              </template>
            </vxe-form-item>

            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_lotId')" field="LotId">
              <template v-slot>
                <vxe-input v-model="formData.lotId"></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_stripId')" field="StripId">
              <template v-slot>
                <vxe-input v-model="formData.StripId"></vxe-input>
              </template>
            </vxe-form-item>

            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_currPass')">
              <vxe-select v-model="formData.CurrPass">
                <vxe-option v-for="currPass in currPassList" :key="currPass.value" :value="currPass.value"
                  :label="currPass.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_eventName')">
              <vxe-select v-model="formData.EventName">
                <vxe-option v-for="eventName in eventNameList" :key="eventName.value" :value="eventName.value"
                  :label="eventName.label"></vxe-option>
              </vxe-select>
            </vxe-form-item>


            <vxe-form-item class="vxe-frm-item" :title="$t('frm_item_strip_modifyRecords_dateRange')">
              <el-date-picker type="datetimerange" v-model="formData.DateRange" :clearable="false"
                :range-separator="$t('tg_till')" :start-placeholder="
                  $t('frm_item_strip_modifyRecords_startTime')
                " :end-placeholder="$t('frm_item_strip_modifyRecords_endTime')">
              </el-date-picker>
            </vxe-form-item>

          </vxe-form>
        </el-col>
        <el-col :span="4" style="display:flex;justify-content: flex-end;align-items: flex-end;">
          <vxe-toolbar ref="toolbar" export custom style="position:absolute;bottom: 2px;right: 10px;">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" :content="$t('btn_strip_modifyRecords_query')"
                @click="tablePage.currentPage = 1 ;queryStripMapModifyRecords()" style="margin-right: 10px"></vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table border align="center" show-overflow resizable keep-source ref="xTable" :highlight-hover-row="true"
        :auto-resize="true" :height="tableHeight" :loading="loading" :data="tableData" :scroll-y="{ gt: -1 }"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }" :export-config="tableExport" @cell-dblclick="editEvent">
        <!-- <vxe-table-column type="checkbox" width="40" fixed="left"></vxe-table-column> -->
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
        <vxe-table-column field="EVENT_USER" :title="$t('tb_strip_sum_eventUser')" width="120"></vxe-table-column>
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
        ]" @page-change="handlePageChange" style="background: #fff">
      </vxe-pager>
    </el-footer>
    <!-- Strip履历弹框 -->
    <stripmap-hist-model ref="stripMapHistModel" :modalWidth="modalwidth" :modalHeight="modalheight" :ww="ww"
      :gap="gap"></stripmap-hist-model>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index.vue"
import eqpModel from "@/component/select/eqpModel/index.vue"
import eqpId from "@/component/select/eqpId/index.vue"
import stripMapHistModel from "@/component/VStripHistModal.vue";
export default {
  name: "stripMapModifyRecords",
  data() {
    return {
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"], // 'xlsx',
      },
      loading: false,
      eqpTypeList: [],
      modelIdList: [],
      eqpIdList: [],
      currPassList: [],
      eventNameList: [],
      formData: {
        EqpType: "",
        ModelId: "",
        EqpId: "",
        lotId: this.GLOBAL.stripMapModifyRecords_lotId,
        StripId: "",
        CurrPass: "",
        EventName: "",
        StartTime: "",
        EndTime: "",
        DateRange: [new Date().getTime() - 3600 * 1000 * 24 * 365, new Date()],
      },
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      submitLoading: false,
      showEdit: false,
      tableHeight: "100%",
      formItems: [],
      modalwidth: (screen.width * 2) / 3,
      modalheight: (screen.height * 2) / 3,
      stripList: [],
      eventQueryCondition: {
        enumId: "2DStripModifyEventName",
        defaultFlag: "Label",
      },
      ww: 20,
      gap: 2,
      containerName: undefined,
    };
  },
  components: {
    "stripmap-hist-model": stripMapHistModel,
    "eqp-type": eqpType,
    "eqp-model": eqpModel,
    "eqp-id": eqpId,
  },

  created() {
    this.getStripMapEnumDef();
    this.genListCurrPass();
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.toolbar);
    });
  },
  methods: {
    //设备工站改变触发的事件
    initComboEqpModel(el) {
      this.formData.ModelId = '';
      this.$refs.eqpModel.initComboEqpModel(el);
      this.initComboEqpId()
    },
    //初始化设备
    initComboEqpId() {
      this.formData.EqpId = "";
      this.$refs.eqpId.initComboEqpId(this.formData.EqpType, this.formData.ModelId);
    },

    //获取枚举表中的strip的事件名称
    getStripMapEnumDef() {
      let that = this;
      this.eventNameList = [];
      // this.eventNameList.push({ value: "", label: "ALL" });
      this.$api.StripMap.GetStripMapEnumDef(
        this.eventQueryCondition.enumId,
        this.eventQueryCondition.defaultFlag
      )
        .then((result) => {
          result.data.map((item) => {
            this.eventNameList.push({
              value: item.ENUM_VAL,
              label: item.ENUM_VAL,
            });
          });
        })
        .catch(function (error) {
          console.log(error);
          that.$show.openFailed(error.statusText);
        });
    },
    //获取当前工步
    genListCurrPass() {
      this.genSeq(30);
      this.currPassList.unshift({ value: "", label: "ALL" });
    },
    //抽出来的获取工步的公用方法
    genSeq(n) {
      if (n < 0) return;
      if (n === 0) return;
      this.currPassList.unshift({ value: n, label: n });
      this.genSeq(n - 1);
    },
    //根据查询条件查询满足条件的strip履历
    queryStripMapModifyRecords() {
      const _this = this;
      let start = (_this.tablePage.currentPage - 1) * _this.tablePage.pageSize;
      let fDate = new Date(_this.formData.DateRange[0]);
      var fDateStr = fDate.Format("yyyy-MM-dd hh:mm:ss");
      let tDate = new Date(this.formData.DateRange[1]);
      var tDateStr = tDate.Format("yyyy-MM-dd hh:mm:ss");
      var parm = {
        STRIP_ID: _this.formData.StripId,
        LOT_ID: _this.formData.lotId,
        EQP_TYPE: _this.formData.EqpType,
        MODEL_ID: _this.formData.ModelId,
        EQP_ID: _this.formData.EqpId,
        CURR_PASS: _this.formData.CurrPass,
        EVENT_TIME_START: fDateStr, //'202002010800000000',//this.formData.DateRange[0],
        EVENT_TIME_END: tDateStr, //'202012140800000000',//this.formData.DateRange[1],
        EVENT_NAME: _this.formData.EventName,
        START: start,
        PAGE_SIZE: _this.tablePage.pageSize,
        CURR_PAGE: _this.tablePage.currentPage,
      };
      _this.tableData = [];
      _this.$api.StripMap.QueryStripHistModifyRecords(parm)
        .then((res) => {
          if (res.data && res.data.list?.length > 0) {
            _this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (res.data.list?.length == 0) {
            _this.$show.not_find_data();
          }
          _this.tableData = res.data.list;
          _this.tablePage.totalResult = res.data.recordsTotal;
        })
        .catch(function (error) {
          console.log(error);
          _this.$show.openFailed(error);
          _this.loading = false;
        });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.queryStripMapModifyRecords();
    },
    // 弹框编辑
    async editEvent({ row }) {
      let parm = {
        STRIP_ID: row.STRIP_ID,
        LOT_ID: row.LOT_ID,
      };
      this.$refs.stripMapHistModel.showModel(parm);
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

.dialog-strip {
  width: 100%;
  height: calc(100% - 50px);
  max-height: max-content;
  overflow: scroll;
  background-color: #cccccc;
}

/deep/ .strip-base-list .vxe-table--body-wrapper {
  overflow-y: auto;
  overflow-x: hidden !important;
}
</style>
