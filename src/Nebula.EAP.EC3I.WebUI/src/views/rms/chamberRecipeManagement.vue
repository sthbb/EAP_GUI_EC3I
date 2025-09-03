<template>
    <el-container class="content">
        <!-- 配方优先级 -->
        <el-header height="auto">
            <el-row style="background: #fff">
            <el-col :span="20">
                <vxe-form ref="searchForm" :data="searchForm">
                    <vxe-form-item :title="$t('frm_item_recipe_upload_eqpType')" field="EQP_TYPE" >
                        <template v-slot>
                            <vxe-select v-model="searchForm.EQP_TYPE" :placeholder="$t('tg_placeholder')">
                                <vxe-option v-for="(item, index) in eqpTypeList"
                                    :key="index"
                                    :value="item.value"
                                    :label="item.label">
                                </vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
                        <template v-slot>
                            <vxe-select v-model="searchForm.MODEL_ID" :placeholder="$t('tg_placeholder')">
                                <vxe-option v-for="(item, index) in eqpModelList"
                                    :key="index"
                                    :value="item.value"
                                    :label="item.label">
                                </vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
                        <template v-slot>
                            <vxe-select v-model="searchForm.EQP_ID" :placeholder="$t('tg_placeholder')">
                                <vxe-option v-for="(item, index) in eqpList"
                                    :key="index"
                                    :value="item.value"
                                    :label="item.label">
                                </vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item title="PROD_TYPE" field="PROD_TYPE">
                        <template v-slot>
                            <vxe-input v-model="searchForm.PROD_TYPE" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item><br>

                    <vxe-form-item :title="$t('tb_menu_recipeid')" field="RECIPE_ID">
                        <template v-slot>
                            <vxe-input style="width:190px;" v-model="searchForm.RECIPE_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item :title="$t('tb_menu_logicalid')" field="LOGICAL_ID">
                        <template v-slot>
                            <vxe-input style="width:185px;" v-model="searchForm.LOGICAL_ID" :placeholder="$t('tg_placeholder_input')"></vxe-input>
                        </template>
                    </vxe-form-item>
                </vxe-form>
            </el-col>
            <el-col :span="4">
                <vxe-toolbar ref="Toolbar" custom style="position:absolute;bottom: 0;right: 10px;">
                  <template v-slot:tools>
                        <vxe-button @click="searchEvent" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
                        <vxe-button @click="resetEvent" icon="fa fa-repeat">{{$t('btn_reset')}}</vxe-button>                          
                  </template>
                </vxe-toolbar>
            </el-col>            
        </el-row>
        </el-header>
        
        <el-main>
            <vxe-table
            border
            resizable
            keep-source
            highlight-current-row
            highlight-hover-row
            ref="xTable"
            auto-resize
            align="center"
            :edit-config="{
                trigger: 'manual',
                mode: 'row',
                showStatus: true,
                autoClear: false,
            }"
            :column-config="{minWidth:'100px'}"
            :edit-rules="tableValidRulesComputed"
            :height="chamberRecipeTableH"
            :data="tableData">
            <vxe-table-column type="seq" :title="$t('tb_menu_index')" width="60" align="center" fixed="left"></vxe-table-column>
            <vxe-table-column field="MODEL_ID" :title="$t('tb_addeqp_modelid')" min-width="160" align="left"></vxe-table-column>
            <vxe-table-column field="EQP_ID" :title="$t('frm_item_recipe_upload_eqpId')" width="120"></vxe-table-column>
            <vxe-table-column field="RECIPE_ID" :title="$t('tb_menu_recipeid')" min-width="120" align="left"></vxe-table-column>
            <vxe-table-column field="LOGICAL_ID" :title="$t('tb_menu_logicalid')" min-width="120" align="left"></vxe-table-column>
            <vxe-table-column field="PHYSICAL_ID" :title="$t('tb_menu_physicalid')" min-width="120" align="left"></vxe-table-column>
            <vxe-table-column field="SEQUENCE_NAME" title="CHAMBER"></vxe-table-column>
            <vxe-table-column field="PRIORITY" :title="$t('tb_menu_priority')" align="center" :edit-render="{name: 'input', props: {type: 'integer'}}"></vxe-table-column>
            <vxe-table-column field="UPDATE_USER" :title="$t('tb_menu_updateuser')"></vxe-table-column>
            <vxe-table-column field="REMARK" :title="$t('tb_menu_eventaction')" min-width="120" align="left"></vxe-table-column>
            <vxe-table-column field="UPDATE_TIME" :title="$t('tb_event_time')" width="160" align="center"></vxe-table-column>
            <vxe-table-column :title="$t('tb_col_action')" width="120"  fixed="right" align="center">
                <template #default="{ row }">
                    <template v-if="$refs.xTable.isActiveByRow(row)">
                        <vxe-button  icon="fa fa-save" status="success" :title="$t('btn_save')" circle @click="saveRowEvent(row)"></vxe-button>
                        <vxe-button icon="fa fa-warning" status="warning" :title="$t('btn_cancel')" circle @click="cancelRowEvent(row)"></vxe-button>
                    </template>
                    <template v-else>
                        <!-- <vxe-button icon="fa fa-trash" status="danger" :title="$t('btn_del')" circle @click="delChamberRecipeEvent(row)"></vxe-button> -->
                        <vxe-button icon="fa fa-pencil" :title="$t('btn_edit')" type="text" @click="editChamberRecipeEvent(row)"></vxe-button>
                        <!-- <vxe-button icon="fa fa-plus" status="success" :title="$t('btn_enum_insert')" circle @click="addChamberRecipeEvent(row)"></vxe-button> -->
                        <vxe-button icon="fa fa-sort" status="success" :title="$t('Sort')" type="text" @click="SortChamberRecipeEvent(row)"></vxe-button>
                    </template>

                </template>
            </vxe-table-column>
        </vxe-table>
        </el-main>
        
        <el-footer>
            <vxe-pager
            :loading="loading"
            :current-page="tablePage1.currentPage"
            :page-size="tablePage1.pageSize"
            :total="tablePage1.totalResult"
            :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
            style="background: #fff"
            @page-change="handlePageChange">
        </vxe-pager>
        </el-footer>
        

        <vxe-modal v-model="showChamberEdit" :title="selectRow ? $t('a_edit') : $t('btn_enum_insert')" width="600" min-width="400" min-height="300" :loading="loading" destroy-on-close>
            <template #default>
                <vxe-form :data="formData" :rules="formRulesComputed" title-align="right" title-width="120" @submit="submitEvent">
                <vxe-form-item field="MODEL_ID" :title="$t('tb_menu_modelid')" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input v-model="data.MODEL_ID" :placeholder="$t('tb_menu_pe_modelid')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item field="EQP_ID" :title="$t('tb_menu_eqpid')" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input v-model="data.EQP_ID" :placeholder="$t('tb_menu_pe_eqpid')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <!-- <vxe-form-item field="PROD_TYPE" title="PROD_TYPE" :span="24" :item-render="{}">
                    <template #default="{ data }">
                    <vxe-input v-model="data.PROD_TYPE" placeholder="请输入 PROD_TYPE" disabled></vxe-input>
                    </template>
                </vxe-form-item> -->
                <vxe-form-item field="RECIPE_ID" :title="$t('tb_menu_recipeid')" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input v-model="data.RECIPE_ID" :placeholder="$t('tb_menu_pe_recipeid')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item field="LOGICAL_ID" :title="$t('tb_menu_logicalid')" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <!-- <vxe-select v-model="data.LOGICAL_ID" transfer :disabled = "(selectRow===null) ? false : true" v-if="(selectRow===null) ? false : true">
                            <vxe-option v-for="item in recipeIdList" :key="item.id" :value="item.value" :label="item.label"></vxe-option>
                        </vxe-select>
                        <vxe-input v-model="data.LOGICAL_ID" placeholder="请输入 LOGICAL 编号" v-else></vxe-input> -->
                        <vxe-input v-model="data.LOGICAL_ID" :placeholder="$t('tb_menu_pe_logicalid')" disabled></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item field="PHYSICAL_ID" :title="$t('tb_menu_physicalid')" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input v-model="data.PHYSICAL_ID" :placeholder="$t('tb_menu_pe_physicalid')" disabled></vxe-input>
                    </template>
                </vxe-form-item>

                <vxe-form-item field="SEQUENCE" title="SEQUENCE" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-select v-model="data.CHAMBER_LIST" 
                            clearable 
                            multiple  
                            transfer 
                            :multi-char-overflow="20">
                            <vxe-option v-for="(item,index) in chamberIdList" :key="index" :value="item.value" :label="item.label"></vxe-option>
                        </vxe-select>
                    </template>
                </vxe-form-item>
                <vxe-form-item field="PRIORITY" :title="$t('tb_menu_priority')" :span="24" :item-render="{}">
                    <template #default="{ data }">
                        <vxe-input v-model="data.PRIORITY" :placeholder="$t('tb_menu_pe_priority')"></vxe-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item align="right" title-align="left" :span="24">
                    <template #default>
                        <vxe-button @click="showChamberEdit = false">{{$t('a_cancel')}}</vxe-button>
                        <vxe-button status="primary" type="submit">{{$t('login_button_confirm')}}</vxe-button>
                    </template>
                </vxe-form-item>
                </vxe-form>
            </template>
        </vxe-modal>
    </el-container>
