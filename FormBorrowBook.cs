using BookManageSystem.entity;
using BookManageSystem.service;
using DB;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManageSystem
{
    public partial class FormBorrowBook : Form
    {
        BookService bookservice = new BookService();
        BorrowInfoService borrowinfoservice = new BorrowInfoService();
        private int currentPage = 1;
        private int pageSize = 15; // 每页显示的数据条数
        private List<Book> allBooks = new List<Book>();
        public FormBorrowBook()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (labelID.Text == "")
            {
                MessageBox.Show("请选择要租借的图书！");
                return;
            }
            if (cboNum.Text == "")
            {
                MessageBox.Show("请输入要租借的数量！");
                return;
            }

            int bid = int.Parse(labelID.Text);
            int borrownum = int.Parse(cboNum.Text);

            Book book = bookservice.SelectBookByBid(bid);
            if (book.Num < borrownum)
            {
                MessageBox.Show("库存不足！");
                return;
            }

            // 开始事务
            using (MySqlConnection conn = new MySqlConnection(MySqlUtil.GetConnectionString()))
            {
                conn.Open();
                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 更新图书库存和借阅次数
                        book.Num -= borrownum;
                        book.BorrowCount += borrownum;

                        bool result1 = bookservice.UpdateBook(book, transaction);
                        if (!result1)
                        {
                            transaction.Rollback(); // 更新失败，回滚事务
                            MessageBox.Show("租借失败");
                            return;
                        }

                        User user = (User)GlobalData.GetData("curPerson");
                        bool result2 = borrowinfoservice.AddBorrowInfo(user, book, borrownum, transaction);
                        if (!result2)
                        {
                            transaction.Rollback(); // 添加借阅记录失败，回滚事务
                            MessageBox.Show("租借失败");
                            return;
                        }

                        // 提交事务
                        transaction.Commit();
                        MessageBox.Show("租借成功");

                        // 更新 DataGridView 显示
                        dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[7].Value = book.Num;
                        dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[9].Value = book.BorrowCount;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // 异常情况下回滚
                        MessageBox.Show("租借过程中发生错误：" + ex.Message);
                    }
                }
            }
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
        private void FormBorrowBook_Load(object sender, EventArgs e)
        {
            allBooks = bookservice.SelectAllBooks() ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnFlush_Click(object sender, EventArgs e)
        {
            allBooks = bookservice.SelectAllBooks() ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (textSearchName.Text == "")
            {
                return;
            }
            allBooks = bookservice.SelectBookByKeyName(textSearchName.Text) ?? new List<Book>();
            currentPage = 1;
            LoadDataToGrid();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Cells[0].Value == null)
            {
                this.labelID.Text = "NULL";
                return;
            }
            string bid = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string bname = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            this.labelID.Text = bid;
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
            if (labelID.Text == "")
            {
                MessageBox.Show("请选择要归还的图书！");
                return;
            }
            if (cboNum.Text == "")
            {
                MessageBox.Show("请输入要归还的数量！");
                return;
            }
            Book book = bookservice.SelectBookByBid(int.Parse(labelID.Text));
            if (int.Parse(cboNum.Text) > book.BorrowCount)
            {
                MessageBox.Show("要归还的图书数量不能大于借阅数量！");
                return;
            }
            int returnnum = int.Parse(cboNum.Text);
            // 开始事务
            using (MySqlConnection conn = new MySqlConnection(MySqlUtil.GetConnectionString()))
            {
                conn.Open();
                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 更新图书库存和借阅次数
                        book.Num += returnnum;
                        book.BorrowCount -= returnnum;

                        bool result1 = bookservice.UpdateBook(book, transaction);
                        if (!result1)
                        {
                            transaction.Rollback(); // 更新失败，回滚事务
                            MessageBox.Show("归还失败");
                            return;
                        }

                        User user = (User)GlobalData.GetData("curPerson");
                        bool result2 = borrowinfoservice.AddReturnInfo(user, book, returnnum, transaction);
                        if (!result2)
                        {
                            transaction.Rollback(); // 添加借阅记录失败，回滚事务
                            MessageBox.Show("归还失败");
                            return;
                        }

                        // 提交事务
                        transaction.Commit();
                        MessageBox.Show("归还成功");

                        // 更新 DataGridView 显示
                        dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[7].Value = book.Num;
                        dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[9].Value = book.BorrowCount;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // 异常情况下回滚
                        MessageBox.Show("租借过程中发生错误：" + ex.Message);
                    }
                }
            }
            dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[9].Value = book.BorrowCount;
        }
    }
}
