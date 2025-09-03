<template>
<!-- 配方审核 GoldenParaCard -->
    <el-card class="box-card" :body-style="{ padding: '2px' }">
        <vxe-form class="param-card-frm"
                :data="info"
                title-align="left"
                title-width="108">
            <vxe-form-item class="vxe-frm-item" :title="info.PARA_ID  + '[CCODE:' + info.CCODE + ']'" field="PARA_VALUE" title-width="170px">
                <template v-slot>
                    <vxe-input class="normalInput" v-model="info.PARA_VALUE + info.PARA_UNITS" :title="info.PARA_VALUE + info.PARA_UNITS" disabled></vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item class="vxe-frm-item" :title="$t('param_item_pre_ver')" field="PRE_PARA_VALUE" title-width="170px">
                <template v-slot>
                    <vxe-input class="normalInput" v-model="info.PRE_PARA_VALUE" :title="info.PRE_PARA_VALUE" disabled></vxe-input>  <!--  + info.PARA_UNITS -->
                </template>
            </vxe-form-item>
        </vxe-form>
    </el-card>
</template>

<script>
    export default {
        name: "GoldenParaCard",
        props:{
            info: {
                type: Object,
                default:
                    {
                        CCODE: '',
                        EQP_ID: '',
                        PARA_ID: '',
                        PARA_INDEX: '',
                        PARA_VALUE: '',
                        PRE_PARA_VALUE: '',
                        RECIPE_ID: '',
                        RECIPE_VER: '',
                    }

            },
            spec: {
                type: Object,
                default:
                    {
                        CCODE: '',
                        EQP_ID: '',
                        PARA_ID: '',
                        PARA_INDEX: '',
                        PARA_VALUE: '',
                        PRE_PARA_VALUE: '',
                        RECIPE_ID: '',
                        RECIPE_VER: '',
                    }

            },
        },
        data(){
            return {
                ParamModelList:[
                    { value:'Exact', label:'Exact' },
                    { value:'Range', label:'Range' },
                    { value:'None', label:'None' }
                ],
                isRange: true,
                infoCopy:{}
            }
        },
        methods: {
            isNumber(any) {
                if (parseFloat(any).toString() == "NaN") {
                    return false;
                } else {
                    return true;
                }
            }
        },
        mounted() {
            Object.assign(this.infoCopy, this.info)
        }
    }
</script>

<style lang="scss" >
    .box-card {
        width: 325px;
        height: 108px;
    }
    .normalInput {
        width: 138px;
    }
    .param-card-frm .vxe-frm-item {
        padding: .2em .3em .2em .2em!important;
    }
    .box-card .para-card-header{
        margin-left: -17px!important;
    }
</style>

