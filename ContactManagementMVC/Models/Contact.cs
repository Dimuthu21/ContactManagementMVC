using System;
using System.ComponentModel.DataAnnotations;

namespace ContactManagementMVC.Models
{
    public class Contact
    {
        public int ContactID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name must be less than 100 characters")]
        public string Name { get; set; }

        public string Address { get; set; }

        public string Tel { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [StringLength(20)]
        public string Mobile { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please select a country")]
        public int CountryID { get; set; }

        public string Status { get; set; }

        public DateTime LastUpdated { get; set; }

        public string CountryName { get; set; }  
    }
}
