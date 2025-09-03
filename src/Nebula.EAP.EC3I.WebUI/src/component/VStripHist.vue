<template>
    <div>
        <div id="strip" @contextmenu.prevent></div>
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
        stripmapdataList: Array,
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
        isShowLoacation: Boolean,  //显示坐标
        origin: String,      //坐标原点
        isOffSetOne: Boolean,        //是否从1开始
    },
    data() {
        return {
            rejectCode: "R",
            nodieCode: "N",
            xoutCode: "9",
            dicGrades: {},
            dicOriGrades: {},
            dicImgToLocation: {},
            dicLocationToImg: {},
            selectedGrades: [],
            selectedGrade: '',
            isSelected: false,
            defectcodeColor: {},
            cellGrades: '',
            row: 0,
            column: 0,
            block: 0,
            goodCode: '',
            dummyCode: '',
            dicLocation: {},     //坐标集合
            style: {
                fontFamily: 'serif',
                fontSize: '14px',
                // fontStyle: 'italic',
                fontWeight: 'bold',
                fill: 'black',
                stroke: '#4a1850',
                strokeThickness: 1,
                // dropShadow: true,
                dropShadowColor: '#000000',
                dropShadowAngle: Math.PI / 6,
                dropShadowDistance: 6,
            },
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
                this.dicGrades = {},
                    this.dicOriGrades = {},
                    this.dicImgToLocation = {},
                    this.dicLocationToImg = {},
                    this.selectedGrades = [];
                this.defectcodeColor = {};
                this.dicLocation = {};
                for (let key in newValue.colormapping) {
                    this.$set(this.defectcodeColor, key, '0x' + newValue.colormapping[key]);
                }
                this.initPixi()
            },
            deep: true,
            immediate: true
        }
    },
    methods: {

        initPixi() {
            // this.RemoveChild();
            if (this.cellGrades == undefined) return;
            let grades = this.cellGrades.split(',');
            let appwidth = this.ww * (this.column * this.block + this.block + 1);
            let appheight = this.ww * (this.row + 1);
            if (this.isShowLoacation) {
                appwidth = appwidth + this.ww * 2;
                appheight = appheight + this.ww * 2;
            }
            if (this.cellGrades.length == 0) {
                appwidth = 0;
                appheight = 0;
            }
            this.app = new PIXI.Application({ width: appwidth, height: appheight, backgroundColor: 0xcccccc })
            const _this = this;
            if (this.$el == null) return;
            var childs = this.$el.childNodes;
            for (var i = childs.length - 1; i >= 0; i--) {
                this.$el.removeChild(childs[i]);
            }
            this.$el.appendChild(this.app.view);

            let container = new PIXI.Container();
            container.x = this.app.screen.width / 2;
            container.y = this.app.screen.height / 2;
            this.app.stage.addChild(container) //容器加入舞台
            if (this.cellGrades.length == 0) return;
            this.dicLocation = {};
            //坐标集合
            if (this.isShowLoacation) {
                for (let y = 0; y < this.row; y++) {
                    this.$set(this.dicLocation, 0 + ',' + (y + 1) * this.ww, this.isOffSetOne ? (y + 1).toString() : y.toString());
                }

                for (let x = 0; x < this.column * this.block; x++) {
                    let blockGap = Math.floor(x / this.column);
                    this.$set(this.dicLocation, (x + blockGap + 1) * this.ww + ',' + 0, this.isOffSetOne ? (x + 1).toString() : x.toString());
                }
                //构建坐标系
                for (let key in this.dicLocation) {
                    let g = new PIXI.Text(this.dicLocation[key], this.style);
                    g.x = Number(key.split(',')[0]);
                    g.y = Number(key.split(',')[1]);
                    container.addChild(g)

                    let re = new PIXI.Graphics();
                    re.lineStyle(1, 0x000000, 1);
                    re.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap);//x,y,w,h
                    re.endFill();
                    re.position.set(Number(key.split(',')[0]), Number(key.split(',')[1]));
                    container.addChild(re);
                }
            }

            //Strip CellGrades集合
            for (let y = 0; y < this.row; y++) {
                for (let x = 0; x < this.column * this.block; x++) {
                    let blockGap = Math.floor(x / this.column);
                    let index = y * this.column * this.block + x;
                    let gradeX = (index % (this.column * this.block) + blockGap) * this.ww;
                    let gradeY = Math.floor(index / (this.column * this.block)) * this.ww
                    if (this.isShowLoacation) {
                        gradeX = gradeX + this.ww;
                        gradeY = gradeY + this.ww;
                    }
                    this.$set(this.dicImgToLocation, x + "," + y, gradeX + ',' + gradeY);
                    this.$set(this.dicLocationToImg, gradeX + ',' + gradeY, x + "," + y);
                    this.$set(this.dicGrades, x + "," + y, grades[index]);
                    this.$set(this.dicOriGrades, x + "," + y, grades[index]);
                }
            };


            //构建底部网格
            for (let key in this.dicImgToLocation) {
                let g = new PIXI.Graphics();
                let codeColor;
                if (this.defectcodeColor[this.dicGrades[key]] == undefined) {
                    codeColor = 0x000000;
                }
                else
                    codeColor = this.defectcodeColor[this.dicGrades[key]];

                g.lineStyle(1, 0xcccccc, 1);
                g.beginFill(codeColor)
                g.interactive = this.interactive; //响应交互
                //g.buttonMode=true;  //鼠标变手型
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap);//x,y,w,h
                g.endFill();
                g.position.set(Number(this.dicImgToLocation[key].split(',')[0]), Number(this.dicImgToLocation[key].split(',')[1]));
                g.on('pointerdown', onDragEnd)
                    .on('mouseover', onDragOver);
                function onDragEnd() {
                    _this.isSelected = true;
                    _this.selectedGrade = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.selectedGrades.indexOf(_this.dicLocationToImg[this.x + "," + this.y]) < 0) {
                        _this.selectedGrades.push(_this.dicLocationToImg[this.x + "," + this.y]);
                    }
                    _this.refreshSelect();
                    if (_this.isTrace) {
                        _this.$emit("HandleTrace", _this.dicLocationToImg[this.x + "," + this.y]);
                    }
                }
                function onDragOver() {
                    var mousePoint = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isOffSetOne)
                        mousePoint = (Number(mousePoint.split(',')[0]) + 1).toString() + ',' + (Number(mousePoint.split(',')[1]) + 1).toString()
                    _this.$emit('HandleMouseOver', mousePoint)
                }
                container.addChild(g)
            }
            container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            container.pivot.y = container.height / 2;
            //画线
            let line = new PIXI.Graphics();
            line.lineStyle(5, 0xffcc00, 1);
            let lineXAppend = this.isShowLoacation ? this.ww + this.ww / 2 : 0;
            line.moveTo(this.ww + lineXAppend, (this.ww + this.gap) * (this.row + 2) + lineXAppend);
            line.lineTo((this.ww) * (this.column * this.block + this.block) + lineXAppend, (this.ww + this.gap) * (this.row + 2) + lineXAppend);
            //line.position.set(32,32);
            const image = this.app.renderer.plugins.extract.image(line);
            this.app.stage.addChild(line);
            // this.app.stage.addChild(image);

        },
        refreshPixi() {
            this.RemoveChild();
            const _this = this;
            let container = this.app.stage.getChildAt(0);
            if (this.isShowLoacation) {
                //构建坐标系
                for (let key in this.dicLocation) {
                    let g = new PIXI.Text(this.dicLocation[key], this.style);
                    g.x = Number(key.split(',')[0]);
                    g.y = Number(key.split(',')[1]);
                    container.addChild(g)

                    let re = new PIXI.Graphics();
                    re.lineStyle(1, 0x000000, 1);
                    re.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap);//x,y,w,h
                    re.endFill();
                    re.position.set(Number(key.split(',')[0]), Number(key.split(',')[1]));
                    container.addChild(re);
                }
            }

            //构建底部网格
            for (let key in this.dicImgToLocation) {
                let g = new PIXI.Graphics();
                let codeColor;
                if (this.defectcodeColor[this.dicGrades[key]] == undefined) {
                    codeColor = 0x000000;
                }
                else
                    codeColor = this.defectcodeColor[this.dicGrades[key]];

                g.lineStyle(1, 0xcccccc, 1);
                g.beginFill(codeColor)
                g.interactive = this.interactive;
                //g.buttonMode=true;
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap);//x,y,w,h
                g.endFill();
                g.position.set(this.dicImgToLocation[key].split(',')[0], this.dicImgToLocation[key].split(',')[1]);
                g.on('pointerdown', onDragEnd)
                    .on('mouseover', onDragOver);
                function onDragEnd() {
                    _this.isSelected = true;
                    _this.selectedGrade = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.selectedGrades.indexOf(_this.dicLocationToImg[this.x + "," + this.y]) < 0) {
                        _this.selectedGrades.push(_this.dicLocationToImg[this.x + "," + this.y]);
                    }
                    _this.refreshSelect();
                    if (_this.isTrace) {
                        _this.$emit("HandleTrace", _this.dicLocationToImg[this.x + "," + this.y]);
                    }
                }
                function onDragOver() {
                    var mousePoint = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isOffSetOne)
                        mousePoint = (Number(mousePoint.split(',')[0]) + 1).toString() + ',' + (Number(mousePoint.split(',')[1]) + 1).toString()
                    _this.$emit('HandleMouseOver', mousePoint)
                }
                container.addChild(g)
            }

            container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            container.pivot.y = container.height / 2;
            //画线
            let line = new PIXI.Graphics();
            line.lineStyle(5, 0xffcc00, 1);
            let lineXAppend = this.isShowLoacation ? this.ww + this.ww / 2 : 0;
            line.moveTo(this.ww + lineXAppend, (this.ww + this.gap) * (this.row + 2) + lineXAppend);
            line.lineTo((this.ww) * (this.column * this.block + this.block) + lineXAppend, (this.ww + this.gap) * (this.row + 2) + lineXAppend);
            this.app.stage.addChild(line);
        },
        refreshSelect() {
            this.RemoveChild();
            const _this = this;
            let container = this.app.stage.getChildAt(0);
            if (this.isShowLoacation) {
                //构建坐标系
                for (let key in this.dicLocation) {
                    let g = new PIXI.Text(this.dicLocation[key], this.style);
                    g.x = Number(key.split(',')[0]);
                    g.y = Number(key.split(',')[1]);
                    container.addChild(g)

                    let re = new PIXI.Graphics();
                    re.lineStyle(1, 0x000000, 1);
                    re.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap);//x,y,w,h
                    re.endFill();
                    re.position.set(Number(key.split(',')[0]), Number(key.split(',')[1]));
                    container.addChild(re);
                }
            }

            //构建底部网格
            for (let key in this.dicImgToLocation) {
                let g = new PIXI.Graphics();
                let linColor;
                let codeColor;
                if (_this.selectedGrades.indexOf(key) > -1) {
                    linColor = 0x0000FF;
                    codeColor = 0xffffff;
                }
                else {
                    linColor = 0xcccccc;
                    if (this.defectcodeColor[this.dicGrades[key]] == undefined) {
                        codeColor = 0x000000;
                    }
                    else
                        codeColor = this.defectcodeColor[this.dicGrades[key]];
                }
                g.lineStyle(1, linColor, 1);
                g.beginFill(codeColor)
                g.interactive = this.interactive;
                //g.buttonMode=true;
                g.drawRect(0, 0, this.ww - this.gap, this.ww - this.gap);//x,y,w,h
                g.endFill();
                g.position.set(this.dicImgToLocation[key].split(',')[0], this.dicImgToLocation[key].split(',')[1]);
                g.on('pointerdown', onDragEnd)
                    .on('mouseover', onDragOver);
                function onDragEnd() {
                    _this.isSelected = true;
                    _this.selectedGrade = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.selectedGrades.indexOf(_this.dicLocationToImg[this.x + "," + this.y]) < 0) {
                        _this.selectedGrades.push(_this.dicLocationToImg[this.x + "," + this.y]);
                    }
                    _this.refreshSelect();
                    if (_this.isTrace) {
                        _this.$emit("HandleTrace", _this.dicLocationToImg[this.x + "," + this.y]);
                    }
                }
                function onDragOver() {
                    var mousePoint = _this.dicLocationToImg[this.x + "," + this.y];
                    if (_this.isOffSetOne)
                        mousePoint = (Number(mousePoint.split(',')[0]) + 1).toString() + ',' + (Number(mousePoint.split(',')[1]) + 1).toString()
                    _this.$emit('HandleMouseOver', mousePoint)
                }
                container.addChild(g)
            }

            container.pivot.x = container.width / 2; //使得中心点在容器中点，而不是容器左上角
            container.pivot.y = container.height / 2;
            //画线
            let line = new PIXI.Graphics();
            line.lineStyle(5, 0xffcc00, 1);
            let lineXAppend = this.isShowLoacation ? this.ww + this.ww / 2 : 0;
            line.moveTo(this.ww + lineXAppend, (this.ww + this.gap) * (this.row + 2) + lineXAppend);
            line.lineTo((this.ww) * (this.column * this.block + this.block) + lineXAppend, (this.ww + this.gap) * (this.row + 2) + lineXAppend);
            this.app.stage.addChild(line);
        },

        RemoveChild() {
            if (this.app == null || this.app == undefined || this.app.stage == null || this.app.stage == undefined || this.app.stage.children.length <= 0) return;
            let container = this.app.stage.getChildAt(0);
            if (container == undefined || container == null) return;
            let removeChilds = container.removeChildren(0, container.children.length);
            removeChilds.forEach(c => {
                c.destroy({
                    children: true,
                    texture: true,
                    baseTexture: false,
                })
            })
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
        }
    },
    mounted: function () {
        this.initPixi();
        window.onbeforeunload = function (e) {
            console.log('web cloesd')
            this.RemoveChild();
        }
    },
    destroyed() {
        this.app.stop();
        this.$el.innerHTML = "";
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