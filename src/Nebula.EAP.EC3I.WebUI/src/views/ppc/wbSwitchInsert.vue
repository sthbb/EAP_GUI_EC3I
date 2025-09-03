<template>
    <div>
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <template v-slot>
              <vxe-select v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')" disabled>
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
              <vxe-select v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')">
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
              <vxe-select v-model="searchForm.FAC_ID" :placeholder="$t('tg_placeholder')">
                <vxe-option v-for="(item, index) in facList" 
                  :key="index" 
                  :value="item.value" 
                  :label="item.label">
                </vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item>
            <template>
              <vxe-button icon="fa fa-search" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
              <vxe-button icon="fa fa-undo" @click="reload">{{$t('btn_reset')}}</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
        <div class="vxe-row" style="padding: 0 0 12px 12px;border: 1px solid #ebebeb;overflow-x: hidden;">
          <div class="vxe-col--14">
            <el-divider content-position="left">{{$t('WB_PPC_BIND')}}</el-divider>
            <el-transfer
                v-model="transferObj.bindEqpList"
                :props="{ key: 'value', label: 'label' }"
                :titles="['Source', 'Target']"
                :data="transferObj.unBindEqpList"
                @change="handleChange"
                @right-check-change="handleRightChange">
            </el-transfer>
          </div>
          <div class="vxe-col--10">
            <el-divider content-position="left">{{$t('WB_PPC_CONFIG_ITEM')}}</el-divider>
            <vxe-form ref="compForm"
                title-align="right"
                title-width="140" 
                :data="commitFormData">
                <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID" :item-render="{}">
                    <template #default="{ data }">
                      <div class="eqp-tag-list" v-if="data.EQP_LIST.length>0">
                        <el-tag :key="index" 
                          v-for="(item, index) in data.EQP_LIST" 
                          closable
                          :disable-transitions="false"
                          @close="handleTagClose(index)"> 
                          {{item.EQP_ID}} 
                        </el-tag>
                      </div>
                      <div v-else class="eqp-tag-list">
                        <el-tag></el-tag>
                      </div>
                    </template>
                </vxe-form-item>
                <vxe-form-item :title="$t('WB_PPC_EXEC_TIME')" field="EXEC_TIME" :item-render="{}">
                    <template #default="{ data }">
                        <el-time-select style="width:130px;" 
                            :disabled="data.DISABLED_FLAG"
                            v-model="data['CONFIG_ITEM'].EXEC_TIME" 
                            :picker-options="{ start: '00:00', step: '00:01', end: '24:00'}"
                            placeholder="选择时间">
                        </el-time-select>
                    </template>
                </vxe-form-item>
                <vxe-form-item :title="$t('WB_PPC_EXEC_SWITCH')" field="EXEC_SWITCH" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-switch v-model="data['CONFIG_ITEM'].EXEC_SWITCH" 
                            open-label="On" open-value="On" 
                            close-label="Off" close-value="Off"
                            :disabled="data.DISABLED_FLAG">
                        </vxe-switch>
                    </template>
                </vxe-form-item>
                <vxe-form-item :title="$t('WB_PPC_DIE_COUNT')" field="DIE_COUNT" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input style="width:130px;" 
                          v-model="data['CONFIG_ITEM'].DIE_COUNT" 
                          type="number" 
                          min="1" 
                          max="5"
                          :disabled="data.DISABLED_FLAG">
                        </vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item :title="$t('WB_PPC_SUSPEND')" field="SUSPEND" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input style="width:130px;" 
                            v-model="data['CONFIG_ITEM'].SUSPEND"
                            type="integer"
                            :min="0" 
                            :controls="false"
                            :disabled="data.DISABLED_FLAG">
                        </vxe-input>
                    </template>
                </vxe-form-item>
            </vxe-form>
          </div>
        </div>
    </div>
