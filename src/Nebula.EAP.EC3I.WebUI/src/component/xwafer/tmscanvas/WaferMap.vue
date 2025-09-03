<template>
  <div>
    <div class="tool-bar flex justify-between items-center pt-1 pb-1">
      <div>
        <el-button icon="el-icon-c-scale-to-original" circle @click="resetCanvas" />
        <el-button icon="el-icon-refresh" circle @click="fitCanvas" />
        <el-button icon="el-icon-zoom-out" circle @click="zoomOut" />
        <el-button icon="el-icon-zoom-in" circle @click="zoomIn" />
      </div>

      <span>
        <div>
          鼠标所在Die:
          <span>X:<span class="coord-container">{{ curHoverDie && curHoverDie.xCoord }}</span></span>
          <span>Y:<span class="coord-container">{{ curHoverDie && curHoverDie.yCoord }}</span></span>
          <span>BIN:<span class="coord-container">{{ curHoverDie && curHoverDie.hbinNo }}</span></span>
          <span>SITE:<span class="coord-container">{{ curHoverDie && curHoverDie.siteNum }}</span></span>
          <span>P/F:<span class="coord-container">{{ curHoverDie && curHoverDie.partFlg }}</span></span>
          <span>温度:<span class="coord-container">{{ curHoverDie && curHoverDie.CHUCK_TEMP }}</span></span>

        </div>
        <div>
          当前选中Die:
          <span>X:<span class="coord-container">{{ curDie && curDie.xCoord }}</span></span>
          <span>Y:<span class="coord-container">{{ curDie && curDie.yCoord }}</span></span>
          <span>BIN:<span class="coord-container">{{ curDie && curDie.hbinNo }}</span></span>
          <span>SITE:<span class="coord-container">{{ curDie && curDie.siteNum }}</span></span>
          <span>P/F:<span class="coord-container">{{ curDie && curDie.partFlg }}</span></span>
          <span>温度:<span class="coord-container">{{ curDie && curDie.CHUCK_TEMP }}</span></span>
        </div>
      </span>

    </div>
    <div
      v-if="showCanvas"
      class="wafer-wraper border"
      style="overflow:hidden;"
      :style="{width:`${wraperWidth}px`,height:`${wraperHeight}px`}"
      @mousemove="handleMouseMove"
      @mouseleave="handleMouseLeave"
      @mousewheel.stop="handleMouseWheel"
      @mouseup="handleMouseUp"
    >
      <canvas
        id="canvasMark"
        class="cursor-pointer absolute"
        :width="canvasWidth"
        :height="canvasHeight"
        style="background:transparent;z-index:1;"
        :style="{'transform': `scale(${scale})`,
                 'transform-origin':`${transformOrigin.x}px ${transformOrigin.y}px`,
                 'left':`${translate.x}px`,
                 'top':`${translate.y}px`,
        }"
        @click="handleCanvasClick"
        @mousedown="handleMouseDown"
      />
      <canvas
        id="canvas"
        class="cursor-pointer absolute"
        :width="canvasWidth"
        :height="canvasHeight"
        style="background:transparent"
        :style="{'transform': `scale(${scale})`,
                 'transform-origin':`${transformOrigin.x}px ${transformOrigin.y}px`,
                 'left':`${translate.x}px`,
                 'top':`${translate.y}px`,
        }"
        @click="handleCanvasClick"
        @mousedown="handleMouseDown"
      />
    </div>
  </div>

</template>

