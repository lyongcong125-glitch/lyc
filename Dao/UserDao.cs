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
    internal class UserDao
    {
        public void addUser(User user)
        {
            string sql = "INSERT INTO `bookms`.`t_user` (`Uid`, `IDCard`, `Uname`, `Sex`, `Tel`, `Pwd`, `Used`) " +
                                                          "VALUES(@Uid, @IDCard, @Uname, @Sex, @Tel, @Pwd, '1')";
           MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@Uid", user.id),
                                        new MySqlParameter("@IDCard", user.idcard),
                                        new MySqlParameter("@Uname", user.name),
                                        new MySqlParameter("@Sex", user.sex),
                                        new MySqlParameter("@Tel", user.phone),
                                        new MySqlParameter("@Pwd", user.password)
                                                  );
        }
        
        public User SelectUserByIdcard(string uid)
        {
            string sql = "select * from t_user where uid = @uid";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@uid", uid));
            if (!reader.Read())
            {
                return null;
            }
            int id = reader.GetInt32("Uid");
            string name = reader.GetString("Uname");
            string gender = reader.GetString("Sex");
            string phone = reader.GetString("Tel");
            string password = reader.GetString("Pwd");
            string idcard = reader.GetString("IDCard");
            string used = reader.GetString("Used");
            return new User(id, idcard, name, gender, phone, password, used);
        }

        public bool RemoveUserById(int id)
        {
            string sql = "delete from t_user where Uid = @id";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@id", id));
            if (result == 0) { return false; }
            else { return true; }
        }
        public bool UpdateUserPassword(string newpwd, int id)
        {
            string sql = "update t_user set Pwd = @newpwd where Uid = @id";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@newpwd", newpwd), new MySqlParameter("@id", id));
            if (result == 0) { return false; }
            else { return true; }
        }

        public List<User> SelectAllUserInfo()
        {
            string sql = "SELECT Uid, Uname, Sex, IDCard, Tel, Used FROM t_user";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql);
            if (!reader.Read())
            {
                return null;
            }
            List<User> list = new List<User>();
            do
            {
                int id = reader.GetInt32("Uid");
                string name = reader.GetString("Uname");
                string sex = reader.GetString("Sex");
                string idcard = reader.GetString("IDCard");
                string phone = reader.GetString("Tel");
                string used = reader.GetString("Used");
                list.Add(new User(id, idcard, name, sex, phone, used));
            } while (reader.Read());
                return list;
        }

        public List<User> SelectUserInfoByKeyName(string keyname)
        {
            keyname = "%" + keyname + "%";
            string sql = "SELECT Uid, Uname, Sex, IDCard, Tel, Used FROM t_user where `Uname` like @KeyName";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@KeyName", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<User> users = new List<User>();
            do
            {
                int id = reader.GetInt32("Uid");
                string name = reader.GetString("Uname");
                string sex = reader.GetString("Sex");
                string idcard = reader.GetString("IDCard");
                string phone = reader.GetString("Tel");
                string used = reader.GetString("Used");
                users.Add(new User(id, idcard, name, sex, phone, used));
            } while (reader.Read());
            return users;
        }
        public bool UpdateUserUsed(int id, string used)
        {
            string sql = "update t_user set Used = @used where Uid = @id";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@used", used),
                                                      new MySqlParameter("@id", id));
            return result > 0;
        }
    }
}
