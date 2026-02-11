/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class Store_Entity
    {
        [Key]
        public int id { get; set; }
        public string store_name { get; set; }
        public string location { get; set; }

        // Reverse Navigation
        public ICollection<Purchase_Entity> Purchases { get; set; } = new List<Purchase_Entity>();
        public ICollection<StoreWiseItems_Entity> StoreWiseItems { get; set; } = new List<StoreWiseItems_Entity>();
    }
}
