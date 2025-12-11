using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL_RestaurantManagement
{
    public class EmployeeDAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        DataUtil util = new DataUtil();
        public EmployeeDAL()
        {
        }

        public Employee get1Employee(string id)
        {

            return (from rows in db.Employees
                    where rows.id_employee == id
                    select rows).FirstOrDefault();
        }

        public bool addEmployee(string fname, string address, string phonenumber, DateTime dob, string role, string password)
        {
            try
            {
                Employee emp = new Employee
                {
                    id_employee = util.generateID("EMP", getNumberToGenerateID()),
                    fname = fname,
                    _address = address,
                    phone_number = phonenumber,
                    dob = dob,
                    _role = role,
                    _password = password
                };
                
                db.Employees.InsertOnSubmit(emp);
                db.SubmitChanges();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return true;
            }
            return false;
        }

        public bool updateEmployee(string id, string fname, string address, string phonenumber, DateTime dob, string role, string password)
        {
            bool result = false;
            try
            {
                var emp = db.GetTable<Employee>().FirstOrDefault(c => c.id_employee == id);
                emp.fname = fname;
                emp._address = address;
                emp.phone_number = phonenumber;
                emp.dob = dob;
                emp._role = role;
                emp._password = password;
                db.SubmitChanges();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return true;
            }
            return false;
        }

        public bool deleteEmployee(string id)
        {
            bool result = false;
            try
            {
                var emp = db.GetTable<Employee>().FirstOrDefault(c => c.id_employee == id);
                db.Employees.DeleteOnSubmit(emp);
                db.SubmitChanges();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return true;
            }
            return false;
        }

        public IQueryable<Employee> getAllEmployee()
        {
            return from rows in db.Employees select rows;
        }

        public Employee login(string phonenumber, string password)
        {
            Employee emp = null;
            try
            {
               emp = (from rows in db.Employees
                   where rows.phone_number == phonenumber && rows._password == password
                   select rows).FirstOrDefault();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return null;
            }
            
            return emp;
        }

        public int getNumberToGenerateID()
        {
            var list = (from rows in db.Employees select rows);
            int number = 1;
            foreach(Employee emp in list)
            {
                string last8Chars = emp.id_employee.Substring(emp.id_employee.Length - 8);
                number = int.Parse(last8Chars);
            }
            return ++number;
        }

    }
}
