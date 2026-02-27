using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace BD.Standard.SC.ListServicePlugIns1
{
    [Description("反审核插件")]
    public class UnAudit : AbstractOperationServicePlugIn
    {
        public override void OnPreparePropertys(Kingdee.BOS.Core.DynamicForm.PlugIn.Args.PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            e.FieldKeys.Add("F_ABCK_COMBO");
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            string exjson = string.Empty;
            try
            {
                foreach (DynamicObject entity in e.DataEntitys)
                {
                    //是否同步，0同步；1不同步
                    string billno=entity["billno"].ToString();
                    if (entity["F_ABCK_COMBO"].ToString().Equals("0")) throw new KDException("单据编号："+ billno, " 已同步到WMS，不能反审核");

                }
            }catch (Exception ex) { }
        }
    }
}
