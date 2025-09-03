<template>
  <div class="oee-container">
    <!-- 程序参数对比 -->
    <div>
      <vxe-form ref="searchForm">
        <vxe-form-item :title="$t('tb_eqplv_facid')" field="FAC_ID">
          <template v-slot>
            <fac v-model="facId" :placeholder="$t('tg_placeholder')"> </fac>
          </template>
        </vxe-form-item>

        <vxe-form-item :title="$t('tb_menu_eqpstation')" field="EQP_TYPE">
          <template v-slot>
            <eqp-type
              v-model="eqpType"
              :placeholder="$t('tg_placeholder')"
              clearable
              @change="initComboEqpModel"
              @clear="eqpTypeClear"
            >
              ></eqp-type
            >
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('tg_eqp_model')" field="MODEL_ID">
          <template v-slot>
            <eqp-model
              ref="eqpModel"
              v-model="modelId"
              :placeholder="$t('tg_placeholder')"
              clearable
              @change="modelIdChange"
              @clear="eqpModelClear"
            >
              ></eqp-model
            >
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
          <template v-slot>
            <eqp-id
              ref="eqpId"
              v-model="eqpId"
              :placeholder="$t('tg_placeholder')"
              clearable
            >
            </eqp-id>
          </template>
        </vxe-form-item>
      </vxe-form>
      <el-row>
        <el-col :span="24">
          <div class="grid-content">
            <template>
              <div class="block">
                <el-link :underline="false" style="margin: 0 10px">{{
                  $t("tb_menu_startandendtime")
                }}</el-link>
                <el-date-picker
                  v-model="date_range"
                  size="small"
                  type="daterange"
                  :picker-options="pickerOptions"
                  :range-separator="$t('tg_till')"
                  :start-placeholder="$t('tb_menu_startdate')"
                  :end-placeholder="$t('tb_menu_enddate')"
                  align="right"
                >
                </el-date-picker>
                <vxe-button
                  status="success"
                  size="small"
                  :style="self_vxeBtn"
                  style="margin-left: 10px"
                  @click="searchBtn"
                  >{{ $t("btn_strip_original_query") }}</vxe-button
                >
                <vxe-button
                  status="warning"
                  size="small"
                  :style="self_vxeBtn"
                  style="margin-left: 10px"
                  @click="exportData"
                  >{{ $t("tb_menu_dataexport") }}
                </vxe-button>
              </div>
            </template>
          </div>
        </el-col>
      </el-row>
    </div>
    <div class="TOP20paracheck-chart" style="margin: 10px">
      <el-row :gutter="10" style="">
        <el-col :span="14">
          <v-echart
            class="v-echart"
            :autoresize="true"
            :options="report"
            id="main"
            style="height: 400px"
          />
        </el-col>
        <el-col :span="10">
          <vxe-table
            border
            height="400px"
            highlight-current-row
            highlight-hover-row
            resizable
            keep-source
            ref="GTable"
            show-overflow
            stripe
            size="mini"
            @cell-click="getRecipeNgListByRecipeId($event)"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="top20_table"
          >
            <vxe-table-column
              align="left"
              field="RECIPE_ID"
              :title="$t('tb_menu_recipeid1')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="MODEL_ID"
              :title="$t('tb_addeqp_modelid')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="COUNT"
              :title="$t('tb_count')"
            ></vxe-table-column>
            <!--用于导出数据，不做显示-->
            <vxe-table-column
              align="center"
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PROD_TYPE"
              :title="$t('tb_menu_producttype')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_ID"
              :title="$t('tb_menu_para id')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_UNITS"
              :title="$t('tb_menu_parameterunit')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_MODE"
              :title="$t('tb_menu_Parameterstatus')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="TARGET"
              :title="$t('tb_menu_TARGET')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="LOWER_LIMIT"
              :title="$t('tb_menu_lowerlimit')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="UPPER_LIMIT"
              :title="$t('tb_menu_upperlimit')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="CURR_VAL"
              :title="$t('tb_menu_Actualparametersofequipment')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="RECIPE_VER"
              :title="$t('tb_menu_Programversion')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EVENT_NAME"
              :title="$t('tb_event_name')"
              v-if="OUTData"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EVENT_TIME"
              :title="$t('tb_event_time')"
              v-if="OUTData"
            ></vxe-table-column>
          </vxe-table>
        </el-col>
      </el-row>
    </div>
    <div class="faildetail-chart" style="margin: 10px">
      <el-row :gutter="10" style="max-height: 400px">
        <el-col :span="14">
          <vxe-table
            border
            height="400px"
            stripe
            resizable
            keep-source
            ref="xTable"
            show-overflow
            size="mini"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="failParaDetailByRecipeId_table"
          >
            <vxe-table-column
              align="center"
              field="PARA_ID"
              :title="$t('tb_menu_tx_paraid1')"
              width="100"
              sortable
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="PARA_NAME"
              :title="$t('tb_menu_paradesc')"
              min-width="200"
              sortable
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="COUNT"
              :title="$t('tb_count')"
              width="100"
              sortable
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="RECIPE_ID"
              :title="$t('tb_menu_recipeid1')"
              min-width="150"
              sortable
            ></vxe-table-column>
            <!--PARA_DESCRIPTION 好像DB里 没有，需确认
                        <vxe-table-column align="center" field="PARA_DESCRIPTION" :title="$t('tb_model_id')"></vxe-table-column>-->
          </vxe-table>
        </el-col>
        <el-col :span="10">
          <v-echart
            class="v-echart"
            :autoresize="true"
            :options="report2"
            id="main1"
            style="height: 400px"
          />
        </el-col>
      </el-row>
      <el-row :gutter="10" style="">
        <el-col :span="14">
          <vxe-table
            border
            height="400px"
            stripe
            resizable
            keep-source
            ref="xTable"
            show-overflow
            size="mini"
            :toolbar="{
              id: 'toolbarMenu',
              refresh: true,
              export: true,
              zoom: true,
            }"
            :data="failParaDetailByRecipeIdModelId_table"
          >
            <vxe-table-column
              align="center"
              field="MODEL_ID"
              :title="$t('tb_addeqp_modelid')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="COUNT"
              :title="$t('tb_count')"
            ></vxe-table-column>
            <vxe-table-column
              align="center"
              field="RECIPE_ID"
              :title="$t('tb_menu_recipeid1')"
            ></vxe-table-column>
          </vxe-table>
        </el-col>
        <el-col :span="10">
          <v-echart
            class="v-echart"
            :autoresize="true"
            :options="report3"
            id="main2"
            style="height: 400px"
          />
        </el-col>
      </el-row>
    </div>
  </div>
