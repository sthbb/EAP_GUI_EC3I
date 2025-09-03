<template>
  <el-container class="content">
    <!-- Chamber管理 -->
    <el-header height="auto">
      <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <template v-slot>
              <vxe-select
                v-model="searchForm.EQP_TYPE"
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in eqpTypeList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                >
                </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
            <template v-slot>
              <vxe-select
                v-model="searchForm.MODEL_ID"
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in eqpModelList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                >
                </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
            <template v-slot>
              <vxe-select
                v-model="searchForm.EQP_ID"
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in eqpList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                >
                </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>

          <vxe-form-item :title="$t('tb_menu_chamberid')" field="CHAMBER_ID">
            <template v-slot>
              <vxe-input
                v-model="searchForm.CHAMBER_ID"
                :placeholder="$t('tg_placeholder_input')"
              ></vxe-input>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          ref="xToolbar"
          custom
          style="position:absolute;bottom: 0;right: 10px"
        >
          <template v-slot:tools>
            <vxe-button
              type="submit"
              icon="fa fa-search"
              @click="searchEvent"
              >{{ $t("a_Query") }}</vxe-button
            >
            <vxe-button
              icon="fa fa-plus"
              :content="$t('btn_enum_insert')"
              @click="addChamberEvent"
            ></vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>
    </el-header>
    
    <el-main>
      <vxe-table
      highlight-hover-row
      highlight-current-row
      border
      resizable
      keep-source
      align="center"
      ref="xTable"
      auto-resize
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :height="chamberTableH"
      :data="tableData"
    >
      <vxe-table-column
        type="seq"
        :title="$t('tb_menu_index')"
        width="60"
        align="center"
      ></vxe-table-column>
      <vxe-table-column
        field="EQP_ID"
        :title="$t('frm_item_eqpId')"
        width="160"
      ></vxe-table-column>
      <vxe-table-column
        field="CHAMBER_ID"
        :title="$t('tb_menu_chamberid')"
        align="left"
        width="160"
      ></vxe-table-column>
      <vxe-table-column
        field="CHAMBER_NAME"
        title="CHAMBER名称"
        width="160"
      ></vxe-table-column>
      <!-- <vxe-table-column field="CHAMBER_STATE" title="CHAMBER状态"
                :edit-render="{ name: '$select', options: chamberStateList, props: { clearable: false} }"
                :formatter="formatChamberState">
            </vxe-table-column> -->
      <vxe-table-column
        field="EVENT_USER"
        :title="$t('tb_menu_updateuser')"
        width="160"
      ></vxe-table-column>
      <vxe-table-column
        field="EVENT_NAME"
        :title="$t('tb_menu_eventaction')"
        min-width="160"
      ></vxe-table-column>
      <vxe-table-column
        field="EVENT_TIME"
        :title="$t('tb_event_time')"
        align="center"
        width="160"
      ></vxe-table-column>
      <vxe-table-column
        :title="$t('tb_col_action')"
        align="center"
        show-overflow
        width="120"
        fixed="right"
      >
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button
              icon="fa fa-save"
              status="success"
              :title="$t('btn_save')"
              @click="saveChamberEvent(row)"
            ></vxe-button>
            <vxe-button
              icon="fa fa-warning"
              status="warning"
              :title="$t('btn_cancel')"
              @click="cancelChamberEvent(row)"
            ></vxe-button>
          </template>
          <template v-else>
            <vxe-button
              type="text"
              icon="fa fa-pencil"
              :title="$t('btn_edit')"
              @click="editChamberEvent(row)"
            ></vxe-button>
          </template>
          <vxe-button
            type="text"
            icon="fa fa-trash"
            status="danger"
            :title="$t('btn_del')"
            @click="delChamberEvent(row)"
          ></vxe-button>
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
      @page-change="handlePageChange"
    >
    </vxe-pager>
    </el-footer>
    
    <vxe-modal
      v-model="showChamberEdit"
      :title="selectRow ? this.$t('a_edit') : this.$t('btn_enum_insert')"
      width="600"
      min-width="400"
      min-height="300"
      :loading="loading"
      destroy-on-close
    >
      <template #default>
        <vxe-form
          :data="formData"
          :rules="formRules"
          title-align="right"
          title-width="150"
          @submit="submitEvent"
        >
          <vxe-form-item
            field="EQP_ID"
            :title="$t('tb_menu_eqpid')"
            :span="24"
            :item-render="{}"
          >
            <template #default="{ data }">
              <vxe-input
                v-model="data.EQP_ID"
                :placeholder="$t('tb_menu_pe_eqpid')"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            field="CHAMBER_ID"
            :title="$t('tb_menu_chamberid')"
            :span="24"
            :item-render="{}"
          >
            <template #default="{ data }">
              <vxe-input
                v-model="data.CHAMBER_ID"
                :placeholder="$t('tb_menu_pe_chamberid')"
                disabled
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            field="CHAMBER_NAME"
            :title="$t('tb_menu_chambername')"
            :span="24"
            :item-render="{}"
          >
            <template #default="{ data }">
              <vxe-input
                v-model="data.CHAMBER_NAME"
                :placeholder="$t('tb_menu_pe_chambername')"
                :disabled="selectRow ? false : false"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- <vxe-form-item field="CHAMBER_STATE" title="CHAMBER状态" :span="24" :item-render="{}">
                    <template #default="{ data }">
                    <vxe-select v-model="data.CHAMBER_STATE" transfer :disabled = "(selectRow===null) ? true : false">
                        <vxe-option v-for="item in chamberStateList" :key="item.value" :value="item.value" :label="item.label"></vxe-option>
                    </vxe-select>
                    </template>
                </vxe-form-item> -->
          <vxe-form-item
            style="text-align: right"
            title-align="left"
            :span="24"
          >
            <template #default>
              <vxe-button @click="showChamberEdit = false">{{$t('btn_cancel')}}</vxe-button>
              <vxe-button type="submit" status="primary">{{$t('login_button_confirm')}}</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-modal>
  </el-container>
