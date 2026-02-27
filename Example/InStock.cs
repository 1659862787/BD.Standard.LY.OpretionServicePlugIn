using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BD.Standard.SC.ListServicePlugIns1.Example
{
    public class InStock
    {
        public List<Orderdetail> orderdetail;
        /// <summary>
        ///  库存组织
        /// </summary>
        public string inv_org { get; set; }
        /// <summary>
        /// 货主
        /// </summary>
        public string consignor { get; set; }
        /// <summary>
        /// 入库单号
        /// </summary>
        public string order_no { get; set; }
        /// <summary>
        /// 入库单日期  
        /// </summary>
        public string order_day { get; set; }
        /// <summary>
        /// 入库单类型6
        /// </summary>
        public string asn_type { get; set; }
        /// <summary>
        /// 客户订单号
        /// </summary>
        public string customer_order_no { get; set; }
        /// <summary>
        /// 合同号
        /// </summary>
        public string contract_no { get; set; }
        /// <summary>
        /// 退库类型
        /// </summary>
        public string standby_1 { get; set; }
        /// <summary>
        /// 供应商编码
        /// </summary>
        public string supply { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public string supply_name { get; set; }
        /// <summary>
        /// 计划到货日期
        /// </summary>
        public string arrive_plan_day { get; set; }
        /// <summary>
        /// 到货截至日期
        /// </summary>
        public string arrive_deadline { get; set; }
        /// <summary>
        /// 采购员
        /// </summary>
        public string buyer { get; set; }
        /// <summary>
        /// 原出库单号
        /// </summary>
        public string original_sale_no { get; set; }
        /// <summary>
        /// 集装箱号
        /// </summary>
        public string keeping_no { get; set; }
        /// <summary>
        /// 铅封号
        /// </summary>
        public string deliver_place { get; set; }
        /// <summary>
        /// 箱型
        /// </summary>
        public string import_list_no { get; set; }
        /// <summary>
        /// 提单号
        /// </summary>
        public string standby_3 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string memo { get; set; }
        public string sign { get; set; }
    }
    public class Orderdetail
    {
        /// <summary>
        /// 行号
        /// </summary>
        public int asn_line_no { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public string sku { get; set; }
        /// <summary>
        /// 订货数量
        /// </summary>
        public int order_qty_m { get; set; }
        /// <summary>
        /// 订货单位
        /// </summary>
        public string order_unit { get; set; }
        /// <summary>
        /// 入库单号
        /// </summary>
        public string order_no { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        public int order_price { get; set; }
        /// <summary>
        /// 生产日期
        /// </summary>
        public string lot_attribute1 { get; set; }
        /// <summary>
        /// 生产批次
        /// </summary>
        public string lot_attribute5 { get; set; }
        /// <summary>
        /// 失效日期
        /// </summary>
        public string lot_attribute7 { get; set; }
        /// <summary>
        /// 仓库编码
        /// </summary>
        public string lot_attribute9 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string memo { get; set; }
    }
}
