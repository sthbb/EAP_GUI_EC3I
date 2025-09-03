<template>
    <el-container class="content" style="background: #fff">
      <el-main style="border-bottom:1px solid #e8eaec;">
        <el-container>
          <!---->
        <el-aside width="75%">
            <el-container>
                <el-header height="67px">
                    <el-row>
                    <el-col :span="18">
                    <vxe-form
                        ref="searchForm"
                        :data="searchForm"
                    >
                        <vxe-form-item :title="$t('tb_GROUP_ID')">
                        <template v-slot>
                          <vxe-select
                            v-model="searchForm.userGroupId"
                            :placeholder="$t('please_choose')"
                            clearable
                          >
                            <vxe-option v-for="(item, index) in userGroupDatas"
                            :key="index"
                            :value="item.value"
                            :label="item.label"></vxe-option>
                          </vxe-select>
                        </template>
                        </vxe-form-item>
                    </vxe-form>
                    </el-col>
                    <el-col :span="6">
                    <vxe-toolbar
                        ref="xToolbar"
                        style="position: absolute;bottom: 0;right: 10px;"
                    >
                        <template v-slot:tools>
                        <vxe-button @click="searchEvent" icon="fa fa-search" square>{{
                            $t("a_Query")
                        }}</vxe-button>
                        </template>
                    </vxe-toolbar>
                    </el-col>
                </el-row>
                </el-header>
                
                <el-main>
                    <vxe-table
                    class="def-vxe-table"
                    border
                    resizable
                    :highlight-current-row="true"
                    :highlight-hover-row="true"
                    keep-source
                    align="center"
                    ref="xTable"
                    :height="tableHeight"
                    :data="tableData"
                    :row-config="{isCurrent: true, isHover: true}"
                    @current-change="currentChangeEvent"
                >
                    <vxe-table-column
                    type="seq"
                    :title="$t('tb_menu_index')"
                    width="60"
                    align="center"
                    fixed="left"
                    ></vxe-table-column>
                    <vxe-table-column field="FAC_ID" :title="$t('tg_fac_id')" width="200">
                    </vxe-table-column>
                    <vxe-table-column
                    field="DEPT_ID"
                    :title="$t('DEPT_ID_Label')"
                    ></vxe-table-column>
                    <vxe-table-column
                    field="USER_ID"
                    :title="$t('USER_ID_Label')"
                    ></vxe-table-column>
                    <vxe-table-column
                    field="USER_NAME"
                    :title="$t('USER_NAME_Label')"
                    ></vxe-table-column>
                    <vxe-table-column
                    field="GROUP_ID"
                    :title="$t('tb_GROUP_ID')"
                    ></vxe-table-column>
                </vxe-table>
                </el-main>
                
                <el-footer>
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
                    style="background: #fff"
                    @page-change="handlePageChange1"
                >
                </vxe-pager>
                </el-footer>
            </el-container>
        </el-aside>
        <el-main>
            <el-container>
              <el-header height="67px">
                <vxe-form>
                    <div style="display:flex;justify-content:space-between;">
                    <div>
                      <vxe-form-item>
                        <vxe-select
                          v-model="saveData.configType"
                          :placeholder="$t('tg_placeholder')"
                          @change="getCheckedEqp"
                        >
                          <vxe-option 
                          value="ByOFF"
                          :label="$t('ByOFF')"></vxe-option>
                          <vxe-option 
                          value="Job"
                          label="Job"></vxe-option>
                        </vxe-select>
                      </vxe-form-item>
                    </div>
                    <div>
                      <vxe-form-item>
                        <vxe-button @click="getCheckedEqp" icon="fa fa-refresh" square>{{
                              $t("refresh")
                          }}</vxe-button>
                      </vxe-form-item>
                    </div>
                  </div>
                </vxe-form>
              </el-header>
              <el-main style="border-left:1px solid #e8eaec;border-top:1px solid #e8eaec;">
                  <eqp-tree
                    ref="eqpTree"
                    nodeKeyId="Id"
                    :defaultProps="defaultProps"
                  ></eqp-tree>
              </el-main>
            </el-container>
            
            
        </el-main>
        </el-container>
      </el-main>
      <el-footer>

      </el-footer>
        
        <el-footer style="text-align:center;">
          <vxe-button @click="saveUserEqpConfig" status="primary" icon="fa fa-save" square>{{
              $t("btn_save")
          }}</vxe-button>
        </el-footer>
    </el-container>
  </template>
  
  <script>
  import eqpTree from '@/component/eqpTree/index'
  export default {
    name: "userEqpConfig",
    components:{
      eqpTree
    },
    data() {
      return {
        tableHeight: "100%",
        loading: false,
        submitLoading: false,
        tableData: [],
        editable: true,
        tablePage1: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0,
        },
        userGroupDatas:[],           //用户组数据
        searchForm: {
          userGroupId: undefined,      //用户组编号
        },
        saveData:{
          userId:undefined,           //选择的用户
          configType:'ByOFF',        //选择的配置类型
          eqpInfos:[],                  //选择的设备
        },
        historyCheckedEqpIds:[],             //历史选择的设备
        defaultProps: {
          children: 'Children',
          label: 'Label'
        }
      };
    },
    created() {
      this.getUserGroupData();
      this.getTable();
      this.$nextTick(() => {
        this.$refs.xTable.connect(this.$refs.xToolbar);
        
      })
      
    },
    methods: {
      //获取用户组选项数据
      getUserGroupData(){
        this.$api.systemManagement.getUserGroupOptions().then(res=>{
          this.userGroupDatas=res.data;
        });
      },
      getTable() {
        let currentPage = this.tablePage1.currentPage;
        let pageSize = this.tablePage1.pageSize;
        this.$api.systemManagement
          .getAllUserPage({userGroupId:this.searchForm.userGroupId,currentPage:currentPage,pageSize:pageSize})
          .then((res) => {
            this.tableData = res.data;
            if(this.tableData.length>0)
            {
              this.tablePage1.totalResult=this.tableData[0].TOTAL;
            }
            this.loading = false;
          });
      },
      handlePageChange1({ currentPage, pageSize }) {
        this.tablePage1.currentPage = currentPage;
        this.tablePage1.pageSize = pageSize;
        this.getTable();
      },
      searchEvent() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        // 获取新数据
        this.getTable();
      },
      //获取已选择的设备
      getCheckedEqp()
      {
          this.$api.systemManagement.getCheckedEqp(this.saveData.userId,this.saveData.configType)
          .then(res=>{
            //设置选中节点
            this.$refs.eqpTree.setCheckedKeys(res.data);
          });
      },
      //保存人员配置
      saveUserEqpConfig(){
        if(!this.saveData.userId)
        {
            this.$notify({
                          type: "warning",
                          message: this.$t('please_choose_user'),
                        });
            return;
        }
        //获取选中节点
        let checkedNodes=this.$refs.eqpTree.getCheckedNodes();
        if(!checkedNodes||checkedNodes.length==0)
        {
          this.$notify({
                          type: "warning",
                          message: this.$t('please_choose_eqp'),
                        });
            return;
        }
        this.saveData.eqpInfos=[];
        checkedNodes=checkedNodes.filter(w=>w.Level==3);
        checkedNodes.forEach(n=>{
            let eqpTypeAndModelId=n.Remark.split(',');
            this.saveData.eqpInfos.push({
              eqpType:eqpTypeAndModelId[0],
              modelId:eqpTypeAndModelId[1],
              eqpId:n.Id
            });
          });
        this.$api.systemManagement
        .saveUserEqpConfig(this.saveData)
        .then(res=>{
          if(res.data)
          {
            this.saveData.eqpInfos=[];
            this.$show.saveSuccess();
            return;
          }
          this.$show.savefailed();
        }).catch((e) => {
              this.$show.savefailed();
              console.error(this.$t('a_save_failed'), e);
            });
      },
      //当前行改变事件
      currentChangeEvent ({ row }) {
        this.saveData.userId=row.USER_ID;
        this.getCheckedEqp();
      },
      reload() {
        // 清除所有状态
        this.$refs.xTable.clearAll();
        return this.getTable();
      },
    },
  };
  </script>
  
  <style scoped lang="scss">
  .content {
    height: 100%;
  }
  .el-header, .el-main, .el-footer {
    padding: 0;
  }
  </style>
  