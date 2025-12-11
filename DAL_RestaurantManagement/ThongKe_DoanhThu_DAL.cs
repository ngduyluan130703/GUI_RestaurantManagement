using DTO_RestaurantManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class ThongKe_DoanhThu_DAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        public DataTable GetThongKe_Receipts()
        {
            var receipts = (from row in db.Receipts select row).ToList();
            List<ThongKeDoanhThu_DTO> result = new List<ThongKeDoanhThu_DTO>();

            foreach (Receipt receipt in receipts)
            {
                ThongKeDoanhThu_DTO dto = new ThongKeDoanhThu_DTO(
                    receipt.id_receipt,
                    receipt.phone_number,
                    receipt.id_employee,
                    receipt.id_menu,
                    receipt._datetime,
                    receipt.total ?? 0,
                    receipt.payment,
                    receipt.nopeople ?? 0
                );
                result.Add(dto);
            }

            DataTable data = new DataTable();
            data.Columns.Add("Mã hóa đơn", typeof(string));
            data.Columns.Add("Số điện thoại", typeof(string));
            data.Columns.Add("Nhân viên", typeof(string));
            data.Columns.Add("Menu", typeof(string));
            data.Columns.Add("Ngày", typeof(DateTime));
            data.Columns.Add("Phương thức thanh toán", typeof(string));
            data.Columns.Add("Số người", typeof(int));
            data.Columns.Add("Tổng tiền", typeof(double));

            foreach (ThongKeDoanhThu_DTO item in result)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Mã hóa đơn"] = item._id;
                dataRow["Số điện thoại"] = item._phoneNumber;
                dataRow["Nhân viên"] = item._employee;
                dataRow["Menu"] = item._menu;
                dataRow["Ngày"] = item._dateTime;
                dataRow["Phương thức thanh toán"] = item._payment;
                dataRow["Số người"] = item._noPeople;
                dataRow["Tổng tiền"] = item._total;

                data.Rows.Add(dataRow);
            }

            return data;
        }
        public DataTable GetThongKe_ReceiptsByDate(DateTime start, DateTime end)
        {
            System.Diagnostics.Debug.WriteLine("Start time: " + start + ", EndTime: " + end);
            var receipts = (from row in db.Receipts where row._datetime.Date >= start.Date && row._datetime.Date <= end.Date select row).ToList();
            List<ThongKeDoanhThu_DTO> result = new List<ThongKeDoanhThu_DTO>();

            foreach (Receipt receipt in receipts)
            {
                ThongKeDoanhThu_DTO dto = new ThongKeDoanhThu_DTO(
                    receipt.id_receipt,
                    receipt.phone_number,
                    receipt.id_employee,
                    receipt.id_menu,
                    receipt._datetime,
                    receipt.total ?? 0,
                    receipt.payment,
                    receipt.nopeople ?? 0
                );
                result.Add(dto);
            }

            DataTable data = new DataTable();
            data.Columns.Add("Mã hóa đơn", typeof(string));
            data.Columns.Add("Số điện thoại", typeof(string));
            data.Columns.Add("Nhân viên", typeof(string));
            data.Columns.Add("Menu", typeof(string));
            data.Columns.Add("Ngày", typeof(DateTime));
            data.Columns.Add("Phương thức thanh toán", typeof(string));
            data.Columns.Add("Số người", typeof(int));
            data.Columns.Add("Tổng tiền", typeof(double));


            foreach (ThongKeDoanhThu_DTO item in result)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Mã hóa đơn"] = item._id;
                dataRow["Số điện thoại"] = item._phoneNumber;
                dataRow["Nhân viên"] = item._employee;
                dataRow["Menu"] = item._menu;
                dataRow["Ngày"] = item._dateTime;
                dataRow["Phương thức thanh toán"] = item._payment;
                dataRow["Số người"] = item._noPeople;
                dataRow["Tổng tiền"] = item._total;

                data.Rows.Add(dataRow);
            }

            return data;
        }
    }
}
