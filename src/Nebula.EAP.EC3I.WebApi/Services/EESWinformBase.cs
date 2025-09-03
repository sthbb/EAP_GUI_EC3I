using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models.EESEntities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// EESWinform基类
    /// </summary>
    public class EesWinformBase
    {
        /// <summary>
        /// 日志类
        /// </summary>
        protected readonly Log _log;

        /// <summary>
        /// 连接key
        /// </summary>
        protected string _connKey;

        /// <summary>
        /// 查询中心
        /// </summary>
        protected WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        /// <param name="log"></param>
        public EesWinformBase(IOptions<AppSettings> settings,
              WebQueryCenter dataCenter, Log log)
        {
            _connKey = settings.Value.ConnStr.DataBase.Key;
            _dataCenter = dataCenter;
            _log = log;
        }

        /// <summary>
        /// 批量插入para_spec数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        public void BatchInsertRecipeParaSpec(RequestMessage request, out string result, out string resultDetail)
        {
            try
            {
                result = "";
                resultDetail = "";
                string IsSupplement = request.Para["IsSupplement"].ToString();
                string param = request.Para["param1"].ToString();
                // Newtonsoft.JSON 12.0.0.0新的解析方式
                List<RecipeParaSpec> spec = JsonConvert.DeserializeObject<List<RecipeParaSpec>>(param);
                StringBuilder sql = new StringBuilder();
                List<string> list = new List<string>();
                sql.Append(" select * from RECIPE_PARA WHERE 1 = 1");
                if (spec.Count > 0)
                {
                    sql.Append(" and(");
                }
                for (int i = 0; i < spec.Count; i++)
                {
                    if (!list.Contains((spec[i].MODEL_ID + " " + spec[i].PARA_ID)))
                    {
                        list.Add(spec[i].MODEL_ID + " " + spec[i].PARA_ID);
                        sql.Append(" (PARA_ID ='" + spec[i].PARA_ID + "' and MODEL_ID = '" + spec[i].MODEL_ID + "') or");
                    }
                }
                if (spec.Count > 0)
                {
                    sql = sql.Remove(sql.Length - 2, 2);
                    sql.Append(')');
                }

                List<RecipePara> recipeParas = tnt.GetDataTable(_connKey, sql.ToString()).ToList<RecipePara>();
                
                int pcount = recipeParas.Count;
                if (pcount != list.Count)
                {
                    var outParaSb=new StringBuilder();
                    List<string> l = new List<string>();
                    foreach (RecipePara p in recipeParas)
                    {
                        l.Add(p.MODEL_ID + " " + p.PARA_ID);
                    }
                    for (int i = 0; i < list.Count; i++)
                    {
                        List<string> ll = l.AsParallel().Where(p => p == list[i]).ToList();
                        if (ll.Count == 0)
                        {
                            outParaSb.Append(list[i]);
                            outParaSb.Append(',');
                        }
                    }
                    result = CommonConst.ReplyMSG.Result_N;
                    resultDetail = "This Query : " + request.Name + ", 存在模板外的数据" + outParaSb.ToString();
                }
                else
                {
                    TransactionBatchHelper helper = new TransactionBatchHelper();
                    try
                    {
                        if (IsSupplement == false.ToString())
                        {
                            List<string> ps = new List<string>();
                            for (int i = 0; i < spec.Count; i++)
                            {
                                if (!ps.Contains(spec[i].RECIPE_ID + "-" + spec[i].MODEL_ID + "-" + spec[i].EQP_ID + "-" + spec[i].PROD_TYPE))
                                {
                                    ps.Add(spec[i].RECIPE_ID + "-" + spec[i].MODEL_ID + "-" + spec[i].EQP_ID + "-" + spec[i].PROD_TYPE);
                                    List<ValueTuple<string, object>> paraList = new List<ValueTuple<string, object>>();
                                    paraList.Add(("RECIPE_ID", spec[i].RECIPE_ID));
                                    paraList.Add(("MODEL_ID", spec[i].MODEL_ID));
                                    paraList.Add(("EQP_ID", spec[i].EQP_ID));
                                    paraList.Add(("PROD_TYPE", spec[i].PROD_TYPE));
                                    string sqlCmd = tnt.GetBean(_connKey).GetSpliceDeleteSql("RECIPE_PARA_SPEC", TntUtility.getEqualPar(paraList.ToArray()));
                                    helper.RunSqlTrans(_connKey, sqlCmd, paraList.ToArray());
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < spec.Count; i++)
                            {
                                List<ValueTuple<string, object>> paraList = new List<ValueTuple<string, object>>();
                                paraList.Add(("RECIPE_ID", spec[i].RECIPE_ID));
                                paraList.Add(("MODEL_ID", spec[i].MODEL_ID));
                                paraList.Add(("EQP_ID", spec[i].EQP_ID));
                                paraList.Add(("PROD_TYPE", spec[i].PROD_TYPE));
                                paraList.Add(("PARA_ID", spec[i].PARA_ID));
                                string sqlCmd = tnt.GetBean(_connKey).GetSpliceDeleteSql("RECIPE_PARA_SPEC", TntUtility.getEqualPar(paraList.ToArray()));
                                helper.RunSqlTrans(_connKey, sqlCmd, paraList.ToArray());
                            }
                        }

                        for (int i = 0; i < spec.Count; i++)
                        {

                            RecipePara rECIPE_PARA = recipeParas.First(p => (p.MODEL_ID == spec[i].MODEL_ID && p.PARA_ID == spec[i].PARA_ID));

                            List<ValueTuple<string, object>> paraList = new List<ValueTuple<string, object>>();
                            paraList.Add(("RECIPE_ID", spec[i].RECIPE_ID));
                            paraList.Add(("MODEL_ID", spec[i].MODEL_ID));
                            paraList.Add(("PROD_TYPE", spec[i].PROD_TYPE));
                            paraList.Add(("PARA_GROUP", rECIPE_PARA.PARA_GROUP));
                            paraList.Add(("PARA_TYPE", rECIPE_PARA.PARA_TYPE));
                            paraList.Add(("PARA_ID", spec[i].PARA_ID));
                            paraList.Add(("PARA_ATTR", rECIPE_PARA.PARA_ATTR));
                            paraList.Add(("PARA_MODE", spec[i].PARA_MODE));
                            paraList.Add(("PARA_UNITS", rECIPE_PARA.PARA_UNITS));
                            paraList.Add(("TARGET", spec[i].TARGET));
                            paraList.Add(("LOWER_LIMIT", spec[i].LOWER_LIMIT));
                            paraList.Add(("UPPER_LIMIT", spec[i].UPPER_LIMIT));
                            paraList.Add(("RECIPE_VER", spec[i].RECIPE_VER));
                            paraList.Add(("UPDATE_USER", spec[i].UPDATE_USER));
                            paraList.Add(("UPDATE_TIME", DateTime.Now)); //string date = TimeUtil.GetDateTimeNow();  TO_DATE('" + date + "','yyyy-MM-dd hh24:mi:ss'),'','','','')
                            paraList.Add(("EQP_ID", spec[i].EQP_ID));

                            string sqlCmd = tnt.GetBean(_connKey).GetSpliceInsertSql("RECIPE_PARA_SPEC", paraList.ToArray());
                            helper.RunSqlTrans(_connKey, sqlCmd, paraList.ToArray());
                        }

                        int e_res = helper.CommitTransaction();
                        if (e_res > 0)
                        {
                            result = CommonConst.ReplyMSG.Result_Y;
                            resultDetail = string.Empty;
                        }
                        else
                        {
                            helper.RollBackTransaction();
                            result = CommonConst.ReplyMSG.Result_N;
                            resultDetail = "This Query : " + request.Name + ", fail";
                        }
                    }
                    catch
                    {
                        helper.RollBackTransaction();
                        throw;
                    }
                    
                }
            }
            catch (Exception e)
            {
                result = CommonConst.ReplyMSG.Result_N;
                resultDetail = "This Query : " + request.Name + ", " + e.Message.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="result"></param>
        /// <param name="resultDetail"></param>
        public void PPBodyRebuild(RequestMessage request, out string result, out string resultDetail)
        {
            string recipeId = request.Para["RECIPE_ID"].ToString();
            string recipeVer = request.Para["RECIPE_VER"].ToString();
            string prodType = request.Para["PROD_TYPE"].ToString();
            string modelId = request.Para["MODEL_ID"].ToString();
            string eqpId = request.Para["EQP_ID"].ToString();

            var res = RebuildPPBody(eqpId, modelId, prodType, recipeId, recipeVer).Result;

            if (res)
            {
                result = CommonConst.ReplyMSG.Result_Y;
                resultDetail = string.Empty;
            }
            else
            {
                result = CommonConst.ReplyMSG.Result_N;
                resultDetail = "This NonQuery : " + request.Name + ", fail";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="modelId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeId"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        public async Task<bool> RebuildPPBody(string eqpId, string modelId, string prodType, string recipeId, string recipeVer)
        {
            bool result = false;
            /***
            //try
            //{
            //    //Stopwatch stopwatch = new Stopwatch();
            //    //stopwatch.Start();
            //    // 执行Rebuild PPBody 操作
            //    //获取 RecipePara 表数据 并判断是否存在数据，如果不存在则返回false，反之继续
            //    List<RECIPE_PARA> paraList = Get_Recipe_ParaList_WB(CommonConst.Models.CONNXPLUS);
            //    List<RECIPE_DRAFT> draftList = Get_Recipe_Draft_ByVer(recipeId, modelId, eqpId, prodType, recipeVer);
            //    if (paraList == null || paraList.Count == 0)
            //        result = false;
            //    if (draftList == null || draftList.Count == 0)
            //        result = false;

            //    //获取PPBody 并解析
            //    string remoteCurrentRecipePath = GetRecipeFolderName(CommonConst.EQP_TYPE.WireBond, modelId, CommonConst.PPCPath.Current, eqpId, prodType, recipeId);
            //    string currentDecompressPath = string.Format(@"D:\Download{0}", remoteCurrentRecipePath);
            //    RECIPE_DRAFT recipeDraft = draftList.FirstOrDefault();
            //    DataSet dataSetRecipe_Current = new DataSet();
            //    DataSet dataSetRecipe_Golden = new DataSet();
            //    bool compareWire = true;
            //    bool comparePara = true;
            //    DataTable dt_Para_Result = new DataTable();
            //    DataTable dt_Wire_Result = new DataTable();
            //    DataTable dt_Plate_Result = null;

            //    FileUtil tarGz = new FileUtil();
            //    KNSPaser paser = new KNSPaser();
            //    // 1. Parsing Current Recipe
            //    tarGz.TarGz_Decompress(recipeDraft.RECIPE_DATA, System.Environment.CurrentDirectory, currentDecompressPath);
            //    dataSetRecipe_Current = paser.Parse(currentDecompressPath, false);
            //    DataRowCollection groupCol = dataSetRecipe_Current.Tables["PARAMETER_GROUP"].Rows;
            //    //装载参数组名和文件名(描述)(PARAMETER_GROUP_ID //PARAMETER_GROUP_NAME //DESCRIPTION)
            //    Dictionary<string, string> fileNames = new Dictionary<string, string>();
            //    foreach (DataRow dr in groupCol)
            //    {
            //        fileNames.Add(dr["PARAMETER_GROUP_ID"].ToString(), dr["DESCRIPTION"].ToString());
            //    }

            //    List<string[]> rowDatas = new List<string[]>();

            //    foreach (RECIPE_PARA para in paraList)
            //    {
            //        string paraNameTemp = para.PARA_ID;
            //        string paraTargetTemp = para.TARGET;
            //        string paraModeTemp = para.PARA_MODE;
            //        string paraUnits = para.PARA_UNITS;
            //        DataRowCollection drCol = dataSetRecipe_Current.Tables["PARAMETER"].Rows;
            //        Console.WriteLine("TEMP:  " + paraNameTemp + "-" + paraTargetTemp + "-" + paraModeTemp);
            //        //if (paraNameTemp == "C/V_1")
            //        //{
            //        //}
            //        foreach (DataRow dr in drCol)
            //        {
            //            string PARAMETER_ID = dr[0].ToString();
            //            string PARAMETER_GROUP_ID = dr[1].ToString();
            //            string PARAMETER_TYPE = dr[2].ToString();
            //            string PARAMETER_NAME = dr[3].ToString();
            //            string VALUE = dr[4].ToString();

            //            string UNITS = dr[5].ToString();
            //            //Console.WriteLine("Table:  " + dr[1].ToString() + "-" + dr[2].ToString() + "-" + dr[3].ToString());
            //            if (paraNameTemp.Equals(PARAMETER_NAME))
            //            {
            //                string FILE_NAME = fileNames[PARAMETER_GROUP_ID].ToString();
            //                string LOWER_LIMIT = string.Empty;
            //                string UPPER_LIMIT = string.Empty;

            //                #region -- 获取 upper lower
            //                decimal paraValue = Convert.ToDecimal(VALUE);
            //                decimal tempLower = 0;
            //                decimal tempUpper = 0;
            //                if (paraModeTemp == "Range")
            //                {
            //                    if (paraTargetTemp.Contains("%"))//当 Spec值为百分比的时候
            //                    {
            //                        if (paraValue.ToString().StartsWith("-"))//当 PPbody 的参数值为负数的时候
            //                        {
            //                            tempLower = (100 + Convert.ToDecimal(paraTargetTemp.Substring(0, paraTargetTemp.Length - 1))) * paraValue / 100;
            //                            tempUpper = (100 - Convert.ToDecimal(paraTargetTemp.Substring(0, paraTargetTemp.Length - 1))) * paraValue / 100;
            //                        }
            //                        else
            //                        {
            //                            tempLower = (100 - Convert.ToDecimal(paraTargetTemp.Substring(0, paraTargetTemp.Length - 1))) * paraValue / 100;
            //                            tempUpper = (100 + Convert.ToDecimal(paraTargetTemp.Substring(0, paraTargetTemp.Length - 1))) * paraValue / 100;
            //                        }
            //                    }
            //                    else//当Spec值为数值的时候
            //                    {
            //                        tempLower = paraValue - Convert.ToDecimal(paraTargetTemp);
            //                        tempUpper = paraValue + Convert.ToDecimal(paraTargetTemp);
            //                    }
            //                }
            //                else//需要确认在 Exact Mode下，当 Spec 值 与 ppbody值不同的时候，最终以PPBody值来赋值（感觉没有意义）
            //                {
            //                    tempLower = paraValue;
            //                    tempUpper = paraValue;
            //                }
            //                #endregion
            //                LOWER_LIMIT = tempLower.ToString();
            //                UPPER_LIMIT = tempUpper.ToString();
            //                VALUE = paraValue.ToString();
            //                string[] row = new string[] {
            //                    PARAMETER_GROUP_ID,
            //                    FILE_NAME,
            //                    PARAMETER_NAME,
            //                    VALUE,
            //                    LOWER_LIMIT,
            //                    UPPER_LIMIT
            //                };
            //                rowDatas.Add(row);
            //            }
            //        }
            //    }

            //    #region -- 按照文件名重新遍历
            //    Dictionary<string, List<string[]>> targetRows = new Dictionary<string, List<string[]>>();
            //    for (int fInd = 0; fInd < rowDatas.Count; fInd++)
            //    {
            //        if (targetRows.ContainsKey(rowDatas[fInd][0]))
            //        {
            //            targetRows[rowDatas[fInd][0]].Add(rowDatas[fInd]);
            //        }
            //        else
            //        {
            //            List<string[]> temp = new List<string[]>();
            //            temp.Add(rowDatas[fInd]);
            //            targetRows.Add(rowDatas[fInd][0], temp);
            //        }
            //    }
            //    #endregion
            //    //stopwatch.Stop();
            //    //Console.WriteLine("第一段使用毫秒为单位输出:{0}", stopwatch.ElapsedMilliseconds);
            //    //Console.WriteLine("第一段结束时间节点：{0}", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:ffff dddd"));

            //    //stopwatch.Restart();
            //    #region -- 重新创建 PPBody
            //    var task = Task.Factory.StartNew(() => reCreatePPBodyAsync(targetRows, remoteCurrentRecipePath),
            //                               CancellationToken.None,
            //                               TaskCreationOptions.None,
            //                               TaskScheduler.Default);
            //    task.Wait(); //任务处理完成后执行的操作
            //    #endregion
            //    //stopwatch.Stop();
            //    //Console.WriteLine("第二段使用毫秒为单位输出:{0}", stopwatch.ElapsedMilliseconds);
            //    //Console.WriteLine("第二段结束时间节点：{0}", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:ffff dddd"));

            //    //获取压缩文件名
            //    string tgzName = FileUtilPartial.GetCompressFileName(currentDecompressPath);
            //    string compressFile = string.Format(@"{0}\Tar\{1}.tar", StartupPath, tgzName);
            //    string compressFilez = string.Format(@"{0}\Tar\{1}.tgz", StartupPath, tgzName);
            //    //压缩 tar
            //    FileUtilPartial.CompressTar(StartupPath, currentDecompressPath, compressFile, false);
            //    FileUtilPartial.CompressGZip(compressFilez, compressFile, false);

            //    string comparaStr = "";

            //    byte[] ppbody = FileUtilPartial.readTGZ_File(compressFilez, ref comparaStr);
            //    //测试输出
            //    bool isWrite = FileUtilPartial.CreateRecipePPbody(StartupPath + @"\tempRecipe.txt", comparaStr);
            //    FileUtilPartial.DeleteRecipeFileByFolder(currentDecompressPath);
            //    FileUtilPartial.DeleteRecipeFileByFolder(string.Format(@"{0}\Tar", StartupPath));
            //    if (isWrite)
            //    {
            //        recipeDraft.RECIPE_DATA = ppbody;
            //        //保存 GoldenRecipe
            //        Save_Recipe_WB(recipeDraft, CommonConst.EVENT_NAME.ApproveRecipe);
            //        result = true;
            //    }
            //    else
            //    {
            //        //MessageBox.Show("Create PPBody Fail!");
            //        result = false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _log.AddError(ex.ToString());
            //    result = false;
            //}
            */
            return await Task.Run(() => {
                return result;
            }) ;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public List<RecipePara> Get_Recipe_ParaList_WB(string modelId)
        {
            List<RecipePara> listRecipe = new List<RecipePara>();
            try
            {
                listRecipe = _dataCenter.QueryDataTable("Get_Recipe_ParaList_WB",_dataCenter.GetDefaultVer(),("MODEL_ID", modelId)).ToList<RecipePara>();
            }
            catch
            {
               return listRecipe;
            }
            return listRecipe;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        public  List<RecipeDraft> Get_Recipe_Draft_ByVer(string recipeId, string modelId, string eqpId, string prodType, string recipeVer)
        {
            List<RecipeDraft> listRecipe = new List<RecipeDraft>();
            try
            {
                listRecipe = _dataCenter.QueryDataTable("Get_Recipe_Draft_ByVer",_dataCenter.GetDefaultVer(),("RECIPE_ID", recipeId), ("EQP_ID", eqpId), ("MODEL_ID", modelId), ("PROD_TYPE", prodType), ("RECIPE_VER", recipeVer)).ToList<RecipeDraft>();

            }
            catch
            {
                return listRecipe;
            }
            return listRecipe;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="draft"></param>
        /// <param name="eventName"></param>
        /// <returns></returns>
        public int Save_Recipe_WB(RecipeDraft draft, string eventName)
        {
            int result = -1;
            try
            {
                TransactionHelper helper = new TransactionHelper();

                List<ValueTuple<string, object>> paraList = new List<ValueTuple<string, object>>();
                paraList.Add(("RECIPE_ID", draft.RECIPE_ID));
                paraList.Add(("MODEL_ID", draft.MODEL_ID));
                paraList.Add(("EQP_ID", draft.EQP_ID));
                paraList.Add(("PROD_TYPE", draft.PROD_TYPE));
                string sqlCmd = tnt.GetBean(_connKey).GetSpliceDeleteSql("RECIPE", TntUtility.getEqualPar(paraList.ToArray()));
                helper.AddSqlTrans(_connKey, sqlCmd, paraList.ToArray());

                
                DateTime dateNow = DateTime.Now;

                #region -- hist
                RecipeHist hist = new RecipeHist();
                hist.RECIPE_ID = draft.RECIPE_ID;
                hist.EQP_ID = draft.EQP_ID;
                hist.MODEL_ID = draft.MODEL_ID;
                hist.PROD_TYPE = draft.PROD_TYPE;
                hist.RECIPE_VER = draft.RECIPE_VER;
                hist.PROD_ID = (string.IsNullOrEmpty(draft.PROD_ID)) ? "" : draft.PROD_ID;
                hist.PROC_PKG_ID = (string.IsNullOrEmpty(draft.PROC_PKG_ID)) ? "" : draft.PROC_PKG_ID;
                hist.UPLOAD_EQP_ID = draft.UPLOAD_EQP_ID;
                hist.RECIPE_STATE = "A";
                hist.UPDATE_USER = draft.UPLOAD_EQP_ID;
                hist.EVENT_NAME = eventName;
                hist.EVENT_TIME = dateNow;

                helper.AddInsertTrans<RecipeHist>(hist);
                #endregion -- hist

                #region -- mainDraftRecipe
                Recipe recipe = new Recipe();
                recipe.EQP_ID = draft.EQP_ID;
                recipe.RECIPE_ID = draft.RECIPE_ID;
                recipe.MODEL_ID = draft.MODEL_ID;
                recipe.UPLOAD_EQP_ID = draft.UPLOAD_EQP_ID;
                recipe.RECIPE_DATA = draft.RECIPE_DATA;
                recipe.PROD_ID = draft.PROD_ID;
                recipe.PROC_PKG_ID = draft.PROC_PKG_ID;
                recipe.PROD_TYPE = draft.PROD_TYPE;
                recipe.RECIPE_VER = draft.RECIPE_VER;
                recipe.RECIPE_STATE = "Y";
                recipe.UPDATE_USER = draft.UPDATE_USER;
                recipe.UPDATE_TIME = dateNow;

                helper.AddInsertTrans<Recipe>(recipe);
                #endregion -- mainDraftRecipe

                helper.RunTransaction();
                result = 1;
            }
            catch
            {
                return result;
            }
            return result;
        }


        /// <summary>
        /// EQP_TYPE ->        MODEL_ID        -> RECIPE_TYPE  -> EQP_ID -> PROD_TYPE -> RECIPE_ID -> Version
        /// WireBond -> ICONNPLUS/RAPID/ASM    -> GOLDEN/LOCAL -> D1500* -> P/E       -> R001      -> R001_v010.xml
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="recipeType"></param>
        /// <param name="eqpId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeId"></param>
        /// <returns></returns>
        public static string GetRecipeFolderName(string eqpType, string modelId, string recipeType, string eqpId, string prodType, string recipeId)
        {
            string recipeFolder = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(eqpType))
                    recipeFolder += string.Format(@"\{0}", eqpType);
                else
                    return recipeFolder;

                if (!string.IsNullOrEmpty(modelId))
                    recipeFolder += string.Format(@"\{0}", modelId);
                else
                    return recipeFolder;

                if (!string.IsNullOrEmpty(recipeType))
                    recipeFolder += string.Format(@"\{0}", recipeType);
                else
                    return recipeFolder;

                if (!string.IsNullOrEmpty(eqpId))
                    recipeFolder += string.Format(@"\{0}", eqpId);
                else
                    return recipeFolder;

                if (!string.IsNullOrEmpty(prodType))
                    recipeFolder += string.Format(@"\{0}", prodType);
                else
                    return recipeFolder;

                if (!string.IsNullOrEmpty(recipeId))
                    recipeFolder += string.Format(@"\{0}", recipeId);
                else
                    return recipeFolder;

                return recipeFolder;
            }
            catch
            {
                return recipeFolder;
            }
        }
    }
}
