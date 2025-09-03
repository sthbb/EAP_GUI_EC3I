<template>
  <div style="height: 100%">
    <el-container class="content">
      <!-- 重复报警锁机管理 -->
      <el-header height="auto">
        <vxe-form ref="searchForm" :data="searchForm">
          <el-row>
            <vxe-form-item :title="$t('tb_eqplv_facid')" field="FAC_ID">
              <template v-slot>
                <fac-id
                  v-model="searchForm.FAC_ID"
                  styleStr="width: 120px"
                  :placeholder="$t('tg_placeholder')"
                  @clear="facIdClear"
                >
                </fac-id>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_menu_eqpstation')" field="EQP_TYPE">
              <template v-slot>
                <eqp-type
                  v-model="searchForm.EQP_TYPE"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                  @change="initComboEqpModel"
                  @clear="eqpTypeClear"
                ></eqp-type>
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
                  @change="modelIdChange"
                  @clear="modelIdClear"
                ></eqp-model>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_approveState')"
              field="APPROVE_STATE"
            >
              <template v-slot>
                <vxe-select
                  v-model="searchForm.APPROVE_STATE"
                  :placeholder="$t('tg_placeholder')"
                  style="width: 100px"
                >
                  <vxe-option
                    v-for="(item, index) in allApproveState"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template> </vxe-form-item
          ></el-row>
          <el-row>
            <vxe-form-item :title="$t('tb_alarm_id')" field="ALARM_ID">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ALARM_ID"
                  :placeholder="$t('tg_placeholder_input')"
                  style="width: 120px"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_alarm_desc')" field="ALARM_TEXT">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ALARM_TEXT"
                  :placeholder="$t('tg_placeholder_input')"
                  style="width: 250px"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item style="float: right">
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
            </vxe-form-item>
          </el-row>
        </vxe-form>
      </el-header>
      <el-main style="height: 100%">
        <el-row style="height: 50%" v-if="approveShow">
          <el-container>
            <el-header style="height: 50px">
              <vxe-toolbar
                ref="xSpecToolbar"
                custom
                perfect
                style="padding: 0 5px; background: #ff55600"
              >
                <template v-slot:buttons>
                  <h4>{{ $t("tb_alarm_spec") }}</h4>
                </template>
                <template v-slot:tools style="float: left">
                  <vxe-button
                    @click="switchEvent(false)"
                    v-show="approveShow"
                    style="margin-right: 10px"
                  >
                    {{ $t("tb_hide_alarm_spec") }}
                  </vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main style="height: 100%">
              <vxe-table
                border
                show-overflow
                resizable
                keep-source
                auto-resize
                highlight-current-row
                ref="xAlarmSpec"
                height="100%"
                :data="alarmSpecData"
                @cell-dblclick="dbClick"
              >
                <vxe-table-column
                  align="center"
                  width="120"
                  field="EQP_ID"
                  :title="$t('frm_item_eqpId')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  width="120"
                  field="ALARM_ID"
                  :title="$t('tb_alarm_id')"
                ></vxe-table-column>
                <vxe-table-column
                  min-width="300"
                  field="ALARM_TEXT"
                  :title="$t('tb_alarm_desc')"
                ></vxe-table-column>
                <vxe-table-column
                  min-width="50"
                  align="center"
                  field="ALARM_LEVEL"
                  :title="$t('tb_alarm_level')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="120"
                  field="ALARM_CLEAR_CODE"
                  :title="$t('tb_menu_Alarmclearcode')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  width="100"
                  field="EDIT_USER"
                  :title="$t('tb_menu_Edituser')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  width="160"
                  field="EDIT_TIME"
                  :title="$t('tb_menu_edittime')"
                >
                </vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer style="height: 50px">
              <vxe-pager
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
                style="background: #fff"
                @page-change="handlePageChange1"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
        </el-row>
        <el-row style="height: 50%" v-if="approveShow">
          <el-container>
            <el-header style="height: 50px">
              <vxe-toolbar
                ref="xApproveToolbar"
                custom
                perfect
                style="padding: 0 5px"
              >
                <template v-slot:buttons>
                  <h4>{{ $t("tb_alarm_spec_approve") }}</h4>
                </template>
                <template v-slot:tools style="float: left">
                  <vxe-button
                    @click="switchEvent(true)"
                    v-show="!approveShow"
                    style="margin-right: 10px"
                  >
                    {{ $t("tb_show_alarm_spec") }}
                  </vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main style="height: 100%">
              <vxe-table
                height="100%"
                border
                show-overflow
                resizable
                keep-source
                auto-resize
                highlight-current-row
                ref="xAlarmSpecApprove"
                :data="alarmSpecApproveData"
                :edit-config="{
                  trigger: 'manual',
                  mode: 'row',
                  showStatus: true,
                  autoClear: false,
                }"
              >
                <vxe-table-column
                  align="center"
                  min-width="100px"
                  field="EQP_ID"
                  :title="$t('frm_item_eqpId')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="120px"
                  field="ALARM_ID"
                  :title="$t('tb_alarm_id')"
                ></vxe-table-column>
                <vxe-table-column
                  min-width="250px"
                  field="ALARM_TEXT"
                  :title="$t('tb_alarm_desc')"
                ></vxe-table-column>
                <vxe-table-column
                  min-width="80"
                  field="ALARM_LEVEL"
                  align="center"
                  :title="$t('tb_alarm_level')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="120"
                  field="ALARM_CLEAR_CODE"
                  :title="$t('tb_menu_Alarmclearcode')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="140"
                  field="REPEAT_TIME"
                  :title="$t('tb_time_period')"
                  :edit-render="{
                    name: 'input',
                    attrs: { type: 'number', min: 0 },
                  }"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="140"
                  field="REPEAT_UNIT"
                  :title="$t('Unit')"
                  :edit-render="{ name: '$select', options: ClassList }"
                >
                </vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-
                  width="100"
                  field="REPEAT_COUNT"
                  :title="$t('tb_count')"
                  :edit-render="{
                    name: 'input',
                    attrs: { type: 'number', min: 0 },
                  }"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="140"
                  field="REPEAT_ACTION"
                  :title="$t('tb_lock_action')"
                  :edit-render="{ name: '$select', options: actionList }"
                >
                </vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="100"
                  field="ALARM_VER"
                  :title="$t('tb_ewi_ver')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="100"
                  field="APPROVE_STATE"
                  :title="$t('frm_item_approveState')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="100"
                  field="BPM_PROC_ID"
                  :title="$t('process_instance')"
                ></vxe-table-column>
                <vxe-table-column
                  :title="$t('a_action')"
                  width="200"
                  show-overflow
                  align="center"
                  fixed="right"
                >
                  <template v-slot="{ row }">
                    <template v-if="$refs.xAlarmSpecApprove.isActiveByRow(row)">
                      <vxe-button
                        type="text"
                        status="primary"
                        icon="fa fa-check"
                        @click="btnSave(row)"
                      ></vxe-button>
                      <vxe-button
                        type="text"
                        status="danger"
                        icon="fa fa-remove"
                        @click="btnCancel(row)"
                      ></vxe-button>
                    </template>
                    <template v-else>
                      <vxe-button
                        icon="fa fa-eye"
                        type="text"
                        status="primary"
                        :title="$t('tb_check_details')"
                        @click="btnCheck(row)"
                      >
                      </vxe-button>
                      <template v-if="(row.APPROVE_STATE == 'A' && !row.BPM_PROC_ID) || row.APPROVE_STATE == 'N'">
                        <vxe-button
                          icon="fa fa-play-circle-o" 
                          title="发起审批" 
                          type="text" 
                          status="primary"
                          @click="createBpmProcess(row)">
                        </vxe-button>
                      </template>
                      <template v-else>
                        <vxe-button
                          icon="fa fa-play-circle-o" 
                          title="发起审批" 
                          type="text" 
                          disabled>
                        </vxe-button>
                      </template>
                      <!-- <vxe-button
                        v-if="row.APPROVE_STATE !== 'N'"
                        icon="fa fa-cogs"
                        type="text"
                        status="success"
                        :title="$t('btn_approve')"
                        @click="btnApprove(row)"
                      ></vxe-button> -->
                      <template v-if="!!row.BPM_PROC_ID">
                        <vxe-button 
                          type="text" 
                          icon="fa fa-connectdevelop" 
                          status="primary" 
                          :title="$t('tb_check_details')" 
                          @click="detailEvent(row.BPM_PROC_ID)">
                        </vxe-button>
                      </template>
                      <template v-else>
                        <vxe-button icon="fa fa-connectdevelop" :title="$t('tb_check_details')" type="text" disabled></vxe-button>            
                      </template>
                      <vxe-button
                        icon="fa fa-trash"
                        type="text"
                        status="warning"
                        :title="$t('btn_del')"
                        @click="btnDelete(row)"
                      >
                      </vxe-button>
                    </template>
                  </template>
                </vxe-table-column> </vxe-table
            ></el-main>
            <el-footer style="height: 48px">
              <vxe-pager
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
                style="background: #fff"
                @page-change="handlePageChange2"
              >
              </vxe-pager
            ></el-footer>
          </el-container>
        </el-row>
        <el-row style="height: 100%" v-else>
          <el-container>
            <el-header style="height: 50px">
              <vxe-toolbar
                ref="xApproveToolbar"
                custom
                perfect
                style="padding: 0 5px"
              >
                <template v-slot:buttons>
                  <h4>{{ $t("tb_alarm_spec_approve") }}</h4>
                </template>
                <template v-slot:tools style="float: left">
                  <vxe-button
                    @click="switchEvent(true)"
                    v-show="!approveShow"
                    style="margin-right: 10px"
                  >
                    {{ $t("tb_show_alarm_spec") }}
                  </vxe-button>
                </template>
              </vxe-toolbar>
            </el-header>
            <el-main style="height: 100%">
              <vxe-table
                height="100%"
                border
                show-overflow
                resizable
                keep-source
                auto-resize
                highlight-current-row
                ref="xAlarmSpecApprove"
                :data="alarmSpecApproveData"
                :edit-config="{
                  trigger: 'manual',
                  mode: 'row',
                  showStatus: true,
                  autoClear: false,
                }"
              >
                <vxe-table-column
                  align="center"
                  min-width="100px"
                  field="EQP_ID"
                  :title="$t('frm_item_eqpId')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="120px"
                  field="ALARM_ID"
                  :title="$t('tb_alarm_id')"
                ></vxe-table-column>
                <vxe-table-column
                  min-width="250px"
                  field="ALARM_TEXT"
                  :title="$t('tb_alarm_desc')"
                ></vxe-table-column>
                <vxe-table-column
                  min-width="80"
                  field="ALARM_LEVEL"
                  align="center"
                  :title="$t('tb_alarm_level')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="120"
                  field="ALARM_CLEAR_CODE"
                  :title="$t('tb_menu_Alarmclearcode')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="140"
                  field="REPEAT_TIME"
                  :title="$t('tb_time_period')"
                  :edit-render="{
                    name: 'input',
                    attrs: { type: 'number', min: 0 },
                  }"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="140"
                  field="REPEAT_UNIT"
                  :title="$t('Unit')"
                  :edit-render="{ name: '$select', options: ClassList }"
                >
                </vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-
                  width="100"
                  field="REPEAT_COUNT"
                  :title="$t('tb_count')"
                  :edit-render="{
                    name: 'input',
                    attrs: { type: 'number', min: 0 },
                  }"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="140"
                  field="REPEAT_ACTION"
                  :title="$t('tb_lock_action')"
                  :edit-render="{ name: '$select', options: actionList }"
                >
                </vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="100"
                  field="ALARM_VER"
                  :title="$t('tb_ewi_ver')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="100"
                  field="APPROVE_STATE"
                  :title="$t('frm_item_approveState')"
                ></vxe-table-column>
                <vxe-table-column
                  align="center"
                  min-width="100"
                  field="BPM_PROC_ID"
                  :title="$t('process_instance')"
                ></vxe-table-column>
                <vxe-table-column
                  :title="$t('a_action')"
                  width="200"
                  show-overflow
                  align="center"
                  fixed="right"
                >
                  <template v-slot="{ row }">
                    <template v-if="$refs.xAlarmSpecApprove.isActiveByRow(row)">
                      <vxe-button type="text" status="primary" icon="fa fa-check" @click="btnSave(row)"></vxe-button>
                      <vxe-button type="text" status="danger" icon="fa fa-remove" @click="btnCancel(row)"></vxe-button>
                    </template>
                    <template v-else>
                      <vxe-button
                        icon="fa fa-eye"
                        type="text"
                        status="primary"
                        :title="$t('tb_check_details')"
                        @click="btnCheck(row)">
                      </vxe-button>
                      <template v-if="(row.APPROVE_STATE == 'A' && !row.BPM_PROC_ID) || row.APPROVE_STATE == 'N'">
                        <vxe-button
                          icon="fa fa-play-circle-o" 
                          title="发起审批" 
                          type="text" 
                          status="primary"
                          @click="createBpmProcess(row)">
                        </vxe-button>
                      </template>
                      <template v-else>
                        <vxe-button
                          icon="fa fa-play-circle-o" 
                          title="发起审批" 
                          type="text" 
                          disabled>
                        </vxe-button>
                      </template>
                      <!-- <vxe-button
                        v-if="row.APPROVE_STATE !== 'N'"
                        icon="fa fa-cogs"
                        type="text"
                        status="success"
                        :title="$t('btn_approve')"
                        @click="btnApprove(row)"
                      ></vxe-button> -->
                      <template v-if="!!row.BPM_PROC_ID">
                        <vxe-button 
                          type="text" 
                          icon="fa fa-connectdevelop" 
                          status="primary"
                          :title="$t('tb_check_details')" 
                          @click="detailEvent(row.BPM_PROC_ID)">
                        </vxe-button>
                      </template>
                      <template v-else>
                        <vxe-button icon="fa fa-connectdevelop" :title="$t('tb_check_details')" type="text" disabled></vxe-button>            
                      </template>
                      <vxe-button
                        icon="fa fa-trash"
                        type="text"
                        status="warning"
                        :title="$t('btn_del')"
                        @click="btnDelete(row)">
                      </vxe-button>
                    </template>
                  </template>
                </vxe-table-column> 
              </vxe-table>
            </el-main>
            <el-footer style="height: 48px">
              <vxe-pager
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
                style="background: #fff"
                @page-change="handlePageChange2"
              >
              </vxe-pager
            ></el-footer>
          </el-container>
        </el-row>
      </el-main>
    </el-container>
    <vxe-modal
      v-model="modalShow"
      :title="modalTitle"
      width="680"
      height="630"
      resize
      show-close
      :overflow="true"
      :lock-view="false"
      :lock-scroll="false"
      :show-zoom="false"
      destroy-on-close
    >
      <template v-slot:default>
        <alarmRepeatApprove :dataForm="selectRow" @approveAlarm="approveAlarm">
        </alarmRepeatApprove>
      </template>
    </vxe-modal>
    <vxe-modal class="def-vxe-modal" ref="myModelTrace" v-model="showModelTrace"
        type="alert"
        :title="$t('btn_trace_proc')"
        width="1024"
        height="570"
        destroy-on-close
        :esc-closable="true"
        :showFooter="true"
        :loading="submitLoading"
        :before-hide-method="beforeHideMethod"
        :confirm-button-text="$t('btn_close')">
      <template v-solt:default> 
        <bpm-select ref="bpmSelectComp" :processId="processId"></bpm-select> 
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import bpmSelect from "@/views/bpm/threeAuditSelect";
import fac from "@/component/select/facID/index.vue";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import alarmRepeatApprove from "./alarmRepeatApprove.vue";
export default {
  components: {
    facId: fac,
    eqpType: eqpType,
    eqpModel: eqpModel,
    alarmRepeatApprove: alarmRepeatApprove,
    'bpm-select': bpmSelect
  },
  created() {
    this.$nextTick(() => {
    const xAlarmSpec = this.$refs.xAlarmSpec;
    const xAlarmSpecApprove = this.$refs.xAlarmSpecApprove;
    xAlarmSpec.connect(this.$refs.xSpecToolbar);
    xAlarmSpecApprove.connect(this.$refs.xApproveToolbar);
    })
  },
  data() {
    return {
      loading: false,
      submitLoading: false,
      preventEvent: false,
      showModelTrace: false,
      processId: '',
      searchForm: {
        FAC_ID: this.GLOBAL.lockRepeat_facId,
        EQP_TYPE: this.GLOBAL.lockRemove_EqpType,
        MODEL_ID: this.GLOBAL.lockRemove_ModleId,
        ALARM_ID: "",
        ALARM_TEXT: "",
        APPROVE_STATE: "",
      },
      allApproveState: [
        { id: "A", value: "A", label: "A" },
        { id: "O1", value: "O1", label: "O1" },
        { id: "Y", value: "Y", label: "Y" },
        { id: "N", value: "N", label: "N" },
      ],
      actionList: [
        { id: "Notify", label: "Notify", value: "Notify" },
        { id: "Send Email", label: "Send Email", value: "Send Email" },
        { id: "Stop Eqp", label: "Stop Eqp", value: "Stop Eqp" },
        { id: "Hold Lot", label: "Hold Lot", value: "Hold Lot" },
      ],
      ClassList: [
        { id: "Shift", label: "Shift", value: "Shift" },
        { id: "Min", label: "Min", value: "Min" },
        { id: "Hour", label: "Hour", value: "Hour" },
      ],
      approveShow: true,
      alarmSpecData: undefined,
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      alarmSpecApproveData: undefined,
      tablePage2: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      modalShow: false,
      modalTitle: "",
      selectRow: {},
    };
  },
  methods: {
    initComboEqpType() {},
    facIdClear() {
      this.searchForm.EQP_TYPE = undefined;
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.ALARM_ID = undefined;
      this.searchForm.ALARM_TEXT = undefined;
      this.searchForm.APPROVE_STATE = undefined;
    },
    //设备工站改变事件
    initComboEqpModel() {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.ALARM_ID = undefined;
      this.searchForm.ALARM_TEXT = undefined;
      this.searchForm.APPROVE_STATE = undefined;
      this.modelIdClear();
    },
    //设备型号改变事件
    modelIdChange() {},
    //设备型号清空
    modelIdClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
      this.searchForm.ALARM_ID = undefined;
      this.searchForm.ALARM_TEXT = undefined;
      this.searchForm.APPROVE_STATE = undefined;
    },
    searchEvent() {
      if (!this.searchForm.FAC_ID) {
        this.$XModal.message({
          message: this.$t("please_choose_factory"),
          status: "warning",
        });
        return;
      }
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }
      this.getInfoFromAlarmSpec();
      this.getInfoFromAlarmLockconfig();
    },
    async getInfoFromAlarmSpec() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      let alarmId = this.searchForm.ALARM_ID ?? "";
      let alarmText = this.searchForm.ALARM_TEXT ?? "";
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      await this.$api.Ept.getInfoFromAlarmSpec(
        modelId,
        alarmId,
        alarmText,
        pageStart,
        pageEnd
      ).then((res) => {
        this.alarmSpecData = res.data.Data;
        this.tablePage1.totalResult = res.data.Total;
        this.loading = false;
      });
    },
    async getInfoFromAlarmLockconfig() {
      let modelId = this.searchForm.MODEL_ID ?? "";
      let alarmId = this.searchForm.ALARM_ID ?? "";
      let alarmText = this.searchForm.ALARM_TEXT ?? "";
      let approveState = this.searchForm.APPROVE_STATE??""

      let currentPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      await this.$api.Ept.GetInfoFromAlarmLockconfig(
        modelId,
        alarmId,
        alarmText,
        approveState,
        pageStart,
        pageEnd
      ).then((res) => {
        if (res.data.IsOk === true) this.alarmSpecApproveData = res.data.Data;
        this.tablePage2.totalResult = res.data.Total;
        this.loading = false;
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getInfoFromAlarmSpec();
    },
    handlePageChange2({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      this.getInfoFromAlarmLockconfig();
    },
    dbClick({ row }) {
      const xTable = this.$refs.xAlarmSpecApprove;
      xTable
        .createRow({
          ALARM_ID: row.ALARM_ID,
          EQP_ID: row.EQP_ID,
          ALARM_LEVEL: row.ALARM_LEVEL,
          ALARM_CLEAR_CODE: row.ALARM_CLEAR_CODE,
          ALARM_TEXT: row.ALARM_TEXT,
          REPEAT_TIME: row.REPEAT_TIME,
          REPEAT_COUNT: row.REPEAT_COUNT,
          REPEAT_ACTION: row.REPEAT_ACTION,
          REPEAT_UNIT: row.EQP_ID,
          APPROVE_STATE: "A",
        })
        .then((newRow) => {
          // 插入到第一行
          this.alarmSpecApproveData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    btnSave(row) {
      let param = {
        ALARM_ID: row.ALARM_ID,
        MODEL_ID: this.searchForm.MODEL_ID,
        EQP_ID: row.EQP_ID,
        ALARM_LEVEL: row.ALARM_LEVEL,
        ALARM_TEXT: row.ALARM_TEXT,
        ALARM_CLEAR_CODE: row.ALARM_CLEAR_CODE,
        REPEAT_TIME: row.REPEAT_TIME,
        REPEAT_COUNT: row.REPEAT_COUNT,
        REPEAT_ACTION: row.REPEAT_ACTION,
        NOTIFY_EMAIL: row.NOTIFY_EMAIL,
        REPEAT_UNIT: row.REPEAT_UNIT,
        APPROVE_STATE: "A",
      };
      this.$refs.xAlarmSpecApprove.clearActived().then(() => {
        this.$api.Ept.insertInfoFromAlarmLockconfig(param)
          .then((res) => {
            if (res.data.IsOk === true) {
              this.$show.saveSuccess();              
            } else {
              this.$show.savefailed();
            }
            this.getInfoFromAlarmLockconfig();
          })
          .catch((e) => {
            this.$show.savefailed();
          });
      });
    },
    btnCancel(row) {
      const tableData = this.$refs.xAlarmSpecApprove;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.remove(row);
        this.alarmSpecApproveData.shift(row);
      });
    },
    async btnCheck(row) {
      let xModalData = await this.getAllInfoAlarmLockconfig(row) 
      if (xModalData === {}) {
        return;
      }
      xModalData["isCheck"] = true;
      this.selectRow = xModalData;
      this.modalTitle = this.$t("tb_check_details");
      this.modalShow = true;
     
      //查询审批详细信息
      const wfDict = await this.getApproveInfoGroupByNode(row['BPM_PROC_ID'])
      if(!!wfDict){ 
        Object.keys(wfDict)
              .map((wfNodeId,index)=>{
                let approveArr = this.$utils.toArray(wfDict[wfNodeId])    
                let approveUserStr = approveArr.map(item=>{ return item['HANDLER_NAME']; }).join(',')       
                let lastFinishTime = approveArr.map(item=>{ return item['FINISH_TIME']; })
                                            //排序后的数组中第一个元素是最早的时间，最后一个元素是最新的时间
                                            .sort((a, b) => { return new Date(a) - new Date(b); })
                                            //返回只包含最后一个元素的新数组
                                            .slice(-1)[0];
                switch(index){
                  case 0:
                    this.$set(xModalData,'FIRST_AUDIT_USER',approveUserStr)
                    this.$set(xModalData,'FIRST_AUDIT_TIME',lastFinishTime)
                    break;
                  case 1:
                    this.$set(xModalData,'SECOND_AUDIT_USER',approveUserStr)
                    this.$set(xModalData,'SECOND_AUDIT_TIME',lastFinishTime)
                    break;
                }
              })
      }
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    },
    createBpmProcess(row){
      let facId = this.searchForm.FAC_ID??''
      let eqpType = this.searchForm.EQP_TYPE??''
      let modelId = this.searchForm.MODEL_ID??''
      return new Promise((resolve) => {
        this.$api.bpm.getProcessBindList('AlarmRepeat', '', facId, eqpType, modelId)
            .then((res) => {
              if(!res.data.IsOk){            
                this.$show.openWarning(res.data.Msg)
                return;
              } 
              const bpmConfig = res.data.List[0]
              if(!bpmConfig){
                this.$show.openWarning('请先绑定流程！')
                return;
              }
              this.$api.bpm.createBpmProcess(row,bpmConfig,'AlarmRepeat').then((res) => {
                if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
                }
                this.$show.execSuccess()
                this.searchEvent()        
              })
              resolve()
            }) 
            
      })
    },
    detailEvent(processId){
      this.processId = processId
      this.showModelTrace = true
    },
    getApproveInfoGroupByNode(processId) { 
      if(!processId){
        return;
      }
      this.loading = true
      return new Promise((resolve) => {
        this.$api.bpm.getApproveInfoGroupByNode(processId).then((res) => {
          this.loading = false
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          resolve(res.data.Dict)
        }) 
      })
    },
    btnApprove(row) {
      this.getAllInfoAlarmLockconfig(row).then((res) => {
        if (res === {}) {
          return;
        }
        res["isCheck"] = false;
        this.modalTitle = this.$t("btn_approve");
        this.selectRow = res;
        this.modalShow = true;
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_del_data")).then((type) => {
        if (type === "confirm") {
          row["EQP_TYPE"] = this.searchForm.EQP_TYPE;
          row["FAC_ID"] = this.searchForm.FAC_ID;
          row["MODEL_ID"] = this.searchForm.MODEL_ID;
          this.$api.Ept.deleteAlarmLockconfig(row)
            .then((res) => {
              if (res.data.Msg === true) {
                this.getInfoFromAlarmLockconfig();
                this.$XModal.message({
                  message: this.$t("tb_operation_success"),
                  status: "success",
                });
                
              } else {
                if (res.data.IsOk === false) {
                  this.$XModal.message({
                    message: this.$t("tb_permission_insufficient"),
                    status: "warning",
                  });
                }
              }
            })
            .catch((e) => {
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      });
    },
    //获取详细信息
    async getAllInfoAlarmLockconfig(row) {
      let modelId = row.MODEL_ID;
      let alarmId = row.ALARM_ID;
      let eqpId = row.EQP_ID;
      let alarmVer = row.ALARM_VER;
      let data = {};

      let res = await this.$api.Ept.getAllInfoAlarmLockconfig(
        modelId,
        alarmId,
        eqpId,
        alarmVer
      );
      if (res.data.IsOk === true) {
        console.log(res.data.Data);
        data = res.data.Data;
        data["EQP_TYPE"] = this.searchForm.EQP_TYPE;
        data["FAC_ID"] = this.searchForm.FAC_ID;
      } else {
        this.$XModal.message({
          message: this.$t("tb_status_expired"),
          status: "warning",
        });
        return {};
      }
      console.log(data, "data");
      return data;
    },
    approveAlarm(val) {
      console.log(val);
      this.$api.Ept.updataAlarmLockconfig(val).then((res) => {
        if (res.data.IsOk) {
          this.$XModal.message({
            message: this.$t("tb_audit_success"),
            status: "success",
          });
          this.getInfoFromAlarmLockconfig();
        } else {
          if (res.data.Msg === "当前状态已过期，请刷新界面!") {
            this.$XModal.message({
              message: this.$t("tb_status_expired "),
              status: "warning",
            });
          } else {
            this.$XModal.message({
              message: this.$t("tb_permission_insufficient"),
              status: "warning",
            });
          }
        }
        this.modalShow = false;
      });
    },
    switchEvent(isShowAlarmSpec){
      this.approveShow = isShowAlarmSpec
      this.loading = true
      return new Promise((resolve) =>{  
        setTimeout(()=>{
          if(!!isShowAlarmSpec){
            let xAlarmSpecApprove = this.$refs.xAlarmSpecApprove
            let xAlarmSpec = this.$refs.xAlarmSpec
            xAlarmSpecApprove.connect(this.$refs.xApproveToolbar)
            xAlarmSpec.connect(this.$refs.xSpecToolbar)          
          }else{
            let xAlarmSpecApprove = this.$refs.xAlarmSpecApprove
            xAlarmSpecApprove.connect(this.$refs.xApproveToolbar)        
          }       
          this.loading = false
        },300)        
        resolve(this.loading)
      })      
    }
  },
};
</script>

<style scoped lang="scss">
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>