<template>

    <vxe-modal v-model="isShow" id="myModal6" width="1006" height="720" min-width="1006"
      min-height="720" size="medium" resize storage transfer @close="clearStatus">
  
      <template #title>
        <span v-text="recipeInfo.RECIPE_ID"></span>
      </template>
      <template v-slot>
        <el-container>
          <el-main>
            <el-upload
              action="#"
              list-type="picture-card"
              :on-change="handleChange"
              :file-list="fileList"
              accept=".png,.jpg,.jpeg"
              :auto-upload="false">
                <i slot="default" class="el-icon-plus"></i>
                <div slot="file" slot-scope="{file}">
                  <img
                    class="el-upload-list__item-thumbnail"
                    :src="file.url" alt=""
                  >
                  <span class="el-upload-list__item-actions">
                    <el-popover
                      placement="bottom"
                      trigger="hover"
                      @show="handlePictureCardPreview(file)">
                      <img width="100%" :src="picUrl" alt="">
                      <span
                      slot="reference"
                      class="el-upload-list__item-preview"
                    >
                      <i class="el-icon-zoom-in"></i>
                    </span>
                    </el-popover>
                    <span
                      v-if="!disabled"
                      class="el-upload-list__item-delete"
                      @click="handleDownload(file)"
                    >
                      <i class="el-icon-download"></i>
                    </span>
                    <span
                      v-if="!disabled"
                      class="el-upload-list__item-delete"
                      @click="handleRemove(file)"
                    >
                      <i class="el-icon-delete"></i>
                    </span>
                  </span>
                </div>
            </el-upload>
            
          </el-main>
        </el-container>
      </template>
  
  
    </vxe-modal>
  </template>
  
  <script>
  import Axios from "axios";
  import upload from "@/component/upload/index.vue";
  export default {
    components:{
      upload
    },
    name: "byOff",
    props: {
      recipeInfo: {
        MODEL_ID: String,
        EQP_ID: String,
        RECIPE_ID: String,
        RECIPE_VER: String,
        PROD_TYPE: String,
      },
    },
    data() {
      return {
        isShow: false,
        picUrl: '',
        picShow: false,
        disabled: false,
        fileList:[],
      }
    },
    created() {

    },
    methods: {
      //获取byOff图片
      getByOffFiles() {
        this.$api.Recipe.GetByOffFiles(this.recipeInfo)
          .then(res => {
            if (res.data.IsOk===true) {
                this.fileList.length=0;
                res.data.Pics.forEach(p => {
                  this.fileList.push({
                    name:p.FileName,
                    url:this.getBase64(p.PicBase64Str),
                  })
                });
            }
            else
            {
              this.$show.openWarning(res.data.Msg);
            }
          })
      },
      handleRemove(file) {
        this.$XModal.confirm(this.$t('alert_sfm_004')).then(type => {   // '您确定要删除数据吗?'
            if (type === 'confirm') {
                  this.$api.Recipe.DelByOffPic({
                ...this.recipeInfo,
                fileName:file.name
              }).then(res=>{
                if(res.data.IsOk)
                {
                  this.fileList.splice(this.fileList.findIndex(w=>w.name==file.name),1);
                }
              });
            }
        })
      },
      handleChange(file)
      {
        // 请求配置
        let config = {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        };
        const formData = new FormData(); // 创建FormData对象
        formData.append("UpFile", file.raw);
        formData.append("MODEL_ID",this.recipeInfo.MODEL_ID);
        formData.append("EQP_ID",this.recipeInfo.EQP_ID);
        formData.append("RECIPE_ID",this.recipeInfo.RECIPE_ID);
        formData.append("RECIPE_VER",this.recipeInfo.RECIPE_VER);
        formData.append("PROD_TYPE",this.recipeInfo.PROD_TYPE);
        //上传文件
        Axios.post(
          "/Recipe/UpByOffFile",
          formData,config
          ).then(res => {
            if(res.data.IsOk)
            {
              //上传成功将图片名称更换为返回的名称
              file.name=res.data.FileName;
              this.fileList.push(file);
            }
            else
            {
              //上传失败删除该图片
              this.fileList.push(file);
              this.$nextTick(()=>{
                this.fileList.splice(this.fileList.findIndex(w=>w.name==file.name),1);
                this.$show.openWarning("上传失败");
              })
              
            }
            
          }).catch(err =>{
             console.log('--------上传byoff图片报错',err);
          });

      },
      handlePictureCardPreview(file) {
        this.picUrl = file.url;
        this.picShow = true;
      },
      handleDownload(file) {
        const link = document.createElement("a");
        link.download = file.name;
        link.href = file.url;
        link.target = "_blank";
        link.click();
      },
      clearStatus() {
        this.isShow = false;
        this.fileList=[];
      },
      getBase64(base64) {
        if (base64 === "" || base64 == null) {
          return "";
        }
        var changebase64 =
          "data:image/png;base64," + base64.replace(/[\r\n]/g, "");
        return changebase64;
      },
    },
    watch: {
        isShow(newVal, oldVal) {
        if (newVal == true) {
          /*刷新数据*/
          this.getByOffFiles();
        }
      }
    },
  }
  </script>
  
  <style scoped>
  
  </style>
  