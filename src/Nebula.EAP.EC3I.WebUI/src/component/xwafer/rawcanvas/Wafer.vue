<template>
  <div
    :id="id"
    @wheel="wheelEvent"
    style="width: 100%; height: 100%; overflow: auto"
  >
    <div
      :style="{
        backgroundColor: '#cccccc',
        transformOrigin: 'top left',
        transform: `scale(${scale})`,
        width: `${
          [90, 270].includes(ROTATE) ? CVS_PARENT_HEIGHT : CVS_PARENT_WIDTH
        }px`,
        height: `${
          [90, 270].includes(ROTATE) ? CVS_PARENT_WIDTH : CVS_PARENT_HEIGHT
        }px`,
      }"
    >
      <!--wafer-->
      <div
        :style="{
          position: 'absolute',
          top: 0,
          left: 0,
          transformOrigin: '50% 50%',
          transform: `rotate(${ROTATE}deg) translate(${translate}px,${translate}px)`,
          width: `${CVS_PARENT_WIDTH}px`,
          height: `${CVS_PARENT_HEIGHT}px`
        }"
      >
        <!--Wafer Die层-->
        <canvas
          ref="wafer"
          :width="CVS_WIDTH"
          :height="CVS_HEIGHT"
          id="wafer"
          :style="{
            position: 'absolute',
            top: `${isShowRuler ? ruler_range * DIE_HEIGHT : 0}px`,
            left: `${isShowRuler ? ruler_range * DIE_WIDTH : 0}px`,
            width: `${CVS_WIDTH}px`,
            height: `${CVS_HEIGHT}px`,
          }"
        >
        </canvas>

        <!--交互层-->
        <canvas
          ref="interactive"
          :width="CVS_WIDTH"
          :height="CVS_HEIGHT"
          id="interactive"
          :style="{
            position: 'absolute',
            top: `${isShowRuler ? ruler_range * DIE_HEIGHT : 0}px`,
            left: `${isShowRuler ? ruler_range * DIE_WIDTH : 0}px`,
            width: `${CVS_WIDTH}px`,
            height: `${CVS_HEIGHT}px`
          }"
          @click.left="handleDieClick"
          @click.right="clearSelectDies"
          @dblclick="dbDieClick"
          @mousedown="handlemouseDown"
        >
        </canvas> 

        <!--显示Wafer的缺口方向-->
        <canvas
          ref="notchTriangle"
          :style="{
            position: 'absolute',
            top: `${isShowRuler ? ruler_range * DIE_HEIGHT : 0}px`,
            left: `${isShowRuler ? ruler_range * DIE_WIDTH : 0}px`,
            width: `${DIE_WIDTH}px`,
            height: `${DIE_HEIGHT}px`,
            pointerEvents: 'none'
          }"
        >
        </canvas>

        <!--tool tips 小贴士-->
        <div
          v-if="isCross"
          class="toolTip"
          :style="{
            position: 'absolute',
            transformOrigin: 'top left',
            transform: `rotate(${-ROTATE}deg)`,
            top: `${
              (isShowRuler ? ruler_range * DIE_HEIGHT : 0) +
              (TIP_Y + ([90, 180].includes(this.ROTATE) ? -3 : +3))
            }px`,
            left: `${
              (isShowRuler ? ruler_range * DIE_WIDTH : 0) +
              (TIP_X + ([0, 90].includes(this.ROTATE) ? +3 : -3))
            }px`,
            width: 'auto',
            height: '20px',
            lineHeight: '20px',
            backgroundColor: 'white',
            display: TIP_VISIABLE ? 'block' : 'none',
            opacity: '0.8',
          }"
        >
          {{ TIP_TEXT }}
        </div>
        
      </div>

      <!-- 框选 -->
      <div id="rectangular" class="rectangular">
      </div>

      <!-- 标尺 -->
      <canvas
        ref="ruler"
        :width="[90, 270].includes(ROTATE) ? CVS_PARENT_HEIGHT : CVS_PARENT_WIDTH"
        :height="[90, 270].includes(ROTATE) ? CVS_PARENT_WIDTH : CVS_PARENT_HEIGHT"
        :style="{
            position: 'absolute',
            left: 0,
            top: 0,
            pointerEvents: 'none'
        }"
      >
      </canvas>

      <!-- 小地图 -->
      <canvas           
          ref="scaleAllMap"
          :width="SCALE_MAP_WIDTH"
          :height="SCALE_MAP_HEIGHT"
          :style="{
              position: 'absolute',
              left: 0,
              top: 0,              
              pointerEvents: 'none',
              backgroundColor: 'rgb(204, 204, 204)',
              transformOrigin: 'top left',
              transform: `scale(${1/scale})`,
              display: `${(isShowScaleMap && scale > 1)?'block' :'none'}`,
              // display: `${isShowScaleMap?'block' :'none'}`,
          }"
        >
      </canvas>
    </div>
  </div>
</template>

<script>
import { row, column, data } from "../data/wdata";
import Die from "./widgets/Die";
import Ruler from "./widgets/Ruler";
import CrossPoint from "./widgets/CrossPoint";
import Multipoint from "./widgets/Multipoint";
import Util from "./widgets/Util"; 
import CanvasUtil from "./widgets/CanvasUtil"; 

const DIE_BORDER_WIDTH = 1; //单元格边框宽度
const DIE_GOOD_COLOR = "#00cc00";
const DIE_BAD_COLOR = "#ff0000";
const DIE_MARK_COLOR = "#ffff00";
const DIE_EXTRA_COLOR = "#0ed2ec";

