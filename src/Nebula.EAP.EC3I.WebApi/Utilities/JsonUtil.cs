using Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Nebula.EAP.Core.Common.Utilities
{
    /// <summary>
    /// Json工具类
    /// </summary>
    public class JsonUtil
    {

        /// <summary>
        /// 保护构造
        /// </summary>
        protected JsonUtil() { }
        #region write RequestJson Utilities

        /// <summary>
        /// Write Request Socket Json
        /// </summary>
        /// <param name="key"></param>
        /// <param name="mType"></param>
        /// <param name="name"></param>
        /// <param name="version"></param>
        /// <param name="obj">属性对象类</param>
        /// <returns></returns>
        public static string WriteRequestJson(string key, string mType, string name, string version, object obj)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append('{');
            sb.Append("key:" + "\"" + key + "\",");
            sb.Append("type:" + "\"" + mType + "\",");
            sb.Append("name:" + "\"" + name + "\",");
            sb.Append("version:" + "\"" + version + "\",");
            sb.Append("para:");
            sb.Append('{');

            if (obj != null)
            {
                PropertyInfo[] properties = obj.GetType().GetProperties(BindingFlags.GetField
                    | BindingFlags.GetProperty
                    | BindingFlags.Instance
                    | BindingFlags.NonPublic
                    | BindingFlags.Public
                    | BindingFlags.SetField
                    | BindingFlags.Static
                    | BindingFlags.SetProperty);
                int count = 0;
                foreach (PropertyInfo p in properties)
                {
                    object objectValue = p.GetGetMethod().Invoke(obj, null);
                    if (objectValue != null)
                    {
                        string strValue = null;
                        if (objectValue.GetType().Name.Contains("List"))
                        {
                            strValue = StringFormat(ObjectToJson(objectValue));
                        }
                        else strValue = StringFormat(objectValue);
                        if (null != strValue)
                        {
                            sb.Append(p.Name + ":");
                            sb.Append(strValue + ",");
                            count++;
                        }
                    }
                }
                if (count > 0)
                {
                    sb.Remove(sb.Length - 1, 1);
                }
            }
            sb.Append('}');
            sb.Append('}');
            return sb.ToString();
        }


        /// <summary>
        /// Write Request Socket Json
        /// </summary>
        /// <param name="key"></param>
        /// <param name="mType"></param>
        /// <param name="eqId"></param>
        /// <param name="name"></param>
        /// <param name="version"></param>
        /// <param name="obj">属性对象类</param>
        /// <returns></returns>
        public static string WriteRequestJson(string key, string eqId, string mType, string name, string version, object obj)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append('{');
            sb.Append("key:" + "\"" + key + "\",");
            sb.Append("eqpid:" + "\"" + eqId + "\",");
            sb.Append("type:" + "\"" + mType + "\",");
            sb.Append("name:" + "\"" + name + "\",");
            sb.Append("version:" + "\"" + version + "\",");
            sb.Append("para:");
            sb.Append('{');

            if (obj != null)
            {
                PropertyInfo[] properties = obj.GetType().GetProperties(BindingFlags.GetField | BindingFlags.GetProperty | BindingFlags.Instance |
            BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.SetField | BindingFlags.Static |
            BindingFlags.SetProperty);
                int count = 0;
                foreach (PropertyInfo p in properties)
                {
                    object objectValue = p.GetGetMethod().Invoke(obj, null);
                    if (objectValue != null)
                    {
                        string strValue = null;
                        if (objectValue.GetType().Name.Contains("List"))
                        {
                            strValue = StringFormat(ObjectToJson(objectValue));
                        }
                        else strValue = StringFormat(objectValue);
                        if (null != strValue)
                        {
                            sb.Append(p.Name + ":");
                            sb.Append(strValue + ",");
                            count++;
                        }
                    }
                }
                if (count > 0)
                {
                    sb.Remove(sb.Length - 1, 1);
                }
            }
            sb.Append('}');
            sb.Append('}');
            return sb.ToString();
        }

        #endregion write RequestJson Utilities 

        #region Receive ReplyJson Utilities 

        /// <summary>
        /// 集合转换为DataTable
        /// </summary>
        /// <param name="dataList"></param>
        /// <returns></returns>
        public static DataTable ListConvertToDataTable_Decimal2(List<Dictionary<string, object>> dataList)
        {
            DataTable dt = new();
            bool flag = true;
            foreach (Dictionary<string, object> tempdata in dataList)
            {
                if (flag)
                {
                    foreach (var v in tempdata)
                    {
                        bool isNum = double.TryParse(v.Value.ToString(), out double num);
                        if (isNum)
                            dt.Columns.Add(v.Key.ToString(), typeof(double));
                        else if (string.IsNullOrEmpty(v.Value.ToString()))
                            dt.Columns.Add(v.Key.ToString(), typeof(double));
                        else
                            dt.Columns.Add(v.Key.ToString(), typeof(string));
                    }
                }
                flag = false;

                DataRow row = dt.NewRow();

                int k = 0;
                string[] values = new string[tempdata.Values.Count];
                foreach (var v in tempdata)
                {
                    values[k++] = v.Value.ToString();
                }
                for (int count = 0; count < values.Length; count++)
                {
                    double number = -1;
                    bool result = double.TryParse(values[count], out number);
                    if (result)
                        row[dt.Columns[count].ColumnName] = number;
                    else if (string.IsNullOrEmpty(values[count]))
                        row[dt.Columns[count].ColumnName] = 0;
                    else
                        row[dt.Columns[count].ColumnName] = values[count];
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
        #endregion Receive ReplyJson Utilities

        

        /// <summary>
        /// format string、date、bool
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static string StringFormat(object obj)
        {
            string res;
            switch (obj)
            {
                case DateTime time:
                    res = $"\"{ time:yyyy-MM-dd HH:mm:ss}\"";
                    break;
                case bool bl:
                    res = "\"" + bl.ToString().ToLower() + "\"";
                    break;
                case string str:
                    res = StringFilter(str);
                    res = "\"" + res + "\"";
                    break;
                case Guid guid:
                    res = "\"" + guid.ToString() + "\"";
                    break;
                case null:
                    res = null;
                    break;
                default:
                    res = "\"" + obj.ToString() + "\"";
                    break;
                
            }
            return res;
        }

        /// <summary>
        /// Filter string
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private static string StringFilter(string str)
        {
            StringBuilder sb = new();
            char[] charArray = str.ToCharArray();
            foreach (char c in charArray)
            {
                switch (c)
                {
                    case '\"':
                        sb.Append("\\\""); break;
                    case '\\':
                        sb.Append("\\\\"); break;
                    case '/':
                        sb.Append("\\/"); break;
                    case '\b':
                        sb.Append("\\b"); break;
                    case '\f':
                        sb.Append("\\f"); break;
                    case '\n':
                        sb.Append("\\n"); break;
                    case '\r':
                        sb.Append("\\r"); break;
                    case '\t':
                        sb.Append("\\t"); break;
                    default:
                        sb.Append(c); break;
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 获取WebService参数
        /// </summary>
        /// <param name="listArgs"></param>
        /// <returns></returns>
        public static string GetWebService_Argument(List<object[]> listArgs)
        {
            StringBuilder strArgs =new();
            for (int i = 0; i < listArgs.Count; i++)
            {
                object[] args = listArgs[i];
                // args[0] : name, args[1]: value, args[2]: type
                strArgs.Append( args[0].ToString() + ",");

                Type type = args[1].GetType();
                if (type == typeof(Int16) || type == typeof(Int32) || type == typeof(Int32))
                {
                    if (args[2].ToString().Contains('&'))
                    {
                        strArgs.Append( args[1].ToString() + ",int&");
                    }
                    else
                    {
                        strArgs.Append( args[1].ToString() + ",int");
                    }
                }
                else if (type == typeof(bool) || type == typeof(Boolean))
                {
                    if (args[2].ToString().Contains('&'))
                    {
                        strArgs.Append( args[1].ToString() + ",bool&");
                    }
                    else
                    {
                        strArgs.Append( args[1].ToString() + ",bool");
                    }
                }
                else if (type == typeof(string) || type == typeof(String))
                {
                    if (args[2].ToString().Contains('&'))
                    {
                        strArgs.Append( args[1].ToString() + ",string&");
                    }
                    else
                    {
                        strArgs .Append(args[1].ToString() + ",string");
                    }
                }
                else
                {
                    if (args[2].ToString().Contains('&'))
                    {
                        strArgs .Append( args[1].ToString() + ",string&");
                    }
                    else
                    {
                        strArgs .Append(args[1].ToString() + ",string");
                    }
                }

                if (i < listArgs.Count - 1)
                {
                    strArgs.Append(';');
                }
            }
            return strArgs.ToString();
        }

        /// <summary>
        /// 内存对象转换为json字符串
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ObjectToJson(object obj)
        {
            DataContractJsonSerializer serializer = new(obj.GetType());
            MemoryStream stream = new();
            serializer.WriteObject(stream, obj);
            byte[] dataBytes = new byte[stream.Length];
            stream.Position = 0;
            stream.Read(dataBytes, 0, (int)stream.Length);
            return Encoding.UTF8.GetString(dataBytes);
        }

        /// <summary>
        /// 根据键获取值
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static List<List<string>> GetValueByKey(Dictionary<string, List<List<string>>> dic, string key)
        {
            return dic.FirstOrDefault(w=>w.Key==key).Value;
        }

        /// <summary>
        /// 根据DataTable获取Json
        /// </summary>
        /// <param name="myTable"></param>
        /// <returns></returns>
        public static JArray getJson(DataTable myTable)
        {
            List<string> list = new();
            foreach (DataColumn col in myTable.Columns)
            {
                list.Add(col.ColumnName);
            }
            JObject jb = new();
            JArray ja = new();
            foreach (DataRow row in myTable.Rows)
            {
                JObject Jtemp = new();
                list.ForEach(x => Jtemp.Add(x, (JToken)(row[x].ToString())));
                ja.Add(Jtemp);
            }
            jb.Add("rows", ja);
            return ja;
        }

        /// <summary>
        /// Json字符串转内存对象
        /// </summary>
        /// <param name="jsonString"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static object JsonToObject(string jsonString, object obj)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            MemoryStream mStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonString));
            return serializer.ReadObject(mStream);
        }

        /// <summary>
        /// List转成DataTable
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="entities">实体集合</param>
        public static DataTable ListToDt<T>(List<T> entities)
        {
            if (entities == null || entities.Count == 0)
            {
                return new DataTable();
            }

            var result = CreateTable<T>();
            FillData(result, entities);
            return result;
        }

        /// <summary>
        /// 创建表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private static DataTable CreateTable<T>()
        {
            var result = new DataTable();
            var type = typeof(T);
            foreach (var property in type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
            {
                var propertyType = property.PropertyType;
                if ((propertyType.IsGenericType) && (propertyType.GetGenericTypeDefinition() == typeof(Nullable<>)))
                    propertyType = propertyType.GetGenericArguments()[0];
                result.Columns.Add(property.Name, propertyType);
            }
            return result;
        }

        /// <summary>
        /// 填充数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <param name="entities"></param>
        private static void FillData<T>(DataTable dt, IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                dt.Rows.Add(CreateRow(dt, entity));
            }
        }

        /// <summary>
        /// 创建行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private static DataRow CreateRow<T>(DataTable dt, T entity)
        {
            DataRow row = dt.NewRow();
            var type = typeof(T);
            foreach (var property in type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
            {
                row[property.Name] = property.GetValue(entity) ?? DBNull.Value;
            }
            return row;
        }
    }
}