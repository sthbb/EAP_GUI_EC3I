<template>
  <el-container>
		<el-header>
			<vxe-form ref="searchForm" :data="searchForm">
				<vxe-form-item :title="$t('tb_eqp_type_kind')" field="EQP_TYPE">
            <eqp-type 
                v-model="searchForm.EQP_TYPE" 
                :placeholder="$t('tg_placeholder')"
                clearable 
                disabled
                @change="eqpTypeChange">
            </eqp-type>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
            <eqp-model 
                ref="eqpModel" 
                v-model="searchForm.MODEL_ID" 
                :placeholder="$t('tg_placeholder')"
                clearable 
                @change="modelIdChange">
            </eqp-model>
        </vxe-form-item>
				<vxe-form-item :title="$t('tb_eqp_id')" field="EQP_ID">
            <eqp-id ref="eqpId" 
                v-model="searchForm.EQP_ID"
                :placeholder="$t('tg_placeholder')"
                clearable>
            </eqp-id>
        </vxe-form-item>
        <vxe-form-item :title="$t('tb_recipe_id')" field="RECIPE_ID">
					<template v-slot>
						<vxe-input style="width:120px;" v-model="searchForm.RECIPE_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
					</template>
				</vxe-form-item>
				<vxe-form-item>
					<template v-slot>
						<vxe-button icon="fa fa-search" status="primary" @click="searchEvent">{{$t('btn_query')}}</vxe-button>
					</template>
				</vxe-form-item>
			</vxe-form>
		</el-header>
		<el-main>
      <el-row style="background-color: #f8f8f9;">
        <el-col :span="10"><el-tag class="my-tag">程序名列表</el-tag></el-col>
        <el-col :span="14"><el-tag class="my-tag">参数模板</el-tag></el-col>
      </el-row>
      <el-row type="flex" :style="{height: `calc(100% - 35px)`}">
        <el-col :span="10">
          <vxe-grid ref="xGrid1"
              border
              resizable
              keep-source
              show-overflow="tooltip"
              highlight-current-row
              highlight-hover-row 
              auto-resize
              align="center"
              height="auto"
              :edit-rules="validRules"
              :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}" 
              :column-config="{minWidth:'100px'}"
              :proxy-config="gridProxy1"
              :pager-config="gridPage1"
              @cell-dblclick="dbClickEvent">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
            <vxe-table-column field="RECIPE_ID" :title="$t('tb_recipe_id')" width="200" :edit-render="{name: 'input', attrs: {type: 'text'}}"></vxe-table-column>
            <vxe-table-column field="PROD_TYPE" :title="$t('tb_prod_type')" width="80" :edit-render="{name: '$select', options: prodTypeList}"></vxe-table-column>
            <vxe-table-column field="MODEL_ID" :title="$t('tb_model_id')"></vxe-table-column>
            <vxe-table-column field="EQP_ID" :title="$t('tb_eqp_id')"></vxe-table-column>      
            <vxe-table-column field="RECIPE_VER" :title="$t('tb_recipe_ver')"></vxe-table-column>
            <!-- <vxe-table-column field="RECIPE_DATA" :title="$t('tb_recipe_data')"></vxe-table-column>
            <vxe-table-column field="RECIPE_STATE" :title="$t('tb_recipe_state')"></vxe-table-column>
            <vxe-table-column field="UPDATE_USER" :title="$t('tb_update_user')"></vxe-table-column> -->
            <vxe-table-column field="UPDATE_TIME" :title="$t('tb_update_time')" width="160"></vxe-table-column>
            <vxe-table-column :title="$t('tb_col_action')" width="140" fixed="right" align="center">
              <template #default="{ row, rowIndex }">
                <template v-if="$refs.xGrid1.isActiveByRow(row)">
                  <vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="updateLeftRowData(row, rowIndex)"></vxe-button>
                  <vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent('xGrid1',row)"></vxe-button>
                </template>
                <template v-else>
                  <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xGrid1.setActiveRow(row)"></vxe-button>                      
                </template>
              </template>
            </vxe-table-column>
          </vxe-grid>
        </el-col>
        <el-col :span="14">
          <vxe-grid  ref="xGrid2"
              border
              resizable
              keep-source
              highlight-current-row
              highlight-hover-row 
              auto-resize
              align="center"
              height="auto"
              :edit-rules="validRules2"
              :edit-config="{ trigger: 'manual', mode: 'row', showStatus: true, autoClear: false}" 
              :column-config="{minWidth:'100px'}"
              :proxy-config="gridProxy2"
              :pager-config="gridPage2">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
            <vxe-table-column field="PARA_ID" :title="$t('tb_PARAMETER_ID')"></vxe-table-column>
            <vxe-table-column field="PARA_GROUP" :title="$t('tb_PARAMETER_GROUP_ID')" width="120"></vxe-table-column>
            <vxe-table-column field="PARA_TYPE" :title="$t('tb_PARA_TYPE')"></vxe-table-column>
            <vxe-table-column field="PARA_NAME" :title="$t('tb_menu_paraname')"></vxe-table-column>
            <vxe-table-column field="TARGET" :title="$t('tb_PARAMETER_VALUE')" :edit-render="{name: '$input', props: {type: 'number'}}"></vxe-table-column>
            <vxe-table-column field="LOWER_LIMIT" :title="$t('tb_PARAMETER_MIN')"></vxe-table-column>
            <vxe-table-column field="UPPER_LIMIT" :title="$t('tb_PARAMETER_MAX')"></vxe-table-column>
            <vxe-table-column field="PARA_UNITS" :title="$t('tb_PARAMETER_UNITS')"></vxe-table-column>
            <vxe-table-column field="PARA_ATTR" :title="$t('tb_PARAMETER_ATTR')"></vxe-table-column>
            <vxe-table-column field="PARA_MODE" :title="$t('tb_menu_paramode')"></vxe-table-column>
            <vxe-table-column field="PRIORITY" :title="$t('tb_menu_priority')"></vxe-table-column>
            <vxe-table-column :title="$t('tb_col_action')" width="140" fixed="right" align="center">
              <template #default="{ row, rowIndex }">
                <template v-if="$refs.xGrid2.isActiveByRow(row)">
                  <vxe-button icon="fa fa-check" status="success" :title="$t('btn_save')" @click="convertWbRecipeDataToBinary(row, rowIndex)"></vxe-button>
                  <vxe-button icon="fa fa-remove" status="warning" :title="$t('btn_cancel')" @click="cancelRowEvent('xGrid2',row)"></vxe-button>
                </template>
                <template v-else>
                  <vxe-button type="text" icon="fa fa-pencil" :title="$t('btn_edit')" @click="$refs.xGrid2.setActiveRow(row)"></vxe-button>     
                  <!-- <vxe-button type="text" icon="fa fa-trash" :title="$t('btn_del')" status="danger" @click="delRowEvent(row)"></vxe-button>                  -->
                </template>
              </template>
            </vxe-table-column>
          </vxe-grid>
        </el-col>
      </el-row>			
		</el-main>
	</el-container>
