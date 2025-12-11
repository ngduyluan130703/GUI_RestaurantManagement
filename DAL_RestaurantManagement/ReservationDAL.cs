using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL_RestaurantManagement
{
    public class ReservationDAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();

        public bool checkReservation(string pnumber)
        {
            DateTime now = DateTime.Now;
            DateTime startRange = now.AddMinutes(-20);
            DateTime endRange = now;
            var res = (from rows in db.Reservations
                       where rows.phone_number == pnumber
                       && rows.checkIn_datetime >= startRange
                       && rows.checkIn_datetime <= endRange
                       && rows._status == "Confirmed"
                       select rows).FirstOrDefault();
            if (res != null)
                return true;
            return false;
        }

        public string getReservationId(string pnumber)
        {
            DateTime now = DateTime.Now;
            DateTime startRange = now.AddMinutes(-20);
            DateTime endRange = now;
            var res = (from rows in db.Reservations
                       where rows.phone_number == pnumber
                       && rows.checkIn_datetime >= startRange
                       && rows.checkIn_datetime <= endRange
                       select rows).FirstOrDefault();
            if (res == null)
                return null;
            return res.id_reservation;
        }

        public List<_Table> getReservationsTableList(string pnumber)
        {
            DateTime now = DateTime.Now;
            DateTime startRange = now.AddMinutes(-20);
            DateTime endRange = now;
            var res = (from rows in db.Reservations
                       where rows.phone_number == pnumber
                       && rows.checkIn_datetime >= startRange
                       && rows.checkIn_datetime <= endRange
                       && rows._status == "Confirmed"
                       select rows).FirstOrDefault();
            if(res == null)
            {
                MessageBox.Show("Quá giờ đặt bàn");
                return null;
            }
            return (from rows1 in db.Reservation_details.Where(rows1 => rows1.id_reservation == res.id_reservation)
                    join rows2 in db._Tables
                    on rows1.id_table equals rows2.id_table into joined
                    from rows2 in joined
                    select rows2).ToList();
        }

        public IQueryable<Reservation> getAllReservations()
        {
            return (from rows in db.Reservations select rows);
        }
        public IQueryable<Reservation> getWaitingReservations()
        {
            return (from rows in db.Reservations where rows._status == "Waiting" select rows);
        }
        public IQueryable<Reservation> getConfirmedReservations()
        {
            return (from rows in db.Reservations where rows._status == "Confirmed"select rows);
        }
        public IQueryable<Reservation> getCanceledReservations()
        {
            return (from rows in db.Reservations where rows._status == "Canceled" select rows);
        }
        public IQueryable<Reservation> getNoShowReservations()
        {
            return (from rows in db.Reservations where rows._status == "NoShow" select rows);
        }
        public IQueryable<Reservation> getShowedUpReservations()
        {
            return (from rows in db.Reservations where rows._status == "ShowedUp" select rows);
        }
        public IQueryable<Reservation> GetReservationsWithPhoneNumberAndDate(DateTime date, string pnumber)
        {
            return (from rows in db.Reservations 
                    where rows.checkIn_datetime.Date == date.Date 
                    && rows.phone_number == pnumber
                    select rows);
        }
        public bool updateReservation(string status, string idReservation)
        {
            if(status == "Confirmed" || status == "Canceled" || status == "Waiting" || status == "NoShow" || status == "ShowedUp")
            {
                try
                {
                    var reservation = (from rows in db.Reservations
                                       where rows.id_reservation == idReservation
                                       select rows).FirstOrDefault();
                    if(reservation._status == status)
                    {
                        MessageBox.Show("Không thể thực hiện thủ tục trùng lặp");
                        return false;
                    }
                    if(status == "NoShow" && reservation._status != "Confirmed")
                    {
                        MessageBox.Show("Không thể đánh dấu no show cho lịch chưa được confirm");
                        return false;
                    }
                    if (status == "NoShow" && reservation.checkIn_datetime <= DateTime.Now.AddMinutes(15))
                    {
                        MessageBox.Show("Không thể đánh dấu no show cho lịch chưa quá giờ");
                        return false;
                    }
                    if (reservation._status == "Canceled" && status == "Confirmed")
                    {
                        MessageBox.Show("Không thể xác nhận lịch đã hủy");
                        return false;
                    }
                    if (reservation.checkIn_datetime < DateTime.Now && status == "Confirmed")
                    {
                        MessageBox.Show("Đã quá giờ khách đặt, không thể xác nhận");
                        return false;
                    }
                    reservation._status = status;
                    db.SubmitChanges();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("SQL Error: " + ex.Message);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SQL Error: " + ex.Message);
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}
