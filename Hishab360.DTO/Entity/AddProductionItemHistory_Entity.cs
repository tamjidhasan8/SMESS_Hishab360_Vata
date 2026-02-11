/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class AddProductionItemHistory_Entity
    {
        [Key]
        public int id { get; set; }

        // Foreign Keys
        public int? item_id { get; set; }
        [ForeignKey("item_id")]
        public ProductionItem_Entity ProductionItem { get; set; }

        public int? season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }

        // Usage Information
        [DataType(DataType.Date)]
        public DateTime? add_date { get; set; }

        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal add_quantity { get; set; }
    }

}
