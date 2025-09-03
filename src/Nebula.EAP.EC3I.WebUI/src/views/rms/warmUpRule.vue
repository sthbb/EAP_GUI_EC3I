<template>
  <el-container class="content">
    <!-- 规则设置 -->
    <el-header height="auto">
      <el-row style="background: #fff">
        <el-col :span="16">
          <vxe-form ref="searchForm" :data="searchForm">
            <vxe-form-item :title="$t('tb_menu_eqp')" field="EQP_ID">
              <template v-slot>
                <el-select style="width: 100%;" 
                  v-model="searchForm.EQP_ID" 
                  filterable 
                  :placeholder="$t('please_choose')">
                  <el-option v-for="item in eqpList" 
                    :key="item.EQP_ID" 
                    :label="item.EQP_ID" 
                    :value="item.EQP_ID">
                  </el-option>
                </el-select>
              </template>
            </vxe-form-item>
          </vxe-form>
        </el-col>
        <el-col :span="8">
          <vxe-toolbar custom ref="xToolbar" style="position:absolute;bottom:0;right:10px">
            <template v-slot:tools>
              <vxe-button icon="fa fa-search" @click="searchEvent">{{ $t("a_Query") }}</vxe-button>
              <vxe-button icon="fa fa-plus" @click="insertEvent">{{ $t("a_add") }}</vxe-button>
            </template>
          </vxe-toolbar>
        </el-col>
      </el-row>
    </el-header>

    <el-main>
      <vxe-table ref="xTable"
        border 
        show-header-overflow 
        show-overflow 
        highlight-hover-row 
        highlight-current-row       
        height="100%" 
        :align="'center'" 
        :data="tableData">
        <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60"></vxe-table-column>
        <vxe-table-column field="EQP_ID" :title="$t('tb_menu_eqp')"></vxe-table-column>
        <vxe-table-column field="CHAMBER_ID" title="Chamber"></vxe-table-column>
        <vxe-table-column field="RULE_ID" :title="$t('tb_menu_Rule')"></vxe-table-column>
        <vxe-table-column :title="$t('tb_menu_enable')" align="center">
          <template #default="{row}">
            <vxe-switch v-model="row.IS_ACTIVE" @change="changeStatus(row)"></vxe-switch>
          </template>
        </vxe-table-column>
        <vxe-table-column :title="$t('btn_action')" width="100">
          <template v-slot="{ row }">
            <vxe-button 
              type="text"
              status="danger" 
              icon="fa fa-trash"
              :title="$t('btn_del')" 
              @click="deleteEvent(row)">
            </vxe-button>
          </template>
        </vxe-table-column>
      </vxe-table>
    </el-main>

    <el-footer>
      <vxe-pager 
        style="background: #fff"
        :loading="loading" 
        :current-page="tablePage.currentPage" 
        :page-size="tablePage.pageSize" 
        :total="tablePage.totalResult" 
        :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"        
        @page-change="handlePageChange">
      </vxe-pager>
    </el-footer>

    <vxe-modal ref="myModal" 
        v-model="showModelEdit"
        type="confirm"
        width="450px" 
        height="360px"
        :title="$t('mu_warmUpRule')" 
        :esc-closable="true"
        :destroy-on-close="true"
        :showFooter="false">
      <template v-solt:default>
        <vxe-form style="padding-top: 3.5em;"
          ref="warmUpForm" 
          title-align="right" 
          title-width="100px" 
          label-width="100px" 
          :data="warmUpForm" 
          :rules="validRules"> 
          <vxe-form-item :title="$t('tb_menu_eqp')" field="EQP_ID">
            <vxe-select 
              v-model="warmUpForm.EQP_ID"
              :transfer="true" 
              :placeholder="$t('please_choose')" 
              @change="initComboChamberList">
              <vxe-option v-for="item in eqpList" 
                :key="item.EQP_ID" 
                :label="item.EQP_ID" 
                :value="item.EQP_ID">
              </vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item title="Chamber" field="CHAMBER_ID">
            <vxe-select 
              v-model="warmUpForm.CHAMBER_ID"
              :transfer="true" 
              :placeholder="$t('please_choose')">
              <vxe-option v-for="item in chamberList" 
                :key="item.CHAMBER_ID" 
                :label="item.CHAMBER_ID" 
                :value="item.CHAMBER_ID">
              </vxe-option>
            </vxe-select>
          </vxe-form-item>
          <vxe-form-item :title="$t('tb_menu_Rule')" field="RULE_ID">
            <template>
              <vxe-select 
                v-model="warmUpForm.RULE_ID" 
                :transfer="true" 
                :placeholder="$t('please_choose')" 
                placement="top">
                <vxe-option v-for="(item, index) in chRuleSpecList"
                  :key="index" 
                  :label="item.label" 
                  :value="item.value">
                </vxe-option>
              </vxe-select>
            </template> 
          </vxe-form-item>
        </vxe-form>
      </template>
      <template v-solt:footer>
				<el-row style="float: right;margin-top:15px;">
					<vxe-button @click="$refs.myModal.close()">{{ $t("tb_btn_cancel") }}</vxe-button>
					<vxe-button status="primary" @click="saveWarmUp">{{ $t("login_button_confirm") }}</vxe-button>
				</el-row>
			</template>
    </vxe-modal>
  </el-container>
</template>

