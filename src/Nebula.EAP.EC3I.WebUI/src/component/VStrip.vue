<template>
    <div>
        <div :id="id" @contextmenu.prevent @keypress.ctrl="pressCtrl" @click.ctrl="ctrlFunction"
            @click.right="rightClick" @dblclick="dblClick" @mousedown.left="handlemouseDown"
            @mouseup.left="handlemouseUp"></div>
        <div id="rectangular"></div>
    </div>
</template>

<script>
import * as PIXI from "pixi.js";

export default {
    props: {
        id: {
            type: String,
            default: "strip",
        },
        interactive: Boolean,
        buttonMode: Boolean,
        ww: Number,
        gap: Number,
        isTrace: Boolean,
        isCorss:Boolean,                  //是否显示十字架
        stripmapdata: {
            stripid: String,
            cellGrades: String,
            row: Number,
            column: Number,
            block: Number,
            goodCode: String,
            dummyCode: String,
            colormapping: Object,
        },
        isShowLoacation: Boolean, //显示坐标
        origin: String, //坐标原点
        isOffSetOne: Boolean, //是否从1开始
        isNew: {
            //是否生成新基板
            type: Boolean,
            default: false,
        },
    },
    data() {
        return {
            app: undefined,
            rejectCode: "R",
            nodieCode: "N",
            xoutCode: "9",
            modifiedGrades: "",
            dicGrades: {},
            dicOriGrades: {},
            dicImgToLocation: {},
            dicLocationToImg: {},
            selectedGrades: [],
            selectedGrade: "",
            isSelected: false,
            defectcodeColor: {},
            cellGrades: "",
            row: 0,
            column: 0,
            block: 0,
            goodCode: "",
            dummyCode: "",
            dicLocation: {}, //坐标集合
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
            appOject: null,
            lineX:undefined,
            lineY:undefined,
        };
    },
    watch: {
        stripmapdata: {
            handler(newValue, oldValue) {
                if (this.cellGrades == undefined) return;
                this.cellGrades = newValue.cellGrades;
                this.row = newValue.row;
                this.column = newValue.column;
                this.block = newValue.block;
                this.goodCode = newValue.goodCode;
                this.dummyCode = newValue.dummyCode;
                (this.dicGrades = {}),
                    (this.dicOriGrades = {}),
                    (this.dicImgToLocation = {}),
                    (this.dicLocationToImg = {}),
                    (this.selectedGrades = []);
                this.defectcodeColor = {};
                this.dicLocation = {};
                for (let key in newValue.colormapping) {
                    this.$set(
                        this.defectcodeColor,
                        key,
                        "0x" + newValue.colormapping[key]
                    );
                }
                this.initPixi();
            },
            deep: true,
            immediate: true,
        },
    },
    methods: {
        printCanvas() {
            const image = this.app.renderer.plugins.extract.image(this.app.stage);

            image.onload = () => {
                const canvasElement = document.createElement("canvas");
                const ctx = canvasElement.getContext("2d");
                canvasElement.width = this.app.screen.width;
                canvasElement.height = this.app.screen.height;
                ctx.drawImage(
                    image,
                    -1,
                    -2,
                    this.app.screen.width,
                    this.app.screen.height,
                    0,
                    0,
                    this.app.screen.width,
                    this.app.screen.height
                );
                const data = canvasElement.toDataURL("image/jpeg");

                var newWindow = window.open();
                newWindow.document.write('<img src="' + data + '"/>');
                setTimeout(() => {
                    newWindow.print();
                }, 1000);
            };
        },

        ctrlFunction(e) {
            console.log("press ctrl");
        },
        //鼠标右键点击取消单元格选中状态
        rightClick(e) {
            this.selectedGrades = [];
            this.refreshSelect();
        },
        pressCtrl() {
            console.log("pressCtrl");
        },
        dblClick() {
            if (this.isSelected) {
                if (this.selectedGrades.indexOf(this.selectedGrade) > -1) {
                    this.selectedGrades.splice(
                        this.selectedGrades.indexOf(this.selectedGrade),
                        1
                    );
                }
                this.selectedGrade = "";
                this.refreshSelect();
            }
            this.isSelected = false;
        },
        handlemouseDown(event) {
            this.start_x = event.clientX;
            this.start_y = event.clientY;
            let that = this;
            document.onmousemove = function (event) {
                let end_x = event.clientX;
                let end_y = event.clientY;
                let divElement = document.getElementById("rectangular");
                divElement.style.display = "block";
                divElement.className = "rectangular";
                //从左往右，
                //画矩形
                if (that.start_x < end_x) {
                    divElement.style.width = end_x - that.start_x + "px";
                    divElement.style.height =
                        that.start_y > end_y > 0
                            ? that.start_y - end_y
                            : end_y - that.start_y + "px";
                    divElement.style.left = that.start_x + "px";
                    divElement.style.right = end_x + "px";
                    //从下往上
                    if (that.start_y > end_y) {
                        divElement.style.top = end_y + "px";
                        divElement.style.bottom = that.start_y + "px";
                    } else {
                        divElement.style.top = that.start_y + "px";
                        divElement.style.bottom = end_y + "px";
                    }
                } else {
                    divElement.style.width = that.start_x - end_x + "px";
                    divElement.style.height =
                        that.start_y > end_y > 0
                            ? that.start_y - end_y
                            : end_y - that.start_y + "px";
                    divElement.style.left = end_x + "px";
                    divElement.style.right = that.start_x + "px";
                    //从下往上
                    if (that.start_y > end_y) {
                        divElement.style.top = end_y + "px";
                        divElement.style.bottom = that.start_y + "px";
                    } else {
                        divElement.style.top = that.start_y + "px";
                        divElement.style.bottom = end_y + "px";
                    }
                }
            };
            document.onmouseup = function () {
                //禁用鼠标移动时间
                document.onmousemove = function () {
                    return false;
                };
                //移动样式清空
                let divElement = document.getElementById("rectangular");
                divElement.style.display = "none";
            };
        },
        handlemouseUp(event) {
            const _this = this;
            this.end_x = event.clientX;
            this.end_y = event.clientY;
            let stripmap = document.getElementById(_this.id);
            let startX =
                Math.min(this.end_x, this.start_x) -
                stripmap.getBoundingClientRect().left;
            let endX =
                Math.max(this.end_x, this.start_x) -
                stripmap.getBoundingClientRect().left -
                this.ww;
            let starty =
                Math.min(this.end_y, this.start_y) -
                stripmap.getBoundingClientRect().top;
            let endy =
                Math.max(this.end_y, this.start_y) -
                stripmap.getBoundingClientRect().top -
                this.ww;

            this.$utils.toArray(this.bins).forEach((bin) => {
                if (
                    bin.LOCX > startX &&
                    bin.LOCX < endX &&
                    bin.LOCY > starty &&
                    bin.LOCY < endy
                ) {
                    _this.selectedGrades.push(bin.x + "," + bin.y);
                }
            });
            this.refreshSelect();
        },
        initPixi() {
            this.bins = [];
            this.RemoveChild();
            if (this.cellGrades == undefined) return;
            let grades = this.cellGrades.split(",");
            let appwidth = this.ww * (this.column * this.block + this.block + 1);
            let appheight = this.ww * (this.row + 1);
            if (this.isShowLoacation) {
                appwidth = appwidth + this.ww * 2;
                appheight = appheight + this.ww * 2;
            }
            if (this.cellGrades.length == 0) {
                appwidth = 0;
                appheight = 0;
                return;
            }
            this.app = new PIXI.Application({
                width: appwidth,
                height: appheight,
                backgroundColor: 0xcccccc,
                antialias: true,
            });
            // console.log('创建的context_uid：'+this.app.renderer.CONTEXT_UID+'宽度：'+appwidth+',ww:'+this.ww+',row:'+this.row+',column:'+this.column+',block:'+this.block);

            this.app.renderer.view.style.display = "block";
            this.app.renderer.autoResize = true;
            this.app.renderer.backgroundColor = 0x061639;
            //this.app.renderer.view.style.position='absolute';
            this.app.renderer.resize(appwidth, appheight);
            const _this = this;
            let divElement = document.getElementById(_this.id);
            if (divElement == null || divElement == undefined) return;
            var childs = divElement.childNodes;
            for (var i = childs.length - 1; i >= 0; i--) {
                divElement.removeChild(childs[i]);
            }

            divElement.appendChild(this.app.view);
            let container = new PIXI.Container();
            container.x = this.app.screen.width / 2;
            container.y = this.app.screen.height / 2;
            container.name = _this.id;
            this.app.stage.addChild(container); //容器加入舞台
            this.app.renderer.render(this.app.stage);
            if (this.cellGrades.length == 0) return;
            this.dicLocation = {};
            //Strip CellGrades集合
            for (let y = 0; y < this.row; y++) {
                for (let x = 0; x < this.column * this.block; x++) {
                    let blockGap = Math.floor(x / this.column);
                    let index = y * this.column * this.block + x;
                    let gradeX =
                        ((index % (this.column * this.block)) + blockGap) * this.ww;
                    let gradeY = Math.floor(index / (this.column * this.block)) * this.ww;
                    if (this.isShowLoacation) {
                        gradeX = gradeX + this.ww;
                        gradeY = gradeY + this.ww;
                    }
                    this.$set(this.dicImgToLocation, x + "," + y, gradeX + "," + gradeY);
                    this.$set(this.dicLocationToImg, gradeX + "," + gradeY, x + "," + y);
                    this.$set(this.dicGrades, x + "," + y, grades[index]);
                    this.$set(this.dicOriGrades, x + "," + y, grades[index]);
                }
            }

            //构建底部网格
            for (let key in this.dicImgToLocation) {
                let g = new PIXI.Graphics();
                let codeColor;
                if (this.defectcodeColor[this.dicGrades[key]] == undefined) {
                    codeColor = 0x000000;
                } else codeColor = this.defectcodeColor[this.dicGrades[key]];

                g.lineStyle(1, 0xcccccc, 1);
                g.beginFill(codeColor);
                g.interactive = this.interactive; //响应交互
                //g.buttonMode=true;  //鼠标变手型
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                g.endFill();
                g.position.set(
                    Number(this.dicImgToLocation[key].split(",")[0]),
                    Number(this.dicImgToLocation[key].split(",")[1])
                );
                g.on("click", onDragEnd).on("mouseover", onDragOver);
                function onDragEnd() {
                    _this.isSelected = true;
                    _this.selectedGrade = _this.dicLocationToImg[this.x + "," + this.y];
                    if (
                        _this.selectedGrades.indexOf(
                            _this.dicLocationToImg[this.x + "," + this.y]
                        ) < 0
                    ) {
                        _this.selectedGrades.push(
                            _this.dicLocationToImg[this.x + "," + this.y]
                        );
                    }
                    let val = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isTrace) {
                        _this.$emit("HandleTrace", val);
                    }
                    _this.refreshSelect();
                }
                function onDragOver() {
                    var mousePoint = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isOffSetOne)
                        mousePoint =
                            (Number(mousePoint.split(",")[0]) + 1).toString() +
                            "," +
                            (Number(mousePoint.split(",")[1]) + 1).toString();
                    _this.$emit("HandleMouseOver", mousePoint);
                }
                container.addChild(g);
            }
            container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            container.pivot.y = container.height / 2;

            //画线
            let line = new PIXI.Graphics();
            line.lineStyle(5, 0xffcc00, 1);
            let lineXAppend = this.isShowLoacation ? this.ww + this.ww / 2 : 0;
            line.moveTo(
                this.ww + lineXAppend,
                (this.ww + this.gap) * (this.row + 2) + lineXAppend
            );
            line.lineTo(
                this.ww * (this.column * this.block + this.block) + lineXAppend,
                (this.ww + this.gap) * (this.row + 2) + lineXAppend
            );
            //line.position.set(32,32);
            this.app.stage.addChild(line);

            for (let y = 0; y < this.row; y++) {
                for (let x = 0; x < this.column * this.block; x++) {
                    let child = container.getChildAt(x + y * this.column * this.block);
                    this.bins.push({
                        x: x,
                        y: y,
                        LOCX: child.getGlobalPosition().x,
                        LOCY: child.getGlobalPosition().y,
                    });
                }
            }
            //坐标集合
            if (this.isShowLoacation) {
                for (let y = 0; y < this.row; y++) {
                    this.$set(
                        this.dicLocation,
                        0 + "," + (y + 1) * this.ww,
                        this.isOffSetOne ? (y + 1).toString() : y.toString()
                    );
                }

                for (let x = 0; x < this.column * this.block; x++) {
                    let blockGap = Math.floor(x / this.column);
                    this.$set(
                        this.dicLocation,
                        (x + blockGap + 1) * this.ww + "," + 0,
                        this.isOffSetOne ? (x + 1).toString() : x.toString()
                    );
                }
                //构建坐标系
                for (let key in this.dicLocation) {
                    let g = new PIXI.Text(this.dicLocation[key], this.style);
                    g.x = Number(key.split(",")[0]);
                    g.y = Number(key.split(",")[1]);
                    container.addChild(g);

                    let re = new PIXI.Graphics();
                    re.lineStyle(1, 0x000000, 1);
                    re.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                    re.endFill();
                    re.position.set(Number(key.split(",")[0]), Number(key.split(",")[1]));
                    container.addChild(re);
                }
            }
            this.appOject = this.app;
        },
        refreshPixi() {
            this.RemoveChild();
            const _this = this;
            /*                this.app.stage.removeChildAt(0);
                                  let container = new PIXI.Container();
                                  container.x = this.app.screen.width/2;
                                  container.y = this.app.screen.height/2;
                                  this.app.stage.addChild(container) //容器加入舞台*/
            let container = this.app.stage.getChildByName(_this.id);
            //构建底部网格
            for (let key in this.dicImgToLocation) {
                let g = new PIXI.Graphics();
                let codeColor;
                if (this.defectcodeColor[this.dicGrades[key]] == undefined) {
                    codeColor = 0x000000;
                } else codeColor = this.defectcodeColor[this.dicGrades[key]];

                g.lineStyle(1, 0xcccccc, 1);
                g.beginFill(codeColor);
                g.interactive = this.interactive;
                //g.buttonMode=true;
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                g.endFill();
                g.position.set(
                    this.dicImgToLocation[key].split(",")[0],
                    this.dicImgToLocation[key].split(",")[1]
                );
                g.on("click", onDragEnd).on("mouseover", onDragOver);
                function onDragEnd() {
                    _this.isSelected = true;
                    _this.selectedGrade = _this.dicLocationToImg[this.x + "," + this.y];
                    if (
                        _this.selectedGrades.indexOf(
                            _this.dicLocationToImg[this.x + "," + this.y]
                        ) < 0
                    ) {
                        _this.selectedGrades.push(
                            _this.dicLocationToImg[this.x + "," + this.y]
                        );
                    }
                    let val = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isTrace) {
                        _this.$emit("HandleTrace", val);
                    }
                    _this.refreshSelect();
                }
                function onDragOver() {
                    var mousePoint = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isOffSetOne)
                        mousePoint =
                            (Number(mousePoint.split(",")[0]) + 1).toString() +
                            "," +
                            (Number(mousePoint.split(",")[1]) + 1).toString();
                    _this.$emit("HandleMouseOver", mousePoint);
                }
                container.addChild(g);
            }

            container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            container.pivot.y = container.height / 2;
            //画线
            let line = new PIXI.Graphics();
            line.lineStyle(5, 0xffcc00, 1);
            let lineXAppend = this.isShowLoacation ? this.ww + this.ww / 2 : 0;
            line.moveTo(
                this.ww + lineXAppend,
                (this.ww + this.gap) * (this.row + 2) + lineXAppend
            );
            line.lineTo(
                this.ww * (this.column * this.block + this.block) + lineXAppend,
                (this.ww + this.gap) * (this.row + 2) + lineXAppend
            );
            this.app.stage.addChild(line);

            if (this.isShowLoacation) {
                //构建坐标系
                for (let key in this.dicLocation) {
                    let g = new PIXI.Text(this.dicLocation[key], this.style);
                    g.x = Number(key.split(",")[0]);
                    g.y = Number(key.split(",")[1]);
                    container.addChild(g);

                    let re = new PIXI.Graphics();
                    re.lineStyle(1, 0x000000, 1);
                    re.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                    re.endFill();
                    re.position.set(Number(key.split(",")[0]), Number(key.split(",")[1]));
                    container.addChild(re);
                }
            }
        },
        refreshSelect() {
            this.RemoveChild();
            
            const _this = this;
            /*                this.app.stage.removeChildAt(0);
                                  let container = new PIXI.Container();
                                  container.x = this.app.screen.width/2;
                                  container.y = this.app.screen.height/2;
                                  this.app.stage.addChild(container) //容器加入舞台*/
            let container = this.app.stage.getChildByName(_this.id);
            //十字架坐标
            this.lineX = new PIXI.Graphics();

            //LineY 线
            this.lineY = new PIXI.Graphics();

            let linePositionX=0;
            let linePositionY=0;
                
            //构建底部网格
            for (let key in this.dicImgToLocation) {
                let g = new PIXI.Graphics();
                let linColor;
                let codeColor;
                if (_this.selectedGrades.indexOf(key) > -1) {
                    linColor = "0x0000FF";
                    codeColor = "0xffffff";
                    if(this.selectedGrade==key)
                    {
                        //十字架 +4
                        linePositionX=parseFloat(this.dicImgToLocation[key].split(",")[1])  + this.ww / 2;
                        linePositionY=parseFloat(this.dicImgToLocation[key].split(",")[0])  + this.ww / 2;
                    }
                } else {
                    linColor = 0xcccccc;
                    if (this.defectcodeColor[this.dicGrades[key]] == undefined) {
                        codeColor = 0x000000;
                    } else codeColor = this.defectcodeColor[this.dicGrades[key]];
                }
                //console.log(_this.selectedGrades.indexOf(key));
                g.lineStyle(1, linColor, 1);
                g.beginFill(codeColor);
                g.interactive = this.interactive;
                //g.buttonMode=true;
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                g.endFill();
                g.position.set(
                    this.dicImgToLocation[key].split(",")[0],
                    this.dicImgToLocation[key].split(",")[1]
                );
                g.on("click", onDragEnd).on("mouseover", onDragOver);
                function onDragEnd() {
                    _this.isSelected = true;
                    _this.selectedGrade = _this.dicLocationToImg[this.x + "," + this.y];
                    if (
                        _this.selectedGrades.indexOf(
                            _this.dicLocationToImg[this.x + "," + this.y]
                        ) < 0
                    ) {
                        _this.selectedGrades.push(
                            _this.dicLocationToImg[this.x + "," + this.y]
                        );
                    }
                    let val = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isTrace) {
                        _this.$emit("HandleTrace", val);
                    }
                    _this.refreshSelect();
                }
                function onDragOver() {
                    var mousePoint = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isOffSetOne)
                        mousePoint =
                            (Number(mousePoint.split(",")[0]) + 1).toString() +
                            "," +
                            (Number(mousePoint.split(",")[1]) + 1).toString();
                    _this.$emit("HandleMouseOver", mousePoint);
                }
                container.addChild(g);
            }

            container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            container.pivot.y = container.height / 2;

            //lineX线
                  this.lineX.lineStyle(2, 0x0000FF, 1);
                  this.lineX.moveTo(0, 0);
                  this.lineX.lineTo(container.width, 0);
                  this.lineX.x = 0;
                  this.lineX.y = 0;

                  //lineY线
                  this.lineY.lineStyle(2, 0x0000FF, 1);
                  this.lineY.moveTo(0, 0);
                  this.lineY.lineTo(0, container.height);
                  this.lineY.x = 0;
                  this.lineY.y = 0;
            if(this.isCorss)
            {
                this.lineX.position.set(0,linePositionX);
                this.lineY.position.set(linePositionY,0);
                container.addChild(this.lineX);
                container.addChild(this.lineY);
                
            }
            //画线
            let line = new PIXI.Graphics();
            line.lineStyle(5, 0xffcc00, 1);
            let lineXAppend = this.isShowLoacation ? this.ww + this.ww / 2 : 0;
            line.moveTo(
                this.ww + lineXAppend,
                (this.ww + this.gap) * (this.row + 2) + lineXAppend
            );
            line.lineTo(
                this.ww * (this.column * this.block + this.block) + lineXAppend,
                (this.ww + this.gap) * (this.row + 2) + lineXAppend
            );
            this.app.stage.addChild(line);

            if (this.isShowLoacation) {
                //构建坐标系
                for (let key in this.dicLocation) {
                    let g = new PIXI.Text(this.dicLocation[key], this.style);
                    g.x = Number(key.split(",")[0]);
                    g.y = Number(key.split(",")[1]);
                    container.addChild(g);

                    let re = new PIXI.Graphics();
                    re.lineStyle(1, 0x000000, 1);
                    re.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                    re.endFill();
                    re.position.set(Number(key.split(",")[0]), Number(key.split(",")[1]));
                    container.addChild(re);
                }
            }
        },
        ConfigUpdate(val) {

            //OP手动坏品时候插入报警数据
            if (val == "R") {
                //将Reject的基板块位置传给父组件
                this.$emit("HandleManualAlarmList", this.selectedGrades);
            }
            if (this.selectedGrades.length > 0) {
                for (let i = 0; i < this.selectedGrades.length; i++) {
                    this.dicGrades[
                        this.selectedGrades[i].split(",")[0] +
                        "," +
                        this.selectedGrades[i].split(",")[1]
                    ] = val;

                }

                this.selectedGrades = [];
                this.refreshPixi();
            } else if (this.selectedGrades.length == 0) {
                //未选择基板块
                this.$show.openWarning(this.$t("alert_strip_view_multi_02"));
            }
        },
        ConfigUpdateAll(val) {
            for (let key in this.dicGrades) {
                if (this.dicGrades[key] != "9" && this.dicGrades[key] != "N")
                    this.dicGrades[key] = val;
            }
            this.selectedGrades = [];
            this.refreshPixi();
        },
        ConfigRestore() {
            for (let key in this.dicGrades) {
                this.dicGrades[key] = this.dicOriGrades[key];
            }
            this.selectedGrades = [];
            this.refreshPixi();
        },
        ConfigSave() {
            this.modifiedGrades = "";
            for (let key in this.dicGrades) {
                this.modifiedGrades = this.modifiedGrades + this.dicGrades[key] + ",";
                this.dicOriGrades[key] = this.dicGrades[key];
            }
            this.modifiedGrades = this.modifiedGrades.substr(
                0,
                this.modifiedGrades.length - 1
            );
            if (this.isNew === true) {
                this.$emit("handleSaveStrip", this.modifiedGrades);
                return;
            }
            if (this.modifiedGrades == this.cellGrades) {
                this.$XModal.message({ message: "未做修改！", status: "warning" });
                return;
            }
            this.$emit("handleSaveStrip", this.modifiedGrades);
        },
        RemoveChild() {
            if (
                this.app == null ||
                this.app == undefined ||
                this.app.stage == null ||
                this.app.stage == undefined ||
                this.app.stage.children.length <= 0
            )
                return;
            let container = this.app.stage.getChildByName(this.id);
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
        ShowBin(val) {
            console.log("showbin");
            console.log(val);
            this.selectedGrades = [];
            this.selectedGrades.push(val);
            console.log(this.selectedGrades);
            this.refreshSelect();
        },
        findKey(value, obj, compare = (a, b) => a == b) {
            return Object.keys(obj).find((k) => compare(obj[k], value));
        },
        ClearMap() {
            var childs = this.$el.childNodes;
            for (var i = childs.length - 1; i >= 0; i--) {
                this.$el.removeChild(childs[i]);
            }
            this.selectedGrades = [];
            this.modifiedGrades = "";
            this.dicGrades = {};
            this.dicOriGrades = {};
            this.dicImgToLocation = {};
            this.dicLocationToImg = {};
            this.defectcodeColor = {};
            this.row = 0;
            this.column = 0;
            this.block = 0;
            this.goodCode = "";
            this.dummyCode = "";
        },
        //销毁APP
        destoryApp()
        {
            if(this.app&&this.app.renderer)
            {
                //手动销毁WebGL contexts
                this.app.renderer.context.gl.getExtension('WEBGL_lose_context').loseContext();
                // console.log('销毁的上下文ID：'+this.app.renderer.CONTEXT_UID);
                this.app.stop();
                this.app.destroy(true);
                
            }
            
        },
    },
    mounted: function () {
        this.initPixi();
        // this.printCanvas();
        window.onbeforeunload = function (e) {
            console.log("web cloesd");
            console.log("prop", this.props);
            this.RemoveChild();
        };
    },
    pop(e) {
        console.log(e);
        this.mouse.left = e.pageX;
        this.mouse.top = e.pageY;
        //this.isPop = true;
        document.addEventListener("click", () => {
            this.isPop = false;
        });
    },
};
</script>

<style scoped>
.rectangular {
    background-color: rgba(235, 239, 243, 0.45);
    position: fixed;
    border: 1px solid rgba(24, 135, 243, 1);
    z-index: 20;
}
</style>