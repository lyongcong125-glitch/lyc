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
    public partial class FormAddBook : Form
    {
        BookService bookservice = new BookService();
        public FormAddBook()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormAddBook_Load(object sender, EventArgs e)
        {

        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(textBid.Text == "" || textBname.Text == "" || 
                textAuthor.Text == "" || textPublisher.Text == "" || textType.Text == "" ||
                textPrice.Text == "" || textNum.Text == "" || textIntoduce.Text == "")
            {
                MessageBox.Show("请填写完整信息！");
                return;
            }
            int bid = int.Parse(textBid.Text);
            string bname = textBname.Text;
            string author = textAuthor.Text;
            string publisher = textPublisher.Text;
            string type = textType.Text;
            float price = float.Parse(textPrice.Text);
            int num = int.Parse(textNum.Text);
            string introduction = textIntoduce.Text;
            DateTime pbdate = dateTimePBdate.Value;
            Book tempbook = bookservice.SelectBookByBid(bid);
            if (tempbook != null)
            {
                MessageBox.Show("该图书编号已存在！");
                return;
            }
            List<Book> samebook = bookservice.SelectBookByBname(bname);
            if (samebook != null)
            {
                MessageBox.Show("该图书名称已存在！");
                return;
            }
            Book book = new Book(bid, bname, author, publisher, type, price, num, introduction, pbdate, 0);
           
            bool result = bookservice.AddBook(book);
            if (result)
            {
                MessageBox.Show("添加成功！");
                this.textBid.Text = "";
                this.textBname.Text = "";
                this.textAuthor.Text = "";
                this.textPublisher.Text = "";
                this.textType.Text = "";
                this.textPrice.Text = "";
                this.textNum.Text = "";
                this.textIntoduce.Text = "";
                this.dateTimePBdate.Value = DateTime.Now;
            }
            else
            {
                MessageBox.Show("添加失败！");
            }
        }
    }
}
