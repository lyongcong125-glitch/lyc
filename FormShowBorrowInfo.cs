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
    public partial class FormShowBorrowInfo : Form
    {
        BorrowInfoService borrowInfoService = new BorrowInfoService();
        List<BorrowInfo> allBorrowInfo = new List<BorrowInfo>();
        int currentPage = 1;
        int pageSize = 15;
        public FormShowBorrowInfo()
        {
            InitializeComponent();
        }

        private void LoadDataToGrid()
        {
            if (allBorrowInfo == null || allBorrowInfo.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = allBorrowInfo.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (BorrowInfo borrowinfo in pagedData)
            {
                dataGridView1.Rows.Add(
                    borrowinfo.ID,
                    borrowinfo.Uid,
                    borrowinfo.Uname,
                    borrowinfo.Bid,
                    borrowinfo.Bname,
                    borrowinfo.Date,
                    borrowinfo.Operation,
                    borrowinfo.Num);
            }

            int totalPages = (int)Math.Ceiling(allBorrowInfo.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }
        private void FormShowBorrowInfo_Load(object sender, EventArgs e)
        {
            allBorrowInfo = borrowInfoService.SelectAllBorrowInfo() ?? new List<BorrowInfo>();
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
            AllForms.formmanager.Show();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (textSearchName.Text == "")
            {
                return;
            }
            if(cboSearchType.Text == "")
            {
                MessageBox.Show("请选择搜索类型");
                return;
            }
            if(cboSearchType.Text == "按用户名搜索")
            {
                allBorrowInfo = borrowInfoService.SelectInfoByKeyUname(textSearchName.Text) ?? new List<BorrowInfo>();
            }
            if(cboSearchType.Text == "按书名搜索")
            {
               allBorrowInfo = borrowInfoService.SelectInfoByKeyBname(textSearchName.Text) ?? new List<BorrowInfo>();
            }
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnFlush_Click(object sender, EventArgs e)
        {
            allBorrowInfo = borrowInfoService.SelectAllBorrowInfo() ?? new List<BorrowInfo>();
            currentPage = 1;
            LoadDataToGrid();
        }
    }
}
