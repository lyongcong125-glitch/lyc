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
    internal class FeedBackDao
    {
        public bool AddFeedBack(FeedBack feedBack)
        {
            string sql = "insert into FeedBack(Uid, FeedBack, Date) values(@uid,@feedback,@date)";
            int result = MySqlUtil.ExecuteUpdate(sql,
                new MySqlParameter("@uid", feedBack.uid),
                new MySqlParameter("@feedback", feedBack.words),
                new MySqlParameter("@date", feedBack.date));
            return result > 0;
        }
        public List<FeedBack> SelectAllFeedBacks()
        {
            string sql = "select * from FeedBack";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql);
            if (!reader.Read())
            {
                return null;
            }
            List<FeedBack> feedBacks = new List<FeedBack>();
            do
            {
                int uid = reader.GetInt32("uid");
                string words = reader.GetString("feedback");
                DateTime date = reader.GetDateTime("date");
                feedBacks.Add(new FeedBack(uid, words, date));
            } while (reader.Read());
            return feedBacks;
        }

        public FeedBack SelectFeedBackByUid(int uid)
        {
            string sql = "select * from FeedBack where uid=@uid";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@uid", uid));
            if (!reader.Read())
            {
                return null;
            }
            return new FeedBack(uid, reader.GetString("feedback"), reader.GetDateTime("date"));
        }
    }
}
