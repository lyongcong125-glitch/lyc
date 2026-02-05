using BookManageSystem.Dao;
using BookManageSystem.entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.service
{
    internal class UserService
    {
        public UserDao dao = new UserDao();
        public UserService()
        {
            dao = new UserDao();
        }
        public UserService(UserDao dao)
        {
            this.dao = dao;
        }
        public void addUser(User user)
        {
            dao.addUser(user);
        }
        public User SelectUserByIdcard(string uid)
        {
            return dao.SelectUserByIdcard(uid);
        }
        public bool RemoveUserById(int id)
        {
            return dao.RemoveUserById(id);
        }
        public bool UpdateUserPassword(string newPwd, int id)
        {
            return dao.UpdateUserPassword(newPwd, id);
        }
        public List<User> SelectAllUserInfo()
        {
            return dao.SelectAllUserInfo();
        }
        public List<User> SelectUserInfoByKeyName(string keyname)
        {
            return dao.SelectUserInfoByKeyName(keyname);
        }
        public bool UpdateUserUsed(int id, string used)
        {
            return dao.UpdateUserUsed(id, used);
        }
    }
}
