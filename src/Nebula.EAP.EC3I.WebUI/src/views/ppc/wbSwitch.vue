<template>
	<el-container>
		<el-header>
			<vxe-form ref="searchForm" :data="searchForm">
				<vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
					<template v-slot>
						<vxe-select style="width:100px;" v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')" disabled>
							<vxe-option v-for="(item, index) in eqpTypeList" 
								:key="index" 
								:value="item.value" 
								:label="item.label">
							</vxe-option>
						</vxe-select>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
					<template v-slot>
						<vxe-select style="width:100px;" v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')">
							<vxe-option v-for="(item, index) in eqpModelList" 
								:key="index" 
								:value="item.value" 
								:label="item.label">
							</vxe-option>
						</vxe-select>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('FactoryId')" field="FAC_ID">
					<template v-slot>
						<vxe-select style="width:100px;" v-model="searchForm.FAC_ID" :placeholder="$t('tg_placeholder')">
							<vxe-option v-for="(item, index) in facList" 
								:key="index" 
								:value="item.value" 
								:label="item.label">
							</vxe-option>
						</vxe-select>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('WB_PPC_EXEC_TIME_LIST')" field="EXEC_TIME_LIST">
					<template v-slot>
						<el-select style="width:120px;" v-model="searchForm.TIME_ID" :placeholder="$t('tg_placeholder')">
							<el-option v-for="(item, index) in execTimeList"
								:key="index"
								:label="item.value"
								:value="item.value">
								<span style="float: left">{{ item.value }}</span>
								<span style="float: right; color: #8492a6; font-size: 13px">								
									<el-badge :value="item.label" :max="99" class="item"></el-badge>
								</span>
							</el-option>
						</el-select>
					</template>
				</vxe-form-item>
				<vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
					<template v-slot>
						<vxe-input style="width:120px;" v-model="searchForm.EQP_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
					</template>
				</vxe-form-item>
				<vxe-form-item>
					<template v-slot>
						<vxe-button icon="fa fa-search" status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
						<vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
						<vxe-button icon="fa fa-plus" @click="()=>{showModelEdit=true}">{{$t('btn_add')}}</vxe-button>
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
					:edit-rules="validRules"
					:edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}" 
					:data="tableData">
				<vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
				<vxe-table-column field="EQP_ID" :title="$t('tb_eqp_id')"></vxe-table-column>
				<vxe-table-column field="MODEL_ID" :title="$t('tb_eqp_type_num')"></vxe-table-column>
				<vxe-table-column field="EQP_TYPE" :title="$t('tb_eqp_type_kind')"></vxe-table-column>
				<vxe-table-column field="EXEC_TIME" :title="$t('WB_PPC_EXEC_TIME')" :editRender="{ name: 'default' }">
					<template v-slot:edit="{ row }">
						<el-time-select style="width:100%"
							v-model="row.EXEC_TIME" 
							:picker-options="{ start: '00:00', step: '00:01', end: '24:00'}"
							placeholder="选择时间">
						</el-time-select>
					</template>
				</vxe-table-column>
				<vxe-table-column field="EXEC_SWITCH" :title="$t('WB_PPC_EXEC_SWITCH')" :editRender="{ name: 'default' }">
					<template v-slot:edit="{ row }">
						<vxe-switch v-model="row.EXEC_SWITCH" 
							open-label="On" open-value="On" 
							close-label="Off" close-value="Off">
						</vxe-switch>
					</template>
				</vxe-table-column>
				<vxe-table-column field="DIE_COUNT" :title="$t('WB_PPC_DIE_COUNT')" :editRender="{ name: 'default' }">
					<template v-slot:edit="{ row }">
						<vxe-input v-model="row.DIE_COUNT" type="number" min="1" max="5"></vxe-input>
					</template>
				</vxe-table-column>
				<vxe-table-column field="SUSPEND" :title="$t('WB_PPC_SUSPEND')" 
					:edit-render="{ name: '$input', props: { type: 'integer', min: 0, controls: false} }">
				</vxe-table-column>
				<vxe-table-column field="UPDATE_TIME" :title="$t('UPDATE_TIME_Label')"></vxe-table-column>
				<vxe-table-column :title="$t('tb_col_action')" fixed="right" align="center">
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
				</vxe-table-column>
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
		<vxe-modal class="def-vxe-modal" ref="myModel" v-model="showModelEdit"
               type="confirm"
               :title="$t('vxm_dialog_add_ppc')"
               width="1024"
               height="570"
               destroy-on-close
			   :esc-closable="true"
			   :showFooter="false"
               :loading="submitLoading"
               :before-hide-method="beforeHideMethod">
			<template v-solt:default>
				<instetPPC ref="ppcComp" @compCommit="ppcCompCommit"></instetPPC>
			</template>
			<template v-solt:footer>
				<el-row style="float: right;margin-top:15px;">
					<vxe-button status="primary" @click="confirmAndClose(false)">{{ $t('btn_save_and_continue') }}</vxe-button>
					<vxe-button @click="confirmAndClose(true)">{{ $t('btn_save_and_close') }}</vxe-button>
					<vxe-button @click="$refs.myModel.close()">{{ $t('btn_close') }}</vxe-button>
				</el-row>
			</template>
    	</vxe-modal>
	</el-container>
