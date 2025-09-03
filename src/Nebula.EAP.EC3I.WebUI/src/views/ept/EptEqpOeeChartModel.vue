<template>
  <div>
    <el-header style="background: #e2e1e6">{{ oeeReportData.facName }} EQP OEE SUMMARY</el-header>
    <div class="efficiency-cont-chart" style="min-width: 200px">
      <el-row :gutter="6" style="margin-top: 20px ;margin-left: 10px">
        <v-echart :autoresize='true' :options="oeeReport" id="eff_chart" style="height: 300px"/>
      </el-row>
    </div>
    <div style="margin-bottom: 5px">
      <template
          style="display: inline-block;">
        <el-button type="primary"
                   style="margin-left: 10px"
                   @click.native.prevent="dialogFormVisible = true,fac_id = 'FAC_1_1'">设备列表
        </el-button>
<!--        <el-button type="primary"-->
<!--                   style="float:right;margin-right: 10px"-->
<!--                   @click.native.prevent="StartIntentStateBoard('FAC_1_1')">设备作业状态-->
<!--        </el-button>-->
      </template>
    </div>
        <el-dialog title="状态详情"
                   :visible.sync="dialogFormVisible"
                   width="80%"
                   @opened="openDetailDialog">
          <vxe-button status="warning" size="small" :style="self_vxeBtn"
                      style="margin-bottom: 20px"
                      @click="GetEqpHist">{{$t('tb_menu_dataexport')}}
          </vxe-button>
          <vxe-table
              border
              stripe
              resizable
              keep-source
              auto-resize
              :sync-resize="resize_table"
              ref="eqp_info_table"
              height="500px"
              :data="oee_state_hist">
            <vxe-table-column align="center" v-for="(item,index) in oee_state_header" v-bind:minWidth="item.width"
                              v-bind:field="item.value"
                              v-bind:title="item.key" sortable :key="index"></vxe-table-column>
          </vxe-table>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogFormVisible = false">取 消</el-button>
            <el-button type="primary" @click="dialogFormVisible = false">确 定</el-button>
          </div>
        </el-dialog>
    <div class="oee-cont-table">
      <!--            <vxe-toolbar refresh export/>-->
      <vxe-table
          border
          stripe
          resizable
          keep-source
          :sync-resize="oeeReportData.resize_table"
          ref="xTable"
          :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
          :data="oeeReportData.oee_table">
          <template v-for="(item,pos) in oeeReportData.oee_header">
            <vxe-table-column align="center"  
              :minWidth="pos==0?'100px':'80px'" 
              :field="item.field" 
              :title="item.title">
            </vxe-table-column>
          </template>
      </vxe-table>

    </div>
    <el-col :span="20" style="border-radius: 4px">
      <vxe-table
              ref="GTable"
              style="display: none"
              :data="eqp_hist"><!--用于导出数据用，不参与页面显示-->
        <vxe-table-column align="center" field="MODEL_ID" :title="$t('tb_addeqp_modelid')" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="EQP_ID" :title="$t('frm_item_eqpId')" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="AREA_ID" title="设备位置" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="START_TIME" :title="$t('frm_item_strip_original_startTime') :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="END_TIME" :title="$t('frm_item_strip_original_endTime')" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="OEE" title="OEE" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="IDLE" title="IDLE" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="SETUP" title="SETUP" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="DOWNALARM" title="DOWNALARM" :minWidth="200"></vxe-table-column>
        <vxe-table-column align="center" field="DOWNSETUP" title="DOWNSETUP" :minWidth="200"></vxe-table-column>
      </vxe-table>
    </el-col>
  </div>
</template>

