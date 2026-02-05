using BookManageSystem.entity;
using DB;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.Dao
{
    internal class CommentDao
    {
        public bool AddComment(Comment comment)
        {
            string sql1 = "select max(ID) from Ucomments";
             int id = (int)MySqlUtil.GetSingle(sql1);
            string sql2 = "insert into Ucomments(ID, Bid, Bname, Uid, Uname, Words, Date, Score) values" +
                "(@id, @bid, @bname, @uid, @uname ,@words, @date, @score)";
            int result = MySqlUtil.ExecuteUpdate(sql2, new MySqlParameter("@id", id + 1),
                                                            new MySqlParameter("@bid", comment.Bid),
                                                            new MySqlParameter("@bname", comment.Bname),
                                                            new MySqlParameter("@uid", comment.Uid),
                                                            new MySqlParameter("@uname", comment.Uname),
                                                            new MySqlParameter("@words", comment.words),
                                                            new MySqlParameter("@date", comment.date),
                                                            new MySqlParameter("@score", comment.score)
            );
            return result > 0;
        }
        public List<Comment> SelectAllCommentsByUid(int uid)
        {
            string sql = "select * from Ucomments where Uid = @uid";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@uid", uid));
            if (!reader.Read())
            {
                return null;
            }
            List<Comment> comments = new List<Comment>();
            do
            { 
                int id = reader.GetInt32("ID");
                int bid = reader.GetInt32("Bid");
                string bname = reader.GetString("Bname");
                int userid = reader.GetInt32("Uid");
                string uname = reader.GetString("Uname");
                string words = reader.GetString("Words");
                DateTime date = reader.GetDateTime("Date");
                int score = reader.GetInt32("Score");
                comments.Add(new Comment(id, bid, bname, userid, uname, words, date, score));
            } while (reader.Read());
            return comments;
        }
        public List<Comment> SelectMyCommentsByKeyName(int uid,string keyname)
        { 
            string sql = "select * from Ucomments where Uid = @uid and Bname like '%" + keyname + "%'";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@uid", uid));
            if (!reader.Read())
            {
                return null;
            }
            List<Comment> comments = new List<Comment>();
            do
            { 
                int id = reader.GetInt32("ID");
                int bid = reader.GetInt32("Bid");
                string bname = reader.GetString("Bname");
                int userid = reader.GetInt32("Uid");
                string uname = reader.GetString("Uname");
                string words = reader.GetString("Words");
                DateTime date = reader.GetDateTime("Date"); 
                int score = reader.GetInt32("Score");
                comments.Add(new Comment(id, bid, bname, userid, uname, words, date, score));
            } while (reader.Read());
            return comments;
        }
        public Comment SelectCommentByKey(int keyname)
        { 
            string sql = "select * from Ucomments where id = @id";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@id", keyname));
            if (!reader.Read())
            {
                return null;
            }
            int id = reader.GetInt32("ID");
            int bid = reader.GetInt32("Bid");
            string bname = reader.GetString("Bname");
            int uid = reader.GetInt32("Uid");
            string uname = reader.GetString("Uname");
            string words = reader.GetString("Words");
            DateTime date = reader.GetDateTime("Date");
            int score = reader.GetInt32("Score");
            return new Comment(id, bid, bname, uid, uname, words, date, score);
        }

        public bool RemoveCommentByID(int id)
        {
            string sql = "delete from Ucomments where id = @id";
            int result = MySqlUtil.ExecuteUpdate(sql, new MySqlParameter("@id", id));
            return result > 0;
        }

        public List<Comment> SelectAllCommentsByAdmin()
        { 
            string sql = "select * from Ucomments";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql);
            if (!reader.Read())
            {
                return null;
            }
            List<Comment> comments = new List<Comment>();
            do
            {
                int id = reader.GetInt32("id");
                int bid = reader.GetInt32("bid");
                string bname = reader.GetString("bname");
                int uid = reader.GetInt32("uid");
                string uname = reader.GetString("uname");
                string words = reader.GetString("words");
                DateTime date = reader.GetDateTime("date");
                int score = reader.GetInt32("score");
                comments.Add(new Comment(id, bid, bname, uid, uname, words, date, score));
            } while (reader.Read());
            return comments;
        }
        public List<Comment> SelectCommentsByKeyBname(string keyname)
        { 
            keyname = "%" + keyname + "%";
            string sql = "select * from Ucomments where Bname like @keyname";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@keyname", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<Comment> comments = new List<Comment>();
            do
            { 
                int id = reader.GetInt32("ID");
                int bid = reader.GetInt32("Bid");
                string bname = reader.GetString("Bname");
                int uid = reader.GetInt32("uid");
                string uname = reader.GetString("uname");
                string words = reader.GetString("words");
                DateTime date = reader.GetDateTime("date");
                int score = reader.GetInt32("score");
                comments.Add(new Comment(id, bid, bname, uid, uname, words, date, score));
            } while (reader.Read());
            return comments;
        }

        public List<Comment> SelectCommentsByKeyUname(string keyname)
        {
            string sql = "select * from Ucomments where Uname like @keyname";
            MySqlDataReader reader = MySqlUtil.ExecutQuery(sql, new MySqlParameter("@keyname", keyname));
            if (!reader.Read())
            {
                return null;
            }
            List<Comment> comments = new List<Comment>();
            do
            {
                int id = reader.GetInt32("ID");
                int bid = reader.GetInt32("Bid");
                string bname = reader.GetString("Bname");
                int uid = reader.GetInt32("uid");
                string uname = reader.GetString("uname");
                string words = reader.GetString("words");
                DateTime date = reader.GetDateTime("date");
                int score = reader.GetInt32("score");
                comments.Add(new Comment(id, bid, bname, uid, uname, words, date, score));
            } while (reader.Read());
            return comments;
        }
    }
}
