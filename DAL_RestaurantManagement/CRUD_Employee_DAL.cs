using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class CRUD_Employee_DAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();

        public IQueryable<Employee> getAllEmployee()
        {
            return from rows in db.Employees select rows;
        }
    }
}