<script>
export default {
  name: "EptEqpOeeChartModel",
  props: {
    oeeReportData:{
      facName: String,
      eqpType:String,
      modelId:String,
      startTime:String,
      endTime:String,
      oee_table: Array,
      resize_table: Boolean,
      oee_header:Array ,
      oee_chart_data:Array,
      oee_chart_color:Array,
      selected:Boolean,
    }
  },
  data() {
    return {
      oeeReport:
          {
            title: {
              text: 'Equipment OEE Summary',
              left: 'center'
            },
            color: ['#008000', '#ffac04', '#FF0000', '#276A7C', '#4D3B62', '#F9AB6B', '#6FBDD1', '#000000'],
            //this.report3.legend.data = ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"];
            tooltip: {
              trigger: 'item',
              formatter: '{a} <br/>{b} : {c} ({d}%)'
            },
            legend: {
              orient: 'vertical',
              top: 30,
              left: 'left',
              data: ['OEE', "IDLE", "SETUP","DOWNSETUP","DOWNALARM"],
              // data: [],
              show: true
            },
            series: [
              {
                name: '',
                type: 'pie',
                radius: '70%',
                center: ['50%', '65%'],
                // data: [10, 30, 50, 60, 70, 90],
                data:[],
                minAngle: 1,
                emphasis: {
                  itemStyle: {
                    shadowBlur: 10,
                    shadowOffsetX: 0,
                    shadowColor: 'rgba(0, 0, 0, 0.5)'
                  }
                },

                avoidLabelOverlap: true,
                label: {
                  normal: {
                    show: true,
                    position: 'outside',
                    textStyle: {
                      fontWeight: 200,
                      fontSize: 20
                    },
                    formatter: '{d}%',

                  },
                  emphasis: {
                    show: false,
                  }
                },
              }
            ]
          },
      resize_table:false,
      oee_state_hist:[],
      dialogFormVisible:false,
      eqp_hist: [],
      self_vxeBtn: {
        height: "33px",
        left:"94%"
      },
      oee_state_header: [
        {key: this.$t('Location'), value: "POSITION", width: "75px"},
        {key: this.$t('tb_addeqp_modelid'), value: "MODEL_ID", width: "125px"},
        {key: this.$t('tb_strip_trace_eqpId'), value: "EQP_ID", width: "155px"},
        {key: this.$t('tb_menu_AREAID1'), value: "AREA_ID", width: "125px"},
        {key: this.$t('frm_item_strip_original_startTime'), value: "START_TIME", width: "105px"},
        {key: this.$t('frm_item_strip_original_endTime'), value: "END_TIME", width: "105px"},
        {key: "OEE", value: "OEE", width: "85px"},
        {key: "IDLE", value: "IDLE", width: "85px"},
        {key: "SETUP", value: "SETUP", width: "85px"},
        {key: "DOWNALARM", value: "DOWNALARM", width: "100px"},
        {key: "DOWNSETUP", value: "DOWNSETUP", width: "100px"}],
    }
  },
  created() {

  },
  watch:{
    oeeReportData:{
      handler(val, oldVal){
        console.log("val="+val);
        console.log("oldVal="+oldVal);
        this.init();
      },
      deep:true //true 深度监听
    }
  },
  methods: {
    openDetailDialog() {
      console.log("openDetailDialog");
      this.GetOeeEqpStateHist();
    },
    //设备列表
    GetOeeEqpStateHist() {
      console.log("GetOeeEqpStateHist");
      this.oee_state_hist = [];
      this.$ept.Report.GetOeeEqpStateHist(this.oeeReportData.eqpType, this.oeeReportData.startTime, this.oeeReportData.endTime, this.oeeReportData.facName,this.oeeReportData.modelId).then(res => {
        console.log(res)
        this.oee_state_hist = res.data;
      });
    },
    //导出
    GetEqpHist() {
      this.$ept.Report.GetOeeEqpStateHist(this.oeeReportData.eqpType, this.oeeReportData.startTime, this.oeeReportData.endTime, this.oeeReportData.facName,this.oeeReportData.modelId).then(res => {
        this.eqp_hist = res.data;
        this.$refs.GTable.exportData({
          type: 'csv',
          data: res.data
        });
      });
    },
    StartIntentStateBoard() {

    },
    init(){
      console.log("init");
      console.log(this.oeeReportData.facName);
      console.log(this.oeeReportData.oee_chart_data);
      this.$nextTick(()=>{
        this.oeeReport.series[0].data =[];
        this.oeeReportData.oee_chart_data.forEach(item=>{
          this.oeeReport.series[0].data.push({
            name: item.name,
            value: item.value,
            selected: item.selected});

          // this.oeeReport.series[0].data.push(item.value);
        });
        this.oeeReport.color = this.oeeReportData.oee_chart_color;
        // this.oeeReport.series[0].data=this.oee_chart_data;
      });

    }
  }
}
</script>

<style scoped>

</style>