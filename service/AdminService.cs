using BookManageSystem.Dao;
using BookManageSystem.entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.service
{
    internal class AdminService
    {
        AdminDao dao = new AdminDao();
        public Admin SelectAdminById(string idcard)
        {
            return dao.SelectAdminById(idcard);
        }
        public bool RemoveAdminById(int id)
        {
            return dao.RemoveAdminById(id);
        }
        public bool UpdateAdminPassword(string idcard, int newPwd)
        {
            return dao.UpdateAdminPassword(idcard, newPwd);
        }
    }
}
