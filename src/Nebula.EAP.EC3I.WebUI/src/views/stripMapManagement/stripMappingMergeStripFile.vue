<template>
  <el-container>
    <!-- strip来料绑定 -->
    <el-header height="50px" style="padding: 0px 10px">
      <el-col :span="12">
        <vxe-form>
          <vxe-form-item :title="$t('frm_item_strip_edit_stripId')" field="STRIP_ID">
            <template v-slot>
              <vxe-input v-model="stripId" size="middle" :placeholder="$t('tg_placeholder_input')" style="width: 180px">
              </vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item>
            <template v-slot>
              <vxe-button icon="fa fa-search" :content="$t('frm_item_query')"
                @click="queryStripMapByStripId"></vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </el-col>
      <el-col :span="12">
        <vxe-form :data="formData">
          <vxe-form-item field="STRIP_ID" :title="$t('tb_strip_dieTrace_substrateId')">
            <vxe-input v-model="formData.STRIP_ID" :placeholder="$t('tg_placeholder_input')" style="width: 180px">
            </vxe-input>
          </vxe-form-item>
          <vxe-form-item>
            <template v-slot>
              <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStrip"></vxe-button>
            </template>
          </vxe-form-item>
          <vxe-form-item style="float: right">
            <div>
              <span class="legend dummy-legend">DUMMY</span>
              <span class="legend x-out-legend">X-OUT</span>
            </div>
          </vxe-form-item>
        </vxe-form>
      </el-col>
    </el-header>
    <el-main class="main">
      <el-row :style="{ height: stripHight }">
        <el-col :span="12">
          <span>{{ $t("tb_online_strip") }}</span>
          <v-stripmap ref="currentStrip" :id="currentStripId" :stripmapdata="currentStripdata" :interactive="interactive"
            :ww="ww" :hh="hh" :gap="gap" :isCross="true" :isTrace="isTrace" :isMultiSelected="false">
          </v-stripmap>
        </el-col>
        <el-col :span="12">
          <span>{{ $t("tb_incoming_strip") }}</span>
          <v-stripmap ref="orginalStrip" :id="orginalStripId" :stripmapdata="orginalStripdata" :interactive="interactive"
            :ww="ww" :hh="hh" :gap="gap" :isTrace="isTrace" :isMultiSelected="false" :isShowLoacation="false"
            :isOffSetOne="false" :isCross="true"></v-stripmap>
        </el-col>
      </el-row>
      <el-row class="toolbar">
        <i class="fa fa-arrow-down fa-2x" style="margin: 0px 50px 0px 50px"></i>
      </el-row>
      <el-row :style="{ height: stripHight }">
        <span>{{ $t("tb_after_merger") }}Strip</span>
        <div>
          <v-stripmap ref="mergedStrip" :id="mergedStripId" :stripmapdata="mergedStripdata" :interactive="interactive"
            :ww="ww" :hh="hh" :gap="gap" :isTrace="isTrace" :isMultiSelected="false" :isCross="true"></v-stripmap>
        </div>
      </el-row>
    </el-main>
</el-container>
</template>

<script>




