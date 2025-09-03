<template>
  <div>

    <vxe-toolbar ref="xToolbar" custom>
      
      <template v-slot:tools>

        <!-- <vxe-button @click="searchEvent" icon="fa fa-search" square>{{$t('a_Query')}}</vxe-button> -->
        <!-- <vxe-button icon="vxe-icon--refresh" circle @click="reload"></vxe-button> -->
        <vxe-button icon="fa fa-plus" @click="insertEvent">{{$t('a_add')}}</vxe-button>
      </template>
    </vxe-toolbar>

    <vxe-table
        height="80%"
        border
        resizable
        auto-resize
        keep-source
        show-overflow
        highlight-hover-row
        ref="xTable"
        :edit-rules="validRules"
        :edit-config="{trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}"
        :data="tableData"
        @edit-actived="editActivedEvent">
      <vxe-table-column type="seq" width="50" align="center" fixed="left" :title="$t('tb_menu_index')"></vxe-table-column>  
      <vxe-table-column field="MODEL_ID" width="100" align="center" fixed="left" :title="$t('tb_eqp_type_num')"></vxe-table-column>
      <vxe-table-column field="EQP_ID" width="100" align="center" fixed="left" :title="$t('tb_eqp_id')"></vxe-table-column>
      <vxe-table-column field="ITEM_ID" width="120" align="center" fixed="left" :title="$t('tb_eqp_project_num')" :edit-render="{}" >
        <template #edit="{ row }">
            <vxe-input v-model="row.ITEM_ID" :disabled="itemDisabled"></vxe-input>
        </template>
      </vxe-table-column>
      <vxe-table-column field="PLC_MODEL" align="center" :title="$t('tb_eqp_config_type')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="MEMORY_TYPE" align="center" :title="$t('tb_memory_type')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="MEMORY_ADD" align="center" :title="$t('tb_memory_address')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="VAL_TYPE" align="center" :title="$t('tb_data_type')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="VAL_SIZE" align="center" :title="$t('tb_data_size')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column field="VAL_SIZE_UNIT" align="center" :title="$t('tb_data_size_unit')" :edit-render="{name: 'input'}"></vxe-table-column>
      <vxe-table-column :title="$t('a_action')" width="120" align="center" fixed="right" show-overflow>
        <template slot-scope="scope">
          <template v-if="$refs.xTable.isActiveByRow(scope.row)">
            <vxe-button status="success" size="mini" icon="fa fa-check" @click="btnSave(scope.row)"></vxe-button>
            <vxe-button status="danger" size="mini" icon="fa fa-remove" @click="btnCancel(scope.row)"></vxe-button>
          </template>
          <template v-else>
            <vxe-button type="text" icon="fa fa-pencil" @click="editEqpConfig(scope.row)"></vxe-button>
            <vxe-button type="text" status="danger"  icon="fa fa-trash" @click="btnDelete(scope.row)"></vxe-button>
          </template>
        </template>
      </vxe-table-column>
    </vxe-table>

    <vxe-pager
        :loading="loading"
        :current-page="tablePage1.currentPage"
        :page-size="tablePage1.pageSize"
        :total="tablePage1.totalResult"
        :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
        @page-change="handlePageChange1">
    </vxe-pager>

  </div>
</template>

<script>

