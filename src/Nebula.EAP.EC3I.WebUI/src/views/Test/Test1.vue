<template>
  <div >
      <el-row  style="padding:5px">
          <el-col :span="17">
           <template #default>
            Defect Code
            <vxe-select v-model="defectCode">
              <vxe-option v-for="(item,index) in defectedList" :key="index" :label="item.label" :value="item.value"></vxe-option>
            </vxe-select>

            <vxe-button type="button" status="primary" icon="fa fa-edit" :content="$t('frm_item_strip_edit_mdf')" @click="ConfigUpdate"></vxe-button>
            <vxe-button type="button" status="danger" icon="fa fa-edit" :content="$t('frm_item_strip_edit_mdfAll')" @click="ConfigUpdateAll"></vxe-button>
            <vxe-button type="button" status="info" icon="fa fa-repeat" :content="$t('frm_item_strip_edit_restore')" @click="ConfigRestore"></vxe-button>
            <vxe-button type="button" status="success" icon="fa fa-save" :content="$t('frm_item_strip_edit_save')" @click="ConfigSave"></vxe-button>
           </template>
          </el-col>
          <el-col :span="7">
              <span class="legend dummy-legend">DUMMY</span>
              <span class="legend no-die-legend">NODIE</span>
              <span class="legend reject-legend">REJECT</span>
              <span class="legend x-out-legend">X-OUT</span>
          </el-col>
      </el-row>
  </div>
</template>

<script>

export default ({
  data(){
    return {
      defectCode:'',
      defectCodeList:[],
    }
  }
})
</script>

<style lang="scss" scoped>
.el-row{
  background-color: white;
}

.legend {
  display: inline-block;
  text-align: center;
}

.good-legend {
  background-color: limegreen;
  border: 1px solid black;
}
.dummy-legend {
  background-color: yellow;
  border: 1px solid black;
}
.no-die-legend {
  background-color: transparent;
  border: 1px solid black;
}
.reject-legend {
  background-color: red;
  border: 1px solid black;
}
.x-out-legend {
  background-color: dodgerblue;
  border: 1px solid black;
}
</style>