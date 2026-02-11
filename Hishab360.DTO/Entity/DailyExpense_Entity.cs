/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class DailyExpense_Entity
    {
		 public int id { get; set; }
		 public string expense_no { get; set; }
		 public string expense_details { get; set; }
		 public DateTime? expense_date { get; set; }

		 [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
		 public decimal? total_amount { get; set; }
		 public string notes { get; set; }
    }
}