export default {
  name: "eqpControlAddress",
  props: ["eqpRowSelected"],
  data(){
    return{
      loading: false,
      fullscreen: false,
      tableData: [],
      tablePage1: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0
      },
      searchForm: {
        EQP_ID: '',
        MODEL_ID: ''
      },
      validRules: {
        ITEM_ID: [
          { required: true, message: this.$t('tb_menu_ne_itemid') }
        ]
      },
      itemDisabled: false,

    }
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable
      // 自定义表头列宽
      let cols=xTable.getColumns().forEach((item) =>{
        let itemTemp=item
        itemTemp['minWidth']=this.$flexColumnWidth(itemTemp['title'])
        return itemTemp;
      })
      xTable.refreshColumn(cols);

      // 将表格和工具栏进行关联
      xTable.connect(this.$refs.xToolbar)
    })
  },
  watch:{
    'eqpRowSelected':{
      handler(newVal,oldVal){
        this.$set(this.searchForm, 'EQP_ID', newVal['EQP_ID'])
        this.$set(this.searchForm, 'MODEL_ID', newVal['MODEL_ID'])
        this.searchEvent()
      },
      immediate: true,
      deep: true
    }
  },
  methods: {
    getTable() {
      let eqpId=this.searchForm['EQP_ID']?this.searchForm['EQP_ID']:''
      let modelId=this.searchForm['MODEL_ID']?this.searchForm['MODEL_ID']:''

      let currentPage = this.tablePage1.currentPage
      let pageSize = this.tablePage1.pageSize
      let pageStart = (currentPage-1)*pageSize
      let pageEnd = pageStart+pageSize
      if(!eqpId){
        return;
      }

      return new Promise(resolve => {
        let newList = []
        this.$api.eqpManagement.getAllEqpControlAddress(eqpId,modelId).then(res => {
          this.$utils.toArray(res.data).forEach((item,index) =>{
            if(pageStart <= index && index < pageEnd){
              //newList.push({EQP_ID:item.EQP_ID,EQP_OBJ_ID:item.EQP_OBJ_ID,MODEL_ID:item.MODEL_ID,EQP_TYPE:item.EQP_TYPE});
              newList.push(item);
            }
          });
          this.tableData = newList.length?this.$utils.toArray(newList):[]
          this.tablePage1.totalResult = this.$utils.toArray(res.data).length
          this.loading = false
          console.log('getAllEqpControlAddress', res);
          resolve()
        })
      })
    },
    handlePageChange1 ({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage
      this.tablePage1.pageSize = pageSize
      this.getTable()
    },
    async btnSave(row){
      // console.log('row ==', row);
      const errMap = await this.$refs.xTable.validate(row).catch(errMap => errMap)
      if (errMap) {
        return;
      }

      this.$refs.xTable.clearActived().then(() => {
        this.$api.eqpManagement.saveOrUpdateEqpControlAddress(row)
            .then(() => {
              this.reload()
              this.$show.saveSuccess();
            })
            .catch((e) => {
              this.$show.savefailed();
              console.error(this.$t('a_save_failed'), e)
            })
      })
    },
    editEqpConfig(row) {
      this.$refs.xTable.setActiveRow(row)
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row)
      })
    },
    btnDelete(row){
      this.$XModal.confirm(this.$t('tb_menu_sd_record')).then(type => {
        if (type === 'confirm') {
          let eqpId=row['EQP_ID']?row['EQP_ID']:''
          let modelId=row['MODEL_ID']?row['MODEL_ID']:''
          let itemId=row['ITEM_ID']?row['ITEM_ID']:''
          if(!eqpId || !modelId || !itemId){
            this.$refs.xTable.remove(row)
            return;
          }
          this.$api.eqpManagement.deleteEqpControlAddress(eqpId,modelId,itemId)
              .then(res => {
                if(res.status=='200' && res.statusText=='OK'){
                  this.$refs.xTable.remove(row)
                  this.$show.execSuccess();
                }
              })
              .catch((e) => {
                this.$show.execfailed();
                console.error(this.$t('tb_menu_deletefaild'), e)
              })
        }
      })
    },
    searchEvent(){
      let eqpId=this.searchForm['EQP_ID']?this.searchForm['EQP_ID']:''
      let modelId=this.searchForm['MODEL_ID']?this.searchForm['MODEL_ID']:''
      if (!eqpId || !modelId){
        return;
      }

      const xTable = this.$refs.xTable
      if(xTable){
        // 清除所有状态
        xTable.clearAll();
      }

      // 获取新数据
      this.getTable();
    },
    insertEvent() {
      let eqpId=this.eqpRowSelected?this.eqpRowSelected.EQP_ID:''
      let modelId=this.eqpRowSelected?this.eqpRowSelected.MODEL_ID:''
      
      let rowSelected=this.eqpRowSelected
      if(rowSelected){
        this.$emit('addEqpConfig')
      }
      const xTable = this.$refs.xTable
      xTable.createRow({
        isNew: true,
        EQP_ID: eqpId,
        MODEL_ID: modelId,
        ITEM_ID: ''
      }).then(newRow => {
        // 插入到第一行
        this.tableData.unshift(newRow)
        xTable.syncData().then(() => xTable.setActiveRow(newRow))
        // this.itemDisabled = false
      })
    },
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    screen() {
      let  element = document.documentElement;
      if (this.fullscreen){
        if (document.exitFullscreen){
          document.exitFullscreen();
        }else if (document.webkitCancelFullScreen){
          document.webkitCancelFullScreen();
        }else if (document.mozCancelFullScreen){
          document.mozCancelFullScreen();
        }else if (document.msExitFullscreen){
          document.msExitFullscreen();
        }
      }
      else {
        if (element.requestFullscreen){
          element.requestFullscreen();
        }else if(element.webkitRequestFullScreen){
          element.webkitRequestFullScreen();
        }else if(element.mozRequestFullScreen){
          element.mozRequestFullScreen();
        }else if(element.msRequestFullscreen){
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen= !this.fullscreen;
    },
    editActivedEvent({rowIndex, row}) {
      this.itemDisabled = row.ITEM_ID == ''? false: true
    }
  }
}
</script>
