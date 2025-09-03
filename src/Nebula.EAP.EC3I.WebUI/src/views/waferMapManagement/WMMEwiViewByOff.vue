<template>
  <div>
    <vxe-form :data="dataForm" :rules="dataRules">
      <el-row>
        <el-col :span="8">
          <!-- 厂别 -->
          <vxe-form-item style="float: right" span="24" :title="$t('tb_eqplv_facid')" field="FAC_ID">
            <template v-slot>
              <vxe-input size="mini" v-model="dataForm.FAC_ID" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 站别 -->
          <vxe-form-item span="24" style="float: right" :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <template v-slot>
              <vxe-input size="mini" v-model="dataForm.EQP_TYPE" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 客户代码 -->
          <vxe-form-item span="24" style="float: right" :title="$t('colorset_cust')" field="VENDER_ID">
            <template v-slot>
              <vxe-input size="mini" v-model="dataForm.VENDER_ID" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- map类型 -->
          <vxe-form-item span="24" :title="$t('tb_wafermap_type')" style="float: right" field="WAFER_TYPE">
            <template v-slot>
              <vxe-select v-model="dataForm.WAFER_TYPE" size="mini" style="width: 170px" :disabled="dataForm.disabled">
                <vxe-option v-for="(item, index) in waferTypeList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <!-- 芯片型号 -->
          <vxe-form-item span="24" :title="$t('tb_die_type')" style="float: right" field="DIE_TYPE">
            <template v-slot>
              <vxe-input size="mini" v-model="dataForm.DIE_TYPE" :disabled="dataForm.disabled">
              </vxe-input>
            </template>
          </vxe-form-item>
          <!-- 原始文档角度 -->
          <vxe-form-item span="24" :title="$t('tb_file_angle')" style="float: right" field="FILE_ROT">
            <template v-slot>
              <vxe-select v-model="dataForm.FILE_ROT" size="mini" :disabled="dataForm.disabled" style="width: 170px">
                <vxe-option v-for="(item, index) in angleList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <!-- 实物缺口角度 -->
          <vxe-form-item span="24" :title="$t('tb_fnloc')" style="float: right" field="FNLOC">
            <template v-slot>
              <vxe-select v-model="dataForm.FNLOC" size="mini" style="width: 170px" :disabled="dataForm.disabled">
                <vxe-option v-for="(item, index) in angleList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <!-- map行数 -->
          <vxe-form-item span="24" :title="$t('tb_wafer_rows')" style="float: right" field="ROWCT">
            <template v-slot>
              <vxe-input v-model="dataForm.ROWCT" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- map列数 -->
          <vxe-form-item span="24" :title="$t('tb_wafer_colct')" style="float: right" field="COLCT">
            <template v-slot>
              <vxe-input v-model="dataForm.COLCT" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
        </el-col>
        <el-col :span="8">
          <!-- 参考点1x -->
          <vxe-form-item span="24" :title="$t('tb_refp1_x')" style="float: right" field="REFP1_X">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP1_X" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点1Y -->
          <vxe-form-item span="24" :title="$t('tb_refp1_y')" style="float: right" field="REFP1_Y">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP1_Y" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点2x -->
          <vxe-form-item span="24" :title="$t('tb_refp2_x')" style="float: right" field="REFP2_X">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP2_X" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点2Y -->
          <vxe-form-item span="24" :title="$t('tb_refp2_y')" style="float: right" field="REFP2_Y">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP2_Y" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点3x -->
          <vxe-form-item span="24" :title="$t('tb_refp3_x')" style="float: right" field="REFP3_X">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP3_X" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点3Y -->
          <vxe-form-item span="24" :title="$t('tb_refp3_y')" style="float: right" field="REFP3_Y">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP3_Y" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点4x -->
          <vxe-form-item span="24" :title="$t('tb_refp4_x')" style="float: right" field="REFP4_X">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP4_X" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点4Y -->
          <vxe-form-item span="24" :title="$t('tb_refp4_y')" style="float: right" field="REFP4_Y">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP4_Y" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 参考点说明 -->
          <vxe-form-item span="24" :title="$t('tb_refp_info')" style="float: right" field="REFP_INFO">
            <template v-slot>
              <vxe-input v-model="dataForm.REFP_INFO" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
        </el-col>
        <el-col :span="8">
          <!-- 制作人员 -->
          <vxe-form-item span="24" :title="$t('tb_producer')" style="float: right" field="CREATE_USER">
            <template v-slot>
              <vxe-input v-model="dataForm.CREATE_USER" size="mini" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 制作时间 -->
          <vxe-form-item span="24" :title="$t('tb_production_time')" style="float: right" field="CREATE_TIME">
            <template v-slot>
              <vxe-input v-model="dataForm.CREATE_TIME" size="mini" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 一级审核人员 -->
          <vxe-form-item span="24" :title="$t('frm_item_recipe_approve_recipeFirstUser')" style="float: right" field="CHECK_USER">
            <template v-slot>
              <vxe-input v-model="dataForm.CHECK_USER" size="mini" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 一级审核时间 -->
          <vxe-form-item span="24" :title="$t('frm_item_recipe_approve_recipeFirstTime')" style="float: right" field="CHECK_TIME">
            <template v-slot>
              <vxe-input v-model="dataForm.CHECK_TIME" size="mini" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 二级审核人员 -->
          <vxe-form-item span="24" :title="$t('frm_item_recipe_approve_recipeSecondUser')" style="float: right" field="CONFIRM_USER">
            <template v-slot>
              <vxe-input v-model="dataForm.CONFIRM_USER" size="mini" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 二级审核时间 -->
          <vxe-form-item span="24" :title="$t('frm_item_recipe_approve_recipeSecondTime')" style="float: right" field="CONFIRM_TIME">
            <template v-slot>
              <vxe-input v-model="dataForm.CONFIRM_TIME" size="mini" disabled></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 审核状态 -->
          <vxe-form-item span="24" :title="$t('frm_item_approveState')" field="EWI_STATE" style="float: right">
            <template v-slot>
              <vxe-select v-model="dataForm.EWI_STATE" :placeholder="$t('tg_placeholder')" size="mini" style="width: 170px" disabled>
                <vxe-option v-for="(item, index) in ewiStateList" :key="index" :value="item.value" :label="item.label"></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <!-- 表单编号 -->
          <vxe-form-item span="24" :title="$t('tb_form_no')" style="float: right" field="FILE_NO">
            <template v-slot>
              <vxe-input v-model="dataForm.FILE_NO" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
          <!-- 表单版本 -->
          <vxe-form-item span="24" :title="$t('tb_form_version')" style="float: right" field="FILE_VER">
            <template v-slot>
              <vxe-input v-model="dataForm.FILE_VER" size="mini" :disabled="dataForm.disabled"></vxe-input>
            </template>
          </vxe-form-item>
        </el-col>
      </el-row>
      <el-row class="rowCenter" style="justify-content: space-between">
        <div v-for="(item, index) in upFileInfos" :key="index" :span="6">
          <vxe-form-item>
            <span class="titleSpan">{{ item.title }}</span>
            <upload @fileChange="(imgUrl, file) => fileChange(imgUrl, file, index)" :imgUrl="item.imgUrl"></upload>
          </vxe-form-item>
        </div>
      </el-row>
      <el-row class="rowCenter" v-if="dataForm.remarkDisabled === false">
        <vxe-form-item :title="$t('tb_Audit_Reasons')" field="remark" v-if="dataForm.EWI_STATE !== '' || dataForm.EWI_STATE !== 'N'">
          <template v-slot>
            <vxe-input v-model="dataForm.remark" size="mini" style="width: 250px" :disabled="dataForm.remarkDisabled"></vxe-input>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <vxe-button size="mini" status="primary" :content="$t('tb_btncreate')" v-if="dataForm.EWI_STATE == ''" @click="createEwi"></vxe-button>
          <vxe-button v-else-if="dataForm.EWI_STATE == 'O1' || dataForm.EWI_STATE == 'A'" size="mini" status="primary" :content="$t('btn_approve')" @click="btnApprove(false)"></vxe-button>
          <vxe-button v-if=" dataForm.EWI_STATE == 'O1' || dataForm.EWI_STATE == 'A' || dataForm.EWI_STATE === 'Y' " 
                  size="mini" status="primary" :content="$t('btn_recipe_setting_lock')" @click="btnApprove(true)"></vxe-button>
        </vxe-form-item>
      </el-row>
    </vxe-form>
  </div>
