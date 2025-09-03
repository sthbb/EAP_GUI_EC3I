<template>
  <div style="height: 100%; display: flex; flex-direction: column">
    <vxe-form
      ref="SearchFomrRef"
      :data="SearchFormData"
      @submit="handleSearch"
      title-colon
      style="padding: 0 !important; min-width: 998px"
    >
      <div
        style="
          display: flex;
          align-items: center;
          justify-content: space-between;
          padding: 0 1%;
        "
      >
        <div style="margin: 0 !important">
          <vxe-form-item title="RuleID" field="ROULE_ID" reset-value="">
            <template v-slot>
              <vxe-input
                v-model="SearchFormData.ROULE_ID"
                style="width: 120px; min-width: 120px"
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="BIN" field="BIN_KEY" reset-value="">
            <template v-slot>
              <vxe-select
                v-model="SearchFormData.BIN_KEY"
                style="width: 80px; min-width: 80px"
                clearable
                transfer
              >
                <vxe-option
                  v-for="(item, index) in RouleList"
                  :key="index"
                  :label="item.ENUM_VAL_DESC"
                  :value="item.ENUM_VAL"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
        </div>
        <div style="display: flex">
          <vxe-form-item>
            <template v-slot>
              <vxe-button type="submit" icon="fa fa-search">{{
                $t("frm_item_query")
              }}</vxe-button>
              <vxe-button @click="handleSearchReset" icon="fa fa-repeat">{{
                $t("btn_reset")
              }}</vxe-button>
              <vxe-button icon="fa fa-plus" @click="handleAddShow">{{
                $t("btn_add")
              }}</vxe-button>
            </template>
          </vxe-form-item>
          <vxe-toolbar
            custom
            print
            ref="xToolbar"
            :refresh="{ query: reloadPage }"
            style="background-color: white"
          ></vxe-toolbar>
        </div>
      </div>
    </vxe-form>

    <el-row style="flex: auto; min-width: 1000px">
      <el-col :span="14" style="background-color: white; height: 100%">
        <div style="display: flex; flex-direction: column; height: 100%">
          <div style="flex: auto">
            <vxe-table
              border
              show-overflow
              auto-resize
              resizable
              highlight-current-row
              highlight-hover-row
              keep-source
              height="auto"
              align="center"
              ref="xTable"
              :data="tableData"
              @cell-dblclick="dbClick"
            >
              <vxe-column
                type="seq"
                :title="$t('a_log_seq')"
                width="60"
                fixed="left"
              ></vxe-column>
              <vxe-column
                field="ROULE_ID"
                title="Roule ID"
                min-width="100"
              ></vxe-column>
              <vxe-column
                field="BIN_NUMBER"
                width="80"
                :title="$t('colorset_bin_number')"
              ></vxe-column>
              <vxe-column
                min-width="100"
                field="EVENT_USER"
                :title="$t('colorset_Creator')"
              ></vxe-column>
              <vxe-column
                min-width="80"
                field="CUST"
                :title="$t('colorset_cust')"
              ></vxe-column>
              <vxe-column field="right" :title="$t('btn_action')" width="100">
                <template #default="{ row }">
                  <vxe-button
                    type="text"
                    status="danger"
                    icon="fa fa-trash"
                    @click="handelDelRow(row)"
                  ></vxe-button>
                </template>
              </vxe-column>
            </vxe-table>
          </div>
          <div>
            <vxe-pager
              :loading="loading"
              :current-page="tablePage.Page"
              :page-size="tablePage.Size"
              :total="tablePage.totalResult"
              @page-change="handlePageChange"
              style="min-width: 300px; display: flex"
            ></vxe-pager>
          </div>
        </div>
      </el-col>
      <el-col :span="10" style="background-color: white">
        <vxe-table
          border
          show-overflow
          auto-resize
          resizable
          keep-source
          highlight-current-row
          highlight-hover-row
          align="center"
          style="min-height: 2600"
          ref="xTable_Det"
          :data="DetTableData"
        >
          <template #empty> {{ $t("colorset_click_cell") }} </template>
          <vxe-column
            type="seq"
            :title="$t('a_log_seq')"
            width="60"
            min-width="60"
            fixed="left"
          ></vxe-column>
          <vxe-column title="BIN" field="BIN_KEY" min-width="200"> </vxe-column>
          <vxe-column
            :title="$t('colorset_color')"
            min-width="200"
            field="COLOR"
          >
            <template #default="{ row }">
              <div
                class="ColorBlock"
                :style="{ backgroundColor: row.COLOR }"
              ></div>
            </template>
          </vxe-column>
        </vxe-table>
      </el-col>
    </el-row>

    <vxe-modal
      :title="$t('colorset_add_color_rule')"
      width="600"
      min-width="600"
      height="620"
      min-height="620"
      v-model="addModalFlg"
      destroy-on-close
    >
      <template #default>
        <div style="margin: 10px 0px">
          <vxe-button icon="fa fa-plus" @click="handleAddModal_add">{{
            $t("btn_add")
          }}</vxe-button>
        </div>
        <vxe-table
          border
          show-overflow
          auto-resize
          resizable
          keep-source
          ref="addTable"
          height="400"
          align="center"
          key="BIN_KEY"
          :edit-rules="addTableRule"
          :data="addTableData"
          :edit-config="{
            trigger: 'manual',
            mode: 'row',
            autoClear: false,
            showStatus: true,
          }"
        >
          <template #empty>{{ $t("colorset_null_add") }}</template>
          <vxe-column
            type="seq"
            :title="$t('a_log_seq')"
            width="60"
            fixed="left"
          ></vxe-column>
          <vxe-column field="BIN_KEY" title="BIN" :edit-render="{}">
            <template #edit="{ row }">
              <vxe-select v-model="row.BIN_KEY">
                <vxe-option
                  v-for="item in RouleList"
                  :key="item.ENUM_VAL"
                  :label="item.ENUM_VAL_DESC"
                  :value="item.ENUM_VAL"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-column>
          <vxe-column
            field="COLOR"
            :title="$t('colorset_color')"
            :edit-render="{}"
          >
            <template #default="{ row }">
              <div
                class="ColorBlock"
                :style="{ backgroundColor: row.COLOR }"
              ></div>
            </template>
            <template #edit="{ row }">
              <el-color-picker
                color-format="hex"
                v-model="row.COLOR"
                :predefine="predefineColors"
              ></el-color-picker>
            </template>
          </vxe-column>
          <vxe-column
            field="DETAIL"
            :title="$t('tb_menu_remarks')"
            :edit-render="{}"
          >
            <template #edit="{ row }">
              <vxe-input v-model="row.DETAIL"></vxe-input>
            </template>
          </vxe-column>
          <vxe-column
            field="right"
            :title="$t('a_action')"
            width="150"
            :edit-render="{}"
          >
            <template #default="{ row }">
              <vxe-button
                type="text"
                icon="fa fa-pencil-square-o"
                @click="handleAddModal_Edit(row)"
              ></vxe-button>
              <vxe-button
                type="text"
                status="danger"
                icon="fa fa-trash"
                @click="handleAddModal_Remove(row)"
              ></vxe-button>
            </template>
            <template #edit="{ row }">
              <vxe-button
                status="success"
                icon="fa fa-check"
                @click="handleAddModal_Check(row)"
              ></vxe-button>
              <vxe-button
                status="danger"
                icon="fa fa-remove"
                @click="handleAddModal_Reset(row)"
              ></vxe-button>
            </template>
          </vxe-column>
        </vxe-table>
        <vxe-form
          title-align="right"
          title-width="100"
          title-colon
          ref="AddFormRef"
          @submit="handleAddModal_Submit"
          :data="addFormData"
        >
          <vxe-form-item :title="$t('colorset_cust')" field="CUST" :span="12">
            <vxe-input
              v-model="addFormData.CUST"
              :placeholder="$t('colorset_fill_cust')"
            ></vxe-input>
          </vxe-form-item>
          <vxe-form-item :span="12">
            <template #default>
              <vxe-button @click="handleAddModal_ALLReset">{{
                $t("btn_reset")
              }}</vxe-button>
              <vxe-button type="submit">{{ $t("tg_submit") }}</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