</template>

<script>
export default {
  name: "chamberManagement",
  data() {
    return {
      chamberTableH: "100%",
      loading: false,
      fullscreen: false,
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      chamberStateList: [
        { id: "Run", value: "Run", label: "Run" },
        { id: "Idle", value: "Idle", label: "Idle" },
        { id: "Down", value: "Down", label: "Down" },
      ],
      operationTypeList: [
        { id: "EnableRecipe", value: "EnableRecipe", label: this.$t('btn_recipe_setting_unlock') },
        { id: "DisableRecipe", value: "DisableRecipe", label: this.$t('btn_recipe_setting_lock') },
        { id: "RecipeUpload", value: "RecipeUpload", label: this.$t('frm_item_btn_recipe_upload') },
      ],
      tableData: [],
      selectRow: null,
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        EQP_TYPE: "",
        MODEL_ID: "",
        EQP_ID: "",
        CHAMBER_ID: "",
        CHAMBER_STATE: "",
      },
      showChamberEdit: false,
      formData: {},
      formRules: {
        EQP_ID: [
          { required: true, message: this.$t('tb_menu_pe_eqpid') },
          { min: 3, max: 25, message: this.$t('tb_menu_length3to25') },
        ],
        CHAMBER_ID: [{ required: true, message: this.$t('tb_menu_pe_chamberid') }],
        CHAMBER_NAME: [{ required: true, message: this.$t('tb_menu_pe_chambername') }],
        CHAMBER_STATE: [{ required: true, message: this.$t('tb_menu_chamberstatus') }],
      },
    };
  },
  
  created() {
    this.$nextTick(() => {
      this.searchEvent();
      const xTable = this.$refs.xTable;
      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar);
    });
    this.initComboEqpType();
  },
  watch: {
    "searchForm.EQP_TYPE": {
      handler(newVal, oldVal) {
        if (newVal)
          this.initComboEqpModel({ value: newVal, $event: MouseEvent });
      },
    },
    "searchForm.MODEL_ID": {
      handler(newVal, oldVal) {
        if (newVal)
          this.initModelWithRelated({ value: newVal, $event: MouseEvent });
      },
    },
  },
  methods: {
    formatChamberState({ cellValue }) {
      var fmtVal = "";
      this.chamberStateList.forEach((item, index) => {
        if (item.value === cellValue) {
          fmtVal = item.label;
        }
      });
      return fmtVal;
    },
    initComboEqpType() {
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpType().then((res) => {
          let newList = [];
          this.$utils.toArray(res.data).forEach((item) => {
            newList.push({
              id: item.ENUM_VAL,
              value: item.ENUM_VAL,
              label: item.ENUM_VAL,
            });
          });
          this.eqpTypeList = newList;
          resolve(this.eqpTypeList);
        });
      });
    },
    initComboEqpModel(elem) {
      let eqpType = elem.value;
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
          let newList = [];
          this.$utils.toArray(res.data).forEach((item) => {
            newList.push({
              id: item.MODEL_ID,
              value: item.MODEL_ID,
              label: item.MODEL_ID,
            });
          });
          this.eqpModelList = newList;
          if (newList && newList.length > 0) {
            this.$set(this.searchForm, "MODEL_ID", newList[0]["value"]);
          } else {
            this.$set(this.searchForm, "MODEL_ID", "");
          }
          resolve(this.eqpModelList);
        });
      });
    },
    initComboEqpId(modelId) {
      let eqpType = this.$refs.searchForm.data.EQP_TYPE
        ? this.$refs.searchForm.data.EQP_TYPE
        : "";
      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
          let newList = [];
          //newList.push({ id: "ALL", value: "ALL", label: "ALL" });
          if (res.status == "200" && res.statusText == "OK") {
            this.$utils.toArray(res.data).forEach((item, index) => {
              newList.push({
                id: item.EQP_ID,
                value: item.EQP_ID,
                label: item.EQP_ID,
              });
            });
          }
          this.eqpList = this.$utils.toArray(newList);
          if (newList && newList.length > 0) {
            this.$set(this.searchForm, "EQP_ID", newList[0]["value"]);
          } else {
            this.$set(this.searchForm, "EQP_ID", "");
          }
          resolve(this.eqpList);
        });
      });
    },
    initModelWithRelated(elem) {
      let modelId = elem.value;
      this.initComboEqpId(modelId);
    },
    getTable() {
      // let eqpType=this.$refs.searchForm.data.EQP_TYPE?this.$refs.searchForm.data.EQP_TYPE:''
      // let modelId=this.$refs.searchForm.data.MODEL_ID?this.$refs.searchForm.data.MODEL_ID:''
      let eqpId = this.$refs.searchForm.data.EQP_ID
        ? this.$refs.searchForm.data.EQP_ID
        : "";
      let chamberId = this.$refs.searchForm.data.CHAMBER_ID
        ? this.$refs.searchForm.data.CHAMBER_ID
        : "";
      let chamberState = this.$refs.searchForm.data.CHAMBER_STATE
        ? this.$refs.searchForm.data.CHAMBER_STATE
        : "";
      // if(!eqpId){
      //     this.$message({type:'warning', message: '请选择查询的设备编号！'})
      //     return;
      // }
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;

      return new Promise((resolve) => {
        this.$api.Recipe.GetChamberList(
          eqpId,
          chamberId,
          chamberState,
          currentPage,
          pageSize
        ).then((result) => {
          if (result) {
            if (result.data.IsOk) {
              if (result.data&&result.data.list.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.list.length == 0) {
              this.$show.not_find_data();
            }
              this.tableData = result.data.list;
              this.tablePage1.totalResult = result.data.recordsTotal;
              this.loading = false;

              resolve();
            } else {
              this.tableData = [];
              this.tablePage1.totalResult = 0;
              this.loading = false;
              this.$show.openFailed(result.data.Msg);
              resolve();
            }
          }
        });
      });
    },
    handlePageChange({ currentPage, pageSize }) {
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
      this.$set(this.searchForm, "EQP_ID", "");
      this.$set(this.searchForm, "MODEL_ID", "");
      this.$set(this.searchForm, "EQP_TYPE", "");
      this.$set(this.searchForm, "CHAMBER_ID", "");
      this.$set(this.searchForm, "CHAMBER_STATE", "");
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
    submitEvent() {
      if (this.formData.EQP_ID.length > 0) {
        this.loading = true;
        console.log(this.formData);

        if (this.formData.isNew) {
          this.$api.Recipe.InsertChamber(this.formData)
            .then((result) => {
              if (result) {
                console.log(result);
                if (result.data.isOk == true) {
                  this.$show.execSuccess();
                  this.getTable();
                  this.showChamberEdit = false;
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
        } else {
          this.$api.Recipe.SaveChamber(this.formData)
            .then((result) => {
              if (result) {
                console.log(result);
                if (result.data.isOk == true) {
                  this.$show.execSuccess();
                  this.getTable();
                  this.showChamberEdit = false;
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
      } else {
        this.$show.openWarning(this.$t('tb_menu_emp_eqpid')); //"枚举数据值不能为空"
        return;
      }
    },
    addChamberEvent() {
      if (this.searchForm.EQP_ID === "") {
        this.$show.openWarning(this.$t('tb_menu_cho_Chamber')); //"添加 Chamber 时请选择 EQP_ID "
        return;
      }

      this.formData = {
        EQP_ID: this.searchForm.EQP_ID,
        CHAMBER_ID: "CH0",
        CHAMBER_NAME: "",
        CHAMBER_STATE: "Down",
        isNew: true,
      };
      this.selectRow = null;
      this.showChamberEdit = true;

      // if(this.searchForm.EQP_ID===""){
      //     this.$show.openWarning("添加 Chamber 时请选择 EQP_ID ")  //"添加 Chamber 时请选择 EQP_ID "
      //     return;
      // }
      // const xTable = this.$refs.xTable
      // xTable.createRow({
      //     EQP_ID: this.eqpList[0].value,
      //     CHAMBER_ID: '',
      //     CHAMBER_STATE: 'Down',
      //     isNew: true
      // }).then(newRow => {
      //     // 插入到第一行
      //     this.tableData.unshift(newRow)
      //     xTable.syncData().then(() => xTable.setActiveRow(newRow))
      // })
    },
    editChamberEvent(row) {
      // this.$refs.xTable.setActiveRow(row)

      this.formData = {
        EQP_ID: row.EQP_ID,
        CHAMBER_ID: row.CHAMBER_ID,
        CHAMBER_NAME: row.CHAMBER_NAME,
        CHAMBER_STATE: row.CHAMBER_STATE,
        isNew: false,
      };
      this.selectRow = row;
      this.showChamberEdit = true;
    },
    saveChamberEvent(row) {
      this.$refs.xTable.clearActived().then(() => {
        this.loading = true;
        console.log(row);
        if (row.EQP_ID.length > 0) {
          if (row.isNew) {
            this.$api.Recipe.InsertChamber(row)
              .then((result) => {
                if (result) {
                  console.log(result);
                  if (result.data.isOk == true) {
                    this.$show.execSuccess();
                    this.getTable();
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
          } else {
            this.$api.Recipe.SaveChamber(row)
              .then((result) => {
                if (result) {
                  console.log(result);
                  if (result.data.isOk == true) {
                    this.$show.execSuccess();
                    this.getTable();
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
        } else {
          this.$show.openWarning(this.$t('tb_menu_emp_eqpid')); //"枚举数据值不能为空"
          //this.queryEnumEvent();
          return;
        }
      });
    },
    cancelChamberEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        // 还原行数据
        xTable.revertData(row);
      });
      this.getTable();
    },
    delChamberEvent(row) {
      this.$confirm(this.$t('alert_enum_002')).then((type) => {
        //'您确定要删除该枚举数据?'
        if (type === "confirm") {
          this.loading = true;
          console.log(row);
          this.$api.Recipe.DelChamber(row)
            .then((result) => {
              if (result) {
                console.log(result);
                if (result.data.isOk == true) {
                  this.$show.execSuccess();
                  this.getTable();
                } else if (result.data.isOk == false) {
                  this.$show.openFailed(result.data.message);
                }
                this.loading = false;
                //this.$message({type:'success', message: '保存成功'})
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