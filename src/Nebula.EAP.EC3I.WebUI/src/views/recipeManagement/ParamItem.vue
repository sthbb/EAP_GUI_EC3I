<template>
    <el-card class="box-card" :body-style="{ padding: '2px' }">
        <div class="para-card-body">
            <vxe-form class="param-card-frm"
                      :data="info"
                      title-align="left"
                      title-width="130">
                <vxe-form-item class="vxe-frm-item" :title="info.PARA_NAME  + '[Group:' + info.PARA_GROUP + ']'" field="CURR_VAL">
                    <template v-slot>
<!--                        <vxe-input class="normalInput" v-model="info.CURR_VAL" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>-->
<!--                        <vxe-button class="unitOrTillInput" type="button" status="normal" disabled>{{info.PARA_UNITS}}</vxe-button>-->
                        <vxe-input class="normalInput" v-model="info.CURR_VAL + info.PARA_UNITS" :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item class="vxe-frm-item" :title="$t('param_item_pre_ver')" field="PRE_VAL">
                    <template v-slot>
<!--                        <vxe-input class="normalInput" v-model="info.PRE_VAL" :placeholder="$t('frm_item_placeholder_txt')"></vxe-input>-->
<!--                        <vxe-button class="unitOrTillInput" type="button" status="normal" disabled>{{info.PARA_UNITS}}</vxe-button>-->
                        <vxe-input class="normalInput" v-model="info.PRE_VAL" :placeholder="$t('frm_item_placeholder_txt')" disabled></vxe-input>  <!--  + info.PARA_UNITS -->
                    </template>
                </vxe-form-item>
            </vxe-form>
        </div>
    </el-card>
</template>

