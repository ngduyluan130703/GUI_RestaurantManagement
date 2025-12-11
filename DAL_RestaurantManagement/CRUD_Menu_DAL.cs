using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class CRUD_Menu_DAL
    {
        public CRUD_Menu_DAL() { }

        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        DataUtil util = new DataUtil();

        public IEnumerable<Menu> GetMenus()
        {
            var result = db.Menus.ToList();
            return result;
        }

        public Menu GetMenuWithId(string id)
        {
            Menu menu = new Menu();
            menu = db.Menus.Where(t => t.id_menu == id).FirstOrDefault();
            return menu;
        }


        public void InsertMenu(string pName, string pDes, float pPrice)
        {
            try
            {
                Menu menu = new Menu
                {
                    id_menu = util.generateID("MNU", getNumberToGenerateID()),
                    _name = pName,
                    _description = pDes,
                    price = pPrice
                };

                db.Menus.InsertOnSubmit(menu);

                db.SubmitChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm menu: {ex.Message}");
                throw;
            }
        }

        public void DeleteMenu(string pID)
        {
            try
            {
                var menuToDelete = db.Menus.SingleOrDefault(m => m.id_menu == pID);

                if (menuToDelete != null)
                {
                    db.Menus.DeleteOnSubmit(menuToDelete);

                    db.SubmitChanges();

                    Console.WriteLine("Xóa menu thành công.");
                }
                else
                {
                    Console.WriteLine($"Không tìm thấy menu với ID: {pID}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa menu: {ex.Message}");
                throw;
            }
        }

        public void UpdateMenu(string id_menu, string pName, string pDes, float pPrice)
        {
            try
            {
                var menuToUpdate = db.Menus.SingleOrDefault(m => m.id_menu == id_menu);

                if (menuToUpdate == null)
                {
                    Console.WriteLine($"Không tìm thấy menu với ID: {id_menu}");
                    return;
                }

                menuToUpdate._name = pName;
                menuToUpdate._description = pDes;
                menuToUpdate.price = pPrice;

                db.SubmitChanges();

                Console.WriteLine("Cập nhật menu thành công.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật menu: {ex.Message}");
                throw;
            }
        }
        public int getNumberToGenerateID()
        {
            var list = (from rows in db.Menus select rows);
            int number = 1;
            foreach (Menu emp in list)
            {
                string last8Chars = emp.id_menu.Substring(emp.id_menu.Length - 8);
                number = int.Parse(last8Chars);
            }
            return ++number;
        }
    }
}