</template>

<script>
export default {
    name: "chamberRecipeManagement",
    data() {
        return {
            chamberRecipeTableH: "100%",
            loading: false,
            fullscreen: false,
            eqpTypeList: [],
            eqpModelList: [],
            eqpList: [],
            chamberStateList: [
                { id: "Run", value: "Run", label: "Run" },
                { id: "Idle", value: "Idle", label: "Idle" },
                { id: "Down", value: "Down", label: "Down" },
            ],
            chamberIdList: [
            ],
            recipeIdList: [
            ],
            operationTypeList: [
                { id: "EnableRecipe", value: "EnableRecipe", label: this.$t('btn_recipe_setting_unlock') },
                { id: "DisableRecipe", value: "DisableRecipe", label: this.$t('btn_recipe_setting_lock') },
                { id: "RecipeUpload", value: "RecipeUpload", label: this.$t('frm_item_btn_recipe_upload') },
            ],
            tableData: [],
            selectRow: null,
            tablePage1: {
                currentPage: 1,
                pageSize: this.GLOBAL.pageSize_global,
                totalResult: 0,
            },
            searchForm: {
                EQP_TYPE: this.GLOBAL.chamberRecipeManagement_eqpType,
                MODEL_ID: this.GLOBAL.chamberRecipeManagement_eqpModel,
                EQP_ID: this.GLOBAL.chamberRecipeManagement_eqpId,
                PROD_TYPE:'',
                RECIPE_ID: "",
                LOGICAL_ID: "",
                PHYSICAL_ID: "",
                PRIORITY: "",
            },
            showChamberEdit: false,
            formData:{},
            formRules: {
                EQP_ID: [
                    { required: true, message: this.$t('tb_menu_pe_eqpid') },
                    { min: 3, max: 5, message: this.$t('tb_menu_pe_lengthcharacters') }
                ],
                CHAMBER_ID: [
                    { required: true, message: this.$t('tb_menu_pe_chamberid') }
                ],
                CHAMBER_STATE: [
                    { required: true, message: this.$t('tb_menu_chamberstatus') }
                ]
            }
        };
    },
    created() {
      this.$nextTick(() => {
        const xTable = this.$refs.xTable
        // 将表格和工具栏进行关联
        xTable.connect(this.$refs.Toolbar)
      })
      this.initComboEqpType();
    },
    watch: {
        "searchForm.EQP_TYPE": {
            handler(newVal, oldVal) {
                if(newVal)
                this.initComboEqpModel({ value: newVal, $event: MouseEvent });
            },
        },
        "searchForm.MODEL_ID": {
            handler(newVal, oldVal) {
                if(newVal)
                this.initModelWithRelated({ value: newVal, $event: MouseEvent });
            },
        },
    },
    computed: {
            formRulesComputed () {
                return {
                    MODEL_ID: [
                        { required: true, message: 'ModelId,设备型号.' },
                        { min: 3, max: 25, message: this.$t('tb_menu_length3to25') } 
                    ],
                    EQP_ID: [
                        { required: true, message: this.$t('tb_menu_du_eqpid') }, 
                        { min: 3, max: 25, message: this.$t('tb_menu_length3to25') }
                    ],
                    PRIORITY: [
                        // PRIORITY 验证 0 - 9999
                        { required: true, message: this.$t('tb_menu_le_priority') },
                        { pattern: `^[1-9][0-9]{0,3}$`, message: '1 - 9999' }
                        // { pattern: `^[0]$|^([1-9][0-9]{0,3}$)`, message: '0 - 9999' }
                    ]
                }
            },            
            tableValidRulesComputed () {
                return {
                    // 'PRIORITY': [
                    //     { required:true, message: this.$t('msg_enum_001') }   //'此项不能为空'
                    // ]
                    PRIORITY: [
                        // PRIORITY 验证 0 - 9999
                        { required: true, message: this.$t('tb_menu_le_priority') },
                        { pattern: `^[1-9][0-9]{0,3}$`, message: '1 - 9999' }
                        // { pattern: `^[0]$|^([1-9][0-9]{0,3}$)`, message: '0 - 9999' }
                    ]
                }
            }
        },
    methods: {
        SortChamberRecipeEvent(row) {
                const $table = this.$refs.xTable
                $table.setActiveRow(row)
        },
        //保存新的序号
        saveRowEvent(row) {
            // delete row._XID;
            this.$refs.xTable.clearActived().then(() => {
                this.$api.Recipe.SortChamberRecipe(row)
                    .then((result) => {
                        // let row = this.selectScenario;
                        // this.GetScenario2SfmHList({
                        //     row
                        // });
                        // this.$show.success(res.data.message);

                        if (result) {
                            console.log(result)
                            if (result.data.isOk == true) {
                                this.$show.execSuccess()
                                this.getTable();
                            } else if (result.data.isOk == false) {
                                this.$show.openFailed(result.data.message)
                            }
                            this.loading = false;
                        }
                    })
                    .catch((e) => {
                        this.$show.execfailed();
                    })
            })
        },
        //取消重新排序
        cancelRowEvent(row) {
            const $table = this.$refs.xTable
            $table.clearActived().then(() => {
                // 还原行数据
                $table.revertData(row)
            })
        },
        formatChamberState({ cellValue }) {
            var fmtVal='';
            this.chamberStateList.forEach((item,index)=>{
                if(item.value === cellValue){
                    fmtVal = item.label
                }
            });
            return fmtVal;
		},
        initComboEqpType() {
        return new Promise((resolve) => {
            this.$api.eqpManagement.getAllEqpType().then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
                newList.push({
                id: item.ENUM_VAL,
                value: item.ENUM_VAL,
                label: item.ENUM_VAL,
                });
            });
            this.eqpTypeList = newList;
            resolve(this.eqpTypeList);
            });
        });
        },
        initComboEqpModel(elem) {
        let eqpType = elem.value;
        return new Promise((resolve) => {
            this.$api.eqpManagement.getAllEqpModel(eqpType).then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
                newList.push({
                id: item.MODEL_ID,
                value: item.MODEL_ID,
                label: item.MODEL_ID,
                });
            });
            this.eqpModelList = newList;
            if (newList && newList.length > 0) {
                this.$set(this.searchForm, "MODEL_ID", newList[0]["value"]);
            } else {
                this.$set(this.searchForm, "MODEL_ID", "");
            }
            resolve(this.eqpModelList);
            });
        });
        },
        initComboEqpId(modelId) {
        let eqpType = this.searchForm.EQP_TYPE??''
        return new Promise((resolve) => {
            this.$api.eqpManagement.getAllEqpInfo(eqpType, modelId).then((res) => {
            let newList = [];
            newList.push({ id: "ALL", value: "ALL", label: "ALL" });
            if (res.status == "200" && res.statusText == "OK") {
                this.$utils.toArray(res.data).forEach((item, index) => {
                newList.push({
                    id: item.EQP_ID,
                    value: item.EQP_ID,
                    label: item.EQP_ID,
                });
                });
            }
            this.eqpList = this.$utils.toArray(newList);
            if (newList && newList.length > 0) {
                this.$set(this.searchForm, "EQP_ID", newList[0]["value"]);
            } else {
                this.$set(this.searchForm, "EQP_ID", "");
            }
            resolve(this.eqpList);
            });
        });
        },
        initModelWithRelated(elem){
            let modelId=elem.value
            this.initComboEqpId(modelId)
        },
        getTable() {
            // let eqpType=this.searchForm.EQP_TYPE??''
            let modelId=this.searchForm.MODEL_ID??''
            let eqpId=this.searchForm.EQP_ID??''
            let prodType=this.searchForm.PROD_TYPE??''
            let recipeId=this.searchForm.RECIPE_ID??''
            let logicalId=this.searchForm.LOGICAL_ID??''
            let physicalId=this.searchForm.PHYSICAL_ID??''
            let priority=this.searchForm.PRIORITY??''
            if(!eqpId){
                this.$message({type:'warning', message: this.$t('tb_menu_cho_eqpid')})
                return;
            }
            let currentPage = this.tablePage1.currentPage
            let pageSize = this.tablePage1.pageSize

            return new Promise(resolve => {
                this.$api.Recipe.GetEqpRecipeChamberList(modelId,eqpId,prodType,recipeId,logicalId,physicalId,priority,currentPage,pageSize)
                    // .then(res => {
                    //     this.tableData = res.data;
                    //     this.tablePage1.totalResult = res.data.length;
                    //     this.loading = false;
                    //     resolve();
                    // })
                    .then(result => {
                        if (result) {
                            if (result.data.IsOk) {
                                this.tableData = result.data.list;
                                this.tablePage1.totalResult = result.data.recordsTotal;
                                this.loading = false;

                                if(result.data&&result.data.recordsTotal == 0){
                                    this.$show.not_find_data()
                                }
                                else{
                                    this.$show.openSuccess(this.$t('alert_querySuccess'))
                                }
                                resolve();
                            } else {
                                this.tableData = [];
                                this.tablePage1.totalResult = 0;
                                this.loading = false;
                                this.$show.openFailed(result.data.Msg)
                                resolve();
                            }
                        }
                    })
                })
        },
        handlePageChange ({ currentPage, pageSize }) {
            this.tablePage1.currentPage = currentPage
            this.tablePage1.pageSize = pageSize
            this.getTable()
        },
        searchEvent(){
            // 清除所有状态
            this.$refs.xTable.clearAll();
            // 获取新数据
            this.getTable();
        },
        resetEvent(){
            this.$set(this.searchForm, 'EQP_TYPE', '')
            this.$set(this.searchForm, 'MODEL_ID', '')
            this.$set(this.searchForm, 'EQP_ID', '')
            this.$set(this.searchForm, 'PROD_TYPE', '')
            this.$set(this.searchForm, 'RECIPE_ID', '')
            this.$set(this.searchForm, 'LOGICAL_ID', '')
            this.$set(this.searchForm, 'PHYSICAL_ID', '')
            this.$set(this.searchForm, 'PRIORITY', '')
        },
        reload() {
            // 清除所有状态
            this.$refs.xTable.clearAll();
            return this.getTable();
        },
        screen() {
            let  element = document.documentElement;
            if (this.fullscreen){
                if (document.exitFullscreen){
                document.exitFullscreen();
                }else if (document.webkitCancelFullScreen){
                document.webkitCancelFullScreen();
                }else if (document.mozCancelFullScreen){
                document.mozCancelFullScreen();
                }else if (document.msExitFullscreen){
                document.msExitFullscreen();
                }
            }
            else {
                if (element.requestFullscreen){
                element.requestFullscreen();
                }else if(element.webkitRequestFullScreen){
                element.webkitRequestFullScreen();
                }else if(element.mozRequestFullScreen){
                element.mozRequestFullScreen();
                }else if(element.msRequestFullscreen){
                // IE11
                element.msRequestFullscreen();
                }
            }
            this.fullscreen= !this.fullscreen;
        },
        submitEvent () {
                if(this.formData.EQP_ID.length > 0) {
                    this.loading = true; 
                    let commitData = this.$deepCopy(this.formData)
                    let arrSeq = this.$utils.toArray(commitData.CHAMBER_LIST).map((item)=>{
                        var index = item.lastIndexOf('-');
                        item = item.substring(index + 1, item.length)
                        return item
                    })
                    
                    this.$set(commitData,'CHAMBER_LIST',arrSeq)
                    if(commitData.isNew){
                        this.$api.Recipe.InsertRecipeChamber(commitData).then(result => {
                            if (result) {
                                console.log(result)
                                if (result.data.isOk == true) {
                                    this.$show.execSuccess()
                                    this.getTable();
                                    this.showChamberEdit = false
                                } else if (result.data.isOk == false) {
                                    this.$show.openFailed(result.data.message)
                                }
                                this.loading = false;
                            }
                        })
                        .catch(function (error) {
                            console.log(error);
                            this.$show.openFailed(error);
                            this.loading = false;
                        });
                    }
                    else{
                        this.$api.Recipe.SaveRecipeChamber(commitData).then(result => {
                            if (result.data.isOk == true) {
                                this.$show.execSuccess()
                                this.getTable();
                                this.showChamberEdit = false
                            } else if (result.data.isOk == false) {
                                this.$show.openFailed(result.data.message)
                            }
                                
                            this.loading = false
                        })
                        .catch(function (error) {
                            console.log(error);
                            this.$show.openFailed(error);
                            this.loading = false;
                        });
                    }
                }
                else
                {
                    this.$show.openWarning(this.$t('tb_menu_emp_eqpid'))  //"枚举数据值不能为空"
                    //this.queryEnumEvent();
                    return;
                }
        },
        addChamberRecipeEvent(row){
            if(this.searchForm.EQP_ID===""){
                this.$show.openWarning(this.$t('tb_menu_cho_Chamber'))  //"添加 Chamber 时请选择 EQP_ID "
                return;
            }
            
            this.chamberIdList=[];
            this.$api.Recipe.GetChamberListByEqpId(this.searchForm.EQP_ID).then(result => {
                if (result) {
                    console.log(result)
                    if (result.data.IsOk == true) {
                        // this.$show.execSuccess()
                        result.data.list.forEach((item,index)=>{
                            this.chamberIdList.push({value: item.CHAMBER_ID, label: item.CHAMBER_ID});
                        });

                    } else if (result.data.IsOk == false) {
                        this.$show.openFailed(result.data.message)
                    }
                    this.loading = false;
                }
            })
            .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
            });

            this.recipeIdList=[];
            this.$api.Recipe.GetRecipeListByEqpId(this.searchForm.EQP_ID).then(result => {
                if (result) {
                    console.log(result)
                    if (result.data.IsOk == true) {
                        // this.$show.execSuccess()
                        result.data.list.forEach((item,index)=>{
                            this.recipeIdList.push({value: item.LOGICAL_ID, label: item.LOGICAL_ID});
                        });

                    } else if (result.data.IsOk == false) {
                        this.$show.openFailed(result.data.Msg)
                    }
                    this.loading = false;
                }
            })
            .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
            });

            this.formData = {
                    MODEL_ID: row.MODEL_ID,
                    EQP_ID: row.EQP_ID,
                    PROD_TYPE: row.PROD_TYPE,
                    RECIPE_ID: '',
                    LOGICAL_ID: '',
                    PHYSICAL_ID: '',
                    SEQUENCE: '',
                    PRIORITY: '99',
                    CHAMBER_LIST:'',
                    isNew: true
            }
            this.selectRow = null
            this.showChamberEdit = true            

            // if(this.searchForm.EQP_ID===""){
            //     this.$show.openWarning("添加 Chamber 时请选择 EQP_ID ")  //"添加 Chamber 时请选择 EQP_ID "
            //     return;
            // }
            // const xTable = this.$refs.xTable
            // xTable.createRow({
            //     EQP_ID: this.eqpList[0].value,
            //     CHAMBER_ID: '',
            //     CHAMBER_STATE: 'Down',
            //     isNew: true
            // }).then(newRow => {
            //     // 插入到第一行
            //     this.tableData.unshift(newRow)
            //     xTable.syncData().then(() => xTable.setActiveRow(newRow))
            // })
        },
        editChamberRecipeEvent (row) {
            // this.$refs.xTable.setActiveRow(row)
            this.chamberIdList=[];
            this.$api.Recipe.GetChamberListByEqpId(row.EQP_ID).then(result => {
                if (result) {
                    console.log(result)
                    if (result.data.IsOk == true) {
                        // this.$show.execSuccess()
                        result.data.list.forEach((item,index)=>{
                            //此处value不可拆分，主键有两个，若拆分后value值重复会产生BUG
                            this.chamberIdList.push({value: `${item.EQP_ID}-${item.CHAMBER_ID}`, label: item.CHAMBER_NAME});
                        });

                    } else if (result.data.IsOk == false) {
                        this.$show.openFailed(result.data.Msg)
                    }
                    this.loading = false;
                }
            })
            .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
            });

            this.recipeIdList=[];
            this.$api.Recipe.GetRecipeListByEqpId(row.EQP_ID).then(result => {
                if (result) {
                    console.log(result)
                    if (result.data.IsOk == true) {
                        // this.$show.execSuccess()
                        result.data.list.forEach((item,index)=>{
                            this.recipeIdList.push({value: item.LOGICAL_ID, label: item.LOGICAL_ID});
                        });

                    } else if (result.data.IsOk == false) {
                        this.$show.openFailed(result.data.Msg)
                    }
                    this.loading = false;
                }
            })
            .catch(function (error) {
                console.log(error);
                this.$show.openFailed(error);
                this.loading = false;
            }); 

            let arrSeq = []
            if(!!row.SEQUENCE){
                arrSeq = row.SEQUENCE.split(",")
                arrSeq = this.$utils.toArray(arrSeq).map((item)=> {
                    return row.EQP_ID + '-' + item
                }) 
            } 
            this.formData = {
                MODEL_ID: row.MODEL_ID,
                EQP_ID: row.EQP_ID,
                PROD_TYPE: row.PROD_TYPE,
                RECIPE_ID: row.RECIPE_ID,
                LOGICAL_ID: row.LOGICAL_ID,
                PHYSICAL_ID: row.PHYSICAL_ID,
                SEQUENCE: row.SEQUENCE,
                PRIORITY: row.PRIORITY,
                CHAMBER_LIST: arrSeq,                
                isNew: false
            };
            this.selectRow = row
            this.showChamberEdit = true
        }, 
        cancelChamberRecipeEvent (row) {
            const xTable = this.$refs.xTable
            xTable.clearActived().then(() => {
                // 还原行数据
                xTable.revertData(row)
            })
            this.getTable();
        },
        delChamberRecipeEvent(row) {
            this.$confirm(this.$t('alert_enum_002')).then(type => {  //'您确定要删除该枚举数据?'
                if (type === 'confirm') {
                    this.loading = true;
                    console.log(row);
                    this.$api.Recipe.DelRecipeChamber(row).then(result => {
                        if (result) {
                            console.log(result)
                            if (result.data.isOk == true) {
                                this.$show.execSuccess()
                                this.getTable();
                            } else if (result.data.isOk == false) {
                                this.$show.openFailed(result.data.message)
                            }
                            this.loading = false;
                            //this.$message({type:'success', message: '保存成功'})
                        }
                    })
                    .catch(function (error) {
                        console.log(error);
                        this.$show.openFailed(error);
                        this.loading = false;
                    });
                }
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