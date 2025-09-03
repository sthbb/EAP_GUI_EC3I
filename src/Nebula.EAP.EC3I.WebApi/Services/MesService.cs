using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Generic;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// mes服务类
    /// </summary>
    public class MesService
    {
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="dataCenter"></param>
        public MesService([FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
        }

        /// <summary>
        /// 获取工站具体出货量
        /// </summary>
        /// <param name="cycle"></param>
        /// <param name="eqptype"></param>
        /// <param name="shift"></param>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <returns></returns>
        public List<Data> GetOutPutData(string cycle, string eqptype, string shift, string starttime, string endtime)
        {
            List<Data> outdata = new();
            if (cycle == "day")
            {
                List<Data> dailydata = _dataCenter.QueryDataTable("GetPersonalOutPutData", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqptype), ("SHIFT", shift),  ("START_TIME", starttime), ("END_TIME", endtime)).ToList<Data>();
                foreach (Data data in dailydata)
                {
                    data.DATES = Convert.ToDateTime(data.DATES).ToString("yyyy-MM-dd");
                    outdata.Add(data);
                }
            }
            if (cycle == "week")
            {
                DateTime dtstart = Convert.ToDateTime(starttime);
                DateTime dtend = Convert.ToDateTime(endtime);
                DateTime dtstartWeek = dtstart.AddDays(1 - Convert.ToInt32(dtstart.DayOfWeek.ToString("d"))); //获取开始时间的周一
                DateTime dtend1 = dtend.AddDays(1 - Convert.ToInt32(dtend.DayOfWeek.ToString("d")));
                DateTime dtendWeek = dtend1.AddDays(6);  //获取结束时间的周日

                if (dtstart.DayOfWeek.ToString("d") == "0")
                {
                    dtstartWeek = dtstart.AddDays(-6); //获取开始时间的周一
                }

                if (dtend.DayOfWeek.ToString("d") == "0")
                {
                    dtendWeek = dtend;  //获取结束时间的周日
                }

                int sp = dtendWeek.Subtract(dtstartWeek).Days;
                int weekCount = (sp + 1) / 7;
                for (int i = 0; i < weekCount; i++)
                {
                    string dts = dtstartWeek.AddDays(7 * i).ToString("yyyy-MM-dd 00:00:00");
                    string dte = dtstartWeek.AddDays(7 * i + 6).ToString("yyyy-MM-dd 00:00:00");
                    string dtsshort = dtstartWeek.AddDays(7 * i).ToString("yyyy-MM-dd");
                    string dteshort = dtstartWeek.AddDays(7 * i + 6).ToString("yyyy-MM-dd");
                    List<Data> weekdata = _dataCenter.QueryDataTable("GetOutPutByTypeAndTime", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqptype), ("SHIFT", shift),  ("START_TIME", dts), ("END_TIME", dte)).ToList<Data>();
                    if (weekdata ==null)
                    {
                        continue;
                    }
                    foreach (Data data in weekdata)
                    {
                        if (Convert.ToDateTime(dteshort) > Convert.ToDateTime(endtime))
                        {
                            dteshort = Convert.ToDateTime(endtime).ToString("yyyy-MM-dd");
                        }
                        data.DATES = dtsshort + "到" + dteshort;
                        outdata.Add(data);
                    }

                }
            }
            if (cycle == "month")
            {
                DateTime dtstart = Convert.ToDateTime(starttime);
                DateTime dtend = Convert.ToDateTime(endtime);

                int monthCount = (dtend.Year - dtstart.Year) * 12 - (dtstart.Month - dtend.Month);
                for (int i = 0; i <= monthCount; i++)
                {
                    string dts = dtstart.AddMonths(i).ToString("yyyy-MM-01 00:00:00");
                    string dte = Convert.ToDateTime(dts).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd 00:00:00");
                    string dtsshort = dtstart.AddMonths(i).ToString("yyyy-MM-01");
                    string dteshort = Convert.ToDateTime(dts).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                    if (Convert.ToDateTime(dteshort) > Convert.ToDateTime(endtime))
                    {
                        dteshort = Convert.ToDateTime(endtime).ToString("yyyy-MM-dd");
                        dte = endtime;
                    }
                    List<Data> monthdata = _dataCenter.QueryDataTable("GetOutPutByTypeAndTime", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqptype), ("SHIFT", shift), ("START_TIME", dts), ("END_TIME", dte)).ToList<Data>();
                    if (monthdata == null)
                    {
                        continue;
                    }
                    foreach (Data data in monthdata)
                    {
                        data.DATES = dtsshort + " 到 " + dteshort;
                        outdata.Add(data);
                    }
                }
            }
            if (cycle == "year")
            {
                DateTime dtstart = Convert.ToDateTime(starttime);
                DateTime dtend = Convert.ToDateTime(endtime);
                int yearCount = dtend.Year - dtstart.Year;
                for (int i = 0; i <= yearCount; i++)
                {
                    string dts = dtstart.AddYears(i).ToString("yyyy-01-01 00:00:00");
                    string dte = dtstart.AddYears(i).ToString("yyyy-12-31 00:00:00");
                    string dtsshort = dtstart.AddYears(i).ToString("yyyy-01-01");
                    string dteshort = dtstart.AddYears(i).ToString("yyyy-12-31");
                    if (Convert.ToDateTime(dteshort) > Convert.ToDateTime(endtime))
                    {
                        dteshort = Convert.ToDateTime(endtime).ToString("yyyy-MM-dd");
                        dte = endtime;
                    }
                    try
                    {
                        List<Data> yeardata = _dataCenter.QueryDataTable("GetOutPutByTypeAndTime", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqptype), ("SHIFT", shift), ("START_TIME", dts), ("END_TIME", dte)).ToList<Data>();
                        if (yeardata == null)
                        {
                            continue;
                        }
                        foreach (Data data in yeardata)
                        {
                            data.DATES = dtsshort + " 到 " + dteshort;
                            outdata.Add(data);
                        }
                    }
                    catch
                    {
                        return new List<Data>();
                    }

                }
            }
            return outdata;
        }

        /// <summary>
        /// 获取出货量总计数据
        /// </summary>
        /// <param name="cycle"></param>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <returns></returns>
        public List<DataSummary> GetOutSumData(string cycle, string starttime, string endtime)
        {
            List<DataSummary> outdata = new();
            if (cycle == "day")
            {
                List<DataSummary> dailydata = _dataCenter.QueryDataTable("GetOutSumList", _dataCenter.GetDefaultVer(), ("START_TIME", starttime), ("END_TIME", endtime)).ToList<DataSummary>();
                foreach (DataSummary data in dailydata)
                {
                    data.DATES = Convert.ToDateTime(data.DATES).ToString("yyyy-MM-dd");
                    outdata.Add(data);
                }
            }
            if (cycle == "week")
            {
                DateTime dtstart = Convert.ToDateTime(starttime);
                DateTime dtend = Convert.ToDateTime(endtime);
                DateTime dtstartWeek = dtstart.AddDays(1 - Convert.ToInt32(dtstart.DayOfWeek.ToString("d"))); //获取开始时间的周一
                DateTime dtend1 = dtend.AddDays(1 - Convert.ToInt32(dtend.DayOfWeek.ToString("d")));
                DateTime dtendWeek = dtend1.AddDays(6);  //获取结束时间的周日

                if (dtstart.DayOfWeek.ToString("d") == "0")
                {
                    dtstartWeek = dtstart.AddDays(-6); //获取开始时间的周一
                }

                if (dtend.DayOfWeek.ToString("d") == "0")
                {
                    dtendWeek = dtend;  //获取结束时间的周日
                }

                int sp = dtendWeek.Subtract(dtstartWeek).Days;
                int weekCount = (sp + 1) / 7;
                for (int i = 0; i < weekCount; i++)
                {
                    string dts = dtstartWeek.AddDays(7 * i).ToString("yyyy-MM-dd 00:00:00");
                    string dte = dtstartWeek.AddDays(7 * i + 6).ToString("yyyy-MM-dd 00:00:00");
                    string dtsshort = dtstartWeek.AddDays(7 * i).ToString("yyyy-MM-dd");
                    string dteshort = dtstartWeek.AddDays(7 * i + 6).ToString("yyyy-MM-dd");
                    List<DataSummary> weekdata = _dataCenter.QueryDataTable("GetOutSumByTypeAndTime", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<DataSummary>();
                    if (weekdata == null)
                    {
                        continue;
                    }
                    foreach (DataSummary data in weekdata)
                    {
                        if (Convert.ToDateTime(dteshort) > Convert.ToDateTime(endtime))
                        {
                            dteshort = Convert.ToDateTime(endtime).ToString("yyyy-MM-dd");
                        }
                        data.DATES = dtsshort + " 到 " + dteshort;
                        if (data.QTY is not null)
                        {
                            outdata.Add(data);
                        }
                    }

                }
            }
            if (cycle == "month")
            {
                DateTime dtstart = Convert.ToDateTime(starttime);
                DateTime dtend = Convert.ToDateTime(endtime);

                int monthCount = (dtend.Year - dtstart.Year) * 12 - (dtstart.Month - dtend.Month);
                for (int i = 0; i <= monthCount; i++)
                {
                    string dts = dtstart.AddMonths(i).ToString("yyyy-MM-01 00:00:00");
                    string dte = Convert.ToDateTime(dts).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd 00:00:00");
                    string dtsshort = dtstart.AddMonths(i).ToString("yyyy-MM-01");
                    string dteshort = Convert.ToDateTime(dts).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                    if (Convert.ToDateTime(dteshort) > Convert.ToDateTime(endtime))
                    {
                        dteshort = Convert.ToDateTime(endtime).ToString("yyyy-MM-dd");
                        dte = endtime;
                    }
                    List<DataSummary> monthdata = _dataCenter.QueryDataTable("GetOutSumByTypeAndTime", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<DataSummary>();
                    if (monthdata == null)
                    {
                        continue;
                    }
                    foreach (DataSummary data in monthdata)
                    {
                        data.DATES = dtsshort + " 到 " + dteshort;
                        if (data.QTY is not null)
                        {
                            outdata.Add(data);
                        }
                    }
                }
            }
            if (cycle == "year")
            {
                DateTime dtstart = Convert.ToDateTime(starttime);
                DateTime dtend = Convert.ToDateTime(endtime);
                int yearCount = dtend.Year - dtstart.Year;
                for (int i = 0; i <= yearCount; i++)
                {
                    string dts = dtstart.AddYears(i).ToString("yyyy-01-01 00:00:00");
                    string dte = dtstart.AddYears(i).ToString("yyyy-12-31 00:00:00");
                    string dtsshort = dtstart.AddYears(i).ToString("yyyy-01-01");
                    string dteshort = dtstart.AddYears(i).ToString("yyyy-12-31");
                    if (Convert.ToDateTime(dteshort) > Convert.ToDateTime(endtime))
                    {
                        dteshort = Convert.ToDateTime(endtime).ToString("yyyy-MM-dd");
                        dte = endtime;
                    }
                    List<DataSummary> yeardata = _dataCenter.QueryDataTable("GetOutSumByTypeAndTime", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<DataSummary>();
                    if (yeardata == null)
                    {
                        continue;
                    }
                    foreach (DataSummary data in yeardata)
                    {
                        data.DATES = dtsshort + " 到 " + dteshort;
                        if (data.QTY is not null)
                        {
                            outdata.Add(data);
                        }
                    }
                }
            }
            return outdata;
        }

    }
}
