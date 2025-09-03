<template>
<!-- 看板1 -->
  <div id="commandCenterBoard" :class="fullScreen">
    <div id="cc_left">
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_eqpeffanaly') }}
        </div>
        <div class="chart_content">
          <v-echart :options="eqpEfficiencyoption" :group="groupState"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_eqpMTBA/F') }}
        </div>
        <div class="chart_content">
          <v-echart :options="eqpMTBAF" :group="groupState"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_eqpalarmaly') }}
        </div>
        <div class="chart_content">
          <v-echart :options="eqpAlarm" :group="groupState"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_ppcheckaly') }}
        </div>
        <div class="chart_content">
          <v-echart :options="eqpProcessCheck" :group="groupState"></v-echart>
          <!--          <v-echart :group="groupState" id="checkerrorchart" ></v-echart>-->
        </div>
      </div>
    </div>
    <div id="cc_center">
      <div id="cctitle_box" @click="changeFullScreen()">
        <div id="cctitle_date">
          <el-row>
            <div>{{ nowDate }}</div>
          </el-row>
          <el-row>
            <div>{{ nowWeek }}</div>
          </el-row>
        </div>
        <div id="cctitle_logo"></div>
        <div id="cctitle_content">
          <div class="cctitle_content_1">{{$t('tb_menu_commandcenter')}}</div>
          <div class="cctitle_content_2">XinXiang Situation Center</div>
        </div>
        <div id="cctitle_time">{{ nowTime }}</div>
      </div>
      <div id="eqplist_box">
        <el-row type=flex :gutter="10" v-for="(item,index) in currentEqpList" :key="index" class="eqp_box_list">
          <el-col v-for="(item2,index) in item" :key="index" style="width: 92px">
            <div class="grid-content bg-purple"
                 :class="{'eqpdown':item2.EQP_STATE=='DOWN','eqpoffline':item2.EQP_STATE=='OFFLINE','eqprun':item2.EQP_STATE=='RUN','eqpidle':item2.EQP_STATE=='IDLE',}">
              <el-row class="eqp_box">
                <div class="eqp_light"
                     style="float: left;width: 7px;height: 7px;margin-top: 3px"></div>
                <div style="float: left;padding-left: 5px;">{{ item2.EQP_STATE_SPEC }}</div>
              </el-row>
              <el-row class="eqp_box">
                <div style="float: none;">{{ item2.EQP_ID }}</div>
              </el-row>
            </div>
          </el-col>
        </el-row>
      </div>

      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_oeetrend') }}
        </div>
        <div class="chart_content">
          <v-echart :options="eqpComprehensiveEfficiencyoption" :group="groupState"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_shipment') }}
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
              <div class="outPutTitleName">{{ $t('bd_weekship') }}</div>
              <div class="outPutTitleQty">{{this.weekOut[0]}} KK</div>
            </el-col>
            <el-col :span="8" class="outPutTitle">
              <div class="outPutTitleName">{{ $t('bd_monthship') }}</div>
              <div class="outPutTitleQty">{{this.monthOut[0]}} KK</div>
            </el-col>
            <el-col :span="8" class="outPutTitle">
              <div class="outPutTitleName">{{ $t('bd_yearship') }}</div>
              <div class="outPutTitleQty">{{this.yearOut[0]}} KK</div>
            </el-col>
          </el-row>
        </div>
      </div>
    </div>
    <div id="cc_right">
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_bgwsaly') }}
        </div>
        <div class="chart_content">
          <v-echart :options="grindingOut" :group="groupState"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_dbwbaly') }}
        </div>
        <div class="chart_content">
          <v-echart :options="encOut" :group="groupState"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_greentrend') }}
        </div>
        <div class="chart_content">
          <v-echart :group="groupState" id="greenRatechart"></v-echart>
        </div>
      </div>
      <div class="chart_box">
        <div class="chart_title">
          {{ $t('bd_daliyout') }}
        </div>
        <div class="chart_content">
          <v-echart :options="testOut" :group="groupState"></v-echart>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import echarts from 'echarts'

