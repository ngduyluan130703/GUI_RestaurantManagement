using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class MenuDAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();

        public List<Menu> getMenus()
        {
            return (from rows in db.Menus select rows).ToList();
        }

        public string getMenuName(string id)
        {
            return (from rows in db.Menus where rows.id_menu == id select rows._name).FirstOrDefault();
        }
    }
}
