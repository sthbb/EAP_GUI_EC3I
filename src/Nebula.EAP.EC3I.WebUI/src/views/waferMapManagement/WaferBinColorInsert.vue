<template>
    <div style="width: calc(100% - 12px); height: calc(100% - 12px);">
      <vxe-form style="padding-left: 0;"
        ref="compForm" 
        title-align="right" 
        title-width="100"
        :data="searchForm" 
        :rules="validFormRules"
        @submit="compFormSubmit">   
        <vxe-form-item :span="24" :title="$t('tb_cust_id')" field="CUST_ID" reset-value="">
            <template v-slot>
                <vxe-input style="width: 218px;"
                  v-model="searchForm.CUST_ID" 
                  clearable 
                  :placeholder="$t('tg_placeholder_input')"
                  :disabled="disabledFlag?'disabled':false">
                </vxe-input>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="8" :title="$t('tb_wmc_rule_id')" field="ROULE_ID" reset-value="">
            <template v-slot>
                <vxe-input v-model="searchForm.ROULE_ID" disabled="disabled"></vxe-input>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="16" :title="$t('tb_isDefault')" field="IS_DEFAULT" reset-value="">
            <template v-slot>
                <vxe-switch v-model="searchForm.IS_DEFAULT" 
                  open-label="是" open-value="Y" 
                  close-label="否" close-value="N">
                </vxe-switch>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="8" :title="$t('tb_bin_null')" field="BLANK_DIE_SET" reset-value="">
            <template v-slot>
                <el-select style="width: 100%;"
                    v-model="searchForm.BLANK_DIE_SET"
                    clearable
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in binNullCodeList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item>
        <vxe-form-item :span="8" :title="$t('tb_bincolor')" field="NULL_COLOR" reset-value="">
            <template v-slot> 
                <vxe-input class="my-color-picker" 
                  v-model="searchForm.NULL_COLOR"
                  disabled="disabled">
                  <template v-slot:suffix>
                    <input type="color" v-model="searchForm.NULL_COLOR">
                  </template>
                </vxe-input> 
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="8">
            <template v-slot> 
                <span></span>
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="8" :title="$t('tb_bin_good')" field="GOOD_DIE_SET" reset-value="">
            <template v-slot>
                <el-select style="width: 100%;"
                    v-model="searchForm.GOOD_DIE_SET"
                    clearable
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    :placeholder="$t('tg_placeholder')">
                    <el-option
                        v-for="(item, index) in binGoodCodeList"
                        :key="index"
                        :label="item.label"
                        :value="item.value">
                    </el-option>
                </el-select>
            </template>
        </vxe-form-item> 
        <vxe-form-item :span="8" :title="$t('tb_bincolor')" field="GOOD_COLOR" reset-value="">
            <template v-slot> 
                <vxe-input class="my-color-picker" 
                  v-model="searchForm.GOOD_COLOR"
                  disabled="disabled">
                  <template v-slot:suffix>
                    <input type="color" v-model="searchForm.GOOD_COLOR">
                  </template>
                </vxe-input> 
            </template>
        </vxe-form-item>
        <vxe-form-item :span="8">
            <template v-slot> 
              <vxe-button icon="fa fa-plus" circle @click="addEvent"></vxe-button>
            </template>
        </vxe-form-item> 
        <template v-for="(item,itemIndex) in extraCodeTypeList">
          <vxe-form-item class="my-extra-add"
            :span="8"  
            :key="'TYPE'+itemIndex"
            :title="$t('tb_bincode_type')+item['OTHER_CODE_TYPE']" 
            :field="'OTHER_DIE_SET'+item['OTHER_CODE_TYPE']" 
            reset-value="">
            <template v-slot>
              <el-select style="width: 100%;" 
                v-model="item['OTHER_DIE_SET']" 
                clearable 
                multiple 
                filterable 
                allow-create 
                default-first-option 
                :placeholder="$t('tg_placeholder')">
                <el-option v-for="(item, index) in item['binOtherCodeList']" 
                  :key="index" 
                  :label="item.label" 
                  :value="item.value">
                </el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item class="my-extra-add"
            :span="8" 
            :key="'COLOR'+itemIndex"
            :title="$t('tb_bincolor')+item['OTHER_CODE_TYPE']" 
            :field="'OTHER_COLOR'+item['OTHER_CODE_TYPE']" 
            reset-value="">
            <template v-slot>
              <vxe-input class="my-color-picker" v-model="item['OTHER_COLOR']" disabled="disabled">
                <template v-slot:suffix>
                  <input type="color" v-model="item['OTHER_COLOR']">
                </template>
              </vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :key="'BTN'+itemIndex" :span="8">
              <template v-slot>
                <vxe-button icon="fa fa-plus" circle @click="addEvent"></vxe-button>
                <vxe-button status="danger" icon="fa fa-minus" circle @click="delRowEvent(itemIndex)"></vxe-button>
                <vxe-button status="primary" icon="fa fa-arrow-down" circle @click="sortDownEvent(itemIndex)"></vxe-button>
                <vxe-button status="primary" icon="fa fa-arrow-up" circle @click="sortUpEvent(itemIndex)"></vxe-button>
              </template>
          </vxe-form-item> 
        </template>
      </vxe-form>
    </div>
