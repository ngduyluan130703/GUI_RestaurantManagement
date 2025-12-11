using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class ThongKe_Reservation_DAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        public DataTable getThongKeReservation(DateTime start, DateTime end)
        {
            var group = from row in db.Reservations.Where(t => t.checkIn_datetime.Date >= start.Date && t.checkIn_datetime.Date <= end.Date)
                        group row by row._status into grouped
                        select new
                        {
                            status = grouped.Key,
                            numberOfTimes = grouped.Count()
                        };
            DataTable data = new DataTable();
            data.Columns.Add("Trạng thái lịch đặt", typeof(string));
            data.Columns.Add("Số lượng", typeof(int));
            foreach (var item in group)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Trạng thái lịch đặt"] = item.status;
                dataRow["Số lượng"] = item.numberOfTimes;
                data.Rows.Add(dataRow);
            }
            return data;
        }

        public DataTable getThongKeReservation()
        {
            var group = from row in db.Reservations
                        group row by row._status into grouped
                        select new
                        {
                            status = grouped.Key,
                            numberOfTimes = grouped.Count()
                        };
            DataTable data = new DataTable();
            data.Columns.Add("Trạng thái lịch đặt", typeof(string));
            data.Columns.Add("Số lượng", typeof(int));
            foreach (var item in group)
            {
                DataRow dataRow = data.NewRow();
                dataRow["Trạng thái lịch đặt"] = item.status;
                dataRow["Số lượng"] = item.numberOfTimes;
                data.Rows.Add(dataRow);
            }
            return data;
        }
    }
}
