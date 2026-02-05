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
    public partial class FormShowFeedBack : Form
    {
        List<FeedBack> allfeedbacks = new List<FeedBack>();
        FeedBackService feedbackservice = new FeedBackService();
        int currentPage = 1;
        int pageSize = 10;
        public FormShowFeedBack()
        {
            InitializeComponent();
        }
        private void LoadDataToGrid()
        {
            if (allfeedbacks == null || allfeedbacks.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = allfeedbacks.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (FeedBack feedBack in pagedData)
            {
                dataGridView1.Rows.Add(
                    feedBack.uid,
                    feedBack.words,
                    feedBack.date
                    );
            }

            int totalPages = (int)Math.Ceiling(allfeedbacks.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }
        private void FormShowFeedBack_Load(object sender, EventArgs e)
        {
            allfeedbacks = feedbackservice.SelectAllFeedBacks() ?? new List<FeedBack>();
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                return;
            }
            int uid = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            FeedBack feedback = feedbackservice.SelectFeedBackByUid(uid);
            if(feedback != null)
            {
                //用dialog显示用户反馈，并给dialog添加一个确定按钮
                MessageBox.Show(feedback.words, "用户反馈", MessageBoxButtons.OK);
            }
        }
    }
}
