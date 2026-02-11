/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class ProductionCollection_Entity
    {
        [Key]
        public int production_collection_id { get; set; }

        public int production_expense_id { get; set; }
        [ForeignKey("production_expense_id")]
        public ProductionExpense_Entity ProductionExpense { get; set; }

        public string uom { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal unit_price { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal quantity { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal total_price { get; set; }
        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }
        public DateTime? collection_date { get; set; }
    }

}
