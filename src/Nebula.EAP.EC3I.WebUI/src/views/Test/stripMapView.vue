<template>
    <div id="app">
        <div id = "pixi" style="z-index:-1;"></div>
    </div>
</template>

<script>
    import * as PIXI from "pixi.js"
    export default {
        name: "stripMapView",
        props:{
            cellGrades: {
                type:String
            },
            row:Number,
            column:Number,
            block:Number,
            goodCode:String,
            dummyCode:String
        },
        // data(){
        //     return{
        //         ww:20,//每个格子宽
        //         hh:20,//每个格子高
        //         row:16,//横坐标格子数
        //         column:33,//纵坐标格子数
        //         block:1,
        //         gap:3,//格子间隔
        //         goodCode:"0",
        //         dummyCode:"300",
        //         rejectCode:"R",
        //         nodieCode:"N",
        //         xoutCode:"9",
        //         cellGrades:""
        //     };
        // },
        components:{
        },
        methods:{
            initPixi(){
                let app = new PIXI.Application({ width:800,height:600,backgroundColor: 0xF0F8FF });
                document.getElementById("pixi").appendChild(app.view);

                let container = new PIXI.Container();
                container.x = app.screen.width/2;
                container.y = app.screen.height/2;
                app.stage.addChild(container)   //容器加入舞台

                for(let i=0;i<17;i++){
                    let g = new PIXI.Graphics();
                    g.lineStyle(2, 0xFEEB77, 1);
                    g.beginFill(0xDE3249)
                    g.drawRect((i%5)*50, Math.floor(i/5)*50, 50, 50);//x,y,w,h
                    g.endFill();
                    g.buttonMode = true;
                    g.on('added',onDragStart)
                    function onDragStart(){
                        console.log(g.x+" "+g.y);
                        g.beginFill(0xFF9933);
                    }
                    container.addChild(g)
                }

                // for(var i=0;i<25;i++){
                //     var bunny = PIXI.Sprite.from(logo);
                //     bunny.width=40;//控制精灵大小
                //     bunny.height=40;
                //     bunny.anchor.set(0.5);
                //     bunny.x=(i%5)*40;//控制精灵位置在哪
                //     bunny.y=Math.floor(i/5)*40;
                //     container.addChild(bunny)
                // //注意是加精灵的类实体进去容器，所以精灵要重新建，否则只有一个
                // }

                container.pivot.x = container.width/2;  //使得中心点在容器中点，而不是容器左上角
                container.pivot.y = container.height/2;

                app.ticker.add((function (delta) {
                    // just for fun, let's rotate mr rabbit a little
                    // delta is 1 if running at 100% performance
                    // creates frame-independent transformation
                    //container.rotation += 0.01 * delta;
                }));
            }
        },
        mounted: function() {
            this.initPixi();
        }
    }


</script>

<style scoped>

</style>