/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class Supplier_Entity
    {
        [Key]
        public int id { get; set; }
        public string supplier_name { get; set; }
        public string phone { get; set; }
        public string details { get; set; }

        // Reverse Navigation
        public ICollection<Purchase_Entity> Purchases { get; set; } = new List<Purchase_Entity>();
    }
}
