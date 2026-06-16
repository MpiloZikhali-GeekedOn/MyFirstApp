using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication13.Models
{
    public class Staff
    {
        [Key]
        public int Staff_ID { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string Staff_Name { get; set; }

        [Required]
        [Display(Name = "Surname")]
        public string Staff_Surname { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string Staff_Phone { get; set; }

        [Required]
        [Range(1, 200)]
        [Display(Name = "Hours Worked")]
        public int Staff_HoursWorked { get; set; }

        [Display(Name = "Staff Wage")]
        public decimal Staff_Wage { get; set; }

        // Foreign Key
        public int Depart_ID { get; set; }

        // Navigation Property
        public virtual Department Department { get; set; }

        // Method to calculate wages
        public void CalWages()
        {
            if (Department != null)
            {
                if (Department.Depart_Name == "IT")
                {
                    Staff_Wage = Staff_HoursWorked * 30;
                }
                else if (Department.Depart_Name == "IS")
                {
                    Staff_Wage = Staff_HoursWorked * 50;
                }
            }
        }
    }
}