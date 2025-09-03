<template>
    <el-container>
      <el-header>
        <vxe-form ref="searchForm" 
          :data="searchForm" 
          @reset="reload">
          <vxe-form-item :span="4" :title="$t('approve_type')" field="APPROVE_TYPE">
            <template #default="{ data }">
              <vxe-select 
                v-model="data.APPROVE_TYPE" 
                clearable
                style="width: 100%;" 
                :placeholder="$t('tg_placeholder')">
                <vxe-option value="Recipe" :label="$t('recipe')"></vxe-option>
                <vxe-option value="EWI" label="EWI"></vxe-option>
                <vxe-option value="AlarmRepeat" :label="$t('alarm_repeat')"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :span="4" :title="$t('FactoryId')" field="FAC_ID" reset-value="">
            <template #default="{ data }">
              <fac-id 
                v-model="data.FAC_ID"
                clearable              
                styleStr="width: 100%;"
                :placeholder="$t('tg_placeholder')">
              </fac-id>
            </template>
          </vxe-form-item>
          <vxe-form-item :span="4" :title="$t('tb_bpm_process')" field="BPM_PROC_TL_ID" reset-value="">
            <template #default="{ data }">
              <el-cascader style="width: 100%;"
                v-model="data.BPM_PROC_TL_ID"
                clearable
                :emitPath="false"
                :show-all-levels="false"
                :options="templateList"
                :placeholder="$t('tg_placeholder')"
                @change="handleCascaderChange">
                <template slot-scope="{ node, data }">
                  <span>{{ data.label }}</span>
                  <span v-if="!node.isLeaf"> ({{ data.children.length }}) </span>
                </template>
              </el-cascader>
            </template>
          </vxe-form-item>          
          <vxe-form-item :span="12">
            <template v-slot>
              <span style="display: none;">换行，占位行</span>
            </template>
          </vxe-form-item>         
          <vxe-form-item :span="4" :title="$t('tb_eqp_type_kind')" field="EQP_TYPE" reset-value="">
            <template #default="{ data }">
              <eqp-type 
                v-model="data.EQP_TYPE"
                clearable              
                styleStr="width: 100%;" 
                :placeholder="$t('tg_placeholder')"
                @change="eqpTypeChange">
              </eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :span="4" :title="$t('tb_addeqp_modelid')" field="MODEL_ID" reset-value="">
            <template #default="{ data }">
              <eqp-model 
                ref="eqpModel" 
                v-model="data.MODEL_ID"
                clearable
                styleStr="width: 100%;"
                :placeholder="$t('tg_placeholder')">
              </eqp-model>
            </template>
          </vxe-form-item>
          <vxe-form-item> 
            <template v-slot>
              <vxe-button status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
              <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
              <vxe-button icon="fa fa-plus" @click="()=>{showModelEdit=true;selectRow=null;}">{{$t('btn_add')}}</vxe-button>                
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
            :tree-config="{children: 'children'}"
            :expand-config="{lazy: true, loadMethod: loadContentMethod}"
            :data="tableData">
          <vxe-table-column field="SEQ" type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
          <vxe-table-column field="label" :title="$t('process_name')" tree-node></vxe-table-column>
          <vxe-table-column type="expand" width="80">
            <template v-slot:content="{ row }">
              <vxe-grid 
                border
                resizable
                keep-source
                highlight-current-row
                highlight-hover-row 
                auto-resize
                align="center"
                :columns="row.childCols" 
                :data="row.childData">
                <!-- <template v-slot:operate="{ childRow, childIndex }"> 
                  <vxe-button type="text" icon="fa fa-eye" title="查看" @click="showProcessInfo(childRow,childIndex)"></vxe-button>
                  
                </template> -->
              </vxe-grid>
            </template>
          </vxe-table-column>
          <vxe-table-column field="version" :title="$t('process_version')"></vxe-table-column> 
          <vxe-table-column field="current_version" :title="$t('a_current_version')"></vxe-table-column>
          <vxe-table-column field="is_enabled" :title="$t('tb_wmc_rule_isEnable')" :edit-render="{name: '$select', options: isEnableColumnList, defaultValue: 'N'}"></vxe-table-column>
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
      <vxe-modal class="def-vxe-modal" ref="myModelEdit" v-model="showModelEdit"
          type="confirm"
          :title="$t('tb_bpm_process')"
          width="600"
          height="400"
          destroy-on-close
          :esc-closable="true"
          :showFooter="true"
          :loading="submitLoading"
          :before-hide-method="beforeHideMethod"
          @confirm="confirmEvent">
        <template v-solt:default>
          <bpm-insert ref="bpmBindComp" :tRowSelected="selectRow" @compCommit="compBindCommit"></bpm-insert>
        </template>
    	</vxe-modal>
      <vxe-modal class="def-vxe-modal" ref="myModelDetail" v-model="showModelDetail"
          type="alert"
          :title="$t('tb_bpm_process')"
          width="1024"
          height="570"
          destroy-on-close
          :esc-closable="true"
          :showFooter="true"
          :loading="submitLoading"
          :before-hide-method="beforeHideMethod">
        <template v-solt:default>
          <!-- <bpm-select ref="bpmSelectComp" :processId="selectChildRow.BPM_PROC_ID"></bpm-select> -->
          <bpm-select ref="bpmSelectComp" processId="3a0c608f-3ff1-d168-9f9b-98abbc97ee6a"></bpm-select>
          <!-- <bpm-select ref="bpmSelectComp" processId=""></bpm-select> -->

        </template>
    	</vxe-modal>
    </el-container>
</template>
<script>
import bpmTemplate from "@/utils/bpmTemplate.json";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import facId from "@/component/select/facID/index";
import bpmInsert from "@/views/bpm/threeAuditInsert";
import bpmSelect from "@/views/bpm/threeAuditSelect";

