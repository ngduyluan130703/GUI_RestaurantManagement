using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_RestaurantManagement
{
    public class ThongKe_MonAn_DTO
    {
        public string _id;
        public string _name;
        public float _price;
        public int _soLuongDaBan;
        public int _total;
        public ThongKe_MonAn_DTO(string id, string name, float price, int soLuongDaBan)
        {
            _id = id;
            _name = name;
            _price = price;
            _soLuongDaBan = soLuongDaBan;
            _total = (int)_price * _soLuongDaBan;
        }
    }
}
