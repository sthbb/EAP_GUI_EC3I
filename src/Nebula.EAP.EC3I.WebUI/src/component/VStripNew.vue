<template>
    <div>
        <div :id="id" @contextmenu.prevent @click.right="rightClick" @dblclick="dblClick"
            @mousedown.left="handlemouseDown" @mouseup.left="handlemouseUp"></div>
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
        interactive: Boolean,           //是否开启交互
        buttonMode: Boolean,            //鼠标悬浮是否显示小手，前提需要允许交互
        ww: Number,                     //单元格宽度
        gap: Number,                    //单元格间隔
        isTrace: Boolean,               //是否显示选择
        isCorss: Boolean,                //是否显示十字架
        isFrameSelection: Boolean,       //是否框选
        isShowLoacation: Boolean,       //显示坐标
        isOffSetOne: Boolean,           //坐标是否从1开始
        isShowStripDetail: Boolean,      //是否显示基板详情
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
        minWidth: {                  //画板最小宽度
            type: Number,
            default: 1400,
        },
        isNew: {
            //是否生成新基板
            type: Boolean,
            default: false,
        },
    },
    data() {
        return {
            app: undefined,                         //渲染对象
            rejectCode: "R",                        //坏品对应的Code
            nodieCode: "N",                         //没有芯片对应的Code
            xoutCode: "9",                          //来料时就损坏的对应的Code
            goodCode: "",                           //好品对应的Code
            dummyCode: "",                          //待料对应的Code
            locations: [],                           //设备坐标
            imgLocations: [],                        //图像坐标
            currentSelectedGrade: "",               //当前选择的Grade
            isSelected: false,                      //是否选中(有时候会点击到单元格边框线上，所以双击清除的时候要用到标记)
            currentSelImgLoc: "",                    //当前选择的图像位置
            selectedImgLocs: [],                     //已选择的图像位置集合  
            defectcodeColor: {},                    //编码对应的颜色
            imgLocRestoreColors: {},                 //图片位置还原颜色
            imgLocUpdCodes: {},                      //修改的图片位置编码
            cellGrades: "",                         //单元格对应的编码
            row: 0,                                 //行
            column: 0,                              //列
            block: 0,                               //块
            stripId: undefined,                      //基板编号
            eqpType: undefined,                      //设备工站
            modelId: undefined,                      //设备型号
            eqpId: undefined,                        //设备编号
            eventName: undefined,                    //事件名称
            eventTime: undefined,                    //事件时间
            eventUser: undefined,                    //事件用户        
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
            lineX: undefined,                            //十字架X轴
            lineY: undefined,                            //十字架Y轴
            graphNamePrefix: 'graph_',                   //Graphics对象名称前缀
            selectedColor: '0xffffff',                   //选中颜色
            defLineColor: '0xcccccc',                    //默认线条颜色
            defChooseLineColor: '0x0000FF',              //默认选择的颜色
            grades: [],                                  //单元格对应的编码集合
        };
    },
    watch: {
        stripmapdata: {
            handler(newValue, oldValue) {
                console.log('init............................')
                if (this.cellGrades == undefined) return;
                this.cellGrades = newValue.cellGrades;
                this.row = newValue.row;
                this.column = newValue.column;
                this.block = newValue.block;
                this.stripId = newValue.stripid;
                this.eqpType = newValue.eqpType;
                this.modelId = newValue.modelId;
                this.eqpId = newValue.eqpId;
                this.eventName = newValue.eventName;
                this.eventTime = newValue.eventTime;
                this.eventUser = newValue.eventUser;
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
        //打印功能
        printCanvas() {
            this.app.renderer.plugins.extract.image(this.app.stage).then(image => {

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
            });

        },

        //鼠标右键点击取消单元格选中状态
        rightClick(e) {
            this.ConfigRestore();
            this.selectedImgLocs = [];
        },
        //双击如果
        dblClick() {
            if (this.isSelected) {
                console.log(this.selectedImgLocs, this.currentSelectedGrade);
                let currentSelIndex = this.selectedImgLocs.indexOf(this.currentSelectedGrade);
                console.log(currentSelIndex);
                if (currentSelIndex > -1) {
                    this.selectedImgLocs.splice(
                        currentSelIndex,
                        1
                    );
                }
                let graphic = this.getGraphics(this.currentSelectedGrade);
                if (graphic) {
                    this.changeCellColor(graphic, this.defLineColor, this.imgLocRestoreColors[this.currentSelectedGrade]);
                }
                delete this.imgLocRestoreColors[this.currentSelectedGrade];
                delete this.imgLocUpdCodes[this.currentSelectedGrade];
                this.currentSelectedGrade = "";
            }
            this.isSelected = false;
        },
        //鼠标左键按下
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
        //鼠标左键弹起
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
                    let selImgLoc = bin.x + "," + bin.y;
                    if (_this.selectedImgLocs.indexOf(selImgLoc) < 0) {
                        _this.changeCellColor(this.getGraphics(selImgLoc), this.defChooseLineColor, this.getFillColor(this.imgLocations.indexOf(selImgLoc)));
                        _this.selectedImgLocs.push(selImgLoc);
                        _this.recordHisColor(selImgLoc);
                    }
                }
            });
        },
        //初始化
        initPixi() {
            this.bins = [];
            //如果单元格对应的编码吗不存在则直接return
            if (!this.cellGrades) return;

            //单元格存在的编码后台是字符串以逗号隔开，所以分割数组处理
            this.grades = this.cellGrades.split(",");
            //如果分割的编码长度为0则直接return
            if (this.grades.length == 0) return;
            //判断编码长度是否和基板总单元格数是否匹配
            if (this.grades.length != this.column * this.block * this.row) {
                this.$show.openWarning(this.$t('tb_different_row_col'))
                return;

            }
            //画板宽度为传进来的单元格宽度*（列*块+块+1）
            let appwidth = this.ww * (this.column * this.block + this.block + 1);
            if (this.isShowStripDetail && appwidth < this.minWidth) {
                appwidth = this.minWidth;
            }
            //画板高度为传进来的单元格宽度*（行+1）
            let appheight = this.ww * (this.row + 1);
            if (this.isShowLoacation) {
                appwidth = appwidth + this.ww * 2;
                appheight = appheight + this.ww * 2;
            }
            //销毁之前没用的没用的WebGL
            this.destoryApp();
            //创建Application对象
            this.app = new PIXI.Application({
                width: appwidth,
                height: appheight,
                backgroundColor: 0xcccccc,      //背景颜色
                antialias: true,                //抗锯齿
            });
            // console.log('创建的context_uid：'+this.app.renderer.CONTEXT_UID+'宽度：'+appwidth+',ww:'+this.ww+',row:'+this.row+',column:'+this.column+',block:'+this.block);

            this.app.renderer.view.style.display = "block";
            this.app.renderer.autoResize = true;
            this.app.renderer.background.color = 0x061639;
            //this.app.renderer.view.style.position='absolute';

            this.app.renderer.resize(appwidth, appheight);
            //将Application对象生成的Canvas添加到网页dom对象中
            this.$el.children[this.id].appendChild(this.app.view);

            //创建容器
            let container = new PIXI.Container();
            //设置容器中心点
            container.x = this.ww;
            //设置容器名称
            container.name = this.id;
            //容器加入舞台
            this.app.stage.addChild(container);
            this.app.renderer.render(this.app.stage);

            /**
             * 每块基板都有行和列，默认就一块区域，一些特殊的基板会有多块区域
             * 例子1：如果一块基板的行为6，列为12，块区域为1，那么该基板的总行数为6，总列数为12
             *       那么这块基板对应的CellGrades为72个以逗号隔开的编码字符串
             * 例子2：如果一块基板的行为6，列为12，块区域为2，那么该基板的总行数为6，总列数为24
             *       那么这块基板对应的CellGrades为144个以逗号隔开的编码字符串
             * 因为基板对应的CellGrades由所有编码用逗号隔开的字符串，而基板图片则显示的行和列，所以需要
             * 根据行和列，计算出每个行和列对应的具体编码以及原始编码和图像位置编码和设备上对应的编码
             */
            //循环行和列，设置图片上的位置对应设备上的位置以及设备上的坐标对应的编码并记录原始编码
            for (let y = 0; y < this.row; y++) {
                for (let x = 0; x < this.column * this.block; x++) {
                    //当前列所在位置之前的基板块数
                    let blockGap = Math.floor(x / this.column);
                    //图片上的X轴坐标，为（列的位置+基板块间隔数）*单元格宽度
                    let gradeX = (x + blockGap) * this.ww;
                    //图片上的Y轴坐标
                    let gradeY = y * this.ww;
                    //如果要显示坐标，则要加上一个坐标的宽度
                    if (this.isShowLoacation) {
                        gradeX = gradeX + this.ww;
                        gradeY = gradeY + this.ww;
                    }
                    //新增设备上的坐标
                    this.locations.push(x + "," + y);
                    //新增图像上的坐标
                    this.imgLocations.push(gradeX + "," + gradeY);
                }
            }
            //循环坐标创建单元格
            for (let i = 0; i < this.locations.length; i++) {
                let codeColor = 0x000000;
                //判断编码对应的颜色是否存在，存在则替换颜色
                if (this.defectcodeColor[this.grades[i]]) {
                    codeColor = this.defectcodeColor[this.grades[i]]
                }
                //创建Graphics对象
                let g = new PIXI.Graphics();
                //设置Graphics的名称
                g.name = this.graphNamePrefix + this.imgLocations[i];
                g.lineStyle(1, this.defLineColor, 1);
                g.interactive = this.interactive; //响应交互
                g.buttonMode = this.buttonMode;  //鼠标变手型
                g.beginFill(codeColor);
                //填充矩形区域，宽和高去除单元格间隔宽度
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                g.endFill();
                //设置位置
                g.position.set(
                    Number(this.imgLocations[i].split(",")[0]),
                    Number(this.imgLocations[i].split(",")[1])
                );
                g.on("click", () => this.cellClick(g.x + ',' + g.y, g));
                g.on("mouseover", () => this.handlerMouseOver(this.locations[i]));
                container.addChild(g);
            }
            // container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            // container.pivot.y = container.height / 2;

            //处理每个单元格对应的图片位置和绝对位置
            for (let y = 0; y < this.row; y++) {
                for (let x = 0; x < this.column * this.block; x++) {
                    let child = container.getChildAt(x + y * this.column * this.block);
                    this.bins.push({
                        x: child.x,
                        y: child.y,
                        LOCX: child.getGlobalPosition().x,
                        LOCY: child.getGlobalPosition().y,
                    });
                }
            }
            //坐标集合
            if (this.isShowLoacation) {
                //处理行坐标
                for (let y = 0; y < this.row; y++) {
                    let g = new PIXI.Text(this.isOffSetOne ? (y + 1).toString() : y.toString(), this.style);
                    g.x = 0;
                    g.y = (y + 1) * this.ww;
                    container.addChild(g);
                }
                //处理列坐标
                for (let x = 0; x < this.column * this.block; x++) {
                    let blockGap = Math.floor(x / this.column);
                    let g = new PIXI.Text(this.isOffSetOne ? (x + 1).toString() : x.toString(), this.style);
                    g.x = (x + blockGap + 1) * this.ww;
                    g.y = 0;
                    container.addChild(g);
                }
            }
            //十字架X轴
            this.lineX = new PIXI.Graphics();

            //十字架Y轴
            this.lineY = new PIXI.Graphics();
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
            if (this.isCorss) {
                //初始位置不显示
                this.lineX.visible = false;
                this.lineY.visible = false;
                container.addChild(this.lineX);
                container.addChild(this.lineY);
            }
            //是否显示基板详情
            if (this.isShowStripDetail) {
                let striMsg = `STRIPID:${this.stripId}  EQP:${this.eqpId}  MODEL:${this.modelId}  EQPTYPE:${this.eqpType}  ROW:${this.row}  COLUMN:${this.row}  EVENT_USER:${this.eventUser}  EVENT_NAME:${this.eventName}  EVENT_TIME:${this.eventTime}`
                let txtStripMsg = new PIXI.Text(striMsg, {
                    fontSize: 12,
                    fill: 0xffffff,
                });
                txtStripMsg.y = container.height + 5;
                container.addChild(txtStripMsg);
            }
        },
        //获取容器
        getContainer() {
            return this.app.stage.getChildByName(this.id);
        },
        //获取Graphics
        getGraphics(loc) {
            return this.getContainer().children.find(f => f.name == this.graphNamePrefix + loc);
        },
        //获取填充颜色
        getFillColor(imgLocIndex) {
            let selFillColor = this.selectedColor;
            //如果是框选,填充颜色为原有颜色
            if (this.isFrameSelection) {
                selFillColor = this.defectcodeColor[this.grades[imgLocIndex]];
            }
            return selFillColor
        },
        //单元格点击事件
        cellClick(selImgLoc, graphic) {
            this.isSelected = true;
            this.currentSelectedGrade = selImgLoc;
            //通过图像位置对应的索引
            let imgLocIndex = this.imgLocations.indexOf(selImgLoc);
            this.currentSelImgLoc = selImgLoc;
            //如果当前选择的不在已选择的集合里面则新增
            if (this.selectedImgLocs.indexOf(selImgLoc) < 0) {
                this.selectedImgLocs.push(selImgLoc);

                this.changeCellColor(graphic, this.defChooseLineColor, this.getFillColor(imgLocIndex));
                this.recordHisColor(selImgLoc);
                //设置十字架位置
                let graphPosX = Number(this.imgLocations[imgLocIndex].split(",")[0]) + this.ww / 2;
                let graphPosY = Number(this.imgLocations[imgLocIndex].split(",")[1]) + this.ww / 2;
                this.lineX.position.set(0, graphPosY);
                this.lineY.position.set(graphPosX, 0);
                this.lineX.visible = true;
                this.lineY.visible = true;
            }
            //查找设备位置坐标
            let val = this.locations[imgLocIndex];
            if (this.isTrace) {
                this.$emit("HandleTrace", val);
            }
        },
        //鼠标悬浮向父组件传递行列所在位置
        handlerMouseOver(selImgLoc) {
            var mousePoint = selImgLoc;
            if (this.isOffSetOne)
                mousePoint =
                    (Number(mousePoint.split(",")[0]) + 1).toString() +
                    "," +
                    (Number(mousePoint.split(",")[1]) + 1).toString();
            this.$emit("HandleMouseOver", mousePoint);
        },
        //循环改变已选择的单元格颜色
        changeSelCellColor(code, lineColor, fillColor) {
            //循环已选择的图像位置
            this.selectedImgLocs.forEach(loc => {
                this.changeCellColor(this.getGraphics(loc), lineColor, fillColor);
                //如果编码存在则记录原始Code
                if (code) {
                    this.recordUpdCode(loc, code);
                }

            });
        },
        //改变单元格颜色
        changeCellColor(graphic, lineColor, fillColor) {
            //单元格存在则改变单元格颜色
            if (graphic) {
                graphic.lineStyle(1, lineColor, 1);
                graphic.beginFill(fillColor);
                graphic.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                graphic.endFill();
                return;
            }
        },
        //记录更改的编码
        recordUpdCode(loc, code) {
            //记录更改的编码
            if (!this.imgLocUpdCodes[loc] || (this.imgLocUpdCodes[loc] && this.imgLocUpdCodes[loc] != code)) {
                this.$set(this.imgLocUpdCodes, loc, code);
            }

        },
        //记录选择的历史颜色
        recordHisColor(selImgLoc) {
            //寻找位置对应的索引
            let locIndex = this.imgLocations.indexOf(selImgLoc);
            //位置存在并且记录对象里面没有才设置
            if (locIndex >= 0 && !this.imgLocations[selImgLoc]) {
                //记录改变之前的颜色
                this.$set(this.imgLocRestoreColors, selImgLoc, this.defectcodeColor[this.grades[locIndex]]);
            }
        },
        //修改
        ConfigUpdate(code) {

            //OP手动坏品时候插入报警数据
            if (code == "R") {
                //将Reject的基板块位置传给父组件
                this.$emit("HandleManualAlarmList", this.selectedImgLocs);
            }
            if (this.selectedImgLocs.length == 0) {
                //未选择基板块
                this.$show.openWarning(this.$t("alert_strip_view_multi_02"));
            }
            let updColor = this.defectcodeColor[code];
            this.changeSelCellColor(code, this.defLineColor, updColor);
            this.selectedImgLocs = [];
        },
        //修改全部
        ConfigUpdateAll(code) {
            this.imgLocUpdCodes = {};
            this.imgLocRestoreColors = {};
            let updColor = this.defectcodeColor[code];
            for (let i = 0; i < this.grades.length; i++) {
                if (this.grades[i] != "9" && this.grades[i] != "N") {
                    let loc = this.imgLocations[i];
                    this.changeCellColor(this.getGraphics(loc), this.defLineColor, updColor);
                    //记录改变之前的颜色
                    this.$set(this.imgLocRestoreColors, loc, this.defectcodeColor[this.grades[i]]);
                    this.recordUpdCode(loc, code);
                }
            }
        },
        //还原
        ConfigRestore() {
            for (let key in this.imgLocRestoreColors) {
                this.changeCellColor(this.getGraphics(key), this.defLineColor, this.imgLocRestoreColors[key]);
            }
            this.selectedImgLocs = [];
            this.imgLocRestoreColors = {};
            this.imgLocUpdCodes = {};
        },
        //保存
        ConfigSave() {
            let modifiedCodes = [];
            let modifiedGradeStr = undefined;
            //循环图像位置重新组合cellgrades字符串并返回父组件
            for (let i = 0; i < this.imgLocations.length; i++) {
                let loc = this.imgLocations[i];
                let updCode = this.imgLocUpdCodes[loc];
                if (updCode) {
                    modifiedCodes.push(updCode);
                }
                else {
                    modifiedCodes.push(this.grades[i]);
                }
            }
            modifiedGradeStr = modifiedCodes.join(",");
            if (this.isNew === true) {
                this.$emit("handleSaveStrip", modifiedGradeStr);
                return;
            }
            if (modifiedGradeStr == this.cellGrades) {
                this.$XModal.message({ message: "未做修改！", status: "warning" });
                return;
            }
            this.$emit("handleSaveStrip", modifiedGradeStr);
        },
        //设置已选择的单元格
        ShowBin(val) {
            //查找设备位置索引
            let locationIndex = this.locations.indexOf(val);
            if (locationIndex > 0) {
                this.selectedImgLocs = [];
                this.selectedImgLocs.push(this.imgLocations[locationIndex]);
                this.changeSelCellColor(undefined, this.defChooseLineColor, this.selectedColor);
            }

        },
        findKey(value, obj, compare = (a, b) => a == b) {
            return Object.keys(obj).find((k) => compare(obj[k], value));
        },
        //销毁APP
        destoryApp() {
            if (this.app && this.app.renderer) {
                this.app.stop();
                this.app.destroy(true);
                this.app = null;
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