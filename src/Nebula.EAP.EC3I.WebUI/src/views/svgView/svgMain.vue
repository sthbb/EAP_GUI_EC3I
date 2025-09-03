<template>
  <div>
    <vBar
      :width.sync="width"
      :height.sync="height"
      :zoom.sync="zoom"
      @changeLine="changeLine"
      @changeBasilar="changeBasilar"
      @changeRect="changeRect"
      @donwLoadPic="download"
      @handleDownJSON="handleDownJSON"
      @handleUpJSON="handleUpJSON"
      @handleClear="handleClear"
      @goldenOff="goldenOff"
      @targetOff="targetOff"
      @orgShow="orgShow"
    ></vBar>
    <div class="svg-wrap" style="background-color: #000; overflow: hidden">
      <svgDraw
        ref="svgDraw"
        :width.sync="width"
        :height.sync="height"
        :zoom.sync="zoom"
      ></svgDraw>
    </div>
  </div>
</template>
<script>
import svgDraw from './svgDraw.vue'
import vBar from './svgComponents/vBar.vue'

import { downloadJSON, upLoadJSON } from '@/utils'
export default {
  name: 'canvasDraw',
  components: {
    svgDraw,
    vBar,
  },
  data() {
    return {
      width: 2000, //默认宽度
      height: 2000, //默认高度
      zoom: 100, //默认缩放比例
    }
  },
  mounted() {},
  methods: {
    lineMethod() {
      console.log('lineMethod')
    },
    changeLine() {
      this.$refs.svgDraw.changeLine()
    },
    changeBasilar() {
      this.$refs.svgDraw.changeBasilar()
    },
    changeRect() {
      this.$refs.svgDraw.changeRect()
    },
    handleUpJSON() {
      upLoadJSON((graphyList) => {
        if (
          graphyList &&
          graphyList.basilarConfig &&
          graphyList.goldenSet.goldenList &&
          graphyList.goldenSet.GoldrectList &&
          graphyList.targetSet.vlineList &&
          graphyList.targetSet.targetRectList
        ) {
          //导入
          this.$refs.svgDraw.setGraphy(graphyList)
        } else {
          //JSON格式不正确
          this.$message({
            message: 'JSON格式不正确请检查上传的文件',
            type: 'warning',
          })
        }
      })
    },
    goldenOff() {
      this.$refs.svgDraw.goldenOff()
    },
    targetOff() {
      this.$refs.svgDraw.targetOff()
    },
    orgShow() {
      this.$refs.svgDraw.orgShow()
    },
    handleDownJSON() {
      const graphyList = this.getGraphy()
      downloadJSON(graphyList)
    },
    getGraphy() {
      return this.$refs.svgDraw.getGraphy()
    },
    setGraphy(graphyList) {
      this.$refs.svgDraw.setGraphy(graphyList)
    },
    handleClear() {
      this.$refs.svgDraw.clear()
    },
    download() {
      // ↓ 第一部分
      //const svg = document.getElementById('svgDraw').innerHTML
      const svg = this.$refs.svgDraw.innerHTML;
      const src = `data:image/svg+xml;base64,${window.btoa(
        unescape(encodeURIComponent(svg))
      )}`
      // ↓ 创建图片容器并存放
      const img = new Image() // 创建图片容器承载过渡
      img.src = src
      console.log(img.width)
      // 注意：需要在图片onload方法中执行
      img.onload = () => {
        // ↓ 第二部分
        const canvas = document.createElement('canvas')
        canvas.width = this.width
        canvas.height = this.height
        const context = canvas.getContext('2d')
        context.drawImage(img, 0, 0)
        const ImgBase64 = canvas.toDataURL('image/png')

        // myImg.src = ImgBase64
        let a = document.createElement('a')
        a.href = ImgBase64 //将画布内的信息导出为png图片数据
        a.download = 'MapByMathArtSys' //设定下载名称
        a.click() //点击触发下载
      }
    },
  },
}
</script>
