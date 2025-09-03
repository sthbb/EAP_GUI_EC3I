<template>
    <div>
        <vxe-form ref="compForm"  
            style="margin-left: .8em;" 
            title-align="right"  
            title-width="160" 
            :data="searchForm" 
            :rules="validFormRules"
            @submit="compFormSubmit"> 
            <vxe-form-item :span="14" :title="$t('tb_email_smtp_id')" field="ID" reset-value="">
                <template v-slot>
                    <vxe-select v-model="searchForm.ID" clearable :placeholder="$t('tg_placeholder')">
                        <vxe-option v-for="(item, index) in wmcEmailSmtpList" 
                            :key="index" 
                            :value="item.value" 
                            :label="item.label">
                        </vxe-option>
                    </vxe-select>
                </template>
            </vxe-form-item>
            <vxe-form-item :span="14" :title="$t('tb_email_sender')" field="SENDER" reset-value="">
                <template v-slot>
                    <vxe-input 
                        v-model="searchForm.SENDER" 
                        clearable 
                        :placeholder="$t('tg_placeholder_input')">
                    </vxe-input>
                </template>
            </vxe-form-item>     
            <vxe-form-item :span="14" :title="$t('tb_email_smtp')" field="SMTP_SERVER" reset-value="">
                <template v-slot>
                    <vxe-input 
                        v-model="searchForm.SMTP_SERVER" 
                        clearable 
                        :placeholder="$t('tg_placeholder_input')">
                    </vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item :span="14" :title="$t('tb_smtp_port')" field="SMTP_PORT" reset-value="">
                <template v-slot>
                    <vxe-input 
                        v-model="searchForm.SMTP_PORT" 
                        clearable 
                        :placeholder="$t('tg_placeholder_input')">
                    </vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item :span="14" :title="$t('tb_smtp_email')" field="SMTP_EMAIL" reset-value="">
                <template v-slot>
                    <vxe-input v-model="searchForm.SMTP_EMAIL" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
            </vxe-form-item> 
            <vxe-form-item :span="14" :title="$t('tb_smtp_protocol')" field="SMTP_PROTOCOL" reset-value="">
                <template v-slot>
                    <vxe-select v-model="searchForm.SMTP_PROTOCOL" :placeholder="$t('tg_placeholder')">
                        <vxe-option v-for="(item, index) in protocolList" 
                            :key="index" 
                            :value="item.value" 
                            :label="item.label">
                        </vxe-option>
                    </vxe-select>
                </template>
            </vxe-form-item>
            <vxe-form-item :span="24" :title="$t('tb_smtp_auth')" field="AUTHENTICATION" reset-value="">
                <template v-slot>
                    <vxe-radio-group v-model="searchForm.AUTHENTICATION">
                        <vxe-radio-button label="0" content="无"></vxe-radio-button>
                        <vxe-radio-button label="1" content="用户名和密码"></vxe-radio-button>
                    </vxe-radio-group>
                </template>
            </vxe-form-item>
            <vxe-form-item :span="14" :title="$t('tb_USER_NAME')" field="USER_NAME" reset-value="">
                <template v-slot>
                    <vxe-input v-model="searchForm.USER_NAME" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item :span="14" :title="$t('PASSWORD_Label')" field="PASSWORD" reset-value="">
                <template v-slot>
                    <vxe-input :type="!!searchForm.PASSWORD ?'password':'text'" v-model="searchForm.PASSWORD" clearable :placeholder="$t('tg_placeholder_input')"></vxe-input>
                </template>
            </vxe-form-item> 
            <vxe-form-item :span="14" :title="$t('tb_remark')" field="REMARK" reset-value="">
                <template v-slot>
                    <vxe-textarea v-model="searchForm.REMARK"
                        rows="3" 
                        resize="none" 
                        showWordCount
                        maxlength="500" 
                        style="width:100%"
                        :autosize="{ minRows: 2, maxRows: 3 }"
                        :placeholder="$t('frm_item_placeholder_txt')">
                    </vxe-textarea>            
                </template>
            </vxe-form-item>
            <vxe-form-item :span="14" :title="$t('tb_wmc_rule_isEnable')" field="IS_ENABLE" reset-value="">
                <template v-slot>
                    <vxe-switch v-model="searchForm.IS_ENABLE" 
                        open-label="是" open-value="Y" 
                        close-label="否" close-value="N">
                    </vxe-switch>
                </template>
            </vxe-form-item>
        </vxe-form>
    </div>
</template>

