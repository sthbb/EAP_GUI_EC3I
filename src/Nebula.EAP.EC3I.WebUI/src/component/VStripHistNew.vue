<template>
    <div>
        <div :id="id" @contextmenu.prevent @click.right="rightClick" ref="his"></div>
    </div>
</template>

<script>
import * as PIXI from 'pixi.js'
export default {
    props: {
        interactive: Boolean,
        buttonMode: Boolean,
        ww: Number,
        gap: Number,
        isTrace: Boolean,
        pageSize: {                   //每页基板数默认为5
            type: Number,
            default: 5
        },
        pageIndex: {                  //页数
            type: Number,
            default: 1
        },
        showNum: {                   //显示数量默认为5
            type: Number,
            default: 5
        },
        stripmapdataList: {
            type: Array,
            default: () => []
        },
        isShowLoacation: Boolean,   //显示坐标
        origin: String,             //坐标原点
        isOffSetOne: Boolean,       //是否从1开始
        minWidth: {                  //画板最小宽度
            type: Number,
            default: 1400,
        }
    },
    data() {
        return {
            id: 'strip',
            rejectCode: "R",
            nodieCode: "N",
            xoutCode: "9",
            selectedGrade: '',
            isSelected: false,
            graphNamePrefix: 'graph_',                   //Graphics对象名称前缀
            selectedColor: '0xffffff',                   //选中颜色
            defLineColor: '0xcccccc',                    //默认线条颜色
            defChooseLineColor: '0x0000FF',              //默认选择的颜色
            resotreGraphics: [],                         //还原的Graphics
            style: {
                fontFamily: 'Arial',
                fontSize: '11px',
                fontStyle: 'italic',
                fontWeight: 'bold',
                fill: '#F7EDCA',
                stroke: '#4a1850',
                strokeThickness: 5,
                //dropShadow: true,
                dropShadowColor: '#000000',
                dropShadowAngle: Math.PI / 6,
                dropShadowDistance: 6,
            },
        };
    },
    methods: {

        initPixi() {
            if (this.stripmapdataList.length == 0) {
                return;
            }
            //截取分页数据
            let pageDatas = this.stripmapdataList.slice((this.pageIndex - 1) * this.pageSize, this.pageIndex * this.pageSize);
            console.log(pageDatas.length);
            if (pageDatas.length == 0) {
                return;
            }

            //查询最大列
            let maxColumn = Math.max(...pageDatas.map(m => m.column));
            //获取行数
            let totalRows = pageDatas.map(m => m.row).reduce((pre, value) => pre + value);
            //获取间隔数
            let spaceCount = pageDatas.length;
            //间隔高度
            let spaceHeight = this.ww * 2;
            //获取最大块数
            let maxBlock = Math.max(...pageDatas.map(m => m.block));

            //获取最大宽度
            let appwidth = this.ww * (maxColumn * maxBlock + maxBlock + 1);
            if (appwidth < this.minWidth) {
                appwidth = this.minWidth;
            }
            //获取最大高度
            let appheight = this.ww * totalRows + spaceCount * (this.ww * 2);
            // if(appheight>maxHeight)
            // {
            //     appheight=maxHeight;
            // }
            if (this.isShowLoacation) {
                appwidth = appwidth + this.ww * 2;
                appheight = appheight + this.ww * 2;
            }

            // this.destoryApp();
            console.time();
            this.app = new PIXI.Application({ width: appwidth, height: appheight, backgroundColor: 0xcccccc });
            this.$el.children[this.id].appendChild(this.app.view);
            let prevContainerHeight = 0;

            //循环处理
            for (let stripIndex = 0; stripIndex < pageDatas.length; stripIndex++) {
                let md = pageDatas[stripIndex];
                if (!md) continue;
                let stripId = md.stripId;
                let eqpType = md.eqpType;
                let modelId = md.modelId;
                let eqpId = md.eqpId;
                let eventName = md.eventName;
                let eventTime = md.eventTime;
                let eventUser = md.eventUser;
                let row = md.row;
                let column = md.column;
                let goodCode = md.goodCode;
                let dummyCode = md.dummyCode;
                let cellGrades = md.cellGrades;
                let defectcodeColor = {};
                let grades = cellGrades.split(',');
                let block = md.block;
                let locations = [];                           //设备坐标
                let imgLocations = [];                        //图像坐标

                for (let key in md.colormapping) {
                    this.$set(defectcodeColor, key, '0x' + md.colormapping[key]);
                }
                if (row == 0 || column == 0) {
                    continue;
                }
                let containerName = eventName + eventTime;
                let container = new PIXI.Container();
                container.name = containerName;
                container.x = this.ww;
                container.y = prevContainerHeight;

                this.app.stage.addChild(container) //容器加入舞台
                if (cellGrades.length > 0) {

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
                    for (let y = 0; y < row; y++) {
                        for (let x = 0; x < column * block; x++) {
                            //当前列所在位置之前的基板块数
                            let blockGap = Math.floor(x / column);
                            //列的总位置为当前行*列数*块区域+当前每行对应的列索引
                            let columnIndex = y * column * block + x;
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
                            locations.push(x + "," + y);
                            //新增图像上的坐标
                            imgLocations.push(gradeX + "," + gradeY);
                        }
                    }
                    //循环坐标创建单元格
                    for (let i = 0; i < locations.length; i++) {
                        let codeColor = 0x000000;
                        //判断编码对应的颜色是否存在，存在则替换颜色
                        if (defectcodeColor[grades[i]]) {
                            codeColor = defectcodeColor[grades[i]]
                        }
                        //创建Graphics对象
                        let g = new PIXI.Graphics();
                        //设置Graphics的名称
                        g.name = this.graphNamePrefix + imgLocations[i];
                        g.lineStyle(1, this.defLineColor, 1);
                        g.interactive = this.interactive; //响应交互
                        g.buttonMode = this.buttonMode;  //鼠标变手型
                        g.beginFill(codeColor);
                        //填充矩形区域，宽和高去除单元格间隔宽度
                        g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                        g.endFill();
                        //设置位置
                        g.position.set(
                            Number(imgLocations[i].split(",")[0]),
                            Number(imgLocations[i].split(",")[1])
                        );
                        g.on("click", () => this.cellClick(g.x + ',' + g.y, imgLocations, defectcodeColor, grades));
                        container.addChild(g);
                    }


                    //坐标集合
                    if (this.isShowLoacation) {
                        //处理行坐标
                        for (let y = 0; y < row; y++) {
                            let g = new PIXI.Text(this.isOffSetOne ? (y + 1).toString() : y.toString(), this.style);
                            g.x = 0;
                            g.y = (y + 1) * this.ww;
                            container.addChild(g);
                        }
                        //处理列坐标
                        for (let x = 0; x < column * block; x++) {
                            let blockGap = Math.floor(x / column);
                            let g = new PIXI.Text(this.isOffSetOne ? (x + 1).toString() : x.toString(), this.style);
                            g.x = (x + blockGap + 1) * this.ww;
                            g.y = 0;
                            container.addChild(g);
                        }
                    }

                    prevContainerHeight += container.height + spaceHeight;
                    let striMsg = `STRIPID:${stripId}  EQP:${eqpId}  MODEL:${modelId}  EQPTYPE:${eqpType}  ROW:${row}  COLUMN:${row}  EVENT_USER:${eventUser}  EVENT_NAME:${eventName}  EVENT_TIME:${eventTime}`
                    let txtStripMsg = new PIXI.Text(striMsg, {
                        fontSize: '14px'
                    });
                    txtStripMsg.y = container.height + 5;
                    container.addChild(txtStripMsg);
                }
            }
            console.timeEnd();
        },
        //鼠标右键点击取消单元格选中状态
        rightClick(e) {
            this.resotreGraphics.forEach(g => {
                this.changeCellColor(g, this.defLineColor);
            });
        },
        //单元格点击事件
        cellClick(selImgLoc, imgLocations, defectcodeColor, grades) {
            let imgLocIndex = imgLocations.indexOf(selImgLoc);
            //改变相同位置的所有单元格颜色
            this.changeAllCellColor(selImgLoc, this.defChooseLineColor, imgLocIndex);
        },
        //改变是所有单元格颜色
        changeAllCellColor(selImgLoc, lineColor, imgLocIndex) {
            //循环所有container并更改边框颜色
            for (let i = 0; i < this.app.stage.children.length; i++) {
                let oc = this.app.stage.children[i];
                let graph = oc.children.find(f => f.name == this.graphNamePrefix + selImgLoc);
                if (graph) {
                    //如果已存在则跳过
                    if (this.resotreGraphics.indexOf(graph) >= 0) {
                        continue;
                    }
                    //记录要还原的Graphics
                    this.resotreGraphics.push(graph);
                    this.changeCellColor(graph, lineColor);
                }
            }
        },
        //改变单元格颜色
        changeCellColor(graphic, lineColor) {
            //单元格存在则改变单元格颜色
            if (graphic) {
                graphic.lineStyle(2, lineColor, 1);
                //这里默认使用lineColor然后设置透明
                graphic.beginFill(lineColor, 0);
                graphic.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap); //x,y,w,h
                graphic.endFill();
                return;
            }
        },
        //跳转到指定面板
        transferStripMap(containerName) {
            let container = this.app.stage.getChildByName(containerName, true);
            if (container) {
                this.app.stage.y = -container.y;
                console.log(this.app.stage.y);
            }
        },
        //重置跳转到初始位置
        resetTranserMap() {
            this.app.stage.y = 0;
            console.log(this.app.stage.y);
        },
        //销毁APP
        destoryApp() {
            if (this.app && this.app.renderer) {
                this.app.stop();
                this.app.destroy(true);
                this.app = null;
            }

        },
        ShowBin(val) {
            this.selectedGrades = [];
            this.selectedGrades.push(val);
            this.refreshSelect();
        },
        findKey(value, obj, compare = (a, b) => a == b) {
            return Object.keys(obj).find(k => compare(obj[k], value));
        },
        ClearMap() {
            var childs = this.$el.childNodes;
            for (var i = childs.length - 1; i >= 0; i--) {
                this.$el.removeChild(childs[i]);
            }
            this.selectedGrades = [];
            this.dicGrades = {};
            this.dicOriGrades = {};
            this.dicImgToLocation = {};
            this.dicLocationToImg = {};
            this.defectcodeColor = {};
            this.row = 0;
            this.column = 0;
            this.block = 0;
            this.goodCode = '';
            this.dummyCode = '';
        },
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
    },
    mounted: function () {
        this.$nextTick(() => {
            this.initPixi();
        });

        window.onbeforeunload = function (e) {
            console.log('web cloesd')
            this.RemoveChild();
        }
    },
    destroyed() {
        this.destoryApp();
    },
    pop(e) {
        this.mouse.left = e.pageX;
        this.mouse.top = e.pageY;
        document.addEventListener("click", () => {
            this.isPop = false;
        });
    },
}
</script>

<style lang="scss" scoped>

</style>