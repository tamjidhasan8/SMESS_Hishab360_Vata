/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class Company_Entity
    {
		public int id { get; set; }
		public string name { get; set; }
        public string bangla_name { get; set; }
        public string proprietor { get; set; }
        public string address_one { get; set; }
        public string address_two { get; set; }
        public string phone { get; set; }
        public string status { get; set; }
    }
}
