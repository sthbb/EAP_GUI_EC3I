<!--AU LOGIN-->
<template>
  <el-container class="content">
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="20">
          <vxe-form ref="searchForm" :data="searchForm">
            <vxe-form-item :title="$t('tb_menu_eqp')" field="EQP_ID">
              <template v-slot>
                <vxe-select
                  style="width: 100%;"
                  v-model="searchForm.EQP_ID"
                  filterable
                  :placeholder="$t('please_choose')"
                >
                  <vxe-option
                    v-for="item in EqpList"
                    :key="item.EQP_ID"
                    :label="item.EQP_ID"
                    :value="item.EQP_ID"
                  >
                  </vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item title="CarrierId" field="CARRIER_ID">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.CARRIER_ID"
                  :placeholder="$t('tb_menu_pe_carrierid')"
                  type="text"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_menu_user')" field="MES_USER">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.MES_USER"
                  :placeholder="$t('tb_menu_pe_MESuser')"
                  type="text"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item
              :title="$t('frm_item_strip_modifyRecords_dateRange')"
            >
              <el-date-picker
                v-model="searchForm.DateRange"
                type="daterange"
                :range-separator="$t('tg_till')"
                :start-placeholder="$t('tb_menu_startdate')"
                :end-placeholder="$t('tb_menu_enddate')"
              >
              </el-date-picker>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="4">
          <vxe-toolbar
            custom
            ref="Toolbar"
            style="postion:absolute; bottom: 0; right: 10px;"
          >
            <template v-slot:tools>
              <vxe-button
                type="submit"
                icon="fa fa-search"
                @click="searchEvent"
                >{{ $t("a_Query") }}</vxe-button
              >
              <vxe-button @click="showCreateOrEdit" icon="fa fa-plus">{{
                $t("a_add")
              }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>
    <el-main>
      <vxe-table
        ref="xTable"
        border
        show-header-overflow
        show-overflow
        highlight-hover-row
        highlight-current-row
        header-align="center"
        :height="AULoginTableH"
        :data="AULoginData"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EQP_ID"
          :title="$t('tb_menu_eqp')"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="CARRIER_ID"
          title="CarrierId"
        ></vxe-table-column>
        <vxe-table-column
          field="MES_USER"
          :title="$t('tb_menu_MESUSER')"
        ></vxe-table-column>
        <vxe-table-column
          field="EVENT_USER"
          :title="$t('tb_menu_user')"
          align="center"
        ></vxe-table-column>
        <vxe-table-column
          field="EVENT_TIME"
          :title="$t('tb_menu_actiontime')"
          width="180"
          align="center"
        ></vxe-table-column>
        <vxe-table-column :title="$t('btn_action')" align="center" width="120">
          <template v-slot="{ row }">
            <vxe-button
              icon="fa fa-pencil"
              :title="$t('btn_edit')"
              type="text"
              @click="OpenEditModal(row)"
            ></vxe-button>
            <vxe-button
              icon="fa fa-trash"
              status="danger"
              :title="$t('btn_del')"
              type="text"
              @click="delAuLogin(row)"
            ></vxe-button>
          </template>
        </vxe-table-column>
      </vxe-table>
    </el-main>
    <el-footer>
      <vxe-pager
        :loading="loading"
        :current-page="AuLogintablePage.currentPage"
        :page-size="AuLogintablePage.pageSize"
        :total="AuLogintablePage.totalResult"
        :layouts="[
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'FullJump',
          'Sizes',
          'Total',
        ]"
        style="background: #fff"
        @page-change="handleAuLoginPageChange"
      >
      </vxe-pager>
    </el-footer>

    <vxe-modal
      :title="editDisable ? this.$t('a_edit') : this.$t('btn_enum_insert')"
      v-model="CreateOrEditdialogVisible"
      width="400"
      destroy-on-close
      :before-close="handleCreateOrEditClose"
    >
      <vxe-form
        ref="AULoginForm"
        :data="AULoginFormObj"
        title-width="90px"
        :rules="AuLoginRules"
        title-align="right"
      >
        <vxe-form-item :title="$t('tb_menu_eqp')" field="EQP_ID">
          <!--                    <el-input v-model="AULoginFormObj.EQP_ID" :disabled="editDisable" placeholder="请输入设备"></vxe-input >-->
          <vxe-select
            v-model="AULoginFormObj.EQP_ID"
            filterable
            :placeholder="$t('please_choose')"
            :disabled="editDisable"
          >
            <vxe-option
              v-for="item in EqpList"
              :key="item.EQP_ID"
              :label="item.EQP_ID"
              :value="item.EQP_ID"
            >
            </vxe-option>
          </vxe-select>
        </vxe-form-item>
        <vxe-form-item title="CarrierId" field="CARRIER_ID">
          <vxe-input
            v-model="AULoginFormObj.CARRIER_ID"
            :disabled="editDisable"
            :placeholder="$t('tb_menu_pe_carrierid')"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_MESUSER')" field="MES_USER">
          <vxe-input
            v-model="AULoginFormObj.MES_USER"
            :placeholder="$t('tb_menu_pe_MESuser')"
          ></vxe-input>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_menu_MESpassword')" field="MES_PASSWORD">
          <vxe-input
            v-model="AULoginFormObj.MES_PASSWORD"
            :placeholder="$t('tb_menu_en_MESpassword')"
          ></vxe-input> </vxe-form-item
        ><br />
        <vxe-form-item style="float: right">
          <vxe-button @click="handleCreateOrEditClose">{{
            $t("btn_cancel")
          }}</vxe-button>
          <vxe-button status="primary" @click="onSubmit">{{
            $t("login_button_confirm")
          }}</vxe-button>
        </vxe-form-item>
      </vxe-form>
    </vxe-modal>
  </el-container>
