/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    //public class ProductionItem_Entity
    //{
    //    [Key]
    //    public int item_id { get; set; }
    //    public string item_name { get; set; }
    //    public string type { get; set; }
    //    public string uom { get; set; }   // Unit of Measure (kg, ton, bag etc.)
    //    public decimal stock { get; set; }
    //}
    public class ProductionItem_Entity
    {
        [Key]
        public int id { get; set; }
        public string product_name { get; set; }
        public string unit { get; set; }

        // Reverse Navigation
        public ICollection<Delivery_Entity> Deliveries { get; set; } = new List<Delivery_Entity>();
    }
}
