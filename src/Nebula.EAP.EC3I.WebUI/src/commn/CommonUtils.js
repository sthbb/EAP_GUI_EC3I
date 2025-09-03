

let CommonUtils ={
    // EqpType:{
    //     BackGrind:'BackGrind',
    //     LaserSaw:'LaserSaw',
    //     WaferSaw:'WaferSaw'
    // },
    // facInfo:[
    //     {
    //         value:"FAC_1",
    //         label:"A1"
    //     },{
    //         value:"FAC_2",
    //         label:"A2"
    //     },{
    //         value:"FAC_1_1",
    //         label:"A1-1"
    //     },{
    //         value:"FAC_1_2",
    //         label:"A1-2"
    //     },{
    //         value:"FAC_2_1",
    //         label:"A2-1"
    //     },{
    //         value:"FAC_2_2",
    //         label:"A2-2"
    //     },{
    //         value:"FAC_2_3",
    //         label:"A2-3"
    //     }, {
    //         value: "FAC_2_4",
    //         label: "A2-4"
    //     }],
    // partitionFacInfo:[
    //     {
    //         value: "FAC_1_1",
    //         label: "A1-1"
    //     }, {
    //         value: "FAC_1_2",
    //         label: "A1-2"
    //     }, {
    //         value: "FAC_2_1",
    //         label: "A2-1"
    //     }, {
    //         value: "FAC_2_2",
    //         label: "A2-2"
    //     }, {
    //         value: "FAC_2_3",
    //         label: "A2-3"
    //     }, {
    //         value: "FAC_2_4",
    //         label: "A2-4"
    //     }],
    // partitionF2FacInfo:[
    //     {
    //         value:"FAC_1",
    //         label:"A1"
    //     }, {
    //         value:"FAC_2",
    //         label:"A2"
    //     }, {
    //         value:"FAC_2_1",
    //         label:"A2-1"
    //     }, {
    //         value:"FAC_2_2",
    //         label:"A2-2"
    //     }, {
    //         value:"FAC_2_3",
    //         label:"A2-3"
    //     }, {
    //         value:"FAC_2_4",
    //         label:"A2-4"
    //     }],
    isSaveAlarmAction:[
        {
            value:"YES",
            label:"是"
        },{
            value:"NO",
            label:"否"
        }],
    allActionId:[
        {
            value:"ALARM_SPEC",
            label:"重复报警锁机管理"
        }
    ],
    allAuditMode:[
        {
            value:"FirstLevelUser",
            label:"一级审核人员"
        },
        {
            value:"SecondLevelUser",
            label:"二级审核人员"
        }
    ],
    alarmState:[{
        value:"A,O1",
        label:"A,O1"
    },{
        value:"Y",
        label:"Y"
    },{
        value:"N",
        label:"N"
    }],
    uuid:'',
    appVersion:'',
    theme:[
        {
            value:"Light",
            label:"浅色"
        },{
            value:"Dark",
            label:"深色"
        }],
    EwiState:[{
        value:"ALL",
        label:"ALL"
    },{
        value:"Y",
        label:"Y"
    },{
        value:"A",
        label:"A"
    },{
        value:"O",
        label:"O"
    },{
        value:"N",
        label:"N"
    }],
}

const  BoardData={
    effData:{},
    mtbaData:{},
    allOeeData:{}
}
export default {
    install: function (Vue) {
        Vue.prototype.$CommonUtils= CommonUtils;
        Vue.prototype.$BoardData= BoardData;
    },
}