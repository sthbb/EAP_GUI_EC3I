<template>
  <div class="strip-box" :id="id + '-box'" @wheel="wheelEvent">
      <div class="strip-container"
          :id="id + '-container'" 
          :key="id"
          :style="{ transform: `translate(${offset_x}px, ${offset_y}px) scale(${scale})`}">
          <canvas ref="viewCanvas" 
              :id="id" 
              :width="canvasWidth" 
              :key="id" 
              :height="canvasHeight" 
              style="background-color: rgb(204, 204, 204);" 
              @contextmenu.prevent="handleContextMenu"
              @dblclick="dblClick"
              @mousedown="handlemouseDown" 
              @mousemove="mousemove"
              @mouseleave="mouseleave">
          </canvas>

          <!-- 绘制放大镜效果 不跟随canvas进行缩放，大小保持不变--> 
          <canvas ref="largeViewCanvas" 
              class="large-canvas"
              :style="{ 
                  'transform-origin': `top left`,
                  'transform': `scale(${1/this.scale})`
              }">
          </canvas>      

          <div id="rectangular"></div>
          <div id="reject-reason" class="reject-reason"></div>
          
          <!-- 右键菜单不跟随canvas进行缩放，大小保持不变-->
          <div v-show="isContextMenuVisible"
              class="context-menu"
              :style="{
                  'left': `${contextMenuX}px`,
                  'top': `${contextMenuY}px`,
                  'transform': `scale(${1/this.scale})`
              }"
              @contextmenu.prevent>
              <div class="context-menu-item" @click="handleOptionA">还原</div>
              <div class="context-menu-item" @click="handleOptionB">移动</div>
              <div v-if="isFrameSelection" class="context-menu-item" @click="handleOptionC">框选</div>
              <div class="context-menu-item" @click="handleOptionD">{{isZoomedSquare?'关闭缩略图':'启用缩略图'}}</div>
              <div v-if="offset_x !== 0" class="context-menu-item" @click="handleOptionE">基板居中</div>
          </div>
      </div>
  </div>
</template>

