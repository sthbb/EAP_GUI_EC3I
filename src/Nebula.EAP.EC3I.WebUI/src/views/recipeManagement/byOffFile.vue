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
              :on-change="handleChange"
              :show-file-list="false"
              :file-list="fileList"
              accept=".png,.jpg,.zip"
              :auto-upload="false">
              <el-button size="small" type="primary">点击上传</el-button>
              <div slot="tip" class="el-upload__tip">只能上传jpg/png/zip文件，且不超过20M</div>
            </el-upload>
            <div class="bottomLine" v-for="(item,index) in fileList" :key="index">
                    <div style="display:flex; flex:1;min-width:0;">
                        <div class="txtPadding" :id="'fname'+index">
                           {{item.name}}
                        </div>
                    </div>
                    <div style="display:flex;">
                        <div style="width:80px;display: flex;align-items: center;">
                            <el-popover
                                v-if="isImage(item.name)"
                                placement="bottom"
                                trigger="hover"
                                @show="handlePictureCardPreview(item)">
                                <img width="100%" :src="picUrl" alt="">
                                <span
                                slot="reference"
                                class="el-upload-list__item-preview"
                                >
                                <i class="el-icon-zoom-in iconSet"></i>
                                </span>
                            </el-popover>
                            <i class="el-icon-download iconSet" style="color:#409eff;" @click="handleDownload(item)" ></i>
                            <i class="el-icon-delete iconSet" style="color:#f56c6c;" @click="handleRemove(item)"></i>
                        </div>
                    </div>
                    
                </div>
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
        //是否是图片
        isImage(name){
            let extension=name.substring(name.lastIndexOf("."));
            return extension==='.png'||extension==='.jpg';
        },
      //获取byOff文件
      getByOffFiles() {
        this.$api.Recipe.GetByOffFiles(this.recipeInfo)
          .then(res => {
            if (res.data.IsOk===true) {
                this.fileList.length=0;
                res.data.Pics.forEach(p => {
                  this.fileList.push({
                    name:p.FileName,
                    url:this.getBase64(p.PicBase64Str,this.isImage(p.FileName),name.substring(name.lastIndexOf(".")+1)),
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
                  this.$api.Recipe.DelByOffFile({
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
        console.log('-----------上传文件',file);
        //判断文件大小是否超过20M
        if(file.size>20971520)
        {
            this.$show.openWarning("文件大小不能超过20M");
            return;
        }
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
              //图片将文件转换为blob并且创建url以便显示
              if(this.isImage(file.name))
              {
                this.$set(file,'url',URL.createObjectURL( new Blob([file.raw], { type: file.raw.type })));
              }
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
        link.target = "_blank";
        if(this.isImage(file.name))
        {
            link.href = file.url;
            link.click();
        }
        else
        {
            this.$api.Recipe.DownLoadByOffFile({
                ...this.recipeInfo,
                fileName:file.name
            })
            .then(res => {
                link.href =  window.URL.createObjectURL(new Blob([res.data]));
                link.click();
            })
        }
        
      },
      clearStatus() {
        this.isShow = false;
        this.fileList=[];
      },
      getBase64(base64,isImg,fileExtension) {
        if (base64 === "" || base64 == null) {
          return "";
        }
        let dataFmt="data:image/"+fileExtension+";base64,";
        if(!isImg)
        {
            dataFmt="data:application/x-zip-compressed;base64,";
        }
        var changebase64 =
          dataFmt + base64.replace(/[\r\n]/g, "");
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
  .bottomLine{
        display: flex;
        align-items: center;
        justify-content: space-between;
  }
  .txtPadding{
        padding-left: 10px;
    }
  .iconSet{
        font-size:18px;
        margin-left:10px;
        cursor:pointer;
    }
  </style>
  