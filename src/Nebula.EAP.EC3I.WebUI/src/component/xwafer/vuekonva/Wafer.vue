<template>
  <div
    @wheel.prevent="wheelEvent"
    style="padding:30px;width100%;height:100%;overflow:scroll;"
  >
    <div
      :style="{
        backgroundColor: '#cccccc',
        transformOrigin: 'top left',
        transform: `scale(${scale})`,
        width: `${configKonva.width}px`,
        height: `${configKonva.height}px`,
      }"
    >
      <v-stage :config="configKonva">
        <v-layer>
          <v-group :key="`w_row_${rindex}`" v-for="(row, rindex) in tableData">
            <die
              v-for="(die, cindex) in row"
              :key="`w_die_${rindex}_${cindex}`"
              :x="die.x"
              :y="die.y"
              :width="DIE_WIDTH"
              :height="DIE_HEIGHT"
              :fillColor="die.fill"
              :strokeWidth="DIE_BORDER_WIDTH"
              strokeColor="#000000"
              @click="handleDieClick(rindex, cindex, die)"
            />
          </v-group>
          <cross-point
            :x="CROSS_X"
            :y="CROSS_Y"
            :width="CROSS_WIDTH"
            :height="CROSS_HEIGHT"
            :rectWidth="10"
            :rectHeight="10"
            rectColor="#ffffff"
            :rectOpacity="0.9"
            :strokeWidth="2"
            strokeColor="blue"
            :visible="CROSS_VISIBLE"
          />
        </v-layer>
      </v-stage>
    </div>
  </div>
</template>

<script>
import Die from "./widgets/Rectangle.vue";
import CrossPoint from "./widgets/CrossPoint.vue";
const math = require("mathjs"); //运用于提高JS计算精度的高精度运算库

const DIE_WIDTH = 10; //单元格宽度
const DIE_HEIGHT = 10; //单元格高度
const DIE_BORDER_WIDTH = 1; //单元格边框宽度

export default {
  components: {
    die: Die,
    "cross-point": CrossPoint,
  },
  props: {
    PointClick: Function,
    interactive: Boolean,
    isTrace: Boolean, //是否显示Die白块
    isCorss: Boolean, //是否显示十字架
    isEdit: Boolean, //是否启用编辑功能
    wafermapdata: {
      waferid: String,
      row: Number,
      column: Number,
      sourceText: String,
      goodBin: Array,
    },
    waferAngle: {
      type: Number,
      default: 0,
    },
  },

  data() {
    return {
      configKonva: {
        width: 0,
        height: 0,
      },

      //缩放比例
      scale: 1,

      //wafer的二维表
      row: 0,
      column: 0,
      tableData: [],

      //svg宽高
      SVG_WIDTH: 0,
      SVG_HEIGHT: 0,

      //单元格宽高和边框
      DIE_WIDTH: DIE_WIDTH,
      DIE_HEIGHT: DIE_HEIGHT,
      DIE_BORDER_WIDTH: DIE_BORDER_WIDTH,

      // 照搬之前的逻辑
      sourceText: "",
      goodBin: [],
      nullBin: ".",

      //十字线的显示情况
      CROSS_X: 0,
      CROSS_Y: 0,
      CROSS_WIDTH: 0,
      CROSS_HEIGHT: 0,
      CROSS_VISIBLE: "hidden", //visible|hidden
    };
  },

  methods: {
    //loadWafer
    loadWafer() {
      //准备画布的初始大小
      const w = DIE_WIDTH * this.column;
      const h = DIE_HEIGHT * this.row;
      const SIZE = w > h ? w : h;
      this.SVG_WIDTH = SIZE;
      this.SVG_HEIGHT = SIZE;
      this.configKonva.width = SIZE;
      this.configKonva.height = SIZE;

      //准备十字组件的宽高
      this.CROSS_WIDTH = w;
      this.CROSS_HEIGHT = h;

      //准备waferData
      for (let rw = 0; rw < this.row; rw++) {
        //行
        const row_arr = [];
        for (let co = 0; co < this.column; co++) {
          //在sourceText中的序号
          const waferIndex = rw * this.column + co;
          //单元格
          const x = co * DIE_WIDTH;
          const y = rw * DIE_HEIGHT;
          const die = {
            rawText: this.sourceText[waferIndex],
            x: x, //用于设置的x坐标
            y: y, //用于设置的y坐标
            centerX: x + DIE_WIDTH / 2, //中心x坐标
            centerY: y + DIE_HEIGHT / 2, //中心y坐标
            fill: this.getCellStatus(this.sourceText[waferIndex]),
          };

          //行添加单元格
          row_arr.push(die);
        }
        this.tableData.push(row_arr);
      }
    },

    //得到单元格的状态
    getCellStatus(rawText) {
      if (rawText == this.nullBin) {
        return "#ffffff";
      } else if (this.goodBin.indexOf(rawText) > -1) {
        return "#00cc00";
      } else {
        return "#ff0000";
      }
    },

    //点击某个单元格时
    handleDieClick(rindex, cindex, die) {
      console.log(die, "die");
      this.setCrossPoint(die);
    },

    //显示十字焦点
    setCrossPoint(die) {
      this.CROSS_X = die.centerX;
      this.CROSS_Y = die.centerY;
      if (this.CROSS_VISIBLE != "visible") {
        this.CROSS_VISIBLE = "visible";
      }
    },

    //重置十字焦点
    resetCrossPoint() {
      this.CROSS_X = 0;
      this.CROSS_Y = 0;
      if (this.CROSS_VISIBLE != "hidden") {
        this.CROSS_VISIBLE = "hidden";
      }
    },

    //滚动事件
    wheelEvent(event) {
      const step = event.deltaY > 0 ? 0.1 : -0.1;
      if (this.scale + step >= 0.1) {
        this.scale += step;
      }
    },
  },

  mounted() {},
  watch: {
    wafermapdata: {
      handler(newValue, oldValue) {
        this.sourceText = newValue.sourceText;
        this.row = newValue.row;
        this.column = newValue.column;
        this.goodBin = newValue.goodBin;
        this.loadWafer();
      },
      deep: true,
      immediate: true,
    },
  },
};
</script>

<style scoped></style>
