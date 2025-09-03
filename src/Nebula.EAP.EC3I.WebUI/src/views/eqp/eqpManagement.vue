<template>
	<!-- 设备管理 -->
	<el-container class="content">
		<el-header height="auto">
      <vxe-form>
        <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
          <template v-slot>
            <eqp-type v-model="optionDefaultValue" :placeholder="$t('tg_placeholder')" clearable @change="reload" @clear="searchEvent"></eqp-type>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template #default>
            <vxe-button @click="searchEvent" icon="fa fa-search">{{$t("a_Query")}}</vxe-button>
					  <vxe-button @click="insertEvent" icon="fa fa-plus">{{$t("a_add")}}</vxe-button>
					  <vxe-button @click="$refs.xTable.setAllRowExpand(true)" icon="fa fa-angle-double-down">{{ $t("a_tree_all_expansion") }}</vxe-button>
					  <vxe-button @click="$refs.xTable.clearRowExpand()" icon="fa fa-angle-double-up">{{ $t("a_clear_tree_expand") }}</vxe-button>
				
          </template>
        </vxe-form-item>
      </vxe-form>
		</el-header>

		<el-main>
			<vxe-table border resizable keep-source ref="xTable" :height="tableHeight" header-align="center" :toolbar-config="{
        id: 'toolbarEqpType',
        refresh: true,
        export: true,
        zoom: true,
      }" :edit-config="{
        trigger: 'manual',
        mode: 'row',
        showStatus: true,
        autoClear: false,
      }" :expand-config="{ lazy: true, loadMethod: loadContentMethod }" :data="tableData" >
				<vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')" :editRender="{ name: 'input' }" tree-node></vxe-table-column>
				<vxe-table-column type="expand" width="80">
					<template v-slot:content="{ row }">
						<vxe-grid border resizable ref="xTree" keep-source :toolbar-config="{
              id: 'toolbarEqpInfo',
              refresh: true,
              export: true,
              zoom: true,
            }" :edit-config="{
              trigger: 'manual',
              mode: 'row',
              showStatus: true,
              autoClear: false,
            }" :edit-rules="validRules" :seq-config="{ startIndex: 0 }" :columns="row.childCols" :data="row.childData" :scroll-y="{ gt: -1 }">
							<vxe-table-column type="seq" :title="$t('tb_menu_index')"></vxe-table-column>
							<vxe-table-column field="EQP_ID" :title="$t('tb_eqp_id')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="EQP_TYPE" :title="$t('tb_eqp_type_kind')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="FAC_ID" :title="$t('FactoryId')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="AREA_ID" :title="$t('tb_area_id')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="EQP_STATE" :title="$t('tb_eqp_state')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="CONTROL_STATE" :title="$t('tb_control_state')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="EVENT_NAME" :title="$t('tb_event_name')" :editRender="{ name: 'input' }"></vxe-table-column>
							<vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" :editRender="{}">
                <template #edit="{row}">
                  <vxe-input v-model="row.EVENT_TIME" type="date" placeholder="请选择日期" transfer></vxe-input>
                </template>
              </vxe-table-column>
							<vxe-table-column :title="$t('a_action')" align="center" :editRender="{
                name: 'action_edit',
                saveEvent: saveEqp,
                delEvent: deleteEqp,
              }"></vxe-table-column>
						</vxe-grid>
					</template>
				</vxe-table-column>
				<vxe-table-column field="MODEL_TYPE" :title="$t('tb_eqp_type_kind')"></vxe-table-column>
				<vxe-table-column field="MODEL_DESC" :title="$t('tb_eqp_type_desc')"></vxe-table-column>
				<vxe-table-column field="VENDOR_ID" :title="$t('tb_manufacturer_num')" :edit-render="{ name: 'input' }"></vxe-table-column>
				<vxe-table-column field="VENDOR_DESC" :title="$t('tb_manufacturer_desc')" :edit-render="{ name: 'input' }"></vxe-table-column>
				<vxe-table-column field="RECIPE_PROD_PATH" :title="$t('tb_operational_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
				<vxe-table-column field="RECIPE_ENG_PATH" :title="$t('tb_engineering_path')" :edit-render="{ name: 'input' }"></vxe-table-column>
				<vxe-table-column :title="$t('a_action')" width="200" show-overflow align="center">
					<template slot-scope="scope">
						<template v-if="$refs.xTable.isActiveByRow(scope.row)">
							<vxe-button status="success" size="mini" icon="fa fa-check" @click="saveEqpModel(scope.row)"></vxe-button>
							<vxe-button status="danger" size="mini" icon="fa fa-remove" @click="cancelEqpModelEdit(scope.row)"></vxe-button>
						</template>
						<template v-else>
							<vxe-button type="text" icon="fa fa-pencil" @click="editEqpModel(scope.row)"></vxe-button>
							<vxe-button type="text" icon="fa fa-plus" @click="addEqp(scope.row)"></vxe-button>
							<vxe-button type="text" icon="fa fa-trash" @click="deleteEqpModel(scope.row)"></vxe-button>
						</template>
					</template>
				</vxe-table-column>
			</vxe-table>
		</el-main>

		<el-footer>
			<vxe-pager :loading="loading" :current-page="tablePage1.currentPage" :page-size="tablePage1.pageSize" :total="tablePage1.totalResult" :layouts="[
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'FullJump',
        'Sizes',
        'Total',
      ]" style="background: #fff" @page-change="handlePageChange1">
			</vxe-pager>
		</el-footer>

	</el-container>
