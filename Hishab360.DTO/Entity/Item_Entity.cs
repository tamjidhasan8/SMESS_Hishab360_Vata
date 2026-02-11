/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class Item_Entity
    {
        [Key]
         public int id { get; set; }
		 public string name { get; set; }
		 public string category { get; set; }
		 public string description { get; set; }

		 [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
		 public decimal purchase_price { get; set; }
         
		 [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
         public decimal sales_price { get; set; }
         public string unit_of_measure { get; set; }
		 public decimal stock_quantity { get; set; }
		 public decimal reorder_point { get; set; }
		 public string currency { get; set; }

         public int? store_id { get; set; }

         [ForeignKey("store_id")]
         public Store_Entity Store { get; set; }
         public string bin { get; set; }
         public int warranty_months { get; set; } = 0;

        public ICollection<StoreWiseItems_Entity> StoreWiseItems { get; set; } = new List<StoreWiseItems_Entity>();
    }
}
