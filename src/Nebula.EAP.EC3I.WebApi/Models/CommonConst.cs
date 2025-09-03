using System;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public enum MessageType
    {
        /// <summary>
        /// 
        /// </summary>
        Error = 1,
        /// <summary>
        /// 
        /// </summary>
        Warning = 2,
        /// <summary>
        /// 
        /// </summary>
        Information = 3,
        /// <summary>
        /// 
        /// </summary>
        Question = 4,
        /// <summary>
        /// 
        /// </summary>
        Success = 5
    }
    /// <summary>
    /// 
    /// </summary>
    public class CommonConst
    {
        /// <summary>
        /// 新加的 Endura_Multi_Cathode 方便测试 
        /// </summary>
        public static List<string> ModelList { get; set; } = new() { "AD8312PLUS", "AD830", "AD838", "HX2100TRI", "HX2100TW", "HX3100SP2", "HX3600A", "Endura_Multi_Cathode" };

        /*** private static CommonConst m_This;***/
        /***
        //public static readonly Image Connected = global::Nebula.Common.Properties.Resources._22;
        //public static readonly Image Disconnected = global::Nebula.Common.Properties.Resources._20;***/
        /***
        //public static Color LOTSTART_COLOR = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
        //public static Color PASS = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
        //public static Color LOTEND_COLOR = Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(236)))), ((int)(((byte)(82)))));
        //public static Color FAIL = Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(10)))), ((int)(((byte)(0)))));
        //public static Color SETUP_COLOR = Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(118)))), ((int)(((byte)(191)))));
        //public static Color PPDOWN_COLOR = Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(118)))), ((int)(((byte)(191)))));
        ***/
        /***
        private string messageCaption;
        private string messageText; ***/
        /// <summary>
        /// 菜单类型
        /// </summary>
        public struct MenuType
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Folder = "F";
            /// <summary>
            /// 
            /// </summary>
            public const string Frame = "A";
            /// <summary>
            /// 
            /// </summary>
            public const string PopUp = "P";
        }
        /// <summary>
        /// 连接状态
        /// </summary>
        public struct ConnectStatus
        {
            /// <summary>
            /// 已连接
            /// </summary>
            public const string CONNECTED = "Connected";
            /// <summary>
            /// 未连接
            /// </summary>
            public const string DISCONNECTED = "Disconnected";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct ProcessState
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PROD = "PROD";
            /// <summary>
            /// 
            /// </summary>
            public const string IDLE = "IDLE";
            /// <summary>
            /// 
            /// </summary>
            public const string DOWN = "DOWN";
            /// <summary>
            /// 报警
            /// </summary>
            public const string ALARM = "ALARM";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct ActionType
        {
            /// <summary>
            /// LOT 开始
            /// </summary>
            public const string LOTSTART = "LOT 开始";
            /// <summary>
            /// LOT 结束
            /// </summary>
            public const string LOTEND = "LOT 结束";
            /// <summary>
            /// SETUP
            /// </summary>
            public const string SETUP = "SETUP";
            /// <summary>
            /// 程序下载
            /// </summary>
            public const string PPDOWN = "程序下载";
            /// <summary>
            /// 2D 结束
            /// </summary>
            public const string LFOUT = "2D 结束";
            /// <summary>
            /// 2D 删除
            /// </summary>
            public const string LFDELETE = "2D 删除";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct WebServiceName
        {
            /// <summary>
            /// 
            /// </summary>
            public const string RMSHost = "EAPHostWebService";       //http://locahost/RMSHostWebService/Service.asmx
        }
        /// <summary>
        /// 参数类型
        /// </summary>
        public struct ArgumentType
        {
            /// <summary>
            /// 
            /// </summary>
            public const string NormalString = "string";
            /// <summary>
            /// 
            /// </summary>
            public const string RefString = "string&";
            /// <summary>
            /// 
            /// </summary>
            public const string NormalInt = "int";
            /// <summary>
            /// 
            /// </summary>
            public const string RefInt = "int&";
            /// <summary>
            /// 
            /// </summary>
            public const string NormalBool = "bool";
            /// <summary>
            /// 
            /// </summary>
            public const string RefBool = "bool&";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct CemsStatus
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PROD = "PROD";
            /// <summary>
            /// 
            /// </summary>
            public const string CLEANING = "CLEANING";
            /// <summary>
            /// 
            /// </summary>
            public const string ENG = "ENG";
            /// <summary>
            /// 
            /// </summary>
            public const string MCWT = "MCWT";
            /// <summary>
            /// 
            /// </summary>
            public const string SHIFTWT = "SHIFTWT";
            /// <summary>
            /// 
            /// </summary>
            public const string IDLE = "IDLE";
            /// <summary>
            /// 
            /// </summary>
            public const string LOTWAIT = "LOTWAIT";
            /// <summary>
            /// 
            /// </summary>
            public const string DOWNALARM = "DOWNALARM";
            /// <summary>
            /// 
            /// </summary>
            public const string DNREP = "DNREP";
            /// <summary>
            /// 
            /// </summary>
            public const string DNREPBO = "DNREPBO";
            /// <summary>
            /// 
            /// </summary>
            public const string DNREPWT = "DNREPWT";
            /// <summary>
            /// 
            /// </summary>
            public const string DOWNASSIST = "DOWNASSIST";
            /// <summary>
            /// 
            /// </summary>
            public const string PM = "PM";
            /// <summary>
            /// 
            /// </summary>
            public const string PMBO = "PMBO";
            /// <summary>
            /// 
            /// </summary>
            public const string PMWT = "PMWT";
            /// <summary>
            /// 
            /// </summary>
            public const string SETUP = "SETUP";
            /// <summary>
            /// 
            /// </summary>
            public const string SETUPBO = "SETUPBO";
            /// <summary>
            /// 
            /// </summary>
            public const string SETUPWT = "SETUPWT";
            /// <summary>
            /// 
            /// </summary>
            public const string SPC = "SPC";
            /// <summary>
            /// 
            /// </summary>
            public const string SPCBO = "SPCBO";
            /// <summary>
            /// 
            /// </summary>
            public const string SPCWT = "SPCWT";
            /// <summary>
            /// 
            /// </summary>
            public const string DOWNSETUP = "DOWNSETUP";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct EVENT_NAME
        {
            /// <summary>
            /// 
            /// </summary>
            public const string StripIn = "StripIn";
            /// <summary>
            /// 
            /// </summary>
            public const string StripOut = "StripOut";
            /// <summary>
            /// 
            /// </summary>
            public const string StripDelete = "StripDelete";
            /// <summary>
            /// 
            /// </summary>
            public const string StripModify = "StripModify";
            /// <summary>
            /// 
            /// </summary>
            public const string StripRevert = "StripRevert";
            /// <summary>
            /// 
            /// </summary>
            public const string StripCreate = "StripCreate";
            /// <summary>
            /// 
            /// </summary>
            public const string StripMerge = "StripMerge";//FROM  EES
            /// <summary>
            /// 
            /// </summary>
            public const string StripManualOut = "StripManualOut";
            /// <summary>
            /// 
            /// </summary>
            public const string StripMapMKTrackIn = "StripMapMKTrackIn";
            /// <summary>
            /// 
            /// </summary>
            public const string StripLotMerge = "StripLotMerge";
            /// <summary>
            /// 
            /// </summary>
            public const string StripMoveToUnload = "StripMoveToUnload";
            /// <summary>
            /// 
            /// </summary>
            public const string TrackIn = "TrackIn";
            /// <summary>
            /// 
            /// </summary>
            public const string TrackOut = "TrackOut";
            /// <summary>
            /// 
            /// </summary>
            public const string TrackIn_Cancle = "TrackIn_Cancle";
            /// <summary>
            /// 
            /// </summary>
            public const string LotReserve = "LotReserve";
            /// <summary>
            /// 
            /// </summary>
            public const string LotReserveCancel = "LotReserveCancel";
            /// <summary>
            /// 
            /// </summary>
            public const string Insert = "Insert";
            /// <summary>
            /// 
            /// </summary>
            public const string Delete = "Delete";
            /// <summary>
            /// 
            /// </summary>
            public const string Update = "Update";
            /// <summary>
            /// 
            /// </summary>
            public const string ApproveRecipe = "ApproveRecipe"; //FROM EES SERVER
            /// <summary>
            /// 系统导入
            /// </summary>
            public const string Import = "Import";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct Models
        {
            /// <summary>
            /// 
            /// </summary>
            public const string DGP8761 = "DGP8761";
            /// <summary>
            /// 
            /// </summary>
            public const string HANMI_A110 = "HANMI_A110";
            /// <summary>
            /// 
            /// </summary>
            public const string MVP_850G = "MVP_850G";
            /// <summary>
            /// 
            /// </summary>
            public const string ICONNPLUS = "ICONNPLUS";
            /// <summary>
            /// 
            /// </summary>
            public const string DFD6361 = "DFD6361";
            /// <summary>
            /// 
            /// </summary>
            public const string DFL7161 = "DFL7161";
            /// <summary>
            /// 
            /// </summary>
            public const string ESEC2100 = "ESEC2100";
            /// <summary>
            /// 
            /// </summary>
            public const string AD8312PLUS = "AD8312PLUS";
            /// <summary>
            /// 
            /// </summary>
            public const string YPM1180 = "YPM1180";
            /// <summary>
            /// 
            /// </summary>
            public const string Y1R1060 = "Y1R1060";
            /// <summary>
            /// 
            /// </summary>
            public const string COSMO_TFLEX120 = "COSMO_TFLEX120";
            /// <summary>
            /// 
            /// </summary>
            public const string FMS3040 = "FMS3040";
            /// <summary>
            /// 
            /// </summary>
            public const string HANMI_2WDA = "HANMI_2WDA";
            /// <summary>
            /// 
            /// </summary>
            public const string DFD6750 = "DFD6750";
            /// <summary>
            /// 
            /// </summary>
            public const string DEK = "DEK";
            /// <summary>
            /// 
            /// </summary>
            public const string MK5_1913 = "MK5_1913";
            /// <summary>
            /// 
            /// </summary>
            public const string AU800_PLUS = "AU800_PLUS";
            /// <summary>
            /// 
            /// </summary>
            public const string HTAF1_7120 = "HTAF1_7120";
            /// <summary>
            /// 
            /// </summary>
            public const string AMS_LM = "AMS_LM";
            /// <summary>
            /// 
            /// </summary>
            public const string MC1040 = "MC1040";
            /// <summary>
            /// 
            /// </summary>
            public const string ICOS_T380 = "ICOS_T380";
            /// <summary>
            /// 
            /// </summary>
            public const string DR3000 = "DR3000";
            /// <summary>
            /// 
            /// </summary>
            public const string RAPID = "RAPID";
            /// <summary>
            /// 
            /// </summary>
            public const string DS2W = "DS2W";
            /// <summary>
            /// 
            /// </summary>
            public const string DS3W = "DS3W";
            /// <summary>
            /// 
            /// </summary>
            public const string NXTIII = "NXTIII";
            /// <summary>
            /// 
            /// </summary>
            public const string WEFC_3550SC = "WEFC_3550SC";
            /// <summary>
            /// 
            /// </summary>
            public const string VSP_88D_Neo1_F = "VSP_88D_Neo1_F";
            /// <summary>
            /// 
            /// </summary>
            public const string HITACHI830P = "HITACHI830P";
            /// <summary>
            /// 
            /// </summary>
            public const string MARKER = "MARKER";
            /// <summary>
            /// 
            /// </summary>
            public const string LASER = "LASER";
            /// <summary>
            /// 
            /// </summary>
            public const string TX2I = "TX2I";
            /// <summary>
            /// 
            /// </summary>
            public const string TX2V2 = "TX2V2";
            /// <summary>
            /// 
            /// </summary>
            public const string RAD3520 = "RAD3520";
            /// <summary>
            /// 
            /// </summary>
            public const string GNX300B = "GNX300B";
            /// <summary>
            /// 
            /// </summary>
            public const string CONNXPLUS = "CONNXPLUS"; //FROM EES SERVER
            /// <summary>
            /// 
            /// </summary>
            public const string KATALYST = "KATALYST";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct EQP_TYPE
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Laser = "2DLaser";
            /// <summary>
            /// 
            /// </summary>
            public const string DieBond = "DieBond";
            /// <summary>
            /// 
            /// </summary>
            public const string WireBond = "WireBond";
            /// <summary>
            /// 
            /// </summary>
            public const string SMV_AOI = "SMV_AOI";
            /// <summary>
            /// 
            /// </summary>
            public const string FlipChip = "FlipChip";
            /// <summary>
            /// 
            /// </summary>
            public const string MVP_850G = "MVP_850G";
            /// <summary>
            /// 
            /// </summary>
            public const string BallMount = "BallMount";
            /// <summary>
            /// 
            /// </summary>
            public const string Mold = "Mold";
            /// <summary>
            /// 
            /// </summary>
            public const string WB_Plasma = "WB_Plasma";
            /// <summary>
            /// 
            /// </summary>
            public const string MD_Plasma = "MD_Plasma";
            /// <summary>
            /// 
            /// </summary>
            public const string FC_Plasma = "FC_Plasma";
        }
       /// <summary>
       /// 
       /// </summary>
        public struct EqpState
        {
            /// <summary>
            /// 
            /// </summary>
            public const string RUN = "RUN";
            /// <summary>
            /// 
            /// </summary>
            public const string IDLE = "IDLE";
            /// <summary>
            /// 
            /// </summary>
            public const string DOWN = "DOWN";
            /// <summary>
            /// 
            /// </summary>
            public const string PM = "PM";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct ControlState
        {
            /// <summary>
            /// 
            /// </summary>
            public const string OFFLINE = "OFFLINE";
            /// <summary>
            /// 
            /// </summary>
            public const string REMOTE = "REMOTE";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct LotStatus
        {
            /// <summary>
            /// 
            /// </summary>
            public const string LotReserve = "LR";
            /// <summary>
            /// 
            /// </summary>
            public const string LotReserveCancel = "LRC";
            /// <summary>
            /// 
            /// </summary>
            public const string LotCancel = "LC";
            /// <summary>
            /// 
            /// </summary>
            public const string LotStart = "LS";
            /// <summary>
            /// 
            /// </summary>
            public const string LotEnd = "LE";
        }
        /// <summary>
        /// 
        /// </summary>
        //FROM EES SERVER
        public struct PpcPath
        {
            /// <summary>
            /// 
            /// </summary>
            public const string IconPlus = "D:\\PPC_Parsing\\ICONPLUS";
            /// <summary>
            /// 
            /// </summary>
            public const string Rapid = "D:\\PPC_Parsing\\RAPID";
            /// <summary>
            /// 
            /// </summary>
            public const string Golden = "Golden";
            /// <summary>
            /// 
            /// </summary>
            public const string Current = "Current";
        }
        /// <summary>
        /// 
        /// </summary>
        //FROM EES SERVER
        public struct EapType
        {
            /// <summary>
            /// 
            /// </summary>
            public const string EAP = "EAP";
            /// <summary>
            /// 
            /// </summary>
            public const string EAP2 = "EAP2";
            /// <summary>
            /// 
            /// </summary>
            public const string DAS = "DAS";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct EQPName
        {
            /// <summary>
            /// 
            /// </summary>
            public const string FH_2D_001 = "FH_2D_001";
            /// <summary>
            /// 
            /// </summary>
            public const string C1400_0001 = "C1400-0001";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct DefectCodeDesc
        {
            /// <summary>
            /// 
            /// </summary>
            public const string GOOD = "GOOD";
            /// <summary>
            /// 
            /// </summary>
            public const string DUMMY = "DUMMY";
            /// <summary>
            /// 
            /// </summary>
            public const string X_OUT = "X-OUT";
            /// <summary>
            /// 
            /// </summary>
            public const string REJECT = "REJECT";
            /// <summary>
            /// 
            /// </summary>
            public const string SPECIAL_GOOD = "SPECIALGOOD";
            /// <summary>
            /// 
            /// </summary>
            public const string NODIE = "NODIE";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct DefectCode
        {
            /// <summary>
            /// 
            /// </summary>
            public const string CODE_100 = "100";
            /// <summary>
            /// 
            /// </summary>
            public const string CODE_200 = "200";
            /// <summary>
            /// 
            /// </summary>
            public const string CODE_300 = "300";
            /// <summary>
            /// 
            /// </summary>
            public const string X_OUT = "9";
            /// <summary>
            /// 
            /// </summary>
            public const string REJECT = "R";
            /// <summary>
            /// 
            /// </summary>
            public const string NODIE = "N";
            /// <summary>
            /// 
            /// </summary>
            public const string VARIABLE_GOOD = "VARIABLE_GOOD";
            /// <summary>
            /// 
            /// </summary>
            public const string TRACE_REJECTCODE = "M";
            /// <summary>
            /// 坏改好，需要把不良记录标志为失效
            /// </summary>
            public const string STRIP_DEFECTCODE_MAP_INVALID = "0";
            /// <summary>
            /// Strip按批次修改，改坏时记录不良原因为SR
            /// </summary>
            public const string STRIP_DEFECTCODE_MAP_STRIP_LOT_MODIFIED = "SR";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct NormalMessageName
        {
            /// <summary>
            /// 
            /// </summary>
            public const string ReleaseEqp = "ReleaseEqp";
            /// <summary>
            /// 
            /// </summary>
            public const string RecipeUpload = "RecipeUpload";
            /// <summary>
            /// 
            /// </summary>
            public const string RecipeDownload = "RecipeDownload";            
            /// <summary>
            /// 
            /// </summary>
            public const string StripEqpLotInfoRequest = "StripEqpLotInfoRequest";
            /// <summary>
            /// 【WB配方上传】获取程序参数 SendNormalMessage
            /// </summary>
            public const string GetPPCParameter = "GetPPCParameter";
            /// <summary>
            /// 【WB配方上传】获取程序参数 SendPPCMessage
            /// </summary>
            public const string PPCBodyParameterRequest = "PPCBodyParameterRequest";
            /// <summary>
            /// 
            /// </summary>
            public const string PPCCheckRequest = "PPCCheckRequest";
            /// <summary>
            /// 【程序内容修改】RECIPE文件参数修改
            /// </summary>
            public const string PPCParameterModifyRequest = "PPCParameterModifyRequest";
            /// <summary>
            /// 【WB配方上传】离线文件本地上传
            /// </summary>
            public const string OfflineRecipeUpload = "OfflineRecipeUpload";
            /// <summary>
            /// 【配方下载】从Minio下载recipe文件
            /// </summary>
            public const string OfflineRecipeDownload = "OfflineRecipeDownload";
            /// <summary>
            /// 【PPC手动校验】手动校验参数
            /// </summary>
            public const string PPCManualCheckRequest = "PPCManualCheckRequest";
            /// <summary>
            /// WMC 查询待转换 waferMap 文件列表
            /// MAP 转换界面(预览)
            /// </summary>
            public const string WfMapPreConvertListInquiry = "WfMapPreConvertListInquiry";
            /// <summary>
            /// WMC 查询单个待转换 waferMap 文件转换预览结果
            /// MAP 转换界面(预览) 
            /// </summary>
            public const string WfMapPreConverting = "WfMapPreConverting";
            /// <summary>
            /// WMC 查询单个 WaferId 文件内容和 BIN_LIST
            /// MAP 变更履历
            /// </summary>
            public const string WfMapConvertComparison = "WfMapConvertComparison";
            /// <summary>
            /// WMC 获取已转换 WaferId
            /// MAP 信息查询, MAP 变更履历 
            /// </summary>
            public const string WfMapConvertedListInquiry = "WfMapConvertedListInquiry";
            /// <summary>
            /// WMC 查询单个 WaferId 文件内容
            /// MAP 信息查询
            /// </summary>
            public const string WfMapInformationInquiry = "WfMapInformationInquiry";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct EapName
        {
            /// <summary>
            /// 
            /// </summary>
            public const string EAP_OTHER_02 = "EAP-OTHER-02";
            /// <summary>
            /// 
            /// </summary>
            public const string EAP_OFFICE = "EAP-OFFICE";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct TraceId
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Prefix = "TraceId";
            /// <summary>
            /// 
            /// </summary>
            public const string Suffix = "";
            /// <summary>
            /// 
            /// </summary>
            public const string PrefixErr = "TraceIdErr";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct ResultKey
        {
            /// <summary>
            /// 
            /// </summary>
            public const string IsOk = "IsOk";
            /// <summary>
            /// 
            /// </summary>
            public const string Msg = "Msg";
            /// <summary>
            /// 记录总数
            /// </summary>
            public const string RecordsTotal = "RecordsTotal";      
            /// <summary>
            /// 筛选后数量 即最后一页数据条数
            /// </summary>
            public const string RecordsFiltered = "RecordsFiltered";
            /// <summary>
            /// 列表数据
            /// </summary>
            public const string List = "List";  
            /// <summary>
            /// 字典数据
            /// </summary>
            public const string Dict = "Dict";   
        }
        /// <summary>
        /// 
        /// </summary>
        public struct ReplyMSG
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Result_Y = "Y";
            /// <summary>
            /// 
            /// </summary>
            public const string Result_N = "N";
            /// <summary>
            /// 通讯中断
            /// </summary>
            public const string Result_C = "C";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct OperateAction
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Insert = "Insert";
            /// <summary>
            /// 
            /// </summary>
            public const string Update = "Update";
        }
        /// <summary>
        /// 
        /// </summary>
        public struct SwitchValue
        {
            /// <summary>
            /// 开启
            /// </summary>
            public const string Open = "2";

            /// <summary>
            /// 关闭
            /// </summary>
            public const string Close = "1";

            /// <summary>
            /// 无需求
            /// </summary>
            public const string NoDemand = "0";

        }
        /***
        static CommonConst()
        {
            m_This = new CommonConst();
        } ***/
        /// <summary>
        /// 
        /// </summary>
        public enum RECIPE_STATE
        {
            /// <summary>
            /// 
            /// </summary>
            A,
            /// <summary>
            /// 
            /// </summary>
            Y,
            /// <summary>
            /// 
            /// </summary>
            N,
            /// <summary>
            /// BYOFF
            /// </summary>
            O,
            /// <summary>
            /// 一级审核
            /// </summary>
            O1,
            /// <summary>
            /// 二级审核
            /// </summary>
            O2
        }
        /// <summary>
        /// 
        /// </summary>
        public struct EWI_STATE
        {
            /// <summary>
            /// 待审核
            /// </summary>
            public const string A = "A";
            /// <summary>
            /// 一级审核通过
            /// </summary>
            public const string O1 = "O1";
            /// <summary>
            /// 锁定
            /// </summary>
            public const string N = "N";
            /// <summary>
            /// 审核完成
            /// </summary>
            public const string Y = "Y";
        }

        /// <summary>
        /// 流程审核业务类型
        /// </summary>
        public struct ApproveType
        {
            /// <summary>
            /// 配方
            /// </summary>
            public const string Recipe = "Recipe";
            /// <summary>
            /// EWI
            /// </summary>
            public const string Ewi = "EWI";
            /// <summary>
            /// 重复报警锁机
            /// </summary>
            public const string AlarmRepeat = "AlarmRepeat";
        }

        /// <summary>
        /// 流程处理类别
        /// </summary>
        public struct BpmProcessExecuteType
        {
            /// <summary>
            /// 创建流程
            /// </summary>
            public const string CREATE = "0";
            /// <summary>
            /// 同意
            /// </summary>
            public const string APPROVE = "1";
            /// <summary>
            /// 退回
            /// 在工作流中，“退回”（或称为"退回到上一步"）是将工作流回退到上一个步骤或节点的操作。
            /// </summary>
            public const string GOBACK = "2";
            /// <summary>
            /// 取回
            /// 取回是退回的特例，退回到自己操作的某一步
            /// 当执行取回操作时，工作流将回退到之前的步骤，可能会重新执行之前的任务或重新开始之前的流程。
            /// </summary>
            public const string REVOKE = "3";
            /// <summary>
            /// 撤销
            /// 撤销操作用于取消或终止正在进行的工作流，将其标记为无效或作废。
            /// </summary>
            public const string CANCEL = "4";
            /// <summary>
            /// 拒绝
            /// </summary>
            public const string REFUSE = "5";
            /// <summary>
            /// 转交
            /// </summary>
            public const string REASSIGN = "6";
        }

        /// <summary>
        /// 流程状态
        /// </summary>
        public struct BpmProcessStatus
        {
            /// <summary>
            /// 审批中
            /// </summary>
            public const string INAPPROVAL = "1";
            /// <summary>
            /// 审批通过
            /// </summary>
            public const string APPROVE = "2";
            /// <summary>
            /// 审批拒绝
            /// </summary>
            public const string REFUSE = "3";
        }

        /// <summary>
        /// Ink方式
        /// </summary>
        public struct InkWay
        {
            /// <summary>
            /// 围点
            /// </summary>
            public const string AROUND = "AROUND";
            /// <summary>
            /// 直线
            /// </summary>
            public const string LINE = "LINE";
            /// <summary>
            /// 九宫格
            /// </summary>
            public const string GRID = "GRID";
            /// <summary>
            /// 指定失效BIN1
            /// </summary>
            public const string CUSTOM_BIN_ZERO = "CUSTOM_BIN_ZERO";
            /// <summary>
            /// 指定失效BIN2
            /// </summary>
            public const string CUSTOM_BIN_TEN = "CUSTOM_BIN_TEN";
            /// <summary>
            /// 指定失效BIN3
            /// </summary>
            public const string CUSTOM_BIN_SUM = "CUSTOM_BIN_SUM";
            /// <summary>
            /// 连续失效BIN
            /// </summary>
            public const string CUSTOM_SUM = "CUSTOM_SUM";
            /// <summary>
            /// 去边
            /// </summary>
            public const string MARGIN = "MARGIN";
        }

        #region LanguageUtil
        /***
        //public string GetLabel(string name)
        //{
        //    try
        //    {
        //        string rtnString = String.Empty;

        //        if (ConnectionInfo.colNLSData != null && ConnectionInfo.colNLSData.Count > 0)
        //        {
        //            for (int i = 0; i < ConnectionInfo.colNLSData.Count; i++)
        //            {
        //                if ((ConnectionInfo.colNLSData[i].NLS_ID == name.ToUpper()
        //                    || ConnectionInfo.colNLSData[i].NLS_ID == name.ToLower()
        //                    || ConnectionInfo.colNLSData[i].NLS_ID == name)
        //                    && ConnectionInfo.colNLSData[i].NLS_TYPE == "Label")
        //                {
        //                    if (ConnectionInfo.Language == "English")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].ENGLISH;
        //                        break;
        //                    }
        //                    else if (ConnectionInfo.Language == "Other")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].EXT_LANG;
        //                        break;
        //                    }
        //                    else if (ConnectionInfo.Language == "Chinese")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].CHINESE;

        //                        break;
        //                    }
        //                }
        //            }
        //        }
        //        if (rtnString == string.Empty)
        //            return name;
        //        else
        //            return rtnString;
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine(ex.Message);
        //        return String.Empty;
        //    }
        //}

        //public string GetMessage(string name)
        //{
        //    try
        //    {
        //        string rtnString = String.Empty;
        //        if (ConnectionInfo.colNLSData != null && ConnectionInfo.colNLSData.Count > 0)
        //        {
        //            for (int i = 0; i < ConnectionInfo.colNLSData.Count; i++)
        //            {
        //                if ((ConnectionInfo.colNLSData[i].NLS_ID == name.ToUpper()
        //                    || ConnectionInfo.colNLSData[i].NLS_ID == name.ToLower()
        //                    || ConnectionInfo.colNLSData[i].NLS_ID == name)
        //                    && ConnectionInfo.colNLSData[i].NLS_TYPE == "Message")
        //                {
        //                    if (ConnectionInfo.Language == "English")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].ENGLISH;

        //                        break;
        //                    }
        //                    else if (ConnectionInfo.Language == "Other")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].EXT_LANG;
        //                        break;
        //                    }
        //                    else if (ConnectionInfo.Language == "Chinese")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].CHINESE;
        //                        break;
        //                    }
        //                }
        //            }
        //        }
        //        if (rtnString == string.Empty)
        //            return name;
        //        else
        //            return rtnString;
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine(ex.Message);
        //        return String.Empty;
        //    }
        //}

        //public string GetMenuCaption(string name)
        //{
        //    try
        //    {
        //        string rtnString = String.Empty;
        //        if (ConnectionInfo.colNLSData != null && ConnectionInfo.colNLSData.Count > 0)
        //        {
        //            for (int i = 0; i < ConnectionInfo.colNLSData.Count; i++)
        //            {
        //                if ((ConnectionInfo.colNLSData[i].NLS_ID == name.ToUpper()
        //                    || ConnectionInfo.colNLSData[i].NLS_ID == name.ToLower()
        //                    || ConnectionInfo.colNLSData[i].NLS_ID == name)
        //                    && ConnectionInfo.colNLSData[i].NLS_TYPE == "Menu")
        //                {
        //                    if (ConnectionInfo.Language == "English")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].ENGLISH;
        //                        break;
        //                    }
        //                    else if (ConnectionInfo.Language == "Other")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].EXT_LANG;
        //                        break;
        //                    }
        //                    else if (ConnectionInfo.Language == "Chinese")
        //                    {
        //                        rtnString = ConnectionInfo.colNLSData[i].CHINESE;
        //                        break;
        //                    }
        //                }
        //            }
        //        }
        //        if (rtnString == string.Empty)
        //            return name;
        //        else
        //            return rtnString;
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine(ex.Message);
        //        return String.Empty;
        //    }
        //}
        ***/
        #endregion LanguageUtil
        /***
        //public Color GetStateColor(string state)
        //{
        //    Color stateColor = Color.LightGray;
        //    switch (state)
        //    {
        //        case CEMS_STATUS.CLEANING:
        //            stateColor = Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(196)))), ((int)(((byte)(192)))));
        //            break;

        //        case CEMS_STATUS.PROD:
        //            stateColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
        //            break;

        //        case CEMS_STATUS.ENG:
        //            stateColor = Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(164)))), ((int)(((byte)(243)))));
        //            break;

        //        case CEMS_STATUS.MCWT:
        //        case CEMS_STATUS.SHIFTWT:
        //        case CEMS_STATUS.IDLE:
        //        case CEMS_STATUS.LOTWAIT:
        //            stateColor = Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(236)))), ((int)(((byte)(82)))));
        //            break;

        //        case CEMS_STATUS.DOWNALARM:
        //        case CEMS_STATUS.DNREP:
        //        case CEMS_STATUS.DNREPBO:
        //        case CEMS_STATUS.DNREPWT:
        //        case CEMS_STATUS.DOWNASSIST:
        //            stateColor = Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(147)))), ((int)(((byte)(64)))));
        //            break;

        //        case CEMS_STATUS.PM:
        //        case CEMS_STATUS.PMBO:
        //        case CEMS_STATUS.PMWT:
        //            stateColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(101)))), ((int)(((byte)(183)))));
        //            break;

        //        case CEMS_STATUS.SETUP:
        //        case CEMS_STATUS.SETUPBO:
        //        case CEMS_STATUS.SETUPWT:
        //        case CEMS_STATUS.DOWNSETUP:
        //            stateColor = Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(118)))), ((int)(((byte)(215)))));
        //            break;

        //        case CEMS_STATUS.SPC:
        //        case CEMS_STATUS.SPCBO:
        //        case CEMS_STATUS.SPCWT:
        //            stateColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(158)))), ((int)(((byte)(67)))));
        //            break;
        //    }
        //    return stateColor;
        //}
        ***/
        /// <summary>
        /// 
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public bool IsInt(string str)
        {
            try
            {
                _ = Convert.ToInt32(str);

                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public bool IsDouble(string str)
        {
            try
            {
                _ = Convert.ToDouble(str);

                return true;
            }
            catch
            {
                return false;
            }
        }
        /***
        //public IPAddress getLocalmachineIPAddress(ref string strHostName)
        //{
        //    strHostName = Dns.GetHostName();
        //    IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);

        //    foreach (IPAddress ip in ipEntry.AddressList)
        //    {
        //        //IPV4
        //        if (ip.AddressFamily == AddressFamily.InterNetwork)
        //            return ip;
        //    }

        //    return ipEntry.AddressList[0];
        //}

        ////used MainForm MessageBox
        //public DialogResult ShowMessageBox(MessageType type, string messageKey, string returnMessage = "", string labelKey = "", MessageBoxButtons buttons = MessageBoxButtons.OK)
        //{
        //    DialogResult result;

        //    if (String.IsNullOrEmpty(returnMessage))
        //    {
        //        messageText = this.GetMessage(messageKey);
        //    }
        //    else
        //    {
        //        messageText = this.GetMessage(messageKey) + "\r\n" + returnMessage;
        //    }

        //    messageCaption = this.GetLabel(labelKey);

        //    switch (type)
        //    {
        //        case MessageType.Error:
        //            result = MessageBox.Show(messageText, messageCaption, buttons, MessageBoxIcon.Error);
        //            break;

        //        case MessageType.Information:
        //            result = MessageBox.Show(messageText, messageCaption, buttons, MessageBoxIcon.Information);
        //            break;

        //        case MessageType.Question:
        //            result = MessageBox.Show(messageText, messageCaption, buttons, MessageBoxIcon.Question);
        //            break;

        //        case MessageType.Warning:
        //            result = MessageBox.Show(messageText, messageCaption, buttons, MessageBoxIcon.Warning);
        //            break;

        //        case MessageType.Success:
        //            result = MessageBox.Show(messageText, messageCaption, buttons, MessageBoxIcon.Asterisk);
        //            break;

        //        default:
        //            result = MessageBox.Show(messageText, messageCaption, MessageBoxButtons.OK, MessageBoxIcon.None);
        //            break;
        //    }
        //    return result;
        //}
        ***/
    }
    /// <summary>
    /// 
    /// </summary>
    public class TransferBoxVM
    {
        /// <summary>
        /// 编码或值
        /// </summary>
        public string key { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string label { get; set; }
  
    }

    /// <summary>
    /// 报表时间范围
    /// </summary>
    public enum ReportTimeRange
    {
        /// <summary>
        /// 天
        /// </summary>
        Day = 1,
            /// <summary>
            /// 周
            /// </summary>
            Week = 2,
            /// <summary>
            /// 月
            /// </summary>
            Month = 3,
    }
     
}
