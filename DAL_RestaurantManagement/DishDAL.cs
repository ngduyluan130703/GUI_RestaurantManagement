using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAL_RestaurantManagement
{
    public class DishDAL
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();

        public List<Dish> GetDishes(string idMenu)
        {
            try
            {
                return (from b in db.Dishes
                        join a in db.Menu_details.Where(a => a.id_menu == idMenu)
                        on b.id_dish equals a.id_dish into c
                        from a in c.DefaultIfEmpty()
                        where a == null
                        select b).ToList();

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
            
        }

        public bool addSideDishIntoReceipt(string idDish, string idReceipt, int number)
        {
            try
            {
                var dish = (from rows in db.Side_dishes
                            where rows.id_dish == idDish && rows.id_receipt == idReceipt
                            select rows).FirstOrDefault();
                if(dish != null)
                {
                    dish.number += number;
                    db.SubmitChanges();
                }
                else
                {
                    Side_dishes side_Dishes = new Side_dishes
                    {
                        id_dish = idDish,
                        id_receipt = idReceipt,
                        number = number
                    };
                    db.Side_dishes.InsertOnSubmit(side_Dishes);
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

        public List<Side_dishes> getOrderedDishes(string idReceipt)
        {
            List<Side_dishes> result = null;
            try
            {
                 result= (from rows in db.Side_dishes
                              where rows.id_receipt == idReceipt
                              select rows).ToList();

            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return result;
            }
            return result;
        }

        public Dish getDish(string idDish)
        {
            Dish result = null;
            try
            {
                result = (from rows in db.Dishes
                          where rows.id_dish == idDish
                          select rows).FirstOrDefault();

            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
                return result;
            }
            return result;
        }

        public List<Dish> searchDish(string keyword)
        {
            return (from rows in db.Dishes where rows._name.Contains(keyword) select rows).ToList();
        }

    }
}
