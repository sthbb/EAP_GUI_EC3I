<template>
  <div>
    <el-row style="background: #fff">
      <el-col :span="20">
        <vxe-form ref="searchForm" :data="searchForm" @submit="searchEvent">
          <vxe-form-item :title="$t('tb_eqplv_facid')" field="FAC_ID">
            <template v-slot>
              <vxe-select
                v-model="searchForm.FAC_ID"
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in facList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="部门" field="DEPT_ID">
            <template v-slot>
              <vxe-select
                v-model="searchForm.DEPT_ID"
                :placeholder="$t('tg_placeholder')"
              >
                <vxe-option
                  v-for="(item, index) in deptIdList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="用户ID" field="USER_ID">
            <template v-slot>
              <vxe-input
                v-model="searchForm.USER_ID"
                :placeholder="$t('tg_placeholder')"
              >
              </vxe-input>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="4">
        <vxe-toolbar
          export
          custom
          ref="toolbar"
          style="position:absolute;bottom: 0;right: 10px"
        >
          <template v-slot:buttons>
            <vxe-button icon="fa fa-search" @click="searchEvent">{{
              $t("a_Query")
            }}</vxe-button>
            <vxe-button
              @click="insertEvent"
              icon="fa fa-plus"
              style="margin-right: 10px"
              >{{ $t("a_add") }}</vxe-button
            >
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>

    <vxe-table
      id="permissionManagementTable"
      highlight-hover-row
      border
      resizable
      keep-source
      ref="xTable"
      :export-config="tableExport"
      :custom-config="{ storage: true }"
      :height="permissionTableHight"
      :toolbar="{ id: 'toolbarMenu', refresh: true, export: true, zoom: true }"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :data="tbData"
    >
      <vxe-table-column
        field="FAC_ID"
        :title="$t('tb_FAC_ID')"
        :edit-render="{ type: 'default' }"
      >
        <template v-slot:edit="{ row }">
          <vxe-select v-model="row.FAC_ID" :transfer="true">
            <vxe-option
              v-for="(item, index) in facList"
              :key="index"
              :value="item.value"
              :label="item.label"
            ></vxe-option>
          </vxe-select>
        </template>
      </vxe-table-column>
      <vxe-table-column
        field="DEPT_ID"
        :title="$t('tb_DEPT_ID')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="USER_ID"
        :title="$t('tb_USER_ID')"
        :edit-render="{ name: 'input' }"
        :filters="[{ data: null }]"
        :filter-render="{ name: 'f_input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="USER_TYPE"
        :title="$t('tb_user_type')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="USER_NAME"
        :title="$t('tb_USER_NAME')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="USER_NAME_EN"
        :title="$t('tb_USER_NAME_EN')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="GROUP_ID"
        :title="$t('tb_GROUP_ID')"
        :edit-render="{ name: '$select', options: groupIdOptionsXAll }"
      ></vxe-table-column>
      <vxe-table-column
        field="LANG"
        :title="$t('tb_LANG')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        :title="$t('a_action')"
        width="220"
        align="center"
        fixed="right"
      >
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button
              status="success"
              size="mini"
              icon="fa fa-check"
              @click="saveUser(row)"
            ></vxe-button>
            <vxe-button
              status="danger"
              size="mini"
              icon="fa fa-remove"
              @click="cancelEvent(row)"
            ></vxe-button>
          </template>
          <template v-else>
            <vxe-button
              type="text"
              icon="fa fa-pencil"
              :title="$t('btn_edit')"
              @click="$refs.xTable.setActiveRow(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              status="primary"
              icon="fa fa-shield"
              :title="$t('tb_editpermission')"
              @click="editPermission(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              status="warning"
              icon="fa fa-key fa-rotate-90"
              :title="$t('master_changepwd')"
              @click="editPassword(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              status="danger"
              icon="fa fa-trash"
              :title="$t('btn_del')"
              @click="delUser(row)"
            ></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>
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
      @page-change="handlePageChange1"
    >
    </vxe-pager>
    <vxe-modal
      ref="xModal"
      v-model="showEdit"
      :title="this.$t('tb_login_changepwd')"
      width="400"
      height="450"
      resize
      destroy-on-close
    >
      <template v-slot>
        <el-form
          ref="changePwd"
          :model="changePwd"
          :rules="changepwdRules"
          auto-complete="on"
          label-position="left"
        >
          <el-form-item prop="username">
            <span>用户名</span>
            <el-input
              ref="username"
              v-model="rowData.USER_ID"
              name="username"
              type="text"
              tabindex="1"
              auto-complete="on"
              disabled
            />
          </el-form-item>
          <el-form-item prop="newpassword">
            <span>新密码</span>
            <el-input
              ref="username"
              v-model="changePwd.newpassword"
              name="username"
              tabindex="1"
              auto-complete="on"
              key="password"
              type="password"
            />
          </el-form-item>
          <el-form-item prop="newpasswordconfirm">
            <span>确认新密码</span>
            <el-input
              ref="username"
              v-model="changePwd.newpasswordconfirm"
              name="username"
              tabindex="1"
              auto-complete="on"
              key="password"
              type="password"
            />
          </el-form-item>
          <el-button
            type="primary"
            style="width:100px;margin-left:30px;"
            @click="changepwdConfirm"
            >{{$t('login_button_confirm')}}</el-button
          >
          <el-button
            type="info"
            style="width:100px;margin-left:80px;"
            @click="changepwdCancle"
            >{{$t('btn_cancel')}}</el-button
          >
        </el-form>
      </template>
    </vxe-modal>

    <vxe-modal
      class="permissionModal"
      ref="xPermissionModal"
      v-model="showPermissionEdit"
      :title="$t('tb_edit_and_save')"
      width="800"
      resize
      destroy-on-close
      @zoom="resetPermissionModalHeight()"
    >
      <vxe-form :data="formData" title-align="right" title-width="100px">
        <!--基本信息-->
        <vxe-form-item
          :title="$t('tb_basic_info')"
          span="24"
          title-align="left"
          title-width="200px"
          :title-prefix="{ icon: 'fa fa-address-card-o' }"
        ></vxe-form-item>
        <vxe-form-item
          :title="$t('tb_USER_ID')"
          field="USER_ID"
          span="10"
          title-width="60px"
          :item-render="{ name: 'input', attrs: { disabled: true } }"
        ></vxe-form-item>
        <vxe-form-item
          :title="$t('tb_user_type')"
          field="USER_TYPE"
          span="6"
          title-width="100px"
          :item-render="{ name: 'input', attrs: { disabled: true } }"
        ></vxe-form-item>
        <vxe-form-item
          :title="$t('tb_DEPT_ID')"
          field="DEPT_ID"
          span="6"
          title-width="60px"
          :item-render="{ name: 'input', attrs: { disabled: true } }"
        ></vxe-form-item>
        <!--权限-->
        <vxe-form-item
          :title="$t('tb_permission_manger')"
          span="12"
          title-align="left"
          title-width="200px"
          :title-prefix="{ icon: 'fa fa-check-circle-o' }"
        ></vxe-form-item>
      </vxe-form>
      <vxe-toolbar style="padding: 0 !important;" :refresh="{ query: getTree }">
        <template v-slot:buttons>
          <vxe-button
            @click="$refs.xTree.setAllTreeExpansion(true)"
            icon="fa fa-angle-double-down"
          >
            {{ $t("a_tree_all_expansion") }}
          </vxe-button>
          <vxe-button
            @click="$refs.xTree.clearTreeExpand()"
            icon="fa fa-angle-double-up"
          >
            {{ $t("a_clear_tree_expand") }}
          </vxe-button>
          <vxe-button @click="$refs.xTree.revertData()">{{
            $t("a_revert_data")
          }}</vxe-button>
          <vxe-button @click="save" status="primary">{{
            $t("a_save_all")
          }}</vxe-button>
          <vxe-button @click="$refs.xPermissionModal.close()">{{
            $t("a_close")
          }}</vxe-button>
        </template>
      </vxe-toolbar>
      <vxe-table
        border
        resizable
        highlight-hover-row
        highlight-current-row
        row-id="MENU_ID"
        :height="permissionModalHeight"
        :tree-config="{ children: 'children' }"
        keep-source
        ref="xTree"
        :edit-config="{
          trigger: 'click',
          mode: 'cell',
          showStatus: true,
          autoClear: true,
        }"
        :data="treeData"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
        ></vxe-table-column>
        <vxe-table-column
          field="MENU_ID"
          :title="$t('tb_menu_id')"
          tree-node
        ></vxe-table-column>
        <vxe-table-column
          field="VIEW_TYPE"
          :title="$t('tb_view_type')"
        ></vxe-table-column>
        <vxe-table-column
          field="NAME"
          :title="$t('tb_menu_name')"
        ></vxe-table-column>
        <vxe-table-column
          field="CHECKED"
          :title="$t('tb_is_show')"
          align="center"
          width="100"
          :edit-render="{ name: 'switch' }"
        ></vxe-table-column>
      </vxe-table>
    </vxe-modal>
  </div>
