<template>
  <vxe-select
    :value="eqpId"
    :placeholder="placeholder"
    :clearable="clearable"
    :style="styleStr"
    @change="change"
    @clear="clear"
    :disabled="disabled"
    :filterable="filterable"
  >
    <vxe-option v-for="(item, index) in eqpIdList"
    :key="index"
    :value="item.value"
    :label="item.label"></vxe-option>
  </vxe-select>
</template>

<script>

export default {
    model:{
        prop:'eqpId',
        event:'change',
    },
    props:{
        placeholder:{
            type:String
        },
        clearable:{
            type:Boolean,
            default:false,
        },
        styleStr:{
            type:String
        },
        eqpId:{
            type:String
        },
        disabled:{
            type:Boolean,
            default:false,
        },
        filterable:{
            type:Boolean,
            default:false,
        }
    },
    data(){
        return{
            eqpIdList:[],
        }
    },
    methods:{
        //初始化设备编号
        initComboEqpId(eqpType,eqpModel){
            if(eqpModel){
                this.$api.eqpManagement.getAllEqpInfo(eqpType,eqpModel).then((res) => {
                    this.eqpIdList = res.data.map(m =>{
                        return {
                            id: m.EQP_ID,
                            value: m.EQP_ID,
                            label: m.EQP_ID,
                        }
                    })
                });
            }else{
                this.eqpIdList = []
            }
        },
        //改变事件
        change(event){
            this.$emit('change',event.value);
        },
        //清空事件
        clear(event){
            this.$emit('clear',event);
        }
    }
}
</script>
