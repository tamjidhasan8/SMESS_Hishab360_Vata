/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class ProductConvertHistory_Entity
    {
        [Key]
        public int id { get; set; }

        // Foreign Keys
        public int? from_item_id { get; set; }
        [ForeignKey("from_item_id")]
        public ProductionItem_Entity ProductionItem1 { get; set; }
        public decimal use_quantity { get; set; }
        public int? to_item_id { get; set; }
        [ForeignKey("to_item_id")]
        public ProductionItem_Entity ProductionItem2 { get; set; }
        public decimal convert_quantity  { get; set; }
        public int? season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }

        // Usage Information
        [DataType(DataType.Date)]
        public DateTime? convert_date { get; set; }
    }

}