export default {
  name: "threeAudit",
  components: {
    'eqp-type': eqpType,
    'eqp-model': eqpModel,
    'fac-id': facId,
    'bpm-insert': bpmInsert,
    'bpm-select': bpmSelect
  },
  data(){ 
    return {
        loading: false,
        showModelEdit: false,
        showModelDetail: false,
        submitLoading: false,
        preventEvent: false,
        selectRow: null,
        selectChildRow: null,
        templateList: [],
        isEnableColumnList: [
          { value:'false', label:'N' },
          { value:'true', label:'Y' }
        ],
        tableData: [],
        tablePage: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0
        },
        searchForm: {
          BPM_PROC_TL_ID: '',
          EQP_TYPE: '',
          MODEL_ID: '',
          FAC_ID: '',
          APPROVE_TYPE: ''
        }
    }
  },
  created() {
    this.$nextTick(() => {
      //初始化下拉框
      this.initComboBpmProcess()

      //初始化表单
      this.searchEvent()
    })
  },
  methods: {
    initComboBpmProcess(){
      return new Promise(async(resolve) => {
        this.$api.bpm.getProcessKindCombList(true).then(async(res) => {    
          const data = this.$utils.toArray(res.data)
          //const data = bpmTemplate
          //console.log("DNO获取到的数据："+JSON.stringify(data))  
          this.templateList = await Promise.all(
            // 递归处理子节点
            data?.map(async item=>{
              let itemHandle = {
                value: item.id,
                label: item.label,
                children: await this.processNode(item.children),
                leaf: !!item.is_kind ? false : true
              }
              // el-cascader 叶子节点不能有children属性
              if(itemHandle.children.length == 0 && !!itemHandle.leaf){
                delete itemHandle.children
              }
              return itemHandle
            })
          ) 
          //console.log("EC3I处理后的数据："+JSON.stringify(this.templateList))  
          resolve(this.templateList)
        })
      })
    },
    async processNode(childArr) {
      let processedChildren = []
      processedChildren = await Promise.all(
        // 递归处理子节点
        childArr?.map(async item=>{
          let itemHandle = {
            value: item.id,
            label: item.label,
            children: await this.processNode(item.children),
            leaf: !!item.is_kind ? false : true
          }
          // el-cascader 叶子节点不能有children属性
          if(itemHandle.children.length == 0 && !!itemHandle.leaf){
            delete itemHandle.children
          }
          return itemHandle
        })
      )
      return processedChildren
    },
    handleCascaderChange(value) {
      if (Array.isArray(value)) {
        // 只获取叶子节点的 value 值
        this.searchForm.BPM_PROC_TL_ID = value[value.length - 1]
      } else {
        this.searchForm.BPM_PROC_TL_ID = value
      }
    },
    eqpTypeChange() {
      this.searchForm.MODEL_ID = undefined;
      if (this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    getTable(currentPage,pageSize) { 
      let templateId = this.searchForm.BPM_PROC_TL_ID??''
      return new Promise((resolve) => {
        this.$api.bpm.getProcessKindList(templateId, currentPage, pageSize).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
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
    async reload() { 
      //重置查询条件
      this.$refs.searchForm.reset()
      //查询表单
      this.searchEvent()  
    },
    loadContentMethod  ({ row }) {
      let approveType = this.searchForm.APPROVE_TYPE??''
      let facId = this.searchForm.FAC_ID??''
      let eqpType = this.searchForm.EQP_TYPE??''
      let modelId = this.searchForm.MODEL_ID??''

      row.childCols = this.$utils.toArray([
        { type: 'seq', title: this.$t('tb_menu_index'), width:'60' },
        { field: 'EQP_TYPE', title: 'EQP_TYPE' },
        { field: 'MODEL_ID', title: 'MODEL_ID' },
        { field: 'APPROVE_TYPE', title: 'APPROVE_TYPE' },
        { field: 'FAC_ID', title: 'FAC_ID' },
        // { title: this.$t('tb_col_action'), width: 100, align:"center", slots: { default: 'operate' }}
      ])
      return new Promise(resolve => {
        this.$api.bpm.getProcessBindList(approveType, row.id, facId, eqpType, modelId).then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          row.childData = res.data.List
          resolve(row)
        })
      })
    },
    beforeHideMethod(){
      if (this.preventEvent) {
        return new Error()
      }
    }, 
    async confirmEvent({ type, $modal, $event }){
      const that = this 
      //异步操作前，阻止弹窗关闭
      this.preventEvent = true

      //异步校验提交表单(基本页面、参数页面)
      const compForm = this.$refs.bpmBindComp.$refs['compForm'] 
      const validateFlag1 = await compForm.$listeners.submit() 
      if(!validateFlag1){
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        return ;
      }  
      return new Promise(resolve => {
        //重置 阻止弹窗关闭 标识
        this.preventEvent = false
        //组装数据，发送请求
        this.$api.bpm.bindBpmProcess(this.selectRow).then(res => {
          if(!res.data.IsOk){            
              this.$show.openWarning(res.data.Msg)
              return;
          }
          //手动关闭弹窗
          $modal.close(type)
          this.$show.openSuccess(res.data.Msg)
          this.reload() 
          resolve() 
        })
      })
    },
    compBindCommit(bpmFormData){
      this.selectRow = Object.assign({}, bpmFormData)
    },
    showProcessInfo(childRow,childIndex){
      this.showModelDetail=true;
      this.selectChildRow = childRow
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
    padding-left: .8em;
}
/deep/ .vxe-modal--wrapper .vxe-modal--content{
    display: flex; 
    justify-content: center;
}
</style>