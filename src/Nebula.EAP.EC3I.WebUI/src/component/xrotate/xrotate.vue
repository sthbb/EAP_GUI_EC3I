<template>
  <div style="height: 90px;width: 120px;">
    <el-row style="height: 30px;" class="center">
      <vxe-button icon="fa fa-angle-up fa-2x" type="text" :title="'180'" @click="up(180)"></vxe-button>
    </el-row>
    <el-row style="height: 30px;">
      <el-col :span="12" class="center">
        <vxe-button icon="fa fa-angle-left fa-2x" type="text" :title="'90'" @click="left(90)"></vxe-button>
      </el-col>
      <el-col :span="12" class="center">
        <vxe-button icon="fa fa-angle-right fa-2x" type="text" :title="'270'" @click="right(270)"></vxe-button>
      </el-col>
    </el-row>
    <el-row style="height: 30px;" class="center">
      <vxe-button icon="fa fa-angle-down fa-2x" type="text" :title="'0'" @click="down(0)"></vxe-button>
    </el-row>
  </div>
</template>

<script>
export default {

methods:{
up(angle){
this.$emit("rotate",angle)
},
left(angle){
  this.$emit("rotate",angle)
},
right(angle){
  this.$emit("rotate",angle)
},
down(angle){
  this.$emit("rotate",angle)
}
}
};
</script>

<style scoped>
.center {
  height: 30px;
  display: flex;
  justify-content: center;
  align-items: center;
}
</style>