
using BD.Standard.SC.ListServicePlugIns1.Example;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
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
    [Description("测试出库单操作服务插件")]
    public class ceshi : AbstractOperationServicePlugIn
    {

        public override void OnPreparePropertys(Kingdee.BOS.Core.DynamicForm.PlugIn.Args.PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("Billno");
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
                
                foreach (DynamicObject entity in e.DataEntitys)
                {
                    entity["Billno"] = "ceshi001";
                }
                
            }
            catch (Exception ex)
            {
                throw new KDException("异常信息：", ex.Message + "\r\n异常调用栈信息：" + ex.StackTrace + "\r\n封装json:" + exjson);
            }

        }
    }
}


