<template>
  <div class="wscn-http403-container">
    <div class="pic-403"></div>
    <div class="txt-403">没有权限，请联系管理员！</div>
  </div>
</template>

<style lang="scss" scoped>
.wscn-http403-container{
  width: 100%;
  height: 100%;

  .pic-403 {    
    width: inherit;
    height: inherit;
    background: center no-repeat;
    background-image: url("../assets/403_images/403-1.png");
    background-size: contain;
  }

  .txt-403{
    position: relative;;
    width: max-content;
    margin: 0 auto;
    bottom: 50px;
    color: #AAA;
  }
}

</style>

 