using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(10)]
        public string MobileNo { get; set; }

        public int ItemCount { get; set; }

        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}