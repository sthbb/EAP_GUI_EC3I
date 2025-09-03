<template>
    <div>
      <!-- 建模参数比对履历 -->
        <vxe-form :data="searchForm">
            <vxe-form-item :title="$t('frm_item_recipe_download_eqpType')">
                <template v-slot>
                    <eqp-type v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')" styleStr="width: 100px"
                        clearable @change="eqpTypeChange">
                    </eqp-type>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_upload_modelId')">
                <template v-slot>
                    <eqp-model ref="eqpModel" v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')"
                        styleStr="width: 100px" clearable @change="modelIdChange"></eqp-model>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_wafer_download_eqpId')">
                <template v-slot>
                    <eqp-id ref="eqpId" v-model="searchForm.EQP_ID" :placeholder="$t('tg_placeholder')"
                        styleStr="width: 100px" clearable @change="eqpIdChange"></eqp-id>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_recipe_download_recipeId')">
                <template v-slot>
                    <vxe-input v-model="searchForm.RECIPE_ID"></vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_compare_result')" field="IS_RESULT">
              <template v-slot>
                <vxe-select v-model="searchForm.IS_RESULT" :placeholder="$t('tg_placeholder')" clearable>
                  <vxe-option v-for="(item, index) in compareResultList" 
                    :key="index" 
                    :value="item.value" 
                    :label="item.label">
                  </vxe-option>
                </vxe-select>
              </template>
            </vxe-form-item>
            <vxe-form-item style="position:relative;margin-right: 10px;" :title="$t('tb_menu_startandendtime')">
                <template v-slot>
                    <el-date-picker v-model="searchForm.dateRange" size="small" type="daterange"
                        :range-separator="$t('tg_till')" :start-placeholde="$t('tb_menu_startdate')"
                        :end-placeholde="$t('tb_menu_enddate')"></el-date-picker>
                    <vxe-button style="position:absolute;right:-64px;" status="primary" :content="$t('btn_strip_original_query')" @click="query"></vxe-button>
                </template>
            </vxe-form-item>
        </vxe-form>
        <vxe-table :data="tableData" 
                border 
                align="center"
                resizable
                :column-config="{ minWidth: '100px' }" 
                :row-config="{useKey:true,keyField:'rowId'}"              
                @cell-dblclick="doubleClick">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
            <vxe-table-column field="TIME_KEY" :title="$t('time_keyword')" min-width="180"></vxe-table-column>
            <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" min-width="180"></vxe-table-column>
            <vxe-table-column field="RECIPE_VER" :title="$t('frm_item_recipeVer')"></vxe-table-column>
            <vxe-table-column field="RECIPE_STATE" :title="$t('frm_item_recipeState')"></vxe-table-column>
            <vxe-table-column field="EQP_TYPE" :title="$t('tb_strip_trace_modelId')"></vxe-table-column>
            <vxe-table-column field="MODEL_ID" :title="$t('tg_eqp_model')"></vxe-table-column>
            <vxe-table-column field="EQP_ID" :title="$t('tb_strip_trace_eqpId')"></vxe-table-column>
            <vxe-table-column field="PROD_ID" :title="$t('frm_item_recipe_download_prodId')"></vxe-table-column>
            <vxe-table-column field="PROD_TYPE" :title="$t('frm_item_recipe_download_prodType')"></vxe-table-column>
            <vxe-table-column field="UPLOAD_EQP_ID" :title="$t('tb_menu_uploadeqpid')" min-width="120"></vxe-table-column>
            <vxe-table-column field="UPDATE_USER" :title="$t('tb_menu_updateuser')"></vxe-table-column>
            <vxe-table-column field="EVENT_TIME" :title="$t('tb_event_time')" min-width="150"></vxe-table-column>
            <vxe-table-column field="CUST_ID" :title="$t('tb_wafer_lotLinkWafer_custId')"></vxe-table-column>
        </vxe-table>
        <vxe-pager style="background: #fff"
          :loading="loading" 
          :current-page="tablePage.currentPage" 
          :page-size="tablePage.pageSize" 
          :total="tablePage.totalResult" 
          :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
          @page-change="handlePageChange">
        </vxe-pager>
        <vxe-modal v-model="modelShow" 
            type="confirm"
            :title="$t('vxm_dialog_ppc_compare')"
            width="1500"
            height="650"             
            destroy-on-close
            :esc-closable="true">
          <template v-slot:default>
            <wbWire ref="wireCheckResult"  
              :timeKey="componentData.timeKey" 
              :recipeId="componentData.recipeId" 
              :eqpId="componentData.eqpId">
            </wbWire>
          </template>          
        </vxe-modal>
    </div>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
