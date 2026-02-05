using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.entity
{
    internal class Book
    {
        public int Bid;
        public string Bname;
        public string Author;
        public string Publisher;
        public string Type;
        public float Price;
        public DateTime PBDate;
        public int Num;
        public string Introduce;
        public int BorrowCount;

        public Book(int bid, string bname, string author, string publisher, string type, float price, int num, string introduction, DateTime pbdate, int borrowCount)
        {
            this.Bid = bid;
            this.Bname = bname;
            this.Author = author;
            this.Publisher = publisher;
            this.Type = type;
            this.Price = price;
            this.Num = num;
            this.Introduce = introduction;
            this.PBDate = pbdate;
            BorrowCount = borrowCount;
        }
    }
}
