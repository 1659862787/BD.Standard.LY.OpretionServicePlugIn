using BD.Standard.SC.ListServicePlugIns1.Example;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.List.PlugIn;
using Kingdee.BOS.Core.Permission;
using Kingdee.BOS.Orm.DataEntity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace BD.Standard.SC.ListServicePlugIns1
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("供应商操作服务插件")]
    public class Supplier : AbstractOperationServicePlugIn
    {
        /// <summary>
        /// 菜单按钮集合方法
        /// </summary>
        /// <param name="e"></param>
        /// //
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            string exjson = string.Empty;
            try
            {
                IOperationResult operationResult = new OperationResult();
                foreach (DynamicObject entity in e.DataEntitys)
                {

                    //获取当前表单fid
                    string fid = entity[0].ToString();
                    //sql语句调用存储过程，参数：fid
                    string sql = "exec supplier_LY '" + fid + "'";

                    //插件获取数据库数据内容
                    DataSet dy = DBUtils.ExecuteDataSet(this.Context, sql);

                    //配置查询
                    DataSet config = DBUtils.ExecuteDataSet(this.Context, string.Format("exec config_LY"));
                    string inv_org = config.Tables[0].Rows[0].ItemArray[0].ToString();
                    string consignor = config.Tables[0].Rows[0].ItemArray[1].ToString();
                    string appid = config.Tables[0].Rows[0].ItemArray[2].ToString();
                    string url = config.Tables[0].Rows[0].ItemArray[3].ToString();
                    string appKey = config.Tables[0].Rows[0].ItemArray[4].ToString();
                    string sign = Post.GetMD5_32(appid + url + appKey);

                    List<SupplierExample> objlist = new List<SupplierExample>();
                    SupplierExample obj = new SupplierExample();
                    if (dy.Tables[0].Rows.Count > 0)
                    {
                        //创建单据体集合对象
                        //表头数据只有一条，可不用循环
                        foreach (DataRow dr in dy.Tables[0].Rows)
                        {
                            obj.inv_org = inv_org;
                            obj.supply_code = dr["supply_code"].ToString();
                            obj.supply_name = dr["supply_name"].ToString();
                            obj.supply_simply_name = dr["supply_simply_name"].ToString();
                            obj.english_name = dr["english_name"].ToString();
                            obj.postalcode = dr["postalcode"].ToString();
                            obj.business_address = dr["business_address"].ToString();
                            obj.register_address = dr["register_address"].ToString();
                            obj.telephone = dr["telephone"].ToString();
                            obj.mobile_phone = dr["mobile_phone"].ToString();
                            obj.fax = dr["fax"].ToString();
                            obj.incorporation = dr["incorporation"].ToString();
                            obj.clerk = dr["clerk"].ToString();
                            obj.sign = sign;
                            objlist.Add(obj);

                            //封装json，
                            string json = JsonConvert.SerializeObject(objlist, Newtonsoft.Json.Formatting.Indented);
                            exjson = json.ToString();
                            string data = "strjsonsupply=" + json;
                            string posturl = url + "/Common/f_Get_Supplydetail";
                            string result = Post.PostAsXWWWFormUrlEncoded(data, posturl);
                            //string mes = JObject.Parse(result)["success"].ToString().ToLower().Equals("true") ? "同步成功" : "同步失败：" + JObject.Parse(result)["errmsg"].ToString();
                            //插件提示消息
                            if (JObject.Parse(result)["success"].ToString().ToLower().Equals("true"))
                            {
                                operationResult.OperateResult.Add(new OperateResult()
                                {
                                    SuccessStatus = true,
                                    Name = "插件提示消息",
                                    Message = string.Format("供应商编号：" + dr["supply_code"].ToString() + "同步WMS成功"),
                                    MessageType = MessageType.Normal,
                                    PKValue = 0,
                                });
                            }
                            else
                            {
                                throw new KDException("异常信息：", JObject.Parse(result)["errmsg"].ToString());
                            }
                        }
                    }
                }
                this.OperationResult.MergeResult(operationResult);
            }
            catch (Exception ex)
            {
                throw new KDException("异常信息：", ex.Message + "\r\n异常调用栈信息：" + ex.StackTrace + "\r\n封装json:" + exjson);
            }

        }
    }

}


