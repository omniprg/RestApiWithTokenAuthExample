using System.ComponentModel.DataAnnotations;

namespace RestApplication1.EFModel
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string UniqueCode { get; set; } // code for "RememberMe"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
