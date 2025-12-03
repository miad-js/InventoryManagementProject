using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Models
{
    public class Info
    {
        public required string Brand { get; set; }
        public required string ProductName { get; set; }
        public required string Quality { get; set; }

        public int Id { get; set; }
        public int WeightValue { get; set; }
        public required string WeightUnit { get; set; }
        public int Quantity { get; set; }
        public int RetailPrice { get; set; }
        public int ProductionPrice { get; set; }


    }
}
