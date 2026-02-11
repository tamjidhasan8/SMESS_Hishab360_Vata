/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class ProductionExpensePayment_Entity
    {
        [Key]
        public int payment_id { get; set; }

        public int production_expense_id { get; set; }
        [ForeignKey("production_expense_id")]
        public ProductionExpense_Entity ProductionExpense { get; set; }

        public DateTime? payment_date { get; set; }

        [DisplayFormat(DataFormatString = "{0:F3}")]
        public decimal amount { get; set; }
        public int season_id { get; set; }
        [ForeignKey("season_id")]
        public Season_Entity Season { get; set; }
    }

}