</template>
<script>
import eqpType from '@/component/select/eqpType/index'
export default {
  name: "eqpManagement",
  components:{
    eqpType,
  },
  data() {
    return {
      tableHeight: "100%",
      loading: false,
      tableData: [],
      tableData2: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      optionDefaultValue: "",
      options: [],
      validRules: {
        EQP_ID: [{ required: true, message: this.$t('tb_menu_pe_eqpid')}],
        MODEL_ID: [{ required: true, message: "请输入设备型号" }],
        EQP_TYPE: [{ required: true, message: "请输入设备工站" }],
      },
    };
  },
  created() {
    this.getEqpStation();
  },
  methods: {
    getEqpStation() {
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
          this.options = newList;
          resolve(this.options);
        });
      });
    },
    getTable() {
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      return new Promise((resolve) => {
        this.$api.eqpManagement.getAllEqpModel(this.optionDefaultValue).then((res) => {
            if (res.data&&res.data.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (res.data.length == 0) {
              this.$show.not_find_data();
            }
            let newList = [];
            this.$utils.toArray(res.data).forEach((item, index) => {
              if (pageStart <= index && index < pageEnd) {
                newList.push({
                  MODEL_ID: item.MODEL_ID,
                  MODEL_TYPE: item.MODEL_TYPE,
                  MODEL_DESC: item.MODEL_DESC,
                  VENDOR_ID: item.VENDOR_ID,
                  VENDOR_DESC: item.VENDOR_DESC,
                  RECIPE_PROD_PATH: item.RECIPE_PROD_PATH,
                  RECIPE_ENG_PATH: item.RECIPE_ENG_PATH,
                });
              }
            });
            this.tableData = this.$utils.toArrayTree(newList, {
              key: "MODEL_ID",
              parentKey: "MODEL_TYPE",
              children: "children",
              sortKey: "INDEX",
            });
            this.tablePage1.totalResult = this.$utils.toArray(res.data).length;
            this.loading = false;
            resolve();
          });
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable();
    },
    saveEqpModel(row) {
      // console.log('xxxx');
      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement
          .saveOrUpdateEqpModel(row)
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
    editEqpModel(row) {
      this.$refs.xTable.setActiveRow(row);
    },
    cancelEqpModelEdit(row) {
      const tableData = this.$refs.xTable;
      // tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData();
      // });
    },
    cancelEqpInfo(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
      });
    },
    deleteEqpModel(row) {
      this.$XModal.confirm("您确定要删除该数据?").then((type) => {
        if (type === "confirm") {
          if (row.MODEL_ID) {
            this.$api.eqpManagement.deleteEqpModel(row.MODEL_ID);
            this.getTable();
          }
        }
      });
    },
    saveEqp(row) {
      this.validEvent(row)
    },
    addEqp(row) {
      this.$refs.xTable.setRowExpand(row,true).then(()=>{
        //获取行index
      let _index = "";
      this.tableData.map((item, index) => {
        if (row.MODEL_ID == item.MODEL_ID) {
          _index = index;
          return;
        }
      });
      //获取对应行扩展的xGrid
      let xGrid = this.$refs.xTree;
      if (!xGrid) {
        return;
      }
      xGrid.createRow({
          MODEL_ID: row.MODEL_ID,
          EQP_TYPE: this.optionDefaultValue,
          EQP_ID: "",
        }).then((newRow) => {
          // 插入到第一行
         xGrid.insert(newRow).then(({ row }) => xGrid.setActiveRow(row));
        });
      });
    },
    deleteEqp(row) {
      //获取行index
      let _index = "";
      this.tableData.map((item, index) => {
        if (row.MODEL_ID == item.MODEL_ID) {
          _index = index;
          return;
        }
      });
      this.$XModal.confirm("您确定要删除该数据?").then((type) => {
        if (type === "confirm") {
          this.$api.eqpManagement.deleteEqpInfo(row.EQP_ID);
          this.getTable();
        }
      });
    },
    searchEvent() {
      if (!this.optionDefaultValue) {
        this.tableData = []
        this.$show.openWarning(this.$t("tb_menu_cn_eqptype"))
        return;
      }
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // 获取新数据
      this.getTable();
    },
    insertEvent() {
      if (!this.optionDefaultValue) {
        return;
      }
      const xTable = this.$refs.xTable;
      const record = {
        isNew: true,
        MODEL_TYPE: this.optionDefaultValue,
        MODEL_DESC: this.optionDefaultValue,
      }
      xTable.insert(record).then(({row}) =>{
        xTable.setActiveRow(row);
      })
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      // return this.getTable();
      return this.searchEvent();
    },
    loadContentMethod({ row }) {
      //如果传入的设备型号为空 直接return并提示
      if(row.MODEL_ID ==null || row.MODEL_ID == ""){
        this.$notify({
          message:"设备型号不能为空!",
          type:"warning"
        })
        row.childData = [];
        return new Promise(()=>{}) ;
      }else{
     return new Promise((resolve) => {
        let childData = [];
        this.$api.eqpManagement.getAllEqpInfo(this.optionDefaultValue, row.MODEL_ID).then((res) => {
            childData = this.$utils.toArray(res.data);
            row.childData = childData;
            // this.$set(row,"childData",childData)
            this.$forceUpdate();
          });
          resolve();
      });
      }
      
    },
    async validEvent(row) {
      const $table = this.$refs.xTree;
      const errMap = await $table.validate().catch((errMap) => errMap);
       if (errMap) {
        this.$message({
          message: "校验不通过！",
          type: "warning",
        });
        return
      } else {
       this.$refs.xTree.clearActived().then(() => {
        this.$api.eqpManagement
          .saveOrUpdateEqpInfo(row)
          .then(() => {
            this.reload();
            this.$show.saveSuccess();
          })
          .catch((e) => {
            this.$show.savefailed();
            console.error(this.$t('a_save_failed'), e);
          });
      });
      }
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
