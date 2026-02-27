using BD.Standard.SC.ListServicePlugIns1.Example;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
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
    [Description("物料操作服务插件")]
    /*
     * 
     * 更新时间：2023年7月25日13:45:39
     * 
     * **/
    public class Material : AbstractOperationServicePlugIn
    {

       
        /// <summary>
        /// 菜单按钮集合方法
        /// </summary>
        /// <param name="e"></param>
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
                    //插件获取数据库数据内容
                    DataSet dy = DBUtils.ExecuteDataSet(this.Context, "exec material_LY '" + fid + "'");

                    //配置查询
                    DataSet config = DBUtils.ExecuteDataSet(this.Context, string.Format("exec config_LY"));
                    string inv_org = config.Tables[0].Rows[0].ItemArray[0].ToString();//组织
                    string consignor = config.Tables[0].Rows[0].ItemArray[1].ToString();//货主
                    //MD5加密串
                    string appid = config.Tables[0].Rows[0].ItemArray[2].ToString();
                    string url = config.Tables[0].Rows[0].ItemArray[3].ToString();
                    string appKey = config.Tables[0].Rows[0].ItemArray[4].ToString();
                    string sign = Post.GetMD5_32(appid+url+appKey);

                    List<MaterialExample> objlist = new List<MaterialExample>();
                    MaterialExample obj = new MaterialExample();
                    if (dy.Tables[0].Rows.Count > 0)
                    {
                        //创建单据体集合对象
                        //表头数据只有一条，可不用循环
                        foreach (DataRow dr in dy.Tables[0].Rows)
                        {
                            obj.inv_org = inv_org;
                            obj.consignor = consignor;
                            obj.sku = dr["sku"].ToString();
                            obj.sku_name = dr["sku_name"].ToString();
                            obj.english_name = dr["english_name"].ToString();
                            obj.short_name = dr["short_name"].ToString();
                            obj.brand = dr["brand"].ToString();
                            obj.spec = dr["spec"].ToString();
                            obj.type = dr["spec"].ToString();
                            obj.net_weight = Convert.ToInt32(dr["net_weight"]);
                            obj.cubage = Convert.ToInt32(dr["cubage"]);
                            obj.sku_len = Convert.ToInt32(dr["sku_len"]);
                            obj.sku_width = Convert.ToInt32(dr["sku_width"]);
                            obj.sku_heigth = Convert.ToInt32(dr["sku_heigth"]);
                            obj.safe_storage = Convert.ToInt32(dr["safe_storage"]);
                            obj.max_storage = Convert.ToInt32(dr["max_storage"]);
                            obj.shelflife_flag = dr["shelflife_flag"].ToString();
                            obj.shelflife_day = Convert.ToInt32(dr["shelflife_day"]);
                            obj.main_unit = dr["main_unit"].ToString();
                            obj.price = Convert.ToInt32(dr["price"]);
                            obj.class_code4 = dr["class_code4"].ToString();
                            obj.barcode = dr["barcode"].ToString();
                            obj.lotno = dr["lotno"].ToString();
                            obj.sign = sign;
                            objlist.Add(obj);
                            //第一种：封装json，对象属性为空时。属性返回空值
                            string json = JsonConvert.SerializeObject(objlist, Newtonsoft.Json.Formatting.Indented);
                            exjson= json.ToString();
                            string data = "strjsonsku=" + json;
                            string posturl = url+"/Common/f_Get_Skudetail";
                            string result = Post.PostAsXWWWFormUrlEncoded(data, posturl);
                            //string mes = JObject.Parse(result)["success"].ToString().ToLower().Equals("true") ? "同步成功" : "同步失败：" + JObject.Parse(result)["errmsg"].ToString();
                            //插件提示消息
                            if (JObject.Parse(result)["success"].ToString().ToLower().Equals("true"))
                            {
                                operationResult.OperateResult.Add(new OperateResult()
                                {
                                    SuccessStatus = true,
                                    Name = "插件提示消息",
                                    Message = string.Format("物料编号：" + dr["sku"].ToString() + "同步WMS成功"),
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
                throw new KDException("异常信息：", ex.Message + "\r\n异常调用栈信息：" + ex.StackTrace+"\r\n封装json:"+ exjson);
            }

        }
    }


  

}

