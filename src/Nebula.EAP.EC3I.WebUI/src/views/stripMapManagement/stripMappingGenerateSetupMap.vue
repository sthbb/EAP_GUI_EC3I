<template>
  <!-- strip调机板修改 -->
  <el-container>
    <el-header height="100px" style="padding: 0px 10px">
      <vxe-form :data="searchForm">
        <vxe-form-item :title="$t('tb_eqp_id')" field="EQP_ID">
          <template v-slot>
            <vxe-input v-model="searchForm.EQP_ID" size="middle" :placeholder="$t('tg_placeholder_input')"
              style="width: 180px">
            </vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('frm_item_strip_edit_stripId')" field="STRIP_ID">
          <template v-slot>
            <vxe-input v-model="searchForm.STRIP_ID" size="middle" disabled :placeholder="$t('tg_placeholder_input')"
              style="width: 180px">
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
      <vxe-form :data="generateData">
        <vxe-form-item :title="$t('frm_strip_genarate_row')" field="ROWS">
          <template v-slot>
            <vxe-input v-model="generateData.ROWS" type="number" min="0" size="middle"
              :placeholder="$t('tg_placeholder_input')" style="width: 180px">
            </vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('frm_strip_genarate_col')" field="COLUMNS">
          <template v-slot>
            <vxe-input v-model="generateData.COLUMNS" type="number" min="0" size="middle"
              :placeholder="$t('tg_placeholder_input')" style="width: 180px">
            </vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item :title="$t('frm_strip_genarate_block')" field="BLOCK">
          <template v-slot>
            <vxe-input v-model="generateData.BLOCK" type="number" min="0" size="middle"
              :placeholder="$t('tg_placeholder_input')" style="width: 180px">
            </vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template v-slot>
            <vxe-button :content="$t('frm_item_strip_generate_gnrt')" @click="createStripMapGenerate"></vxe-button>
          </template>
        </vxe-form-item>
      </vxe-form>
    </el-header>
    <el-main style="padding: 0px 10px;overflow: hidden;display: flex;flex-direction: column;">
      <vxe-form :data="editData">
        <vxe-form-item :title="$t('frm_item_strip_edit_defectCode')">
          <vxe-select v-model="modifyCode" style="width: 85px">
            <vxe-option v-for="item in modifyCodeDescs" :key="item.value" :value="item.value"
              :label="item.label"></vxe-option>
          </vxe-select>
        </vxe-form-item>
        <vxe-form-item>
          <template v-slot>
            <vxe-button type="button" status="primary" icon="fa fa-edit" :content="$t('frm_item_strip_edit_mdf')"
              @click="ConfigUpdate"></vxe-button>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item-small">
          <template v-slot>
            <vxe-button type="button" status="danger" icon="fa fa-edit" :content="$t('frm_item_strip_edit_mdfAll')"
              @click="ConfigUpdateAll"></vxe-button>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item-small">
          <template v-slot>
            <vxe-button type="button" status="info" icon="fa fa-repeat" :content="$t('frm_item_strip_edit_restore')"
              @click="ConfigRestore"></vxe-button>
          </template>
        </vxe-form-item>
        <vxe-form-item class="vxe-frm-item-small">
          <template v-slot>
            <vxe-button type="button" status="success" icon="fa fa-save" :content="$t('frm_item_strip_edit_save')"
              @click="ConfigSave"></vxe-button>
          </template>
        </vxe-form-item>
        <vxe-form-item style="float: right">
          <span class="legend dummy-legend">DUMMY</span>
          <span class="legend x-out-legend">X-OUT</span>
          <span class="legend reject-legend">REJECT</span>
        </vxe-form-item>
      </vxe-form>
      <div style="flex:1;overflow: hidden;padding-top: 15px;">
        <v-stripmap id="stripmap" ref="stripMapView" :isTrace="true" :isTraceFrame="true" :stripmapdata="stripData"
        :interactive="true" :buttonMode="true" :isFrameSelection="true" :ww="ww" :hh="hh" :gap="gap"
        :isShowLoacation="true" :isOffSetOne="true" :isNew="isNew" @handleSaveStrip="handleSaveStrip"
        @HandleMouseOver="HandleMouseOver">
      </v-stripmap>
      </div>
    </el-main>
  </el-container>
</template>

