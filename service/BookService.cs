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
    internal class BookService
    {
        BookDao BookDao = new BookDao();
        public bool AddBook(Book book)
        {
            return BookDao.AddBook(book);
        }
        public List<Book> SelectBookByBname(string bname)
        {
            return BookDao.SelectBookByBname(bname);
        }

        public Book SelectBookByBid(int bid)
        {
            return BookDao.SelectBookByBid(bid);
        }
        public List<Book> SelectAllBooks()
        {
            return BookDao.SelectAllBooks();
        }
        public bool RemoveBookByBid(int bid)
        {
            return BookDao.RemoveBookByBid(bid);
        }
        public bool UpdateBook(Book book)
        {
            return BookDao.UpdateBook(book);
        }
        public bool UpdateBook(Book book, MySqlTransaction transaction)
        {
            return BookDao.UpdateBook(book, transaction);
        }
        public List<Book> SelectBookByKeyName(string keyname)
        {
            return BookDao.SelectBookByKeyName(keyname);
        }
        public List<Book> SelectBookByBorrowInfoByUid(int uid)
        {
            return BookDao.SelectBookByBorrowInfoByUid(uid);
        }

        public List<Book> SeachBooksByKeyBname(int uid, string keyname)
        {
            return BookDao.SeachBooksByKeyBname(uid, keyname);
        }
    }
}
