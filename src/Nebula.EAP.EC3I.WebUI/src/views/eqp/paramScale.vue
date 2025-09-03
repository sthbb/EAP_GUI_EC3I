<template>
  <div>
    <!-- 参数规格管理 -->
    <el-row>
      <el-col :span="24">
        <vxe-form ref="searchForm" :data="searchForm">
          <vxe-form-item :title="$t('tb_menu_eqpstation')" field="EQP_TYPE">
            <template v-slot>
              <eqp-type
                v-model="searchForm.EQP_TYPE"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable
                @change="initComboEqpModel"
                @clear="eqpTypeClear"
              ></eqp-type>
            </template>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
            <template v-slot>
              <eqp-model
                ref="eqpModel"
                v-model="searchForm.MODEL_ID"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable
                @change="modelIdChange"
                @clear="modelIdClear"
              ></eqp-model>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_eqpId')"
            field="EQP_ID"
            v-show="searchForm.EQP_TYPE === 'WLP'"
          >
            <template v-slot>
              <eqp-id
                ref="eqpId"
                v-model="searchForm.EQP_ID"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable
              ></eqp-id>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_recipe_download_prodType')"
            field="PROD_TYPE"
          >
            <template v-slot>
              <prod-type
                ref="prodType"
                v-model="searchForm.PROD_TYPE"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable
              ></prod-type>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_recipe_download_recipeId')"
            field="RECIPE_ID"
          >
            <template v-slot>
              <el-select
                v-model="searchForm.RECIPE_ID"
                :placeholder="$t('tg_placeholder')"
                clearable
                filterable
                size="small"
              >
                <el-option
                  v-for="(item, index) in recipeIdList"
                  :key="index"
                  :value="item.value"
                  :label="item.label"
                ></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <!--          <vxe-form-item span="4"  :title="$t('tb_menu_parametergroup')"  field="PARA_GROUP">-->
          <!--            <template v-slot>-->
          <!--              <vxe-select v-model="searchForm.PARA_GROUP" :placeholder="$t('tg_placeholder')" clearable>-->
          <!--                <vxe-option v-for="(item, index) in eqpParamGroupList" :key="index" :value="item.value"-->
          <!--                            :label="item.label"></vxe-option>-->
          <!--              </vxe-select>-->
          <!--            </template>-->
          <!--          </vxe-form-item>-->

          <!-- <vxe-form-item :title="$t('tb_menu_paraid')" field="PARA_ID">
            <template v-slot>
              <vxe-input
                v-model="searchForm.PARA_ID"
                :placeholder="$t('tg_placeholder_input')"
              ></vxe-input>
            </template>
          </vxe-form-item> -->

          <!--          <vxe-form-item style="float:left;">-->
          <!--          </vxe-form-item>-->
        </vxe-form>

        <vxe-toolbar ref="xToolbar" custom class="bgTransparent">
          <!--            <template v-slot>-->
          <!--            </template>-->
          <template v-slot:buttons>
            <vxe-button
              @click="searchEvent"
              status="primary"
              icon="fa fa-search"
              >{{ $t("a_Query") }}</vxe-button
            >
            <!--              <vxe-button  @click="resetEvent" status="info" icon="fa fa-repeat">重置</vxe-button>-->
            <vxe-button
              @click="insertEvent"
              status="warning"
              icon="fa fa-plus"
              >{{ $t("tb_adds") }}</vxe-button
            >
            <vxe-button
              @click="importEvent(false)"
              icon="fa fa-download"
              status="success"
              >{{ $t("tb_specife_import") }}</vxe-button
            >
            <!--            <vxe-button @click="importEvent(true)">覆盖导入</vxe-button>-->
            <vxe-button
              @click="exportEvent"
              status="info"
              icon="fa fa-upload"
              >{{ $t("tb_specife_export") }}</vxe-button
            >
          </template>
          <template v-slot:tools>
            <vxe-button
              icon="vxe-icon--download"
              circle
              @click="exportEvent"
              style="text-align: center"
            ></vxe-button>
            <vxe-button
              icon="vxe-icon--refresh"
              circle
              @click="reload"
              style="text-align: center"
            ></vxe-button>
            <vxe-button
              :icon="fullscreen ? 'vxe-icon--zoomout' : 'vxe-icon--zoomin'"
              circle
              @click="screen"
              style="text-align: center"
            ></vxe-button>
          </template>
        </vxe-toolbar>
      </el-col>
    </el-row>

    <el-row>
      <el-col :span="6">
        <el-row>
          <!-- 左侧表格 -->
          <vxe-table
            resizable
            size="mini"
            class="def-vxe-table-no-page"
            align="center"
            :height="height1"
            ref="xRecipeTree"
            border
            :highlight-hover-row="true"
            :highlight-current-row="true"
            show-overflow
            style="cursor: pointer"
            keep-source
            :scroll-y="{ gt: -1 }"
            :tree-config="{
              rowField: 'RECIPE_ID',
              parentField: 'UPPER_RECIPE_ID',
              accordion: true,
            }"
            @cell-click="currentChangeEvent"
            :data="tableData2"
          >
            <vxe-table-column
              type="seq"
              width="80"
              :title="$t('tb_menu_index')"
              tree-node
            ></vxe-table-column>
            <vxe-table-column
              field="RECIPE_ID"
              :title="$t('frm_item_recipe_download_recipeId')"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              width="80"
            ></vxe-table-column>
          </vxe-table>
          <vxe-pager
            :loading="loading"
            :current-page="tablePage2.currentPage"
            :page-size="tablePage2.pageSize"
            :total="tablePage2.totalResult"
            :layouts="[
              'PrevPage',
              'JumpNumber',
              'NextPage',
              'FullJump',
              'Sizes',
              'Total',
            ]"
            @page-change="handlePageChange2"
          >
          </vxe-pager>
        </el-row>
      </el-col>
      <el-col :span="18">
        <el-row>
          <!-- 右上表格 -->
          <vxe-table
            class="def-vxe-table"
            border
            resizable
            size="mini"
            :edit-rules="validRules"
            :height="height2"
            keep-source
            show-overflow
            ref="xTable"
            align="center"
            :highlight-hover-row="true"
            style="cursor: pointer"
            :edit-config="{
              trigger: 'manual',
              mode: 'row',
              showStatus: true,
              autoClear: false,
            }"
            :data="tableData"
          >
            <vxe-table-column
              field="RECIPE_ID"
              :title="$t('tb_recipe_id')"
              min-width="120"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_ID"
              :title="$t('tb_menu_tx_paraid1')"
              min-width="100"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_NAME"
              :title="$t('tb_menu_paraname')"
              align="left"
              min-width="150"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_MODE"
              :title="$t('tb_menu_paramode')"
              min-width="80"
              :edit-render="{ name: '$select', options: paramModeSel }"
            ></vxe-table-column>
            <vxe-table-column
              field="TARGET"
              :title="$t('param_card_para_target')"
              min-width="100"
              :editRender="{ name: '$input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="LOWER_LIMIT"
              :title="$t('tb_menu_lowerlimit')"
              min-width="100"
              :editRender="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="UPPER_LIMIT"
              :title="$t('tb_menu_upperlimit')"
              min-width="100"
              :editRender="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="MODEL_ID"
              :title="$t('tb_addeqp_modelid')"
              min-width="100"
              :editRender="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="EQP_ID"
              :title="$t('frm_item_eqpId')"
              min-width="80"
              :editRender="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="PROD_TYPE"
              :title="$t('frm_item_recipe_download_prodType')"
              min-width="80"
              :edit-render="{ name: '$select', options: prodTypeList }"
            >
            </vxe-table-column>
            <!-- <vxe-table-column field="PROD_TYPE" title="PROD_ID" 
            :edit-render="{name: 'input'}">
          </vxe-table-column> -->

            <vxe-table-column
              field="PARA_GROUP"
              :title="$t('tb_menu_parametergroup')"
              min-width="80"
              :editRender="{ name: 'input' }"
            >
            <template #edit="{ row }">
              <vxe-select
                v-model="row.PARA_GROUP"
                clearable
                transfer
                @change="paraGroupChange(row, $event)">
                <vxe-option
                  v-for="item in paramGroupList"
                  :key="item.PARA_GROUP + '_' + item.PARA_TYPE"
                  :value="item.PARA_GROUP"
                  :label="item.PARA_GROUP + '(' + item.PARA_TYPE + ')'"
                ></vxe-option>
              </vxe-select>
            </template>
            </vxe-table-column>
            <vxe-table-column
              field="PARA_TYPE"
              :title="$t('tb_enum_id')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_ATTR"
              :title="$t('tb_menu_Parameterproperties')"
              min-width="80"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_UNITS"
              :title="$t('tb_menu_parameterunit')"
              min-width="80"
            ></vxe-table-column>
            <!--            <vxe-table-column field="RECIPE_VER" title="配方版本" :edit-render="{name: 'input'}"></vxe-table-column>-->
            <vxe-table-column
              field="UPDATE_USER"
              :title="$t('tb_menu_updateuser')"
              min-width="100"
              disabled
            ></vxe-table-column>
            <vxe-table-column
              field="UPDATE_TIME"
              :title="$t('tb_strip_sum_eventTime')"
              min-width="100"
              disabled
            ></vxe-table-column>
            <vxe-table-column
              :title="$t('a_action')"
              show-overflow
              align="center"
              fixed="right"
              min-width="150"
            >
              <template slot-scope="scope">
                <template v-if="$refs.xTable.isActiveByRow(scope.row)">
                  <vxe-button
                    status="success"
                    icon="fa fa-check"
                    @click="btnSave0(scope.row)"
                  ></vxe-button>
                  <vxe-button
                    status="danger"
                    icon="fa fa-remove"
                    @click="btnCancel(scope.row)"
                  ></vxe-button>
                </template>
                <template v-else>
                  <vxe-button
                    type="text"
                    icon="fa fa-pencil"
                    @click="btnEdit(scope.row)"
                  ></vxe-button>
               
                <vxe-button
                  type="text"
                  icon="fa fa-trash"
                  @click="btnDelete(scope.row)"
                ></vxe-button>
                <!-- <vxe-button
                  type="text"
                  icon="fa fa-eye"
                  @click="showEqpParam(scope.row)"
                ></vxe-button> -->
              </template>
              </template>
            </vxe-table-column>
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
        </el-row>
        <el-row>
          <!-- 右下表格 -->
          <vxe-table
            class="def-vxe-table"
            ref="xGrid"
            size="mini"
            :height="height3"
            align="center"
            @cell-dblclick="dbClick"
            border
            show-overflow
            :highlight-hover-row="true"
            style="cursor: pointer"
            :data="tableData3"
          >
            <vxe-table-column
              field="MODEL_ID"
              :title="$t('tb_addeqp_modelid')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_NAME"
              :title="$t('tb_menu_paraname')"
              :edit-render="{ name: 'input' }"
              width="250"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_ID"
              :title="$t('tb_menu_tx_paraid1')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_TYPE"
              :title="$t('tb_enum_id')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_GROUP"
              :title="$t('tb_menu_parametergroup')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_DESC"
              :title="$t('tb_menu_paradesc')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <!--<vxe-table-column field="PARA_ATTR"  :title="$t('tb_menu_Parameterproperties')"  :edit-render="{name: 'input'}"></vxe-table-column>-->
            <vxe-table-column
              field="PARA_MODE"
              :title="$t('tb_menu_paramode')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="PARA_UNITS"
              :title="$t('tb_menu_parameterunit')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="TARGET"
              :title="$t('param_card_para_target')"
              :edit-render="{ name: 'input' }"
            ></vxe-table-column>
            <vxe-table-column
              field="LOWER_LIMIT"
              :title="$t('tb_menu_lowerlimit')"
              :edit-render="{ name: '$input', props: { type: 'double' } }"
            ></vxe-table-column>
            <vxe-table-column
              field="UPPER_LIMIT"
              :title="$t('tb_menu_upperlimit')"
              :edit-render="{ name: '$input', props: { type: 'double' } }"
            ></vxe-table-column>
            <!--<vxe-table-column field="PRIORITY" title="优先级" :edit-render="{name: 'input'}"></vxe-table-column>-->
          </vxe-table>
          <vxe-pager
            :loading="loading"
            :current-page="tablePage3.currentPage"
            :page-size="tablePage3.pageSize"
            :total="tablePage3.totalResult"
            :layouts="[
              'PrevPage',
              'JumpNumber',
              'NextPage',
              'FullJump',
              'Sizes',
              'Total',
            ]"
            @page-change="handlePageChange3"
          >
          </vxe-pager>
        </el-row>
      </el-col>
    </el-row>
    <!-- 查看 -->
    <!-- <vxe-modal
      v-model="eqpParamModal"
      :title="$t('mu_param_management')"
      width="60%"
      min-width="1000"
      min-height="300"
      :loading="submitLoading"
      resize
      destroy-on-close
    >
      <template v-slot:default>
        <eqpParam
          @addEqpConfig="addEqpConfig"
          :eqpRowSelected="selectRow"
        ></eqpParam>
      </template>
    </vxe-modal> -->
    <!-- 导入失败  -->
    <vxe-modal
      v-model="error"
      :title="$t('tb_menu_Importfailed')"
      type="confirm"
      status="error"
      min-width="600px"
      width="auto"
      min-height="300px"
      style="color: red"
    >
      <template #default>
        <div
          v-for="(item, index) in errorText"
          style="font-size: 15px; color: #606266"
          :Key="index"
        >
          {{ item }}
        </div>
      </template>
    </vxe-modal>
    <!-- 新增 (批量添加)-->
    <vxe-modal
      ref="XModal"
      v-model="showInfo"
      :title="$t('btn_enum_insert')"
      width="700"
      resize
      destroy-on-close
    >
      <template v-slot>
        <vxe-form
          :data="formData"
          :rules="validRules"
          title-align="right"
          title-width="100"
        >
          <vxe-form-item
            :title="$t('tg_addeqp_base')"
            span="24"
            title-align="left"
            title-width="200px"
            :title-prefix="{ icon: 'fa fa-address-card-o' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_addeqp_modelid')"
            field="MODEL_ID"
            span="9"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_recipe_id')"
            field="RECIPE_ID"
            span="15"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_tx_paraid1')"
            field="PARA_ID"
            span="9"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_paraname')"
            field="PARA_NAME"
            span="15"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_parametergroup')"
            field="PARA_GROUP"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_recipe_download_prodType')"
            span="8"
            :item-render="{}"
          >
            <template>
              <prod-type
                ref="prodType"
                v-model="searchForm.PROD_TYPE"
                :placeholder="$t('tg_placeholder')"
                styleStr="width: 120px"
                clearable
              ></prod-type>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('tb_enum_id')"
            field="PARA_TYPE"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tg_addeqp_otherinfo')"
            span="24"
            title-align="left"
            title-width="200px"
            :title-prefix="{ icon: 'fa fa-address-card-o' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('param_card_para_mode')"
            field="PARA_MODE"
            span="8"
            :item-render="{}"
          >
            <template>
              <vxe-select v-model="formData.PARA_MODE" transfer>
                <vxe-option
                  v-for="item in paramModeSel"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                ></vxe-option>
              </vxe-select>
            </template>
          </vxe-form-item>
          <vxe-form-item
            :title="$t('frm_item_eqpId')"
            field="EQP_ID"
            span="8"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_Parameterproperties')"
            field="PARA_ATTR"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_parameterunit')"
            field="PARA_UNITS"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('param_card_para_target')"
            field="TARGET"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_lowerlimit')"
            field="LOWER_LIMIT"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_upperlimit')"
            field="UPPER_LIMIT"
            span="8"
            :item-render="{ name: 'input' }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_menu_updateuser')"
            field="UPDATE_USER"
            span="8"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item
            :title="$t('tb_strip_sum_eventTime')"
            field="UPDATE_TIME"
            span="8"
            :item-render="{ name: 'input', attrs: { disabled: true } }"
          ></vxe-form-item>
          <vxe-form-item align="center" span="24">
            <template v-slot>
              <vxe-button
                type="submit"
                status="primary"
                size="small"
                @click="btnSave()"
                >{{ $t("btn_save") }}</vxe-button
              >
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import eqpParam from "./eqpParam";
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";
import prodType from "@/component/select/prodType/prodType";

