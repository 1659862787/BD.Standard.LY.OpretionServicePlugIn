using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BD.Standard.SC.ListServicePlugIns1.Example
{

    public class OutStock
    {
        public List<OutStockEntry> orderdetail;

        /// <summary>
        /// 库存组织
        /// </summary>
        public string inv_org { get; set; }
        /// <summary>
        /// 货主
        /// </summary>
        public string consignor { get; set; }
        /// <summary>
        /// 出库单号
        /// </summary>
        public string eas_no { get; set; }
        /// <summary>
        /// 销售单号
        /// </summary>
        public string customer_sale_no { get; set; }
        /// <summary>
        /// 出库单日期
        /// </summary>
        public string so_day { get; set; }
        /// <summary>
        /// 客户编码
        /// </summary>
        public string customer_code { get; set; }
        /// <summary>
        /// 客户名称
        /// </summary>
        public string customer_name { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 收货人
        /// </summary>
        public string receiver { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        public string telephone { get; set; }
        /// <summary>
        /// 是否加急 0 否  1是
        /// </summary>
        public string rush_flag { get; set; }
        /// <summary>
        /// 出库单类型 0 正常 1 退货出库 3调拨出库单  5其它出库
        /// </summary>
        public string so_type { get; set; }
        /// <summary>
        /// 提货方式 0 配送  1 自提
        /// </summary>
        public string standby_13 { get; set; }
        /// <summary>
        /// 承运公司
        /// </summary>
        public string carrier_name { get; set; }
        /// <summary>
        /// 承运人
        /// </summary>
        public string carrier { get; set; }
        public string carrier_phone { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string vehicle_no { get; set; }
        /// <summary>
        /// 原入库单号
        /// </summary>
        public string original_order_no { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string memo { get; set; }
        public string sign { get; set; }
    }

    public class OutStockEntry
    {
        /// <summary>
        /// 是	出库单号
        /// </summary>
        public string eas_no { get; set; }
        /// <summary>
        /// 行号
        /// </summary>
        public int eas_line_no { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public string sku { get; set; }
        /// <summary>
        /// 计划数量
        /// </summary>
        public decimal plan_so_qty_m { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string order_unit { get; set; }
        /// <summary>
        /// 生产日期
        /// </summary>
        public string lot_attribute1 { get; set; }
        /// <summary>
        /// 生产批次
        /// </summary>
        public string lot_attribute5 { get; set; }
        /// <summary>
        /// 失效批次
        /// </summary>
        public string lot_attribute7 { get; set; }
        /// <summary>
        /// 仓库编码
        /// </summary>
        public string lot_attribute9 { get; set; }
        /// <summary>
        /// 是否贴标  0 否 1是
        /// </summary>
        public string lot_attribute15 { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        public decimal order_price { get; set; }
        public string memo { get; set; }


    }
}
