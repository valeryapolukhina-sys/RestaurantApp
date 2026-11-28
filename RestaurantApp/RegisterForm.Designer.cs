namespace RestaurantApp
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            this.txtRegLogin = new System.Windows.Forms.TextBox();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.txtRegFullName = new System.Windows.Forms.TextBox();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnDoRegister = new System.Windows.Forms.Button();
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.lblRegLoginCaption = new System.Windows.Forms.Label();
            this.lblRegPasswordCaption = new System.Windows.Forms.Label();
            this.lblRegFullNameCaption = new System.Windows.Forms.Label();
            this.lblRegRoleCaption = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtRegLogin
            // 
            this.txtRegLogin.Location = new System.Drawing.Point(186, 204);
            this.txtRegLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRegLogin.Name = "txtRegLogin";
            this.txtRegLogin.Size = new System.Drawing.Size(144, 22);
            this.txtRegLogin.TabIndex = 0;
            // 
            // txtRegPassword
            // 
            this.txtRegPassword.Location = new System.Drawing.Point(186, 283);
            this.txtRegPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRegPassword.Name = "txtRegPassword";
            this.txtRegPassword.PasswordChar = '*';
            this.txtRegPassword.Size = new System.Drawing.Size(144, 22);
            this.txtRegPassword.TabIndex = 1;
            // 
            // txtRegFullName
            // 
            this.txtRegFullName.Location = new System.Drawing.Point(186, 362);
            this.txtRegFullName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRegFullName.Name = "txtRegFullName";
            this.txtRegFullName.Size = new System.Drawing.Size(144, 22);
            this.txtRegFullName.TabIndex = 2;
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(186, 453);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(144, 24);
            this.cmbRole.TabIndex = 3;
            // 
            // btnDoRegister
            // 
            this.btnDoRegister.Location = new System.Drawing.Point(186, 525);
            this.btnDoRegister.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDoRegister.Name = "btnDoRegister";
            this.btnDoRegister.Size = new System.Drawing.Size(145, 28);
            this.btnDoRegister.TabIndex = 4;
            this.btnDoRegister.Text = "Зарегистрировать";
            this.btnDoRegister.UseVisualStyleBackColor = true;
            this.btnDoRegister.Click += new System.EventHandler(this.btnDoRegister_Click);
            // 
            // lblRegTitle
            // 
            this.lblRegTitle.AutoSize = true;
            this.lblRegTitle.Font = new System.Drawing.Font("Georgia", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblRegTitle.Location = new System.Drawing.Point(112, 109);
            this.lblRegTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegTitle.Name = "lblRegTitle";
            this.lblRegTitle.Size = new System.Drawing.Size(289, 31);
            this.lblRegTitle.TabIndex = 5;
            this.lblRegTitle.Text = "Создание аккаунта";
            this.lblRegTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRegLoginCaption
            // 
            this.lblRegLoginCaption.AutoSize = true;
            this.lblRegLoginCaption.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegLoginCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblRegLoginCaption.Location = new System.Drawing.Point(223, 158);
            this.lblRegLoginCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegLoginCaption.Name = "lblRegLoginCaption";
            this.lblRegLoginCaption.Size = new System.Drawing.Size(68, 23);
            this.lblRegLoginCaption.TabIndex = 6;
            this.lblRegLoginCaption.Text = "Логин:";
            // 
            // lblRegPasswordCaption
            // 
            this.lblRegPasswordCaption.AutoSize = true;
            this.lblRegPasswordCaption.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegPasswordCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblRegPasswordCaption.Location = new System.Drawing.Point(223, 247);
            this.lblRegPasswordCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegPasswordCaption.Name = "lblRegPasswordCaption";
            this.lblRegPasswordCaption.Size = new System.Drawing.Size(82, 23);
            this.lblRegPasswordCaption.TabIndex = 7;
            this.lblRegPasswordCaption.Text = "Пароль:";
            // 
            // lblRegFullNameCaption
            // 
            this.lblRegFullNameCaption.AutoSize = true;
            this.lblRegFullNameCaption.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegFullNameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblRegFullNameCaption.Location = new System.Drawing.Point(232, 322);
            this.lblRegFullNameCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegFullNameCaption.Name = "lblRegFullNameCaption";
            this.lblRegFullNameCaption.Size = new System.Drawing.Size(58, 23);
            this.lblRegFullNameCaption.TabIndex = 8;
            this.lblRegFullNameCaption.Text = "ФИО:";
            // 
            // lblRegRoleCaption
            // 
            this.lblRegRoleCaption.AutoSize = true;
            this.lblRegRoleCaption.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRegRoleCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblRegRoleCaption.Location = new System.Drawing.Point(232, 412);
            this.lblRegRoleCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegRoleCaption.Name = "lblRegRoleCaption";
            this.lblRegRoleCaption.Size = new System.Drawing.Size(58, 23);
            this.lblRegRoleCaption.TabIndex = 9;
            this.lblRegRoleCaption.Text = "Роль:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(109, 94);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.ClientSize = new System.Drawing.Size(512, 629);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblRegRoleCaption);
            this.Controls.Add(this.lblRegFullNameCaption);
            this.Controls.Add(this.lblRegPasswordCaption);
            this.Controls.Add(this.lblRegLoginCaption);
            this.Controls.Add(this.lblRegTitle);
            this.Controls.Add(this.btnDoRegister);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.txtRegFullName);
            this.Controls.Add(this.txtRegPassword);
            this.Controls.Add(this.txtRegLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Регистрация | Вкусный дом";
            this.Load += new System.EventHandler(this.RegisterForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRegLogin;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.TextBox txtRegFullName;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnDoRegister;
        private System.Windows.Forms.Label lblRegTitle;
        private System.Windows.Forms.Label lblRegLoginCaption;
        private System.Windows.Forms.Label lblRegPasswordCaption;
        private System.Windows.Forms.Label lblRegFullNameCaption;
        private System.Windows.Forms.Label lblRegRoleCaption;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}