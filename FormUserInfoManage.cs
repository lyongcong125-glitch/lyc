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
    public partial class FormUserInfoManage : Form
    {
        UserService userService = new UserService();
        List<User> allUserInfo;
        int currentPage;
        int pageSize = 10;
        public FormUserInfoManage()
        {
            InitializeComponent();
        }

        private void LoadDataToGrid()
        {
            if (allUserInfo == null || allUserInfo.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = allUserInfo.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (User user in pagedData)
            {
                dataGridView1.Rows.Add(
                    user.id,
                    user.name,
                    user.sex,
                    user.idcard,
                    user.phone,
                    user.used);
            }

            int totalPages = (int)Math.Ceiling(allUserInfo.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }
        private void FormUserInfoManage_Load(object sender, EventArgs e)
        {
            allUserInfo = userService.SelectAllUserInfo() ?? new List<User>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnFlush_Click(object sender, EventArgs e)
        {
            allUserInfo = userService.SelectAllUserInfo() ?? new List<User>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnPre_Click(object sender, EventArgs e)
        {
            currentPage--;
            LoadDataToGrid();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            currentPage++;
            LoadDataToGrid();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                this.labelID.Text = "NULL";
                return;
            }
            string uid = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            this.labelID.Text = uid;
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (textSearchName.Text == "")
            {
                return;
            }
            allUserInfo = userService.SelectUserInfoByKeyName(textSearchName.Text) ?? new List<User>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnUnuse_Click(object sender, EventArgs e)
        {
            if(labelID.Text == "NULL" || labelID.Text == "")
            {
                MessageBox.Show("请选择要修改的用户");
                return;
            }
            int id = int.Parse(labelID.Text);
            bool result = userService.UpdateUserUsed(id, "0");
            if (result)
            {
                MessageBox.Show("修改成功");
                dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[5].Value = "0";
            }
            else
            {
                MessageBox.Show("修改失败");
            }
           
        }

        private void btnUsed_Click(object sender, EventArgs e)
        {
            if (labelID.Text == "NULL" || labelID.Text == "")
            {
                MessageBox.Show("请选择要修改的用户");
                return;
            }
            int id = int.Parse(labelID.Text);
            bool result = userService.UpdateUserUsed(id, "1");
            if (result)
            {
                MessageBox.Show("修改成功");
                dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[5].Value = "1";
            }
            else
            {
                MessageBox.Show("修改失败");
            }
        }
    }
}
