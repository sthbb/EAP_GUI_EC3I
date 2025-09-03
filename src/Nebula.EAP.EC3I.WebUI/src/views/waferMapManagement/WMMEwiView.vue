<template>
  <div>
    <el-container>
      <el-header style="padding: 5px" height="auto">
        <vxe-form ref="searchForm" style="background: transparent" :data="searchForm">
          <el-row>
            <el-col>
              <vxe-form-item span="2" :title="$t('tb_eqplv_facid')" field="FAC_ID">
                <template v-slot>
                  <fac-id v-model="searchForm.FAC_ID" :placeholder="$t('tg_placeholder')"></fac-id>
                </template>
              </vxe-form-item>
              <vxe-form-item span="2" :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
                <template v-slot>
                  <vxe-select v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')" size="mini">
                    <vxe-option v-for="(item, index) in eqpTypeList" :key="index" :value="item" :label="item"></vxe-option>
                  </vxe-select>
                </template>
              </vxe-form-item>
              <vxe-form-item span="2" :title="$t('colorset_cust')" field="VENDER_ID">
                <template v-slot>
                  <vxe-input size="mini" v-model="searchForm.VENDER_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item span="3" :title="$t('tb_wafermap_type')" field="WAFER_TYPE">
                <template v-slot>
                  <vxe-input size="mini" v-model="searchForm.WAFER_TYPE" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item span="3" :title="$t('frm_item_approveState')" field="EWI_STATE">
                <template v-slot>
                  <vxe-select v-model="searchForm.EWI_STATE" :placeholder="$t('tg_placeholder')" size="mini">
                    <vxe-option v-for="(item, index) in ewiStateList" :key="index" :value="item.value" :label="item.label"></vxe-option>
                  </vxe-select>
                </template>
              </vxe-form-item>
            </el-col>
            <el-col>
              <vxe-form-item span="2" :title="$t('tb_strip_dieTrace_waferType')" field="DIE_TYPE">
                <template v-slot>
                  <vxe-input size="mini" v-model="searchForm.DIE_TYPE" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item span="2" :title="$t('frm_item_strip_trace_column')" field="COLCT">
                <template v-slot>
                  <vxe-input size="mini" v-model="searchForm.COLCT" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item span="2" :title="$t('tb_wafer_history_rowCt')" field="ROWCT">
                <template v-slot>
                  <vxe-input size="mini" v-model="searchForm.ROWCT" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item span="2" :title="$t('tb_fnloc')" field="FNLOC">
                <template v-slot>
                  <vxe-input size="mini" v-model="searchForm.FNLOC" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
              </vxe-form-item>
              <vxe-form-item span="4" style="float: right">
                <vxe-button @click="searchEvent" icon="fa fa-search" square>{{ $t("a_Query") }}</vxe-button>
                <vxe-button @click="addEvent" icon="fa fa-plus" square>{{ $t("a_add") }}</vxe-button>
              </vxe-form-item>
            </el-col>
          </el-row>
        </vxe-form>
      </el-header>
      <el-main style="padding: 5px">
        <vxe-table class="def-vxe-table" border :highlight-hover-row="true" resizable show-overflow keep-source import align="center" ref="xTable" :height="tableHeight" :data="tableData">
          <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center" fixed="left"></vxe-table-column>
          <vxe-table-column field="FAC_ID" :title="$t('tb_eqplv_facid')" align="center" width="80"></vxe-table-column>
          <vxe-table-column field="EQP_TYPE" :title="$t('frm_item_recipe_download_eqpType')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="EWI_ID" :title="$t('tb_mapping_wi_name')" align="center" width="200"></vxe-table-column>
          <vxe-table-column field="EWI_STATE" :title="$t('tb_ewi_status')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="EWI_VER" :title="$t('tb_ewi_ver')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="VENDER_ID" :title="$t('frm_item_strip_dieTrace_custId')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="WAFER_TYPE" :title="$t('tb_wafermap_type')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="DIE_TYPE" :title="$t('tb_die_type')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="ROWCT" :title="$t('frm_item_strip_trace_row')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="COLCT" :title="$t('frm_item_strip_trace_column')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="FNLOC" :title="$t('tb_fnloc')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP_INFO" :title="$t('tb_refp_info')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP1_Y" :title="$t('tb_refp1_y')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP1_X" :title="$t('tb_refp1_x')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP2_Y" :title="$t('tb_refp2_y')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP2_X" :title="$t('tb_refp2_x')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP3_Y" :title="$t('tb_refp3_y')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP3_X" :title="$t('tb_refp3_x')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP4_Y" :title="$t('tb_refp4_y')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REFP4_x" :title="$t('tb_refp4_x')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="FILE_ROT" :title="$t('tb_file_angle')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="FILE_NO" :title="$t('tb_file_nu')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="FILE_VER" :title="$t('tb_file_ver')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="CREATE_USER" :title="$t('colorset_Creator')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="CREATE_TIME" :title="$t('tb_create_time')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="CHECK_USER" :title="$t('tb_check_user')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="CHECK_TIME" :title="$t('tb_check_time')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="CONFIRM_USER" :title="$t('tb_confirmator')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="CONFIRM_TIME" :title="$t('tb_confirm_time')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="REMARK" :title="$t('frm_item_recipe_download_remark')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="EVENT_USER" :title="$t('tb_event_user')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="EVENT_TIME" :title="$t('frm_item_wafer_lotLinkWafer_eventTime')" align="center" width="120"></vxe-table-column>
          <vxe-table-column field="BPM_PROC_ID" :title="$t('process_instance')" width="180"></vxe-table-column>
          <vxe-table-column :title="$t('a_action')" width="200" show-overflow align="center" fixed="right">
            <template v-slot="{ row }">
              <vxe-button icon="fa fa-eye" type="text" status="primary" :title="$t('tb_check_details')" @click="btnCheck(row)"></vxe-button>
              <!-- <vxe-button v-if="row.EWI_STATE !== 'N'" icon="fa fa-cogs" type="text" status="success" :title="$t('btn_approve')" @click="btnApprove(row)"></vxe-button> -->
              <template v-if="(row.EWI_STATE == 'A' && !row.BPM_PROC_ID) || row.EWI_STATE == 'N'">
                <vxe-button 
                  icon="fa fa-play-circle-o" 
                  title="发起审批" 
                  type="text" 
                  status="primary" 
                  @click="createBpmProcess(row)">
                </vxe-button>
              </template>
              <template v-else>
                <vxe-button icon="fa fa-play-circle-o" title="发起审批" type="text" disabled></vxe-button>            
              </template>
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
              <vxe-button icon="fa fa-trash" type="text" status="warning" :title="$t('btn_del')" @click="btnDelete(row)"></vxe-button>
            </template>
          </vxe-table-column>
        </vxe-table>
        <template>
          <vxe-pager
            style="background: #fff"
            :loading="loading"
            :current-page="tablePage.currentPage"
            :page-size="tablePage.pageSize"
            :total="tablePage.totalResult"
            :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
            @page-change="handlePageChange">
          </vxe-pager>
        </template>
      </el-main>
    </el-container>
    <vxe-modal v-model="ewiViewByOffModal" 
      :title="modalTitle" 
      width="1024" 
      height="800" 
      min-width="1000" 
      min-height="300" 
      resize 
      show-close 
      destroy-on-close
      :overflow="true" 
      :lock-view="false" 
      :lock-scroll="false" 
      :show-zoom="false">
      <template v-slot:default>
        <ewiViewByOff 
          :dataForm="selectRow" 
          @createEwi="createEwi" 
          @approveEwi="approveEwi" 
          @lockEwi="lockEwi">
        </ewiViewByOff>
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
import ewiViewByOff from "./WMMEwiViewByOff.vue";
import fac from "@/component/select/facID/index.vue";
export default {
  name: "WMMEwiView",
  components: {
    ewiViewByOff: ewiViewByOff,
    facId: fac,
    'bpm-select': bpmSelect
  },
  data() {
    return {
      loading: false,
      submitLoading: false,
      preventEvent: false,
      showModelTrace: false,
      processId: '',
      searchForm: {
        EQP_TYPE: "",
        FAC_ID: this.GLOBAL.EptAlarmReport_FAC_ID,
        VENDER_ID: this.GLOBAL.WMMWaferMapHistory_custId,
        WAFER_TYPE: "",
        EWI_STATE: this.GLOBAL.recipeDownloadByVer_recipeState,
        DIE_TYPE: "",
        ROWCT: this.GLOBAL.eMapWiRowct,
        COLCT: "",
        FNLOC: "",
      },
      eqpTypeList: [],
      eqpModelList: [],
      ewiStateList: [
        { id: "A", value: "A", label: "A" },
        { id: "O1", value: "O1", label: "O1" },
        { id: "Y", value: "Y", label: "Y" },
        { id: "N", value: "N", label: "N" },
      ],      
      tableData: [],
      tableHeight: window.innerHeight - 298 + "px",
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      ewiViewByOffModal: false,
      selectRow: {},
      modalTitle: "",
    };
  },
  created() {
    this.initComboEqpType();
  },
  methods: {
    initComboEqpType() {
      this.$api.Common.getEqpType().then((res) => {
        this.eqpTypeList = res.data;
        if (this.eqpTypeList && this.eqpTypeList.length > 0) {
          //this.searchForm. EQP_TYPE= this.eqpTypeList[0];
          this.searchForm.EQP_TYPE = "DieBond";
        }
      });
    },
    searchEvent() {
      if (!this.searchForm.FAC_ID) {
        this.$show.openWarning(this.$t("rms_tip_factory_type"));
        return;
      }
      if (!this.searchForm.EQP_TYPE) {
        this.$show.openWarning(this.$t("rms_tip_equipment_station"));
      }
      this.tableData = [];
      this.getTable();
    },
    getTable() {
      let facId = this.searchForm.FAC_ID;
      let eqpType = this.searchForm.EQP_TYPE;
      let venderId = this.searchForm.VENDER_ID ?? "";
      let waferType = this.searchForm.WAFER_TYPE ?? "";
      let dieType = this.searchForm.DIE_TYPE ?? "";
      let ewiState = this.searchForm.EWI_STATE ?? "";
      let rowct = this.searchForm.ROWCT ?? NULL;
      let colct = this.searchForm.COLCT ?? NULL;
      let fnloc = this.searchForm.FNLOC ?? "";
      let currentPage = this.tablePage.currentPage;
      let pageSize = this.tablePage.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      this.$api.WaferMap.GetWaferEwi(
        eqpType,
        facId,
        venderId,
        waferType,
        dieType,
        ewiState,
        rowct,
        colct,
        fnloc,
        pageStart,
        pageSize
      ).then((res) => {
        if (res.data.recordsTotal) {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.tableData = res.data.list;
          this.tablePage.totalResult = res.data.recordsTotal;
        } else {
          this.$show.not_find_data();
        }
        this.loading = false;
      });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.getTable();
    },
    addEvent() {
      if (!this.searchForm.FAC_ID) {
        this.$show.openWarning(this.$t("rms_tip_factory_type"));
        return;
      }
      if (!this.searchForm.EQP_TYPE) {
        this.$show.openWarning(this.$t("rms_tip_equipment_station"));
      }
      this.modalTitle = this.$t("btn_enum_insert");
      let data = {};
      data["FAC_ID"] = this.searchForm.FAC_ID;
      data["EQP_TYPE"] = this.searchForm.EQP_TYPE;
      data["EWI_STATE"] = "";
      data["disabled"] = false; //其它输入框
      data["remarkDisabled"] = false; //审核原因输入框
      data["MapPic"] = "";
      data["MapRefpPic"] = "";
      data["RealMapPic"] = "";
      data["RealRefpPic"] = "";
      this.selectRow = data;
      this.ewiViewByOffModal = true;
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    },
    createBpmProcess(row){
      let facId = this.searchForm.FAC_ID??''
      let eqpType = this.searchForm.EQP_TYPE??''
      return new Promise((resolve) => {
        this.$api.bpm.getProcessBindList('EWI', '', facId, eqpType, 'ALL')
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
              this.$api.bpm.createBpmProcess(row,bpmConfig,'EWI').then((res) => {
                if(!res.data.IsOk){            
                  this.$show.openWarning(res.data.Msg)
                  return;
                }
                this.searchForm.EWI_STATE = 'A'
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
      this.modalTitle = this.$t("btn_approve");
      this.GetWaferEwiPic(row).then((data) => {
        if (data === undefined) return;
        data["disabled"] = true; //其它输入框
        data["remarkDisabled"] = false; //审核原因输入框
        this.selectRow = data;
        this.ewiViewByOffModal = true;
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_del_data")).then((type) => {
        if (type === "confirm") {
          this.$api.WaferMap.deleteEwi(row)
            .then((res) => {
              if (res.data.Msg === true) {
                this.$refs.xTable.remove(row);
                this.$show.success(this.$t("tb_operation_success"));
              } else {
                if (res.data.IsOk === false) {
                  this.$show.openWarning(this.$t("tb_permission_insufficient"));
                  // this.$XModal.message({
                  //   message: this.$t("tb_permission_insufficient"),
                  //   status: "warning",
                  // });
                }
              }
            })
            .catch((e) => {
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      });
    },
    async btnCheck(row) {
      var modalData = {
        ...row,
        disabled: true,
        remarkDisabled: true,
      };

      this.modalTitle = this.$t("tb_check_details");
      //查询ftp图片
      let xModalData = await this.GetWaferEwiPic(modalData)
      if (xModalData === undefined) return; 
      xModalData.disabled = true; //其它输入框
      xModalData.remarkDisabled = true; //审核原因输入框
      this.selectRow = xModalData;
      this.ewiViewByOffModal = true;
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
                    this.$set(xModalData,'CHECK_USER',approveUserStr)
                    this.$set(xModalData,'CHECK_TIME',lastFinishTime)
                    break;
                  case 1:
                    this.$set(xModalData,'CONFIRM_USER',approveUserStr)
                    this.$set(xModalData,'CONFIRM_TIME',lastFinishTime)
                    break;
                }
              })
      }  
    },
    //获取图片
    async GetWaferEwiPic(row) {
      let data = row;
      let res = await this.$api.WaferMap.GetWaferEwiPic(row);
      if (res.data.IsOk === false) {
        this.$show.openWarning(res.data.Msg);
        return;
      } else {
        if (
          res.data.MapPic === null ||
          res.data.MapRefpPic === null ||
          res.data.RealMapPic === null ||
          res.data.RealRefpPic === null
        ) {
          this.$show.openWarning(this.$t("tb_png_lost"));
          return;
        }
      }

      data["MapPic"] = res.data.MapPic;
      data["MapRefpPic"] = res.data.MapRefpPic;
      data["RealMapPic"] = res.data.RealMapPic;
      data["RealRefpPic"] = res.data.RealRefpPic;
      console.log(data, "data");

      return data;
    },
    createEwi(val) {
      this.$XModal.confirm(this.$t("tb_newdata_locking")).then((type) => {
        //'审核中的数据自动锁定，确认创建EWI操作？'
        if (type === "confirm") {
          this.$api.WaferMap.createEwi(val).then((res) => {
            console.log(res);
            if (res.data.IsOk === true) {
              this.$show.openSuccess(this.$t("alert_strip_genarate_14"));
            } else {
              this.$show.openWarning(res.data.Msg);
            }
          });
          this.ewiViewByOffModal = false;
        }
      });
    },
    approveEwi(val) {
      this.$api.WaferMap.approveEwi(val).then((res) => {
        if (res.data.IsOk) {
          this.$show.openSuccess(this.$t("tb_audit_success"));
          this.getTable();
        } else {
          if (res.data.Msg === "当前状态已过期，请刷新界面!") {
            this.$show.openWarning(this.$t("tb_status_expired"));
          } else {
            let users = this.$t("tb_permission_insufficient") + res.data.Msg;
            this.$show.openWarning(users);
          }
        }
        this.ewiViewByOffModal = false;
      });
    },
    lockEwi(val) {
      this.$api.WaferMap.approveEwi(val).then((res) => {
        if (res.data.IsOk) {
          this.$show.openSuccess(this.$t("tb_audit_success"));
          this.getTable();
        } else {
          if (res.data.Msg === "当前状态已过期，请刷新界面!") {
            this.$show.openWarning(this.$t("tb_status_expired"));
          } else {
            this.$show.openWarning(this.$t("tb_permission_insufficient"));
          }
        }
        this.ewiViewByOffModal = false;
      });
    },
  },
};
</script>

<style >
</style>


