<template>
  <div>
    <vxe-toolbar
      ref="xToolbar"
      :refresh="{ query: reload }"
      export
      custom
      style="background: #fff; padding-right: 10px"
    >
      <template v-slot:tools>
        <vxe-button
          @click="insertEvent"
          icon="fa fa-plus"
          style="margin-right: 10px"
          >{{ $t("a_add") }}</vxe-button
        >
      </template>
    </vxe-toolbar>
    <vxe-table
      id="groupPermissionTable"
      highlight-hover-row
      style="height: calc(100vh - 177px); background-color: white"
      border
      resizable
      keep-source
      ref="xTable"
      :custom-config="{ storage: true }"
      :export-config="{}"
      :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }"
      :data="tbData"
    >
      <vxe-table-column
        field="GROUP_ID"
        :title="$t('tb_GROUP_ID')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="GROUP_NAME"
        :title="$t('tb_GROUP_NAME')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="FAC_ID"
        :title="$t('tb_FAC_ID')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column
        field="GROUP_DESC"
        :title="$t('tb_GROUP_DESC')"
        :edit-render="{ name: 'input' }"
      ></vxe-table-column>
      <vxe-table-column :title="$t('a_action')" align="center">
        <template v-slot="{ row }">
          <template v-if="$refs.xTable.isActiveByRow(row)">
            <vxe-button
              status="success"
              size="mini"
              icon="fa fa-check"
              @click="addGroup(row)"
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
              @click="editEvent(row)"
            ></vxe-button>
            <vxe-button
              type="text"
              status="danger"
              icon="fa fa-trash"
              :title="$t('btn_del')"
              @click="delGroup(row)"
            ></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>
    <vxe-modal
      ref="xModal"
      v-model="showEdit"
      :title="$t('tb_edit_and_save')"
      width="800"
      show-zoom
      destroy-on-close
      @zoom="zoomEvent"
    >
      <template v-slot:default>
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
            :title="$t('tb_GROUP_ID')"
            field="GROUP_ID"
            span="10"
            title-width="60px"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_GROUP_NAME')"
            field="GROUP_NAME"
            span="6"
            title-width="100px"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_FAC_ID')"
            field="FAC_ID"
            span="6"
            title-width="100px"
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
          <el-row>
            <el-col :span="24">
              <vxe-toolbar
                style="padding: 0 !important"
                :refresh="{ query: getTree }"
              >
                <template v-slot:buttons>
                  <vxe-button
                    @click="$refs.xTree.setAllTreeExpansion(true)"
                    icon="fa fa-angle-double-down"
                    >{{ $t("a_tree_all_expansion") }}</vxe-button
                  >
                  <vxe-button
                    @click="$refs.xTree.clearTreeExpand()"
                    icon="fa fa-angle-double-up"
                    >{{ $t("a_clear_tree_expand") }}</vxe-button
                  >
                  <vxe-button @click="$refs.xTree.revertData()">{{
                    $t("a_revert_data")
                  }}</vxe-button>
                  <vxe-button @click="save" status="primary">{{
                    $t("a_save_all")
                  }}</vxe-button>
                  <vxe-button @click="$refs.xModal.close()">{{
                    $t("a_close")
                  }}</vxe-button>
                </template>
              </vxe-toolbar>
              <vxe-table
                border
                resizable
                keep-source
                ref="xTree"
                row-id="MENU_ID"
                max-height="400"
                :tree-config="{}"
                :edit-config="{
                  trigger: 'click',
                  mode: 'cell',
                  showStatus: true,
                  autoClear: true,
                }"
                :data="treeData"
              >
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
            </el-col>
          </el-row>
        </vxe-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
export default {
  data() {
    return {
      loading: false,
      showEdit: false,
      formData: null,
      treeData: [],
      tbData: [],
      groupIdOptionsXAll: [],
    };
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.xToolbar);
    });
    this.getData();
  },
  methods: {
    getData() {
      this.$api.systemManagement.getAllUserGroup().then((res) => {
        this.tbData = res.data;
      });
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getData();
    },
    getTree() {
      this.$api.systemManagement
        .getUserGroupPermission(this.formData.GROUP_ID)
        .then((res) => {
          this.treeData = this.$utils.toArrayTree(res.data, {
            key: "MENU_ID",
            parentKey: "PARENT_ID",
            children: "children",
            sortKey: "INDEX",
          });
        });
    },
    editEvent(row) {
      if (
        row.GROUP_ID == null ||
        row.GROUP_ID == "" ||
        row.GROUP_ID == undefined
      )
        return;
      this.formData = {
        GROUP_ID: row.GROUP_ID,
        GROUP_NAME: row.GROUP_NAME,
        FAC_ID: row.FAC_ID,
      };
      this.getTree();
      this.showEdit = true;
    },
    save() {
      let xTree = this.$refs.xTree;
      let xModal = this.$refs.xModal;
      let upData = xTree.getUpdateRecords();
      this.$api.systemManagement
        .saveUserGroupPermission(upData, this.formData.GROUP_ID)
        .then(() => {
          xModal.close();
          this.$show.saveSuccess();
        })
        .catch((e) => {
          this.$show.savefailed();
          console.error(this.$t("a_save_failed"), e);
        });
    },
    addGroup(row) {
      if (!row["GROUP_ID"]) {
        this.$XModal.message({
          message: this.$t("tb_group_id_cannot_empty"),
          status: "warning",
        });
        return;
      }
      this.$refs.xTable.clearActived().then(() => {
        this.$api.systemManagement
          .saveUserGroup(row)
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
    delGroup(row) {
      if (!row["GROUP_ID"]) {
        this.reload();
        return;
      }
      let data = {
        GROUP_ID: row.GROUP_ID,
      };
      this.$XModal.confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          this.$api.systemManagement
            .delGroup(data)
            .then(() => {
              this.reload();
              this.$show.execSuccess();
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("a_save_failed"), e);
            });
        }
      });
    },
    insertEvent() {
      const xTable = this.$refs.xTable;
      xTable
        .createRow({
          GROUP_ID: "",
          GROUP_NAME: "",
          isNew: true,
        })
        .then((newRow) => {
          // 插入到第一行
          this.tbData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
    },
    cancelEvent(row) {
      const xTable = this.$refs.xTable;
      xTable.clearActived().then(() => {
        if (Number(row.GROUP_ID) == 0) {
          this.tbData.shift();
        }
        // 还原行数据
        xTable.revertData(row);
      });
    },
    zoomEvent({ type, $modal, $event }) {
      let xTree = this.$refs.xTree;
      xTree.recalculate(true);
    },
  },
};
</script>

<style>
.el-scrollbar {
  height: 50vh;
}
.el-scrollbar__wrap {
  overflow-x: hidden !important;
}
</style>