<script>
export default {
  name: "warmUpRule",
  data() {
    return {
      loading: false,
      showModelEdit: false,
      eqpList: [],
      chamberList: [],
      chRuleSpecList: [],
      tableData: [],
      tablePage: {
        currentPage: 1,
        pageSize: this.GLOBAL.pageSize_global,
        totalResult: 0,
      },
      searchForm: {
        EQP_ID: '',
      },
      warmUpForm: {
        EQP_ID: '',
        CHAMBER_ID: '',
        CHAMBER_STATE: '',
        EVENT_TIME: '',
        RULE_ID: '',
      },
      validRules: {
        EQP_ID:[
          { required: true, message: this.$t("tb_menu_emp_eqpid"), trigger: "change"}
        ],
        CHAMBER_ID:[
          { required: true, message: this.$t("tb_validator_chamber_id"), trigger: "change"}
        ],
        RULE_ID:[
          { required: true, message: this.$t("tb_validator_chamber_rule"), trigger: "change"}
        ]
      }
    }
  },
  created() {
    this.$nextTick(() => {
      // 将表格和工具栏进行关联
      const xTable = this.$refs.xTable
      xTable.connect(this.$refs.xToolbar)

      //初始化下拉框
      this.initComboEqp()
      this.initComboChRuleSpec()

      //查询表单
      this.searchEvent()
    })    
  },
  methods: {
    initComboEqp() {
      this.$api.eqpManagement.GetAllEqp().then((res) => {
        this.eqpList = res.data
      })
    },
    initComboChRuleSpec() {
      this.$api.rms.initComboChRuleSpec(true,'').then((res) => {
        this.chRuleSpecList = res.data??[]
      })
    }, 
    async initComboChamberList({value}) {
      this.warmUpForm.CHAMBER_ID = ''
      let {data} = await this.$api.Recipe.GetChamberListByEqpId(value)
      this.chamberList = data.list??[]
    },
    getTable(currentPage, pageSize) {
      this.$api.rms.GetAllEqpCHRules(this.searchForm.EQP_ID, currentPage, pageSize).then((res) => {           
          if (res.data.isOk) {
            if (res.data && res.data.total == 0) {
              this.$show.not_find_data()
            } else {
              res.data.data.forEach((item) => {
                item.IS_ACTIVE = item.IS_ACTIVE == "true" ? true : false
              })
              this.tableData = res.data.data
              this.tablePage.totalResult = res.data.total
              this.$show.showMsg(res)
            }
          } else {
            this.tableData = []
            this.$show.openFailed(res)
          }
        })
    },
    handlePageChange({ currentPage, pageSize }) {
      this.tablePage.currentPage = currentPage
      this.tablePage.pageSize = pageSize
    },
    searchEvent() {
      this.tablePage.currentPage = 1
	    this.tablePage.pageSize = this.GLOBAL.pageSize_global

      // 清除所有状态
      this.$refs.xTable.clearAll()
      // 获取新数据      
      this.getTable(this.tablePage.currentPage, this.tablePage.pageSize)
    },
    async reload() {
      //重置查询条件后查询表单
		  this.searchForm.EQP_ID = ''      
      this.searchEvent()  
    },
    insertEvent() {      
      this.warmUpForm = {
        EQP_ID: '',
        CHAMBER_ID: '',
        CHAMBER_STATE: '',
        EVENT_TIME: '',
        RULE_ID: '',
      }
      this.showModelEdit = true
    },
    deleteEvent(row) {
      this.$confirm(this.$t("tb_menu_del_data")).then((type) => {
        //'您确定要删除该数据?'
        if (type === "confirm") {
          this.loading = true
          let param = {
            list: [
              {
                EQP_ID: row.EQP_ID,
                CHAMBER_ID: row.CHAMBER_ID,
                RULE_ID: row.RULE_ID,
              }
            ]
          }
          this.$api.rms.DeleteEqpCHRule(param)
            .then((res) => {              
              if (res.data.isOk) {
                this.$show.showMsg(res)
                this.reload()
              }
              this.loading = false
            })
            .catch(function(error) {
              console.log(error)
              this.$show.openFailed(error) 
              this.loading = false      
            })
        }
      })
    },
    async saveWarmUp() {
      const errMap = await this.$refs.warmUpForm.validate().catch((errMap) => errMap)
      if (errMap) {
        return;
      }
      this.$api.rms.CreateOrUpdateEqpCHRule(this.warmUpForm)
        .then((res) => {
            this.$show.showMsg(res)
            this.$refs.myModal.close()
            this.reload()
        })
        .catch((ex) => {
          this.$show.execfailed()
        })
    }, 
    changeStatus(row) {
      row.IS_ACTIVE = row.IS_ACTIVE == true ? 'true' : 'false'
      this.$api.rms.CreateOrUpdateEqpCHRule(row)
        .then((res) => {
          this.$show.showMsg(res)
          this.reload()
        })
        .catch((ex) => {
          this.$show.execfailed()
        })
    }
  }
}
</script>

<style lang="scss" scoped>
.my-dropdown2 {
  border-radius: 4px;
  border: 1px solid #dcdfe6;
  background-color: #fff;
}

.list-item2:hover {
  background-color: #f5f7fa;
}
.content {
  height: 100%;
}
.el-header, .el-main, .el-footer {
  padding: 0;
}
</style>
