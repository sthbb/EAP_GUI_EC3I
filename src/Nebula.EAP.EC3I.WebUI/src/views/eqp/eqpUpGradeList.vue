<template>
  <!-- 设备版本管理 -->
  <el-container class="content">
    <el-header height="100px" style="background: #fff; padding: 0 5px">
      <vxe-form ref="searchForm" :data="searchForm">
        <el-col>
          <el-row>
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
              <template v-slot>
                <!-- 该组件不能替换，数据特殊 -->
                <vxe-select
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  @change="initComboModelId"
                  clearable
                  style="width: 120px"
                  size="mini"
                >
                  <vxe-option
                    v-for="(item, index) in eqpTypeList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
              <template v-slot>
                <eqp-model
                  ref="eqpModel"
                  v-model="searchForm.MODEL_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                  @change="initComboEqpId"
                ></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
              <template v-slot>
                <eqp-id
                  ref="eqpId"
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                  @change="initSoftVersionsList"
                ></eqp-id>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_soft_version')" field="SOFT_VERSION">
              <template v-slot>
                <vxe-select
                  v-model="searchForm.SOFT_VERSION"
                  :placeholder="$t('tg_placeholder')"
                  style="width: 100px"
                  size="mini"
                >
                  <vxe-option
                    v-for="(item, index) in softVersionsList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
            </vxe-form-item>
          </el-row>
          <el-row>
            <vxe-form-item
              :title="$t('tb_upgrade_desc')"
              field="EQP_UPGRADE_DESC"
            >
              <template v-slot>
                <vxe-input
                  size="mini"
                  v-model="searchForm.EQP_UPGRADE_DESC"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item>
              <vxe-button
                @click="batchSubmitEvent"
                icon="fa fa-download"
                square
                >{{ $t("tb_batch_updates") }}</vxe-button
              >
            </vxe-form-item></el-row
          >
        </el-col>
      </vxe-form>
    </el-header>
    <el-main style="padding: 0px">
      <el-col>
        <el-row
          ><vxe-table
            resizable
            size="mini"
            align="center"
            :height="height"
            ref="xTable1"
            border
            :highlight-hover-row="true"
            show-overflow
            style="cursor: pointer"
            keep-source
            :data="tableData1"
            :edit-config="{
              trigger: 'manual',
              mode: 'row',
            }"
          >
            >
            <vxe-table-column
              type="checkbox"
              width="40"
              align="center"
              fixed="left"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="SOFT_VERSION"
              :title="$t('tb_version')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_UPGRADE_DESC"
              :title="$t('tb_upgrade_desc')"
              min-width="200"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="APPROVESTATE"
              :title="$t('frm_item_approveState')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_USER"
              :title="$t('tb_wafer_history_eventUser')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_NAME"
              :title="$t('tb_wafer_history_eventName')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_TIME"
              :title="$t('tb_wafer_history_eventTime')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column :title="$t('a_action')" width="140">
              <template slot-scope="scope">
                <template v-if="$refs.xTable1.isActiveByRow(scope.row)">
                  <vxe-button
                    status="success"
                    icon="fa fa-check"
                    @click="btnSave(scope.row)"
                  ></vxe-button>
                  <vxe-button
                    status="danger"
                    icon="fa fa-remove"
                    @click="btnCancel(scope.row)"
                  ></vxe-button>
                </template>
                <template v-else>
                  <vxe-button
                    icon="fa fa-cogs"
                    type="text"
                    status="success"
                    :title="$t('btn_approve')"
                    @click="btnApprove(scope.row)"
                  ></vxe-button>
                  <vxe-button
                    icon="fa fa-lock"
                    type="text"
                    status="warning"
                    :title="$t('btn_recipe_setting_lock')"
                    @click="btnLock(scope.row)"
                  >
                  </vxe-button>
                </template>
              </template>
            </vxe-table-column>
          </vxe-table>
          <vxe-pager
            :loading="loading"
            :current-page="tablePage1.currentPage"
            :page-size="tablePage1.pageSize"
            :total="tablePage1.totalResult"
            :layouts="[
              'PrevPage',
              'JumpNumber',
              'NextPage',
              'FullJump',
              'Sizes',
              'Total',
            ]"
            @page-change="handlePageChange1"
          >
          </vxe-pager
        ></el-row>
        <el-row
          ><vxe-table
            resizable
            size="mini"
            align="center"
            :height="height"
            ref="xTable2"
            border
            :highlight-hover-row="true"
            show-overflow
            style="cursor: pointer"
            keep-source
            :data="tableData2"
          >
            <vxe-table-column
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="SOFT_VERSION"
              :title="$t('tb_version')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_UPGRADE_DESC"
              :title="$t('tb_upgrade_desc')"
              min-width="200"
            ></vxe-table-column>
            <vxe-table-column
              field="APPROVE_STATE"
              :title="$t('frm_item_approveState')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_USER"
              :title="$t('tb_wafer_history_eventUser')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_NAME"
              :title="$t('tb_wafer_history_eventName')"
              width="140"
            ></vxe-table-column>
            <vxe-table-column
              field="EVENT_TIME"
              :title="$t('tb_wafer_history_eventTime')"
              width="140"
            ></vxe-table-column>
          </vxe-table>
          <vxe-pager
            :loading="loading"
            :current-page="tablePage2.currentPage"
            :page-size="tablePage2.pageSize"
            :total="tablePage2.totalResult"
            :layouts="[
              'PrevPage',
              'JumpNumber',
              'NextPage',
              'FullJump',
              'Sizes',
              'Total',
            ]"
            @page-change="handlePageChange2"
          >
          </vxe-pager
        ></el-row>
      </el-col>
    </el-main>
  </el-container>
