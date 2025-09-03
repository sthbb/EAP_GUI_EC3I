<template>
  <!-- 参数管理 -->
  <el-container class="content">
    <el-header height="auto">
        <el-row style="background: #fff">
            <el-col :span="20">
                <vxe-form ref="searchForm" :data="searchForm">
                    <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
                        <template v-slot>
                            <vxe-input v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_menu_paraid')" field="PARA_ID">
                        <template v-slot>
                            <vxe-input v-model="searchForm.PARA_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_enum_id')" field="PARA_TYPE">
                        <template v-slot>
                            <vxe-input v-model="searchForm.PARA_TYPE" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_menu_parametergroup')" field="PARA_GROUP">
                        <template v-slot>
                            <vxe-input v-model="searchForm.PARA_GROUP" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('frm_item_strip_modifyRecords_dateRange')">
                        <el-date-picker v-model="searchForm.DateRange" 
                            type="daterange" 
                            :range-separator="$t('tg_till')" 
                            :start-placeholder="$t('tb_menu_startdate')" 
                            :end-placeholder="$t('tb_menu_enddate')">
                        </el-date-picker>
                    </vxe-form-item>
                </vxe-form>
            </el-col>
            <el-col :span="4">
                <vxe-toolbar custom ref="Toolbar" style="position:absolute; bottom: 0; right: 10px;">
                    <template v-slot:tools>
                        <vxe-button @click="searchEvent" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
                        <vxe-button icon="fa fa-sign-out" @click="exportData">{{$t('tb_menu_dataexport')}}</vxe-button>
                    </template>
                </vxe-toolbar>
            </el-col>
        </el-row>
    </el-header>
    <el-main>
        <vxe-table ref="xTable" 
              border 
              align="center" 
              resizable 
              show-header-overflow 
              show-overflow 
              highlight-hover-row 
              highlight-current-row 
              :height="TableH" 
              :column-config="{ minWidth: '80px' }" 
              :data="hisData">
          <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center" fixed="left"></vxe-table-column>
          <vxe-table-column field="MODEL_ID" :title="$t('tb_addeqp_modelid')" width="120"></vxe-table-column>
          <vxe-table-column field="PARA_ID" :title="$t('tb_menu_paraid')" width="80"></vxe-table-column>
          <vxe-table-column field="PARA_TYPE" :title="$t('tb_enum_id')" width="80"></vxe-table-column>
          <vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')" width="80"></vxe-table-column>
          <vxe-table-column field="PARA_DESC" :title="$t('tb_menu_paradesc')" align="left"></vxe-table-column>
          <vxe-table-column field="PARA_UNITS" :title="$t('Unit')" width="60"></vxe-table-column>
          <vxe-table-column field="TARGET" :title="$t('tb_menu_target')" width="60"></vxe-table-column>
          <vxe-table-column field="LOWER_LIMIT" :title="$t('tb_menu_lower')" width="60"></vxe-table-column>
          <vxe-table-column field="UPPER_LIMIT" :title="$t('tb_menu_upper')" width="60"></vxe-table-column>
          <vxe-table-column field="PRIORITY" :title="$t('tb_menu_priority')" width="80"></vxe-table-column>
          <vxe-table-column field="UNIT_PROPORTION" :title="$t('tb_menu_paradesc')"></vxe-table-column>
          <vxe-table-column field="PARA_GROUP" :title="$t('tb_menu_parametergroup')" width="80"></vxe-table-column>
          <vxe-table-column field="EVENT_NAME" :title="$t('tb_event_name')"></vxe-table-column>
          <vxe-table-column field="EVENT_TIME" :title="$t('tb_menu_actiontime')" width="160" align="center"></vxe-table-column>
          <vxe-table-column field="EVENT_USER" :title="$t('tb_menu_operator')"></vxe-table-column>
        </vxe-table>
    </el-main>
    <el-footer>
        <vxe-pager style="background: #fff"
            :loading="loading" 
            :current-page="Page.currentPage" 
            :page-size="Page.pageSize" 
            :total="Page.totalResult" 
            :layouts="[ 'PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total', ]" 
            @page-change="handlePageChange">
        </vxe-pager>
    </el-footer>
  </el-container>
</template>

<script>
import { connect } from "echarts/lib/echarts";
export default {
  name: "recipeManagementHistory",
  data() {
    return {
      searchForm: {
        DateRange: [new Date().setDate(new Date().getDate() - 365), new Date()],
        MODEL_ID: this.GLOBAL.recipeManagementHistory_eqpModel,
        PARA_ID: "",
        PARA_TYPE: "",
        PARA_GROUP: "",
      },
      hisData: [],
      Page: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      TableH: "100%",
      loading: false,
    };
  },
  
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.Toolbar)
    });
  },
  methods: {
    searchEvent() {
      let params = {
        BEGIN_DATE: this.$utils.toDateString(this.searchForm.DateRange[0]),
        END_DATE: this.$utils.toDateString(this.searchForm.DateRange[1]),
        MODEL_ID: this.searchForm.MODEL_ID,
        PARA_ID: this.searchForm.PARA_ID,
        PARA_TYPE: this.searchForm.PARA_TYPE,
        PARA_GROUP: this.searchForm.PARA_GROUP,
        Page: this.Page.currentPage,
        Size: this.Page.pageSize,
      };
      this.$api.rms.GetRecipeParamHist(params).then((result) => {
        this.hisData = result.data.data;
        this.Page.totalResult = result.data.total;
        if (result.data&&result.data.data.length > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (result.data.data.length == 0) {
              this.$show.not_find_data();
            }
      });
    },
    exportData() {
      let params = {
        BEGIN_DATE: this.$utils.toDateString(this.searchForm.DateRange[0]),
        END_DATE: this.$utils.toDateString(this.searchForm.DateRange[1]),
        MODEL_ID: this.searchForm.MODEL_ID,
        PARA_ID: this.searchForm.PARA_ID,
        PARA_TYPE: this.searchForm.PARA_TYPE,
        PARA_GROUP: this.searchForm.PARA_GROUP,
      };
      this.$api.rms.GetRecipeParamHistExportData(params).then((res) => {
        this.$show.showMsg(res);
        this.$refs.xTable.exportData({
          type: "csv",
          data: res.data.data,
        });
      });
    },
    handlePageChange({ currentPage, pageSize }) {
      this.Page.pageSize = pageSize;
      this.Page.currentPage = currentPage;
      this.searchEvent();
    },
  },
};
</script>

<style scoped>
.el-main, .el-header, .el-footer {
 padding: 0;
}

.content {
  height: 100%;
}
</style>
