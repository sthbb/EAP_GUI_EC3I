<template>
    <div :style="conHeight" class="contents">
        <el-link :underline="false" style="margin:0 10px 0 10px">主键：</el-link>
        <el-input
                style="width: 150px"
                placeholder="请输入内容"
                v-model="QueryId"
                clearable>
        </el-input>
        <el-button type="primary" style="margin: 0  20px" @click.native.prevent="getWebQueryListByQueryId">{{$t('btn_strip_original_query')}}</el-button>
        <vxe-table
                :height="tableHeight"
                border
                resizable
                tree-config
                keep-source
                show-overflow = "ellipsis"
                highlight-current-row
                ref="xTable"
                :toolbar="{id: 'toolbarMenu', refresh: true, export: true, zoom: true}"
                :edit-config="{trigger: 'manual', mode: 'row', showStatus: true,autoClear: false}"
                :radio-config="{checkMethod: checkRadioMethod}"
                :data="WebQueryData"
                @current-change="currentChangeEvent"
                @radio-change="radioChangeEvent">
            <vxe-table-column type="radio" width="5%">
                <template v-slot:header>
                    <vxe-button type="text" @click="clearRadioRowEevnt" :disabled="!selectRow">{{$t('tb_btn_cancel')}}</vxe-button>
                </template>
            </vxe-table-column>
            <vxe-table-column field="QueryID" width="15%" :title="$t('tb_key')" :filters="[{data: null}]" :filter-render="{name: 'f_input'}"></vxe-table-column>
            <vxe-table-column field="QueryStr" width="40%" :title="$t('tb_value')"></vxe-table-column>
            <vxe-table-column field="Version" width="10%" :title="$t('tb_version')"></vxe-table-column>
            <vxe-table-column field="SqlType" width="20%" :title="$t('tb_sqltype')"></vxe-table-column>
            <vxe-table-column width="10%" :title="$t('a_action')" align="center"
                              :edit-render="{name: 'action_edit_sfmList',delEvent:del}"></vxe-table-column>
        </vxe-table>
        <div>
            <div class="detailData">
                <p style="float: left">{{$t('tb_key') + ":"}}</p>
                <vxe-input readonly v-model="edtKey" style="float:left;"></vxe-input>
                <vxe-button type="button" size="medium" status="success" @click="rowEdtFun">{{$t('btn_load_sfm')}}</vxe-button>
                <vxe-button type="button" size="medium" status="warning" @click="edtSaveFun">{{$t('btn_save_sfm')}}</vxe-button>
            </div>
            <div style="float:left; width: 100%;">
                <p>{{$t('tb_value') + ":"}}</p>
                <el-input style="height: 100%" type="textarea" :rows="edtRowHeight" v-model="edtDetail">
                </el-input>
            </div>
        </div>
        <vxe-modal v-model="showDetails" :title="$t('tg_sfm_showDetail')" width="1250px" height="700px" :mask="false" :lock-view="false" resize>
            <div class="detailData">
                <p style="float: left">{{$t('tg_sfm_filename')}}</p>
                <vxe-input readonly v-model="detailFileName" style="float:left;"></vxe-input>
            </div>
            <div style="float:left; width: 100%;">
                <p>{{$t('tg_sfm_filecontent')}}</p>
                <el-input style="height: 100%" type="textarea" :rows="24" v-model="detailFileDetail">
                </el-input>
            </div>
        </vxe-modal>
    </div>
</template>