<script>
export default {
  props: {
    orgDatas: {
      type: Object
    },
    getColor: {
      type: Function
    }
  },
  data() {
    return {
      showCanvas: true,
      dieObj: {}, // js操作对象
      curDie: {},
      curHoverDie: {},
      gap: 2,
      sidex: 10,
      sidey: 10,
      strokeLineWidth: 1, // die描边宽度
      wraperWidth: 700,
      wraperHeight: 700,
      canvasWidth: 700,
      canvasHeight: 700,
      zoomUp: 2,
      zoomLow: 0.5,
      zoomStep: 0.1,
      canvas: null,
      canvasMark: null,
      ctx: null,
      canvasMarkCtx: null,
      dragAble: false,
      scale: 1,
      transformOrigin: {
        x: 0,
        y: 0
      },
      translate: {
        x: 0,
        y: 0
      }
    }
  },
  watch: {
    orgDatas: {
      handler() {
        if (this.orgDatas && this.orgDatas.datas) {
          //debugger

          this.drawMap()
        }
      },
      immediate: true,
      deep: true
    }
  },
  mounted() {
    this.initCanvas()
  },
  methods: {
    clear() {
      // if (this.ctx) {
      //   this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height)
      // }
      // if (this.canvasMarkCtx) {
      //   this.canvasMarkCtx.clearRect(0, 0, this.canvas.width, this.canvas.height)
      // }
      this.showCanvas = false
      this.showCanvas = true
      this.initCanvas()
    },
    fitCanvas() {
      //debugger
      this.transformOrigin = {
        // x: this.canvas.width / 2,
        // y: this.canvas.height / 2
      }
      this.translate = {
        x: 0,
        y: 0
      }
      this.scale = Math.min(parseInt((this.wraperWidth / this.canvas.width) * 100) / 100, parseInt((this.wraperHeight / this.canvas.height) * 100) / 100)
      this.zoomLow = this.scale
      this.zoomUp = this.zoomLow * 10
      this.translate.x = parseInt(this.wraperWidth - this.canvas.width * this.scale) / 2
      this.translate.y = parseInt(this.wraperHeight - this.canvas.height * this.scale) / 2
    },
    initCanvas() {
      this.canvas = document.getElementById('canvas')
      this.ctx = this.canvas.getContext('2d')
      this.canvasMark = document.getElementById('canvasMark')
      this.canvasMarkCtx = this.canvasMark.getContext('2d')
      
    },
    handleCanvasClick(e) {
      const x = parseInt(e.offsetX / (this.sidex + this.gap))
      const y = parseInt(e.offsetY / (this.sidey + this.gap))
      if (this.dieObj[`${x}-${y}`]) {
        this.recoverOneDie(this.curDie)
        this.curDie = this.dieObj[`${x}-${y}`]
        console.log(this.curDie)
        this.highLightOneDie(this.curDie, 'blue')
        this.$emit('dieClick', this.curDie)
      }
    },
    recoverOneDie(die) {
      this.canvasMarkCtx.clearRect(die.x * (this.sidex + this.gap) - this.strokeLineWidth, die.y * (this.sidey + this.gap) - this.strokeLineWidth, this.sidex + 2 * this.strokeLineWidth, this.sidey + 2 * this.strokeLineWidth)
    },
    highLightOneDie(die, color) {
      this.canvasMarkCtx.strokeStyle = color
      this.canvasMarkCtx.lineWidth = this.strokeLineWidth
      this.canvasMarkCtx.strokeRect(die.x * (this.sidex + this.gap), die.y * (this.sidey + this.gap), this.sidex, this.sidey)
      //console.log(die.x * (this.sidex + this.gap) + "    " + die.y * (this.sidey + this.gap) + "    " + this.sidex + "    " + this.sidey)
    },
    resetCanvas() {
      this.scale = 1
      this.transformOrigin = {
        x: 0,
        y: 0
      }

      this.translate = {
        x: 0,
        y: 0
      }
    },
    handleMouseLeave() {
      this.dragAble = false
    },
    handleMouseUp() {
      this.dragAble = false
    },
    handleMouseDown() {
      this.dragAble = true
    },

    handleMouseMove(e) {
      if (this.dragAble) {
        this.translate.x -= e.movementX
        this.translate.y -= e.movementY
      }
      const x = parseInt(e.offsetX / (this.sidex + this.gap))
      const y = parseInt(e.offsetY / (this.sidey + this.gap))

      if (this.curHoverDie !== this.curDie) {
        this.recoverOneDie(this.curHoverDie)
      }

      if (this.dieObj[`${x}-${y}`]) {
        this.curHoverDie = this.dieObj[`${x}-${y}`]
        if (this.curHoverDie !== this.curDie) {
          //console.log(this.curHoverDie)
          this.highLightOneDie(this.curHoverDie, 'black')
        }
      } else {
        this.curHoverDie = {}
      }
    },
    zoomIn(e) {
      if (this.scale + 0.1 < this.zoomUp) {
        this.scale += 0.1
      }
    },
    zoomOut(e) {
      if (this.scale - 0.1 > this.zoomLow) {
        this.scale -= 0.1
      }
    },
    handleMouseWheel(e) {
      // this.transformOrigin.x = e.offsetX / this.scale
      // this.transformOrigin.y = e.offsetY / this.scale
      if (e.wheelDelta > 0) { // 放大
        this.zoomIn(e)
      } else { // 缩小
        this.zoomOut(e)
      }
    },
    drawMap() {
      this.sidex = 10
      this.sidey = 10
      if (this.orgDatas.X_INDEX != "" || this.orgDatas.Y_INDEX != "")
      {
        this.sidex = this.sidex * (Number(this.orgDatas.X_INDEX)/1000)
        this.sidey = this.sidey * (Number(this.orgDatas.Y_INDEX)/1000)
      }
      this.canvas.height = (this.orgDatas.cols + 2) * (this.sidey + this.gap)
      this.canvas.width = (this.orgDatas.rows + 2) * (this.sidex + this.gap)
      this.canvasMark.height = this.canvas.height
      this.canvasMark.width = this.canvas.width
      const gap = this.gap // die之间间隙
      // this.side = parseInt((this.canvasWidth / this.orgDatas.rows) - gap) // die形边长
      //debugger
      this.orgDatas.datas.data.forEach(die => {
        this.ctx.fillStyle = this.getColor(die)
        const x = die.xCoord - this.orgDatas.offSetX + 1
        const y = die.yCoord - this.orgDatas.offSetY + 1
        this.ctx.fillRect(x * (this.sidex + gap), y * (this.sidey + gap), this.sidex, this.sidey)
        die.x = x
        die.y = y
        die.color = this.ctx.fillStyle
        this.dieObj[`${x}-${y}`] = die
      })
      this.fitCanvas()
    }
  }
}
</script>

<style>
.wafer-wraper{
  overflow: hidden;
  margin: 0 auto;
  position: relative;
  transform: rotate(180deg);
}
.tool-bar{
   margin: 0 auto;
  /* position: absolute;
  left: 0;
  top: 0;
  z-index: 10; */
}
.die-info{
   position: absolute;
  left: 0;
  top: 0;
  z-index: 10;
  background: #fff;
  border-radius: 5px;
  height: 100%;
}
.key{
  display: inline-block;
  width: 100px;
  text-align: right;
  padding-right: 2px;
}
.coord-container{
  display: inline-block;
  width: 35px;
}
.absolute{
  position: absolute;
  -webkit-transform: rotate(180deg);
  -moz-transform: rotate(180deg);
  -o-transform: rotate(180deg);
  -ms-transform: rotate(180deg);
  transform: rotate(180deg);
}
</style>
