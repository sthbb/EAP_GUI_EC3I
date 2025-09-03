<template>
    <el-container style="width: 100%; min-width: 350px;overflow-y: auto; height: 450px;padding: 8px;" class="testclass">
        <div style="margin: 0 2px" id="time-line">
            <el-timeline>
                <el-timeline-item center :type="item.STEP_ID != selectedstepId.value ? '' : 'primary'"
                    v-for="(item, index) in tableData" :key="index">
                    <template #default>
                        <p class="step" :id="item.STEP_ID">{{ item.STEP_NAME }}</p>
                        <p class="create_time" v-if="!item.IS_HANDLE">
                            <i></i>{{ $t("lbl_has_send") }}:{{ item.CREATE_TIME }}
                        </p>
                        <div class="content" :style="[
                            item.STEP_ID != selectedstepId.value ? '' : 'border-color:#409eff',
                        ]">
                            <h4>
                                {{ item.ACTION_NAME }}
                            </h4>
                            <p class="opinion" v-if="item.IS_HANDLE">{{ item.COMMENTS }}</p>
                            <p class="opinion" v-else>
                                {{ item.HANDLER_NAME }}&nbsp;{{ $t("lbl_handling") }}....
                            </p>
                            <h4 class="handle" v-if="!(index == tableData.length - 1 && isprocessEnd) &&
                                item.IS_HANDLE
                                ">
                                {{ $t("process_user") }}：{{ item.HANDLER_NAME }}
                            </h4>
                        </div>
                        <div class="footer" v-if="item.IS_HANDLE">
                            <p class="finish_time">
                                <i class="el-icon-time">{{ item.FINISH_TIME }}</i>
                            </p>
                            <p class="used_mins">
                                <i style="margin-right: 12px;"></i>{{ $t("lbl_used_mins") }}(min):{{ item.USED_MINS }}
                            </p>
                        </div>
                    </template>
                </el-timeline-item>
            </el-timeline>
        </div>
    </el-container>
</template>

<script>
export default {
  name: "timelinesteps",
  props: {
    tableData: {
        type: Array,
        default: () => [],
    },
    isprocessEnd: {
        type: Boolean,
        default: () => false,
    },
    currentNodeId: {
        type: String,
        default: () => ''
    }
  },
  data(){
    return{
        selectedstepId: ''
    }
  },
  watch: {
    "currentNodeId": {
      handler(newVal, oldVal) {
        this.setCurrentNode(newVal)
      }
    }
  },
  methods: {
    setCurrentNode(nodeid) {
        let pageH = document.body.clientHeight * 0.5;
        let tempData = JSON.parse(JSON.stringify(tableData));

        const lastIndex = tempData.reverse().findIndex(item => item.WFNODE_ID === nodeid);
        const index = lastIndex !== -1 ? tempData.length - 1 - lastIndex : -1; 

        var scrollTopIndex = index * 120 * 1.5 - pageH;
        if (scrollTopIndex > 0) {
            document.getElementsByClassName("testclass")[0].scrollTop = scrollTopIndex;
        }

        let selectedstep = tableData
            .filter((item) => item.IS_IN_USE == true)
            .find((item) => item.WFNODE_ID == nodeid);
        if (selectedstep != undefined) {
            selectedstepId.value = selectedstep.STEP_ID;
        }
    }
  }
}
</script>

<style lang="scss" scoped>
.selectedColor {
    border-color: greenl;
}

.create_time {
    text-align: right;
    color: #909399;
}

#time-line {
    .step {
        position: absolute;
        top: 48px;
        width: 85px;
        font-weight: bolder;
        right: 250px;
        text-align: right;
    }

    .footer {
        color: #909399;

        .finish_time {
            display: inline-block;
            float: left;
        }

        .used_mins {
            display: inline-block;
            float: right;
        }
    }

    .content {
        box-sizing: border-box;
        border: 1px solid rgb(228, 231, 237);

        padding: 8px;
        border-radius: 0 0 6px 6px;
        box-shadow: 2px 2px 10px 3px rgb(228, 231, 237);
        margin: 7px 0px;

        p {
            padding: 2px;
        }

        .opinion {
            color: gray;
        }

        .handle {
            text-align: right;
            text-indent: 2em;
        }
    }

    .el-timeline {
        margin-left: 85px;
    }
}
</style>