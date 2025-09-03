

/******************************************************************
 * Content: FTP操作类(FluentFTP封装)
 ******************************************************************/

using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System;
using FluentFTP;
using FluentFTP.Helpers;

namespace Nebula.EAP.EC3I.WebApi.Utilities
{

    /// <summary>
    /// FTP操作类(FluentFTP封装)
    /// </summary>
    public class FluentFtpHelper
    {
        #region 相关参数
        /// <summary>
        /// FtpClient
        /// </summary>
        private FtpClient ftpClient = null;
        /// <summary>
        /// FTP IP地址(127.0.0.1)
        /// </summary>
        private readonly string strFtpUri;
        /// <summary>
        /// FTP端口
        /// </summary>
        private readonly int intFtpPort;
        /// <summary>
        /// FTP用户名
        /// </summary>
        private readonly string strFtpUserID;
        /// <summary>
        /// FTP密码
        /// </summary>
        private readonly string strFtpPassword;
        /// <summary>
        /// 重试次数
        /// </summary>
        private readonly int intRetryTimes;
        #endregion

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="ftpConfig">FTP配置封装</param>
        public FluentFtpHelper(FtpConfig ftpConfig)
        {
            this.strFtpUri = ftpConfig.str_FtpUri;
            this.intFtpPort = ftpConfig.int_FtpPort;
            this.strFtpUserID = ftpConfig.str_FtpUserID;
            this.strFtpPassword = ftpConfig.str_FtpPassword;
            this.intRetryTimes = ftpConfig.int_RetryTimes;
            //创建ftp客户端
            GetFtpClient();
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="host">FTP IP地址</param>
        /// <param name="port">FTP端口</param>
        /// <param name="username">FTP用户名</param>
        /// <param name="password">FTP密码</param>
        public FluentFtpHelper(string host, int port, string username, string password)
        {
            strFtpUri = host;
            intFtpPort = port;
            strFtpUserID = username;
            strFtpPassword = password;
            this.intRetryTimes = 3;
            //创建ftp客户端
            GetFtpClient();
        }
        #endregion

        #region 创建ftp客户端
        /// <summary>
        /// 创建ftp客户端
        /// </summary>
        private void GetFtpClient()
        {
            if (CheckPara())
            {
                try
                {
                    ftpClient = new FtpClient(strFtpUri, intFtpPort,strFtpUserID, strFtpPassword);
                    ftpClient.RetryAttempts = intRetryTimes;
                }
                catch (Exception ex)
                {
                    //UILogger.This.Trace(string.Format("GetFtpClient->创建ftp客户端异常，原因：{0}", ex.Message))
                    Console.WriteLine(ex.Message);
                }
            }
        }
        #endregion

        #region 校验参数
        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        private bool CheckPara()
        {
            bool boolResult = true;

            if (string.IsNullOrEmpty(strFtpUri))
            {
                return false;
            }
            if (string.IsNullOrEmpty(strFtpUserID))
            {
                return false;
            }
            if (string.IsNullOrEmpty(strFtpPassword))
            {
                return false;
            }
            if (intFtpPort == 0 || intFtpPort == int.MaxValue || intFtpPort == int.MinValue)
            {
                return false;
            }
            return boolResult;
        }
        #endregion

        #region FTP是否已连接
        /// <summary>
        /// FTP是否已连接
        /// </summary>
        /// <returns></returns>
        public bool isConnected()
        {
            bool result = false;
            if (ftpClient != null)
            {
                result = ftpClient.IsConnected;
            }
            return result;
        }
        #endregion

        #region 连接FTP
        /// <summary>
        /// 连接FTP
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            bool result = false;
            if (ftpClient != null)
            {
                if (ftpClient.IsConnected)
                {
                    return true;
                }
                else
                {
                    ftpClient.Connect();
                    return true;
                }
            }
            return result;
        }
        #endregion

        #region 断开FTP
        /// <summary>
        /// 断开FTP
        /// </summary>
        public void DisConnect()
        {
            if (ftpClient != null && ftpClient.IsConnected)
            {
                ftpClient.Disconnect();
            }
        }
        #endregion

