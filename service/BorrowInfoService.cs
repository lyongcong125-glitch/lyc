using BookManageSystem.Dao;
using BookManageSystem.entity;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.service
{
    internal class BorrowInfoService
    {
        BorrowInfoDao borrowInfoDao = new BorrowInfoDao();

        public bool AddBorrowInfo(User user, Book book, int borrowNum, MySqlTransaction transaction)
        {
            return borrowInfoDao.AddBorrowInfo(user, book, borrowNum, transaction);
        }

        public bool AddReturnInfo(User user, Book book, int returnNum, MySqlTransaction transaction)
        {
            return borrowInfoDao.AddReturnInfo(user, book, returnNum, transaction);
        }

        public List<BorrowInfo> SelectAllBorrowInfo()
        {
            return borrowInfoDao.SelectAllBorrowInfo();
        }

        public List<BorrowInfo> SelectInfoByKeyUname(string keyname)
        {
            return borrowInfoDao.SelectInfoByKeyUname(keyname);
        }

        public List<BorrowInfo> SelectInfoByKeyBname(string keyname)
        {
            return borrowInfoDao.SelectInfoByKeyBname(keyname);
        }

        internal void SlectAllReturnByUid(int uid)
        {
            throw new NotImplementedException();
        }
    }
}
