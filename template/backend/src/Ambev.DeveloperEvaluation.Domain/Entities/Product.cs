using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ambev.DeveloperEvaluation.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public ICollection<SaleProduct> SaleProducts { get; set; } = new List<SaleProduct>();
        public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    }
}
