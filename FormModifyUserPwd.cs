using BookManageSystem.entity;
using BookManageSystem.service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManageSystem
{
    public partial class FormModifyUserPwd : Form
    {
        UserService userservice = new UserService();
        public FormModifyUserPwd()
        {
            InitializeComponent();
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllForms.formUser.Show();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (textOldPwd.Text == "" || textNewPwd1.Text == "" || textNewPwd2.Text == "")
            {
                MessageBox.Show("请填写完整信息！");
                return;
            }
            if (textNewPwd1.Text != textNewPwd2.Text)
            {
                MessageBox.Show("两次密码不一致！");
                return;
            }
            User user = (User)GlobalData.GetData("curPerson");
            string oldpwd = user.password;
            string newpwd = textNewPwd1.Text;
            if (textOldPwd.Text != oldpwd)
            {
                MessageBox.Show("原密码错误！");
                return;
            }
            if (newpwd == oldpwd)
            {
                MessageBox.Show("新密码不能与原密码一致！");
                return;
            }
            bool result = userservice.UpdateUserPassword(newpwd, user.id);
            if (result)
            {
                MessageBox.Show("修改成功！");
                this.Hide();
            }
            else
            {
                MessageBox.Show("修改失败！");
            }
        }
    }
}
