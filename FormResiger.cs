using BookManageSystem.entity;
using BookManageSystem.service;
using DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManageSystem
{
    public partial class FormResiger : Form
    {
        UserService service = new UserService();
        public FormResiger()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllForms.formLogin.Show();
        }

        private void FormResiger_FormClosed(object sender, FormClosedEventArgs e)
        {
            AllForms.formLogin.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if(textIdCard.Text == "" || textName.Text == "" || textGender.Text == "" || textPhone.Text == "" || textPassword1.Text == "" || textPassword2.Text == "")
            {
                MessageBox.Show("请填写完整信息！");
                return;
            }
            if (textPassword1.Text != textPassword2.Text)
            {
                MessageBox.Show("两次密码不一致！");
                return;
            }
            else
            {
                string idcard = textIdCard.Text;
                string name = textName.Text;
                string gender = textGender.Text;
                string phone = textPhone.Text;
                string password = textPassword1.Text;
                object ob = MySqlUtil.GetSingle("SELECT MAX(Uid) FROM t_user");
                string str =  (ob == null ? "10000000" : ob.ToString());
                int id = int.Parse(str) + 1; 
                User user = new User(id, idcard, name, gender, phone, password, "1");
                service.addUser(user);
                MessageBox.Show("注册成功！\n" + "您的用户名为：" + id);
            }
        }
    }
}
