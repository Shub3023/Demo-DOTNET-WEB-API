
using DemoApp.Validators;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DemoApp.Models
{
    public class StudentDTO
    {
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage = "student name is required")]
        [StringLength(50)]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage = "Please enter valid email address")]
        public string Email { get; set; }
        public string Address { get; set; }
        //[Range(10, 20)]
        //public int Age { get; set; }
        //public string password { get; set; }
        //[Compare(nameof(password))]
        //public string confpassword { get; set; }
        [DateCheck]
        public DateTime DOB { get; set; }

    }
}
