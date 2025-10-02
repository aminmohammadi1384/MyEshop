using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyEshop.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public DateTime CreatedDate { get; set; }
        public bool IsFinally { get; set; }
        [ForeignKey(name: "UserId")]
        public Users User { get; set; }
        public List<OrderDetails> OrderDetails { get; set; }
    }
}