<script>
import drawMap from "@/component/xstrip/strip.vue";
export default {
  data() {
    return {
      isNew: false,
      searchForm: {
        EQP_ID: undefined,
        STRIP_ID: "SETUP",
      },
      generateData: {
        COLUMNS: undefined,
        ROWS: undefined,
        BLOCK: undefined,
      },
      modifyCodeDescs: [
        { id: "DUMMY", value: "0", label: "DUMMY" },
        { id: "REJECT", value: "R", label: "REJECT" },
      ],
      modifyCode: "",
      editData: {
        defectCode: "",
      },
      ww: 24,
      hh: 24,
      gap: 2,
      interactive: true,
      buttonMode: true,
      stripData: {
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
        colormapping: { 0: "FFFF00", R: "FF0000" },
      },
    };
  },
  components: {
    "v-stripmap": drawMap,
  },
  methods: {
    //查询
    queryStripMapByStripId() {
      if (!this.searchForm.EQP_ID) {
        this.$show.openWarning(this.$t("tb_menu_pe_eqpid"));
        return;
      }
      let stripId = this.searchForm.STRIP_ID + "-" + this.searchForm.EQP_ID;
      this.loading = true;
      this.$api.StripMap.GetStripMapByStripIdFormStripMap(stripId).then(
        (result) => {
          const { data } = result;
          if (!data.IsOk) {
            this.$show.openWarning(this.$t("Not_Find_Data"))
            this.clearStripData();
          } else {
            //查询成功
            this.$show.openSuccess(this.$t('alert_querySuccess'))
            this.stripData = {
              stripid: data.list[0].STRIP_ID,
              cellGrades: data.list[0].CELL_GRADES,
              row: data.list[0].ROWS,
              column: data.list[0].COLUMNS,
              block: data.list[0].BLOCK,
              colormapping: { 0: "FFFF00", R: "FF0000" }, //写死的颜色，按需求更改
              goodCode: "",
              dummyCode: "0",
            };
            this.generateData = {
              COLUMNS: data.list[0].COLUMNS,
              ROWS: data.list[0].ROWS,
              BLOCK: data.list[0].BLOCK,
            };
          }
        }
      );
    },
    //生成功能
    createStripMapGenerate() {
      if (!this.searchForm.EQP_ID) {
        this.$show.openWarning(this.$t("tb_menu_pe_eqpid"));
        return;
      }
      if (!this.generateData.ROWS) {
        this.$show.openWarning(this.$t("tb_rows_not_empty"));
        return;
      }
      if (!this.generateData.COLUMNS) {
        this.$show.openWarning(this.$t("tb_colunms_notempty"));
        return;
      }
      if (!this.generateData.BLOCK) {
        this.$show.openWarning(this.$t("tb_strip_block_notempty"));
        return;
      }
      this.isNew = true;
      let row = Number(this.generateData.ROWS);
      let column = Number(this.generateData.COLUMNS);
      let block = Number(this.generateData.BLOCK);

      this.sourceText = "";
      if (row > 0 && column > 0 && block > 0) {
        for (let y = 0; y < row; y++) {
          for (let x = 0; x < column * block; x++) {
            this.sourceText += this.stripData.dummyCode + ",";
          }
        }
      }
      this.sourceText = this.sourceText.substr(0, this.sourceText.length - 1);
      this.stripData = {
        stripid: this.searchForm.STRIP_ID + "-" + this.searchForm.EQP_ID,
        cellGrades: this.sourceText,
        row: row,
        column: column,
        block: block,
        goodCode: "",
        dummyCode: "0",
        rejectCode: "R",
        nodieCode: "N",
        xoutCode: "9",
        colormapping: { 0: "FFFF00", R: "FF0000" },
      };
    },
    //修改
    ConfigUpdate() {
      //如果DefectCode为空 则不能修改
      if (!this.modifyCode) {
        this.$show.openWarning(this.$t("alert_strip_view_multi_03"));
        return;
      }
      this.$refs.stripMapView.ConfigUpdate(this.modifyCode);
    },
    //修改全部
    ConfigUpdateAll() {
      //如果DefectCode为空 则不能修改
      if (!this.modifyCode) {
        this.$show.openWarning(this.$t("alert_strip_view_multi_03"));
        return;
      }
      this.$refs.stripMapView.ConfigUpdateAll(this.modifyCode);
    },
    //还原
    ConfigRestore() {
      this.$refs.stripMapView.ConfigRestore();
    },
    //保存
    ConfigSave() {
      this.$refs.stripMapView.ConfigSave();
    },
    //保存
    handleSaveStrip(val) {
      this.$XModal.confirm(this.$t("alert_strip_edit_001")).then((type) => {
        //'确认修改？'
        if (type === "confirm") {
          let parm = {
            STRIP_ID: this.searchForm.STRIP_ID + "-" + this.searchForm.EQP_ID,
            CELL_GRADES: val,
            CELL_STATES: val,
            EVENT_USER: this.$storage.user.get().user_id,
            EQP_ID: this.searchForm.EQP_ID,
            ROWS: this.generateData.ROWS,
            COLUMNS: this.generateData.COLUMNS,
            BLOCK: this.generateData.BLOCK,
          };
          this.$api.StripMap.CreateStripForTest(parm).then((result) => {
            if (result) {
              if (result.data.IsOk) {
                this.$show.execSuccess();
                this.isNew = false;
              } else {
                this.$show.openFailed(result.data.Msg);
              }
            }
          });
        }
      });
    },
    //清除基板图数据
    clearStripData() {
      this.stripData = {
        stripid: "",
        cellGrades: "",
        row: 0,
        column: 0,
        block: 0,
        colormapping: { 0: "FFFF00", R: "FF0000" }, //写死的颜色，按需求更改
        goodCode: "",
        dummyCode: "0",
      };
    },
    HandleMouseOver(val) { },
  },
};
</script>

<style lang="scss" scoped>
.dummy-legend {
  background-color: yellow;
  border: 1px solid black;
  margin-right: 10px;
}

.reject-legend {
  background-color: red;
  border: 1px solid black;
  margin-right: 10px;
}

.x-out-legend {
  background-color: dodgerblue;
  border: 1px solid black;
  margin-right: 10px;
}
.strip-container{
  display: flex;
  flex-direction: column;
  overflow: hidden;
  > div{
    flex: 1;
  }
}
</style>