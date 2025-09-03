<template>
    <div id="app">
        <el-row>
            <el-col :span="4">
                <el-button type="success" @click="ConfigUpdate()">修改</el-button>
            </el-col>
        </el-row>
        <el-row>
            <v-stripmap id="stripmap"
                        ref="stripMapView"
                        :cellGrades = "cellGrades"
                        :row="row"
                        :column="column"
                        :block="block"
                        :goodCode="goodCode"
                        :dummyCode="dummyCode"
                        :modifyCode="modifyCode"
                        :interactive="interactive"
                        :ww="ww"
                        :gap="gap"
                        @handlemodified="handleModifyMap">
            </v-stripmap>
        </el-row>
    </div>
</template>

<script>
    import drawMap from "@/component/VStrip.vue"
    export default {
        name:"stripMapMove",
        data(){
            return{
                cellGrades:"100,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,0,0,0,300,0,0,0,0,0,0,0,0,0,R,0,0,300,0",
                row:16,
                column:16,
                block:2,
                goodCode:"0",
                dummyCode:"300",
                modifyCode:"",
                interactive:true,
                ww:20,
                gap:2,
            }
        },
         components:{
             'v-stripmap':drawMap
         },
        methods:{
            ConfigUpdate(){
                this.$refs.stripMapView.ConfigSave();
            },
            handleModifyMap(val){
                console.log(val)
            },

        }
    }
</script>

<style lang="scss" scoped>
    .dashboard {
        &-container {
            margin: 30px;
        }

        &-text {
            font-size: 30px;
            line-height: 46px;
        }
    }
</style>