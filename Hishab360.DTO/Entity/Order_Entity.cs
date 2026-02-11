/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    //public class Order_Entity
    //{
    //    [Key]
    //    public int id { get; set; }
    //    public string order_no { get; set; }
    //    public DateTime? order_date { get; set; }
    //    public int customer_id { get; set; }
    //    [ForeignKey("customer_id")]
    //    public Customer_Entity Customer { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal? delivery_amount { get; set; }

    //    [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
    //    public decimal? paid_amount { get; set; }
    //    public string remarks { get; set; }
    //    public int season_id { get; set; }
    //    [ForeignKey("season_id")]
    //    public Season_Entity Season { get; set; }
    //}
    public class Order_Entity
    {
        [Key]
        public int id { get; set; }
        public string order_no { get; set; }
        public DateTime? order_date { get; set; }

        public int customer_id { get; set; }
        [ForeignKey("customer_id")]
        public Customer_Entity Customer { get; set; }

        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }

        // Reverse Navigation
        public ICollection<Delivery_Entity> Deliveries { get; set; } = new List<Delivery_Entity>();
        public ICollection<SalesPayments_Entity> SalesPayments { get; set; } = new List<SalesPayments_Entity>();
    }
}
