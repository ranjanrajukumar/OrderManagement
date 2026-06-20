using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagement.Models
{
    public class OrderItem
    {
        [Key]
        public int ItemId { get; set; }

        public int OrderId { get; set; }

        [ValidateNever]
        [ForeignKey("OrderId")]
        public OrderHeader? OrderHeader { get; set; }

        [Required(ErrorMessage = "Enter Item Name")]
        [StringLength(100)]
        public string ItemName { get; set; }

        [Required(ErrorMessage = "Enter Quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Enter Rate")]
        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}