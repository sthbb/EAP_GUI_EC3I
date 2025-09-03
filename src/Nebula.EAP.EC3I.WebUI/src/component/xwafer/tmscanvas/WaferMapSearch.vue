<template>
  <div id="stage"  style="position:relative;">
    <el-row>
      
      <el-col :span="5">
        <h3> 信息输入</h3>
        <vxe-form title-width="100" title-align="left" title-colon @submit="handleSearch" style="padding: 0 10px !important">
          <vxe-form-item title="芯片刻号" field="WAFER_ID" :span="24">
            <vxe-input v-model="SearchFormData.WAFER_ID"></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="流程卡号" field="LOT_ID" :span="24">
            <vxe-input v-model="SearchFormData.LOT_ID"></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="工序" field="OPER_ID" :span="24">
            <vxe-input v-model="SearchFormData.OPER_ID"></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="客户代码" field="CUST_ID" :span="24">
            <vxe-input v-model="SearchFormData.CUST_ID"></vxe-input>
          </vxe-form-item>
          <vxe-form-item title="版本" field="VER" reset-value="" :span="24">
            <vxe-input v-model="SearchFormData.VER" type="number" min="0" max="99999"></vxe-input>
          </vxe-form-item>
          <vxe-form-item>
            <vxe-button type="submit" status="primary">查询</vxe-button>
            <vxe-button @click="handleReset">重置</vxe-button>
          </vxe-form-item>
        </vxe-form>
        <vxe-grid border show-overflow auto-resize resizable keep-source ref="xTable" max-height="500" row-id="MAT_ID" 
          align="center" :loading="loading" :data="tableData">
          <!-- <vxe-table-column type="seq" title="序号" width="60" fixed="left"></vxe-table-column> -->
          <vxe-table-column field="right" title="操作" width="60" fixed="left">
            <template #default="{ row }">
              <vxe-button type="text" @click="haandlePreViewShow(row)" icon="fa fa-eye"></vxe-button>
            </template>
          </vxe-table-column>
          <vxe-table-column field="LOT_ID" title="批次号" width="150"></vxe-table-column>
          <vxe-table-column field="WAFER_ID" title="芯片刻号" width="140"></vxe-table-column>
          <vxe-table-column field="OPER_ID" title="工序" width="80"></vxe-table-column>
          <vxe-table-column field="CUST_ID" title="客户代码" width="80"></vxe-table-column>
          <vxe-table-column field="VER" title="版本" width="70"></vxe-table-column>
          <vxe-table-column field="TESTER" title="测试机" width="100"></vxe-table-column>
          <vxe-table-column field="PROBER" title="探针台" width="100"></vxe-table-column>
          <vxe-table-column field="SITEQTY" title="SITE数" width="100"></vxe-table-column>
          <template #pager>
            <vxe-pager :loading="loading" :current-page="tablePage.Page" :page-size="tablePage.Size"
              :total="tablePage.totalResult" @page-change="handlePageChange">
            </vxe-pager>
          </template>
        </vxe-grid>
        </el-col>
      <el-col :span="10" style="padding: 0 10px !important">
        <!-- <h3>查看Wafer Map</h3> -->
        <div id="wafer_maps" style="width:600px;height:100%;">
          <wafer-map ref="wafermap2" :org-datas="orgDatas" :get-color="getColor" @dieClick="dieClick" />
        </div>
      </el-col>
      <el-col v-if="preViewModalFlg" :span="9">
        <h3>详细Bin信息</h3>
        <vxe-grid v-if="preViewModalFlg" align="center" row-id="title" auto-resize height="700" border show-overflow keep-source
          :columns="BINColumn" :data="BinList">
          <template v-slot:colorDom="{ row }">
            <div
              :style="{ width: 30 + 'px', height: 30 + 'px', backgroundColor: '#' + getColorStr(row.Color), margin: 'auto' }">
            </div>
          </template>
          <template v-slot:RATE="{ row }">
            {{ row.RATE + "%" }}
          </template>
        </vxe-grid>
      </el-col>
    </el-row>

  </div>
</template>

<script>

