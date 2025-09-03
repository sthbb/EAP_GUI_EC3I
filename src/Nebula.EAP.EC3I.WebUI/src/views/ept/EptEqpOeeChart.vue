<template>
  <!-- 设备OEE查询 -->
  <div class="efficiency-container" style="min-height: 840px">
    <div class="efficiency-cont-search" style="margin-top: 10px">
      <el-row :gutter="10">
        <div
          class="grid-content"
          style="margin: 0px 0px 10px 0px; min-width: 350px"
        >
          <div style="min-width: 150px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              $t("tb_menu_eqpfactory:")
            }}</el-link>
            <!--            <div style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</div>-->
            <template>
              <fac v-model="facId"
                clearable
                :placeholder="$t('please_choose')">
              </fac>
            </template>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              $t("tb_menu_eqpstation")
            }}</el-link>
            <template>
              <el-select
                size="small"
                v-model="eqpType"
                @change="cmbEqpType_RowSelected"
                style="margin-right: 10px"
                clearable
                :placeholder="$t('please_choose')"
              >
                <el-option
                  v-for="(item, index) in eqpTypeList"
                  :key="index"
                  :label="item"
                  :value="item"
                >
                </el-option>
              </el-select>
            </template>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              $t("tb_menu_eqpmodel:")
            }}</el-link>
            <template>
              <el-select
                size="small"
                v-model="modelId"
                clearable
                :placeholder="$t('please_choose')"
                style="margin-right: 10px"
              >
                <el-option
                  v-for="(item, index) in eqpModelList"
                  :key="index"
                  :label="item"
                  :value="item"
                >
                </el-option>
              </el-select>
            </template>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <el-link :underline="false" style="margin: 0 10px 0 10px">{{
              $t("tb_menu_Functiontype")
            }}</el-link>
            <template>
              <el-select
                size="small"
                v-model="searchMode"
                :placeholder="$t('please_choose')"
                style="margin-right: 10px"
              >
                <el-option
                  v-for="item in allSearchMode"
                  :key="item"
                  :label="item"
                  :value="item"
                >
                </el-option>
              </el-select>
            </template>
          </div>
          <!--                    <div style="min-width: 200px;display: inline-block">-->
          <!--                        <template>-->
          <!--                            <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_startandendtime')}}</el-link>-->
          <!--                            <el-date-picker-->
          <!--                                    v-model="date_range"-->
          <!--                                    type="daterange"-->
          <!--                                    :picker-options="pickerOptions"-->
          <!--                                    :range-separator="$t('tg_till')"-->
          <!--                                    :start-placeholder="$t('tb_menu_startdate')"-->
          <!--                                    :end-placeholder="$t('tb_menu_enddate')"-->
          <!--                                    style="margin-right: 40px"-->
          <!--                                    align="right"-->
          <!--                                    :disabled = "this.searchMode=='GLR'">-->
          <!--                            </el-date-picker>-->
          <!--                        </template>-->
          <!--                    </div>-->
          <div style="min-width: 200px; display: inline-block">
            <template>
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                $t("tb_menu_Startdate1")
              }}</el-link>
              <el-date-picker
                v-model="startTime"
                size="small"
                type="date"
                style="width: 150px; margin-right: 10px"
                format="yyyy-MM-dd"
                value-format="yyyy-MM-dd"
                :disabled="this.searchMode == 'GLR'"
                :placeholder="$t('tg_choose_date')"
              >
              </el-date-picker>
            </template>
          </div>
          <div style="min-width: 200px; display: inline-block">
            <template>
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                $t("tb_menu_Enddate1")
              }}</el-link>
              <el-date-picker
                v-model="endTime"
                size="small"
                type="date"
                style="width: 150px; margin-right: 10px"
                format="yyyy-MM-dd"
                value-format="yyyy-MM-dd"
                :disabled="this.searchMode == 'GLR'"
                :placeholder="$t('tg_choose_date')"
              >
              </el-date-picker>
            </template>
          </div>
          <div style="min-width: 180px; display: inline-block">
            <template>
              <el-link :underline="false" style="margin: 0 10px 0 10px">{{
                $t("tb_menu_querytype")
              }}</el-link>
              <el-radio-group v-model="searchType" style="margin: 0 20px 0 0">
                <!--                                <el-radio label="area" size="small">区域</el-radio>-->
                <el-radio label="fac" size="medium">{{
                  $t("tb_eqplv_facid")
                }}</el-radio>
              </el-radio-group>
            </template>
          </div>
          <div
            style="
              min-width: 150px;
              display: inline-block;
              margin-right: 10px;
              margin-top: 10px;
            "
          >
            <!--            <el-button type="primary"-->
            <!--                       style="margin: 10px 10px 0px;"-->
            <!--                       @click.native.prevent="GetChartInfo">查询-->
            <!--            </el-button>-->
            <!--            <el-button type="primary"-->
            <!--                       style="margin: 10px 10px 0px;"-->
            <!--                       @click.native.prevent="GetEqpHist">{{$t('tb_menu_dataexport')}}-->
            <!--            </el-button>-->
            <vxe-button
              status="success"
              size="small"
              :style="self_vxeBtn"
              style="margin-left: 10px"
              @click="GetChartInfo"
              >{{ $t("btn_strip_uploadFailHist_query") }}</vxe-button
            >
            <vxe-button
              status="warning"
              size="small"
              :style="self_vxeBtn"
              style="margin-left: 10px"
              @click="GetEqpHist"
              >{{ $t("tb_menu_dataexport") }}
            </vxe-button>
          </div>
          <div style="float: right; margin: 0 auto; line-height: 50px">
            <el-tag
              type="info"
              effect="dark"
              color="#008000"
              size="mini"
              :hit="false"
              style="
                margin-right: 10px;
                padding: 0 15px;
                height: 25px;
                line-height: 25px;
              "
              >OEE
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#ffac04"
              size="mini"
              :hit="false"
              style="
                margin-right: 10px;
                padding: 0 15px;
                height: 25px;
                line-height: 25px;
              "
              >IDLE
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#4d3b62"
              size="mini"
              :hit="false"
              style="
                margin-right: 10px;
                padding: 0 10px;
                height: 25px;
                line-height: 25px;
              "
              >SETUP
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#276a7c"
              size="mini"
              :hit="false"
              style="margin-right: 10px; height: 25px; line-height: 25px"
              >DOWNSETUP
            </el-tag>
            <el-tag
              type="info"
              effect="dark"
              color="#ff0000"
              size="mini"
              :hit="false"
              style="height: 25px; line-height: 25px"
              >DOWNALARM
            </el-tag>
            <!--                        <el-button style="background: #008000" ></el-button>-->
            <!--                        <el-link :underline="false" style="padding-top:5px ;margin:0 10px">OEE</el-link>-->
            <!--                        <el-button style="background: #ffac04"></el-button>-->
            <!--                        <el-link :underline="false" style="padding-top:5px ;margin:0 10px">IDLE</el-link>-->
            <!--                        <el-button style="background: #4d3b62"></el-button>-->
            <!--                        <el-link :underline="false" style="padding-top:5px ;margin:0 10px">SETUP</el-link>-->
            <!--                        <el-button style="background: #276a7c"></el-button>-->
            <!--                        <el-link :underline="false" style="padding-top:5px ;margin:0 10px">DOWNSETUP</el-link>-->
            <!--                        <el-button style="background: #ff0000"></el-button>-->
            <!--                        <el-link :underline="false" style="padding-top:5px ;margin:0 10px">DOWNALARM</el-link>-->
          </div>
        </div>
      </el-row>
    </div>
    <el-row ref="oee_charts">
      <!--      <el-col :gutter="6"-->
      <!--              class="c_body"-->
      <!--        :span="24" style="min-width:350px">-->
      <!--        &lt;!&ndash;              :span="chart_size" style="min-width:350px">&ndash;&gt;-->
      <!--        <EptEqpOeeChartModel></EptEqpOeeChartModel>-->
      <!--      </el-col>-->
      <el-col
        :gutter="6"
        class="c_body"
        :span="24"
        style="min-width: 350px"
        v-for="(item, index) in oeeReportInChart"
        :key="index"
      >
        <!--              :span="chart_size" style="min-width:350px">-->
        <EptEqpOeeChartModel :oee-report-data="item"></EptEqpOeeChartModel>
      </el-col>

      <!--      <el-col :gutter="6"-->
      <!--              class="c_body"-->
      <!--              :span="chart_size" style="min-width:350px">-->
      <!--        <el-header style="background: #e2e1e6">{{ facName }} EQP OEE SUMMARY</el-header>-->
      <!--        <div class="efficiency-cont-chart" style="min-width: 200px">-->
      <!--          <el-row :gutter="6" style="margin-top: 20px ;margin-left: 10px">-->
      <!--            <v-echart :autoresize='true' :options="report[0]" id="eff_chart" style="height: 300px"/>-->
      <!--          </el-row>-->
      <!--        </div>-->
      <!--        <div style="margin-bottom: 5px">-->
      <!--          <template-->
      <!--              style="display: inline-block;">-->
      <!--            <el-button type="primary"-->
      <!--                       style="margin-left: 10px"-->
      <!--                       @click.native.prevent="dialogFormVisible = true,fac_id = 'FAC_1_1'">设备列表-->
      <!--            </el-button>-->
      <!--            <el-button type="primary"-->
      <!--                       style="float:right;margin-right: 10px"-->
      <!--                       @click.native.prevent="StartIntentStateBoard('FAC_1_1')">设备作业状态-->
      <!--            </el-button>-->
      <!--          </template>-->
      <!--        </div>-->
      <!--&lt;!&ndash;        <div class="efficiency-cont-table">&ndash;&gt;-->
      <!--&lt;!&ndash;          <edc_table&ndash;&gt;-->
      <!--&lt;!&ndash;              :data="oee_table"&ndash;&gt;-->
      <!--&lt;!&ndash;              :header="oee_header">&ndash;&gt;-->
      <!--&lt;!&ndash;          </edc_table>&ndash;&gt;-->
      <!--&lt;!&ndash;        </div>&ndash;&gt;-->
      <!--        <div class="oee-cont-table">-->
      <!--          &lt;!&ndash;            <vxe-toolbar refresh export/>&ndash;&gt;-->
      <!--          <vxe-table-->
      <!--              border-->
      <!--              stripe-->
      <!--              resizable-->
      <!--              keep-source-->
      <!--              :sync-resize="resize_table"-->
      <!--              ref="xTable"-->
      <!--              :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"-->
      <!--              :data="oee_table">-->
      <!--            <vxe-table-column align="center" v-for="(item,pos) in oee_header" :minWidth="pos==0?'100px':'80px'"-->
      <!--                              v-bind:field="item" v-bind:title="item"></vxe-table-column>-->
      <!--          </vxe-table>-->

      <!--        </div>-->
      <!--      </el-col>-->

      <!--      <el-col :gutter="6"-->
      <!--              class="c_body"-->
      <!--              :span="chart4_size" style="min-width: 350px">-->
      <!--        <el-header style="background: #e2e1e6">{{ facName4 }} EQP OEE SUMMARY</el-header>-->
      <!--        <div class="efficiency-cont-chart">-->
      <!--          <el-row :gutter="6" style="margin-top: 20px ;margin-left: 10px">-->
      <!--            <v-echart :autoresize='true' :options="report[4]" id="eff4_chart" style="height: 300px"/>-->
      <!--          </el-row>-->
      <!--        </div>-->
      <!--        <div style=";margin-bottom: 5px">-->
      <!--          <template-->
      <!--              style="display: inline-block;">-->
      <!--            <el-button type="primary"-->
      <!--                       style="margin-left: 10px"-->
      <!--                       @click.native.prevent="dialogFormVisible = true,fac_id = 'FAC_1_2'">设备列表-->
      <!--            </el-button>-->
      <!--            <el-button type="primary"-->
      <!--                       style="float:right;margin-right: 10px"-->
      <!--                       @click.native.prevent="StartIntentStateBoard('FAC_1_2')">设备作业状态-->
      <!--            </el-button>-->
      <!--          </template>-->
      <!--        </div>-->
      <!--        <div class="efficiency-cont-table">-->
      <!--          &lt;!&ndash;                    <el-header>查询数据</el-header>&ndash;&gt;-->
      <!--          <edc_table-->
      <!--              :data="oee4_table"-->
      <!--              :header="oee4_header">-->
      <!--          </edc_table>-->
      <!--        </div>-->
      <!--      </el-col>-->
      <!--      <el-col :gutter="6"-->
      <!--              class="c_body"-->
      <!--              :span="chart1_size" style="min-width: 350px">-->
      <!--        <el-header style="background: #e2e1e6">{{ facName1 }} EQP OEE SUMMARY</el-header>-->
      <!--        <div class="efficiency-cont-chart">-->
      <!--          &lt;!&ndash;                    <el-header>{{$t('tb_menu_Queryinformation')}}</el-header>&ndash;&gt;-->
      <!--          <el-row :gutter="6" style="margin-top: 20px ;margin-left: 10px">-->
      <!--            <v-echart :autoresize='true' :options="report[1]" id="eff1_chart" style="height: 300px"/>-->
      <!--          </el-row>-->
      <!--        </div>-->
      <!--        <div style=";margin-bottom: 5px">-->
      <!--          <template style="display: inline-block;">-->
      <!--            <el-button type="primary"-->
      <!--                       style="margin-left: 10px"-->
      <!--                       @click.native.prevent="dialogFormVisible = true,fac_id = 'FAC_2_1'">设备列表-->
      <!--            </el-button>-->
      <!--            <el-button type="primary"-->
      <!--                       style="float:right;margin-right: 10px"-->
      <!--                       @click.native.prevent="StartIntentStateBoard('FAC_2_1')">设备作业状态-->
      <!--            </el-button>-->
      <!--          </template>-->
      <!--        </div>-->
      <!--        <div class="efficiency-cont-table">-->
      <!--          <edc_table-->
      <!--              :data="oee1_table"-->
      <!--              :header="oee1_header">-->
      <!--          </edc_table>-->
      <!--        </div>-->
      <!--      </el-col>-->
      <!--      <el-col :gutter="6"-->
      <!--              class="c_body"-->
      <!--              :span="chart2_size" style="min-width: 350px">-->
      <!--        <el-header style="background: #e2e1e6">{{ facName2 }} EQP OEE SUMMARY-->
      <!--        </el-header>-->
      <!--        <div class="efficiency-cont-chart">-->
      <!--          &lt;!&ndash;                    <el-header>{{$t('tb_menu_Queryinformation')}}</el-header>&ndash;&gt;-->
      <!--          <el-row :gutter="2" style="margin-top: 20px ;margin-left: 10px">-->
      <!--            <v-echart :autoresize='true' :options="report[2]" id="eff2_chart" style="height: 300px"/>-->
      <!--          </el-row>-->
      <!--        </div>-->
      <!--        <div style=";margin-bottom: 5px">-->
      <!--          <template style="display: inline-block">-->
      <!--            <el-button type="primary"-->
      <!--                       style="margin-left: 10px"-->
      <!--                       @click.native.prevent="dialogFormVisible = true,fac_id = 'FAC_2_2'">设备列表-->
      <!--            </el-button>-->
      <!--            <el-button type="primary"-->
      <!--                       style="float:right;margin-right: 10px"-->
      <!--                       @click.native.prevent="StartIntentStateBoard('FAC_2_2')">设备作业状态-->
      <!--            </el-button>-->
      <!--          </template>-->
      <!--        </div>-->
      <!--        <div class="efficiency-cont-table">-->
      <!--          &lt;!&ndash;                    <el-header>查询数据</el-header>&ndash;&gt;-->
      <!--          <edc_table-->
      <!--              :data="oee2_table"-->
      <!--              :header="oee2_header">-->
      <!--          </edc_table>-->
      <!--        </div>-->
      <!--      </el-col>-->
      <!--      <el-col :gutter="6"-->
      <!--              class="c_body"-->
      <!--              :span="chart3_size" style="min-width: 350px">-->
      <!--        <el-header style="background: #e2e1e6">{{ facName3 }} EQP OEE SUMMARY</el-header>-->
      <!--        <div class="efficiency-cont-chart">-->
      <!--          &lt;!&ndash;                    <el-header>{{$t('tb_menu_Queryinformation')}}</el-header>&ndash;&gt;-->
      <!--          <el-row :gutter="2" style="margin-top: 20px ;margin-left: 10px">-->
      <!--            <v-echart :autoresize='true' :options="report[3]" id="eff3_chart" style="height: 300px"/>-->
      <!--          </el-row>-->
      <!--        </div>-->
      <!--        <div style=";margin-bottom: 5px">-->
      <!--          <template style="display: inline-block">-->
      <!--            <el-button type="primary"-->
      <!--                       style="margin-left: 10px"-->
      <!--                       @click.native.prevent="dialogFormVisible = true,fac_id = 'FAC_2_3'">设备列表-->
      <!--            </el-button>-->
      <!--            <el-button type="primary"-->
      <!--                       style="float:right;margin-right: 10px"-->
      <!--                       @click.native.prevent="StartIntentStateBoard('FAC_2_3')">设备作业状态-->
      <!--            </el-button>-->
      <!--          </template>-->
      <!--        </div>-->
      <!--        <div class="efficiency-cont-table">-->
      <!--          <edc_table-->
      <!--              :data="oee3_table"-->
      <!--              :header="oee3_header">-->
      <!--          </edc_table>-->
      <!--        </div>-->
      <!--      </el-col>-->
    </el-row>
    <!--        dialog-->
    <!--    <el-dialog title="状态详情"-->
    <!--               :visible.sync="dialogFormVisible"-->
    <!--               width="80%"-->
    <!--               @opened="openDetailDialog"-->
    <!--               v-dialogDrag>-->
    <!--      <el-header>{{$t('tb_menu_Queryinformation')}}</el-header>-->
    <!--      <vxe-table-->
    <!--          border-->
    <!--          stripe-->
    <!--          resizable-->
    <!--          keep-source-->
    <!--          auto-resize-->
    <!--          :sync-resize="resize_table"-->
    <!--          ref="eqp_info_table"-->
    <!--          height="500px"-->
    <!--          :data="oee_state_hist">-->
    <!--        <vxe-table-column align="center" v-for="(item,index) in oee_state_header" v-bind:minWidth="item.width"-->
    <!--                          v-bind:field="item.value"-->
    <!--                          v-bind:title="item.key" sortable :key="index"></vxe-table-column>-->
    <!--      </vxe-table>-->
    <!--      <div slot="footer" class="dialog-footer">-->
    <!--        <el-button @click="dialogFormVisible = false">取 消</el-button>-->
    <!--        <el-button type="primary" @click="dialogFormVisible = false">确 定</el-button>-->
    <!--      </div>-->
    <!--    </el-dialog>-->
    <!--    <el-dialog title="扫描"-->
    <!--               :visible.sync="dialogQrVisible"-->
    <!--               v-dialogDrag-->
    <!--    >-->
    <!--      <QuaggaQRCode :openQr='dialogQrVisible'-->
    <!--                    @test='testT($event)'/>-->
    <!--    </el-dialog>-->
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table ref="GTable" style="display: none" :data="eqp_hist"
        ><!--用于导出数据用，不参与页面显示-->
        <vxe-table-column
          align="center"
          field="EQP_TYPE"
          :title="$t('tb_eqp_type_kind')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="MODEL_ID"
          :title="$t('tb_addeqp_modelid')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EQP_ID"
          :title="$t('frm_item_eqpId')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="FAC_ID"
          :title="$t('tb_menu_eqpfactory1')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="AREA_ID"
          :title="$t('tb_menu_AREAID')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EQP_STATE"
          :title="$t('tb_eqp_state')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="CONTROL_STATE"
          :title="$t('tb_menu_CONTROLSTATE')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="RECIPE_ID"
          :title="$t('tb_menu_recipeid1')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="PROD_TYPE"
          :title="$t('tb_menu_producttype')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="LOT_ID"
          title="LOT"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="OEE"
          title="OEE"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EVENT_NAME"
          :title="$t('tb_event_time')"
          :minWidth="200"
        ></vxe-table-column>
        <vxe-table-column
          align="center"
          field="EVENT_TIME"
          :title="$t('tb_event_time')"
          :minWidth="200"
        ></vxe-table-column>
      </vxe-table>
    </el-col>
  </div>
