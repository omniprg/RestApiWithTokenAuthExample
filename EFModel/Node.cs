using System.ComponentModel.DataAnnotations;

namespace RestApplication1.EFModel
{
    public class Node
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(100)] // Example constraint
        public string Name { get; set; }

        public long? ParentId { get; set; }

        [Required]
        public string TreeName { get; set; }
        
        public virtual Node Parent { get; set; }
        public ICollection<Node> Children { get; set; } = new List<Node>();

    }
}