</template>

<script>
import instetPPC from "@/views/ppc/wbSwitchInsert";

export default {
  name: "wbSwitch",
  components:{
    'instetPPC': instetPPC
  },
  data(){
	const suspendValid = ({ cellValue }) => {
	  let num = Number(cellValue);
	  var reg = /^[0-9]+\.?[0-9]*$/;
	  if (reg.test(num)) {
	  } else {
		return new Error(this.$t("tb_valid_number_suspend"));
	  }
	};

	return {
	  loading: false,
	  showModelEdit: false,
      submitLoading: false,
      preventEvent: false,
	  facList: [],
	  eqpTypeList: [],
	  eqpModelList: [],      
	  execTimeList: [],
	  ppcConfigList: [],
	  tableData: [],
	  tablePage: {
		currentPage: 1,
		pageSize: this.GLOBAL.pageSize_global,
		totalResult: 0
	  },
	  searchForm: {        
		EQP_TYPE: '',
		MODEL_ID: '',
		FAC_ID: '',
		TIME_ID: '',
		EQP_ID: ''
	  },
	  validRules: {
		EXEC_TIME: [
			{ required: true, message: this.$t("tb_validator_exec_time") }
		],
		EXEC_SWITCH: [
			{ required: true, message: this.$t("tb_validator_exec_switch") }
		],
		DIE_COUNT: [
			{ required: true, message: this.$t("tb_validator_die_count") },
			// { validator: suspendValid }
		],
		SUSPEND: [
			{ required: true, message: this.$t("tb_validator_suspend") },
			{ validator: suspendValid }
		]
	  }
	}
  },
  created() {
	this.$nextTick(() => {
	  	//初始化下拉框
		this.searchForm.EQP_TYPE = 'WireBond';
	}) 
  },
  mounted() {
	Object.keys(this.searchForm)
	  .filter((_) => ["EQP_TYPE", "MODEL_ID","FAC_ID"].includes(_))//同时监听EQP_TYPE，MODEL_ID，FAC_ID
	  .forEach((_) => {
		this.$watch((vm) => vm.searchForm[_], (()=>{
			//初始化绑定时间列表下拉框，默认取第一个值
			this.initComboExecTimeList(this.searchForm.EQP_TYPE,this.searchForm.MODEL_ID,this.searchForm.FAC_ID).then((execTimeList)=>{                    
				if(execTimeList && execTimeList.length>0){
					this.searchForm.TIME_ID = execTimeList[0]['value']
				}else{
					this.searchForm.TIME_ID = ''
				}
			})
		}), {
		  deep: true,
		})
	  })
  },
  watch:{  
	"searchForm.EQP_TYPE": {
	  handler(newVal,oldVal){
		//初始化设备型号下拉框，默认取第一个值
		this.initComboEqpModel(newVal).then((eqpModelList)=>{
			if(eqpModelList && eqpModelList.length>0){
				this.searchForm.MODEL_ID = eqpModelList[0]['value']
			}else{
				this.searchForm.MODEL_ID = ''
			} 
		})        
	  }
	},
	"searchForm.MODEL_ID": {
	  handler(newVal,oldVal){
		//初始化工厂下拉框，默认取第一个值
		this.initComboFacId(this.searchForm.EQP_TYPE,newVal).then((facList)=>{
				if(facList && facList.length>0){
					this.searchForm.FAC_ID = facList[0]['value']
				}else{
					this.searchForm.FAC_ID = ''
				}         
			})
	  }
	}
  },
  methods: {
	initComboEqpType(){
		return new Promise((resolve) => {
			this.$api.eqpManagement.getAllEqpType().then((res) => {
				this.eqpTypeList = res.data.map(item =>{
					return {id:item.ENUM_VAL,value:item.ENUM_VAL,label:item.ENUM_VAL}
				})
				resolve(this.eqpTypeList)
			})
		})
	},
	initComboEqpModel(eqpType){
		return new Promise((resolve) => {
			this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
				this.eqpModelList = res.data.map(item =>{
					return {id:item.MODEL_ID,value:item.MODEL_ID,label:item.MODEL_ID}
				})  
				resolve(this.eqpModelList)
			})
		})
	},
	initComboFacId(eqpType,modelId){
		return new Promise((resolve) => {
			this.$api.comm.GetEqpFacId(eqpType,modelId,'').then(res => {
				this.facList = res.data.map(item =>{
					return {id:`${eqpType+'-'+modelId+'-'+item}`,value:item,label:item}
				}) 
				resolve(this.facList) 
			})
		})
	},
	initComboExecTimeList(eqpType,modelId,facId){
		return new Promise((resolve) => {      
			this.$api.ppc.getExecTimeList(eqpType,modelId,facId).then(res => {
				this.execTimeList = res.data.map(item =>{
					return {id:item.value,value:item.value,label:item.label}
				})  
				resolve(this.execTimeList)                    
			})
		})
	},
	getTable(currentPage,pageSize) {
		let eqpType = this.searchForm.EQP_TYPE??''
		let modelId = this.searchForm.MODEL_ID??''
		let facId = this.searchForm.FAC_ID??''        
		let execTime = this.searchForm.TIME_ID??''
		let eqpId = this.searchForm.EQP_ID??''
		return new Promise((resolve) => {
			this.$api.ppc.getPPCConfigList(eqpType, modelId, facId, 
					execTime, eqpId, currentPage, pageSize).then((res) => {
				this.tableData = res.data.data
				this.tablePage.totalResult = res.data.total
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
		this.getTable(1,10)
	},
	async reload() {
		//初始化绑定时间列表下拉框，默认取第一个值
		const execTimeList = await this.initComboExecTimeList(this.searchForm.EQP_TYPE,
				this.searchForm.MODEL_ID,this.searchForm.FAC_ID)
		if(execTimeList && execTimeList.length>0){
			this.searchForm.TIME_ID = execTimeList[0]['value']
		}else{
			this.searchForm.TIME_ID = ''
		}

		//重置查询条件后查询表单
		this.searchEvent()  
    },
	cancelRowEvent(row) {
	  const xTable = this.$refs.xTable;
	  xTable.clearActived().then(() => {
		if (Number(row.KEY) == 0) {
		  this.dtData.shift();
		}
		// 还原行数据
		xTable.revertData(row);
	  });
	},
	async updatePPCConfig(row){
		const errMap = await this.$refs.xTable.validate(row).catch((errMap) => errMap)
		if (errMap) {
			return;
		}
		this.$refs.xTable.clearActived().then(()=>{
			this.$api.ppc.updatePPCConfig(row)
			.then(() => {
				this.reload()
				this.$show.saveSuccess()
			})
			.catch((e) => {
				this.$show.savefailed()
			})
		})		
	},
	delRowEvent(row){
		this.$api.ppc.delPPCConfig(row.EQP_ID)
			.then(() => {
				this.reload()
				this.$show.execSuccess()
			})
			.catch((e) => {
				this.$show.execfailed()
			})
	},
	beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    }, 
	async confirmAndClose(isClose){	
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true

	  //获取是否创建，是否关闭弹窗标识
	  const {insertFlag,closeFlag} = await this.$refs.ppcComp.confirmEvent(isClose)
	  if(!insertFlag){
		//重置 阻止弹窗关闭 标识
        this.preventEvent = false
		return;
	  }
	   
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        //组装数据，发送请求
        this.$api.ppc.batchUpdatePPCConfig(this.ppcConfigList).then(res => {
			if(res.status=='200' && res.statusText=='OK'){
				if(!res.data['IsOk']){
					this.$show.openWarning(res.data.Msg)
					return ;
				}
				if(closeFlag){
					//手动关闭弹窗
					this.$refs.myModel.close()
					this.reload()
				}else{
					this.$refs.ppcComp.reload()
				}				
				this.$show.execSuccess()
			}
			resolve()
		})
      })

    },
	ppcCompCommit(ppcConfigList){
      this.ppcConfigList = ppcConfigList
    },
	execPPCCheck(){
		this.$api.ppc.execPPCCheck(this.tableData).then((res) => {
			if(res.status=='200' && res.statusText=='OK'){
				if(!res.data['IsOk']){
					this.$show.openWarning(res.data.Msg)
					return;
				}
			}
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
// .vxe-pager{
//   height: max-content !important;
// }
/deep/ .el-badge>sup{top:auto;}
</style>