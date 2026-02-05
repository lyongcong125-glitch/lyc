using BookManageSystem.Dao;
using BookManageSystem.entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem.service
{
    internal class CommentService
    {
        CommentDao Dao = new CommentDao();
        public bool AddComment(Comment comment)
        {
            return Dao.AddComment(comment);
        }
        public List<Comment> SelectAllCommentsByUid(int uid)
        {
            return Dao.SelectAllCommentsByUid(uid);
        }
        public List<Comment> SelectMyCommentsByKeyName(int uid, string keyname)
        {
            return Dao.SelectMyCommentsByKeyName(uid, keyname);
        }
        public Comment SelectCommentByKey(int keyname)
        {
            return Dao.SelectCommentByKey(keyname);
        }
        public bool RemoveCommentByID(int id)
        {
            return Dao.RemoveCommentByID(id);
        }
        public List<Comment> SelectAllCommentsByAdmin()
        {
            return Dao.SelectAllCommentsByAdmin();
        }
        public List<Comment> SelectCommentsByKeyUname(string keyname)
        {
            return Dao.SelectCommentsByKeyUname(keyname);
        }
        public List<Comment> SelectCommentsByKeyBname(string keyname)
        {
            return Dao.SelectCommentsByKeyBname(keyname);
        }
    }
}
