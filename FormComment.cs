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
    public partial class FormComment : Form
    {
        int currentPage = 1;
        int pageSize = 5;
        List<Book> books = new List<Book>();
        BookService bookservice = new BookService();
        CommentService commentservice = new CommentService();
        BorrowInfoService borrowinfoservice = new BorrowInfoService();
        public FormComment()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(textWords.Text == "")
            {
                MessageBox.Show("请输入评价！");
                return;
            }
            if(cboScore.Text == "")
            {
                MessageBox.Show("请选择评价分数！");
                return;
            }
            User user = (User)GlobalData.GetData("curPerson");
            Book book = bookservice.SelectBookByBid(int.Parse(labelBid.Text));
            int bid = book.Bid;
            string bname = book.Bname;
            int uid = user.id;
            string uname = user.name;
            string words = textWords.Text;
            DateTime date = DateTime.Now;
            int score = int.Parse(cboScore.Text);
            Comment newcomment = new Comment(1, bid, bname, uid, uname, words, date, score);
            bool result = commentservice.AddComment(newcomment);
            if (result)
            {
                MessageBox.Show("评论成功");
                textWords.Text = "";
            }
            else
            {
                MessageBox.Show("评论失败");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void LoadDataToGrid()
        {
            if (books == null || books.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = books.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (Book book in pagedData)
            {
                dataGridView1.Rows.Add(
                    book.Bid,
                    book.Bname,
                    book.Author,
                    book.Publisher,
                    book.Type,
                    book.Price);
            }

            int totalPages = (int)Math.Ceiling(books.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        private void LoadDataToGrid(List<Book> searchbooks)
        {
            if (searchbooks == null || searchbooks.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = searchbooks.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (Book book in pagedData)
            {
                dataGridView1.Rows.Add(
                    book.Bid,
                    book.Bname,
                    book.Author,
                    book.Publisher,
                    book.Type,
                    book.Price);
            }

            int totalPages = (int)Math.Ceiling(searchbooks.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }
        private void FormComment_Load(object sender, EventArgs e)
        {
            User user = (User)GlobalData.GetData("curPerson");
            books = bookservice.SelectBookByBorrowInfoByUid(user.id) ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                this.labelBid.Text = "NULL";
                this.labelBname.Text = "NULL";
                return;
            }
            string bid = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string bname = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            this.labelBid.Text = bid;
            this.labelBname.Text = bname;
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (textSearchName.Text == "")
            {
                return;
            }
            string seachname = textSearchName.Text;
            User user= (User)GlobalData.GetData("curPerson");
            int uid = user.id;
            List<Book> searchbooks = bookservice.SeachBooksByKeyBname(uid, seachname);
            currentPage = 1;
            LoadDataToGrid(searchbooks);
        }

        private void btnFlush_Click(object sender, EventArgs e)
        {
            User user = (User)GlobalData.GetData("curPerson");
            books = bookservice.SelectBookByBorrowInfoByUid(user.id) ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void labelBid_Click(object sender, EventArgs e)
        {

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
    }
}