</template>

<script>
export default {
  name: "auLogin",
  data() {
    return {
      searchForm: {
        EQP_ID: "",
        CARRIER_ID: "",
        MES_USER: "",
        DateRange: [new Date().setDate(new Date().getDate() - 365), new Date()],
      },
      CreateOrEditdialogVisible: false,
      AULoginData: [],
      AULoginFormObj: {
        EQP_ID: "",
        LOT_ID: "",
        MES_USER: "",
        MES_PASSWORD: "",
        EVENT_TIME: "",
        PASSWORD: "",
      },
      loading: false,
      AuLogintablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      AULoginTableH: "100%",
      AuLoginRules: {
        EQP_ID: [
          {
            required: true,
            message: this.$t("tb_menu_pe_eqpid"),
            trigger: "blur",
          },
        ],
        CARRIER_ID: [
          {
            required: true,
            message: this.$t("tb_menu_pe_carrierid"),
            trigger: "blur",
          },
        ],
        MES_USER: [
          {
            required: true,
            message: this.$t("tb_menu_pe_MESuser"),
            trigger: "blur",
          },
        ],
        MES_PASSWORD: [
          {
            required: true,
            message: this.$t("tb_menu_en_MESpassword"),
            trigger: "blur",
          },
        ],
      },
      editDisable: false,
      EqpList: [],
    };
  },
  created() {
     this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.Toolbar);
    });
    this.getTable(true);
    this.GetAllEqp();
  },
  methods: {
    searchEvent() {
      // 清除所有状态
      // this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable(true);
    },
    resetEvent() {
      this.searchForm = {
        EQP_ID: "",
        CARRIER_ID: "",
        MES_USER: "",
        DateRange: [new Date().setDate(new Date().getDate() - 365), new Date()],
      };
    },
    getTable(isShowMsg) {
      // this.searchForm.CARRIER_ID = this.searchForm.CARRIER_ID ? this.searchForm.CARRIER_ID:""
      this.$api.rms
        .GetAllMesLogin(
          this.searchForm.CARRIER_ID,
          this.searchForm.EQP_ID,
          this.searchForm.MES_USER,
          this.$utils.toDateString(this.searchForm.DateRange[0]),
          this.$utils.toDateString(this.searchForm.DateRange[1]),
          this.AuLogintablePage.currentPage,
          this.AuLogintablePage.pageSize
        )
        .then((res) => {
          if (isShowMsg) {
            if (res.data.total == 0) {
              this.$show.not_find_data();
            } else {
              this.$show.showMsg(res);
            }
          }
          if (res.data.isOk) {
            this.AULoginData = res.data.data;
            this.AuLogintablePage.totalResult = res.data.total;
          } else {
            this.AULoginData = [];
          }
        });
    },
    handleCreateOrEditClose() {
      this.AULoginFormObj = {
        EQP_ID: "",
        CARRIER_ID: "",
        MES_USER: "",
        MES_PASSWORD: "",
        EVENT_TIME: "",
        PASSWORD: "",
      };
      this.CreateOrEditdialogVisible = false;
    },
    showCreateOrEdit() {
      this.editDisable = false;
      this.CreateOrEditdialogVisible = true;
      this.AULoginFormObj = {
        EQP_ID: "",
        CARRIER_ID: "",
        MES_USER: "",
        MES_PASSWORD: "",
        EVENT_TIME: "",
        PASSWORD: "",
      };
    },
    //提交新增或者修改表单
    async onSubmit() {
      const errMap = await this.$refs.AULoginForm.validate().catch(
        (errMap) => errMap
      );
      if (errMap) {
        return;
      }
      let params = {
        CARRIER_ID: this.AULoginFormObj.CARRIER_ID,
        EQP_ID: this.AULoginFormObj.EQP_ID,
        MES_USER: this.AULoginFormObj.MES_USER,
        MES_PASSWORD: this.AULoginFormObj.MES_PASSWORD,
        EVENT_TIME: this.AULoginFormObj.EVENT_TIME,
      };
      if (this.AULoginFormObj.EVENT_TIME.length != 0) {
        //更新时判断密码是否修改
        params.MES_PASSWORD =
          this.AULoginFormObj.MES_PASSWORD == "******"
            ? this.AULoginFormObj.PASSWORD
            : this.AULoginFormObj.MES_PASSWORD;
      }
      this.$api.rms.CreateOrUpdateMesLogin(params).then((res) => {
        this.$show.showMsg(res);
        if (res.data.isOk) {
          this.CreateOrEditdialogVisible = false;
          this.reload();
          this.getTable(false);
        }
      });
    },
    handleAuLoginPageChange({ currentPage, pageSize }) {
      this.AuLogintablePage.currentPage = currentPage;
      this.AuLogintablePage.pageSize = pageSize;
      this.searchEvent();
    },
    OpenEditModal(row) {
      this.editDisable = true;
      this.AULoginFormObj = {
        EQP_ID: row.EQP_ID,
        CARRIER_ID: row.CARRIER_ID,
        MES_USER: row.MES_USER,
        MES_PASSWORD: "******",
        PASSWORD: row.MES_PASSWORD,
        EVENT_TIME: row.EVENT_TIME,
      };
      this.CreateOrEditdialogVisible = true;
    },
    delAuLogin(row) {
      this.$confirm(this.$t("tb_menu_del_data")).then((type) => {
        //'您确定要删除该数据?'
        if (type === "confirm") {
          this.loading = true;
          let param = {
            list: [
              {
                EQP_ID: row.EQP_ID,
                CARRIER_ID: row.CARRIER_ID,
              },
            ],
          };
          this.$api.rms
            .DelMesLogin(param)
            .then((result) => {
              if (result) {
                this.$show.showMsg(result);
                if (result.data.isOk == true) {
                  this.getTable(false);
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
    GetAllEqp() {
      this.$api.eqpManagement.GetAllEqp().then((res) => {
        this.EqpList = res.data;
      });
    },
    reload() {
      this.searchForm = {
        EQP_ID: this.searchForm.EQP_ID,
        CARRIER_ID: this.searchForm.CARRIER_ID,
        MES_USER: this.searchForm.MES_USER,
        DateRange: [new Date().setDate(new Date().getDate() - 365), new Date()],
      };
      this.searchForm.DateRange[1] = new Date().getTime() + 3600 * 1000 * 24;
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