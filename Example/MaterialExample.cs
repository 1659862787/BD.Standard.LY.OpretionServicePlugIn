using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BD.Standard.SC.ListServicePlugIns1.Example
{
    public class MaterialExample
    {
        /// <summary>
        /// 库存组织
        /// </summary>
        public string inv_org { get; set; }
        /// <summary>
        /// 货主
        /// </summary>
        public string consignor { get; set; }
        /// <summary>
        /// 商品编码
        /// </summary>
        public string sku { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string sku_name { get; set; }
        /// <summary>
        /// 英文名称
        /// </summary>
        public string english_name { get; set; }
        /// <summary>
        /// 简称
        /// </summary>
        public string short_name { get; set; }
        /// <summary>
        /// 品牌
        /// </summary>
        public string brand { get; set; }
        /// <summary>
        /// 规格
        /// </summary>
        public string spec { get; set; }
        /// <summary>
        /// 型号
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 单位重量
        /// </summary>
        public int net_weight { get; set; }
        /// <summary>
        /// 单位体积
        /// </summary>
        public int cubage { get; set; }
        /// <summary>
        /// 长
        /// </summary>
        public int sku_len { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int sku_width { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int sku_heigth { get; set; }
        /// <summary>
        /// 安全库存
        /// </summary>
        public int safe_storage { get; set; }
        /// <summary>
        /// 最大库存
        /// </summary>
        public int max_storage { get; set; }
        /// <summary>
        /// 保质区分
        /// </summary>
        public string shelflife_flag { get; set; }
        /// <summary>
        /// 保质天数
        /// </summary>
        public int shelflife_day { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string main_unit { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        public int price { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string class_code4 { get; set; }
        public int main_unitlotno { get; set; }
        /// <summary>
        /// 是否批次管理
        /// </summary>
        public string lotno { get; set; }
        public string barcode { get; set; }
        /// <summary>
        /// MD5签名
        /// </summary>
        public string sign { get; set; }



    }
}
