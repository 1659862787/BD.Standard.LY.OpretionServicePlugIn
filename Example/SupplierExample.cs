using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BD.Standard.SC.ListServicePlugIns1.Example
{
    public class SupplierExample
    {
        /// <summary>
        /// 库存组织
        /// </summary>
        public string inv_org { get; set; }
        /// <summary>
        /// 供应商编码
        /// </summary>
        public string supply_code { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public string supply_name { get; set; }
        /// <summary>
        /// 营业地址
        /// </summary>
        public string business_address { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        public string telephone { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string clerk { get; set; }

        /// <summary>
        /// MD5签名
        /// </summary>
        public string sign { get; set; }
        /// <summary>
        /// 供应商简称
        /// </summary>
        public string supply_simply_name { get; set; }
        /// <summary>
        /// 英文名称
        /// </summary>
        public string english_name { get; set; }
        /// <summary>
        /// 邮政编码
        /// </summary>
        public string postalcode { get; set; }
        /// <summary>
        /// 注册地址
        /// </summary>
        public string register_address { get; set; }
        /// <summary>
        /// 手机
        /// </summary>
        public string mobile_phone { get; set; }
        /// <summary>
        /// 传真
        /// </summary>
        public string fax { get; set; }
        /// <summary>
        /// 法人
        /// </summary>
        public string incorporation { get; set; }
    }
}
