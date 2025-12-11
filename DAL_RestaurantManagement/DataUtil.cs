using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class DataUtil
    {
        public DataTable ConvertToDataTable<T>(IQueryable<T> query)
        {
            DataTable dataTable = new DataTable();
            var properties = typeof(T).GetProperties();

            // Add columns
            foreach (var property in properties)
            {
                dataTable.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }

            // Add rows
            foreach (var item in query.AsEnumerable())
            {
                var values = new object[properties.Length];
                for (int i = 0; i < properties.Length; i++)
                {
                    values[i] = properties[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        public string generateID(string inital, int number)
        {
            if (number < 10)
                return inital + "0000000" + number.ToString();
            else if (number < 100)
                return inital + "000000" + number.ToString();
            else if (number < 1000)
                return inital + "00000" + number.ToString();
            else if (number < 10000)
                return inital + "0000" + number.ToString();
            else if (number < 100000)
                return inital + "000" + number.ToString();
            else if (number < 1000000)
                return inital + "00" + number.ToString();
            else if (number < 10000000)
                return inital + "0" + number.ToString();
            else if (number < 100000000)
                return inital + number.ToString();
            else
                return null;
        }
    }
}