<script>
    export default {
        name: "ParamItem",
        // props:['itemList'],
        props:{
            info: {
                type: Object,
                default: () => ({
                    PARA_NAME: 'DefaultName',
                    CURR_VAL: 19,
                    PARA_MODE: 'Range',
                    LOWER_LIMIT: 17,
                    UPPER_LIMIT: 23,
                    UNIT_PROPORTION:'',
                    PARA_UNITS:'%',
                    TARGET:20,
                    IS_RESULT:'',
                    PARA_ID:'',
                    MODEL_ID:'',
                    RECIPE_ID:''
                })
            },
            spec: {
                type: Object,
                default: () => ({
                    PARA_NAME: 'DefaultName',
                    CURR_VAL: 19,
                    PARA_MODE: 'Range',
                    LOWER_LIMIT: 17,
                    UPPER_LIMIT: 23,
                    UNIT_PROPORTION:'',
                    PARA_UNITS:'%',
                    TARGET:20,
                    IS_RESULT:'',
                    PARA_ID:'',
                    MODEL_ID:'',
                    RECIPE_ID:''
                })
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
        computed:{
            ParamFormDataComputed: function () {

                let ParamFormDataCopy = {
                }
                Object.assign(ParamFormDataCopy, this.info)

                let currVal = 0
                let unitProportion = 1
                let currValDisp = 0

                unitProportion = parseFloat(ParamFormDataCopy.UNIT_PROPORTION)

                if(this.isNumber(ParamFormDataCopy.CURR_VAL))
                {
                    currVal = parseFloat(ParamFormDataCopy.CURR_VAL)
                    currValDisp = (currVal / unitProportion).toFixed(3) //+ ParamFormDataCopy.PARA_UNITS
                }
                else
                {
                    currValDisp = ParamFormDataCopy.CURR_VAL //+ ParamFormDataCopy.PARA_UNITS
                }
                ParamFormDataCopy.CURR_VAL = currValDisp

                if(ParamFormDataCopy.PARA_MODE==='Exact'){
                    if(this.isNumber(ParamFormDataCopy.CURR_VAL))
                    {
                        ParamFormDataCopy.TARGET = (currVal / unitProportion).toFixed(3)
                        this.info.TARGET = currVal / unitProportion
                        this.spec.TARGET = currVal / unitProportion
                    }
                    else
                    {
                        this.info.TARGET = ParamFormDataCopy.CURR_VAL
                        this.spec.TARGET = ParamFormDataCopy.CURR_VAL
                    }
                }
                else if(ParamFormDataCopy.PARA_MODE==='Range') {
                    let lowerLimit = 0
                    let upperLimit = 0
                    lowerLimit = parseFloat(ParamFormDataCopy.LOWER_LIMIT.replace("%" , ""))
                    upperLimit = parseFloat(ParamFormDataCopy.UPPER_LIMIT.replace("%" , ""))

                    if(lowerLimit === NaN && upperLimit === NaN)
                    {

                    }
                    else
                    {

                    }
                    /*
                    if (lowerLimit==0&& upperLimit==0)
                    {
                        this.lb_CURR_VAL.Appearance.ForeColor = Color.Red;
                        this.txtSpecValue.Text = "基准数据不不准确";
                        info.IS_RESULT = "N";
                        info.IS_RESULT = "N";
                    }
                    else
                    {
                        if ((info.PARA_ID == "VDT_ORG_THICK[2]-0" || info.PARA_ID == "PPD_Z_ORG_THICK[8]-0" )&& info.MODEL_ID == "DFD8761")
                        {
                            if (info.RECIPE_ID.Contains("OS"))
                            {
                                this.txtSpecValue.Text = 860 + "-" + 1080;
                                info.UPPER_LIMIT = 1080+"";
                                info.LOWER_LIMIT = 860+"";
                                spec.LOWER_LIMIT = 1080+"";
                                spec.UPPER_LIMIT = 1080+"";
                            }
                            else
                            {
                                this.txtSpecValue.Text = 860 + "-" + 1060;
                                info.LOWER_LIMIT = 860 + "";
                                spec.LOWER_LIMIT = 860 + "";
                                info.UPPER_LIMIT = 1060 + "";
                                spec.UPPER_LIMIT = 1060 + "";
                            }
                        }
                        else
                        {
                            if (LOWER_LIMIT.Contains("%"))
                            {
                                lowerLimit = currVal / unitProrotion - Math.Abs(currVal / unitProrotion) * lowerLimit;
                            }
                            else
                            {
                                lowerLimit = currVal / unitProrotion - lowerLimit;
                            }
                            if (UPPER_LIMIT.Contains("%"))
                            {
                                upperLimit = currVal / unitProrotion + Math.Abs(currVal / unitProrotion) * upperLimit;
                            }
                            else
                            {
                                upperLimit = currVal/unitProrotion + upperLimit;
                            }
                            int lenght = -1;
                            if (info.MODEL_ID == Common.Models.DFD6361)
                            {
                                lenght = 4;
                            }else
                            if (info.MODEL_ID == Common.Models.DGP8761)
                            {
                                lenght = 3;
                            }else
                            if (info.MODEL_ID == Common.Models.DFL7161)
                            {
                                lenght = 5;
                            }
                            if (lenght!=-1)
                            {
                                info.LOWER_LIMIT =Math.Round(lowerLimit, lenght)  + "";
                                spec.LOWER_LIMIT = Math.Round(lowerLimit, lenght)  + "";
                                info.UPPER_LIMIT = Math.Round(upperLimit, lenght) + "";
                                spec.UPPER_LIMIT = Math.Round(upperLimit, lenght) + "";
                                this.txtSpecValue.Text = Math.Round(lowerLimit, lenght) + "-" + Math.Round(upperLimit, lenght);
                            }
                            else
                            {
                                info.LOWER_LIMIT = lowerLimit + "";
                                spec.LOWER_LIMIT = lowerLimit + "";
                                info.UPPER_LIMIT = upperLimit + "";
                                spec.UPPER_LIMIT = upperLimit + "";
                                this.txtSpecValue.Text = lowerLimit + "-" + upperLimit;
                            }
                        }
                    }
                    */
                }
                else {
                    ParamFormDataCopy.TARGET = '不做限制'
                }

                ParamFormDataCopy.UPPER_LIMIT += 1

                return ParamFormDataCopy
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
            this.$set(this.info,"PARA_NAME",'参数名')
            Object.assign(this.infoCopy, this.info)
        }
    }
</script>

<style type="scss" scoped>
    .text {
        font-size: 14px;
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
        width: 288px;
        height: 90px;
        /*float: left;*/
        /*margin-top: 10px;*/
        /*margin-left: 10px;*/
    }

    .lowerInput,
    .upperInput {
        width: 68px;
    }
    .normalInput {
        width: 138px;
    }

    .unitOrTillInput {
        margin-left: 0px!important;
    }
    .param-card-frm .vxe-frm-item {
        padding: .2em .3em .2em .2em!important;
    }

    .box-card .para-card-header{
        margin-left: -17px!important;
    }

</style>

