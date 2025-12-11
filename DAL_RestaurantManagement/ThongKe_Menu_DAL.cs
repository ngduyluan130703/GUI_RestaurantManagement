using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class ThongKe_Menu_DAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        public DataTable getThongKeMenu(DateTime start, DateTime end)
        {
            var groupedReceipts = from receipt in db.Receipts.Where(t => t._datetime.Date >= start.Date && t._datetime.Date <= end.Date)
                                  group receipt by receipt.id_menu into receiptGroup
                                  select new
                                  {
                                      IdMenu = receiptGroup.Key,
                                      TotalSum = receiptGroup.Sum(r => r.total),
                                      PeopleSum = receiptGroup.Sum(r => r.nopeople)
                                  };

            var thongKeMenu = from row in groupedReceipts
                              join row2 in db.Menus
                              on row.IdMenu equals row2.id_menu
                              select new
                              {
                                  row.IdMenu,
                                  row2._name,
                                  row2.price,
                                  row.TotalSum,
                                  row.PeopleSum
                              };

            DataTable data = new DataTable();
            data.Columns.Add("Id", typeof(string));
            data.Columns.Add("Tên menu", typeof(string));
            data.Columns.Add("Giá", typeof(int));
            data.Columns.Add("Số lượng đã bán", typeof(int));
            data.Columns.Add("Tổng doanh thu", typeof(int));
            foreach (var item in thongKeMenu)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Id"] = item.IdMenu;
                dataRow["Tên menu"] = item._name;
                dataRow["Giá"] = item.price;
                dataRow["Số lượng đã bán"] = item.PeopleSum;
                dataRow["Tổng doanh thu"] = item.TotalSum;
                data.Rows.Add(dataRow);
            }
            return data;
        }

        public DataTable getThongKeMenu()
        {
            var groupedReceipts = from receipt in db.Receipts
                              group receipt by receipt.id_menu into receiptGroup
                              select new
                              {
                                  IdMenu = receiptGroup.Key,
                                  TotalSum = receiptGroup.Sum(r => r.total),
                                  PeopleSum = receiptGroup.Sum(r => r.nopeople)
                              };

            var thongKeMenu = from row in groupedReceipts
                              join row2 in db.Menus
                              on row.IdMenu equals row2.id_menu
                              select new
                              {
                                  row.IdMenu,
                                  row2._name,
                                  row2.price,
                                  row.TotalSum,
                                  row.PeopleSum
                              };

            DataTable data = new DataTable();
            data.Columns.Add("Id", typeof(string));
            data.Columns.Add("Tên menu", typeof(string));
            data.Columns.Add("Giá", typeof(int));
            data.Columns.Add("Số lượng đã bán", typeof(int));
            data.Columns.Add("Tổng doanh thu", typeof(int));
            foreach (var item in thongKeMenu)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Id"] = item.IdMenu;
                dataRow["Tên menu"] = item._name;
                dataRow["Giá"] = item.price;
                dataRow["Số lượng đã bán"] = item.PeopleSum;
                dataRow["Tổng doanh thu"] = item.TotalSum;
                data.Rows.Add(dataRow);
            }
            return data;
        }
    }
}
