using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.entity
{
    internal class Comment
    {
       public int ID;
        public int Bid;
        public string Bname;
        public int Uid;
        public string Uname;
        public string words;
        public DateTime date;
        public int score;

        public Comment(int id, int bid, string bname, int uid, string uname, string words, DateTime date, int score)
        {
            this.ID = id;
            this.Bid = bid;
            this.Bname = bname;
            this.Uid = uid;
            this.Uname = uname;
            this.words = words;
            this.date = date;
            this.score = score;
        }
        public Comment(int bid, string bname, int uid, string uname, string words, DateTime date, int score)
        {
            this.Bid = bid;
            this.Bname = bname;
            this.Uid = uid;
            this.Uname = uname;
            this.words = words;
            this.date = date;
            this.score = score;
        }
    }
}
