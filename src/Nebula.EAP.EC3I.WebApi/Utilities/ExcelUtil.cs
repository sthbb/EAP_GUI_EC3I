using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;

namespace Nebula.EAP.EC3I.WebApi.Utilities
{
    /// <summary>
    /// Excel工具类
    /// </summary>
    public class ExcelUtil
    {
        /// <summary>
        /// 保护构造
        /// </summary>
        protected ExcelUtil() { }
        /// <summary>
        /// 获取excel数据
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="fileExtension"></param>
        /// <param name="startRowIndex"></param>
        /// <returns></returns>
        public static List<List<string>> GetExcelData(Stream stream, string fileExtension,int startRowIndex=0)
        {
            IWorkbook wb = null;
            var res = new List<List<string>>();
            try
            {
                if (fileExtension.Equals(".xls"))
                {
                    wb = new HSSFWorkbook(stream);
                }
                else
                {
                    wb = new XSSFWorkbook(stream);
                }
                stream.Close();
                ISheet sheet = wb.GetSheetAt(0);
                IRow row = null;
                for (var i = startRowIndex; i <= sheet.LastRowNum; i++)
                {
                    row = sheet.GetRow(i);
                    if (row != null)
                    {
                        var datas = new List<string>();
                        for (int j = 0; j < row.LastCellNum; j++)
                        {
                            var cell = row.GetCell(j);
                            if (cell != null)
                            {
                                datas.Add(cell.ToString());
                            }
                            else
                            {
                                datas.Add(string.Empty);
                            }
                        }
                        res.Add(datas);
                    }
                }
                return res;
            }
            catch
            {
                //不处理异常
            }
            return res;
        }
    }
}
