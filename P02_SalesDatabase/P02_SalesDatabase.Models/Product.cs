using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    internal class Product
    {
        [Key]
        public int ProductId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }

        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public ICollection<Sale> Sales { get; set; }
        public string Description { get; set; }
    }
}