export default {
  name: "paramScale",
  data() {
    return {
      height1: window.innerHeight - 284 + "px",
      height2: (window.innerHeight - 102) * 0.5 - 115 + "px",
      height3: (window.innerHeight - 102) * 0.5 - 115 + "px",
      loading: false,
      fullscreen: false,
      submitLoading: false,
      eqpParamModal: false,
      eqpParamIdModal: false,
      error: false,
      showInfo: false,
      errorText: [],
      updataDataCount: undefined,
      eqpList: [{ id: "", value: "", label: "ALL" }],
      eqpTypeList: [],
      eqpModelList: [],
      prodTypeList: [],
      recipeIdList: [],
      eqpParamGroupList: [],
      paramModeSel: [
        { id: "Exact", value: "Exact", label: "Exact" },
        { id: "Range", value: "Range", label: "Range" },
        { id: "None", value: "None", label: "None" },
      ],
      tableData: [],
      tableData2: [],
      tableData3: [],
      selectRow: null,
      exportRowData: [],
      tablePage1: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      tablePage2: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      tablePage3: {
        currentPage: 1,
        pageSize: 15,
        totalResult: 0,
      },
      searchForm: {
        MODEL_ID: "",//设备型号
        EQP_TYPE: "",//设备工站
        EQP_ID: "",//设备编号
        PROD_TYPE: "",//产品类型
        RECIPE_ID: "",//配方编号
        PARA_GROUP: "",//参数组
        PARA_ID: "",//参数编号
      },
      validRules: {
        RECIPE_ID: [
          { required: true, message: this.$t("tb_recipe_id_cannot_empty") },
        ],
        MODEL_ID: [{ required: true, message: this.$t("tb_menu_ne_modelid") }],
        // PARA_ID: [
        //   {required: true, message: '参数编号是主键，不能为空！'}
        // ],
        PARA_GROUP: [
          { required: true, message: this.$t("tb_menu_ne_paragroup") },
        ],
        PARA_TYPE: [
          { required: true, message: this.$t("tb_menu_ne_paratype") },
        ],
        PROD_TYPE: [
          {
            required: true,
            message: this.$t("tb_menu_ne_prodtype")
          },
        ],
      },
      recipeId: "",
      formData: {
        MODEL_ID: "",
        RECIPE_ID: "",
        EQP_ID: "",
        PARA_ID: "",
        PARA_GROUP: "",
        PARA_TYPE: "",
        PROD_TYPE: "",
        PARA_MODE: "",
        PARA_NAME: "",
        PARA_ATTR: "",
        PARA_UNITS: "",
        TARGET: "",
        UPPER_LIMIT: "",
        LOWER_LIMIT: "",
        UPDATE_USER: "",
        UPDATE_TIME: "",
      },
      params: [],
      RecipeObj: null,
    };
  },
  components: {
    eqpParam: eqpParam,
    eqpType: eqpType,
    eqpModel: eqpModel,
    eqpId: eqpId,
    prodType: prodType,
  },
  created() {
    this.$nextTick(() => {
      const xTable = this.$refs.xTable;
      xTable.connect(this.$refs.xToolbar);
    });
    this.initComboProdType();
  },
  watch: {},
  methods: {
    //设备工站改变事件
    initComboEqpModel() {
      this.searchForm.MODEL_ID = undefined;
      this.$refs.eqpModel.initComboEqpModel(this.searchForm.EQP_TYPE);
    },
    //设备工站清空事件
    eqpTypeClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.searchForm.MODEL_ID = undefined;
      this.modelIdClear();
    },
    //设备型号改变事件
    modelIdChange() {
      this.initComboRecipeID(this.searchForm.MODEL_ID);
      this.$refs.eqpId.initComboEqpId(
        this.searchForm.EQP_TYPE,
        this.searchForm.MODEL_ID
      );
      this.getParamGroupList();
    },
    //设备型号清空
    modelIdClear() {
      this.$refs.eqpModel.eqpModelList = [];
      this.eqpParamList = [];
      this.searchForm.EQP_ID = undefined;
      this.searchForm.PARA_ID = undefined;
    },
    //获取产品型号
    initComboProdType() {
      this.$api.eqpManagement.getProdTypeList().then((res) => {
        this.prodTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
        this.searchForm.PROD_TYPE = "P";
      });
    },
    //获取配方编号
    initComboRecipeID(modelId) {
      if (!modelId) {
        return;
      }
      this.$api.eqpManagement.getRecipeIDData(modelId).then((res) => {
        this.recipeIdList = res.data.map((item) => {
          return {
            id: item.RECIPE_ID,
            value: item.RECIPE_ID,
            label: item.RECIPE_ID,
          };
        });
      });
    },
    //获取参数组查询列表
    getParamGroupList() {
      this.$api.eqpManagement
        .getEqpParamGroup(this.searchForm.EQP_TYPE, this.searchForm.MODEL_ID)
        .then((res) => {
          this.paramGroupList = res.data;
        });
    },
    //参数组改变事件
    paraGroupChange(selectedRow, selectedOption) {
      let selectedParamGroup = this.paramGroupList.find(
        (w) => w.PARA_GROUP == selectedOption.value
      );
      if (selectedParamGroup) {
        selectedRow.PARA_TYPE = selectedParamGroup.PARA_TYPE;
        //使用清除激活再重新设置激活行，不然参数类型文本框值不会显示
        this.$refs.xTable.clearActived();
        this.$refs.xTable.setActiveRow(selectedRow);
      }
    },
    checkImportData(importData) {
      let errorMsgArr = [];
      let okList = [];
      importData.forEach((item, index) => {
        let msg =
          item["RECIPE_ID"] +
          "-" +
          item["MODEL_ID"] +
          "-" +
          "ALL" +
          "-" +
          item["PROD_TYPE"] +
          "-" +
          item["PARA_ID"];
        if (!okList.includes(msg)) {
          okList.push(msg);
        } else {
          errorMsgArr.push(
            this.$t("tb_menu_tx_recipeid") +
            item["RECIPE_ID"] +
            this.$t("tb_tx_modelid") +
            item["MODEL_ID"] +
            this.$t("tb_tx_prodtype") +
            item["PROD_TYPE"] +
            this.$t("tb_menu_tx_paraid") +
            item["PARA_ID"] +
            this.$t("tb_menu_tx_repeated")
          );
        }
        if (this.findElem(this.params, "PARA_ID", item["PARA_ID"]) === -1) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
            (index + 2) +
            this.$t("tb_wafer_history_rowCt")
          );
          errorMsgArr.push(this.$t("tb_txt_para_maintained"));
        }
        if (!item["RECIPE_ID"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
            (index + 2) +
            this.$t("tb_wafer_history_rowCt")
          );
          errorMsgArr.push("配方编码错误，");
        }
        if (!item["MODEL_ID"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
            (index + 2) +
            this.$t("tb_wafer_history_rowCt")
          );
          errorMsgArr.push(this.$t("tb_menu_er_modelid"));
        }
        if ("P" != item["PROD_TYPE"] && "E" != item["PROD_TYPE"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
            (index + 2) +
            this.$t("tb_wafer_history_rowCt")
          );
          errorMsgArr.push(this.$t("tb_menu_er_prodtype"));
        }
        if (!item["PARA_ID"]) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
            (index + 2) +
            this.$t("tb_wafer_history_rowCt")
          );
          errorMsgArr.push(this.$t("tb_menu_er_paraid"));
        }
        if (
          "Exact" != item["PARA_MODE"] &&
          "Range" != item["PARA_MODE"] &&
          "None" != item["PARA_MODE"]
        ) {
          errorMsgArr.push(
            this.$t("tb_menu_tx_Number") +
            (index + 2) +
            this.$t("tb_wafer_history_rowCt")
          );
          errorMsgArr.push(this.$t("tb_menu_er_paramodel"));
        }
        if ("Exact" == item["PARA_MODE"]) {
          if (!item["TARGET"] && item["TARGET"] !== 0) {
            errorMsgArr.push(
              this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("tb_wafer_history_rowCt")
            );
            errorMsgArr.push(this.$t("tb_menu_er_paramodel1"));
          }
        } else if ("Range" == item["PARA_MODE"]) {
          let upperLimit =
            item["UPPER_LIMIT"] || item["UPPER_LIMIT"] === 0
              ? Number(item["UPPER_LIMIT"])
              : 0;
          let lowerLimit =
            item["LOWER_LIMIT"] || item["LOWER_LIMIT"] === 0
              ? Number(item["LOWER_LIMIT"])
              : 0;
          if (upperLimit <= lowerLimit) {
            errorMsgArr.push(
              this.$t("tb_menu_tx_Number") +
              (index + 2) +
              this.$t("tb_wafer_history_rowCt")
            );
            errorMsgArr.push(this.$t("tb_menu_er_limitmorethan"));
          }
        }
        if (item["RECIPE_VER"]) {
          const regInteger = /^(-|\+)?\d+$/;
          if (regInteger.test(item["RECIPE_VER"])) {
            errorMsgArr.push(
              this.$t("tb_menu_tx_Number") +
              (i + 2) +
              this.$t("tb_wafer_history_rowCt")
            );
            errorMsgArr.push(this.$t("tb_menu_er_recipeversion"));
          }
        }
      });
      return errorMsgArr.join();
    },
    //获取右上方表格数据
    getTable() {
      let recipeId =
        this.recipeId || this.searchForm.RECIPE_ID
          ? this.searchForm.RECIPE_ID
          : "";
      if (recipeId == "") {
        return;
      }

      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;

      this.selectRecipeParamSpec(recipeId).then((data) => {
        if (data == undefined) {
          this.tableData = [];
          this.tablePage1.totalResult = 0;
          this.loading = false;
        } else {
          this.exportRowData = data;
          console.log(this.exportRowData, "this.exportRowData")
          this.tableData = data.slice(pageStart, pageEnd);
          this.tablePage1.totalResult = data.length;
          this.loading = false;
        }
      });
    },
    //左侧表格 配方编号 发生改变事件
    currentChangeEvent({ row, columnIndex }) {
      if (columnIndex === 0) return;
      let recipeId = row.RECIPE_ID;
      this.searchForm.RECIPE_ID = row.RECIPE_ID;
      this.searchForm.EQP_ID = row.EQP_ID;
      this.recipeId = recipeId;
      this.tablePage1.currentPage = 1;
      let currentPage = this.tablePage1.currentPage;
      let pageSize = this.tablePage1.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.bindRecipeParam(this.searchForm.MODEL_ID);
      this.selectRecipeParamSpec(recipeId).then((data) => {
        this.exportRowData = data;
        //  console.log(this.exportRowData,"this.exportRowData")
        this.tableData = data.slice(pageStart, pageEnd);
        this.tablePage1.totalResult = data.length;
        this.loading = false;
      });
    },
    //根据左侧表格的配方编号获取右上方表格数据
    async selectRecipeParamSpec(recipeId) {
      let eqpType = this.searchForm.EQP_TYPE ?? "";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let prodType = this.searchForm.PROD_TYPE ?? "";
      let paramGroup = this.searchForm.PARA_GROUP ?? "";
      let paramId = this.searchForm.PARA_ID ?? "";

      if (!eqpType) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_eqptype"),
          status: "warning",
        });
        return;
      }
      if (!modelId) {
        this.$XModal.message({
          message: this.$t("tb_menu_cn_modelid"),
          status: "warning",
        });
        return;
      }
      if (this.recipeIdList && this.recipeIdList.length > 0) {
        if (!recipeId) {
          this.$XModal.message({
            message: this.$t("tb_menu_ne_recipeid"),
            status: "warning",
          });
          return;
        }
      }
      if (!prodType) {
        this.$XModal.message({
          message: this.$t("tb_must_select_prodtype"),
          status: "warning",
        });
        return;
      }
      var ret = await this.$api.eqpManagement.getAllEqpParamScaleInfo(
        eqpType,
        modelId,
        eqpId,
        prodType,
        recipeId,
        "",
        paramGroup,
        paramId
      );
      return ret.data;
    },
    // 获取右下方表格数据
    bindRecipeParam(modelId) {
      let currentPage = this.tablePage3.currentPage;
      let pageSize = this.tablePage3.pageSize;
      this.$api.eqpManagement
        .getRecipeParamData(modelId, currentPage, pageSize)
        .then((res) => {
          this.params = res.data.list;
          this.tableData3 = res.data.list;
          this.tablePage3.totalResult = res.data.count;
          this.loading = false;
        });
    },
    // 获取左侧表格数据
    bindRecipeID(modelId) {
      let currentPage = this.tablePage2.currentPage;
      let pageSize = this.tablePage2.pageSize;
      let pageStart = (currentPage - 1) * pageSize;
      let pageEnd = pageStart + pageSize;
      this.$api.eqpManagement.getRecipeIDData(modelId).then((res) => {
        this.tableData2 = res.data
          .map((item) => {
            return { RECIPE_ID: item.RECIPE_ID, EQP_ID: item.EQP_ID };
          })
          .slice(pageStart, pageEnd);
        this.tablePage2.totalResult = res.data.length;
        this.loading = false;
      });
    },
    // 右上表格
    handlePageChange1({ currentPage, pageSize }) {
      this.tablePage1.currentPage = currentPage;
      this.tablePage1.pageSize = pageSize;
      this.getTable(); //左上
    },
    // 左侧表格
    handlePageChange2({ currentPage, pageSize }) {
      this.tablePage2.currentPage = currentPage;
      this.tablePage2.pageSize = pageSize;
      this.bindRecipeID(this.searchForm.MODEL_ID ?? "");
    },
    // 右下表格
    handlePageChange3({ currentPage, pageSize }) {
      this.tablePage3.currentPage = currentPage;
      this.tablePage3.pageSize = pageSize;
      this.bindRecipeParam(this.searchForm.MODEL_ID ?? "");
    },
    //查询
    searchEvent() {
      if (!this.searchForm.EQP_TYPE) {
        this.$XModal.message({
          message: this.$t("rms_tip_equipment_station"),
          status: "warning",
        });
        return;
      }
      if (!this.searchForm.MODEL_ID) {
        this.$XModal.message({
          message: this.$t("please_choose_epq_num"),
          status: "warning",
        });
        return;
      }
      // 清除所有状态(手动清除表格所有条件，还原到初始状态)
      this.$refs.xTable.clearAll();
      let modelId = this.searchForm.MODEL_ID ?? "";
      this.bindRecipeID(modelId);
    },
    // resetEvent() {
    //   this.tableData = [];
    //   this.searchForm.EQP_TYPE = undefined;
    //   this.searchForm.EQP_ID = undefined;
    //   this.searchForm.PROD_TYPE = undefined;
    //   this.searchForm.RECIPE_ID = undefined;
    //   this.searchForm.PARA_GROUP = undefined;
    //   this.searchForm.PARA_ID = undefined;
    // },

    insertEvent() {
      //批量添加
      this.updataDataCount = "all";
      let modelId = this.searchForm.MODEL_ID ?? "";
      let eqpId = this.searchForm.EQP_ID ?? "";
      let recipeId = this.searchForm.RECIPE_ID ?? "";
      if (recipeId == "") {
        this.$XModal.message({
          message: this.$t("rms_tip_formula_number"),
          status: "warning",
        });
        return;
      }
      if (this.tableData3.length === 0) {
        this.$XModal.message({
          message: this.$t("tb_menu_no_templatedata"),//没有模板数据
          status: "warning",
        });
        return;
      }
      if (!eqpId) {
        this.$XModal.message({
          message: this.$t("tb_menu_nocho_eqpid"),//设备编号没有选择
          status: "warning",
        });
        return;
      }
      if (modelId !== this.tableData3[0]["MODEL_ID"]) {
        this.$XModal.message({
          message: this.$t("tb_menu_incon_eqpmodel"),
          status: "warning",
        });
        return;
      }
      let insertRow = {
        MODEL_ID: modelId,
        EQP_ID: eqpId,
        RECIPE_ID: recipeId,
        PROD_TYPE: "P",
        PARA_MODE: "None",
        PARA_UNITS: "",
        PARA_ID: "",
      };
      // this.btnEdit(insertRow);

      this.formData = {
        RECIPE_ID: insertRow.RECIPE_ID,
        PARA_NAME: insertRow.PARA_NAME,
        PARA_ID: insertRow.PARA_ID,
        TARGET: insertRow.TARGET,
        LOWER_LIMIT: insertRow.LOWER_LIMIT,
        UPPER_LIMIT: insertRow.UPPER_LIMIT,
        MODEL_ID: this.searchForm.MODEL_ID,
        EQP_ID: this.searchForm.EQP_ID,
        PROD_TYPE: insertRow.PROD_TYPE,
        PARA_GROUP: "ALL",
        PARA_TYPE: "ALL",
        PARA_ATTR: "ALL",
        PARA_MODE: insertRow.PARA_MODE,
        PARA_UNITS: insertRow.PARA_UNITS,
        UPDATE_USER: insertRow.UPDATE_USER,
        UPDATE_TIME: insertRow.UPDATE_TIME,
      };
      if (!this.updataDataCount) {
        this.updataDataCount = "one";
      }
      this.showInfo = true;
    },
    async importEvent(IsSupplement) {
      let $this = this;
      const el = await this.$refs.xTable.readFile({
        types: ["txt", "xls", "xlsx"],
      });
      let headerJson = {};

      $this.$refs.xTable.getColumns().map((v) => {
        headerJson[v["title"]] = v["property"];
        // headerJson[v['property']] = v['property']
      });
      let userId = this.$storage.user.get().user_id;

      import("@/commn/xlsx-import.js").then((excel) => {
        excel.import_sheet_to_json(
          el,
          headerJson,
          function handleResCallback(res) {
            if (!res || res.length == 0) {
              $this.$XModal.message({
                message: this.$t("tb_menu_noqu_data"),
                status: "warning",
              });
              return;
            }
            let importData = res.map((item) => {
              let obj = {};
              obj["RECIPE_ID"] = item["RECIPE_ID"] ?? "";
              obj["MODEL_ID"] = item["MODEL_ID"] ?? "";
              obj["EQP_ID"] = "ALL";
              obj["PROD_TYPE"] = item["PROD_TYPE"] ?? "";
              obj["PARA_ID"] = item["PARA_ID"] ?? "";
              obj["PARA_NAME"] = item["PARA_NAME"] ?? "";
              obj["PARA_MODE"] = item["PARA_MODE"] ?? "";
              obj["TARGET"] =
                item["TARGET"] || item["TARGET"] === 0 ? item["TARGET"] : "";
              obj["LOWER_LIMIT"] =
                item["LOWER_LIMIT"] || item["LOWER_LIMIT"] === 0
                  ? item["LOWER_LIMIT"]
                  : "";
              obj["UPPER_LIMIT"] =
                item["UPPER_LIMIT"] || item["UPPER_LIMIT"] === 0
                  ? item["UPPER_LIMIT"]
                  : "";
              obj["RECIPE_VER"] = item["RECIPE_VER"] ?? "";
              obj["PARA_GROUP"] = item["PARA_GROUP"] ?? "";
              obj["PARA_TYPE"] = item["PARA_TYPE"] ?? "";
              obj["PARA_ATTR"] = item["PARA_ATTR"] ?? "";
              obj["PARA_UNITS"] = item["PARA_UNITS"] ?? "";
              obj["UPDATE_USER"] = userId;
              // obj['UPDATE_TIME'] = '';
              return obj;
            });

            let throwErrorMsg = $this.checkImportData(importData);
            if (throwErrorMsg && throwErrorMsg.length > 0) {
              $this.$XModal.confirm({
                message: throwErrorMsg,
                status: "error",
              });
              return;
            }

            //view层
            //$this.tableData = $this.$utils.toArray(res)

            //server层
            $this.$api.eqpManagement
              .batchInsertRecipeParamSpec(IsSupplement, importData)
              .then((res) => {
                  if (!(res.data)) {
                  $this.errorText = res.data.split("\r\n");
                  $this.error = true;
                } else {
                  $this.$show.execSuccess();
                  $this.searchEvent();
                  $this.getTable();
                  // $this.selectRecipeParamSpec(recipeId);
                }
              })
              .catch(() => {
                $this.$XModal.message({
                  message: $this.$t("tb_menu_Importfailed"),
                  status: "warning",
                });
              });
          },
          function errorCallback(error) {
            $this.$XModal.message({
              message: error.message,
              status: "warning",
            });
            return;
          }
        );
      });
    },
    exportEvent() {
      import("@/commn/xlsx-export.js").then((excel) => {
        let list = [];
        let pos = 0;
        let namePos = 1;
        // console.log(this.recipeIdList);
        if (this.exportRowData.length === 0) {
          this.$message.warning(this.$t("tb_menu_noparameter"));//当前机型没有参数规格模板！
          return;
        }
        console.log(this.exportRowData);//exportRowData导出数据

        list = this.exportRowData.map((item) => {
          return item;
        });
        const xTable = this.$refs.xTable;
        let cols = {};
        xTable.getColumns().forEach((item) => {
          if (item["title"] != this.$t("a_action")) {
            cols[item["property"]] = item["title"];
          }
        });

        //此处有vue大坑，不能直接使用xlsx(this.getComputedData),必须先转一下
        let dataJson = JSON.parse(JSON.stringify(list));
        let colsJson = JSON.parse(JSON.stringify(cols));
        let modelId = this.searchForm.MODEL_ID ?? "";
        let time = new Date().Format("yyyy-MM-dd_hh_mm");
        let fileName =
          (modelId ? modelId : this.$t("tb_menu_exportdata")) +
          "_" +
          time +
          "_" +
          namePos;

        excel.export_json_to_excel({
          json: dataJson,
          fields: colsJson,
          fileName: fileName,
        });


        //置空导出列表
        this.exportRowData = [];
      });
    },
    // 如果有就返回
    findElem(arrayToSearch, attr, val) {
      for (var i = 0; i < arrayToSearch.length; i++) {
        if (arrayToSearch[i][attr] == val) {
          return i;
        }
      }
      return -1;
    },
    async btnSave() {
      console.log(this.formData);
      let row = this.formData;
      row["UPDATE_USER"] = this.$storage.user.get().user_id;
      if (
        row["PARA_ID"] != null ||
        row["PARA_ID"] != "" ||
        row["PARA_ID"] != undefined
      ) {
        //程序名不能为空
        if (!row["RECIPE_ID"]) {
          this.$XModal.message({
            message: this.$t("tb_menu_program_name"),
            status: "warning",
          });
          return;
        }
        if (this.updataDataCount === "all") {
          // let importData = this.$utils.toArray(this.params).map((item) => {
          let importData = this.params.map((item) => {
            let obj = {};
            obj["RECIPE_ID"] = row.RECIPE_ID;
            obj["MODEL_ID"] = item["MODEL_ID"] ?? "";
            obj["EQP_ID"] = row.EQP_ID;
            obj["PROD_TYPE"] = row.PROD_TYPE;
            obj["PARA_ID"] = item["PARA_ID"] ?? "";
            obj["PARA_NAME"] = item["PARA_NAME"] ?? "";
            obj["PARA_MODE"] = row.PARA_MODE;
            obj["TARGET"] =
              item["TARGET"] || item["TARGET"] === 0 ? item["TARGET"] : "";
            obj["LOWER_LIMIT"] =
              item["LOWER_LIMIT"] || item["LOWER_LIMIT"] === 0
                ? item["LOWER_LIMIT"]
                : "";
            obj["UPPER_LIMIT"] =
              item["UPPER_LIMIT"] || item["UPPER_LIMIT"] === 0
                ? item["UPPER_LIMIT"]
                : "";
            obj["RECIPE_VER"] = item["RECIPE_VER"] ?? "";
            obj["PARA_GROUP"] = item["PARA_GROUP"] ?? "";
            obj["PARA_TYPE"] = item["PARA_TYPE"] ?? "";
            obj["PARA_ATTR"] = item["PARA_ATTR"] ?? "";
            obj["PARA_UNITS"] = item["PARA_UNITS"] ?? "";
            obj["UPDATE_USER"] = row["UPDATE_USER"];
            return obj;
          });
          console.log(importData, "importData");

          let res = await this.$api.eqpManagement.batchInsertRecipeParamSpec(
            false,
            importData
          );

          if (res.data != "") {
            this.reload();
            this.$show.saveSuccess();
            this.showInfo = false;
            this.getTable();
            // this.searchEvent();
          } else {
            this.errorText = res.data.split("\r\n");
            console.log(this.errorText);
            this.error = true;
          }
        }
        this.updataDataCount = undefined;
        return;
      }

    },
    //           const errMap = await this.$refs.xTable.validate().catch(errMap => errMap)
    //           if (errMap) {
    //             this.$XModal.message({ status: 'error', message: '校验不通过！' })
    //           } else {
    //             this.$XModal.message({ status: 'success', message: '校验成功！' })
    //           }
    //         },
    async btnSave0(row) {
      //判断产品类型不能为空
      const errMap = await this.$refs.xTable
        .validate(row)
        .catch((errMap) => errMap);
      if (errMap) {
        return;
      }
      //当参数ID不为空时
      if (
        row["PARA_ID"] != null ||
        row["PARA_ID"] != "" ||
        row["PARA_ID"] != undefined
      ) {
        //程序名不能为空
        if (!row["RECIPE_ID"]) {
          this.$XModal.message({
            message: this.$t("tb_menu_program_name"),
            status: "warning",
          });
          return;
        }
        if (this.updataDataCount === "one") {
          const res = await this.$api.eqpManagement.saveOrUpdateEqpParamScale(
            row
          );
          if (res.data.includes("sucess") || res.data.includes("success")) {
            this.getTable();
            this.$show.openSuccess(res.data);
            this.showInfo = false;
          } else {
            this.$show.openFailed(res.data);
          }
          this.updataDataCount = undefined;
          return;
        }
        else if (this.updataDataCount === undefined) {
          if (this.findElem(this.params, "PARA_ID", row["PARA_ID"]) === -1) {
            this.$XModal.message({
              message: this.$t("tb_parameters_not"),
              status: "warning",
            });
            return;
          }
          let cellValue = row["PARA_MODE"];
          console.log(row);
          if (["Range"].includes(cellValue)) {
            if (!row["UPPER_LIMIT"]) {
              this.$XModal.message({
                message: this.$t("tb_menu_ne_upperlimit"),
                status: "warning",
              });
              return;
            }
            if (!row["LOWER_LIMIT"]) {
              this.$XModal.message({
                message: this.$t("tb_menu_ne_lowerlimit"),
                status: "warning",
              });
              return;
            }
            if (eval(row["UPPER_LIMIT"]) < eval(row["LOWER_LIMIT"])) {
              this.$XModal.message({
                message: this.$t("tb_menu_limit_beless"),
                status: "warning",
              });
              return;
            }
          } else if (["Exact"].includes(cellValue)) {
            if (!row["TARGET"]) {
              this.$XModal.message({
                message: this.$t("tb_validator_target"),
                status: "warning",
              });
              return;
            }
          } else if (["None"].includes(cellValue)) {
            this.$XModal.message({
              message: this.$t("tb_menu_cardcontrolcancel"),
              status: "warning",
            });
          } else {
            this.$XModal.message({
              message: this.$t("tb_menu_ne_cardcontrol"),
              status: "warning",
            });
          } if (!row["PROD_TYPE"]) {
            this.$XModal.message({
              message: this.$t("eqp_not_empty"),
              status: "warning",
            });
            return;
          }
          this.$api.eqpManagement
            .saveOrUpdateEqpParamScale(row)
            .then((res) => {
              this.reload();
              this.$show.saveSuccess();
              this.showInfo = false;
              this.searchEvent();
            })
            .catch((e) => {
              this.$show.savefailed();
              console.error(this.$t("a_save_failed"), e);
            });

        }
      }

    },

    btnEdit(row) {
      this.$refs.xTable.setActiveRow(row)
      // this.formData = {
      //   RECIPE_ID: row.RECIPE_ID,
      //   PARA_NAME: row.PARA_NAME,
      //   PARA_ID: row.PARA_ID,
      //   TARGET: row.TARGET,
      //   LOWER_LIMIT: row.LOWER_LIMIT,
      //   UPPER_LIMIT: row.UPPER_LIMIT,
      //   MODEL_ID: this.searchForm.MODEL_ID,
      //   EQP_ID: this.searchForm.EQP_ID,
      //   PROD_TYPE: row.PROD_TYPE,
      //   PARA_GROUP: "ALL",
      //   PARA_TYPE: "ALL",
      //   PARA_ATTR: "ALL",
      //   PARA_MODE: row.PARA_MODE,
      //   PARA_UNITS: row.PARA_UNITS,
      //   UPDATE_USER: row.UPDATE_USER,
      //   UPDATE_TIME: row.UPDATE_TIME,
      // };
      // if (!this.updataDataCount) {
      //   this.updataDataCount = "one";
      // }
      // this.showInfo = true;
    },
    btnCancel(row) {
      const tableData = this.$refs.xTable;
      tableData.clearActived().then(() => {
        // 还原行数据
        tableData.revertData(row);
      });
    },
    btnDelete(row) {
      this.$XModal.confirm(this.$t("tb_menu_enterdel")).then((type) => {
        if (type === "confirm") {
          let recipeId = row["RECIPE_ID"] ? row["RECIPE_ID"] : "";
          let modelId = row["MODEL_ID"] ? row["MODEL_ID"] : "";
          let eqpId = row["EQP_ID"] ? row["EQP_ID"] : "";
          let paramId = row["PARA_ID"] ? row["PARA_ID"] : "";
          let prodType = row["PROD_TYPE"] ? row["PROD_TYPE"] : "";
          let paraGroup = row["PARA_GROUP"] ? row["PARA_GROUP"] : "";
          let paraType = row["PARA_TYPE"] ? row["PARA_TYPE"] : "";
          if (
            !recipeId ||
            !modelId ||
            !eqpId ||
            !paramId ||
            !prodType ||
            !paraGroup ||
            !paraType
          ) {
            this.reload();
            return;
          }
          this.$api.eqpManagement
            .deleteParamScale(
              recipeId,
              modelId,
              eqpId,
              paramId,
              prodType,
              paraGroup,
              paraType
            )
            .then((res) => {
              this.getTable();
              this.$show.execSuccess();
            })
            .catch((e) => {
              this.$show.execfailed();
              console.error(this.$t("tb_menu_deletefaild"), e);
            });
        }
      });
    },
    showEqpParam(row) {
      row["EQP_TYPE"] = this.searchForm.EQP_TYPE;
      this.selectRow = row;
      this.eqpParamModal = true;
    },
    addEqpConfig() {
      this.$XModal.message({
        message: this.$t("tb_menu_selectrow"),
        status: "success",
      });
    },
    //刷新
    reload() {
      // 清除所有状态
      this.$refs.xTable.clearAll();
      return this.getTable();
    },
    //复制选择配方参数添加到配方对比参数列表
    dbClick({ row }) {
      if (this.searchForm.RECIPE_ID) {
        this.updataDataCount = "one";//插入一条
        let filterList = [];
        this.tableData.forEach((item) => {
          if (item.PARA_ID === row.PARA_ID) filterList.push(item);
        });
        if (filterList.length > 0) {
          this.$message({
            type: "warning",
            message: this.$t("tb_menu_ae_para"),
          });
          return;
        }
        const xTable = this.$refs.xTable;
        xTable.createRow({
          RECIPE_ID: this.recipeId,
          PARA_NAME: row.PARA_NAME,
          PARA_ID: row.PARA_ID,
          TARGET: row.TARGET,
          LOWER_LIMIT: row.LOWER_LIMIT,
          UPPER_LIMIT: row.UPPER_LIMIT,
          MODEL_ID: this.searchForm.MODEL_ID,
          EQP_ID: this.searchForm.EQP_ID,
          PROD_TYPE: "",
          PARA_GROUP: row.PARA_GROUP,//PARA_GROUP: "ALL",
          PARA_TYPE: row.PARA_TYPE,//PARA_TYPE: "ALL",
          PARA_ATTR: "ALL",//参数属性
          PARA_MODE: row.PARA_MODE,//参数模式
          PARA_UNITS: row.PARA_UNITS,//参数单位
          // UPDATE_USER:"",//更新用户
          // UPDATE_TIME:"",//更新时间
        }).then((newRow) => {
          // 插入到第一行
          this.tableData.unshift(newRow);
          xTable.syncData().then(() => xTable.setActiveRow(newRow));
        });
      } else {
        this.$message({
          type: "warning",
          message: this.$t("tb_must_select_recipeId"),//请选择左表配方编号
        });
        return;
      }
    },
    //全屏显示
    screen() {
      let element = document.documentElement;
      if (this.fullscreen) {
        if (document.exitFullscreen) {
          document.exitFullscreen();
        } else if (document.webkitCancelFullScreen) {
          document.webkitCancelFullScreen();
        } else if (document.mozCancelFullScreen) {
          document.mozCancelFullScreen();
        } else if (document.msExitFullscreen) {
          document.msExitFullscreen();
        }
      } else {
        if (element.requestFullscreen) {
          element.requestFullscreen();
        } else if (element.webkitRequestFullScreen) {
          element.webkitRequestFullScreen();
        } else if (element.mozRequestFullScreen) {
          element.mozRequestFullScreen();
        } else if (element.msRequestFullscreen) {
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen = !this.fullscreen;
    },
  },
};
</script>

<style scoped>
.vxe-form {
  background-color: transparent;
}

.content {
  font-size: 15px;
  color: #606266;
  /*font-family:"Helvetica Neue", Helvetica, "PingFang SC", "Hiragino Sans GB", "Microsoft YaHei", "微软雅黑", Arial, sans-serif;*/
}
</style>