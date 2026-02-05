using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.entity
{
    internal class BorrowInfo
    {
        public int ID;
        public int Uid;
        public string Uname;
        public int Bid;
        public string Bname;
        public string Date;
        public string Operation;
        public int Num;

        public BorrowInfo() { }
        public BorrowInfo(int id, int uid, string uname, int bid, string bname, string date, string operation, int num)
        {
            ID = id;
            Uid = uid;
            Uname = uname;
            Bid = bid;
            Bname = bname;
            Date = date;
            Operation = operation;
            Num = num;
        }
    }
}
