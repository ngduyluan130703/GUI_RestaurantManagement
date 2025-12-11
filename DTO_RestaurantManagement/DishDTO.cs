using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_RestaurantManagement
{
    public class DishDTO
    {

        public string IdDish { get; set; }
        public string NameDish { get; set; }
        public double? Price { get; set; }
        public string Menu { get; set; }
    }
}
