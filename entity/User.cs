using DB;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.entity
{
    internal class User
    {
        private string gender;

        public int id { get; set; }
        public string name { get; set; }
        public string password { get; set; }
        public string sex { get; set; }
        public string idcard { get; set; }
        public string phone { get; set; }
        public string used { get; set; }

        public User(int id, string idcard, string name, string sex, string phone, string password, string used)
        {
            this.id = id;
            this.idcard = idcard;
            this.name = name;
            this.sex = sex;
            this.phone = phone;
            this.password = password;
            this.used = used;
        }


        public User()
        {
        }

        public User(int id, string idcard, string name, string sex, string phone, string used)
        {
            this.id = id;
            this.idcard = idcard;
            this.name = name;
            this.sex = sex;
            this.phone = phone;
            this.used = used;
        }
    }
}