<script>
import Ruler from "./widgets/Ruler";
import { forEach } from 'mathjs';
export default {
  props: {
      id: {
          type: String,
          default: "strip",
      },
      interactive: Boolean,//是否交互
      ww: Number,  //单元格宽度
      hh: Number, //单元格高度
      gap: Number, //单元格间隔
      isTrace: Boolean, //是否显示Die边框
      isMultiSelected: { //是否多选
          type: Boolean,
          default: true
      },
      isCross: Boolean, //是否显示十字架
      isFrameSelection: Boolean,//是否框选
      isShowLoacation: Boolean,//显示坐标
      isOffSetOne: Boolean, //坐标是否从1开始
      isShowStripDetail: Boolean, //是否显示基板详情
      isShowGoldEdge: { //是否显示基板金色边
          type: Boolean,
          default: true,
      },
      stripmapdata: { //基板数据
          stripid: String, //基板编号
          cellGrades: String,//基板块对应的状态码
          row: Number, //行
          column: Number,//列
          block: Number, //块
          goodCode: String, //好品对应的编码
      },
      minWidth: { //画板最小宽度
          type: Number,
          default: 1200,
      },
      isNew: {  //是否生成新基板
          type: Boolean,
          default: false,
      },
      isTile:{ // 是否平铺
          type: Boolean,
          default: false
      }
  },
  data() {
      return {
          locations: [], //设备坐标
          imgLocations: [],//图像坐标
          selectedImgLocs: [],//已选择的图像位置集合  
          defectcodeColor: {}, //编码对应的颜色
          imgLocUpdCodes: {},//修改的图片位置编码
          cellGrades: "", //单元格对应的编码
          row: 0, //行
          column: 0,//列
          block: 0, //块
          stripId: '',//基板编号
          eqpType: '',//设备工站
          modelId: '',//设备型号
          eqpId: '',//设备编号
          eventName: '',//事件名称
          eventTime: '',//事件时间
          eventUser: '',//事件用户
          start_x: 0,//开始坐标x
          start_y: 0,//开始坐标y
          end_x: 0,//结束坐标x
          end_y: 0,//结束坐标y
          offset_x: 0,//x轴偏移量
          offset_y: 0,//y轴偏移量
          selectedColor: 'black', //选中颜色
          grades: [], //单元格对应的编码集合
          stripDetMsg: {},//基板详情文字
          goldEdge: {//基板金边坐标
              x1: 0,
              y1: 0,
              x2: 0,
              y2: 0
          },
          canvasContain:'',//canvas容器
          canvasWidth:0,// canvas宽度
          canvasHeight:0,// canvas高度
          lastChangeColors:{},// 上一次操作记录
          timeoutID:'',//定时器 双击时候取消上上一次操作
          scale:1, // 缩放
          realWidth:this.ww,//平铺时实际宽度  
          realHeight:this.hh,//平铺时实际高度 
          drawWidth: this.ww,//绘制时实际高度
          drawHeight:this.hh,//绘制时实际高度 
          rejectRemark:[],// 拒料原因
          isClick:false,// canvas区域内 对应一次鼠标按下 一次弹起,
          currentPass:0,//当前工序            
          contextMenuX: 0,//右键菜单x轴坐标
          contextMenuY: 0,//右键菜单y轴坐标
          isContextMenuVisible: false,//右键菜单是否显示
          dragging: false,//是否拖拽
          isZoomedSquare: false,//是否显示放大镜效果
          zoomedSquare: null,//放大镜所在小方格的位置
      };
  },
  methods: {
      // 初始化画布  typeObj.type 1表示框选  2表示单击  3表示双击 4表示拖拽  typeObj.loc表示当前操作的坐标
      initCanvas(typeObj = {type:1,loc:{start_x:0,start_y:0,end_x:0,end_y:0}},color='',code = '',isSelectAll=false,showLoc=''){ 
    
          typeObj = {
              ...typeObj,
              loc:{
                  start_x: typeObj.loc.start_x/this.scale,
                  start_y: typeObj.loc.start_y/this.scale,
                  end_x: typeObj.loc.end_x/this.scale,
                  end_y: typeObj.loc.end_y/this.scale
              }
          }
          this.grades = this.cellGrades ? this.cellGrades.split(",") : []
          /**
           * return 的项
           * 如果单元格对应的编码不存在
           * 如果分割的编码长度为0
           * 判断编码长度是否和基板总单元格数是否匹配
           */
          if(!this.cellGrades || this.grades.length === 0 || this.grades.length != this.column * this.block * this.row){
              return
          }
          let totalCloumn = this.column * this.block;  //总列数：列数*块数
          const that = this;
          clearTimeout(this.timeoutID);
          this.timeoutID = setTimeout(()=>{
              //计算宽度
              that.calcWidth()

              that.$nextTick(()=>{
                  const canvasDom = that.$refs.viewCanvas;
                  if(!canvasDom){
                      return
                  }
                  const canvasCtx = canvasDom.getContext("2d");
                  canvasCtx.clearRect(0, 0, that.canvasWidth, that.canvasHeight) // 清除画布
                  canvasCtx.font="italic normal normal 14px cursive";
                  // 在canvas中的实际位置
                  const canvas_start_x = typeObj.loc.start_x - (that.isShowLoacation ? 3/2*that.drawWidth : that.drawWidth)
                  const canvas_start_y = typeObj.loc.start_y - (that.isShowLoacation ? 3/2*that.drawHeight : that.drawHeight)
                  const canvas_end_x = typeObj.loc.end_x - (that.isShowLoacation ? 3/2*that.drawWidth : that.drawWidth)
                  const canvas_end_y = typeObj.loc.end_y - (that.isShowLoacation ? 3/2*that.drawHeight : that.drawHeight)
                  const minX = Math.ceil(Math.min(canvas_start_x,canvas_end_x))
                  const maxX = Math.floor(Math.max(canvas_start_x,canvas_end_x))
                  const minY = Math.ceil(Math.min(canvas_start_y,canvas_end_y))
                  const maxY = Math.floor(Math.max(canvas_start_y,canvas_end_y))
                  const isClick = typeObj.type === 2
                  let lineX = 0;
                  let lineY = 0;
                  let isShowMutilLocation = '' //回显多个组件的坐标
                  for (let y = 0; y < that.row; y++) {   //行
                      // 绘制每行坐标的数字
                      canvasCtx.fillStyle="#606266"
                      canvasCtx.textAlign = 'center';
                      that.isShowLoacation && canvasCtx.fillText(that.isOffSetOne ? y+1 : y,that.drawWidth-4, (y+2)*that.drawHeight+4);
                      for (let x = 0; x < totalCloumn; x++) { // 列
                          //当前列所在位置之前的基板块数
                          let blockGap = Math.floor(x / that.column);
                          // 绘制每列坐标的数字
                          canvasCtx.fillStyle="#606266"
                          canvasCtx.textAlign = 'center';
                          that.isShowLoacation && y === 0 && canvasCtx.fillText(that.isOffSetOne ? x+1 : x, (x+2+blockGap)*that.drawWidth , that.drawHeight);
                          //图片上的X轴坐标，为（列的位置+基板块间隔数）*单元格宽度
                          const currentX = (x + blockGap) * that.drawWidth;
                          //图片上的Y轴坐标
                          const currentY = y * that.drawWidth;
                          //默认起点坐标Y轴为高度，X轴为宽度,为了留空白 如果要显示坐标，则要加上一个坐标的宽度
                          const gradeX = currentX + that.drawWidth + (that.isShowLoacation ? that.drawWidth/2 : 0); 
                          const gradeY = currentY + that.drawHeight + (that.isShowLoacation ? that.drawHeight/2 : 0);
                          //新增设备上的坐标
                          that.locations.push(x + "," + y);
                          //新增图像上的坐标
                          that.imgLocations.push(gradeX + "," + gradeY);
                          //获取单元格对应的位置
                          let gradeIndex = y * totalCloumn + x;
                          //判断编码对应的颜色是否存在，存在则替换颜色
                          const codeColor = that.defectcodeColor[that.grades[gradeIndex]] ||'#0x000000';
                          //框选的rect框改变背景颜色和边框颜色
                          const isSame = isClick || (typeObj.type === 3);//单击或双击
                          // 是否是当前选中框中的选中的元素
                          const selectList = (currentX + that.drawWidth) > minX && currentX < maxX && currentY < maxY && (currentY + that.drawHeight) > minY
                          const selectSignal = currentX < canvas_end_x && currentY < canvas_end_y && (currentX + that.drawWidth) > canvas_end_x && (currentY + that.drawHeight) > canvas_end_y
                          const isCurrentSelects = isSame ? selectSignal : selectList
                          isClick && isCurrentSelects ? isShowMutilLocation = x + "," + y : ''
                          const selectImgLoc = gradeX + "," + gradeY
                          // X-out状态不允许被修改、NoDie在工序1之后也不允许被修改、任何状态也不允许被修改成X-out
                          const isCanEdit = (+this.currentPass === 1 ? that.grades[gradeIndex] != "9" : that.grades[gradeIndex] != "9" && that.grades[gradeIndex] != "N") && code !== '9'
                          // 选中rect的位置信息
                          if(isCurrentSelects || showLoc){
                              if(typeObj.type === 3 && that.selectedImgLocs.indexOf(selectImgLoc) > -1){
                                  let cancelSelIndex = that.selectedImgLocs.indexOf(selectImgLoc);
                                  that.selectedImgLocs.splice(cancelSelIndex,1)
                              }else if(typeObj.type !== 3 && that.selectedImgLocs.indexOf(selectImgLoc) === -1){
                                  ((showLoc && showLoc === (x+","+y)) || !showLoc) && that.selectedImgLocs.push(selectImgLoc);
                              }
                              lineX = that.isCross && isClick && typeObj.type !== 3 ? gradeX : 0
                              lineY = that.isCross && isClick && typeObj.type !== 3 ? gradeY : 0
                          }
                          const hasSelected =  that.selectedImgLocs.length > 0 && that.selectedImgLocs.indexOf(selectImgLoc) > -1;
                          color && code && isCanEdit && (isSelectAll || hasSelected) && that.recordUpdCode(selectImgLoc, code,color);
                          const isLastSelected = that.lastChangeColors[selectImgLoc]
                          canvasCtx.clearRect(gradeX,gradeY,that.drawWidth - 2,that.drawHeight - 2)  //清除rect图形
                          canvasCtx.fillStyle = hasSelected && color && isCanEdit ? color : (isLastSelected || codeColor);
                          canvasCtx.fillRect(  //绘制填充的矩形
                              gradeX,
                              gradeY,
                              that.drawWidth - 2 ,
                              that.drawHeight - 2
                          );
                          if(hasSelected && !color){  //绘制选中的矩形边框
                              canvasCtx.strokeStyle = that.selectedColor;
                              canvasCtx.lineWidth = that.gap;
                              canvasCtx.strokeRect(
                                  gradeX,
                                  gradeY,
                                  that.drawWidth - 2,
                                  that.drawHeight - 2
                              )
                          }
                      }
                  }
                  // 点击显示坐标
                  isShowMutilLocation && that.$emit("HandleTrace", isShowMutilLocation);
                  isShowMutilLocation && that.$emit("HandleTraceAll", {curObj:that.id,loc:isShowMutilLocation})
                  lineX > 0 && lineY > 0 && that.initCross(canvasCtx,totalCloumn,lineX,lineY)  //单击并且选中  绘制十字线
                  that.isShowGoldEdge && that.drawGoldEdge(canvasCtx)
                  that.isShowStripDetail && that.drawStripDetail(canvasCtx)
                  color && code ? that.selectedImgLocs = [] : '' // 修改颜色后 清除选中的框
              })
          },200)
      },
      //画十字线
      initCross(canvasCtx,totalCloumn,gradeX,gradeY){
          const startX = this.realWidth + (this.isShowLoacation ? this.realWidth/2 : 0); 
          const startY = this.realHeight + (this.isShowLoacation ? this.realHeight/2 : 0); 
          canvasCtx.strokeStyle = "blue";
          canvasCtx.lineWidth = 2;
          const locs = [
              {startX:startX,startY:gradeY+1/2*this.realHeight,endX:gradeX,endY:gradeY+1/2*this.realHeight},
              {startX:gradeX+this.realWidth-this.gap,startY:gradeY+1/2*this.realHeight,endX:startX+(totalCloumn*this.realWidth)-this.gap,endY:gradeY+1/2*this.realHeight},
              {startX:gradeX+1/2*this.realWidth,startY:startY,endX:gradeX+1/2*this.realWidth,endY:gradeY},
              {startX:gradeX+1/2*this.realWidth,startY:gradeY+this.realHeight-this.gap,endX:gradeX+1/2*this.realWidth,endY:this.row*this.realHeight+startY-this.gap},
          ]
          locs.forEach(v=>{
              canvasCtx.beginPath()
              canvasCtx.moveTo(v.startX,v.startY)
              canvasCtx.lineTo(v.endX,v.endY)
              canvasCtx.stroke()
              canvasCtx.closePath()
          })
      },
      //鼠标右键点击取消单元格选中状态
      rightClick() {
          if (!this.interactive){
              return
          };
          this.ConfigRestore();
          this.$emit('RightClick');
      },
      //双击 当前选中的元素进行取消操作
      dblClick(event) {
          if (!this.interactive) return;
          const canvas = this.getDomRect(this.id);
          this.end_x = event.clientX - canvas.left;
          this.end_y = event.clientY - canvas.top;
          this.initCanvas({type:3,loc:{start_x:this.end_x,start_y:this.end_y,end_x:this.end_x,end_y:this.end_y}})
      },
      //鼠标键按下        
      handlemouseDown(event) {
          if (!this.interactive){
              return
          }
          this.isClick = true

          //event.button 0表示鼠标左键； 1表示鼠标中键（滚轮按钮）； 2表示鼠标右键。
          //event.buttons 1表示左键； 2表示右键； 4表示中键。
          if (event.button === 2 && event.buttons === 2) {
              //显示右键菜单
              this.handleContextMenu(event) 
          }else{
              //关闭右键菜单
              this.hideContextMenu()
          }

          const canvas = this.getDomRect(this.id);
          this.canvasContain = document.getElementById(this.id+'-container') // 这里的绑定事件不能是canvas canvas是动态的 一直在渲染 
          this.start_x = event.clientX - canvas.left;
          this.start_y = event.clientY - canvas.top; 

          let that = this;
          this.canvasContain.onmousemove = function (event) { 
              //拖拽
              if(!!that.dragging){
                  that.offset_x += event.movementX;
                  that.offset_y += event.movementY;
                  return
              }

              let end_x = event.clientX - canvas.left;
              let end_y = event.clientY - canvas.top;

              //放大镜
              if(!!that.isZoomedSquare){
                  const squareX = Math.floor(end_x/that.scale)            
                  const squareY = Math.floor(end_y/that.scale)  
                  // 保存需要放大镜的小方格位置信息
                  this.zoomedSquare = { x: squareX, y: squareY }
                  return
              }

              //框选
              if(!!that.isFrameSelection){                    
                  const width = Math.abs(that.start_x/that.scale  - end_x/that.scale )
                  const height = Math.abs(that.start_y/that.scale  - end_y/that.scale )
                  let divElement = document.getElementById("rectangular");                                
                  divElement.style.display = "block";
                  divElement.className = "rectangular";
                  divElement.style.width = width + 'px';
                  divElement.style.height = height + 'px';
                  divElement.style.left = Math.min(that.start_x,end_x)/that.scale  + 'px'
                  divElement.style.top =  Math.min(that.start_y,end_y)/that.scale  + 'px'
                  return
              }
          };
          document.onmouseup = function (event) { 
              if(!that.isClick){ // 是为了防止从canvas区域外按下鼠标移入到区域内 从而触发键盘弹起事件 从而会选中部分区域的问题
                  return
              }      
              that.isClick = false
              that.canvasContain ? that.canvasContain.onmousemove = null : ''; //禁用鼠标移动时间
              let divElement = document.getElementById("rectangular"); //移动样式清空
              divElement.style.display = "none";
              const isCanvasParent = event.target.id === that.id + '-container' || event.target.parentNode.id === that.id + '-container'
              if(!isCanvasParent){
                  return
              }
              if(event.button === 2){// 点击了右键
                  that.handleContextMenu(event)
                  return
              }
              if(that.dragging){          
                  return
              }  

              that.end_x = event.clientX - canvas.left;
              that.end_y = event.clientY - canvas.top;
              
              const isClick = (Math.abs(that.start_x - that.end_x) <= 5 && Math.abs(that.start_y - that.end_y) < 5)
              const loc = isClick ? {start_x:that.end_x,start_y:that.end_y,end_x:that.end_x,end_y:that.end_y} : {start_x:that.start_x,start_y:that.start_y,end_x:that.end_x,end_y:that.end_y}
              if((isClick && !that.isTrace) || (!isClick && !that.isFrameSelection)){ //点击时候  不支持框选 就return
                  return
              } 
              if(isClick && !that.isMultiSelected){
                  that.selectedImgLocs = [];
                  that.lastChangeColors = {};
                  that.imgLocUpdCodes = {};
              }
              that.initCanvas({type:isClick ? 2 : 1,loc});
          };
      },
      //新的鼠标移上去
      mousemove(event){
          if(!this.interactive){
              return
          }

          const canvas = this.getDomRect(this.id);
          const x = event.clientX - canvas.left - 3/2*this.realWidth;
          const y = event.clientY - canvas.top - 3/2*this.realHeight;
          const cloumn = this.column * this.block + this.block - 1
          const rejectDom = document.getElementById("reject-reason")            

          const block_x_arr = []; // 当有多列的时候  要排除移动到block的位置
          for(let i=1;i<this.block;i++){
              block_x_arr.push((this.column + 1)*i - 1)
          }
          if(x < 0 || y < 0 || y > this.row * this.realHeight || x > cloumn * this.realWidth || block_x_arr.includes(currentX)){// 鼠标的位置在canvas之外
              //隐藏拒料原因
              rejectDom.style.display = "none"

              //隐藏缩略图
              if(!!this.isZoomedSquare){  
                  const canvasZoom = this.$refs.largeViewCanvas
                  canvasZoom.style.display = "none"; 
              }
              return
          }

          /**
           * 备注：
           * 以行26，列20，4块基板为例
           * label显示     1-20 21-40 41-60 61-80
           * currentX      0-19 21-40 42-61 63-82
           * currentBlock   0     1     2     3
           * real_x        0-19 20-39 40-59 60-79
           */
          const currentX = Math.floor(x/this.realWidth)            
          const currentY = Math.floor(y/this.realHeight)
          const currentBlock = Math.floor((currentX + 1)/(this.column+1))
          const real_x = currentX - currentBlock
          //放大镜
          if(!!this.isZoomedSquare){  
              const squareX = Math.floor((event.clientX - canvas.left)/this.scale)            
              const squareY = Math.floor((event.clientY - canvas.top)/this.scale)
              // 保存需要放大镜的小方格位置信息
              this.zoomedSquare = { x: squareX, y: squareY }
              return
          }

          //悬浮显示拒料原因
          const rejectObj = this.rejectRemark.find(v=>v.loc === `${real_x},${currentY}`) || {}
          const index = this.locations.indexOf(`${real_x},${currentY}`)
          // 拒料原因的展示，只有'R','N','9'这3种状态才展示
          if(this.imgLocUpdCodes.hasOwnProperty(this.imgLocations[index]) 
              && !['R','N','9'].includes(this.imgLocations[index])){
              return;
          }
          const isShowRejectReason = rejectObj.ITEM_TYPE === "DefectCode" && rejectObj.ITEM_REMARK
          rejectDom.innerHTML = isShowRejectReason ? rejectObj.ITEM_REMARK : ''
          rejectDom.style.display = isShowRejectReason ? 'block' : 'none'
          
          //StripMap左半边的DIE右悬浮，StripMap右半边的DIE左悬浮
          if(real_x >= Math.floor(this.column * this.block/2)){
              rejectDom.style.transform = "translate(-100px)";
          }else{
              rejectDom.style.transform = "translate(0px)";
          }

          rejectDom.style.left = (event.clientX - canvas.left)/this.scale + 5 + 'px'
          rejectDom.style.top = (event.clientY - canvas.top)/this.scale + 5 + 'px'     
          this.$emit("handleMouseOver", `${real_x},${currentY}`)
      },
      mouseleave(){
          if(!!this.isZoomedSquare){  
              const canvasZoom = this.$refs.largeViewCanvas
              canvasZoom.style.display = "none"; 
          }
      },
      //记录更改的编码
      recordUpdCode(loc, code,color) {
          //记录更改的编码
          if (!this.imgLocUpdCodes[loc] || (this.imgLocUpdCodes[loc] && this.imgLocUpdCodes[loc] != code)) {
              this.imgLocUpdCodes[loc] = code
          }
          // 新增 记录上一次修改的颜色
          this.lastChangeColors[loc] = color
      },
      //修改
      async ConfigUpdate(code) {
          const updateObj = { locArr: [], indexArr: [] } 
          //任何状态修改成坏品（NoDie,X-out,R）都需要记录CELL_GRADES数组下标
          if(['N','9','R'].includes(code)){ 
              this.selectedImgLocs.map(img =>{
                  let gradeIndex = this.imgLocations.indexOf(img)  
                  updateObj.indexArr.push(gradeIndex) 
                  updateObj.locArr.push(this.locations[gradeIndex]) 
              })
              //为兼容老版本，保留原先插入STRIP_ALARM_HIST的业务逻辑
              if(code == 'R'){ //OP手动坏品时候插入报警数据
                  //将Reject的基板块位置传给父组件
                  this.$emit("HandleManualAlarmList", updateObj.locArr)
              } 
              //将坏品（NoDie,X-out,R）的CELL_GRADES数组下标传给父组件
              this.$emit("HandleGradeIndexArr", updateObj.indexArr)
          }
          if (this.selectedImgLocs.length == 0) {
              //未选择基板块
              this.$show.openWarning(this.$t("alert_strip_view_multi_02"));
          }
          await this.disabledEditTip(this.selectedImgLocs,code) && this.initCanvas(undefined,this.defectcodeColor[code],code)
      },
      //修改全部
      async ConfigUpdateAll(code) {
          this.imgLocUpdCodes = {};
          this.lastChangeColors = {}
          let updColor = this.defectcodeColor[code];
          await this.disabledEditTip([],code,true) && this.initCanvas(undefined,updColor,code,true)
      },
      //还原 
      ConfigRestore() {
          this.scale = 1;
          this.selectedImgLocs = [];
          this.lastChangeColors = {};
          this.imgLocUpdCodes = {};
          this.offset_x = 0
          this.offset_y = 0
          this.start_x = 0
          this.start_y = 0
          this.end_x = 0
          this.end_y = 0
          this.dragging = false
          this.isZoomedSquare = false
          this.zoomedSquare = null
          this.initCanvas()            
      },
      // 计算宽度
      calcWidth(){
          const totalCloumn = this.column * this.block + this.block - 1;
          const rootDom = document.getElementById(this.id+'-box')
          if(!rootDom){
              return
          }
          const containerWidth = rootDom.offsetWidth
          const containerHeight = rootDom.offsetHeight
          const hasScroll = totalCloumn * this.ww  > containerWidth
          const allWidth = containerWidth - (hasScroll ? 17 : 0)
          const dieWidth = +(allWidth / (totalCloumn + 2 + (this.isShowLoacation ? 1 : 0))).toFixed(3)
          // this.isTile && dieWidth !== this.realWidth && this.showOldData(dieWidth)
          this.drawWidth = this.isTile ? dieWidth : this.ww
          this.drawHeight = this.isTile ? dieWidth : this.hh
          if(this.scale === 1){
              //还原操作时，真实宽高等于绘制宽高
              this.realWidth = this.drawWidth
              this.realHeight = this.drawHeight
          }
          const calcWidth = this.drawWidth * (totalCloumn + 2);
          let appwidth = !this.isTile && this.isShowStripDetail && calcWidth < this.minWidth ? this.minWidth : calcWidth
          let appheight = this.drawHeight * (this.row + 2 );
          //如果要显示坐标则高度和宽度要新增一个单元格
          appwidth = this.isShowLoacation ? appwidth + this.drawWidth : appwidth
          appheight = this.isShowLoacation ? appheight + this.drawHeight : appheight
          this.canvasWidth = appwidth;
          this.canvasHeight = appheight + (this.isShowGoldEdge ? this.realHeight : 0);
          rootDom.style.height = this.canvasWidth > containerWidth  && this.canvasHeight < containerHeight ? this.canvasHeight + 20 + 'px' : '100%'
          rootDom.style.width = (this.canvasHeight > containerHeight &&  this.canvasWidth < containerWidth) && !this.isTile ? 'max-content' : '100%'
          this.locations = []
          this.imgLocations = []
      },
      //绘制基板金色边
      drawGoldEdge(canvasCtx){
          this.goldEdge.x1 = this.realWidth * (this.isShowLoacation ? 1 : 1/2) ;
          this.goldEdge.x2 = this.goldEdge.x1 + this.realWidth * (this.column * this.block + this.block);
          this.goldEdge.y1 = this.canvasHeight- (this.isShowGoldEdge ? 3/2*this.realHeight : this.realHeight/2)
          this.goldEdge.y2 = this.goldEdge.y1;
          canvasCtx.beginPath();
          canvasCtx.moveTo(this.goldEdge.x1, this.goldEdge.y1);
          canvasCtx.lineTo(this.goldEdge.x2, this.goldEdge.y2);
          canvasCtx.closePath();
          canvasCtx.strokeStyle = "#ffd700";
          canvasCtx.lineWidth = 5;
          canvasCtx.stroke();
      },
      //获取基板详情
      drawStripDetail(canvasCtx){
          let detailContent = `STRIPID:${this.stripId} EQP:${this.eqpId} MODEL:${this.modelId} EQPTYPE:${this.eqpType} ROW:${this.row} COLUMN:${this.column} EVENT_USER:${this.eventUser} EVENT_NAME:${this.eventName} EVENT_TIME:${this.eventTime}`;
          this.stripDetMsg = {
              content: detailContent,
              x: this.realWidth * (this.isShowLoacation ? 2 : 1),
              y: this.canvasHeight- (this.isShowGoldEdge ? this.realHeight : this.realHeight/2)
          };
          // 基板详情信息
          canvasCtx.textAlign = 'left';
          canvasCtx.fillStyle="rgb(96, 98, 102)"
          canvasCtx.fillText(this.stripDetMsg.content,this.stripDetMsg.x-this.realWidth/2, this.stripDetMsg.y+this.realHeight/2);
      },
      // 获取dom位置
      getDomRect(id){
          return document.getElementById(id).getBoundingClientRect();
      },
      //保存
      ConfigSave() {
          let modifiedCodes = [];
          let modifiedGradeStr = undefined;
          //循环图像位置重新组合cellgrades字符串并返回父组件
          for (let i = 0; i < this.imgLocations.length; i++) {
              let loc = this.imgLocations[i];
              let updCode = this.imgLocUpdCodes[loc];
              modifiedCodes.push(updCode || this.grades[i])
          }
          modifiedGradeStr = modifiedCodes.join(",");
          this.configSaveVaild(modifiedGradeStr,this.cellGrades,this.isNew).then((res)=>{  
              if(!res.flag){
                  this.$XModal.message({ message: res.msg, status: "warning" })
                  return;
              }
              this.$emit("handleSaveStrip", modifiedGradeStr);
          }) 
      },
      //校验是否满足保存条件（newVal：修改后的值，oldVal：修改前的值，isNew: 是否是新生成的基板）
      configSaveVaild(newVal,oldVal,isNew){
          let validObj = { flag: true, msg: '' }
          return new Promise(resolve=>{
              if (isNew === true) {
                  let p = new Promise((resolve) => {
                      this.$XModal.confirm(this.$t("alert_strip_edit_x_001")).then((type) => {//有且只有新基板可以在不做修改的情况下执行保存操作！
                          if (type === "confirm") {
                              validObj.flag = true
                          }else{
                              validObj.flag = false
                              validObj.msg = '已取消！'
                          }
                          resolve(validObj)
                      })                                                                        
                  })    
                  resolve(p)             
              }else{
                  if(!newVal || newVal == oldVal) {
                      validObj.flag = false
                      validObj.msg = '未做修改！'
                  }else{
                      validObj.flag = true
                  }
                  resolve(validObj)
              }   
          })
      },
      //设置已选择的单元格
      ShowBin(val) {
          this.initCanvas(undefined,'','',false,val)
      },
      //滚动事件
      wheelEvent(event) {
          const step = event.deltaY > 0 ? -0.1 : 0.1;
          //记录缩放前宽高，便于在初始宽高上进行缩放
          let initialWidth = this.realWidth/this.scale;
          let initialHeight = this.realHeight/this.scale;

          if (event.ctrlKey && this.scale + step >= 0.1 && this.scale + step <= 10) {
              event.preventDefault();
              this.scale += step;  
              this.realWidth = initialWidth * this.scale;
              this.realHeight = initialHeight * this.scale;
          }

          //使基板保持居中
          this.handleOptionE()
      },
      // 根据index的位置计算出对应的坐标或是根据宽度计算出每个点对应的坐标
      calcLoc(equation='',realWidth=''){
          let x, y;
          let locs = {}
          for (let i = 0; i < this.row; i++) {
              for (let j = 0; j < (this.column*this.block); j++) {
                  if(realWidth){
                      const blockGap = Math.floor(j / this.column);
                      const currentX = (j + blockGap) * realWidth;
                      const currentY = i * realWidth;
                      const gradeX = currentX + realWidth + (this.isShowLoacation ? realWidth/2 : 0); 
                      const gradeY = currentY + realWidth + (this.isShowLoacation ? realWidth/2 : 0);
                      locs[j + "," + i] = gradeX + "," + gradeY
                  }else if(i * this.column * this.block + j === equation){
                      x = j;
                      y = i;
                      break;
                  }
              }
          }
          return realWidth ? locs : [x, y];
      },
      // X-out不允许 Nodie在DB1不允许修改
      async disabledEditTip(selects=[],code = '',isAll = false){
          const findXoutOrNodie = selects.filter(loc=>{
              const findIndex = this.imgLocations.findIndex(v=>v === loc.replace(" ",""))
              const initCode = this.grades[findIndex]
              return initCode === '9' || this.currentPass !== 1 && initCode === 'N'
          })
          const selectAllFindXoutOrNodie = this.grades.filter(codeItem => codeItem === '9' || this.currentPass !== 1 && codeItem === 'N')
          const hasXoutOrNodie = isAll ? selectAllFindXoutOrNodie.length > 0 : findXoutOrNodie.length > 0
          let result = true
          if(hasXoutOrNodie || code === '9'){
              result = await this.$confirm(`${this.$t("strip_tip_again")}`, this.$t('notice'), {
                  confirmButtonText: this.$t('btn_ok'),
                  cancelButtonText: this.$t('cancel'),
                  type: 'warning'
              }).catch(()=>{})
          }
          return result
      },
      //根据坐标找到实际对应的物理坐标
      getOriginLoc(loc){
         const index = this.imgLocations.findIndex(imgLoc=>loc === imgLoc)
         return this.calcLoc(index).join(",")
      },
      //宽度改变后回显旧数据
      showOldData(realWidth=0){
          const locs = this.calcLoc('',realWidth)
          // 这里把所有的loc提取出来的原因是  数据量比较大  用indexOf includes findIndex找元素时候  非常消耗性能   所以提出来了
          this.selectedImgLocs = this.selectedImgLocs.map(selectLoc=>{return {loc:this.getOriginLoc(selectLoc),oldKey:selectLoc}})
          this.imgLocUpdCodes = Object.entries(this.imgLocUpdCodes).map(([key, value]) => { return {loc:this.getOriginLoc(key),oldkey:value}});
          this.lastChangeColors = Object.entries(this.lastChangeColors).map(([key, value]) => { return {loc:this.getOriginLoc(key),oldkey:value}});
          for(let newKey in locs){
              this.selectedImgLocs = this.selectedImgLocs.map(item=>{
                  return  newKey === item.loc ? {...item,loc:locs[newKey]} : item
              })
              this.imgLocUpdCodes = this.imgLocUpdCodes.map(item=>{
                  return  newKey === item.loc ? {...item,loc:locs[newKey]} : item
              })
              this.lastChangeColors = this.lastChangeColors.map(item=>{
                  return  newKey === item.loc ? {...item,loc:locs[newKey]} : item
              })
          }
          this.selectedImgLocs = this.selectedImgLocs.map(v=>v.loc)
          this.imgLocUpdCodes = this.imgLocUpdCodes.reduce((prev,item)=>{
              prev[item.loc] = item.oldkey
              return prev
          },{})
          this.lastChangeColors = this.lastChangeColors.reduce((prev,item)=>{
              prev[item.loc] = item.oldkey
              return prev
          },{})
      },
      //以x，y为圆心，radius为半径画一个从0度到360度的弧形
      fillCircle(ctx, x, y, radius, fillColor='white', strokeColor='#cccccc') {
          ctx.beginPath(); // 开始创建新的路径
          ctx.arc(x, y, radius, 0, 2 * Math.PI);
          if(!!fillColor){
              ctx.fillStyle = fillColor; // 设置圆的填充色
              ctx.fill(); // 填充圆
          }
          if(!!strokeColor){
              ctx.strokeStyle = strokeColor; //设置边框的颜色
              ctx.lineWidth = 1; // 设置边框的宽度 
              ctx.stroke(); // 绘制边框
          }       
          ctx.closePath(); // 关闭路径的子路径，并将路径的起点和终点连接起来，形成一个封闭的图形
      },
      //缩略图绘制十字线及圆心
      drawZoomCross(ctx, x, y, squareSize, crossWidth, crossHeight, crossColor){ 
          // 绘制十字线
          ctx.beginPath(); 
          ctx.strokeStyle = crossColor; //设置边框的颜色
          ctx.lineWidth = 2; // 设置边框的宽度

          ctx.moveTo(x, 0);
          ctx.lineTo(x, crossHeight);
          ctx.stroke(); 

          ctx.moveTo(0, y);
          ctx.lineTo(crossWidth, y);           
          ctx.stroke();
          ctx.closePath()

          // 在十字线处绘制小白块 
          this.fillCircle(ctx, x, y, squareSize/2, 'white', crossColor)            
      },
      //缩略图外围重新绘制label序号
      drawZoomLabel(ctx,mouseX,mouseY,zoomWidth,zoomHeight,zoomPadding,zoomDieSize){ 
          const rectNumX = (mouseX - 3/2*this.realWidth)/this.realWidth
          const rectNumY = (mouseY - 3/2*this.realHeight)/this.realHeight
          const currentX = Math.floor(rectNumX)            
          const currentY = Math.floor(rectNumY)
          const offestX = (rectNumX - currentX)*zoomDieSize
          const offestY = (rectNumY - currentY)*zoomDieSize
          const currentBlock = Math.floor((currentX + 1)/(this.column+1))
          const real_x = currentX - currentBlock

          const iterations_x = Math.floor(zoomWidth/zoomDieSize);  
          const iterations_y = Math.floor(zoomHeight/zoomDieSize);   
          ctx.textAlign = 'center'; // 水平居中
          ctx.textBaseline = 'middle'; // 垂直居中
          Array(iterations_x).fill().forEach((_, i) => {
              const label_x = real_x + 1 - Math.floor(zoomWidth/zoomDieSize/2) + i 
              // 计算序号的中心点
              //const label_center_x = i*zoomDieSize + zoomPadding + zoomDieSize/2 + offestX;
              const label_center_x = i*zoomDieSize + zoomPadding + zoomDieSize/2;
              const label_center_y = 0 + zoomPadding/2;
              if(label_x>0){
                  //以计算序号的中心点画圆
                  //this.fillCircle(ctx, label_center_x, label_center_y, zoomDieSize/2)
                  Ruler.loadRule(ctx, 
                    zoomPadding, 
                    label_center_y+zoomDieSize/2, 
                    ctx.canvas.width, 
                    label_center_y+zoomDieSize/2, 
                    4, 
                    zoomDieSize, 
                    zoomDieSize, 
                    2, 
                    false)
                  //当前label是否为每块基板的最后一列
                  const i_block = Math.floor((label_x-1)/this.column)
                  const isBlockLastLabel = (i_block + 1)*this.column
                  const fillColor = label_x === isBlockLastLabel?'red':'#cccccc';

                  ctx.beginPath();
                  ctx.fillStyle = fillColor; // 设置绘制文本的颜色 
                  ctx.fillText(label_x, label_center_x, label_center_y);
                  ctx.closePath();
              } 
          });
          Array(iterations_y).fill().forEach((_, i) => {
              const label_y = currentY + 1 - Math.floor(zoomHeight/zoomDieSize/2) + i
              // 计算序号的中心点
              const label_center_x = 0 + zoomPadding/2;
              //const label_center_y = i*zoomDieSize + zoomPadding + zoomDieSize/2 + offestY;
              const label_center_y = i*zoomDieSize + zoomPadding + zoomDieSize/2;
              if(label_y>0){
                  //以计算序号的中心点画圆
                  //this.fillCircle(ctx, label_center_x, label_center_y, zoomDieSize/2)
                  Ruler.loadRule(ctx, 
                    zoomPadding, 
                    zoomPadding, 
                    zoomPadding, 
                    ctx.canvas.height, 
                    4, 
                    zoomDieSize, 
                    zoomDieSize, 
                    2, 
                    false)

                  ctx.beginPath();
                  ctx.fillStyle = '#cccccc'; // 设置绘制文本的颜色 
                  ctx.fillText(label_y, label_center_x, label_center_y);
                  ctx.closePath();
              }                    
          });  
      },
      //设置缩略图的位置
      translateZoom(canvasDom,canvasZoom,mouseX,mouseY,offsetSize){            
          const _canvasZoomSplitSeq = mouseX < canvasDom.width/2 ? 
                 (mouseY < canvasDom.height/3*2 ? 1 : 3) : (mouseY < canvasDom.height/3*2 ? 2 : 4) 
              
          switch(_canvasZoomSplitSeq){
              case 1:
                  canvasZoom.style.left = `${(mouseX + offsetSize)/this.scale}px`;
                  canvasZoom.style.top = `${(mouseY + offsetSize)/this.scale}px`;
                  break;
              case 2:
                  canvasZoom.style.left = `${(mouseX - canvasZoom.width - offsetSize)/this.scale}px`;
                  canvasZoom.style.top = `${(mouseY + offsetSize)/this.scale}px`;
                  break;
              case 3:
                  canvasZoom.style.left = `${(mouseX + offsetSize)/this.scale}px`;
                  if(canvasZoom.height > canvasDom.height){
                      canvasZoom.style.top = `${(mouseY + offsetSize)/this.scale}px`;
                  }else{
                      canvasZoom.style.top = `${(mouseY - canvasZoom.height - offsetSize)/this.scale}px`;
                  }                        
                  break;
              case 4:
                  canvasZoom.style.left = `${(mouseX - canvasZoom.width - offsetSize)/this.scale}px`;
                  if(canvasZoom.height > canvasDom.height){
                      canvasZoom.style.top = `${(mouseY + offsetSize)/this.scale}px`;
                  }else{
                      canvasZoom.style.top = `${(mouseY - canvasZoom.height - offsetSize)/this.scale}px`;
                  }
                  break;
              default:
                  break;
          }
      },
      //右键菜单
      handleContextMenu(event) {
          //相对于 onmousedown 事件的事件次序（限于鼠标左/中键）：1.onmousedown 2.onmouseup 3.onclick
          //相对于 onmousedown 事件的事件次序（限于鼠标右键）1.onmousedown 2.onmouseup 3.oncontextmenu 
          event.preventDefault();//阻止浏览器的默认行为
          
          const canvas = document.getElementById(this.id);
          const canvasRect = canvas.getBoundingClientRect();

          const canvasLeft = canvasRect.left + window.scrollX;
          const canvasTop = canvasRect.top + window.scrollY;
          const canvasScaleX = canvas.width / canvasRect.width;
          const canvasScaleY = canvas.height / canvasRect.height;  

          const mouseX = (event.clientX - canvasLeft) * canvasScaleX;
          const mouseY = (event.clientY - canvasTop) * canvasScaleY;

          this.contextMenuX = mouseX + 5*canvasScaleX;
          this.contextMenuY = mouseY + 5*canvasScaleY;
          this.isContextMenuVisible = true;
      },
      handleOptionA() { 
          //右键还原
          this.rightClick()
          //隐藏右键菜单
          this.hideContextMenu();
      },
      handleOptionB() {
          //右键可拖拽
          this.dragging = true;            
          //隐藏右键菜单
          this.hideContextMenu();
      },
      handleOptionC() {
          //右键可框选
          this.dragging = false;            
          //隐藏右键菜单
          this.hideContextMenu();
      },
      handleOptionD(){
          //右键切换放大镜
          this.isZoomedSquare = !this.isZoomedSquare

          //隐藏右键菜单
          this.hideContextMenu();
      },
      handleOptionE(){
          //右键基板居中
          this.offset_x = 0
          this.offset_y = 0
          //隐藏右键菜单
          this.hideContextMenu();
      },
      hideContextMenu() {
          this.isContextMenuVisible = false;
      }
  },
  watch: {
      stripmapdata: {
          handler(newValue) {
              if (!newValue.cellGrades || newValue.row === 0 || newValue.column === 0){  // 避免重新渲染时候 不需要重新加载canvas时候  要清掉原来的canvas
                  this.$refs.viewCanvas ? this.canvasWidth = 0 : ''; 
                  return
              }
              for(let key in newValue){
                  this[key] = newValue[key] ||  ''
                  if(key === 'colormapping'){
                      for (let childKey in newValue[key]) {
                          this.defectcodeColor[childKey] = "#" + newValue.colormapping[childKey]
                      }
                  } 
              }
              this.rejectRemark = (newValue.rejectRemark || []).map(m=>{ return {...m,loc:this.calcLoc(m.ITEM_INDEX).join(",")}});
              this.ConfigRestore(); 
          },
          deep: true,
          immediate: true,
      },
      isTile:function(){
          this.ConfigRestore()
      },
      dragging: {
          handler(newValue) {
              const canvas = document.getElementById(this.id);
              if(newValue){
                  //鼠标位置变为小手            
                  const mouseX = this.contextMenuX - 5;
                  const mouseY = this.contextMenuY - 5 ;
                  if (mouseX >= 0 && mouseX <= this.canvasWidth && mouseY >= 0 && mouseY <= this.canvasHeight) {
                      canvas.style.cursor = "pointer";
                  } else {
                      canvas.style.cursor = "default";
                  }
              }else{
                  //鼠标位置变为箭头                                 
                  canvas.style.cursor = "default";
              }
          }
      },
      zoomedSquare(newValue, oldValue) {
          const canvasDom = this.$refs.viewCanvas
          const ctxDom = canvasDom.getContext('2d')
          const canvasZoom = this.$refs.largeViewCanvas
          const ctxZoom = canvasZoom.getContext('2d')
          if(!canvasDom || !canvasZoom){
              return
          }  

          //设置放大镜中DIE的大小
          const zoomDieSize = 20
          //设置放大镜的半径
          const radius = 150

          // 设置放大镜画布大小（left和top增加一个DIE的宽度，用以显示label）
          const zoomWidth = radius * 2;
          const zoomHeight = radius * 2;
          canvasZoom.width = zoomWidth + zoomDieSize*3/2
          canvasZoom.height = zoomHeight + zoomDieSize*3/2
          
          // 计算放大区域的位置和大小
          const zoomSizeW = this.realWidth/this.scale/zoomDieSize; // 放大的倍数
          const zoomSizeH = this.realHeight/this.scale/zoomDieSize; // 放大的倍数
          const largeWidth = zoomWidth*zoomSizeW
          const largeHeight = zoomHeight*zoomSizeH

          // 绘制放大镜效果
          if (newValue) {
              let zoomX = newValue.x*this.scale
              let zoomY = newValue.y*this.scale

              // 显示画布
              canvasZoom.style.display = "block";
              // 清空放大镜画布
              ctxZoom.clearRect(0, 0, canvasZoom.width, canvasZoom.height);
              // 加深线条和颜色  
              ctxZoom.globalAlpha = 1;
              ctxZoom.globalCompositeOperation = 'multiply';
              // 全部填充为灰色
              ctxZoom.fillStyle = '#f3f3f3';
              ctxZoom.fillRect(0, 0, canvasZoom.width, canvasZoom.height);  

              // 计算label并显示
              this.drawZoomLabel(ctxZoom,zoomX,zoomY,zoomWidth,zoomHeight,3/2*zoomDieSize,zoomDieSize)
              
              // 绘制圆形并应用为裁剪区域
              this.fillCircle(ctxZoom, radius+3/2*zoomDieSize, radius+3/2*zoomDieSize, radius)
              ctxZoom.clip(); 

              // 绘制十字线
              this.drawZoomCross(ctxZoom, radius+3/2*zoomDieSize, radius+3/2*zoomDieSize,
                  zoomDieSize, radius*2+3/2*zoomDieSize, radius*2+3/2*zoomDieSize, '#0000ff')

              // 1.以 canvasDom 画布上的 (zoomX, zoomY) 为中心点，截取大小为 zoomWidth x zoomHeight 的图像块
              // 2.将该图像块放大 zoomSize 倍后绘制到 ctxZoom 画布上。
              ctxZoom.drawImage(canvasDom, zoomX/this.scale-largeWidth/2, zoomY/this.scale-largeHeight/2, 
                  largeWidth, largeHeight, 3/2*zoomDieSize, 3/2*zoomDieSize, zoomWidth, zoomHeight);   

              // 设置缩略图的位置
              this.translateZoom(canvasDom,canvasZoom,zoomX,zoomY,zoomDieSize)
          }
      }
  }
}
</script>

