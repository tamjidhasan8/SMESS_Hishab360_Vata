/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    //public class StoreWiseItems_Entity
    //{
    //    [Key]
    //    public int store_wise_item_id { get; set; }

    //    public int store_id { get; set; }
    //    [ForeignKey("store_id")]
    //    public Store_Entity Store { get; set; }

    //    public int production_item_id { get; set; }
    //    [ForeignKey("production_item_id")]
    //    public Item_Entity Item { get; set; }

    //    public int purchase_item_id { get; set; }
    //    [ForeignKey("purchase_item_id")]
    //    public PurchaseItem_Entity PurchaseItem { get; set; }

    //    public string uom { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal stock_quantity { get; set; }

    //    public int season_id { get; set; }
    //    [ForeignKey("season_id")]
    //    public Season_Entity Season { get; set; }
    //}
    public class StoreWiseItems_Entity
    {
        [Key]
        public int id { get; set; }
        public decimal stock_qty { get; set; }

        public int store_id { get; set; }
        [ForeignKey("store_id")]
        public Store_Entity Store { get; set; }

        public int item_id { get; set; }
        [ForeignKey("item_id")]
        public Item_Entity Item { get; set; }

        public int purchase_item_id { get; set; }
        [ForeignKey("purchase_item_id")]
        public PurchaseItem_Entity PurchaseItem { get; set; }

        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }
    }
}