</template>

<script>
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
export default {
  components: {
    eqpId: eqpId,
    eqpModel: eqpModel,
  },
  data() {
    return {
      searchForm: {
        EQP_ID: "",
        MODEL_ID: "",
        EQP_TYPE: "",
        EQP_UPGRADE_DESC: "",
        SOFT_VERSION: "",
      },
      eqpTypeList: [],
      softVersionsList: [],
      loading: false,
      tableData1: [],
      tableData2: [],
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      height: (window.innerHeight - 100) * 0.5 - 120 + "px",
      eventName: undefined,
    };
  },
  created() {
    this.initComboEqpType();
  },
  methods: {
    //初始化设备工站
    initComboEqpType() {
      this.$api.eqpManagement.GetPartEqpStation().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.EQP_TYPE,
            value: item.EQP_TYPE,
            label: item.EQP_TYPE,
          };
        });
      });
    },
    //初始化设备类型
    initComboModelId() {
      this.$refs.eqpModel.eqpModelList = [];
      this.$refs.eqpId.eqpIdList = [];
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.EQP_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },
    //初始化设备
    initComboEqpId() {
      this.$refs.eqpId.initComboEqpId(
        this.searchForm.EQP_TYPE,
        this.searchForm.MODEL_ID
      );
      this.initSoftVersionsList()
    },
    //初始化 待审版本
    initSoftVersionsList() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      this.$api.eqpManagement.GetPartSoftVersion(modelId, eqpId).then((res) => {
        this.softVersionsList = res.data.map((item) => {
          return {
            id: item.SOFT_VERSION,
            value: item.SOFT_VERSION,
            label: item.SOFT_VERSION,
          };
        });
      });
    },
    //查询事件
    searchEvent() {
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("rms_tip_equipment_station"),
          status: "warning",
        });
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t("please_choose_epq_num"),
          status: "warning",
        });
        return;
      }
      this.SelectEQPLatestUpgrade();
      this.SelectEQPUpgradeHist();
    },
    //上表数据查询
    async SelectEQPLatestUpgrade() {
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let softVersion = this.searchForm.SOFT_VERSION ?? "";
      const res = await this.$api.eqpManagement.GetEQPLatestUpgrade(
        modelId,
        eqpId,
        softVersion
      );
      //  console.log(res);
      if (res.data.length > 0) {
        this.$show.openSuccess(this.$t("alert_querySuccess"));
        this.tableData1 = res.data.slice(pageStart, pageEnd);
        this.tablePage1.totalResult = res.data.length;
      } else {
        this.tableData1 = [];
        this.tablePage1.totalResult = 0;
        this.$show.not_find_data();
      }
    },
    //下表数据查询
    async SelectEQPUpgradeHist() {
      let currentPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      const res = await this.$api.eqpManagement.GetEQPUpgradeHist(
        modelId,
        eqpId
      );
      if (res.data.length > 0) {
        this.$show.openSuccess(this.$t("alert_querySuccess"));
        this.tableData2 = res.data.slice(pageStart, pageEnd);
        this.tablePage2.totalResult = res.data.length;
      } else {
        this.tableData2 = [];
        this.tablePage2.totalResult = 0;
        this.$show.not_find_data();
      }
    },
    //审核事件
    btnApprove(row) {
      this.$refs.xTable1.setActiveRow(row);
      this.eventName = "APPROVE";
    },
    //锁定事件
    btnLock(row) {
      this.$refs.xTable1.setActiveRow(row);
      this.eventName = "LOCK";
    },
    //保存事件
    async btnSave(row) {
      this.$refs.xTable1.clearActived().then(() => {
        if (!row["EQP_UPGRADE_DESC"]) {
          this.$XModal.message({
            message: this.$t("tb_upgrade_desc_cannot_empty"),
            status: "warning",
          });
          return;
        }
        if (this.eventName === "APPROVE") {
          row["isLock"] = false;
        } else if (this.eventName === "LOCK") {
          row["isLock"] = true;
        }
        this.$api.eqpManagement
          .updateEqpUpgradeHist(row)
          .then(() => {
            this.reload();
            this.eventName = undefined;
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
          });
      });
    },
    //取消事件
    btnCancel(row) {
      this.$refs.xTable1.clearActived().then(() => {
        // 还原行数据
        //this.$refs.xTable1.revertData(row);
        this.tableData1.shift(row);
        this.reload();
      });
    },
    //批量提交事件
    batchSubmitEvent() {
      //判断复选框是否选中数据
      const records = this.$refs.xTable1.getCheckboxRecords();
      console.log("records", records);
      if (records.length == 0) {
        this.$show.openWarning(this.$t("tb_select_recode"));
        return;
      } else {
        if (!this.searchForm.EQP_UPGRADE_DESC) {
          this.$XModal.message({
            message: this.$t("tb_upgrade_desc_cannot_empty"),
            status: "warning",
          });
          return;
        }
        this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
          if (type == "confirm") {
            for (let i = 0; i < records.length; i++) {
              let r = records[i];
              r.EQP_UPGRADE_DESC = this.searchForm.EQP_UPGRADE_DESC;
            }
            this.$api.eqpManagement
              .batchUpdateEqpUpgradeHist(records)
              .then((res) => {
                const { data } = res;
                this.reload();
                if (data.IsOk) {
                  this.$show.openSuccess(data.Msg);
                } else {
                  this.$show.openFailed(data.Msg);
                }
              });
          }
        });
      }
    },
    //上表分页事件
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.SelectEQPLatestUpgrade();
    },
    //下表分页事件
    handlePageChange2({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      this.SelectEQPUpgradeHist();
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable1.clearAll();
      this.SelectEQPLatestUpgrade();
      this.SelectEQPUpgradeHist();
    },
  },
};
</script>

<style>
.vxe-form {
  background-color: transparent;
}

.content {
  font-size: 15px;
  color: #606266;
}
</style>