        #region 取得文件或目录列表
        /// <summary>
        /// 取得文件或目录列表
        /// </summary>
        /// <param name="remoteDic">远程目录</param>
        /// <param name="type">类型:file-文件,dic-目录</param>
        /// <returns></returns>
        public List<string> ListDirectory(string remoteDic, string type = "file")
        {
            List<string> list = new List<string>();
            type = type.ToLower();

            try
            {
                if (Connect())
                {
                    FtpListItem[] files = ftpClient.GetListing(remoteDic);
                    foreach (FtpListItem file in files)
                    {
                        if (type == "file")
                        {
                            if (file.Type == FtpFileSystemObjectType.File)
                            {
                                list.Add(file.FullName);
                            }
                        }
                        else if (type == "dic")
                        {
                            if (file.Type == FtpFileSystemObjectType.Directory)
                            {
                                list.Add(file.Name);
                            }
                        }
                        else
                        {
                            list.Add(file.Name);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("ListDirectory->取得文件或目录列表 异常:{0}", ex.Message))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return list;
        }
        #endregion

        /// <summary>
        /// 此方法只适用于windows，谨慎使用
        /// </summary>
        /// <param name="remoteDic"></param>
        /// <returns></returns>
        public Image GetImageByPath(string remoteDic)
        {
            bool boolResult = false;
            try
            {
                if (Connect())
                {
                    byte[] b1 = null;
                    boolResult = ftpClient.Download(out b1, remoteDic);
                    #pragma warning disable CA1416
                    return Bitmap.FromStream(new MemoryStream(b1));
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("UploadFile->上传文件 异常:{0}", ex.Message))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }
            return null;
        }
        #region 上传单文件
        /// <summary>
        /// 上传单文件
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="remoteDic"></param>
        /// <param name="fileName"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool UploadFile(string localPath, string remoteDic, string fileName, out string message)
        {
            bool boolResult = false;
            FileInfo fileInfo = null;
            message = "";
            try
            {
                //本地路径校验
                if (!File.Exists(localPath))
                {
                    message = string.Format("UploadFile->本地文件不存在 异常:{0}", localPath);
                    //UILogger.This.Trace(string.Format("UploadFile->本地文件不存在 异常:{0}", localPath))
                    return boolResult;
                }
                else
                {
                    fileInfo = new FileInfo(localPath);
                }
                //远端路径校验
                if (string.IsNullOrEmpty(remoteDic))
                {
                    remoteDic = "/";
                }
                if (!remoteDic.StartsWith("/"))
                {
                    remoteDic = "/" + remoteDic;
                }
                if (!remoteDic.EndsWith("/"))
                {
                    remoteDic += "/";
                }

                //拼接远端路径
                remoteDic += fileName;

                if (Connect())
                {
                    using (FileStream fs = fileInfo.OpenRead())
                    {
                        //重名覆盖
                        boolResult = ftpClient.Upload(fs, remoteDic, FtpRemoteExists.Overwrite, true).IsSuccess();
                    }
                }
                else
                {
                    message = "网络连接失败";
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("UploadFile->上传文件 异常:{0}", ex.Message))
                message = string.Format("UploadFile->上传文件 异常:{0}", ex.Message);
                Console.WriteLine(message);
            }
            finally
            {
                DisConnect();
            }
            return boolResult;
        }

        /// <summary>
        /// 上传单文件
        /// </summary>
        /// <param name="localPath">本地路径(@"D:\abc.txt")</param>
        /// <param name="remoteDic">远端目录("/test")</param>
        /// <returns></returns>
        public bool UploadFile(string localPath, string remoteDic)
        {
            bool boolResult = false;
            FileInfo fileInfo = null;

            try
            {
                //本地路径校验
                if (!File.Exists(localPath))
                {
                    return boolResult;
                }
                else
                {
                    fileInfo = new FileInfo(localPath);
                }
                //远端路径校验
                if (string.IsNullOrEmpty(remoteDic))
                {
                    remoteDic = "/";
                }
                if (!remoteDic.StartsWith("/"))
                {
                    remoteDic = "/" + remoteDic;
                }
                if (!remoteDic.EndsWith("/"))
                {
                    remoteDic += "/";
                }

                //拼接远端路径
                remoteDic += fileInfo.Name;

                if (Connect())
                {
                    using (FileStream fs = fileInfo.OpenRead())
                    {
                        //重名覆盖
                        boolResult = ftpClient.Upload(fs, remoteDic, FtpRemoteExists.Overwrite, true).IsSuccess();
                    }
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("UploadFile->上传文件 异常:{0}", ex.Message))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        /// <summary>
        /// 通过流上传文件
        /// </summary>
        /// <param name="mStream"></param>
        /// <param name="fileName"></param>
        /// <param name="remoteDic"></param>
        /// <returns></returns>
        public bool UploadFileFromStream(Stream mStream, string fileName, string remoteDic)
        {
            bool boolResult = false;

            try
            {
                //远端路径校验
                if (string.IsNullOrEmpty(remoteDic))
                {
                    remoteDic = "/";
                }
                if (!remoteDic.StartsWith("/"))
                {
                    remoteDic = "/" + remoteDic;
                }
                if (!remoteDic.EndsWith("/"))
                {
                    remoteDic += "/";
                }

                //拼接远端路径
                remoteDic += fileName;

                //if (Connect())
                if (RetryExecute(Connect, new TimeSpan(0, 0, 0, 5)))
                {
                    //重名覆盖
                    boolResult = ftpClient.Upload(mStream, remoteDic, FtpRemoteExists.Overwrite, true).IsSuccess();
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("UploadFile->上传文件 异常:{0}", ex.Message))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        /// <summary>
        /// 上传流文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="fromRemoteDic"></param>
        /// <param name="toRemoteDic"></param>
        /// <param name="replyMsg"></param>
        /// <returns></returns>
        public bool CopyFileFromDic(string fileName, string fromRemoteDic, string toRemoteDic, out string replyMsg)
        {
            bool boolResult = false;
            replyMsg = "";
            try
            {
                #region 远端路径校验
                if (string.IsNullOrEmpty(fromRemoteDic))
                {
                    fromRemoteDic = "/";
                }
                if (!fromRemoteDic.StartsWith("/"))
                {
                    fromRemoteDic = "/" + fromRemoteDic;
                }
                if (!fromRemoteDic.EndsWith("/"))
                {
                    fromRemoteDic += "/";
                }
                if (string.IsNullOrEmpty(toRemoteDic))
                {
                    toRemoteDic = "/";
                }
                if (!toRemoteDic.StartsWith("/"))
                {
                    toRemoteDic = "/" + toRemoteDic;
                }
                if (!toRemoteDic.EndsWith("/"))
                {
                    toRemoteDic += "/";
                }
                #endregion

                //拼接远端路径
                fromRemoteDic += fileName;

                //if (Connect())
                if (RetryExecute(Connect, new TimeSpan(0, 0, 0, 5)))
                {
                    byte[] recipe;
                    boolResult = ftpClient.Download(out recipe, fromRemoteDic);
                    if (boolResult)
                    {
                        MemoryStream mStream = new MemoryStream(recipe);
                        try
                        {
                            ftpClient.DeleteDirectory(toRemoteDic);
                        }
                        catch
                        {
                            //不处理异常
                        }
                        //重名覆盖
                        boolResult = ftpClient.Upload(mStream, toRemoteDic + fileName, FtpRemoteExists.Overwrite, true).IsSuccess();
                        if (!boolResult)
                        {
                            replyMsg = "操作失败，请尝试重新操作!!!";
                        }
                    }
                    else
                    {
                        replyMsg = "程序文件不存在!!!";
                    }
                }
                else
                {
                    replyMsg = "程序服务器无法连接，请联系IT!!!";
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("UploadFile->上传文件 异常:{0}", ex.Message))
                replyMsg = "程序服务器发生异常，请联系IT!!!" + ex.Message;
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion


        #region 上传多文件
        /// <summary>
        /// 上传多文件
        /// </summary>
        /// <param name="localFiles">本地路径列表</param>
        /// <param name="remoteDic">远端目录("/test")</param>
        /// <returns></returns>
        public int UploadFiles(IEnumerable<string> localFiles, string remoteDic)
        {
            int count = 0;
            List<FileInfo> listFiles = new List<FileInfo>();

            if (localFiles == null)
            {
                return 0;
            }

            try
            {
                foreach (string file in localFiles)
                {
                    if (!File.Exists(file))
                    {
                        //UILogger.This.Trace(string.Format("UploadFile->本地文件不存在:{0}", file))
                        continue;
                    }
                    listFiles.Add(new FileInfo(file));
                }

                //远端路径校验
                if (string.IsNullOrEmpty(remoteDic))
                {
                    remoteDic = "/";
                }
                if (!remoteDic.StartsWith("/"))
                {
                    remoteDic = "/" + remoteDic;
                }
                if (!remoteDic.EndsWith("/"))
                {
                    remoteDic += "/";
                }

                if (Connect() && listFiles.Count > 0)
                {
                    count = ftpClient.UploadFiles(listFiles, remoteDic, FtpRemoteExists.Overwrite, true);
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("UploadFile->上传文件 异常:{0}", ex.ToString()))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return count;
        }
        #endregion

        #region 下载单文件
        /// <summary>
        /// 下载单文件
        /// </summary>
        /// <param name="localDic">本地目录(@"D:\test")</param>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <returns></returns>
        public bool DownloadFile(string localDic, string remotePath)
        {
            bool boolResult = false;
            string strFileName = string.Empty;

            try
            {
                //本地目录不存在，则自动创建
                if (!Directory.Exists(localDic))
                {
                    Directory.CreateDirectory(localDic);
                }
                //取下载文件的文件名
                strFileName = Path.GetFileName(remotePath);
                //拼接本地路径
                localDic = Path.Combine(localDic, strFileName);

                if (Connect())
                {
                    boolResult = ftpClient.DownloadFile(localDic, remotePath, FtpLocalExists.Overwrite).IsSuccess();
                }
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }

        /// <summary>
        /// 下载单文件
        /// </summary>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <returns></returns>
        public MemoryStream DownloadFileToStream(string remotePath)
        {
            bool boolResult = false;
            string strFileName = string.Empty;
            MemoryStream mStream = new MemoryStream();
            try
            {

                //取下载文件的文件名
                strFileName = Path.GetFileName(remotePath);

                if (Connect())
                {
                    boolResult = ftpClient.Download(mStream, remotePath, 0);
                }
                if (boolResult)
                    return mStream;
                else
                    return null;
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message); 
            }
            finally
            {
                DisConnect();
            }

            return mStream;
        }

        #endregion

        #region 下载单文件
        /// <summary>
        /// 
        /// </summary>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <param name="outBytes"></param>
        /// <param name="replyMsg"></param>
        /// <returns></returns>
        public bool DownloadFileBytes(string remotePath, out byte[] outBytes, out string replyMsg)
        {
            bool boolResult = false;

            try
            {
                if (Connect())
                {
                    boolResult = ftpClient.Download(out outBytes, remotePath);
                    if (!boolResult)
                    {
                        replyMsg = "程序文件不存在，请联系IT!!!";
                    }
                    else if (outBytes == null)
                    {
                        replyMsg = "程序文件大小不正确，请联系IT!!!";
                    }
                    else
                    {
                        replyMsg = "";
                    }
                }
                else
                {
                    outBytes = null;
                    replyMsg = "程序服务器无法连接，请联系IT!!!";
                }
            }
            catch (Exception ex)
            {
                outBytes = null;
                replyMsg = "发生未知错误，请联系IT!!! " + ex.Message.ToString();
                //////UILogger.This.Trace(string.Format("DownloadFile->下载文件 异常:{0}", ex.ToString()));
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion

        #region 删除单文件
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName">远程路径("/test/abc.txt")</param>
        /// <param name="replyMsg"></param>
        /// <returns></returns>
        public bool DeleteFile(string fileName,out string replyMsg)
        {
            bool boolResult = false;

            try
            {
                if (Connect())
                {
                    ftpClient.DeleteFile(fileName);
                    boolResult = true;
                    replyMsg = "";
                }
                else
                {
                    replyMsg = "程序服务器无法连接，请联系IT!!!";
                }
            }
            catch (Exception ex)
            {
                replyMsg = "发生未知错误，请联系IT!!! " + ex.Message.ToString();
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion

        #region 下载多文件
        /// <summary>
        /// 下载多文件
        /// </summary>
        /// <param name="localDic">本地目录(@"D:\test")</param>
        /// <param name="remoteFiles">远程路径列表</param>
        /// <returns></returns>
        public int DownloadFiles(string localDic, IEnumerable<string> remoteFiles)
        {
            int count = 0;
            if (remoteFiles == null)
            {
                return 0;
            }

            try
            {
                //本地目录不存在，则自动创建
                if (!Directory.Exists(localDic))
                {
                    Directory.CreateDirectory(localDic);
                }

                if (Connect())
                {
                    count = ftpClient.DownloadFiles(localDic, remoteFiles, FtpLocalExists.Overwrite);
                }
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message); 
            }
            finally
            {
                DisConnect();
            }

            return count;
        }
        #endregion

        #region 判断文件是否存在
        /// <summary>
        /// 判断文件是否存在
        /// </summary>
        /// <param name="remotePath">远程路径("/test/abc.txt")</param>
        /// <returns></returns>
        public bool IsFileExists(string remotePath)
        {
            bool boolResult = false;

            try
            {
                if (Connect())
                {
                    boolResult = ftpClient.FileExists(remotePath);
                }
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message); 
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion

        #region 判断目录是否存在
        /// <summary>
        /// 判断目录是否存在
        /// </summary>
        /// <param name="remotePath">远程路径("/test")</param>
        /// <returns></returns>
        public bool IsDirExists(string remotePath)
        {
            bool boolResult = false;

            try
            {
                if (Connect())
                {
                    boolResult = ftpClient.DirectoryExists(remotePath);
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("IsFileExists->判断文件是否存在 异常:{0}", ex.ToString()))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion

        #region 新建目录
        /// <summary>
        /// 新建目录
        /// </summary>
        /// <param name="remoteDic">远程目录("/test")</param>
        /// <returns></returns>
        public bool MakeDir(string remoteDic)
        {
            bool boolResult = false;

            try
            {
                if (Connect())
                {
                    ftpClient.CreateDirectory(remoteDic);

                    boolResult = true;
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("MakeDir->新建目录 异常:{0}", ex.ToString()))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion

        #region 重命名文件
        /// <summary>
        /// 新建目录
        /// </summary>
        /// <param name="sourcePath">原路径</param>
        /// <param name="destPath">目标路径("/test")</param>
        /// <returns></returns>
        public bool RenameFile(string sourcePath, string destPath)
        {
            bool boolResult = false;

            try
            {
                if (Connect())
                {
                    ftpClient.Rename(sourcePath, destPath);

                    boolResult = true;
                }
            }
            catch (Exception ex)
            {
                //UILogger.This.Trace(string.Format("MakeDir->新建目录 异常:{0}", ex.ToString()))
                Console.WriteLine(ex.Message);
            }
            finally
            {
                DisConnect();
            }

            return boolResult;
        }
        #endregion

        #region 清理
        /// <summary>
        /// 清理
        /// </summary>
        public void Clean()
        {
            //断开FTP
            DisConnect();

            if (ftpClient != null)
            {
                ftpClient.Dispose();
            }
        }
        #endregion

        /// <summary>
        /// 重试执行指定的方法，默认执行3次.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func">重试的方法</param>
        /// <param name="retryInterval">间隔时间</param>
        /// <param name="retryCount">执行次数</param>
        /// <returns></returns>
        public static T RetryExecute<T>(Func<T> func, TimeSpan retryInterval, int retryCount = 3)
        {
            var exceptions = new List<Exception>();

            for (int retry = 0; retry < retryCount; retry++)
            {
                try
                {
                    return func();
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                    System.Threading.Thread.Sleep(retryInterval);
                }
            }

            throw new AggregateException(exceptions);
        }
    }
}
