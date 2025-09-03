
<template>
  <!-- 新版的waferMap图 -->
  <div style="margin:10px" :id="mapId"></div>
</template>
<script>
import * as PIXI from "pixi.js";
export default {
  name: "WaferMap",
  props: { 
    getApp:Function,
    setApp:Function,
    Model:String,
    PointClick:Function,
    mapId:String,
    WaferMapData: {
      centerX:Number,//中心X
      centerY:Number,//中心Y
      BAD_BIN: String,
      GOOD_BIN: String,
      NULL_BIN: String,
      BIN_LIST: Array,
      rightColor: Number,
      faultColor: Number,
      defaultColor: Number,
      Row: Number, //行数
      Col: Number, //列数
      ww:Number,
      hh:Number,
      gap:Number
    },
    GOOD_BIN:'1',
    NULL_BIN:' '
  },
  data() {
    return {
      //Wafer图的配置
      MapConfig: {
        backgroundColor: 0xcccccc,
      },
    };
  },
  created() {},
  mounted() {
    
    //this.initMap();
  },
  methods: {
    //初始化点阵图
    initMap() {
      
      let app = this.getApp();
      //#region 获取基础数据
      const { Row, Col,GOOD_BIN,centerX,centerY,BAD_BIN,NULL_BIN,BIN_LIST,rightColor,faultColor,defaultColor,ww,hh,gap} =
        this.WaferMapData;
      const {
        backgroundColor,
      } = this.MapConfig;
      //#endregion
      //#region 初始化画布
      if(app!==null){
          app.destroy({children:true,texture:true,baseTexture:true});
      }
      app = new PIXI.Application({
        width: ww * (Col)+20,
        height: hh * (Row)+20,
        antialias: true,
        backgroundColor,
      });
      this.setApp(app);
      document.getElementById(this.mapId).appendChild(app.view);
      //#endregion
      //app.stage.addChild(Container)
      //#region 画方阵
      let RecColor;
      const FailPoint = new PIXI.Graphics();
      //faultColor
      //rightColor
      //defaultColor
      //centerColor
      
      const rightBIN = new PIXI.Graphics();
      const defaultBIN = new PIXI.Graphics();
      
      rightBIN.beginFill(rightColor);
      defaultBIN.beginFill(defaultColor);


      
      rightBIN.drawRect(10, 10, ww - gap, hh - gap);
      defaultBIN.drawRect(10, 10, ww - gap, hh - gap);

      
      rightBIN.endFill();
      defaultBIN.endFill();

      for (let y = 0; y < Row; y++) {
        for (let x = 0; x < Col; x++) {
          //下标计算
          const Index = y * Col + x;
          const Element = BIN_LIST[Index];
          //颜色选择 这里可能要写一个函数
          let flg1 = GOOD_BIN.find(item=>item===Element);
          let flg2 = NULL_BIN.find(item=>item===Element);
          let BIN = null;
          if(flg1){
            RecColor = rightColor;
            BIN = rightBIN.clone();
          }else if(flg2){
            RecColor = defaultColor;
            BIN = defaultBIN.clone();
            if(centerX===x&&centerY===y){
              const Square = new PIXI.Graphics();
              Square.position.set(x * ww, y * hh);
              // Square.beginFill(0x000000);
              Square.drawRect(10, 10, ww - gap, hh - gap);
              Square.endFill();
              app.stage.addChild(Square);
            }
            continue;
          }else{
            const faultBIN = new PIXI.Graphics();
            faultBIN.beginFill(faultColor);
            faultBIN.drawRect(10, 10, ww - gap, hh - gap);
            faultBIN.endFill();
            RecColor = faultColor;
            BIN = faultBIN;
          }
          BIN.position.set(x * ww, y * hh);
          //#endregion

          //#region 事件绑定
          //只有错误点能编辑
          // 
          if( (this.Model==='Edit' || this.Model==='Merge' ) && RecColor===faultColor){
              BIN.interactive = true;
              BIN.buttonMode = true;
              BIN.OtherData =  {
                  OriginColor:RecColor,
                  OriginData:Element,
                  WaferX:x,
                  WaferY:y
              };
              BIN.on('click',this.handlePointClick.bind(event,BIN));
          }
          
          //#endregion
          app.stage.addChild(BIN);
        }
      }
      //#endregion
    },
    //#region 事件处理
    handlePointClick(target){
        this.PointClick(target);
    },
    handlePointMove(){

    }
    //#endregion
  },
  watch: {
    WaferMapData: {
      handler(newValue) {
        if (newValue.BIN_LIST == undefined || newValue.BIN_LIST.lenght === 0) {
          let app = this.getApp();
          if(app!==null){
            app.destroy({children:true,texture:true,baseTexture:true});
            this.setApp(null);
          }
          return;
        }
        this.initMap();
      },
      deep: true,
      immediate: false,
    },
  },
};
</script>

<style>
</style>