export default {
  name: "ColorSet",
  data() {
    return {
      //#region 基础数据
      BINList: [], //BIN数据列
      tableData: [], //主表格数据
      addTableData: [], //添加表格的数据
      DetTableData: [], //明细表格的数据
      booledit: 0,
      RouleList: [],
      //#endregion
      //#region 表单数据
      SearchFormData: {
        BIN_KEY: undefined,
        ROULE_ID: undefined,
      },
      addFormData: {
        CUST: "",
      },
      //#endregion
      //#region ui设置
      tablePage: {
        //分页器
        Page: 1,
        Size: 10,
        totalResult: 0,
      },
      MainTabHeight: 0,
      //预设颜色
      predefineColors: [
        "#ff4500",
        "#ff8c00",
        "#ffd700",
        "#90ee90",
        "#00ced1",
        "#1e90ff",
        "#c71585",
      ],
      //#endregion
      //#region 表单规则
      addTableRule: {
        BIN_KEY: [
          { required: true, message: this.$t("colorset_bin_must") },
          {
            validator: ({ cellValue: BIN_KEY }) => {
              const { addTable } = this.$refs;
              const { tableData } = addTable.getTableData();
              const findFlg = tableData.filter(
                (item) => item.BIN_KEY === BIN_KEY
              );
              if (findFlg.length >= 2) {
                throw new Error(this.$t("colorset_bin_existed"));
              }
            },
          },
        ],
        COLOR: [{ required: true, message: this.$t("colorset_color_must") }],
      },
      //#endregion
      //#region 状态控制
      addModalFlg: false,
      addModalTablModel: "insert",
      tempEditRow: {},
      loading: false,
      //#endregion
    };
  },
  created() {
    this.initList();
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.MainTabHeight = window.innerHeight - 260;
  },
  mounted() {
    window.bind;
    window.onresize = () => {
      let height = window.innerHeight - 260;
      this.MainTabHeight = height < 380 ? 380 : height;
    };
  },
  destroyed() {
    window.onresize = null;
  },
  methods: {
    //#region 获取接口数据
    //获取主表格的数据
    async getTableData() {
      const Page = this.tablePage.Page;
      const Size = this.tablePage.Size;
      let pageStart = (Page - 1) * Size;
      let pageEnd = Size + (Page - 1) * Size;

      let rouleId = this.SearchFormData.ROULE_ID ?? "";
      let binKey = this.SearchFormData.BIN_KEY ?? "";

      this.DetTableData = [];
      try {
        this.loading = true;
        const res = await this.$api.BIN_COLOR.Query(rouleId, binKey);
        console.log(res.data);
        if (res.data.IsOk === true) {
          if (res.data.data) {
            this.tableData = res.data.data.slice(pageStart, pageEnd);
            this.tablePage.totalResult = res.data.data.length;
          } else {
            this.$show.not_find_data();
          }
        } else {
          //错误
          this.$show.openFailed(res.data.Msg);
        }
      } catch (error) {
        this.$show.openFailed(this.$t("NETWORK_FAIL"));
      } finally {
        this.loading = false;
      }
    },

    //获取明细的数据
    async SearchTablDataDet() {
      const res = await this.$api.BIN_COLOR.QueryDet(
        this.SearchFormData.ROULE_ID
      );
      if (res.data.IsOk === true) {
        if (res.data.list) {
          this.DetTableData = res.data.list;
        } else {
          this.$show.not_find_data();
        }
      } else {
        //错误
        this.$show.openFailed(res.data.Msg);
      }
    },

    //获取下拉列表的参数
    initList() {
      this.$api.EAP_ENUM.Query("BIN_TEST").then((res) => {
        this.RouleList = res.data;
      });
    },
    //重新加载页面
    initView() {
      (this.SearchFormData.ROULE_ID = ""),
        (this.SearchFormData = {
          BIN_KEY: "",
          //ROULE_ID:"",
        });
      this.getTableData();
      this.initList();
    },
    //#endregion
    //#region 事件处理
    ///#region 主表格相关事件
    handleSearch() {
      this.getTableData();
    },
    //搜索表单重置
    handleSearchReset() {
      this.initView();
    },
    //处理分页
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.Page = currentPage;
      this.tablePage.Size = pageSize;
      this.getTableData();
    },

    //删除一整个规则
    async handelDelRow(row) {
      const confirm = await this.$XModal.confirm(
        this.$t("colorset_delete_rule")
      );
      if (confirm === "confirm") {
        const res = await this.$api.BIN_COLOR.Deletes({
          ROULE_ID: row.ROULE_ID,
        });
        console.log(res)
        if (res.data.status === 200) {
          this.$XModal.message({
            message: this.$t("colorset_delete_success"),
            status: "success",
          });
          this.reloadPage();
        } else {
          this.$show.openFailed(this.$t("tb_menu_deletefaild"));
        }
      }
    },
    dbClick({ row }) {
      console.log(row.ROULE_ID);
      this.SearchFormData.ROULE_ID = row.ROULE_ID;
      this.SearchTablDataDet();
    },
    //显示添加对话框
    handleAddShow() {
      this.addModalFlg = true;
    },
    //刷新当前表格
    reloadPage() {
      this.getTableData();
      this.initList();
      this.SearchTablDataDet();
    },
    //#endregion

    //#region 处理添加对话框相关事件
    //为表格添加一行，并且进入编辑状态
    async handleAddModal_add() {
      if (this.booledit == 1) {
        this.$show.openFailed(this.$t("save_tip"));
      } else {
        if (!this.$refs.addTable.getActiveRecord()) {
          let { row: newRow } = await this.$refs.addTable.insert({}, null);
          await this.$refs.addTable.setActiveRow(newRow);
          this.addModalTablModel = "insert";
        }
      }
      this.booledit = 1;
    },
    //完成确定编辑
    async handleAddModal_Check(row) {
      this.booledit = 0;
      const { addTable } = this.$refs;
      //校验
      const errMap = await addTable.validate(row).catch((errMap) => errMap);
      if (errMap) {
        return;
      }
      addTable.clearActived();
      //addTable.revertData();
      if (this.addModalTablModel === "insert") {
        this.addTableData.push({ ...row });
      }
    },
    //清空当前的编辑状态
    handleAddModal_Reset(row) {
      this.booledit = 0;
      const { addTable } = this.$refs;
      addTable.clearActived().then(() => {
        // 还原行数据
        if (this.addModalTablModel === "insert") {
          //addTable.remove(row);
          addTable.revertData();
        } else {
          addTable.reloadRow(row);
          this.addTableData = this.addTableData.map((item) => {
            if (item.BIN_KEY === this.tempEditRow.BIN_KEY) {
              return { ...this.tempEditRow };
            } else {
              return item;
            }
          });
          //addTable.revertData()
        }
      });
    },
    //表格进入编辑模式
    async handleAddModal_Edit(row) {
      this.booledit = 1;
      this.$refs.addTable.setActiveRow(row).then(() => {
        this.addModalTablModel = "edit";
        this.tempEditRow = { ...row };
      });
    },
    //移除表格的一项
    handleAddModal_Remove(row) {
      this.booledit = 0;
      this.addTableData = this.addTableData.filter(
        (item) => item.BIN_KEY !== row.BIN_KEY
      );
    },
    //重置表格所有项目
    async handleAddModal_ALLReset() {
      const confirm = await this.$XModal.confirm(
        this.$t("colorset_reset_form")
      );
      if (confirm === "confirm") {
        this.addTableData = [];
        this.addFormData.CUST = "";
      }
    },
    //提交添加表格的数据
    async handleAddModal_Submit() {
      const confirm = await this.$XModal.confirm(
        this.$t("colorset_submit_data")
      );
      if (confirm === "confirm") {
        let newAddTablData = [...this.addTableData];
        let userid = JSON.parse(sessionStorage.User).user_id;
        newAddTablData.forEach((item) => {
          item.CUST = this.addFormData.CUST;
          item.EVENT_USER = userid;
        });

        const res = await this.$api.BIN_COLOR.Inserts(newAddTablData);
        if (res.data.status === 200) {
          this.addModalFlg = false;
          this.$XModal.message({
            message: this.$t("colorset_add_ok"),
            status: "success",
          });
          this.reloadAddModal();
          this.reloadPage();
        } else {
          this.$XModal.message({ message: res.data.msg, status: "error" });
        }
      }
    },
    reloadAddModal() {
      this.$refs.addTable.revertData().then(() => {
        this.addTableData = [];
        this.addFormData = {
          CUST: "",
        };
        this.tempEditRow = {};
      });
    },
    //#endregion

    //#endregion
  },
};
</script>

<style scoped>
.ColorBlock {
  height: 24px;
  width: 24px;
  display: block;
  border: 1px solid #999;
  margin: auto;
}
</style>