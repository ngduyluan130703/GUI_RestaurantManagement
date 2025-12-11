using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_RestaurantManagement;

namespace DAL_RestaurantManagement
{
    public class ThongKe_MonAn_DAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        public DataTable GetThongKe_MonAn_DTOs(DateTime start, DateTime end)
        {
            var dishes = (from row in db.Dishes select row).ToList();
            List<ThongKe_MonAn_DTO> result = new List<ThongKe_MonAn_DTO>();
            foreach(Dish dish in dishes)
            {
                string id = dish.id_dish;
                string name = dish._name;
                float price = (float)dish.price;
                int timesSold = 0;
                var list_receipts = (from row in db.Receipts where row._datetime.Date >= start.Date && row._datetime.Date <= end.Date select row.id_receipt).ToList();
                List<Side_dishes> sideDishes = new List<Side_dishes>();
                foreach(string item in list_receipts)
                {
                    var list_sideDish = (from row in db.Side_dishes where row.id_dish == id && row.id_receipt == item select row).ToList();
                    foreach (Side_dishes sideDish in list_sideDish)
                    {
                        timesSold += (int)sideDish.number;
                    }
                }

                
                ThongKe_MonAn_DTO thongKe_MonAn_DTO = new ThongKe_MonAn_DTO(id, name, price, timesSold);
                result.Add(thongKe_MonAn_DTO);
            }
            DataTable data = new DataTable();
            data.Columns.Add("Id", typeof(string));
            data.Columns.Add("Tên món", typeof(string));
            data.Columns.Add("Giá", typeof(int));
            data.Columns.Add("Số lượng đã bán", typeof(int));
            data.Columns.Add("Tổng doanh thu", typeof(int));
            foreach (ThongKe_MonAn_DTO item in result)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Id"] = item._id;
                dataRow["Tên món"] = item._name;
                dataRow["Giá"] = item._price;
                dataRow["Số lượng đã bán"] = item._soLuongDaBan;
                dataRow["Tổng doanh thu"] = item._total;
                data.Rows.Add(dataRow);
            }
            return data;
        }

        public DataTable GetThongKe_MonAn_DTOs()
        {
            var dishes = (from row in db.Dishes select row).ToList();
            List<ThongKe_MonAn_DTO> result = new List<ThongKe_MonAn_DTO>();
            foreach (Dish dish in dishes)
            {
                string id = dish.id_dish;
                string name = dish._name;
                float price = (float)dish.price;
                int timesSold = 0;
                var list_sideDish = (from row in db.Side_dishes where row.id_dish == id select row).ToList();
                foreach (Side_dishes sideDish in list_sideDish)
                {
                    timesSold += (int)sideDish.number;
                }
                ThongKe_MonAn_DTO thongKe_MonAn_DTO = new ThongKe_MonAn_DTO(id, name, price, timesSold);
                result.Add(thongKe_MonAn_DTO);
            }
            DataTable data = new DataTable();
            data.Columns.Add("Id", typeof(string));
            data.Columns.Add("Tên món", typeof(string));
            data.Columns.Add("Giá",typeof(int));
            data.Columns.Add("Số lượng đã bán", typeof(int));
            data.Columns.Add("Tổng doanh thu",typeof(int));
            foreach (ThongKe_MonAn_DTO item in result)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Id"] = item._id;
                dataRow["Tên món"] = item._name;
                dataRow["Giá"] = item._price;
                dataRow["Số lượng đã bán"] = item._soLuongDaBan;
                dataRow["Tổng doanh thu"] = item._total;
                data.Rows.Add(dataRow);
            }
            return data;
        }
    }
}