</template>
<script>
export default {
  name: "wbSwitchInsert",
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
        facList: [],        
        eqpTypeList: [],        
        eqpModelList: [],        
        ppcConfigList:[],
        transferObj: {
            EQP_TYPE: '',
            MODEL_ID: '',
            FAC_ID: '',
            bindEqpList: [],
            unBindEqpList: []
        },
        commitFormData: {
            DISABLED_FLAG: true,
            EQP_LIST: [],
            CONFIG_ITEM: {
              EXEC_TIME: '00:00',
              EXEC_SWITCH: 'Off',
              DIE_COUNT: '1',
              SUSPEND: '0'
            }            
        },
        searchForm: {        
            EQP_TYPE: '',
            MODEL_ID: '',
            FAC_ID: ''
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
    initComboEqpId(eqpType,modelId,facId){
      this.$api.ppc.getEqpWithUnConfigPPC(eqpType,modelId,facId).then(res => {
        const unBindEqpList = res.data.map((item,index) =>{
          return {id:index,value:item.value,label:item.label}
        }) 
        this.transferObj = {
            EQP_TYPE: eqpType,
            MODEL_ID: modelId,
            FAC_ID: facId,
            bindEqpList: [],
            unBindEqpList: unBindEqpList
        }
      })
    },
    searchEvent(){
      let eqpType = this.searchForm.EQP_TYPE??''
      let modelId = this.searchForm.MODEL_ID??''
      let facId = this.searchForm.FAC_ID??''
      this.initComboEqpId(eqpType,modelId,facId)
      this.commitFormData.EQP_LIST = []
    },
    reload() {
      //重置查询条件后查询表单
      this.searchEvent()
    },
    handleChange(rightList,moveFlag,moveList){
      if(moveFlag === 'left'){
        moveList.map((moveItem)=>{
          //表示先获取这个元素的下标，然后从这个下标开始计算，删除长度为1的元素
          let eqpIdList = this.commitFormData.EQP_LIST.map((item_v)=>{ return item_v.EQP_ID })
          let delIndex = eqpIdList.indexOf(moveItem)
          //从PPC配置项集合中移除该设备编号
          this.commitFormData.EQP_LIST.splice(delIndex,1)
        })

        //根据是否选用绑定设备，设置按钮状态
        const editArr = this.$utils.toArray(this.commitFormData.EQP_LIST)
        if(editArr && editArr.length > 0){
          this.commitFormData.DISABLED_FLAG = false
        } else{
          this.commitFormData.DISABLED_FLAG = true
        }
      }
    },
    handleRightChange(rightCheckedList,rightChangedList){
      //复选框状态变化集合遍历
      rightChangedList.map((changeItem)=>{
        if(rightCheckedList.indexOf(changeItem) > -1){
          //在PPC配置项集合中加入该设备编号
          this.commitFormData.EQP_LIST.push({ 
              EQP_ID: changeItem,
              EQP_TYPE: this.transferObj.EQP_TYPE, 
              MODEL_ID: this.transferObj.MODEL_ID, 
              FAC_ID: this.transferObj.FAC_ID  
          })
        }else{   
          //表示先获取这个元素的下标，然后从这个下标开始计算，删除长度为1的元素
          let eqpIdList = this.commitFormData.EQP_LIST.map((item_v)=>{ return item_v.EQP_ID })
          let delIndex = eqpIdList.indexOf(changeItem)
          //从PPC配置项集合中移除该设备编号
          this.commitFormData.EQP_LIST.splice(delIndex,1)          
        }
      })
      //根据是否选用绑定设备，设置按钮状态
      const editArr = this.$utils.toArray(this.commitFormData.EQP_LIST)
      if(editArr && editArr.length > 0){
        this.commitFormData.DISABLED_FLAG = false
      } else{
        this.commitFormData.DISABLED_FLAG = true
      }
    },
    handleTagClose(tagIndex){
      this.commitFormData.EQP_LIST.splice(tagIndex,1)
    },
    async confirmEvent(isClose){
      let flag = {insertFlag: true, closeFlag: isClose}
      this.ppcConfigList = this.commitFormData.EQP_LIST.map((item)=>{
        return {
          EQP_ID: item['EQP_ID'],
          EQP_TYPE: item['EQP_TYPE'], 
          MODEL_ID: item['MODEL_ID'], 
          FAC_ID: item['FAC_ID'],
          EXEC_TIME: this.commitFormData['CONFIG_ITEM']['EXEC_TIME'],
          EXEC_SWITCH: this.commitFormData['CONFIG_ITEM']['EXEC_SWITCH'],
          DIE_COUNT: this.commitFormData['CONFIG_ITEM']['DIE_COUNT'],
          SUSPEND: this.commitFormData['CONFIG_ITEM']['SUSPEND']
        }
      })  
      if(this.ppcConfigList.length > 0){
        this.$emit('compCommit',this.ppcConfigList)
      }else{
        flag.insertFlag = false
        flag.closeFlag = false
        this.$show.openWarning(this.$t('tb_ppc_bindEqp_not_empty'))
      }     
       
      return flag
    }
  },  
}
</script>

<style lang="scss" scoped>
/deep/ .vxe-select {
    width: 160px !important;
}
/deep/ .el-transfer-panel__body,
/deep/ .el-transfer-panel__list {
    height: 300px;
}
.eqp-tag-list{
  width: 260px;
  height: 120px;
  border: 1px solid #ebebeb;
  overflow-x: hidden;
  overflow-y: auto;
  .el-tag {
    margin: 10px 0 0 10px;
  }
}
</style>