<script>
    export default {
        data() {
            return {
                conHeight: {
                    height: ''
                },
                // tableHeight: window.innerHeight - 490,
                tableHeight: (window.innerHeight - 90) * 30 / 100,
                loading: false,
                WebQueryData: [{QueryID: '', QueryStr: '',Version:'',SqlType:''}],
                formData: {QueryID: '',QueryStr: '',Version:''},
                fileContent:'',
                detailFileName:'',
                detailFileDetail:'',
                showDetails: false,
                selectRow: null,
                QueryId:'',

                //20201105
                //screenWidth: document.body.clientWidth,   // 这里是给到了一个默认值
                screenHeight: document.body.clientHeight,   // 这里是给到了一个默认值
                edtKey: '',
                edtDetail: '',
                edtRowHeight: ((window.innerHeight - 90) * 60 / 100) / 24 - 1,
                conHeight: window.innerHeight - 150
            }
        },
        created() {
            this.getWebQueryList()
        },
        methods: {
            getHeight() {
                this.conHeight.height = window.innerHeight - 150 + 'px';
            },
            getWebQueryList() {
            
                this.$api.Ept.getWebQueryList().then(res => {
                    console.log(res.data);
                    
                    this.WebQueryData = res.data;
                })
            },
            reload() {
                // 清除所有状态
                this.$refs.xTable.clearAll();
                return this.getWebQueryList();
            },
            del(row) {
                let key = row.QueryID;
                let Version = row.Version;
                this.$XModal.confirm(this.$t('alert_sfm_004')).then(type => {   // '您确定要删除数据吗?'
                    if (type === 'confirm') {
                        this.$api.Ept.DelWebQuery(key,Version)
                            .then(result => {
                                if (result) {
                                    this.reload();
                                    this.$show.execSuccess();
                                }
                            }).catch(function (error) {
                            console.log(error);
                            this.$show.execfailed();
                        })
                    }
                })
            },
            cellClickEvent () {
                // console.log('单元格点击事件')
            },
            radioChangeEvent ({ row, $rowIndex }) {
                this.selectRow = row
                this.$refs.xTable.setCurrentRow(this.WebQueryData[$rowIndex])
            },
            clearRadioRowEevnt () {
                this.selectRow = null
                this.$refs.xTable.clearRadioRow()
                this.$refs.xTable.setCurrentRow(null)
                this.$refs.xTable.setRadioRow(null)
            },
            currentChangeEvent ({ row, $rowIndex }) {
                this.$refs.xTable.setRadioRow(this.WebQueryData[$rowIndex])
                this.selectRow = row.Key !== 'autorepXXX' ? row : this.selectRow
            },
            setSingleRow(setRowId){
                this.$refs.xTable.setRadioRow(this.WebQueryData[setRowId])
                this.$refs.xTable.setCurrentRow(this.WebQueryData[setRowId])
                this.selectRow = this.WebQueryData[setRowId]
            },
            checkRadioMethod ({ row }) {
                return row.Key !== 'autorepXXX'
            },
            rowEdtFun () {
                // Todo Value 得从后台重新获取  20201117 Rosicky
                if(this.selectRow){
                    this.$api.Ept.expWebQFun(this.selectRow.QueryID,this.selectRow.Version).then((response) => {

                        if(response.data.length <= 0) {
                            this.$show.not_find_data();
                        }
                        else{
                            this.edtKey = response.data[0].QueryID
                            this.edtDetail = response.data[0].QueryStr
                            this.edtVersion = response.data[0].Version
                        }
                    })
                        .catch((e) => {
                            this.$show.not_find_data();
                            console.error("修改失败", e)
                        })
                }
                else
                {
                    this.$XModal.alert(this.$t('alert_sfm_005'));   // "请选择需要修改的行再重试"
                }
            },
            edtSaveFun () {
                if (this.edtKey === '') {
                    this.$XModal.alert(this.$t('alert_sfm_006'));   // "主键为空，请选择需要修改的行，并点击载入所选"
                    return
                }
                if (this.edtDetail === '') {
                    this.$XModal.alert(this.$t('alert_sfm_007'));    // "内容为空，请选择需要修改的行，并点击载入所选"
                    return
                }

                let hasKey = false;
                for (let i in this.WebQueryData)
                {
                    if (this.WebQueryData[i].QueryID === this.edtKey)
                    {
                        //this.$XModal.alert("当前表里已经存在 Key：" + this.formData.key +",请确认！");
                        hasKey = true;
                        //return;
                        break;
                    }
                }
                if(!hasKey) {
                    this.$XModal.alert(this.$t('alert_sfm_008') + this.edtKey);    // "当前表里不存在 Key：" + this.edtKey +",请确认！"
                    return;
                }

                var formData = new FormData();
                formData.append('fileKey',this.edtKey);
                formData.append('fileContent',this.edtDetail);
                formData.append("fileVersion",this.edtVersion)

                this.$api.Ept.SaveWebQList(formData)
                    .then(() => {
                        this.reload();
                        this.$show.saveSuccess();
                        this.edtKey = '';
                        this.edtDetail = '';
                    })
                    .catch((e) => {
                        this.$show.savefailed();
                        console.error("修改失败", e)
                    })
            },
            getWebQueryListByQueryId(){
                return new Promise(resolve=>{
                    this.$api.Ept.getWebQueryListByQueryId(this.QueryId).then(res=>{
                        this.WebQueryData = res.data;
                    })
                });
            },
        },
        mounted () {
            const that = this
            window.onresize = () => {
                return (() => {
                    window.screenHeight = document.body.clientHeight
                    that.screenHeight = window.screenHeight
                    this.tableHeight = (window.innerHeight - 90) * 30 / 100
                    this.conHeight = window.innerHeight - 150
                    this.edtRowHeight = ((window.innerHeight - 90) * 60 / 100) / 24 - 1
                })()
            }
        }
    }
</script>

<style lang="scss" scoped>
    .contents {
        width: 100%;

        .vxe-form {
            background-color: #F0F0F0;

            .el-tag {
                margin-right: 15px;
            }
        }
    }
    .detailData{
        height: 40px;
        line-height: 36px;
        p{
            margin-right: 10px;
        }
    }
</style>