</template>
<script>
import fac from "@/component/select/facID/index";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
var clickTimeCheck = null;
export default {
  name: "EptEqpOeeReport",
  components: {
    fac,
    eqpType,
    eqpModel,
    eqpId,
  },
  data() {
    return {
      eqpTypeList: [],
      eqpModelList: [],
      eqpList: [],
      OeeWindowSize: 0,
      showHeader: false,
      facId: this.GLOBAL.EptAlarmReport_FAC_ID, //'',
      allFacId: [],
      allEqpType: [],
      allModelId: [],
      allEqpId: [],
      eqpType: this.GLOBAL.EptRecipeParaCheckReport_EQP_TYPE, //'',
      modelId: "",
      eqpId: "",
      beginTime: null,
      endTime: null,
      top20_table: [{ RECIPE_ID: "", COUNT: "" }],
      failParaDetailByRecipeId_table: [
        { RECIPE_ID: "", MODEL_ID: "", PARA_NAME: "", PARA_ID: "", COUNT: "" },
      ],
      failParaDetailByRecipeIdModelId_table: [
        { RECIPE_ID: "", MODEL_ID: "", EQP_ID: "", COUNT: "" },
      ],
      // top20_table: [{[this.$t('tb_menu_recipeid1')]:1,this.$t('tb_addeqp_modelid'):2,'对比FAIL次数':3}],
      // top20_header: [[this.$t('tb_menu_recipeid1')],this.$t('tb_addeqp_modelid'),'对比FAIL次数'],
      oee_table: [
        {
          [this.$t("tb_menu_recipeid1")]: 1,
          [this.$t("tb_menu_eqpid1")]: 2,
          [this.$t("tg_eqp_model")]: 3,
          [this.$t("tb_menu_producttype")]: 4,
          [this.$t("tb_menu_paragroup")]: 5,
          [this.$t("tb_enum_id")]: 6,
          [this.$t("tb_menu_tx_paraid1")]: 7,
          [this.$t("tb_menu_parameterunit")]: 8,
          [this.$t("tb_menu_paramode")]: 9,
          [this.$t("param_card_para_target")]: 10,
          [this.$t("tb_menu_lowerlimit")]: 11,
          [this.$t("tb_menu_upperlimit")]: 12,
          [this.$t("tb_menu_currval")]: 13,
          [this.$t("frm_item_recipeVer")]: 14,
          [this.$t("tb_menu_comparisonresults")]: 15,
          EVENT_NAME: 16,
          EVENT_TIME: 17,
        },
      ],
      paracheck_header: [
        [this.$t("tb_menu_recipeid1")],
        [this.$t("tb_menu_eqpid1")],
        [this.$t("tg_eqp_model")],
        [this.$t("tb_menu_producttype")],
        [this.$t("tb_menu_paragroup")],
        [this.$t("tb_enum_id")],
        [this.$t("tb_menu_tx_paraid1")],
        [this.$t("tb_menu_parameterunit")],
        [this.$t("tb_menu_paramode")],
        [this.$t("param_card_para_target")],
        [this.$t("tb_menu_lowerlimit")],
        [this.$t("tb_menu_upperlimit")],
        [this.$t("tb_menu_currval")],
        [this.$t("frm_item_recipeVer")],
        [this.$t("tb_menu_comparisonresults")],
        "EVENT_NAME",
        "EVENT_TIME",
      ],

      pickerOptions: {
        shortcuts: [
          {
            text: this.$t("tb_menu_Lastweek"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            },
          },
          {
            text: this.$t("tb_menu_Lastmonth"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            },
          },
          {
            text: this.$t("tb_menu_Lastthreemonths"),
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            },
          },
        ],
      },
      date_range: [this.GLOBAL.EptEqpAlarmReport_START_TIME, new Date()],

      report_size: 12,
      report: {
        title: {
          /*show:true,*/
          text: "TOP20 RECIPE PARA CHECK FAIL CHART",
          left: "center",
          top: 0,
          textStyle: {
            fontSize: 20,
            // color:'#276A7C'
            color: "#666",
          },
        },
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: [
          "#B3C0D1",
          "#276A7C",
          "#4D3B62",
          "#F9AB6B",
          "#6FBDD1",
          "#F79646",
          "#4BACC6",
          "#FF0000",
        ],
        // backgroundColor: '#95B3D7',
        legend: {
          data: ["TOP20"],
          show: true,
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          containLabel: true,
        },
        yAxis: [
          {
            type: "category",
            // data: ['周一', '周二', '周三', '周四', '周五', '周六', '周日'],
            data: [],
            splitLine: {
              show: false,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#666",
              fontSize: 9,
              interval: 0,
            },
            axisLine: {
              show: false,
            },
            axisTick: {
              show: false,
              alignWithLabel: true,
            },
          },
        ],
        xAxis: [
          {
            type: "value",
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#666",
            },
            axisLine: {
              show: false,
            },
            axisTick: {
              show: false,
              alignWithLabel: true,
            },
          },
        ],
        series: [
          {
            name: "Count",
            type: "bar",
            stack: "state",

            label: {
              show: true,
              position: "right",
            },
            itemStyle: {
              normal: {
                color: "#A3C4EC",
                // barBorderColor: '#A3C4EC',
                // barBorderWidth:10,
                // barBorderRadius:0,
                // borderType:"dotted",
                // rotate: 40 //倾斜角度
              },
            },
            data: [],
            // data: [862, 1018, 964, 1026, 1679, 1600, 1570]
          },
        ],
      },
      report2: {
        title: {
          /*show:true,*/
          text: this.$t("tb_menu_failtimecount"),
          left: "center",
          top: 0,
          textStyle: {
            fontSize: 16,
            // color:'#276A7C'
            color: "#666",
          },
        },
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: [
          "#95B3D7",
          "#276A7C",
          "#4D3B62",
          "#F9AB6B",
          "#6FBDD1",
          "#F79646",
          "#4BACC6",
          "#FF0000",
        ],
        // backgroundColor: '#dbddd8',
        legend: {
          data: ["TOP20"],
          show: true,
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          containLabel: true,
        },
        xAxis: [
          {
            type: "category",
            // data: ['周一', '周二', '周三', '周四', '周五', '周六'],
            data: [""],
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#000",
              interval: 0,
              rotate: 90,
            },
            // axisLine:{
            //     show:false
            // },
            //axisTick:{show:false}
          },
        ],
        yAxis: [
          {
            type: "value",
            splitLine: {
              show: false,
              axisPointer: {
                type: "line",
                lineStyle: {
                  color: "#B3C0D1",
                  width: 1,
                  type: "dashed",
                },
              },
            },
            axisLabel: {
              color: "#000",
            },
            // axisLine:{
            //     show:false
            // },
            // axisTick:{show:false}
          },
        ],
        splitLine: {
          show: false,
          lineStyle: {
            color: "#B3C0D1",
            width: 1,
            type: "dashed",
          },
        },
        series: [
          {
            name: "Count",
            type: "bar",
            stack: "state",
            label: {
              show: true,
              position: "top",
            },
            // data: [862, 1018, 964, 1026, 1679, 1600]
            data: [],
          },
        ],
      },
      report3: {
        title: {
          /*show:true,*/
          text: this.$t("tb_menu_failtimecount"),
          left: "center",
          top: 0,
          textStyle: {
            fontSize: 16,
            // color:'#276A7C'
            color: "#666",
          },
        },
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line", // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        color: [
          "#95B3D7",
          "#276A7C",
          "#4D3B62",
          "#F9AB6B",
          "#6FBDD1",
          "#F79646",
          "#4BACC6",
          "#FF0000",
        ],
        // backgroundColor: '#dbddd8',
        legend: {
          data: ["TOP20"],
          show: true,
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          containLabel: true,
        },
        xAxis: [
          {
            type: "category",
            // data: ['周一', '周二', '周三', '周四', '周五', '周六'],
            data: [""],
            splitLine: {
              show: true,
              lineStyle: {
                color: "#B3C0D1",
                width: 1,
                type: "dashed",
              },
            },
            axisLabel: {
              color: "#000",
              interval: 0,
              rotate: 90,
            },
            // axisLine:{
            //     show:false
            // },
            //axisTick:{show:false}
          },
        ],
        yAxis: [
          {
            type: "value",
            splitLine: {
              show: false,
              axisPointer: {
                type: "line",
                lineStyle: {
                  color: "#B3C0D1",
                  width: 1,
                  type: "dashed",
                },
              },
            },
            axisLabel: {
              color: "#000",
            },
            // axisLine:{
            //     show:false
            // },
            // axisTick:{show:false}
          },
        ],
        splitLine: {
          show: false,
          lineStyle: {
            color: "#B3C0D1",
            width: 1,
            type: "dashed",
          },
        },
        series: [
          {
            name: "Count",
            type: "bar",
            stack: "state",
            label: {
              show: true,
              position: "top",
            },
            // data: [862, 1018, 964, 1026, 1679, 1600]
            data: [],
          },
        ],
      },
      self_vxeBtn: {
        height: "33px",
      },
      OUTData: false,
    };
  },
  created() {
    this.date_range = [this.GLOBAL.EptEqpAlarmReport_START_TIME, new Date()];
    this.date_range[0].setMonth(this.date_range[0].getMonth() - 1);
    this.searchBtn();
  },
  computed: {},
  methods: {
    initComboEqpModel() {
      this.modelId = undefined;
      if (this.eqpType) {
        this.$refs.eqpModel.initComboEqpModel(this.eqpType);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    modelIdChange() {
      this.eqpId = undefined;
      this.$refs.eqpId.initComboEqpId(this.eqpType, this.modelId);
    },
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.modelId = undefined;
    },
    eqpModelClear() {
      this.$refs.eqpId.eqpList = [];
      this.eqpId = undefined;
    },

    getRecipeNgListByRecipeId(value) {
      clearTimeout(clickTimeCheck);
      clickTimeCheck = setTimeout(() => {
        this.report2.series[0].data = [];
        this.report2.xAxis[0].data = [];
        this.report3.series[0].data = [];
        this.report3.xAxis[0].data = [];
        console.log(value.row.RECIPE_ID);
        console.log(value.row.COUNT);
        let recipeId = value.row.RECIPE_ID;
        let modelId = value.row.MODEL_ID ?? "";
        this.$ept.Report.getRecipeNgListByRecipeId(
          recipeId,
          this.facId,
          this.date_range[0].Format("yyyy-MM-dd"),
          this.date_range[1].Format("yyyy-MM-dd")
        ).then((res) => {
          console.log(res);
          this.failParaDetailByRecipeId_table = res.data.Data;
          for (let i in res.data.Data) {
            this.report2.series[0].data.push(res.data.Data[i].COUNT);
            this.report2.xAxis[0].data.push(res.data.Data[i].PARA_ID);
            this.report2.series[0].barWidth = 30 / res.data.Data + 2;
            if (res.data.length <= 8) {
              this.report2.xAxis[0].axisLabel.rotate = 0;
            } else {
              this.report2.xAxis[0].axisLabel.rotate = 90;
            }
          }
        });
        this.$ept.Report.getRecipeNgListByRecipeIdModelId(
          recipeId,
          modelId,
          this.facId,
          this.date_range[0].Format("yyyy-MM-dd"),
          this.date_range[1].Format("yyyy-MM-dd")
        ).then((res) => {
          this.failParaDetailByRecipeIdModelId_table = res.data.Data;
          console.log(res, "getRecipeNgListByRecipeIdModelId");
          for (let i in res.data.Data) {
            this.report3.series[0].data.push(res.data.Data[i].COUNT);
            this.report3.xAxis[0].data.push(res.data.Data[i].EQP_ID);
            this.report3.series[0].barWidth = 30 / res.data.Data + 2;
            if (res.data.length <= 5) {
              this.report3.xAxis[0].axisLabel.rotate = 0;
            } else {
              this.report3.xAxis[0].axisLabel.rotate = 90;
            }
          }
        });
      }, 600);
    },
    showDetailData(event) {
      clearTimeout(clickTimeCheck);
      this.$router.push({
        name: "143",
        params: { recipeId: event.row.RECIPE_ID, modelId: event.row.MODEL_ID },
      });
      // this.$router.push({path:'RecipeParaNg',query:{recipeId:event.row.RECIPE_ID,modelId:event.row.MODEL_ID}})
    },
    searchBtn() {
      if (this.date_range !== "") {
        console.log(this.date_range);
        let dtb1 = this.date_range[0];
        let dte1 = this.date_range[1];
        this.beginTime = dtb1.Format("yyyy-MM-dd HH:mm:ss");
        this.endTime = dte1.Format("yyyy-MM-dd HH:mm:ss");
      } else {
        this.beginTime = null;
        this.endTime = null;
      }

      this.report.series[0].data = [];
      this.report.yAxis[0].data = [];
      this.report2.series[0].data = [];
      this.report2.xAxis[0].data = [];
      this.report3.series[0].data = [];
      this.report3.xAxis[0].data = [];
      this.failParaDetailByRecipeId_table = [];
      this.failParaDetailByRecipeIdModelId_table = [];
      this.$ept.Report.getRecipeNgListQueryByCriteria(
        this.facId,
        this.eqpType,
        this.modelId ?? "",
        this.eqpId ?? "",
        this.date_range[0].Format("yyyy-MM-dd"),
        this.date_range[1].Format("yyyy-MM-dd")
      ).then((res) => {
        this.top20_table = res.data;
        if (res.data.length != 0) {
          for (let i = res.data.length - 1; i >= 0; i--) {
            this.report.series[0].data.push(res.data[i].COUNT);
            this.report.yAxis[0].data.push(res.data[i].RECIPE_ID);
            this.report.series[0].barWidth = 150 / res.data.length;
          }
        } else {
          this.$show.not_find_data();
        }
        this.$refs.GTable.setCurrentRow(this.top20_table[0]);
      });
    },
    exportData() {
      this.OUTData = true;
      this.$ept.Report.getRecipeNgListInfo(
        this.facId,
        this.eqpType,
        this.modelId,
        this.eqpId,
        this.date_range[0].Format("yyyy-MM-dd hh:mm:ss"),
        this.date_range[1].Format("yyyy-MM-dd hh:mm:ss")
      ).then((res) => {
        this.$refs.GTable.setCurrentRow(res.data[0]);
        this.$refs.GTable.exportData({
          type: "csv",
          data: res.data,
        });
        this.OUTData = false;
      });
    },
    //查询OEE
  },
  mounted() {
    // this.getEqpType();
    this.OeeWindowSize = window.onresize;
  },
  watch: {},
};
</script>

