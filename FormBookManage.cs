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
    public partial class FormBookManage : Form
    {
        BookService bookservice = new BookService();
        private int currentPage = 1;
        private int pageSize = 15; // 每页显示的数据条数
        private List<Book> allBooks = new List<Book>();

        public FormBookManage()
        {
            InitializeComponent();
        }
        private void LoadDataToGrid()
        {
            if (allBooks == null || allBooks.Count == 0)
            {
                dataGridView1.Rows.Clear();
                labelPage.Text = "第 0 页 / 共 0 页";
                return;
            }

            var pagedData = allBooks.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dataGridView1.Rows.Clear();
            foreach (Book book in pagedData)
            {
                dataGridView1.Rows.Add(
                    book.Bid,
                    book.Bname,
                    book.Author,
                    book.Publisher,
                    book.PBDate,
                    book.Type,
                    book.Price,
                    book.Num,
                    book.Introduce,
                    book.BorrowCount);
            }

            int totalPages = (int)Math.Ceiling(allBooks.Count / (double)pageSize);
            labelPage.Text = $"第 {currentPage} 页 / 共 {totalPages} 页";

            // 启用/禁用按钮
            btnPre.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        private void FormBookManage_Load(object sender, EventArgs e)
        {       
            allBooks = bookservice.SelectAllBooks() ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                this.labelID.Text = "NULL";
                this.labelName.Text = "NULL";
                return;
            }
            string bid = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string bname = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            this.labelID .Text = bid;
            this.labelName.Text = bname;
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if(labelID == null)
            {
                MessageBox.Show("请选择要修改的图书");
                return;
            }
            int newid = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            string newname = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            string newauthor = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            string newpublisher = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            string newtype = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            string priceStr = dataGridView1.CurrentRow.Cells[6].Value?.ToString();
            float newprice = 0f;
            if (string.IsNullOrWhiteSpace(priceStr) || !float.TryParse(priceStr, out newprice))
            {
                MessageBox.Show("价格格式不正确，请输入合法的数字！");
                return;
            }

            int newnum = int.Parse(dataGridView1.CurrentRow.Cells[7].Value.ToString());
            string newintroduce = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            DateTime newpbdate = DateTime.Parse(dataGridView1.CurrentRow.Cells[4].Value.ToString());
            int newborrowcount = int.Parse(dataGridView1.CurrentRow.Cells[9].Value.ToString());
            Book book = new Book(newid, newname, newauthor, newpublisher, newtype, newprice, newnum, newintroduce, newpbdate, newborrowcount);
            bool result1 = bookservice.RemoveBookByBid(newid);
            bool result2 = bookservice.AddBook(book);
            if(result1 && result2)
            {
                MessageBox.Show("修改成功");
            }
            else
            {
                MessageBox.Show("修改失败");
            }
        }

        private void btnFlush_Click(object sender, EventArgs e)
        {
            allBooks = bookservice.SelectAllBooks() ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if(labelID.Text == "")
            {
                MessageBox.Show("请选择要查看的书籍");
                return;
            }
            Book book = bookservice.SelectBookByBid(int.Parse(labelID.Text));
            //查看书的简介
            MessageBox.Show(book.Introduce,$"{book.Bname}的简介",MessageBoxButtons.OK);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(labelID == null)
            {
                MessageBox.Show("请选择要删除的书籍");
                return;
            }
            bool result = bookservice.RemoveBookByBid(int.Parse(labelID.Text));
            if(result) {
                MessageBox.Show("删除成功");
                this.btnFlush_Click(null, null);
            }
            else
            {
                MessageBox.Show("删除失败");
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if(textSearchName.Text == "")
            {
                return;
            }
            allBooks = bookservice.SelectBookByKeyName(textSearchName.Text) ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            //下一页
                currentPage++;
                LoadDataToGrid();         
        }

        private void btnPre_Click(object sender, EventArgs e)
        {
            currentPage--;
            LoadDataToGrid();
        }
    }
}