</template>
<script>
export default {
    name: "WaferBinColor",
    props: ["tRowSelected"],
    data(){
        const faultToleranceLimitValid = ({ itemValue }) => {
            let num = Number(itemValue);
            var reg = /^\+?[1-9][0-9]*$/;
            if (reg.test(num)) {
            } else {
                return new Error(this.$t("tb_valid_number_faultTolerance"));
            }
        }

        return {
            loading: false,
            submitLoading: false,   
            disabledFlag: false, 
            binNullCodeList: [],
            binGoodCodeList: [],
            extraCodeTypeList: [],
            searchForm: {        
                CUST_ID: '',
                ROULE_ID: '',
                IS_DEFAULT: 'N',
                BLANK_DIE_SET: '',
                NULL_COLOR: '#ffffff',
                GOOD_DIE_SET: '',
                GOOD_COLOR: '#32cd32'
            },
            validFormRules: {
                CUST_ID: [
                    { required: true, message: this.$t("tb_validator_cust_id") }
                ],
                IS_DEFAULT: [
                    { required: true, message: this.$t("tb_validator_isDefault") }
                ],
                BLANK_DIE_SET: [
                    { required: true, message: this.$t("tb_validator_null_die") }
                ], 
                NULL_COLOR: [
                    { required: true, message: this.$t("tb_validator_null_color") }
                ],
                GOOD_DIE_SET: [
                    { required: true, message: this.$t("tb_validator_good_die") }
                ],
                GOOD_COLOR: [
                    { required: true, message: this.$t("tb_validator_good_color") }
                ]
            }
        }
  },
  created() {
    this.$nextTick(() => { 
      //表单初始化赋值
      this.$refs.compForm.$children.forEach((formItem) => {
          let fieldName = formItem["field"] 
          if(!fieldName) return;
          if(!!this.tRowSelected){
            this.$set(this.searchForm,fieldName,this.tRowSelected[fieldName])
          } 
      })
      //若编辑获取已设置的BIN Code
      if(!!this.tRowSelected){
        this.getBinCodeSettings(this.tRowSelected['CUST_ID'],this.tRowSelected['ROULE_ID'])
      } 
    })
  },
  methods: {
    async getBinCodeSettings(custId,ruleId){
      this.$api.waferBinCodeSettings.getBinRuleDetails(custId,ruleId)
              .then((res) => {
                  if(!res.data.IsOk){            
                      this.$show.openWarning(res.data.Msg)
                      return;
                  }
                  //
                  const binSettings = this.$utils.toArray(res.data.List)
                  //
                  const binGoodSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'GOOD_DIE_SET')
                  const binGoodCodeList = binGoodSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
                  this.binGoodCodeList = binGoodCodeList.map(v=>{ return { value: v, label: v } })
                  this.searchForm.GOOD_DIE_SET = this.$utils.toArray(binGoodCodeList)
                  this.searchForm.GOOD_COLOR = binGoodSettings[0]['BIN_COLOR']
                  //
                  const binBlankSettings = binSettings.filter(v=>v['CODE_TYPE'] == 'BLANK_DIE_SET')
                  const binBlankCodeList = binBlankSettings.map(v=>{return v['BIN_CODE']}).join(',').split(',')
                  this.binNullCodeList = binBlankCodeList.map(v=>{ return { value: v, label: v } })
                  this.searchForm.BLANK_DIE_SET = this.$utils.toArray(binBlankCodeList)
                  this.searchForm.NULL_COLOR = binBlankSettings[0]['BIN_COLOR']                  
                  //
                  this.extraCodeTypeList = binSettings.filter(v=>v['CODE_TYPE'].startsWith('OTHER_DIE_SET'))
                      .map((v,index)=>{
                        let binColor = v['BIN_COLOR']??'#ff0000'
                        let binOtherCodeList = v['BIN_CODE'].split(',').map(v=>{ return { value: v, label: v } })
                        return { 
                          OTHER_CODE_TYPE: index, 
                          OTHER_DIE_SET: v['BIN_CODE'].split(','), 
                          OTHER_COLOR: binColor,
                          binOtherCodeList: binOtherCodeList
                        }
                      })
              })
              .catch((e) => {
                  this.$show.execfailed()
              }) 
    },
    addEvent(){
      let arr = this.$refs.compForm.$children
                    .map((formItem) => {return formItem["field"]})
                    .filter((fieldName) => !!fieldName && !!fieldName.startsWith('OTHER_DIE_SET'))
                    .map(item => parseInt(item.replace('OTHER_DIE_SET', '')))
      let maxExtraIndex = arr.length>0? Math.max(...arr): 0
      let newExtraIndex = this.$mathUtils.num_add(maxExtraIndex,1)
      this.extraCodeTypeList.push({ 
            OTHER_CODE_TYPE: newExtraIndex, 
            OTHER_DIE_SET: '', 
            OTHER_COLOR: '#ff0000',
            binOtherCodeList: [] 
          })
    },
    delRowEvent(rowIndex){      
      this.extraCodeTypeList.splice(rowIndex,1)
    },
    sortDownEvent(itemIndex){
      let extraCodeTypeList =this.$utils.toArray(this.extraCodeTypeList)
      // 交换当前元素和下一个元素的位置
      if (itemIndex < extraCodeTypeList.length - 1) { 
        const currentDom = extraCodeTypeList[itemIndex]
        const nextDom = extraCodeTypeList[itemIndex+1]
        extraCodeTypeList[itemIndex] = nextDom
        extraCodeTypeList[itemIndex+1] = currentDom
        this.extraCodeTypeList = extraCodeTypeList
      }
    },
    sortUpEvent(itemIndex){
      let extraCodeTypeList =this.$utils.toArray(this.extraCodeTypeList)
      // 交换当前元素和上一个元素的位置
      if (itemIndex > 0) {        
        const currentDom = extraCodeTypeList[itemIndex]
        const preDom = extraCodeTypeList[itemIndex-1]
        extraCodeTypeList[itemIndex] = preDom
        extraCodeTypeList[itemIndex-1] = currentDom
        this.extraCodeTypeList = extraCodeTypeList
      }
    },
    async compFormSubmit(){
        const that = this
        let validateFlag = false
        const errMap = await that.$refs.compForm.validate().catch(errMap => errMap)
        const extraValidList = that.extraCodeTypeList
                                  .filter((item)=> !!item['OTHER_COLOR']
                                    && !!item['OTHER_DIE_SET'] && item['OTHER_DIE_SET'].length>0)
        if (errMap || extraValidList.length<that.extraCodeTypeList.length) {
            validateFlag = false
            that.$show.openFailed(that.$t('msg_verification_failed'))
        } else {  
            validateFlag = true 

            //去重
            let waferMapCodeList = that.$utils.toArray(that.extraCodeTypeList)
                                .map((item)=>{
                                  return{
                                    BIN_CODE_LIST: item['OTHER_DIE_SET'].join(','),
                                    BIN_CODE_COLOR: item['OTHER_COLOR']
                                  }
                                })
            waferMapCodeList = Array.from( new Set(waferMapCodeList.map(row => JSON.stringify(row))) )
                            .map((item,index) => {
                              let parseJson = JSON.parse(item)
                              return {
                                CUST_ID: that.searchForm.CUST_ID,
                                ROULE_ID: that.searchForm.ROULE_ID,
                                IS_DEFAULT: that.searchForm.IS_DEFAULT,
                                CODE_TYPE: 'OTHER_DIE_SET'+index,
                                BIN_CODE: parseJson['BIN_CODE_LIST'],
                                BIN_COLOR: parseJson['BIN_CODE_COLOR']
                              }
                            })
            //头部添加元素
            waferMapCodeList.unshift({
                      CUST_ID: that.searchForm.CUST_ID,
                      ROULE_ID: that.searchForm.ROULE_ID,
                      IS_DEFAULT: that.searchForm.IS_DEFAULT,
                      CODE_TYPE: 'GOOD_DIE_SET',
                      BIN_CODE: that.searchForm.GOOD_DIE_SET.join(','),
                      BIN_COLOR: that.searchForm.GOOD_COLOR
                    })
            waferMapCodeList.unshift({
              CUST_ID: that.searchForm.CUST_ID,
              ROULE_ID: that.searchForm.ROULE_ID,
              IS_DEFAULT: that.searchForm.IS_DEFAULT,
              CODE_TYPE: 'BLANK_DIE_SET',
              BIN_CODE: that.searchForm.BLANK_DIE_SET.join(','),
              BIN_COLOR: that.searchForm.NULL_COLOR
            })
            that.$emit('compCommit', waferMapCodeList)      
        }
        return validateFlag
    }
  }
}
</script>

<style lang="scss" scoped>
/deep/ .my-color-picker.vxe-input{
  &>.vxe-input--inner{
    padding-right: 40px;
  } 
  &>.vxe-input--suffix {
    input[type=color] {
      position: absolute;
      top: 0;
      right: -3px;
      width: 34px;
      height: 34px;
      border-color: #c8ccd6;
      cursor: pointer;
    }
  }
  
}

/deep/ .my-extra-add .vxe-form--item-title:before {
    content: "*";
    color: #f56c6c;
    margin-right: 0.2em;
    font-family: Verdana,Arial,Tahoma;
    font-weight: 400;
}
</style>