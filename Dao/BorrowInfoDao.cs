using BookManageSystem.entity;
using BookManageSystem.service;
using DB;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.Dao
{
    internal class BorrowInfoDao
    {
        public bool AddBorrowInfo(User user, Book book, int borrowNum, MySqlTransaction transaction)
        {
            string sql1 = "SELECT MAX(ID) FROM borrowinfo";
            int ID = Convert.ToInt32(MySqlUtil.GetSingle(sql1));
            string sql2 = "INSERT INTO borrowinfo (ID, Uid, Uname, Bid, Bname, Date, Operation, Num) VALUES (@ID, @Uid, @Uname, @Bid, @Bname, @Date, @Operation, @BorrowNum)";
            int result = MySqlUtil.ExecuteUpdate(sql2, transaction,
                new MySqlParameter("@ID", ID + 1),
                new MySqlParameter("@Uid", user.id),
                new MySqlParameter("@Uname", user.name),
                new MySqlParameter("@Bid", book.Bid),
                new MySqlParameter("@Bname", book.Bname),
                new MySqlParameter("@Date", DateTime.Now),
                new MySqlParameter("@Operation", "租借"),
                new MySqlParameter("@BorrowNum", borrowNum));
            return result > 0;
        }

        public bool AddReturnInfo(User user, Book book, int returnNum, MySqlTransaction transaction)
        {
            string sql1 = "SELECT MAX(ID) FROM borrowinfo";
            int ID = Convert.ToInt32(MySqlUtil.GetSingle(sql1));
            string sql2 = "INSERT INTO borrowinfo (ID, Uid, Uname, Bid, Bname, Date, Operation, Num) VALUES (@ID, @Uid, @Uname, @Bid, @Bname, @Date, @Operation, @Num)";
            int result = MySqlUtil.ExecuteUpdate(sql2, transaction,
                new MySqlParameter("@ID", ID + 1),
                new MySqlParameter("@Uid", user.id),
                new MySqlParameter("@Uname", user.name),
                new MySqlParameter("@Bid", book.Bid),
                new MySqlParameter("@Bname", book.Bname),
                new MySqlParameter("@Date", DateTime.Now),
                new MySqlParameter("@Operation", "归还"),
                new MySqlParameter("@Num", returnNum));
            return result > 0;
        }
        public List<BorrowInfo> SelectAllBorrowInfo()
        {
            string sql = "SELECT * FROM borrowinfo";
            List<BorrowInfo> borrowInfos = new List<BorrowInfo>();
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql);
            if (!reader.Read())
            {
                return null;
            }
            do
            {
                BorrowInfo borrowInfo = new BorrowInfo();
                borrowInfo.ID = reader.GetInt32("ID");
                borrowInfo.Uid = reader.GetInt32("Uid");
                borrowInfo.Uname = reader.GetString("Uname");
                borrowInfo.Bid = reader.GetInt32("Bid");
                borrowInfo.Bname = reader.GetString("Bname");
                borrowInfo.Date = reader.GetString("Date");
                borrowInfo.Num = reader.GetInt32("Num");
                borrowInfo.Operation = reader.GetString("Operation");
                borrowInfos.Add(borrowInfo);
            } while (reader.Read()) ;
                return borrowInfos;
        }

        public List<BorrowInfo> SelectInfoByKeyUname(string keyname)
        {
            keyname = "%" + keyname + "%";
            string sql = "SELECT * FROM `borrowinfo` WHERE `Uname` LIKE  @KeyName;";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@KeyName", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<BorrowInfo> infos = new List<BorrowInfo>();
            do
            {
                int id = reader.GetInt32("ID");
                int uid = reader.GetInt32("Uid");
                string uname = reader.GetString("Uname");
                int bid = reader.GetInt32("Bid");
                string bname = reader.GetString("Bname");
                string date = reader.GetString("Date");
                string operation = reader.GetString("Operation");
                int num = reader.GetInt32("Num");  
                infos.Add(new BorrowInfo(id, uid, uname, bid, bname, date, operation, num));
            } while (reader.Read());
            return infos;
        }

        public List<BorrowInfo> SelectInfoByKeyBname(string keyname)
        {
            keyname = "%" + keyname + "%";
            string sql = "SELECT * FROM `borrowinfo` WHERE `Bname` LIKE  @KeyName;";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@KeyName", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<BorrowInfo> infos = new List<BorrowInfo>();
            do
            {
                int id = reader.GetInt32("ID");
                int uid = reader.GetInt32("Uid");
                string uname = reader.GetString("Uname");
                int bid = reader.GetInt32("Bid");
                string bname = reader.GetString("Bname");
                string date = reader.GetString("Date");
                string operation = reader.GetString("Operation");
                int num = reader.GetInt32("Num");
                infos.Add(new BorrowInfo(id, uid, uname, bid, bname, date, operation, num));
            } while (reader.Read());
            return infos;
        }
    }
}
