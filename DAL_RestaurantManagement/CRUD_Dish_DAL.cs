using DTO_RestaurantManagement;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL_RestaurantManagement
{
    public class CRUD_Dish_DAL
    {
        public CRUD_Dish_DAL() { }
        DataUtil util = new DataUtil();
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();

        public IEnumerable<DishDTO> GetDishes()
        {
            var result = from menu in db.Menus
                         join menudetail in db.Menu_details on menu.id_menu equals menudetail.id_menu
                         join dish in db.Dishes on menudetail.id_dish equals dish.id_dish
                         select new DishDTO
                         {
                             IdDish = dish.id_dish,
                             NameDish = dish._name,
                             Price = dish.price,
                             Menu = menu._name,
                         };
            return result;
        }

        public Dish getDishWitdId(string id)
        {
            Dish dish = db.Dishes.Where(t => t.id_dish == id).FirstOrDefault();
            return dish;
        }

        public void InsertDish(string name, float price, string filePathImage, string idMenu)
        {
            try
            {
                byte[] imageData = File.ReadAllBytes(filePathImage);
                Dish dish = new Dish
                {
                    id_dish = util.generateID("DIH", getNumberToGenerateID()),
                    _name = name,
                    price = price,
                    _image1 = imageData
                };
                db.Dishes.InsertOnSubmit(dish);
                db.SubmitChanges();
                Menu_detail menu_Detail = new Menu_detail
                {
                    id_dish = dish.id_dish,
                    id_menu = idMenu,
                };
                db.Menu_details.InsertOnSubmit(menu_Detail);
                db.SubmitChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm dish: {ex.Message}");
                throw;
            }

        }

        public void DeleteDish(string id)
        {
            try
            {
                var dishToDelete = db.Dishes.SingleOrDefault(m => m.id_dish == id);
                var menuDetailDelete = db.Menu_details.SingleOrDefault(m => m.id_dish == id);
                if (menuDetailDelete != null)
                {
                    db.Menu_details.DeleteOnSubmit(menuDetailDelete);
                    db.SubmitChanges();
                }
                if (dishToDelete != null)
                {
                    db.Dishes.DeleteOnSubmit(dishToDelete);
                    db.SubmitChanges();
                    Console.WriteLine("Xóa menu thành công.");
                }
                else
                {
                    Console.WriteLine($"Không tìm thấy menu với ID: {id}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa menu: {ex.Message}");
            }
        }

        public bool UpdateDish(string idDish, string name, float price, string image)
        {
            try
            {

                var dishToUpdate = db.Dishes.SingleOrDefault(d => d.id_dish.Equals(idDish));
                byte[] imageData = File.ReadAllBytes(image);
                if (dishToUpdate == null)
                {
                    Console.WriteLine($"Không tìm thấy menu với ID: {idDish}");
                    return false;
                }
                dishToUpdate._name = name;
                dishToUpdate.price = price;
                dishToUpdate._image1 = imageData;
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
        public int getNumberToGenerateID()
        {
            var list = (from rows in db.Dishes select rows);
            int number = 1;
            foreach (Dish dish in list)
            {
                string last8Chars = dish.id_dish.Substring(dish.id_dish.Length - 8);
                number = int.Parse(last8Chars);
            }
            return ++number;
        }
    }
}