<style lang="scss" scoped>
.oee {
  &-container {
    /*margin: 30px;*/
    /*min-width: 1080px;*/
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }
  /*&-cont-search{*/
  /*    height: 80px;*/
  /*}*/
  &-cont-chart {
    margin: 10px 0;
    min-height: 100%;
  }
  &-cont-table {
    height: 100%;
  }
}
grid-content,
el-radio-group {
  line-height: 40px;
  height: 40px;
}
.el-date-editor {
  height: 36px !important;
}
.block {
  display: inline;
  float: left;
}
.echarts {
  width: 100% !important;
  min-height: 200px !important;
}

.el-row {
  margin-bottom: 10px;
  width: 100%;
  &:last-child {
    margin-bottom: 0;
  }
}
.el-col {
  border-radius: 4px;
}
.grid-content {
  border-radius: 4px;
  min-height: 40px;
  background-color: white;
}
.row-bg {
  padding: 10px 0;
  background-color: #f9fafc;
}
.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: left;
  height: 40px !important;
  line-height: 40px;
}
.el-aside {
  background-color: #d3dce6;
  color: #333;
  text-align: center;
  line-height: 200px;
}

.el-main {
  background-color: #e9eef3;
  color: #333;
  text-align: center;
  line-height: 160px;
}

body > .el-container {
  height: 260px;
  /*margin-bottom: 40px;*/
}

/*.el-container:nth-child(5) .el-aside,*/
/*.el-container:nth-child(6) .el-aside {*/
/*    line-height: 260px;*/
/*}*/

/*.el-container:nth-child(7) .el-aside {*/
/*    line-height: 320px;*/
/*}*/
</style>