</template>

<script>
import upload from "@/component/upload/index.vue";
export default {
  components: {
    upload,
  },
  name: "WMMEwiViewByOff",
  props: {
    dataForm: {
      type: Object,
      default: {
        disabled: false,
        remarkDisabled: false,
        FAC_ID: "",
        EQP_TYPE: "",
        VENDER_ID: "",
        WAFER_TYPE: "",
        EWI_VER: "",
        DIE_TYPE: "",
        FILE_ROT: "",
        FNLOC: "",
        ROWCT: "",
        COLCT: "",
        REFP1_X: "",
        REFP1_Y: "",
        REFP2_X: "",
        REFP2_Y: "",
        REFP3_X: "",
        REFP3_Y: "",
        REFP4_X: "",
        REFP4_Y: "",
        REFP_INFO: "",
        CREATE_USER: "",
        CREATE_TIME: "",
        CHECK_USER: "",
        CHECK_TIME: "",
        CONFIRM_USER: "",
        CONFIRM_TIME: "",
        EWI_STATE: "",
        FILE_NO: "",
        FILE_VER: "",
        remark: "",
        RealRefpPic: undefined,
        MapPic: undefined,
        RealMapPic: undefined,
        MapRefpPic: undefined,
      },
    },
  },
  data() {
    return {
      waferTypeList: [
        { id: "WM", value: "WM", label: "WM" },
        { id: "BB", value: "BB", label: "BB" },
      ],
      ewiStateList: [
        { id: "A", value: "A", label: "A" },
        { id: "O1", value: "O1", label: "O1" },
        { id: "Y", value: "Y", label: "Y" },
        { id: "N", value: "N", label: "N" },
      ],
      angleList: [
        { id: "0", value: "DOWN", label: "Down(0°)" },
        { id: "90", value: "LEFT", label: "Left(90°)" },
        { id: "180", value: "UP", label: "Up(180°)" },
        { id: "270", value: "RIGHT", label: "Right(270°)" },
      ],

      //本地文件路径
      pbRealRefpPic: [],
      pbMapPic: [],
      pbRealMapPic: [],
      pbMapRefpPic: [],
      imgUrl1: "",
      imgUrl2: "",
      imgUrl3: "",
      imgUrl4: "",
      upFileInfos: [
        {
          title: this.$t("tb_whole_wafer_pic"), //晶圆实物整图RealMapPic
          imgUrl: this.imgUrl1,
          upFile: undefined,
        },
        {
          title: this.$t("tb_location_map"), //实物参考点位置图
          imgUrl: this.imgUrl2,
          upFile: undefined,
        },

        {
          title: this.$t("tb_full_map"), //waferMap整图
          imgUrl: this.imgUrl3,
          upFile: undefined,
        },
        {
          title: this.$t("tb_point_waferMap"), //map参考点示意图
          imgUrl: this.imgUrl4,
          upFile: undefined,
        },
      ],
      dataRules: {
        VENDER_ID: [{ required: true, message: this.$t("tb_vender_id") }],
        WAFER_TYPE: [
          { required: true, message: this.$t("tb_select_waferMap") },
        ],
        DIE_TYPE: [{ required: true, message: this.$t("tb_select_die_type") }],
        ROWCT: [{ required: true, message: this.$t("tb_enter_rows") }],
        COLCT: [{ required: true, message: this.$t("tb_entering_cols") }],
        FNLOC: [{ required: true, message: this.$t("tb_select_fnloc") }],
        FILE_NO: [{ required: true, message: this.$t("tb_enter_file_no") }],
        FILE_VER: [
          { required: true, message: this.$t("tb_enter_file_version") },
        ],
      },
    };
  },
  watch: {
    "dataForm.RealMapPic": {
      immediate: true,
      handler(newValue, oldValue) {
        this.upFileInfos[0].imgUrl = this.getBase64(newValue);
      },
    },
    "dataForm.RealRefpPic": {
      immediate: true,
      handler(newValue, oldValue) {
        this.upFileInfos[1].imgUrl = this.getBase64(newValue);
      },
    },
    "dataForm.MapPic": {
      immediate: true,
      handler(newValue, oldValue) {
        this.upFileInfos[2].imgUrl = this.getBase64(newValue);
      },
    },
    "dataForm.MapRefpPic": {
      immediate: true,
      handler(newValue, oldValue) {
        this.upFileInfos[3].imgUrl = this.getBase64(newValue);
      },
    },
  },
  methods: {
    getBase64(base64) {
      if (base64 === "" || base64 == null) {
        return "";
      }
      var changebase64 =
        "data:image/png;base64," + base64.replace(/[\r\n]/g, "");
      return changebase64;
    },
    createEwi() {
      if (!this.dataForm.VENDER_ID) {
        this.$show.openWarning(this.$t("tb_vender_id"));
        return;
      }
      if (!this.dataForm.WAFER_TYPE) {
        this.$show.openWarning(this.$t("tb_select_waferMap"));
        return;
      }
      if (!this.dataForm.DIE_TYPE) {
        this.$show.openWarning(this.$t("tb_select_die_type"));
        return;
      }
      if (!this.dataForm.ROWCT) {
        this.$show.openWarning(this.$t("tb_enter_rows"));
        return;
      }
      if (!this.dataForm.COLCT) {
        this.$show.openWarning(this.$t("tb_entering_cols"));
        return;
      }
      if (!this.dataForm.FNLOC) {
        this.$show.openWarning(this.$t("tb_select_fnloc"));
        return;
      }
      if (!this.dataForm.FILE_NO) {
        this.$show.openWarning(this.$t("tb_enter_file_no"));
        return;
      }
      if (!this.dataForm.FILE_VER) {
        this.$show.openWarning(this.$t("tb_enter_file_version"));
        return;
      }
      if (
        (!this.dataForm.REFP1_X && this.dataForm.REFP1_Y) ||
        (this.dataForm.REFP1_X && !this.dataForm.REFP1_Y)
      ) {
        this.$show.openWarning(this.$t("tb_reaf1_error"));
        return;
      }

      if (
        (!this.dataForm.REFP2_X && this.dataForm.REFP2_Y) ||
        (this.dataForm.REFP2_X && !this.dataForm.REFP2_Y)
      ) {
        this.$show.openWarning(this.$t("tb_reaf2_error"));
        return;
      }
      if (
        (!this.dataForm.REFP3_X && this.dataForm.REFP3_Y) ||
        (this.dataForm.REFP3_X && !this.dataForm.REFP3_Y)
      ) {
        this.$show.openWarning(this.$t("tb_reaf3_error"));
        return;
      }
      if (
        (!this.dataForm.REFP4_X && this.dataForm.REFP4_Y) ||
        (this.dataForm.REFP4_X && !this.dataForm.REFP4_Y)
      ) {
        this.$show.openWarning(this.$t("tb_reaf4_error"));
        return;
      }
      if (
        this.upFileInfos[0].upFile === undefined ||
        this.upFileInfos[0].upFile === null ||
        this.upFileInfos[0].upFile === ""
      ) {
        this.$show.openWarning(this.$t("tb_upload_realwaferpic"));
        return;
      }
      if (
        this.upFileInfos[1].upFile === undefined ||
        this.upFileInfos[1].upFile === null ||
        this.upFileInfos[1].upFile === ""
      ) {
        this.$show.openWarning(this.$t("tb_upload_reafrefwaferpic"));
        return;
      }
      if (
        this.upFileInfos[2].upFile === undefined ||
        this.upFileInfos[2].upFile === null ||
        this.upFileInfos[2].upFile === ""
      ) {
        this.$show.openWarning(this.$t("tb_upload_mapfullpic"));
        return;
      }
      if (
        this.upFileInfos[3].upFile === undefined ||
        this.upFileInfos[3].upFile === null ||
        this.upFileInfos[3].upFile === ""
      ) {
        this.$show.openWarning(this.$t("tb_upload_maprefpic"));
        return;
      }
      let param = {
        FAC_ID: this.dataForm.FAC_ID,
        EQP_TYPE: this.dataForm.EQP_TYPE,
        VENDER_ID: this.dataForm.VENDER_ID,
        WAFER_TYPE: this.dataForm.WAFER_TYPE,
        EWI_STATE: this.dataForm.EWI_STATE,
        DIE_TYPE: this.dataForm.DIE_TYPE,
        FILE_ROT: this.dataForm.FILE_ROT,
        FNLOC: this.dataForm.FNLOC,
        ROWCT: this.dataForm.ROWCT,
        COLCT: this.dataForm.COLCT,
        REFP1_X: this.dataForm.REFP1_X,
        REFP1_Y: this.dataForm.REFP1_Y,
        REFP2_X: this.dataForm.REFP2_X,
        REFP2_Y: this.dataForm.REFP2_Y,
        REFP3_X: this.dataForm.REFP3_X,
        REFP3_Y: this.dataForm.REFP3_Y,
        REFP4_X: this.dataForm.REFP4_X,
        REFP4_Y: this.dataForm.REFP4_Y,
        REFP_INFO: this.dataForm.REFP_INFO,
        FILE_NO: this.dataForm.FILE_NO,
        FILE_VER: this.dataForm.FILE_VER,
        REMARK: this.dataForm.remark,
        pbRealMapPic: this.upFileInfos[0].upFile,
        pbRealRefpPic: this.upFileInfos[1].upFile,
        pbMapPic: this.upFileInfos[2].upFile,
        pbMapRefpPic: this.upFileInfos[3].upFile,
      };
      this.$emit("createEwi", param);
    },
    btnApprove(isLock) {
      let param = {
        FAC_ID: this.dataForm.FAC_ID,
        EQP_TYPE: this.dataForm.EQP_TYPE,
        VENDER_ID: this.dataForm.VENDER_ID,
        WAFER_TYPE: this.dataForm.WAFER_TYPE,
        EWI_VER: this.dataForm.EWI_VER,
        EWI_STATE: this.dataForm.EWI_STATE,
        DIE_TYPE: this.dataForm.DIE_TYPE,
        FILE_ROT: this.dataForm.FILE_ROT,
        FNLOC: this.dataForm.FNLOC,
        ROWCT: this.dataForm.ROWCT,
        COLCT: this.dataForm.COLCT,
        REFP1_X: this.dataForm.REFP1_X,
        REFP1_Y: this.dataForm.REFP1_Y,
        REFP2_X: this.dataForm.REFP2_X,
        REFP2_Y: this.dataForm.REFP2_Y,
        REFP3_X: this.dataForm.REFP3_X,
        REFP3_Y: this.dataForm.REFP3_Y,
        REFP4_X: this.dataForm.REFP4_X,
        REFP4_Y: this.dataForm.REFP4_Y,
        REFP_INFO: this.dataForm.REFP_INFO,
        FILE_NO: this.dataForm.FILE_NO,
        FILE_VER: this.dataForm.FILE_VER,
        CREATE_USER: this.dataForm.CREATE_USER,
        CREATE_TIME: this.dataForm.CREATE_TIME,
        CHECK_USER: this.dataForm.CHECK_USER,
        CHECK_TIME: this.dataForm.CHECK_TIME,
        CONFIRM_USER: this.dataForm.CONFIRM_USER,
        CONFIRM_TIME: this.dataForm.CONFIRM_TIME,
        REMARK: this.dataForm.remark,
        IsLock: isLock,
      };
      if (!isLock) {
        this.$XModal.confirm(this.$t("tb_confirm_approve")).then((type) => {
          //'确认审核通过？'
          if (type === "confirm") {
            this.$emit("approveEwi", param);
          }
        });
      } else {
        if (!this.dataForm.remark) {
          this.$show.openWarning(this.$t("tb_enter_lock_reason"));
          return;
        }
        this.$XModal.confirm(this.$t("tb_lock_confirm")).then((type) => {
          //'确认锁定该条信息？'
          if (type === "confirm") {
            this.$emit("lockEwi", param);
          }
        });
      }
    },
    //文件改变事件
    fileChange(upImgUrl, upFile, index) {
      let fileInfo = this.upFileInfos[index];
      if (!fileInfo) {
        return;
      }
      (fileInfo.imgUrl = upImgUrl), (fileInfo.upFile = upFile);
    },
  },
};
</script>