</template>

<script>
import eqpType from "@/component/select/eqpType/index";
import eqpModel from "@/component/select/eqpModel/index";
import eqpId from "@/component/select/eqpId/index";

export default {
  name: "parseRecipe",
  components: {
      eqpType: eqpType,
      eqpModel: eqpModel,
      eqpId: eqpId,
  },
  data(){
      return {
        eqpTypeList: [],
        eqpModelList: [],      
        prodTypeList: [],
        gridData1: [],
        gridPage1: {
          currentPage: 1,
          pageSize: 15,
          total: 0,
          align: 'right',
          pageSizes: [10, 15, 20, 50, 100],
          layouts: ['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']
        },
        gridProxy1: {
          props: {
            result: 'data.List',
            total: 'data.RecordsTotal',
            message: 'data.Msg'
          },
          ajax: {
            query: ({ page }) => {
              let eqpType = this.searchForm.EQP_TYPE??''
              let modelId = this.searchForm.MODEL_ID??''
              let eqpId = this.searchForm.EQP_ID??''
              let recipeId = this.searchForm.RECIPE_ID??''
              return this.$api.ppc.getWBRecipeNameList(
                eqpType, modelId, eqpId, recipeId, page.currentPage, page.pageSize)
            }
          }
        },
        gridData2: [],
        gridPage2: {
          currentPage: 1,
          pageSize: 15,
          total: 0,
          align: 'right',
          pageSizes: [10, 15, 20, 50, 100],
          layouts: ['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']
        },
        gridProxy2: {
          props: {
            result: 'result',
            total: 'total',
            message: false
          },
          ajax: {
            query: ({ page }) => {
              let currentPage = page.currentPage
              let pageSize = page.pageSize
              let pageStart = ( currentPage - 1 ) * pageSize
              let pageEnd = pageStart + pageSize              
              return new Promise(resolve => {
                if(this.gridData2.length == 0){
                  this.$show.not_find_data()
                }
                resolve({
                  'result': this.gridData2.slice(pageStart, pageEnd),
                  'total': this.gridData2.length
                })
              })
            }
          }
        },
        searchForm: {        
          EQP_TYPE: 'WireBond',
          MODEL_ID: '',
          EQP_ID: '',
          RECIPE_ID: ''
        },
        validRules: {
          RECIPE_ID: [
            { required: true, message: this.$t("tb_validator_recipe_id") }
          ],
          PROD_TYPE: [
            { required: true, message: this.$t("tb_validator_prod_type") }
          ]
        },
        validRules2: {
          PARAMETER_NAME: [
            { required: true, message: this.$t("tb_validator_parameter_name") }
          ],
          PARAMETER_TYPE: [
            { required: true, message: this.$t("tb_validator_parameter_type") }
          ]
        }
      }
  },
  created() {
    this.$nextTick(() => {
      //初始化下拉框
      this.eqpTypeChange()
      this.initComboProdType()
    })
  },
  methods: {
    initComboProdType() {
      this.$api.eqpManagement.getProdTypeList().then((res) => {
        this.prodTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          }
        })
      })
    },
    eqpTypeChange() {
        this.searchForm.MODEL_ID = undefined;
        this.searchForm.EQP_ID = undefined;
        this.$refs.eqpId.eqpIdList = [];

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
    searchEvent(){
      this.$refs.xGrid1.commitProxy('reload')
    },
    cancelRowEvent(gridName,row) {
      const xTable = this.$refs[gridName];
      xTable.clearActived().then(() => {
          // 还原行数据
          xTable.revertData(row);
      });
    },
    async updateLeftRowData(row, rowIndex){
      const errMap = await this.$refs.xGrid1.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      } 
      const newData = Object.assign({},row) 
      this.$refs.xGrid1.revertData(row,'RECIPE_ID')
      this.$refs.xGrid1.revertData(row,'PROD_TYPE') 
      const oldData = Object.assign({},row) 

      this.$refs.xGrid1.clearActived().then(()=>{
        this.$api.ppc.updateWbRecipeName(oldData, newData)
        .then((res) => {
          if(!res.data.IsOk){            
            this.$show.openWarning(res.data.Msg)
            return;
          }
          this.searchEvent()
          this.$show.saveSuccess()
        })
        .catch((e) => {
          this.$show.savefailed()
        })
      })		
    },
    async convertWbRecipeDataToBinary(row, rowIndex){
      const errMap = await this.$refs.xGrid2.validate(row).catch((errMap) => errMap)
      if (errMap) {
        return;
      }  
      this.$refs.xGrid2.clearActived().then(()=>{
        this.$api.ppc.convertWbRecipeDataToBinary(row)
        .then((res) => {
          if(!res.data.IsOk){
            this.$show.openWarning(res.data.Msg)
            return;
          }
          this.$show.saveSuccess()
        })
        .catch((e) => {
          this.$show.savefailed()
        })
      })		
    },
    delRowEvent(row){
      this.$refs.gridData1.remove(row)
      // this.$api.ppc.delPPCConfig(row.EQP_ID)
      //   .then(() => { 
      //     this.$show.execSuccess()
      //   })
      //   .catch((e) => {
      //     this.$show.execfailed()
      //   })
    }, 
    dbClickEvent({ row }){	 
      this.$api.ppc.parseWbRecipeData(row.RECIPE_ID,
                                      row.EQP_ID,
                                      row.MODEL_ID,
                                      row.PROD_TYPE,
                                      row.RECIPE_VER)
        .then((res) => {
          if(!res.data.IsOk){    
            this.$show.openWarning(res.data.Msg)
            return;
          }
          this.gridData2 = res.data.List
          // 触发查询
          this.$refs.xGrid2.commitProxy('query') 
        })
    }
  }
}
</script>

<style lang="scss" scoped>
.el-header,.el-footer {
  padding: 0;
  height: max-content !important;
}
.el-main{
  padding: 0;
  height: 100% !important;
}

.my-tag{
    height: 35px;
    line-height: 35px;
    font-size: 1em;
    // margin-top: 10px;
}
</style>