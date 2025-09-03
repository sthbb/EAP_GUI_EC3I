<template>
  <div @wheel.prevent="wheelEvent">
    <!-- <div @contextmenu.prevent @click.right="rightClick"></div> -->
    <canvas ref="cvs"></canvas>
  </div>
</template>

<script>
const math = require("mathjs");
import * as PIXI from "pixi.js";
import groupPermissionManagementVue from "@/views/systemManagement/groupPermissionManagement.vue";

      const t1 = new PIXI.Graphics();
      t1.lineStyle(1, 0x0000ff, 1);
      t1.beginFill(0xffffff);
      t1.drawRect(0, 0, 8, 8);
      t1.endFill();

const nullTexture = PIXI.Texture.from(require("@/assets/wafer/s1.png"));
const goodTexture = PIXI.Texture.from(require("@/assets/wafer/s2.png"));
const badTexture = PIXI.Texture.from(require("@/assets/wafer/s3.png"));

export default {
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
      ww: 8, //每个格子宽
      hh: 8, //每个格子高
      gap: 1, //格子间隔
      dicLocationToImg: {},
      dicImgToLocation: {},
      waferid: this.GLOBAL.stripMapTraceList_waferId,
      row: 0,
      column: 0,
      sourceText: "",
      goodBin: [],
      nullBin: ".",
      selectedGrades: [],
      grades: [],
      angle: 0, //wafer图旋转的角度
      position: {}, //wafer图显示旋转后的笛卡尔坐标
      content: "",
      style: {
        fontSize: "16px",
        backgroundColor: "#fff",
      },
    };
  },
  watch: {
    wafermapdata: {
      handler(newValue, oldValue) {
        console.log(newValue);
        this.waferid = newValue.waferid;
        this.fnloc = newValue.fnloc;
        this.ffort = newValue.ffort;
        this.sourceText = newValue.sourceText;
        this.row = newValue.row;
        this.column = newValue.column;
        this.goodBin = newValue.goodBin;
        this.initPixi();
      },
      deep: true,
      immediate: true,
    },
    waferAngle: {
      handler(newValue, oldValue) {
        this.angle = newValue;
        this.container.rotation = this.angle * (Math.PI / 180);

        // this.initPixi();
      },
    },
  },
  methods: {
    rightClick(e) {
      this.selectedGrades = [];
    },
    initPixi() {
      this.destoryApp();

      const _this = this;
      // _this.RemoveChild();
      if (this.sourceText == undefined) return;

      const padding = 5;
      const w = this.ww * this.column + padding;
      const h = this.hh * this.row + padding;
      const size = w > h ? w : h;

      this.app = new PIXI.Application({
        width: size,
        height: size,
        backgroundColor: 0xcccccc,
        antialias: true,
      });

      _this.grades = this.sourceText.split("");
      if (this.$el == null) return;
      var childs = this.$el.childNodes;
      for (var i = childs.length - 1; i >= 0; i--) {
        this.$el.removeChild(childs[i]);
      }
      this.$el.appendChild(this.app.view);
      this.app.renderer.render(this.app.stage);

      let container = new PIXI.Container();
      container.x = math.divide(this.app.screen.width, 2);
      container.y = math.divide(this.app.screen.height, 2);
      this.app.stage.addChild(container); //容器加入舞台
      this.container = container;

      let container3 = new PIXI.Container();
      container3.x = 0;
      container3.y = 0;
      this.app.stage.addChild(container3); //容器加入舞台

      let graphics = new PIXI.Graphics();
      graphics.name = "showBinGraph";
      graphics.lineStyle(1, 0x0000ff, 1);
      //graphics.beginFill(0xffffff);
      graphics.beginFill(0xffffff);
      graphics.drawRect(0, 0, 8, 8);
      graphics.endFill();

      let graphPos = new PIXI.Graphics();
      graphPos.name = "testPos";
      graphPos.beginFill(0xffffff);
      graphPos.drawRect(0, 0, 80, 20);
      graphPos.endFill();

      let message = new PIXI.Text("", this.style);

      //十字架坐标
      //lineX线
      let lineX = new PIXI.Graphics();
      //LineY 线
      let lineY = new PIXI.Graphics();
      graphics.visible = false;
      graphPos.visible = false;
      lineX.visible = false;
      lineY.visible = false;

      for (let y = 0; y < this.row; y++) {
        for (let x = 0; x < this.column; x++) {
          let index = y * this.column + x;

          //sprite封装
          const sprite = new PIXI.Sprite(nullTexture);

          // make the sprite interactive
          sprite.interactive = true;
          //sprite.cursor = "pointer";

          if (this.goodBin.indexOf(_this.grades[index]) > -1) {
            //codeColor = 0x00cc00;//绿色
            sprite.texture = goodTexture;
          } else if (_this.grades[index] == this.nullBin) {
            //codeColor = 0xffffff;//空
            sprite.texture = nullTexture;
          } else {
            //codeColor = 0xff0000;//红色
            sprite.texture = badTexture;
          }

          sprite.width = this.ww;
          sprite.height = this.hh;
          sprite.x = (index % this.column) * this.ww;
          sprite.y = Math.floor(index / this.column) * this.hh;

          sprite.anchor.set(0.5);

          // sprite.on("pointertap", function (e) {
          //   // console.log("click");
          //   sprite.texture = badTexture;
          // });

          // g.position.set(
          //   (index % this.column) * this.ww,
          //   Math.floor(index / this.column) * this.hh
          // );

          // let g = new PIXI.Graphics();
          // let codeColor;
          // if (this.goodBin.indexOf(_this.grades[index]) > -1) {
          //   codeColor = 0x00cc00;
          // } else if (_this.grades[index] == this.nullBin) {
          //   codeColor = 0xffffff;
          // } else {
          //   codeColor = 0xff0000;
          // }
          // g.lineStyle(1, 0xcccccc, 1);
          // g.beginFill(codeColor);
          // g.interactive = this.interactive;
          // //g.buttonMode=true;
          // g.drawRect(0, 0, this.ww - this.gap, this.hh - this.gap); //x,y,w,h
          // g.position.set(
          //   (index % this.column) * this.ww,
          //   Math.floor(index / this.column) * this.hh
          // );
          // g.endFill();

          sprite.on("pointertap", (event) => {
            console.log("graphics..........");
            console.log("pointerup", event);
            console.log(g.x, g.y, "g坐标");

            graphics.position.set(g.x, g.y);

            //显示十字线默认右上角隐藏
            lineX.visible = true;
            lineY.visible = true;

            //十字架
            lineX.position.set(0, g.y + this.ww / 2);
            lineY.position.set(g.x + this.hh / 2, 0);
            graphics.visible = true;
            graphPos.visible = true;
            lineX.visible = true;
            lineY.visible = true;
            graphPos.rotation = -this.angle * (Math.PI / 180);
            // this.$emit("position", { x: g.x / this.ww, y: g.y / this.ww, value: `${g.x / this.ww}, ${g.y / this.ww}` });
            //0度
            if (this.waferAngle == 0) {
              let p = this.translatePos({ x: g.x / this.ww, y: g.y / this.hh });
              this.position = { x: -1 * p.x, y: p.y };

              if (this.position.x >= 0 && this.position.y >= 0) {
                //第一象限，坐标显示在第三象限
                graphPos.position.set(g.x - this.ww * 10, g.y + this.ww);
              } else if (this.position.x > 0 && this.position.y < 0) {
                //第二象限，坐标显示在第四象限
                graphPos.position.set(g.x - this.ww * 10, g.y - this.ww * 2.5);
              } else if (this.position.x < 0 && this.position.y < 0) {
                //第三象限，坐标显示在第一象限
                graphPos.position.set(g.x + this.ww, g.y - this.ww * 2.5);
              } else if (this.position.x < 0 && this.position.y > 0) {
                //第四象限，坐标显示在第二象限
                graphPos.position.set(g.x + this.ww, g.y + this.ww);
              }
              console.log({ x: -1 * p.y, y: p.x }, "旋转0°的坐标");
            }
            //90度
            else if (this.waferAngle == 90) {
              let p = this.translatePos({ x: g.x / this.ww, y: g.y / this.hh });
              this.position = { x: p.y, y: p.x };

              if (this.position.x >= 0 && this.position.y >= 0) {
                //第一象限，坐标显示在第三象限
                graphPos.position.set(g.x + this.ww, g.y + this.ww * 11);
              } else if (this.position.x > 0 && this.position.y < 0) {
                //第二象限，坐标显示在第四象限
                graphPos.position.set(g.x - this.ww * 2.5, g.y + this.ww * 11);
              } else if (this.position.x < 0 && this.position.y < 0) {
                //第三象限，坐标显示在第一象限
                graphPos.position.set(g.x - this.ww * 2.5, g.y);
              } else if (this.position.x < 0 && this.position.y > 0) {
                //第四象限，坐标显示在第二象限
                graphPos.position.set(g.x + this.ww, g.y);
              }
              console.log({ x: p.y, y: p.x }, "旋转90°的坐标");
            }
            //180度
            else if (this.waferAngle == 180) {
              let p = this.translatePos({ x: g.x / this.ww, y: g.y / this.hh });
              this.position = { x: p.x, y: p.y * -1 };

              if (this.position.x >= 0 && this.position.y >= 0) {
                //第一象限，坐标显示在第三象限
                graphPos.position.set(g.x + this.ww * 11, g.y);
              } else if (this.position.x > 0 && this.position.y < 0) {
                //第二象限，坐标显示在第四象限
                graphPos.position.set(g.x + this.ww * 11, g.y + this.ww * 3.5);
              } else if (this.position.x < 0 && this.position.y < 0) {
                //第三象限，坐标显示在第一象限
                graphPos.position.set(g.x, g.y + this.ww * 3.5);
              } else if (this.position.x < 0 && this.position.y > 0) {
                //第四象限，坐标显示在第二象限
                graphPos.position.set(g.x, g.y);
              }

              console.log({ x: p.x, y: p.y * -1 }, "旋转180°的坐标");
            }
            //270度
            else if (this.waferAngle == 270) {
              let p = this.translatePos({ x: g.x / this.ww, y: g.y / this.hh });
              this.position = { x: -1 * p.y, y: p.x * -1 };
              if (this.position.x >= 0 && this.position.y >= 0) {
                //第一象限，坐标显示在第三象限
                graphPos.position.set(g.x, g.y - this.ww * 10);
              } else if (this.position.x > 0 && this.position.y < 0) {
                //第二象限，坐标显示在第四象限
                graphPos.position.set(g.x + this.ww * 3.5, g.y - this.ww * 10);
              } else if (this.position.x < 0 && this.position.y < 0) {
                //第三象限，坐标显示在第一象限
                graphPos.position.set(g.x + this.ww * 3.5, g.y + this.ww);
              } else if (this.position.x < 0 && this.position.y > 0) {
                //第四象限，坐标显示在第二象限
                graphPos.position.set(g.x, g.y + this.hh);
              }

              console.log({ x: -1 * p.y, y: p.x * -1 }, "旋转270°的坐标");
            }
            this.content =
              "x:" + this.position.x + "," + "y:" + this.position.y;
            // message.rotation = this.angle * (Math.PI / 180);

            message.text = " " + this.content;

            graphPos.addChild(message);
            //传给父组件的value中，逗号后面要加一个空格 不然wafer图点击后追溯不到基板的坐标
            this.$emit("position", {
              x: this.position.x,
              y: this.position.y,
              value: `${g.x / this.ww}, ${g.y / this.ww}`,
            });
          });
          if (this.isEdit) {
            g.interactive = true;
            g.buttonMode = true;
            g.OtherData = {
              WaferX: x,
              WaferY: y,
              targetCode: null,
            };
            g.on("click", this.handlePointClick.bind(event, g));
          }
          container.addChild(sprite);
        }
      }
      if (this.isTrace) {
        container.addChild(graphics);
      }
      if (this.isCorss) {
        container.addChild(lineX);
        container.addChild(lineY);
        container.addChild(graphPos);
      }

      //设置container转轴的中心和画布的中心重合
      container.pivot.x = math.divide(container.width, 2);
      container.pivot.y = math.divide(container.height, 2);

      //旋转
      container.rotation = this.waferAngle * (Math.PI / 180);

      container3.width = container.width;
      container3.height = container.height;

      const lw = container.width;
      const lh = container.height; //lineX线

      lineX.lineStyle(2, 0x0000ff, 1);
      lineX.moveTo(0, 0);
      lineX.lineTo(lw, 0);
      lineX.x = 0;
      lineX.y = 0; //lineY线
      lineX.visible = false;

      lineY.lineStyle(2, 0x0000ff, 1);
      lineY.moveTo(0, 0);
      lineY.lineTo(0, lh);
      lineY.x = 0;
      lineY.y = 0;
      lineY.visible = false;
      //#region

      // //拖动事件
      // container.interactive=true;
      // container.on('pointerdown', onDragStart, container);
      // let startDragPointX=null;
      // let startDragPointY=null;
      // let dragTarget = null;
      // this.app.stage.interactive = true;
      // this.app.stage.hitArea = this.app.screen;
      // this.app.stage.on('pointerup', onDragEnd);
      // this.app.stage.on('pointerupoutside', onDragEnd);
      // let app=this.app;
      // //X边界留10个方格
      // let halfX=container.width/2
      // //y边界留10个方格
      // let halfY=container.height/2;

      // //拖动中
      // function onDragMove(event) {
      //   if(dragTarget)
      //   {
      //     let moveDragPoint=event.data.global;
      //     if(moveDragPoint&&startDragPointX&&startDragPointY)
      //     {
      //       let diffX=moveDragPoint.x-startDragPointX;
      //       let diffY=moveDragPoint.y-startDragPointY;
      //       //限制X轴和Y轴边界
      //       if(container.x-diffX<=-halfX||container.x-diffX>=halfX)
      //       {
      //         return;
      //       }
      //       if(container.y-diffY<=-halfY||container.y-diffY>=halfY)
      //       {
      //         return;
      //       }
      //       container.x-=diffX;
      //       container.y-=diffY;
      //       console.log(moveDragPoint.x-startDragPointX,moveDragPoint.y-startDragPointY,container.x,container.y);

      //     }
      //   }

      // }
      // //开始拖动
      // function onDragStart(event) {
      //     //获取开始位置
      //     startDragPointX =event.data.global.x;
      //     startDragPointY=event.data.global.y;
      //     this.alpha = 0.5;
      //     dragTarget=this;
      //     app.stage.on('pointermove', onDragMove);
      // }
      // //拖动结束
      // function onDragEnd() {
      //     if (dragTarget) {
      //         app.stage.off('pointermove', onDragMove);
      //         dragTarget.alpha = 1;
      //         dragTarget = null;
      //     }
      // }
      //#endregion
    },
    showSelectBin(val) {
      this.selectedGrades = [];
      this.selectedGrades.push(val);
    },
    RemoveChild() {
      console.log("RemoveChild");
      if (
        this.app == null ||
        this.app == undefined ||
        this.app.stage == null ||
        this.app.stage == undefined ||
        this.app.stage.children.length <= 0
      )
        return;
      let container = this.app.stage.getChildAt(0);
      if (container == undefined || container == null) return;
      let removeChilds = container.removeChildren(0, container.children.length);
      removeChilds.forEach((c) => {
        c.destroy({
          children: true,
          texture: true,
          baseTexture: false,
        });
      });
    },

    //传入的是以左上角为原点的坐标，传出的是笛卡尔坐标
    translatePos(p) {
      const upLeftPos = new PIXI.Point(p.x, p.y);
      console.log("处理前", p);
      //wafer的中心点
      const { centerX, centerY } = this.getWaferCenterPoint();
      console.log(centerX, centerY, "centerX");
      let X = (upLeftPos.x - centerX) * -1;
      let Y = (upLeftPos.y - centerY) * -1;
      if (this.column % 2 == 0 && upLeftPos.x >= centerX) {
        //列为偶数，x=0的坐标 不在基板块上，在两个基板块之间
        X = (upLeftPos.x - centerX + 1) * -1;
      }
      if (this.row % 2 == 0 && upLeftPos.y >= centerY) {
        //列为偶数，y=0的坐标 不在基板块上，在两个基板块之间
        Y = (upLeftPos.y - centerY + 1) * -1;
      }
      return {
        x: X,
        y: Y,
      };
    },
    //设置Die位置显示
    setDiePositionShow(x, y) {
      let graph = this.app.stage.getChildByName("showBinGraph", true);
      if (graph) {
        let p = null;
        if (this.waferAngle == 0) {
          //旋转0度，x数据乘以-1要恢复回去，乘以-1
          x = x * -1;
          console.log({ x, y }, "旋转0°的坐标");
          p = this.restorePos({ x, y });
          console.log(p, "旋转0°的坐标");
          console.log({ x: -1 * p.y, y: p.x }, "旋转0°的坐标");
        } else if (this.waferAngle == 90) {
          //旋转90度，x数据和y数据互换，并且x,y数据都要恢复回去
          p = this.restorePos({ y, x });
          console.log({ x: p.y, y: p.x }, "旋转90°的坐标");
        } else if (this.waferAngle == 180) {
          //旋转180度，x数据不变，y数据要恢复回去，乘以-1
          y = y * -1;
          p = this.restorePos({ x, y });
          console.log({ x: p.x, y: p.y * -1 }, "旋转180°的坐标");
        } else if (this.waferAngle == 270) {
          //旋转270度，x数据和y数据互换，并且x,y数据都要恢复回去，乘以-1
          const z = x;
          x = y * -1;
          y = z * -1;
          p = this.restorePos({ x, y });

          console.log({ x: -1 * p.y, y: p.x * -1 }, "旋转270°的坐标");
        }
        graph.position.set(p.x * this.ww, p.y * this.hh);
      }
    },
    //预览行列显示
    setPrePositionShow(row, column) {
      let graph = this.app.stage.getChildByName("showBinGraph", true);
      if (graph) {
        //通过行计算x,y坐标
        let x = (row - 1) * this.ww;
        let y = (column - 1) * this.hh;
        graph.position.set(x, y);
      }
    },
    //还原坐标
    restorePos(p) {
      const upLeftPos = new PIXI.Point(p.x, p.y);
      //wafer的中心点
      const { centerX, centerY } = this.getWaferCenterPoint();
      console.log(centerX, centerY, "centerX");
      let X = -upLeftPos.x + centerX;
      let Y = -upLeftPos.y + centerY;
      if (this.column % 2 == 0 && upLeftPos.x >= centerX) {
        //列为偶数，x=0的坐标 不在基板块上，在两个基板块之间
        X = -upLeftPos.x + centerX - 1;
      }
      if (this.row % 2 == 0 && upLeftPos.y >= centerY) {
        //列为偶数，y=0的坐标 不在基板块上，在两个基板块之间
        Y = -upLeftPos.y + centerY - 1;
      }
      return {
        x: X,
        y: Y,
      };
    },
    //获取wafer中心点
    getWaferCenterPoint() {
      //wafer的中心点
      const centerX =
        this.column % 2 === 1 ? (this.column + 1) / 2 - 1 : this.column / 2;
      const centerY =
        this.row % 2 === 1 ? (this.row + 1) / 2 - 1 : this.row / 2;
      return {
        centerX,
        centerY,
      };
    },
    //滚动事件
    wheelEvent(event) {
      const step = event.deltaY > 0 ? 0.1 : -0.1;
      if (this.app.stage.scale.x + step >= 0.1) {
        this.app.stage.scale.x += step;
        this.app.stage.scale.y += step;
      }
    },
    exportWaferData() {
      let Row = this.wafermapdata.row;
      let Col = this.wafermapdata.column;
      let oldSoureText = this.wafermapdata.sourceText.split("");
      let BeforeBIN_LIST = [];
      //将行和列 处置成单数处理
      if (Col > Row && Col % 2 === 0) {
        let temp_BinList = [];
        for (let i = 0; i < Row * Col; i++) {
          temp_BinList.push(oldSoureText[i]);
          if ((i + 1) % Col === 0) {
            temp_BinList.push("*");
          }
        }
        Col += 1;
        oldSoureText = temp_BinList;
      } else if (Row > Col && Row % 2 === 0) {
        for (let i = 0; i < Col; i++) {
          oldSoureText.push("*");
        }
        Row += 1;
      }

      //将行和列 处置成相等处理
      if (Row < Col) {
        let beforeTotal = Math.floor((Col - Row) / 2);
        let afterTotal = Math.ceil((Col - Row) / 2);
        for (let x = 0; x < Col * beforeTotal; x++) {
          BeforeBIN_LIST.push("*");
        }
        oldSoureText = [...BeforeBIN_LIST, ...oldSoureText];
        for (let x = 0; x < Col * afterTotal; x++) {
          oldSoureText.push("*");
        }
        Row = Col;
      } else if (Col < Row) {
        let temp_BinList = [];
        let beforeTotal = Math.floor((Row - Col) / 2);
        let afterTotal = Math.ceil((Row - Col) / 2);
        for (let i = 0; i < Row * Col; i++) {
          if (i % Col === 0) {
            for (let j = 0; j < beforeTotal; j++) {
              temp_BinList.push("*");
            }
          }
          temp_BinList.push(oldSoureText[i]);
          if ((i + 1) % Col === 0) {
            for (let j = 0; j < afterTotal; j++) {
              temp_BinList.push("*");
            }
          }
        }
        oldSoureText = temp_BinList;
        Col = Row;
      }
      //坐标从0开始 所以中心点要-1
      const centerX = (Col % 2 === 1 ? (Col + 1) / 2 : Col / 2) - 1;
      const centerY = (Row % 2 === 1 ? (Row + 1) / 2 : Row / 2) - 1;
      var exportBIN_LIST = [];

      for (let y = 0; y < Row; y++) {
        for (let x = 0; x < Col; x++) {
          const Index = y * Col + x;
          const newOrign = this.CalcRotate(x, y, centerX, centerY, this.angle);
          const newIndex = newOrign.y * Col + newOrign.x;
          exportBIN_LIST[newIndex] = oldSoureText[Index];
        }
      }
      if (this.angle === 90 || this.angle === 270) {
        Row = this.wafermapdata.column;
        Col = this.wafermapdata.row;
      } else {
        Row = this.wafermapdata.row;
        Col = this.wafermapdata.column;
      }
      let newBIN_LIST = exportBIN_LIST.join("").replaceAll("*", "").split("");
      let exportnBIN_LIST = this.getExportMapData(newBIN_LIST, Row, Col);
      const exportWaferData = {
        BIN_LIST: exportnBIN_LIST,
        row: Row,
        column: Col,
        fnloc: this.angle,
      };
      console.log(exportWaferData, "TM6A75.00-10");
      this.$emit("handleRotateOutShow", exportWaferData);
    },
    //根据x1,y1 x2,y2, 角度deg 返回坐标 x,y
    CalcRotate(x1, y1, x2, y2, deg) {
      let x =
        (x1 - x2) * Math.cos((deg * Math.PI) / 180).toFixed(12) -
        (y1 - y2) * Math.sin((deg * Math.PI) / 180).toFixed(4) +
        x2;
      let y =
        (y1 - y2) * Math.cos((deg * Math.PI) / 180).toFixed(12) +
        (x1 - x2) * Math.sin((deg * Math.PI) / 180).toFixed(4) +
        y2;
      return { x, y };
    },
    //将图的数据包装成导出的数据 加换行
    getExportMapData(BIN_LIST, Row, Col) {
      //在每行的结尾加入\r\n
      let newBIN_LIST = "";
      for (let i = 0; i < Row * Col; i++) {
        newBIN_LIST += BIN_LIST[i];
        if ((i + 1) % Col === 0) {
          newBIN_LIST += "\n";
        }
      }
      return newBIN_LIST;
    },
    //销毁APP
    destoryApp() {
      if (this.app && this.app.renderer) {
        try {
          // console.log('销毁的上下文ID：'+this.app.renderer.CONTEXT_UID);
          this.app.stop();
          this.app.destroy(true);
          //手动销毁WebGL contexts
          // this.app.renderer.context.gl
          //   .getExtension("WEBGL_lose_context")
          //   .loseContext();
        } finally {
          //尝试销毁
        }
      }
    },
    handlePointClick(target) {
      console.log(this);
      this.PointClick(target);
    },
  },
  mounted: function () {
    this.initPixi();
  },
  beforeDestroy() {
    console.log("组件即将被销毁");
    this.destoryApp();
    console.log("wafermap closed");
    //let t = this.app.stage.removeChildAt(0);
  },
};
</script>

<style scoped></style>
