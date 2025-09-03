<template>
<!-- 看板2 -->
    <div id="commandCenterBoard" :class="fullScreen">
        222
        <div id="cc_left">
            <div class="chart_box">
                <div class="chart_title">
                    Equipment Efficiency Analysis
                </div>
                <div class="chart_content">
                    <v-echart :options="eqpEfficiencyoption" :group="groupState"></v-echart>
                </div>
            </div>
            <div class="chart_box">  
                <div class="chart_title">
                    Equipment MTBA/F
                </div>
                <div class="chart_content">
                    <v-echart :options="eqpMTBAF" :group="groupState"></v-echart>
                </div>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                    Equipment Program Check Analysis
                </div>
                <div class="chart_content">
                    <v-echart :options="eqpProcesscheck" :group="groupState"></v-echart>
                </div>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                    Eqipment Alarm Analysis
                </div>
                <div class="chart_content">
                    <v-echart :options="eqpAlarm" :group="groupState"></v-echart>
                </div>
            </div>
        </div>
        <div id="cc_center">
            <div id="cctitle_box" @click="changeFullScreen()">
                <div id="cctitle_date">{{nowDate}}  {{nowWeek}}</div>                
                <div id="cctitle_logo"></div>
                <div id="cctitle_content">XinXiang Situation Center</div>
                <div id="cctitle_week">{{nowTime}}</div>
            </div>
            <div id="eqplist_box">
                <el-row :gutter="32" v-for="(item,firstIndex) in currentEqpList" :key="firstIndex">
                    <el-col :span="4" v-for="(item2,secondIndex) in item" :key="secondIndex">
                        <div class="grid-content bg-purple"
                             :class="{'eqpdown':item2.state=='DOWN','eqppm':item2.state=='PM','eqprun':item2.state=='RUN','eqpidle':item2.state=='IDLE',}">
                            <el-row class="eqp_box">
                                <div class="eqp_light"
                                     style="float: left;width: 10px;height: 10px;margin-top: 6px"></div>
                                <div style="float: left;padding-left: 10px">{{item2.stateCn}}</div>
                            </el-row>
                            <el-row class="eqp_box">
                                <div>{{item2.eqpId}}</div>
                            </el-row>
                        </div>
                    </el-col>
                </el-row>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                    Shipment
                </div>
                <div class="chart_content">
                    <el-row :gutter="19" id="outPutChartbox">
                        <el-col :span="8" class="outPutChart">
                            <v-echart :options="outPutYesterday" :group="groupState"></v-echart>
                        </el-col>
                        <el-col :span="8" class="outPutChart">
                            <v-echart :options="outPutMonth" :group="groupState"></v-echart>
                        </el-col>
                        <el-col :span="8" class="outPutChart">
                            <v-echart :options="outPutMonthNG" :group="groupState"></v-echart>
                        </el-col>
                    </el-row>
                    <el-row :gutter="19" id="outPutTitlebox">
                        <el-col :span="8" class="outPutTitle">
                            <div class="outPutTitleName">Weekly</div>
                            <div class="outPutTitleQty">0</div>
                            <div class="outPutTitleQty">0</div>
                            <div class="outPutTitleQty">5</div>
                            <div class="outPutTitleQty">1</div>
                            <div class="outPutTitleQty">8</div>
                        </el-col>
                        <el-col :span="8" class="outPutTitle">
                            <div class="outPutTitleName">Monthly</div>
                            <div class="outPutTitleQty">0</div>
                            <div class="outPutTitleQty">2</div>
                            <div class="outPutTitleQty">5</div>
                            <div class="outPutTitleQty">8</div>
                            <div class="outPutTitleQty">5</div>
                        </el-col>
                        <el-col :span="8" class="outPutTitle">
                            <div class="outPutTitleName">Yearly</div>
                            <div class="outPutTitleQty">1</div>
                            <div class="outPutTitleQty">8</div>
                            <div class="outPutTitleQty">5</div>
                            <div class="outPutTitleQty">1</div>
                            <div class="outPutTitleQty">2</div>
                        </el-col>
                    </el-row>
                </div>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                    OEE Trend
                </div>
                <div class="chart_content">
                    <v-echart :options="eqpComprehensiveEfficiencyoption" :group="groupState"></v-echart>
                </div>
            </div>
        </div>
        <div id="cc_right">
            <div class="chart_box">
                <div class="chart_title">
                    BG&WS Output Analysis
                </div>
                <div class="chart_content">
                    <v-echart :options="grindingOut" :group="groupState"></v-echart>
                </div>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                    DB&WB Output Analysis
                </div>
                <div class="chart_content">
                    <v-echart :options="encOut" :group="groupState"></v-echart>
                </div>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                    Daily Shipment
                </div>
                <div class="chart_content">
                    <v-echart :options="testOut" :group="groupState"></v-echart>
                </div>
            </div>
            <div class="chart_box">
                <div class="chart_title">
                   Green_Light Rate Trend
                </div>
                <div class="chart_content">
                    <v-echart :options="eqpGreen" :group="groupState"></v-echart>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
    import DevicePixelRatio from '@/service/DevicePixelRatio';
    import echarts from 'echarts'

    let hours12 = ['23', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11'];
    let day12 = ['8/9', '8/10', '8/11', '8/12', '8/13', '8/14', '8/15', '8/16', '8/17', '8/18', '8/19', '8/20'];
    let day7 = ['8/14', '8/15', '8/16', '8/17', '8/18', '8/19', '8/21'];
    let daynight = [];
    export default {
        name: "commandCenter",
        data() {
            return {
                //全屏样式
                fullScreen: "",
                //echart更新监听值
                groupState: "0",
                groupStateIndex: 0,
                nowDate: "111",
                nowWeek: "", 
                nowTime:"",               
                //设备效率
                eqpEfficiencyoption: {
                    tooltip: {
                        trigger: 'axis'
                    },
                    legend: {
                        data: ['WS', 'WB', 'MK', 'TF', 'BG', 'DB', 'MD', 'TIN'],
                        //data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching')],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '10%',
                        bottom: '3%',
                        containLabel: true
                    },
                    xAxis: {
                        type: 'category',
                        boundaryGap: true,
                        splitLine: {
                            show: false
                        },
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: day7
                    },
                    yAxis: {
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: true,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                        type: 'value'
                    },
                    series: [
                        {
                            name: 'WS',
                            type: 'line',
                            symbol: 'none',
                            data: [67, 66, 58, 74, 88, 67, 56],
                            smooth: true,
                            markLine: {
                                symbol: 'none',
                                label: {
                                    color: '#FF1D00',
                                    fontSize: 12,
                                    formatter: this.$t('tb_menu_lowerlimit60')
                                },
                                lineStyle: {
                                    type: 'solid',
                                    color: '#FF1D00',
                                    width: 1
                                },
                                data: [
                                    {
                                        yAxis: '60',
                                        lineStyle: {color: '#FF1D00'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Limit(60)', fontSize: 10}
                                    },
                                    {
                                        yAxis: '80',
                                        lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Goal(80)', fontSize: 10}
                                    }]
                            }
                        },
                        {
                            name: 'WB',
                            type: 'line',
                            symbol: 'none',
                            data: [56, 80, 78, 46, 64, 70, 74],
                            smooth: true
                        },
                        {
                            name: 'MK',
                            type: 'line',
                            symbol: 'none',
                            data: [77, 80, 85, 76, 79, 65, 74],
                            smooth: true
                        },
                        {
                            name: 'TF',
                            type: 'line',
                            symbol: 'none',
                            data: [53, 67, 68, 64, 69, 80, 82],
                            smooth: true
                        },
                        {
                            name: 'BG',
                            type: 'line',
                            symbol: 'none',
                            data: [77, 66, 78, 76, 86, 85, 79],
                            smooth: true
                        },
                        {
                            name: 'DB',
                            type: 'line',
                            symbol: 'none',
                            data: [76, 54, 68, 69, 67, 67, 70],
                            smooth: true
                        },
                        {
                            name: 'MD',
                            type: 'line',
                            symbol: 'none',
                            data: [80, 87, 88, 83, 84, 89, 79],
                            smooth: true
                        },
                        {
                            name: 'TIN',
                            type: 'line',
                            symbol: 'none',
                            data: [77, 66, 73, 74, 79, 59, 70],
                            smooth: true
                        }
                    ]
                },
                hours12: ['23', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11'],
                //封装产出
                encOut: {
                    // tooltip: {
                    //     trigger: 'axis',
                    //     axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                    //         type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                    //     }
                    // },
                    // xAxis: {
                    //     type: 'category',
                    //     axisLabel: {
                    //         show: true,
                    //         textStyle: {
                    //             color: '#AAA'
                    //         }
                    //     },
                    //     data: hours12
                    // },
                    // yAxis: {
                    //     type: 'value',
                    //     axisLabel: {
                    //         show: true,
                    //         textStyle: {
                    //             color: '#AAA'
                    //         }
                    //     },
                    //     splitLine: {
                    //         show: false,
                    //         lineStyle: {
                    //             color: ['#333'],
                    //             width: 1,
                    //             type: 'solid'
                    //         }
                    //     },
                    // },
                    // series: [{
                    //     name: "封装产出",
                    //     data: [20, 20, 15, 22, 24, 25, 26, 28, 26, 28, 19, 18],
                    //     itemStyle: {
                    //         color: 'rgba(0, 97, 255, 1)'
                    //     },
                    //     type: 'bar',
                    //     barWidth: "20"
                    // }]
                    tooltip: {
                        trigger: 'axis',
                        axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                            type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                        }
                    },
                    xAxis: {
                        type: 'category',
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: hours12
                    },
                    yAxis: {
                        type: 'value',
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: false,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                    },
                  legend: {
                    data: ['DB Output', 'WB Output', 'ZP', 'JH'],
                    textStyle: {
                      color: '#AAA'
                    }
                  },
                    series: [{
                        name: "DB Output",
                        data: [30, 30, 30, 25, 37, 50, 47, 32, 30, 43, 36, 49],
                        itemStyle: {
                            color: 'rgba(0, 97, 255, 1)'
                        },
                        barGap: 0,
                        type: 'bar',
                        barWidth: "10"
                    },
                      {
                        name: "WB Output",
                        data: [40, 30, 49, 42, 34, 35, 25, 30, 46, 38, 39, 22],
                        itemStyle: {
                          color: 'rgb(255,140,0)'
                        },
                        type: 'bar',
                        barWidth: "10"
                      }
                      ]
                },
                //磨划产出
                grindingOut: {
                    tooltip: {
                        trigger: 'axis',
                        axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                            type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                        }
                    },
                    xAxis: {
                        type: 'category',
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: hours12
                    },
                    yAxis: {
                        type: 'value',
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: false,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                    },
                  legend: {
                    data: ['BG Output', 'WS Output', 'Desert', 'Wetland'],
                    textStyle: {
                      color: '#AAA'
                    }
                  },
                    series: [{
                        name: "BG Output",
                        data: [45, 30, 30, 42, 37, 60, 47, 32, 40, 43, 36, 30],
                        itemStyle: {
                            color: 'rgba(0, 97, 255, 1)'
                        },
                        barGap: 0,
                        type: 'bar',
                        barWidth: "10"
                    },
                      {
                        name: "WS Output",
                        data: [40, 30, 35, 42, 34, 35, 46, 28, 46, 38, 39, 28],
                        itemStyle: {
                          color: 'rgb(255,140,0)'
                        },
                        type: 'bar',
                        barWidth: "10"
                      }
                      ]
                },
                //测试产出
                testOut: {
                    // tooltip: {
                    //     trigger: 'axis',
                    //     axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                    //         type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                    //     }
                    // },
                    // xAxis: {
                    //     type: 'category',
                    //     axisLabel: {
                    //         show: true,
                    //         textStyle: {
                    //             color: '#AAA'
                    //         }
                    //     },
                    //     data: hours12
                    // },
                    // yAxis: {
                    //     type: 'value',
                    //     axisLabel: {
                    //         show: true,
                    //         textStyle: {
                    //             color: '#AAA'
                    //         }
                    //     },
                    //     splitLine: {
                    //         show: false,
                    //         lineStyle: {
                    //             color: ['#333'],
                    //             width: 1,
                    //             type: 'solid'
                    //         }
                    //     },
                    // },
                    // series: [{
                    //     name: "测试产出",
                    //     data: [33, 23, 19, 34, 29, 35, 46, 38, 36, 28, 39, 38],
                    //     itemStyle: {
                    //         color: 'rgba(0, 97, 255, 1)'
                    //     },
                    //     type: 'bar',
                    //     barWidth: "20"
                    // }]
                    tooltip: {
                        trigger: 'axis'
                    },
                    legend: {
                        show: false,
                        data: [this.$t('mu_eptgreenrate1')],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '10%',
                        bottom: '3%',
                        top: '8%',
                        containLabel: true
                    },
                    xAxis: {
                        type: 'category',
                        boundaryGap: true,
                        splitLine: {
                            show: false
                        },
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: day7
                    },
                    yAxis: {
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: true,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                        type: 'value'
                    },
                    series: [
                        {
                            name: 'Shipment',
                            type: 'line',
                            symbol: 'none',
                            data: [75, 86, 76, 68, 76, 87, 98],
                            smooth: true,
                            markLine: {
                                symbol: 'none',
                                label: {
                                    color: '#FF1D00',
                                    fontSize: 12,
                                    formatter: this.$t('tb_menu_lowerlimit60')
                                },
                                lineStyle: {
                                    type: 'solid',
                                    color: '#FF1D00',
                                    width: 1
                                },
                                data: [
                                    {
                                        yAxis: '80',
                                        lineStyle: {color: '#FF1D00'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Limit(80)', fontSize: 10}
                                    },
                                    // {
                                    //     yAxis: '100',
                                    //     lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                                    //     label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '目标(100)', fontSize: 10}
                                    // }
                                ]
                            },
                            lineStyle: {
                                color: 'rgba(91, 247, 249, 1)'
                            }
                        }
                    ]
                },
                //昨日出货
                outPutYesterday: {
                    series: [{
                        type: 'gauge',
                        progress: {
                            show: true,
                            width: 18
                        },
                        min: 0,
                        max: 999,
                        axisLine: {
                            lineStyle: {
                                color: [
                                    [1, new echarts.graphic.LinearGradient(0, 0, 1, 0, [
                                        {
                                            offset: 0.1,
                                            color: "#AAF02E"
                                        },
                                        {
                                            offset: 0.3,
                                            color: "#CEE326"
                                        },
                                        {
                                            offset: 0.6,
                                            color: "#EBD212"
                                        },
                                        {
                                            offset: 1,
                                            color: "#FF6A00"
                                        }
                                    ])
                                    ]
                                ],
                                opacity: 0.8,

                                shadowBlur: 20,
                                shadowColor: "#fff",
                                width: 10,
                            }
                        },
                        axisTick: {
                            show: false
                        },
                        splitLine: {
                            length: 15,
                            lineStyle: {
                                width: 0,
                                color: '#999'
                            }
                        },
                        axisLabel: {
                            show: false,
                            distance: 25,
                            color: '#999',
                            fontSize: 10
                        },
                        anchor: {
                            show: true,
                            showAbove: true,
                            size: 25,
                            itemStyle: {
                                borderWidth: 10
                            }
                        },
                        title: {
                            show: false
                        },
                        detail: {
                            valueAnimation: true,
                            fontSize: 40,
                            show: false,
                            offsetCenter: [0, '80%']
                        },
                        data: [{
                            value: 30
                        }]
                    }]
                },
                //月出货
                outPutMonth: {
                    series: [{
                        type: 'gauge',
                        progress: {
                            show: true,
                            width: 18
                        },
                        min: 0,
                        max: 99999,
                        axisLine: {
                            lineStyle: {
                                color: [
                                    [1, new echarts.graphic.LinearGradient(0, 0, 1, 0, [
                                        {
                                            offset: 0.1,
                                            color: "#AAF02E"
                                        },
                                        {
                                            offset: 0.3,
                                            color: "#CEE326"
                                        },
                                        {
                                            offset: 0.6,
                                            color: "#EBD212"
                                        },
                                        {
                                            offset: 1,
                                            color: "#FF6A00"
                                        }
                                    ])
                                    ]
                                ],
                                opacity: 0.8,

                                shadowBlur: 20,
                                shadowColor: "#fff",
                                width: 10,
                            }
                        },
                        axisTick: {
                            show: false
                        },
                        splitLine: {
                            length: 15,
                            lineStyle: {
                                width: 0,
                                color: '#999'
                            }
                        },
                        axisLabel: {
                            show: false,
                            distance: 25,
                            color: '#999',
                            fontSize: 10
                        },
                        anchor: {
                            show: true,
                            showAbove: true,
                            size: 25,
                            itemStyle: {
                                borderWidth: 10
                            }
                        },
                        title: {
                            show: false
                        },
                        detail: {
                            valueAnimation: true,
                            fontSize: 40,
                            show: false,
                            offsetCenter: [0, '80%']
                        },
                        data: [{
                            value: 15580
                        }]
                    }]
                },
                //月不良数
                outPutMonthNG: {
                    series: [{
                        type: 'gauge',
                        progress: {
                            show: true,
                            width: 18
                        },
                        min: 0,
                        max: 999,
                        axisLine: {
                            lineStyle: {
                                color: [
                                    [1, new echarts.graphic.LinearGradient(0, 0, 1, 0, [
                                        {
                                            offset: 0.1,
                                            color: "#AAF02E"
                                        },
                                        {
                                            offset: 0.3,
                                            color: "#CEE326"
                                        },
                                        {
                                            offset: 0.6,
                                            color: "#EBD212"
                                        },
                                        {
                                            offset: 1,
                                            color: "#FF6A00"
                                        }
                                    ])
                                    ]
                                ],
                                opacity: 0.8,

                                shadowBlur: 20,
                                shadowColor: "#fff",
                                width: 10,
                            }
                        },
                        axisTick: {
                            show: false
                        },
                        splitLine: {
                            length: 15,
                            lineStyle: {
                                width: 0,
                                color: '#999'
                            }
                        },
                        axisLabel: {
                            show: false,
                            distance: 25,
                            color: '#999',
                            fontSize: 10
                        },
                        anchor: {
                            show: true,
                            showAbove: true,
                            size: 25,
                            itemStyle: {
                                borderWidth: 10
                            }
                        },
                        title: {
                            show: false
                        },
                        detail: {
                            valueAnimation: true,
                            fontSize: 40,
                            show: false,
                            offsetCenter: [0, '80%']
                        },
                        data: [{
                            value: 600
                        }]
                    }]
                },
                //设备MTBA/F
                eqpMTBAF: {
                    tooltip: {
                        trigger: 'axis'
                    },
                    legend: {
                        show: false,
                        data: ['MTBA/F'],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '10%',
                        bottom: '3%',
                        top: '8%',
                        containLabel: true
                    },
                    xAxis: {
                        type: 'category',
                        boundaryGap: true,
                        splitLine: {
                            show: false
                        },
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: day7
                    },
                    yAxis: {
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: true,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                        type: 'value'
                    },
                    series: [
                        {
                            name: 'MTBA/F',
                            type: 'line',
                            symbol: 'none',
                            data: [67, 66, 58, 74, 88, 67, 56],
                            smooth: true,
                            markLine: {
                                symbol: 'none',
                                label: {
                                    color: '#FF1D00',
                                    fontSize: 12,
                                    formatter: this.$t('tb_menu_lowerlimit60')
                                },
                                lineStyle: {
                                    type: 'solid',
                                    color: '#FF1D00',
                                    width: 1
                                },
                                data: [
                                    {
                                        yAxis: '60',
                                        lineStyle: {color: '#FF1D00'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Limit(60)', fontSize: 10}
                                    },
                                    {
                                        yAxis: '80',
                                        lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Goal(80)', fontSize: 10}
                                    }]
                            },
                            lineStyle: {
                                color: 'rgba(91, 247, 249, 1)'
                            }
                        }
                    ]
                },
                //设备程序对比
                eqpProcesscheck: {
                    tooltip: {
                        trigger: 'axis',
                        axisPointer: {
                            type: 'cross',
                            label: {
                                backgroundColor: '#6a7985'
                            }
                        }
                    },
                    legend: {
                        data: ['WS', 'WB', 'MK', 'TF', 'BG', 'DB', 'MD', 'TIN'],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '4%',
                        bottom: '3%',
                        containLabel: true
                    },
                    xAxis: [
                        {
                            axisLabel: {
                                show: true,
                                textStyle: {
                                    color: '#AAA'
                                }
                            },
                            type: 'category',
                            boundaryGap: false,
                            data: day7,
                            splitLine: {
                                show: false
                            },
                        }
                    ],
                    yAxis: [
                        {
                            axisLabel: {
                                show: false,
                                textStyle: {
                                    color: '#AAA'
                                }
                            },
                            type: 'value',
                            splitLine: {
                                show: false
                            },
                        }
                    ],
                    series: [
                        {
                            name: 'WS',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [12, 13, 11, 14, 9, 23, 2]
                        },
                        {
                            name: 'WB',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [20, 12, 11, 24, 20, 3, 30]
                        },
                        {
                            name: 'MK',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [10, 2, 1, 4, 10, 30, 10]
                        },
                        {
                            name: 'TF',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [30, 2, 31, 34, 90, 30, 20]
                        },
                        {
                            name: 'BG',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            label: {
                                show: true,
                                position: 'top'
                            },
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [20, 2, 1, 34, 10, 10, 20]
                        },
                        {
                            name: 'DB',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [10, 23, 21, 14, 10, 30, 40]
                        },
                        {
                            name: 'MD',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [20, 32, 1, 34, 30, 30, 20]
                        },
                        {
                            name: 'TIN',
                            type: 'line',
                            stack: this.$t('tb_menu_total'),
                            label: {
                                show: true,
                                position: 'top'
                            },
                            areaStyle: {},
                            emphasis: {
                                focus: 'series'
                            },
                            showSymbol: false,
                            data: [20, 32, 1, 4, 10, 10, 20]
                        }
                    ]
                },
                //设备报警统计分析
                eqpAlarm: {
                    tooltip: {
                        trigger: 'axis'
                    },
                    legend: {
                        show: false,
                        data: ['Alarm'],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '10%',
                        bottom: '3%',
                        top: '8%',
                        containLabel: true
                    },
                    xAxis: {
                        type: 'category',
                        boundaryGap: true,
                        splitLine: {
                            show: false
                        },
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: day7
                    },
                    yAxis: {
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: true,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                        type: 'value'
                    },
                    series: [
                        {
                            name: 'Alarm',
                            type: 'line',
                            symbol: 'none',
                            data: [57, 86, 48, 54, 43, 47, 46],
                            smooth: true,
                            markLine: {
                                symbol: 'none',
                                label: {
                                    color: '#FF1D00',
                                    fontSize: 12,
                                    formatter: this.$t('tb_menu_lowerlimit60')
                                },
                                lineStyle: {
                                    type: 'solid',
                                    color: '#FF1D00',
                                    width: 1
                                },
                                data: [
                                    {
                                        yAxis: '60',
                                        lineStyle: {color: 'rgba(255, 162, 0, 1)'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Limit(60)', fontSize: 10}
                                    }]
                            },
                            lineStyle: {
                                color: '#FF1D00'
                            }
                        }
                    ]
                },
                //综合稼动率
                eqpComprehensiveEfficiencyoption: {
                    tooltip: {
                        trigger: 'axis'
                    },
                    legend: {
                        show: false,
                        data: ['OEE'],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '10%',
                        bottom: '3%',
                        top: '8%',
                        containLabel: true
                    },
                    xAxis: {
                        type: 'category',
                        boundaryGap: true,
                        splitLine: {
                            show: false
                        },
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: day12
                    },
                    yAxis: {
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: true,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                        type: 'value'
                    },
                    series: [
                        {
                            name: 'OEE',
                            type: 'line',
                            symbol: 'none',
                            data: [67, 66, 58, 74, 88, 67, 56, 76, 78, 76, 77, 80],
                            smooth: true,
                            markLine: {
                                symbol: 'none',
                                label: {
                                    color: '#FF1D00',
                                    fontSize: 12,
                                    formatter: this.$t('tb_menu_lowerlimit60')
                                },
                                lineStyle: {
                                    type: 'solid',
                                    color: '#FF1D00',
                                    width: 1
                                },
                                data: [
                                    {
                                        yAxis: '60',
                                        lineStyle: {color: '#FF1D00'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Limit(60)', fontSize: 10}
                                    },
                                    {
                                        yAxis: '80',
                                        lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Goal(80)', fontSize: 10}
                                    }]
                            },
                            lineStyle: {
                                color: 'rgba(91, 247, 249, 1)'
                            }
                        }
                    ]
                },
                //绿灯统计率
                eqpGreen: {
                    tooltip: {
                        trigger: 'axis'
                    },
                    legend: {
                        show: false,
                        data: [this.$t('mu_eptgreenrate1')],
                        textStyle: {
                            color: '#AAA'
                        }
                    },
                    grid: {
                        left: '3%',
                        right: '10%',
                        bottom: '3%',
                        top: '8%',
                        containLabel: true
                    },
                    xAxis: {
                        type: 'category',
                        boundaryGap: true,
                        splitLine: {
                            show: false
                        },
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        data: day7
                    },
                    yAxis: {
                        axisLabel: {
                            show: true,
                            textStyle: {
                                color: '#AAA'
                            }
                        },
                        splitLine: {
                            show: true,
                            lineStyle: {
                                color: ['#333'],
                                width: 1,
                                type: 'solid'
                            }
                        },
                        type: 'value'
                    },
                    series: [
                        {
                            name: 'Green Light',
                            type: 'line',
                            symbol: 'none',
                            data: [85, 86, 86, 88, 86, 87, 88],
                            smooth: true,
                            markLine: {
                                symbol: 'none',
                                label: {
                                    color: '#FF1D00',
                                    fontSize: 12,
                                    formatter: this.$t('tb_menu_lowerlimit60')
                                },
                                lineStyle: {
                                    type: 'solid',
                                    color: '#FF1D00',
                                    width: 1
                                },
                                data: [
                                    {
                                        yAxis: '85',
                                        lineStyle: {color: '#FF1D00'},
                                        label: {color: 'rgba(255, 255, 255, 0.74)', formatter: 'Limit(85)', fontSize: 10}
                                    },
                                    // {
                                    //     yAxis: '100',
                                    //     lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                                    //     label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '目标(100)', fontSize: 10}
                                    // }
                                ]
                            },
                            lineStyle: {
                                color: 'rgba(91, 247, 249, 1)'
                            }
                        }
                    ]
                },
                eqpList: [
                    {state: "RUN", eqpId: "HWB0001", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0002", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0003", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0004", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0005", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0006", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0007", stateCn: "Run"},
                    {state: "DOWN", eqpId: "HWB0008", stateCn: "Stop"},
                    {state: "RUN", eqpId: "HWB0009", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0010", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0011", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0012", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0013", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0014", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0015", stateCn: "Run"},
                    {state: "IDLE", eqpId: "HWB0016", stateCn: "Error"},
                    {state: "RUN", eqpId: "HWB0017", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0018", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0019", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0020", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0021", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0022", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0023", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0024", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0025", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0026", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0027", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0028", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0029", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0030", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0031", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0032", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0033", stateCn: "Run"},
                    {state: "PM", eqpId: "HWB0034", stateCn: "IDLE"},
                    {state: "RUN", eqpId: "HWB0035", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0036", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0037", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0038", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0039", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0040", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0041", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0042", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0043", stateCn: "Run"},
                    {state: "PM", eqpId: "HWB0044", stateCn: "IDLE"},
                    {state: "RUN", eqpId: "HWB0045", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0046", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0047", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0048", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0049", stateCn: "Run"},
                    {state: "PM", eqpId: "HWB0050", stateCn: "IDLE"},
                    {state: "RUN", eqpId: "HWB0051", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0052", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0053", stateCn: "Run"},
                    {state: "RUN", eqpId: "HWB0054", stateCn: "Run"},
                ],
                currentEqpList: [[{state: "RUN", eqpId: "HWB0001"}]],
                currentEqpIndex: 0
            }
        },
        created() {
            this.getCurrentEqpList();
            this.getHours12();
            this.getDay7();
            this.getDay12();
            this.getDayNight();
            this.groupState = "1";
            this.refreshDate();
            new DevicePixelRatio().init();
        },
        mounted() {
            window.setInterval(this.getCurrentEqpList, 3000);
            window.setInterval(this.refreshChart, 300000);
            this.refreshChart();
            this.refreshDate();
        },
        methods: {
            changeFullScreen() {
                this.fullScreen = this.fullScreen == "fullScreen" ? "" : "fullScreen";
            },
            getCurrentEqpList() {
                let tmpArr = this.eqpList.slice(this.currentEqpIndex * 36, this.currentEqpIndex * 36 + 36);
                if (this.currentEqpIndex * 36 + 36 <= this.eqpList.length) {
                    this.currentEqpIndex++;
                } else {
                    this.currentEqpIndex = 0;
                }
                let newCurrentEqpList = [];
                for (let index = 0; index < tmpArr.length;) {
                    let tmpArr2 = [];
                    for (let index2 = 0; index2 < 6; index2++ , index++) {
                        if (index > tmpArr.length) {
                            continue;
                        } else {
                            tmpArr2.push(tmpArr[index]);
                        }
                    }
                    newCurrentEqpList.push(tmpArr2);
                }
                this.currentEqpList = newCurrentEqpList;
                console.log(this.currentEqpList);

            },
            getDay7() {
                day7 = this.getDay(7);
            },
            getDay12() {
                day12 = this.getDay(12);
            },
            getDay(count) {
                let newArr = [];
                for (let i = 0; i < count; i++) {
                    var time = (new Date).getTime() - 24 * 60 * 60 * 1000 * i;
                    var yesterday = new Date(time);
                    yesterday = (yesterday.getMonth() > 9 ? (yesterday.getMonth() + 1) : "0" + (yesterday.getMonth() + 1)) + "/" + (yesterday.getDate() > 9 ? (yesterday.getDate()) : "0" + (yesterday.getDate()));
                    newArr.push(yesterday);
                }
                return newArr.reverse();
            },
            getHours12() {
                let now = new Date();
                let nowHour = now.getHours();
                let newARR = [];
                for (let i = 0; i < 12; i++) {
                    if (nowHour - 1 > 0) {
                        newARR.push(--nowHour);
                    } else {
                        nowHour = 23;
                        newARR.push(nowHour);
                    }
                }
                hours12 = newARR.reverse();
            },
            getDayNight(){
                let now = new Date()
                let nowDate = now.getDate();
                let nowHour = now.getHours();
                let dnArr = [];
                if(nowHour >= 20 && nowDate == now.getDate()){
                    dnArr.push(nowDate + 'N')
                    dnArr.push(nowDate + 'D')
                }else{
                    dnArr.push(nowDate + 'D')
                }
                if(dnArr.length == 2){
                    dnArr.push(nowDate-1 + 'N')
                    dnArr.push(nowDate-1 + 'D')
                    dnArr.push(nowDate-2 + 'N')
                    dnArr.push(nowDate-2 + 'D')
                    dnArr.push(nowDate-3 + 'N')
                    dnArr.push(nowDate-3 + 'D')
                    dnArr.push(nowDate-4 + 'N')
                    dnArr.push(nowDate-4 + 'D')
                    dnArr.push(nowDate-5 + 'N')
                    dnArr.push(nowDate-5 + 'D')
                }else{
                    dnArr.push(nowDate-1 + 'N')
                    dnArr.push(nowDate-1 + 'D')
                    dnArr.push(nowDate-2 + 'N')
                    dnArr.push(nowDate-2 + 'D')
                    dnArr.push(nowDate-3 + 'N')
                    dnArr.push(nowDate-3 + 'D')
                    dnArr.push(nowDate-4 + 'N')
                    dnArr.push(nowDate-4 + 'D')
                    dnArr.push(nowDate-5 + 'N')
                    dnArr.push(nowDate-5 + 'D')
                    dnArr.push(nowDate-6 + 'N')
                }
                daynight = dnArr.reverse();
            },
            refreshChart() {
                this.getHours12();
                this.getDay7();
                this.getDay12();
                this.refreshDate();
                this.getDayNight();
                this.groupState = '' + this.groupStateIndex++;
                this.eqpEfficiencyoption.xAxis.data = day7;
                this.eqpMTBAF.xAxis.data = day7;
                this.eqpProcesscheck.xAxis[0].data = day7;
                this.eqpAlarm.xAxis.data = day7;
                this.eqpComprehensiveEfficiencyoption.xAxis.data = day12;
                this.grindingOut.xAxis.data = daynight;
                this.encOut.xAxis.data = daynight;
                this.testOut.xAxis.data = day7;

                this.eqpGreen.xAxis.data = day7;

            },
            refreshDate() {
                let time = (new Date).getTime();
                let date = new Date(time);
                this.nowDate = date.getFullYear() + "/" + (date.getMonth() > 9 ? (date.getMonth() + 1) : "0" + (date.getMonth() + 1)) + "/" + (date.getDate() > 9 ? (date.getDate()) : "0" + (date.getDate()));
                let now = new Date();
                let day = now.getDay();
                let weeks = new Array("SUN", "MON", "TUE", "WED", "THU", "FRI", "SAT");
                this.nowWeek = weeks[day];  
                function checkTime(i)
                {
                    if(i<10)
                    {i="0"+i}
                    return i
                }
                this.nowTime=(new Date).getHours() + ":"+ checkTime((new Date).getMinutes());   
            }
        }
    }
</script>

<style lang="scss">
    #commandCenterBoard {
        width: 1920px;
        height: 1080px;
        color: #AAA;
        background-image: url("../../assets/board/hismibg.png");

        .chart_box {
            width: 474px;
            height: 238px;
            margin-top: 12px;
        }

        .chart_title {
            width: 100%;
            height: 30px;
            font-weight: 600;
            letter-spacing: 1px;
            background-image: linear-gradient(90deg, rgba(53, 143, 255, 1), rgba(0, 234, 255, 1), rgba(1, 170, 255, 1));
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            text-fill-color: transparent;
            padding-left: 10px;
            line-height: 30px;
        }

        .chart_content {
            width: 100%;
            height: 208px;

            #outPutChartbox {
                height: 168px;

                .outPutChart {
                    height: 100%;
                    padding-left: 70px !important;
                }
            }

            #outPutTitlebox {
                height: 40px;

                .outPutTitle {
                    height: 100%;
                    padding-left: 20px !important;
                    text-align: left;

                    .outPutTitleName {
                        width: 70px;
                        height: 40px;
                        font-size: 16px;
                        float: left;
                        line-height: 40px;
                        margin-right: 10px;
                    }

                    .outPutTitleQty {
                        width: 28px;
                        height: 40px;
                        margin-left: 5px;
                        float: left;
                        background-image: linear-gradient(180deg, rgba(8, 39, 95, 1), rgba(11, 38, 91, 1));
                        text-align: center;
                        line-height: 40px;
                        font-size: 25px;
                        font-weight: 600;
                    }
                }
            }

        }

        #cc_left {
            width: 474px;
            height: 1080px;
            margin-left: 19px;
            float: left;
            padding-top: 34px;
        }

        #cc_left > .chart_box:nth-child(1) {
            height: 259px;

            .chart_content {
                height: 229px;
            }
        }

        #cc_center {
            width: 917px;
            height: 1080px;
            margin-left: 10px;
            float: left;

            #cctitle_box {
                height: 55px;
                width: 917px;
                margin-top: 12px;
                /*margin-left: 165px;*/
                padding-top: 8px;

                #cctitle_date {
                    width: 165px;
                    height: 37px;
                    float: left;
                    padding-top: 20px;
                    text-align: center;
                    font-weight: 600;
                }

                #cctitle_logo {
                    width: 47.94px;
                    height: 37px;
                    background-image: url("../../assets/board/logo.png");
                    background-repeat:no-repeat;
                    margin-left: 45px;
                    float: left;
                }

                #cctitle_content {
                    width: 480px;
                    height: 50px;
                    font-size: 21px;
                    font-weight: 600;                    
                    float: left;
                    text-align:center;                                                                            
                    margin-top: -8px;
                    padding-top: 10px;
                    padding-left: 10px;
                    letter-spacing: 9px;
                    background-image: linear-gradient(180deg, rgba(69, 208, 241, 1), rgba(23, 123, 247, 1));
                    -webkit-background-clip: text;
                    -webkit-text-fill-color: transparent;
                    text-fill-color: transparent;
                }

                #cctitle_week {
                    float: left;
                    height: 37px;
                    padding-top: 20px;
                    margin-left: 50px;
                    width: 125px;
                    text-align: center;
                    font-weight: 600;
                }
            }

            #cctitle_box:hover {
                cursor: pointer;
            }

            #eqplist_box {
                height: 488px;
                width: 900px;
                padding-top: 10px;

                .eqp_box {
                    padding-left: 15px;
                }

                .el-row {
                    margin-bottom: 10px;

                    &:last-child {
                        margin-bottom: 0;
                    }
                }

                .eqp_box .el-row {
                    margin-bottom: 5px !important;
                }

                .grid-content {
                    height: 71px;
                    width: 139px;
                    padding-top: 10px;
                }

                .row-bg {
                    padding: 10px 0;
                    background-color: #f9fafc;
                }

            }
        }

        #cc_center > .chart_box {
            width: 917px;
        }

        #cc_right {
            width: 474px;
            height: 1080px;
            margin-left: 8px;
            float: left;
            padding-top: 34px;
        }

        #cc_right > .chart_box:nth-child(1) {
            height: 259px;

            .chart_content {
                height: 229px;
            }
        }
    }

    .eqpdown {
        background: url("../../assets/board/eqpdown.png") no-repeat 100% 100%;

        .eqp_light {
            background-color: #777;
        }

        .eqp_box:last-child {
            color: #777;
        }
    }

    .eqpidle {
        background: url("../../assets/board/eqppm.png") no-repeat 100% 100%;

        .eqp_light {
            background-color: rgba(251, 54, 54, 1);
        }

        .eqp_box:last-child {
            color: rgba(251, 54, 54, 1);
        }
    }

    .eqprun {
        background: url("../../assets/board/eqprun.png") no-repeat 100% 100%;

        .eqp_light {
            background-color: rgb(9, 126, 54);
        }

        .eqp_box:last-child {
            color: rgb(9, 126, 54);
        }
    }

    .eqppm {
        background: url("../../assets/board/eqpidle.png") no-repeat 100% 100%;

        .eqp_light {
            background-color: rgba(255, 217, 61, 1);
        }

        .eqp_box:last-child {
            color: rgba(255, 217, 61, 1);
        }
    }

    .fullScreen {
        position: absolute;
        top: -70px;
        left: -65px;
        z-index: 9999;
    }
</style>