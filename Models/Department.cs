using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Department
    {
        [Key]
        public int Depart_ID { get; set; }

        [Required]
        [Display(Name = "Department Name")]
        public string Depart_Name { get; set; }
        public virtual ICollection<Staff> Staffs { get; set; }
    }
}