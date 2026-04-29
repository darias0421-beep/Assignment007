namespace Assignment007.Models
{
    using System.ComponentModel.DataAnnotations;

    public class UserModel
    {
        [Required(ErrorMessage = "User must have an ID between 1-10.")]
        [Range(1, 10, ErrorMessage = "ID must be between 1 and 10.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "User must have a First Name.")]
        [RegularExpression(@"^[a-zA-Z]{3,10}$", ErrorMessage = "Length must be 3 to 10 letters.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "User must have a Last Name.")]
        [RegularExpression(@"^[a-zA-Z]{3,10}$", ErrorMessage = "Length must be 3 to 10 letters.")]
        public string LastName { get; set; }
        [Required]
        public string Department { get; set; }
        [Required]
        public string Position { get; set; }
        [Required(ErrorMessage = "User must have 1-30 years of experinece.")]
        [Range(1, 30, ErrorMessage = "Years must be 1-30.")]
        public int YearsOfExperience { get; set; }
        [Required(ErrorMessage = "User must have a salary.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Salary must be a number.")]
        [Range(1, 100000, ErrorMessage = "Salary must be from 1-100,000.")]
        public double Salary { get; set; }

    }
}
