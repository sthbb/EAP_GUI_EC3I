<template>
    <div class="LP-box">
        <div class="LP-img">
            <div style="width:40%">{{CarrierInfo.PORT_NO}} </div>
            <el-image
                lazy
                class="image-info"
                :src="(CarrierInfo && CarrierInfo.FOUP_ID)?imgUrl:emptyUrl"
                fit="contain">
                    <div slot="placeholder" class="image-slot">
                        <i class="el-icon-loading"></i>{{$t('tb_menu_loading')}}
                    </div>
                    <div slot="error" class="image-slot">
                        <!-- <i class="el-icon-picture-outline"></i> -->
                    </div>
            </el-image>
        </div>
        <!-- 基本信息 -->
        <div class="base-info">
            载体号 <input :value="CarrierInfo.FOUP_ID"/><br>
            批&#12288;号 <input :value="CarrierInfo.LOT_IDS"/><br>
            片&#12288;数 <input :value="CarrierInfo.COUNTS"/><br>
            程序名 <input :value="CarrierInfo.RECIPE_IDS"/><br>
            状&#12288;态 <input :value="CarrierInfo.STATUS"/><br>
        </div>
    </div>
</template>
<script>

export default ({
    name:"LPComponent",
    props:["CarrierInfo"],
    data(){
        return {
            imgUrl: require('@/assets/board/foup_12.png'),
            emptyUrl: ''
        }
    }
})
</script>

<style lang="scss" scoped>
.LP-box{
    width:280px;
    height:150px;
    // background-color:rgb(172, 223, 165) ;
    border: 0.5px solid #CFD8DC;
}
.LP-img{
    font-size: 0.8em;
    width:100%;
    height:50px;
    margin: 0 auto;
    // background-color: rgb(230, 214, 245);
    border: 0.5px solid #E2D8CF;
    background-color: rgb(249, 247, 255);
    display: flex; 
    display: -webkit-flex;
    flex-direction:row;
}
.image-info{
    width:50px;
    height:50px;
}

.base-info{
    font-size: 0.8em;
    margin: 0 15px;
    input{
        width: 200px;
        font-size: 0.4em;
        color: #606266;
    }
}
</style>