import drawMap from "@/component/xstrip/strip.vue";
export default {
  data() {
    return {
      formData: {
        STRIP_ID: "",
      },
      stripId: this.GLOBAL.stripMappingMergeStripFile_stripId,
      interactive: true,
      isTrace: true,
      ww: 16, //格子宽度
      hh: 16,
      gap: 2, //格子间距
      currentStripId: "currentStripId",
      currentStripdata: {
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "0",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", 1: "0000FF" },
      },
      orginalStripId: "orginalStripId",
      orginalStripdata: { //来料基板数据
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 1,
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", 1: "0000FF" }, //这个是颜色定义，根据需求更改
      },
      mergedStripId: "mergedStripId",
      mergedStripdata: { //合并后的基板数据
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", 1: "0000FF" },
      },
      stripHight: (window.innerHeight - 224) / 2 + "px",
    };
  },
  components: {
    "v-stripmap": drawMap,
  },
  created() { },
  methods: {
    //来料基板查询
    queryStrip() {
      if (!this.formData.STRIP_ID) {
        this.$show.openWarning(this.$t("title_strip_edit_07"));
        this.clearOrginalStripdata();
        this.clearMergedStripdata();
        return;
      }
      this.loading = true;
      this.$api.StripMap.GetStripMapByStripIdFormStripMap(this.formData.STRIP_ID).then((result) => {
        const { data } = result;
        if (data.IsOk) {
          if (data.list[0].EQP_ID) {
            this.$show.openWarning(this.$t("tb_strip_not_incomingStrip"));
            this.clearOrginalStripdata();
            return;
          }
          this.orginalStripdata = {
            stripid: data.list[0].STRIP_ID,
            cellGrades: data.list[0].CELL_GRADES,
            row: data.list[0].ROWS,
            column: data.list[0].COLUMNS,
            block: data.list[0].BLOCK,
            colormapping: { 0: "FFFF00", 1: "0000FF" },
            goodCode: "",
            dummyCode: "0",
          };
          this.mergingStripMap();
        } else {
          this.clearOrginalStripdata();
          this.clearMergedStripdata();
          this.$show.openWarning(this.$t("Not_Find_Data"))
        }
      });
    },
    //基板查询
    queryStripMapByStripId() {
      //判断的基板编号是否为空
      if (!this.stripId) {
        this.clearCurrentStripdata();
        this.clearOrginalStripdata();
        this.clearMergedStripdata();
        this.$show.openWarning(this.$t("alert_strip_map_dieIdSearch_001"));
        return;
      }
      //判断输入的基板编号格式是否正确
      if (!this.stripId.indexOf(".") > 0 || this.stripId.split("-")[0].split(".")[0].length != 11 || this.stripId.split("-")[0].split(".")[1].length != 3) {
        this.$show.openWarning(this.$t("alert_strip_map_trace_003")); //"输入的基板编号不正确！"
        this.clearCurrentStripdata();
        this.clearOrginalStripdata();
        this.clearMergedStripdata();
        return;
      }
      let parm = {
        STRIP_ID: this.stripId,
      };
      this.loading = true;
      this.$api.StripMap.QueryStripMapByStripId(parm).then((result) => {
        const { data } = result;
        if (!data.stripMapInfo) {
          this.clearCurrentStripdata();
          this.clearOrginalStripdata();
          this.clearMergedStripdata();
          this.$show.openWarning(this.$t("Not_Find_Data"));
        } else {
          console.log(data);
          this.currentStripdata = {
            stripid: data.stripMapInfo.STRIP_ID,
            cellGrades: data.stripMapInfo.CELL_GRADES,
            row: data.stripMapInfo.ROWS,
            column: data.stripMapInfo.COLUMNS,
            block: data.stripMapInfo.BLOCK,
            colormapping: data.colormapping,
            goodCode: data.gooddefectcode,
            dummyCode: data.dummydefectcode,
          };
          if (data.stripMapInfo.FILE_NAME != "") {
            this.formData.STRIP_ID = data.stripMapInfo.FILE_NAME;
            this.queryStrip();
          } else {
            this.formData.STRIP_ID = null;
          }
          this.mergingStripMap();
        }
      });
    },
    //合并功能
    mergingStripMap() {
      if (this.currentStripdata.cellGrades === "" || this.orginalStripdata.cellGrades === "") {
        return;
      }
      if (this.currentStripdata.row !== this.orginalStripdata.row && this.currentStripdata.column !== this.orginalStripdata.column) {
        this.$show.openWarning(this.$t("tb_different_row_col"));
        this.clearMergedStripdata();
        return;
      }
      let modifyCode = "9"; //X_out
      let lstStripCodes = this.currentStripdata.cellGrades.split(","); //在线数据
      let lstFileCodes = this.orginalStripdata.cellGrades.split(","); //来料数据
      let lstFinalCodes = []; //合并后数据
      for (let y = 0; y < this.currentStripdata.column; y++) {
        for (let x = 0; x < this.currentStripdata.row; x++) {
          if (
            lstFileCodes[x + y * this.currentStripdata.row] == "1" &&
            (lstStripCodes[x + y * this.currentStripdata.row] ==
              this.currentStripdata.goodCode ||
              lstStripCodes[x + y * this.currentStripdata.row] ==
              this.currentStripdata.dummyCode)
          ) {
            lstFinalCodes.push(modifyCode);
          } else {
            lstFinalCodes.push(
              lstStripCodes[x + y * this.currentStripdata.row]
            );
          }
        }
      }
      this.mergedStripdata = {
        stripid: this.currentStripdata.stripid,
        cellGrades: lstFinalCodes.join(","),
        row: this.currentStripdata.row,
        column: this.currentStripdata.column,
        block: this.currentStripdata.block,
        colormapping: this.currentStripdata.colormapping,
        goodCode: this.currentStripdata.goodCode,
        dummyCode: this.currentStripdata.dummyCode,
      };
    },
    //清空currentStripdata数据
    clearCurrentStripdata() {
      //清空基板编号的数据 同时也需要清空来料基板编号的数据
      this.formData.STRIP_ID = "";
      this.currentStripdata = {
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "0",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", 1: "0000FF" },
      }
    },
    //清空来料基板数据
    clearOrginalStripdata() {
      this.orginalStripdata = { //来料基板数据
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 1,
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", 1: "0000FF" }, //这个是颜色定义，根据需求更改
      }
    },
    //清空合并后基板数据
    clearMergedStripdata() {
      this.mergedStripdata = { //合并后的基板数据
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        goodCode: "",
        dummyCode: "",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", 1: "0000FF" },
      }
    }
  },
};
</script>

<style scoped>
.main {
  background-color: #ffff;
  margin: 1px 10px 0px 10px;
  padding: 0px 10px;
}

.toolbar {
  height: 40px;
  display: flex;
  justify-content: center;
  align-items: center;
}

.good-legend {
  background-color: limegreen;
  border: 1px solid black;
}

.dummy-legend {
  background-color: yellow;
  border: 1px solid black;
}

.no-die-legend {
  background-color: transparent;
  border: 1px solid black;
}

.reject-legend {
  background-color: red;
  border: 1px solid black;
}

.x-out-legend {
  background-color: dodgerblue;
  border: 1px solid black;
}
</style>