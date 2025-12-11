using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_RestaurantManagement
{
    public class EmployeeDTO
    {
        public string id;
        public string fname;
        public string address;
        public string phonenumber;
        public string dob;
        public string role;
        public string password;

        public EmployeeDTO()
        {
        }

        public EmployeeDTO(string id, string fname, string address, string phonenumber, string dob, string role, string password)
        {
            this.id = id;
            this.fname = fname;
            this.address = address;
            this.phonenumber = phonenumber;
            this.dob = dob;
            this.role = role;
            this.password = password;
        }
    }
}