export default {
  props: {
    //interactive: Boolean,
    id: {
      type: String,
      default: "waferMap",
    },
    isTrace: Boolean, //是否显示Die白块
    isCross: Boolean, //是否显示十字架
    isEdit: Boolean, //是否启用编辑功能
    isMultiple: Boolean, //是否启用多选
    wafermapdata: {
      waferid: String,
      row: Number,
      column: Number,
      fnloc: Number,
      sourceText: String,
      goodBin: Array,
      markBin: Array,
      nullBin: {
        type: Array,
        default: () => ["."],
      },
      borderWidth: {
        type: Number,
        default: () => DIE_BORDER_WIDTH,
      },
      goodColor: {
        type: String,
        default: () => DIE_GOOD_COLOR,
      },
      badColor: {
        type: String,
        default: () => DIE_BAD_COLOR,
      },
      markColor: {
        type: String,
        default: () => DIE_MARK_COLOR,
      },
      extraBinArr: {
        type: Array,
        default: () => [
          {
            extraBin: {
              type: Array,
              default: () => [],
            },
            extraColor: {
              type: String,
              default: () => DIE_EXTRA_COLOR,
            },
          },
        ],
      },
    },
    isNotch: {
      type: Boolean,
      default: () => true,
    }, //是否显示wafer缺口
    waferAngle: {
      type: Number,
      default: 0,
    }, // wafer旋转角度
    isShowRuler: {
      type: Boolean,
      default: true,
    }, // 是否载入标尺
    rulerIsRotate: {
      type: Boolean,
      default: false,
    },// 标尺是否跟着wafer图旋转
    orignalPointIsRotate: {
      type: Boolean,
      default: false,
    },// 起始点(0,0)是否跟着wafer图旋转    
    orignalAngel: {
      type: Number,
      default: 4,
    }, // die作业的起始角度  1左上角  2 左下脚  3 右上角 4 右下角  0 圆的圆心    
    scaleMapProps: {
      type: Object,
      default: () => ({
        scaleMapWidth: Number,// 小地图宽(父组件不传值时根据wafer大小动态赋值)
        scaleMapHeight: Number,// 小地图高(父组件不传值时根据wafer大小动态赋值)
        isShowScaleMap: {
          type: Boolean,
          default: () => true,
        }, // 是否载入小地图
        isSelectionScaleMap: {
          type: Boolean,
          default: () => true,
        }, // 小地图是否支持显示框选区域                
      }),   
    },
    isFrameSelection: Boolean, //是否框选
    isMove: Boolean, // 当前闪烁的die是否需要展示在可视化区域内
    selectDies: {
      // 多选时候，选中的die
      type: Array,
      default: () => [],
    },
  },

  data() {
    return {
      //缩放比例
      scale: 1,

      //wafer的二维表
      row: 0,
      column: 0,
      fnloc: 0, //wafer缺口默认值
      tableData: [],

      //canvas宽高
      CVS_WIDTH: 0,
      CVS_HEIGHT: 0,

      // CVS父级盒子宽度高度
      CVS_PARENT_WIDTH: 0,
      CVS_PARENT_HEIGHT: 0,

      //wafer的实际宽高
      WAFER_WIDTH: 0,
      WAFER_HEIGHT: 0, 

      //小地图宽高
      SCALE_MAP_WIDTH: 0,
      SCALE_MAP_HEIGHT: 0,
      //是否载入小地图
      isShowScaleMap: false,
      //小地图是否支持显示框选区域
      isSelectionScaleMap: false,

      //单元格宽高和边框
      DIE_WIDTH: 10,
      DIE_HEIGHT: 10,
      DIE_BORDER_WIDTH: DIE_BORDER_WIDTH,
      DIE_GOOD_COLOR: DIE_GOOD_COLOR,
      DIE_BAD_COLOR: DIE_BAD_COLOR,
      DIE_MARK_COLOR: DIE_MARK_COLOR, 

      // 照搬之前的逻辑
      sourceText: "",
      goodBin: new Set(),
      markBin: new Set(),
      nullBin: ["."],

      //旋转角度
      ROTATE: 0,

      //提示框
      TIP_X: 0, //提示框的横坐标
      TIP_Y: 0, //提示框的纵坐标
      TIP_TEXT: "", //提示的文本内容
      TIP_VISIABLE: false, //默认提示框的显示状态

      multipleDiesPos: [], //多选的点十字中心集合,
      translate: 0, // 偏移量
      ruler_range: 6, // ruler标尺超出占的格数 4个是标尺格数 2格式空白格子,
      picks: [], // 当前die闪烁后，捡起来的die的集合
      isFrameMoving: false, //判断是不是框选中 用来标记mouseup事件和点击事件
      selectDieList: [],
      rulerQuadrant: null,// xy轴正方向所在象限（标尺固定位置：1左下角 2右下角 3右上角 4左上角）
    };
  },  
  methods: {
    //判断DIE是否为wafer缺口所在位置
    isNotchOption(ctx, rw, co) {
      const realNotchPoint = { isNotch: false, notchX: null, notchY: null };
      const notchPointX = ctx.canvas.width / 2 / this.DIE_WIDTH;
      const notchPointY = ctx.canvas.height / 2 / this.DIE_HEIGHT;
      switch (this.fnloc) {
        case 0:
          realNotchPoint.isNotch =
            co === parseInt(notchPointX) && rw === this.row - 1;
          realNotchPoint.notchX = notchPointX * this.DIE_WIDTH;
          realNotchPoint.notchY = (this.row - 1) * this.DIE_HEIGHT;
          break;
        case 90:
          realNotchPoint.isNotch = co === 0 && rw === parseInt(notchPointY);
          realNotchPoint.notchX = 0;
          realNotchPoint.notchY = notchPointY * this.DIE_HEIGHT;
          break;
        case 180:
          realNotchPoint.isNotch = co === parseInt(notchPointX) && rw === 0;
          realNotchPoint.notchX = notchPointX * this.DIE_WIDTH;
          realNotchPoint.notchY = 0;
          break;
        case 270:
          realNotchPoint.isNotch =
            co === this.column - 1 && rw === parseInt(notchPointY);
          realNotchPoint.notchX = (this.column - 1) * this.DIE_WIDTH;
          realNotchPoint.notchY = notchPointY * this.DIE_HEIGHT;
          break;
      }
      return realNotchPoint;
    },
    //绘制wafer的缺口
    drawNotchTriangle(ctx, x, y, width, height) {
      //获取Wafer缺口画布
      const startNotchPoint = { notchX: 0, notchY: 0 };
      const cvsNotchTriangle = this.$refs.notchTriangle;
      const ctxNotchTriangle = cvsNotchTriangle.getContext("2d");

      cvsNotchTriangle.width = width;
      cvsNotchTriangle.height = height;
      ctxNotchTriangle.beginPath();

      //绘制三角形
      switch (this.fnloc) {
        case 0:
          ctxNotchTriangle.moveTo(
            startNotchPoint.notchX + width / 2,
            startNotchPoint.notchY
          ); // 起点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX,
            startNotchPoint.notchY + height
          ); // 第一个点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX + width,
            startNotchPoint.notchY + height
          ); // 第二个点坐标
          break;
        case 90:
          ctxNotchTriangle.moveTo(
            startNotchPoint.notchX + width,
            startNotchPoint.notchY + height / 2
          ); // 起点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX,
            startNotchPoint.notchY
          ); // 第一个点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX,
            startNotchPoint.notchY + height
          ); // 第二个点坐标
          break;
        case 180:
          ctxNotchTriangle.moveTo(
            startNotchPoint.notchX + width / 2,
            startNotchPoint.notchY + height
          ); // 起点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX + width,
            startNotchPoint.notchY
          ); // 第一个点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX,
            startNotchPoint.notchY
          ); // 第二个点坐标
          break;
        case 270:
          ctxNotchTriangle.moveTo(
            startNotchPoint.notchX,
            startNotchPoint.notchY + height / 2
          ); // 起点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX + width,
            startNotchPoint.notchY
          ); // 第一个点坐标
          ctxNotchTriangle.lineTo(
            startNotchPoint.notchX + width,
            startNotchPoint.notchY + height
          ); // 第二个点坐标
          break;
      }

      ctxNotchTriangle.closePath(); // 连接起点和最后一个点

      ctxNotchTriangle.fillStyle = "red";
      ctxNotchTriangle.fill(); // 填充颜色

      ctxNotchTriangle.strokeStyle = "black";
      ctxNotchTriangle.lineWidth = 1;
      ctxNotchTriangle.stroke(); // 绘制边框

      // 将图像绘制到新的HTMLImageElement对象中
      const image = new Image();
      image.src = ctxNotchTriangle.canvas.toDataURL(); // 使用toDataURL获取图像源

      // 将绘制的图像源绘制到原始画布上
      switch (this.fnloc) {
        case 0:
          ctx.drawImage(cvsNotchTriangle, x - width / 2, y);
          break;
        case 90:
          ctx.drawImage(cvsNotchTriangle, x, y);
          break;
        case 180:
          ctx.drawImage(cvsNotchTriangle, x - width / 2, y);
          break;
        case 270:
          ctx.drawImage(cvsNotchTriangle, x, y);
          break;
      }

      // 清除矩形
      ctxNotchTriangle.clearRect(0, 0, width, height);
    },
    //重置
    resetWafer() {
      //缩放比例
      this.scale = 1;

      //wafer的二维表
      this.row = 0;
      this.column = 0;
      this.fnloc = 0;
      this.tableData = [];

      //canvas宽高
      this.CVS_WIDTH = 0;
      this.CVS_HEIGHT = 0;

      //wafer的实际宽高
      this.WAFER_WIDTH = 0;
      this.WAFER_HEIGHT = 0;

      this.DIE_BORDER_WIDTH = DIE_BORDER_WIDTH;

      // 照搬之前的逻辑
      this.sourceText = "";
      this.goodBin = new Set();
      this.markBin = new Set();
      this.nullBin = new Set();

      //角度
      this.ROTATE = 0;

      //清空十字选择线及文本
      this.resetCrossPoint()
    },

    //加载wafer
    loadWafer() {
      // 初始化旋转方向
      // this.ROTATE = 0;
      // this.translate = 0;
      //准备画布的初始大小
      const w = this.DIE_WIDTH * this.column;
      const h = this.DIE_HEIGHT * this.row;
      // const SIZE = w > h ? w : h;
      // this.CVS_WIDTH = SIZE;
      // this.CVS_HEIGHT = SIZE;
      // 宽高按实际的来算
      this.CVS_WIDTH = w;
      this.CVS_HEIGHT = h;

      this.CVS_PARENT_WIDTH =
        this.isShowRuler && this.CVS_WIDTH
          ? this.CVS_WIDTH + this.DIE_WIDTH * 2 * this.ruler_range
          : this.CVS_WIDTH;
      this.CVS_PARENT_HEIGHT =
        this.isShowRuler && this.CVS_HEIGHT
          ? this.CVS_HEIGHT + this.DIE_HEIGHT * 2 * this.ruler_range
          : this.CVS_HEIGHT;

      //设置wafer的宽高
      this.WAFER_WIDTH = w;
      this.WAFER_HEIGHT = h; 

      //设置小地图：当父组件Object选传部分参数时，其实是覆盖掉组件本身的Object 
      const DEFAULT_SCALE_MAP_SIZE = (this.column > 80 || this.row >80)? 400 : 200;
      const PROP_SCALE_MAP_WIDTH = parseFloat(String(this.scaleMapProps.scaleMapWidth)); 
      const PROP_SCALE_MAP_HEIGHT = parseFloat(String(this.scaleMapProps.scaleMapHeight));
      this.SCALE_MAP_WIDTH = !isNaN(PROP_SCALE_MAP_WIDTH)?PROP_SCALE_MAP_WIDTH:DEFAULT_SCALE_MAP_SIZE; 
      this.SCALE_MAP_HEIGHT = !isNaN(PROP_SCALE_MAP_HEIGHT)?PROP_SCALE_MAP_HEIGHT:DEFAULT_SCALE_MAP_SIZE; 
      this.isShowScaleMap = !!this.scaleMapProps.isShowScaleMap?true:false;
      this.isSelectionScaleMap = !!this.scaleMapProps.isSelectionScaleMap?true:false;

      //获取wafer层的画布
      const cvs = this.$refs.wafer;
      const ctx = cvs.getContext("2d");
      //获取wafer交互层的画布
      const cvsi = this.$refs.interactive;
      const ctxi = cvsi.getContext("2d");
      ctxi.clearRect(0, 0, this.CVS_PARENT_WIDTH, this.CVS_PARENT_WIDTH);
      window.setTimeout(() => {
        //清除画布
        ctx.clearRect(0, 0, this.CVS_PARENT_WIDTH, this.CVS_PARENT_WIDTH);
        this.loadRules();
        // //准备waferData
        //行
        for (let rw = 0; rw < this.row; rw++) {
          //列
          for (let co = 0; co < this.column; co++) {
            //在sourceText中的序号
            const waferIndex = rw * this.column + co;
            //单元格坐标
            const x = co * this.DIE_WIDTH;
            const y = rw * this.DIE_HEIGHT;

            //渲染每个die
            Die.renderDie(
              ctx,
              x,
              y,
              this.DIE_WIDTH,
              this.DIE_HEIGHT,
              this.DIE_BORDER_WIDTH,
              this.getCellStatus(this.sourceText[waferIndex])
            );

            //绘制wafer缺口
            if (!!this.isNotch) {
              const realNotchPoint = this.isNotchOption(ctx, rw, co);
              realNotchPoint.isNotch &&
                this.drawNotchTriangle(
                  ctx,
                  realNotchPoint.notchX,
                  realNotchPoint.notchY,
                  this.DIE_WIDTH,
                  this.DIE_HEIGHT
                );
            }
          }
        }
      }, 0);
    },

    //得到单元格的状态
    getCellStatus(rawText) {
      const extraBinArr = this.$utils
        .toArray(this.wafermapdata.extraBinArr)
        .filter((v) => v["extraBin"].includes(rawText));
      if (this.nullBin.has(rawText)) {
        return "#ffffff";
      } else if (this.goodBin.has(rawText)) {
        return this.DIE_GOOD_COLOR;
      } else if (this.markBin.has(rawText)) {
        return this.DIE_MARK_COLOR;
      } else if (extraBinArr.length > 0) {
        //空、好、坏之外的其他类型处理
        let lastItem = [...extraBinArr].pop();
        return lastItem["extraColor"] ?? this.DIE_EXTRA_COLOR;
      } else {
        return this.DIE_BAD_COLOR;
      }
    },

    //判断是否点击越界
    isOutOfWaferArea(pointPos) {
      return pointPos.x >= this.WAFER_WIDTH || pointPos.y >= this.WAFER_HEIGHT;
    },

    //单击某个单元格时
    handleDieClick(evt) {
      //阻止默认事件
      evt.preventDefault();
      //阻止交互
      if ((!this.isTrace && !this.isCross) || this.isFrameMoving) {
        this.isFrameMoving = false; //标记重置
        return;
      } 

      //获取在canvas上点击的坐标
      const clickPointPos = Util.getCursorPosition(this.$refs.interactive, evt)

      //点击越界直接不显示
      if (this.isOutOfWaferArea(clickPointPos)) {
        this.resetCrossPoint();
        return;
      }

      //点击的坐标转换为die的坐标
      const dieOriginPos = Die.getDieOriginPos(
        clickPointPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );
      console.log(`原始行:${dieOriginPos.dieX},列:${dieOriginPos.dieY}`)

      //die的标尺坐标系
      const relativeOriginDie = {
        dieX: +this.transformLoc(
          `${dieOriginPos.dieX},${dieOriginPos.dieY}`
        ).split(",")[0],
        dieY: +this.transformLoc(
          `${dieOriginPos.dieX},${dieOriginPos.dieY}`
        ).split(",")[1],
      };
      console.log(
        `标尺坐标系转换后的结果x:${relativeOriginDie.dieX},y:${relativeOriginDie.dieY}`
      );

      //die的笛卡尔坐标系
      const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
        dieOriginPos,
        this.row,
        this.column
      );
      console.log(
        `笛卡尔坐标系转换后的结果x:${dieOriginCasPos.dieX},y:${dieOriginCasPos.dieY}`
      );

      //获取die的中心点坐标
      const dieCenterPointPos = Die.getDieCenterPointPos(
        dieOriginPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );
      if (this.isMultiple) {
        const isNullBin = this.nullBin.has(
          this.sourceText[
            dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1
          ]
        );
        if (this.isEdit && isNullBin) {
          this.$show.openWarning(this.$t("frame_null_bin"));
          return;
        }
        this.multipleDiesPos.push(dieCenterPointPos);
        for (let m = 0; m < this.multipleDiesPos.length; m++) {
          //在对应坐标显示白块
          Multipoint.setMultipoint(
            this.$refs.interactive.getContext("2d"),
            dieCenterPointPos,
            this.DIE_WIDTH,
            this.DIE_HEIGHT
          );
        }
      } else {
        //在对应坐标显示十字线
        CrossPoint.setCrossPoint(
          this.$refs.interactive,
          this.CVS_WIDTH,
          this.CVS_HEIGHT,
          dieCenterPointPos,
          this.DIE_WIDTH,
          this.DIE_HEIGHT,
          this.isTrace,
          this.isCross
        );
      }

      //绘制小地图
      this.loadLargeMap(dieCenterPointPos);

      //原坐标位置
      const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
        dieOriginCasPos,
        this.row,
        this.column
      );
      console.log(
        `逆算回原坐标后的结果x:${revertDieOriginPos.dieX},y:${revertDieOriginPos.dieY}`
      );

      //配合角度算显示出的坐标
      const dieFixedAxisCasPos =
        Die.translateDieOriginCasPos2DieFixedAxisCasPos(
          dieOriginCasPos,
          this.ROTATE
        );
      console.log(
        `轴固定根据角度旋转笛卡尔坐标系转换后的结果x:${dieFixedAxisCasPos.dieX},y:${dieFixedAxisCasPos.dieY}`
      );

      //反向还原回的笛卡尔坐标系角度
      const revertDieOriginCasPos =
        Die.revertDieFixedAxisCasPos2DieOriginCasPos(
          dieFixedAxisCasPos,
          this.ROTATE
        );
      console.log(
        `反向还原回的笛卡尔坐标系角度的结果x:${revertDieOriginCasPos.dieX},y:${revertDieOriginCasPos.dieY}`
      );

      //显示TIPS
      this.TIP_VISIABLE = this.isTrace;
      this.TIP_TEXT = `X:${ this.isShowRuler ? relativeOriginDie.dieX : dieFixedAxisCasPos.dieX },
                       Y:${ this.isShowRuler ? relativeOriginDie.dieY : dieFixedAxisCasPos.dieY }`;
      this.TIP_X = dieCenterPointPos.x;
      this.TIP_Y = dieCenterPointPos.y;
      const angle = (this.ROTATE+360) % 360;
      let r = [90, 270].includes(angle)?this.column:this.row
      let c = [90, 270].includes(angle)?this.row:this.column

      //追溯
      const dieTracePos = Die.revertDieOriginCasPos2DieOriginPos(
        dieFixedAxisCasPos,
        r,
        c
      );
      console.log(`追溯需要的行列:${dieTracePos.dieX},y:${dieTracePos.dieY}`);
      // const index1 = revertDieOriginPos.dieY*this.column+revertDieOriginPos.dieX
      // const code = this.sourceText[index1]
      // const color =  this.getCellStatus(this.sourceText[index1])
      let index = dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1;
      //返回选择的坐标
      this.$emit("dieclick", {
        dieOriginPos: dieOriginPos,
        dieOriginCasPos: dieOriginCasPos,
        dieFixedAxisCasPos: dieFixedAxisCasPos,
        dieTracePos: dieTracePos, //追溯页面用
        relativeOriginDie,
        index,
        test: Die.revertDieOriginCasPos2DieOriginPos(dieFixedAxisCasPos, r, c),
      });
    },
    //双击某个单元格时
    dbDieClick(evt) {
      //阻止默认事件
      evt.preventDefault();
      //阻止交互
      if (!this.isTrace && !this.isCross) return;

      //获取在canvas上点击的坐标
      const clickPointPos = Util.getCursorPosition(this.$refs.interactive, evt);

      //点击越界直接不显示
      if (this.isOutOfWaferArea(clickPointPos)) {
        this.resetCrossPoint()
        return;
      }

      //点击的坐标转换为die的坐标
      const dieOriginPos = Die.getDieOriginPos(
        clickPointPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );

      if (this.isEdit) {
        let index = dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1;
        let picDiePos = {
          dieX: dieOriginPos.dieX * 1,
          dieY: dieOriginPos.dieY * 1,
          index: index,
          targetCode: null,
        };
        this.TIP_TEXT = "";
        this.$emit("dbClick", picDiePos);
      }
    },
    //右击
    clearSelectDies(evt) {
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      Multipoint.resetMultipoint(ctx, this.CVS_WIDTH, this.CVS_HEIGHT);
      this.TIP_VISIABLE = false;
      this.multipleDiesPos = [];
      this.$emit("rightClick");
    },

    //设置相应的行列为指定的颜色
    setDieColor(dieX, dieY, fillColor, strokeColor) {
      //获取wafer层的画布
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      //单元格坐标
      const x = dieX * this.DIE_WIDTH;
      const y = dieY * this.DIE_HEIGHT;
      ctx.clearRect(
        x - this.DIE_BORDER_WIDTH,
        y - this.DIE_BORDER_WIDTH,
        this.DIE_WIDTH + 2 * this.DIE_BORDER_WIDTH,
        this.DIE_HEIGHT + 2 * this.DIE_BORDER_WIDTH
      );
      //渲染每个die
      Die.renderDie(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        fillColor
      );
      Die.renderDieStroke(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        strokeColor
      );
    },
    //设置相应的行列为指定的颜色（无边框）
    setRawDieColor(dieX, dieY, fillColor) {
      //获取wafer层的画布
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      //单元格坐标
      const x = dieX * this.DIE_WIDTH;
      const y = dieY * this.DIE_HEIGHT;
      ctx.clearRect(
        x - this.DIE_BORDER_WIDTH,
        y - this.DIE_BORDER_WIDTH,
        this.DIE_WIDTH + 2 * this.DIE_BORDER_WIDTH,
        this.DIE_HEIGHT + 2 * this.DIE_BORDER_WIDTH
      );
      //渲染每个die
      Die.renderDie(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        fillColor
      );
    },
    //滚动事件
    wheelEvent(event) {
      const step = event.deltaY > 0 ? -0.1 : 0.1;
      if (this.scale + step >= 0.1) {
        event.preventDefault();
        this.scale += step;
        this.isMove && this.resetDom();
      } else {
        //滚轮滚动wafer图
        // const dom = document.getElementById(this.id);
        // dom.scrollBy({
        //   top: 1000 * step,
        //   behavior: "smooth",
        // });
      }


    },
    //清空十字选择线及文本
    resetCrossPoint() {
      //清空十字选择线,必须要重新选择,因为坐标体系有变化
      CrossPoint.resetCrossPoint(
        this.$refs.interactive,
        this.CVS_WIDTH,
        this.CVS_HEIGHT
      );      
      this.TIP_X = 0; //提示框的横坐标
      this.TIP_Y = 0; //提示框的纵坐标
      this.TIP_TEXT = ""; //提示的文本内容
      this.TIP_VISIABLE = false; //默认提示框的显示状态
    },

    //修改
    handleChangeDie() {
      this.setDieColor(1, 1, "red", "#0000ff");
    },

    exportWaferData() {
      const originText = this.sourceText;
      const row = this.row;
      const col = this.column;
      const destWaferData = this.rotateWaferText(
        originText,
        row,
        col,
        this.ROTATE
      );
      const exportWaferData = {
        BIN_LIST: destWaferData.BIN_LIST,
        row: destWaferData.rotateRow,
        column: destWaferData.rotateCol,
        fnloc: this.fnloc,
      };
      this.$emit("handleRotateOutShow", exportWaferData);
    },

    //旋转并输出结果
    rotateWaferText(originText, row, col, angle) {
      //创建一个和原数据长度一致的数组接收转后的数据
      const destArray = new Array(originText.length);

      //记录旋转之后的行列数
      let rotateRow = row;
      let rotateCol = col;
      //行
      for (let i = 0; i < row; i++) {
        //列
        for (let j = 0; j < col; j++) {
          let _i = null;
          let _j = null;
          const _angle = angle % 360;
          if (_angle === 0) {
            //未旋转
            _i = i;
            _j = j;
          } else if (_angle === 90) {
            //旋转90
            //行列数交换
            rotateRow = col;
            rotateCol = row;
            _i = j; //X:列数-原坐标的y
            _j = row - i - 1; //Y：原坐标的x
          } else if (_angle === 180) {
            //旋转180
            _i = row - i - 1; //X:行数-原坐标的y
            _j = col - j - 1; //Y:列数-原坐标的x
          } else if (_angle === 270) {
            //旋转270
            //行列数交换
            rotateRow = col;
            rotateCol = row;
            _i = col - j - 1; //X:原坐标的y
            _j = i; //Y:原坐标的x
          }

          //原位置索引
          const index = i * col + j;
          //新位置索引
          const _index = _i * rotateCol + _j;
          //替换指定位置的字符
          destArray[_index] = originText[index];
        }
      }

      //已添加制表符、换行符的数据
      let rotateWaferData = {
        BIN_LIST: this.joinedArray(destArray, rotateRow, rotateCol),
        rotateRow: rotateRow,
        rotateCol: rotateCol,
      };
      return rotateWaferData;
    },
    //将数组中的元素拼接成指定行数的字符串
    joinedArray(arr, rows, columns) {
      const multiStr = arr.some((v) => v.length > 1);
      return Array.from({ length: rows }, (_, rowIndex) => {
        const startIndex = rowIndex * columns;
        const endIndex = startIndex + columns;
        const rowElements = arr.slice(startIndex, endIndex).map((item) => {
          return item.replace(/[\n\r\t]/g, "");
        });
        if (multiStr) {
          return rowElements.join("\t");
        } else {
          return rowElements.join("");
        }
      }).join("\r\n");
    },
    //笛卡尔坐标预览
    setDiePositionShow(dieLoc, showTip) {
      //反向计算出行列
      // const revertDieOriginCasPos =
      //   Die.revertDieFixedAxisCasPos2DieOriginCasPos(
      //     dieFixedAxisCasPos,
      //     this.ROTATE
      //   );
      // //原坐标位置
      // const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
      //   revertDieOriginCasPos,
      //   this.row,
      //   this.column
      // );
      const loc = this.transformLoc(dieLoc); //将笛卡尔坐标转换为左上角为原点的坐标
      const dieOriginPos = {
        dieX: +loc.split(",")[0],
        dieY: +loc.split(",")[1],
      };
      this.setPrePositionShow(dieOriginPos, showTip);
    },

    //行列预览
    setPrePositionShow(dieOriginPos, showTip = false) {
      //获取die的中心点坐标
      const dieCenterPointPos = Die.getDieCenterPointPos(
        dieOriginPos, //行列数据（从0开始）
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );
      const transfer = this.transformLoc(
        `${dieOriginPos.dieX},${dieOriginPos.dieY}`
      );
      const transferX = transfer.split(",")[0];
      const transferY = transfer.split(",")[1];
      this.TIP_VISIABLE = showTip;
      if (this.TIP_VISIABLE) {
        this.TIP_TEXT = `X:${transferX},Y:${transferY}`;
        this.TIP_X = dieCenterPointPos.x;
        this.TIP_Y = dieCenterPointPos.y;
      }
      //在对应坐标显示十字线
      CrossPoint.setCrossPoint(
        this.$refs.interactive,
        this.CVS_WIDTH,
        this.CVS_HEIGHT,
        dieCenterPointPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.isTrace,
        this.isCross,
        this.isMultiple
      );
    },

    //追溯页面的行列预览
    setNewPositionShow(dieOriginPos) {
      //获取原笛卡尔坐标
      const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
        dieOriginPos, //行列数据（从0开始）
        this.row,
        this.column
      );
      //转角度之后的笛卡尔坐标
      const dieFixedAxisCasPos =
        Die.translateDieOriginCasPos2DieFixedAxisCasPos(
          dieOriginCasPos,
          this.ROTATE
        );
      let row = this.row;
      let col = this.column;
      if (this.ROTATE === 90 || this.ROTATE === 270) {
        row = this.column;
        col = this.row;
      }
      //新坐标行列
      const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
        dieFixedAxisCasPos,
        row,
        col
      );
      this.setPrePositionShow(revertDieOriginPos);
    },

    //多点追溯的预览
    setMultipointShow(dieOriginPos) {
      //模拟数据
      // let dieOriginPos = [
      //   { dieX: 32, dieY: 89 },
      //   { dieX: 40, dieY: 89 },
      //   { dieX: 32, dieY: 82 },
      // ];
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      Multipoint.resetMultipoint(ctx, this.CVS_WIDTH, this.CVS_HEIGHT);
      let row = this.row;
      let col = this.column;
      if (this.ROTATE === 90 || this.ROTATE === 270) {
        row = this.column;
        col = this.row;
      }

      for (let l = 0; l < dieOriginPos.length; l++) {
        //获取原笛卡尔坐标
        const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
          dieOriginPos[l], //行列数据（从0开始）
          this.row,
          this.column
        );
        //转角度之后的笛卡尔坐标
        const dieFixedAxisCasPos =
          Die.translateDieOriginCasPos2DieFixedAxisCasPos(
            dieOriginCasPos,
            this.ROTATE
          );
        //新坐标行列
        const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
          dieFixedAxisCasPos,
          row,
          col
        );
        //获取die的中心点坐标
        const dieCenterPointPos = Die.getDieCenterPointPos(
          revertDieOriginPos, //行列数据（从0开始）
          this.DIE_WIDTH,
          this.DIE_HEIGHT
        );

        //在对应坐标显示白块
        Multipoint.setMultipoint(
          ctx,
          dieCenterPointPos,
          this.DIE_WIDTH,
          this.DIE_HEIGHT,
          l + 1
        );
      }
    },
    //获得wafer所有内容旋转后的副本
    cloneWaferCanvas(dieCenterPointPos){
      const canvasRuler = this.$refs.ruler;
      const canvasWafer = this.$refs.wafer;
      const canvasInteractive = this.$refs.interactive;

      const width = [90, 270].includes(this.ROTATE) ? this.CVS_PARENT_HEIGHT : this.CVS_PARENT_WIDTH;
      const height = [90, 270].includes(this.ROTATE) ? this.CVS_PARENT_WIDTH : this.CVS_PARENT_HEIGHT;
      const rulerQuadrantTemp = this.rulerIsRotate ? Ruler.getQuadrantRotate(this.rulerQuadrant,this.ROTATE) : this.rulerQuadrant;
       
      // 创建原始画布
      const originalCanvas = document.createElement('canvas');
      const originalCtx = originalCanvas.getContext('2d');
      originalCanvas.width = width;
      originalCanvas.height = height;

      // 在原始画布上绘制标尺的副本 
      !!this.isShowRuler && originalCtx.drawImage(canvasRuler, 0, 0);

      // 创建临时画布
      const tempCvs = document.createElement('canvas');
      const tempCtx = tempCvs.getContext('2d');
        
      // 根据缩放比例设置新canvas的尺寸
      tempCvs.width = this.CVS_WIDTH;
      tempCvs.height = this.CVS_HEIGHT;
      // const tempCvs = canvasInteractive.cloneNode(); 
      // const tempCtx = tempCvs.getContext('2d');
      tempCtx.translate(0, 0); 
      // 在临时画布上绘制Wafer副本
      tempCtx.drawImage(canvasWafer, 0, 0); 
      // 在对应坐标显示十字线       
      !!dieCenterPointPos && CrossPoint.setCrossPoint(
          canvasInteractive,
          this.CVS_WIDTH,
          this.CVS_HEIGHT,
          dieCenterPointPos,
          this.DIE_WIDTH,
          this.DIE_HEIGHT,
          true,
          true,
          true
      );            
      tempCtx.drawImage(canvasInteractive, 0, 0);

      // 在原始画布上绘制Wafer的副本
      const x1 = this.isShowRuler ? this.ruler_range * this.DIE_WIDTH : 0;
      const y1 = this.isShowRuler ? this.ruler_range * this.DIE_HEIGHT : 0;
      const offsetR = Math.abs(this.CVS_WIDTH - this.CVS_HEIGHT);
      const canvasWaferTemp = Ruler.rotateCanvas(tempCtx.canvas, this.ROTATE);       
      switch(this.ROTATE){
        case 0:
          originalCtx.drawImage(canvasWaferTemp, x1, y1);
          break;
        case 90:
          switch(rulerQuadrantTemp){
            case 1:
              originalCtx.drawImage(canvasWaferTemp, y1-offsetR, x1+offsetR);
              break;
            case 2:
              originalCtx.drawImage(canvasWaferTemp, y1-offsetR, x1+offsetR);
              break;
            case 3:
              originalCtx.drawImage(canvasWaferTemp, y1-offsetR, x1);
              break;
            case 4:
              originalCtx.drawImage(canvasWaferTemp, y1-offsetR, x1);
              break;
          }
          break;
        case 180:
          originalCtx.drawImage(canvasWaferTemp, x1, y1);
          break;
        case 270:
          switch(rulerQuadrantTemp){
            case 1:
              originalCtx.drawImage(canvasWaferTemp, y1, x1+offsetR);
              break;              
            case 2:
              originalCtx.drawImage(canvasWaferTemp, y1, x1+offsetR);
              break;
            case 3:
              originalCtx.drawImage(canvasWaferTemp, y1, x1);
              break;
            case 4:
              originalCtx.drawImage(canvasWaferTemp, y1, x1);
              break;
          }
          break;        
      }
       
      return originalCtx.canvas;
    },
    //绘制小地图全貌
    loadLargeMap(dieCenterPointPos){ 
      const combinedCvs = this.$refs.scaleAllMap;      
      const combinedCtx = combinedCvs?.getContext("2d");       
      if (!combinedCtx || !this.row || !this.column || !this.isShowScaleMap) {
        return;
      }
      //绘制小地图之前先清空画布
      const w = combinedCvs.width;
      const h = combinedCvs.height;       
      combinedCtx.clearRect(0, 0, w, h);
      
      //获取wafer所有内容副本
      const canvasWafer = this.cloneWaferCanvas(dieCenterPointPos); 
       
      // 绘制小地图
      combinedCtx.drawImage(canvasWafer, 0, 0, w, h); 
    },
    //绘制小地图框选
    loadLargeMapClip(start_point,end_point){              
      const combinedCvs = this.$refs.scaleAllMap;      
      const combinedCtx = combinedCvs?.getContext("2d");       
      if (!combinedCtx || !this.row || !this.column || !this.isShowScaleMap) {
        return;
      }
      //绘制小地图之前先清空画布
      const w = combinedCvs.width;
      const h = combinedCvs.height;       
      combinedCtx.clearRect(0, 0, w, h);

      //获取Wafer所有内容副本
      const cvsContainX = this.cloneWaferCanvas();
      const ctxContainX = cvsContainX.getContext("2d");
      //获取选择的canvas部分
      const tempCanvas = CanvasUtil.getImageData(
        ctxContainX,
        start_point.x, 
        start_point.y, 
        end_point.x - start_point.x, 
        end_point.y - start_point.y);  
      //在小地图上绘制已框选区域
      CanvasUtil.drawScaleAndCentered(combinedCtx,tempCanvas,w,h); 
      //在小地图左上角缩略图位置填充背景色
      CanvasUtil.drawRect(combinedCtx, {x:0,y:0}, {x:100,y:100}, 'rgb(204, 204, 204)', 'rgb(204, 204, 204)');

      //在wafer所有内容的副本上绘制选择框
      CanvasUtil.drawRect(ctxContainX, start_point, end_point, 'rgb(204, 204, 204)', 'rgb(204, 204, 204)');
      //在小地图左上角显示缩略图
      const tempCanvas2 = CanvasUtil.getImageData(ctxContainX, 0, 0, ctxContainX.canvas.width, ctxContainX.canvas.height);
      CanvasUtil.drawScale(combinedCtx,tempCanvas2,100,100);      
    },
    //检查小地图 canvas 是否为空
    checkScaleMapEmpty(){
      const combinedCvs = this.$refs.scaleAllMap;  
      const combinedCtx = combinedCvs?.getContext("2d"); 
      const w = combinedCvs?.width || 0;
      const h = combinedCvs?.height || 0;   
      if(w === 0 || h === 0){
        return false;
      }

      const isEmpty = combinedCtx.getImageData(0, 0, w, h).data.every(function(value) {
        return value === 0;
      });      
      if (isEmpty) {
        console.log('Scale Map is empty.');
      } else {
        console.log('Scale Map is not empty.');
      }
      return isEmpty;
    },
    //绘制标尺
    loadRules() {
      const cvs = this.$refs.ruler
      const ctx = cvs?.getContext("2d")
      if (!ctx || !this.row || !this.column || !this.isShowRuler) {
        return;
      }
      
      const rotate = [90, 270].includes(this.ROTATE)?90:0; 
      const disX = (rotate===0?this.DIE_WIDTH:this.DIE_HEIGHT) * this.ruler_range;
      const disY = (rotate===0?this.DIE_HEIGHT:this.DIE_WIDTH) * this.ruler_range;
      //根据xy轴正方向所在象限，计算出必要三点坐标 
      const pointsR = this.getRulerPoints(ctx, disX, disY, this.rulerQuadrant)      
      //绘制标尺
      Ruler.loadRules(ctx,
          pointsR[0].x,
          pointsR[0].y,
          pointsR[1].x,
          pointsR[1].y,
          pointsR[2].x,
          pointsR[2].y,
          rotate===0?this.DIE_WIDTH:this.DIE_HEIGHT,
          rotate===0?this.DIE_HEIGHT:this.DIE_WIDTH,
          this.ruler_range)
    },
    //根据xy轴正方向所在象限，计算出必要三点坐标
    getRulerPoints(ctx, disX, disY, rulerQuadrant) {
        const points = []
        const boxW = ctx.canvas.width
        const boxH = ctx.canvas.height

        //获取旋转后的象限
        const realQuadrant = !this.rulerIsRotate?rulerQuadrant:Ruler.getQuadrantRotate(rulerQuadrant,this.ROTATE)
        switch(realQuadrant){
            case 4:
                points.push({x: disX, y: disY})
                points.push({x: disX, y: boxH})
                points.push({x: boxW, y: disY})
                break;
            case 3:
                if(this.ROTATE === 0 || this.ROTATE === 180){
                    points.push({x: this.CVS_WIDTH + disX, y: disY})
                    points.push({x: this.CVS_WIDTH + disX, y: boxH})
                    points.push({x: 0, y: disY})
                }else if(this.ROTATE === 90 || this.ROTATE === 270){
                    points.push({x: boxW - disX, y: disY})
                    points.push({x: boxW - disX, y: boxH})
                    points.push({x: 0, y: disY})
                }
                break;
            case 2:
                if(this.ROTATE === 0 || this.ROTATE === 180){
                    points.push({x: this.CVS_WIDTH + disX, y: this.CVS_HEIGHT + disY})
                    points.push({x: this.CVS_WIDTH + disX, y: 0})
                    points.push({x: 0, y: this.CVS_HEIGHT + disY})
                }else if(this.ROTATE === 90 || this.ROTATE === 270){
                    points.push({x: boxW - disX, y: this.CVS_WIDTH + disY})
                    points.push({x: boxW - disX, y: 0})
                    points.push({x: 0, y: this.CVS_WIDTH + disY})
                }                
                break;
            default:
                if(this.ROTATE === 0 || this.ROTATE === 180){
                    points.push({x: disX, y: this.CVS_HEIGHT + disY})
                    points.push({x: disX, y: 0})
                    points.push({x: boxW, y: this.CVS_HEIGHT + disY})
                }else if(this.ROTATE === 90 || this.ROTATE === 270){
                    points.push({x: boxW - disX - this.CVS_HEIGHT, y: this.CVS_WIDTH + disY})
                    points.push({x: boxW - disX - this.CVS_HEIGHT, y: 0})
                    points.push({x: boxW, y: this.CVS_WIDTH + disY})
                }
                break;
        }
        return points
    },    
    // 高亮die并且die在可视区之内
    highDie(dieLoc = "0,0") {
      this.lightUpDie(dieLoc);
      this.showDieInSight(dieLoc);
    },
    //点亮die
    lightUpDie(loc = "0,0", color = "#ffff00") {
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      if (!cvs || !this.isDieRight(loc)) {
        return;
      }
      const x = +loc.split(",")[0] * this.DIE_WIDTH;
      const y = +loc.split(",")[1] * this.DIE_HEIGHT;

      ctx.clearRect(x, y, this.DIE_WIDTH, this.DIE_HEIGHT);
      Die.renderDie(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        color
      );
    },
    // 高亮pick的die
    highPickDie(dies = []) {
      dies.forEach((v) => {
        this.lightUpDie(v, "#999");
      });
    },
    // 高亮ink的die
    InkDie(dies = []) {
      dies.forEach((v) => {
        this.lightUpDie(`${v[1]},${v[0]}`, "#0000ff");
      });
    },
    //判断当前点是否是wafer中的die
    isDieRight(die) {
      const x = +die.split(",")[0];
      const y = +die.split(",")[1];
      return 0 <= x && x < this.column && 0 <= y && y < this.row;
    },
    //重置高亮过的所有的点
    resetHighDies(dies = [], picksDie = []) {
      dies.forEach((die) => {
        const waferIndex =
          +die.split(",")[1] * this.column + +die.split(",")[0];
        const color = picksDie.includes(die)
          ? "#999"
          : this.getCellStatus(this.sourceText[waferIndex]);
        this.lightUpDie(die, color);
      });
    },
    // 当前展示的die显示在可视区区域内
    showDieInSight(loc = "0,0") {
      const dom = document.getElementById(this.id);
      if (!this.isMove || !dom) {
        return;
      }
      const domWidth = dom.offsetWidth - 20;
      const domHeight = dom.offsetHeight - 20;
      const x0 = +loc.split(",")[0];
      const y0 = +loc.split(",")[1];
      const newDieWidth = this.DIE_WIDTH * this.scale;
      const newDieHeight = this.DIE_HEIGHT * this.scale;
      let { x: curDieWidth, y: curDieHeight } = this.transformRotateLoc(
        x0 * newDieWidth,
        y0 * newDieHeight,
        this.CVS_WIDTH * this.scale,
        this.CVS_HEIGHT * this.scale,
        this.ROTATE
      );
      curDieWidth =
        curDieWidth + (this.isShowRuler ? this.ruler_range : 0) * newDieWidth;
      curDieHeight =
        curDieHeight + (this.isShowRuler ? this.ruler_range : 0) * newDieHeight;
      // 可视区中心点的坐标 加上滚动区域 减去标尺占用的距离
      const centerDieWidth =
        (domWidth - (this.isShowRuler ? this.ruler_range * newDieWidth : 0)) /
        2;
      const centerDieHeight =
        (domHeight - (this.isShowRuler ? this.ruler_range * newDieHeight : 0)) /
        2;
      // 临界坐标  最后一个完整点往前移boundaryDie个坐标 超过这个坐标表示需要移动的坐标
      const boundaryDie = 6;
      const boundaryDieWidth = boundaryDie * newDieWidth;
      const boundaryDieHeight = boundaryDie * newDieHeight;
      const boundary_width = domWidth + dom.scrollLeft - boundaryDieWidth;
      const boundary_height = domHeight + dom.scrollTop - boundaryDieHeight;
      // 第一个判断条件是超过右边的距离  第二个判读条件是超过左边的距离
      if (
        curDieWidth >= boundary_width ||
        curDieWidth - dom.scrollLeft <= boundaryDieWidth
      ) {
        dom.scrollTo({
          left: curDieWidth - centerDieWidth,
          behavior: dom.scrollLeft ? "smooth" : "auto",
        });
      }
      if (
        curDieHeight >= boundary_height ||
        curDieHeight - dom.scrollTop <= boundaryDieHeight
      ) {
        dom.scrollTo({
          top: curDieHeight - centerDieHeight,
          behavior: dom.scrollTop ? "smooth" : "auto",
        });
      }
    },
    //转换坐标轴的坐标
    transformLoc(dieLoc) {
      //direction 0 原点 1左上 2 左下 3 右上 4 右下
      const directionArr = [1,2,4,3]
      const target = this.isShowRuler? this.orignalAngel : 1
      const nextCount = this.ROTATE/90>4?this.ROTATE%360/90:this.ROTATE/90
      const next = Ruler.getNextItem(directionArr,target,nextCount)
      const directionHandled = (this.rulerIsRotate || this.orignalPointIsRotate)?target:next      

      let x = +dieLoc.split(",")[0];
      let y = +dieLoc.split(",")[1];
      const center_x = Math.floor(this.column / 2);
      const center_y = Math.floor(this.row / 2);
      const calcLoc = new Map([
        [0, `${center_x - x},${center_y - y}`],
        [1, `${x},${y}`],
        [2, `${x},${this.row - 1 - y}`],
        [3, `${this.column - 1 - x},${y}`],
        [4, `${this.column - 1 - x},${this.row - 1 - y}`],
      ])
      const loc = calcLoc.get(directionHandled)
      return (( 
                next === Ruler.getNextItem(directionArr,target,1) ||
                next === Ruler.getNextItem(directionArr,target,3)
              ) && next != target
             )?`${+loc.split(",")[1]},${+loc.split(",")[0]}`: loc;
    },
    // 根据坐标计算旋转之后的坐标
    transformRotateLoc(x, y, width, height, angle) {
      // 计算正方向的中心点坐标
      const centerX = width / 2;
      const centerY = height / 2;
      // 平移坐标系，使正方向中心对应新的原点
      const translatedX = x - centerX;
      const translatedY = y - centerY;
      // 将角度转换为弧度
      const radianAngle = angle * (Math.PI / 180);
      // 计算旋转后的坐标
      const rotatedX =
        translatedX * Math.cos(radianAngle) -
        translatedY * Math.sin(radianAngle);
      const rotatedY =
        translatedX * Math.sin(radianAngle) +
        translatedY * Math.cos(radianAngle);
      // 将坐标平移回正方向左上角为原点的坐标系
      let newX = rotatedX + centerX;
      let newY = rotatedY + centerY;
      // 由于旋转的是正方向,默认以左上角进行计算坐标,所以需要将坐标都换算成左上角的
      newX = [90, 180].includes(this.ROTATE) ? newX - this.DIE_WIDTH : newX;
      newY = [180, 270].includes(this.ROTATE) ? newY - this.DIE_HEIGHT : newY;
      return { x: newX, y: newY };
    },
    // dom滚动条重新计算 每次旋转之后,需要重新计算
    resetDom() {
      const dom = document.getElementById(this.id);
      if (!dom) {
        return;
      }
      dom.scrollLeft = 0;
      dom.scrollTop = 0;
    },
    // 初始化页面数据
    initData(data) {
      //设置新的数据
      this.DIE_BORDER_WIDTH = data?.borderWidth ?? DIE_BORDER_WIDTH;
      this.DIE_GOOD_COLOR = data?.goodColor ?? DIE_GOOD_COLOR;
      this.DIE_BAD_COLOR = data?.badColor ?? DIE_BAD_COLOR;
      this.DIE_MARK_COLOR = data?.markColor ?? DIE_MARK_COLOR;

      //this.sourceText = data.sourceText;
      const newDataSource = data.sourceText.replaceAll("\r", "");
      // 有制表符 有多位数表示code就用\t分隔
      this.sourceText = newDataSource.includes("\t")
        ? newDataSource.split("\t")
        : newDataSource.split("");
      this.row = +data.row;
      this.column = +data.column;
      if (this.isNotch && data.fnloc) {
        this.fnloc = +data.fnloc;
      }

      // this.sourceText = data;
      // this.row = row;
      // this.column = column;

      this.goodBin = new Set([...(data?.goodBin ?? [])]);
      this.markBin = new Set([...(data?.markBin ?? [])]);
      this.nullBin = new Set([...(data?.nullBin ?? ["."])]);

      this.TIP_VISIABLE = false;
      if (this.row !== this.column) {
        this.row > this.column
          ? (this.DIE_WIDTH = Math.round(
              this.DIE_HEIGHT * (this.row / this.column)
            ))
          : (this.DIE_HEIGHT = Math.round(
              this.DIE_WIDTH * (this.column / this.row)
            ));
      }
           
      //绘制wafer
      this.loadWafer(); 

      //加载小地图
      if(this.checkScaleMapEmpty()){
        window.setTimeout(()=>{
          this.loadLargeMap();
        },100)
      }
    },    
    // 根据键盘的上下左右键进行移动wafer上面的die
    keyCodeMoveDie() {
      const that = this;
      document.onkeydown = (e) => {
        //键盘按下事件绑定
        const keys = [37, 38, 39, 40]; // 37:左  38:上  39:右  40:下
        const e1 =
          e || event || window.event || arguments.callee.caller.arguments[0];
        const keyCode = e1 && e1.keyCode;
        if (
          (!that.isTrace && !that.isCross) ||
          !keys.includes(keyCode) ||
          !that.TIP_TEXT
        ) {
          return;
        }
        e.stopPropagation();
        e.preventDefault();
        const cvs = that.$refs.interactive;
        const ctx = cvs.getContext("2d");
        const originX = +that.TIP_TEXT.split(",")[0].substring(2);
        const originY = +that.TIP_TEXT.split(",")[1].substring(2);
        // 将笛卡尔坐标转换为原始行坐标
        const originLocX = +that.transformLoc(`${originX},${originY}`).split(",")[0];
        const originLocY = +that.transformLoc(`${originX},${originY}`).split(",")[1];
        let moveX = originLocX;
        let moveY = originLocY;
        [37, 39].includes(keyCode)
          ? (moveX = originLocX + (keyCode === 37 ? -1 : 1))
          : (moveY = originLocY + (keyCode === 38 ? -1 : 1));
        if (!that.isDieRight(`${moveX},${moveY}`)) {
          return;
        }
        //移动键盘坐标时候， 若移动的坐标在之前框选的坐标范围内 则不需要清除原坐标 否则需要清除原来移动前的坐标
        //这里判断当前坐标是否在之前框选的范围内，靠的是重复坐标 若在框选范围内 那么当前坐标的leng大于1
        const curDieIsSelected = that.selectDieList.filter(
          (die) => die.dieX === originLocX && die.dieY === originLocY
        );
        if (curDieIsSelected.length === 1) {
          //当前坐标要移动 需清除原本的占位符
          ctx.clearRect(
            originLocX * that.DIE_WIDTH,
            originLocY * that.DIE_HEIGHT,
            that.DIE_WIDTH,
            that.DIE_HEIGHT
          );
          const curDieIsSelectedIndex = curDieIsSelected[0].index;
          that.selectDieList = that.selectDieList.filter(
            (die) => die.index !== curDieIsSelectedIndex
          );
          that.$emit("deleteDie", that.selectDieList);
        }
        // 将原始行的坐标转化为笛卡尔坐标
        const transferX = +that.transformLoc(`${moveX},${moveY}`).split(",")[0];
        const transferY = +that.transformLoc(`${moveX},${moveY}`).split(",")[1];
        that.setDiePositionShow(`${transferX},${transferY}`, true);
        that.$emit("dieclick", {
          dieOriginPos: { dieX: moveX, dieY: moveY },
          relativeOriginDie: { dieX: transferX, dieY: transferY },
          index: moveX + moveY * that.column,
        });
      };
    },    
    //框选die
    handlemouseDown(event) {
      if ((!this.isShowScaleMap && !this.isFrameSelection) 
        || (this.isShowScaleMap && !this.isSelectionScaleMap)) {
        return;
      }

      const canvasDom = document.getElementById(this.id);
      const canvas = canvasDom.getBoundingClientRect();
      const scrollTop = canvasDom.scrollTop;
      const scrollLeft = canvasDom.scrollLeft;
      const canvasContain = this.$refs.interactive;
      const start_x = event.clientX - canvas.left + scrollLeft;
      const start_y = event.clientY - canvas.top + scrollTop; 
      canvasContain.onmousemove = (event) => {
        const end_x = event.clientX - canvas.left + scrollLeft;
        const end_y = event.clientY - canvas.top + scrollTop;  
        const clickWidth = Math.abs(end_x - start_x)/this.scale;
        const clickHeight = Math.abs(end_y - start_y)/this.scale;

        this.isFrameMoving =
          Math.abs(end_x - start_x) > 0 || Math.abs(end_y - start_y) > 0;  

        let divElement = document.getElementById("rectangular");
        divElement.style.display = "block";
        divElement.style.width = clickWidth + "px";
        divElement.style.height = clickHeight + "px"; 
        divElement.style.left = Math.min(start_x, end_x)/this.scale + "px";
        divElement.style.top = Math.min(start_y, end_y)/this.scale + "px"; 
      };
      document.onmouseup = (event) => {
        canvasContain.onmousemove = null;  
        const ids = ["wafer", "interactive", "rectangular"];
        const isCanvasContainer = ids.includes(event.target.id);
        const divElement = document.getElementById("rectangular"); //移动样式清空
        divElement.style.display = "none";  
        if (!isCanvasContainer 
            || event.button === 2 
            || (!this.isShowScaleMap && !this.isFrameSelection)
            || (this.isShowScaleMap && !this.isSelectionScaleMap)
            || !this.isFrameMoving ) {
            // (不显示小地图 || 显示小地图但不支持小地图框选) && 点击了右键
            return;
        }
        const end_x = event.clientX - canvas.left + scrollLeft;
        const end_y = event.clientY - canvas.top + scrollTop;   
        const clickWidth = Math.abs(end_x - start_x)/this.scale;
        const clickHeight = Math.abs(end_y - start_y)/this.scale;
  
        const xMin =
          Math.floor(Math.min(start_x, end_x) / (this.DIE_WIDTH * this.scale)) 
          - (this.isShowRuler ? this.ruler_range : 0);
        const xMax =
          Math.floor(Math.max(start_x, end_x) / (this.DIE_WIDTH * this.scale)) 
          - (this.isShowRuler ? this.ruler_range : 0);
        const yMin =
          Math.floor( Math.min(start_y, end_y) / (this.DIE_HEIGHT * this.scale) )
          - (this.isShowRuler ? this.ruler_range : 0);
        const yMax =
          Math.floor( Math.max(start_y, end_y) / (this.DIE_HEIGHT * this.scale) )
          - (this.isShowRuler ? this.ruler_range : 0); 
        const frameDie = this.calcDieByLocRange(xMin, xMax, yMin, yMax);
        if (frameDie.hasNullDie) {
          this.$show.openWarning(this.$t("frame_null_bin"));
        } 

        //显示小地图
        if(this.isShowScaleMap && this.isSelectionScaleMap){
          //框选区域至少包括两个DIE，否则显示整个wafer
          if(clickWidth < this.DIE_WIDTH 
            && clickWidth < this.DIE_HEIGHT
            && clickHeight < this.DIE_WIDTH 
            && clickHeight < this.DIE_HEIGHT){
            //显示整个wafer
            this.loadLargeMap();
            return;
          }
          //绘制框选区域
          this.loadLargeMapClip(
            { x: start_x/this.scale, y: start_y/this.scale },
            { x: end_x/this.scale, y: end_y/this.scale }
          );
        }        
         
        this.$emit("frameSelect", frameDie.coordinates);
        this.TIP_TEXT = "";
      };
    }, 
    // 根据坐标轴范围计算出所有的die
    calcDieByLocRange(minX, maxX, minY, maxY) {
      const that = this;
      let hasNullDie = false;
      function getCoordinates(X = minX, Y = minY, coordinates = []) {
        if (X > maxX || Y > maxY) {
          return {
            coordinates,
            hasNullDie,
          };
        }
        const waferIndex = Y * that.column + X;
        that.nullBin.has(that.sourceText[waferIndex])
          ? (hasNullDie = true)
          : coordinates.push({ dieX: X, dieY: Y, index: waferIndex });
        return Y < maxY
          ? getCoordinates(X, Y + 1, coordinates)
          : getCoordinates(X + 1, minY, coordinates);
      }
      return getCoordinates();
    }
  }, 
  mounted() {
    //默认加载wafer数据
    // this.row = +this.wafermapdata.row;
    // this.column = +this.wafermapdata.column;
    // this.loadWafer();
    this.initData(this.wafermapdata);     
  },
  activated() {
    this.keyCodeMoveDie();
  },
  watch: {
    wafermapdata: {
      handler(newValue, oldValue) {
        this.initData(newValue);
      },
      deep: true
    },
    waferAngle: {
      handler(newValue, oldValue) {
        this.ROTATE = +newValue;
        this.resetDom();
        const value = (this.CVS_PARENT_WIDTH - this.CVS_PARENT_HEIGHT)/2;
        switch(this.ROTATE){
          case 90:
            this.translate = value
            break;
          case 270:
            this.translate = -value
            break;
          default:
            this.translate = 0
            break;
        }

        this.$nextTick(()=>{
          //清空十字选择线及文本
          this.resetCrossPoint()

          //改变画布的宽度和高度会清空画布，所以重绘画布一定要在nextTick之后
          this.loadRules()

          //绘制小地图
          this.loadLargeMap()
        })
      },
      deep: true,
      immediate: true
    },
    selectDies: {
      handler(newData) {
        this.selectDieList = newData;
      },
      deep: true,
    },
    orignalAngel: {
      handler(newValue, oldValue) {
        switch(newValue){
          case 2:
            this.rulerQuadrant = 1
            break;
          case 3:
            this.rulerQuadrant = 3
            break;
          case 4:
            this.rulerQuadrant = 2
            break;
          default:
            this.rulerQuadrant = 4
            break;
        }
      },
      immediate: true
    }
  },
};
</script>

<style lang="scss" scoped>
.toolTip {
  pointer-events: none;
  white-space: normal;
  color: black;
}
.rectangular {
  background-color: rgba(235, 239, 243, 0.45);
  position: absolute;
  border: 1px solid rgba(24, 135, 243, 1);
  z-index: 20;
  display: none;
}
</style>