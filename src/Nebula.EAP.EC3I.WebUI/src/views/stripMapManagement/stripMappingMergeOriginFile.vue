<template>
  <el-container>
    <!-- strip来料更新 -->
    <el-header height="50px" style="padding: 0px 10px">
      <vxe-form :data="formData">
        <el-col :span="12">
          <vxe-form-item :title="$t('frm_item_strip_edit_lotId')" field="LOT_ID" :span="4">
            <template v-slot>
              <vxe-input v-model="formData.LOT_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('frm_item_strip_edit_stripId')" field="STRIP_ID" span="4">
            <template v-slot>
              <vxe-select v-model="formData.STRIP_ID" disabled size="middle">
                <vxe-option v-for="(item, index) in stripIdList" :key="index" :value="item.value"
                  :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item span="4">
            <template v-slot>
              <vxe-button icon="fa fa-search" :content="$t('frm_item_query')" @click="queryStripMap"></vxe-button>
            </template>
          </vxe-form-item>
        </el-col>
        <el-col :span="12">
          <vxe-form-item span="4" field="fileName">
            <vxe-input v-model="formData.fileName" :placeholder="$t('tb_select_file')" disabled>
            </vxe-input>
          </vxe-form-item>
          <vxe-form-item>
            <el-upload action="" list-type="text" accept="text/plain" :show-file-list="false"
              :before-upload="handleAddFormImportant" :file-list="addFileList">
              <vxe-button icon="fa fa-upload">{{ $t("btn_upload") }}txt</vxe-button>
            </el-upload>
          </vxe-form-item>
          <vxe-form-item style="float: right">
            <div>
              <span class="legend dummy-legend">DUMMY</span>
              <span class="legend reject-legend">REJECT</span>
              <span class="legend x-out-legend">X-OUT</span>
            </div>
          </vxe-form-item>
        </el-col>
      </vxe-form>
    </el-header>
    <el-main class="main">
      <el-row :style="{ height: stripHight }">
        <el-col :span="12">
          <span>{{ $t("tb_online_strip") }}</span>
          <v-stripmap ref="currentStrip" :id="currentStripId" :stripmapdata="currentStripdata" :interactive="interactive"
            :ww="ww" :hh="hh" :gap="gap" :isTrace="isTrace" :isCross="true" :isMultiSelected="false">
          </v-stripmap>
        </el-col>
        <el-col :span="12">
          <span>{{ $t("tb_incoming_strip") }}</span>
          <v-stripmap ref="orginalStrip" :id="orginalStripId" :stripmapdata="orginalStripdata" :interactive="interactive"
            :ww="ww" :hh="hh" :gap="gap" :isTrace="isTrace" :isShowLoacation="false" :isOffSetOne="false" :isCross="true"
            :isMultiSelected="false"></v-stripmap>
        </el-col>
      </el-row>
      <el-row class="toolbar">
        <vxe-button :content="$t('tb_next')" @click="nextStripMap"></vxe-button>
        <!-- <i class="fa fa-arrow-down fa-2x" style="margin: 0px 50px 0px 50px"></i> -->
        <vxe-button :content="$t('tb_merge')" @click="SaveStripMap"></vxe-button>
        <!-- <vxe-button
                                        :content="$t('tb_batch_merge')"
                                        @click="batchMergingStripMap"
                                      ></vxe-button> -->
      </el-row>
      <el-row :style="{ height: stripHight }">
        <span>{{ $t("tb_after_merger") }}Strip</span>
        <div>
          <v-stripmap ref="mergStrip" :id="mergedStripId" :stripmapdata="mergedStripdata" :interactive="interactive"
            :ww="ww" :hh="hh" :gap="gap" :isTrace="isTrace" :isCross="true" :isMultiSelected="false"></v-stripmap>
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
        LOT_ID: this.GLOBAL.stripMappingMergeOriginFile_lotId,
        STRIP_ID: "",
        fileName: "",
      },
      stripidIndex: 0,
      stripIdList: [],
      interactive: true,
      isTrace: true,
      ww: 20, //格子宽度
      hh: 20, //格子高度
      gap: 2, //格子间距
      //里面的上传文件列表
      addFileList: [],
      currentStripId: "currentStripId",
      currentStripdata: {      //在线基板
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
        colormapping: {},
      },
      orginalStripId: "orginalStripId",
      orginalStripdata: {  //来料基板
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
        colormapping: { 0: "FFFF00", 1: "0000FF" }, //这个是颜色定义，根据需求更改
      },
      mergedStripId: "mergedStripId",
      mergedStripdata: {    // 合并后的基板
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
        colormapping: {},
      },
      mergedStripByStripIdData: {
        STRIP_ID: "",
        CELL_GRADES: "",
        GOODCODE: "",
        DUMMYCODE: "",
        FILE_NAME: "",
      },
      stripHight: (window.innerHeight - 224) / 2 + "px",
    };
  },
  components: {
    "v-stripmap": drawMap,
  },
  created() { },
  methods: {
    //查询
    queryStripMap() {
      if (!this.formData.LOT_ID) { //判断批次编号是否为空
        this.$show.openWarning(this.$t("alert_strip_editByLot_01"));
        this.clearCurrentStripdata();
        return;
      }
      //获取stripId下拉框数据
      let parm = {
        LOT_ID: this.formData.LOT_ID,
        STRIP_ID: "",
      };
      this.$api.StripMap.QueryStripEdit(parm).then((result) => {
        const { data } = result;
        if (data.colStripIds === null) {//数据为空
          this.stripIdList = [];
          this.formData.STRIP_ID = null;
          this.clearCurrentStripdata();
          this.$show.not_find_data();
        } else {
          this.$show.openSuccess(this.$t("alert_querySuccess"));
          this.stripIdList = data.colStripIds;
          this.formData.STRIP_ID = this.stripIdList[0].STRIP_ID;
          this.stripidIndex = 0;
          this.queryStripMapByStripId();
        }
      });
    },
    //查询基板信息
    queryStripMapByStripId() {
      let parm = {
        STRIP_ID: this.stripIdList[this.stripidIndex].STRIP_ID,
      };
      this.loading = true;
      this.$api.StripMap.QueryStripMapByStripId(parm).then((result) => {
        const { data } = result;
        if (!data.stripMapInfo) {
          this.clearCurrentStripdata();
          this.$show.openFailed(data.Msg);
          return;
        } else {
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
          this.mergingStripMap();
        }
      });
    },
    //上传功能
    handleAddFormImportant(file) {
      //此处文件解析，需要根据客户所给的来料文件格式定制
      this.addFileList = [];
      this.orginalStripdata.cellGrades = "";
      this.orginalStripdata.row = 0;
      this.orginalStripdata.column = 0;
      //text/plain
      if (file.type !== "text/plain") {
        this.$show.openWarning(this.$t("tb_file_txt"));
        return;
      }
      var reader = new FileReader();
      reader.readAsText(file);
      const _this = this;
      reader.onload = function () {
        //此处应有数据验证
        let result = reader.result;
        if (!result.includes("Total Row NO")) {
          _this.$show.openWarning(_this.$t("tb_file_txt_rows"));
          return;
        }
        if (!result.includes("Total Col NO")) {
          _this.$show.openWarning(_this.$t("tb_file_txt_cols"));
          return;
        }
        let data = result.split("\r\n");
        let list = [];
        _this.orginalStripdata.row = Number(data[0].split(":")[1]);
        _this.orginalStripdata.column = Number(data[1].split(":")[1]);
        if(_this.currentStripdata.row !== _this.orginalStripdata.row || _this.currentStripdata.column !== _this.orginalStripdata.column){
          _this.$show.openWarning(_this.$t('strip_materials_update'))
          return
        }
        _this.orginalStripdata.block = _this.currentStripdata.block;
        for (let i = 3; i < data.length; i++) {
          list.push(data[i]);
        }
        list = list.join("");
        list = Array.from(list);
        let cellGrades = list.join(",");
        if (_this.orginalStripdata.row * _this.orginalStripdata.column != list.length) {
          _this.$show.openWarning(_this.$t("tb_file_map_different"));
          return;
        }
        _this.orginalStripdata.cellGrades = cellGrades;
        _this.mergingStripMap();
      };
      this.addFileList = [{ fileName: file.name }];
      this.formData.fileName = file.name;
      return false;
    },
    //下一个
    nextStripMap() {
      if (this.stripIdList.length === 0) {
        this.$show.openWarning(this.$t("tb_no_data_please"));
        return;
      }

      this.stripidIndex++;

      if (this.stripidIndex >= this.stripIdList.length) {
        this.stripidIndex = 0;
      }
      this.formData.STRIP_ID = this.stripIdList[this.stripidIndex].STRIP_ID;
      this.addFileList = [];
      this.formData.fileName = "";
      this.clearOrginalStripdata();
      this.clearMergedStripdata();
      this.queryStripMapByStripId();
    },
    //合并功能 仅前端展示合并后的基板图
    mergingStripMap() {
      if (!this.currentStripdata.cellGrades || !this.orginalStripdata.cellGrades) {
        return;
      }
      if (this.currentStripdata.row !== this.orginalStripdata.row && this.currentStripdata.column !== this.orginalStripdata.column) {
        this.$show.openWarning(this.$t("tb_different_row_col"));
        this.clearMergedStripdata();
        return;
      }
      let modifyCode = "";
      console.log(this.formData.LOT_ID);
      modifyCode = "9"; //X-OUT
      let lstStripCodes = this.currentStripdata.cellGrades.split(","); //在线数据
      let lstFileCodes = this.orginalStripdata.cellGrades.split(","); //文件数据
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
    //合并功能 数据更新到数据库
    SaveStripMap() {
      if (this.mergedStripdata.cellGrades === "") return;
      this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
        if (type === "confirm") {
          if (this.mergedStripdata.cellGrades === this.currentStripdata.cellGrades) {
            this.$show.openWarning(this.$t("tb_map_info_different"))
            return;
          } else {
            let parm = {
              LOT_ID: this.formData.LOT_ID,
              STRIP_ID: this.mergedStripdata.stripid,
              CELL_GRADES: this.mergedStripdata.cellGrades,
              GOODCODE: this.mergedStripdata.goodCode,
              DUMMYCODE: this.mergedStripdata.dummyCode,
              FILE_NAME: this.addFileList[0].fileName.split(".")[0],
            };
            this.$api.StripMap.UpdateStripByStripId(parm).then((result) => {
              const { data } = result;
              if (data.IsOk === true) {
                this.$show.openSuccess(this.$t("merge_success"));
              }
            });
            this.queryStripMapByStripId();
          }
        }
      });
    },
    //批量合并
    batchMergingStripMap() {
      //功能需要定制，根据客户所给基板来料文件再设计
    },
    //重置在线基板数据
    clearCurrentStripdata() {
      this.currentStripdata = {      //在线基板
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
      };
      this.clearOrginalStripdata();
      this.clearMergedStripdata();
    },
    //重置来料基板数据
    clearOrginalStripdata() {
      this.orginalStripdata = {  //来料基板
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
        colormapping: { 0: "FFFF00", 1: "0000FF" }, //这个是颜色定义，根据需求更改
      }
    },
    //重置合并后的基板数据
    clearMergedStripdata() {
      this.mergedStripdata = {    // 合并后的基板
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
        colormapping: {},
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

.dummy-legend {
  background-color: yellow;
  border: 1px solid black;
}

.x-out-legend {
  background-color: dodgerblue;
  border: 1px solid black;
  margin-right: 30px;
  margin-left: 10px;
}

.reject-legend {
  background-color: red;
  border: 1px solid black;
  margin-left: 10px;
}
</style>