<script>
export default {
  name: 'wmcSmtpConfig', 
  data(){
    return { 
        wmcEmailSmtpList: [],
        protocolList: [
          { value:'0', label:'None' },
          { value:'1', label:'Auto' },
          { value:'2', label:'SslOnConnect' },
          { value:'3', label:'StartTls' },
          { value:'4', label:'StartTlsWhenAvailable' }
        ], 
        searchForm: {        
            SENDER: '',
            SMTP_SERVER: '',
            SMTP_PORT: '',
            SMTP_EMAIL: '',
            SMTP_PROTOCOL: '',
            AUTHENTICATION: '0',
            IS_ENABLE: 'N',
            USER_NAME: '',
            PASSWORD: '',
            REMARK: ''
        }
    }
  },
  created() {
    this.$nextTick(() => { 
        //初始化下拉框数据
        this.initComboSmtpId()
    })
  },
  computed:{
    validFormRules(){
        if(this.searchForm.AUTHENTICATION === "0"){
            return {
                SENDER: [
                    { required: true, message: this.$t("tb_validator_smtp_sender") }
                ],
                SMTP_SERVER: [
                    { required: true, message: this.$t("tb_validator_smtp_server") }
                ],
                SMTP_PORT: [
                    { required: true, message: this.$t("tb_validator_smtp_port") }
                ],
                SMTP_EMAIL: [
                    { required: true, message: this.$t("tb_validator_smtp_email") }
                ],
                SMTP_PROTOCOL: [
                    { required: true, message: this.$t("tb_validator_smtp_protocol") }
                ],
                AUTHENTICATION: [
                    { required: true, message: this.$t("tb_validator_smtp_way") }
                ], 
                IS_ENABLE: [
                    { required: true, message: this.$t("tb_validator_enable") }
                ]
            }
        }else{
            return {
                SENDER: [
                    { required: true, message: this.$t("tb_validator_smtp_sender") }
                ],
                SMTP_SERVER: [
                    { required: true, message: this.$t("tb_validator_smtp_server") }
                ],
                SMTP_PORT: [
                    { required: true, message: this.$t("tb_validator_smtp_port") }
                ],
                SMTP_EMAIL: [
                    { required: true, message: this.$t("tb_validator_smtp_email") }
                ],
                SMTP_PROTOCOL: [
                    { required: true, message: this.$t("tb_validator_smtp_protocol") }
                ],
                AUTHENTICATION: [
                    { required: true, message: this.$t("tb_validator_smtp_way") }
                ], 
                IS_ENABLE: [
                    { required: true, message: this.$t("tb_validator_enable") }
                ],
                USER_NAME: [
                    { required: true, message: this.$t("tb_validator_smtp_username") }
                ], 
                PASSWORD: [
                    { required: true, message: this.$t("tb_validator_smtp_pass") }
                ]
            }
        }
    }
  },
  watch: {
    "searchForm.ID": {
        handler(newVal, oldVal) {
            let matchedItem = this.wmcEmailSmtpList.find(item => item.value === newVal)
            this.searchForm.SMTP_EMAIL = matchedItem ? matchedItem.label : ''
            !!newVal && this.getSmtpConfig(newVal)
        }
    }
  },
  methods: {
    initComboSmtpId(){
        return new Promise((resolve) => {
            this.$api.waferMapConvert.initComboSmtpId().then((res) => {
                this.wmcEmailSmtpList = res.data.map((item,index) =>{
                    return {id:index,value:item.value,label:item.label}
                })
                resolve(this.wmcEmailSmtpList)
            })
        })
    },
    getSmtpConfig(smtpId){
      return new Promise((resolve) => {
        this.$api.waferMapConvert.getSmtpConfig(smtpId).then((res) => {
            //表单初始化赋值
            this.$refs.compForm.$children.forEach((formItem) => {
                let fieldName = formItem["field"] 
                if(!fieldName) return;
                this.$set(this.searchForm,fieldName,res.data[fieldName])
            }) 
            resolve()
        }).catch((err)=>{
            if(err.status === 204){
                this.$show.not_find_data()
            }else{
                this.$show.openFailed(JSON.stringify(err))
            }
        })
      })
    },
    async compFormSubmit(){
      const that = this
      let validateFlag = false 
      const errMap = await that.$refs.compForm.validate().catch(errMap => errMap)
      if (errMap) {
        validateFlag = false
        that.$show.openFailed(that.$t('msg_verification_failed'))
      } else {   
        validateFlag = true 
        that.$emit('compCommit',that.searchForm)      
      }
      return validateFlag
    }
  }
};
</script>