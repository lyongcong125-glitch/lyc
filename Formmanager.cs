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
    public partial class Formmanager : Form
    {
        AdminService adminservice = new AdminService();
        public Formmanager()
        {
            InitializeComponent();
        }

        private void 修改密码ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 退出登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalData.RemoveData("curPerson");
            this.Hide();
            AllForms.formLogin.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void Formmanager_Load(object sender, EventArgs e)
        {
            Admin ad = (Admin)(GlobalData.GetData("curPerson"));
            this.label1.Text ="欢迎你!" + "管理员:" + ad.Name + "  " + ad.AdminID;
        }

        private void Formmanager_FormClosed(object sender, FormClosedEventArgs e)
        {
            GlobalData.RemoveData("curPerson");
            AllForms.formLogin.Show();
        }

        private void 注销账号ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("确定注销吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK){

                int id = ((Admin)(GlobalData.GetData("curPerson"))).AdminID;
                bool result = adminservice.RemoveAdminById(id);
                if(result){
                    MessageBox.Show("注销成功！");
                    this.Hide();
                    AllForms.formLogin.Show();
                }
                else{
                    MessageBox.Show("注销失败！");
                }
            }
        }

        private void 修改密码ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void 修改密码ToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            AllForms.formModifyAdminPwd.ShowDialog();
        }

        private void 添加图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formAddBook.ShowDialog();
        }

        private void 修改图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formBookManage.ShowDialog();
        }

        private void 下架图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formBookManage.ShowDialog();
        }

        private void 查看图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formBookManage.ShowDialog();
        }

        private void 查看用户租借情况ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formShowBorrowInfo.ShowDialog();
        }

        private void 用户信息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formUserInfoManage.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void 图书评价管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formShowUserComment.ShowDialog();
        }

        private void 消息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formShowFeedBack.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AllForms.formModifyAdminPwd.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定注销吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                int id = ((Admin)(GlobalData.GetData("curPerson"))).AdminID;
                bool result = adminservice.RemoveAdminById(id);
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

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            AllForms.formShowBorrowInfo.ShowDialog();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            AllForms.formUserInfoManage.ShowDialog();
        }

        private void 图书管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            AllForms.formAddBook.ShowDialog();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            AllForms.formBookManage.ShowDialog();
        }

        private void 下架图书ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AllForms.formBookManage.ShowDialog();
        }

        private void 搜索图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllForms.formBookManage.ShowDialog();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            AllForms.formShowUserComment.ShowDialog();
        }

        private void 消息管理ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AllForms.formShowFeedBack.ShowDialog();
        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {
            GlobalData.RemoveData("curPerson");
            this.Hide();
            AllForms.formLogin.Show();
        }
    }
}
