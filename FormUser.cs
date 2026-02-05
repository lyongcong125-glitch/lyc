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
    public partial class FormUser : Form
    {

        UserService userservice = new UserService();
        public FormUser()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void 退出登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalData.RemoveData("curPerson");
            this.Hide();
            AllForms.formLogin.Show();
        }

        private void FormUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            GlobalData.RemoveData("curPerson");
            AllForms.formLogin.Show();
        }

        private void 注销账户ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定注销吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                int id = ((User)(GlobalData.GetData("curPerson"))).id;
                bool result = userservice.RemoveUserById(id);
                if (result)
                {
                    MessageBox.Show("注销成功！");
                    this.Hide();
                    AllForms.formLogin.Show();
                }
                else
                {
                    MessageBox.Show("注销失败！");
                }
            }
        }

        private void 修改密码ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formModifyUserPwd.ShowDialog();
        }

        private void 租借图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formBorrowBook.ShowDialog();
        }

        private void 归还图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formBorrowBook.ShowDialog();
        }

        private void 查看评价ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formShowCommet.ShowDialog();
        }

        private void 评价书籍ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formComment.ShowDialog();
        }

        private void 反馈到管理员ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formFeedBack.ShowDialog();
        }


        private void FormUser_Load(object sender, EventArgs e)
        {
            User user = (User)GlobalData.GetData("curPerson");
            this.label1.Text = "欢迎你!" + "用户：" + user.name + "   " + user.idcard;
        }
           

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {
            GlobalData.RemoveData("curPerson");
            this.Hide();
            AllForms.formLogin.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AllForms.formModifyUserPwd.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定注销吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                int id = ((User)(GlobalData.GetData("curPerson"))).id;
                bool result = userservice.RemoveUserById(id);
                if (result)
                {
                    MessageBox.Show("注销成功！");
                    this.Hide();
                    AllForms.formLogin.Show();
                }
                else
                {
                    MessageBox.Show("注销失败！");
                }
            }
        }

        private void 租借管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            AllForms.formBorrowBook.ShowDialog();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            AllForms.formBorrowBook.ShowDialog();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            AllForms.formShowCommet.ShowDialog();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            AllForms.formComment.ShowDialog();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            AllForms.formFeedBack.ShowDialog();
        }
    }
}
