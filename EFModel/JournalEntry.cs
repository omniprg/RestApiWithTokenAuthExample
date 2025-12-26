using System.ComponentModel.DataAnnotations;

namespace RestApplication1.EFModel
{
    public class JournalEntry
    {
        [Key]
        public long Id { get; set; }
        [Required]
        public long EventId { get; set; }
        public string Text { get; set; } // StackTrace + параметры
        public DateTime CreatedAt { get; set; }
    }

}
