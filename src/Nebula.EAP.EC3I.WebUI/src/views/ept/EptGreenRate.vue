<template>
  <div>
    <!-- 绿灯率记录 -->
    <!--ConfigUpdate-->
    <el-row :gutter="1">
      <!-- <el-col :span="3">
        <div class="grid-content">
          <el-link :underline="false" style="margin:0 10px 0 10px">{{$t('tb_menu_eqpfactory:')}}</el-link>
          <template>
            <el-select size="mini" v-model="facId" clearable :placeholder="$t('please_choose')"
                       style="margin-right: 10px">
              <el-option
                  v-for="item in allFacId"
                  :key="item"
                  :label="item"
                  :value="item">
              </el-option>
            </el-select>
          </template>
        </div>
      </el-col> -->
      <div class="grid-content">
        <el-col :span="24">
          <el-link :underline="false" style="margin: 0 10px 0 10px">{{
            $t("tb_menu_eqpstation")
          }}</el-link>
          <template>
            <el-select
              size="small"
              v-model="eqpType"
              clearable
              disabled
              :placeholder="$t('please_choose')"
            >
              <el-option
                v-for="(item, index) in eqpTypeList"
                :key="index"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </template>
          <el-link :underline="false" style="margin-left: 10px">{{
            $t("tb_menu_startandendtime")
          }}</el-link>
          <el-date-picker
            v-model="date_range"
            size="small"
            type="datetimerange"
            :picker-options="pickerOptions"
            :range-separator="$t('tg_till')"
            :start-placeholder="$t('tb_menu_startdate')"
            :end-placeholder="$t('tb_menu_enddate')"
            format="MM-dd 08:00:00"
            align="right"
            style="margin-left: 10px"
          >
          </el-date-picker>
          <vxe-button
            status="success"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="getGreenRateInfo"
            >{{ $t("btn_strip_dieTrace_query") }}</vxe-button
          >
          <vxe-button
            status="warning"
            size="small"
            :style="self_vxeBtn"
            style="margin-left: 10px"
            @click="exportData"
            >{{ $t("tb_menu_dataexport") }}
          </vxe-button>
        </el-col>
      </div>
    </el-row>
    <el-row>
      <el-container class="Green-Rate-chart">
        <el-header>{{ $t("tb_menu_Equipmentgreenlightratequery") }}</el-header>
        <vxe-table
          border
          stripe
          resizable
          auto-resize
          keep-source
          ref="xTable"
          size="mini"
          align="center"
          :height="tableHeight"
          :toolbar="{
            id: 'toolbarMenu',
            refresh: true,
            export: true,
            zoom: true,
          }"
          :data="GreenRateData"
        >
          <vxe-table-column
            field="EQP_TYPE"
            :title="$t('frm_item_recipe_upload_eqpType')"
          ></vxe-table-column>
          <vxe-table-column
            field="GREEN_RATE"
            :title="$t('mu_eptgreenrate1')"
          ></vxe-table-column>
          <vxe-table-column
            field="GREEN_COUNT"
            :title="$t('tb_menu_Numberofgreenlights')"
          ></vxe-table-column>
          <vxe-table-column
            field="EQP_COUNT"
            :title="$t('tb_menu_eqpcount')"
          ></vxe-table-column>
          <vxe-table-column
            field="EVENT_TIME"
            :title="$t('EVENT_TIME_Label')"
          ></vxe-table-column>
        </vxe-table>
        <vxe-pager
          :loading="loading"
          :current-page="tablePage1.currentPage"
          :page-size="tablePage1.pageSize"
          :total="tablePage1.totalResult"
          :layouts="[
            'PrevPage',
            'JumpNumber',
            'NextPage',
            'FullJump',
            'Sizes',
            'Total',
          ]"
          @page-change="handlePageChange1"
        >
        </vxe-pager>
      </el-container>
    </el-row>
  </div>
</template>

<script>
export default {
  name: "EptGreenRate",
  data() {
    return {
      tableHeight: window.innerHeight - 300,
      loading: false,
      ifSearch: false,
      facId: "",
      eqpType: "WireBond",
      EQP_TYPE: "",
      EVENT_TMIE: "",
      date_range: "",
      eqpTypeList: [],
      allFacId: [],
      GreenRateData: [],
      self_vxeBtn: {
        height: "33px",
      },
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
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
    };
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 300;
    };
  },
  created() {
    this.getEqpFactory();
    this.initComboEqpType();
    const end = new Date();
    const start = new Date();
    start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
    this.date_range = [start, end];
  },
  methods: {
    getEqpFactory() {
      this.$api.Common.getEqpFactory().then((res) => {
        this.facList = res.data;
        this.allFacId = res.data;
      });
    },

    initComboEqpType() {
      this.$api.eqpManagement.getAllEqpType().then((res) => {
        this.eqpTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
      });
    },

    getGreenRateInfo() {
      if (this.date_range.length == 0) {
        this.showTip(this.$t("tb_menu_pe_setime"));
        return;
      }

      if (this.eqpType === "") {
        this.showTip(this.$t("please_choose_recipe_upload_eqpType"));
        return;
      }
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      this.$ept.Report.getEqpGreenRate(
        this.date_range[0].Format("yyyy-MM-dd 08:00:00"),
        this.date_range[1].Format("yyyy-MM-dd 08:00:00"),
        this.eqpType,
        currentPage,
        pageSize
      ).then((res) => {
        if(res.data.List.length===0){
          this.$show.not_find_data();
        } 
        this.GreenRateData = res.data.List
        this.ifSearch = true
        this.tablePage1.totalResult = res.data.RecordsTotal
        this.loading = false
      })
    },
    exportData() {
      if (!this.ifSearch) {
        this.showTip(this.$t("tb_menu_pc_querybeforedata"));
        return;
      }

      this.$ept.Report.exportEqpDataInfo(
        this.date_range[0].Format("yyyy-MM-dd 08:00:00"),
        this.date_range[1].Format("yyyy-MM-dd 08:00:00"),
        this.eqpType
      ).then((res) => {
        this.$refs.xTable.setCurrentRow(res.data[0]);
        this.$refs.xTable.exportData({
          type: "csv",
          data: res.data,
        });
      });
    },
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getGreenRateInfo();
    },

    showTip(msg) {
      this.$message({
        message: msg,
        type: "warning",
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.dashboard {
  &-container {
    min-width: 1080px;
    /*border:2px solid #000;*/
  }

  &-text {
    font-size: 30px;
    line-height: 46px;
  }
}

.Green-Rate-chart {
  margin-top: 10px;
}

.el-header,
.el-footer {
  background-color: #b3c0d1;
  color: #333;
  text-align: center;
  line-height: 60px;
  font-size: 30px;
  block-size: auto;
}

.el-main {
  background-color: #e9eef3;
  color: #333;
  text-align: center;
  line-height: 160px;
  padding: 0;
}

.el-row {
  margin-bottom: 20px;
  width: 100%;
  &:last-child {
    margin-bottom: 0;
  }
}
.el-col {
  border-radius: 4px;
  margin-top: 10px;
}

.basic {
  min-width: 800px;
}

.el-select {
  width: 150px;
}
.grid-content {
  border-radius: 4px;
  min-height: 36px;
}

.el-link {
  width: 75px;
}
</style>


