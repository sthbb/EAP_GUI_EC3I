<template>
    <div>
        <vxe-form ref="compForm"  
            title-align="right"   
            title-width="120px"
            :data="searchForm" 
            :rules="validFormRules"
            @submit="compFormSubmit">
            <vxe-form-item :span="8" :title="$t('tb_email_template_code')" field="ID" reset-value="">
                <template v-slot>
                    <vxe-select v-model="searchForm.ID" clearable :placeholder="$t('tg_placeholder')">
                        <vxe-option v-for="(item, index) in wmcEmailTemplateList" 
                            :key="index" 
                            :value="item.value" 
                            :label="item.label">
                        </vxe-option>
                    </vxe-select>
                </template>
            </vxe-form-item>      
            <vxe-form-item :span="24" :title="$t('tb_email_template_name')" field="TEMPLATE_NAME" reset-value="">
                <template v-slot>
                    <vxe-input 
                        v-model="searchForm.TEMPLATE_NAME" 
                        clearable 
                        :placeholder="$t('tg_placeholder_input')">
                    </vxe-input>
                </template>
            </vxe-form-item> 
            <vxe-form-item :span="24" :title="$t('tb_email_subject')" field="EMAIL_SUBJECT" reset-value="">
                <template v-slot>
                    <vxe-input 
                        v-model="searchForm.EMAIL_SUBJECT" 
                        clearable 
                        :placeholder="$t('tg_placeholder_input')">
                    </vxe-input>
                </template>
            </vxe-form-item>            
            <vxe-form-item :span="24" class="my-extra-add" :title="$t('tb_email_body')" field="EMAIL_BODY" reset-value="">
                <template v-slot>
                    <ckeditor v-model="searchForm.EMAIL_BODY"
                        :editor="editor"                      
                        :config="editorConfig"
                        @blur="validateEditor">
                    </ckeditor>
                    <span v-if="editorDataError" style="color: red;">{{ $t('tb_validator_email_body') }}</span>
                </template>
            </vxe-form-item>            
        </vxe-form>
    </div>
</template>

<script>
import ClassicEditor from '@ckeditor/ckeditor5-build-classic';

export default {
    name: "wmcEmailTemplateInsert",
    data(){
        return { 
            wmcEmailTemplateList: [],
            editor: ClassicEditor,
            editorDataError: false, // 标记编辑器内容是否为空的错误状态
            editorConfig: {
                toolbar: {
                    items: [
                        'undo',
                        'redo',
                        '|',
                        'heading',
                        '|',
                        'bold',
                        'italic',
                        '|',
                        'bulletedList',
                        'numberedList',
                        '|',
                        'insertTable'
                    ]
                },
            },
            searchForm: {   
                ID: '',     
                TEMPLATE_NAME: '',
                EMAIL_SUBJECT: '',
                EMAIL_BODY: ''
            }
        }
    },
    created() {
        this.$nextTick(() => {
            //初始化下拉框数据
            this.initComboEmailTemplateId()
        })
    },
    computed:{
        validFormRules(){
            return {
                TEMPLATE_NAME: [
                    { required: true, message: this.$t("tb_validator_template_name") }
                ],
                EMAIL_SUBJECT: [
                    { required: true, message: this.$t("tb_validator_email_subject") }
                ],
                EMAIL_BODY: [
                    { required: true, message: this.$t("tb_validator_email_body") }
                ]
            }
        }
    },   
    watch: {
        "searchForm.ID": {
            handler(newVal, oldVal) {
                let matchedItem = this.wmcEmailTemplateList.find(item => item.value === newVal)
                this.searchForm.TEMPLATE_NAME = matchedItem ? matchedItem.label : ''
                !!newVal && this.getEmailTemplateConfig(newVal)
            }
        }
    },
    methods: {
        initComboEmailTemplateId(){
            return new Promise((resolve) => {
                this.$api.waferMapConvert.initComboEmailTemplateId().then((res) => {
                    this.wmcEmailTemplateList = res.data.map((item,index) =>{
                        return {id:index,value:item.value,label:item.label}
                    })
                    resolve(this.wmcEmailTemplateList)
                })
            })
        },
        validateEditor() {
            this.editorDataError = this.searchForm.EMAIL_BODY.trim() === '';
        },
        getEmailTemplateConfig(templateId){
            return new Promise((resolve) => {
                this.$api.waferMapConvert.getEmailTemplateConfig(templateId).then((res) => {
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
            this.validateEditor();
            const errMap = await that.$refs.compForm.validate().catch(errMap => errMap)
            if (errMap || this.editorDataError) {
                validateFlag = false
                that.$show.openFailed(that.$t('msg_verification_failed'))
            } else {       
                validateFlag = true 
                that.$emit('compCommit',that.searchForm)      
            }
            return validateFlag
        }
    },
};
</script>
<style lang="scss" scoped>
/deep/ .my-extra-add .vxe-form--item-title:before {
    content: "*";
    color: #f56c6c;
    margin-right: 0.2em;
    font-family: Verdana,Arial,Tahoma;
    font-weight: 400;
}

/deep/ .ck-editor__editable {
  height: 230px;
}
</style>