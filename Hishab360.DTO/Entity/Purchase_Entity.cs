/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    //public class Purchase_Entity
    //{
    //    [Key]
    //    public int purchase_id { get; set; }

    //    public int supplier_id { get; set; }
    //    [ForeignKey("supplier_id")]
    //    public Supplier_Entity Supplier { get; set; }

    //    public int purchase_item_id { get; set; }
    //    [ForeignKey("purchase_item_id")]
    //    public PurchaseItem_Entity PurchaseItem { get; set; }

    //    public int store_id { get; set; }
    //    [ForeignKey("store_id")]
    //    public Store_Entity Store { get; set; }

    //    public int season_id { get; set; }
    //    [ForeignKey("season_id")]
    //    public Season_Entity Season { get; set; }

    //    public DateTime? purchase_date { get; set; } = DateTime.Now;
    //    public string uom { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal unit_price { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal quantity { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal purchase_amount { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal paid { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal due { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal gari_vara { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}")]
    //    public decimal others_khoroch { get; set; }

    //    public string remarks { get; set; }
    //}
    public class Purchase_Entity
    {
        [Key]
        public int id { get; set; }
        public DateTime purchase_date { get; set; }
        public decimal amount { get; set; }

        // FK
        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }

        public int supplier_id { get; set; }
        [ForeignKey("supplier_id")]
        public Supplier_Entity Supplier { get; set; }

        public int store_id { get; set; }
        [ForeignKey("store_id")]
        public Store_Entity Store { get; set; }

        public int purchase_item_id { get; set; }
        [ForeignKey("purchase_item_id")]
        public PurchaseItem_Entity PurchaseItem { get; set; }
    }
}
