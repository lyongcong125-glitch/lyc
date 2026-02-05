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
    public partial class FormLogin : Form
    {
        UserService userservice = new UserService();
        AdminService adminservice = new AdminService();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnresiger_Click(object sender, EventArgs e)
        {
            
            AllForms.formLogin.Hide();
            AllForms.formResiger.ShowDialog();
        }
            

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (textIdCard.Text == "" || textPwd.Text == "")
            {
                MessageBox.Show("请填写完整信息！");
                return;
            }
            if (!rdouser.Checked && !rdomanager.Checked)
            {
                MessageBox.Show("请选择用户类型");
                return;
            }
            if (rdouser.Checked)
            {
                string uid = textIdCard.Text;
                string password = textPwd.Text;
                User user = userservice.SelectUserByIdcard(uid);
                if (user == null)
                {
                    MessageBox.Show("用户名不存在");
                    return;
                }
                if (password != user.password)
                {
                    MessageBox.Show("密码错误");
                    return;
                }
                else
                {
                    GlobalData.AddData("curPerson", user);
                    this.Hide();
                    AllForms.formUser.ShowDialog();
                }
            }
            else
            {
                string idcard = textIdCard.Text;
                string password = textPwd.Text;
                Admin admin = adminservice.SelectAdminById(idcard);
                if (admin == null)
                {
                    MessageBox.Show("用户名不存在");
                    return;
                }
                if (password != admin.Pwd)
                {
                    MessageBox.Show("密码错误");
                    return;
                }
                else
                {
                    GlobalData.AddData("curPerson", admin);
                    this.Hide();
                    AllForms.formmanager.ShowDialog();
                }
            }

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            
        }
    }
}