</template>

<script>
export default {
  data() {
    const validatePassword = (rule, value, callback) => {
      if (value.length < 1) {
        callback(new Error(this.$t("login_validate1")));
      } else {
        callback();
      }
    };
    return {
      loading: false,
      showEdit: false,
      showPermissionEdit: false,
      formData: null,
      treeData: [],
      tbData: [],
      permissionTableHight: window.innerHeight - 221,
      permissionModalHeight: 400,
      tableExport: {
        // 默认选中类型
        type: "csv",
        // 自定义类型
        types: ["csv", "html", "xml", "txt"],
      },
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      groupIdOptionsXAll: [],
      searchForm: {
        FAC_ID: "",
        DEPT_ID: "",
        USER_ID: "",
      },
      changePwd: {
        newpassword: "",
        newpasswordconfirm: "",
      },
      changepwdRules: {
        newpassword: [
          { required: true, trigger: "blur", validator: validatePassword },
        ],
        newpasswordconfirm: [
          { required: true, trigger: "blur", validator: validatePassword },
        ],
      },
      loginForm: {
        username: "",
        password: "123456",
      },
      facList: [],
      deptIdList: [
        { value: "", label: "ALL" },
        { value: "WS", label: "WS" },
      ],
      rowData: {},
    };
  },
  created() {
    let userId = this.$storage.user.get().user_id;
    this.loginForm.username = userId;
    let result = this.checkAdmin();
    if (result) {
      this.getData();
    } else {
      this.searchEvent(userId);
    }
    this.getGroupIdList();
    this.initComboEqpFactory();
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.toolbar)
    })
  },
  mounted() {
    window.onresize = () => {
      this.permissionTableHight = window.innerHeight - 221;
    };
  },
  methods: {
    initComboEqpFactory() {
        this.$api.Common.getEqpFactory().then((res) => {
          this.facList = res.data.map(m=>{
            return {
              value:m,
              label:m
            }
          });
          if (this.facList && this.facList.length > 0) {
            this.facList.unshift({value:'',label:'ALL'});
            this.searchForm.FAC_ID=this.facList[0].value;
          }
        });
    },
    getData() {
      
      let paramData={
        userId : this.searchForm.USER_ID ?? "",
        facId : this.searchForm.FAC_ID ?? "",
        deptId : this.searchForm.DEPT_ID ?? "",
        currentPage : this.tablePage.currentPage,
        pageSize : this.tablePage.pageSize
      }
      this.$api.systemManagement
        .getAllUserPage(paramData)
        .then((res) => {
          this.tbData = res.data;
          this.tablePage.totalResult = this.tbData
            ? this.tbData[0].TOTAL
            : 0;
          this.loading = false;
        });
    },
    getGroupIdList() {
      this.$api.systemManagement.getGroupList().then((res) => {
        if (res) {
          Object.assign(this.groupIdOptionsXAll, res.data);
        }
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getData();
    },
    getTree() {
      this.$api.systemManagement
        .getUserPermission(this.formData.USER_ID)
        .then((res) => {
          this.treeData = this.$utils.toArrayTree(res.data, {
            key: "MENU_ID",
            parentKey: "PARENT_ID",
            children: "children",
            sortKey: "INDEX",
          });
        });
    },
    editPermission(row) {
      if (!this.checkAdmin()) {
        this.$message.info("暂时未为您开通此功能！");
        return;
      }
      this.formData = {
        USER_ID: row.USER_ID,
        USER_TYPE: row.USER_TYPE,
        DEPT_ID: row.DEPT_ID,
      };
      this.getTree();
      this.showPermissionEdit = true;
      this.permissionModalHeight = 400;
    },
    cancelEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        if (row.ID && row.ID == -1) {
          this.tbData.shift();
        }
        // 还原行数据
        xTable.revertData(row);
      });
    },
    save() {
      if (!this.checkAdmin()) {
        this.$message.info("暂时未为您开通此功能！");
        return;
      }
      let xTree = this.$refs.xTree;
      let xModal = this.$refs.xModal;
      let upData = xTree.getUpdateRecords();
      this.$api.systemManagement
        .saveUserPermission(upData, this.formData.USER_ID)
        .then(() => {
          xModal.close();
          this.$show.saveSuccess();
        })
        .catch((e) => {
          this.$show.savefailed();
          console.error(this.$t('a_save_failed'), e);
        });
      this.getData();
    },
    insertEvent() {
      if (!this.checkAdmin()) {
        this.$message.info("暂时未为您开通此功能！");
        return;
      }
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          ID: -1,
          USER_ID: "",
        })
        .then((newRow) => {
          // 插入到第一行
          this.tbData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    saveUser(row) {
      if (!this.checkAdmin()) {
        this.$message.info("暂时未为您开通此功能！");
        return;
      }
      this.$refs.xTable.clearActived().then(() => {
        this.$api.systemManagement
          .saveNewUser(row)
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
    delUser(row) {
      if (!this.checkAdmin()) {
        this.$message.info("暂时未为您开通此功能！");
        return;
      }
      if (row.ID && row.ID == -1) {
        this.reload();
        return;
      }
      this.$XModal.confirm("确认删除此条人员信息？").then((type) => {
        if (type === "confirm") {
          let data = {
            USER_ID: row.USER_ID,
          };
          this.$api.systemManagement
            .delUser(data)
            .then(() => {
              this.reload();
              this.$show.execSuccess();
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t('a_save_failed'), e);
            });
        }
      });
    },
    searchEvent(userId) {
      if (this.checkAdmin()) {
          if (this.searchForm.USER_ID != "") {
            this.$api.systemManagement
              .getUserByUserId(this.searchForm.USER_ID)
              .then((res) => {
                this.tbData = res.data;
              });
          } else {
            this.getData();
          }
      } else {
        this.$message.info("并非管理员权限，只可查询自己相关信息！");
        let userIdNow = this.$storage.user.get().user_id;
          this.$api.systemManagement.getUserByUserId(userIdNow).then((res) => {
            this.tbData = res.data;
          });
      }
    },
    checkAdmin() {
      let userId = this.$storage.user.get().user_id;
      return new Promise((resolve) => {
        this.$api.systemManagement.getUserByUserId(userId).then((res) => {
          if ("Administrator" == res.data?.[0]["GROUP_ID"]) {
            resolve(true);
          } else {
            resolve(false);
          }
        });
      });
    },
    editPassword(row) {
      this.showEdit = true;
      this.rowData = row;
      console.log(row);
    },
    changepwdConfirm() {
      this.$refs.changePwd.validate((valid) => {
        if (valid) {
          if (this.changePwd.newpasswordconfirm != this.changePwd.newpassword) {
            this.$show.openFailed(this.$t("login_passwordchange_error"));
            return;
          }
          var data = {
            uid: this.rowData.USER_ID,
            pwd: this.changePwd.newpasswordconfirm,
          };
          this.$api.systemManagement
            .changepwd(data)
            .then((res) => {
              this.changePwd.newpassword = "";
              this.changePwd.newpasswordconfirm = "";
              this.$show.openSuccess(this.$t("login_passwordchange_success"));
              this.$router.push({ path: this.redirect || "/" });
            })
            .catch((e) => {
              console.log("error submit!!");
              this.changePwd.newpassword = "";
              this.changePwd.newpasswordconfirm = "";
              return false;
            });

          this.showEdit = false;
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    changepwdCancle() {
      this.changePwd.newpassword = "";
      this.changePwd.newpasswordconfirm = "";
      this.showEdit = false;
    },
    resetPermissionModalHeight() {
      this.permissionModalHeight =
        document.getElementsByClassName("permissionModal")[0].firstChild
          .offsetHeight - 320;
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage;
      this.tablePage.pageSize = pageSize;
      this.getData();
    },
  },
};
</script>

<style>
.el-scrollbar {
  height: 50vh;
}
.vxe-form {
  background-color: transparent;
}
.el-scrollbar__wrap {
  overflow-x: hidden !important;
}
</style>
