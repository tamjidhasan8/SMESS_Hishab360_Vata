/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class Season_Entity
    {
        [Key]
        public int id { get; set; }
        public string season_name { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        // Reverse Navigation
        public ICollection<Purchase_Entity> Purchases { get; set; } = new List<Purchase_Entity>();
        public ICollection<Order_Entity> Orders { get; set; } = new List<Order_Entity>();
        public ICollection<Delivery_Entity> Deliveries { get; set; } = new List<Delivery_Entity>();
    }
}
