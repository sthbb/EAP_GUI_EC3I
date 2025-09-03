using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Nebula.EAP.EC3I.WebApi.Utilities
{
    /// <summary>
    /// 邮件工具类
    /// </summary>
    public partial class EmailUtil
    {

        /// <summary>
        /// 保护构造
        /// </summary>
        protected EmailUtil() { }

        /// <summary>
        /// 判断是否正确的邮箱格式
        /// </summary>
        /// <param name="str_Email">邮箱地址</param>
        /// <returns>bool</returns>
        public static bool IsEmail(string str_Email)
        {
            return MyRegex().IsMatch(str_Email);
        }



        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="emailInfo"></param>
        public static bool SendMail(EmailInfo emailInfo)
        {
            try
            {
                //实例化一个发送邮件类。
                MailMessage mailMessage = new MailMessage();

                //邮件的优先级，分为 Low, Normal, High，通常用 Normal即可
                mailMessage.Priority = MailPriority.Normal;

                //发件人邮箱地址。
                mailMessage.From = new MailAddress(emailInfo.FromMial);

                //收件人邮箱地址。需要群发就写多个
                
                if (emailInfo.ToMail != null && emailInfo.ToMail.Count > 0)
                {
   
                    for (int i = 0; i < emailInfo.ToMail.Count; i++)
                    {
                        //判断邮箱是否标准
                        if (IsEmail(emailInfo.ToMail[i]))
                        {
                            mailMessage.To.Add(new MailAddress(emailInfo.ToMail[i]));  //收件人邮箱地址。
                        }
                    }
                }



                
                if (emailInfo.CCMial!=null && emailInfo.CCMial.Count>0 )
                {
                    for (int i = 0; i < emailInfo.CCMial.Count; i++)
                    {
                        if (IsEmail(emailInfo.CCMial[i]))
                        {
                            //邮件的抄送者，支持群发
                            mailMessage.CC.Add(new MailAddress(emailInfo.CCMial[i]));
                        }
                            
                    }
                }
                //如果你的邮件标题包含中文，这里一定要指定，否则对方收到的极有可能是乱码。
                mailMessage.SubjectEncoding = Encoding.GetEncoding(936);

                //邮件正文是否是HTML格式
                mailMessage.IsBodyHtml = emailInfo.IsBodyHtml;

                //邮件标题。
                mailMessage.Subject = emailInfo.Subject;
                //邮件内容。
                mailMessage.Body = emailInfo.Body;

                //设置邮件的附件，将在客户端选择的附件先上传到服务器保存一个，然后加入到mail中  
                if (emailInfo.File_Path != "" && emailInfo.File_Path != null)
                {
                    //将附件添加到邮件
                    mailMessage.Attachments.Add(new Attachment(emailInfo.File_Path));
                    //获取或设置此电子邮件的发送通知。
                    mailMessage.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;
                }

                //实例化一个SmtpClient类。
                SmtpClient client = new SmtpClient();

                #region 设置邮件服务器地址

                //根据配置配置服务器
                client.Host = emailInfo.Host;

                //以下做参考
                /***
                 * 
                 * //if (FromMial.Length != 0)
                    //{
                    //    //根据发件人的邮件地址判断发件服务器地址   默认端口一般是25
                    //    string[] addressor = FromMial.Trim().Split(new Char[] { '@', '.' });
                    //    switch (addressor[1])
                    //    {
                    //        case "163":
                    //            client.Host = "smtp.163.com";
                    //            break;
                    //        case "126":
                    //            client.Host = "smtp.126.com";
                    //            break;
                    //        case "qq":
                    //            client.Host = "smtp.qq.com";
                    //            break;
                    //        case "gmail":
                    //            client.Host = "smtp.gmail.com";
                    //            break;
                    //        case "hotmail":
                    //            client.Host = "smtp.live.com";//outlook邮箱
                    //            //client.Port = 587;
                    //            break;
                    //        case "foxmail":
                    //            client.Host = "smtp.foxmail.com";
                    //            break;
                    //        case "sina":
                    //            client.Host = "smtp.sina.com.cn";
                    //            break;
                    //        default:
                    //            client.Host = "smtp.exmail.qq.com";//qq企业邮箱
                    //            break;
                    //    }
                    //}
                 * 
                 * 
                 */

                #endregion

                //使用安全加密连接。
                client.EnableSsl = true;
                //不和请求一块发送。
                client.UseDefaultCredentials = false;

                //验证发件人身份(发件人的邮箱，邮箱里的生成授权码
                client.Credentials = new NetworkCredential(emailInfo.FromMial, emailInfo.AuthorizationCode);

                //如果发送失败，SMTP 服务器将发送 失败邮件告诉我  
                mailMessage.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;
                //发送
                client.Send(mailMessage);
                Console.WriteLine("发送成功");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("发送失败"+ex);
                return false;
            }
        }

        /// <summary>
        /// 将DataTable转换为Html
        /// </summary>
        /// <param name="filedt"></param>
        /// <returns></returns>
        public static string ConvertDatatableToHtml(DataTable filedt)   //转换成HTML格式发送
        {
            var sbDesc=new StringBuilder();
            if (filedt != null && filedt.Rows.Count != 0)
            {
                
                for (int j = 0; j < (filedt.Rows.Count > 100 ? 100 : filedt.Rows.Count); j++)
                {
                    
                    if (j == 0)
                    {
                        
                           sbDesc.Append("<table border=1 cellspacing=0 cellpadding=0 style='border-collapse:collapse;border:none'>");
                        for (int k = 0; k < filedt.Columns.Count; k++)
                        {
                            
                            if (k == 0)
                            {

                                sbDesc.Append("<tr>");
                            }
                            sbDesc.Append("    <td style='background-color:#CCCCCC;border:.5pt solid windowtext;border-right: 1px solid; border-top: 1px solid; border-left: 1px solid; border-bottom: 1px solid;width:100px;'>");
                            sbDesc.Append("        <p class=MsoNormal align=center style='text-align:center;font-size:13px;'>   ");
                            sbDesc.Append(filedt.Columns[k].ColumnName);
                            sbDesc.Append("</p ></td>");

                            if (k == filedt.Columns.Count - 1)
                            {

                                sbDesc.Append("</tr>");
                            }
                        }
                        for (int k = 0; k < filedt.Columns.Count; k++)
                        {
                            
                            if (k == 0)
                            {

                                sbDesc.Append("<tr>");
                            }
                            sbDesc.Append("    <td style='border-right: 1px solid; border-top: 1px solid; border-left: 1px solid; border-bottom: 1px solid;'>");
                            sbDesc.Append("        <p class=MsoNormal align=center style='text-align:center;font-size:10px;'>   ");
                            sbDesc.Append(filedt.Rows[j][k].ToString());
                            sbDesc.Append("</p ></td>");

                            if (k == filedt.Columns.Count - 1)
                            {

                                sbDesc.Append("</tr>");
                            }
                        }
                    }
                    else
                    {
                        
                        for (int k = 0; k < filedt.Columns.Count; k++)
                        {
                            
                            if (k == 0)
                            {

                                sbDesc.Append("<tr>");
                            }
                            sbDesc.Append("    <td style='border-right: 1px solid; border-top: 1px solid; border-left: 1px solid; border-bottom: 1px solid;'>");
                            sbDesc.Append("        <p class=MsoNormal align=center style='text-align:center;font-size:10px;'>   ");
                            sbDesc.Append(filedt.Rows[j][k].ToString());
                            sbDesc.Append("</p ></td>");

                            if (k == filedt.Columns.Count - 1)
                            {

                                sbDesc.Append("</tr>");
                            }
                        }
                    }
                    
                }
                sbDesc.Append("</table>");

            }
            return sbDesc.ToString();
        }

        [System.Text.RegularExpressions.GeneratedRegex("^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$")]
        private static partial System.Text.RegularExpressions.Regex MyRegex();
    }

    /// <summary>
    /// 邮件信息
    /// </summary>
    public class EmailInfo
    {
        // <summary>
        /// 无参构造
        //</summary>  
        public EmailInfo() { }

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="fromMial"></param>
        /// <param name="authorizationCode"></param>
        /// <param name="toMial"></param>
        /// <param name="cCMial"></param>
        /// <param name="body"></param>
        /// <param name="isBodyHtml"></param>
        public EmailInfo(string subject, string fromMial, string authorizationCode, List<string> toMial, List<string> cCMial, string body, bool isBodyHtml = false)
        {
            Subject = subject;
            FromMial = fromMial;
            AuthorizationCode = authorizationCode;
            ToMail = toMial;
            CCMial = cCMial;
            Body = body;
            IsBodyHtml = isBodyHtml;
        }

        /// <summary>
        /// 标题
        /// </summary>
        public string Subject { get; set; } = "EAP Email";

        /// <summary>
        /// 发件人
        /// </summary>
        public string FromMial { get; set; }

        /// <summary>
        /// 授权码
        /// </summary>
        public string AuthorizationCode { get; set; }

        /// <summary>
        /// 收件人
        /// </summary>
        public List<string> ToMail { get; set; }

        /// <summary>
        /// 抄送人
        /// </summary>
        public List<string> CCMial { get; set; }

        /// <summary>
        /// 邮件内容
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 邮件内容是否是html
        /// </summary>
        public bool IsBodyHtml { get; set; } = false;

        /// <summary>
        /// 文件路径
        /// </summary>
        public string File_Path { get; set; }

        /// <summary>
        /// 主机
        /// </summary>
        public string Host { get; set; }
    }

}