let hours12 = ['23', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11'];
let day12 = ['8/9', '8/10', '8/11', '8/12', '8/13', '8/14', '8/15', '8/16', '8/17', '8/18', '8/19', '8/20'];
let day7 = ['8/14', '8/15', '8/16', '8/17', '8/18', '8/19', '8/21'];
let day7T = [];
let hours8 = [];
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
      nowTime: "",
      //设备效率
      eqpEfficiencyoption: {
        tooltip: {
          trigger: 'axis'
        },
        legend: {
          data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Bonding'), this.$t('tb_menu_Plasticpackaging'), '电镀', this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement')],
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
            },
          },
          splitLine: {
            show: true,
            lineStyle: {
              color: ['#333'],
              width: 1,
              type: 'solid'
            }
          },
          type: 'value',
        },
        series: [
          {
            name: this.$t('tb_menu_Scribe'),
            type: 'line',
            symbol: 'none',
            data: [67, 66, 58, 74, 88, 67, 56],
            // data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#556B2F',
                lineStyle: {
                  color: '#556B2F'
                }
              }
            },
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
                // color: '#FF1D00',
                width: 1
              },
              data: [
                {
                  yAxis: '65',
                  lineStyle: {color: '#FF1D00'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_warning65'), fontSize: 10}
                },
                {
                  yAxis: '90',
                  lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_Target (90)'), fontSize: 10}
                }]
            }
          },
          {
            name: this.$t('tb_menu_Grindingplate'),
            type: 'line',
            symbol: 'none',
            data: [77, 66, 78, 76, 86, 85, 79],
            // data: [],
            smooth: true,
            itemStyle: {
              normal: {

                color: '#9AC0CD',
                lineStyle: {
                  color: '#1C86EE'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_dieattaching'),
            type: 'line',
            symbol: 'none',
            // data: [76, 54, 68, 69, 67, 67, 70],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FF8C00',
                lineStyle: {
                  color: '#FF8C00'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Bonding'),
            type: 'line',
            symbol: 'none',
            // data: [56, 80, 78, 46, 64, 70, 74],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FFD700',
                lineStyle: {
                  color: '#FFD700'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Plasticpackaging'),
            type: 'line',
            symbol: 'none',
            // data: [80, 87, 88, 83, 84, 89, 79],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#32CD32',
                lineStyle: {
                  color: '#32CD32'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_electroplate'),
            type: 'line',
            symbol: 'none',
            // data: [77, 66, 73, 74, 79, 59, 70],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#104E8B',
                lineStyle: {
                  color: '#104E8B'
                }
              }
            },
          },
          {
            name: this.$t('frm_item_print'),
            type: 'line',
            symbol: 'none',
            // data: [77, 80, 85, 76, 79, 65, 74],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#2B2B2B',
                lineStyle: {
                  color: '#2B2B2B'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Cutreinforcement'),
            type: 'line',
            symbol: 'none',
            // data: [53, 67, 68, 64, 69, 80, 82],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#473C8B',
                lineStyle: {
                  color: '#473C8B'
                }
              }
            },
          },
        ]
      },
      hours12: ['23', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11'],
      //封装产出
      encOut: {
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
            },
            fontSize: 8
          },
          data: hours12
        },
        yAxis: {
          type: 'value',
          axisLabel: {
            show: true,
            textStyle: {
              color: '#AAA'
            },
            formatter:'{value}KK'
          },
          splitLine: {
            show: false,
            lineStyle: {
              color: ['#333'],
              width: 1,
              type: 'solid'
            }
          },
          // max:8,
          // min:0,
          splitNumber:4
        },
        legend: {
          data: [this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Bonding')],
          textStyle: {
            color: '#AAA'
          } 
        },
        series: [{
          name: this.$t('tb_menu_dieattaching'),
          data: [6.40, 6.53, 6.32, 6.74, 6.38, 6.50, 6.34, 6.33, 6.25,6.89, 6.86, 2.22],
          itemStyle: {
            color: 'rgba(0, 97, 255, 1)'
          },
          barGap: 0,
          type: 'bar',
          barWidth: "10"
        },
          {
            name: this.$t('tb_menu_Bonding'),
            data: [6.97, 7.02, 6.87, 6.83, 6.60, 6.54, 6.29, 6.13, 6.11, 6.94, 6.71, 2.12],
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
        grid:{
          x:50,
        },
        xAxis: {
          type: 'category',
          axisLabel: {
            show: true,
            textStyle: {
              color: '#AAA'
            },
            fontSize: 8
          },
          data: hours12
        },
        yAxis: {
          type: 'value',
          axisLabel: {
            show: true,
            textStyle: {
              color: '#AAA'
            },
            formatter:'{value}KK'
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
          data: [this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_Scribe')],
          textStyle: {
            color: '#AAA'
          }
        },
        series: [{
          name: this.$t('tb_menu_Grindingplate'),
          data: [8.15, 7.23, 6.35, 7.51, 7.63, 7.10, 6.86, 6.51, 6.53, 6.81, 7.11, 3.12],
          itemStyle: {
            color: 'rgba(0, 97, 255, 1)'
          },
          barGap: 0,
          type: 'bar',
          barWidth: "10"
        },
          {
            name: this.$t('tb_menu_Scribe'),
            data: [7.98, 7.11, 6.58, 7.64, 7.58, 6.92, 6.76, 6.74, 6.46, 6.99, 6.86, 2.62],
            itemStyle: {
              color: 'rgb(255,140,0)'
            },
            type: 'bar',
            barWidth: "10"
          }
        ]
      },
      //日别出货量
      testOut: {
        tooltip: {
          trigger: 'axis'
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
            },
            formatter:'{value}KK',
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
            name: '出货量',
            type: 'line',
            symbol: 'none',
            data: [13.96, 13.89, 13.43, 12.82, 12.24, 13.65, 5.12],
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
                  yAxis: '13',
                  lineStyle: {color: '#FF1D00'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '目标(13)', fontSize: 10}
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
          data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Bonding'), this.$t('tb_menu_Plasticpackaging'), '电镀', this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement')],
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
            name: this.$t('tb_menu_Scribe'),
            type: 'line',
            symbol: 'none',
            // data: [67, 66, 58, 74, 88, 67, 56],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#556B2F',
                lineStyle: {
                  color: '#556B2F'
                }
              }
            },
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
                // color: '#FF1D00',
                width: 1
              },
              data: [
                // {
                //   yAxis: '20',
                //   lineStyle: {color: '#FF1D00'},
                //   label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '警示(20)', fontSize: 10}
                // },
                {
                  yAxis: '60',
                  lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_Target (60)'), fontSize: 10}
                }]
            }
          },
          {
            name: this.$t('tb_menu_Grindingplate'),
            type: 'line',
            symbol: 'none',
            // data: [77, 66, 78, 76, 86, 85, 79],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {

                color: '#9AC0CD',
                lineStyle: {
                  color: '#1C86EE'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_dieattaching'),
            type: 'line',
            symbol: 'none',
            // data: [76, 54, 68, 69, 67, 67, 70],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FF8C00',
                lineStyle: {
                  color: '#FF8C00'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Bonding'),
            type: 'line',
            symbol: 'none',
            // data: [56, 80, 78, 46, 64, 70, 74],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FFD700',
                lineStyle: {
                  color: '#FFD700'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Plasticpackaging'),
            type: 'line',
            symbol: 'none',
            // data: [80, 87, 88, 83, 84, 89, 79],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#32CD32',
                lineStyle: {
                  color: '#32CD32'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_electroplate'),
            type: 'line',
            symbol: 'none',
            // data: [77, 66, 73, 74, 79, 59, 70],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#104E8B',
                lineStyle: {
                  color: '#104E8B'
                }
              }
            },
          },
          {
            name: this.$t('frm_item_print'),
            type: 'line',
            symbol: 'none',
            // data: [77, 80, 85, 76, 79, 65, 74],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#2B2B2B',
                lineStyle: {
                  color: '#2B2B2B'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Cutreinforcement'),
            type: 'line',
            symbol: 'none',
            // data: [53, 67, 68, 64, 69, 80, 82],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#473C8B',
                lineStyle: {
                  color: '#473C8B'
                }
              }
            },
          },
        ]
      },
      //设备报警统计
      eqpAlarm: {
        tooltip: {
          trigger: 'axis'
        },
        legend: {
          data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Bonding'), this.$t('tb_menu_Plasticpackaging'), '电镀', this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement')],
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
        // series: [
        // {
        //   name: this.$t('tb_menu_Scribe'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: this.alarmWaferSawCountList,
        //   smooth: true,
        //   markLine: {
        //     symbol: 'none',
        //     label: {
        //       color: '#FF1D00',
        //       fontSize: 12,
        //       formatter: this.$t('tb_menu_lowerlimit60')
        //     },
        //     lineStyle: {
        //       type: 'solid',
        //       color: '#FF1D00',
        //       width: 1
        //     },
        //     data: [
        //       {
        //         yAxis: '60',
        //         lineStyle: {color: '#FF1D00'},
        //         label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_warning60'), fontSize: 10}
        //       },
        //       {
        //         yAxis: '80',
        //         lineStyle: {color: 'rgba(23, 123, 247, 1)'},
        //         label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '目标(80)', fontSize: 10}
        //       }]
        //   }
        // },
        // {
        //   name: this.$t('tb_menu_Bonding'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: this.alarmWireBondCountList,
        //   smooth: true
        // },
        // {
        //   name: this.$t('frm_item_print'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: [0,0,0,0,0,0,0],//this.alarmMarkCountList,
        //   smooth: true
        // },
        // {
        //   name: this.$t('tb_menu_Cutreinforcement'),
        //   type: 'line',
        //   symbol: 'none',
        //   data:[0,0,0,0,0,0,0],//this.alarmTrimFormCountList,
        //   smooth: true
        // },
        // {
        //   name: this.$t('tb_menu_Grindingplate'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: [0,0,0,0,0,0,0],//this.alarmBackGridCountList,
        //   smooth: true
        // },
        // {
        //   name: this.$t('tb_menu_dieattaching'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: this.alarmDieBondCountList,
        //   smooth: true
        // },
        // {
        //   name: this.$t('tb_menu_Plasticpackaging'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: [0,0,0,0,0,0,0],//this.alarmMoldCountList,
        //   smooth: true
        // },
        // {
        //   name: this.$t('tb_menu_electroplate'),
        //   type: 'line',
        //   symbol: 'none',
        //   data: [0,0,0,0,0,0,0],//this.this.alarmPLTCountList,
        //   smooth: true
        // }
        // ]
        series: [
          {
            name: this.$t('tb_menu_Scribe'),
            type: 'line',
            symbol: 'none',
            // data: [67, 66, 58, 74, 88, 67, 56],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#556B2F',
                lineStyle: {
                  color: '#556B2F'
                }
              }
            },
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
                // color: '#FF1D00',
                width: 1
              },
              data: [
                {
                  yAxis: '2.2',
                  lineStyle: {color: '#FF1D00'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '警示(2.2)', fontSize: 10}
                },
                // {
                //   yAxis: '80',
                //   lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                //   label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '目标(80)', fontSize: 10}
                // }
              ]
            }
          },
          {
            name: this.$t('tb_menu_Grindingplate'),
            type: 'line',
            symbol: 'none',
            // data: [77, 66, 78, 76, 86, 85, 79],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {

                color: '#9AC0CD',
                lineStyle: {
                  color: '#1C86EE'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_dieattaching'),
            type: 'line',
            symbol: 'none',
            // data: [76, 54, 68, 69, 67, 67, 70],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FF8C00',
                lineStyle: {
                  color: '#FF8C00'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Bonding'),
            type: 'line',
            symbol: 'none',
            data: [],
            // data: [56, 80, 78, 46, 64, 70, 74],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FFD700',
                lineStyle: {
                  color: '#FFD700'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Plasticpackaging'),
            type: 'line',
            symbol: 'none',
            // data: [80, 87, 88, 83, 84, 89, 79],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#32CD32',
                lineStyle: {
                  color: '#32CD32'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_electroplate'),
            type: 'line',
            symbol: 'none',
            // data: [77, 66, 73, 74, 79, 59, 70],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#104E8B',
                lineStyle: {
                  color: '#104E8B'
                }
              }
            },
          },
          {
            name: this.$t('frm_item_print'),
            type: 'line',
            symbol: 'none',
            // data: [77, 80, 85, 76, 79, 65, 74],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#2B2B2B',
                lineStyle: {
                  color: '#2B2B2B'
                }
              }
            },
          },
          {
            name: this.$t('tb_menu_Cutreinforcement'),
            type: 'line',
            symbol: 'none',
            // data: [53, 67, 68, 64, 69, 80, 82],
            data: [],
            smooth: true,
            itemStyle: {
              normal: {
                color: '#473C8B',
                lineStyle: {
                  color: '#473C8B'
                }
              }
            },
          },
        ]
      },
      //设备程序对比
      eqpProcessCheck: {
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
          data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Plasticpackaging'), '电镀'],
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
            name: this.$t('tb_menu_Scribe'),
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
            name: this.$t('tb_menu_Bonding'),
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
            name: this.$t('frm_item_print'),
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
            name: this.$t('tb_menu_Cutreinforcement'),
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
            name: this.$t('tb_menu_Grindingplate'),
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
            name: this.$t('tb_menu_dieattaching'),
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
            name: this.$t('tb_menu_Plasticpackaging'),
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
            name: this.$t('tb_menu_electroplate'),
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
      //综合稼动率
      eqpComprehensiveEfficiencyoption: {
        tooltip: {
          trigger: 'axis'
        },
        legend: {
          show: false,
          data: ['综合稼动率'],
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
          type: 'value',
          // minInterval: 10,
          min:50,
          max:80,
          interval: 5
        },
        series: [
          {
            name: '综合稼动率',
            type: 'line',
            symbol: 'none',
            data: [],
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
                  yAxis: '50',
                  lineStyle: {color: '#FF1D00'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('b_menu_warning50'), fontSize: 10}
                },
                {
                  yAxis: '60',
                  lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_Target (60)'), fontSize: 10}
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
            name: this.$t('tb_menu_Thegreenlightison'),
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
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_Target (85)'), fontSize: 10}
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
      eqpList: [],
      greenRateWireBondCountList: [],
      greenRateDayWireBondCountList0: [],
      greenRateDayWireBondCountList1: [],
      greenRateDayWireBondCountList2: [],
      greenRateDayWireBondCountList3: [],
      greenRateDayWireBondCountList4: [],
      greenRateDayWireBondCountList5: [],
      greenRateDayWireBondCountList6: [],
      greenRateDayWireBondCountList7: [],
      greenRateWaferSawCountList: [],
      greenRateBondCountList: [],
      alarmWaferSawCountList: [],
      alarmDieBondCountList: [],
      alarmWireBondCountList: [],
      alarmBackGridCountList: [],
      alarmMoldCountList: [],
      alarmPLTCountList: [],
      alarmMarkCountList: [],
      alarmTrimFormCountList: [],
      checkFailWaferSawCountList: [],
      checkFailDieBondCountList: [],
      checkFailWireBondCountList: [],
      bg:[],
      ws:[],
      wb:[],
      db:[],
      dailyOut:[],
      yearOut:[],
      monthOut:[],
      weekOut:[],
      currentEqpList: [[{}]],
      currentEqpIndex: 0,
      groupName: 'CommandCenterMonitor',
      funcName: 'CommandCenterData'
    }
  },
  created() {
    this.getHours12();
    this.getDay7();
    this.getDay7T();
    this.getDay12();
    this.getDayNight();
    this.groupState = "1";
    this.refreshDate();
    this.getHours8();
    this.initChartDate();
  },
  watch: {
    //添加路由监听， 当离开当前页面时停止监听数据
    $route(to) {
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, this.funcName);
      else this.$signalR.startServiceMonitorListener(this.groupName, this.funcName);
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, this.funcName);
      else this.$signalR.startServiceMonitorListener(this.groupName, "AlarmCountData");
      // if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, this.funcName);
      // else this.$signalR.startServiceMonitorListener(this.groupName, "CheckFailData");
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, "EffData");
      else this.$signalR.startServiceMonitorListener(this.groupName, "EffData");
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, "MtbaData");
      else this.$signalR.startServiceMonitorListener(this.groupName, "MtbaData");
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, "AllOeeData");
      else this.$signalR.startServiceMonitorListener(this.groupName, "AllOeeData");
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, "GreenRateData");
      else this.$signalR.startServiceMonitorListener(this.groupName, "GreenRateData");
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, "GreenRateData");
      else this.$signalR.startServiceMonitorListener(this.groupName, "GreenRateDataDay");
      if (to.path !== '/commandCenter') this.$signalR.stopServiceMonitorListener(this.groupName, "OutPut");
      else this.$signalR.startServiceMonitorListener(this.groupName, "OutPut");
    }
  },
  mounted() {
    window.setInterval(this.refreshChart, 300000);
    this.refreshChart();
    window.setInterval(this.refreshDate, 10000);
    //获取当前程序进程ID. 防止把当前程序结束后无法访问管理后台
    this.$api.systemManagement.getCurrentProcessID().then(res => {
      this.processID = res.data;
    })
    //将SignalR发来的数据绑定图表
    this.$bus.$on(this.funcName, (obj) => this.bind_chart_data(obj));
    this.$bus.$on("AlarmCountData", (obj) => {
      this.bind_alarmCount_data(JSON.parse(obj).Message)
    });
    this.$bus.$on("OutPut", (obj) => {
      this.bind_output_data(JSON.parse(obj).Message)
    });
    // this.$bus.$on("CheckFailData", (obj) => this.bind_checkFailCount_data(obj));
    this.$bus.$on("EffData", (obj) => {
      this.bind_eff_data(JSON.parse(obj).Message)
    });
    this.$bus.$on("MtbaData", (obj) => {
      this.bind_mtba_data(JSON.parse(obj).Message)
    });
    this.$bus.$on("AllOeeData", (obj) => {
      this.bind_allOee_data(JSON.parse(obj).Message)
    });
    this.$bus.$on("GreenRateData", (obj) => {
      this.bind_greenRateCount_data(JSON.parse(obj).Message)
    });
    this.$bus.$on("GreenRateDataDay", (obj) => {
      this.bind_greenRateDayCount_data(JSON.parse(obj).Message)
    });
    //连接SignalR服务器后 添加图表数据监听
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, this.funcName));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "AlarmCountData"));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "OutPut"));
    // this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "CheckFailData"));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "EffData"));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "MtbaData"));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "AllOeeData"));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "GreenRateData"));
    this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName, "GreenRateDataDay"));
    this.$signalR.startServiceMonitorListener(this.groupName, this.funcName);
    this.$signalR.startServiceMonitorListener(this.groupName, "AlarmCountData");
    this.$signalR.startServiceMonitorListener(this.groupName, "CheckFailData");
    this.$signalR.startServiceMonitorListener(this.groupName, "EffData");
    this.$signalR.startServiceMonitorListener(this.groupName, "MtbaData");
    this.$signalR.startServiceMonitorListener(this.groupName, "AllOeeData");
    this.$signalR.startServiceMonitorListener(this.groupName, "GreenRateData");
    this.$signalR.startServiceMonitorListener(this.groupName, "GreenRateDataDay");
  },
  methods: {
    bind_greenRateCount_data(str) {
      this.greenRateWireBondCountList = []
      this.greenRateDayWireBondCountList0 = []
      this.greenRateDayWireBondCountList1 = []
      this.greenRateDayWireBondCountList2 = []
      this.greenRateDayWireBondCountList3 = []
      this.greenRateDayWireBondCountList4 = []
      this.greenRateDayWireBondCountList5 = []
      this.greenRateDayWireBondCountList6 = []
      this.greenRateDayWireBondCountList7 = []
      let data = str
      for (let i = 0; i < data.length; i++) {
        if (data[i].EQP_TYPE == "WireBond") {
          this.greenRateWireBondCountList.push(data[i].GREEN_RATE)
        }
      }

      this.greenRateWireBondCountList = this.greenRateWireBondCountList.reverse().map(Number)
      var greenRate = echarts.init(document.getElementById('greenRatechart'))
      greenRate.setOption({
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
          data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Plasticpackaging'), '电镀'],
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
        xAxis: [
          {
            axisLabel: {
              show: true,
              textStyle: {
                color: '#AAA'
              }
            },
            type: 'category',
            boundaryGap: true,
            data: hours8,
            splitLine: {
              show: false,
            },

          }
        ],
        yAxis: [
          {
            min: 0,
            max: 100,
            interval: 20,
            axisLabel: {
              formatter: '{value}',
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
          }
        ],
        series: [

          {
            name: this.$t('tb_menu_Bonding'),
            type: 'line',
            color: "#00FFFF",
            data: this.greenRateWireBondCountList,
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
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_warning60'), fontSize: 10}
                },
                {
                  yAxis: '85',
                  lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_Target (85)'), fontSize: 10}
                }]
            }
          },
        ]
      }, true)
    },

    bind_greenRateDayCount_data(str) {
      this.greenRateWireBondCountList = []
      this.greenRateDayWireBondCountList0 = []
      this.greenRateDayWireBondCountList1 = []
      this.greenRateDayWireBondCountList2 = []
      this.greenRateDayWireBondCountList3 = []
      this.greenRateDayWireBondCountList4 = []
      this.greenRateDayWireBondCountList5 = []
      this.greenRateDayWireBondCountList6 = []
      this.greenRateDayWireBondCountList7 = []
      let data = str
      var allTimeArray = [];
      // var allDateArray=[];

      for (let i = 0; i < data.length; i++) {
        var tempDate = data[i].EVENT_TIME;
        var tempDateArray = tempDate.split(" ");
        var DateArray;
        var temp;
        var timeArray;
        var tempTime;

        if (tempDateArray.length > 1) {
          DateArray = tempDateArray[0].split("/");
          if (DateArray.length > 2) {
            temp = DateArray[1] + "/" + DateArray[2];
          }

          timeArray = tempDateArray[1].split(":");
          if (timeArray.length > 1) {
            tempTime = timeArray[0];
          }
        }

        // if(allDateArray.indexOf(temp)<0)
        // {
        //   allDateArray.push(temp);
        // }

        if (allTimeArray.indexOf(tempTime) < 0) {
          allTimeArray.push(tempTime);
        }
      }
      // allDateArray = allDateArray.sort();
      allTimeArray = allTimeArray.sort((a, b) => a - b);
      for (let i = 0; i < data.length; i++) {
        var tempDate = data[i].EVENT_TIME;
        var tempDateArray = tempDate.split(" ");
        var DateArray;
        var temp;
        var timeArray;
        var tempTime;

        if (tempDateArray.length > 1) {
    
          DateArray = tempDateArray[0].split("/");
          if (DateArray.length > 2) {
            temp = DateArray[1] + "/" + DateArray[2];
          }

          timeArray = tempDateArray[1].split(":");
          if (timeArray.length > 1) {
            tempTime = timeArray[0];
          }
        }
        if (tempTime == allTimeArray[0]) {
          this.greenRateDayWireBondCountList0.push(data[i].GREEN_RATE)
        }

        if (tempTime == allTimeArray[1]) {
          this.greenRateDayWireBondCountList1.push(data[i].GREEN_RATE)
        }
        if (tempTime == allTimeArray[2]) {
          this.greenRateDayWireBondCountList2.push(data[i].GREEN_RATE)
        }
        if (tempTime == allTimeArray[3]) {
          this.greenRateDayWireBondCountList3.push(data[i].GREEN_RATE)
          console.log("0000000000000000000000000");
          console.log(this.greenRateDayWireBondCountList3);
        }
        if (tempTime == allTimeArray[4]) {
          this.greenRateDayWireBondCountList4.push(data[i].GREEN_RATE)
        }
        if (tempTime == allTimeArray[5]) {
          this.greenRateDayWireBondCountList5.push(data[i].GREEN_RATE)
        }
        if (tempTime == allTimeArray[6]) {
          this.greenRateDayWireBondCountList6.push(data[i].GREEN_RATE)
        }
        if (tempTime == allTimeArray[7]) {
          this.greenRateDayWireBondCountList7.push(data[i].GREEN_RATE)
        }
      }
      this.greenRateDayWireBondCountList0 = this.greenRateDayWireBondCountList0.reverse().map(Number)
      this.greenRateDayWireBondCountList1 = this.greenRateDayWireBondCountList1.reverse().map(Number)
      this.greenRateDayWireBondCountList2 = this.greenRateDayWireBondCountList2.reverse().map(Number)
      this.greenRateDayWireBondCountList3 = this.greenRateDayWireBondCountList3.reverse().map(Number)
      this.greenRateDayWireBondCountList4 = this.greenRateDayWireBondCountList4.reverse().map(Number)
      this.greenRateDayWireBondCountList5 = this.greenRateDayWireBondCountList5.reverse().map(Number)
      this.greenRateDayWireBondCountList6 = this.greenRateDayWireBondCountList6.reverse().map(Number)
      this.greenRateDayWireBondCountList7 = this.greenRateDayWireBondCountList7.reverse().map(Number)
      var greenRate = echarts.init(document.getElementById('greenRatechart'))
      greenRate.setOption({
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
        xAxis: [
          {
            axisLabel: {
              show: true,
              textStyle: {
                color: '#AAA'
              }
            },
            type: 'category',
            boundaryGap: true,
            data: day7,
            splitLine: {
              show: false,
            },

          }
        ],
        yAxis: [
          {
            min: 40,
            max: 100,
            interval: 20,
            axisLabel: {
              formatter: '{value}',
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
          }
        ],
        series: [
          {
            name: "2.00",
            type: 'line',
            color: "#0000FF",
            data: this.greenRateDayWireBondCountList0,
            smooth: true,
            markLine: {
              symbol: 'none',
              label: {
                color: '#0000FF',
                fontSize: 12,
                formatter: this.$t('tb_menu_lowerlimit60')
              },
              lineStyle: {
                type: 'solid',
                color: '#0000FF',
                width: 1
              },
              data: [
                {
                  yAxis: '60',
                  lineStyle: {color: '#FF1D00'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_warning60'), fontSize: 10}
                },
                {
                  yAxis: '85',
                  lineStyle: {color: 'rgba(23, 123, 247, 1)'},
                  label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_Target (85)'), fontSize: 10}
                }]
            }
          },

          {
            name: '4.30',
            type: 'line',
            data: this.greenRateDayWireBondCountList1,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#7744FF',
                lineStyle: {
                  color: '#7744FF'
                }
              }
            },
          },
          {
            name: '7.00',
            type: 'line',
            data: this.greenRateDayWireBondCountList2,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FF44AA',
                lineStyle: {
                  color: '#FF44AA'
                }
              }
            },
          },

          {
            name: '10.00',
            type: 'line',
            data: this.greenRateDayWireBondCountList3,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#33FF33',
                lineStyle: {
                  color: '#33FF33'
                }
              }
            },
          },
          {
            name: '12.30',
            type: 'line',
            data: this.greenRateDayWireBondCountList4,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FF0000',
                lineStyle: {
                  color: '#FF0000'
                }
              }
            },
          },
          {
            name: '15.00',
            type: 'line',
            data: this.greenRateDayWireBondCountList5,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#00FFFF',
                lineStyle: {
                  color: '#00FFFF'
                }
              }
            },
          },
          {
            name: '17.30',
            type: 'line',
            data: this.greenRateDayWireBondCountList6,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#FFFF33',
                lineStyle: {
                  color: '#FFFF33'
                }
              }
            },
          },
          {
            name: '22.00',
            type: 'line',
            data: this.greenRateDayWireBondCountList7,
            smooth: true,
            itemStyle: {
              normal: {
                color: '#008800',
                lineStyle: {
                  color: '#008800'
                }
              }
            },
          },


        ]
      }, true)
    },

    bind_checkFailCount_data(str) {
      this.checkFailWaferSawCountList = []
      this.checkFailDieBondCountList = []
      this.checkFailWireBondCountList = []
      let data = JSON.parse(str).Message
      for (let i = 0; i < data.length; i++) {
        if (data[i].EQP_TYPE == "WaferSaw") {
          this.checkFailWaferSawCountList.push(data[i].ERROR_COUNT)
        }
        if (data[i].EQP_TYPE == "DieBond") {
          this.checkFailDieBondCountList.push(data[i].ERROR_COUNT)
        }
        if (data[i].EQP_TYPE == "WireBond") {
          this.checkFailWireBondCountList.push(data[i].ERROR_COUNT)
        }
      }

      this.checkFailWaferSawCountList = this.checkFailWaferSawCountList.reverse().map(Number)
      this.checkFailDieBondCountList = this.checkFailDieBondCountList.reverse().map(Number)
      this.checkFailWireBondCountList = this.checkFailWireBondCountList.reverse().map(Number)
      var checkerror = echarts.init(document.getElementById('checkerrorchart'))
      checkerror.setOption({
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
          data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Plasticpackaging'), '电镀'],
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
            name: this.$t('tb_menu_Scribe'),
            type: 'line',
            stack: this.$t('tb_menu_total'),
            areaStyle: {},
            emphasis: {
              focus: 'series'
            },
            showSymbol: false,
            data: this.checkFailWaferSawCountList
          },
          {
            name: this.$t('tb_menu_Bonding'),
            type: 'line',
            stack: this.$t('tb_menu_total'),
            areaStyle: {},
            emphasis: {
              focus: 'series'
            },
            showSymbol: false,
            data: this.checkFailWireBondCountList
          },
          {
            name: this.$t('frm_item_print'),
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
            name: this.$t('tb_menu_Cutreinforcement'),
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
            name: this.$t('tb_menu_Grindingplate'),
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
            name: this.$t('tb_menu_dieattaching'),
            type: 'line',
            stack: this.$t('tb_menu_total'),
            areaStyle: {},
            emphasis: {
              focus: 'series'
            },
            showSymbol: false,
            data: this.checkFailDieBondCountList
          },
          {
            name: this.$t('tb_menu_Plasticpackaging'),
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
            name: this.$t('tb_menu_electroplate'),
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
      })
    },

    bind_output_data(data){
      this.bg = []
      this.ws = []
      this.wb = []
      this.db = []
      this.dailyOut = []
      this.yearOut = []
      this.monthOut = []
      this.weekOut = []
      for(let i = 0;i<data[0].length;i++){
        for(let j in data[0][i]){
          this.bg.push((data[0][i][j]/1000000).toFixed(2))
        }
      }
      for(let i = 0;i<data[1].length;i++){
        for(let j in data[1][i]){
          this.ws.push((data[1][i][j]/1000000).toFixed(2))
        }
      }
      for(let i = 0;i<data[2].length;i++){
        for(let j in data[2][i]){
          this.wb.push((data[2][i][j]/1000000).toFixed(2))
        }
      }
      for(let i = 0;i<data[3].length;i++){
        for(let j in data[3][i]){
          this.db.push((data[3][i][j]/1000000).toFixed(2))
        }
      }
      this.bg.reverse()
      this.ws.reverse()
      this.db.reverse()
      this.wb.reverse()

      for(let i = 0;i<data[4].length;i++){
        for(let j in data[4][i]){
          this.dailyOut.push((data[4][i][j]/1000000).toFixed(2))
        }
      }
      for(let i = 0;i<data[5].length;i++){
        for(let j in data[5][i]){
          this.yearOut.push(Math.round(data[5][i][j]/1000000))
        }
      }
      for(let i = 0;i<data[6].length;i++){
        for(let j in data[6][i]){
          this.monthOut.push(Math.round(data[6][i][j]/1000000))
        }
      }
      for(let i = 0;i<data[7].length;i++){
        for(let j in data[7][i]){
          this.weekOut.push(Math.round(data[7][i][j]/1000000))
        }
      }

      this.grindingOut.series.forEach(item=>{
        if(item.name == this.$t('tb_menu_Grindingplate')){
          item.data = this.bg
        }
        if(item.name == this.$t('tb_menu_Scribe')){
          item.data = this.ws
        }
      })

      this.encOut.series.forEach(item=>{
        if(item.name == this.$t('tb_menu_Bonding')){
          item.data = this.wb
        }
        if(item.name == this.$t('tb_menu_dieattaching')){
          item.data = this.db
        }
      })

      this.testOut.series.forEach(item=>{
        item.data = this.dailyOut
      })
    },

    bind_alarmCount_data(data) {
      this.alarmWaferSawCountList = []
      this.alarmDieBondCountList = []
      this.alarmWireBondCountList = []
      this.alarmBackGridCountList = []
      this.alarmMoldCountList = []
      this.alarmPLTCountList = []
      this.alarmMarkCountList = []
      this.alarmTrimFormCountList = []
      for (let i = 0; i < data.length; i++) {
        if (data[i].EQP_TYPE == "WaferSaw") {
          this.alarmWaferSawCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "DieBond") {
          this.alarmDieBondCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "WireBond") {
          this.alarmWireBondCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "BackGrid") {
          this.alarmBackGridCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "Mold") {
          this.alarmMoldCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "PLT") {
          this.alarmPLTCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "Mark") {
          this.alarmMarkCountList.push(data[i].ALARM_COUNT)
        }
        if (data[i].EQP_TYPE == "TrimForm") {
          this.alarmTrimFormCountList.push(data[i].ALARM_COUNT)
        }
      }

      this.alarmWaferSawCountList = this.alarmWaferSawCountList.reverse().map(Number)
      this.alarmDieBondCountList = this.alarmDieBondCountList.reverse().map(Number)
      this.alarmWireBondCountList = this.alarmWireBondCountList.reverse().map(Number)
      this.alarmBackGridCountList = this.alarmBackGridCountList.reverse().map(Number)
      this.alarmMoldCountList = this.alarmMoldCountList.reverse().map(Number)
      this.alarmPLTCountList = this.alarmPLTCountList.reverse().map(Number)
      this.alarmMarkCountList = this.alarmMarkCountList.reverse().map(Number)
      this.alarmTrimFormCountList = this.alarmTrimFormCountList.reverse().map(Number)
      this.eqpAlarm.series.forEach(item => {
        if (item.name == this.$t('tb_menu_Grindingplate')) {
          item.data = this.alarmBackGridCountList;
        } else if (item.name == this.$t('tb_menu_Scribe')) {
          item.data = this.alarmWaferSawCountList;
        } else if (item.name == this.$t('tb_menu_dieattaching')) {
          item.data = this.alarmDieBondCountList;
        } else if (item.name == this.$t('tb_menu_Bonding')) {
          item.data = this.alarmWireBondCountList;
        } else if (item.name == this.$t('tb_menu_Plasticpackaging')) {
          item.data = this.alarmMoldCountList;
        } else if (item.name == this.$t('tb_menu_electroplate')) {
          item.data = this.alarmPLTCountList;
        } else if (item.name == this.$t('frm_item_print')) {
          item.data = this.alarmMarkCountList;
        } else if (item.name == this.$t('tb_menu_Cutreinforcement')) {
          item.data = this.alarmTrimFormCountList;
        }
      });

      // var mychart = echarts.init(document.getElementById('alarmChart'))
      // mychart.setOption({
      //   tooltip: {
      //     trigger: 'axis'
      //   },
      //   legend: {
      //     data: [this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Plasticpackaging'), '电镀'],
      //     textStyle: {
      //       color: '#AAA'
      //     }
      //   },
      //   grid: {
      //     left: '3%',
      //     right: '10%',
      //     bottom: '3%',
      //     containLabel: true
      //   },
      //   xAxis: {
      //     type: 'category',
      //     boundaryGap: true,
      //     splitLine: {
      //       show: false
      //     },
      //     axisLabel: {
      //       show: true,
      //       textStyle: {
      //         color: '#AAA'
      //       }
      //     },
      //     data: day7
      //   },
      //   yAxis: {
      //     axisLabel: {
      //       show: true,
      //       textStyle: {
      //         color: '#AAA'
      //       }
      //     },
      //     splitLine: {
      //       show: true,
      //       lineStyle: {
      //         color: ['#333'],
      //         width: 1,
      //         type: 'solid'
      //       }
      //     },
      //     type: 'value'
      //   },
      //   series: [
      //     {
      //       name: this.$t('tb_menu_Scribe'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: this.alarmWaferSawCountList,
      //       smooth: true,
      //       markLine: {
      //         symbol: 'none',
      //         label: {
      //           color: '#FF1D00',
      //           fontSize: 12,
      //           formatter: this.$t('tb_menu_lowerlimit60')
      //         },
      //         lineStyle: {
      //           type: 'solid',
      //           color: '#FF1D00',
      //           width: 1
      //         },
      //         data: [
      //           {
      //             yAxis: '60',
      //             lineStyle: {color: '#FF1D00'},
      //             label: {color: 'rgba(255, 255, 255, 0.74)', formatter: this.$t('tb_menu_warning60'), fontSize: 10}
      //           },
      //           {
      //             yAxis: '80',
      //             lineStyle: {color: 'rgba(23, 123, 247, 1)'},
      //             label: {color: 'rgba(255, 255, 255, 0.74)', formatter: '目标(80)', fontSize: 10}
      //           }]
      //       }
      //     },
      //     {
      //       name: this.$t('tb_menu_Bonding'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: this.alarmWireBondCountList,
      //       smooth: true
      //     },
      //     {
      //       name: this.$t('frm_item_print'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: [0,0,0,0,0,0,0],//this.alarmMarkCountList,
      //       smooth: true
      //     },
      //     {
      //       name: this.$t('tb_menu_Cutreinforcement'),
      //       type: 'line',
      //       symbol: 'none',
      //       data:[0,0,0,0,0,0,0],//this.alarmTrimFormCountList,
      //       smooth: true
      //     },
      //     {
      //       name: this.$t('tb_menu_Grindingplate'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: [0,0,0,0,0,0,0],//this.alarmBackGridCountList,
      //       smooth: true
      //     },
      //     {
      //       name: this.$t('tb_menu_dieattaching'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: this.alarmDieBondCountList,
      //       smooth: true
      //     },
      //     {
      //       name: this.$t('tb_menu_Plasticpackaging'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: [0,0,0,0,0,0,0],//this.alarmMoldCountList,
      //       smooth: true
      //     },
      //     {
      //       name: this.$t('tb_menu_electroplate'),
      //       type: 'line',
      //       symbol: 'none',
      //       data: [0,0,0,0,0,0,0],//this.this.alarmPLTCountList,
      //       smooth: true
      //     }
      //   ]
      // })
    },
    bind_chart_data(str) {
      this.eqpList = []
      let data = JSON.parse(str).Message
      for (let i = 0; i < data.length; i++) {
        if (data[i].EQP_STATE == "RUN") {
          data[i]["EQP_STATE_SPEC"] = this.$t('bd_run')
          this.eqpList.push({
            EQP_ID: data[i].EQP_ID,
            EQP_STATE: data[i].EQP_STATE,
            EQP_STATE_SPEC: data[i].EQP_STATE_SPEC
          })
        }
        if (data[i].EQP_STATE == "DOWN") {
          data[i]["EQP_STATE_SPEC"] = this.$t('bd_alarm')
          this.eqpList.push({
            EQP_ID: data[i].EQP_ID,
            EQP_STATE: data[i].EQP_STATE,
            EQP_STATE_SPEC: data[i].EQP_STATE_SPEC
          })
        }
        if (data[i].EQP_STATE == "IDLE") {
          data[i]["EQP_STATE_SPEC"] = this.$t('bd_idle')
          this.eqpList.push({
            EQP_ID: data[i].EQP_ID,
            EQP_STATE: data[i].EQP_STATE,
            EQP_STATE_SPEC: data[i].EQP_STATE_SPEC
          })
        }
      }

      let tmpArr = JSON.parse(JSON.stringify(this.eqpList)).slice(this.currentEqpIndex * 100, this.currentEqpIndex * 100 + 100);
      if (this.currentEqpIndex * 100 + 100 < this.eqpList.length) {
        this.currentEqpIndex++;
      } else {
        this.currentEqpIndex = 0;
      }
      let newCurrentEqpList = [];
      for (let index = 0; index < tmpArr.length;) {
        let tmpArr2 = [];
        for (let index2 = 0; index2 < 10; index2++ , index++) {
          if (index >= tmpArr.length) {
            continue;
          } else {
            tmpArr2.push(tmpArr[index]);
          }
        }
        newCurrentEqpList.push(tmpArr2);
      }
      this.currentEqpList = newCurrentEqpList;
    },

    bind_type_data_eff(data, option, count, temp) {
      // console.log(data);
      let effData = {bg: [], ws: [], wb: [], db: [], mk: [], md: [], tf: [], tin: []};
      effData.bg = this.changeList4filling(this.$utils.toArray(data.BackGrind), count, temp, day7);
      let tempWs = [63.55, 55.52, 66.52, 56.28, 66.58, 71.49, 86.68];
      effData.ws = this.changeList4filling(this.$utils.toArray(data.WaferSaw), count, tempWs, day7);
      let tempDb = [53.78, 55.08, 55.69, 56.26, 56.77, 61.94, 67.36];
      effData.db = this.changeList4filling(this.$utils.toArray(data.DieBond), count, tempDb, day7);
      let tempWb = [52.88, 63.75, 58.78, 45.28, 55.68, 59.99, 66.28];
      effData.wb = this.changeList4filling(this.$utils.toArray(data.WireBond), count, tempWb, day7);
      effData.md = this.changeList4filling(this.$utils.toArray(data.Mold), count, temp, day7);
      effData.tin = this.changeList4filling(this.$utils.toArray(data.Plating), count, temp, day7);
      effData.mk = this.changeList4filling(this.$utils.toArray(data.Mark), count, temp, day7);
      effData.tf = this.changeList4filling(this.$utils.toArray(data.TrimForm), count, temp, day7);

      // this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Plasticpackaging'), '电镀'
      option.series.forEach(item => {
        if (item.name == this.$t('tb_menu_Grindingplate')) {
          item.data = effData.bg;
        } else if (item.name == this.$t('tb_menu_Scribe')) {
          item.data = effData.ws;
        } else if (item.name == this.$t('tb_menu_dieattaching')) {
          item.data = effData.db;
        } else if (item.name == this.$t('tb_menu_Bonding')) {
          item.data = effData.wb;
        } else if (item.name == this.$t('tb_menu_Plasticpackaging')) {
          item.data = effData.md;
        } else if (item.name == this.$t('tb_menu_electroplate')) {
          item.data = effData.tin;
        } else if (item.name == this.$t('frm_item_print')) {
          item.data = effData.mk;
        } else if (item.name == this.$t('tb_menu_Cutreinforcement')) {
          item.data = effData.tf;
        }
      });
    },
    bind_type_data(data, option, count, temp) {
      // console.log(data);
      let effData = {bg: [], ws: [], wb: [], db: [], mk: [], md: [], tf: [], tin: []};
      effData.bg = this.changeList4filling(this.$utils.toArray(data.BackGrind), count, temp,day7);
      let tempWs = [53.55, 55.52, 46.52, 56.28, 66.58, 51.49, 66.68];
      effData.ws = this.changeList4filling(this.$utils.toArray(data.WaferSaw), count, tempWs, day7);
      let tempDb = [33.78, 45.08, 35.69, 56.26, 56.77, 41.94, 57.36];
      effData.db = this.changeList4filling(this.$utils.toArray(data.DieBond), count, tempDb, day7);
      let tempWb = [32.88, 43.75, 54.78, 34.28, 45.68, 49.99, 46.28];
      effData.wb = this.changeList4filling(this.$utils.toArray(data.WireBond), count, tempWb, day7);
      effData.md = this.changeList4filling(this.$utils.toArray(data.Mold), count, temp, day7);
      effData.tin = this.changeList4filling(this.$utils.toArray(data.Plating), count, temp, day7);
      effData.mk = this.changeList4filling(this.$utils.toArray(data.Mark), count, temp, day7);
      effData.tf = this.changeList4filling(this.$utils.toArray(data.TrimForm), count, temp, day7);
      // this.$t('tb_menu_Scribe'), this.$t('tb_menu_Bonding'), this.$t('frm_item_print'), this.$t('tb_menu_Cutreinforcement'), this.$t('tb_menu_Grindingplate'), this.$t('tb_menu_dieattaching'), this.$t('tb_menu_Plasticpackaging'), '电镀'
      option.series.forEach(item => {
        if (item.name == this.$t('tb_menu_Grindingplate')) {
          item.data = effData.bg;
        } else if (item.name == this.$t('tb_menu_Scribe')) {
          item.data = effData.ws;
        } else if (item.name == this.$t('tb_menu_dieattaching')) {
          item.data = effData.db;
        } else if (item.name == this.$t('tb_menu_Bonding')) {
          item.data = effData.wb;
        } else if (item.name == this.$t('tb_menu_Plasticpackaging')) {
          item.data = effData.md;
        } else if (item.name == this.$t('tb_menu_electroplate')) {
          item.data = effData.tin;
        } else if (item.name == this.$t('frm_item_print')) {
          item.data = effData.mk;
        } else if (item.name == this.$t('tb_menu_Cutreinforcement')) {
          item.data = effData.tf;
        }
      });
    },
    bind_eff_data(effData) {
      let temp = [52.8, 43.7, 54.7, 35.2, 40.6, 45.99, 50.28];
      // sessionStorage.setItem("effData",JSON.stringify(effData))
      this.bind_type_data_eff(effData, this.eqpEfficiencyoption, 7, temp);
    },
    bind_mtba_data(mtbaData) {
      let temp = [32.8, 40.7, 34.7, 35.2, 35.6, 35.99, 42.28];
      // sessionStorage.setItem("mtbaData",JSON.stringify(mtbaData));
      this.bind_type_data(mtbaData, this.eqpMTBAF, 7, temp);
    },
    bind_allOee_data(allOeedata) {
      // sessionStorage.setItem("allOeedata",JSON.stringify(allOeedata))
      let allOeeData = [];
      let allOeeDataTemp = [50.5, 50.9, 52.5, 52.3, 55.8, 53.5, 54.8, 55.5, 56.0, 56.5, 56.7, 82.8];
      allOeeData = this.changeList4filling(this.$utils.toArray(allOeedata.ALLOEE), 12, allOeeDataTemp, day12);
      this.eqpComprehensiveEfficiencyoption.series[0].data = allOeeData;
    },
    changeList4filling(list, count, temp, xAxisData) {
      // debugger
      let result = [0,0,0,0,0,0,0];
      if (list.length == 0) {
        return result;
      }
      //根据时间排序
      for (let i = 0; i < count; i++) {
        if (i < list.length) {
          let percent = list[i].BASE_DATA;
          if (percent == 0) {
            percent = temp[i];
          }
          //根据时间设定数据
          let time = list[i].DATA_TIME;
          for (let j = 0; j < xAxisData.length; j++) {
            if (xAxisData[j].indexOf(time.replaceAll("-","/")) > -1) {
              result[j] = percent;
              break;
            }
          }
        }
      }
      return result;
    },

    changeFullScreen() {
      this.fullScreen = this.fullScreen == "fullScreen" ? "" : "fullScreen";
    },
    getDay7() {
      day7 = this.getDay(7);
    },
    getDay7T() {
      day7T = this.getDayT(7);
    },
    getDay12() {
      day12 = this.getDay(12);
    },
    getDay(count) {
      let newArr = [];
      for (let i = 0; i < count; i++) {
        var time = (new Date).getTime() - 24 * 60 * 60 * 1000 * i;
        var yesterday = new Date(time);
        yesterday = (yesterday.getMonth() > 8 ? (yesterday.getMonth() + 1) : "0" + (yesterday.getMonth() + 1)) + "/" + (yesterday.getDate() > 9 ? (yesterday.getDate()) : "0" + (yesterday.getDate()));
        newArr.push(yesterday);
      }
      return newArr.reverse();
    },

    getDayT(count) {
      let newArr = [];
      for (let i = 0; i < count; i++) {
        var time = (new Date).getTime() - 24 * 60 * 60 * 1000 * i;
        var yesterday = new Date(time);
        yesterday = (yesterday.getMonth() > 8 ? (yesterday.getMonth() + 1) : "0" + (yesterday.getMonth() + 1)) + "/" + (yesterday.getDate() > 9 ? (yesterday.getDate()) : "" + (yesterday.getDate()));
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
    getHours8() {
      let now = new Date();
      let nowHour = now.getHours();
      let nowMinute = now.getMinutes();
      let total = nowHour * 3600 + nowMinute * 60;
      // if(total == 7200 || total == 16200 || total == 25200 || total == 36000 || total == 45000 || total ==  54000 || total == 63000 || total == 79200){};
      let now1 = '';
      let now2 = '';
      let now3 = '';
      let now4 = '';
      let now5 = '';
      let now6 = '';
      let now7 = '';
      let now8 = '';
      if (total >= 7200 && total < 16200) {
        now1 = "2.00"
        now2 = "22.00"
        now3 = "17.30"
        now4 = "15.00"
        now5 = "12.30"
        now6 = "10.00"
        now7 = "7.00"
        now8 = "4.30"
      }
      if (total >= 16200 && total < 25200) {
        now1 = "4.30"
        now2 = "2.00"
        now3 = "22.00"
        now4 = "17.30"
        now5 = "15.00"
        now6 = "12.30"
        now7 = "10.00"
        now8 = "7.30"
      }
      if (total >= 25200 && total < 36000) {
        now1 = "7.00"
        now2 = "4.30"
        now3 = "2.00"
        now4 = "22.00"
        now5 = "17.30"
        now6 = "15.00"
        now7 = "12.30"
        now8 = "10.00"
      }
      if (total >= 36000 && total < 45000) {
        now1 = "10.00"
        now2 = "7.00"
        now3 = "4.30"
        now4 = "2.00"
        now5 = "22.00"
        now6 = "17.30"
        now7 = "15.00"
        now8 = "12.30"
      }
      if (total >= 45000 && total < 54000) {
        now1 = "12.30"
        now2 = "10.00"
        now3 = "7.00"
        now4 = "4.30"
        now5 = "2.00"
        now6 = "22.00"
        now7 = "17.30"
        now8 = "15.00"
      }
      if (total >= 54000 && total < 63000) {
        now1 = "15.00"
        now2 = "12.30"
        now3 = "10.00"
        now4 = "7.00"
        now5 = "4.30"
        now6 = "2.00"
        now7 = "22.00"
        now8 = "17.30"
      }
      if (total >= 63000 && total < 79200) {
        now1 = "17.30"
        now2 = "15.00"
        now3 = "12.30"
        now4 = "10.00"
        now5 = "7.00"
        now6 = "4.30"
        now7 = "2.00"
        now8 = "22.00"
      }
      if (total >= 79200 && total <= 86399 || total >= 0 && total < 7200) {
        now1 = "22.00"
        now2 = "17.30"
        now3 = "15.00"
        now4 = "12.30"
        now5 = "10.00"
        now6 = "7.00"
        now7 = "4.30"
        now8 = "2.00"
      }
      let newARR = [now8, now7, now6, now5, now4, now3, now2, now1];
      hours8 = newARR;
      console.log(hours8);
    },
    getDayNight() {
      var myDate = new Date() // 获取今天日期
      myDate.setDate(myDate.getDate() - 6)
      var dateArray = []
      var dateTemp
      var flag = 1
      for (var i = 0; i < 7; i++) {
        dateTemp = (myDate.getMonth() > 8 ? (myDate.getMonth() + 1) : "0" + (myDate.getMonth() + 1)) + "/" + (myDate.getDate() > 9 ? (myDate.getDate()) : "0" + (myDate.getDate()))
        dateArray.push(dateTemp)
        myDate.setDate(myDate.getDate() + flag)
      }

      let now = new Date()
      let nowDate = now.getDate();
      let nowHour = now.getHours();
      let dnArr = [];
      if (nowHour >= 20 && nowDate == now.getDate()) {
        dnArr.push(dateArray[6] + '\n' + 'N')
        dnArr.push(dateArray[6] + '\n' + 'D')
      } else {
        dnArr.push(dateArray[6] + '\n' + 'D')
      }
      if (dnArr.length == 2) {
        dnArr.push(dateArray[5] + '\n' + 'N')
        dnArr.push(dateArray[5] + '\n' + 'D')
        dnArr.push(dateArray[4] + '\n' + 'N')
        dnArr.push(dateArray[4] + '\n' + 'D')
        dnArr.push(dateArray[3] + '\n' + 'N')
        dnArr.push(dateArray[3] + '\n' + 'D')
        dnArr.push(dateArray[2] + '\n' + 'N')
        dnArr.push(dateArray[2] + '\n' + 'D')
        dnArr.push(dateArray[1] + '\n' + 'N')
        dnArr.push(dateArray[1] + '\n' + 'D')
      } else {
        dnArr.push(dateArray[5] + '\n' + 'N')
        dnArr.push(dateArray[5] + '\n' + 'D')
        dnArr.push(dateArray[4] + '\n' + 'N')
        dnArr.push(dateArray[4] + '\n' + 'D')
        dnArr.push(dateArray[3] + '\n' + 'N')
        dnArr.push(dateArray[3] + '\n' + 'D')
        dnArr.push(dateArray[2] + '\n' + 'N')
        dnArr.push(dateArray[2] + '\n' + 'D')
        dnArr.push(dateArray[1] + '\n' + 'N')
        dnArr.push(dateArray[1] + '\n' + 'D')
        dnArr.push(dateArray[0] + '\n' + 'N')
      }
      daynight = dnArr.reverse();
    },
    refreshChart() {
      this.getHours12();
      this.getDay7();
      this.getDay7T();
      this.getDay12();
      this.refreshDate();
      this.getDayNight();
      this.getHours8();
      this.groupState = '' + this.groupStateIndex++;
      this.eqpEfficiencyoption.xAxis.data = day7;
      this.eqpMTBAF.xAxis.data = day7;
      this.eqpProcessCheck.xAxis[0].data = day7;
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
      this.nowDate = date.getFullYear() + "/" + (date.getMonth() > 8 ? (date.getMonth() + 1) : "0" + (date.getMonth() + 1)) + "/" + (date.getDate() > 9 ? (date.getDate()) : "0" + (date.getDate()));
      let now = new Date();
      let day = now.getDay();
      let weeks = new Array(this.$t('tb_menu_Sunday'), this.$t('tb_menu_Monday'), this.$t('tb_menu_Tuesday'), this.$t('tb_menu_Wednesday'), this.$t('tb_menu_Thursday'), this.$t('tb_menu_Friday'), this.$t('tb_menu_Saturday'));
      this.nowWeek = weeks[day];

      function checkTime(i) {
        if (i < 10) {
          i = "0" + i
        }
        return i
      }

      this.nowTime = (new Date).getHours() + ":" + checkTime((new Date).getMinutes());
    },
    initChartDate() {
      // console.log("initChartDate");
      this.$api.board.getAlarmReport4Board().then((res) => {
        if (res) {
          this.bind_alarmCount_data(res.data);
        }
      });
      this.$api.board.GetGreenRateCount().then((res) => {
        if (res) {
          this.bind_greenRateCount_data(res.data);
        }
      });
      // debugger
      // if(sessionStorage.getItem('effData')){
      //   this.bind_eff_data(JSON.parse(sessionStorage.getItem('effData')));
      // }else{
      //   this.$api.board.getEqpTypeEffReport4Board().then((res) => {
      //     if (res) {
      //       this.bind_eff_data(res.data);
      //     }
      //   });
      // }
      this.$api.board.getEqpTypeEffReport4Board().then((res) => {
        if (res) {
          this.bind_eff_data(res.data);
        }
      });
      // if(sessionStorage.getItem('mtbaData')){
      //   this.bind_mtba_data(JSON.parse(sessionStorage.getItem('mtbaData')));
      // }else{
      //   this.$api.board.getMtbaReport4Board().then((res) => {
      //     if (res) {
      //       this.bind_mtba_data(res.data);
      //     }
      //   });
      // }
      this.$api.board.getMtbaReport4Board().then((res) => {
        if (res) {
          this.bind_mtba_data(res.data);
        }
      });
      // if(sessionStorage.getItem('allOeedata')){
      //   this.bind_allOee_data(JSON.parse(sessionStorage.getItem('allOeedata')));
      // }else{
      //   this.$api.board.getAllOeeReport4Board().then((res) => {
      //     if (res) {
      //       this.bind_allOee_data(res.data);
      //     }
      //   });
      // }
      this.$api.board.getAllOeeReport4Board().then((res) => {
        if (res) {
          this.bind_allOee_data(res.data);
        }
      });

      this.$api.board.getOutPutSumBoard().then((res)=>{
        if(res){
          this.bind_output_data(res.data)
        }
      });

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
          width: 270px;
          height: 30px;
          //margin-left: 0px;
          //float: left;
          //background-image: linear-gradient(180deg, rgb(8, 39, 95), rgb(11, 38, 91));
          text-align: center;
          line-height: 30px;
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
        padding-top: 5px;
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
        height: 60px;
        //font-size: 35px;
        //font-weight: 600;
        float: left;
        text-align: center;
        margin-top: -8px;
        padding-left: 10px;
        letter-spacing: 9px;
        background-image: linear-gradient(180deg, rgba(69, 208, 241, 1), rgba(23, 123, 247, 1));
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        text-fill-color: transparent;

        .cctitle_content_1 {
          font-size: 25px;
          font-weight: 600;
        }

        .cctitle_content_2 {
          font-size: 10px;
          letter-spacing: 5px;
          //font-weight: 600;
        }
      }

      #cctitle_time {
        float: left;
        height: 37px;
        padding-top: 0px;
        margin-left: 40px;
        width: 125px;
        text-align: center;
        font-weight: 600;
        font-size: 200%;
      }
    }

    #cctitle_box:hover {
      cursor: pointer;
    }

    #eqplist_box {
      height: 488px;
      width: 893px;
      padding-top: 10px;

      .eqp_box {
        padding-left: 10px;
        width: 100px;
      }

      .eqp_box_list.el-row {
        //机台边框下外边距
        margin-bottom: 3px;

        &:last-child {
          margin-bottom: 0;
        }
      }

      .eqp_box.el-row {
        margin-bottom: 2px !important;
      }

      .grid-content {
        //height: 71px;
        //width: 139px;
        line-height: 1.3;
        height: 45px;
        width: 85px;
        //状态文字上内边距
        padding-top: 9px;
        font-size: 11px !important;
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

.eqpoffline {
  background: url("../../assets/board/eqpdown.png") no-repeat 100% 100%;
  background-size: 85px 45px;

  .eqp_light {
    background-color: #777;
  }

  .eqp_box:last-child {
    color: #777;
  }
}

.eqpdown {
  background: url("../../assets/board/eqppm.png") no-repeat 100% 100%;
  background-size: 85px 43px;

  .eqp_light {
    background-color: rgba(251, 54, 54, 1);
  }

  .eqp_box:last-child {
    color: rgba(251, 54, 54, 1);
  }
}

.eqprun {
  background: url("../../assets/board/eqprun.png") no-repeat 100% 100%;
  background-size: 85px 43px;

  .eqp_light {
    background-color: rgb(9, 126, 54);
  }

  .eqp_box:last-child {
    color: rgb(9, 126, 54);
  }
}

.eqpidle {
  background: url("../../assets/board/eqpidle.png") no-repeat 100% 100%;
  background-size: 85px 43px;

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