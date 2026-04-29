namespace Assignment007.Models
{
    using System.ComponentModel.DataAnnotations;
    public class DeletedUser
    {
        [Key]
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Required]
        public string ReasonInput { get; set; }

    }
}
