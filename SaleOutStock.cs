
using BD.Standard.SC.ListServicePlugIns1.Example;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Metadata.FieldElement;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace BD.Standard.SC.ListServicePlugIns1
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("出库单操作服务插件")]
    public class SaleOutStock : AbstractOperationServicePlugIn
    {

        public override void OnPreparePropertys(Kingdee.BOS.Core.DynamicForm.PlugIn.Args.PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            /*List<Field> file=this.BusinessInfo.GetFieldList();
            foreach (Field item in file)
            {
                e.FieldKeys.Add(item.Key);
            }*/
            e.FieldKeys.Add("F_ABCK_COMBO");
        }
        /// <summary>
        /// 菜单按钮集合方法
        /// 销售出库，其他出库，销售退货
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
                    //是否同步，0同步；1不同步
                    if (entity["F_ABCK_COMBO"].ToString().IsNullOrEmptyOrWhiteSpace()||entity["F_ABCK_COMBO"].ToString().Equals("1")) return;
                    //获取当前表单fid，实体
                    string fid = entity[0].ToString();
                    string formid= entity["FFormId"].ToString();

                    //插件获取数据库数据内容
                    DataSet dy = DBUtils.ExecuteDataSet(this.Context, string.Format("exec {0} {1}",formid+"_LY", fid));

                    //获取配置存储数据
                    DataSet config = DBUtils.ExecuteDataSet(this.Context, string.Format("exec config_LY"));
                    string inv_org = config.Tables[0].Rows[0].ItemArray[0].ToString();
                    string consignor = config.Tables[0].Rows[0].ItemArray[1].ToString();
                    string appid = config.Tables[0].Rows[0].ItemArray[2].ToString();
                    string url = config.Tables[0].Rows[0].ItemArray[3].ToString();
                    string appKey = config.Tables[0].Rows[0].ItemArray[4].ToString();
                    string sign = Post.GetMD5_32(appid + url + appKey);

                    List<OutStock> order = new List<OutStock>();
                    OutStock obj = new OutStock();
                    List<OutStockEntry> orderEntrys = new List<OutStockEntry>();

                    if (dy.Tables[0].Rows.Count > 0)
                    {
                        //创建单据体集合对象
                        //表头数据只有一条，可不用循环
                        foreach (DataRow dr in dy.Tables[0].Rows)
                        {
                            obj.inv_org = inv_org;
                            obj.consignor = consignor;
                            obj.eas_no = dr["eas_no"].ToString();
                            obj.customer_sale_no = dr["customer_sale_no"].ToString();
                            obj.so_day = Convert.ToDateTime(dr["so_day"]).ToString("yyyy.MM.dd");
                            obj.customer_code = dr["customer_code"].ToString();
                            obj.customer_name = dr["customer_name"].ToString();
                            obj.address = dr["address"].ToString();
                            obj.receiver = dr["receiver"].ToString();
                            obj.telephone = dr["telephone"].ToString();
                            obj.rush_flag = dr["rush_flag"].ToString();
                            obj.so_type = dr["so_type"].ToString();
                            obj.standby_13 = dr["standby_13"].ToString();
                            obj.carrier_name = dr["carrier_name"].ToString();
                            obj.carrier = dr["carrier"].ToString();
                            obj.carrier_phone = dr["carrier_phone"].ToString();
                            obj.vehicle_no = dr["vehicle_no"].ToString();
                            obj.original_order_no = dr["original_order_no"].ToString();
                            obj.memo = dr["memo"].ToString();
                            obj.sign = sign;

                            if (dy.Tables[1].Rows.Count > 0)
                            {
                                //循环明细数据，添加到明细集合对象
                                foreach (DataRow dr1 in dy.Tables[1].Rows)
                                {
                                    OutStockEntry or = new OutStockEntry();
                                    or.eas_no = dr["eas_no"].ToString();
                                    or.eas_line_no = Convert.ToInt32(dr1["eas_line_no"]);
                                    or.sku = dr1["sku"].ToString();
                                    or.plan_so_qty_m = Convert.ToDecimal(dr1["plan_so_qty_m"]);
                                    or.order_unit = dr1["order_unit"].ToString();
                                    or.lot_attribute1 = dr1["lot_attribute1"].ToString().Equals("") ? dr1["lot_attribute1"].ToString() : Convert.ToDateTime(dr1["lot_attribute1"]).ToString("yyyy.MM.dd");//生产日期
                                    or.lot_attribute5 = dr1["lot_attribute5"].ToString();//生产批次
                                    or.lot_attribute7 = dr1["lot_attribute7"].ToString().Equals("") ? dr1["lot_attribute7"].ToString() : Convert.ToDateTime(dr1["lot_attribute7"]).ToString("yyyy.MM.dd"); ;//失效日期
                                    or.lot_attribute9 = dr1["lot_attribute9"].ToString();
                                    or.lot_attribute15 = dr1["lot_attribute15"].ToString();
                                    or.order_price = Convert.ToDecimal(dr1["order_price"]);
                                    or.memo = dr1["memo"].ToString();
                                    orderEntrys.Add(or);
                                }
                            }
                            //明细集合对象赋值到pl对象
                            obj.orderdetail = orderEntrys;
                            order.Add(obj);
                            string json = JsonConvert.SerializeObject(order, Formatting.Indented);
                            exjson = json.ToString();
                            string data = "strjsonso=" + json;
                            string posturl = url + "/Common/f_Get_So_Orderdetail";
                            string result = Post.PostAsXWWWFormUrlEncoded(data, posturl);
                            //string mes = JObject.Parse(result)["success"].ToString().ToLower().Equals("true") ? "同步成功" : "同步失败：" + JObject.Parse(result)["errmsg"].ToString();
                            //插件提示消息
                            if (JObject.Parse(result)["success"].ToString().ToLower().Equals("true"))
                            {
                                operationResult.OperateResult.Add(new OperateResult()
                                {
                                    SuccessStatus = true,
                                    Name = "插件提示消息",
                                    Message = string.Format("出库单编号：" + dr["eas_no"].ToString() + "同步WMS成功"),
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


