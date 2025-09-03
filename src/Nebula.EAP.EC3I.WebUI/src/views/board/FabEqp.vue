<!--FAB主界面-->
<template  >
    <el-row>
        <el-col :span="3">
            <el-tree
                :style="{'height': treeHeight + 'px','background-color':'white','border':'0.5px solid #E2D8CF','border-radius':'3px','margin-right':'2px','overflow-y':'auto'}"
                :props="defaultProps"
                :data="eqpList"
                @node-click="handleNodeClick">
            </el-tree>
        </el-col>
        <el-col :span="21" style="height:100%">
            <div class="row-1-info">
                <div style="float:left;width:70%">
                        <div class="EqpInfo marginTop-6">{{EqpData.EQP_ID}}</div>
                         {{$t('tb_control_state')}}    
                        <input class="width-200 marginTop-6;" :style="{'color': EqpData.CONTROL_STATE =='REMOTE'?'blue':'red','margin-top': '6px'}" v-model="EqpData.CONTROL_STATE">
                </div>
                <div style="float:right">
                    {{$t('tb_menu_user')}} <input class="width-200 marginTop-6">&#12288;
                    <button class="marginTop-6" style="margin-right:10px;" @click="logInOrOut">{{$t('tb_menu_Signin')}}</button> 
                </div>
            </div>
            <div class="row-2-info" >
                <LPComponent v-for="lp in EqpData.CARRIER_LIST" :key="lp.PORT_NO" style="margin:2px;" :CarrierInfo="lp"></LPComponent> 
            </div>
            
            <div class="row-3-info">
                <div class="title-info">{{$t('tb_menu_articlesbeingprocessed')}}</div>
                <div >
                    <vxe-table
                    size="mini"
                    height="180px" 
                    row-key
                    border header-align="center" 
                    :data="EqpData.LOT_LIST"
                    show-overflow 
                    show-header-overflow 
                    show-footer-overflow
                    resizable>
                        <vxe-table-column title="ProcessJob ID" field="PRJOB_ID" width="250"></vxe-table-column>
                        <vxe-table-column title="Lot ID" field="LOT_ID" width="150"></vxe-table-column>
                        <vxe-table-column title="Carrier ID" field="CARRIER_ID" width="150"></vxe-table-column>
                        <vxe-table-column :title="$t('tb_menu_Qty')" field="COUNT" align="center" width="60"></vxe-table-column>
                        <vxe-table-column :title="$t('tb_menu_ProgramName')" field="RECIPE_ID" width="300"></vxe-table-column>
                        <vxe-table-column :title="$t('tb_menu_Jobintime')" field="JOB_IN" width="250"></vxe-table-column>
                        <vxe-table-column :title="$t('tb_menu_alarmstate')" field="STATUS" align="center" width="180"></vxe-table-column>
                        <!-- <vxe-table-column :title="$t('btn_action')" width="80" align="center">
                          <vxe-button icon="fa fa-trash" type="text" status="danger" ></vxe-button>
                        </vxe-table-column> -->
                    </vxe-table>
                </div>
            </div>

            <div class="row-4-info">
                <div class="title-info">{{$t('tb_menu_real-timeinformation')}}</div>
                <!-- <vxe-textarea resize="none" style="height:100px;width:100%"></vxe-textarea> -->
                <div class="log-info" :style="logHeight">
                    <ul v-for="(item,index) in realTimeData" :key="index" >
                        <template v-if="item.LogLevel==2">
                            <li class="realInfo" style="color:blue;">{{item.OccurredTime}}:&nbsp;<span>{{item.LogLevel}}</span>-{{item.ID}}&nbsp;{{item.Message}}</li>
                        </template>
                        <template v-else-if="item.LogLevel>=3">
                            <li class="realInfo" style="color:red;">{{item.OccurredTime}}:&nbsp;<span>{{item.LogLevel}}</span>-{{item.ID}}&nbsp;{{item.Message}}</li>
                        </template>
                        <template v-else>
                            <li class="realInfo">{{item.OccurredTime}}:&nbsp;<span>{{item.LogLevel}}</span>-{{item.ID}}&nbsp;{{item.Message}}</li>
                        </template>
                    </ul>
                </div>
            </div>
            <vxe-modal v-model="modelShow"  :title="$t('tb_menu_Signin')" width="400" height="240" type="confirm" :showFooter="true">
                <vxe-form :data="loginData">
                    <vxe-form-item span="24" :title="$t('tb_menu_user')" title-align="right" title-width="5em">
                        <vxe-input v-model="loginData.userName"></vxe-input>
                    </vxe-form-item>
                    <vxe-form-item span="24" :title="$t('tb_rbtmfg_pwd')" title-align="right" title-width="5em">
                        <vxe-input v-model="loginData.password"></vxe-input>
                    </vxe-form-item>
                </vxe-form>
            </vxe-modal>
        </el-col>
    </el-row>
</template>

