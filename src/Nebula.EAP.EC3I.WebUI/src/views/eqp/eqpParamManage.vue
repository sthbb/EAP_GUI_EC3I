<template>
  <!-- 设备参数管理 -->
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form
            ref="searchForm"
            :data="searchForm"
            @submit="searchEvent"
            @reset="resetEvent"
          >
            <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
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
            <vxe-form-item :title="$t('tb_menu_eqp')" field="EQP_ID">
              <template v-slot>
                <eqp-id
                  ref="eqpId"
                  v-model="searchForm.EQP_ID"
                  :placeholder="$t('tg_placeholder')"
                  styleStr="width: 120px"
                  clearable
                ></eqp-id>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_menu_paraid')" field="PARA_ID">
              <template v-slot>
                <el-input
                  v-model="searchForm.PARA_ID"
                  :placeholder="$t('tb_menu_paraid')"
                  clearable
                ></el-input>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar
            ref="xToolbar"
            custom
            style="position: absolute; bottom: 0; right: 10px"
          >
            <template #tools>
              <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                $t("a_Query")
              }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main style="height: 100%">
      <el-row style="height: 100%">
        <el-col :span="24" style="height: 50%">
          <el-container style="height: 100%">
            <el-main style="height: 100%">
              <vxe-table
                border
                ref="xTable"
                show-header-overflow
                show-overflow
                highlight-hover-row
                header-align="center"
                :edit-config="{
                  trigger: 'manual',
                  mode: 'row',
                  showStatus: true,
                  autoClear: false,
                }"
                :height="eqpParaTableH"
                align="center"
                :data="eqpParaData"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ID"
                  :title="$t('tb_menu_paraid')"
                  :edit-render="{ name: 'input', attrs: { disabled: true } }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_NAME"
                  :title="$t('tb_menu_paraname')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ATTR"
                  :title="$t('tb_menu_Parameterproperties')"
                 
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_MODE"
                  :title="$t('tb_menu_paramode')"
                  :edit-render="{ name: 'select', options: paraModeList }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_UNITS"
                  :title="$t('tb_menu_parameterunit')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="TARGET"
                  :title="$t('tb_menu_target')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="LOWER_LIMIT"
                  :title="$t('tb_menu_lowerlimit')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="UPPER_LIMIT"
                  :title="$t('tb_menu_upperlimit')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  :title="$t('a_action')"
                  width="120"
                  show-overflow
                  align="center"
                >
                  <template slot-scope="scope">
                    <template v-if="$refs.xTable.isActiveByRow(scope.row)">
                      <vxe-button
                        status="success"
                        size="mini"
                        icon="fa fa-check"
                        @click="btnSave(scope.row)"
                      ></vxe-button>
                      <vxe-button
                        status="danger"
                        size="mini"
                        icon="fa fa-remove"
                        @click="btnCancel(scope.row)"
                      ></vxe-button>
                    </template>
                    <template v-else>
                      <vxe-button
                        type="text"
                        icon="fa fa-pencil"
                        @click="btnEdit(scope.row)"
                      ></vxe-button>
                      <vxe-button
                        type="text"
                        status="danger"
                        icon="fa fa-trash"
                        @click="btnDelete(scope.row)"
                      ></vxe-button>
                    </template>
                  </template>
                </vxe-table-column>
              </vxe-table>
            </el-main>
            <el-footer>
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
                @page-change="handleEqpParamsPageChange"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
        </el-col>
        <el-col :span="24" style="height: 50%">
          <el-container style="height: 100%">
            <el-main style="height: 100%">
              <vxe-table
                resizable
                border
                show-header-overflow
                show-overflow
                highlight-hover-row
                align="center"
                header-align="center"
                ref="xGrid"
                :height="eqpParaTableH"
                @cell-dblclick="copyTemplate"
                :data="paraTemplateData"
              >
                <vxe-table-column
                  type="seq"
                  :title="$t('tb_menu_index')"
                  width="60"
                  align="center"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ID"
                  :title="$t('tb_menu_paraid')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_NAME"
                  :title="$t('tb_menu_paraname')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_ATTR"
                  :title="$t('tb_menu_Parameterproperties')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_MODE"
                  :title="$t('tb_menu_paramode')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="PARA_DESC"
                  :title="$t('tb_menu_paradesc')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <!--<vxe-table-column field="PARA_ATTR" :title="$t('tb_menu_Parameterproperties')" :edit-render="{name: 'input'}"></vxe-table-column>-->
                <vxe-table-column
                  field="PARA_UNITS"
                  :title="$t('tb_menu_parameterunit')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="TARGET"
                  :title="$t('tb_menu_target')"
                  :edit-render="{ name: 'input' }"
                ></vxe-table-column>
                <vxe-table-column
                  field="LOWER_LIMIT"
                  :title="$t('tb_menu_lowerlimit')"
                  :edit-render="{ name: '$input', props: { type: 'double' } }"
                ></vxe-table-column>
                <vxe-table-column
                  field="UPPER_LIMIT"
                  :title="$t('tb_menu_upperlimit')"
                  :edit-render="{ name: '$input', props: { type: 'double' } }"
                ></vxe-table-column>
                <!--<vxe-table-column field="PRIORITY" :title="$t('tb_menu_priority')" :edit-render="{name: 'input'}"></vxe-table-column>-->
              </vxe-table>
            </el-main>
            <el-footer>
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
                style="background: #fff"
                @page-change="handleTemplatePageChange"
              >
              </vxe-pager>
            </el-footer>
          </el-container>
        </el-col>
      </el-row>
    </el-main>

    <vxe-modal
      v-model="modalShow"
      :title="$t('tb_menu_edit')"
      width="700"
      height="450"
    >
      <vxe-form>
        <vxe-form-item
          :title="$t('tb_menu_paraid')"
          field="PARA_ID"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_paraname')"
          field="PARA_NAME"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_Parameterproperties')"
          field="PARA_ATTR"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_paramode')"
          field="PARA_MODE"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_parameterunit')"
          field="PARA_UNITS"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_target')"
          field="TARGET"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_lowerlimit')"
          field="LOWER_LIMIT"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
        <vxe-form-item
          :title="$t('tb_menu_upperlimit')"
          field="UPPER_LIMIT"
          span="12"
          title-align="right"
          title-width=""
        >
          <vxe-input v-model="test"></vxe-input>
        </vxe-form-item>
      </vxe-form>
    </vxe-modal>
  </el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
