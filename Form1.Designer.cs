namespace BookManageSystem
{
    partial class FormLogin
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.TextId = new System.Windows.Forms.Label();
            this.textIdCard = new System.Windows.Forms.TextBox();
            this.textPwd = new System.Windows.Forms.TextBox();
            this.TextPassword = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnresiger = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            this.rdouser = new System.Windows.Forms.RadioButton();
            this.rdomanager = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // TextId
            // 
            this.TextId.AutoSize = true;
            this.TextId.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextId.Location = new System.Drawing.Point(212, 105);
            this.TextId.Name = "TextId";
            this.TextId.Size = new System.Drawing.Size(86, 31);
            this.TextId.TabIndex = 0;
            this.TextId.Text = "账号：";
            // 
            // textIdCard
            // 
            this.textIdCard.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textIdCard.Location = new System.Drawing.Point(299, 95);
            this.textIdCard.Name = "textIdCard";
            this.textIdCard.Size = new System.Drawing.Size(287, 39);
            this.textIdCard.TabIndex = 1;
            // 
            // textPwd
            // 
            this.textPwd.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textPwd.Location = new System.Drawing.Point(299, 197);
            this.textPwd.Name = "textPwd";
            this.textPwd.PasswordChar = '*';
            this.textPwd.Size = new System.Drawing.Size(287, 39);
            this.textPwd.TabIndex = 3;
            // 
            // TextPassword
            // 
            this.TextPassword.AutoSize = true;
            this.TextPassword.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextPassword.Location = new System.Drawing.Point(212, 207);
            this.TextPassword.Name = "TextPassword";
            this.TextPassword.Size = new System.Drawing.Size(86, 31);
            this.TextPassword.TabIndex = 2;
            this.TextPassword.Text = "密码：";
            // 
            // btnLogin
            // 
            this.btnLogin.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnLogin.Location = new System.Drawing.Point(215, 341);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(117, 48);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "登录";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += new System.EventHandler(this.btnLogin_MouseEnter);
            // 
            // btnresiger
            // 
            this.btnresiger.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnresiger.Location = new System.Drawing.Point(520, 341);
            this.btnresiger.Name = "btnresiger";
            this.btnresiger.Size = new System.Drawing.Size(117, 48);
            this.btnresiger.TabIndex = 5;
            this.btnresiger.Text = "注册";
            this.btnresiger.UseVisualStyleBackColor = true;
            this.btnresiger.Click += new System.EventHandler(this.btnresiger_Click);
            // 
            // btnexit
            // 
            this.btnexit.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnexit.Location = new System.Drawing.Point(691, 33);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(117, 48);
            this.btnexit.TabIndex = 6;
            this.btnexit.Text = "退出";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // rdouser
            // 
            this.rdouser.AutoSize = true;
            this.rdouser.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdouser.Location = new System.Drawing.Point(259, 274);
            this.rdouser.Name = "rdouser";
            this.rdouser.Size = new System.Drawing.Size(87, 35);
            this.rdouser.TabIndex = 7;
            this.rdouser.TabStop = true;
            this.rdouser.Text = "用户";
            this.rdouser.UseVisualStyleBackColor = true;
            // 
            // rdomanager
            // 
            this.rdomanager.AutoSize = true;
            this.rdomanager.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rdomanager.Location = new System.Drawing.Point(445, 274);
            this.rdomanager.Name = "rdomanager";
            this.rdomanager.Size = new System.Drawing.Size(111, 35);
            this.rdomanager.TabIndex = 8;
            this.rdomanager.TabStop = true;
            this.rdomanager.Text = "管理员";
            this.rdomanager.UseVisualStyleBackColor = true;
            // 
            // FormLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(831, 482);
            this.Controls.Add(this.rdomanager);
            this.Controls.Add(this.rdouser);
            this.Controls.Add(this.btnexit);
            this.Controls.Add(this.btnresiger);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.textPwd);
            this.Controls.Add(this.TextPassword);
            this.Controls.Add(this.textIdCard);
            this.Controls.Add(this.TextId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "图书管理系统v";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TextId;
        private System.Windows.Forms.TextBox textIdCard;
        private System.Windows.Forms.TextBox textPwd;
        private System.Windows.Forms.Label TextPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnresiger;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.RadioButton rdouser;
        private System.Windows.Forms.RadioButton rdomanager;
    }
}

