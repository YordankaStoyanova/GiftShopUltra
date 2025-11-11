using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class Discount
    {
        public Discount()
        {
        }

        public Discount( decimal percentage,string promocode,int hours )
        {
            Percentage = percentage;
            Promocode = promocode;
            Created = DateTime.UtcNow;
            Expiration = Created.AddHours(hours);
        }

        

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public List<Order> Orders { get; set; }
       
        [Required]
        [Range(0.1, 100, ErrorMessage = "Percantage must be in (0;100]")]
        public decimal Percentage { get; set; }

        [Required]
        public string Promocode { get; set; }
        [Required]
        public DateTime Created { get; set; }
        [Required]
        public DateTime Expiration { get; set; }
    }
}
