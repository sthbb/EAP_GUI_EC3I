<template>
  <el-tree 
    ref="elTree"
    :data="eqpTreeData"
    show-checkbox
    :node-key="nodeKeyId"
    :props="defaultProps"
    ></el-tree>
</template>

<script>
export default {
    props:{
        nodeKeyId:{
            type:String,
            default:"id"
        },
        defaultProps:{
            type:Object,
            default:()=>{
                return{
                    children: 'children',
                    label: 'label'
                }
            }
        },
    },
    mounted(){
        this.getEqpTreeData();
    },
    data(){
        return{
            eqpTreeData:[],              //设备树数据
        }
    },
    methods:{
        //获取设备树数据
        getEqpTreeData(){
            this.$api.Common.getEqpTree().then(res=>{
                this.eqpTreeData=res.data;
            });
        },
        //设置选中节点
        setCheckedKeys(keys)
        {
            //设置选中节点
            this.$refs.elTree.setCheckedKeys(keys);
        },
        //获取选中的节点
        getCheckedNodes()
        {
            return this.$refs.elTree.getCheckedNodes();
        }
    }
}
</script>

<style>

</style>