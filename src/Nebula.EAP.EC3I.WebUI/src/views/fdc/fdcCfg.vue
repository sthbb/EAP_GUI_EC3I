<template>
    <div class="fdcCfg">
        <vxe-form ref="queryForm" :data="queryForm" @submit="queryEvent">
            <vxe-form-item :title="$t('tb_eqplv_eqptype')" field="EQP_TYPE">
                <template v-slot>
                <vxe-select
                    v-model="queryForm.EQP_TYPE"
                    :placeholder="$t('tg_placeholder')"
                >
                    <vxe-option
                    v-for="(item, index) in eqpTypeList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                    ></vxe-option>
                </vxe-select>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('tb_addeqp_modelid')" field="MODEL_ID">
                <template v-slot>
                <vxe-select
                    v-model="queryForm.MODEL_ID"
                    :placeholder="$t('tg_placeholder')"
                >
                    <vxe-option
                        v-for="(item, index) in eqpModelList"
                        :key="index"
                        :value="item.value"
                        :label="item.label"
                    ></vxe-option>
                </vxe-select>
                </template>
            </vxe-form-item>
            <vxe-form-item :title="$t('frm_item_eqpId')" field="EQP_ID">
                <template v-slot>
                <vxe-select
                    v-model="queryForm.EQP_ID"
                    :placeholder="$t('tg_placeholder')"
                >
                    <vxe-option
                    v-for="(item, index) in eqpList"
                    :key="index"
                    :value="item.value"
                    :label="item.label"
                    ></vxe-option>
                </vxe-select>
                </template>
            </vxe-form-item>
            
            <vxe-form-item>
                <template v-slot>
                <vxe-button type="submit" status="primary" icon="fa fa-search">{{ $t("a_Query") }}</vxe-button>
                </template>
            </vxe-form-item>

        </vxe-form>

        <div>
            <vxe-form ref="loadForm" :data="loadForm" @submit="loadEvent">
                <vxe-form-item title="TRACE_ID" field="TRACE_ID">
                    <template v-slot>
                    <vxe-select
                        v-model="loadForm.TRACE_ID"
                        :placeholder="$t('tg_placeholder')"
                    >
                        <vxe-option
                        v-for="(item, index) in traceIdList"
                        :key="index"
                        :value="item.value"
                        :label="item.label"
                        ></vxe-option>
                    </vxe-select>
                    </template>
                </vxe-form-item>

                <vxe-form-item>
                    <template v-slot>
                    <vxe-button type="submit" status="primary" icon="fa fa-download">{{ $t("btn_load_sfm") }}</vxe-button>
                    <vxe-button type="button" status="primary" icon="fa fa-plus" @click="insertEvent">{{ $t("a_add") }}</vxe-button>
                    </template>
                </vxe-form-item>
            </vxe-form>

        </div>


        <vxe-toolbar ref="xToolbar" custom>
            <template v-slot:tools>
                <vxe-button
                icon="vxe-icon--refresh"
                circle
                @click="reload"
                ></vxe-button>
            </template>
        </vxe-toolbar>

        <vxe-table
            border
            resizable
            keep-source
            ref="xTable"
            auto-resize
            :height="fdcCfgTableH+'px'"
            :data="tableData"
            :expand-config="{
                expandAll: true,
                accordion: true
            }"
            >
            <vxe-table-column type="seq" width="60"></vxe-table-column> 
            <vxe-table-column
                field="EQP_MODEL"
                title="EQP_MODEL" 
            ></vxe-table-column>
            <vxe-table-column
                field="EQP_ID"
                title="EQP_ID" 
            ></vxe-table-column>
            <vxe-table-column
                field="TRACE_ID"
                title="TRACE_ID" 
            ></vxe-table-column>
            <vxe-table-column
                field="TRACE_NAME"
                title="TRACE_NAME" 
            ></vxe-table-column>

            <vxe-table-column type="expand" title="SVID_LIST" >
                <template #content="{ row }">
                    <vxe-table
                        border
                        stripe
                        :data="row.SVID_LIST">
                        <vxe-table-column field="TRACE_ID" title="TRACE_ID"  width="33%"></vxe-table-column>
                        <vxe-table-column field="SVID" title="SVID"  width="33%"></vxe-table-column>
                        <vxe-table-column field="SVID_DESC" title="SVID_DESC"  width="34%"></vxe-table-column>
                    </vxe-table>
                </template>
            </vxe-table-column>

            <vxe-table-column
                field="START_CEID"
                title="START_CEID" 
            ></vxe-table-column>
            <vxe-table-column
                field="START_ALIAS"
                title="START_ALIAS" 
            ></vxe-table-column>
            <vxe-table-column
                field="START_DESC"
                title="START_DESC" 
            ></vxe-table-column>

            <vxe-table-column
                field="END_CEID"
                title="END_CEID" 
            ></vxe-table-column>
            <vxe-table-column
                field="END_ALIAS"
                title="END_ALIAS" 
            ></vxe-table-column>
            <vxe-table-column
                field="END_DESC"
                title="END_DESC" 
            ></vxe-table-column>
            
            <vxe-table-column
                field="FREQUENCY"
                title="频率(*100ms)" 
            ></vxe-table-column>

            <vxe-table-column
                field="TIMEOUT"
                title="超时(*1min)" 
            ></vxe-table-column>

            <vxe-table-column
                field="REPORT_ID"
                title="REPORT_ID" 
            ></vxe-table-column>

            <vxe-table-column :title="$t('tb_col_action')" width="120"  fixed="right">

                <template #default="{ row }">
                    <vxe-button type="button" status="primary" icon="fa fa-edit" @click="editEvent(row)">{{ $t("a_edit") }}</vxe-button>
                </template>
            </vxe-table-column>

        </vxe-table>
        <vxe-pager
            :loading="loading"
            :current-page="tablePage1.currentPage"
            :page-size="tablePage1.pageSize"
            :total="tablePage1.totalResult"
            :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Sizes', 'Total']"
            @page-change="handlePageChange">
        </vxe-pager>

        <vxe-modal v-model="showCustFdcBaseRule" 
            :title="isEditCustFdcBaseRule?'编辑&保存':'新增&保存'" 
            width="1366" min-width="1366" max-width="1366" :height="modalHeight" min-height="768" 
            resize destroy-on-close>
            <template #default>
                <vxe-form :data="formData" :rules="formRulesComputed" title-align="right" title-width="100" @submit ="submitEvent" onkeydown="if(event.keyCode==13)return false;">
                    
                    <!-- <vxe-form-item field="EQP_TYPE" title="EQP_TYPE" title-width="120px" :span="6" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.EQP_TYPE" placeholder="请输入 EQP_TYPE" :disabled="isEditCustFdcBaseRule?true:true"></vxe-input>
                        </template>
                    </vxe-form-item> -->

                    <vxe-form-item field="EQP_MODEL" title="EQP_MODEL" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.EQP_MODEL" placeholder="请输入 EQP_MODEL" :disabled="isEditCustFdcBaseRule?true:true"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item field="EQP_ID" title="EQP_ID" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.EQP_ID" placeholder="请输入 EQP_ID" :disabled="isEditCustFdcBaseRule?true:true"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item field="TRACE_ID" title="TRACE_ID" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.TRACE_ID" placeholder="请输入 TRACE_ID" :disabled="isEditCustFdcBaseRule?true:false"></vxe-input>
                        </template>
                    </vxe-form-item>

                    <vxe-form-item field="FREQUENCY" title="频率(*100ms)" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.FREQUENCY" title="设置为 0 代表停用" placeholder="请输入 FREQUENCY"></vxe-input>
                        </template>
                    </vxe-form-item>

                    <vxe-form-item field="TIMEOUT" title="超时(*1min)" title-width="120px" :span="4" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.TIMEOUT" placeholder="请输入 TIMEOUT" label-format=""></vxe-input>
                        </template>
                    </vxe-form-item>



                    
                    <vxe-form-item field="REPORT_ID" title="REPORT_ID" title-width="120px" :span="5" :item-render="{}" >
                        <template #default="{ data }">
                            <vxe-pulldown ref="xDown4" placement="right-start">
                                <template #default>
                                    <vxe-input v-model="data.REPORT_ID"  title="点击下拉列表 RPTID 的值进行选取"  suffix-icon="fa fa-search" @focus="focusEvent4" @suffix-click="suffixClick4"></vxe-input>  
                                    <!-- @keyup="keyupEvent4"  -->
                                </template>
                                <template #dropdown>
                                <div class="my-dropdown4">
                                    <vxe-table
                                    border
                                    highlight-hover-row
                                    auto-resize
                                    height="auto"
                                    :loading="loading4"
                                    :data="pullDownGridFilterList"
                                    :expand-config = "{accordion:true}"
                                    @cell-click="cellClickEvent4"
                                    @page-change="pageChangeEvent4">
                                    <!-- 
                                    :pager-config="tablePage4"
                                    :columns="tableColumn4" 
                                    -->
                                        <vxe-table-column
                                            field="MODEL_ID"
                                            title="MODEL_ID" 
                                        ></vxe-table-column>
                                        <vxe-table-column
                                            field="RPTID"
                                            title="RPTID" 
                                        ></vxe-table-column>

                                        <vxe-table-column type="expand" title="SVID_LIST" >
                                            <template #content="{ row }">
                                                <vxe-table
                                                    border
                                                    stripe
                                                    :data="row.SVID_LIST">
                                                    <vxe-table-column field="SVID" title="SVID"  width="20%"></vxe-table-column>
                                                    <vxe-table-column field="SVID_INDEX" title="SVID_INDEX"  width="20%"></vxe-table-column>
                                                    <vxe-table-column field="SVID_DESC" title="SVID_DESC"  width="60%"></vxe-table-column>
                                                </vxe-table>
                                            </template>
                                        </vxe-table-column>
                                    </vxe-table>
                                </div>
                                </template>
                            </vxe-pulldown>
                        </template>
                    </vxe-form-item>                    
                    <vxe-form-item field="TRACE_NAME" title="TRACE_NAME" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.TRACE_NAME" placeholder="请输入 TRACE_NAME"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item field="CONFIG_DESC" title="CONFIG_DESC" title-width="120px" :span="14" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.CONFIG_DESC" placeholder="请输入 CONFIG_DESC"></vxe-input>
                        </template>
                    </vxe-form-item>

                    <vxe-form-item field="START_ALIAS" title="START_ALIAS" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.START_ALIAS" placeholder="请输入 START_ALIAS"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item field="START_DESC" title="START_DESC" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.START_DESC" placeholder="请输入 START_DESC"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item field="END_ALIAS" title="END_ALIAS" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.END_ALIAS" placeholder="请输入 END_ALIAS"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item field="END_DESC" title="END_DESC" title-width="120px" :span="5" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.END_DESC" placeholder="请输入 END_DESC"></vxe-input>
                        </template>
                    </vxe-form-item>
                    <vxe-form-item align="center" title-align="left" :span="4">
                    <template #default>
                        <vxe-button type="submit" size='medium' status="primary" style="float:right;width:75%;">提交</vxe-button>  <!-- @click="submitEvent" -->
                        <!-- <vxe-button type="reset">{{$t('btn_reset')}}</vxe-button> -->
                    </template>
                    </vxe-form-item>

                    <!-- <vxe-form-item field="REPORT_ID" title="REPORT_ID" title-width="120px"  :item-render="{}">
                        <template #default="{ data }">
                            <vxe-input v-model="data.REPORT_ID" placeholder="请输入 REPORT_ID" :disabled="isEditCustFdcBaseRule?true:true"></vxe-input>
                        </template>
                    </vxe-form-item> -->     
                    <!-- <vxe-form-item field="START_CEID" title="START_CEID" :span="24" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-select v-model="data.START_CEID" collapse-tags transfer>
                                <vxe-option v-for="item in ceidList" :key="item.value" :value="item.value" :label="item.value + '|' +item.label"></vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item> 
                    <vxe-form-item field="END_CEID" title="END_CEID" :span="24" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-select v-model="data.END_CEID" collapse-tags transfer>
                                <vxe-option v-for="item in ceidList" :key="item.value" :value="item.value" :label="item.value + '|' +item.label"></vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>                    
                    <vxe-form-item field="SVID" title="SVID" :span="24" :item-render="{}">
                        <template #default="{ data }">
                            <vxe-select v-model="data.SVID" multiple collapse-tags transfer>
                                <vxe-option v-for="item in ceidList" :key="item.value" :value="item.value" :label="item.value + '|' +item.label"></vxe-option>
                            </vxe-select>
                        </template>
                    </vxe-form-item>
                    -->


                    <vxe-form-item field="START_CEID" title="START_CEID" title-width="120px" :span="24" :item-render="{}">
                        <template #default="{data}">
                            <div style="text-align: center;">
                            <el-transfer
                                style="text-align: left; height: 290px;"
                                v-model="data.START_CEID"
                                filterable
                                :filter-method="filterMethod"
                                :titles="['可绑定', '已绑定']"
                                :button-texts="['移除', '添加']"
                                :format="{
                                noChecked: '${total}',
                                hasChecked: '${checked}/${total}'
                                }"
                                @change="handleChange"
                                @left-check-change="leftCheckChange"
                                @right-check-change="rightCheckChange"
                                :data="ceidList">
                                <span slot-scope="{ option }" :title= "option.label + '-' + option.key" >{{ option.key }} - {{ option.label }}</span>
                            </el-transfer>
                            </div>
                        </template>
                    </vxe-form-item>                    


                    <vxe-form-item field="END_CEID" title="END_CEID" title-width="120px" :span="24" :item-render="{}">
                        <template #default="{data}">
                            <div style="text-align: center">
                            <el-transfer
                                style="text-align: left;height: 290px;"
                                v-model="data.END_CEID"
                                filterable
                                :filter-method="filterMethod"
                                :titles="['可绑定', '已绑定']"
                                :button-texts="['移除', '添加']"
                                :format="{
                                noChecked: '${total}',
                                hasChecked: '${checked}/${total}'
                                }"
                                @change="handleChangeEnd"
                                @left-check-change="leftCheckChangeEnd"
                                @right-check-change="rightCheckChangeEnd"
                                :data="ceidEndList">
                                <span slot-scope="{ option }" :title= "option.label + '-' + option.key" >{{ option.key }} - {{ option.label }}</span>
                            </el-transfer>
                            </div>                            
                        </template>
                    </vxe-form-item>

                    <!-- 使用 REPORT_ID 带出 SVID 此处不需要显示 -->
                    <vxe-form-item field="SVID" title="SVID" title-width="120px" :span="24" :item-render="{}" >
                        <template #default="{ data }">
                            <div style="text-align: center">
                            <el-transfer
                                style="text-align: left;height: 290px;"
                                v-model="data.SVID"
                                filterable
                                :filter-method="filterMethod"
                                :titles="['可绑定', '已绑定']"
                                :button-texts="['移除', '添加']"
                                :format="{
                                noChecked: '${total}',
                                hasChecked: '${checked}/${total}'
                                }"
                                @change="handleChangeSvid"
                                @left-check-change="leftCheckChangeSvid({data})"
                                @right-check-change="rightCheckChangeSvid({data})"
                                :data="svidList">
                                <span slot-scope="{ option }" :title= "option.label + '-' + option.key" >{{ option.key }} - {{ option.label }}</span>
                            </el-transfer>
                            </div>    
                        </template>
                    </vxe-form-item>

                </vxe-form>
            </template>

        </vxe-modal>

    </div>
