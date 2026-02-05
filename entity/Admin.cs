using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.entity
{
    internal class Admin
    {
        public int AdminID { get; set; }
        public string Name { get; set; }
        public string Pwd { get; set; }
        
        public Admin(int AdminID, string Name, string Pwd)
        {
            this.AdminID = AdminID;
            this.Name = Name;
            this.Pwd = Pwd;
        }

        public Admin()
        {
        }
    }
}
