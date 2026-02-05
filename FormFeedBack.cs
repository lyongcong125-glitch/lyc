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
    public partial class FormFeedBack : Form
    {
        FeedBackService feedbackservice = new FeedBackService();
        public FormFeedBack()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllForms.formUser.Show();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if(textBoxFeedBack.Text == "")
            {
                MessageBox.Show("请输入反馈信息！");
                return;
            }
            User user = (User)GlobalData.GetData("curPerson");
            FeedBack newfeedback = new FeedBack(user.id, textBoxFeedBack.Text, DateTime.Now);
            bool result = feedbackservice.AddFeedBack(newfeedback);
            if (result)
            {
                MessageBox.Show("反馈成功！");
                textBoxFeedBack.Text = "";
            }
            else
            {
                MessageBox.Show("反馈失败！");
            }
        }

        private void textBoxFeedBack_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
