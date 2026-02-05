using BookManageSystem.Dao;
using BookManageSystem.entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.service
{
    internal class FeedBackService
    {
        FeedBackDao Dao = new FeedBackDao();
        public bool AddFeedBack(FeedBack feedBack)
        {
            return Dao.AddFeedBack(feedBack);
        }
        public List<FeedBack> SelectAllFeedBacks()
        {
            return Dao.SelectAllFeedBacks();
        }
        public FeedBack SelectFeedBackByUid(int uid)
        {
            return Dao.SelectFeedBackByUid(uid);
        }
    }
}
