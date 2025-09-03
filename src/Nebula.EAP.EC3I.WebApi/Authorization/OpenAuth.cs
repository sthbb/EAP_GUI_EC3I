namespace Nebula.EAP.EC3I.WebApi.Authorization
{
    /// <summary>
    /// OAuth的实体
    /// </summary>
    public class OpenAuth
    {
        /// <summary>
        /// 请求的CONTENT_TYPE
        /// </summary>
        public const string CONTENT_TYPE = "application/json";
        /// <summary>
        /// 获取Token的URL
        /// </summary>
        public string TOKEN_URL
        {
            set;
            get;
        }
        /// <summary>
        /// APP_KEY
        /// </summary>
        public string APP_KEY
        {
            set;
            get;
        }
        /// <summary>
        /// APP_SECRET
        /// </summary>
        public string APP_SECRET
        {
            set;
            get;
        }
        /// <summary>
        ///登录的URL 
        /// </summary>
        public string LOGIN_URL
        {
            set;
            get;
        }

        /// <summary>
        /// I18N_URL
        /// </summary>
        public string I18N_URL
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_TOKEN
        /// </summary>
        public string BPM_TOKEN
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_TEMPLATE_URL
        /// </summary>
        public string BPM_TEMPLATE_URL
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_CREATE_URL
        /// </summary>
        public string BPM_CREATE_URL
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_GET_URL
        /// </summary>
        public string BPM_GET_URL
        {
            set;
            get;
        } 

        /// <summary>
        /// BPM_TRACE_URL
        /// </summary>
        public string BPM_TRACE_URL
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_TASK_ALL_URL
        /// </summary>
        public string BPM_TASK_ALL_URL
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_TASK_PEDDING_URL
        /// </summary>
        public string BPM_TASK_PEDDING_URL
        {
            set;
            get;
        }

        /// <summary>
        /// BPM_TASK_EXECUTE_URL
        /// </summary>
        public string BPM_TASK_EXECUTE_URL
        {
            set;
            get;
        }

        /// <summary>
        /// 公钥
        /// </summary>
        public string RSA_PUBLIC_KEY
        {
            set;
            get;
        }


    }
}