import WaferMap from './WaferMap'
export default {
  components: {
    WaferMap
  },
  data() {
    return {
      selectedWafer: { waferId: '' },
      curDie: {},
      refresh: true,
      orgDatas: {},
      apiOptions: {},
      loading: false,
      tablePage: {
        //分页器
        Page: 1,
        Size: 10,
        totalResult: 0,
      },
      SearchFormData: {
        WAFER_ID: "",
        CUST_ID: "",
        LOT_ID: "",
        VER: "",
        OPER_ID: "",
      },
      tableData: [],
      BINColumn: [
        { title: "序号", type: 'seq', width: '10%' },
        {
          field: 'Color', title: '颜色', width: '20%', slots: {
            default: 'colorDom'
          }
        },
        {
          field: 'title', title: 'BIN', width: '20%'
        },
        {
          field: 'Count', title: '数量', width: '20%'
        },
        {
          field: 'CountT', title: '占比', width: '20%'
        }
      ],
      BinList: [

      ],
      preViewModalFlg: true,
    }
  },
  computed: {

  },
  created() {
    this.reloadPage();
  },
  mounted() {

  },
  methods: {
    getColor(die) {
      switch (die.hbinNo) {

        case "0": return 'rgb(0 0 0)';
        case "1": return 'rgb(0 220 0)';
        case "2": return 'rgb(255 0 0)';
        case "3": return 'rgb(255 255 0)';
        case "4": return 'rgb(0 0 255)';
        case "5": return 'rgb(255 0 255)';
        case "6": return 'rgb(255 128 0)';
        case "7": return 'rgb(13 198 184)';
        case "8": return 'rgb(0 136 255)';
        case "9": return 'rgb(144 0 255)';
        case "10": return 'rgb(255 80 128)';
        case "11": return 'rgb(128 0 0)';
        case "12": return 'rgb(128 224 0)';
        case "13": return 'rgb(128 128 255)';
        case "14": return 'rgb(128 128 0)';
        case "15": return 'rgb(234 188 142)';
        case "16": return 'rgb(115 202 154)';
        case "17": return 'rgb(45 152 210)';
        case "18": return 'rgb(128 128 128)';
        case "19": return 'rgb(163 201 194)';
        case "20": return 'rgb(183 247 245)';
        case "21": return 'rgb(210 192 32)';
        case "22": return 'rgb(233 227 10)';
        case "23": return 'rgb(236 236 236)';
        case "24": return 'rgb(230 134 247)';
        case "25": return 'rgb(56 40 200)';
        case "26": return 'rgb(158 237 174)';
        case "27": return 'rgb(46 114 205)';
        case "28": return 'rgb(96 96 96)';
        case "29": return 'rgb(220 149 16)';
        case "30": return 'rgb(219 187 218)';
        case "31": return 'rgb(49 64 244)';
        case "32": return 'rgb(128 13 111)';
        case "33": return 'rgb(112 128 105)';
        case "34": return 'rgb(0 255 255)';
        case "35": return 'rgb(130 172 0)';
        case "36": return 'rgb(255 2 140)';
        case "37": return 'rgb(224 193 255)';
        case "38": return 'rgb(200 255 10)';
        case "39": return 'rgb(25 25 112)';
        case "40": return 'rgb(55 255 155)';
        case "41": return 'rgb(255 188 185)';
        case "42": return 'rgb(254 198 3)';
        case "43": return 'rgb(203 3 33)';
        case "44": return 'rgb(189 138 232)';
        case "45": return 'rgb(0 128 255)';
        case "46": return 'rgb(2 147 139)';
        case "47": return 'rgb(118 214 177)';
        case "48": return 'rgb(255 151 151)';
        case "49": return 'rgb(255 255 196)';
        case "50": return 'rgb(0 138 0)';
        case "51": return 'rgb(0 170 0)';
        case "52": return 'rgb(0 101 202)';
        case "53": return 'rgb(198 0 99)';
        case "54": return 'rgb(255 174 255)';
        case "55": return 'rgb(170 0 0)';
        case "56": return 'rgb(199 117 238)';
        case "57": return 'rgb(194 255 134)';
        case "58": return 'rgb(255 191 223)';
        case "59": return 'rgb(149 149 255)';
        case "60": return 'rgb(255 151 255)';
        case "61": return 'rgb(159 207 255)';
        case "62": return 'rgb(200 236 55)';
        case "63": return 'rgb(172 0 172)';
        case "64": return 'rgb(207 207 207)';
        default:
          return 'rgb(176 176 176)';
      }
    },
    getBinColor(die) {
      switch (die) {
        case "0": return 0x000000;
        case "1": return 0x00FF00;
        case "2": return 0xFF0000;
        case "3": return 0xFFFF00;
        case "4": return 0x0000FF;
        case "5": return 0xFF00FF;
        case "6": return 0xFF8000;
        case "7": return 0x0DC6B8;
        case "8": return 0x0088FF;
        case "9": return 0x9000FF;
        case "10": return 0xFF5080;
        case "11": return 0x800000;
        case "12": return 0x80E000;
        case "13": return 0x8080FF;
        case "14": return 0x808000;
        case "15": return 0xEABC8E;
        case "16": return 0x73CA9A;
        case "17": return 0x2D98D2;
        case "18": return 0x808080;
        case "19": return 0xA3C9C2;
        case "20": return 0xB7F7F5;
        case "21": return 0xD2C020;
        case "22": return 0xE9E30A;
        case "23": return 0xECECEC;
        case "24": return 0xE686F7;
        case "25": return 0x3828C8;
        case "26": return 0x9EEDAE;
        case "27": return 0x2E72CD;
        case "28": return 0x606060;
        case "29": return 0xDC9510;
        case "30": return 0xDBBBDA;
        case "31": return 0x3140F4;
        case "32": return 0x800D6F;
        case "33": return 0x708069;
        case "34": return 0x00FFFF;
        case "35": return 0x82AC00;
        case "36": return 0xFF028C;
        case "37": return 0xE0C1FF;
        case "38": return 0xC8FF0A;
        case "39": return 0x191970;
        case "40": return 0x37FF9B;
        case "41": return 0xFFBCB9;
        case "42": return 0xFEC603;
        case "43": return 0xCB0321;
        case "44": return 0xBD8AE8;
        case "45": return 0x0080FF;
        case "46": return 0x02938B;
        case "47": return 0x76D6B1;
        case "48": return 0xFF9797;
        case "49": return 0xFFFFC4;
        case "50": return 0x008A00;
        case "51": return 0x00AA00;
        case "52": return 0x0065CA;
        case "53": return 0xC60063;
        case "54": return 0xFFAEFF;
        case "55": return 0xAA0000;
        case "56": return 0xC775EE;
        case "57": return 0xC2FF86;
        case "58": return 0xFFBFDF;
        case "59": return 0x9595FF;
        case "60": return 0xFF97FF;
        case "61": return 0x9FCFFF;
        case "62": return 0xC8EC37;
        case "63": return 0xAC00AC;
        case "64": return 0xCFCFCF;

        default:
          return 'rgb(176 176 176)';
      }
    },
    reloadPage() {
      this.getData();
    },
    handleSearch() {
      this.tablePage.Page = 1;
      this.tablePage.Size = 10;
      this.getData();
    },
    handleReset() {
      this.SearchFormData =
      {
        WAFER_ID: "",
        VER: "",
      }

      this.reloadPage();
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.Page = currentPage;;
      this.tablePage.Size = pageSize;
      this.getData();
    },
    async handleWaferChange(id) {
      //this.$refs.wafermap2.clear()
      let loadingInstance = this.$loading({
          lock: true,
          target: this.$refs.wafer_maps,
          text: 'Wafer图加载中',
          background: 'rgba(0, 0, 0, 0.7)'
      });
      this.curDie = {}
      
      const res = await this.$api.WaferMap.SPC_WaferMap({ 'parentId': id });
      const datas = res.data
      const offSetX = res.data.Xmin
      const offSetY = res.data.Ymin
      const rows = res.data.Xmax - res.data.Xmin + 1
      const cols = res.data.Ymax - res.data.Ymin + 1
      const X_INDEX = res.data.X_INDEX
      const Y_INDEX = res.data.Y_INDEX
      
      this.orgDatas = {
        offSetX,
        offSetY,
        datas,
        rows,
        cols,
        X_INDEX,
        Y_INDEX
      }
      this.BinList = [];
      if (res.data.Bin_List.length !== 0)
      {
        let i =0;
        let Sum = 0;
        for (i;i<res.data.Bin_List.length;i++)
        {
          Sum = Sum + Number(res.data.Bin_List[i].QTY)
        }
        i =0;
        for (i; i < res.data.Bin_List.length; i++) {
          //debugger
          let Color = this.getBinColor(res.data.Bin_List[i].HBIN_NO);
          this.BinList = [
            ...this.BinList,
            {
              Color: Color,
              title: "Bin" + res.data.Bin_List[i].HBIN_NO,
              Count: res.data.Bin_List[i].QTY,
              CountT: ((res.data.Bin_List[i].QTY / Sum) * 100).toFixed(4) + "%"
            }

          ]

        }
      }
      //debugger
      loadingInstance.close();
    },
    dieClick(die) {
      this.curDie = die
      if (die) {
        this.apiOptions = {
          'parentId': die.parentId,
          'tdSeq': die.tdSeq,
          'siteNum': die.siteNum
        }
        this.refresh = !this.refresh
      }
    },
    getColorStr(num) {
      num = (num * 1).toString(16);
      while (num.length < 6) {
        num = '0' + num;
      }
      return num;
    },
    async getData() {
      const Page = this.tablePage.Page;
      const Size = this.tablePage.Size;
      //
      if (this.SearchFormData.VERSION === "") {
        this.SearchFormData.VERSION = 0;
      }
      const res = await this.$api.WaferMap.Query_WLTM({
        Page,
        Size,
        Model: this.SearchFormData,
      });
      //debugger
      try {
        if (res.status === 200) {
          this.tableData = res.data[0];
          this.tablePage.totalResult = res.data[1][0].Count;
        } else {
          this.$show.openFailed(this.$t("NETWORK_FAIL"));
        }
      } catch (error) {
        this.$show.openFailed(this.$t("NETWORK_FAIL"));
      } finally {
        this.loading = false;
      }
    },
    haandlePreViewShow(row) {
      //debugger
      this.handleWaferChange(row.ID);
    }
  }

}
</script>

<style>

</style>