import wbWire from "@/views/ppc/wbWire";
export default {
  components: {
    eqpType,
    eqpModel,
    eqpId,
    wbWire,
  },
  data() {
    return {
      loading: false,
      loading1: false,
      compareResultList: [
        {id: 'Y',value: 'Y',label: 'Y'},
        {id: 'N',value: 'N',label: 'N'},
        {id: 'A',value: 'A',label: 'A'}
      ],
      searchForm: {
        EQP_TYPE: 'WireBond',
        MODEL_ID: 'RAPID',
        EQP_ID: 'D1500-0818',
        RECIPE_ID: '',
        IS_RESULT: '',
        dateRange: [new Date(new Date() - 24*60*60*1000*30*12*2), new Date()]
      },
      tableHeight: window.innerHeight - 230,
      tableData:[],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0
      },
      modelShow:false,
      componentData:{
        timeKey:'',
        recipeId:'',
        eqpId:'',
      }
    };
  },
  mounted() {
    window.onresize = () => {
      this.tableHeight = window.innerHeight - 230;
    };
  },
  methods: {
    eqpTypeChange() {
      this.searchForm.MODEL_ID = undefined;
      if (this.searchForm.EQP_TYPE) {
        this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
      } else {
        this.$refs.eqpModel.eqpModelList = [];
      }
    },
    modelIdChange() {
      this.searchForm.EQP_ID = undefined;
      if (this.searchForm.EQP_TYPE && this.searchForm.MODEL_ID) {
        this.$refs.eqpId.initComboEqpId(
          this.searchForm.EQP_TYPE,
          this.searchForm.MODEL_ID
        );
      } else {
        this.$refs.eqpId.eqpIdList = [];
      }
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
      this.query()
    },
    async query() {
      if (!this.searchForm.EQP_TYPE) {
        this.$show.openWarning(this.$t("tb_menu_cn_eqptype"));
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        this.$show.openWarning(this.$t("tb_menu_cn_modelid"));
        return;
      }
    //   if (!this.searchForm.EQP_ID) {
    //     this.$show.openWarning(this.$t("tb_menu_emp_eqpid"));
    //     return;
    //   }
      let startTime = this.searchForm.dateRange[0].Format("yyyy-MM-dd");
      let endTime = this.searchForm.dateRange[1].Format("yyyy-MM-dd");
      let currentPage = this.tablePage.currentPage
      let pageSize = this.tablePage.pageSize
      const {data} = await this.$api.rms.GetRecipeParamCheckHistList(
        this.searchForm.MODEL_ID,
        this.searchForm.EQP_ID ?? "",
        this.searchForm.IS_RESULT,
        startTime,
        endTime,
        currentPage, 
        pageSize
      )
      if(!data.IsOk){
          this.$show.openWarning(data.Msg)
          return;
      } 
      this.tableData = data.List
      this.tablePage.totalResult = data.RecordsTotal
      if(data.RecordsTotal == 0){
        this.$show.not_find_data()
      }
    },
    eqpIdChange() {},
    doubleClick({row}){
      this.modelShow = true
      this.componentData.timeKey = row.TIME_KEY
      this.componentData.recipeId = row.RECIPE_ID
      this.componentData.eqpId = row.EQP_ID
    }
  }
}
</script>
<style lang="scss" scoped>
@import "@/styles/mixin.scss";
/deep/ .vxe-table--body-wrapper{
  @include vxe-table-body-height('1536px','988px','726px','665px','602px', 5);  
}
</style>