<style scoped lang="scss">
.strip-box{
  overflow: auto;
  width: 100%;
  height: 100%;
}
.strip-container{
  width: fit-content;
  .rectangular {
      background-color: rgba(235, 239, 243, 0.45);
      position: absolute;
      border: 1px solid rgba(24, 135, 243, 1);
      z-index: 20;
  }
  .reject-reason{
      position: absolute;
      top: 0;
      left: 0;
      min-width: 100px;
      padding: 10px;
      border-radius: 10px;
      background-color: #fff;
      box-shadow: 5px 5px 10px rgba(0, 0, 0, 0.5);
      z-index: 1;
      display: none;
  }
}
/* 设置垂直滚动条的样式 */
::-webkit-scrollbar {
width: 10px; /* 设置滚动条的宽度 */
height: 10px; /* 设置滚动条的高度 */
}
/* 设置滚动条轨道的样式 */
::-webkit-scrollbar-track {
background-color: #f0f0f0; /* 设置滚动条轨道的背景色 */
}
/* 设置滚动条滑块的样式 */
::-webkit-scrollbar-thumb {
background-color: #c1c1c1; /* 设置滑块的背景色 */
}
.context-menu {
  position: absolute;
  width: max-content;
  text-align: center;
  font-size: .8em;
  background-color: #fff;
  border-radius: 3px;
  box-shadow: 2px 2px 5px rgba(0, 0, 0, 0.3);
  transform-origin: top left; 
  z-index: 9999;
}

.context-menu-item {
  cursor: pointer;
  padding: 5px;
  border-bottom: 1px solid lightgray;
  &:last-child{
      border-bottom: 0;
  }
  &:hover{
      color: white;
      border-color: #409eff;
      background-color: #409eff;
  }
}

.large-canvas{
  position: absolute;
  top: 0;
  left: 0;
  border-radius: 3px;
  pointer-events: none;
}
</style>