</template>
  
  <script>
// import Edc_table from "../../component/edc_table";
// import messageBox from "../../service/messageBox";
//  import QuaggaQRCode from '../temp/QuaggaQRCode'
import EptEqpOeeChartModel from "./EptEqpOeeChartModel";
import fac from '@/component/select/facID/index';
export default {
  name: "EptEqpOeeChart",
  //components: {Edc_able,QuaggaQRCode},
  components: { EptEqpOeeChartModel,fac },
  data() {
    return {
      eqpTypeList: [],
      eqpModelList: [],
      qrStr: "",
      screenWidth: 1080,
      resize_table: false,
      facId: this.GLOBAL.EptAlarmReport_FAC_ID, //'',
      facName: "AAAA",
      facName4: "",
      facName1: "",
      facName2: "",
      facName3: "",
      searchType: "fac",
      allSearchMode: ["OEE"],
      searchMode: "OEE",
      allFacId: [],
      chart_size: 24,
      table_size: 24,
      chart1_size: 0,
      table1_size: 0,
      chart2_size: 0,
      table2_size: 0,
      chart3_size: 0,
      table3_size: 0,
      chart4_size: 0,
      table4_size: 0,
      allEqpType: [],
      allModelId: [],
      allEqpId: [],
      eqpType: this.GLOBAL.EptAlarmReport_EQP_TYPE, // '',
      modelId: "",
      date_range: [],
      startTime: this.GLOBAL.EptEqpAlarmReport_START_TIME, // null,
      endTime: null,
      EqpInfo: [],
      Count: [],
      CountDet: [],
      RunCount: [],
      IdleCount: [],
      DTCount: [],
      STCount: [],
      PMCount: [],
      EMCount: [],
      oee_table: [],
      oee1_table: [],
      oee2_table: [],
      oee3_table: [],
      oee4_table: [],
      oee_state_hist: [],
      oee_header: [],
      oee1_header: [],
      oee2_header: [],
      oee3_header: [],
      oee4_header: [],
      glr_header: [
        { p: "MES_STATE", l: "STATE", w: "120px" },
        { p: "EQP_COUNT", l: "COUNT", w: "120px" },
        {
          p: "RATIO",
          l: "RATIO",
          w: "120px",
        },
      ],
      oee_state_header: [
        { key: this.$t("Location"), value: "POSITION", width: "75px" },
        {
          key: this.$t("tb_addeqp_modelid"),
          value: "MODEL_ID",
          width: "125px",
        },
        {
          key: this.$t("tb_strip_trace_eqpId"),
          value: "EQP_ID",
          width: "155px",
        },
        { key: this.$t("tb_menu_AREAID1"), value: "AREA_ID", width: "125px" },
        {
          key: this.$t("frm_item_strip_original_startTime"),
          value: "START_TIME",
          width: "105px",
        },
        {
          key: this.$t("frm_item_strip_original_endTime"),
          value: "END_TIME",
          width: "105px",
        },
        { key: "OEE", value: "OEE", width: "85px" },
        { key: "COEE", value: "COEE", width: "85px" },
        { key: "IDLE", value: "IDLE", width: "85px" },
        { key: "SETUP", value: "SETUP", width: "85px" },
        { key: "DOWNALARM", value: "DOWNALARM", width: "100px" },
        { key: "DOWNSETUP", value: "DOWNSETUP", width: "100px" },
      ],
      eqp_hist: [],
      eqpId: "",
      dialogFormVisible: false,
      dialogQrVisible: false,
      fac_id: "",
      data_type: 1,
      report_size: 8,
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
      report: [
        {
          title: {
            //text: 'Equipment OEE Summary',
            left: "center",
          },
          color: [
            "#008000",
            "#ffac04",
            "#FF0000",
            "#276A7C",
            "#4D3B62",
            "#F9AB6B",
            "#6FBDD1",
            "#000000",
          ],
          //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
          tooltip: {
            trigger: "item",
            formatter: "{a} <br/>{b} : {c} ({d}%)",
          },
          legend: {
            orient: "vertical",
            top: 30,
            left: "left",
            // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
            data: [],
            show: true,
          },
          series: [
            {
              name: "",
              type: "pie",
              radius: "75%",
              center: ["50%", "50%"],
              data: [],
              minAngle: 1,
              emphasis: {
                itemStyle: {
                  shadowBlur: 10,
                  shadowOffsetX: 0,
                  shadowColor: "rgba(0, 0, 0, 0.5)",
                },
              },

              avoidLabelOverlap: true,
              label: {
                normal: {
                  show: true,
                  position: "outside",
                  textStyle: {
                    fontWeight: 200,
                    fontSize: 20,
                  },
                  formatter: "{d}%",
                },
                emphasis: {
                  show: false,
                },
              },
            },
          ],
        },
        {
          title: {
            //text: 'Equipment OEE Summary',
            left: "center",
          },
          color: [
            "#008000",
            "#ffac04",
            "#FF0000",
            "#276A7C",
            "#4D3B62",
            "#F9AB6B",
            "#6FBDD1",
            "#000000",
          ],
          //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
          tooltip: {
            trigger: "item",
            formatter: "{a} <br/>{b} : {c} ({d}%)",
          },
          legend: {
            orient: "vertical",
            top: 30,
            left: "left",
            // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
            data: [],
            show: true,
          },
          series: [
            {
              name: "",
              type: "pie",
              radius: "75%",
              center: ["50%", "50%"],
              data: [],
              minAngle: 1,
              emphasis: {
                itemStyle: {
                  shadowBlur: 10,
                  shadowOffsetX: 0,
                  shadowColor: "rgba(0, 0, 0, 0.5)",
                },
              },

              avoidLabelOverlap: true,
              label: {
                normal: {
                  show: true,
                  position: "outside",
                  textStyle: {
                    fontWeight: 200,
                    fontSize: 20,
                  },
                  formatter: "{d}%",
                },
                emphasis: {
                  show: false,
                },
              },
            },
          ],
        },
        {
          title: {
            //text: 'Equipment OEE Summary',
            left: "center",
          },
          color: [
            "#008000",
            "#ffac04",
            "#FF0000",
            "#276A7C",
            "#4D3B62",
            "#F9AB6B",
            "#6FBDD1",
            "#000000",
          ],
          //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
          tooltip: {
            trigger: "item",
            formatter: "{a} <br/>{b} : {c} ({d}%)",
          },
          legend: {
            orient: "vertical",
            top: 30,
            left: "left",
            // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
            data: [],
            show: true,
          },
          series: [
            {
              name: "",
              type: "pie",
              radius: "75%",
              center: ["50%", "50%"],
              data: [],
              minAngle: 1,
              emphasis: {
                itemStyle: {
                  shadowBlur: 10,
                  shadowOffsetX: 0,
                  shadowColor: "rgba(0, 0, 0, 0.5)",
                },
              },

              avoidLabelOverlap: true,
              label: {
                normal: {
                  show: true,
                  position: "outside",
                  textStyle: {
                    fontWeight: 200,
                    fontSize: 20,
                  },
                  formatter: "{d}%",
                },
                emphasis: {
                  show: false,
                },
              },
            },
          ],
        },
        {
          title: {
            //text: 'Equipment OEE Summary',
            left: "center",
          },
          color: [
            "#008000",
            "#ffac04",
            "#FF0000",
            "#276A7C",
            "#4D3B62",
            "#F9AB6B",
            "#6FBDD1",
            "#000000",
          ],
          //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
          tooltip: {
            trigger: "item",
            formatter: "{a} <br/>{b} : {c} ({d}%)",
          },
          legend: {
            orient: "vertical",
            top: 30,
            left: "left",
            // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
            data: [],
            show: true,
          },
          series: [
            {
              name: "",
              type: "pie",
              radius: "75%",
              center: ["50%", "50%"],
              data: [],
              minAngle: 1,
              emphasis: {
                itemStyle: {
                  shadowBlur: 10,
                  shadowOffsetX: 0,
                  shadowColor: "rgba(0, 0, 0, 0.5)",
                },
              },

              avoidLabelOverlap: true,
              label: {
                normal: {
                  show: true,
                  position: "outside",
                  textStyle: {
                    fontWeight: 200,
                    fontSize: 20,
                  },
                  formatter: "{d}%",
                },
                emphasis: {
                  show: false,
                },
              },
            },
          ],
        },
        {
          title: {
            //text: 'Equipment OEE Summary',
            left: "center",
          },
          color: [
            "#008000",
            "#ffac04",
            "#FF0000",
            "#276A7C",
            "#4D3B62",
            "#F9AB6B",
            "#6FBDD1",
            "#000000",
          ],
          //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
          tooltip: {
            trigger: "item",
            formatter: "{a} <br/>{b} : {c} ({d}%)",
          },
          legend: {
            orient: "vertical",
            top: 30,
            left: "left",
            // data: ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"],
            data: [],
            show: true,
          },
          series: [
            {
              name: "",
              type: "pie",
              radius: "75%",
              center: ["50%", "50%"],
              data: [],
              minAngle: 1,
              emphasis: {
                itemStyle: {
                  shadowBlur: 10,
                  shadowOffsetX: 0,
                  shadowColor: "rgba(0, 0, 0, 0.5)",
                },
              },

              avoidLabelOverlap: true,
              label: {
                normal: {
                  show: true,
                  position: "outside",
                  textStyle: {
                    fontWeight: 200,
                    fontSize: 20,
                  },
                  formatter: "{d}%",
                },
                emphasis: {
                  show: false,
                },
              },
            },
          ],
        },
      ],
      oeeReportInChart: [
        {
          facName: "",
          oee_table: [],
          resize_table: false,
          oee_header: [],
          oee_chart_data: [],
          oee_chart_color: [],
          selected: false,
        },
      ],
      self_vxeBtn: {
        height: "33px",
      },
    };
  },
  computed: {},
  methods: {
    initComboEqpType() {
      let facId = this.facId;
      this.$api.Common.getEqpTypeByFacId(facId).then((res) => {
        this.eqpTypeList = res.data;
        console.log(this.eqpTypeList);
        this.modelId = "";
        this.eqpModelList = [];
        this.eqpType = this.GLOBAL.EptAlarmReport_EQP_TYPE;
      });
    },
    initComboEqpModel() {
      let eqpType = this.eqpType;
      let facId = this.facId;
      this.modelId = "";
      this.$api.Common.getEqpModelByTypeByFacId(facId, eqpType).then((res) => {
        if (res.data.length > 0) {
          this.eqpModelList = res.data;
        }
      });
    },
    // initComboEqpModel(elem){
    //     let eqpType=elem.value
    //     return new Promise(resolve => {
    //         this.$api.eqpManagement.getAllEqpModel(eqpType).then(res => {
    //         let newList = [];
    //         this.$utils.toArray(res.data).forEach(item =>{
    //             newList.push({id:item.MODEL_ID,value:item.MODEL_ID,label:item.MODEL_ID});
    //         });
    //         this.eqpModelList = newList;
    //         if(newList && newList.length>0){
    //             this.modelId = newList[0]["value"]
    //         }else {
    //             this.modelId = ""
    //         }
    //         resolve(this.eqpModelList);
    //         });
    //     })
    // },
    testT(value) {
      console.log(this.$t("tb_menu_Scanningresults"), value);
      this.qrStr = value;
      this.$message({
        message: this.qrStr,
        type: "warning",
      });
      this.dialogQrVisible = false;
    },
    cmbEqpType_RowSelected(key1, key2) {
      // this.getEqpEfficiencyStateByModel()
    },
    GetChartInfo() {
      this.startTime = new Date(this.startTime).Format("yyyy-MM-dd");
      this.GetEqpFacId();
    },
    GetEqpFacIdOld() {
      if (this.startTime == null || this.endTime == null) {
        this.$show.openInfo(this.$t("tb_menu_pe_setime"));
        return;
      }
      this.$ept.Common.GetEqpFacId(this.eqpType, this.modelId, this.facId).then(
        (res) => {
          console.log(res);
          this.chart_size = 0;
          this.table_size = 0;
          this.chart1_size = 0;
          this.table1_size = 0;
          this.chart2_size = 0;
          this.table2_size = 0;
          this.chart3_size = 0;
          this.table3_size = 0;
          this.chart4_size = 0;
          this.table4_size = 0;
          let fac = [];
          for (let i = 0; i < res.data.length; i++) {
            if (this.searchType == "area") {
              switch (res.data[i]) {
                case "FAC_1_1":
                  this.chart_size = 24 / res.data.length;
                  this.table_size = 24 / res.data.length;
                  break;
                case "FAC_1_2":
                  this.chart4_size = 24 / res.data.length;
                  this.table4_size = 24 / res.data.length;
                  break;
                case "FAC_2_1":
                  this.chart1_size = 24 / res.data.length;
                  this.table1_size = 24 / res.data.length;
                  break;
                case "FAC_2_2":
                  this.chart2_size = 24 / res.data.length;
                  this.table2_size = 24 / res.data.length;
                  break;
                case "FAC_2_3":
                  this.chart3_size = 24 / res.data.length;
                  this.table3_size = 24 / res.data.length;
                  break;
              }
            } else {
              if (
                res.data[i].indexOf("CZHY-A") != -1 &&
                fac.indexOf("CZHY-A") == -1
              ) {
                fac.push("CZHY-A");
              }
              if (
                res.data[i].indexOf("CZHY-B") != -1 &&
                fac.indexOf("CZHY-B") == -1
              ) {
                fac.push("CZHY-B");
              }
              if (
                res.data[i].indexOf("CZHY-C") != -1 &&
                fac.indexOf("CZHY-C") == -1
              ) {
                fac.push("CZHY-C");
              }
            }
          }
          if (this.searchType == "area") {
            this.facName = "A1-1";
            this.facName4 = "A1-2";
            this.facName1 = "A2-1";
            this.facName2 = "A2-2";
            this.facName3 = "A2-3";
            for (let i = 0; i < res.data.length; i++) {
              switch (res.data[i]) {
                case "FAC_1_1":
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(0, res.data[i]);
                  } else {
                    this.GetEqpGlrChartInfo(0, res.data[i]);
                  }
                  break;
                case "FAC_1_2":
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(4, res.data[i]);
                  } else {
                    this.GetEqpGlrChartInfo(4, res.data[i]);
                  }
                  break;
                case "FAC_2_1":
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(1, res.data[i]);
                  } else {
                    this.GetEqpGlrChartInfo(1, res.data[i]);
                  }
                  break;
                case "FAC_2_2":
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(2, res.data[i]);
                  } else {
                    this.GetEqpGlrChartInfo(2, res.data[i]);
                  }
                  break;
                case "FAC_2_3":
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(3, res.data[i]);
                  } else {
                    this.GetEqpGlrChartInfo(3, res.data[i]);
                  }
                  break;
              }
            }
          } else {
            if (fac.length == 2) {
              fac = [""].concat(fac);
            }
            for (let i = 0; i < fac.length; i++) {
              console.log(fac[i]);
              switch (fac[i]) {
                case "":
                  this.facName = "ALL";
                  this.chart_size = 24 / fac.length;
                  this.table_size = 24 / fac.length;
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(0, "");
                  } else {
                    this.GetEqpGlrChartInfo(0, "");
                  }
                  break;
                case "CZHY-A":
                  this.facName1 = "CZHY-A";
                  this.chart1_size = 24 / fac.length;
                  this.table1_size = 24 / fac.length;
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(1, fac[i]);
                  } else {
                    this.GetEqpGlrChartInfo(1, fac[i]);
                  }
                  break;
                case "CZHY-B":
                  this.facName1 = "CZHY-B";
                  this.chart1_size = 24 / fac.length;
                  this.table1_size = 24 / fac.length;
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(2, fac[i]);
                  } else {
                    this.GetEqpGlrChartInfo(2, fac[i]);
                  }
                  break;
                case "CZHY-C":
                  this.facName1 = "CZHY-C";
                  this.chart1_size = 24 / fac.length;
                  this.table1_size = 24 / fac.length;
                  if (this.searchMode == "OEE") {
                    this.GetEqpOeeChartInfo(2, fac[i]);
                  } else {
                    this.GetEqpGlrChartInfo(2, fac[i]);
                  }
                  break;
              }
            }
          }
          this.recalculate();
        }
      );
    },
    GetEqpFacId() {
      if (this.startTime == null || this.endTime == null) {
        this.$show.openInfo(this.$t("tb_menu_pe_setime"));
        return;
      }
      this.$ept.Common.GetEqpFacId(this.eqpType, this.modelId, this.facId).then(
        (res) => {
          console.log(res);
          this.chart_size = 0;
          this.table_size = 0;
          this.chart1_size = 0;
          this.table1_size = 0;
          this.chart2_size = 0;
          this.table2_size = 0;
          this.chart3_size = 0;
          this.table3_size = 0;
          this.chart4_size = 0;
          this.table4_size = 0;
          let fac = [];
          for (let i = 0; i < res.data.length; i++) {
            if (
              res.data[i].indexOf("CZHY-A") != -1 &&
              fac.indexOf("CZHY-A") == -1
            ) {
              fac.push("CZHY-A");
            }
            if (
              res.data[i].indexOf("CZHY-B") != -1 &&
              fac.indexOf("CZHY-B") == -1
            ) {
              fac.push("CZHY-B");
            }
            if (
              res.data[i].indexOf("CZHY-C") != -1 &&
              fac.indexOf("CZHY-C") == -1
            ) {
              fac.push("CZHY-C");
            }
          }
          this.oeeReportInChart = [];
          //根据厂别将数据放到CHART中
          for (let i = 0; i < fac.length; i++) {
            // console.log(fac[i]);
            this.oeeReportInChart.push({
              facName: fac[i],
              eqpType: this.eqpType,
              modelId: this.modelId,
              startTime: this.startTime,
              endTime: this.endTime,
              oee_table: [],
              resize_table: false,
              oee_header: [],
              oee_chart_data: [10, 20, 30, 40, 50, 60],
            });

            this.GetEqpOeeChartInfo(i, fac[i]);
            // switch (fac[i]) {
            //   case "":
            //     this.facName = 'ALL';
            //     this.chart_size = (24 / fac.length);
            //     this.table_size = (24 / fac.length);
            //     if (this.searchMode == "OEE") {
            //       this.GetEqpOeeChartInfo(0, "");
            //     } else {
            //       this.GetEqpGlrChartInfo(0, "");
            //     }
            //     break;
            //   case 'CZHY-A':
            //     this.facName1 = 'CZHY-A';
            //     this.chart1_size = (24 / fac.length);
            //     this.table1_size = (24 / fac.length);
            //     if (this.searchMode == "OEE") {
            //       this.GetEqpOeeChartInfo(1, fac[i]);
            //     } else {
            //       this.GetEqpGlrChartInfo(1, fac[i]);
            //     }
            //     break;
            //   case 'CZHY-B':
            //     this.facName1 = 'CZHY-B';
            //     this.chart1_size = (24 / fac.length);
            //     this.table1_size = (24 / fac.length);
            //     if (this.searchMode == "OEE") {
            //       this.GetEqpOeeChartInfo(2, fac[i]);
            //     } else {
            //       this.GetEqpGlrChartInfo(2, fac[i]);
            //     }
            //     break;
            //   case 'CZHY-C':
            //     this.facName1 = 'CZHY-C';
            //     this.chart1_size = (24 / fac.length);
            //     this.table1_size = (24 / fac.length);
            //     if (this.searchMode == "OEE") {
            //       this.GetEqpOeeChartInfo(2, fac[i]);
            //     } else {
            //       this.GetEqpGlrChartInfo(2, fac[i]);
            //     }
            //     break;
            // }
          }
          console.log("oeeReportInChart");
          console.log(this.oeeReportInChart);
          if (this.oeeReportInChart.length == 0) {
            this.oeeReportInChart = [
              {
                facName: "",
                oee_table: [],
                resize_table: false,
                oee_header: [],
                oee_chart_data: [],
                oee_chart_color: [],
                selected: false,
              },
            ];
          }
          this.recalculate();
        }
      );
    },
    GetEqpOeeChartInfo(index, fac_id) {
      //放置数据
      this.$ept.Report.GetEqpOeeChartInfo(
        this.eqpType,
        this.modelId,
        this.startTime,
        this.endTime,
        fac_id
      ).then((res) => {
        //this.report.title.text = "Equipment OEE Summary";
        //this.report.legend.data = ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"];
        //this.report.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
        //chart值
        //插入chart值
        // this.oeeReportInChart[index];
        this.report[index].series[0].data = [];
        this.report[index].color = [];
        let seriesData = [];
        let chartColor = [];
        if (res.data.DAY.length > 0) {
          let a = 0;
          let dateTime = 0;
          for (let i = 0; i < res.data.DAY[0].INFO.length; i++) {
            let mesState = res.data.DAY[0].INFO[i].DATA_TYPE;
            if (mesState != "EQP_QTY") {
              if (mesState == "DOWNSETUP") {
                // mesState = "DT";
                chartColor.push("#276A7C");
              } else if (mesState == "DOWNALARM") {
                // mesState = "EL";
                chartColor.push("#FF0000");
              } else if (mesState == "SETUP") {
                // mesState = "ST";
                chartColor.push("#4D3B62");
              } else if (mesState == "PROD") {
                mesState = "OEE";
                chartColor.push("#008000");
              } else if (mesState == "IDLE") {
                chartColor.push("#ffac04");
              }
              let tempData = {
                name: mesState,
                value: res.data.DAY[0].INFO[i].BASE_DATA,
                selected: false,
              };
              seriesData.push(tempData);
            }
          }
          this.oeeReportInChart[index].oee_chart_data = seriesData;
          this.oeeReportInChart[index].oee_chart_color = chartColor;
          // this.report[index].series[0].data[a].selected = true;
        }
        let oeeTableTemp = [];
        let oeeHeaderTemp = [];
        oeeTableTemp = res.data.TABLE;
        for (let i = 0; i < res.data.HEADER.length; i++) {
          let headerData = {
            field: res.data.HEADER[i],
            title: res.data.HEADER[i],
            w: "120px",
          };
          oeeHeaderTemp.push(headerData);
        }
        this.oeeReportInChart[index].oee_header = oeeHeaderTemp;
        this.oeeReportInChart[index].oee_table = oeeTableTemp;
        // //插入table值
        // if (index == 0) {
        //   this.oee_table = res.data.TABLE;
        //   this.oee_header = [];
        //   for (let i = 0; i < res.data.HEADER.length; i++) {
        //     this.oee_header.push({p: res.data.HEADER[i], l: res.data.HEADER[i], w: '120px'});
        //   }
        // }
        // if (index == 1) {
        //   this.oee1_table = res.data.TABLE;
        //   this.oee1_header = [];
        //   for (let i = 0; i < res.data.HEADER.length; i++) {
        //     this.oee1_header.push({p: res.data.HEADER[i], l: res.data.HEADER[i], w: '120px'});
        //   }
        // }
        // if (index == 2) {
        //   this.oee2_table = res.data.TABLE;
        //   this.oee2_header = [];
        //   for (let i = 0; i < res.data.HEADER.length; i++) {
        //     this.oee2_header.push({p: res.data.HEADER[i], l: res.data.HEADER[i], w: '120px'});
        //   }
        // }
        // if (index == 3) {
        //   this.oee3_table = res.data.TABLE;
        //   this.oee3_header = [];
        //   for (let i = 0; i < res.data.HEADER.length; i++) {
        //     this.oee3_header.push({p: res.data.HEADER[i], l: res.data.HEADER[i], w: '120px'});
        //   }
        // }
        // if (index == 4) {
        //   this.oee4_table = res.data.TABLE;
        //   this.oee4_header = [];
        //   for (let i = 0; i < res.data.HEADER.length; i++) {
        //     this.oee4_header.push({p: res.data.HEADER[i], l: res.data.HEADER[i], w: '120px'});
        //   }
        // }
      });
    },
    GetEqpOeeChartInfoOld(index, fac_id) {
      this.$ept.Report.GetEqpOeeChartInfo(
        this.eqpType,
        this.modelId,
        this.startTime,
        this.endTime,
        fac_id
      ).then((res) => {
        //this.report.title.text = "Equipment OEE Summary";
        //this.report.legend.data = ['OEE', "IDLE", "WP", "DT", "ST", "PM", "EB", "EL"];
        //this.report.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
        this.report[index].series[0].data = [];
        this.report[index].color = [];
        if (res.data.DAY.length > 0) {
          let a = 0;
          let dateTime = 0;
          for (let i = 0; i < res.data.DAY[0].INFO.length; i++) {
            let mesState = res.data.DAY[0].INFO[i].DATA_TYPE;

            // color:['#08C623','#fff000','#276A7C','#4D3B62','#F9AB6B','#6FBDD1','#FFFFFF','#FF0000'],
            //data: ['OEE',"IDLE","DT","ST","PM","EB","WP","ALARM"],
            if (mesState != "EQP_QTY") {
              if (mesState == "DOWNSETUP") {
                // mesState = "DT";
                this.report[index].color.push("#276A7C");
              } else if (mesState == "DOWNALARM") {
                // mesState = "EL";
                this.report[index].color.push("#FF0000");
              } else if (mesState == "SETUP") {
                // mesState = "ST";
                this.report[index].color.push("#4D3B62");
              } else if (mesState == "PROD") {
                mesState = "OEE";
                this.report[index].color.push("#008000");
              } else if (mesState == "IDLE") {
                this.report[index].color.push("#ffac04");
              }
              this.report[index].series[0].data.push({
                name: mesState,
                value: res.data.DAY[0].INFO[i].BASE_DATA,
                selected: false,
              });

              if (res.data.DAY[0].INFO[i].BASE_DATA > dateTime) {
                a = this.report[index].series[0].data.length - 1;
                dateTime = res.data.DAY[0].INFO[i].BASE_DATA;
              }
            }
          }
          this.report[index].series[0].data[a].selected = true;
        }
        if (index == 0) {
          this.oee_table = res.data.TABLE;
          this.oee_header = [];
          for (let i = 0; i < res.data.HEADER.length; i++) {
            this.oee_header.push({
              p: res.data.HEADER[i],
              l: res.data.HEADER[i],
              w: "120px",
            });
          }
        }
        if (index == 1) {
          this.oee1_table = res.data.TABLE;
          this.oee1_header = [];
          for (let i = 0; i < res.data.HEADER.length; i++) {
            this.oee1_header.push({
              p: res.data.HEADER[i],
              l: res.data.HEADER[i],
              w: "120px",
            });
          }
        }
        if (index == 2) {
          this.oee2_table = res.data.TABLE;
          this.oee2_header = [];
          for (let i = 0; i < res.data.HEADER.length; i++) {
            this.oee2_header.push({
              p: res.data.HEADER[i],
              l: res.data.HEADER[i],
              w: "120px",
            });
          }
        }
        if (index == 3) {
          this.oee3_table = res.data.TABLE;
          this.oee3_header = [];
          for (let i = 0; i < res.data.HEADER.length; i++) {
            this.oee3_header.push({
              p: res.data.HEADER[i],
              l: res.data.HEADER[i],
              w: "120px",
            });
          }
        }
        if (index == 4) {
          this.oee4_table = res.data.TABLE;
          this.oee4_header = [];
          for (let i = 0; i < res.data.HEADER.length; i++) {
            this.oee4_header.push({
              p: res.data.HEADER[i],
              l: res.data.HEADER[i],
              w: "120px",
            });
          }
        }
      });
    },

    GetEqpGlrChartInfo(index, fac_id) {
      this.$ept.Report.GetEqpGlrChartInfo(
        this.eqpType,
        this.modelId,
        fac_id,
        new Date().Format("yyyy-MM-dd")
      ).then((res) => {
        this.report[index].series[0].data = [];
        this.report[index].color = [];
        if (res.data.DAY.length > 0) {
          let a = 0;
          let dateTime = 0;
          for (let i = 0; i < res.data.DAY.length; i++) {
            let mesState = res.data.DAY[i].MES_STATE;
            if (mesState != "EQP_QTY") {
              if (mesState == "DT") {
                this.report[index].color.push("#276A7C");
              } else if (mesState == "EL") {
                this.report[index].color.push("#000000");
              } else if (mesState == "ST") {
                this.report[index].color.push("#4D3B62");
              } else if (mesState == "GLR") {
                this.report[index].color.push("#008000");
              } else if (mesState == "EB") {
                this.report[index].color.push("#6FBDD1");
              } else if (mesState == "WP" || mesState == "DOWN") {
                this.report[index].color.push("#FF0000");
              } else if (mesState == "IDLE") {
                this.report[index].color.push("#ffac04");
              } else if (mesState == "PM") {
                this.report[index].color.push("#f97480");
              }
              if (res.data.DAY[i].TOTAL_TIME > dateTime) {
                a = i;
                dateTime = res.data.DAY[i].TOTAL_TIME;
              }
              this.report[index].series[0].data.push({
                name: mesState,
                value: res.data.DAY[i].TOTAL_TIME,
                selected: false,
              });
            }
          }
          this.report[index].series[0].data[a].selected = true;
        }
        if (
          res.data.TABLE.length > 0 &&
          res.data.TABLE[res.data.TABLE.length - 1].MES_STATE == "OEE"
        ) {
          res.data.TABLE.pop();
        }
        if (index == 0) {
          this.oee_table = res.data.TABLE;
          this.oee_header = this.glr_header;
        }
        if (index == 1) {
          this.oee1_table = res.data.TABLE;
          this.oee1_header = this.glr_header;
        }
        if (index == 2) {
          this.oee2_table = res.data.TABLE;
          this.oee2_header = this.glr_header;
        }
        if (index == 3) {
          this.oee3_table = res.data.TABLE;
          this.oee3_header = this.glr_header;
        }
        if (index == 4) {
          this.oee4_table = res.data.TABLE;
          this.oee4_header = this.glr_header;
        }
      });
    },
    //导出
    GetEqpHist() {
      this.$ept.Report.GetEqpHist(
        this.eqpType,
        this.modelId,
        this.startTime,
        this.endTime,
        this.facId
      ).then((res) => {
        this.eqp_hist = res.data;
        // this.$refs.GTable.setCurrentRow(res.data[0])
        this.$refs.GTable.exportData({
          type: "csv",
          data: res.data,
        });
      });
    },
    recalculate() {},
    IntentActivity() {
      // if (this.date_range.length == 0) {
      //     this.$show.ToastWarning("请输入起止时间！");
      //     return;
      // }
      // this.$router.push(
      //     {name:'143',
      //         params:
      //             {
      //                 eqpType:this.eqpType,
      //                 startTime:this.date_range[0].Format('yyyy-MM-dd'),
      //                 endTime:this.date_range[1].Format('yyyy-MM-dd'),
      //                 facId:this.facId
      //             }
      //     })
    },
    openDetailDialog() {
      this.GetOeeEqpStateHist();
    },
    //设备列表
    GetOeeEqpStateHist() {
      console.log(this.modelId);
      this.oee_state_hist = [];
      this.$ept.Report.GetOeeEqpStateHist(
        this.eqpType,
        this.startTime,
        this.endTime,
        this.fac_id,
        this.modelId
      ).then((res) => {
        this.oee_state_hist = res.data;
      });
    },
    StartIntentStateBoard(fac_id) {
      this.$route.push({
        path: "/EptEqpStateBoard",
        query: { eqpType: this.eqpType, modelId: this.modelId, facId: fac_id },
      });
    },
    exportData() {
      this.$refs.xTable.exportData({
        type: "csv",
        data: this.oee_state_hist,
      });
    },
  },
  beforeCreate() {},
  created() {
    // const end = new Date();
    // const start = new Date();
    // start.setTime(start.getTime());
    // this.date_range = [start, end];
    // this.startTime = new Date(new Date().getTime() - 24*60*60*1000).Format('yyyy-MM-dd');
    this.endTime = new Date().Format("yyyy-MM-dd");
    // this.initComboEqpFactory();
    // this.initComboEqpType();
  },
  mounted() {
    // this.screenWidth =document.body.clientWidth;
    // // 监听窗口大小
    // window.onresize = () => {
    //     return (() => {
    //         this.screenWidth = document.body.clientWidth
    //
    //     })()
    //}
  },
  updated() {},
  watch: {
    eqpType: {
      handler(newVal, oldVal) {
        this.initComboEqpModel();
      },
    },
    facId: {
      handler(newVal, oldVal) {
        this.initComboEqpType();
      },
    },
  },
};
</script>
  
  <style lang="scss" scoped>
.oee {
  &-container {
    min-width: 1080px;
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }

  &-cont-chart {
    margin: 10px 0;
    min-height: 100%;
  }

  &-cont-table {
    height: 100%;
  }
}

.c_body {
  border: 2px solid #b7b4e6;
  margin: 0px 0px 0px 0px;
}

.EQP-range {
  margin-right: 0px;
  margin-left: 0px;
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

.el-row {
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
  min-height: 36px;
}

.row-bg {
  padding: 10px 0;
  background-color: #f9fafc;
}

.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  height: 40px !important;
  line-height: 40px;
}

.EQPState {
  padding-bottom: 40px;
  border-top: 5px double #000;
  padding-top: 30px;

  .el-col .el-row {
    border: 1px solid #000;
    height: 30px;
  }

  .el-col {
    margin: 5px;
  }
}

.EQP-range {
  margin-right: 0px;
  margin-left: 0px;
}

.eqp-size {
  height: 100%;
  font-size: 15px;
}

/*.eqp-color{*/
/*    background: red;*/
/*}*/
body > .el-container {
  height: 260px;
}
</style>
  