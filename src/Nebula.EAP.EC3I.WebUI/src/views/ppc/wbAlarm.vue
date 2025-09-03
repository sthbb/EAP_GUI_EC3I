<template>
  <el-container>
		<el-header>
			<vxe-form ref="searchForm" :data="searchForm">
				<vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
					<template v-slot>
						<eqp-type 
              v-model="searchForm.EQP_TYPE"
              clearable              
              styleStr="width: 100px;"
              :disabled="true"
              :placeholder="$t('tg_placeholder')"
              @change="eqpTypeChange">
            </eqp-type>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
					<template v-slot>
						<eqp-model 
              ref="eqpModel" 
              v-model="searchForm.MODEL_ID"
              clearable
              styleStr="width: 100px;"
              :placeholder="$t('tg_placeholder')"
              @change="modelIdChange">
            </eqp-model>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('FactoryId')" field="FAC_ID">
					<template v-slot>
						<fac-id 
              v-model="searchForm.FAC_ID"
              clearable              
              styleStr="width: 100px;"
              :placeholder="$t('tg_placeholder')">
          </fac-id>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
					<template v-slot>
            <eqp-id 
              ref="eqpId" 
              v-model="searchForm.EQP_ID"
              clearable
              styleStr="width: 100px;"
              :placeholder="$t('tg_placeholder')"
              @change="eqpIdChange">
            </eqp-id>
					</template>
				</vxe-form-item> 
        <vxe-form-item :title="$t('tb_menu_startandendtime')">
            <template v-slot>
                <el-date-picker v-model="searchForm.dateRange" size="small" type="daterange"
                    :range-separator="$t('tg_till')" :start-placeholde="$t('tb_menu_startdate')"
                    :end-placeholde="$t('tb_menu_enddate')">
                </el-date-picker>
            </template>
        </vxe-form-item> 
        <vxe-form-item style="position: absolute;right: 0;top: -0.6em;">
					<template v-slot>
            <vxe-toolbar ref="xToolbar" export custom>
              <template v-slot:buttons>
                <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
              </template>
            </vxe-toolbar>
					</template>
				</vxe-form-item>
			</vxe-form> 
		</el-header>
		<el-main style="height: 100%;">      
			<vxe-table ref="xTable"
					border
					resizable
					keep-source
					highlight-current-row
					highlight-hover-row 
					auto-resize
					align="center"
					height="99%"
          :export-config="{}"
          :column-config="{minWidth:'140px'}"
					:edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}" 
					:data="tableData">
				<vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
        <vxe-table-column field="FAC_ID" title="Factory No"></vxe-table-column> 
				<vxe-table-column field="MODEL_ID" title="Model No"></vxe-table-column> 
        <vxe-table-column field="EQP_ID" title="Equipment No"></vxe-table-column> 
        <template v-for="(colEx, colIndex) in columnListEx">
          <vxe-table-column :key="colIndex" :value="colEx['PARA_NAME']" :field="colEx['PARA_NAME']" :title="colEx['PARA_NAME']"></vxe-table-column>
        </template> 
        <vxe-table-column field="EVENT_TIME" :title="$t('UPDATE_TIME_Label')" width="160"></vxe-table-column>
        <!-- <vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
					<template #default="{ row }">
						<template v-if="$refs.xTable.isActiveByRow(row)">
							<vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="updatePPCConfig(row)"></vxe-button>
							<vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent(row)"></vxe-button>
						</template>
						<template v-else>
							<vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xTable.setActiveRow(row)"></vxe-button>
							<vxe-button type="text" icon="fa fa-trash" :title="$t('btn_del')" status="danger" @click="delRowEvent(row)"></vxe-button>                        
						</template>
					</template>
				</vxe-table-column> -->
			</vxe-table>
		</el-main>
		<el-footer>
			<vxe-pager style="background: #fff"
				:loading="loading" 
				:current-page="tablePage.currentPage" 
				:page-size="tablePage.pageSize" 
				:total="tablePage.totalResult" 
				:layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
				@page-change="handlePageChange">
			</vxe-pager>
		</el-footer>
	</el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
import facId from "@/component/select/facID/index";

export default {
  name: "wbAlarm",
  components: {
    eqpType,
    eqpModel,
    eqpId,
    facId
  },
  data(){ 
    return {
      loading: false,
      facList: [],
      eqpTypeList: [],
      eqpModelList: [],
      eqpIdList: [],
      columnListEx: [],
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0
      },
      tableToolbar: {
        buttons: [
          { code: 'myExport', name: '导出数据', type: 'text', status: 'warning' }
        ],
        export: true,                                                        
        custom: true
      },
      searchForm: {        
        EQP_TYPE: 'WireBond',
        MODEL_ID: '',
        FAC_ID: '',
        EQP_ID: '',
        dateRange: [new Date(new Date() - 24*60*60*1000*30*12*2), new Date()]
      }
    }
  },
  mounted() {
    this.$nextTick(() => {
      this.GetDynamicColumns()
    }) 
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.xToolbar)

      // 初始化下拉框
      this.eqpTypeChange()
    })
  },
  methods: {
    eqpTypeChange() {
      this.searchForm.MODEL_ID = undefined;
      if (this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    modelIdChange() {
      this.searchForm.EQP_ID = undefined;
      if (this.searchForm.EQP_TYPE && this.searchForm.MODEL_ID) {
        this.$refs.eqpId.initComboEqpId(
          this.searchForm.EQP_TYPE,
          this.searchForm.MODEL_ID
        );
      } else {
        this.$refs.eqpId.eqpIdList = [];
      }
    },
    eqpIdChange() {},
    getTable(currentPage,pageSize) {
      let eqpType = this.searchForm.EQP_TYPE??''
      let modelId = this.searchForm.MODEL_ID??''
      let facId = this.searchForm.FAC_ID??''
      let eqpId = this.searchForm.EQP_ID??''
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd");
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd");
      return new Promise((resolve) => {
        this.$api.ppc.getWbAlarmList(eqpType, modelId, eqpId, facId, 
          startTime, endTime, currentPage, pageSize).then((res) => {
          this.tableData = res.data.List
          this.tablePage.totalResult = res.data.RecordsTotal
        })
        resolve(this.tableData)
      })
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      this.getTable(currentPage,pageSize)
    },
    searchEvent(){
      // 清除所有状态
      this.$refs.xTable.clearAll()
      // 获取新数据
      this.tablePage.currentPage = 1
      this.getTable(1,this.tablePage.pageSize)
    },
    GetDynamicColumns(){
      let eqpType = this.searchForm.EQP_TYPE??''
      let modelId = this.searchForm.MODEL_ID??''
      let facId = this.searchForm.FAC_ID??''
      let eqpId = this.searchForm.EQP_ID??''
      this.$api.ppc.getWbAlarmColumns(eqpType,modelId,eqpId,facId).then(res=>{
        this.columnListEx = res.data.List
      })
    }
  }
}
</script>

<style lang="scss" scoped>
.el-header,.el-footer {
  padding: 0;
  height: max-content !important;
}
.el-main{
  padding: 0;
  height: 100% !important;
}

/deep/ .vxe-toolbar .vxe-tools--operate{
    padding-left: 0.8em;
}
</style>