using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Nebula.EAP.EC3I.WebApi.Utilities
{
    /// <summary>
    /// Engine扩展
    /// </summary>
    public static class EngineExtendImitate
    {
        /// <summary>
        /// 获取自定义属性
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="attributeType"></param>
        /// <returns></returns>
        public static T GetCustomAttr<T>(this MemberInfo type, Type attributeType) where T : Attribute
        {
            var attributes = type.GetCustomAttributes(attributeType, true);
            return attributes.FirstOrDefault() as T;
        }
        /// <summary>
        /// 泛型类型转换
        /// </summary>
        /// <typeparam name="T">要转换的基础类型</typeparam>
        /// <param name="val">要转换的值</param>
        /// <param name="def">转换失败返回的默认值</param>
        /// <returns></returns>
        public static T ConvertType<T>(this object val, T def = default(T))
        {
            if (val == null) return def;//返回类型的默认值
            Type tp = typeof(T);
            //泛型Nullable判断，取其中的类型
            if (tp.IsGenericType)
            {
                tp = tp.GetGenericArguments()[0];
            }
            //string直接返回转换
            if (tp.Name.ToLower() == "string")
            {
                return (T)val;
            }

            //反射获取TryParse方法
            var TryParse = tp.GetMethod("TryParse", BindingFlags.Public | BindingFlags.Static, Type.DefaultBinder,
                                            new Type[] { typeof(string), tp.MakeByRefType() },
                                            new ParameterModifier[] { new ParameterModifier(2) });
            var parameters = new object[] { val.ToString(), Activator.CreateInstance(tp) };
            bool success = (bool)TryParse.Invoke(null, parameters);
            //成功返回转换后的值，否则返回类型的默认值
            if (success)
            {
                return (T)parameters[1];
            }
            return def;
        }




        /// <summary>
        /// 获得DataTable中第一条数据的Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static T GetTopModel<T>(this DataTable dt) where T : new()
        {
            if (dt?.Rows.Count > 0)
            {
                return dt.Rows[0].ToPropertyModel<T>(dt.Columns, new T());
            }
            else return default(T);
        }
        /// <summary>
        /// 将一行DataRow变为一个Model
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dr"></param>
        /// <param name="Columns"></param>
        ///  <param name="temp"></param>
        /// <returns></returns>
        public static T ToPropertyModel<T>(this DataRow dr, DataColumnCollection Columns, T temp)
        {
            foreach (DataColumn dc in Columns)
            {
                if (dr[dc.ColumnName] != DBNull.Value)
                {
                    var value = dr[dc.ColumnName];
                    SetValue(temp, dc.ColumnName, value);
                }
            }
            return temp;
        }
        /// <summary>
        /// 主要作用将从redis中取的byte[]，转换回来
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="parWhere"></param>
        /// <param name="temp"></param>
        /// <returns></returns>
        public static T ToPropertyParWhere<T>(this (string, object)[] parWhere, T temp)
        {

            foreach (var item in parWhere)
            {
                if (item.Item2 != null)
                {
                    var value = item.Item2;
                    SetValue(temp, item.Item1, value, item);
                }
            }
            return temp;
        }

        /// <summary>
        /// 通过反射设置字段的值
        /// 只string=>Byte[]转换，其他莫要动
        /// </summary>
        /// <param name="model"></param>
        /// <param name="fieldName"></param>
        /// <param name="val"></param>
        /// <param name="parWhere"></param>
        public static void SetValue(object model, string fieldName, object val, ValueTuple<string, object> parWhere)
        {
            var property = model.GetType().GetProperty(fieldName);
            object value = null;
            if (val!=null&&val.ToString().Trim() != "")
            {
                switch (property.PropertyType.Name)
                {
                    case "Byte[]":
                        value = Convert.FromBase64String(val.ToString());
                        break;
                    default:
                        break;
                }
            }
            parWhere.Item2 = value;
        }


        /// <summary>
        /// 通过反射设置字段的值
        /// 增加string=>Byte[]转换
        /// </summary>
        /// <param name="model"></param>
        /// <param name="fieldName"></param>
        /// <param name="val"></param>
        public static void SetValue(object model, string fieldName, object val)
        {
            var property = model.GetType().GetProperty(fieldName);
            object value = null;
            if (val!=null&&val.ToString().Trim() != "")
            {
                switch (property.PropertyType.Name)
                {
                    case "Guid":
                        value = new Guid(val.ToString());
                        break;
                    case "TimeSpan":
                        value = TimeSpan.Parse(val.ToString());
                        break;
                    case "Byte[]":
                        value = Convert.FromBase64String(val.ToString());
                        break;
                    default:
                        if (!property.PropertyType.IsGenericType)
                        {
                            //如果是枚举型
                            if (property.PropertyType.BaseType == typeof(Enum))
                            {
                                value = Enum.Parse(property.PropertyType, val.ToString());
                            }
                            else value = Convert.ChangeType(val, property.PropertyType);
                        }
                        else
                        {
                            Type genericTypeDefinition = property.PropertyType.GetGenericTypeDefinition();
                            if (genericTypeDefinition == typeof(Nullable<>))
                            {
                                value = Convert.ChangeType(val, Nullable.GetUnderlyingType(property.PropertyType));
                            }
                        }
                        break;
                }
            }
            property.SetValue(model, value, null);
        }
        /// <summary>
        /// 通过名称获得Enum
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Name"></param>
        /// <returns></returns>
        public static T GetEnum<T>(this string Name) where T : struct
        {
            if (Enum.TryParse<T>(Name, out T enu))
            {
                return enu;
            }
            else {
                var ex= new Exception($"{Name} 不存在于枚举类型中");
                throw ex;
            } 
                
        }        

    }
}