<script>
import LPComponent from "./LPComponent.vue"
export default ({
    name:"FabEqp",
    components:{
        'LPComponent':LPComponent
    },
    data() {
        return {
            logHeight:{
                height: window.innerHeight - 550 + 'px',
            },
            treeHeight: window.innerHeight - 135 ,
            EqpData: null,
            modelShow:false,
            loginData:{
                userName:"",
                password:""
            },
            realTimeData:[],
            eqpList: [],
            defaultProps: {
                children: 'children',
                label: 'label'
            },
            groupName:'FabEqpMonitor',
            funcName:'FabEqp',
            logMaxLength: 500
        }
    },

    created() {
       this.InitEmptyData();
       this.GetModelAndEqpList();
    },
    watch: {
        //添加路由监听， 当离开当前页面时停止监听数据
        $route(to) {
            console.log('FabEqp listen to.path change==='+to.path )
            if (to.path !== '/FabEqp') this.$signalR.stopServiceMonitorListener(this.groupName,this.funcName);
            else this.$signalR.startServiceMonitorListener(this.groupName,this.funcName);
        }
    },
    
    mounted() {
        //浏览器缩放时重新计算表格高度
        window.onresize = () => {
            this.logHeight.height = window.innerHeight - 550 +'px';
            this.treeHeight = window.innerHeight - 135;
        };
        this.$bus.$on(this.funcName, (obj) => {
            this.bindData(JSON.parse(obj).Message);
        });
        this.$bus.$on('signalR_Status', () => this.$signalR.startServiceMonitorListener(this.groupName,this.funcName));
        this.$signalR.startServiceMonitorListener(this.groupName,this.funcName);
    },

    methods:{
        InitEmptyData(){
            this.EqpData = {
                EQP_ID: '',
                CONTROL_STATE: '',
                EQP_STATE:'',
                CARRIER_LIST: [],
                LOT_LIST: [],
                FAB_LOG_LIST: []
            };
            this.realTimeData = [];
        },

        GetModelAndEqpList(){
           // return new Promise(resolve => {
                this.$api.FabEqp.GetModelAndEqpList().then(res => {
                    this.eqpList = res.data;
                    //console.log('eqpList=='+JSON.stringify(this.eqpList))
                    //if(this.eqpList && this.eqpList.length>0){}
                });
           // })
        },

        handleNodeClick(data, node, vueComponent) {
            if (node.isLeaf) {
                this.InitEmptyData();
                let eqpId = node.data.label
              //  return new Promise(resolve => {
                    this.$api.FabEqp.GetEqpWaferProcess(eqpId).then(res => {
                        //console.log('res=='+ JSON.stringify(res));
                        if(res.data && res.data.length >0 ){
                            this.EqpData = res.data[0];
                            this.realTimeData = res.data[0].FAB_LOG_LIST;
                        } 
                    }, err=>{
                        //console.log('err=='+ JSON.stringify(err));
                        //if(err.status==204 && err.statusText=='No Content'){
                        //    this.InitEmptyData();
                        //}
                    })
                 //   resolve()
             //   })
            }
        },

        bindData(data){
            if(this.EqpData.EQP_ID != ''){
                //console.log('data==='+JSON.stringify(data));
                this.EqpData = data?.filter(item=>item.EQP_ID == this.EqpData.EQP_ID)?.shift();//shift用于删除数组的第一个元素，并返回删除的元素
                if(this.EqpData ){
                    if(this.EqpData.FAB_LOG_LIST!=null && this.EqpData.FAB_LOG_LIST.length>0){

                        console.log(this.EqpData)
                        //this.realTimeData = this.EqpData.FAB_LOG_LIST.concat(this.realTimeData)
                        var _realTimeData = [];
                        this.EqpData.FAB_LOG_LIST.forEach(item=>{
                            _realTimeData.push({
                                ID:item.ID,
                                LogLevel:item.LogLevel,
                                Message:item.Message,
                                Tag:item.Tag,
                                LogType:item.LogType,
                                EventType:item.EventType,
                                ServiceName:item.ServiceName,
                                Exception:item.Exception,
                                OccurredTime:item.OccurredTime // 2022-02-11
                            })
                        })
                        // this.realTimeData = _realTimeData

                        this.realTimeData = this.EqpData.FAB_LOG_LIST.concat(this.realTimeData)
                        if(this.realTimeData.length > this.logMaxLength){
                            let delNum = this.realTimeData.length - this.logMaxLength;
                            this.realTimeData.splice(this.logMaxLength, delNum);
                        }
                    }
                    // this.NotifyEqp(this.EqpData.EQP_ID);
                }
            }
        },

        NotifyEqp(eqpId){
            // return new Promise(resolve => {
                this.$ept.FabEqp.NotifyEqp(eqpId).then(res => {
                });
            // })
        },

        logInOrOut(){
            this.modelShow = true
        },
    }    
})
</script>


<style lang="scss" scoped>

.row-1-info{
    background-color: white;
    height:30px;
    font-size: 0.8em;
    width:100%
}
.row-2-info{
    width: 100%;
    height: 154px;
    background-color: white;
    display: flex; 
    display: -webkit-flex;
    flex-direction:row;
    flex-wrap:wrap ;
    overflow-y: auto;
}
.row-3-info{
    width: 100%;
    background-color: white;
}
.row-4-info{
    width: 100%;
    background-color: white;
}
.EqpInfo{
    font-size: 1.3em;
    font-weight: bold;
    text-align: left;
    width: 250px;
    float: left;
}
.title-info{
    font-size: 14px;
    margin:2px 0 2px 2px;
}
.log-info{
    width: 100%;
    border: 0.5px solid #E2D8CF;
    border-radius: 3px;
    overflow: auto;
}
.marginTop-6{
    margin-top: 6px;
}
.width-200{
    width:180px !important;
}
.width-250{
    width: 230px;
    // background-color: rgb(195, 159, 230);
}
.width-260{
    width:230px;
    // background-color: rgb(195, 159, 230);
}
li{
    list-style:none;
}
.realInfo{
    font-size: 0.4em;
    margin-left: 5px;
}
</style>