</template>

<script>
export default{
    name:"fdcCfg",
    data() {
        return {
            fdcCfgTableH: window.innerHeight - 320,
            modalHeight: 926,
            showCustFdcBaseRule:false,
            isEditCustFdcBaseRule:true,
            loading: false,
            queryForm: {
                EQP_TYPE: "",
                MODEL_ID: "",
                EQP_ID: "",
            },
            loadForm: {
                TRACE_ID: "",
            },
            eqpTypeList: [],
            eqpModelList: [],
            eqpList: [],
            tableData: [],
            selectRow: null,
            tablePage1: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },

            traceIdList: [],
            ceidList:[],
            ceidEndList:[],
            svidList:[],

            formData:{
                TRACE_ID:'',
                FREQUENCY:'',
                TIMEOUT:'',
                START_CEID:[],
                END_CEID:[],
                SVID:[],

                TRACE_NAME:'',
                CONFIG_DESC:'',
                REPORT_ID:'',

                START_ALIAS:'',
                START_DESC:'',
                END_ALIAS:'',
                END_DESC:'',

                EQP_TYPE:'',
                EQP_MODEL:'',
                EQP_ID:'',
            },

            leftStartChecked: [],
            leftEndChecked: [],
            
            rightStartChecked: [],
            rightEndChecked: [],

            // PullDownVM

            pullDownGridList: [],

            pullDownGridFilterList: [],
            tableColumn4: [
                { field: 'MODEL_ID', title: 'MODEL_ID' },
                { field: 'RPTID', title: 'RPTID' },
                { field: 'SVID_LIST', title: 'SVID_LIST', type: 'expand' }
            ],
            loading4: false,
            tablePage4: {
                total: 0,
                currentPage: 1,
                pageSize: 10,
                enabled: false
            },
        };
    },
    created() {
        this.initComboEqpType();
        
        this.keyupEvent4();
    },
    mounted() {
        window.onresize = ()=>{
        this.fdcCfgTableH = window.innerHeight -320;
        }
    },
    computed: {
        formRulesComputed () {
            return {
                START_CEID: [
                    { required: true, message: 'START_CEID IS NULL.' }
                ],
                END_CEID: [
                    { required: true, message: 'END_CEID IS NULL.' }
                ],
                SVID: [
                    { required: true, message: 'SVID IS NULL.' }
                ],
                TRACE_ID: [
                    // TRACE_ID 验证 0 - 4,294,967,295
                    { required: true, message: '请输入 TRACE_ID 范围 0 - 4,294,967,295' },
                    // { pattern: `^[0]$|^[1-9][0-9]{0,3}$`, message: 'TRACE_ID 范围 0 - 4,294,967,295' }
                    { pattern: `^[0]$|(^[1-9][0-9]{0,8}$)|(^[1-3][0-9]{0,9}$)|(^[4][2][9][4][9][6][7][2][9][0-5]$)|(^[4][2][9][4][9][6][7][2][0-8][0-9]$)|(^[4][2][9][4][9][6][7][0-1][0-9]{2}}$)|(^[4][2][9][4][9][6][0-6][0-9]{3}$)|(^[4][2][9][4][9][0-5][0-9]{4}$)|(^[4][2][9][4][0-8][0-9]{5}$)|(^[4][2][9][0-3][0-9]{6}$)|(^[4][2][0-8][0-9]{7}$)|(^[4][0-1][0-9]{8}$)`, message: '0 - 4,294,967,295' }
                ],
                FREQUENCY: [
                    // TRACE_ID 验证 0 - 9999
                    { required: true, message: '请输入 频率范围 0 - 9999' },
                    // { pattern: `^[1-9][0-9]{0,3}$`, message: '频率范围 1 - 9999' }
                    { pattern: `^[0]$|^([1-9][0-9]{0,3}$)`, message: '0 - 9999' }
                ],
                TIMEOUT: [
                    // TRACE_ID 验证 0 - 99
                    { required: true, message: '请输入 超时范围 1 - 9999' },
                    { pattern: `^[1-9][0-9]{0,3}$`, message: '超时范围 1 - 9999' }
                    // { pattern: `^[0]$|^([1-9][0-9]{0,3}$)`, message: '0 - 9999' }
                ],
                EQP_TYPE: [
                    { required: true, message: 'EQP_TYPE IS NULL.' }
                ],
                EQP_MODEL: [
                    { required: true, message: 'EQP_MODEL IS NULL.' }
                ],
                EQP_ID: [
                    { required: true, message: 'EQP_ID IS NULL.' }
                ],
                REPORT_ID: [
                    { required: true, message: 'REPORT_ID IS NULL.' }
                ],
                TRACE_NAME: [
                    { required: true, message: 'TRACE_NAME IS NULL.' }
                ],
            }
        }
    },
    methods: {
        filterMethod(query, item) {
            return item.key.indexOf(query) > -1 || item.label.indexOf(query) > -1;
        },
        leftCheckChangeEnd(selectItem, changeItem){
            console.log('leftCheckChangeEnd:');
            console.log(selectItem);
            console.log(changeItem);
            if(selectItem.length > 0){
                while (selectItem.length > 1)
                {
                    selectItem.shift();
                } 

                if(selectItem[0] === this.leftStartChecked[0])
                {
                    selectItem.shift();
                }
                else
                {
                    this.leftEndChecked = [];
                    this.leftEndChecked.push(selectItem[0]);
                }
            }
            else
            {
                this.leftEndChecked = [];
            }
        },
        rightCheckChangeEnd(selectItem, changeItem){
            console.log('rightCheckChangeEnd:');
            console.log(selectItem);
            console.log(changeItem);

            if(selectItem.length > 0){
                while (selectItem.length > 1)
                {
                    selectItem.shift();
                }

                if(selectItem[0] === this.leftStartChecked[0])
                {
                    selectItem.shift();
                }
                else
                {
                    this.rightEndChecked = [];
                    this.rightEndChecked.push(selectItem[0]);
                }
            }
            else{
                this.rightEndChecked = [];
            }
        },
        handleChangeEnd(value, direction, movedKeys) {
            //console.log(value, direction, movedKeys);
            if(direction==="right")
            {
                console.log('rightEnd:');
                this.leftEndChecked = [];
                
                this.rightEndChecked = [];
            }
            else
            {
                console.log('leftEnd:');
                this.leftEndChecked = [];
                
                this.rightEndChecked = [];
            }
        },
        leftCheckChange(selectItem, changeItem){
            console.log('leftCheckChange:');
            console.log(selectItem);
            console.log(changeItem);
            if(selectItem.length > 0){
                while (selectItem.length > 1)
                {
                    selectItem.shift();
                }

                if(selectItem[0] === this.leftEndChecked[0])
                {
                    selectItem.shift();
                }
                else
                {
                    this.leftStartChecked = [];
                    this.leftStartChecked.push(selectItem[0]);
                }
            }
            else
            {
                this.leftStartChecked = [];
            }
        },
        rightCheckChange(selectItem, changeItem){
            console.log('rightCheckChange:');
            console.log(selectItem);
            console.log(changeItem);

            if(selectItem.length > 0){
                while (selectItem.length > 1)
                {
                    selectItem.shift();
                }

                if(selectItem[0] === this.leftEndChecked[0])
                {
                    selectItem.shift();
                }
                else
                {
                    this.rightStartChecked = [];
                    this.rightStartChecked.push(selectItem[0]);
                }
            }
            else
            {
                this.rightStartChecked = [];
            }
        },
        handleChange(value, direction, movedKeys) {
            // //console.log(value, direction, movedKeys);
            //console.log(value, direction, movedKeys);
            if(direction==="right")
            {
                console.log('right:');
                this.leftStartChecked = [];
                
                this.rightStartChecked = [];
            }
            else
            {
                console.log('leftEnd:');
                this.leftStartChecked = [];
                
                this.rightStartChecked = [];
            }
        },
        leftCheckChangeSvid({data}){
            // console.log('leftCheckChangeSvid:');
            // console.log(data);
        },
        rightCheckChangeSvid({data}){
            // console.log('rightCheckChangeSvid:');
            // console.log(data);
        },
        handleChangeSvid(value, direction, movedKeys) {
            // //console.log(value, direction, movedKeys);
            // if(direction==="right")
            // {
            //     console.log('rightSvid:');
            //     console.log(this.formData);
            // }
            // else
            // {
            //     console.log('leftSvid:');
            //     console.log(this.formData);
            // }
        },
        initComboEqpType() {
            this.$api.eqpManagement.getAllEqpTypeInFact().then((res) => {
            let newList = [];
            this.$utils.toArray(res.data).forEach((item) => {
                newList.push({
                id: item.value,
                value: item.value,
                label: item.label,
                });
            });
            this.eqpTypeList = newList;
            }).catch((err)=>{
                console.log(err);
            });
        },        
        initComboEqpModel(elem) {
            this.$set(this.loadForm, "TRACE_ID", "");
            this.traceIdList = [];
            this.tableData = [];
            let eqpType = elem.value;
            this.$api.eqpManagement.getAllEqpModelInFact(eqpType).then((res) => {
                let newList = [];
                this.$utils.toArray(res.data).forEach((item) => {
                    newList.push({
                    id: item.value,
                    value: item.value,
                    label: item.label,
                    });
                });
                this.eqpModelList = newList;
                if (newList && newList.length > 0) {
                    this.$set(this.queryForm, "MODEL_ID", newList[0]["value"]);
                } else {
                    this.$set(this.queryForm, "MODEL_ID", "");
                }
            });
        },
        initComboEqpId(elem){
            this.$set(this.loadForm, "TRACE_ID", "");
            this.traceIdList = [];
            this.tableData = [];
            let modelId=elem.value
            let eqpType = this.$refs.queryForm.data.EQP_TYPE ? this.$refs.queryForm.data.EQP_TYPE : "";
            this.$api.eqpManagement.getAllEqpIdInFact(eqpType, modelId).then((res) => {
                let newList = [];
                newList.push({ id: "ALL", value: "ALL", label: "ALL" });
                if (res.status == "200" && res.statusText == "OK") {
                    this.$utils.toArray(res.data).forEach((item, index) => {
                        newList.push({
                            id: item.value,
                            value: item.value,
                            label: item.label,
                        });
                    });
                }
                this.eqpList = this.$utils.toArray(newList);
                if (newList && newList.length > 0) {
                    this.$set(this.queryForm, "EQP_ID", newList[0]["value"]);
                    this.queryEvent();
                } else {
                    this.$set(this.queryForm, "EQP_ID", "");
                }
            });
        },
        queryEvent(){
            if (this.queryForm.MODEL_ID.isNullOrWhiteSpace()) {
                this.$show.openWarning("请选择查询的设备类型")  //"请选择查询的设备类型"
                return
            }
            if (this.queryForm.EQP_ID.isNullOrWhiteSpace()) {
                this.$show.openWarning("请选择查询的设备编号")  //"请选择查询的设备编号"
                return
            }
            this.getTraceIdInFact();
            
            this.initCustFdcBaseParaCeid();
            this.initCustFdcBaseParaSvid();
            this.initPullDownGridVM();
        },
        getTraceIdInFact()
        {
            // 加载现存的 TraceId 列表
            this.traceIdList = [];
            this.tableData = [];
            let modelId = this.queryForm.MODEL_ID;
            let eqpId = this.queryForm.EQP_ID;

            this.$api.Fdc.GetAllTraceIdInFact(modelId, eqpId).then((res) => {
                let newList = [];
                // newList.push({ id: "ALL", value: "ALL", label: "ALL" });
                this.$utils.toArray(res.data).forEach((item) => {
                    newList.push({
                    id: item.value,
                    value: item.value,
                    label: item.label,
                    });
                });
                this.traceIdList = newList;
                if (newList && newList.length > 0) {
                    this.$set(this.loadForm, "TRACE_ID", newList[0]["value"]);
                } else {
                    this.$set(this.loadForm, "TRACE_ID", "");
                }
            });
        },
        loadEvent(){
            if (this.queryForm.MODEL_ID.isNullOrWhiteSpace()) {
                this.$show.openWarning("请选择查询的设备类型")  //"请选择查询的设备类型"
                return
            }
            if (this.queryForm.EQP_ID.isNullOrWhiteSpace()) {
                this.$show.openWarning("请选择查询的设备编号")  //"请选择查询的设备编号"
                return
            }
            if (this.loadForm.TRACE_ID.isNullOrWhiteSpace()) {
                this.$show.openWarning("请选择查询的TRACE_ID")  //"请选择查询的TRACE_ID"
                return
            }
            // 清除所有状态
            this.$refs.xTable.clearAll();
            // 获取新数据
            this.getTable();
        },
        reload() {
            // 清除所有状态
            this.$refs.xTable.clearAll();
            return this.getTable();
        },
        getTable() {
            this.tableData = [];
            let traceId = this.loadForm.TRACE_ID;
            let eqpId = this.queryForm.EQP_ID;
            let modelId = this.queryForm.MODEL_ID;

            let currentPage = this.tablePage1.currentPage
            let pageSize = this.tablePage1.pageSize

            this.$api.Fdc.GetCustFdcBaseRuleByTraceId(modelId,eqpId,traceId,currentPage,pageSize)
            .then(result => {
                if (result) {
                    if (result.data.IsOk) {
                        this.tableData = result.data.List;
                        this.tablePage1.totalResult = result.data.RecordsTotal;
                    } else {
                        this.tableData = [];
                        this.tablePage1.totalResult = 0;
                    }
                }
                
                this.loading = false;
            })

        },
        handlePageChange ({ currentPage, pageSize }) {
            this.tablePage1.currentPage = currentPage
            this.tablePage1.pageSize = pageSize
            this.getTable()
        },

        insertEvent(){
            this.isEditCustFdcBaseRule = false;
            this.showCustFdcBaseRule = true;

            if(!this.queryForm.EQP_TYPE||!this.queryForm.MODEL_ID||!this.queryForm.EQP_ID)
            {
                this.$show.openWarning("请先选定 EQP_ID ")  //"请选择查询的设备类型"
                return;
            }
            
            this.formData.EQP_TYPE = this.queryForm.EQP_TYPE; 
            this.formData.EQP_MODEL = this.queryForm.MODEL_ID; 
            this.formData.EQP_ID = this.queryForm.EQP_ID; 

            this.formData.TRACE_ID = "-1";   // TRACE_ID 为 -1 表示 新增  
            this.formData.FREQUENCY = "";
            this.formData.TIMEOUT = "";
            this.formData.START_CEID = [];
            this.formData.END_CEID = [];
            this.formData.SVID = [];            

            this.formData.TRACE_NAME='';
            this.formData.CONFIG_DESC='';
            this.formData.REPORT_ID='';

            this.formData.START_ALIAS='';
            this.formData.START_DESC='';
            this.formData.END_ALIAS='';
            this.formData.END_DESC='';
        },
        editEvent(row){
            this.isEditCustFdcBaseRule = true;
            this.showCustFdcBaseRule = true;
            
            this.formData.EQP_TYPE = row.EQP_TYPE; 
            this.formData.EQP_MODEL = row.EQP_MODEL; 
            this.formData.EQP_ID = row.EQP_ID; 

            this.formData.TRACE_ID = row.TRACE_ID;
            this.formData.FREQUENCY = row.FREQUENCY;
            this.formData.TIMEOUT = row.TIMEOUT;
            this.formData.START_CEID = [row.START_CEID];
            this.formData.END_CEID = [row.END_CEID];

            let svids = [];
            row.SVID_LIST.forEach((s)=>{
                svids.push(s.SVID);
            });

            this.formData.SVID = svids;   //['800004'];
            // this.validCeidStart();
            // this.formData.END_CEID = [row.END_CEID];

            this.formData.TRACE_NAME=row.TRACE_NAME;
            this.formData.CONFIG_DESC=row.CONFIG_DESC;
            this.formData.REPORT_ID=row.REPORT_ID;

            this.formData.START_ALIAS=row.START_ALIAS;
            this.formData.START_DESC=row.START_DESC;
            this.formData.END_ALIAS=row.END_ALIAS;
            this.formData.END_DESC=row.END_DESC;
        },

        validCeidStart(newVal, oldVal){
            this.ceidList.forEach((item)=>{
                item.disabled = false;
            });
            if(this.formData.START_CEID.length > 0) {
                let curStartKey = this.formData.START_CEID[this.formData.START_CEID.length-1];
                console.log(curStartKey);
                this.ceidList.forEach((item)=>{
                    if(item.key !== curStartKey){
                        item.disabled = true;
                    }
                });

                this.ceidEndList.forEach((item)=>{
                    if(item.key === curStartKey){
                        console.log(item.key);
                        item.disabled = true;
                    }
                });
            }

            if(this.formData.START_CEID.length == 0 && this.formData.END_CEID.length == 0)
            {
                let oldKey = oldVal[0];
                this.ceidEndList.forEach((item)=>{
                    if(item.key === oldKey){
                        console.log(item.key);
                        item.disabled = false;
                    }
                });
            }

            if(this.formData.START_CEID.length == 0 && this.formData.END_CEID.length > 0)
            {
                let endKey = this.formData.END_CEID[this.formData.END_CEID.length-1];
                this.ceidList.forEach((item)=>{
                    if(item.key === endKey){
                        console.log(item.key);
                        item.disabled = true;
                    }
                });
            }
        },
        validCeidEnd(newVal, oldVal){
            this.ceidEndList.forEach((item)=>{
                item.disabled = false;
            });
            if(this.formData.END_CEID.length > 0) {
                let curEndKey = this.formData.END_CEID[this.formData.END_CEID.length-1];
                console.log(curEndKey);
                this.ceidEndList.forEach((item)=>{
                    if(item.key !== curEndKey){
                        item.disabled = true;
                    }
                });
                this.ceidList.forEach((item)=>{
                    if(item.key === curEndKey){
                        console.log(item.key);
                        item.disabled = true;
                    }
                });
            }
            if(this.formData.END_CEID.length == 0 && this.formData.START_CEID.length == 0)
            {
                let oldKey = oldVal[0];
                this.ceidList.forEach((item)=>{
                    if(item.key === oldKey){
                        console.log(item.key);
                        item.disabled = false;
                    }
                });
            }

            if(this.formData.END_CEID.length == 0 && this.formData.START_CEID.length > 0)
            {
                let startKey = this.formData.START_CEID[this.formData.START_CEID.length-1];
                this.ceidEndList.forEach((item)=>{
                    if(item.key === startKey){
                        console.log(item.key);
                        item.disabled = true;
                    }
                });
            }
        },

        initCustFdcBaseParaCeid(){
            let modelId = this.queryForm.MODEL_ID;
            let paraAttr = "CEID";
            this.$api.Fdc.GetCustFdcBaseParaByAttr(modelId, paraAttr)
            .then(res => {
                let newList = [];
                let newEndList = [];
                this.$utils.toArray(res.data).forEach((item) => {
                    newList.push({
                    id: item.key,
                    key: item.key,
                    label: item.label,
                    disabled: false
                    });

                    newEndList.push({
                    id: item.key,
                    key: item.key,
                    label: item.label,
                    disabled: false
                    });
                });
                this.ceidList = newList;
                this.ceidEndList = newEndList;
            }).catch((err)=>{
                console.log(err);
            });
        },
        initCustFdcBaseParaSvid(){
            let modelId = this.queryForm.MODEL_ID;
            let paraAttr = "SVID";
            this.$api.Fdc.GetCustFdcBaseParaByAttr(modelId, paraAttr)
            .then(res => {
                let newList = [];
                this.$utils.toArray(res.data).forEach((item) => {
                    newList.push({
                    id: item.key,
                    key: item.key,
                    label: item.label,
                    });
                });
                this.svidList = newList;
            }).catch((err)=>{
                console.log(err);
            });
        },

        initPullDownGridVM(){
            this.pullDownGridList = [];
            let modelId = this.queryForm.MODEL_ID;
            this.$api.Fdc.GetEqpReportLink(modelId)
            .then(res => {
                this.pullDownGridList = res.data;
                this.pullDownGridFilterList = this.pullDownGridList.slice(0)
            }).catch((err)=>{
                console.log(err);
            });

            this.keyupEvent4();
        },

        submitEvent(){

            if((!this.formData.REPORT_ID) || (!this.pullDownGridFilterList.length>0))
            {
                this.$show.openWarning("请确认 REPORT_ID 是否都正确选取")  //"请选择查询的设备类型"
                return;
            }
            if((!this.formData.SVID.length>0) || !(this.formData.START_CEID.length===1) || !(this.formData.END_CEID.length===1))
            {
                this.$show.openWarning("请确认 START_CEID END_CEID SVID REPORT_ID 是否都正确选取")  //"请选择查询的设备类型"
                return;
            }

            this.loading = true;
            console.log(this.formData);


            let submitSvids = [];
            this.formData.SVID.forEach((s)=>{
                submitSvids.push({
                    TRACE_ID : this.formData.TRACE_ID,
                    SVID : s,
                    SVID_DESC : ''
                });
            });

            let submitObj = {
                EQP_TYPE : this.formData.EQP_TYPE,
                EQP_MODEL : this.formData.EQP_MODEL,
                EQP_ID : this.formData.EQP_ID,

                TRACE_ID : this.formData.TRACE_ID,
                FREQUENCY : this.formData.FREQUENCY,
                TIMEOUT : this.formData.TIMEOUT,
                START_CEID : this.formData.START_CEID[0],
                END_CEID : this.formData.END_CEID[0],

                SVID_LIST : submitSvids,

                TRACE_NAME: this.formData.TRACE_NAME,
                CONFIG_DESC: this.formData.CONFIG_DESC,
                REPORT_ID: this.formData.REPORT_ID,

                START_ALIAS: this.formData.START_ALIAS,
                START_DESC: this.formData.START_DESC,
                END_ALIAS: this.formData.END_ALIAS,
                END_DESC: this.formData.END_DESC,

                IS_NEW: !this.isEditCustFdcBaseRule
            }

            this.$api.Fdc.SaveCustFdcBaseRule(submitObj).then((result) => {
                if (result) {
                    console.log(result)
                    if (result.data.IsOk === true) {
                        this.$show.execSuccess();
                        this.queryEvent();
                        //this.getTable();
                        this.showCustFdcBaseRule = false
                    } else if (result.data.IsOk === false) {
                        this.$show.openFailed(result.data.Msg)
                    }
                    this.loading = false;
                }
            })
            .catch((e) => {
                this.$show.execfailed();
                this.loading = false;
            })

        },

        
        focusEvent4 () {
            this.$refs.xDown4.showPanel()
        },
        keyupEvent4 () {
            const { data } = this
            this.loading4 = true
            setTimeout(() => {
                this.loading4 = false
                console.log("this.formData.REPORT_ID");
                console.log(this.formData.REPORT_ID);
                if (this.formData.REPORT_ID) {
                    this.pullDownGridFilterList = this.pullDownGridList.filter(row => row.RPTID.indexOf(this.formData.REPORT_ID) > -1)
                } else {
                    this.pullDownGridFilterList = this.pullDownGridList.slice(0)
                }
            }, 300)
        },
        suffixClick4 () {
            this.$refs.xDown4.togglePanel()
        },
        cellClickEvent4 ({ row, column }) {
            console.log(column);
            if(column.title === "RPTID"){
                this.formData.REPORT_ID = row.RPTID
                this.$refs.xDown4.hidePanel()
            }
        },
        pageChangeEvent4 ({ currentPage, pageSize }) {
            this.tablePage4.currentPage = currentPage
            this.tablePage4.pageSize = pageSize
        }

    },
    watch: {
        "queryForm.EQP_TYPE": {
            handler(newVal, oldVal) {
                this.initComboEqpModel({ value: newVal, $event: MouseEvent });
            },
        },
        "queryForm.MODEL_ID": {
            handler(newVal, oldVal) {
                this.initComboEqpId({ value: newVal, $event: MouseEvent });
            },
        },
        "queryForm.EQP_ID": {
            handler(newVal, oldVal) {
                this.queryEvent();
            },
        },

        "formData.START_CEID": {
            handler(newVal, oldVal) {
                this.validCeidStart(newVal, oldVal);
            },
        },
        "formData.END_CEID": {
            handler(newVal, oldVal) {
                this.validCeidEnd(newVal, oldVal);
            },
        },
        "formData.REPORT_ID": {
            handler(newVal, oldVal) {
                this.keyupEvent4();
            },
        },
    },
};
</script>

<style type="scss" scope>

.fdcCfg .el-transfer-panel {
    border: 1px solid #EBEEF5;
    border-radius: 4px;
    overflow: hidden;
    background: #FFF;
    display: inline-block;
    vertical-align: middle;
    width: 400px;
    max-height: 100%;
    -webkit-box-sizing: border-box;
    box-sizing: border-box;
    position: relative;
}

.fdcCfg .expand-wrapper {
    padding: 20px;
}

.my-dropdown4 {
    width: 800px;
    height: 400px;
    background-color: #fff;
    box-shadow: 0 0 6px 2px rgba(0, 0, 0, 0.1);
}

</style>
