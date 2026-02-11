/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    // public class SalesPayments_Entity
    // {
    //public int id { get; set; }
    //      public string payment_no { get; set; }
    //      public int? sales_id { get; set; }

    //[ForeignKey("sales_id")]
    //public Order_Entity Sales { get; set; }
    //public DateTime? payment_date { get; set; }
    //public decimal payment_amount { get; set; }
    //public string payment_method { get; set; }
    //public string payment_reference { get; set; }
    //public string notes { get; set; }
    // }
    public class SalesPayments_Entity
    {
        [Key]
        public int id { get; set; }
        public DateTime payment_date { get; set; }
        public decimal amount { get; set; }

        public int order_id { get; set; }
        [ForeignKey("order_id")]
        public Order_Entity Order { get; set; }
    }
}
