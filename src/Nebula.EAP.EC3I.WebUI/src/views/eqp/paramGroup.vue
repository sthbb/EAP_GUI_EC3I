<template>
  <el-container class="content">
    <!-- 参数组管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="18">
        <vxe-form
          ref="searchForm"
          :data="searchForm"
        >
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <template v-slot>
              <eqp-type v-model="searchForm.EQP_TYPE" 
                          :placeholder="$t('tg_placeholder')"
                          clearable
                          @change="initComboEqpModel"
                          ></eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
            <template v-slot>
              <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID" 
                          :placeholder="$t('tg_placeholder')"
                          styleStr="width: 100px"
                          clearable
                          @change="initComboParamType"
                          ></eqp-model>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_enum_id')" field="PARA_TYPE">
            <template v-slot>
              <vxe-select
                v-model="searchForm.PARA_TYPE"
                :placeholder="$t('tg_placeholder')"
                clearable
              >
                <vxe-option
                  v-for="(item, index) in eqpParamTypeList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="6">
        <vxe-toolbar
          ref="xToolbar"
          custom
          style="position: absolute;bottom: 0;right: 10px;"
        >
          <template v-slot:tools>
            <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
              $t("a_Query")
            }}</vxe-button>
            <vxe-button @click="resetEvent" icon="fa fa-repeat" square
              >{{$t('btn_reset')}}</vxe-button
            >
            <vxe-button
              @click="insertEvent"
              icon="fa fa-plus"
              square
              >{{ $t("a_add") }}</vxe-button
            >
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
    
    <el-main>
      <vxe-table
      class="def-vxe-table"
      border
      resizable
      :highlight-hover-row="true"
      keep-source
      align="center"
      ref="xTable"
      :height="tableHeight"
      :edit-rules="validRules"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :data="tableData"
    >
      <vxe-table-column
        type="seq"
        :title="$t('tb_menu_index')"
        width="60"
        align="center"
        fixed="left"
      ></vxe-table-column>
      <vxe-table-column field="MODEL_ID" :title="$t('tb_type_id')" width="200"></vxe-table-column>
      <vxe-table-column
        field="PARA_TYPE"
        :title="$t('tb_enum_id')"
        width="200"
        :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled } }"
      ></vxe-table-column>
      <vxe-table-column
        field="PARA_GROUP"
        :title="$t('tb_menu_parametergroup')"
        :edit-render="{ name: 'input', attrs: { disabled: !typeEnabled } }"
      ></vxe-table-column>
      <vxe-table-column
        field="PARA_GROUP_DESC"
        align="left"
        :title="$t('tb_menu_paramgroupdesc')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        :title="$t('a_action')"
        fixed="right"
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
</template>

<script>
import eqpType from '@/component/select/eqpType/index';
import eqpModel from '@/component/select/eqpModel/index';
export default {
  name: "paramGroup",
  components:{
    eqpType,
    eqpModel,
  },
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      fullscreen: false,
      submitLoading: false,
      eqpConfigModal: false,
      eqpControlAddressModal: false,
      eqpParamTypeList: [],
      tableData: [],
      selectRow: null,
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: undefined,
        EQP_TYPE: undefined,
        PARA_TYPE: undefined,
      },
      validRules: {
        PARA_TYPE: [{ required: true, message: this.$t('tb_menu_ne_paratype') }],
        PARA_GROUP: [{ required: true, message: this.$t('tb_menu_ne_paragroup') }],
      },
      typeEnabled: true, // 参数类型输入框状态控制变量
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar)
    })
    
  },
  methods: {
    initComboEqpModel() {
      this.searchForm.MODEL_ID=undefined;
      if(this.searchForm.EQP_TYPE){
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      }
      else{
        this.$refs.eqpModel.eqpModelList=[];
      }
    },
    initComboParamType() {
        this.$api.eqpManagement.GetParamGroupTypeByModelId(this.searchForm.MODEL_ID).then((res) => {
          this.eqpParamTypeList = res.data.map(m=>{
            return {
              id: m.PARA_TYPE,
              value: m.PARA_TYPE,
              label: m.PARA_TYPE,
            }
          });
        });
    },
    getTable() {
      let eqpType = this.searchForm.EQP_TYPE;
      let modelId = this.searchForm.MODEL_ID;
      let eqpParamType = this.searchForm.PARA_TYPE;
      if (!eqpType) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_eqptype'),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_modelid'),
          status: "warning",
        });
        return;
      }
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      this.$api.eqpManagement
        .getEqpParamGroup(eqpType, modelId, eqpParamType)
        .then((res) => {
          let data=res.data;
          let dataLength=res.data.length;
          if (data&&dataLength > 0) {
            this.$show.openSuccess(this.$t("alert_querySuccess"));
          } else if (dataLength == 0) {
            this.$show.not_find_data();
          }
          this.tableData = data.slice(pageStart,pageEnd);
       //   this.tablePage1.totalResult = this.$utils.toArray(res.data).length;
          this.tablePage1.totalResult = res.data.length;
          this.loading = false;
        });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    searchEvent() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    resetEvent() {
      this.$set(this.searchForm, "MODEL_ID", "");
      this.$set(this.searchForm, "EQP_TYPE", "");
      this.$set(this.searchForm, "PARA_TYPE", "");
    },
    insertEvent() {
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t('tb_menu_cn_modelid'),
          status: "warning",
        });
        return;
      }
      this.typeEnabled = true;
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          isNew: true,
          MODEL_ID: this.searchForm.MODEL_ID,
          PARA_TYPE: "ALL",
          PARA_GROUP: "ALL",
        })
        .then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    async btnSave(row) {
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }

      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement
          .saveOrUpdateEqpParamGroup(row)
          .then(() => {
            this.reload();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t('a_save_failed'), e);
          });
      });
    },
    btnEdit(row) {
      this.$refs.xTable.setActiveRow(row);
      this.typeEnabled = false;
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
        this.reload();
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t('tb_menu_enterdel')).then((type) => {
        if (type === "confirm") {
          let modelId = row["MODEL_ID"] ??"";
          let paramType = row["PARA_TYPE"] ?? "";
          let paramGroup = row["PARA_GROUP"] ?? "";
          if (!modelId || !paramType || !paramGroup) {
            this.$refs.xTable.remove(row);
            return;
          }
          this.$api.eqpManagement
            .deleteParamGroupInfo(modelId, paramType, paramGroup)
            .then((res) => {
                this.$refs.xTable.remove(row);
                this.$show.execSuccess();
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t('tb_menu_deletefaild'), e);
            });
        }
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    screen() {
      let element = document.documentElement;
      if (this.fullscreen) {
        if (document.exitFullscreen) {
          document.exitFullscreen();
        } else if (document.webkitCancelFullScreen) {
          document.webkitCancelFullScreen();
        } else if (document.mozCancelFullScreen) {
          document.mozCancelFullScreen();
        } else if (document.msExitFullscreen) {
          document.msExitFullscreen();
        }
      } else {
        if (element.requestFullscreen) {
          element.requestFullscreen();
        } else if (element.webkitRequestFullScreen) {
          element.webkitRequestFullScreen();
        } else if (element.mozRequestFullScreen) {
          element.mozRequestFullScreen();
        } else if (element.msRequestFullscreen) {
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen = !this.fullscreen;
    },
  },
};
</script>

<style scoped lang="scss">
.content {
  height: 100%;
}
.el-header, .el-main, .el-footer {
  padding: 0;
}
</style>
