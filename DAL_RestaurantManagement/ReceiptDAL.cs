using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL_RestaurantManagement
{
    public class ReceiptDAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        DataUtil util = new DataUtil();

        public bool addReceipt(string pnumber, string idEmployee, string idMenu, DateTime dateTime, int nOfPeople, List<_Table> Tables, float menuTotal)
        {
            try
            {
                //Tạo hóa đơn
                Receipt receipt = new Receipt
                {
                    id_receipt = util.generateID("REC", getNumberToGenerateID()),
                    phone_number = pnumber,
                    id_employee = idEmployee,
                    id_menu = idMenu,
                    _datetime = dateTime,
                    nopeople = nOfPeople,
                    total = menuTotal
                };

                db.Receipts.InsertOnSubmit(receipt);
                db.SubmitChanges();

                //Thêm các bàn đã chọn vào danh sách bàn của hóa đơn
                foreach(_Table item in Tables)
                {
                    Receipt_detail receipt_Detail = new Receipt_detail
                    {
                        id_receipt = receipt.id_receipt,
                        id_table = item.id_table
                    };
                    db.Receipt_details.InsertOnSubmit(receipt_Detail);
                    db.SubmitChanges();
                }

                //Chuyển trạng thái các bàn thành đang bận
                foreach (_Table item in Tables)
                {
                    var table = (from rows in db._Tables
                                 where rows.id_table == item.id_table
                                 select rows).FirstOrDefault();
                    table._status = false;
                    db.SubmitChanges();
                }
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

        public bool updateReceipt(string pnumber, float sideDishesTotal, string payment, string idReceipt, List<_Table> Tables)
        {
            try
            {
                var receipt = (from rows in db.Receipts
                               where rows.id_receipt == idReceipt
                               select rows).FirstOrDefault();
                receipt.phone_number = pnumber;
                receipt.total = receipt.total + sideDishesTotal;
                receipt.payment = payment;
                db.SubmitChanges();

                //Chuyển trạng thái các bàn thành còn trống
                foreach (_Table item in Tables)
                {
                    var table = (from rows in db._Tables
                                 where rows.id_table == item.id_table
                                 select rows).FirstOrDefault();
                    table._status = true;
                    db.SubmitChanges();
                }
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

        public int getNumberToGenerateID()
        {
            var list = (from rows in db.Receipts select rows);
            int number = 1;
            foreach (Receipt rec in list)
            {
                string last8Chars = rec.id_receipt.Substring(rec.id_receipt.Length - 8);
                number = int.Parse(last8Chars);
            }
            return ++number;
        }

        public Receipt getReceipt(string id)
        {
            return (from rows in db.Receipts
                    where rows.id_receipt == id
                    select rows).FirstOrDefault();
        }
    }
}
