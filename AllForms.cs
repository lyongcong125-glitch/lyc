using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem
{
    internal class AllForms
    {
        public static FormLogin formLogin;
        public static FormResiger formResiger;
        public static FormUser formUser;
        public static Formmanager formmanager;
        public static FormModifyAdminPwd formModifyAdminPwd;
        public static FormModifyUserPwd formModifyUserPwd;
        public static FormAddBook formAddBook;
        public static FormBookManage formBookManage;
        public static FormBorrowBook formBorrowBook;
        public static FormShowBorrowInfo formShowBorrowInfo;
        public static FormUserInfoManage formUserInfoManage;
        public static FormComment formComment;
        public static FormShowCommet formShowCommet;
        public static FormShowUserComment formShowUserComment;
        public static FormFeedBack formFeedBack;
        public static FormShowFeedBack formShowFeedBack; 

        public static void Init()
        {
            formLogin = new FormLogin();
            formResiger = new FormResiger();
            formUser = new FormUser();
            formmanager = new Formmanager();
            formModifyAdminPwd = new FormModifyAdminPwd();
            formModifyUserPwd = new FormModifyUserPwd();
            formAddBook = new FormAddBook();
            formBookManage = new FormBookManage();
            formBorrowBook = new FormBorrowBook();
            formShowBorrowInfo = new FormShowBorrowInfo();
            formUserInfoManage = new FormUserInfoManage();
            formComment = new FormComment();
            formShowCommet = new FormShowCommet();
            formShowUserComment = new FormShowUserComment();
            formFeedBack = new FormFeedBack();
            formShowFeedBack = new FormShowFeedBack();
        }

    }
}
