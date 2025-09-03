<template>
    <div id="container" :style="{'height': height,'margin-top': '30px'}"></div>
</template>
<script>
    export default {
        data(){
            return{
                eqpCount:[],
                rcpHistCount:[],
                rcpSpecCount:[],
                rcpCount:[],
                height: window.innerHeight -150 + 'px'
            };
        },
        created() {
            this.$nextTick(() => {
                this.getCount();
            })
        },
        mounted(){
            window.onresize = () => {
              this.height = window.innerHeight - 150 + 'px'
            };
        },
        methods:{
            //获取图表数据并画图
             getCount(){
                this.$api.Home.getCount().then(res => {
                    let eqpList= res.data.ON_LINE;
                    let rcpHistList= res.data.RECIPE_HIST_CUNT;
                    let rcpSpecList= res.data.RECIPE_SPEC_CUNT;
                    let rcpList= res.data.RECIPE_CUNT;
                    for(var p in eqpList){
                        this.eqpCount.push(eqpList[p].Count)
                    }
                    for(var p in rcpHistList){
                        this.rcpHistCount.push(rcpHistList[p].Count)
                    }
                    for(var p in rcpSpecList){
                        this.rcpSpecCount.push(rcpSpecList[p].Count)
                    }
                    for(var p in rcpList){
                        this.rcpCount.push(rcpList[p].Count)
                    }
                    this.drawChart();
                });
             },
             //画图
             drawChart()
             {
                var dom = document.getElementById("container");
                var myChart = this.$echarts.init(dom);

                var option;
                var app={}
                const posList = [
                    'left',
                    'right',
                    'top',
                    'bottom',
                    'inside',
                    'insideTop',
                    'insideLeft',
                    'insideRight',
                    'insideBottom',
                    'insideTopLeft',
                    'insideTopRight',
                    'insideBottomLeft',
                    'insideBottomRight'
                ];
                app.configParameters = {
                    rotate: {
                        min: -90,
                        max: 90
                    },
                    align: {
                        options: {
                            left: 'left',
                            center: 'center',
                            right: 'right'
                        }
                    },
                    verticalAlign: {
                        options: {
                            top: 'top',
                            middle: 'middle',
                            bottom: 'bottom'
                        }
                    },
                    position: {
                        options: posList.reduce(function (map, pos) {
                            map[pos] = pos;
                            return map;
                        }, {})
                    },
                    distance: {
                        min: 0,
                        max: 100
                    }
                };
                app.config = {
                    rotate: 90,
                    align: 'left',
                    verticalAlign: 'middle',
                    position: 'insideBottom',
                    distance: 15,
                    onChange: function () {
                        const labelOption = {
                            rotate: app.config.rotate,
                            align: app.config.align,
                            verticalAlign: app.config.verticalAlign,
                            position: app.config.position,
                            distance: app.config.distance
                        };
                        myChart.setOption({
                            series: [
                                {
                                    label: labelOption
                                },
                                {
                                    label: labelOption
                                },
                                {
                                    label: labelOption
                                },
                                {
                                    label: labelOption
                                }
                            ]
                        });
                    }
                };
                const labelOption = {
                    show: true,
                    position: app.config.position,
                    distance: app.config.distance,
                    align: app.config.align,
                    verticalAlign: app.config.verticalAlign,
                    rotate: app.config.rotate,
                    fontSize: 15,
                    rich: {
                        name: {}
                    }
                };
                option = {
                    tooltip: {
                        trigger: 'axis',
                        axisPointer: {
                            type: 'shadow'
                        }
                    },
                    legend: {
                        data: [this.$t('tb_menu_recipenumber'), this.$t('tb_menu_maintainparameternumber'), this.$t('tb_menu_procedureaudits'), this.$t('tb_menu_onlinemachines')]
                    },
                    toolbox: {
                        show: true,
                        orient: 'vertical',
                        left: 'right',
                        top: 'center',
                        feature: {
                            mark: { show: true },
                            dataView: { show: true, readOnly: false },
                            magicType: { show: true, type: ['line', 'bar', 'stack'] },
                            restore: { show: true },
                            saveAsImage: { show: true }
                        }
                    },
                    xAxis: [
                        {
                            type: 'category',
                            axisTick: { show: false },
                            data: ['8#DB', '8#WB','10#DB','10#WB','headquartersDB', 'headquartersWS', 'headquartersWB']
                        }
                    ],
                    yAxis: [
                        {
                            type: 'value'
                        }
                    ],
                    series: [
                        {
                            name: this.$t('tb_menu_recipenumber'),
                            type: 'bar',
                            barGap: 0,
                            label: labelOption,
                            emphasis: {
                                focus: 'series' 
                            },
                            data: this.rcpHistCount
                        },
                        {
                            name: this.$t('tb_menu_maintainparameternumber'),
                            type: 'bar',
                            label: labelOption,
                            emphasis: {
                                focus: 'series'
                            },
                            data: this.rcpSpecCount
                        },
                        {
                            name: this.$t('tb_menu_procedureaudits'),
                            type: 'bar',
                            label: labelOption,
                            emphasis: {
                                focus: 'series'
                            },
                            data: this.rcpCount
                        },
                        {
                            name: this.$t('tb_menu_onlinemachines'),
                            type: 'bar',
                            label: labelOption,
                            emphasis: {
                                focus: 'series'
                            },
                            data: this.eqpCount
                        }
                    ]
                };
                if (option && typeof option === 'object') {
                    myChart.setOption(option);
                }
             }
        }
    }
</script>


