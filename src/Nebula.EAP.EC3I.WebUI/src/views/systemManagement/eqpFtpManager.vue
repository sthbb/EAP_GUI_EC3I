<template>
    <el-container class="content">
      <!-- FTP管理 -->
      <el-header height="auto">
        <el-row style="background: #fff">
        <el-col :span="18">
          <vxe-form
            ref="searchForm"
            :data="searchForm"
          >
            <vxe-form-item :title="$t('ftp_id')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ftpId"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('ftp_name')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ftpName"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_ip')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.ip"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('USER_NAME_Label')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.userName"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('path')">
              <template v-slot>
                <vxe-input
                  v-model="searchForm.path"
                  :placeholder="$t('tg_placeholder_input')"
                ></vxe-input>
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
              <vxe-button @click="resetEvent" icon="fa fa-repeat" square
                >{{$t('btn_reset')}}</vxe-button
              >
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
        :highlight-hover-row="true"
        keep-source
        align="center"
        ref="xTable"
        :height="tableHeight"
        :data="tableData"
      >
        <vxe-table-column
          type="seq"
          :title="$t('tb_menu_index')"
          width="60"
          align="center"
          fixed="left"
        ></vxe-table-column>
        <vxe-table-column field="FtpId" :title="$t('ftp_id')" width="200">
        </vxe-table-column>
        <vxe-table-column
          field="FtpName"
          :title="$t('ftp_name')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="Device"
          :title="$t('device')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="Ip"
          :title="$t('tb_addeqp_ip')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="Port"
          :title="$t('tb_addeqp_port')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="UserName"
          :title="$t('USER_NAME_Label')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="Password"
          :title="$t('PASSWORD_Label')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="Path"
          :title="$t('path')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="BackPath"
          :title="$t('back_path')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="FtpDesc"
          :title="$t('ftp_desc')"
          width="600"
        ></vxe-table-column>
        <vxe-table-column
          field="CreateTime"
          :title="$t('tb_create_time')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          field="CreateUser"
          :title="$t('create_user')"
          width="200"
        ></vxe-table-column>
        <vxe-table-column
          :title="$t('a_action')"
          fixed="right"
          width="120"
          show-overflow
          align="center"
        >
          <template slot-scope="scope">
            <template>
              <vxe-button
                type="text"
                icon="fa fa-gears"
                @click="btnEdit(scope.row)"
              ></vxe-button>
            </template>
          </template>
        </vxe-table-column>
      </vxe-table>
        <vxe-modal v-model="showEdit"
                   :title="editTitle" 
                   width="800" 
                   min-width="600" 
                   height="500" 
                   :loading="submitLoading" 
                   resize destroy-on-close
                   @show="getFtpEqps">
            <template v-slot>
              <el-container>
                <el-main>
                  <el-row>
                    <el-col :span="24" style="text-align:center;">
                        <eqp-tree
                            ref="eqpTree"
                            nodeKeyId="Id"
                            :defaultProps="defaultProps"
                        ></eqp-tree>
                    </el-col>
                </el-row>
                </el-main>
                <el-footer>
                  <el-row>
                    <el-col :span="24" style="text-align:center;">
                        <vxe-button @click="saveEqpFtpConfig" status="primary" icon="fa fa-save" square>{{
                            $t("btn_save")
                        }}</vxe-button>
                    </el-col>
                </el-row>
                </el-footer>
              </el-container>
            </template>
        </vxe-modal>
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
  </template>
  
  <script>
  import eqpTree from '@/component/eqpTree/index'
  export default {
    components:{
        eqpTree
    },
    name: "switchManager",
    data() {
      return {
        tableHeight: "100%",
        loading: false,
        submitLoading: false,
        showEdit:false,
        editTitle:undefined,
        tableData: [],
        tablePage1: {
          currentPage: 1,
          pageSize: this.GLOBAL.pageSize_global,
          totalResult: 0,
        },
        searchForm: {
          ftpId: undefined,      //FTP编号
          ftpName: undefined,    //FTP名称
          ip:undefined,          //IP
          userName:undefined,    //用户名
          path:undefined,        //路径
        },
        saveData:{
          ftpId:undefined,
          eqpIds:[],
        },
        chosenEqps:[],
        defaultProps: {
          children: 'Children',
          label: 'Label'
        }
      };
    },
    created() {
      this.$nextTick(() => {
        this.$refs.xTable.connect(this.$refs.xToolbar)
      })
      
    },
    methods: {
      getTable() {
        let currentPage = this.tablePage1.currentPage;
        let pageSize = this.tablePage1.pageSize;
        let pageStart = (currentPage - 1) * pageSize;
        let pageEnd = pageStart + pageSize;
  
        this.$api.systemManagement
          .getFtpConfigs(this.searchForm)
          .then((res) => {
            let data=res.data;
            let dataLength=res.data.length;
            if (data&&dataLength > 0) {
              this.$show.openSuccess(this.$t("alert_querySuccess"));
            } else if (dataLength == 0) {
              this.$show.not_find_data();
            }
            this.tableData = data.slice(pageStart,pageEnd);
            this.tablePage1.totalResult = this.$utils.toArray(res.data).length;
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
      resetEvent() {
        //this.$refs.searchForm.resetFields();
        this.searchForm={
          ftpId: undefined,      //FTP编号
          ftpName: undefined,    //FTP名称
          ip:undefined,          //IP
          userName:undefined,    //用户名
          path:undefined,        //路径
        }
      },
      btnEdit(row) {
        this.showEdit=true;
        this.saveData.ftpId=row.FtpId;
        this.editTitle=row.FtpId+'——'+this.$t('eqp_bind');
      },
      //保存设备FTP配置
      saveEqpFtpConfig(){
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
        this.saveData.eqpIds=[];
        checkedNodes=checkedNodes.filter(w=>w.Level==3);
        console.log(checkedNodes);
        this.saveData.eqpIds=checkedNodes.map(m=>m.Id);
        this.$api.systemManagement
        .saveEqpFtpConfig(this.saveData)
        .then(res=>{
          if(res.data)
          {
            this.saveData.eqpIds=[];
            this.$show.saveSuccess();
            this.showEdit=false;
            return;
          }
          this.$show.savefailed();
        }).catch((e) => {
              this.$show.savefailed();
              console.error(this.$t('a_save_failed'), e);
            });
      },
      //获取已绑定指定FTP的设备
      getFtpEqps()
      {
        this.$api.systemManagement
        .getFtpEqps(this.saveData.ftpId)
        .then(res=>{
          if(res.data)
          {
            //设置选中节点
            this.$refs.eqpTree.setCheckedKeys(res.data);
            return;
          }
          this.$show.savefailed();
        }).catch((e) => {
              this.$show.savefailed();
              console.error(this.$t('tb_menu_datafail'), e);
            });
      }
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
  