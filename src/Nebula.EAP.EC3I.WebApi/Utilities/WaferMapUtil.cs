using Nebula.EAP.EC3I.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nebula.EAP.Core.Common.Utilities
{
    /// <summary>
    /// waferMap工具类
    /// </summary>
    public static class WaferMapUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="binList"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public static string ConvertMapBinList_ASCII(string binList, ref int len)
        {
            try
            {
                StringBuilder convertMap=new StringBuilder() ;
                
                byte[] binChar = Encoding.ASCII.GetBytes(binList);
                len = binChar.Length;

                for (int i = 0; i < len; i++)
                {
                    convertMap.Append ( binChar[i] + " ");
                }

                return convertMap.ToString();
            }
            catch
            {
                return null;
            }

        }
        /// <summary>
        /// wafer单颗数据转换为ASCII
        /// </summary>
        /// <param name="bin"></param>
        /// <returns></returns>
        public static string ConvertToASCII_Single(string bin)
        {
            try
            {
                string convertBin = string.Empty;

                byte[] binChar = Encoding.ASCII.GetBytes(bin);
                convertBin = binChar[0].ToString();

                return convertBin;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sBCEQU"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public static string ConvertToASCII_BCEQU(string sBCEQU, ref int len)
        {
            try
            {
                List<string> WaferGoodStr = new List<string>();
                string convertBCEQU = string.Empty;
                if (!string.IsNullOrWhiteSpace(sBCEQU) && sBCEQU.Length > 5)
                {
                    //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
                    sBCEQU.Split(',')?.AsEnumerable().Where(w => w.Contains(':'))?.ToList().ForEach(bc =>
                    {
                        var cstr = bc.Trim().Split(' ');
                        if (cstr.Length > 1) WaferGoodStr.Add(cstr[1][0].ToString());
                    });
                }

                len = WaferGoodStr.Count;

                WaferGoodStr.ForEach(bs =>
                {
                    convertBCEQU = convertBCEQU + ConvertToASCII_Single(bs) + " ";
                });

                convertBCEQU = convertBCEQU.Substring(0, convertBCEQU.Length - 1);
                return convertBCEQU;
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 解析好品字符
        /// </summary>
        /// <param name="sBCEQU"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public static string ConvertTo_BCEQU(string sBCEQU, ref int len)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sBCEQU))
                {
                    len = 1;
                    return "1";
                }
                List<string> WaferGoodStr = new List<string>();
                string convertBCEQU = string.Empty;
                if (sBCEQU.Length > 5)
                {
                    //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
                    sBCEQU.Split(',')?.AsEnumerable().Where(w => w.Contains(':'))?.ToList().ForEach(bc =>
                    {
                        var cstr = bc.Trim().Split(' ');
                        if (cstr.Length > 1) WaferGoodStr.Add(cstr[1][0].ToString());
                    });
                }

                len = WaferGoodStr.Count;

                WaferGoodStr.ForEach(bs =>
                {
                    convertBCEQU = convertBCEQU + bs + " ";
                });

                convertBCEQU = convertBCEQU.Substring(0, convertBCEQU.Length - 1);
                return convertBCEQU;
            }
            catch
            {
                return "1";
            }
        }
        /// <summary>
        /// ASCII TO CHAR
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static string ConvertASCIITo_Char_Single(int code)
        {
            string convertResult = string.Empty;
            try
            {
                byte[] byteCode = new byte[1];
                byteCode[0] = (byte)code;
                if (!string.IsNullOrWhiteSpace(code.ToString()) && code.ToString().Length > 0)
                {
                    ASCIIEncoding ASCIITochar = new ASCIIEncoding();
                    convertResult = ASCIITochar.GetChars(byteCode)[0].ToString();
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return convertResult;
        }
        /// <summary>
        /// wafer旋转数据下载
        /// </summary>
        /// <param name="fnloc"></param>
        /// <param name="isEven"></param>
        /// <returns></returns>
        public static int GetWaferRotation_Download(string fnloc, ref bool isEven)
        {
            int result;
            switch (fnloc)
            {
                case "90":
                    result = 1;
                    isEven = false;
                    break;
                case "180":
                    result = 2;
                    isEven = true;
                    break;
                case "270":
                    result = 3;
                    isEven = false;
                    break;
                default:
                    result = 0;
                    isEven = true;
                    break;
            }
            return result;
        }
        /// <summary>
        /// wafer旋转数据上传
        /// </summary>
        /// <param name="fnloc"></param>
        /// <param name="isEven"></param>
        /// <returns></returns>
        public static int GetWaferRotation_Upload(string fnloc, ref bool isEven)
        {
            int result;
            switch (fnloc)
            {
                case "90":
                    result = 3;
                    isEven = false;
                    break;
                case "180":
                    result = 2;
                    isEven = true;
                    break;
                case "270":
                    result = 1;
                    isEven = false;
                    break;
                default:
                    result = 0;
                    isEven = true;
                    break;
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourCodes"></param>
        /// <param name="isAscii"></param>
        /// <returns></returns>
        public static List<string> ConvertToStringList_EQPCode(string sourCodes, bool isAscii)
        {
            List<string> lstResult = new List<string>();

            if (isAscii)
            {
                sourCodes.ToCharArray().ToList().ForEach(bc =>
                {
                    lstResult.Add(bc.ToString());
                });
            }
            else
            {
                sourCodes.Split(' ').ToList().ForEach(bc =>
                {
                    if (int.TryParse(bc, out int bcode))
                    {
                        lstResult.Add(ConvertASCIITo_Char_Single(bcode));
                    }
                });
            }
            return lstResult;
        }
       /// <summary>
       /// 
       /// </summary>
       /// <param name="sBCEQU"></param>
       /// <returns></returns>
        public static List<string> GetdbBCEQUList(string sBCEQU)
        {
            List<string> WaferGoodStr = new List<string>();
            try
            {
                if (string.IsNullOrWhiteSpace(sBCEQU))
                {
                    WaferGoodStr.Add("1");
                    return WaferGoodStr;
                }
                if (sBCEQU.Length > 5)
                {
                    //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
                    sBCEQU.Split(',')?.AsEnumerable().Where(w => w.Contains(':'))?.ToList().ForEach(bc =>
                    {
                        var cstr = bc.Trim().Split(' ');
                        if (cstr.Length > 1) WaferGoodStr.Add(cstr[1][0].ToString());
                    });
                }
                return WaferGoodStr;
            }
            catch
            { 
                WaferGoodStr.Add("1");
                return WaferGoodStr;
            }
        }

        #region 处理BIN　CODE　LIST(当出现多位字符表示一个DIE时，用制表符区分)
        /// <summary>
        /// 将字符串BIN CODE LIST转化为字符串
        /// </summary>
        /// <param name="binListStr"></param>
        public static string FormatStrBinList(string binListStr)
        {
            var binListArr = FormatBinListToArray(binListStr);
            return FormatBinListToStr(binListArr);
        }

        /// <summary>
        /// 将string[]转化为string[]
        /// </summary>
        /// <param name="binList"></param>
        public static string[] FormatArrBinList(string[] binList)
        {
            var binListStr = FormatBinListToStr(binList);
            return FormatBinListToArray(binListStr);
        }

        /// <summary>
        /// 将string[]转化为字符串BIN CODE LIST
        /// </summary>
        /// <param name="newBinList"></param>
        /// <returns></returns>
        public static string FormatBinListToStr(string[] newBinList)
        {
            newBinList = newBinList.Where(s => !string.IsNullOrEmpty(s.Trim()) && !string.IsNullOrWhiteSpace(s.Trim())).ToArray();//去空

            var multiStr = newBinList.FirstOrDefault(s => s.Trim().Length > 1);
            if (string.IsNullOrEmpty(multiStr))
            {
                return string.Join("", newBinList);
            }
            else
            {
                return string.Join("\t", newBinList);
            }
        }

        /// <summary>
        /// 将字符串BIN CODE LIST转为string[]
        /// </summary>
        /// <param name="binListStr"></param>
        /// <returns></returns>
        public static string[] FormatBinListToArray(string binListStr)
        {
            string[] newBinList;
            if (binListStr.Contains("\t"))
            {
                newBinList = binListStr.Split(new char[] { '\t', '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            }
            else
            {
                newBinList = binListStr.ToCharArray().ToList().ConvertAll(x => x.ToString()).ToArray();
            }
            return newBinList;
        }

        /// <summary>
        /// 获取BIN CODE SET
        /// </summary>
        /// <param name="binListStr"></param>
        /// <returns></returns>
        public static string[] GetBinCodeSet(string binListStr)
        {
            string[] newBinList;
            if (binListStr.Contains("\t"))
            {
                newBinList = binListStr.Split(new char[] { '\t', '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                newBinList = newBinList.Distinct().ToArray();
            }
            else
            {
                newBinList = binListStr.ToCharArray().Distinct().ToList().ConvertAll(x => x.ToString()).ToArray();
            }
            return newBinList;
        }
        #endregion

        /// <summary>
        /// 获取INK元素的行列集合
        /// </summary>
        /// <param name="columns"></param>
        /// <param name="binListStr"></param>
        /// <param name="originBinListStr"></param>
        /// <returns></returns>
        public static List<int[]> GetInkCodeArr(int columns, string binListStr, string originBinListStr)
        {
            List<int[]> inkArr = new List<int[]>();
            string[] binArr = WaferMapUtil.FormatBinListToArray(binListStr);
            string[] originBinArr = WaferMapUtil.FormatBinListToArray(originBinListStr);
            if (originBinArr.Length > 0 && binArr.Length == originBinArr.Length)
            {
                for (int i = 0; i < binArr.Length; i++)
                {
                    if (!binArr[i].ToString().Equals(originBinArr[i].ToString()))
                    {
                        int row = i / columns;
                        int column = i % columns;
                        int[] index = new int[] { row, column };
                        inkArr.Add(index);
                    }
                }
            }
            return inkArr;
        }

        /// <summary>
        /// 获取wafermap好品编码
        /// </summary>
        /// <param name="waferInfo"></param>
        /// <returns></returns>
        public static string GetWaferInkGoodStr(WaferMap waferInfo)
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(waferInfo.INK_GOODBC))
            {
                waferInfo.INK_GOODBC.Split(',')?.ToList().ForEach(bc =>
                {
                    sb.Append(bc).Append(",");
                });
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(waferInfo.BCEQU) && waferInfo.BCEQU.Length > 5)
                {
                    //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
                    waferInfo.BCEQU.Split(',')?.Where(w => w.Contains(':'))?.ToList().ForEach(bc =>
                    {
                        var cstr = bc.Trim().Split(' ');
                        if (cstr.Length > 1) {
                            sb.Append(cstr[1][0].ToString()).Append(",");
                        }
                    });
                }
                if (!string.IsNullOrWhiteSpace(waferInfo.EQ_BCEQU) && !string.IsNullOrWhiteSpace(waferInfo.EQ_NULBC))
                {
                    waferInfo.EQ_BCEQU.Split(",")?.ToList().ForEach(bc =>
                    {
                        sb.Append(bc).Append(",");
                    });
                }
                if (sb.Length == 0)
                {
                    sb.Append("1");
                    sb.Append(",");
                    sb.Append("A");
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 获取wafermap空编码
        /// </summary>
        /// <param name="waferInfo"></param>
        /// <returns></returns>
        public static string GetWaferInkEmptyStr(WaferMap waferInfo)
        {
            StringBuilder sb = new StringBuilder();
            
            //默认第一个字符是空编码
            string nullCode = FormatBinListToArray(waferInfo.BIN_LIST?.ToString()).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(nullCode)) {
                sb.Append(nullCode).Append(",");
            }
            
            //空编码
            if (!string.IsNullOrWhiteSpace(waferInfo.INK_NULBC))
            {
                waferInfo.INK_NULBC.Split(',')?.ToList().ForEach(bc =>
                {
                    sb.Append(bc).Append(",");
                });
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(waferInfo.NULBC))
                {
                    waferInfo.NULBC.Split(',')?.ToList().ForEach(bc =>
                    {
                        sb.Append(bc).Append(",");
                    });
                }
                if (!string.IsNullOrWhiteSpace(waferInfo.EQ_BCEQU) && !string.IsNullOrWhiteSpace(waferInfo.EQ_NULBC))
                {
                    waferInfo.EQ_NULBC.Split(',')?.ToList().ForEach(bc =>
                    {
                        sb.Append(bc).Append(",");
                    });
                }
                if (sb.Length == 0)
                {
                    sb.Append(".");
                }
            }
            
            return sb.ToString();
        }
    }
}
