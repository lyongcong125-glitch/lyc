using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.entity
{
    internal class FeedBack
    {
        public int uid;
        public string words;
        public DateTime date;
        public FeedBack(int uid, string words, DateTime date)
        {
            this.uid = uid;
            this.words = words;
            this.date = date;
        }

    }
}
