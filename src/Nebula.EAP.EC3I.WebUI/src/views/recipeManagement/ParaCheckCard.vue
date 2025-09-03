<template>
    <el-card class="box-card" :body-style="{ padding: '2px' }">
    <div slot="header" class="para-card-header clearfix">
            <span class="header-span">{{'PARA_NAME:' + info.PARA_NAME?info.PARA_NAME:''}}</span>
        </div>
        <div class="para-card-body">
            <vxe-form class="param-card-frm"
                    :data="info"
                    title-align="left"
                    title-width="108">
                <vxe-form-item class="vxe-frm-item" :title="$t('param_card_curr_val')" field="CURR_VAL">
                    <template v-slot>
                        <vxe-input style="width:116.88px;" class="normalInput" v-model="info.CURR_VAL" :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                        <vxe-button style="width:77.92px;" class="unitOrTillInput" type="button" status="normal" :title="info.PARA_UNITS" disabled>{{info.PARA_UNITS}}</vxe-button>
                    </template>
                </vxe-form-item>
                
                <vxe-form-item class="vxe-frm-item" :title="$t('param_card_para_range')" field="PARA_RANGE">
                    <template v-slot>
                        <template v-if="info.PARA_MODE === 'Range'">
                            <vxe-input style="width:22%"  class="lowerInput" v-model="info.LOWER_LIMIT" :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                            <vxe-button style="width:16%"  class="unitOrTillInput" type="button" status="normal" icon="el-icon-minus" disabled></vxe-button>
                            <vxe-input style="width:22%"  class="upperInput" v-model="info.UPPER_LIMIT" :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                            <vxe-button style="width:40%" class="unitOrTillInput" type="button" status="normal" disabled :title="info.PARA_UNITS">{{info.PARA_UNITS}}</vxe-button>
                        </template> 
                        <template v-else-if="info.PARA_MODE === 'Exact'">
                    <!-- <vxe-form-item class="vxe-frm-item" :title="$t('param_card_para_target')" field="TARGET"> -->
                            <vxe-input style="width:116.88px;" class="normalInput" v-model="info.TARGET" :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                            <vxe-button style="width:77.92px;" class="unitOrTillInput" type="button" status="normal" disabled :title="info.PARA_UNITS">{{info.PARA_UNITS}}</vxe-button>
                    <!-- </vxe-form-item> -->
                        </template>
                        <template v-else-if="info.PARA_MODE === 'None'">
                            <!-- <vxe-form-item class="vxe-frm-item" :title="$t('param_card_para_none')" field="NONE"> -->
                                    <vxe-input style="width:194.81px;" class="noneControlInput" v-model="info.NONE" disabled></vxe-input>
                            <!-- </vxe-form-item> -->
                        </template>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="$t('param_card_para_mode')" field="PARA_MODE">
                    <template v-slot>
                        <vxe-select style="width:194.81px;" v-model="info.PARA_MODE" placement="top" disabled>
                            <vxe-option v-for="paramModel in ParamModelList" :key="paramModel.value" :value="paramModel.value" :label="paramModel.label"></vxe-option>
                        </vxe-select>
                    </template>
                </vxe-form-item>
            </vxe-form>
        </div>
    </el-card>
</template>

<script>
    export default {
        name: "ParaCheckCard",
        props:{
            info: {
                type: Object,
                // default:
                //     {
                //         PARA_NAME: 'DefaultName',
                //         CURR_VAL: 19,
                //         PARA_MODE: 'Exact',
                //         LOWER_LIMIT: 17,
                //         UPPER_LIMIT: 23,
                //         UNIT_PROPORTION:'',
                //         PARA_UNITS:'um',
                //         TARGET:20,
                //         IS_RESULT:'',
                //         PARA_ID:'',
                //         MODEL_ID:'',
                //         RECIPE_ID:'',
                //         NONE:'NoneControl'
                //     }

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
                infoCopy:{},
                PARA_MODE:"NONE"
            }
        },
        computed:{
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

<style type="scss" scoped>
    .text {
        font-size: 14px;
    }
    .header-span{
        color: #ffffff;
    }

    .item {
        margin-bottom: 18px;
    }

    .clearfix:before,
    .clearfix:after {
        display: table;
        content: "";
    }
    .clearfix:after {
        clear: both
    }

    .box-card {
        width: 320px;
        height: 220px;
        min-width: 320px;
        /*float: left;*/
        /*margin-top: 10px;*/
        /*margin-left: 10px;*/
        background-color: #1f2d3d;
        border-color: #1f2d3d;
    }

    .lowerInput,
    .upperInput {
        width: 68px;
    }
    .normalInput {
        width: 134px;
    }
    .noneControlInput {        
        width: 200px!important;
    }

    .unitOrTillInput {
        margin-left: 0px!important;
        background:  #1f2d3d;
        border-color: #3a4b60;
        padding: 0px!important;
    }
    .param-card-frm .vxe-frm-item {
        padding: .2em .3em .2em .2em!important;
        background-color: #1f2d3d;

    }

    .param-card-frm{
        background-color: #1f2d3d;
    }


    .box-card .para-card-header{
        margin-left: -17px!important;
        background-color: #1f2d3d;
    }

    .box-card .para-card-body{
        background-color: #1f2d3d;
        border-color: #1f2d3d;
    }

    /*标题栏线框颜色*/
    .box-card >>> .el-card__header{
        border-color: #1f2d3d;
    }
    /*下拉菜单的背景色*/
    .box-card >>> .vxe-select-option--wrapper,
        /*按钮的背景色*/
    .box-card >>> .vxe-button--content,
    /*输入框的背景色*/
    .box-card >>> .vxe-input--inner{
        background-color: #1f2d3d;
        color: #ffffff;
        border-color: #3a4b60;
    }
    .box-card >>> .vxe-form--item-title{
        color: #ffffff;
    }





</style>
