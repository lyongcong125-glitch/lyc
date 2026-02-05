using BookManageSystem.entity;
using DB;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.Dao
{
    internal class AdminDao
    {
        public  Admin SelectAdminById(string id)
        {
            string sql = "select * from t_admin where adminid = @adminid";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@adminid", id));
            if (!reader.Read())
            {
                return null;
            }
            int AdminID = reader.GetInt32("AdminID");
            string pwd = reader.GetString("Pwd");
            string name = reader.GetString("Name");
            return new Admin(AdminID, name, pwd);
        }
        public bool RemoveAdminById(int id)
        {
            string sql = "delete from t_admin where adminid = @adminid";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@adminid", id));
            if(result == 0){ return false; }
            else { return true; }
        }
        public bool UpdateAdminPassword(string newpwd, int id)
        {
            string sql = "update t_admin set pwd = @pwd where adminid = @adminid";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@pwd", newpwd), new MySqlParameter("@adminid", id));
            if (result == 0) { return false; }
            else { return true; }
        }
    }
}
