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
    public partial class FormShowUserComment : Form
    {
        int currentPage = 1;
        int pageSize = 10;
        CommentService commentservice = new CommentService();
        List<Comment> allcomments = new List<Comment>();
        public FormShowUserComment()
        {
            InitializeComponent();
        }
        private void LoadDataToGrid()
        {
            if (allcomments == null || allcomments.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = allcomments.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (Comment comment in pagedData)
            {
                dataGridView1.Rows.Add(
                    comment.ID,
                    comment.Bid,
                    comment.Bname,
                    comment.Uid,
                    comment.Uname,
                    comment.words,
                    comment.date,
                    comment.score);
            }

            int totalPages = (int)Math.Ceiling(allcomments.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }
        private void FormShowUserComment_Load(object sender, EventArgs e)
        {
            Admin admin = (Admin)GlobalData.GetData("curPerson");
            int adminid = admin.AdminID;
            allcomments = commentservice.SelectAllCommentsByAdmin() ?? new List<Comment>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (textSearchName.Text == "")
            {
                return;
            }
            Admin admin = GlobalData.GetData("curPerson") as Admin;
            allcomments = commentservice.SelectCommentsByKeyBname(textSearchName.Text);
            if (allcomments != null)
            {
                currentPage = 1;
                LoadDataToGrid();
                return;
            }
            else
            {
                allcomments = commentservice.SelectCommentsByKeyUname(textSearchName.Text);
                if (allcomments != null)
                {
                    currentPage = 1;
                    LoadDataToGrid();
                    return;
                }
            }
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                this.labelBid.Text = "NULL";
                this.labelBname.Text = "NULL";
                this.labelKey.Text = "NULL";
                return;
            }
            string key = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string bid = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            string bname = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            this.labelKey.Text = key;
            this.labelBid.Text = bid;
            this.labelBname.Text = bname;
            Comment comment = commentservice.SelectCommentByKey(int.Parse(key));
            if (comment != null)
            {
                textWords.Text = comment.words;
            }
        }

        private void btnFlush_Click(object sender, EventArgs e)
        {
            Admin admin = (Admin)GlobalData.GetData("curPerson");
            int adminid = admin.AdminID;
            allcomments = commentservice.SelectAllCommentsByAdmin() ?? new List<Comment>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (labelKey == null)
            {
                MessageBox.Show("请选择要删除的评论");
                return;
            }
            bool result = commentservice.RemoveCommentByID(int.Parse(labelKey.Text));
            if (result)
            {
                MessageBox.Show("删除成功");
            }
            else
            {
                MessageBox.Show("删除失败");
            }
            textWords.Text = "";
            btnFlush_Click(null, null);
        }
    }
}
