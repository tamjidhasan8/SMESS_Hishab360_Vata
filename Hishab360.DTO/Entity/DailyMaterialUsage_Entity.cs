/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    //public class DailyMaterialUsage_Entity
    //{
    //    [Key]
    //    public int id { get; set; }

    //    // Foreign Keys
    //    public int? purchase_item_id { get; set; }
    //    [ForeignKey("purchase_item_id")]
    //    public PurchaseItem_Entity PurchaseItem { get; set; }

    //    public int? store_id { get; set; }
    //    [ForeignKey("store_id")]
    //    public Store_Entity Store { get; set; }

    //    public int? season_id { get; set; }
    //    [ForeignKey("season_id")]
    //    public Season_Entity Season { get; set; }

    //    // Usage Information
    //    [DataType(DataType.Date)]
    //    public DateTime? use_date { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
    //    public decimal use_quantity { get; set; }
    //}
    public class DailyMaterialUsage_Entity
    {
        [Key]
        public int id { get; set; }
        public DateTime use_date { get; set; }
        public decimal used_qty { get; set; }

        public int store_id { get; set; }
        [ForeignKey("store_id")]
        public Store_Entity Store { get; set; }

        public int purchase_item_id { get; set; }
        [ForeignKey("purchase_item_id")]
        public PurchaseItem_Entity PurchaseItem { get; set; }

        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }
    }

}
