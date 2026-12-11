namespace NutriFitCoach.Forms
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblSubtitle = new Label();
            radioLogin = new RadioButton();
            radioRegister = new RadioButton();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            btnSubmit = new Button();
            lblStatus = new Label();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(46, 204, 113);
            lblTitle.Location = new Point(40, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "NutriFit Coach";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(180, 185, 190);
            lblSubtitle.Location = new Point(44, 76);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "CRM для тренера з харчування та фітнесу";
            //
            // radioLogin
            //
            radioLogin.AutoSize = true;
            radioLogin.Checked = true;
            radioLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            radioLogin.ForeColor = Color.White;
            radioLogin.Location = new Point(44, 118);
            radioLogin.Name = "radioLogin";
            radioLogin.TabStop = true;
            radioLogin.Text = "Вхід";
            radioLogin.UseVisualStyleBackColor = true;
            radioLogin.CheckedChanged += rbMode_CheckedChanged;
            //
            // radioRegister
            //
            radioRegister.AutoSize = true;
            radioRegister.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            radioRegister.ForeColor = Color.White;
            radioRegister.Location = new Point(140, 118);
            radioRegister.Name = "radioRegister";
            radioRegister.TabStop = false;
            radioRegister.Text = "Реєстрація";
            radioRegister.UseVisualStyleBackColor = true;
            radioRegister.CheckedChanged += rbMode_CheckedChanged;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = Color.FromArgb(180, 185, 190);
            lblUsername.Location = new Point(44, 162);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Логін";
            //
            // txtUsername
            //
            txtUsername.BackColor = Color.FromArgb(55, 59, 66);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(44, 186);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(372, 30);
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(180, 185, 190);
            lblPassword.Location = new Point(44, 228);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Пароль";
            //
            // txtPassword
            //
            txtPassword.BackColor = Color.FromArgb(55, 59, 66);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(44, 252);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(372, 30);
            txtPassword.UseSystemPasswordChar = true;
            //
            // chkShowPassword
            //
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9.5F);
            chkShowPassword.ForeColor = Color.FromArgb(180, 185, 190);
            chkShowPassword.Location = new Point(44, 290);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Показати пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10F);
            lblFullName.ForeColor = Color.FromArgb(180, 185, 190);
            lblFullName.Location = new Point(44, 324);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Ім'я та прізвище тренера";
            //
            // txtFullName
            //
            txtFullName.BackColor = Color.FromArgb(55, 59, 66);
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.ForeColor = Color.White;
            txtFullName.Location = new Point(44, 348);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(372, 30);
            //
            // btnSubmit
            //
            btnSubmit.BackColor = Color.FromArgb(46, 204, 113);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(44, 330);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(372, 44);
            btnSubmit.Text = "Увійти";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            //
            // lblStatus
            //
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.ForeColor = Color.FromArgb(180, 185, 190);
            lblStatus.Location = new Point(44, 386);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(372, 60);
            lblStatus.Text = "";
            lblStatus.TextAlign = ContentAlignment.TopLeft;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // toolTip1
            //
            //
            // LoginForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AcceptButton = btnSubmit;
            BackColor = Color.FromArgb(30, 32, 36);
            ClientSize = new Size(460, 470);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NutriFit Coach — вхід";
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(radioLogin);
            Controls.Add(radioRegister);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(btnSubmit);
            Controls.Add(lblStatus);
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private RadioButton radioLogin;
        private RadioButton radioRegister;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblFullName;
        private TextBox txtFullName;
        private Button btnSubmit;
        private Label lblStatus;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
    }
}
