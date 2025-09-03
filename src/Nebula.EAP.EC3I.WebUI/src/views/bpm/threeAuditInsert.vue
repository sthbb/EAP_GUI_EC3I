<template>
    <vxe-form ref="compForm"
        style="width: 400px;"
        :title-width="160"
        title-align="right"
        :data="searchForm" 
        :rules="validFormRules"
        @submit="compFormSubmit">   
        <vxe-form-item :span="24" :title="$t('tb_bpm_process')" field="BPM_PROC_TL_ID" reset-value="">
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
        <vxe-form-item :span="24" :title="$t('approve_type')" field="APPROVE_TYPE" reset-value="">
            <template #default="{ data }">
                <vxe-select 
                    v-model="data.APPROVE_TYPE" 
                    clearable
                    transfer
                    :placeholder="$t('tg_placeholder')">
                    <vxe-option value="Recipe" :label="$t('recipe')"></vxe-option>
                    <vxe-option value="EWI" label="EWI"></vxe-option>
                    <vxe-option value="AlarmRepeat" :label="$t('alarm_repeat')"></vxe-option>
                </vxe-select>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="24" :title="$t('FactoryId')" field="FAC_ID" reset-value="">
            <template #default="{ data }">
                <fac-id 
                    v-model="data.FAC_ID"
                    clearable
                    :transfer="true"
                    :placeholder="$t('tg_placeholder')">
                </fac-id>
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="24" :title="$t('tb_eqp_type_kind')" field="EQP_TYPE" reset-value="">
            <template #default="{ data }">
                <eqp-type 
                    v-model="data.EQP_TYPE"
                    clearable    
                    :transfer="true"                
                    :placeholder="$t('tg_placeholder')"
                    @change="eqpTypeChange">
                </eqp-type>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="24" :title="$t('tb_addeqp_modelid')" field="MODEL_ID" reset-value="">
            <template #default="{ data }">
                <eqp-model 
                    ref="eqpModel" 
                    v-model="data.MODEL_ID"
                    clearable
                    :transfer="true"
                    :placeholder="$t('tg_placeholder')">  
                    <template slot="more">
                        <vxe-option key="ALL" value="ALL" label="ALL"></vxe-option>
                    </template>
                </eqp-model>
            </template>
        </vxe-form-item>
    </vxe-form>
</template>

<script>
import bpmTemplate from "@/utils/bpmTemplate.json";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import facId from "@/component/select/facID/index";

export default {
    name:'threeAuditInsert',
    components: {
        eqpType,
        eqpModel,
        facId
    },
    data(){
        return {
            templateList: [],
            searchForm: {
                BPM_PROC_TL_ID: '',
                EQP_TYPE: '',
                MODEL_ID: '',
                FAC_ID: '',
                APPROVE_TYPE: ''
            },
            validFormRules: {
                BPM_PROC_TL_ID: [
                    { required: true, message: this.$t("tb_validator_cust_id") }
                ], 
                EQP_TYPE: [
                    { required: true, message: this.$t("tb_validator_fault_tolerance") }
                ], 
                MODEL_ID: [
                    { required: true, message: this.$t("tb_validator_fault_tolerance") }
                ], 
                FAC_ID: [
                    { required: true, message: this.$t("tb_validator_fault_tolerance") }
                ], 
                APPROVE_TYPE: [
                    { required: true, message: this.$t("tb_validator_fault_tolerance") }
                ]
            },
        }
    },
    created() {
        this.$nextTick(() => {
            //初始化下拉框
            this.initComboBpmProcess()
        })
    },
    methods: {
        initComboBpmProcess(){
            return new Promise(async(resolve) => {
                this.$api.bpm.getProcessKindCombList(false).then(async(res) => {    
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
                    console.log("EC3I处理后的数据："+JSON.stringify(this.templateList))  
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
        async compFormSubmit(){
            const that = this
            let validateFlag = false 
            const errMap = await that.$refs.compForm.validate().catch(errMap => errMap)
            if (errMap) {
                validateFlag = false
                that.$show.openFailed(that.$t('msg_verification_failed'))
            } else{
                validateFlag = true 
                console.log("选中BPM模板数据："+JSON.stringify(that.searchForm))  
                that.$emit('compCommit',that.searchForm)
            }            
            return validateFlag
        }
    }
}
</script>

<style lang="scss" scoped>

</style>