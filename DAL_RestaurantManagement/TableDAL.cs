using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL_RestaurantManagement
{
    public class TableDAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        
        public List<_Table> getAllTables()
        {
            return (from rows in db._Tables select rows).ToList();
        }

        public List<_Table> getAvailableTables(DateTime time)
        {
            var tables = (from rows in db._Tables where rows._status == true select rows).ToList();
            DateTime startRange = time.AddMinutes(-20);
            DateTime endRange = time.AddHours(2);
            var busy_Tables = (from rows1 in db.Reservations
                               join rows2 in db.Reservation_details
                               on rows1.id_reservation equals rows2.id_reservation
                               where rows1.checkIn_datetime >= startRange
                               && rows1.checkIn_datetime <= endRange
                               && rows1._status == "Confirmed"
                               select rows2).ToList();
            if (busy_Tables.Count == 0)
                return tables;
            List<_Table> result = new List<_Table>();
            foreach(_Table unsureTable in tables)
            {
                foreach(Reservation_detail busyTable in busy_Tables)
                {
                    if (unsureTable.id_table != busyTable.id_table)
                        result.Add(unsureTable);
                }
            }
            return result;
        }

        public List<_Table> getBusyTables()
        {
            return (from rows in db._Tables where rows._status == false select rows).ToList();
        }

        public Receipt getReceiptIdFromTable(string idTable)
        {
            var list = (from rows in db.Receipts
                        join rows1 in db.Receipt_details
                        on rows.id_receipt equals rows1.id_receipt
                        where rows1.id_table == idTable
                        && rows.payment == null
                        select rows).ToList();
            if(list.Count > 0)
            {
                Receipt receipt = new Receipt();
                foreach (Receipt item in list)
                {
                    receipt = item;
                }
                return receipt;
            }
            return null;
        }

        public bool updateTableStatus(bool status, string idTable)
        {
            try
            {
                var table = (from rows in db._Tables
                             where rows.id_table == idTable
                             select rows).FirstOrDefault();
                table._status = status;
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

        public List<_Table> getTablesBelongToReceipt(string idReceipt)
        {
            return (from rows in db.Receipt_details
                    join rows1 in db._Tables
                    on rows.id_table equals rows1.id_table
                    where rows.id_receipt == idReceipt
                    && rows1._status == false
                    select rows1).ToList();
        }
    }
}
