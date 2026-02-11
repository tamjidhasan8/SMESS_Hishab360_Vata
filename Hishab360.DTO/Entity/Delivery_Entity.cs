/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    //public class Delivery_Entity
    //{
    //    [Key]
    //    public int id { get; set; }
    //    public string delivery_no { get; set; }
    //    public DateTime? delivery_date { get; set; }
    //    public int order_id { get; set; }
    //    [ForeignKey("order_id")]
    //    public Order_Entity Order { get; set; }
    //    public int item_id { get; set; }
    //    [ForeignKey("item_id")]
    //    public ProductionItem_Entity ProductionItem { get; set; }
    //    public string uom { get; set; }
    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal unit_price { get; set; }
    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal quantity { get; set; }
    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal amount { get; set; }
    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal gari_vara { get; set; }
    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal gari_khoroch { get; set; }
    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal gari_income { get; set; }
    //    public decimal net_amount { get; set; }
    //    public string remarks { get; set; }
    //    public int season_id { get; set; }
    //    [ForeignKey("season_id")]
    //    public Season_Entity Season { get; set; }
    //}
    public class Delivery_Entity
    {
        [Key]
        public int id { get; set; }
        public DateTime delivery_date { get; set; }
        public decimal qty { get; set; }

        public int order_id { get; set; }
        [ForeignKey("order_id")]
        public Order_Entity Order { get; set; }

        public int production_item_id { get; set; }
        [ForeignKey("production_item_id")]
        public ProductionItem_Entity ProductionItem { get; set; }

        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }
    }
}
