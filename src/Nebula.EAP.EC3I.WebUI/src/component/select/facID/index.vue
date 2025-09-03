<template>
  <vxe-select
    :value="facID"
    :placeholder="placeholder"
    :clearable="clearable"
    :style="styleStr"
    @change="change"
    @clear="clear"
    :disabled="disabled"
    :filterable="filterable"
    :transfer="transfer"
>
    <vxe-option
        v-for="(item, index) in facIDList"
        :key="index"
        :value="item"
        :label="item"
    ></vxe-option>
  </vxe-select>
</template>

<script>
export default {
    model:{
        prop:'facID',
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
        facID:{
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
          facIDList:[],
        }
    },
    created(){
        this.initComboFacId();
    },
    methods:{
        //工厂数据
      initComboFacId() {
        this.$api.Common.getFactory().then((res) => {
            this.facIDList = res.data;
        });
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