using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_RestaurantManagement
{
    public class ThongKeDoanhThu_DTO
    {

        public string _id;
        public string _phoneNumber;
        public string _employee;
        public string _menu;
        public DateTime _dateTime;
        public double _total;
        public string _payment;
        public int _noPeople;

        public ThongKeDoanhThu_DTO(string id, string phoneNumber, string employee, string menu, DateTime dateTime, double total, string payment, int noPeople)
        {
            _id = id;
            _phoneNumber = phoneNumber;
            _employee = employee;
            _menu = menu;
            _dateTime = dateTime;
            _total = total;
            _payment = payment;
            _noPeople = noPeople;
        }
    }
}
