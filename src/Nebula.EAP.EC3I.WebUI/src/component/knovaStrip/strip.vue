<template>
    <div
      style="padding:30px;width100%;height:100%;"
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
        <!--主图形-->
        <v-stage :config="configKonva">
        <v-layer>
          <v-group :key="`w_row_${rindex}`" v-for="(row, rindex) in tableData">
          <die
            v-for="(die, cindex) in row"
            :key="`w_die_${rindex}_${cindex}`"
            :x="die.x"
            :y="die.y"
            :width="ww"
            :height="hh"
            :fillColor="die.fill"
            :strokeWidth="gap"
            strokeColor="#000000"
            @click="handleDieClick(rindex, cindex, die)"
          />
          <!--X坐标 文字水平居中-->
          <!-- <v-text :x="loc.x" :y="loc.y" v-for="(loc,index) in xLocations" :key="'x_'+index" style="stroke:#4a1850;fill:#F7EDCA;text-anchor: middle;" >{{loc.content}}</v-text> -->
          <!--Y坐标 文字水平垂直局中-->
          <!-- <v-text :x="loc.x" :y="loc.y" v-for="(loc,index) in yLocations" :key="'y_'+index" style="stroke:#4a1850;fill:#F7EDCA;dominant-baseline:middle;text-anchor: middle;">{{loc.content}}</v-text> -->
          <!--基板详情信息-->
          <!-- <v-text v-if="isShowStripDetail" :x="stripDetMsg.x" :y="stripDetMsg.y" style="font-size:12px;fill:black">{{stripDetMsg.content}}</v-text> -->

        </v-group>
  
        <!--十字线-->
        <cross-point
          v-if="isCorss"
          :x="CROSS_X"
          :y="CROSS_Y"
          :width="SVG_WIDTH"
          :height="SVG_HEIGHT"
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
      ww: Number,                       //单元格宽度
      hh: Number,                       //单元格高度
      gap: Number,                      //单元格间隔
      isTrace: Boolean,                 //是否显示Die白块
      isCorss: Boolean,                 //是否显示十字架
      isFrameSelection:Boolean,         //是否框选
      isShowLoacation: Boolean,         //显示坐标
      isOffSetOne: Boolean,             //坐标是否从1开始
      isShowStripDetail:Boolean,        //是否显示基板详情
      stripmapdata: {                 //基板数据
            stripid: String,            //基板编号
            cellGrades: String,         //基板块对应的状态码
            row: Number,                //行
            column: Number,             //列
            block: Number,              //块
            goodCode: String,           //好品对应的编码
            dummyCode: String,          //待料对应的编码
            colormapping: Object,       //编码对应的颜色
        },
        minWidth:{                  //画板最小宽度
            type:Number,
            default:1400,
        },
        isNew: {
            //是否生成新基板
            type: Boolean,
            default: false,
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


        rejectCode: "R",                        //坏品对应的Code
        nodieCode: "N",                         //没有芯片对应的Code
        xoutCode: "9",                          //来料时就损坏的对应的Code
        goodCode: "",                           //好品对应的Code
        dummyCode: "",                          //待料对应的Code
        locations:[],                           //设备坐标
        imgLocations:[],                        //图像坐标
        currentSelectedGrade: "",               //当前选择的Grade
        isSelected: false,                      //是否选中(有时候会点击到单元格边框线上，所以双击清除的时候要用到标记)
        currentSelImgLoc:"",                    //当前选择的图像位置
        selectedImgLocs:[],                     //已选择的图像位置集合  
        defectcodeColor: {},                    //编码对应的颜色
        imgLocRestoreColors:{},                 //图片位置还原颜色
        imgLocUpdCodes:{},                      //修改的图片位置编码
        cellGrades: "",                         //单元格对应的编码
        row: 0,                                 //行
        column: 0,                              //列
        block: 0,                               //块
        stripId:undefined,                      //基板编号
        eqpType:undefined,                      //设备工站
        modelId:undefined,                      //设备型号
        eqpId:undefined,                        //设备编号
        eventName:undefined,                    //事件名称
        eventTime:undefined,                    //事件时间
        eventUser:undefined,                    //事件用户        
        style: {
            fontFamily: "Arial",
            fontSize: "11px",
            fontStyle: "italic",
            fontWeight: "bold",
            fill: "#F7EDCA",
            stroke: "#4a1850",
            strokeThickness: 5,
            //dropShadow: true,
            dropShadowColor: "#000000",
            dropShadowAngle: Math.PI / 6,
            dropShadowDistance: 6,
        },
        start_x: 0,
        start_y: 0,
        end_x: 0,
        end_y: 0,
        bins: [],
        lineX:undefined,                            //十字架X轴
        lineY:undefined,                            //十字架Y轴
        graphNamePrefix:'graph_',                   //Graphics对象名称前缀
        selectedColor:'0xffffff',                   //选中颜色
        defLineColor:'0xcccccc',                    //默认线条颜色
        defChooseLineColor:'0x0000FF',              //默认选择的颜色
        grades:[],                                  //单元格对应的编码集合
        yLocations:[],                              //Y坐标
        xLocations:[],                              //X坐标
        stripDetMsg:undefined,                      //基板详情文字
      };
    },
  
    methods: {
      loadStrip() {
        this.xLocations=[];
        this.yLocations=[];
        //如果单元格对应的编码吗不存在则直接return
        if (!this.cellGrades) return;

        //单元格存在的编码后台是字符串以逗号隔开，所以分割数组处理
        this.grades = this.cellGrades.split(",");
        //如果分割的编码长度为0则直接return
        if(this.grades.length==0) return;
        //判断编码长度是否和基板总单元格数是否匹配
        if(this.grades.length!=this.column*this.block*this.row) return;
        //画板宽度
        let appwidth = this.ww * (this.column * this.block + (this.block-1))+this.ww * 2;
        if(this.isShowStripDetail&&appwidth<this.minWidth)
        {
            appwidth=this.minWidth;
        }
        //画板高度为传进来的单元格宽度*行
        let appheight = this.ww * this.row+this.ww * 2;
        //如果要显示坐标则高度和宽度要新增
        if (this.isShowLoacation) {
            appwidth = appwidth + this.ww ;
            appheight = appheight + this.hh ;
        }
        this.SVG_WIDTH=appwidth;
        this.SVG_HEIGHT=appheight;
        this.configKonva.width = appwidth;
      this.configKonva.height = appheight;
        // console.log(this.SVG_WIDTH,this.SVG_HEIGHT);
        //总列数：列数*块数
        let totalCloumn=this.column*this.block;

        /**
         * 每块基板都有行和列，默认就一块区域，一些特殊的基板会有多块区域
         * 例子1：如果一块基板的行为6，列为12，块区域为1，那么该基板的总行数为6，总列数为12
         *       那么这块基板对应的CellGrades为72个以逗号隔开的编码字符串
         * 例子2：如果一块基板的行为6，列为12，块区域为2，那么该基板的总行数为6，总列数为24
         *       那么这块基板对应的CellGrades为144个以逗号隔开的编码字符串
         * 因为基板对应的CellGrades由所有编码用逗号隔开的字符串，而基板图片则显示的行和列，所以需要
         * 根据行和列，计算出每个行和列对应的具体编码以及原始编码和图像位置编码和设备上对应的编码
         */
        //循环行和列，设置图片上的位置对应设备上的位置以及设备上的坐标对应的编码并记录原始编码，并画矩形
        for (let y = 0; y < this.row; y++) {
             //行
            const row_arr = [];
            for (let x = 0; x < totalCloumn; x++) {
                //当前列所在位置之前的基板块数
                let blockGap = Math.floor(x / this.column);
                //图片上的X轴坐标，为（列的位置+基板块间隔数）*单元格宽度
                let gradeX =(x+ blockGap) * this.ww;
                //图片上的Y轴坐标
                let gradeY = y * this.ww;
                //默认起点坐标Y轴为高度，X轴为宽度,为了留空白
                gradeX = gradeX + this.hh;
                gradeY = gradeY + this.ww;
                
                //如果要显示坐标，则要加上一个坐标的宽度
                if (this.isShowLoacation) {
                    let yloc={
                        content:this.isOffSetOne?y+1:y,
                        x:gradeX,
                    };
                    let xloc={
                        content:this.isOffSetOne?x+1:x,
                        y:gradeY+10,
                    };
                    gradeX = gradeX + 16;
                    gradeY = gradeY + 16;
                    //x轴只需要处理一次
                    if(y==0)
                    {
                        xloc.x=gradeX+this.ww/2;
                        //处理X轴坐标
                        this.xLocations.push(xloc);
                    }
                    if(x==0)
                    {
                        yloc.y=gradeY+this.hh/2;
                        //处理Y轴坐标
                        this.yLocations.push(yloc);
                    }
                }

                //新增设备上的坐标
                this.locations.push(x + "," + y);
                //新增图像上的坐标
                this.imgLocations.push(gradeX + "," + gradeY);

                //获取单元格对应的颜色
                let codeColor = 0x000000;
                let gradeIndex=y*totalCloumn+x;
                //判断编码对应的颜色是否存在，存在则替换颜色
                if(this.defectcodeColor[this.grades[gradeIndex]])
                {
                    codeColor = this.defectcodeColor[this.grades[gradeIndex]];
                }
                const die = {
                    x: gradeX, //用于设置的x坐标
                    y: gradeY, //用于设置的y坐标
                    centerX: gradeX + this.ww / 2, //中心x坐标
                    centerY: gradeY + this.hh / 2, //中心y坐标
                    fill: codeColor+'',
                };
                //行添加单元格
                row_arr.push(die);
                
            }
            this.tableData.push(row_arr);
        }
        //获取基板详情
        if(this.isShowStripDetail)
        {
            this.stripDetMsg={
                content:`STRIPID:${this.stripId}  EQP:${this.eqpId}  MODEL:${this.modelId}  EQPTYPE:${this.eqpType}  ROW:${this.row}  COLUMN:${this.row}  EVENT_USER:${this.eventUser}  EVENT_NAME:${this.eventName}  EVENT_TIME:${this.eventTime}`,
                x:this.ww,
                y:appheight-10
            };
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
        //console.log(cell, "die");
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
        stripmapdata: {
            handler(newValue, oldValue) {
                // console.log('init............................')
                if (this.cellGrades == undefined) return;
                this.cellGrades = newValue.cellGrades;
                this.row = newValue.row;
                this.column = newValue.column;
                this.block = newValue.block;
                this.stripId=newValue.stripid;
                this.eqpType=newValue.eqpType;
                this.modelId=newValue.modelId;
                this.eqpId=newValue.eqpId;
                this.eventName=newValue.eventName;
                this.eventTime=newValue.eventTime;
                this.eventUser=newValue.eventUser;
                this.goodCode = newValue.goodCode;
                this.dummyCode = newValue.dummyCode;
                (this.locations = []),
                (this.imgLocations = []),
                (this.selectedImgLocs = []);
                this.defectcodeColor = {};
                for (let key in newValue.colormapping) {
                    this.$set(
                        this.defectcodeColor,
                        key,
                        "#" + newValue.colormapping[key]
                    );
                }
                this.loadStrip();
            },
            deep: true,
            immediate: true,
        },
    },
  };
  </script>
  
  <style scoped></style>
  