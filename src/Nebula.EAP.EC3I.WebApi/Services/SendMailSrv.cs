using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 发送邮件服务类
    /// </summary>
    public class SendMailSrv
    {
        private readonly EptSrv _eptSrv;
        private readonly CommonService _commonService;
        private readonly Log _logger;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="log"></param>
        /// <param name="eptSrv"></param>
        /// <param name="commonService"></param>
        public SendMailSrv([FromServices] Log log, EptSrv eptSrv, CommonService commonService)
        {
            _eptSrv = eptSrv;
            _commonService = commonService;
            _logger = log;
        }

        #region oee报表
        /// <summary>
        /// 发送oee报表
        /// </summary>
        public void SendReportMail()
        {
            List<EapEnumdef> eqpTypeList = _commonService.GetEnumDefListByEnumId("EQP_TYPE");

            string endTime = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

            Dictionary<string,DataTable> dateTableC = GetEqpOeeTable("CZHY-C", null, null, 1, endTime);
            Dictionary<string, DataTable> dateTableA = GetEqpOeeTable("CZHY-A", null, null, 1, endTime);
            Dictionary<string, DataTable> dateTableB = GetEqpOeeTable("CZHY-B", null, null, 1, endTime);
            //OEE
            DataTable[] oeeDateTable = new DataTable[3] { dateTableC["OEE"], dateTableA["OEE"], dateTableB["OEE"] };
            DataTable dateTableAllOee = ConvertAllDataTable(eqpTypeList, oeeDateTable);
            //MTBA
            DataTable[] mtbaDateTable = new DataTable[3] { dateTableC["MTBA"], dateTableA["MTBA"], dateTableB["MTBA"] };
            DataTable dateTableAllMtba = ConvertAllDataTable(eqpTypeList, mtbaDateTable);
            



            string tableStr = EmailUtil.ConvertDatatableToHtml(dateTableAllOee);
            string tableStrMtba = EmailUtil.ConvertDatatableToHtml(dateTableAllMtba);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<html><p>大家好：</p>");
            sb.AppendLine("<p>&nbsp;&nbsp;&nbsp;以下为最近七天的OEE及MTBA统计。</p>");
            sb.AppendLine("<body><h3>HISEMI EAP OEE报表:</h3>");
            sb.AppendLine("<p>" + tableStr + "</p>");
            sb.AppendLine("<h3>HISEMI EAP MTBA报表:</h3>");
            sb.AppendLine("<p>"+tableStrMtba+ "</p>");
            sb.AppendLine("</body></html>");
            EmailInfo emailInfo = new EmailInfo();

            emailInfo.Subject = "";
            emailInfo.Host = "smtp.qiye.aliyun.com";
            emailInfo.FromMial = "hisemi-eap@hisemi.com.cn";
            emailInfo.AuthorizationCode = "czhy@0566";
            emailInfo.ToMail = new List<string>() { "wdf@wuxixinxiang.com" };
            emailInfo.CCMial = new List<string>() { "wdf@wuxixinxiang.com" };
            emailInfo.Body = sb.ToString();
            emailInfo.IsBodyHtml = true;
            EmailUtil.SendMail(emailInfo);
        }
        /// <summary>
        /// 多项合并
        /// </summary>
        /// <param name="eqpTypeList"></param>
        /// <param name="dataTables"></param>
        /// <returns></returns>
        private DataTable ConvertAllDataTable(List<EapEnumdef> eqpTypeList, DataTable[] dataTables)
        {
            if (dataTables.Length == 0)
            {
                return new DataTable();
            }
            DataTable dateTableAll = new DataTable(dataTables[0].Namespace);
            try
            {

                foreach (DataTable item in dataTables)
                {
                    if (item.Columns.Count == 0)
                    {
                        continue;
                    }

                    if (dateTableAll.Columns.Count == 0)
                    {
                        foreach (DataColumn dc in item.Columns)
                        {
                            dateTableAll.Columns.Add(dc.ColumnName);
                        }
                    }

                    string facId = "";
                    if (item.Rows.Count == 0)
                    {
                        continue;
                    }

                    facId = item.Rows[0].ItemArray[0].ToString();
                    foreach (var eqpTypeModel in eqpTypeList)
                    {
                        DataRow dataRowTemp = item.Rows.Find(new string[] { facId, eqpTypeModel.ENUM_VAL });
                        if (dataRowTemp != null)
                        {
                            dateTableAll.Rows.Add(dataRowTemp.ItemArray);
                        }
                    }

                }
            }
            catch (Exception e)
            {
                _logger.AddError("ConvertAllDataTable=>" + e);
                throw;
            }

            return dateTableAll;


        }
        /// <summary>
        /// 获取OEE及MTBA
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="dataType"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public Dictionary<string, DataTable> GetEqpOeeTable(string facId, string eqpType, string modelId, int dataType, string endTime)
        {
            Dictionary<string, DataTable> dic = new Dictionary<string, DataTable>();
            #region 计算时间范围
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();

            dtFormat.ShortDatePattern = "yyyy-MM-dd";
            DateTimeFormatInfo dtMonthFormat = new DateTimeFormatInfo();

            dtMonthFormat.ShortDatePattern = "yyyy-MM";
            DateTime end_time = Convert.ToDateTime(endTime, dtFormat);
            string startTime = "";
            if (dataType == 3)//月
            {
                end_time = end_time.AddDays(1 - end_time.Day).Date.AddMonths(1).AddSeconds(-1);
                endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
                startTime = end_time.AddMonths(-5).ToString("yyyy-MM-") + "01";
            }
            else if (dataType == 2)//周
            {
                end_time = end_time.AddDays(1 - end_time.Day).Date.AddMonths(1).AddSeconds(-1);
                endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
                startTime = end_time.AddMonths(-1).ToString("yyyy-MM-") + "20";
            }
            else if (dataType == 1)//日
            {

                startTime = end_time.AddDays(-6).ToString("yyyy-MM-dd");
                endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
            }

            #endregion
            
            string timeStandard;
            if (dataType == 1)
            {
                timeStandard = CommonUtil.TimeStandard.DAY;
            }
            else
            {
                if (dataType == 2)
                {
                    timeStandard= CommonUtil.TimeStandard.WEEK;
                }
                else
                { 
                    timeStandard=CommonUtil.TimeStandard.MONTH;
                }
            }
            //获取到的数据已站别分开
            Dictionary<string, List<BoardBaseData>> allBaseData = _eptSrv.GetBoardBaseDataByTimeDistance(timeStandard, startTime + " 08:00:00.000", endTime + " 08:00:00.000", facId, eqpType, modelId, null, null);


            DataTable dt = new DataTable("OEE");
            DataColumn facIdCol = new DataColumn("厂别");
            DataColumn eqpTypeCol = new DataColumn("站别");
            dt.Columns.Add(facIdCol);
            dt.Columns.Add(eqpTypeCol);
            var keys = new DataColumn[2];
            keys[0] = facIdCol;
            keys[1] = eqpTypeCol;
            dt.PrimaryKey = keys;
            //MTBA
            DataTable dtMtba = new DataTable("MTBA");
            DataColumn facIdColMtba = new DataColumn("厂别");
            DataColumn eqpTypeColMtba = new DataColumn("站别");
            dtMtba.Columns.Add(facIdColMtba);
            dtMtba.Columns.Add(eqpTypeColMtba);
            var keysMtba = new DataColumn[2];
            keysMtba[0] = facIdColMtba;
            keysMtba[1] = eqpTypeColMtba;
            dtMtba.PrimaryKey = keysMtba;
            foreach (var typeData in allBaseData)
            {
                DataRow dataRow = dt.NewRow();
                dataRow["厂别"] = facId;
                dataRow["站别"] = typeData.Key;
                //MTBA
                DataRow dataRowMTBA = dtMtba.NewRow();
                dataRowMTBA["厂别"] = facId;
                dataRowMTBA["站别"] = typeData.Key;
                foreach (var timeData in typeData.Value)
                {
                    if (timeData.DATA_TYPE == "PROD")
                    {
                        if (!dt.Columns.Contains(timeData.DATA_TIME))
                        {
                            dt.Columns.Add(timeData.DATA_TIME);
                        }
                        dataRow[timeData.DATA_TIME] = timeData.BASE_DATA;
                    }
                     if (timeData.DATA_TYPE == "MTBA")
                    {
                        if (!dtMtba.Columns.Contains(timeData.DATA_TIME))
                        {
                            dtMtba.Columns.Add(timeData.DATA_TIME);
                        }
                        dataRowMTBA[timeData.DATA_TIME] = timeData.BASE_DATA;

                    }
                }
                dt.Rows.Add(dataRow);

                dtMtba.Rows.Add(dataRowMTBA);
            }
            dic.Add("OEE", dt);
            dic.Add("MTBA", dtMtba);
            return dic;
        }
        #endregion

        /// <summary>
        /// 发送邮件测试
        /// </summary>
        public void SendMailTEST()
        {

            MailMessage mailMsg = new MailMessage();//实例化对象
            mailMsg.From = new MailAddress("hisemi-eap@hisemi.com.cn", "EAP");//源邮件地址和发件人
            mailMsg.To.Add(new MailAddress("wdf@wuxixinxiang.com"));//收件人地址
            mailMsg.Subject = "aaa";//发送邮件的标题
            StringBuilder sb = new StringBuilder();
            sb.Append("测试测试测试测试");
            sb.Append("嘿嘿");
            mailMsg.Body = sb.ToString();//发送邮件的内容
            //指定smtp服务地址（根据发件人邮箱指定对应SMTP服务器地址）
            SmtpClient client = new SmtpClient();//格式：smtp.126.com  smtp.164.com
            client.Host = "smtp.qiye.aliyun.com";
            /***
            //要用587端口
            //client.Port = 587;//端口
            //加密
            //client.EnableSsl = true;
            */
            //通过用户名和密码验证发件人身份
            client.Credentials = new NetworkCredential("hisemi-eap@hisemi.com.cn", "czhy@0566");  
            //发送邮件
            try
            {
                client.Send(mailMsg);
            }
            catch (SmtpException ex)
            {
                Console.WriteLine(ex);
            }
            Console.WriteLine("邮件已发送，请注意查收！");
            Console.ReadKey();
        }

    }
}
