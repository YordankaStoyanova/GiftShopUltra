using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class OrderedProduct
    {
        public OrderedProduct()
        {
        }

        public OrderedProduct(int quantity, Product product)
        {
            Quantity = quantity;
            Product = product;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int Quantity { get; set; }
        public Product Product { get; set; }
    }
}
