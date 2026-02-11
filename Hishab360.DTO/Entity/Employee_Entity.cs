/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class Employee_Entity
    {
		public int id { get; set; }
        public string employee_no { get; set; }
        public string name { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string father { get; set; }
        public string nid { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public decimal? salary { get; set; }
        public int? attend { get; set; }
        public decimal? payable { get; set; }
        public decimal? paid { get; set; }
        public int? total_paid_no_month { get; set; }
        public decimal? total_salary_paid { get; set; }
        public DateTime? last_salary_date { get; set; } 
        public string status { get; set; }
        public string notes { get; set; }
    }
}
