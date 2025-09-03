<template>
    <vxe-select
      :value="eqpModel"
      :placeholder="placeholder"
      :clearable="clearable"
      :style="styleStr"
      @change="change"
      @clear="clear"
      :disabled="disabled"
      :filterable="filterable"
      :transfer="transfer">
        <slot name="more"></slot>
        <vxe-option
            v-for="(item, index) in eqpModelList"
            :key="index"
            :value="item.value"
            :label="item.label">
        </vxe-option>
    </vxe-select>
  </template>
  
  <script>
  export default {
      model:{
          prop:'eqpModel',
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
          eqpModel:{
              type:String,
          },
          disabled:{
            type:Boolean,
            default:false
          },
          filterable:{
            type:Boolean,
            default:false,
          },
          transfer: {
            type: Boolean,
            default: false
          }
      },
      data(){
          return{
              eqpModelList:[],
          }
      },
      methods:{
          //初始化设备型号
          initComboEqpModel(eqpType) {
            if(eqpType)
            {
                this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
                    this.eqpModelList=res.data.map(m=>{
                        return {
                            id: m.MODEL_ID,
                            value: m.MODEL_ID,
                            label: m.MODEL_ID,
                        }
                    })
                });
            } else{
                this.eqpModelList = []
            }
            },
          //改变事件
          change(event){
              this.$emit('change',event.value);
          },
          //清空事件
          clear(event){
              this.$emit('clear',event)
          }
      }
  }
  </script>
  
  <style>
  
  </style>