<style lang="scss" scoped>
//行样式
.rowCenter {
  display: flex;
  align-items: center;
  justify-content: center;
}
//上传图片外框
.imgContainer {
  width: 350px;
  height: 140px;
  display: flex;
  border: 1px solid lightblue;
  border-radius: 5px;
  border-style: dashed;
  align-items: center;
  justify-content: center;
}

//上传图片标题
.titleSpan {
  text-align: center;
  display: block;
}
//map图片
.img-show-map {
  position: relative;
  border: 1px solid #c0ccda;
  border-radius: 6px;
  box-sizing: border-box;
  width: 140px;
  height: 140px;
  cursor: pointer;
  //overflow: hidden;
}
//map图片
.avatarMap {
  width: 140px;
  height: 140px;
  display: block;
}
//mapRef图片
.img-show-mapRef {
  position: relative;
  border: 1px solid #c0ccda;
  border-radius: 6px;
  box-sizing: border-box;
  width: 280px;
  height: 140px;
  cursor: pointer;
  // overflow: hidden;
}
//参考点map
.avatarMapRef {
  width: 280px;
  height: 140px;
  display: block;
}
//罩层样式
.actions {
  position: absolute;
  width: 100%;
  height: 100%;
  line-height: 140px;
  left: 0;
  top: 0;
  cursor: default;
  text-align: center;
  color: #fff;
  opacity: 0;
  font-size: 15px;
  background-color: rgba(0, 0, 0, 0.5);
  transition: opacity 0.3s;
}
.actions:hover {
  opacity: 1;
}
.actions:hover span {
  display: inline-block;
}
.actions span {
  display: none;
  margin: 0 16px;
  cursor: pointer;
}
</style>