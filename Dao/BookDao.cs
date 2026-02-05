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
    internal class BookDao
    {
        public bool AddBook(Book book)
        {
            string sql = "INSERT INTO " +
                "`bookms`.`t_book` " +
                "(`Bid`, `Bname`, `Author`, `Publisher`, `PBDate`, `Type`, `Price`, `Num`, `Introduce`, `BorrowCount`) " +
                "VALUES (@Bid, @Bname, @Author, @Publisher, @PBDate, @Type, @Price, @Num, @Introduce, @BorrowCount)";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@Bid", book.Bid),
                                        new MySqlParameter("@Bname", book.Bname),
                                        new MySqlParameter("@Author", book.Author),
                                        new MySqlParameter("@Publisher", book.Publisher),
                                        new MySqlParameter("@PBDate", book.PBDate),
                                        new MySqlParameter("@Type", book.Type),
                                        new MySqlParameter("@Price", book.Price),
                                        new MySqlParameter("@Num", book.Num),
                                        new MySqlParameter("@Introduce", book.Introduce),
                                        new MySqlParameter("@BorrowCount", book.BorrowCount)
            );
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<Book> SelectBookByBname(string bname)
        {
            string sql = "SELECT * FROM t_book WHERE Bname = @Bname";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@Bname", bname));
            if (!reader.Read())
            {
                return null;
            }
            List<Book> books = new List<Book>();
            do
            { 
                int bid = reader.GetInt32("Bid");
                string name = reader.GetString("Bname");
                string author = reader.GetString("Author");
                string publisher = reader.GetString("Publisher");
                DateTime pbdate = reader.GetDateTime("PBDate");
                string type = reader.GetString("Type");
                float price = reader.GetFloat("Price");
                int num = reader.GetInt32("Num");
                string introduce = reader.GetString("Introduce");
                int borrowcount = reader.GetInt32("BorrowCount");
                books.Add(new Book(bid, name, author, publisher, type, price, num, introduce, pbdate, borrowcount));
            } while (reader.Read());
            return books;
        }

        public Book SelectBookByBid(int bid)
        { 
            string sql = "SELECT * FROM t_book WHERE Bid = @Bid";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@Bid", bid));
            if (!reader.Read())
            {
                return null;
            }
            int Bid = reader.GetInt32("Bid");
            string Bname = reader.GetString("Bname");
            string Author = reader.GetString("Author");
            string Publisher = reader.GetString("Publisher");
            DateTime PBDate = reader.GetDateTime("PBDate");
            string Type = reader.GetString("Type");
            float Price = reader.GetFloat("Price");
            int Num = reader.GetInt32("Num");
            string Introduce = reader.GetString("Introduce");
            int BorrowCount = reader.GetInt32("BorrowCount");
            return new Book(Bid, Bname, Author, Publisher, Type, Price, Num, Introduce, PBDate, BorrowCount);
        }
        public List<Book> SelectAllBooks()
        {
            string sql = "SELECT * FROM t_book";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql);
            if (!reader.Read())
            {
                return null;
            }
            List<Book> books = new List<Book>();
            do
            {
                int bid = reader.GetInt32("Bid");
                string name = reader.GetString("Bname");
                string author = reader.GetString("Author");
                string publisher = reader.GetString("Publisher");
                DateTime pbdate = reader.GetDateTime("PBDate");
                string type = reader.GetString("Type");
                float price = reader.GetFloat("Price");
                int num = reader.GetInt32("Num");
                string introduce = reader.GetString("Introduce");
                int borrowcount = reader.GetInt32("BorrowCount");
                books.Add(new Book(bid, name, author, publisher, type, price, num, introduce, pbdate, borrowcount));
            }while (reader.Read());
            return books;
        }
        public bool RemoveBookByBid(int bid)
        {
            string sql = "DELETE FROM t_book WHERE Bid = @Bid";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@Bid", bid));
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool UpdateBook(Book book)
        {
            string sql = "UPDATE t_book SET Bname = @Bname, Author = @Author, Publisher = @Publisher, PBDate = @PBDate, Type = @Type, Price = @Price, Num = @Num, Introduce = @Introduce, BorrowCount = @BorrowCount WHERE Bid = @Bid";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@Bid", book.Bid),
                                        new MySqlParameter("@Bname", book.Bname),
                                        new MySqlParameter("@Author", book.Author),
                                        new MySqlParameter("@Publisher", book.Publisher),
                                        new MySqlParameter("@PBDate", book.PBDate),
                                        new MySqlParameter("@Type", book.Type),
                                        new MySqlParameter("@Price", book.Price),
                                        new MySqlParameter("@Num", book.Num),
                                        new MySqlParameter("@Introduce", book.Introduce),
                                        new MySqlParameter("@BorrowCount", book.BorrowCount)
            );
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool UpdateBook(Book book, MySqlTransaction transaction)
        {
            string sql = "UPDATE t_book SET Num = @Num, BorrowCount = @BorrowCount WHERE Bid = @Bid";
            int result = MySqlUtil.ExecuteUpdate(sql, transaction,
                new MySqlParameter("@Num", book.Num),
                new MySqlParameter("@BorrowCount", book.BorrowCount),
                new MySqlParameter("@Bid", book.Bid));
            return result > 0;
        }

        public List<Book> SelectBookByKeyName(string keyname)
        {
            keyname = "%" + keyname + "%";
            string sql = "SELECT * FROM `t_book` WHERE `Bname` LIKE  @KeyName;";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@KeyName", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<Book> books = new List<Book>();
            do
            {
                int bid = reader.GetInt32("Bid");
                string name = reader.GetString("Bname");
                string author = reader.GetString("Author");
                string publisher = reader.GetString("Publisher");
                DateTime pbdate = reader.GetDateTime("PBDate");
                string type = reader.GetString("Type");
                float price = reader.GetFloat("Price");
                int num = reader.GetInt32("Num");
                string introduce = reader.GetString("Introduce");
                int borrowcount = reader.GetInt32("BorrowCount");
                books.Add(new Book(bid, name, author, publisher, type, price, num, introduce, pbdate, borrowcount));
            } while (reader.Read());
            return books;
        }

        public List<Book> SelectBookByBorrowInfoByUid(int uid)
        { 
            string sql = "SELECT * FROM t_book WHERE Bid  IN (SELECT DISTINCT Bid FROM borrowinfo WHERE Uid = @Uid AND Operation = '归还')";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@Uid", uid));
            if (!reader.Read())
            {
                return null;
            }
            List<Book> books = new List<Book>();
            do
            {
                int bid = reader.GetInt32("Bid");
                string name = reader.GetString("Bname");
                string author = reader.GetString("Author");
                string publisher = reader.GetString("Publisher");
                DateTime pbdate = reader.GetDateTime("PBDate");
                string type = reader.GetString("Type");
                float price = reader.GetFloat("Price");
                int num = reader.GetInt32("Num");
                string introduce = reader.GetString("Introduce");
                int borrowcount = reader.GetInt32("BorrowCount");
                books.Add(new Book(bid, name, author, publisher, type, price, num, introduce, pbdate, borrowcount));
            }
            while (reader.Read());
            return books;
        }

        public List<Book> SeachBooksByKeyBname(int uid, string keyname)
        {
            keyname = "%" + keyname + "%";
            string sql = "SELECT * FROM " +
                "(SELECT * FROM t_book WHERE Bid  IN " +
                "(SELECT DISTINCT Bid FROM borrowinfo WHERE Uid = @uid AND Operation = '归还')) t1 " +
                "WHERE t1.Bname LIKE @keyname";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@uid", uid),
                                                                new MySqlParameter("@keyname", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<Book> books = new List<Book>();
            do
            { 
                int bid = reader.GetInt32("Bid");
                string name = reader.GetString("Bname");
                string author = reader.GetString("Author");
                string publisher = reader.GetString("Publisher");
                DateTime pbdate = reader.GetDateTime("PBDate");
                string type = reader.GetString("Type");
                float price = reader.GetFloat("Price");
                int num = reader.GetInt32("Num");
                string introduce = reader.GetString("Introduce");
                int borrowcount = reader.GetInt32("BorrowCount");
                books.Add(new Book(bid, name, author, publisher, type, price, num, introduce, pbdate, borrowcount));
            }while (reader.Read());
            return books;
        }
    }
}