export default {
  name: "eqpParam",
  components: {
    eqpType: eqpType,
    eqpModel: eqpModel,
    eqpId: eqpId,
  },
  data() {
    return {
      test: "",
      searchForm: {
        MODEL_ID: this.GLOBAL.eqpParamManage_MODEL_ID,
        EQP_TYPE: this.GLOBAL.eqpParamManage_EQP_TYPE,
        PARA_ID: "",
        PARA_TYPE: "",
        PARA_MODE: "",
        EQP_ID: this.GLOBAL.eqpParamManage_EQP_ID,
      },
      modalShow: false,
      eqpModelList: [],
      eqpTypeList: [],
      eqpList: [{ id: "", value: "", label: "ALL" }],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      eqpParaData: [],
      eqpParaTableH: "99%",
      loading: false,
      CreateOrEdit: false,
      paraAttrList: [
        { id: "SVID", value: "SVID", label: "SVID" },
        { id: "ECID", value: "ECID", label: "ECID" },
      ],
      paraModeList: [
        { id: "Exact", value: "Exact", label: "Exact" },
        { id: "Range", value: "Range", label: "Range" },
        { id: "None", value: "None", label: "None" },
      ],
      paraTemplateData: [],
      copyObject: null,
    };
  },
  created() {
    //  this.initComboEqpModel();
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
  },
  watch: {},
  methods: {
    searchEvent() {
      this.GetEqpParaList(true);
      this.getParaTemplateData();
    },
    GetEqpParaList(isShowMsg) {
      this.tablePage.totalResult = 0;
          this.eqpParaData = [];
      if (!this.searchForm.EQP_ID) {
        this.$show.openWarning(this.$t("please_choose_epq_id"));
        return;
      }
      let params = {
        EQP_ID: this.searchForm.EQP_ID,
        MODEL_ID: this.searchForm.MODEL_ID,
        PARA_ID: this.searchForm.PARA_ID,
        Page: this.tablePage.currentPage,
        Size: this.tablePage.pageSize,
      };
      this.$api.rms.GetEqpParaList(params).then((res) => {
        if (res.data && res.data.data.length > 0) {
          this.tablePage.totalResult = res.data.total;
          this.eqpParaData = res.data.data;
          this.$show.openSuccess(this.$t("alert_querySuccess"));
        } else if (res.data.data.length == 0) {
          this.tablePage.totalResult = 0;
          this.eqpParaData = [];
          this.$show.not_find_data();
        }
      });
    },
    resetEvent() {
      this.searchForm = {
        MODEL_ID: "",
        EQP_TYPE: "",
        PARA_ID: "",
        PARA_TYPE: "",
        PARA_MODE: "",
      };
      this.searchEvent();
    },
    initComboEqpModel() {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
      this.modelIdClear();
    },
    //设备型号改变事件
    modelIdChange() {
      this.$refs.eqpId.initComboEqpId(
        this.searchForm.EQP_TYPE,
        this.searchForm.MODEL_ID
      );
      this.searchForm.EQP_ID = "";
    },
    //设备型号清空
    modelIdClear() {
      this.$refs.eqpId.eqpIdList = [];
      this.searchForm.EQP_ID = undefined;
    },
    reload() {
      this.searchEvent();
    },
    handleEqpParamsPageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.GetEqpParaList();
    },
    btnEdit(row) {
      this.CreateOrEdit = true;
      this.$refs.xTable.setActiveRow(row);
      // this.modalShow = true
    },
    btnSave(row) {
      this.$refs.xTable.clearActived().then(() => {
        this.$api.rms
          .CreateOrUpdateEqpPara(row)
          .then(() => {
            this.reload();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t("a_save_failed"), e);
          });
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("alert_host_004")).then((type) => {
        if (type == "confirm") {
          let param = {
            list: [
              {
                MODEL_ID: row.MODEL_ID,
                EQP_ID: row.EQP_ID,
                PARA_ID: row.PARA_ID,
              },
            ],
          };
          this.startDel(param);
        }
      });
    },
    startDel(delStr) {
      this.$api.rms.DeleteEqpPara(delStr).then((res) => {
        this.$show.showMsg(res);
        this.GetEqpParaList(false);
      });
    },
    btnCancel(row) {
      this.$refs.xTable.clearActived().then(() => {
        // 还原行数据
        this.$refs.xTable.revertData(row);
        this.searchEvent();
      });
    },
    handleTemplatePageChange({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      this.getParaTemplateData();
    },
    copyTemplate({ row }) {
      this.copyObject = row;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          PARA_NAME: row.PARA_NAME,
          PARA_ID: row.PARA_ID,
          TARGET: row.TARGET,
          LOWER_LIMIT: row.LOWER_LIMIT,
          UPPER_LIMIT: row.UPPER_LIMIT,
          MODEL_ID: this.searchForm.MODEL_ID,
          EQP_ID: this.searchForm.EQP_ID,
          PARA_TYPE: row.PARA_TYPE,
          PARA_ATTR: row.PARA_ATTR,
          PARA_MODE: row.PARA_MODE,
          PARA_UNITS: row.PARA_UNITS,
        })
        .then((newRow) => {
          // 插入到第一行
          this.eqpParaData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    getParaTemplateData() {
      let modelId = this.searchForm.MODEL_ID;
      let currPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      this.$api.eqpManagement
        .getRecipeParamData(modelId, currPage, pageSize)
        .then((res) => {
          console.log("getRecipeParamData", res.data.list);
          if (res.data.IsOk) {
            this.paraTemplateData = res.data.list;
            this.tablePage2.totalResult = res.data.list.length;
          } else {
            this.paraTemplateData = [];
            this.tablePage2.totalResult = 0;
          }
          this.loading = false;
        });
    },
  },
};
</script>

<style scoped lang="scss">
.content {
  height: 100%;
}
.el-header,
.el-main,
.el-footer {
  padding: 0;
}
</style>
