/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class ProductionExpense_Entity
    {
        [Key]
        public int production_expense_id { get; set; }

        public string expense_name { get; set; }
        public string expense_category { get; set; }
        public string uom { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal unit_price { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal quantity { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal amount { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal paid { get; set; }

        public string remarks { get; set; }
    }
}
